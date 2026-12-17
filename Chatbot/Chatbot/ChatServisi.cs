using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace Chatbot
{
    // Ollama ile sohbet mantığını kapsülleyen servis sınıfı
    public class ChatServisi
    {
        // Uygulama boyunca tek HttpClient kullanılır
        private static readonly HttpClient Http = new()
        {
            // İlk istekte model belleğe yüklenirken cevap uzun sürebilir
            Timeout = TimeSpan.FromMinutes(3)
        };

        // Konuşma geçmişi: bağlam bu liste sayesinde korunur
        private readonly List<Mesaj> gecmis = new();

        public string SunucuAdresi { get; set; } = "http://192.168.64.1:11434";
        public string Model { get; set; } = "gemma3:4b";
        public string SistemTalimati { get; set; } = "";

        // Dışarıya geçmiş sadece okunabilir olarak verilir
        public IReadOnlyList<Mesaj> Gecmis => gecmis;

        public async Task<string> GonderAsync(string metin, CancellationToken iptal = default)
        {
            if (string.IsNullOrWhiteSpace(metin))
                throw new ChatHatasi("Boş mesaj gönderilemez.");
            if (string.IsNullOrWhiteSpace(Model))
                throw new ChatHatasi("Lütfen bir model seçin.");

            var kullaniciMesaji = new Mesaj("user", metin.Trim());
            gecmis.Add(kullaniciMesaji);

            try
            {
                string yanit = await CevapAlAsync(iptal);
                gecmis.Add(new Mesaj("assistant", yanit));
                return yanit;
            }
            catch
            {
                // İstek başarısızsa kullanıcının mesajı geçmişten çıkarılır, bağlam bozulmaz
                gecmis.Remove(kullaniciMesaji);
                throw;
            }
        }

        public void GecmisiTemizle() => gecmis.Clear();

        public void GecmisiYukle(IEnumerable<Mesaj> mesajlar)
        {
            gecmis.Clear();
            gecmis.AddRange(mesajlar.Where(m => m.Rol is "user" or "assistant"));
        }
        // Sunucuda yüklü modellerin adlarını getirir (GET /api/tags)
        public async Task<List<string>> ModelleriGetirAsync(CancellationToken iptal = default)
        {
            // Model listesi hızlı gelmeli: 10 saniyede cevap yoksa vazgeçilir
            using var zamanAsimi = CancellationTokenSource.CreateLinkedTokenSource(iptal);
            zamanAsimi.CancelAfter(TimeSpan.FromSeconds(10));

            try
            {
                var veri = await Http.GetFromJsonAsync<ModelListesi>(AdresOlustur("api/tags"), zamanAsimi.Token);
                return veri?.Modeller.Select(m => m.Ad).OrderBy(ad => ad).ToList() ?? new List<string>();
            }
            catch (HttpRequestException ex)
            {
                throw new ChatHatasi("Ollama sunucusuna ulaşılamadı. Ollama'nın açık ve ağa açık olduğunu, adresin doğru olduğunu kontrol edin.", ex);
            }
            catch (OperationCanceledException ex) when (!iptal.IsCancellationRequested)
            {
                throw new ChatHatasi("Model listesi alınamadı (zaman aşımı).", ex);
            }
            catch (Exception ex) when (ex is JsonException or NotSupportedException)
            {
                throw new ChatHatasi("Sunucudan beklenmeyen bir cevap geldi.", ex);
            }
        }
        private async Task<string> CevapAlAsync(CancellationToken iptal)
        {
            var istek = new OllamaIstek { Model = Model, Mesajlar = IstekMesajlariniHazirla() };

            try
            {
                using var cevap = await Http.PostAsJsonAsync(AdresOlustur("api/chat"), istek, iptal);

                if (!cevap.IsSuccessStatusCode)
                    throw await SunucuHatasiAsync(cevap, iptal);

                var veri = await cevap.Content.ReadFromJsonAsync<OllamaCevap>(iptal);
                string? yanit = veri?.Yanit?.Icerik?.Trim();

                if (string.IsNullOrEmpty(yanit))
                    throw new ChatHatasi("Model boş bir cevap döndürdü.");

                return yanit;
            }
            catch (HttpRequestException ex)
            {
                throw new ChatHatasi("Ollama sunucusuna ulaşılamadı. Ollama'nın açık ve ağa açık olduğunu, adresin doğru olduğunu kontrol edin.", ex);
            }
            catch (TaskCanceledException ex) when (!iptal.IsCancellationRequested)
            {
                throw new ChatHatasi("Sunucu zamanında cevap vermedi (zaman aşımı).", ex);
            }
            catch (Exception ex) when (ex is JsonException or NotSupportedException)
            {
                throw new ChatHatasi("Sunucudan beklenmeyen bir cevap geldi.", ex);
            }
        }

        // Sistem talimatı (varsa) en başa, ardından tüm konuşma geçmişi eklenir
        private List<Mesaj> IstekMesajlariniHazirla()
        {
            var liste = new List<Mesaj>();
            if (!string.IsNullOrWhiteSpace(SistemTalimati))
                liste.Add(new Mesaj("system", SistemTalimati.Trim()));
            liste.AddRange(gecmis);
            return liste;
        }

        private Uri AdresOlustur(string yol)
        {
            string adres = SunucuAdresi.Trim().TrimEnd('/') + "/";
            if (!Uri.TryCreate(adres, UriKind.Absolute, out var taban) ||
                (taban.Scheme != Uri.UriSchemeHttp && taban.Scheme != Uri.UriSchemeHttps))
                throw new ChatHatasi("Sunucu adresi geçersiz. Örnek: http://192.168.64.1:11434");
            return new Uri(taban, yol);
        }

        private static async Task<ChatHatasi> SunucuHatasiAsync(HttpResponseMessage cevap, CancellationToken iptal)
        {
            string detay = "";
            try
            {
                var veri = await cevap.Content.ReadFromJsonAsync<OllamaCevap>(iptal);
                detay = veri?.Hata ?? "";
            }
            catch (Exception ex) when (ex is JsonException or NotSupportedException)
            {
                // Hata gövdesi JSON değilse detaysız devam edilir
            }

            if (cevap.StatusCode == HttpStatusCode.NotFound)
                return new ChatHatasi($"Model bulunamadı. Mac'te 'ollama pull <model>' ile indirin. {detay}");

            return new ChatHatasi($"Sunucu hata döndürdü ({(int)cevap.StatusCode}). {detay}");
        }
    }
}