using ASP.NET_Core_Web_App_Example.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ASP.NET_Core_Web_App_Example.Pages;

public class IndexModel : PageModel
{
    public List<string> StartupWarnings { get; set; } = new();
    public List<string> StartupErrors { get; set; } = new();

    private readonly CodeGlassDumpService _codeGlassDumpService;

    public IndexModel(CodeGlassDumpService codeGlassDumpService)
    {
        _codeGlassDumpService = codeGlassDumpService;
    }

    public void OnGet()
    {
        StartupWarnings = _codeGlassDumpService.StartupResult.Warnings.ToList();
        StartupErrors = _codeGlassDumpService.StartupResult.Errors.ToList();
    }
}
