using Oracle.ManagedDataAccess.Client;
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
    public partial class frmHoaDon : Form
    {
       

        public frmHoaDon()
        {
            InitializeComponent();
        }

        private void frmHoaDon_Load(object sender, EventArgs e)
        {
            LoadComboBox();
        }

        void LoadComboBox()
        {
            using (OracleConnection conn = Database.GetConnection())
            {
                conn.Open();
                OracleDataAdapter daNV = new OracleDataAdapter("SELECT MANV, HOTEN FROM NHANVIEN", conn);
                DataTable dtNV = new DataTable();
                daNV.Fill(dtNV);
                cboNhanVien.DataSource = dtNV;
                cboNhanVien.DisplayMember = "HOTEN";
                cboNhanVien.ValueMember = "MANV";

                OracleDataAdapter daKH = new OracleDataAdapter("SELECT MAKH, HOTEN FROM KHACHHANG", conn);
                DataTable dtKH = new DataTable();
                daKH.Fill(dtKH);
                cboKhachHang.DataSource = dtKH;
                cboKhachHang.DisplayMember = "HOTEN";
                cboKhachHang.ValueMember = "MAKH";

                OracleDataAdapter daSP = new OracleDataAdapter("SELECT MAMH, TENMH_ENCRYPTED, GIA FROM MATHANG", conn);
                DataTable dtSP = new DataTable();
                daSP.Fill(dtSP);
                cboSanPham.DataSource = dtSP;
                cboSanPham.DisplayMember = "TENMH";
                cboSanPham.ValueMember = "MAMH";
            }
        }

        private void btnTaoHD_Click(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra input
                if (string.IsNullOrWhiteSpace(txtMaHD.Text))
                {
                    MessageBox.Show("Vui lòng nhập mã hóa đơn!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cboNhanVien.SelectedValue == null)
                {
                    MessageBox.Show("Vui lòng chọn nhân viên!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cboKhachHang.SelectedValue == null)
                {
                    MessageBox.Show("Vui lòng chọn khách hàng!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (OracleConnection conn = Database.GetConnection())
                {
                    conn.Open();
                    string sql = "INSERT INTO HOADON (MAHD, NGAYLAP, MANV, MAKH, TONGTIEN) VALUES (:mahd, :ngay, :manv, :makh, 0)";
                    using (OracleCommand cmd = new OracleCommand(sql, conn))
                    {
                        cmd.Parameters.Add(":mahd", OracleDbType.NVarchar2).Value = txtMaHD.Text;
                        cmd.Parameters.Add(":ngay", OracleDbType.Date).Value = dtpNgayLap.Value;
                        cmd.Parameters.Add(":manv", OracleDbType.NVarchar2).Value = cboNhanVien.SelectedValue ?? DBNull.Value;
                        cmd.Parameters.Add(":makh", OracleDbType.NVarchar2).Value = cboKhachHang.SelectedValue ?? DBNull.Value;
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Đã tạo hóa đơn mới. Hãy thêm sản phẩm!");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tạo hóa đơn: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThemSP_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMaHD.Text))
                {
                    MessageBox.Show("Vui lòng tạo hóa đơn trước!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cboSanPham.SelectedItem == null)
                {
                    MessageBox.Show("Vui lòng chọn sản phẩm!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DataRowView row = (DataRowView)cboSanPham.SelectedItem;
                decimal giaBan = Convert.ToDecimal(row["GIA"]);

                using (OracleConnection conn = Database.GetConnection())
                {
                    conn.Open();
                    string sql = "INSERT INTO CHITIETHOADON (MAHD, MAMH, SOLUONG, DONGIABAN) " +
                                 "VALUES (:mahd, :mamh, :sl, :dongia)";

                    using (OracleCommand cmd = new OracleCommand(sql, conn))
                    {
                        cmd.Parameters.Add(":mahd", OracleDbType.NVarchar2).Value = txtMaHD.Text;
                        cmd.Parameters.Add(":mamh", OracleDbType.NVarchar2).Value = cboSanPham.SelectedValue;
                        cmd.Parameters.Add(":sl", OracleDbType.Decimal).Value = numSoLuong.Value;
                        cmd.Parameters.Add(":dongia", OracleDbType.Decimal).Value = giaBan;

                        cmd.ExecuteNonQuery();

                        LoadChiTietHD(txtMaHD.Text);
                        MessageBox.Show("Đã thêm sản phẩm vào hóa đơn!", "Thành công",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm sản phẩm: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        void LoadChiTietHD(string maHD)
        {
            using (OracleConnection conn = Database.GetConnection())
            {
                conn.Open();
                string sql = "SELECT m.TENMH, c.SOLUONG, c.DONGIABAN, c.THANHTIEN " +
                             "FROM CHITIETHOADON c JOIN MATHANG m ON c.MAMH = m.MAMH " +
                             "WHERE c.MAHD = :mahd";
                OracleDataAdapter da = new OracleDataAdapter(sql, conn);
                da.SelectCommand.Parameters.Add(":mahd", maHD);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvChiTiet.DataSource = dt;

                OracleCommand cmd = new OracleCommand("SELECT TONGTIEN FROM HOADON WHERE MAHD = :mahd", conn);
                cmd.Parameters.Add(":mahd", maHD);
                object tongTien = cmd.ExecuteScalar();
                lblTongTien.Text = "Tổng tiền: " + string.Format("{0:N0}", tongTien) + " VNĐ";
            }
        }

        private void dgvChiTiet_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
       
    }
}

