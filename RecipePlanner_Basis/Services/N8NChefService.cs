using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace RecipePlanner_Basis.Services
{
    public class N8NChefService
    {

        private const string WebhookUrl = "https://samerhaj.app.n8n.cloud/webhook-test/chef-samer";

        private readonly HttpClient _http;

        public N8NChefService()
        {
            _http = new HttpClient
            {
                Timeout = TimeSpan.FromSeconds(30)
            };
        }

        public async Task<string> StuurBerichtAsync(string gebruikersBericht, string sessieid = "")
        {
            var payload = new
            {
                message = gebruikersBericht,
                sessionId = string.IsNullOrEmpty(sessieid) ? Guid.NewGuid().ToString() : sessieid,
                agent = "chef-samer",
                timestamp = DateTime.UtcNow.ToString("O")
            };

            var json = JsonSerializer.Serialize(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _http.PostAsync(WebhookUrl, content);
            response.EnsureSuccessStatusCode();

            var responseJson = await response.Content.ReadAsStringAsync();

            using var doc = JsonDocument.Parse(responseJson);
            var root = doc.RootElement;

            if (root.TryGetProperty("output", out var output))
                return output.GetString() ?? "Geen antwoord ontvangen.";

            if (root.TryGetProperty("response", out var resp))
                return resp.GetString() ?? "Geen antwoord ontvangen.";

            if (root.TryGetProperty("text", out var text))
                return text.GetString() ?? "Geen antwoord ontvangen.";

            return responseJson;
        }
    }
}
