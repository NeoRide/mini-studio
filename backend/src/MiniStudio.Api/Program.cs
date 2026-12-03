using MiniStudio.Application;
using MiniStudio.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddSingleton<IAssistantRepository, InMemoryAssistantRepository>();
builder.Services.AddScoped<CreateAssistantHandler>();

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
app.Run();
record CreateAssistantRequest(string Name, string Model);
