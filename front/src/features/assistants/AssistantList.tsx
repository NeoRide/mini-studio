import {useQuery} from '@tanstack/react-query'
import {listAssistants} from '../../api/assistants'

export function AssistantList() {
  const {data, isPending, isError} = useQuery({queryKey: ['assistants'], queryFn: listAssistants});
  if (isPending) {
    return <p>Chargement…</p>
  }
  if (isError) {
    return <p role="alert">Impossible de charger les assistants.</p>
  }

  if (data.length === 0) {
    return <p>Aucun assistant pour l’instant.</p>
  }
  return (
    <ul>
      {data.map((assistant) => (
        <li key={assistant.id}> {assistant.name} ({assistant.model})</li>
      ))}
    </ul>
  )
}
