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
    public partial class frmNhatKyHoatDong : Form
    {
        public frmNhatKyHoatDong()
        {
            InitializeComponent();
        }

        private void frmNhatKyHoatDong_Load(object sender, EventArgs e)
        {
            LoadLogs();
            ConfigGrid();
        }
        private void ConfigGrid()
        {
            dgvLog.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLog.MultiSelect = false;
            dgvLog.RowHeadersVisible = false;
            dgvLog.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLog.DefaultCellStyle.SelectionBackColor = Color.DeepSkyBlue;
            dgvLog.DefaultCellStyle.SelectionForeColor = Color.White;
        }
        public void LoadLogs()  
        {
            try
            {
                using (OracleConnection conn = Database.GetConnection())
                {
                    conn.Open();
                    string sql = "SELECT LOGID, USERNAME, ACTION, TIMESTAMP FROM USER_ACTIVITY_LOG ORDER BY TIMESTAMP DESC";
                    using (OracleDataAdapter da = new OracleDataAdapter(sql, conn))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgvLog.DataSource = dt;

                        dgvLog.Columns["LOGID"].Visible = false;
                        dgvLog.Columns["USERNAME"].HeaderText = "Người dùng";
                        dgvLog.Columns["ACTION"].HeaderText = "Hành động";
                        dgvLog.Columns["TIMESTAMP"].HeaderText = "Thời gian";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải nhật ký: " + ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            LoadLogs();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (dgvLog.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn một dòng nhật ký!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string action = dgvLog.CurrentRow.Cells["ACTION"].Value?.ToString() ?? "";

            // Chỉ cho phép phục hồi từ hành động Soft delete
            if (!action.Contains("Soft delete"))
            {
                MessageBox.Show("Chỉ có thể phục hồi các mục bị xóa mềm (Soft delete).", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string ma = ExtractId(action);
            string loai = ExtractObjectType(action);

            if (string.IsNullOrEmpty(ma) || string.IsNullOrEmpty(loai))
            {
                MessageBox.Show("Không xác định được thông tin phục hồi.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (MessageBox.Show($"Phục hồi {loai} có mã [{ma}] ?", "Xác nhận phục hồi",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    using (OracleConnection conn = Database.GetConnection())
                    {
                        conn.Open();
                        string table = GetTableName(loai);
                        string keyCol = GetKeyColumn(loai);

                        string sql = $"UPDATE {table} SET TRANGTHAI = 1 WHERE {keyCol} = :MA";
                        using (OracleCommand cmd = new OracleCommand(sql, conn))
                        {
                            int maxLength = 5;
                            if (loai == "Tài khoản") maxLength = 100;
                            if(loai == "Mặt hàng") maxLength = 20;
                            if (loai == "Nhà cung cấp") maxLength = 5;
                            if (loai == "Loại hàng") maxLength = 5;
                            cmd.Parameters.Add("MA", OracleDbType.Char, maxLength).Value = ma.PadRight(maxLength);
                            int kq = cmd.ExecuteNonQuery();

                            if (kq > 0)
                            {
                                MessageBox.Show($"Phục hồi {loai} [{ma}] thành công!", "Thành công",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                                ActivityLogger.Log(frmLogin.Tendangnhap, "Restore", loai, ma);
                                LoadLogs();
                            }
                            else
                            {
                                MessageBox.Show("Không tìm thấy hoặc đã được phục hồi trước đó!", "Thông báo",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi phục hồi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

     
        private string ExtractObjectType(string action)
        {
            int start = action.IndexOf('[');
            int end = action.IndexOf(']');
            if (start >= 0 && end > start)
                return action.Substring(start + 1, end - start - 1).Trim();

            
            var parts = action.Split('-');
            if (parts.Length >= 2)
                return parts[1].Trim();

            return "";
        }

        private string ExtractId(string action)
        {
            var parts = action.Split(' ');
            if (parts.Length == 0) return "";

            string last = parts[parts.Length - 1];
          
            return new string(last.TakeWhile(c => c != '\0').ToArray()).Trim();
        }

        // Ánh xạ loại → tên bảng + cột khóa
        private string GetTableName(string loai)
        {
            switch (loai)
            {
                case "Khách hàng": return "KHACHHANG";
                case "Mặt hàng": return "MATHANG";
                case "Loại hàng": return "LOAIHANG";
                case "Nhân viên": return "NHANVIEN";
                case "Nhà cung cấp": return "NHACUNGCAP";
              
                default: return "";
            }
        }

        private string GetKeyColumn(string loai)
        {
            switch (loai)
            {
                case "Khách hàng": return "MAKH";
                case "Mặt hàng": return "MAMH";
                case "Loại hàng": return "MALOAI";
                case "Nhân viên": return "MANV";
                case "Nhà cung cấp": return "MANCC";
               
                default: return "MAKH";
            }
        }

    }
}
