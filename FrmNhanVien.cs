using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Oracle.ManagedDataAccess.Client;

namespace BanHang
{
    public partial class FrmNhanVien : Form
    {
      
        private OracleConnection conn;
        private OracleDataAdapter adapter;
        private DataTable dt;
        private BindingSource bindingSource;
        private string tableName = "NHANVIEN";

        public FrmNhanVien()
        {
            InitializeComponent();
            conn = Database.GetConnection();
            SetupUiEvents();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            LoadData();
        }

        private void SetupUiEvents()
        {
            // ToolStrip buttons on BindingNavigator
            try { this.tsbSave.Click += BtnSave_Click; } catch { }
            try { this.tsbReload.Click += BtnReload_Click; } catch { }
            try { this.tsbEdit.Click += BtnEdit_Click; } catch { }

            try { this.bindingNavigatorAddNewItem.Click += bindingNavigatorAddNewItem_Click; } catch { }
            try { this.bindingNavigatorDeleteItem.Click += bindingNavigatorDeleteItem_Click; } catch { }
           
        }

        private void LoadData()
        {
            try
            {
                if (conn.State != ConnectionState.Open)
                    conn.Open();

                adapter = new OracleDataAdapter($"SELECT * FROM {tableName} WHERE TRANGTHAI = 1", conn);
                var builder = new OracleCommandBuilder(adapter);
                dt = new DataTable();
                adapter.Fill(dt);
                if (dt.Columns.Contains("MANV")) dt.PrimaryKey = new DataColumn[] { dt.Columns["MANV"] };

                bindingSource = new BindingSource { DataSource = dt };
                dgvNhanvvien.DataSource = bindingSource;
                bindingNavigator1.BindingSource = bindingSource;

                SetupDataBindings();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }
        }

        private void SetupDataBindings()
        {
            if (bindingSource == null) return;

            try { txtMaNV.DataBindings.Clear(); } catch { }
            try { txtHoTen.DataBindings.Clear(); } catch { }
            try { cboGioiTinh.DataBindings.Clear(); } catch { }
            try { dtpNgaySinh.DataBindings.Clear(); } catch { }
            try { txtDienThoai.DataBindings.Clear(); } catch { }
            try { txtDiaChi.DataBindings.Clear(); } catch { }
            try { txtEmail.DataBindings.Clear(); } catch { }

            try { txtMaNV.DataBindings.Add("Text", bindingSource, "MANV", true, DataSourceUpdateMode.OnPropertyChanged); } catch { }
            try { txtHoTen.DataBindings.Add("Text", bindingSource, "HOTEN", true, DataSourceUpdateMode.OnPropertyChanged); } catch { }
            try { cboGioiTinh.DataBindings.Add("Text", bindingSource, "GIOITINH", true, DataSourceUpdateMode.OnPropertyChanged); } catch { }
            try { dtpNgaySinh.DataBindings.Add("Value", bindingSource, "NGAYSINH", true, DataSourceUpdateMode.OnPropertyChanged, DateTime.Now); } catch { }
            try { txtDienThoai.DataBindings.Add("Text", bindingSource, "DIENTHOAI", true, DataSourceUpdateMode.OnPropertyChanged); } catch { }
            try { txtDiaChi.DataBindings.Add("Text", bindingSource, "DIACHI", true, DataSourceUpdateMode.OnPropertyChanged); } catch { }
            try { txtEmail.DataBindings.Add("Text", bindingSource, "EMAIL", true, DataSourceUpdateMode.OnPropertyChanged); } catch { }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            // Enable editing of current row fields - user edits controls directly
            MessageBox.Show("Bạn có thể chỉnh sửa các trường, sau đó nhấn Lưu (icon trên toolbar).", "Sửa", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            SaveData();
        }

        private void BtnReload_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        public void SaveData()
        {
            string manv = txtMaNV.Text.Trim();
            string actionType = string.Empty;
            DataRowView current = bindingSource.Current as DataRowView;

            if (current != null)
            {
                // Kiểm tra RowState để xác định hành động (Added hoặc Modified)
                if (current.Row.RowState == DataRowState.Added) actionType = "Add";
                else if (current.Row.RowState == DataRowState.Modified) actionType = "Update";
            }

            try
            {
                if (bindingSource != null) bindingSource.EndEdit();
                // ... (phần kết nối và adapter như cũ)

                if (conn.State != ConnectionState.Open)
                    conn.Open();

                var builder = new OracleCommandBuilder(adapter);
                adapter.Update(dt);

                // 🟢 GHI LOG HÀNH ĐỘNG THÊM/SỬA
                if (!string.IsNullOrEmpty(actionType) && !string.IsNullOrEmpty(manv))
                {
                    ActivityLogger.Log(frmLogin.Tendangnhap, actionType, "Nhân viên", manv);
                }

                MessageBox.Show("Lưu thay đổi thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();

                // Tải lại dữ liệu sau khi lưu
                LoadData();
            }
        }

        public void ReloadData()
        {
            LoadData();
        }

        private void FrmNhanVien_Load(object sender, EventArgs e)
        {

        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }

        private void bindingNavigatorDeleteItem_Click(object sender, EventArgs e)
        {
            string manv = string.Empty;

            // Lấy mã nhân viên đang được chọn trên BindingSource
            DataRowView current = bindingSource.Current as DataRowView;
            if (current != null && current.Row.Table.Columns.Contains("MANV"))
            {
                manv = current["MANV"].ToString().Trim();
            }

            if (string.IsNullOrEmpty(manv))
            {
                MessageBox.Show("Chọn nhân viên để xóa.");
                return;
            }
            if (MessageBox.Show($"Bạn có chắc muốn xóa mềm nhân viên [{manv}]?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes) return;

            try
            {
                if (conn.State != ConnectionState.Open) conn.Open();

                // THỰC HIỆN XÓA MỀM (SOFT DELETE)
                string sql = $"UPDATE {tableName} SET TRANGTHAI = 0 WHERE MANV = :MANV";
                using (OracleCommand cmd = new OracleCommand(sql, conn))
                {
                    // MANV thường là kiểu CHAR(N), cần đệm (pad) nếu cần, hoặc dùng hàm TRIM trong SQL.
                    // Để đơn giản và an toàn, dùng mã đã trim() và dựa vào TRIM trong hàm khôi phục.
                    cmd.Parameters.Add("MANV", OracleDbType.Char).Value = manv;

                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        // 🟢 GHI LOG HÀNH ĐỘNG XÓA MỀM
                        ActivityLogger.Log(frmLogin.Tendangnhap, "Soft delete", "Nhân viên", manv);

                        MessageBox.Show($"Đã xóa mềm nhân viên [{manv}] thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadData(); // Tải lại dữ liệu sau khi xóa
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa mềm: " + ex.Message);
            }
            finally
            {
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }

        private void bindingNavigatorAddNewItem_Click(object sender, EventArgs e)
        {
            
        }

        private void tsbSave_Click(object sender, EventArgs e)
        {

        }
    }
}
