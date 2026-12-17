#nullable disable
namespace SporSalonu.UI.Ekranlar
{
    partial class OzetEkrani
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
            pnlKartlar = new System.Windows.Forms.FlowLayoutPanel();
            grafik = new DevExpress.XtraCharts.ChartControl();
            ((System.ComponentModel.ISupportInitialize)grafik).BeginInit();
            SuspendLayout();
            //
            // pnlKartlar
            //
            pnlKartlar.AutoSize = true;
            pnlKartlar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            pnlKartlar.Dock = System.Windows.Forms.DockStyle.Top;
            pnlKartlar.Location = new System.Drawing.Point(0, 0);
            pnlKartlar.Name = "pnlKartlar";
            pnlKartlar.Padding = new System.Windows.Forms.Padding(8);
            pnlKartlar.Size = new System.Drawing.Size(1000, 270);
            pnlKartlar.TabIndex = 0;
            //
            // grafik
            //
            grafik.Dock = System.Windows.Forms.DockStyle.Fill;
            grafik.Location = new System.Drawing.Point(0, 270);
            grafik.Name = "grafik";
            grafik.Size = new System.Drawing.Size(1000, 330);
            grafik.TabIndex = 1;
            //
            // OzetEkrani
            //
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1000, 600);
            Controls.Add(grafik);
            Controls.Add(pnlKartlar);
            Name = "OzetEkrani";
            Text = "Özet";
            Load += OzetEkrani_Load;
            ((System.ComponentModel.ISupportInitialize)grafik).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel pnlKartlar;
        private DevExpress.XtraCharts.ChartControl grafik;
    }
}
