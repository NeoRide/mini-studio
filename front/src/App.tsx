import { AssistantList } from './features/assistants/AssistantList'
import { CreateAssistantForm } from './features/assistants/CreateAssistantForm'
import { ChatPanel } from './features/chat/ChatPanel';

export default function App() {
  return (
    <main>
      <h1>Mini-Studio</h1>
      <CreateAssistantForm/>
      <AssistantList />
      <ChatPanel/>
    </main>
  )
}
