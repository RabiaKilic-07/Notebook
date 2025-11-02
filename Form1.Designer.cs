namespace Notbook
{
    partial class FrmNotDefteri
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.msAnaMenu = new System.Windows.Forms.MenuStrip();
            this.menuDosya = new System.Windows.Forms.ToolStripMenuItem();
            this.menuYeni = new System.Windows.Forms.ToolStripMenuItem();
            this.menuAc = new System.Windows.Forms.ToolStripMenuItem();
            this.menuKaydet = new System.Windows.Forms.ToolStripMenuItem();
            this.menuFarkliKaydet = new System.Windows.Forms.ToolStripMenuItem();
            this.menuCikis = new System.Windows.Forms.ToolStripMenuItem();
            this.menuDuzen = new System.Windows.Forms.ToolStripMenuItem();
            this.menuKes = new System.Windows.Forms.ToolStripMenuItem();
            this.menuKopyala = new System.Windows.Forms.ToolStripMenuItem();
            this.menuYapistir = new System.Windows.Forms.ToolStripMenuItem();
            this.rtxtIcerik = new System.Windows.Forms.RichTextBox();
            this.dlgFont = new System.Windows.Forms.FontDialog();
            this.menuBicim = new System.Windows.Forms.ToolStripMenuItem();
            this.menuYaziTipi = new System.Windows.Forms.ToolStripMenuItem();
            this.msAnaMenu.SuspendLayout();
            this.SuspendLayout();
            // 
            // msAnaMenu
            // 
            this.msAnaMenu.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.msAnaMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuDosya,
            this.menuDuzen,
            this.menuBicim});
            this.msAnaMenu.Location = new System.Drawing.Point(0, 0);
            this.msAnaMenu.Name = "msAnaMenu";
            this.msAnaMenu.Size = new System.Drawing.Size(448, 28);
            this.msAnaMenu.TabIndex = 0;
            this.msAnaMenu.Text = "menuStrip1";
            // 
            // menuDosya
            // 
            this.menuDosya.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuYeni,
            this.menuAc,
            this.menuKaydet,
            this.menuFarkliKaydet,
            this.menuCikis});
            this.menuDosya.Name = "menuDosya";
            this.menuDosya.Size = new System.Drawing.Size(64, 24);
            this.menuDosya.Text = "Dosya";
            // 
            // menuYeni
            // 
            this.menuYeni.Name = "menuYeni";
            this.menuYeni.Size = new System.Drawing.Size(224, 26);
            this.menuYeni.Text = "yeni";
            // 
            // menuAc
            // 
            this.menuAc.Name = "menuAc";
            this.menuAc.Size = new System.Drawing.Size(224, 26);
            this.menuAc.Text = "aç";
            // 
            // menuKaydet
            // 
            this.menuKaydet.Name = "menuKaydet";
            this.menuKaydet.Size = new System.Drawing.Size(224, 26);
            this.menuKaydet.Text = "kaydet";
            // 
            // menuFarkliKaydet
            // 
            this.menuFarkliKaydet.Name = "menuFarkliKaydet";
            this.menuFarkliKaydet.Size = new System.Drawing.Size(224, 26);
            this.menuFarkliKaydet.Text = "farklı kaydet";
            // 
            // menuCikis
            // 
            this.menuCikis.Name = "menuCikis";
            this.menuCikis.Size = new System.Drawing.Size(224, 26);
            this.menuCikis.Text = "çıkış";
            // 
            // menuDuzen
            // 
            this.menuDuzen.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuKes,
            this.menuKopyala,
            this.menuYapistir});
            this.menuDuzen.Name = "menuDuzen";
            this.menuDuzen.Size = new System.Drawing.Size(65, 24);
            this.menuDuzen.Text = "Düzen";
            // 
            // menuKes
            // 
            this.menuKes.Name = "menuKes";
            this.menuKes.Size = new System.Drawing.Size(224, 26);
            this.menuKes.Text = "kes";
            // 
            // menuKopyala
            // 
            this.menuKopyala.Name = "menuKopyala";
            this.menuKopyala.Size = new System.Drawing.Size(224, 26);
            this.menuKopyala.Text = "kopyala ";
            // 
            // menuYapistir
            // 
            this.menuYapistir.Name = "menuYapistir";
            this.menuYapistir.Size = new System.Drawing.Size(224, 26);
            this.menuYapistir.Text = "yapıştır";
            // 
            // rtxtIcerik
            // 
            this.rtxtIcerik.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.rtxtIcerik.Location = new System.Drawing.Point(37, 55);
            this.rtxtIcerik.Name = "rtxtIcerik";
            this.rtxtIcerik.Size = new System.Drawing.Size(368, 498);
            this.rtxtIcerik.TabIndex = 1;
            this.rtxtIcerik.Text = "";
            // 
            // menuBicim
            // 
            this.menuBicim.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuYaziTipi});
            this.menuBicim.Name = "menuBicim";
            this.menuBicim.Size = new System.Drawing.Size(60, 24);
            this.menuBicim.Text = "Biçim";
            // 
            // menuYaziTipi
            // 
            this.menuYaziTipi.Name = "menuYaziTipi";
            this.menuYaziTipi.Size = new System.Drawing.Size(224, 26);
            this.menuYaziTipi.Text = "yazı tipi";
            // 
            // FrmNotDefteri
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Maroon;
            this.ClientSize = new System.Drawing.Size(448, 585);
            this.Controls.Add(this.rtxtIcerik);
            this.Controls.Add(this.msAnaMenu);
            this.MainMenuStrip = this.msAnaMenu;
            this.Name = "FrmNotDefteri";
            this.Text = "Form1";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FrmNotDefteri_FormClosing);
            this.msAnaMenu.ResumeLayout(false);
            this.msAnaMenu.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip msAnaMenu;
        private System.Windows.Forms.ToolStripMenuItem menuDosya;
        private System.Windows.Forms.ToolStripMenuItem menuYeni;
        private System.Windows.Forms.ToolStripMenuItem menuAc;
        private System.Windows.Forms.ToolStripMenuItem menuKaydet;
        private System.Windows.Forms.ToolStripMenuItem menuFarkliKaydet;
        private System.Windows.Forms.ToolStripMenuItem menuCikis;
        private System.Windows.Forms.ToolStripMenuItem menuDuzen;
        private System.Windows.Forms.ToolStripMenuItem menuKes;
        private System.Windows.Forms.ToolStripMenuItem menuKopyala;
        private System.Windows.Forms.ToolStripMenuItem menuYapistir;
        private System.Windows.Forms.RichTextBox rtxtIcerik;
        private System.Windows.Forms.ToolStripMenuItem menuBicim;
        private System.Windows.Forms.ToolStripMenuItem menuYaziTipi;
        private System.Windows.Forms.FontDialog dlgFont;
    }
}

