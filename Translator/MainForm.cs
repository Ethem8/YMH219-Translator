using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Translator.Models;
using Translator.Services;

namespace Translator
{
    /// <summary>
    /// Ana pencere: dil seçimi, metin girişi, çeviri sonucu ve çeviri geçmişi.
    /// Çeviri isteği async/await ile yapılır; istek sürerken arayüz donmaz.
    /// </summary>
    public partial class MainForm : Form
    {
        private readonly ICeviriServisi _servis;
        private readonly CeviriGecmisi _gecmis = new CeviriGecmisi();

        /// <summary>Devam eden isteği iptal etmek için; istek yokken null.</summary>
        private CancellationTokenSource _iptalKaynagi;

        public MainForm() : this(new MyMemoryCeviriServisi())
        {
        }

        /// <summary>Servis dışarıdan verilebilir (başka bir çeviri API'si ile değiştirmek için).</summary>
        public MainForm(ICeviriServisi servis)
        {
            _servis = servis ?? throw new ArgumentNullException(nameof(servis));
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            foreach (Dil dil in Dil.Liste)
            {
                cmbKaynak.Items.Add(dil);
                cmbHedef.Items.Add(dil);
            }
            cmbKaynak.SelectedIndex = 0; // Türkçe
            cmbHedef.SelectedIndex = 1;  // İngilizce

            txtKaynak.MaxLength = _servis.AzamiKarakter;
            KarakterSayisiniGuncelle();
            DurumYaz("Hazır. Servis: " + _servis.Ad);
            ArayuzuAyarla(false);
        }

        // ---------- Çeviri ----------

        private async void btnCevir_Click(object sender, EventArgs e)
        {
            await CeviriYapAsync();
        }

        private async Task CeviriYapAsync()
        {
            if (_iptalKaynagi != null)
            {
                return; // Zaten bir istek sürüyor.
            }

            var kaynak = cmbKaynak.SelectedItem as Dil;
            var hedef = cmbHedef.SelectedItem as Dil;

            _iptalKaynagi = new CancellationTokenSource();
            ArayuzuAyarla(true);

            // Önceki çeviri, yeni istek başarısız olursa yanlış dilde kalmasın diye temizlenir.
            txtHedef.Clear();
            DurumYaz("Çevriliyor...");

            try
            {
                CeviriSonucu sonuc = await _servis.CevirAsync(txtKaynak.Text, kaynak, hedef, _iptalKaynagi.Token);

                txtHedef.Text = sonuc.CevrilmisMetin;
                _gecmis.Ekle(sonuc);
                GecmiseSatirEkle(sonuc);
                DurumYaz("Çeviri tamamlandı (" + sonuc.DilYonu + ").");
            }
            catch (OperationCanceledException)
            {
                DurumYaz("Çeviri iptal edildi.");
            }
            catch (CeviriHatasi ex)
            {
                DurumYaz("Hata: " + ex.Message);
                MessageBox.Show(this, ex.Message, "Çeviri yapılamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                _iptalKaynagi.Dispose();
                _iptalKaynagi = null;
                ArayuzuAyarla(false);
            }
        }

        private void btnIptal_Click(object sender, EventArgs e)
        {
            _iptalKaynagi?.Cancel();
        }

        /// <summary>İstek sürerken çeviri ile ilgili kontroller kilitlenir, ilerleme çubuğu döner.</summary>
        private void ArayuzuAyarla(bool istekSuruyor)
        {
            btnCevir.Enabled = !istekSuruyor;
            btnIptal.Enabled = istekSuruyor;
            cmbKaynak.Enabled = !istekSuruyor;
            cmbHedef.Enabled = !istekSuruyor;
            btnDegistir.Enabled = !istekSuruyor;
            txtKaynak.ReadOnly = istekSuruyor;
            prgIstek.Visible = istekSuruyor;
        }

        // ---------- Diğer kontroller ----------

        /// <summary>Kaynak ve hedef dili (ve metinleri) yer değiştirir.</summary>
        private void btnDegistir_Click(object sender, EventArgs e)
        {
            int kaynakIndeks = cmbKaynak.SelectedIndex;
            cmbKaynak.SelectedIndex = cmbHedef.SelectedIndex;
            cmbHedef.SelectedIndex = kaynakIndeks;

            if (txtHedef.TextLength > 0)
            {
                string cevrilen = txtHedef.Text;
                txtHedef.Text = txtKaynak.Text;
                txtKaynak.Text = cevrilen.Length > txtKaynak.MaxLength
                    ? cevrilen.Substring(0, txtKaynak.MaxLength)
                    : cevrilen;
            }
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            txtKaynak.Clear();
            txtHedef.Clear();
            txtKaynak.Focus();
        }

        private void btnKopyala_Click(object sender, EventArgs e)
        {
            if (txtHedef.TextLength == 0)
            {
                DurumYaz("Kopyalanacak bir çeviri yok.");
                return;
            }
            Clipboard.SetText(txtHedef.Text);
            DurumYaz("Çeviri panoya kopyalandı.");
        }

        private void txtKaynak_TextChanged(object sender, EventArgs e)
        {
            KarakterSayisiniGuncelle();
        }

        /// <summary>Ctrl+Enter ile çeviri.</summary>
        private async void txtKaynak_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                await CeviriYapAsync();
            }
        }

        private void KarakterSayisiniGuncelle()
        {
            lblKarakter.Text = txtKaynak.TextLength + " / " + _servis.AzamiKarakter + " karakter";
        }

        private void DurumYaz(string mesaj)
        {
            lblDurum.Text = mesaj;
        }

        // ---------- Geçmiş ----------

        private void GecmiseSatirEkle(CeviriSonucu sonuc)
        {
            var satir = new ListViewItem(sonuc.Zaman.ToString("HH:mm:ss"));
            satir.SubItems.Add(sonuc.DilYonu);
            satir.SubItems.Add(sonuc.KaynakMetin);
            satir.SubItems.Add(sonuc.CevrilmisMetin);
            satir.Tag = sonuc;

            lvGecmis.Items.Insert(0, satir); // En yeni çeviri en üstte
            grpGecmis.Text = "Çeviri Geçmişi (" + _gecmis.Sayi + ")";
        }

        /// <summary>Geçmişteki bir çeviriye çift tıklanınca metinler ve diller geri yüklenir.</summary>
        private void lvGecmis_DoubleClick(object sender, EventArgs e)
        {
            if (lvGecmis.SelectedItems.Count == 0 || !(lvGecmis.SelectedItems[0].Tag is CeviriSonucu sonuc))
            {
                return;
            }

            cmbKaynak.SelectedItem = sonuc.KaynakDil;
            cmbHedef.SelectedItem = sonuc.HedefDil;
            txtKaynak.Text = sonuc.KaynakMetin;
            txtHedef.Text = sonuc.CevrilmisMetin;
            DurumYaz("Geçmişten yüklendi: " + sonuc.DilYonu);
        }

        private void btnGecmisiKaydet_Click(object sender, EventArgs e)
        {
            if (_gecmis.Sayi == 0)
            {
                MessageBox.Show(this, "Kaydedilecek çeviri yok.", "Geçmiş", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var dialog = new SaveFileDialog())
            {
                dialog.Filter = "Metin dosyası (*.txt)|*.txt";
                dialog.FileName = "ceviri-gecmisi-" + DateTime.Now.ToString("yyyyMMdd-HHmm") + ".txt";
                if (dialog.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    _gecmis.DosyayaKaydet(dialog.FileName);
                    DurumYaz("Geçmiş kaydedildi: " + dialog.FileName);
                }
                catch (Exception ex) when (ex is System.IO.IOException || ex is UnauthorizedAccessException)
                {
                    MessageBox.Show(this, "Dosya kaydedilemedi:\n" + ex.Message, "Geçmiş",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnGecmisiTemizle_Click(object sender, EventArgs e)
        {
            if (_gecmis.Sayi == 0)
            {
                return;
            }
            if (MessageBox.Show(this, "Çeviri geçmişi temizlensin mi?", "Geçmiş",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            _gecmis.Temizle();
            lvGecmis.Items.Clear();
            grpGecmis.Text = "Çeviri Geçmişi (0)";
            DurumYaz("Geçmiş temizlendi.");
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            _iptalKaynagi?.Cancel();
        }
    }
}
