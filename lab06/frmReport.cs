using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;
using BLL.service;
using DAL.entities;

namespace lab06
{
    public partial class frmReport : Form
    {
        private Sachservice sachService = new Sachservice();

        public frmReport()
        {
            InitializeComponent();
        }

        private void frmReport_Load_1(object sender, EventArgs e)
        {
            try
            {
                // Lấy danh sách từ Service
                var list = sachService.GetAll();

                // 1. Sắp xếp giảm dần theo năm XB
                // 2. Chuyển đổi sang đối tượng mới có chứa Tên Loại (Điểm cộng 0.5)
                var reportData = list
                    .OrderByDescending(s => s.NamXB)
                    .Select(s => new {
                        MaSach = s.MaSach,
                        TenSach = s.TenSach,
                        NamXB = s.NamXB,
                        TenLoai = s.LoaiSach != null ? s.LoaiSach.TenLoai : "N/A"
                    }).ToList();

                // Thiết lập Report
                this.reportViewer1.LocalReport.ReportPath = "rptSachTheoNam.rdlc"; // Đảm bảo file này tồn tại

                // Lưu ý: "DataSet1" phải khớp với tên DataSet bạn đặt trong file .rdlc
                ReportDataSource reportDataSource = new ReportDataSource("DataSet1", reportData);

                this.reportViewer1.LocalReport.DataSources.Clear();
                this.reportViewer1.LocalReport.DataSources.Add(reportDataSource);

                this.reportViewer1.RefreshReport();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hiển thị báo cáo: " + ex.Message);
            }
        }
    }
}