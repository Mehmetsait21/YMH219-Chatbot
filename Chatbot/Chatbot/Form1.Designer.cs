using System.Windows.Forms;

namespace Chatbot
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblSunucu = new Label();
            txtSunucu = new TextBox();
            lblModel = new Label();
            cmbModel = new ComboBox();
            btnModelleriYenile = new Button();
            lblSistem = new Label();
            txtSistem = new TextBox();
            rtbSohbet = new RichTextBox();
            txtMesaj = new TextBox();
            btnGonder = new Button();
            btnIptal = new Button();
            prgBekleme = new ProgressBar();
            btnTemizle = new Button();
            btnKaydet = new Button();
            btnYukle = new Button();
            statusStrip1 = new StatusStrip();
            lblDurum = new ToolStripStatusLabel();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // lblSunucu
            // 
            lblSunucu.AutoSize = true;
            lblSunucu.Location = new Point(12, 15);
            lblSunucu.Name = "lblSunucu";
            lblSunucu.Text = "Sunucu:";
            // 
            // txtSunucu
            // 
            txtSunucu.Location = new Point(100, 12);
            txtSunucu.Name = "txtSunucu";
            txtSunucu.Size = new Size(250, 23);
            txtSunucu.TabIndex = 0;
            txtSunucu.Text = "http://192.168.64.1:11434";
            // 
            // lblModel
            // 
            lblModel.AutoSize = true;
            lblModel.Location = new Point(370, 15);
            lblModel.Name = "lblModel";
            lblModel.Text = "Model:";
            // 
            // cmbModel
            // 
            cmbModel.Location = new Point(425, 12);
            cmbModel.Name = "cmbModel";
            cmbModel.Size = new Size(200, 23);
            cmbModel.TabIndex = 1;
            cmbModel.Text = "gemma3:4b";
            // 
            // btnModelleriYenile
            // 
            btnModelleriYenile.Location = new Point(635, 11);
            btnModelleriYenile.Name = "btnModelleriYenile";
            btnModelleriYenile.Size = new Size(140, 25);
            btnModelleriYenile.TabIndex = 2;
            btnModelleriYenile.Text = "Modelleri Yenile";
            btnModelleriYenile.UseVisualStyleBackColor = true;
            // 
            // lblSistem
            // 
            lblSistem.AutoSize = true;
            lblSistem.Location = new Point(12, 48);
            lblSistem.Name = "lblSistem";
            lblSistem.Text = "Sistem rolü:";
            // 
            // txtSistem
            // 
            txtSistem.Location = new Point(100, 45);
            txtSistem.Name = "txtSistem";
            txtSistem.Size = new Size(768, 23);
            txtSistem.TabIndex = 3;
            txtSistem.Text = "Sen Nesne Tabanlı Programlama (C#) dersi için yardımsever bir ders asistanısın. Kısa, anlaşılır ve Türkçe cevap ver.";

            // 
            // rtbSohbet
            // 
            rtbSohbet.BackColor = Color.White;
            rtbSohbet.Font = new Font("Segoe UI", 10F);
            rtbSohbet.Location = new Point(12, 80);
            rtbSohbet.Name = "rtbSohbet";
            rtbSohbet.ReadOnly = true;
            rtbSohbet.Size = new Size(856, 380);
            rtbSohbet.TabIndex = 10;
            rtbSohbet.TabStop = false;
            rtbSohbet.Text = "";
            // 
            // txtMesaj
            // 
            txtMesaj.Font = new Font("Segoe UI", 10F);
            txtMesaj.Location = new Point(12, 470);
            txtMesaj.Multiline = true;
            txtMesaj.Name = "txtMesaj";
            txtMesaj.ScrollBars = ScrollBars.Vertical;
            txtMesaj.Size = new Size(680, 60);
            txtMesaj.TabIndex = 4;
            // 
            // btnGonder
            // 
            btnGonder.Location = new Point(700, 470);
            btnGonder.Name = "btnGonder";
            btnGonder.Size = new Size(168, 30);
            btnGonder.TabIndex = 5;
            btnGonder.Text = "Gönder (Enter)";
            btnGonder.UseVisualStyleBackColor = true;
            // 
            // btnIptal
            // 
            btnIptal.Enabled = false;
            btnIptal.Location = new Point(700, 503);
            btnIptal.Name = "btnIptal";
            btnIptal.Size = new Size(168, 27);
            btnIptal.TabIndex = 6;
            btnIptal.Text = "İptal";
            btnIptal.UseVisualStyleBackColor = true;
            // 
            // prgBekleme
            // 
            prgBekleme.Location = new Point(12, 538);
            prgBekleme.MarqueeAnimationSpeed = 30;
            prgBekleme.Name = "prgBekleme";
            prgBekleme.Size = new Size(856, 10);
            prgBekleme.Style = ProgressBarStyle.Marquee;
            prgBekleme.Visible = false;
            // 
            // btnTemizle
            // 
            btnTemizle.Location = new Point(12, 556);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(140, 28);
            btnTemizle.TabIndex = 7;
            btnTemizle.Text = "Geçmişi Temizle";
            btnTemizle.UseVisualStyleBackColor = true;
            // 
            // btnKaydet
            // 
            btnKaydet.Location = new Point(160, 556);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(140, 28);
            btnKaydet.TabIndex = 8;
            btnKaydet.Text = "Sohbeti Kaydet";
            btnKaydet.UseVisualStyleBackColor = true;
            // 
            // btnYukle
            // 
            btnYukle.Location = new Point(308, 556);
            btnYukle.Name = "btnYukle";
            btnYukle.Size = new Size(140, 28);
            btnYukle.TabIndex = 9;
            btnYukle.Text = "Sohbet Yükle";
            btnYukle.UseVisualStyleBackColor = true;
            // 
            // statusStrip1
            // 
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblDurum });
            statusStrip1.Location = new Point(0, 593);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(880, 22);
            statusStrip1.SizingGrip = false;
            // 
            // lblDurum
            // 
            lblDurum.Name = "lblDurum";
            lblDurum.Text = "Hazır";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(880, 615);
            Controls.Add(lblSunucu);
            Controls.Add(txtSunucu);
            Controls.Add(lblModel);
            Controls.Add(cmbModel);
            Controls.Add(btnModelleriYenile);
            Controls.Add(lblSistem);
            Controls.Add(txtSistem);
            Controls.Add(rtbSohbet);
            Controls.Add(txtMesaj);
            Controls.Add(btnGonder);
            Controls.Add(btnIptal);
            Controls.Add(prgBekleme);
            Controls.Add(btnTemizle);
            Controls.Add(btnKaydet);
            Controls.Add(btnYukle);
            Controls.Add(statusStrip1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "YMH219 Chatbot (Ollama)";
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblSunucu;
        private TextBox txtSunucu;
        private Label lblModel;
        private ComboBox cmbModel;
        private Button btnModelleriYenile;
        private Label lblSistem;
        private TextBox txtSistem;
        private RichTextBox rtbSohbet;
        private TextBox txtMesaj;
        private Button btnGonder;
        private Button btnIptal;
        private ProgressBar prgBekleme;
        private Button btnTemizle;
        private Button btnKaydet;
        private Button btnYukle;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel lblDurum;
    }
}