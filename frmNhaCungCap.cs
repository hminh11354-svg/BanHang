using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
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
    public partial class frmNhaCungCap : Form
    {
        OracleDataAdapter adapter;
        DataSet ds = new DataSet();
        BindingSource bs = new BindingSource();
        bool them = false;
        public frmNhaCungCap()
        {
            InitializeComponent();
            KhoaNutLenh(true);
        }


        private void KhoaNutLenh(bool Khoa)
        {
            bindingNavigatorAddNewItem.Enabled = Khoa;
            bindingNavigatorDeleteItem.Enabled = Khoa;
            btnLuu.Enabled = !Khoa;
            btnHuybo.Enabled = !Khoa;
            btnSua.Enabled = Khoa;

        }
            private void LoadDanhSachNCC(object sender, EventArgs e)
            {
            dataGridViewNCC.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewNCC.MultiSelect = false;
            dataGridViewNCC.RowHeadersVisible = false;
            dataGridViewNCC.DefaultCellStyle.SelectionBackColor = Color.DeepSkyBlue;
            dataGridViewNCC.DefaultCellStyle.SelectionForeColor = Color.White;
            try
            {
                using (OracleConnection conn = Database.GetConnection())
                {
                    conn.Open();

                    string sql = @"
                SELECT MANCC, TENNCC, DIACHI, SODIENTHOAI_ENCRYPTED, EMAIL_ENCRYPTED 
                FROM NHACUNGCAP WHERE TRANGTHAI = 1
                ORDER BY MANCC";

                    using (OracleDataAdapter adapter = new OracleDataAdapter(sql, conn))
                    {
                        // Xóa bảng cũ
                        if (ds.Tables.Contains("NHACUNGCAP"))
                            ds.Tables["NHACUNGCAP"].Clear();

                        DataTable dt = new DataTable("NHACUNGCAP");
                        dt.Columns.Add("MANCC", typeof(string));
                        dt.Columns.Add("TENNCC", typeof(string));
                        dt.Columns.Add("DIACHI", typeof(string));
                        dt.Columns.Add("SODIENTHOAI", typeof(string));
                        dt.Columns.Add("EMAIL", typeof(string));

                        using (OracleCommand cmd = new OracleCommand(sql, conn))
                        using (OracleDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                DataRow row = dt.NewRow();
                                row["MANCC"] = reader["MANCC"]?.ToString() ?? "";
                                row["TENNCC"] = reader["TENNCC"]?.ToString() ?? "";
                                row["DIACHI"] = reader["DIACHI"]?.ToString() ?? "";

                                // === GIẢI MÃ SỐ ĐIỆN THOẠI ===
                                try
                                {
                                    int phoneColIndex = reader.GetOrdinal("SODIENTHOAI_ENCRYPTED");
                                    if (!reader.IsDBNull(phoneColIndex))
                                    {
                                        OracleBlob blob = reader.GetOracleBlob(phoneColIndex); // DÙNG CHỈ SỐ CỘT
                                        byte[] phoneBytes = blob.Value;
                                        string phoneBase64 = Encoding.UTF8.GetString(phoneBytes);
                                        row["SODIENTHOAI"] = QLBQAO__Encrypted.DecryptAES(phoneBase64);
                                    }
                                    else
                                    {
                                        row["SODIENTHOAI"] = "";
                                    }
                                }
                                catch
                                {
                                    row["SODIENTHOAI"] = "[Lỗi giải mã]";
                                }

                                // === GIẢI MÃ EMAIL ===
                                try
                                {
                                    int emailColIndex = reader.GetOrdinal("EMAIL_ENCRYPTED");
                                    if (!reader.IsDBNull(emailColIndex))
                                    {
                                        OracleBlob blob = reader.GetOracleBlob(emailColIndex); // DÙNG CHỈ SỐ CỘT
                                        byte[] emailBytes = blob.Value;
                                        string emailBase64 = Encoding.UTF8.GetString(emailBytes);
                                        row["EMAIL"] = QLBQAO__Encrypted.DecryptAES(emailBase64);
                                    }
                                    else
                                    {
                                        row["EMAIL"] = "";
                                    }
                                }
                                catch
                                {
                                    row["EMAIL"] = "[Lỗi giải mã]";
                                }
                                dt.Rows.Add(row);
                            }
                        }

                        ds.Tables.Clear();
                        ds.Tables.Add(dt);

                        bs.DataSource = dt;
                        dataGridViewNCC.DataSource = bs;
                        bindingNavigator1.BindingSource = bs;

                        // DataBinding
                        txtMaNCC.DataBindings.Clear(); txtMaNCC.DataBindings.Add("Text", bs, "MANCC", true);
                        txtTenNCC.DataBindings.Clear(); txtTenNCC.DataBindings.Add("Text", bs, "TENNCC", true);
                        txtDiachi.DataBindings.Clear(); txtDiachi.DataBindings.Add("Text", bs, "DIACHI", true);
                        txtSdt.DataBindings.Clear(); txtSdt.DataBindings.Add("Text", bs, "SODIENTHOAI", true);
                        txtEmail.DataBindings.Clear(); txtEmail.DataBindings.Add("Text", bs, "EMAIL", true);

                        dataGridViewNCC.AutoResizeColumns();
                        lblTongNCC.Text = $"Tổng: {bs.Count} nhà cung cấp";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private bool KiemtratrungMaNCC()
        {
            using (OracleConnection conn = Database.GetConnection())
            {
                conn.Open();
                string sql = "SELECT COUNT(*) FROM NHACUNGCAP WHERE MANCC = :ma";
                using (OracleCommand cmd = new OracleCommand(sql, conn))
                {
                    cmd.Parameters.Add("ma", txtMaNCC.Text.Trim());
                    return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                }
            }
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void frmNhaCungCap_Load(object sender, EventArgs e)
        {

            LoadDanhSachNCC(sender, e);
            KhoaNutLenh(true);
            this.bindingNavigator1.DeleteItem = null;

            // Đảm bảo chỉ gắn 1 lần
            this.bindingNavigatorDeleteItem.Click -= bindingNavigatorDeleteItem_Click;
            this.bindingNavigatorDeleteItem.Click += bindingNavigatorDeleteItem_Click;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            // === KIỂM TRA ĐẦU VÀO ===
            if (string.IsNullOrWhiteSpace(txtMaNCC.Text))
            {
                MessageBox.Show("Hãy nhập mã nhà cung cấp!", "Chú ý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaNCC.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtTenNCC.Text))
            {
                MessageBox.Show("Hãy nhập tên nhà cung cấp!", "Chú ý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenNCC.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtDiachi.Text))
            {
                MessageBox.Show("Hãy nhập địa chỉ!", "Chú ý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDiachi.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtSdt.Text))
            {
                MessageBox.Show("Hãy nhập số điện thoại!", "Chú ý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSdt.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Hãy nhập email!", "Chú ý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return;
            }

            try
            {
                using (OracleConnection conn = Database.GetConnection())
                {
                    conn.Open();

                    // === MÃ HÓA DỮ LIỆU TẠI ỨNG DỤNG (AES) ===
                    string plainPhone = txtSdt.Text.Trim();
                    string plainEmail = txtEmail.Text.Trim();

                    string encryptedPhoneBase64 = QLBQAO__Encrypted.EncryptAES(plainPhone);
                    string encryptedEmailBase64 = QLBQAO__Encrypted.EncryptAES(plainEmail);

                    // Chuyển thành byte để lưu BLOB
                    byte[] phoneBlob = Encoding.UTF8.GetBytes(encryptedPhoneBase64);
                    byte[] emailBlob = Encoding.UTF8.GetBytes(encryptedEmailBase64);

                    string sql;
                    OracleCommand cmd;

                    if (them) // === THÊM MỚI ===
                    {
                        if (KiemtratrungMaNCC())
                        {
                            MessageBox.Show("Mã NCC đã tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        sql = @"INSERT INTO NHACUNGCAP 
                        (MANCC, TENNCC, DIACHI, SODIENTHOAI_ENCRYPTED, EMAIL_ENCRYPTED) 
                        VALUES (:ma, :ten, :dc, :dt, :em)";

                        cmd = new OracleCommand(sql, conn);
                        cmd.Parameters.Add("ma", OracleDbType.Varchar2).Value = txtMaNCC.Text.Trim();
                        cmd.Parameters.Add("ten", OracleDbType.NVarchar2).Value = txtTenNCC.Text.Trim();
                        cmd.Parameters.Add("dc", OracleDbType.NVarchar2).Value = txtDiachi.Text.Trim();
                        cmd.Parameters.Add("dt", OracleDbType.Blob).Value = phoneBlob;
                        cmd.Parameters.Add("em", OracleDbType.Blob).Value = emailBlob;
                    }
                    else // === CẬP NHẬT ===
                    {
                        sql = @"UPDATE NHACUNGCAP 
                        SET TENNCC = :ten, 
                            DIACHI = :dc, 
                            SODIENTHOAI_ENCRYPTED = :dt, 
                            EMAIL_ENCRYPTED = :em 
                        WHERE MANCC = :ma";

                        cmd = new OracleCommand(sql, conn);
                        cmd.Parameters.Add("ten", OracleDbType.NVarchar2).Value = txtTenNCC.Text.Trim();
                        cmd.Parameters.Add("dc", OracleDbType.NVarchar2).Value = txtDiachi.Text.Trim();
                        cmd.Parameters.Add("dt", OracleDbType.Blob).Value = phoneBlob;
                        cmd.Parameters.Add("em", OracleDbType.Blob).Value = emailBlob;
                        cmd.Parameters.Add("ma", OracleDbType.Varchar2).Value = txtMaNCC.Text.Trim();
                    }

                    int rows = cmd.ExecuteNonQuery();

                    if (rows > 0)
                    {
                        MessageBox.Show(them ? "Thêm thành công! (Đã mã hóa SĐT & Email)" : "Cập nhật thành công!",
                                        "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        if (them)
                            ActivityLogger.Log(frmLogin.Tendangnhap, "Add", "Nhà cung cấp", txtMaNCC.Text.Trim());
                        else
                            ActivityLogger.Log(frmLogin.Tendangnhap, "Update", "Nhà cung cấp", txtMaNCC.Text.Trim());
                        LoadDanhSachNCC(sender, e); // Tải lại danh sách
                        them = false;
                        KhoaNutLenh(true);
                    }
                    else
                    {
                        MessageBox.Show("Không có bản ghi nào được thay đổi!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu dữ liệu:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

      
        private void btnSua_Click(object sender, EventArgs e)
        {

            if (bs.Current == null)
            {
                MessageBox.Show("Chọn một nhà cung cấp để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            them = false;
            KhoaNutLenh(false);
            txtTenNCC.Focus();
        }

        private void bindingNavigatorAddNewItem_Click(object sender, EventArgs e)
        {


            bs.AddNew();
            txtMaNCC.Clear();
            txtTenNCC.Clear();
            txtDiachi.Clear();
            txtSdt.Clear();
            txtEmail.Clear();
            txtMaNCC.Focus();
            them = true;
            KhoaNutLenh(false);
        }

        private void btnHuybo_Click(object sender, EventArgs e)
        {
            bs.CancelEdit();
            them = false;
            KhoaNutLenh(true);
        }

        private void bindingNavigatorDeleteItem_Click(object sender, EventArgs e)
        {
           
           
          

           

            if (string.IsNullOrWhiteSpace(txtMaNCC.Text))
            {
                MessageBox.Show("Vui lòng chọn nhà cung cấp cần xóa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DataRowView current = bs.Current as DataRowView;
            string maNCC = ((string)current["MANCC"]).TrimEnd(' ', '\0');

            if (MessageBox.Show($"Bạn có chắc chắn muốn xóa nhà cung cấp [{maNCC}] này không?", "Chú ý",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    string sql = "UPDATE NHACUNGCAP SET TRANGTHAI = 0 WHERE MANCC LIKE :MANCC";
                    using (OracleConnection conn = Database.GetConnection())
                    {
                        conn.Open();
                        using (OracleCommand cmd = new OracleCommand(sql, conn))
                        {
                            cmd.Parameters.Add(new OracleParameter("MANCC", txtMaNCC.Text.Trim()));

                            int kq = cmd.ExecuteNonQuery();
                            if (kq > 0)
                            {
                                MessageBox.Show("Xóa nhà cung cấp thành công!", "Thông báo",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                                ActivityLogger.Log(frmLogin.Tendangnhap, "Soft delete", "Nhà cung cấp", maNCC);
                                LoadDanhSachNCC(sender, e);
                            }
                            else
                            {
                                MessageBox.Show("Không tìm thấy mã nhà cung cấp cần xóa!", "Cảnh báo",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                        }
                    }
                }
             
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa nhà cung cấp: " + ex.Message, "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }

        private void lblTimKiem_Click(object sender, EventArgs e)
        {

        }
        private void TimKiemNhaCungCap()
        {
            try
            {
                // Nếu chưa có dữ liệu thì bỏ qua
                if (bs == null || bs.DataSource == null) return;

                string keyword = txtTimKiem.Text.Trim();

                if (string.IsNullOrEmpty(keyword))
                {
                    bs.Filter = null;
                    lblTongNCC.Text = $"Tổng: {bs.Count} nhà cung cấp";
                    return;
                }

                keyword = keyword.ToLower();
                DataTable dt = (bs.DataSource as DataTable);
                if (dt == null) return;

                // Tạo điều kiện lọc linh hoạt trên mọi cột
                StringBuilder filter = new StringBuilder();
                bool first = true;

                foreach (DataColumn col in dt.Columns)
                {
                    // Chỉ tìm trên các cột chữ, số, email...
                    if (col.DataType == typeof(string) ||
                        col.DataType == typeof(int) ||
                        col.DataType == typeof(decimal))
                    {
                        if (!first) filter.Append(" OR ");
                        filter.Append($"Convert({col.ColumnName}, 'System.String') LIKE '%{keyword}%'");
                        first = false;
                    }
                }

                if (first) return; // Không có cột nào để tìm

                bs.Filter = filter.ToString();
                lblTongNCC.Text = $"Tìm thấy: {bs.Count} nhà cung cấp";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtTimKiem.Clear();
            TimKiemNhaCungCap();
            txtTimKiem.Focus();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            TimKiemNhaCungCap();
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            TimKiemNhaCungCap();
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            txtMaNCC.Clear();
            txtTenNCC.Clear();
            txtSdt.Clear();
            txtDiachi.Clear();

            txtEmail.Clear();


            txtTimKiem.Clear();


            txtMaNCC.Focus();

            LoadDanhSachNCC(sender,e);


            if (bs.Count > 0)
                bs.MoveFirst();

            KhoaNutLenh(true);
        }
    }
}
