#nullable disable
namespace SporSalonu.UI
{
    partial class AnaForm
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
            components = new System.ComponentModel.Container();
            ribbon = new DevExpress.XtraBars.Ribbon.RibbonControl();
            btnOzet = new DevExpress.XtraBars.BarButtonItem();
            btnUyeler = new DevExpress.XtraBars.BarButtonItem();
            btnYeni = new DevExpress.XtraBars.BarButtonItem();
            btnDuzenle = new DevExpress.XtraBars.BarButtonItem();
            btnSil = new DevExpress.XtraBars.BarButtonItem();
            btnYenile = new DevExpress.XtraBars.BarButtonItem();
            btnExcel = new DevExpress.XtraBars.BarButtonItem();
            lblDurum = new DevExpress.XtraBars.BarStaticItem();
            lblTarih = new DevExpress.XtraBars.BarStaticItem();
            btnOrnekVeri = new DevExpress.XtraBars.BarButtonItem();
            sayfaAna = new DevExpress.XtraBars.Ribbon.RibbonPage();
            grupEkranlar = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            grupKayit = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            grupAraclar = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            durumCubugu = new DevExpress.XtraBars.Ribbon.RibbonStatusBar();
            sekmeYonetici = new DevExpress.XtraTabbedMdi.XtraTabbedMdiManager(components);
            ((System.ComponentModel.ISupportInitialize)ribbon).BeginInit();
            ((System.ComponentModel.ISupportInitialize)sekmeYonetici).BeginInit();
            SuspendLayout();
            //
            // ribbon
            //
            ribbon.ExpandCollapseItem.Id = 0;
            ribbon.Items.AddRange(new DevExpress.XtraBars.BarItem[] { ribbon.ExpandCollapseItem, btnOzet, btnUyeler, btnYeni, btnDuzenle, btnSil, btnYenile, btnExcel, lblDurum, lblTarih, btnOrnekVeri });
            ribbon.Location = new System.Drawing.Point(0, 0);
            ribbon.MaxItemId = 11;
            ribbon.Name = "ribbon";
            ribbon.Pages.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPage[] { sayfaAna });
            ribbon.ShowApplicationButton = DevExpress.Utils.DefaultBoolean.False;
            ribbon.ShowToolbarCustomizeItem = false;
            ribbon.Size = new System.Drawing.Size(1280, 158);
            ribbon.StatusBar = durumCubugu;
            ribbon.Toolbar.ShowCustomizeItem = false;
            //
            // btnOzet
            //
            btnOzet.Caption = "Özet";
            btnOzet.Id = 1;
            btnOzet.Name = "btnOzet";
            btnOzet.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnOzet.ItemClick += btnOzet_ItemClick;
            //
            // btnUyeler
            //
            btnUyeler.Caption = "Üyeler";
            btnUyeler.Id = 2;
            btnUyeler.Name = "btnUyeler";
            btnUyeler.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnUyeler.ItemClick += btnUyeler_ItemClick;
            //
            // btnYeni
            //
            btnYeni.Caption = "Yeni";
            btnYeni.Id = 3;
            btnYeni.ItemShortcut = new DevExpress.XtraBars.BarShortcut(System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.N);
            btnYeni.Name = "btnYeni";
            btnYeni.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnYeni.ItemClick += btnYeni_ItemClick;
            //
            // btnDuzenle
            //
            btnDuzenle.Caption = "Düzenle";
            btnDuzenle.Id = 4;
            btnDuzenle.Name = "btnDuzenle";
            btnDuzenle.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnDuzenle.ItemClick += btnDuzenle_ItemClick;
            //
            // btnSil
            //
            btnSil.Caption = "Sil";
            btnSil.Id = 5;
            btnSil.Name = "btnSil";
            btnSil.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnSil.ItemClick += btnSil_ItemClick;
            //
            // btnYenile
            //
            btnYenile.Caption = "Yenile";
            btnYenile.Id = 6;
            btnYenile.ItemShortcut = new DevExpress.XtraBars.BarShortcut(System.Windows.Forms.Keys.F5);
            btnYenile.Name = "btnYenile";
            btnYenile.ItemClick += btnYenile_ItemClick;
            //
            // btnExcel
            //
            btnExcel.Caption = "Excel'e aktar";
            btnExcel.Id = 7;
            btnExcel.Name = "btnExcel";
            btnExcel.ItemClick += btnExcel_ItemClick;
            //
            // lblDurum
            //
            lblDurum.Caption = "Hazır";
            lblDurum.Id = 8;
            lblDurum.Name = "lblDurum";
            //
            // lblTarih
            //
            lblTarih.Alignment = DevExpress.XtraBars.BarItemLinkAlignment.Right;
            lblTarih.Id = 9;
            lblTarih.Name = "lblTarih";
            //
            // btnOrnekVeri
            //
            btnOrnekVeri.Caption = "Örnek veri yükle";
            btnOrnekVeri.Id = 10;
            btnOrnekVeri.Name = "btnOrnekVeri";
            btnOrnekVeri.ItemClick += btnOrnekVeri_ItemClick;
            //
            // sayfaAna
            //
            sayfaAna.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] { grupEkranlar, grupKayit, grupAraclar });
            sayfaAna.Name = "sayfaAna";
            sayfaAna.Text = "Ana Sayfa";
            //
            // grupEkranlar
            //
            grupEkranlar.ItemLinks.Add(btnOzet);
            grupEkranlar.ItemLinks.Add(btnUyeler);
            grupEkranlar.Name = "grupEkranlar";
            grupEkranlar.Text = "Ekranlar";
            //
            // grupKayit
            //
            grupKayit.ItemLinks.Add(btnYeni);
            grupKayit.ItemLinks.Add(btnDuzenle);
            grupKayit.ItemLinks.Add(btnSil);
            grupKayit.ItemLinks.Add(btnYenile);
            grupKayit.ItemLinks.Add(btnExcel);
            grupKayit.Name = "grupKayit";
            grupKayit.Text = "Kayıt";
            //
            // grupAraclar
            //
            grupAraclar.ItemLinks.Add(btnOrnekVeri);
            grupAraclar.Name = "grupAraclar";
            grupAraclar.Text = "Araçlar";
            //
            // durumCubugu
            //
            durumCubugu.ItemLinks.Add(lblDurum);
            durumCubugu.ItemLinks.Add(lblTarih);
            durumCubugu.Location = new System.Drawing.Point(0, 776);
            durumCubugu.Name = "durumCubugu";
            durumCubugu.Ribbon = ribbon;
            durumCubugu.Size = new System.Drawing.Size(1280, 24);
            //
            // sekmeYonetici
            //
            sekmeYonetici.ClosePageButtonShowMode = DevExpress.XtraTab.ClosePageButtonShowMode.InAllTabPageHeaders;
            sekmeYonetici.MdiParent = this;
            sekmeYonetici.SelectedPageChanged += sekmeYonetici_SelectedPageChanged;
            //
            // AnaForm
            //
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1280, 800);
            Controls.Add(durumCubugu);
            Controls.Add(ribbon);
            IsMdiContainer = true;
            Name = "AnaForm";
            Ribbon = ribbon;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            StatusBar = durumCubugu;
            Text = "Spor Salonu Yönetim Sistemi";
            WindowState = System.Windows.Forms.FormWindowState.Maximized;
            Load += AnaForm_Load;
            ((System.ComponentModel.ISupportInitialize)ribbon).EndInit();
            ((System.ComponentModel.ISupportInitialize)sekmeYonetici).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraBars.Ribbon.RibbonControl ribbon;
        private DevExpress.XtraBars.Ribbon.RibbonPage sayfaAna;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup grupEkranlar;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup grupKayit;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup grupAraclar;
        private DevExpress.XtraBars.BarButtonItem btnOrnekVeri;
        private DevExpress.XtraBars.Ribbon.RibbonStatusBar durumCubugu;
        private DevExpress.XtraBars.BarButtonItem btnOzet;
        private DevExpress.XtraBars.BarButtonItem btnUyeler;
        private DevExpress.XtraBars.BarButtonItem btnYeni;
        private DevExpress.XtraBars.BarButtonItem btnDuzenle;
        private DevExpress.XtraBars.BarButtonItem btnSil;
        private DevExpress.XtraBars.BarButtonItem btnYenile;
        private DevExpress.XtraBars.BarButtonItem btnExcel;
        private DevExpress.XtraBars.BarStaticItem lblDurum;
        private DevExpress.XtraBars.BarStaticItem lblTarih;
        private DevExpress.XtraTabbedMdi.XtraTabbedMdiManager sekmeYonetici;
    }
}
