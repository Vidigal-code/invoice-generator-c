namespace InvoiceGenerator.Api.Api.Security;

/// <summary>Cabeçalhos de segurança para respostas da API (JSON e PDF).</summary>
public sealed class SecurityHeadersMiddleware(RequestDelegate next)
{
    private const string DocumentationPath = "/swagger";

    public Task InvokeAsync(HttpContext context)
    {
        var headers = context.Response.Headers;
        headers.XContentTypeOptions = "nosniff";
        headers.XFrameOptions = "DENY";
        headers["Referrer-Policy"] = "no-referrer";

        if (!context.Request.Path.StartsWithSegments(DocumentationPath))
        {
            headers.ContentSecurityPolicy = "default-src 'none'; frame-ancestors 'none'";
        }

        return next(context);
    }
}
