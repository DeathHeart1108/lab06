using System;
using System.Windows.Forms;
using BLL.service;
using DAL.entities;

namespace lab06
{
    public partial class frmTheLoai : Form
    {
        private LoaiSachservice loaiService = new LoaiSachservice();

        public frmTheLoai()
        {
            InitializeComponent();
        }

        private void frmTheLoai_Load(object sender, EventArgs e)
        {
            BindGrid(loaiService.GetAll());
        }

        private void BindGrid(System.Collections.Generic.List<LoaiSach> list)
        {
            dgvLoaiSach.DataSource = list;
        }

        private void dgvLoaiSach_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvLoaiSach.Rows[e.RowIndex];
                txtMaLoai.Text = row.Cells[0].Value.ToString();
                txtTenLoai.Text = row.Cells[1].Value.ToString();
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                LoaiSach ls = new LoaiSach();
                ls.MaLoai = int.Parse(txtMaLoai.Text);
                ls.TenLoai = txtTenLoai.Text;
                loaiService.Add(ls);
                BindGrid(loaiService.GetAll());
                MessageBox.Show("Thêm thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                LoaiSach ls = new LoaiSach();
                ls.MaLoai = int.Parse(txtMaLoai.Text);
                ls.TenLoai = txtTenLoai.Text;
                loaiService.Edit(ls);
                BindGrid(loaiService.GetAll());
                MessageBox.Show("Sửa thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                int maLoai = int.Parse(txtMaLoai.Text);
                loaiService.Delete(maLoai);
                BindGrid(loaiService.GetAll());
                MessageBox.Show("Xóa thành công!");
                txtMaLoai.Text = "";
                txtTenLoai.Text = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }
    }
}
