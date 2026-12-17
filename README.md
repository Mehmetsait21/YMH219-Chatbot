# LLM ile Sohbet Botu (YMH219-Chatbot)

Yerel çalışan bir büyük dil modeline (LLM) bağlanarak kullanıcıyla sohbet eden Windows Forms
uygulaması. Mesajlar HttpClient ile POST isteği olarak gönderilir, konuşma geçmişi bir koleksiyonda
tutularak her istekte modele iletilir; böylece bot önceki mesajların bağlamını korur. Sohbet mantığı
`ChatServisi` sınıfında kapsüllenmiştir.

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi olarak geliştirilmiştir.

## Model Tercihi
**Yerel model: Ollama + `gemma3:4b`** (ücretsiz, internet ve API anahtarı gerektirmez).
- Bulut API kullanılmadığı için kaynak kodda veya depoda hiçbir gizli anahtar bulunmaz.
- Kullanılan uç noktalar: `POST /api/chat` (sohbet), `GET /api/tags` (yüklü modeller)

## Kullanılan Teknolojiler
- C# / .NET 9, Windows Forms
- `System.Net.Http.HttpClient` — POST/GET istekleri (`PostAsJsonAsync`, `GetFromJsonAsync`)
- `System.Text.Json` — JSON serileştirme/çözümleme (`JsonPropertyName`, record)
- async / await, `CancellationToken` — asenkron istek, iptal ve zaman aşımı
- `List<Mesaj>` — konuşma geçmişi (bağlam yönetimi)
- Ek NuGet paketi kullanılmamıştır

## Kurulum ve Çalıştırma
1. [Ollama](https://ollama.com/download)'yı kurun ve modeli indirin:
   `ollama pull gemma3:4b`
2. Depoyu klonlayın:
   `git clone https://github.com/Mehmetsait21/YMH219-Chatbot.git`
3. `Chatbot/Chatbot.sln` çözümünü Visual Studio ile açıp F5 ile çalıştırın.
4. **Sunucu** kutusuna Ollama adresini girin:
   - Ollama aynı bilgisayardaysa: `http://localhost:11434`
   - Bu projede uygulama UTM sanal makinesinde (Windows ARM), Ollama ise Mac'te çalıştırıldı.
     Bu durumda Ollama ayarlarından "Expose Ollama to the network" açılır ve adres olarak
     sanal makinenin ağ geçidi kullanılır: `http://192.168.64.1:11434` (varsayılan değer)
5. **Modelleri Yenile** ile bağlantıyı test edip modeli seçin.

## Özellikler
- Mesaj yazıp gönderme (Enter: gönder, Shift+Enter: yeni satır); cevaplar renkli sohbet görünümünde
- **Bağlam korunur:** tüm konuşma geçmişi her istekte modele gönderilir
- Asenkron istek: bekleme göstergesi, arayüz donmaz, **İptal** butonu
- **Sistem talimatı/rol** verme (varsayılan: C# ders asistanı)
- **Model seçimi:** sunucudaki yüklü modeller listelenir
- **Geçmişi temizleme:** buton (onaylı) veya `/temizle` komutu
- **Sohbeti kaydetme/yükleme** (JSON); yüklenen sohbetle bot kaldığı yerden devam eder
- Model cevaplarındaki Markdown işaretleri düz metne çevrilir
- Cevap süresi ve geçmişteki mesaj sayısı durum çubuğunda gösterilir
- **Hata yönetimi:** sunucuya ulaşılamaması, zaman aşımı, geçersiz adres, model bulunamaması,
  beklenmeyen JSON ve dosya hatalarında uygulama çökmeden anlaşılır mesaj gösterilir;
  başarısız istekte kullanıcının mesajı geçmişten çıkarılır ve kutuya geri yazılır

## Ekran Görüntüleri

### Bağlamın Korunması ve Asenkron İstek (Bot Düşünüyor)
![Bağlam testi](screenshots/1.png)

### Ders Asistanı Rolüyle Cevap
![Ders asistanı](screenshots/2.png)

### Sunucuya Ulaşılamadığında Hata Mesajı
![Hata mesajı](screenshots/3.png)

## Proje Yapısı
- `ChatServisi.cs` — Sohbet mantığı: POST isteği, konuşma geçmişi, sistem talimatı, model listesi, hata çevirisi
- `ChatModelleri.cs` — `Mesaj` (record) ve Ollama istek/cevap JSON sınıfları
- `ChatHatasi.cs` — Kullanıcıya gösterilecek hatalar için özel istisna sınıfı
- `SohbetDosyasi.cs` — Sohbetin JSON dosyasına kaydedilmesi/okunması
- `MetinDuzenleyici.cs` — Markdown işaretlerini düz metne çevirme
- `Form1.cs` — Arayüz olayları

## Bilinen Sınırlamalar / Geliştirme Notları
- Uygulamanın çalışması için Ollama'nın açık olması gerekir. İlk istekte model belleğe
  yüklendiği için cevap 10-30 saniye sürebilir.
- `gemma3:4b` küçük bir modeldir; zaman zaman yanlış bilgi verebilir (ör. testlerde interface'i
  "soyut sınıf" olarak tanımladı). Cevaplar doğrulanmadan kullanılmamalıdır.
- Cevaplar akış (streaming) olarak değil, tamamlanınca tek seferde gösterilir.
- Geçmiş uzadıkça her istek büyür ve modelin bağlam penceresi dolabilir; bu durumda geçmiş temizlenmelidir.
- Kod blokları renklendirilmeden düz metin olarak gösterilir.
- "Expose Ollama to the network" ayarı Ollama'yı yerel ağa açar; yalnızca güvenilir ağlarda kullanılmalıdır.
- Uygulama yasal ve eğitsel amaçla geliştirilmiştir.

## Geliştiren
- Ad Soyad: Mehmet Sait TAYŞİ
- Öğrenci No: 250541074
