namespace lab06
{
    partial class frmReport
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
            // KHỞI TẠO
            this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.SuspendLayout();
            // 
            // reportViewer1
            // 
            this.reportViewer1.Dock = System.Windows.Forms.DockStyle.Fill; // Để báo cáo tràn màn hình cho đẹp
            this.reportViewer1.LocalReport.ReportEmbeddedResource = "lab06.rptSachTheoNam.rdlc"; // Đường dẫn file báo cáo của bạn
            this.reportViewer1.Location = new System.Drawing.Point(0, 0);
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.ServerReport.BearerToken = null;
            this.reportViewer1.Size = new System.Drawing.Size(648, 440);
            this.reportViewer1.TabIndex = 0;
            // 
            // frmReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(648, 440);
            this.Controls.Add(this.reportViewer1); // Chỉ Add duy nhất reportViewer1
            this.Name = "frmReport";
            this.Text = "Báo cáo thống kê sách";
            this.Load += new System.EventHandler(this.frmReport_Load_1);
            this.ResumeLayout(false);
        }

        #endregion

        // XÓA reportViewer2, chỉ để lại 1 cái duy nhất
        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
    }
}