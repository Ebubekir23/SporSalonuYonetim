using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.DXErrorProvider;
using SporSalonu.Core.Istisnalar;
using SporSalonu.Core.Varliklar;
using SporSalonu.UI.Altyapi;

namespace SporSalonu.UI.Ekranlar
{
    // Yeni üye ekleme ve var olan üyeyi düzenleme penceresi.
    // Kontroller servis katmanında (Dogrulayici) yapılır; hata gelirse ilgili kutu kırmızı işaretlenir.
    public partial class UyeDuzenleForm : XtraForm
    {
        private readonly Uye? duzenlenen;

        public int KaydedilenId { get; private set; }

        // uye null ise yeni kayıt
        public UyeDuzenleForm(Uye? uye)
        {
            InitializeComponent();
            duzenlenen = uye;
        }

        private void UyeDuzenleForm_Load(object? sender, EventArgs e)
        {
            cmbCinsiyet.Properties.Items.Add(new ImageComboBoxItem("Belirtilmedi", Cinsiyet.Belirtilmedi));
            cmbCinsiyet.Properties.Items.Add(new ImageComboBoxItem("Kadın", Cinsiyet.Kadin));
            cmbCinsiyet.Properties.Items.Add(new ImageComboBoxItem("Erkek", Cinsiyet.Erkek));
            dtDogum.Properties.MaxValue = DateTime.Today;

            if (duzenlenen == null)
            {
                Text = "Yeni üye";
                cmbCinsiyet.EditValue = Cinsiyet.Belirtilmedi;
                chkAktif.Checked = true;
                chkAktif.Enabled = false; // yeni üye her zaman aktif başlar
                return;
            }

            Text = "Üye düzenle - " + duzenlenen.AdSoyad;
            txtAd.Text = duzenlenen.Ad;
            txtSoyad.Text = duzenlenen.Soyad;
            txtTelefon.Text = duzenlenen.Telefon;
            txtEposta.Text = duzenlenen.Eposta;
            dtDogum.DateTime = duzenlenen.DogumTarihi.ToDateTime(TimeOnly.MinValue);
            cmbCinsiyet.EditValue = duzenlenen.Cinsiyet;
            spnBoy.EditValue = duzenlenen.BoyCm;
            memNotlar.Text = duzenlenen.Notlar;
            chkAktif.Checked = duzenlenen.Aktif;
        }

        private async void btnKaydet_Click(object? sender, EventArgs e)
        {
            hataSaglayici.ClearErrors();
            if (dtDogum.EditValue == null)
            {
                IsaretleVeUyar(dtDogum, "Doğum tarihi boş bırakılamaz.");
                return;
            }

            // Düzenlemede asıl nesneye dokunulmaz; kayıt başarısız olursa listedeki veri bozulmasın
            Uye uye = new Uye
            {
                Id = duzenlenen?.Id ?? 0,
                Ad = txtAd.Text,
                Soyad = txtSoyad.Text,
                Telefon = txtTelefon.Text,
                Eposta = txtEposta.Text,
                DogumTarihi = DateOnly.FromDateTime(dtDogum.DateTime),
                Cinsiyet = cmbCinsiyet.EditValue is Cinsiyet c ? c : Cinsiyet.Belirtilmedi,
                BoyCm = spnBoy.EditValue == null || Convert.ToInt32(spnBoy.EditValue) == 0 ? null : Convert.ToInt32(spnBoy.EditValue),
                Notlar = string.IsNullOrWhiteSpace(memNotlar.Text) ? null : memNotlar.Text.Trim(),
                Aktif = chkAktif.Checked
            };
            if (duzenlenen != null)
            {
                uye.KayitTarihi = duzenlenen.KayitTarihi;
                uye.OlusturmaTarihi = duzenlenen.OlusturmaTarihi;
            }

            btnKaydet.Enabled = false;
            try
            {
                using Oturum oturum = new Oturum();
                if (duzenlenen == null)
                    await oturum.Uyeler.EkleAsync(uye);
                else
                    await oturum.Uyeler.GuncelleAsync(uye);

                KaydedilenId = uye.Id;
                DialogResult = DialogResult.OK;
            }
            catch (DogrulamaHatasi hata)
            {
                IsaretleVeUyar(AlanKontrolu(hata.Alan), hata.Message);
            }
            catch (IsKuraliHatasi hata) when (hata.Message.Contains("numarasıyla"))
            {
                IsaretleVeUyar(txtTelefon, hata.Message);
            }
            catch (Exception hata)
            {
                Mesaj.Hata(this, hata);
            }
            finally
            {
                btnKaydet.Enabled = true;
            }
        }

        // Servisten gelen alan adını formdaki kutuya eşler
        private BaseEdit? AlanKontrolu(string alan)
        {
            return alan switch
            {
                "Ad" => txtAd,
                "Soyad" => txtSoyad,
                "Telefon" => txtTelefon,
                "E-posta" => txtEposta,
                "Doğum tarihi" => dtDogum,
                "Boy" => spnBoy,
                _ => null
            };
        }

        private void IsaretleVeUyar(BaseEdit? kutu, string mesaj)
        {
            if (kutu != null)
            {
                hataSaglayici.SetError(kutu, mesaj, ErrorType.Critical);
                kutu.Focus();
            }
            Mesaj.Uyari(this, mesaj);
        }
    }
}
