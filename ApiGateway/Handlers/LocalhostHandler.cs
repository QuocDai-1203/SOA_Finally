public class LocalhostHandler : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var builder = new UriBuilder(request.RequestUri)
        {
            Host = "localhost"
        };
        request.RequestUri = builder.Uri;

        return await base.SendAsync(request, cancellationToken);
    }
}
