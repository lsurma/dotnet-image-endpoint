using ImageEndpoint.Core;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ImageEndpoint.Host.Razor.Pages;

using ImageEndpoint.Core.Endpoint;

public class Blob : PageModel
{
    private readonly ImageEndpointHandler _endpointHandler;

    [FromRoute]
    public string Id { get; set; }

    public Blob(ImageEndpointHandler endpointHandler)
    {
        _endpointHandler = endpointHandler;
    }

    public Task<IActionResult> OnGetAsync()
    {
        return _endpointHandler.HandleRequestAsync(Id, HttpContext);
    }
}