using System;
using System.Windows.Forms;

namespace lab06
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            this.IsMdiContainer = true;
            this.WindowState = FormWindowState.Maximized;
            
            try 
            {
               // Load background image if exists
               // Note: MDI container background is tricky. This sets it for the main window frame.
               // MDI Client area often covers it. We will set it anyway.
               System.Drawing.Image img = System.Drawing.Image.FromFile("Images/library_bg.png");
               this.BackgroundImage = img;
               this.BackgroundImageLayout = ImageLayout.Stretch;
               
               // Attempt to set MdiClient background if possible (advanced)
               foreach (Control ctl in this.Controls)
               {
                   if (ctl is MdiClient)
                   {
                       ctl.BackgroundImage = img;
                       break;
                   }
               }
            } 
            catch { }
        }

        private void quảnLySachToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form1 frm = new Form1();
            frm.MdiParent = this;
            frm.Show();
        }

        private void thongKeToolStripMenuItem_Click(object sender, EventArgs e)
        {
           frmThongKe frm = new frmThongKe();
           frm.MdiParent = this; 
           frm.Show();
        }

        private void quanLyTheLoaiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmTheLoai frm = new frmTheLoai();
            frm.MdiParent = this;
            frm.Show();
        }



        private void quảnLýThểLoạiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmTheLoai frm = new frmTheLoai();
            frm.MdiParent = this;
            frm.Show();
        }

        private void thốngKêToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmThongKe frm = new frmThongKe();
            frm.MdiParent = this;
            frm.Show();
        }

        private void xuấtBáoCáoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmReport frm = new frmReport();
            frm.MdiParent = this;  
            frm.Show();
        }
    }
}
