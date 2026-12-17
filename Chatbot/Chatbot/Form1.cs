namespace Chatbot
{
    public partial class Form1 : Form
    {
        private readonly ChatServisi servis = new();
        private CancellationTokenSource? iptalKaynagi;
        private readonly Font kalinYazi;

        public Form1()
        {
            InitializeComponent();
            kalinYazi = new Font(rtbSohbet.Font, FontStyle.Bold);

            // Olaylar burada baðlanýr (tasarýmcýda çift týklanmaz)
            btnGonder.Click += async (s, e) => await GonderAsync();
            btnIptal.Click += (s, e) => iptalKaynagi?.Cancel();
            btnTemizle.Click += BtnTemizle_Click;
            txtMesaj.KeyDown += TxtMesaj_KeyDown;
            btnModelleriYenile.Click += async (s, e) => await ModelleriYenileAsync(sessiz: false);
            Shown += async (s, e) => await ModelleriYenileAsync(sessiz: true);
            btnKaydet.Click += BtnKaydet_Click;
            btnYukle.Click += BtnYukle_Click;

            FormClosing += (s, e) => iptalKaynagi?.Cancel();

            BotMesajiEkle("Merhaba! Ben ders asistaný botuyum. Sorunu yaz ve Enter'a bas. (Shift+Enter: yeni satýr)");
        }

        private async void TxtMesaj_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && !e.Shift)
            {
                e.SuppressKeyPress = true;   // kutuya yeni satýr eklenmesin
                await GonderAsync();
            }
        }

        private async Task GonderAsync()
        {
            if (iptalKaynagi != null) return;   // önceki istek hâlâ sürüyor

            string metin = txtMesaj.Text.Trim();
            if (metin.Length == 0)
            {
                DurumYaz("Lütfen bir mesaj yazýn.");
                txtMesaj.Focus();
                return;
            }
            // Komut: "/temizle" yazýlýrsa geçmiþ onay sorulmadan temizlenir
            if (metin.Equals("/temizle", StringComparison.OrdinalIgnoreCase))
            {
                txtMesaj.Clear();
                servis.GecmisiTemizle();
                rtbSohbet.Clear();
                BotMesajiEkle("Geçmiþ temizlendi. Yeni bir sohbete baþlayabiliriz.");
                DurumYaz("Geçmiþ /temizle komutuyla temizlendi.");
                return;
            }




            // Arayüzdeki ayarlar servise aktarýlýr
            servis.SunucuAdresi = txtSunucu.Text;
            servis.Model = cmbModel.Text.Trim();
            servis.SistemTalimati = txtSistem.Text;

            KullaniciMesajiEkle(metin);
            txtMesaj.Clear();
            iptalKaynagi = new CancellationTokenSource();
            MesgulAyarla(true);
            var sure = System.Diagnostics.Stopwatch.StartNew();

            try
            {
                string yanit = await servis.GonderAsync(metin, iptalKaynagi.Token);
                BotMesajiEkle(MetinDuzenleyici.MarkdownTemizle(yanit));
                DurumYaz($"Cevap {sure.Elapsed.TotalSeconds:F1} sn'de geldi · Geçmiþte {servis.Gecmis.Count} mesaj var");
            }
            catch (ChatHatasi ex)
            {
                HataMesajiEkle(ex.Message);
                txtMesaj.Text = metin;   // kullanýcýnýn mesajý kaybolmasýn
                DurumYaz("Hata: " + ex.Message);
                MessageBox.Show(ex.Message, "Chatbot", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (OperationCanceledException)
            {
                if (IsDisposed) return;   // form kapanýrken iptal edildiyse
                HataMesajiEkle("Ýstek iptal edildi.");
                txtMesaj.Text = metin;
                DurumYaz("Ýstek iptal edildi.");
            }
            finally
            {
                iptalKaynagi.Dispose();
                iptalKaynagi = null;
                if (!IsDisposed)
                {
                    MesgulAyarla(false);
                    txtMesaj.Focus();
                }
            }
        }

        // Sunucudaki yüklü modelleri listeler (isteðe baðlý geliþtirme: model seçimi)
        private async Task ModelleriYenileAsync(bool sessiz)
        {
            if (iptalKaynagi != null) return;

            servis.SunucuAdresi = txtSunucu.Text;
            string secili = cmbModel.Text;
            btnModelleriYenile.Enabled = false;
            DurumYaz("Modeller alýnýyor...");

            try
            {
                var modeller = await servis.ModelleriGetirAsync();
                if (IsDisposed) return;

                cmbModel.Items.Clear();
                cmbModel.Items.AddRange(modeller.ToArray());

                if (modeller.Count == 0)
                {
                    DurumYaz("Sunucuda yüklü model yok. Mac'te 'ollama pull gemma3:4b' çalýþtýrýn.");
                    return;
                }

                cmbModel.Text = modeller.Contains(secili) ? secili : modeller[0];
                DurumYaz($"Baðlantý baþarýlý · {modeller.Count} model bulundu");
            }
            catch (ChatHatasi ex)
            {
                DurumYaz("Hata: " + ex.Message);
                if (!sessiz)
                    MessageBox.Show(ex.Message, "Chatbot", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                if (!IsDisposed) btnModelleriYenile.Enabled = true;
            }
        }

        private void BtnTemizle_Click(object? sender, EventArgs e)
        {
            var onay = MessageBox.Show("Konuþma geçmiþi silinsin mi? Bot önceki mesajlarý unutacak.",
                "Geçmiþi Temizle", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (onay != DialogResult.Yes) return;

            servis.GecmisiTemizle();
            rtbSohbet.Clear();
            DurumYaz("Geçmiþ temizlendi, yeni sohbet baþladý.");
        }
        // Ýsteðe baðlý geliþtirme: sohbeti JSON dosyasýna kaydetme
        private void BtnKaydet_Click(object? sender, EventArgs e)
        {
            if (servis.Gecmis.Count == 0)
            {
                DurumYaz("Kaydedilecek sohbet yok.");
                return;
            }

            using var dialog = new SaveFileDialog
            {
                Filter = "Sohbet dosyasý (*.json)|*.json",
                FileName = $"sohbet_{DateTime.Now:yyyyMMdd_HHmm}.json"
            };
            if (dialog.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                SohbetDosyasi.Kaydet(dialog.FileName, new SohbetKaydi
                {
                    Model = cmbModel.Text,
                    SistemTalimati = txtSistem.Text,
                    KayitZamani = DateTime.Now,
                    Mesajlar = servis.Gecmis.ToList()
                });
                DurumYaz($"Sohbet kaydedildi: {Path.GetFileName(dialog.FileName)}");
            }
            catch (ChatHatasi ex)
            {
                MessageBox.Show(ex.Message, "Chatbot", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        // Ýsteðe baðlý geliþtirme: kayýtlý sohbeti dosyadan okuma
        private void BtnYukle_Click(object? sender, EventArgs e)
        {
            using var dialog = new OpenFileDialog { Filter = "Sohbet dosyasý (*.json)|*.json" };
            if (dialog.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                var kayit = SohbetDosyasi.Yukle(dialog.FileName);
                servis.GecmisiYukle(kayit.Mesajlar);
                if (!string.IsNullOrEmpty(kayit.Model)) cmbModel.Text = kayit.Model;
                txtSistem.Text = kayit.SistemTalimati ?? "";

                rtbSohbet.Clear();
                foreach (var m in servis.Gecmis)
                {
                    if (m.Rol == "user") KullaniciMesajiEkle(m.Icerik);
                    else BotMesajiEkle(MetinDuzenleyici.MarkdownTemizle(m.Icerik));
                }
                DurumYaz($"Sohbet yüklendi · {servis.Gecmis.Count} mesaj · bot önceki konuþmayý hatýrlýyor");
            }
            catch (ChatHatasi ex)
            {
                MessageBox.Show(ex.Message, "Chatbot", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }




        private void KullaniciMesajiEkle(string metin) => SohbeteYaz("Sen", metin, Color.SteelBlue);
        private void BotMesajiEkle(string metin) => SohbeteYaz("Bot", metin, Color.SeaGreen);
        private void HataMesajiEkle(string metin) => SohbeteYaz("Sistem", metin, Color.Firebrick);

        // Mesajý gönderen adý renkli ve kalýn, içeriði normal yazý ile ekler
        private void SohbeteYaz(string kimden, string metin, Color renk)
        {
            rtbSohbet.SelectionStart = rtbSohbet.TextLength;
            rtbSohbet.SelectionLength = 0;
            rtbSohbet.SelectionColor = renk;
            rtbSohbet.SelectionFont = kalinYazi;
            rtbSohbet.AppendText($"{kimden} ({DateTime.Now:HH:mm}):{Environment.NewLine}");

            rtbSohbet.SelectionColor = rtbSohbet.ForeColor;
            rtbSohbet.SelectionFont = rtbSohbet.Font;
            rtbSohbet.AppendText(metin + Environment.NewLine + Environment.NewLine);
            rtbSohbet.ScrollToCaret();
        }

        private void MesgulAyarla(bool mesgul)
        {
            btnGonder.Enabled = !mesgul;
            btnIptal.Enabled = mesgul;
            prgBekleme.Visible = mesgul;
            txtSunucu.Enabled = !mesgul;
            cmbModel.Enabled = !mesgul;
            btnModelleriYenile.Enabled = !mesgul;
            txtSistem.Enabled = !mesgul;
            btnTemizle.Enabled = !mesgul;
            btnKaydet.Enabled = !mesgul;
            btnYukle.Enabled = !mesgul;
            if (mesgul) DurumYaz("Bot düþünüyor...");
        }

        private void DurumYaz(string metin) => lblDurum.Text = metin;
    }
}