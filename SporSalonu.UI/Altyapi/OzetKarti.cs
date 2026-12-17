using System.ComponentModel;
using DevExpress.XtraEditors;

namespace SporSalonu.UI.Altyapi
{
    // Özet ekranındaki renkli bilgi kutusu: üstte başlık, ortada büyük değer, altta açıklama.
    // PanelControl'den kalıtım alır; aynı kart sınıfı farklı bilgiler için tekrar tekrar kullanılır.
    public class OzetKarti : PanelControl
    {
        private readonly LabelControl lblBaslik = new LabelControl();
        private readonly LabelControl lblDeger = new LabelControl();
        private readonly LabelControl lblAciklama = new LabelControl();

        public OzetKarti(string baslik, Color renk)
        {
            Width = 230;
            Margin = new Padding(8);
            Padding = new Padding(14, 10, 14, 10);
            BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            Appearance.BackColor = renk;
            Appearance.Options.UseBackColor = true;

            // Etiketler üst üste dizilir; yükseklikleri yazı tipine göre kendiliğinden hesaplanır
            // (Dock = Top olan kontrollerde en son eklenen en üstte durur)
            Hazirla(lblAciklama, new Font("Segoe UI", 9F));
            Hazirla(lblDeger, new Font("Segoe UI Semibold", 22F));
            Hazirla(lblBaslik, new Font("Segoe UI", 10F));
            lblBaslik.Text = baslik;
            YuksekligiAyarla();
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Deger
        {
            get { return lblDeger.Text; }
            set { lblDeger.Text = value; YuksekligiAyarla(); }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Aciklama
        {
            get { return lblAciklama.Text; }
            set { lblAciklama.Text = value; YuksekligiAyarla(); }
        }

        // Kartın yüksekliği içindeki yazıların yüksekliğine göre ayarlanır (ekran ölçeği %125/%150 olsa da yazı kesilmez)
        private void YuksekligiAyarla()
        {
            Height = Padding.Vertical + lblBaslik.Height + lblDeger.Height + lblAciklama.Height;
        }

        private void Hazirla(LabelControl etiket, Font yazi)
        {
            etiket.AutoSizeMode = LabelAutoSizeMode.Vertical;
            etiket.Dock = DockStyle.Top;
            etiket.Appearance.Font = yazi;
            etiket.Appearance.ForeColor = Color.White;
            etiket.Appearance.Options.UseFont = true;
            etiket.Appearance.Options.UseForeColor = true;
            etiket.Text = " ";
            Controls.Add(etiket);
        }
    }
}
