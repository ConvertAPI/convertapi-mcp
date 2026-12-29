# ConvertAPI MCP Server

> Our hosted MCP server is available at https://mcp.convertapi.io - read more about it in the [Hosted MCP section below](#prefer-a-hosted-mcp-no-setup-required).

A [Model Context Protocol (MCP)](https://modelcontextprotocol.io) server that provides AI assistants with powerful file format conversion capabilities through the [ConvertAPI](https://www.convertapi.com/) service. Convert documents, images, spreadsheets, presentations, and more between 200+ file formats, with parameter details taken from the ConvertAPI converter catalog.

## Features

- 🔄 **Universal File Conversion** - Convert between 200+ file formats (PDF, DOCX, XLSX, JPG, PNG, HTML, and more)
- ✅ **Parameter Discovery** - Look up the types, allowed values and descriptions of the parameters each conversion supports
- 🎯 **Comprehensive Parameters** - Supports all ConvertAPI parameters including PageSize, PageOrientation, Quality, StoreFile, etc.
- 🤖 **AI-Ready** - Seamlessly integrates with Claude Desktop, Cline, and other MCP-compatible AI assistants
- 📦 **Local** - Supports local file operations

## Installation

### Prerequisites

- .NET 10 SDK or later
- A ConvertAPI account and API Token ([Get one free](https://www.convertapi.com/a/authentication))

### Configuration

1. Clone the repository:

   ```bash
   git clone https://github.com/ConvertAPI/convertapi-mcp
   cd convertapi-mcp
   ```

2. Set your ConvertAPI API token as an environment variable:

   **Windows (PowerShell):**

   ```powershell
   $env:CONVERTAPI_TOKEN = "your_api_token_here"
   $env:CONVERTAPI_BASE_URI = "https://v2.convertapi.com"
   ```

   **Linux/macOS:**

   ```bash
   export CONVERTAPI_TOKEN="your_api_token_here"
   export CONVERTAPI_BASE_URI="https://v2.convertapi.com"
   ```

   `CONVERTAPI_BASE_URI` is optional and defaults to `https://v2.convertapi.com`.

3. Build the project:

   ```bash
   dotnet build
   ```

The server runs on your machine or infrastructure, but it still sends the files you convert to the ConvertAPI service at `CONVERTAPI_BASE_URI` (default `https://v2.convertapi.com`), where the conversion happens.

To get a single-file executable, publish for your platform, for example `dotnet publish CA.MCP.Local -r osx-arm64` (or `win-x64`, `linux-x64`).

## Usage

Start the local server from the repository folder:

```bash
dotnet run --project CA.MCP.Local
```

It talks MCP over stdin and stdout, so usually your MCP client starts it for you with the configuration below.

## Integration with AI Assistants

### Claude Desktop Configuration

Add to your `claude_desktop_config.json`:

```json
{
  "mcpServers": {
    "convertapi": {
      "command": "dotnet",
      "args": [
        "run",
        "--project",
        "C:\\Path\\To\\CA.MCP.Local\\CA.MCP.Local.csproj",
        "--no-build"
      ],
      "env": {
        "CONVERTAPI_TOKEN": "your_api_token_here",
        "CONVERTAPI_BASE_URI": "https://v2.convertapi.com"
      }
    }
  }
}
```


### Cline (VSCode Extension)

Add to your MCP settings in Cline:

```json
{
  "convertapi": {
    "command": "dotnet",
    "args": [
      "run",
      "--project",
      "/path/to/CA.MCP.Local",
      "--no-build"
    ],
    "env": {
      "CONVERTAPI_TOKEN": "your_api_token_here",
      "CONVERTAPI_BASE_URI": "https://v2.convertapi.com"
    }
  }
}
```

## Prefer a Hosted MCP? (No Setup Required)

If you do not want to install .NET or run your own server, you can use the **hosted ConvertAPI MCP** instead.

**Hosted endpoint:**

https://mcp.convertapi.io

Point your MCP client at the hosted endpoint. It uses OAuth, so the first time you connect your client opens a browser window where you sign in with your ConvertAPI account. You don't need to copy a token.

### Example (Claude Code, `.mcp.json`)

```json
{
  "mcpServers": {
    "convertapi": {
      "type": "http",
      "url": "https://mcp.convertapi.io"
    }
  }
}
```

In Claude Desktop, you can also add it under Settings → Connectors → Add custom connector with the same URL.

If your client doesn't support OAuth, send your ConvertAPI API token in a header instead: `Authorization: Bearer <your ConvertAPI API token>`.

That’s it. Your AI agent can immediately start converting documents across 200+ formats using structured MCP tool calls.

If you need full control, private networking, or custom deployment, use the self-hosted setup above.

## Available Tools

This section describes the local server in this repository. The Claude Code plugin and the Gemini extension connect to the hosted server instead, which cannot read or write files on your machine. Its `convert` tool may take different inputs; your client shows the exact parameters once you are connected.

### `search_converters`

Finds converters whose metadata matches the search terms. Returns a short entry per converter (`fromFormat`, `toFormat`, summary, description and file extensions), without parameters.

**Parameters:**
- `terms` (required) - List of search terms, e.g. `["watermark", "pdf"]`

### `get_converters_by_tags`

Lists the converters that have all of the given tags, in the same short form as `search_converters`.

**Parameters:**
- `tags` (required) - List of tags, e.g. `["pdf"]`

### `get_conversion_parameters`

Returns the parameters a conversion supports, with their types, allowed values and descriptions. Call it before `convert`.

**Parameters:**
- `fromFormat` (required) - Source format (e.g., "docx", "xlsx", "jpg")
- `toFormat` (required) - Target format (e.g., "pdf", "png", "html")

### `convert`

Converts local files between formats and saves the results on your machine. Existing files with the same name in the output directory are overwritten.

**Parameters:**
- `fromFormat` (required) - Source format (e.g., "docx", "xlsx", "jpg")
- `toFormat` (required) - Target format (e.g., "pdf", "png", "html")
- `parameters` (optional) - Conversion parameters as key-value pairs
- `fileParameters` (optional) - Local files to convert, by parameter name, e.g. `{"File": "C:\\Documents\\report.docx"}`
- `outputDirectory` (optional) - Directory to save converted files. Defaults to a `converted_output` folder next to the first input file

**Example Usage in AI Assistant:**

Convert this Word document to PDF:
- From: docx
- To: pdf
- File: C:\Documents\report.docx
- Parameters: PageSize=A4, PageOrientation=portrait

## Supported Conversions

ConvertAPI supports 200+ file formats across multiple categories:

- **Documents**: PDF, DOCX, DOC, RTF, TXT, ODT, PAGES
- **Spreadsheets**: XLSX, XLS, CSV, ODS, NUMBERS
- **Presentations**: PPTX, PPT, ODP, KEY
- **Images**: JPG, PNG, GIF, BMP, TIFF, SVG, WEBP, ICO
- **Web**: HTML, MHTML, MHT
- **eBooks**: EPUB, MOBI, AZW3
- **Archives**: ZIP, RAR, 7Z
- And many more...

## Common Conversion Parameters

Depending on the conversion type, you can use parameters such as:

- **PDF Options**: `PageSize`, `PageOrientation`, `MarginTop`, `MarginBottom`, `MarginLeft`, `MarginRight`
- **Image Options**: `Quality`, `ImageWidth`, `ImageHeight`, `ScaleImage`, `ScaleProportions`
- **General**: `StoreFile`, `FileName`, `Timeout`

The local server passes parameters to ConvertAPI as given. Use `get_conversion_parameters` to see which names and values a conversion accepts.

## Claude Code Plugin

In addition to a self-hosted MCP server, this repository provides a Claude Code plugin that connects Claude to ConvertAPI via MCP.

### What it enables
- Convert files between different formats directly from Claude
- Automate document and image processing, extraction, and transformations

### Example usage
- "Convert this PDF to DOCX"
- "Merge these PDF files and apply a [Draft] watermark"
- "Redact sensitive financial information on this PDF"
- "Make this PDF print-ready with bleed and cropmarks"

### Setup

In Claude Code, run:

```text
/plugin marketplace add ConvertAPI/convertapi-mcp
/plugin install convertapi@convertapi
```

Then open `/mcp`, choose `plugin:convertapi:convertapi` and sign in with your ConvertAPI account (OAuth).


## Privacy

Both the local and the hosted server send the files you convert to ConvertAPI, where the conversion happens. See the [ConvertAPI Privacy Policy](https://www.convertapi.com/privacy-policy) for how your data is handled.

## Contributing

Contributions are welcome! Please feel free to submit a Pull Request.

## License

This project is licensed under the MIT License - see the LICENSE file for details.

## Resources

- [ConvertAPI Documentation](https://www.convertapi.com/docs)
- [Model Context Protocol Specification](https://modelcontextprotocol.io)
- [ConvertAPI .NET SDK](https://github.com/ConvertAPI/convertapi-library-dotnet)

## Acknowledgments

- Built with the [MCP C# SDK](https://github.com/modelcontextprotocol/csharp-sdk)
- Powered by [ConvertAPI](https://www.convertapi.com/)

## Support

For issues and questions:
- ConvertAPI support: [support@convertapi.com](mailto:support@convertapi.com)
- GitHub Issues: [Report an issue](https://github.com/ConvertAPI/convertapi-mcp/issues)
