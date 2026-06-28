using System;
using System.Net.Http;
using System.Threading.Tasks;
using LangChain.Providers;
using LangChain.Providers.Groq;

class Program
{
    static async Task Main()
    {
        var apiKey = Environment.GetEnvironmentVariable("GROQ_API_KEY");
        if (string.IsNullOrWhiteSpace(apiKey))
        {
            Console.WriteLine("Missing GROQ_API_KEY environment variable.");
            return;
        }

        var modelName = "llama-3.1-8b-instant"; //TODO: Make sure the model is not decommissioned. Check https://docs.groq.ai/docs/models for the latest models.

        using var httpClient = new HttpClient();

        // GroqClient requires: apiKey, model, httpClient
        var client = new GroqClient(apiKey, modelName, httpClient);

        // Provider wraps the client
        var provider = new GroqProvider(client);

        // GroqChatModel requires provider + id (use model name as id)
        var chatModel = new GroqChatModel(provider, modelName);

        var prompt = "Give me a 5-bullet beginner checklist for building a C# app with AI tools.";

        // GenerateAsync is the ONLY supported call in your version
        var response = chatModel.GenerateAsync(prompt);

        Console.WriteLine("\n=== Groq Response ===\n");
        Console.WriteLine(response.GetAwaiter().GetResult());
    }
}
