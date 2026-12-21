import { QueryClient, QueryClientProvider } from '@tanstack/react-query'
import { render, screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { afterEach, describe, expect, it, vi } from 'vitest'
import { ChatPanel } from '../features/chat/ChatPanel'

const assistants = [
  { id: 'a1', name: 'Coach .NET', model: 'qwen3.5', createdAt: '2026-12-21T10:00:00Z' },
  { id: 'a2', name: 'Support', model: 'qwen3.5', createdAt: '2026-12-20T10:00:00Z' },
]

function json(status: number, body: unknown) {
  return new Response(JSON.stringify(body), { status, headers: { 'Content-Type': 'application/json' } })
}

// Faux serveur : GET /api/assistants renvoie la liste, le POST de chat répond ce qu'on lui donne.
function mockFetch(chat: () => Promise<Response>) {
  const fetchMock = vi.fn((url: string, _init?: RequestInit) =>
    url === '/api/assistants' ? Promise.resolve(json(200, assistants)) : chat(),
  )
  vi.stubGlobal('fetch', fetchMock)
  return fetchMock
}

function renderPanel() {
  const client = new QueryClient({ defaultOptions: { queries: { retry: false }, mutations: { retry: false } } })
  render(
    <QueryClientProvider client={client}>
      <ChatPanel />
    </QueryClientProvider>,
  )
}

// Choisit l'assistant (une fois la liste chargée) puis tape le message.
async function choisirEtTaper(message: string) {
  const user = userEvent.setup()
  await screen.findByRole('option', { name: 'Coach .NET' })
  await user.selectOptions(screen.getByLabelText('Assistant'), 'Coach .NET')
  await user.type(screen.getByLabelText('Message'), message)
  return user
}

afterEach(() => vi.unstubAllGlobals())

describe('ChatPanel', () => {
  it('propose les assistants dans la liste déroulante', async () => {
    mockFetch(() => Promise.resolve(json(200, { reply: '' })))
    renderPanel()

    expect(await screen.findByRole('option', { name: 'Coach .NET' })).toBeInTheDocument()
    expect(screen.getByRole('option', { name: 'Support' })).toBeInTheDocument()
  })

  it('désactive Envoyer tant qu’aucun assistant n’est choisi ou que le message est vide', async () => {
    mockFetch(() => Promise.resolve(json(200, { reply: '' })))
    renderPanel()
    const user = userEvent.setup()
    const envoyer = screen.getByRole('button', { name: 'Envoyer' })

    await user.type(screen.getByLabelText('Message'), 'Bonjour')
    expect(envoyer).toBeDisabled() // pas d'assistant choisi

    await screen.findByRole('option', { name: 'Coach .NET' })
    await user.selectOptions(screen.getByLabelText('Assistant'), 'Coach .NET')
    await user.clear(screen.getByLabelText('Message'))
    expect(envoyer).toBeDisabled() // message vide

    await user.type(screen.getByLabelText('Message'), '   ')
    expect(envoyer).toBeDisabled() // que des espaces
  })

  it('envoie le message à l’assistant choisi et affiche la conversation', async () => {
    const fetchMock = mockFetch(() => Promise.resolve(json(200, { reply: 'Salut Thomas !' })))
    renderPanel()
    const user = await choisirEtTaper('Bonjour')

    await user.click(screen.getByRole('button', { name: 'Envoyer' }))

    expect(await screen.findByText('Assistant : Salut Thomas !')).toBeInTheDocument()
    expect(screen.getByText('Vous : Bonjour')).toBeInTheDocument()
    expect(screen.getByLabelText('Message')).toHaveValue('')

    const [url, init] = fetchMock.mock.calls.find(([u]) => u !== '/api/assistants')!
    expect(url).toBe('/api/assistants/a1/chat')
    expect(init?.method).toBe('POST')
    expect(init?.headers).toMatchObject({ 'Content-Type': 'application/json' })
    expect(JSON.parse(init?.body as string)).toEqual({ message: 'Bonjour' })
  })

  it('garde les messages précédents dans l’ordre', async () => {
    let n = 0
    mockFetch(() => Promise.resolve(json(200, { reply: `Réponse ${++n}` })))
    renderPanel()
    const user = await choisirEtTaper('Un')
    await user.click(screen.getByRole('button', { name: 'Envoyer' }))
    await screen.findByText('Assistant : Réponse 1')

    await user.type(screen.getByLabelText('Message'), 'Deux')
    await user.click(screen.getByRole('button', { name: 'Envoyer' }))
    await screen.findByText('Assistant : Réponse 2')

    const lignes = screen.getAllByRole('listitem').map((li) => li.textContent)
    expect(lignes).toEqual(['Vous : Un', 'Assistant : Réponse 1', 'Vous : Deux', 'Assistant : Réponse 2'])
  })

  it('affiche le message de l’utilisateur et un indicateur pendant que l’assistant réfléchit', async () => {
    mockFetch(() => new Promise(() => {})) // l'assistant ne répond jamais
    renderPanel()
    const user = await choisirEtTaper('Bonjour')

    await user.click(screen.getByRole('button', { name: 'Envoyer' }))

    expect(screen.getByText('Vous : Bonjour')).toBeInTheDocument()
    expect(screen.getByText('L’assistant réfléchit…')).toBeInTheDocument()
    expect(screen.getByRole('button', { name: 'Envoyer' })).toBeDisabled()
  })

  it('affiche une alerte si l’assistant ne répond pas', async () => {
    mockFetch(() => Promise.resolve(json(502, 'Bad Gateway')))
    renderPanel()
    const user = await choisirEtTaper('Bonjour')

    await user.click(screen.getByRole('button', { name: 'Envoyer' }))

    expect(await screen.findByRole('alert')).toHaveTextContent('L’assistant n’a pas pu répondre.')
  })
})
