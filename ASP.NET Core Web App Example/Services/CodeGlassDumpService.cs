using CodeGlass.Public.Common.Models;
using CodeGlass.Public.Common.Models.Config;
using CodeGlass.Public.SDK.Embedded;
using System.Reflection;

namespace ASP.NET_Core_Web_App_Example.Services;

public class CodeGlassDumpService
{
    public ICodeGlassInitResult StartupResult { get; private set; }

    public CodeGlassDumpService()
    {
        CreateService();
    }

    private void CreateService()
    {
        var codeGlassOptions = new CodeGlassOptions()
        {
            StartupType = CodeGlassStartupTypes.AttachOrRestartWhenDebuggerPresent,
            OptimizationsOptions = CodeGlassOptimizationsOptions.Default,
            MemoryProfilingOptions = CodeGlassMemoryProfilingOptions.Disabled,
            HistoryOptions = CodeGlassHistoryOptions.Default,
            Filters = CodeGlassFilters.OnlyEntryAssembly,
            DumpFileOptions = new()
            {
                DefaultDumpFilePath = Path.GetDirectoryName(Assembly.GetEntryAssembly().Location) + "\\CodeGlassDumpFiles",
                ExceptionsToDumpOn = new List<Type>()
            },
            ExperimentalOptions = new()
            {
                EnableExperimentalMethodProfiling = true
            },
            ConfigurationFileOptions = CodeGlassConfigurationFileOptions.InCurrentDirectory
        };

        StartupResult = CodeGlassStarter.Initialize(codeGlassOptions);
    }

    /// <summary>
    /// Tries to make a dump file. When a file path is given, it will create it there.
    /// </summary>
    /// <param name="filePath">The path to the file that needs to be created.</param>
    /// <returns><see langword="true"/> if it succeeded in creating a dump file</returns>
    public CgResultCodes CreateDumpFile(string filePath = "")
    {
        if (!StartupResult.Success)
            return CgResultCodes.None;

        if(string.IsNullOrWhiteSpace(filePath))
            return StartupResult.CodeGlassCommunicator!.TryCreateAndWriteDumpfile();

        return StartupResult.CodeGlassCommunicator!.TryCreateAndWriteDumpfileToPath(filePath);
    }
}
