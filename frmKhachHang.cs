using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BanHang
{
    public partial class frmKhachHang: Form
    {
        OracleDataAdapter adapter;
        DataSet ds = new DataSet();
        BindingSource bs = new BindingSource();
        bool them = false;
       
        private readonly string publicKeyPath = Path.Combine(Application.StartupPath, "Keys", "public_key.xml");
        private readonly string privateKeyPath = Path.Combine(Application.StartupPath, "Keys", "private_key.xml");
        private string publicKey;
        private string privateKey;
        public frmKhachHang()
        {
            InitializeComponent();
        }
        private void KhoaNutLenh(bool Khoa)
        {
            bindingNavigatorAddNewItem.Enabled = Khoa;
            btnLuu.Enabled = !Khoa;
            btnHuybo.Enabled = !Khoa;
            bindingNavigatorDeleteItem.Enabled = Khoa;

        }
        private void LoadDanhSachKhachHang(object sender, EventArgs e)
        {
            dataGridViewKH.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewKH.MultiSelect = false;
            dataGridViewKH.RowHeadersVisible = false;
           
            dataGridViewKH.DefaultCellStyle.SelectionBackColor = Color.DeepSkyBlue;
            dataGridViewKH.DefaultCellStyle.SelectionForeColor = Color.White;
            try
            {
                using (OracleConnection conn = Database.GetConnection())
                {
                    conn.Open();
                    string sql = @"
                        SELECT MAKH, HOTEN, GIOITINH, EMAIL, DIACHI_ENCRYPTED, SODIENTHOAI_ENCRYPTED
    FROM KHACHHANG
    WHERE TRANGTHAI = 1
    ORDER BY MAKH";

                    DataTable dt = new DataTable();
                    dt.Columns.Add("MAKH", typeof(string));
                    dt.Columns.Add("HOTEN", typeof(string));
                    dt.Columns.Add("GIOITINH", typeof(string));
                    dt.Columns.Add("EMAIL", typeof(string));
                    dt.Columns.Add("DIACHI", typeof(string));     // Giải mã
                    dt.Columns.Add("SODIENTHOAI", typeof(string)); // Giải mã
                    dt.Columns.Add("TRANGTHAI", typeof(int));


                    using (OracleCommand cmd = new OracleCommand(sql, conn))
                    using (OracleDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            DataRow row = dt.NewRow();
                            row["MAKH"] = reader["MAKH"]?.ToString() ?? "";
                            row["HOTEN"] = reader["HOTEN"]?.ToString() ?? "";
                            row["GIOITINH"] = reader["GIOITINH"]?.ToString() ?? "";
                            row["EMAIL"] = reader["EMAIL"]?.ToString() ?? "";
                            // === GIẢI MÃ DIACHI & SODIENTHOAI ===
                            try
                            {
                                int dcIdx = reader.GetOrdinal("DIACHI_ENCRYPTED");
                                int sdtIdx = reader.GetOrdinal("SODIENTHOAI_ENCRYPTED");

                                // DIACHI
                                if (!reader.IsDBNull(dcIdx))
                                {
                                    OracleBlob dcBlob = reader.GetOracleBlob(dcIdx);
                                    string encryptedBase64 = Convert.ToBase64String(dcBlob.Value);
                                    row["DIACHI"] = QLBQAO__Encrypted.DecryptRSA(encryptedBase64, privateKey);
                                }
                                else row["DIACHI"] = "";

                                // SODIENTHOAI
                                if (!reader.IsDBNull(sdtIdx))
                                {
                                    OracleBlob sdtBlob = reader.GetOracleBlob(sdtIdx);
                                    string encryptedBase64 = Convert.ToBase64String(sdtBlob.Value);
                                    row["SODIENTHOAI"] = QLBQAO__Encrypted.DecryptRSA(encryptedBase64, privateKey);
                                }
                                else row["SODIENTHOAI"] = "";
                            }
                            catch
                            {
                                row["DIACHI"] = "[Lỗi giải mã]";
                                row["SODIENTHOAI"] = "[Lỗi giải mã]";
                            }

                            dt.Rows.Add(row);
                        }
                    }

                    ds.Tables.Clear();
                    ds.Tables.Add(dt);
                    bs.DataSource = dt;
                    dataGridViewKH.DataSource = bs;
                    bindingNavigator2.BindingSource = bs;

                    // DataBinding
                    txtMakh.DataBindings.Clear(); txtMakh.DataBindings.Add("Text", bs, "MAKH", true);
                    txtHoTen.DataBindings.Clear(); txtHoTen.DataBindings.Add("Text", bs, "HOTEN", true);
                    txtGioiTinh.DataBindings.Clear(); txtGioiTinh.DataBindings.Add("Text", bs, "GIOITINH", true);
                    txtEmail.DataBindings.Clear(); txtEmail.DataBindings.Add("Text", bs, "EMAIL", true);
                    txtDiachi.DataBindings.Clear(); txtDiachi.DataBindings.Add("Text", bs, "DIACHI", true);
                    txtSodienthoai.DataBindings.Clear(); txtSodienthoai.DataBindings.Add("Text", bs, "SODIENTHOAI", true);
                    

                    lblTongKH.Text = $"Tổng: {bs.Count} khách hàng";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnLuu_Click(object sender, EventArgs e)
        {

            if (txtMakh.Text == string.Empty)
            {
                MessageBox.Show("Hãy nhập mã khách hàng", "Chú ý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMakh.Focus();
                return;
            }
            if (txtHoTen.Text == string.Empty)
            {
                MessageBox.Show("Hãy nhập họ tên khách hàng", "Chú ý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHoTen.Focus();
                return;
            }
            if (txtGioiTinh.Text == string.Empty)
            {
                MessageBox.Show("Hãy nhập giới tính khách hàng", "Chú ý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtGioiTinh.Focus();
                return;
            }
            if (txtSodienthoai.Text == string.Empty)
            {
                MessageBox.Show("Hãy nhập số điện thoại khách hàng", "Chú ý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSodienthoai.Focus();
                return;
            }
            if (txtDiachi.Text == string.Empty)
            {
                MessageBox.Show("Hãy nhập địa chỉ khách hàng", "Chú ý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDiachi.Focus();
                return;
            }
            if (txtEmail.Text == string.Empty)
            {
                MessageBox.Show("Hãy nhập Email khách hàng", "Chú ý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return;
            }
            try
            {
                using (OracleConnection conn = Database.GetConnection())
                {
                    conn.Open();

                    // === MÃ HÓA RSA ===
                    string dcEncrypted = QLBQAO__Encrypted.EncryptRSA(txtDiachi.Text.Trim(), publicKey);
                    string sdtEncrypted = QLBQAO__Encrypted.EncryptRSA(txtSodienthoai.Text.Trim(), publicKey);

                    byte[] dcBlob = Convert.FromBase64String(dcEncrypted);
                    byte[] sdtBlob = Convert.FromBase64String(sdtEncrypted);

                    string sql;
                    OracleCommand cmd;

                    if (them)
                    {
                        if (KiemtratrungMakhachhang()) { MessageBox.Show("Mã khách hàng bị trùng"); return; }

                        sql = @"
                    INSERT INTO KHACHHANG (MAKH, HOTEN, GIOITINH, EMAIL, DIACHI_ENCRYPTED, SODIENTHOAI_ENCRYPTED)
                    VALUES (:MAKH, :HOTEN, :GIOITINH, :EMAIL, :DC, :SDT)";
                        cmd = new OracleCommand(sql, conn);
                        cmd.Parameters.Add(":MAKH", txtMakh.Text.Trim());
                        cmd.Parameters.Add(":HOTEN", txtHoTen.Text.Trim());
                        cmd.Parameters.Add(":GIOITINH", txtGioiTinh.Text.Trim());
                        cmd.Parameters.Add(":EMAIL", txtEmail.Text.Trim());
                        cmd.Parameters.Add(":DC", OracleDbType.Blob).Value = dcBlob;
                        cmd.Parameters.Add(":SDT", OracleDbType.Blob).Value = sdtBlob;
                       
                    }
                    else
                    {
                        sql = @"
                    UPDATE KHACHHANG SET 
                    HOTEN = :HOTEN, GIOITINH = :GIOITINH, EMAIL = :EMAIL,
                    DIACHI_ENCRYPTED = :DC, SODIENTHOAI_ENCRYPTED = :SDT
                    WHERE MAKH = :MAKH";
                        cmd = new OracleCommand(sql, conn);
                        cmd.Parameters.Add(":HOTEN", txtHoTen.Text.Trim());
                        cmd.Parameters.Add(":GIOITINH", txtGioiTinh.Text.Trim());
                        cmd.Parameters.Add(":EMAIL", txtEmail.Text.Trim());
                        cmd.Parameters.Add(":DC", OracleDbType.Blob).Value = dcBlob;
                        cmd.Parameters.Add(":SDT", OracleDbType.Blob).Value = sdtBlob;
                        
                        cmd.Parameters.Add(":MAKH", txtMakh.Text.Trim());
                    }

                    int kq = cmd.ExecuteNonQuery();
                    if (kq > 0)
                    {
                        MessageBox.Show(them ? "Thêm thành công (RSA)" : "Cập nhật thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        if (them)
                            ActivityLogger.Log(frmLogin.Tendangnhap, "Add", "Khách hàng", txtMakh.Text.Trim());
                        else
                            ActivityLogger.Log(frmLogin.Tendangnhap, "Update", "Khách hàng", txtMakh.Text.Trim());
                        LoadDanhSachKhachHang(sender, e);
                        
                        them = false;
                        KhoaNutLenh(true);

                       
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }

            KhoaNutLenh(true);
        }




        private bool KiemtratrungMakhachhang()
        {
            try 
            {
                using (OracleConnection conn = Database.GetConnection())
                {
                    conn.Open();
                
                    string sql = "SELECT COUNT(*) FROM KHACHHANG WHERE MAKH = :MAKH";
                    using (OracleCommand cmd = new OracleCommand(sql, conn))
                    {
                        cmd.Parameters.Add(new OracleParameter("MAKH", txtMakh.Text));
                        int count = Convert.ToInt32(cmd.ExecuteScalar());
                        return (count > 0);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi kiểm tra trùng mã: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return true; 
            }
        }

        private void bindingNavigatorAddNewItem_Click(object sender, EventArgs e)
        {

            KhoaNutLenh(false);
            them = true;
        }

        private void btnHuybo_Click(object sender, EventArgs e)
        {
            bs.CancelEdit();
            KhoaNutLenh(true);
        }

        private void bindingNavigatorDeleteItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            dataGridViewKH.EndEdit();
            bs.EndEdit();

            if (bs.Current == null)
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataRowView current = bs.Current as DataRowView;
            string raw = (string)current["MAKH"];
            string maKH = new string(raw.TakeWhile(c => c != '\0').ToArray()).Trim();

            if (MessageBox.Show($"Bạn có chắc chắn muốn xóa khách hàng [{maKH}] không?", "Xác nhận xóa",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;

            try
            {
                using (OracleConnection conn = Database.GetConnection())
                {
                    conn.Open();
                    string sql = "UPDATE KHACHHANG SET TRANGTHAI = 0 WHERE MAKH LIKE :MAKH";
                    using (OracleCommand cmd = new OracleCommand(sql, conn))
                    {
                        cmd.Parameters.Add("MAKH", OracleDbType.Char).Value = maKH.PadRight(5);
                        int kq = cmd.ExecuteNonQuery();

                        if (kq > 0)
                        {
                            MessageBox.Show($"Xóa khách hàng [{maKH}] thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            ActivityLogger.Log(frmLogin.Tendangnhap, "Soft delete", "Khách hàng", maKH);

                            LoadDanhSachKhachHang(sender, e);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void frmKhachHang_Load_1(object sender, EventArgs e)
        {
           
            // Đảm bảo khóa RSA đã tồn tại
            if (!File.Exists(publicKeyPath) || !File.Exists(privateKeyPath))
            {
                MessageBox.Show("Không tìm thấy khóa RSA! Vui lòng chạy frmMatHang trước.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            publicKey = File.ReadAllText(publicKeyPath);
            privateKey = File.ReadAllText(privateKeyPath);
            KhoaNutLenh(true);
            LoadDanhSachKhachHang(sender, e);
            this.bindingNavigator2.DeleteItem = null;

            // Đảm bảo chỉ gắn 1 lần
            this.bindingNavigatorDeleteItem.Click -= bindingNavigatorDeleteItem_Click;
            this.bindingNavigatorDeleteItem.Click += bindingNavigatorDeleteItem_Click;
        }
      

        private void btnSua_Click(object sender, EventArgs e)
        {
            KhoaNutLenh(false);
        }

        private void lblTongKH_Click(object sender, EventArgs e)
        {

        }
        private void TimKiemKhachHang()
        {
            try
            {
                string keyword = txtTimKiem.Text.Trim().ToLower();

                if (string.IsNullOrEmpty(keyword))
                {
                    // Nếu ô tìm kiếm trống → hiện toàn bộ danh sách
                    bs.Filter = null;
                    lblTongKH.Text = $"Tổng: {bs.Count} khách hàng";
                    return;
                }

                // Tìm trong DataTable đã có (có dữ liệu đã giải mã rồi)
                if (ds.Tables.Count == 0 || !ds.Tables[0].Columns.Contains("HOTEN")) return;

                DataTable dt = ds.Tables[0];

                // Tạo điều kiện lọc (tìm gần đúng, không phân biệt hoa thường)
                StringBuilder filter = new StringBuilder();

                filter.Append($"HOTEN LIKE '%{keyword}%' ");
                filter.Append($"OR MAKH LIKE '%{keyword}%' ");
                filter.Append($"OR EMAIL LIKE '%{keyword}%' ");
                filter.Append($"OR GIOITINH LIKE '%{keyword}%' ");
                filter.Append($"OR DIACHI LIKE '%{keyword}%' ");        // đã giải mã
                filter.Append($"OR SODIENTHOAI LIKE '%{keyword}%' ");   // đã giải mã

                bs.Filter = filter.ToString();

                lblTongKH.Text = $"Tìm thấy: {bs.Count} khách hàng";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            TimKiemKhachHang();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            TimKiemKhachHang();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtTimKiem.Clear();
            TimKiemKhachHang(); // sẽ tự hiện lại toàn bộ
            txtTimKiem.Focus();
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            txtMakh.Clear();
            txtHoTen.Clear();
            txtGioiTinh.Clear();
            txtSodienthoai.Clear();
            txtDiachi.Clear();

            txtEmail.Clear();


            txtTimKiem.Clear();


            txtMakh.Focus();

            LoadDanhSachKhachHang(sender, e);


            if (bs.Count > 0)
                bs.MoveFirst();

            KhoaNutLenh(true);
        }
       
       

        private void btnRestore_Click(object sender, EventArgs e)
        {


          
        }

        private void dataGridViewLogs_CellContentClick(object sender, DataGridViewCellEventArgs e)

        {
      

        }
        
        private void label2_Click(object sender, EventArgs e)
        {

        }
    }

}

