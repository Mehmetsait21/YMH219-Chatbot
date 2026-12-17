using System.Text.Json.Serialization;

namespace Chatbot
{
    // Sohbetteki tek mesaj. Rol: "system", "user" veya "assistant"
    public record Mesaj(
        [property: JsonPropertyName("role")] string Rol,
        [property: JsonPropertyName("content")] string Icerik);

    // Ollama /api/chat isteğinin gövdesi
    public class OllamaIstek
    {
        [JsonPropertyName("model")] public string Model { get; set; } = "";
        [JsonPropertyName("messages")] public List<Mesaj> Mesajlar { get; set; } = new();
        [JsonPropertyName("stream")] public bool Akis { get; set; } = false;
    }

    // Ollama /api/chat cevabı
    public class OllamaCevap
    {
        [JsonPropertyName("message")] public Mesaj? Yanit { get; set; }
        [JsonPropertyName("error")] public string? Hata { get; set; }
    }

    // Ollama /api/tags cevabı (yüklü modeller)
    public class ModelListesi
    {
        [JsonPropertyName("models")] public List<ModelBilgisi> Modeller { get; set; } = new();
    }

    public class ModelBilgisi
    {
        [JsonPropertyName("name")] public string Ad { get; set; } = "";
    }
}