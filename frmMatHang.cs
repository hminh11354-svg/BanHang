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
    using System.Windows.Forms.VisualStyles;
    using Oracle.ManagedDataAccess.Client;
    using Oracle.ManagedDataAccess.Types;

    namespace BanHang
    {
        public partial class frmMatHang : Form
        {

            OracleDataAdapter adapter;
        DataSet ds = new DataSet();
            BindingSource bs = new BindingSource();
            bool them = false;
            // Đường dẫn khóa RSA
            private readonly string publicKeyPath = Path.Combine(Application.StartupPath, "Keys", "public_key.xml");
            private readonly string privateKeyPath = Path.Combine(Application.StartupPath, "Keys", "private_key.xml");
            private string publicKey;
            private string privateKey;
            public frmMatHang()
            {
                InitializeComponent();
            }
           
            private void frmMatHang_Load(object sender, EventArgs e)
            {
            dataGridViewMH.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewMH.MultiSelect = false;
            dataGridViewMH.RowHeadersVisible = false;
            dataGridViewMH.DefaultCellStyle.SelectionBackColor = Color.DeepSkyBlue;
            dataGridViewMH.DefaultCellStyle.SelectionForeColor = Color.White;
            // === TẠO KHÓA RSA (CHẠY 1 LẦN) ===
            string keysDir = Path.Combine(Application.StartupPath, "Keys");
                if (!Directory.Exists(keysDir))
                {
                    Directory.CreateDirectory(keysDir);
                    QLBQAO__Encrypted.GenerateRSAKeys();
                    MessageBox.Show($"Đã tạo khóa RSA tại:\n{keysDir}", "Tạo khóa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                publicKey = File.ReadAllText(publicKeyPath);
                privateKey = File.ReadAllText(privateKeyPath);

                KhoaNutLenh(true);
                TaocomboLoaiHang();
                TaocomboNCC();
                LoadDanhSachMatHang(sender,e);
                this.bindingNavigator1.DeleteItem = null;

                // Đảm bảo chỉ gắn 1 lần
                this.bindingNavigatorDeleteItem.Click -= bindingNavigatorDeleteItem_Click;
                this.bindingNavigatorDeleteItem.Click += bindingNavigatorDeleteItem_Click;

            }
            private void TaocomboLoaiHang()
            {
                using (OracleConnection conn = Database.GetConnection())
                {
                    conn.Open();
                    string sql = "SELECT * FROM LOAIHANG";
                    adapter = new OracleDataAdapter(sql, conn);
                    DataTable dtbLH = new DataTable();
                    adapter.Fill(dtbLH);
                    cboLoai.DataSource = dtbLH;
                    cboLoai.DisplayMember = "TENLOAI";
                    cboLoai.ValueMember = "MALOAI";
                }
            }
            private void TaocomboNCC()
            {
                using (OracleConnection conn = Database.GetConnection())
                {
                    conn.Open();
                    string sql = "SELECT * FROM NHACUNGCAP";
                    adapter = new OracleDataAdapter(sql, conn);
                    DataTable dtbNCC = new DataTable();
                    adapter.Fill(dtbNCC);
                    cboNha.DataSource = dtbNCC;
                    cboNha.DisplayMember = "TENNCC";
                    cboNha.ValueMember = "MANCC";
                }
            }
            private void KhoaNutLenh(bool Khoa)
            {
                bindingNavigatorAddNewItem.Enabled = Khoa;
                btnLuu.Enabled = !Khoa;
                btnHuybo.Enabled = !Khoa;
                bindingNavigatorDeleteItem.Enabled = Khoa;

            }

            private void LoadDanhSachMatHang(object sender, EventArgs e)
            {
                try
                {
                    using (OracleConnection conn = Database.GetConnection())
                    {
                        conn.Open();
                    string sql = @"
    SELECT
        M.MAMH,
        M.TENMH_ENCRYPTED, 
        M.ENCRYPTED_KEY, 
        M.IV,
        L.TENLOAI AS LOAIHANG,
        N.TENNCC AS NHACUNGCAP,
        M.DONVITINH,
        M.SOLUONG,
        M.GIA
    FROM MATHANG M
    JOIN LOAIHANG L ON M.MALOAI = L.MALOAI
    JOIN NHACUNGCAP N ON M.MANCC = N.MANCC
    WHERE M.TRANGTHAI = 1                
      AND L.TRANGTHAI = 1                
      AND N.TRANGTHAI = 1                
    ORDER BY M.MAMH";

                    DataTable dt = new DataTable();
                        dt.Columns.Add("MAMH", typeof(string));
                        dt.Columns.Add("TENMH", typeof(string)); // Giải mã
                        dt.Columns.Add("LOAIHANG", typeof(string));
                        dt.Columns.Add("NHACUNGCAP", typeof(string));
                        dt.Columns.Add("DONVITINH", typeof(string));
                        dt.Columns.Add("SOLUONG", typeof(int));
                        dt.Columns.Add("GIA", typeof(decimal));

                        using (OracleCommand cmd = new OracleCommand(sql, conn))
                        using (OracleDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                DataRow row = dt.NewRow();
                                row["MAMH"] = reader["MAMH"]?.ToString() ?? "";
                                row["LOAIHANG"] = reader["LOAIHANG"]?.ToString() ?? "";
                                row["NHACUNGCAP"] = reader["NHACUNGCAP"]?.ToString() ?? "";
                                row["DONVITINH"] = reader["DONVITINH"]?.ToString() ?? "";
                                row["SOLUONG"] = reader["SOLUONG"] is DBNull ? 0 : Convert.ToInt32(reader["SOLUONG"]);
                                row["GIA"] = reader["GIA"] is DBNull ? 0 : Convert.ToDecimal(reader["GIA"]);

                                // === GIẢI MÃ TÊN MẶT HÀNG (HYBRID) ===
                                try
                                {
                                    int tenIdx = reader.GetOrdinal("TENMH_ENCRYPTED");
                                    int keyIdx = reader.GetOrdinal("ENCRYPTED_KEY");
                                    int ivIdx = reader.GetOrdinal("IV");

                                    if (!reader.IsDBNull(tenIdx) && !reader.IsDBNull(keyIdx) && !reader.IsDBNull(ivIdx))
                                    {
                                        OracleBlob tenBlob = reader.GetOracleBlob(tenIdx);
                                        OracleBlob keyBlob = reader.GetOracleBlob(keyIdx);
                                        OracleBlob ivBlob = reader.GetOracleBlob(ivIdx);

                                        byte[] encryptedData = tenBlob.Value;
                                        byte[] encryptedKey = keyBlob.Value;
                                        byte[] iv = ivBlob.Value;

                                        row["TENMH"] = QLBQAO__Encrypted.DecryptHybrid(encryptedData, encryptedKey, iv, privateKey);
                                    }
                                    else
                                    {
                                        row["TENMH"] = "";
                                    }
                                }
                                catch
                                {
                                    row["TENMH"] = "[Lỗi giải mã]";
                                }

                                dt.Rows.Add(row);
                            }
                        }

                        ds.Tables.Clear();
                        ds.Tables.Add(dt);
                        bs.DataSource = dt;
                        dataGridViewMH.DataSource = bs;
                        bindingNavigator1.BindingSource = bs;

                        // DataBinding
                        txtMaHang.DataBindings.Clear(); txtMaHang.DataBindings.Add("Text", bs, "MAMH", true);
                        txtTenHang.DataBindings.Clear(); txtTenHang.DataBindings.Add("Text", bs, "TENMH", true);
                        cboLoai.DataBindings.Clear(); cboLoai.DataBindings.Add("Text", bs, "LOAIHANG", true);
                        cboNha.DataBindings.Clear(); cboNha.DataBindings.Add("Text", bs, "NHACUNGCAP", true);
                        txtDVT.DataBindings.Clear(); txtDVT.DataBindings.Add("Text", bs, "DONVITINH", true);
                        txtSoLuong.DataBindings.Clear(); txtSoLuong.DataBindings.Add("Text", bs, "SOLUONG", true);
                        txtGia.DataBindings.Clear(); txtGia.DataBindings.Add("Text", bs, "GIA", true);

                        lblTongMH.Text = $"Tổng: {bs.Count} mặt hàng";
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi tải dữ liệu:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            private void btnLuu_Click(object sender, EventArgs e)
            {


                if (txtMaHang.Text == string.Empty)
                {
                    MessageBox.Show("Hãy nhập mã hàng", "Chú ý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMaHang.Focus();
                    return;
                }
                if (txtTenHang.Text == string.Empty)
                {
                    MessageBox.Show("Hãy nhập tên hàng", "Chú ý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTenHang.Focus();
                    return;
                }
                if (txtSoLuong.Text == string.Empty)
                {
                    MessageBox.Show("Hãy nhập số lượng", "Chú ý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtSoLuong.Focus();
                    return;
                }

                int soLuong;
                if (!int.TryParse(txtSoLuong.Text, out soLuong))
                {
                    MessageBox.Show("Số lượng phải là một con số", "Chú ý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtSoLuong.Focus();
                    return;
                }

                decimal gia;
                if (!decimal.TryParse(txtGia.Text, out gia))
                {
                    MessageBox.Show("Giá phải là một con số", "Chú ý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtGia.Focus();
                    return;
                }

                if (cboLoai.SelectedValue == null)
                {
                    MessageBox.Show("Bạn chưa chọn loại hàng", "Chú ý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (cboNha.SelectedValue == null)
                {
                    MessageBox.Show("Bạn chưa chọn nhà cung cấp", "Chú ý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                try
                {
                    using (OracleConnection conn = Database.GetConnection())
                    {
                        conn.Open();

                        // === MÃ HÓA LAI (HYBRID) ===
                        var (encryptedData, encryptedKey, iv) = QLBQAO__Encrypted.EncryptHybrid(txtTenHang.Text.Trim(), publicKey);
                        byte[] tenBlob = encryptedData;
                        byte[] keyBlob = encryptedKey;
                        byte[] ivBlob = iv;

                        string sql;
                        OracleCommand cmd;
                   
                    if (them)
                        {
                            if (KiemtratrungMatHangTenHang()) { MessageBox.Show("Mã hoặc tên hàng đã tồn tại!"); return; }

                            sql = @"
                                INSERT INTO MATHANG 
                                (MAMH, TENMH_ENCRYPTED, ENCRYPTED_KEY, IV, MALOAI, MANCC, DONVITINH, SOLUONG, GIA)
                                VALUES (:MAMH, :TENMH_ENC, :ENC_KEY, :IV, :MALOAI, :MANCC, :DONVITINH, :SOLUONG, :GIA)";
                            cmd = new OracleCommand(sql, conn);
                            cmd.Parameters.Add("MAMH", txtMaHang.Text.Trim());
                            cmd.Parameters.Add("TENMH_ENC", OracleDbType.Blob).Value = tenBlob;
                            cmd.Parameters.Add("ENC_KEY", OracleDbType.Blob).Value = keyBlob;
                            cmd.Parameters.Add("IV", OracleDbType.Blob).Value = ivBlob;
                            cmd.Parameters.Add("MALOAI", cboLoai.SelectedValue);
                            cmd.Parameters.Add("MANCC", cboNha.SelectedValue);
                            cmd.Parameters.Add("DONVITINH", txtDVT.Text.Trim());
                            cmd.Parameters.Add("SOLUONG", soLuong);
                            cmd.Parameters.Add("GIA", gia);
                        }
                        else
                        {
                            sql = @"
                                UPDATE MATHANG SET 
                                TENMH_ENCRYPTED = :TENMH_ENC, ENCRYPTED_KEY = :ENC_KEY, IV = :IV,
                                MALOAI = :MALOAI, MANCC = :MANCC, DONVITINH = :DONVITINH,
                                SOLUONG = :SOLUONG, GIA = :GIA
                                WHERE MAMH = :MAMH";
                            cmd = new OracleCommand(sql, conn);
                            cmd.Parameters.Add("TENMH_ENC", OracleDbType.Blob).Value = tenBlob;
                            cmd.Parameters.Add("ENC_KEY", OracleDbType.Blob).Value = keyBlob;
                            cmd.Parameters.Add("IV", OracleDbType.Blob).Value = ivBlob;
                            cmd.Parameters.Add("MALOAI", cboLoai.SelectedValue);
                            cmd.Parameters.Add("MANCC", cboNha.SelectedValue);
                            cmd.Parameters.Add("DONVITINH", txtDVT.Text.Trim());
                            cmd.Parameters.Add("SOLUONG", soLuong);
                            cmd.Parameters.Add("GIA", gia);
                            cmd.Parameters.Add("MAMH", txtMaHang.Text.Trim());
                        }

                        int kq = cmd.ExecuteNonQuery();
                        if (kq > 0)
                        {
                            MessageBox.Show(them ? "Thêm thành công (Hybrid Encryption)!" : "Cập nhật thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        if (them)
                            ActivityLogger.Log(frmLogin.Tendangnhap, "Add", "Mặt hàng", txtMaHang.Text.Trim());
                        else
                            ActivityLogger.Log(frmLogin.Tendangnhap, "Update", "Mặt hàng", txtMaHang.Text.Trim());
                        LoadDanhSachMatHang(sender,e);
                            them = false;
                            KhoaNutLenh(true);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                KhoaNutLenh(true);
            }




            private bool KiemtratrungMatHangTenHang()
            {
            using (OracleConnection conn = Database.GetConnection())
            {
                conn.Open();
                string sql = "SELECT COUNT(*) FROM MATHANG WHERE TRIM(MAMH) = :ma";
                using (OracleCommand cmd = new OracleCommand(sql, conn))
                {
                    cmd.Parameters.Add("ma", txtMaHang.Text.Trim().ToUpper());
                    return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                }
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

            private void btnSua_Click(object sender, EventArgs e)
            {
                KhoaNutLenh(false);
            }

            private void bindingNavigatorDeleteItem_Click(object sender, EventArgs e)
            {
           
            if (bs.Current == null)
            {
                MessageBox.Show("Vui lòng chọn mặt hàng cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataRowView current = bs.Current as DataRowView;
            string maMH = ((string)current["MAMH"]).TrimEnd(' ', '\0'); 

            if (MessageBox.Show($"Bạn có chắc chắn muốn xóa mặt hàng [{maMH}] không?", "Xác nhận xóa",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;

            try
            {
                using (OracleConnection conn = Database.GetConnection())
                {
                    conn.Open();
                    string sql = "UPDATE MATHANG SET TRANGTHAI = 0 WHERE MAMH LIKE :MAMH";
                    using (OracleCommand cmd = new OracleCommand(sql, conn))
                    {
                        cmd.Parameters.Add("MAMH", OracleDbType.Char).Value = maMH.PadRight(20);
                        int kq = cmd.ExecuteNonQuery();

                        if (kq > 0)
                        {
                            MessageBox.Show("Xóa mặt hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);


                            ActivityLogger.Log(frmLogin.Tendangnhap, "Soft delete", "Mặt hàng", maMH);

                            LoadDanhSachMatHang(sender, e);                        
                        }

                        else
                        {
                            MessageBox.Show("Không tìm thấy mặt hàng để xóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

            private void label8_Click(object sender, EventArgs e)
            {

            }
        private void TimKiemMatHang()
        {
            try
            {
                // Kiểm tra nếu chưa load dữ liệu thì bỏ qua
                if (bs == null || bs.DataSource == null) return;

                string keyword = txtTimKiem.Text.Trim();

                if (string.IsNullOrEmpty(keyword))
                {
                    bs.Filter = null; // Hiện toàn bộ
                    lblTongMH.Text = $"Tổng: {bs.Count} mặt hàng";
                    return;
                }

                // Chuyển từ khóa về chữ thường để tìm không phân biệt hoa/thường
                keyword = keyword.ToLower();

                // Lấy DataTable hiện tại (đã có dữ liệu giải mã)
                DataTable dt = (bs.DataSource as DataTable);
                if (dt == null) return;

                // Tạo điều kiện lọc
                StringBuilder filter = new StringBuilder();
                bool first = true;

                foreach (DataColumn col in dt.Columns)
                {
                    // Chỉ tìm trên các cột văn bản (loại bỏ cột ảnh nếu có)
                    if (col.DataType == typeof(string) ||
                        col.DataType == typeof(decimal) ||
                        col.DataType == typeof(int))
                    {
                        if (!first) filter.Append(" OR ");
                        filter.Append($"Convert({col.ColumnName}, 'System.String') LIKE '%{keyword}%'");
                        first = false;
                    }
                }

                // Nếu không có cột nào để tìm → thoát
                if (first) return;

                bs.Filter = filter.ToString();
                lblTongMH.Text = $"Tìm thấy: {bs.Count} mặt hàng";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            TimKiemMatHang();
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            TimKiemMatHang();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtTimKiem.Clear();
            TimKiemMatHang();
            txtTimKiem.Focus();
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            txtMaHang.Clear();
            txtTenHang.Clear();

            cboLoai.SelectedIndex = -1;

            cboNha.SelectedIndex = -1;

            txtSoLuong.Clear();
            txtDVT.Clear();
            txtGia.Clear();

            txtTimKiem.Clear();


            txtMaHang.Focus();

            LoadDanhSachMatHang(sender, e);


            if (bs.Count > 0)
                bs.MoveFirst();

            KhoaNutLenh(true);
        }
    }
}