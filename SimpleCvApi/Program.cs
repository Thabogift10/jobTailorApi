
using System.Net.Http.Json;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHttpClient();

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapPost("/api/save-cv", async (CvRequest req) =>
{
    Directory.CreateDirectory("SavedCVs");

    var fileName = $"{req.Company}_{req.Title}.md"
        .Replace(" ", "_")
        .Replace("/", "-");

    var filePath = Path.Combine("SavedCVs", fileName);
    await File.WriteAllTextAsync(filePath, req.FullTailoredCvMarkdown);

    return Results.Ok(new { savedFile = filePath });
});

app.MapPost("/api/chat", async (
    ChatRequest req,
    IHttpClientFactory httpClientFactory,
    IConfiguration configuration,
    CancellationToken cancellationToken) =>
{
    var webhookUrl = configuration["N8N_CHAT_WEBHOOK_URL"];
    if (string.IsNullOrWhiteSpace(webhookUrl))
    {
        return Results.Problem(
            "The n8n chat trigger is not configured. Set N8N_CHAT_WEBHOOK_URL.",
            statusCode: StatusCodes.Status503ServiceUnavailable);
    }

    if (!Uri.TryCreate(webhookUrl, UriKind.Absolute, out var webhookUri) ||
        (webhookUri.Scheme != Uri.UriSchemeHttp && webhookUri.Scheme != Uri.UriSchemeHttps))
    {
        return Results.Problem(
            "N8N_CHAT_WEBHOOK_URL must be an absolute HTTP or HTTPS URL.",
            statusCode: StatusCodes.Status500InternalServerError);
    }

    if (string.IsNullOrWhiteSpace(req.Message) || string.IsNullOrWhiteSpace(req.SessionId))
    {
        return Results.BadRequest(new { error = "Message and sessionId are required." });
    }

    using var response = await httpClientFactory.CreateClient().PostAsJsonAsync(
        webhookUri,
        new
        {
            action = "sendMessage",
            sessionId = req.SessionId,
            chatInput = req.Message
        },
        cancellationToken);

    var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);
    var contentType = response.Content.Headers.ContentType?.ToString() ?? "application/json";

    return Results.Content(
        responseBody,
        contentType,
        statusCode: (int)response.StatusCode);
});

var urls = builder.Configuration["urls"];
if (string.IsNullOrWhiteSpace(urls))
{
    var port = Environment.GetEnvironmentVariable("PORT") ?? "10000";
    urls = $"http://0.0.0.0:{port}";
}

app.Run(urls);

record ChatRequest(string SessionId, string Message);

record CvRequest(
    string Title,
    string Company,
    string FullTailoredCvMarkdown
);