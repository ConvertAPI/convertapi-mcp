using ConvertApiDotNet.Model;

namespace CA.MCP.Core.Models
{
    /// <summary>
    /// Short description of one converter, as returned by the search tools. The full parameter list is left to
    /// get_conversion_parameters, so a search result stays small enough for an AI client's context.
    /// </summary>
    public class ConverterSummary
    {
        /// <summary>Source format to pass as fromFormat to get_conversion_parameters and convert.</summary>
        public string? FromFormat { get; set; }

        /// <summary>Destination format to pass as toFormat to get_conversion_parameters and convert.</summary>
        public string? ToFormat { get; set; }

        public string? Summary { get; set; }

        public string? Description { get; set; }

        /// <summary>File extensions the converter accepts.</summary>
        public List<string>? FromExtensions { get; set; }

        /// <summary>File extensions the converter returns.</summary>
        public List<string>? ToExtensions { get; set; }

        public static ConverterSummary From(ConverterDto converter) => new()
        {
            FromFormat = converter.SourceFormat,
            ToFormat = converter.DestinationFormat,
            Summary = converter.Summary,
            Description = converter.Description,
            FromExtensions = converter.SourceExtensions,
            ToExtensions = converter.DestinationExtensions
        };
    }
}
