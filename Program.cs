using Amazon.Runtime;
using Amazon.S3;
using minio_poc;
using QuestPDF.Infrastructure;
using Scalar.AspNetCore;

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
        ForcePathStyle = true,
        HttpClientFactory = new HttpClientFactoryWithUntrustedSSL()
    };

    return new AmazonS3Client(credentials, config);
});

builder.Services.AddOpenApi();

var app = builder.Build();

app.MapOpenApi();

app.MapScalarApiReference(options =>
{
    options.WithTitle("Minio POC")
        .WithTheme(ScalarTheme.Kepler)
        .WithDefaultHttpClient(ScalarTarget.CSharp, ScalarClient.HttpClient);
});

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
