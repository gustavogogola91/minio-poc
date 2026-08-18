using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using Amazon.S3;
using Amazon.S3.Model;
using Microsoft.AspNetCore.Mvc;
using minio_poc.Dtos;

namespace minio_poc.Controllers;

[ApiController]
[Route(("api/relatorio"))]
public class FileController(IAmazonS3 s3Client) : ControllerBase
{
    private readonly string _bucketName = "relatorios-protegidos";

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] DadosRelatorio dados)
    {
        var bucketExists = await Amazon.S3.Util.AmazonS3Util.DoesS3BucketExistV2Async(s3Client, _bucketName);

        if (!bucketExists)
        {
            await s3Client.PutBucketAsync(new PutBucketRequest { BucketName = _bucketName });
        }

        var pdfBytes = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4.Portrait());
                page.Margin(2, Unit.Centimetre);
                page.PageColor(Colors.White);
                page.DefaultTextStyle(style => style.FontSize(16));

                page.Header()
                    .Text($"Relatório: {dados.Titulo}")
                    .SemiBold()
                    .FontSize(20);

                page.Content()
                    .PaddingVertical(1, Unit.Centimetre)
                    .Text(dados.Conteudo);

                page.Footer()
                    .AlignCenter()
                    .Text(x =>
                    {
                        x.Span("Página: ");
                        x.CurrentPageNumber();
                    });
            });
        }).GeneratePdf();

        var fileId = $"{Guid.NewGuid()}.pdf";
        using var stream = new MemoryStream(pdfBytes);

        var putRequest = new PutObjectRequest
        {
            BucketName = _bucketName,
            Key = fileId,
            InputStream = stream,
            ContentType = "application/pdf",
            ServerSideEncryptionMethod = ServerSideEncryptionMethod.AES256
        };

        await s3Client.PutObjectAsync(putRequest);

        return Ok(new { message = "PDF gerado e salvo no S3", fileId = fileId });
    }

    [HttpGet("{fileId}/link")]
    public async Task<IActionResult> GetLink([FromRoute] string fileId)
    {
        var request = new GetPreSignedUrlRequest
        {
            BucketName = _bucketName,
            Key = fileId,
            Verb = HttpVerb.GET,
            Expires = DateTime.UtcNow.AddMinutes(5),
        };

        var tempUrl = await s3Client.GetPreSignedURLAsync(request);

        return Ok(new
        {
            arquivo = fileId,
            linkDownload = tempUrl,
            expiresIn = "5 minutos"
        });
    }
}