namespace FaceRecognition
{
    partial class MainForm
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
            this.components = new System.ComponentModel.Container();
            this.pnlDurum = new System.Windows.Forms.Panel();
            this.lblDurum = new System.Windows.Forms.Label();
            this.pnlAraclar = new System.Windows.Forms.FlowLayoutPanel();
            this.btnKameraBaslat = new System.Windows.Forms.Button();
            this.btnKameraDurdur = new System.Windows.Forms.Button();
            this.btnGorselSec = new System.Windows.Forms.Button();
            this.btnYuzleriKaydet = new System.Windows.Forms.Button();
            this.pnlSag = new System.Windows.Forms.Panel();
            this.grpEgitim = new System.Windows.Forms.GroupBox();
            this.lblModelDurumu = new System.Windows.Forms.Label();
            this.btnEtiketSil = new System.Windows.Forms.Button();
            this.btnEgit = new System.Windows.Forms.Button();
            this.lstEtiketler = new System.Windows.Forms.ListBox();
            this.lblEtiketlerBaslik = new System.Windows.Forms.Label();
            this.btnOrnekEkle = new System.Windows.Forms.Button();
            this.txtEtiket = new System.Windows.Forms.TextBox();
            this.lblEtiketAdi = new System.Windows.Forms.Label();
            this.grpSonuc = new System.Windows.Forms.GroupBox();
            this.lblYuzSayisi = new System.Windows.Forms.Label();
            this.lblGuven = new System.Windows.Forms.Label();
            this.prgGuven = new System.Windows.Forms.ProgressBar();
            this.lblGuvenBaslik = new System.Windows.Forms.Label();
            this.lblEtiket = new System.Windows.Forms.Label();
            this.lblEtiketBaslik = new System.Windows.Forms.Label();
            this.picGoruntu = new System.Windows.Forms.PictureBox();
            this.tmrKamera = new System.Windows.Forms.Timer(this.components);
            this.dlgGorselAc = new System.Windows.Forms.OpenFileDialog();
            this.pnlDurum.SuspendLayout();
            this.pnlAraclar.SuspendLayout();
            this.pnlSag.SuspendLayout();
            this.grpEgitim.SuspendLayout();
            this.grpSonuc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picGoruntu)).BeginInit();
            this.SuspendLayout();
            //
            // pnlDurum
            //
            this.pnlDurum.BackColor = System.Drawing.Color.SlateGray;
            this.pnlDurum.Controls.Add(this.lblDurum);
            this.pnlDurum.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlDurum.Location = new System.Drawing.Point(0, 0);
            this.pnlDurum.Name = "pnlDurum";
            this.pnlDurum.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            this.pnlDurum.Size = new System.Drawing.Size(1100, 46);
            this.pnlDurum.TabIndex = 0;
            //
            // lblDurum
            //
            this.lblDurum.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDurum.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblDurum.ForeColor = System.Drawing.Color.White;
            this.lblDurum.Name = "lblDurum";
            this.lblDurum.TabIndex = 0;
            this.lblDurum.Text = "Hazır";
            this.lblDurum.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // pnlAraclar
            //
            this.pnlAraclar.Controls.Add(this.btnKameraBaslat);
            this.pnlAraclar.Controls.Add(this.btnKameraDurdur);
            this.pnlAraclar.Controls.Add(this.btnGorselSec);
            this.pnlAraclar.Controls.Add(this.btnYuzleriKaydet);
            this.pnlAraclar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlAraclar.Location = new System.Drawing.Point(0, 46);
            this.pnlAraclar.Name = "pnlAraclar";
            this.pnlAraclar.Padding = new System.Windows.Forms.Padding(8, 8, 8, 4);
            this.pnlAraclar.Size = new System.Drawing.Size(1100, 58);
            this.pnlAraclar.TabIndex = 1;
            //
            // btnKameraBaslat
            //
            this.btnKameraBaslat.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnKameraBaslat.Name = "btnKameraBaslat";
            this.btnKameraBaslat.Size = new System.Drawing.Size(170, 40);
            this.btnKameraBaslat.TabIndex = 0;
            this.btnKameraBaslat.Text = "▶ Kamera Başlat";
            this.btnKameraBaslat.UseVisualStyleBackColor = true;
            //
            // btnKameraDurdur
            //
            this.btnKameraDurdur.Enabled = false;
            this.btnKameraDurdur.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnKameraDurdur.Name = "btnKameraDurdur";
            this.btnKameraDurdur.Size = new System.Drawing.Size(170, 40);
            this.btnKameraDurdur.TabIndex = 1;
            this.btnKameraDurdur.Text = "■ Kamera Durdur";
            this.btnKameraDurdur.UseVisualStyleBackColor = true;
            //
            // btnGorselSec
            //
            this.btnGorselSec.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnGorselSec.Name = "btnGorselSec";
            this.btnGorselSec.Size = new System.Drawing.Size(170, 40);
            this.btnGorselSec.TabIndex = 2;
            this.btnGorselSec.Text = "🖼 Görüntü Seç...";
            this.btnGorselSec.UseVisualStyleBackColor = true;
            //
            // btnYuzleriKaydet
            //
            this.btnYuzleriKaydet.Enabled = false;
            this.btnYuzleriKaydet.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnYuzleriKaydet.Name = "btnYuzleriKaydet";
            this.btnYuzleriKaydet.Size = new System.Drawing.Size(210, 40);
            this.btnYuzleriKaydet.TabIndex = 3;
            this.btnYuzleriKaydet.Text = "💾 Algılanan Yüzleri Kaydet";
            this.btnYuzleriKaydet.UseVisualStyleBackColor = true;
            //
            // pnlSag
            //
            this.pnlSag.Controls.Add(this.grpEgitim);
            this.pnlSag.Controls.Add(this.grpSonuc);
            this.pnlSag.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlSag.Name = "pnlSag";
            this.pnlSag.Padding = new System.Windows.Forms.Padding(6, 0, 10, 10);
            this.pnlSag.Size = new System.Drawing.Size(340, 576);
            this.pnlSag.TabIndex = 2;
            //
            // grpSonuc
            //
            this.grpSonuc.Controls.Add(this.lblYuzSayisi);
            this.grpSonuc.Controls.Add(this.lblGuven);
            this.grpSonuc.Controls.Add(this.prgGuven);
            this.grpSonuc.Controls.Add(this.lblGuvenBaslik);
            this.grpSonuc.Controls.Add(this.lblEtiket);
            this.grpSonuc.Controls.Add(this.lblEtiketBaslik);
            this.grpSonuc.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpSonuc.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.grpSonuc.Name = "grpSonuc";
            this.grpSonuc.Size = new System.Drawing.Size(324, 200);
            this.grpSonuc.TabIndex = 0;
            this.grpSonuc.TabStop = false;
            this.grpSonuc.Text = "Tanıma Sonucu";
            //
            // lblEtiketBaslik
            //
            this.lblEtiketBaslik.AutoSize = true;
            this.lblEtiketBaslik.Location = new System.Drawing.Point(12, 26);
            this.lblEtiketBaslik.Name = "lblEtiketBaslik";
            this.lblEtiketBaslik.TabIndex = 0;
            this.lblEtiketBaslik.Text = "Tahmin edilen kişi:";
            //
            // lblEtiket
            //
            this.lblEtiket.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblEtiket.ForeColor = System.Drawing.Color.DimGray;
            this.lblEtiket.Location = new System.Drawing.Point(10, 46);
            this.lblEtiket.Name = "lblEtiket";
            this.lblEtiket.Size = new System.Drawing.Size(300, 40);
            this.lblEtiket.TabIndex = 1;
            this.lblEtiket.Text = "—";
            //
            // lblGuvenBaslik
            //
            this.lblGuvenBaslik.AutoSize = true;
            this.lblGuvenBaslik.Location = new System.Drawing.Point(12, 96);
            this.lblGuvenBaslik.Name = "lblGuvenBaslik";
            this.lblGuvenBaslik.TabIndex = 2;
            this.lblGuvenBaslik.Text = "Güven skoru:";
            //
            // prgGuven
            //
            this.prgGuven.Location = new System.Drawing.Point(15, 120);
            this.prgGuven.Name = "prgGuven";
            this.prgGuven.Size = new System.Drawing.Size(150, 22);
            this.prgGuven.TabIndex = 3;
            //
            // lblGuven
            //
            this.lblGuven.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblGuven.Location = new System.Drawing.Point(170, 120);
            this.lblGuven.Name = "lblGuven";
            this.lblGuven.Size = new System.Drawing.Size(150, 22);
            this.lblGuven.TabIndex = 4;
            this.lblGuven.Text = "-";
            this.lblGuven.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblYuzSayisi
            //
            this.lblYuzSayisi.AutoSize = true;
            this.lblYuzSayisi.ForeColor = System.Drawing.Color.DimGray;
            this.lblYuzSayisi.Location = new System.Drawing.Point(12, 160);
            this.lblYuzSayisi.Name = "lblYuzSayisi";
            this.lblYuzSayisi.TabIndex = 5;
            this.lblYuzSayisi.Text = "Algılanan yüz sayısı: 0";
            //
            // grpEgitim
            //
            this.grpEgitim.Controls.Add(this.lblModelDurumu);
            this.grpEgitim.Controls.Add(this.btnEtiketSil);
            this.grpEgitim.Controls.Add(this.btnEgit);
            this.grpEgitim.Controls.Add(this.lstEtiketler);
            this.grpEgitim.Controls.Add(this.lblEtiketlerBaslik);
            this.grpEgitim.Controls.Add(this.btnOrnekEkle);
            this.grpEgitim.Controls.Add(this.txtEtiket);
            this.grpEgitim.Controls.Add(this.lblEtiketAdi);
            this.grpEgitim.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpEgitim.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.grpEgitim.Name = "grpEgitim";
            this.grpEgitim.TabIndex = 1;
            this.grpEgitim.TabStop = false;
            this.grpEgitim.Text = "Örnek Ekleme ve Eğitim";
            //
            // lblEtiketAdi
            //
            this.lblEtiketAdi.AutoSize = true;
            this.lblEtiketAdi.Location = new System.Drawing.Point(12, 26);
            this.lblEtiketAdi.Name = "lblEtiketAdi";
            this.lblEtiketAdi.TabIndex = 0;
            this.lblEtiketAdi.Text = "Kişi adı (etiket):";
            //
            // txtEtiket
            //
            this.txtEtiket.Location = new System.Drawing.Point(15, 48);
            this.txtEtiket.MaxLength = 30;
            this.txtEtiket.Name = "txtEtiket";
            this.txtEtiket.Size = new System.Drawing.Size(296, 25);
            this.txtEtiket.TabIndex = 1;
            //
            // btnOrnekEkle
            //
            this.btnOrnekEkle.Enabled = false;
            this.btnOrnekEkle.Location = new System.Drawing.Point(15, 82);
            this.btnOrnekEkle.Name = "btnOrnekEkle";
            this.btnOrnekEkle.Size = new System.Drawing.Size(296, 36);
            this.btnOrnekEkle.TabIndex = 2;
            this.btnOrnekEkle.Text = "➕ Görüntüdeki Yüzü Örnek Olarak Ekle";
            this.btnOrnekEkle.UseVisualStyleBackColor = true;
            //
            // lblEtiketlerBaslik
            //
            this.lblEtiketlerBaslik.AutoSize = true;
            this.lblEtiketlerBaslik.Location = new System.Drawing.Point(12, 130);
            this.lblEtiketlerBaslik.Name = "lblEtiketlerBaslik";
            this.lblEtiketlerBaslik.TabIndex = 3;
            this.lblEtiketlerBaslik.Text = "Etiketler (örnek sayısı):";
            //
            // lstEtiketler
            //
            this.lstEtiketler.FormattingEnabled = true;
            this.lstEtiketler.IntegralHeight = false;
            this.lstEtiketler.ItemHeight = 17;
            this.lstEtiketler.Location = new System.Drawing.Point(15, 152);
            this.lstEtiketler.Name = "lstEtiketler";
            this.lstEtiketler.Size = new System.Drawing.Size(296, 130);
            this.lstEtiketler.TabIndex = 4;
            //
            // btnEgit
            //
            this.btnEgit.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnEgit.Location = new System.Drawing.Point(15, 292);
            this.btnEgit.Name = "btnEgit";
            this.btnEgit.Size = new System.Drawing.Size(180, 36);
            this.btnEgit.TabIndex = 5;
            this.btnEgit.Text = "🧠 Modeli Eğit";
            this.btnEgit.UseVisualStyleBackColor = true;
            //
            // btnEtiketSil
            //
            this.btnEtiketSil.Location = new System.Drawing.Point(201, 292);
            this.btnEtiketSil.Name = "btnEtiketSil";
            this.btnEtiketSil.Size = new System.Drawing.Size(110, 36);
            this.btnEtiketSil.TabIndex = 6;
            this.btnEtiketSil.Text = "Etiketi Sil";
            this.btnEtiketSil.UseVisualStyleBackColor = true;
            //
            // lblModelDurumu
            //
            this.lblModelDurumu.ForeColor = System.Drawing.Color.DimGray;
            this.lblModelDurumu.Location = new System.Drawing.Point(12, 336);
            this.lblModelDurumu.Name = "lblModelDurumu";
            this.lblModelDurumu.Size = new System.Drawing.Size(300, 70);
            this.lblModelDurumu.TabIndex = 7;
            this.lblModelDurumu.Text = "Model henüz eğitilmedi.";
            //
            // picGoruntu
            //
            this.picGoruntu.BackColor = System.Drawing.Color.Black;
            this.picGoruntu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picGoruntu.Name = "picGoruntu";
            this.picGoruntu.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picGoruntu.TabIndex = 3;
            this.picGoruntu.TabStop = false;
            //
            // tmrKamera
            //
            this.tmrKamera.Interval = 40;
            //
            // dlgGorselAc
            //
            this.dlgGorselAc.Filter = "Resim dosyaları|*.jpg;*.jpeg;*.png;*.bmp|Tüm dosyalar|*.*";
            this.dlgGorselAc.Title = "Yüz içeren bir resim seçin";
            //
            // MainForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 680);
            this.Controls.Add(this.picGoruntu);
            this.Controls.Add(this.pnlSag);
            this.Controls.Add(this.pnlAraclar);
            this.Controls.Add(this.pnlDurum);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(900, 600);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Yüz Algılama ve Tanıma (OpenCV)";
            this.pnlDurum.ResumeLayout(false);
            this.pnlAraclar.ResumeLayout(false);
            this.pnlSag.ResumeLayout(false);
            this.grpEgitim.ResumeLayout(false);
            this.grpEgitim.PerformLayout();
            this.grpSonuc.ResumeLayout(false);
            this.grpSonuc.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picGoruntu)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlDurum;
        private System.Windows.Forms.Label lblDurum;
        private System.Windows.Forms.FlowLayoutPanel pnlAraclar;
        private System.Windows.Forms.Button btnKameraBaslat;
        private System.Windows.Forms.Button btnKameraDurdur;
        private System.Windows.Forms.Button btnGorselSec;
        private System.Windows.Forms.Button btnYuzleriKaydet;
        private System.Windows.Forms.Panel pnlSag;
        private System.Windows.Forms.GroupBox grpSonuc;
        private System.Windows.Forms.Label lblEtiketBaslik;
        private System.Windows.Forms.Label lblEtiket;
        private System.Windows.Forms.Label lblGuvenBaslik;
        private System.Windows.Forms.ProgressBar prgGuven;
        private System.Windows.Forms.Label lblGuven;
        private System.Windows.Forms.Label lblYuzSayisi;
        private System.Windows.Forms.GroupBox grpEgitim;
        private System.Windows.Forms.Label lblEtiketAdi;
        private System.Windows.Forms.TextBox txtEtiket;
        private System.Windows.Forms.Button btnOrnekEkle;
        private System.Windows.Forms.Label lblEtiketlerBaslik;
        private System.Windows.Forms.ListBox lstEtiketler;
        private System.Windows.Forms.Button btnEgit;
        private System.Windows.Forms.Button btnEtiketSil;
        private System.Windows.Forms.Label lblModelDurumu;
        private System.Windows.Forms.PictureBox picGoruntu;
        private System.Windows.Forms.Timer tmrKamera;
        private System.Windows.Forms.OpenFileDialog dlgGorselAc;
    }
}
