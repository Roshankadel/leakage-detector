using Microsoft.Extensions.Configuration;
using MemoryLeakDetector;
using MemoryLeakDetector.Analyzers;
using MemoryLeakDetector.Interfaces;
using MemoryLeakDetector.Models;                        
using MemoryLeakDetector.Services;

// Load configuration from appsettings.json
var configuration = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: false)
    .AddJsonFile("appsettings.Local.json", optional: true) // Local overrides (not committed to Git)
    .AddEnvironmentVariables()
    .Build();

// Read API Keys from configuration (not hardcoded!)
var claudeApiKey = configuration["ApiKeys:Claude"] ?? "";
var chatGptApiKey = configuration["ApiKeys:ChatGPT"] ?? "";
var copilotApiKey = configuration["ApiKeys:Copilot"] ?? "";
var geminiApiKey = configuration["ApiKeys:Gemini"] ?? "";

var excelPath = configuration["Settings:ExcelOutputPath"] ?? "MemoryLeakReport.xlsx";

// Set to true to test Gemini API connection
bool testGeminiApi = false;

if (testGeminiApi)
{
    await TestGeminiApi.TestConnection(geminiApiKey);
    return;
}

Console.WriteLine("🔍 Memory Leak Detector Agent - Starting...\n");

try
{
    // Initialize analyzers
    var analyzers = new List<IMemoryLeakAnalyzer>
    {
        ///new ClaudeAnalyzer(claudeApiKey),
        // Uncomment the following lines when you have the API keys
        // new ChatGPTAnalyzer(chatGptApiKey),
        // new CopilotAnalyzer(copilotApiKey),
       new GeminiAnalyzer(geminiApiKey)
    };

    // Code samples to analyze
    var codeSamples = new List<CodeSample>
    {
        new CodeSample
        {
            Name = "FileReader.cs",
            Code = @"public class FileReader { public string ReadFile(string path) { var file = File.OpenRead(path); var reader = new StreamReader(file); return reader.ReadToEnd(); } }"
        },
        new CodeSample
        {
            Name = "EventListener.cs",
            Code = @"public class EventManager { public event EventHandler OnDataChanged; public void Subscribe(EventHandler handler) { OnDataChanged += handler; } }"
        },
        new CodeSample
        {
            Name = "DatabaseConnection.cs",
            Code = @"public class Database { private static List<SqlConnection> connections = new(); public void OpenConnection() { var conn = new SqlConnection(""connStr""); conn.Open(); connections.Add(conn); } }"
        }
    };

    // Create the detector service
    var detectorService = new MemoryLeakDetectorService(analyzers);

    // Analyze code samples with all analyzers
    var analysisResults = await detectorService.AnalyzeCodeSamplesAsync(codeSamples);

    // Generate Excel report
    detectorService.GenerateExcelReport(analysisResults, excelPath);

    Console.WriteLine("\n🎯 Agent completed successfully!");
}
catch (Exception ex)
{
    Console.WriteLine($"❌ Error: {ex.Message}");
}