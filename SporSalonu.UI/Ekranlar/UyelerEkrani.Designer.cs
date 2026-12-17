#nullable disable
namespace SporSalonu.UI.Ekranlar
{
    partial class UyelerEkrani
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
            grid = new DevExpress.XtraGrid.GridControl();
            gorunum = new DevExpress.XtraGrid.Views.Grid.GridView();
            colAd = new DevExpress.XtraGrid.Columns.GridColumn();
            colSoyad = new DevExpress.XtraGrid.Columns.GridColumn();
            colTelefon = new DevExpress.XtraGrid.Columns.GridColumn();
            colEposta = new DevExpress.XtraGrid.Columns.GridColumn();
            colDogumTarihi = new DevExpress.XtraGrid.Columns.GridColumn();
            colYas = new DevExpress.XtraGrid.Columns.GridColumn();
            colCinsiyet = new DevExpress.XtraGrid.Columns.GridColumn();
            colKayitTarihi = new DevExpress.XtraGrid.Columns.GridColumn();
            colAktif = new DevExpress.XtraGrid.Columns.GridColumn();
            ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gorunum).BeginInit();
            SuspendLayout();
            //
            // grid
            //
            grid.Dock = System.Windows.Forms.DockStyle.Fill;
            grid.Location = new System.Drawing.Point(0, 0);
            grid.MainView = gorunum;
            grid.Name = "grid";
            grid.Size = new System.Drawing.Size(1000, 600);
            grid.TabIndex = 0;
            grid.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gorunum });
            //
            // gorunum
            //
            gorunum.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { colAd, colSoyad, colTelefon, colEposta, colDogumTarihi, colYas, colCinsiyet, colKayitTarihi, colAktif });
            gorunum.GridControl = grid;
            gorunum.Name = "gorunum";
            gorunum.OptionsBehavior.Editable = false;
            gorunum.OptionsFind.AlwaysVisible = true;
            gorunum.OptionsFind.FindNullPrompt = "Ad, soyad veya telefonla ara...";
            gorunum.OptionsSelection.EnableAppearanceFocusedCell = false;
            gorunum.OptionsView.ShowFooter = true;
            gorunum.GroupPanelText = "Gruplamak için bir sütun başlığını buraya sürükleyin";
            gorunum.CustomUnboundColumnData += gorunum_CustomUnboundColumnData;
            gorunum.RowStyle += gorunum_RowStyle;
            gorunum.CustomColumnDisplayText += gorunum_CustomColumnDisplayText;
            gorunum.OptionsDetail.EnableMasterViewMode = false;
            gorunum.FocusedRowChanged += gorunum_FocusedRowChanged;
            gorunum.DoubleClick += gorunum_DoubleClick;
            //
            // colAd
            //
            colAd.Caption = "Ad";
            colAd.FieldName = "Ad";
            colAd.Name = "colAd";
            colAd.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] { new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Count, "Ad", "{0} üye") });
            colAd.Visible = true;
            colAd.VisibleIndex = 0;
            //
            // colSoyad
            //
            colSoyad.Caption = "Soyad";
            colSoyad.FieldName = "Soyad";
            colSoyad.Name = "colSoyad";
            colSoyad.Visible = true;
            colSoyad.VisibleIndex = 1;
            //
            // colTelefon
            //
            colTelefon.Caption = "Telefon";
            colTelefon.FieldName = "Telefon";
            colTelefon.Name = "colTelefon";
            colTelefon.Visible = true;
            colTelefon.VisibleIndex = 2;
            //
            // colEposta
            //
            colEposta.Caption = "E-posta";
            colEposta.FieldName = "Eposta";
            colEposta.Name = "colEposta";
            colEposta.Visible = true;
            colEposta.VisibleIndex = 3;
            //
            // colDogumTarihi
            //
            colDogumTarihi.Caption = "Doğum tarihi";
            colDogumTarihi.FieldName = "DogumTarihi";
            colDogumTarihi.Name = "colDogumTarihi";
            colDogumTarihi.Visible = true;
            colDogumTarihi.VisibleIndex = 4;
            //
            // colYas
            //
            colYas.Caption = "Yaş";
            colYas.FieldName = "Yas";
            colYas.Name = "colYas";
            colYas.UnboundDataType = typeof(int);
            colYas.Visible = true;
            colYas.VisibleIndex = 5;
            colYas.Width = 50;
            //
            // colCinsiyet
            //
            colCinsiyet.Caption = "Cinsiyet";
            colCinsiyet.FieldName = "Cinsiyet";
            colCinsiyet.Name = "colCinsiyet";
            colCinsiyet.Visible = true;
            colCinsiyet.VisibleIndex = 6;
            //
            // colKayitTarihi
            //
            colKayitTarihi.Caption = "Kayıt tarihi";
            colKayitTarihi.FieldName = "KayitTarihi";
            colKayitTarihi.Name = "colKayitTarihi";
            colKayitTarihi.Visible = true;
            colKayitTarihi.VisibleIndex = 7;
            //
            // colAktif
            //
            colAktif.Caption = "Aktif";
            colAktif.FieldName = "Aktif";
            colAktif.Name = "colAktif";
            colAktif.Visible = true;
            colAktif.VisibleIndex = 8;
            colAktif.Width = 50;
            //
            // UyelerEkrani
            //
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1000, 600);
            Controls.Add(grid);
            Name = "UyelerEkrani";
            Text = "Üyeler";
            Load += UyelerEkrani_Load;
            ((System.ComponentModel.ISupportInitialize)grid).EndInit();
            ((System.ComponentModel.ISupportInitialize)gorunum).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraGrid.GridControl grid;
        private DevExpress.XtraGrid.Views.Grid.GridView gorunum;
        private DevExpress.XtraGrid.Columns.GridColumn colAd;
        private DevExpress.XtraGrid.Columns.GridColumn colSoyad;
        private DevExpress.XtraGrid.Columns.GridColumn colTelefon;
        private DevExpress.XtraGrid.Columns.GridColumn colEposta;
        private DevExpress.XtraGrid.Columns.GridColumn colDogumTarihi;
        private DevExpress.XtraGrid.Columns.GridColumn colYas;
        private DevExpress.XtraGrid.Columns.GridColumn colCinsiyet;
        private DevExpress.XtraGrid.Columns.GridColumn colKayitTarihi;
        private DevExpress.XtraGrid.Columns.GridColumn colAktif;
    }
}
