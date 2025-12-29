using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using ExcelDataReader;
using BLL.service;
using DAL.entities;

namespace lab06
{
    public partial class Form1 : Form
    {
        private Sachservice sachService = new Sachservice();
        private LoaiSachservice loaiSachService = new LoaiSachservice();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadComboBox();
            LoadData();
        }

        // Load danh sách loại sách vào combobox
        private void LoadComboBox()
        {
            var list = loaiSachService.GetAll();
            cboTheLoai.DataSource = list;
            cboTheLoai.DisplayMember = "TenLoai";
            cboTheLoai.ValueMember = "MaLoai";
        }

        // Load danh sách sách vào DataGridView
        private void LoadData()
        {
            var list = sachService.GetAll();
            var viewList = list.Select(s => new
            {
                MaSach = s.MaSach,
                TenSach = s.TenSach,
                NamXB = s.NamXB,
                TenLoai = s.LoaiSach != null ? s.LoaiSach.TenLoai : "",
                HinhAnh = s.HinhAnh
            }).ToList();

            dgvSach.DataSource = viewList;
        }

        // Khi click vào 1 dòng trong DataGridView
        private void dgvSach_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int i = e.RowIndex;
            if (i >= 0)
            {
                txtMaSach.Text = dgvSach.Rows[i].Cells["MaSach"].Value?.ToString();
                txtTenSach.Text = dgvSach.Rows[i].Cells["TenSach"].Value?.ToString();
                txtNamXB.Text = dgvSach.Rows[i].Cells["NamXB"].Value?.ToString();
                cboTheLoai.Text = dgvSach.Rows[i].Cells["TenLoai"].Value?.ToString();

                var s = sachService.FindById(txtMaSach.Text);
                if (s != null && !string.IsNullOrEmpty(s.HinhAnh))
                {
                    string imagePath = Path.Combine(Application.StartupPath, "Images", s.HinhAnh);
                    if (File.Exists(imagePath))
                    {
                        if (picAnh.Image != null)
                        {
                            picAnh.Image.Dispose();
                            picAnh.Image = null;
                        }

                        using (var fs = new FileStream(imagePath, FileMode.Open, FileAccess.Read))
                        {
                            picAnh.Image = Image.FromStream(fs);
                        }

                        picAnh.Tag = s.HinhAnh;
                    }
                    else
                    {
                        picAnh.Image = null;
                        picAnh.Tag = null;
                    }
                }
                else
                {
                    picAnh.Image = null;
                    picAnh.Tag = null;
                }
            }
        }

        // Reset các control
        private void ResetControls()
        {
            txtMaSach.Text = "";
            txtTenSach.Text = "";
            txtNamXB.Text = "";
            if (picAnh.Image != null)
            {
                picAnh.Image.Dispose();
                picAnh.Image = null;
            }
            picAnh.Tag = null;

            if (cboTheLoai.Items.Count > 0)
                cboTheLoai.SelectedIndex = 0;
        }

        // Thêm sách
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaSach.Text) || txtMaSach.Text.Length != 6)
            {
                MessageBox.Show("Mã sách phải có 6 ký tự!");
                return;
            }

            if (string.IsNullOrEmpty(txtTenSach.Text))
            {
                MessageBox.Show("Vui lòng nhập tên sách!");
                return;
            }

            try
            {
                Sach s = new Sach
                {
                    MaSach = txtMaSach.Text,
                    TenSach = txtTenSach.Text,
                    MaLoai = (int)cboTheLoai.SelectedValue
                };
                if (int.TryParse(txtNamXB.Text, out int nam))
                    s.NamXB = nam;

                if (picAnh.Image != null && picAnh.Tag != null)
                    s.HinhAnh = picAnh.Tag.ToString();

                sachService.Add(s);
                LoadData();
                ResetControls();
                MessageBox.Show("Thêm thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        // Sửa sách
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaSach.Text)) return;

            try
            {
                Sach s = new Sach
                {
                    MaSach = txtMaSach.Text,
                    TenSach = txtTenSach.Text,
                    MaLoai = (int)cboTheLoai.SelectedValue
                };
                if (int.TryParse(txtNamXB.Text, out int nam))
                    s.NamXB = nam;

                if (picAnh.Image != null && picAnh.Tag != null)
                    s.HinhAnh = picAnh.Tag.ToString();

                sachService.Update(s);
                LoadData();
                ResetControls();
                MessageBox.Show("Sửa thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        // Xóa sách
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaSach.Text)) return;

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    sachService.Delete(txtMaSach.Text);
                    LoadData();
                    ResetControls();
                    MessageBox.Show("Xóa thành công!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }

        // Chọn ảnh
        private void btnChonAnh_Click(object sender, EventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "Image Files (*.jpg; *.jpeg; *.png; *.bmp)|*.jpg; *.jpeg; *.png; *.bmp";
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                string sourceFile = dlg.FileName;
                string fileName = Path.GetFileName(sourceFile);
                string targetDir = Path.Combine(Application.StartupPath, "Images");

                if (!Directory.Exists(targetDir))
                    Directory.CreateDirectory(targetDir);

                string targetFile = Path.Combine(targetDir, fileName);

                try
                {
                    File.Copy(sourceFile, targetFile, true);

                    if (picAnh.Image != null)
                    {
                        picAnh.Image.Dispose();
                        picAnh.Image = null;
                    }

                    using (var fs = new FileStream(targetFile, FileMode.Open, FileAccess.Read))
                    {
                        picAnh.Image = Image.FromStream(fs);
                    }

                    picAnh.Tag = fileName; // lưu tên file để ghi vào DB
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi copy ảnh: " + ex.Message);
                }
            }
        }

        // Tìm kiếm sách
        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            string keyword = txtTimKiem.Text;
            if (string.IsNullOrEmpty(keyword))
            {
                LoadData();
            }
            else
            {
                var list = sachService.Search(keyword);
                var viewList = list.Select(s => new
                {
                    MaSach = s.MaSach,
                    TenSach = s.TenSach,
                    NamXB = s.NamXB,
                    TenLoai = s.LoaiSach != null ? s.LoaiSach.TenLoai : "",
                    HinhAnh = s.HinhAnh
                }).ToList();
                dgvSach.DataSource = viewList;
            }
        }

        // Thống kê sách
        private void thongKeSachTheoNamToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmReport frm = new frmReport();
            frm.ShowDialog();
        }

        // Export CSV
        private void btnExport_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "CSV (*.csv)|*.csv";
            sfd.FileName = "Output.csv";
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                if (dgvSach.Rows.Count > 0)
                {
                    try
                    {
                        StringBuilder sb = new StringBuilder();

                        // Header
                        var headers = dgvSach.Columns.Cast<DataGridViewColumn>().Select(c => c.HeaderText);
                        sb.AppendLine(string.Join(",", headers));

                        // Rows
                        foreach (DataGridViewRow row in dgvSach.Rows)
                        {
                            if (!row.IsNewRow)
                            {
                                var cells = row.Cells.Cast<DataGridViewCell>().Select(c => c.Value?.ToString() ?? "");
                                sb.AppendLine(string.Join(",", cells));
                            }
                        }

                        File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
                        MessageBox.Show("Export thành công!");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error :" + ex.Message);
                    }
                }
            }
        }

        // Import Excel
        private void btnImport_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog()
            {
                Filter = "Excel Workbook|*.xlsx|Excel 97-2003 Workbook|*.xls"
            })
            {
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (var stream = File.Open(openFileDialog.FileName, FileMode.Open, FileAccess.Read))
                        using (var reader = ExcelReaderFactory.CreateReader(stream))
                        {
                            var result = reader.AsDataSet(new ExcelDataSetConfiguration()
                            {
                                ConfigureDataTable = (_) => new ExcelDataTableConfiguration()
                                {
                                    UseHeaderRow = true
                                }
                            });

                            DataTable dt = result.Tables[0];

                            foreach (DataRow row in dt.Rows)
                            {
                                Sach s = new Sach();
                                s.MaSach = row["MaSach"].ToString();
                                s.TenSach = row["TenSach"].ToString();
                                if (int.TryParse(row["NamXB"].ToString(), out int nam))
                                    s.NamXB = nam;

                                s.MaLoai = int.Parse(row["MaLoai"].ToString());

                                if (dt.Columns.Contains("HinhAnh"))
                                    s.HinhAnh = row["HinhAnh"].ToString();

                                sachService.Add(s);
                            }
                        }

                        LoadData();
                        MessageBox.Show("Import và lưu CSDL thành công!");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi: " + ex.Message);
                    }
                }
            }
        }
    }
}
