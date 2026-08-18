using Amazon.Runtime;
using Amazon.S3;
using QuestPDF.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

QuestPDF.Settings.License = LicenseType.Community;

builder.Services.AddControllers();

builder.Services.AddSingleton<IAmazonS3>(_ =>
{
    // No casa essas informações viriam do IConfiguration
    var credentials = new BasicAWSCredentials("minioadmin", "minioadmin");

    var config = new AmazonS3Config
    {
        ServiceURL = "https://localhost:9000",
        ForcePathStyle = true
    };

    return new AmazonS3Client(credentials, config);
});

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
