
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

app.Run("http://localhost:5000");

record CvRequest(
    string Title,
    string Company,
    string FullTailoredCvMarkdown
);