import { useMutation, useQuery } from '@tanstack/react-query'
import { type SubmitEvent, useState } from 'react'
import { chatWithAssistant, listAssistants } from '../../api/assistants'

// Un message de la conversation. Équivalent d'un data class Kotlin.
type Message = {
  author: 'Vous' | 'Assistant' // union de chaînes : seules ces 2 valeurs sont acceptées (≈ enum)
  text: string
}

export function ChatPanel() {
  const {data = []} = useQuery({
    queryKey: ['assistants'],
    queryFn: listAssistants
  });

  const [messages, setMessages] = useState<Message[]>([]);
  const [assistantId, setAssistantId] = useState('');
  const [message, setMessage] = useState('');
  const mutation = useMutation({
    mutationFn: (text: string) => chatWithAssistant(assistantId, text),
    onSuccess: (reply: string) => {
      setMessages((prevState) => [...prevState, {author: 'Assistant', text: reply}]);
    }
  })

  function handleSubmit(e: SubmitEvent<HTMLFormElement>) {
    e.preventDefault();
    setMessages((prevState) => [...prevState, {author: 'Vous', text: message}]);
    setMessage('');
    mutation.mutate(message);
  }

  return (
    <section>
      <h2>Discuter</h2>
      <ul>
        {
          messages.map((msg, index) => (
            <li key={index}>{msg.author} : {msg.text}</li>
          ))
        }
      </ul>
      {
        mutation.isPending && <p>L’assistant réfléchit…</p>
      }
      {
        mutation.isError && <p role="alert">L’assistant n’a pas pu répondre.</p>
      }
      <form onSubmit={handleSubmit}>
        <label>Assistant
          <select value={assistantId} onChange={(e) => setAssistantId(e.target.value)}>
            <option value="">Choisir…</option>
            {
              data.map(assistant => (
                <option key={assistant.id} value={assistant.id}>{assistant.name}</option>
              ))
            }
          </select>
        </label>
        <label>Message <input value={message} onChange={(e) => setMessage(e.target.value)}/></label>
        <button type="submit"
                disabled={!assistantId || !message.trim() || mutation.isPending}>Envoyer
        </button>
      </form>
    </section>
  )
}
