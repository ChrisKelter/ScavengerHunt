namespace Schnitzel;

public static class Util
{
    public static Uri GetUri(this HttpRequest request)
    {
        var uriBuilder = new UriBuilder
        {
            Scheme = request.Scheme,
            Host = request.Host.Host,
            Port = request.Host.Port.GetValueOrDefault(80),
        };
        return uriBuilder.Uri;
    }
}