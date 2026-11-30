namespace SpeechApp
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            grpTts = new GroupBox();
            lblSes = new Label();
            cmbSesler = new ComboBox();
            lblHiz = new Label();
            trkHiz = new TrackBar();
            txtOkunacak = new TextBox();
            btnOku = new Button();
            btnDuraklat = new Button();
            btnDurdurTts = new Button();
            btnTemizleTts = new Button();
            lblTtsDurum = new Label();
            grpStt = new GroupBox();
            lblDil = new Label();
            cmbDil = new ComboBox();
            lblSeviye = new Label();
            prgSes = new ProgressBar();
            txtTaninan = new TextBox();
            lblZamanli = new Label();
            lstZamanli = new ListBox();
            btnDinle = new Button();
            btnDinlemeDurdur = new Button();
            btnTemizleStt = new Button();
            btnSttKaydet = new Button();
            lblSttDurum = new Label();
            grpTts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)trkHiz).BeginInit();
            grpStt.SuspendLayout();
            SuspendLayout();
            //
            // grpTts
            //
            grpTts.Controls.Add(lblSes);
            grpTts.Controls.Add(cmbSesler);
            grpTts.Controls.Add(lblHiz);
            grpTts.Controls.Add(trkHiz);
            grpTts.Controls.Add(txtOkunacak);
            grpTts.Controls.Add(btnOku);
            grpTts.Controls.Add(btnDuraklat);
            grpTts.Controls.Add(btnDurdurTts);
            grpTts.Controls.Add(btnTemizleTts);
            grpTts.Controls.Add(lblTtsDurum);
            grpTts.Location = new Point(12, 12);
            grpTts.Name = "grpTts";
            grpTts.Size = new Size(430, 470);
            grpTts.TabIndex = 0;
            grpTts.TabStop = false;
            grpTts.Text = "Text-to-Speech (Metni Sesli Oku)";
            //
            // lblSes
            //
            lblSes.AutoSize = true;
            lblSes.Location = new Point(15, 30);
            lblSes.Name = "lblSes";
            lblSes.Size = new Size(27, 15);
            lblSes.TabIndex = 0;
            lblSes.Text = "Ses:";
            //
            // cmbSesler
            //
            cmbSesler.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSesler.FormattingEnabled = true;
            cmbSesler.Location = new Point(60, 26);
            cmbSesler.Name = "cmbSesler";
            cmbSesler.Size = new Size(355, 23);
            cmbSesler.TabIndex = 1;
            //
            // lblHiz
            //
            lblHiz.AutoSize = true;
            lblHiz.Location = new Point(15, 68);
            lblHiz.Name = "lblHiz";
            lblHiz.Size = new Size(40, 15);
            lblHiz.TabIndex = 2;
            lblHiz.Text = "Hız: 0";
            //
            // trkHiz
            //
            trkHiz.Location = new Point(60, 58);
            trkHiz.Maximum = 10;
            trkHiz.Minimum = -10;
            trkHiz.Name = "trkHiz";
            trkHiz.Size = new Size(355, 45);
            trkHiz.TabIndex = 3;
            //
            // txtOkunacak
            //
            txtOkunacak.Location = new Point(15, 108);
            txtOkunacak.Multiline = true;
            txtOkunacak.Name = "txtOkunacak";
            txtOkunacak.ScrollBars = ScrollBars.Vertical;
            txtOkunacak.Size = new Size(400, 260);
            txtOkunacak.TabIndex = 4;
            txtOkunacak.Text = "Merhaba! Bu uygulama yazdığınız metni sesli olarak okur.";
            //
            // btnOku
            //
            btnOku.Location = new Point(15, 378);
            btnOku.Name = "btnOku";
            btnOku.Size = new Size(95, 32);
            btnOku.TabIndex = 5;
            btnOku.Text = "Başlat";
            btnOku.UseVisualStyleBackColor = true;
            //
            // btnDuraklat
            //
            btnDuraklat.Location = new Point(116, 378);
            btnDuraklat.Name = "btnDuraklat";
            btnDuraklat.Size = new Size(95, 32);
            btnDuraklat.TabIndex = 6;
            btnDuraklat.Text = "Duraklat";
            btnDuraklat.UseVisualStyleBackColor = true;
            //
            // btnDurdurTts
            //
            btnDurdurTts.Location = new Point(217, 378);
            btnDurdurTts.Name = "btnDurdurTts";
            btnDurdurTts.Size = new Size(95, 32);
            btnDurdurTts.TabIndex = 7;
            btnDurdurTts.Text = "Durdur";
            btnDurdurTts.UseVisualStyleBackColor = true;
            //
            // btnTemizleTts
            //
            btnTemizleTts.Location = new Point(318, 378);
            btnTemizleTts.Name = "btnTemizleTts";
            btnTemizleTts.Size = new Size(97, 32);
            btnTemizleTts.TabIndex = 8;
            btnTemizleTts.Text = "Temizle";
            btnTemizleTts.UseVisualStyleBackColor = true;
            //
            // lblTtsDurum
            //
            lblTtsDurum.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTtsDurum.ForeColor = Color.Gray;
            lblTtsDurum.Location = new Point(15, 425);
            lblTtsDurum.Name = "lblTtsDurum";
            lblTtsDurum.Size = new Size(400, 25);
            lblTtsDurum.TabIndex = 9;
            lblTtsDurum.Text = "● Hazır";
            //
            // grpStt
            //
            grpStt.Controls.Add(lblDil);
            grpStt.Controls.Add(cmbDil);
            grpStt.Controls.Add(lblSeviye);
            grpStt.Controls.Add(prgSes);
            grpStt.Controls.Add(txtTaninan);
            grpStt.Controls.Add(lblZamanli);
            grpStt.Controls.Add(lstZamanli);
            grpStt.Controls.Add(btnDinle);
            grpStt.Controls.Add(btnDinlemeDurdur);
            grpStt.Controls.Add(btnTemizleStt);
            grpStt.Controls.Add(btnSttKaydet);
            grpStt.Controls.Add(lblSttDurum);
            grpStt.Location = new Point(456, 12);
            grpStt.Name = "grpStt";
            grpStt.Size = new Size(430, 470);
            grpStt.TabIndex = 1;
            grpStt.TabStop = false;
            grpStt.Text = "Speech-to-Text (Konuşmayı Metne Çevir)";
            //
            // lblDil
            //
            lblDil.AutoSize = true;
            lblDil.Location = new Point(15, 30);
            lblDil.Name = "lblDil";
            lblDil.Size = new Size(74, 15);
            lblDil.TabIndex = 0;
            lblDil.Text = "Tanıma dili:";
            //
            // cmbDil
            //
            cmbDil.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDil.FormattingEnabled = true;
            cmbDil.Location = new Point(100, 26);
            cmbDil.Name = "cmbDil";
            cmbDil.Size = new Size(315, 23);
            cmbDil.TabIndex = 1;
            //
            // lblSeviye
            //
            lblSeviye.AutoSize = true;
            lblSeviye.Location = new Point(15, 66);
            lblSeviye.Name = "lblSeviye";
            lblSeviye.Size = new Size(79, 15);
            lblSeviye.TabIndex = 2;
            lblSeviye.Text = "Mikrofon sesi:";
            //
            // prgSes
            //
            prgSes.Location = new Point(100, 62);
            prgSes.Name = "prgSes";
            prgSes.Size = new Size(315, 23);
            prgSes.TabIndex = 3;
            //
            // txtTaninan
            //
            txtTaninan.Location = new Point(15, 108);
            txtTaninan.Multiline = true;
            txtTaninan.Name = "txtTaninan";
            txtTaninan.ScrollBars = ScrollBars.Vertical;
            txtTaninan.Size = new Size(400, 140);
            txtTaninan.TabIndex = 4;
            //
            // lblZamanli
            //
            lblZamanli.AutoSize = true;
            lblZamanli.Location = new Point(15, 254);
            lblZamanli.Name = "lblZamanli";
            lblZamanli.Size = new Size(150, 15);
            lblZamanli.TabIndex = 5;
            lblZamanli.Text = "Zaman damgalı sonuçlar:";
            //
            // lstZamanli
            //
            lstZamanli.FormattingEnabled = true;
            lstZamanli.HorizontalScrollbar = true;
            lstZamanli.Location = new Point(15, 274);
            lstZamanli.Name = "lstZamanli";
            lstZamanli.Size = new Size(400, 94);
            lstZamanli.TabIndex = 6;
            //
            // btnDinle
            //
            btnDinle.Location = new Point(15, 378);
            btnDinle.Name = "btnDinle";
            btnDinle.Size = new Size(95, 32);
            btnDinle.TabIndex = 7;
            btnDinle.Text = "Dinle";
            btnDinle.UseVisualStyleBackColor = true;
            //
            // btnDinlemeDurdur
            //
            btnDinlemeDurdur.Location = new Point(116, 378);
            btnDinlemeDurdur.Name = "btnDinlemeDurdur";
            btnDinlemeDurdur.Size = new Size(95, 32);
            btnDinlemeDurdur.TabIndex = 8;
            btnDinlemeDurdur.Text = "Durdur";
            btnDinlemeDurdur.UseVisualStyleBackColor = true;
            //
            // btnTemizleStt
            //
            btnTemizleStt.Location = new Point(217, 378);
            btnTemizleStt.Name = "btnTemizleStt";
            btnTemizleStt.Size = new Size(95, 32);
            btnTemizleStt.TabIndex = 9;
            btnTemizleStt.Text = "Temizle";
            btnTemizleStt.UseVisualStyleBackColor = true;
            //
            // btnSttKaydet
            //
            btnSttKaydet.Location = new Point(318, 378);
            btnSttKaydet.Name = "btnSttKaydet";
            btnSttKaydet.Size = new Size(97, 32);
            btnSttKaydet.TabIndex = 10;
            btnSttKaydet.Text = ".txt Kaydet";
            btnSttKaydet.UseVisualStyleBackColor = true;
            //
            // lblSttDurum
            //
            lblSttDurum.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSttDurum.ForeColor = Color.Gray;
            lblSttDurum.Location = new Point(15, 425);
            lblSttDurum.Name = "lblSttDurum";
            lblSttDurum.Size = new Size(400, 25);
            lblSttDurum.TabIndex = 11;
            lblSttDurum.Text = "● Dinlemiyor";
            //
            // Form1
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(898, 494);
            Controls.Add(grpStt);
            Controls.Add(grpTts);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Speech-to-Text / Text-to-Speech";
            grpTts.ResumeLayout(false);
            grpTts.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)trkHiz).EndInit();
            grpStt.ResumeLayout(false);
            grpStt.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpTts;
        private Label lblSes;
        private ComboBox cmbSesler;
        private Label lblHiz;
        private TrackBar trkHiz;
        private TextBox txtOkunacak;
        private Button btnOku;
        private Button btnDuraklat;
        private Button btnDurdurTts;
        private Button btnTemizleTts;
        private Label lblTtsDurum;
        private GroupBox grpStt;
        private Label lblDil;
        private ComboBox cmbDil;
        private Label lblSeviye;
        private ProgressBar prgSes;
        private TextBox txtTaninan;
        private Label lblZamanli;
        private ListBox lstZamanli;
        private Button btnDinle;
        private Button btnDinlemeDurdur;
        private Button btnTemizleStt;
        private Button btnSttKaydet;
        private Label lblSttDurum;
    }
}
