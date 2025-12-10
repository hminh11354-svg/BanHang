using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BanHang
{
    public partial class frmMain: Form
    {
        private string _hoTen;
        private string _vaiTro;
        public frmMain()
        {
            InitializeComponent();
            
            try
            {
                this.IsMdiContainer = true;
                
                if (lblHoten != null)
                    lblHoten.Text = frmLogin.Tendangnhap;
                
                if (lblVaitro != null)
                    lblVaitro.Text = frmLogin.Vaitro;
                
                if (pictureBox1 != null)
                    pictureBox1.Click += pictureBox1_Click;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"frmMain constructor error: {ex.Message}");
            }
        }
        private Form currentFormChild;

        private void OpenChildForm(Form childForm)
        {
            if (currentFormChild != null)
                currentFormChild.Close();
            currentFormChild = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            mainContent.Controls.Add(childForm);
            mainContent.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
        }

        private void toolStripSplitButton1_ButtonClick(object sender, EventArgs e)
        {

        }

        private void đăngNhậpToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void danhMụcMặtHàngToolStripMenuItem_Click(object sender, EventArgs e)
        {
           
        }

        private void btnMatHang_Click(object sender, EventArgs e)
        {
           
        }

        private void danhMụcKháchHàngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void toolStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void toolStripStatusLabel3_Click(object sender, EventArgs e)
        {

        }

        private void lblVaitro_Click(object sender, EventArgs e)
        {

        }

        private void frmMain_Load(object sender, EventArgs e)
        {

        }

        private void btnMathang_Click_1(object sender, EventArgs e)
        {
           
        }

        private void button2_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmKhachHang());
        }

        private void btnNhanVien_Click(object sender, EventArgs e)
        {

        }

        private void mainContent_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmMatHang());

        }

        private void picLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc muốn đăng xuất không?",
         "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                this.Hide(); 

                frmLogin login = new frmLogin();
                login.ShowDialog(); 

                this.Close(); 
            }
        }

        private void btnLoaihang_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FrmLoaiHang());
        }

        private void btnNhaCungCap_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmNhaCungCap());
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            if (currentFormChild != null)
            {
                currentFormChild.Close();
                currentFormChild = null;
            }
        }

        private void btnNhanVien_Click_1(object sender, EventArgs e)
        {
            OpenChildForm(new FrmNhanVien());
        }

        private void btnHoadon_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmHoaDon());
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            OpenChildForm(new frmThongKe());
        }

        private void btnTaiKhoan_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmAdmin());
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            OpenChildForm(new frmNhatKyHoatDong());
        }
    }
}
