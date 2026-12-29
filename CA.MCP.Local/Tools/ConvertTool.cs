using CA.MCP.Core.Infrastructure;
using CA.MCP.Core.Services;
using ModelContextProtocol.Server;
using System.ComponentModel;

/// <summary>
/// Provides methods for dynamic file format conversion using the ConvertAPI service, with a wide range of
/// conversion options.
/// </summary>
/// <remarks>The <see cref="ConvertTool"/> class enables developers to perform file format conversions. It supports
/// various formats and parameters, including options such as page size, orientation, quality, and more. Parameters are
/// passed to the ConvertAPI service as given; they are not validated locally.</remarks>
[McpServerToolType]
internal class ConvertTool
{

    [McpServerTool(Title = "Convert files", ReadOnly = false, Destructive = true), Description(@"Converts files with ConvertAPI and saves the results locally. Existing files with the same name in the output directory are overwritten.

RECOMMENDED WORKFLOW:
1. First, call 'get_conversion_parameters' to discover supported parameters for your specific fromFormat->toFormat conversion
2. Review the available parameters, their types, constraints, and descriptions
3. Then call this 'convert' tool with your chosen parameters

This tool supports the parameters returned by get_conversion_parameters, including PageSize, PageOrientation, File, StoreFile, Quality, etc. Parameters are sent to ConvertAPI as given, without a local check, so use only names and values that get_conversion_parameters lists.

REQUIRED PARAMETERS:
- fromFormat: Source format (e.g., 'docx', 'xlsx', 'jpg')
- toFormat: Target format (e.g., 'pdf', 'png', 'html')

EXAMPLE USAGE:
First check: get_conversion_parameters(fromFormat='pdf', toFormat='jpg')
Then convert: convert(fromFormat='pdf', toFormat='jpg', parameters={'PageRange':'1-3', 'ImageResolution':'300'})")]
    public async Task<string> Convert(
                [Description("From format (e.g., 'docx', 'xlsx', 'jpg')")] string fromFormat,
                [Description("To format (e.g., 'pdf', 'png', 'html')")] string toFormat,
                [Description("Conversion parameters")] Dictionary<string, string>? parameters = null,
                [Description("Files to convert")] Dictionary<string, string>? fileParameters = null,
                [Description("Specify directory where files to be converted will be stored")] string? outputDirectory = null)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(fromFormat))
                return Helpers.BuildErrorResponse("fromFormat is required (e.g., 'docx', 'xlsx', 'jpg').", "INVALID_ARGUMENT");
            if (string.IsNullOrWhiteSpace(toFormat))
                return Helpers.BuildErrorResponse("toFormat is required (e.g., 'pdf', 'png', 'html').", "INVALID_ARGUMENT");


            // Determine output directory from first file parameter if not specified
            string? firstFileDir = null;
            if (fileParameters != null)
            {
                foreach (var kv in fileParameters)
                {
                    if (!string.IsNullOrWhiteSpace(kv.Value) && File.Exists(kv.Value))
                    {
                        firstFileDir = Path.GetDirectoryName(kv.Value);
                        break;
                    }
                }
            }

            outputDirectory ??= Path.Combine(firstFileDir ?? Directory.GetCurrentDirectory(), "converted_output");

            var apiToken = Environment.GetEnvironmentVariable("CONVERTAPI_TOKEN")
                ?? throw new InvalidOperationException("ConvertAPI API token is not configured. Set the CONVERTAPI_TOKEN environment variable.");

            var convertService = new ConvertService(apiToken);
            var result = await convertService.ConvertAsync(
                fromFormat,
                toFormat,
                outputDirectory,
                parameters,
                fileParameters);

            // ConvertAsync already returns the JSON response (saved file paths or an error), so pass it through as one text result
            return result;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Conversion failed: {ex.Message}");
            return Helpers.BuildErrorResponse("Conversion operation failed", "OPERATION_FAILED", ex.Message);
        }
    }
}