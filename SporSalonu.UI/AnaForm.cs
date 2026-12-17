using DevExpress.XtraBars;
using DevExpress.XtraBars.Ribbon;
using SporSalonu.UI.Altyapi;
using SporSalonu.UI.Ekranlar;

namespace SporSalonu.UI
{
    // Ana pencere: üstte Ribbon menü, ortada sekmeler hâlinde açılan ekranlar, altta durum çubuğu
    public partial class AnaForm : RibbonForm
    {
        public AnaForm()
        {
            InitializeComponent();

            Ikonlar.Ata(btnOzet, "business objects/bo_dashboard.svg");
            Ikonlar.Ata(btnUyeler, "outlook inspired/customers.svg");
            Ikonlar.Ata(btnYeni, "actions/new.svg");
            Ikonlar.Ata(btnDuzenle, "icon builder/actions_edit.svg");
            Ikonlar.Ata(btnSil, "icon builder/actions_delete.svg");
            Ikonlar.Ata(btnYenile, "icon builder/actions_refresh.svg");
            Ikonlar.Ata(btnExcel, "export/exporttoxlsx.svg");
            Ikonlar.Ata(btnOrnekVeri, "actions/open.svg");
        }

        private void AnaForm_Load(object? sender, EventArgs e)
        {
            lblTarih.Caption = DateTime.Today.ToString("d MMMM yyyy, dddd");
            EkraniAc<OzetEkrani>();
            KayitDugmeleriniGuncelle();
        }

        // Ekran zaten açıksa o sekmeye geçer, değilse yeni sekme açar (generic metot)
        private T EkraniAc<T>() where T : Form, new()
        {
            foreach (Form acik in MdiChildren)
            {
                if (acik is T mevcut)
                {
                    mevcut.Activate();
                    return mevcut;
                }
            }

            T ekran = new T { MdiParent = this };
            if (ekran is IKayitEkrani kayitEkrani)
                kayitEkrani.DurumDegisti += (s, e) => KayitDugmeleriniGuncelle();
            ekran.FormClosed += (s, e) => KayitDugmeleriniGuncelle();
            ekran.Show();
            return ekran;
        }

        private IKayitEkrani? AktifKayitEkrani
        {
            get { return ActiveMdiChild as IKayitEkrani; }
        }

        private void KayitDugmeleriniGuncelle()
        {
            IKayitEkrani? ekran = AktifKayitEkrani;
            btnYeni.Enabled = ekran != null && ekran.YeniDestekleniyor;
            btnDuzenle.Enabled = ekran != null && ekran.SecimVar;
            btnSil.Enabled = ekran != null && ekran.SecimVar;
            btnYenile.Enabled = ActiveMdiChild is IKayitEkrani or OzetEkrani;
            btnExcel.Enabled = ekran != null;
            lblDurum.Caption = ActiveMdiChild?.Text ?? "Hazır";
        }

        private void sekmeYonetici_SelectedPageChanged(object? sender, EventArgs e)
        {
            KayitDugmeleriniGuncelle();
        }

        private void btnOzet_ItemClick(object? sender, ItemClickEventArgs e)
        {
            EkraniAc<OzetEkrani>();
        }

        private void btnUyeler_ItemClick(object? sender, ItemClickEventArgs e)
        {
            EkraniAc<UyelerEkrani>();
        }

        private async void btnYeni_ItemClick(object? sender, ItemClickEventArgs e)
        {
            if (AktifKayitEkrani != null)
                await AktifKayitEkrani.YeniAsync();
        }

        private async void btnDuzenle_ItemClick(object? sender, ItemClickEventArgs e)
        {
            if (AktifKayitEkrani != null)
                await AktifKayitEkrani.DuzenleAsync();
        }

        private async void btnSil_ItemClick(object? sender, ItemClickEventArgs e)
        {
            if (AktifKayitEkrani != null)
                await AktifKayitEkrani.SilAsync();
        }

        private async void btnYenile_ItemClick(object? sender, ItemClickEventArgs e)
        {
            if (AktifKayitEkrani != null)
                await AktifKayitEkrani.YenileAsync();
            else if (ActiveMdiChild is OzetEkrani ozet)
                await ozet.YukleAsync();
        }

        private async void btnOrnekVeri_ItemClick(object? sender, ItemClickEventArgs e)
        {
            if (!Mesaj.Onay(this, "Boş veritabanına demo için örnek üyeler, üyelikler, ödemeler, dersler, girişler ve ölçümler eklensin mi?"))
                return;

            btnOrnekVeri.Enabled = false;
            UseWaitCursor = true;
            try
            {
                Progress<string> ilerleme = new Progress<string>(m => lblDurum.Caption = "Örnek veri: " + m);
                string sonuc = await new OrnekVeri(DateTime.Now).OlusturAsync(ilerleme);
                lblDurum.Caption = "Örnek veri yüklendi";
                Mesaj.Bilgi(this, sonuc);

                // Açık ekranlar yeni verileri göstersin
                foreach (Form ekran in MdiChildren)
                {
                    if (ekran is IKayitEkrani kayitEkrani)
                        await kayitEkrani.YenileAsync();
                    else if (ekran is OzetEkrani ozet)
                        await ozet.YukleAsync();
                }
            }
            catch (Exception hata)
            {
                lblDurum.Caption = "Örnek veri yüklenemedi";
                Mesaj.Hata(this, hata);
            }
            finally
            {
                UseWaitCursor = false;
                btnOrnekVeri.Enabled = true;
            }
        }

        private void btnExcel_ItemClick(object? sender, ItemClickEventArgs e)
        {
            IKayitEkrani? ekran = AktifKayitEkrani;
            if (ekran == null)
                return;

            using SaveFileDialog pencere = new SaveFileDialog
            {
                Filter = "Excel dosyası (*.xlsx)|*.xlsx",
                FileName = $"{ekran.Baslik}_{DateTime.Now:yyyyMMdd_HHmm}.xlsx"
            };
            if (pencere.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                ekran.DisaAktar(pencere.FileName);
                lblDurum.Caption = "Kaydedildi: " + pencere.FileName;
            }
            catch (Exception hata) when (hata is System.IO.IOException or UnauthorizedAccessException)
            {
                Mesaj.Uyari(this, "Dosya kaydedilemedi. Dosya Excel'de açıksa kapatıp tekrar deneyin.\n\n" + hata.Message);
            }
        }
    }
}
