
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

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

var port = Environment.GetEnvironmentVariable("PORT") ?? "10000";
app.Run($"http://0.0.0.0:{port}");

record CvRequest(
    string Title,
    string Company,
    string FullTailoredCvMarkdown
);