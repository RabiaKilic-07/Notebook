using System;
using System.IO;
using System.Windows.Forms;
using System.Drawing; // Font işlemleri için gereklidir

namespace Notbook
{
    public partial class FrmNotDefteri : Form
    {
        // Sınıf düzeyinde, açık olan dosyanın yolunu tutan değişken.
        private string MevcutDosyaYolu = string.Empty;
        public FrmNotDefteri()
        {
            InitializeComponent();
            this.Text = "Basit Not Defteri";

            rtxtIcerik.WordWrap = false;
        }
        // Helper Metot: Kaydetme işleminin çekirdeği.
        private bool BelgeyiKaydet(string dosyaYolu)
        {
            try
            {
                File.WriteAllText(dosyaYolu, rtxtIcerik.Text);
                MevcutDosyaYolu = dosyaYolu;
                this.Text = Path.GetFileName(dosyaYolu) + " - Basit Not Defteri";
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kaydetme hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // ----------------------------------------------------------------------
        // 1. DOSYA MENÜSÜ İŞLEVLERİ (menuYeni, menuAc, menuKaydet, vb.)
        // ----------------------------------------------------------------------

        private void menuYeni_Click(object sender, EventArgs e)
        {
            rtxtIcerik.Clear();
            MevcutDosyaYolu = string.Empty;
            this.Text = "Basit Not Defteri";
        }

        private void menuAc_Click(object sender, EventArgs e)
        {
            OpenFileDialog openDialog = new OpenFileDialog();
            openDialog.Filter = "Metin Dosyası (*.txt)|*.txt|Tüm Dosyalar (*.*)|*.*";

            if (openDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    rtxtIcerik.Text = File.ReadAllText(openDialog.FileName);
                    MevcutDosyaYolu = openDialog.FileName;
                    this.Text = Path.GetFileName(MevcutDosyaYolu) + " - Basit Not Defteri";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Dosya açılırken bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void menuKaydet_Click(object sender, EventArgs e)
        {
            // Eğer dosya yolu yoksa, Farklı Kaydet'i çağırır.
            if (string.IsNullOrEmpty(MevcutDosyaYolu))
            {
                menuFarkliKaydet_Click(sender, e);
            }
            else
            {
                BelgeyiKaydet(MevcutDosyaYolu);
            }
        }

        private void menuFarkliKaydet_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveDialog = new SaveFileDialog();
            saveDialog.Filter = "Metin Dosyası (*.txt)|*.txt|Tüm Dosyalar (*.*)|*.*";

            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                BelgeyiKaydet(saveDialog.FileName);
            }
        }

        private void menuCikis_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // ----------------------------------------------------------------------
        // 2. DÜZEN MENÜSÜ İŞLEVLERİ (menuKes, menuKopyala, menuYapistir)
        // ----------------------------------------------------------------------

        private void menuKes_Click(object sender, EventArgs e)
        {
            if (rtxtIcerik.SelectedText.Length > 0)
            {
                rtxtIcerik.Cut();
            }
        }

        private void menuKopyala_Click(object sender, EventArgs e)
        {
            if (rtxtIcerik.SelectedText.Length > 0)
            {
                rtxtIcerik.Copy();
            }
        }

        private void menuYapistir_Click(object sender, EventArgs e)
        {
            rtxtIcerik.Paste();
        }
        // ------------------------------------------------------------------------
        // 3. DÜZEN MENÜ İŞLEVLERİ (menuYazıTipip)
        // ------------------------------------------------------------------------
        private void menuYaziTipi_Click(object sender, EventArgs e)
        {
            // RichTextBox'ın mevcut fontunu FontDialog'a yükler.
            dlgFont.Font = rtxtIcerik.Font;

            // FontDialog penceresini gösterir. Kullanıcı OK'e basarsa:
            if (dlgFont.ShowDialog() == DialogResult.OK)
            {
                // RichTextBox'ın fontunu, kullanıcının seçtiği yeni font ile günceller.
                rtxtIcerik.Font = dlgFont.Font;
            }
        }

        private void FrmNotDefteri_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!string.IsNullOrEmpty(rtxtIcerik.Text))
            {
                DialogResult result = MessageBox.Show(
                    "Değişiklikleri kaydetmek istiyor musunuz?",
                    this.Text,
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    // Kullanıcı 'Evet' dediyse, Kaydetme işlemini çağır.
                    menuKaydet_Click(sender, e);
                }
                else if (result == DialogResult.Cancel)
                {
                    // Kullanıcı 'İptal' dediyse, kapatma işlemini iptal et.
                    e.Cancel = true;
                }
                // Kullanıcı 'Hayır' derse, e.Cancel = false kalır ve uygulama kapanır.
            }
        }
    }
}
