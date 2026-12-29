namespace CA.MCP.Core.Models
{
    public class ConversionInfoResultList
    {
        public List<ConverterSummary>? Converters { get; set; }
        public string? ErrorMessage { get; set; }
        public bool IsSuccess => string.IsNullOrEmpty(ErrorMessage);
    }
}
