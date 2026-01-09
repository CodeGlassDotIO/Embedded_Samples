using System.Diagnostics;
using ASP.NET_Core_Web_App_Example.Services;
using CodeGlass.Public.Common.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ASP.NET_Core_Web_App_Example.Pages;

[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
[IgnoreAntiforgeryToken]
public class ErrorModel : PageModel
{
    public string? RequestId { get; set; }

    public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);

    public bool DumpFileCreated { get; set; } = false;

    private readonly CodeGlassDumpService _codeGlassDumpService;

    public ErrorModel(CodeGlassDumpService codeGlassDumpService)
    {
        _codeGlassDumpService = codeGlassDumpService;
    }

    public void OnGet()
    {
        RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier;

        var result = _codeGlassDumpService.CreateDumpFile();

        DumpFileCreated = result == CgResultCodes.Ok;
    }
}
