using Amazon.Rekognition;
using Amazon.Rekognition.Model;
using SkiaSharp;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDefaultAWSOptions(builder.Configuration.GetAWSOptions());
builder.Services.AddAWSService<IAmazonRekognition>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


app.UseHttpsRedirection();

app.MapPost("/images/labels", async (IFormFile file, IAmazonRekognition client) =>
{
    var memStream = new MemoryStream();
    await file.CopyToAsync(memStream);
    
    var response = await client.DetectLabelsAsync(new DetectLabelsRequest
    {
        Image = new Amazon.Rekognition.Model.Image { Bytes = memStream },
        MinConfidence = 90
    });
    
    var labels = response.Labels.Select(l => new { l.Name, l.Confidence }).ToList();
    return Results.Ok(labels);
}).DisableAntiforgery();

app.MapPost("/images/moderate", async (IFormFile file, IAmazonRekognition client) =>
{
    var memStream = new MemoryStream();
    await file.CopyToAsync(memStream);
    
    var response = await client.DetectModerationLabelsAsync(new DetectModerationLabelsRequest
    {
        Image = new Amazon.Rekognition.Model.Image { Bytes = memStream },
        MinConfidence = 90
    });
    
    if (response.ModerationLabels.Count > 0)
    {
        var labels = response.ModerationLabels.Select(l => new { l.Name, l.Confidence }).ToList();
        return Results.Ok(new { Status = "unsafe", Labels = labels });
    }
    
    return Results.Ok(new { Status = "safe" });
}).DisableAntiforgery();

app.MapPost("/images/analyze-face", async (IFormFile file, IAmazonRekognition client) =>
{
    var memStream = new MemoryStream();
    await file.CopyToAsync(memStream);
    
    var response = await client.DetectFacesAsync(new DetectFacesRequest
    {
        Image = new Amazon.Rekognition.Model.Image { Bytes = memStream },
        Attributes = new List<string> { "ALL" }
    });
    
    if (response.FaceDetails.Count == 0)
        return Results.Ok(new { Message = "No faces detected" });
    
    var faces = response.FaceDetails.Select(face => new
    {
        AgeRange = $"{face.AgeRange.Low}-{face.AgeRange.High}",
        Gender = face.Gender.Value,
        Emotions = face.Emotions.OrderByDescending(e => e.Confidence).Take(3).Select(e => e.Type.Value),
        Smile = face.Smile.Value,
        Eyeglasses = face.Eyeglasses.Value,
        Beard = face.Beard.Value,
        Confidence = face.Confidence
    }).ToList();
    
    return Results.Ok(faces);
}).DisableAntiforgery();

app.MapPost("/images/blur-faces", async (IFormFile file, IAmazonRekognition client) =>
{
    var memStream = new MemoryStream();
    await file.CopyToAsync(memStream);
    
    var response = await client.DetectFacesAsync(new DetectFacesRequest
    {
        Image = new Amazon.Rekognition.Model.Image { Bytes = memStream }
    });
    
    if (response.FaceDetails.Count == 0)
        return Results.Ok(new { Message = "No faces detected" });
    
    memStream.Position = 0;
    using var bitmap = SKBitmap.Decode(memStream);
    using var canvas = new SKCanvas(bitmap);
    
    foreach (var face in response.FaceDetails)
    {
        var rect = new SKRect
        {
            Left = bitmap.Width * (face.BoundingBox.Left ?? 0),
            Top = bitmap.Height * (face.BoundingBox.Top ?? 0),
            Right = bitmap.Width * ((face.BoundingBox.Left ?? 0) + (face.BoundingBox.Width ?? 0)),
            Bottom = bitmap.Height * ((face.BoundingBox.Top ?? 0) + (face.BoundingBox.Height ?? 0))
        };
        
        using var paint = new SKPaint();
        paint.ImageFilter = SKImageFilter.CreateBlur(30, 30);
        canvas.SaveLayer(paint);
        canvas.DrawRect(rect, new SKPaint());
        canvas.Restore();
    }
    
    var outputStream = new MemoryStream();
    bitmap.Encode(outputStream, SKEncodedImageFormat.Jpeg, 90);
    outputStream.Position = 0;
    
    return Results.File(outputStream.ToArray(), "image/jpeg", "blurred.jpg");
}).DisableAntiforgery();

app.Run();