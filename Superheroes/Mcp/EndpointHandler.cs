namespace Superheroes.Mcp;

internal class EndpointHandler(EndpointDataSource endpointDataSource, IServiceScopeFactory serviceScopeFactory) : HttpMessageHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var uri = request.RequestUri!;
        var endpoint = endpointDataSource.Endpoints
            .OfType<RouteEndpoint>()
            .Single(endpoint =>
                endpoint.RoutePattern.RawText == uri.AbsolutePath.Trim('/') &&
                endpoint.Metadata.GetMetadata<IHttpMethodMetadata>()?.HttpMethods.Contains(request.Method.Method) == true);

        await using var scope = serviceScopeFactory.CreateAsyncScope();

        var context = new DefaultHttpContext { RequestServices = scope.ServiceProvider, RequestAborted = cancellationToken };
        context.Request.Method = request.Method.Method;
        context.Request.Path = uri.AbsolutePath;
        context.Request.QueryString = new QueryString(uri.Query);
        context.Response.Body = new MemoryStream();
        context.Items[BattleMetrics.ChannelKey] = "mcp";
        context.SetEndpoint(endpoint);

        await endpoint.RequestDelegate!(context);

        context.Response.Body.Position = 0;

        var response = new HttpResponseMessage((HttpStatusCode)context.Response.StatusCode)
        {
            Content = new StreamContent(context.Response.Body),
            RequestMessage = request
        };

        if (context.Response.ContentType is { } contentType)
        {
            response.Content.Headers.ContentType = MediaTypeHeaderValue.Parse(contentType);
        }

        return response;
    }
}
