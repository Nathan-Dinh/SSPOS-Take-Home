using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Options;
using SSPPOS_Task_D.Presentation.Src.Setup.Config;
using SSPPOS_Task_D.Presentation.Src.Utils;

namespace SSPPOS_Task_D.Presentation.Src.Filters;

// Can be attached on a class for method
[AttributeUsage(AttributeTargets.Method)]
internal sealed class XSspSignatureAttribute : TypeFilterAttribute<XSspSignatureFilter>;
internal sealed class XSspSignatureFilter(IOptions<SsposWebhookConfig> options) : IAsyncAuthorizationFilter
{
    private const string HeaderName = "X-SSP-Signature";
    public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        var request = context.HttpContext.Request;

        request.EnableBuffering();

        // Auto cleanups
        using var ms = new MemoryStream();
        await request.Body.CopyToAsync(ms);
        request.Body.Position = 0;

        var isValid = SignatureUtils.VerifyXSspSignature(
            ms.ToArray(),
            request.Headers[HeaderName],
            options.Value.Webhook
        );

        if (!isValid) context.Result = new UnauthorizedResult();
    }
}