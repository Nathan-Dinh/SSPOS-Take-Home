using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Options;
using SspQuickBooks.Presentation.Src.Setup.Config;
using SspQuickBooks.Presentation.Src.Utils;

namespace SspQuickBooks.Presentation.Src.Filters;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
internal sealed class XSspSignatureAttribute : TypeFilterAttribute<XSspSignatureFilter>;

internal sealed class XSspSignatureFilter(IOptions<SsposWebhookConfig> options) : IAsyncAuthorizationFilter
{
    private const string HeaderName = "X-SSP-Signature";
    public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        var request = context.HttpContext.Request;

        request.EnableBuffering();
        using var ms = new MemoryStream();
        await request.Body.CopyToAsync(ms);
        request.Body.Position = 0;

        var isValid = VerifySignature.VerifyXSSPSignature(
            ms.ToArray(),
            request.Headers[HeaderName],
            options.Value.Webhook
        );

        if (!isValid)
            context.Result = new UnauthorizedResult();
    }
}