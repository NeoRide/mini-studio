import { useMutation, useQueryClient } from '@tanstack/react-query'
import { useState, type SubmitEvent } from 'react'
import { createAssistant } from '../../api/assistants'

export function CreateAssistantForm() {
  const [name, setName] = useState('');
  const [model, setModel] = useState('qwen3.5');
  const queryClient = useQueryClient();
  const mutation = useMutation({
    mutationFn: createAssistant,
    onSuccess: async () => {
      await queryClient.invalidateQueries({queryKey: ['assistants']});
      setName('');
    }
  })

  function handleSubmit(e: SubmitEvent<HTMLFormElement>) {
    e.preventDefault();
    mutation.mutate({name: name, model: model});
  }

  return (
    <form onSubmit={handleSubmit}>
      <label>Nom <input value={name} onChange={(e) => setName(e.target.value)}/></label>
      <label>Modèle <input value={model} onChange={(e) => setModel(e.target.value)}/></label>
      <button type="submit" disabled={mutation.isPending}>Créer</button>
      {mutation.isError && <p role="alert">Impossible de créer l’assistant.</p>}
    </form>
  )
}
