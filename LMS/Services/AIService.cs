using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace LMS.Services
{
    public class AIService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;

        public AIService(HttpClient httpClient, IConfiguration config)
        {
            _httpClient = httpClient;

            // Groq endpoint – 100% OpenAI-compatible JSON format.
            // To switch back to OpenAI, change to: https://api.openai.com/v1/
            _httpClient.BaseAddress = new Uri("https://api.groq.com/openai/v1/");

            _apiKey = config["AI_API_KEY"]; // Pulls from appsettings.json or secrets
        }


        // ---------------------------------------------------------------
        // NEW: Sends one turn of the AI tutor chat conversation
        // courseTitle + instructorName scope the AI to that course only.
        // history contains all prior messages so the AI has context.
        // ---------------------------------------------------------------
        public async Task<string> ChatTurnAsync(
            string courseTitle,
            string instructorName,
            List<ChatMessage> history)
        {
            var systemPrompt = $"You are a helpful AI tutor for the course '{courseTitle}' by {instructorName}. " +
                               "Help students understand concepts from this course. " +
                               "Be concise, friendly, and educational. Do not discuss unrelated topics.";

            // Build message list: system prompt first, then full conversation history
            var messages = new List<object>
            {
                new { role = "system", content = systemPrompt }
            };

            foreach (var turn in history)
                messages.Add(new { role = turn.Role, content = turn.Content });

            var requestBody = new
            {
                model = "llama-3.3-70b-versatile", // Groq model
                messages,
                temperature = 0.7
            };

            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", _apiKey);

            var response = await _httpClient.PostAsJsonAsync("chat/completions", requestBody);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"AI API Error: {error}");
            }

            var responseData = await response.Content.ReadFromJsonAsync<OpenAIResponse>();
            return responseData?.Choices?.FirstOrDefault()?.Message?.Content
                   ?? "Sorry, I could not generate a response.";
        }
    }

    // --- Data Transfer Objects ---

    // Represents one message turn in the chatbot conversation (in-memory only, not persisted)
    public class ChatMessage
    {
        public string Role { get; set; }    // "user" or "assistant"
        public string Content { get; set; }
    }

    public class OpenAIResponse
    {
        [JsonPropertyName("choices")] public List<Choice> Choices { get; set; }
    }

    public class Choice
    {
        [JsonPropertyName("message")] public Message Message { get; set; }
    }

    public class Message
    {
        [JsonPropertyName("content")] public string Content { get; set; }
    }
}