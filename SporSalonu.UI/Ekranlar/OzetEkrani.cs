using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using SporSalonu.Core.Raporlar;
using SporSalonu.UI.Altyapi;

namespace SporSalonu.UI.Ekranlar
{
    // Program açılınca görünen özet: salonun bugünkü durumu ve bu yılın aylık geliri
    public partial class OzetEkrani : XtraForm
    {
        private readonly OzetKarti kartAktifUye = new OzetKarti("Aktif üyelik", Color.FromArgb(37, 99, 235));
        private readonly OzetKarti kartSalonda = new OzetKarti("Şu an salonda", Color.FromArgb(13, 148, 136));
        private readonly OzetKarti kartBugunGiris = new OzetKarti("Bugünkü giriş", Color.FromArgb(79, 70, 229));
        private readonly OzetKarti kartBuAyGelir = new OzetKarti("Bu ay gelir", Color.FromArgb(22, 163, 74));
        private readonly OzetKarti kartAlacak = new OzetKarti("Toplam alacak", Color.FromArgb(220, 38, 38));
        private readonly OzetKarti kartBitecek = new OzetKarti("7 gün içinde bitecek", Color.FromArgb(217, 119, 6));

        public OzetEkrani()
        {
            InitializeComponent();
            pnlKartlar.Controls.AddRange(new Control[] { kartAktifUye, kartSalonda, kartBugunGiris, kartBuAyGelir, kartAlacak, kartBitecek });
        }

        private async void OzetEkrani_Load(object? sender, EventArgs e)
        {
            await YukleAsync();
        }

        public async Task YukleAsync()
        {
            try
            {
                UseWaitCursor = true;
                using Oturum oturum = new Oturum();
                GenelOzet ozet = await oturum.Raporlar.GenelOzetAsync();
                List<AylikGelirSatiri> gelir = await oturum.Raporlar.AylikGelirAsync(DateTime.Today.Year);

                kartAktifUye.Deger = ozet.AktifUyelikliUye.ToString();
                kartAktifUye.Aciklama = $"Toplam {ozet.ToplamUye} kayıtlı üye";
                kartSalonda.Deger = ozet.SuAnSalonda.ToString();
                kartSalonda.Aciklama = "Giriş yapıp çıkmayan";
                kartBugunGiris.Deger = ozet.BugunGiris.ToString();
                kartBugunGiris.Aciklama = DateTime.Today.ToString("d MMMM dddd");
                kartBuAyGelir.Deger = ozet.BuAyGelir.ToString("C0");
                kartBuAyGelir.Aciklama = "Geçen ay: " + ozet.GecenAyGelir.ToString("C0");
                kartAlacak.Deger = ozet.ToplamAlacak.ToString("C0");
                kartAlacak.Aciklama = $"{ozet.BorcluUyeSayisi} borçlu üye";
                kartBitecek.Deger = ozet.BuHaftaBitecekUyelik.ToString();
                kartBitecek.Aciklama = "Yenileme hatırlatması yap";

                GrafigiCiz(gelir);
            }
            catch (Exception hata)
            {
                Mesaj.Hata(this, hata);
            }
            finally
            {
                UseWaitCursor = false;
            }
        }

        private void GrafigiCiz(List<AylikGelirSatiri> gelir)
        {
            grafik.Series.Clear();
            grafik.Titles.Clear();
            grafik.Titles.Add(new ChartTitle { Text = $"{DateTime.Today.Year} aylık gelir (TL)" });

            // Ödeme yöntemlerine göre üst üste yığılmış sütunlar
            foreach ((string ad, Func<AylikGelirSatiri, decimal> deger) in new (string, Func<AylikGelirSatiri, decimal>)[]
            {
                ("Nakit", s => s.Nakit),
                ("Kredi kartı", s => s.KrediKarti),
                ("Havale", s => s.Havale)
            })
            {
                Series seri = new Series(ad, ViewType.StackedBar);
                foreach (AylikGelirSatiri satir in gelir)
                    seri.Points.Add(new SeriesPoint(satir.AyAdi.Substring(0, 3), (double)deger(satir)));
                grafik.Series.Add(seri);
            }

            grafik.Legend.AlignmentHorizontal = LegendAlignmentHorizontal.Right;
            if (grafik.Diagram is XYDiagram diyagram)
            {
                diyagram.AxisY.Label.TextPattern = "{V:N0}";
                diyagram.AxisY.WholeRange.AlwaysShowZeroLevel = true; // sütunlar sıfırdan başlasın
            }
        }
    }
}
