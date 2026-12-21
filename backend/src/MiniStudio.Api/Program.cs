using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MiniStudio.Application;
using MiniStudio.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddDbContext<MiniStudioDbContext>(o =>
    o.UseSqlite(builder.Configuration.GetConnectionString("MiniStudio")));
builder.Services.AddScoped<IAssistantRepository, EfAssistantRepository>();
builder.Services.AddScoped<CreateAssistantHandler>();
builder.Services.AddScoped<GetAssistantHandler>();
builder.Services.AddScoped<ListAssistantsHandler>();
builder.Services.AddScoped<ChatWithAssistantHandler>();
builder.Services.AddHttpClient<IAgentClient, AgentHttpClient>(client =>
    client.BaseAddress = new Uri(builder.Configuration["Agents:BaseUrl"] ??
                                 throw new InvalidOperationException("Config Agents:BaseUrl manquante")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapPost("/assistants", async (CreateAssistantRequest req, CreateAssistantHandler handler, CancellationToken ct) =>
{
    try
    {
        var id = await handler.HandleAsync(req.Name, req.Model, ct);
        return Results.Created($"/assistants/{id}", new { id });
    }
    catch (ArgumentException ex)
    {
        return Results.BadRequest(ex.Message);
    }
});
app.MapGet("/assistants/{id:guid}", async (Guid id, GetAssistantHandler handler, CancellationToken ct) =>
{
    var assistant = await handler.HandleAsync(id, ct);
    return assistant is null
        ? Results.NotFound()
        : Results.Ok(new AssistantResponse(assistant.Id, assistant.Name, assistant.Model, assistant.CreatedAt));
});

app.MapGet("/assistants", async (ListAssistantsHandler handler, CancellationToken ct) =>
{
    var assistants = await handler.HandleAsync(ct);
    return Results.Ok(assistants.Select(assistant =>
        new AssistantResponse(assistant.Id, assistant.Name, assistant.Model, assistant.CreatedAt)));
});

app.MapPost("/assistants/{id:guid}/chat",
    async (Guid id, ChatRequest req, ChatWithAssistantHandler handler, CancellationToken ct) =>
    {
        var reply = await handler.HandleAsync(id, req.Message, ct);
        return reply is null ? Results.NotFound() : Results.Ok(new { reply });
    });
app.Run();

record CreateAssistantRequest(string Name, string Model);

record ChatRequest(string Message);

record AssistantResponse(Guid Id, string Name, string Model, DateTime CreatedAt);