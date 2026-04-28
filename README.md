# 🔍 Memory Leak Detector Agent

An AI-powered C# code analyzer that detects memory leaks using multiple AI providers (Claude, ChatGPT, Copilot, and Gemini). Generates detailed Excel reports with severity levels and suggested fixes.

## ✨ Features

- **Multi-AI Analysis** - Compare results from different AI models
- **Memory Leak Detection** - Identifies common memory issues in C# code
- **Excel Reports** - Color-coded severity reports with fix suggestions
- **Rate Limit Handling** - Built-in retry logic with exponential backoff
- **Secure Configuration** - API keys stored in local config (not committed)

## 📁 Project Structure

```
MemoryLeakDetector/
├── Analyzers/
│   ├── ClaudeAnalyzer.cs       # Anthropic Claude integration
│   ├── ChatGPTAnalyzer.cs      # OpenAI GPT-4 integration
│   ├── CopilotAnalyzer.cs      # GitHub Copilot integration
│   └── GeminiAnalyzer.cs       # Google Gemini integration
├── Interfaces/
│   └── IMemoryLeakAnalyzer.cs  # Common analyzer interface
├── Models/
│   ├── AnalysisResult.cs       # Analysis result model
│   └── CodeSample.cs           # Code sample model
├── Services/
│   ├── ExcelReportGenerator.cs # Excel report generation
│   └── MemoryLeakDetectorService.cs # Main orchestrator
├── Program.cs                  # Entry point
├── appsettings.json           # Configuration template
└── appsettings.Local.json     # Local config (ignored by Git)
```

## 🚀 Getting Started

### Prerequisites

- .NET 10 SDK
- Visual Studio 2022/2026 or VS Code
- API keys for desired AI providers

### Installation

1. **Clone the repository**
   ```bash
   git clone https://github.com/yourusername/MemoryLeakDetector.git
   cd MemoryLeakDetector
   ```

2. **Create your local configuration**
   
   Copy `appsettings.json` to `appsettings.Local.json` and add your API keys:
   ```json
   {
     "ApiKeys": {
       "Claude": "your-claude-api-key",
       "ChatGPT": "your-openai-api-key",
       "Copilot": "your-copilot-api-key",
       "Gemini": "your-gemini-api-key"
     },
     "Settings": {
       "ExcelOutputPath": "MemoryLeakReport.xlsx"
     }
   }
   ```

3. **Restore packages and run**
   ```bash
   dotnet restore
   dotnet run
   ```

## 🔧 Configuration

### API Keys

| Provider | Get API Key |
|----------|-------------|
| Claude | [Anthropic Console](https://console.anthropic.com/) |
| ChatGPT | [OpenAI Platform](https://platform.openai.com/api-keys) |
| Gemini | [Google AI Studio](https://makersuite.google.com/app/apikey) |
| Copilot | [GitHub Settings](https://github.com/settings/copilot) |

### Enabling Analyzers

In `Program.cs`, uncomment the analyzers you want to use:

```csharp
var analyzers = new List<IMemoryLeakAnalyzer>
{
    new ClaudeAnalyzer(claudeApiKey),
    new ChatGPTAnalyzer(chatGptApiKey),
    new CopilotAnalyzer(copilotApiKey),
    new GeminiAnalyzer(geminiApiKey)
};
```

## 📊 Sample Output

The tool generates an Excel report with:

| File Name | Analyzer | Severity | Issues Found | Details | Fix | Timestamp |
|-----------|----------|----------|--------------|---------|-----|-----------|
| FileReader.cs | Gemini | Critical | 2 | FileStream and StreamReader not disposed | Use 'using' statement | 2024-01-15 10:30:00 |
| EventManager.cs | Claude | Medium | 1 | Event handlers not unsubscribed | Implement IDisposable | 2024-01-15 10:30:05 |

### Severity Color Coding
- 🔴 **Critical** - Red background
- 🟠 **High** - Orange background
- 🟡 **Medium** - Yellow background
- ⚪ **Low** - No highlight

## 🛡️ Security

- API keys are stored in `appsettings.Local.json` which is **excluded from Git**
- Never commit `appsettings.Local.json` or any file containing API keys
- Use environment variables for CI/CD pipelines

## 📝 Adding Custom Code Samples

Modify the `codeSamples` list in `Program.cs`:

```csharp
var codeSamples = new List<CodeSample>
{
    new CodeSample
    {
        Name = "YourFile.cs",
        Code = @"// Your C# code here"
    }
};
```

## 🔄 Rate Limiting

The tool includes automatic retry logic for API rate limits:
- **5 retry attempts** with linear backoff
- **10-50 second delays** between retries
- **5 second delay** between API calls

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/amazing-feature`)
3. Commit your changes (`git commit -m 'Add amazing feature'`)
4. Push to the branch (`git push origin feature/amazing-feature`)
5. Open a Pull Request

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 🙏 Acknowledgments

- [ClosedXML](https://github.com/ClosedXML/ClosedXML) - Excel generation
- [Anthropic](https://www.anthropic.com/) - Claude AI
- [OpenAI](https://openai.com/) - GPT models
- [Google](https://ai.google.dev/) - Gemini AI
