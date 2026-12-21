namespace MiniStudio.Application;

// Port : l'Application dit « j'ai besoin de quelqu'un qui sait faire répondre un modèle »,
// sans savoir que c'est un service Python joint en HTTP. C'est l'Infrastructure qui l'implémente.
public interface IAgentClient
{
    Task<string> ChatAsync(string model, string message, CancellationToken ct);
}
