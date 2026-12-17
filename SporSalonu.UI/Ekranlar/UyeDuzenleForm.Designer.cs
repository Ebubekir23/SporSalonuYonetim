#nullable disable
namespace SporSalonu.UI.Ekranlar
{
    partial class UyeDuzenleForm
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
            duzen = new DevExpress.XtraLayout.LayoutControl();
            kok = new DevExpress.XtraLayout.LayoutControlGroup();
            btnKaydet = new DevExpress.XtraEditors.SimpleButton();
            btnIptal = new DevExpress.XtraEditors.SimpleButton();
            hataSaglayici = new DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider(components);
            txtAd = new DevExpress.XtraEditors.TextEdit();
            ogeTxtAd = new DevExpress.XtraLayout.LayoutControlItem();
            txtSoyad = new DevExpress.XtraEditors.TextEdit();
            ogeTxtSoyad = new DevExpress.XtraLayout.LayoutControlItem();
            txtTelefon = new DevExpress.XtraEditors.TextEdit();
            ogeTxtTelefon = new DevExpress.XtraLayout.LayoutControlItem();
            txtEposta = new DevExpress.XtraEditors.TextEdit();
            ogeTxtEposta = new DevExpress.XtraLayout.LayoutControlItem();
            dtDogum = new DevExpress.XtraEditors.DateEdit();
            ogeDtDogum = new DevExpress.XtraLayout.LayoutControlItem();
            cmbCinsiyet = new DevExpress.XtraEditors.ImageComboBoxEdit();
            ogeCmbCinsiyet = new DevExpress.XtraLayout.LayoutControlItem();
            spnBoy = new DevExpress.XtraEditors.SpinEdit();
            ogeSpnBoy = new DevExpress.XtraLayout.LayoutControlItem();
            memNotlar = new DevExpress.XtraEditors.MemoEdit();
            ogeMemNotlar = new DevExpress.XtraLayout.LayoutControlItem();
            chkAktif = new DevExpress.XtraEditors.CheckEdit();
            ogeChkAktif = new DevExpress.XtraLayout.LayoutControlItem();
            ogeBosluk = new DevExpress.XtraLayout.EmptySpaceItem();
            ogeKaydet = new DevExpress.XtraLayout.LayoutControlItem();
            ogeIptal = new DevExpress.XtraLayout.LayoutControlItem();
            ((System.ComponentModel.ISupportInitialize)duzen).BeginInit();
            duzen.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)kok).BeginInit();
            ((System.ComponentModel.ISupportInitialize)hataSaglayici).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtAd.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ogeTxtAd).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtSoyad.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ogeTxtSoyad).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtTelefon.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ogeTxtTelefon).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtEposta.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ogeTxtEposta).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dtDogum.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ogeDtDogum).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cmbCinsiyet.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ogeCmbCinsiyet).BeginInit();
            ((System.ComponentModel.ISupportInitialize)spnBoy.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ogeSpnBoy).BeginInit();
            ((System.ComponentModel.ISupportInitialize)memNotlar.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ogeMemNotlar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chkAktif.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ogeChkAktif).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ogeBosluk).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ogeKaydet).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ogeIptal).BeginInit();
            SuspendLayout();
            // 
            // duzen
            // 
            duzen.Controls.Add(txtAd);
            duzen.Controls.Add(txtSoyad);
            duzen.Controls.Add(txtTelefon);
            duzen.Controls.Add(txtEposta);
            duzen.Controls.Add(dtDogum);
            duzen.Controls.Add(cmbCinsiyet);
            duzen.Controls.Add(spnBoy);
            duzen.Controls.Add(memNotlar);
            duzen.Controls.Add(chkAktif);
            duzen.Controls.Add(btnKaydet);
            duzen.Controls.Add(btnIptal);
            duzen.Dock = System.Windows.Forms.DockStyle.Fill;
            duzen.Location = new System.Drawing.Point(0, 0);
            duzen.Name = "duzen";
            duzen.Root = kok;
            duzen.Size = new System.Drawing.Size(480, 470);
            duzen.TabIndex = 0;
            // 
            // txtAd
            // 
            txtAd.Location = new System.Drawing.Point(124, 12);
            txtAd.Name = "txtAd";
            txtAd.Properties.MaxLength = 50;
            txtAd.Size = new System.Drawing.Size(344, 24);
            txtAd.StyleController = duzen;
            txtAd.TabIndex = 0;
            // 
            // txtSoyad
            // 
            txtSoyad.Location = new System.Drawing.Point(124, 40);
            txtSoyad.Name = "txtSoyad";
            txtSoyad.Properties.MaxLength = 50;
            txtSoyad.Size = new System.Drawing.Size(344, 24);
            txtSoyad.StyleController = duzen;
            txtSoyad.TabIndex = 1;
            // 
            // txtTelefon
            // 
            txtTelefon.Location = new System.Drawing.Point(124, 68);
            txtTelefon.Name = "txtTelefon";
            txtTelefon.Properties.MaxLength = 20;
            txtTelefon.Properties.NullValuePrompt = "05XX XXX XX XX";
            txtTelefon.Size = new System.Drawing.Size(344, 24);
            txtTelefon.StyleController = duzen;
            txtTelefon.TabIndex = 2;
            // 
            // txtEposta
            // 
            txtEposta.Location = new System.Drawing.Point(124, 96);
            txtEposta.Name = "txtEposta";
            txtEposta.Properties.MaxLength = 100;
            txtEposta.Size = new System.Drawing.Size(344, 24);
            txtEposta.StyleController = duzen;
            txtEposta.TabIndex = 3;
            // 
            // dtDogum
            // 
            dtDogum.Location = new System.Drawing.Point(124, 124);
            dtDogum.Name = "dtDogum";
            dtDogum.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dtDogum.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dtDogum.Size = new System.Drawing.Size(344, 24);
            dtDogum.StyleController = duzen;
            dtDogum.TabIndex = 4;
            // 
            // cmbCinsiyet
            // 
            cmbCinsiyet.Location = new System.Drawing.Point(124, 152);
            cmbCinsiyet.Name = "cmbCinsiyet";
            cmbCinsiyet.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cmbCinsiyet.Size = new System.Drawing.Size(344, 24);
            cmbCinsiyet.StyleController = duzen;
            cmbCinsiyet.TabIndex = 5;
            // 
            // spnBoy
            // 
            spnBoy.Location = new System.Drawing.Point(124, 180);
            spnBoy.Name = "spnBoy";
            spnBoy.EditValue = null;
            spnBoy.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            spnBoy.Properties.MaxValue = new decimal(new int[] { 250, 0, 0, 0 });
            spnBoy.Properties.IsFloatValue = false;
            spnBoy.Properties.NullValuePrompt = "Boş bırakılabilir";
            spnBoy.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.True;
            spnBoy.Size = new System.Drawing.Size(344, 24);
            spnBoy.StyleController = duzen;
            spnBoy.TabIndex = 6;
            // 
            // memNotlar
            // 
            memNotlar.Location = new System.Drawing.Point(124, 208);
            memNotlar.Name = "memNotlar";
            memNotlar.Properties.MaxLength = 1000;
            memNotlar.Size = new System.Drawing.Size(344, 76);
            memNotlar.StyleController = duzen;
            memNotlar.TabIndex = 7;
            // 
            // chkAktif
            // 
            chkAktif.Location = new System.Drawing.Point(124, 288);
            chkAktif.Name = "chkAktif";
            chkAktif.Properties.Caption = "Aktif üye";
            chkAktif.Size = new System.Drawing.Size(344, 22);
            chkAktif.StyleController = duzen;
            chkAktif.TabIndex = 8;
            // 
            // btnKaydet
            // 
            btnKaydet.Location = new System.Drawing.Point(254, 420);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new System.Drawing.Size(105, 32);
            btnKaydet.StyleController = duzen;
            btnKaydet.TabIndex = 20;
            btnKaydet.Text = "Kaydet";
            btnKaydet.Click += btnKaydet_Click;
            // 
            // btnIptal
            // 
            btnIptal.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            btnIptal.Location = new System.Drawing.Point(363, 420);
            btnIptal.Name = "btnIptal";
            btnIptal.Size = new System.Drawing.Size(105, 32);
            btnIptal.StyleController = duzen;
            btnIptal.TabIndex = 21;
            btnIptal.Text = "İptal";
            // 
            // kok
            // 
            kok.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            kok.GroupBordersVisible = false;
            kok.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] { ogeTxtAd, ogeTxtSoyad, ogeTxtTelefon, ogeTxtEposta, ogeDtDogum, ogeCmbCinsiyet, ogeSpnBoy, ogeMemNotlar, ogeChkAktif, ogeBosluk, ogeKaydet, ogeIptal });
            kok.Name = "kok";
            kok.Size = new System.Drawing.Size(480, 470);
            kok.TextVisible = false;
            // 
            // ogeTxtAd
            // 
            ogeTxtAd.Control = txtAd;
            ogeTxtAd.Location = new System.Drawing.Point(0, 0);
            ogeTxtAd.Name = "ogeTxtAd";
            ogeTxtAd.Size = new System.Drawing.Size(460, 28);
            ogeTxtAd.Text = "Ad *";
            ogeTxtAd.TextSize = new System.Drawing.Size(100, 17);
            // 
            // ogeTxtSoyad
            // 
            ogeTxtSoyad.Control = txtSoyad;
            ogeTxtSoyad.Location = new System.Drawing.Point(0, 28);
            ogeTxtSoyad.Name = "ogeTxtSoyad";
            ogeTxtSoyad.Size = new System.Drawing.Size(460, 28);
            ogeTxtSoyad.Text = "Soyad *";
            ogeTxtSoyad.TextSize = new System.Drawing.Size(100, 17);
            // 
            // ogeTxtTelefon
            // 
            ogeTxtTelefon.Control = txtTelefon;
            ogeTxtTelefon.Location = new System.Drawing.Point(0, 56);
            ogeTxtTelefon.Name = "ogeTxtTelefon";
            ogeTxtTelefon.Size = new System.Drawing.Size(460, 28);
            ogeTxtTelefon.Text = "Telefon *";
            ogeTxtTelefon.TextSize = new System.Drawing.Size(100, 17);
            // 
            // ogeTxtEposta
            // 
            ogeTxtEposta.Control = txtEposta;
            ogeTxtEposta.Location = new System.Drawing.Point(0, 84);
            ogeTxtEposta.Name = "ogeTxtEposta";
            ogeTxtEposta.Size = new System.Drawing.Size(460, 28);
            ogeTxtEposta.Text = "E-posta";
            ogeTxtEposta.TextSize = new System.Drawing.Size(100, 17);
            // 
            // ogeDtDogum
            // 
            ogeDtDogum.Control = dtDogum;
            ogeDtDogum.Location = new System.Drawing.Point(0, 112);
            ogeDtDogum.Name = "ogeDtDogum";
            ogeDtDogum.Size = new System.Drawing.Size(460, 28);
            ogeDtDogum.Text = "Doğum tarihi *";
            ogeDtDogum.TextSize = new System.Drawing.Size(100, 17);
            // 
            // ogeCmbCinsiyet
            // 
            ogeCmbCinsiyet.Control = cmbCinsiyet;
            ogeCmbCinsiyet.Location = new System.Drawing.Point(0, 140);
            ogeCmbCinsiyet.Name = "ogeCmbCinsiyet";
            ogeCmbCinsiyet.Size = new System.Drawing.Size(460, 28);
            ogeCmbCinsiyet.Text = "Cinsiyet";
            ogeCmbCinsiyet.TextSize = new System.Drawing.Size(100, 17);
            // 
            // ogeSpnBoy
            // 
            ogeSpnBoy.Control = spnBoy;
            ogeSpnBoy.Location = new System.Drawing.Point(0, 168);
            ogeSpnBoy.Name = "ogeSpnBoy";
            ogeSpnBoy.Size = new System.Drawing.Size(460, 28);
            ogeSpnBoy.Text = "Boy (cm)";
            ogeSpnBoy.TextSize = new System.Drawing.Size(100, 17);
            // 
            // ogeMemNotlar
            // 
            ogeMemNotlar.Control = memNotlar;
            ogeMemNotlar.Location = new System.Drawing.Point(0, 196);
            ogeMemNotlar.Name = "ogeMemNotlar";
            ogeMemNotlar.Size = new System.Drawing.Size(460, 80);
            ogeMemNotlar.Text = "Notlar";
            ogeMemNotlar.MinSize = new System.Drawing.Size(200, 80);
            ogeMemNotlar.MaxSize = new System.Drawing.Size(0, 0);
            ogeMemNotlar.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            ogeMemNotlar.TextSize = new System.Drawing.Size(100, 17);
            // 
            // ogeChkAktif
            // 
            ogeChkAktif.Control = chkAktif;
            ogeChkAktif.Location = new System.Drawing.Point(0, 276);
            ogeChkAktif.Name = "ogeChkAktif";
            ogeChkAktif.Size = new System.Drawing.Size(460, 26);
            ogeChkAktif.TextVisible = false;
            // 
            // ogeBosluk
            // 
            ogeBosluk.Location = new System.Drawing.Point(0, 302);
            ogeBosluk.Name = "ogeBosluk";
            ogeBosluk.Size = new System.Drawing.Size(242, 36);
            // 
            // ogeKaydet
            // 
            ogeKaydet.Control = btnKaydet;
            ogeKaydet.Location = new System.Drawing.Point(242, 302);
            ogeKaydet.Name = "ogeKaydet";
            ogeKaydet.Size = new System.Drawing.Size(109, 36);
            ogeKaydet.TextVisible = false;
            // 
            // ogeIptal
            // 
            ogeIptal.Control = btnIptal;
            ogeIptal.Location = new System.Drawing.Point(351, 302);
            ogeIptal.Name = "ogeIptal";
            ogeIptal.Size = new System.Drawing.Size(109, 36);
            ogeIptal.TextVisible = false;
            // 
            // hataSaglayici
            // 
            hataSaglayici.ContainerControl = this;
            // 
            // UyeDuzenleForm
            // 
            AcceptButton = btnKaydet;
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            CancelButton = btnIptal;
            ClientSize = new System.Drawing.Size(480, 420);
            Controls.Add(duzen);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "UyeDuzenleForm";
            ShowInTaskbar = false;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Üye";
            Load += UyeDuzenleForm_Load;
            ((System.ComponentModel.ISupportInitialize)duzen).EndInit();
            duzen.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)kok).EndInit();
            ((System.ComponentModel.ISupportInitialize)hataSaglayici).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtAd.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)ogeTxtAd).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtSoyad.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)ogeTxtSoyad).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtTelefon.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)ogeTxtTelefon).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtEposta.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)ogeTxtEposta).EndInit();
            ((System.ComponentModel.ISupportInitialize)dtDogum.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)ogeDtDogum).EndInit();
            ((System.ComponentModel.ISupportInitialize)cmbCinsiyet.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)ogeCmbCinsiyet).EndInit();
            ((System.ComponentModel.ISupportInitialize)spnBoy.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)ogeSpnBoy).EndInit();
            ((System.ComponentModel.ISupportInitialize)memNotlar.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)ogeMemNotlar).EndInit();
            ((System.ComponentModel.ISupportInitialize)chkAktif.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)ogeChkAktif).EndInit();
            ((System.ComponentModel.ISupportInitialize)ogeBosluk).EndInit();
            ((System.ComponentModel.ISupportInitialize)ogeKaydet).EndInit();
            ((System.ComponentModel.ISupportInitialize)ogeIptal).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraLayout.LayoutControl duzen;
        private DevExpress.XtraLayout.LayoutControlGroup kok;
        private DevExpress.XtraEditors.SimpleButton btnKaydet;
        private DevExpress.XtraEditors.SimpleButton btnIptal;
        private DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider hataSaglayici;
        private DevExpress.XtraEditors.TextEdit txtAd;
        private DevExpress.XtraLayout.LayoutControlItem ogeTxtAd;
        private DevExpress.XtraEditors.TextEdit txtSoyad;
        private DevExpress.XtraLayout.LayoutControlItem ogeTxtSoyad;
        private DevExpress.XtraEditors.TextEdit txtTelefon;
        private DevExpress.XtraLayout.LayoutControlItem ogeTxtTelefon;
        private DevExpress.XtraEditors.TextEdit txtEposta;
        private DevExpress.XtraLayout.LayoutControlItem ogeTxtEposta;
        private DevExpress.XtraEditors.DateEdit dtDogum;
        private DevExpress.XtraLayout.LayoutControlItem ogeDtDogum;
        private DevExpress.XtraEditors.ImageComboBoxEdit cmbCinsiyet;
        private DevExpress.XtraLayout.LayoutControlItem ogeCmbCinsiyet;
        private DevExpress.XtraEditors.SpinEdit spnBoy;
        private DevExpress.XtraLayout.LayoutControlItem ogeSpnBoy;
        private DevExpress.XtraEditors.MemoEdit memNotlar;
        private DevExpress.XtraLayout.LayoutControlItem ogeMemNotlar;
        private DevExpress.XtraEditors.CheckEdit chkAktif;
        private DevExpress.XtraLayout.LayoutControlItem ogeChkAktif;
        private DevExpress.XtraLayout.EmptySpaceItem ogeBosluk;
        private DevExpress.XtraLayout.LayoutControlItem ogeKaydet;
        private DevExpress.XtraLayout.LayoutControlItem ogeIptal;
    }
}
