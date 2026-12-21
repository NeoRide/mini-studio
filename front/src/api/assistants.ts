// Le contrat de l'API .NET, côté front. Équivalent du record AssistantResponse en C#.
export type Assistant = {
  id: string
  name: string
  model: string
  createdAt: string // JSON n'a pas de type date : la date arrive en texte ISO 8601
}

export async function listAssistants(): Promise<Assistant[]> {
  const response = await fetch('/api/assistants');
  if (!response.ok) {
    throw new Error("Failed to list assistants");
  }
  return response.json();
}

export type NewAssistant = {
  name: string
  model: string
}

export async function createAssistant(input: NewAssistant): Promise<{ id: string }> {
  const response = await fetch("/api/assistants", {method: 'POST',headers: {'Content-Type': 'application/json'}, body: JSON.stringify(input)});
  if (!response.ok) {
    throw new Error("Failed to createAssistant");
  }
  return await response.json();
}

export async function chatWithAssistant(assistantId: string, message: string): Promise<string> {
  const response = await fetch(`/api/assistants/${assistantId}/chat`, {method: 'POST',headers: {'Content-Type': 'application/json'}, body: JSON.stringify({message: message})});
  if (!response.ok) {
    throw new Error("Failed to communicate with service");
  }
  const body = await response.json();
  return body.reply;
}
