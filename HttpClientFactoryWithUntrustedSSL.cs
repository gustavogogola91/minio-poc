using Amazon.Runtime;

namespace minio_poc;

public class HttpClientFactoryWithUntrustedSSL : HttpClientFactory
{
    public override HttpClient CreateHttpClient(IClientConfig clientConfig)
    {
        var handler = new HttpClientHandler
        {
            ServerCertificateCustomValidationCallback = (request, cert, chain, errors) => true
        };
        
        return new HttpClient(handler);
    }
}