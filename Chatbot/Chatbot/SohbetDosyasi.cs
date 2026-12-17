using System.Text.Json;

namespace Chatbot
{
    // Sohbetin dosyaya kaydedilen hâli
    public class SohbetKaydi
    {
        public string Model { get; set; } = "";
        public string SistemTalimati { get; set; } = "";
        public DateTime KayitZamani { get; set; }
        public List<Mesaj> Mesajlar { get; set; } = new();
    }

    // Sohbet geçmişini JSON dosyasına yazar / dosyadan okur
    public static class SohbetDosyasi
    {
        private static readonly JsonSerializerOptions Ayarlar = new()
        {
            WriteIndented = true,
            // Türkçe karakterler dosyada okunaklı kalsın
            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        public static void Kaydet(string yol, SohbetKaydi kayit)
        {
            try
            {
                File.WriteAllText(yol, JsonSerializer.Serialize(kayit, Ayarlar));
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                throw new ChatHatasi("Sohbet dosyaya kaydedilemedi: " + ex.Message, ex);
            }
        }

        public static SohbetKaydi Yukle(string yol)
        {
            try
            {
                var kayit = JsonSerializer.Deserialize<SohbetKaydi>(File.ReadAllText(yol), Ayarlar)
                            ?? throw new ChatHatasi("Dosya boş.");

                // Bozuk/boş mesajlar ayıklanır
                kayit.Mesajlar = kayit.Mesajlar
                    .Where(m => m != null && !string.IsNullOrWhiteSpace(m.Icerik))
                    .ToList();

                if (kayit.Mesajlar.Count == 0)
                    throw new ChatHatasi("Dosyada sohbet bulunamadı.");

                return kayit;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                throw new ChatHatasi("Dosya okunamadı: " + ex.Message, ex);
            }
            catch (JsonException ex)
            {
                throw new ChatHatasi("Dosya geçerli bir sohbet kaydı değil.", ex);
            }
        }
    }
}