using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ImageEndpoint.Core.Endpoint;

public class ImageEndpointHandler
{
    private readonly IImageConverterHandler _imageConverterHandler;

    public ImageEndpointHandler(IImageConverterHandler imageConverterHandler)
    {
        _imageConverterHandler = imageConverterHandler;
    }

    public async Task<IActionResult> HandleRequestAsync(string id, HttpContext httpContext)
    {
        try
        {
            var args = ImageUrlEncoding.ImageConversionArgsFromUrl(id, httpContext.Request.Query);
            var cancellationToken = httpContext.RequestAborted;

            // Check if user supports webp
            if (args.TargetFormat is null)
            {
                if (httpContext.Request.Headers.Accept.Any(x => x != null && x.Contains(ImageConverterConsts.ContentTypes.Avif)))
                {
                    args.SetTargetFormat(ImageConverterConsts.Formats.Avif);
                }
                else if (httpContext.Request.Headers.Accept.Any(x => x != null && x.Contains(ImageConverterConsts.ContentTypes.WebP)))
                {
                    args.SetTargetFormat(ImageConverterConsts.Formats.WebP);
                }
            }

            var result = await _imageConverterHandler.HandleAsync(args, cancellationToken);

            if (result is { Success: true, ImageResult: not null })
            {
                // Add cache headers 7 days
                httpContext.Response.Headers.Append("Cache-Control", "public, max-age=604800");
                return new FileStreamResult(result.ImageResult.Stream, ImageConversionArgs.ImageFileFormatToContentType(result.ImageResult.Format));
            }
            else
            {
                return new BadRequestObjectResult(result.Exception?.Message ?? "Unknown error");
            }
        }
        catch (Exception e)
        {
            return new BadRequestObjectResult(e.Message);
        }
    }
}
