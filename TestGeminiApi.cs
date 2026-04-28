using MemoryLeakDetector.Analyzers;

namespace MemoryLeakDetector;

public class TestGeminiApi
{
    public static async Task TestConnection(string apiKey)
    {
        Console.WriteLine("🔍 Testing Gemini API Connection...\n");
        
        var analyzer = new GeminiAnalyzer(apiKey);
        
        Console.WriteLine("📋 Listing available models...");
        var models = await analyzer.ListAvailableModelsAsync();
        
        if (models.Count > 0)
        {
            Console.WriteLine($"✅ Found {models.Count} models:");
            foreach (var model in models)
            {
                Console.WriteLine($"  - {model}");
            }
        }
        else
        {
            Console.WriteLine("❌ No models found. Possible issues:");
            Console.WriteLine("  1. Invalid API key");
            Console.WriteLine("  2. Gemini API not enabled in Google Cloud Console");
            Console.WriteLine("  3. API key doesn't have proper permissions");
            Console.WriteLine("\n💡 To fix:");
            Console.WriteLine("  1. Go to https://makersuite.google.com/app/apikey");
            Console.WriteLine("  2. Create a new API key");
            Console.WriteLine("  3. Enable the Generative Language API");
        }
    }
}
