namespace MiniStudio.Application;

public class ChatWithAssistantHandler(IAssistantRepository assistantRepository, IAgentClient agentClient)
{
    // Renvoie la réponse du modèle, ou null si l'assistant n'existe pas.
    public async Task<string?> HandleAsync(Guid assistantId, string message, CancellationToken ct)
    {
        var assistant = await assistantRepository.GetByIdAsync(assistantId, ct);
        if (assistant is null)
        {
            return null;
        }

        return await agentClient.ChatAsync(assistant.Model, message, ct);
    }
}