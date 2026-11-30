namespace SpeechApp
{
    public partial class Form1 : Form
    {
        private SesliOkuyucu? okuyucu;
        private readonly KonusmaTaniyici taniyici = new KonusmaTaniyici();
        private readonly System.Windows.Forms.Timer seviyeTimer = new System.Windows.Forms.Timer();

        public Form1()
        {
            InitializeComponent();

            Load += Form1_Load;
            FormClosing += Form1_FormClosing;

            // Text-to-Speech
            btnOku.Click += btnOku_Click;
            btnDuraklat.Click += btnDuraklat_Click;
            btnDurdurTts.Click += (s, e) => okuyucu?.Durdur();
            btnTemizleTts.Click += (s, e) => { okuyucu?.Durdur(); txtOkunacak.Clear(); txtOkunacak.Focus(); };
            cmbSesler.SelectedIndexChanged += cmbSesler_SelectedIndexChanged;
            trkHiz.ValueChanged += trkHiz_ValueChanged;

            // Speech-to-Text
            btnDinle.Click += btnDinle_Click;
            btnDinlemeDurdur.Click += (s, e) => { taniyici.Durdur(); SttDurumunuGuncelle(); };
            btnTemizleStt.Click += (s, e) => { txtTaninan.Clear(); lstZamanli.Items.Clear(); };
            btnSttKaydet.Click += btnSttKaydet_Click;

            // Tanıyıcının olayları arka plan iş parçacığından gelir -> UIdeCalistir ile arayüze aktarılır
            taniyici.MetinTanindi += metin => UIdeCalistir(() => MetinEkle(metin));

            // Mikrofon ses düzeyini saniyede 10 kez okuyup çubukta göster
            seviyeTimer.Interval = 100;
            seviyeTimer.Tick += (s, e) => SesCubugunuGuncelle(taniyici.AnlikSesSeviyesi);
            taniyici.Hata += mesaj => UIdeCalistir(() =>
            {
                SttDurumunuGuncelle();
                MessageBox.Show(mesaj, "Konuşma tanıma", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            });
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            // ---- Text-to-Speech hazırlığı ----
            try
            {
                okuyucu = new SesliOkuyucu();
                okuyucu.DurumDegisti += durum => UIdeCalistir(() => TtsDurumunuGuncelle(durum));

                List<string> sesler = okuyucu.Sesler();
                cmbSesler.Items.AddRange(sesler.ToArray());

                // Türkçe ses varsa onu seç, yoksa ilk sesi
                int turkce = sesler.FindIndex(s => s.Contains("tr-TR"));
                if (cmbSesler.Items.Count > 0)
                    cmbSesler.SelectedIndex = turkce >= 0 ? turkce : 0;
                else
                    throw new InvalidOperationException("Bilgisayarda yüklü bir metin okuma sesi bulunamadı.");
            }
            catch (Exception ex)
            {
                okuyucu = null;
                grpTts.Enabled = false;
                MessageBox.Show($"Metin okuma (Text-to-Speech) başlatılamadı:\n{ex.Message}", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            TtsDurumunuGuncelle(OkumaDurumu.Hazir);

            // ---- Speech-to-Text hazırlığı ----
            List<string> diller = KonusmaTaniyici.YukluDiller();
            if (diller.Count == 0)
            {
                btnDinle.Enabled = false;
                lblSttDurum.Text = "● Bu bilgisayarda konuşma tanıyıcı yüklü değil";
                lblSttDurum.ForeColor = Color.Firebrick;
            }
            else
            {
                cmbDil.Items.AddRange(diller.ToArray());
                int tr = diller.IndexOf("tr-TR");
                cmbDil.SelectedIndex = tr >= 0 ? tr : 0;
                SttDurumunuGuncelle();
            }
        }

        // ---- Text-to-Speech ----

        private void btnOku_Click(object? sender, EventArgs e)
        {
            if (okuyucu == null)
                return;

            string metin = txtOkunacak.Text.Trim();
            if (metin.Length == 0)
            {
                MessageBox.Show("Okunacak bir metin yazın.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtOkunacak.Focus();
                return;
            }

            try
            {
                okuyucu.Oku(metin);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Metin okunamadı:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDuraklat_Click(object? sender, EventArgs e)
        {
            okuyucu?.DuraklatVeyaDevam();
        }

        private void cmbSesler_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (okuyucu == null || cmbSesler.SelectedItem is not string ses)
                return;

            try
            {
                okuyucu.Durdur();
                okuyucu.SesSec(ses);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ses seçilemedi:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void trkHiz_ValueChanged(object? sender, EventArgs e)
        {
            lblHiz.Text = $"Hız: {trkHiz.Value}";
            if (okuyucu != null)
                okuyucu.Hiz = trkHiz.Value;   // bir sonraki okumada geçerli olur
        }

        private void TtsDurumunuGuncelle(OkumaDurumu durum)
        {
            bool hazir = durum == OkumaDurumu.Hazir;
            btnOku.Enabled = okuyucu != null;
            btnDuraklat.Enabled = !hazir;
            btnDurdurTts.Enabled = !hazir;
            btnDuraklat.Text = durum == OkumaDurumu.Duraklatildi ? "Devam" : "Duraklat";

            (lblTtsDurum.Text, lblTtsDurum.ForeColor) = durum switch
            {
                OkumaDurumu.Okuyor => ("● Okunuyor...", Color.ForestGreen),
                OkumaDurumu.Duraklatildi => ("● Duraklatıldı", Color.DarkOrange),
                _ => ("● Hazır", Color.Gray)
            };
        }

        // ---- Speech-to-Text ----

        private void btnDinle_Click(object? sender, EventArgs e)
        {
            if (cmbDil.SelectedItem is not string dil)
                return;

            try
            {
                taniyici.Baslat(dil);
            }
            catch (Exception ex)
            {
                // Mikrofon yoksa ya da tanıyıcı açılamazsa uygulama çökmez, kullanıcı bilgilendirilir
                MessageBox.Show(ex.Message, "Dinleme başlatılamadı", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            SttDurumunuGuncelle();
        }

        private void MetinEkle(string metin)
        {
            if (txtTaninan.TextLength > 0)
                txtTaninan.AppendText(" ");
            txtTaninan.AppendText(metin);

            lstZamanli.Items.Add($"[{DateTime.Now:HH:mm:ss}] {metin}");
            lstZamanli.TopIndex = lstZamanli.Items.Count - 1;
        }

        private void btnSttKaydet_Click(object? sender, EventArgs e)
        {
            if (lstZamanli.Items.Count == 0)
            {
                MessageBox.Show("Kaydedilecek metin yok.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using SaveFileDialog dialog = new SaveFileDialog();
            dialog.Filter = "Metin dosyası (*.txt)|*.txt";
            dialog.FileName = $"konusma_{DateTime.Now:yyyyMMdd_HHmmss}.txt";
            if (dialog.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                File.WriteAllLines(dialog.FileName, lstZamanli.Items.Cast<object>().Select(o => o.ToString() ?? ""));
                MessageBox.Show("Metin kaydedildi.", "Kaydedildi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Dosya kaydedilemedi:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SttDurumunuGuncelle()
        {
            bool dinliyor = taniyici.Dinliyor;
            btnDinle.Enabled = !dinliyor && cmbDil.Items.Count > 0;
            btnDinlemeDurdur.Enabled = dinliyor;
            cmbDil.Enabled = !dinliyor;
            lblSttDurum.Text = dinliyor ? "● Dinleniyor... (konuşun)" : "● Dinlemiyor";
            lblSttDurum.ForeColor = dinliyor ? Color.ForestGreen : Color.Gray;

            if (dinliyor)
            {
                seviyeTimer.Start();
            }
            else
            {
                seviyeTimer.Stop();
                SesCubugunuGuncelle(0);
            }
        }

        private void SesCubugunuGuncelle(int seviye)
        {
            // Normal konuşmada düzey genelde düşük gelir; çubukta görünsün diye 3 katına çıkarıyoruz
            int deger = Math.Clamp(seviye * 3, 0, 100);

            // Windows ilerleme çubuğu artışları yavaş animasyonla gösterir ve hızlı değişimleri yutar.
            // Önce bir fazlasına sonra asıl değere ayarlamak animasyonu atlatıp anında gösterir.
            if (deger < 100)
            {
                prgSes.Value = deger + 1;
                prgSes.Value = deger;
            }
            else
            {
                prgSes.Maximum = 101;
                prgSes.Value = 101;
                prgSes.Value = 100;
                prgSes.Maximum = 100;
            }
        }

        // ---- Yardımcılar ----

        private void UIdeCalistir(Action islem)
        {
            if (IsDisposed || !IsHandleCreated)
                return;
            if (InvokeRequired)
                BeginInvoke(islem);
            else
                islem();
        }

        private void Form1_FormClosing(object? sender, FormClosingEventArgs e)
        {
            seviyeTimer.Stop();
            seviyeTimer.Dispose();
            taniyici.Dispose();
            okuyucu?.Dispose();
        }
    }
}
