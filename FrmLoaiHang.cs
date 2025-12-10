using System;
using System.Data;
using System.Windows.Forms;
using Oracle.ManagedDataAccess.Client;

namespace BanHang
{
    public partial class FrmLoaiHang : Form
    {
     
        private OracleConnection conn;
        private OracleDataAdapter adapter;
        private DataTable dt;

        private int pageSize = 10;
        private int currentPage = 1;
        private int totalPages = 1;
        private string currentFilter = string.Empty;

        public FrmLoaiHang()
        {
            InitializeComponent();
            conn = Database.GetConnection();
            HookEvents();
        }

        private void HookEvents()
        {
            try { this.Load += FrmLoaiHang_Load; } catch { }
            try { btnTimKiem.Click += BtnTimKiem_Click; } catch { }
            try { btnLamMoi.Click += BtnLamMoi_Click; } catch { }

            try { bindingNavigatorMoveFirstItem.Click += BtnFirst_Click; } catch { }
            try { bindingNavigatorMovePreviousItem.Click += BtnPrevious_Click; } catch { }
            try { bindingNavigatorMoveNextItem.Click += BtnNext_Click; } catch { }
            try { bindingNavigatorMoveLastItem.Click += BtnLast_Click; } catch { }

            try { bindingNavigatorAddNewItem.Click += BtnThem_Click; } catch { }
            try { tsbEdit.Click += BtnSua_Click; } catch { }
            try { bindingNavigatorDeleteItem.Click += BtnXoa_Click; } catch { }
            try { tsbSave.Click += BtnLuu_Click; } catch { }
            try { tsbReload.Click += BtnLamMoi_Click; } catch { }
            try { tsbClose.Click += BtnThoat_Click; } catch { }

            try { dgvLoaiHang.CellClick += DgvLoaiHang_CellClick; } catch { }
        }

        private void FrmLoaiHang_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                if (conn.State != ConnectionState.Open) conn.Open();

                // select only relevant columns
                adapter = new OracleDataAdapter("SELECT MALOAI, TENLOAI, MOTA FROM LOAIHANG WHERE TRANGTHAI = 1", conn);
                var builder = new OracleCommandBuilder(adapter);
                dt = new DataTable();
                adapter.Fill(dt);
                if (dt.Columns.Contains("MALOAI")) dt.PrimaryKey = new DataColumn[] { dt.Columns["MALOAI"] };
                dt.CaseSensitive = false;

                currentFilter = string.Empty;
                currentPage = 1;
                RefreshGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { if (conn.State == ConnectionState.Open) conn.Close(); }
        }

        private void RefreshGrid()
        {
            if (dt == null)
            {
                dgvLoaiHang.DataSource = null;
                try { tsbPageInfo.Text = "0 / 0"; } catch { }
                return;
            }

            if (string.IsNullOrWhiteSpace(currentFilter)) dt.DefaultView.RowFilter = string.Empty;
            else dt.DefaultView.RowFilter = currentFilter;

            int totalRecords = dt.DefaultView.Count;
            totalPages = (int)Math.Ceiling(totalRecords / (double)pageSize);
            if (totalPages == 0) totalPages = 1;
            if (currentPage < 1) currentPage = 1;
            if (currentPage > totalPages) currentPage = totalPages;

            var pageTable = dt.Clone();
            int start = (currentPage - 1) * pageSize;
            for (int i = start; i < start + pageSize && i < totalRecords; i++)
            {
                var rowView = dt.DefaultView[i];
                pageTable.ImportRow(rowView.Row);
            }

            dgvLoaiHang.DataSource = pageTable;
            try { tsbPageInfo.Text = $"{currentPage} / {totalPages} (Tổng {totalRecords})"; } catch { }
            try { bindingNavigatorMoveFirstItem.Enabled = currentPage > 1; } catch { }
            try { bindingNavigatorMovePreviousItem.Enabled = currentPage > 1; } catch { }
            try { bindingNavigatorMoveNextItem.Enabled = currentPage < totalPages; } catch { }
            try { bindingNavigatorMoveLastItem.Enabled = currentPage < totalPages; } catch { }
        }

        private void BtnTimKiem_Click(object sender, EventArgs e)
        {
            string q = txtTimKiem.Text.Trim().Replace("'", "''");
            if (string.IsNullOrEmpty(q)) currentFilter = string.Empty;
            else currentFilter = $"MALOAI LIKE '%{q}%' OR TENLOAI LIKE '%{q}%'";

            currentPage = 1;
            RefreshGrid();
        }

        private void BtnLamMoi_Click(object sender, EventArgs e)
        {
            txtTimKiem.Text = string.Empty;
            currentFilter = string.Empty;
            currentPage = 1;
            LoadData();
        }

        private void BtnFirst_Click(object sender, EventArgs e) { currentPage = 1; RefreshGrid(); }
        private void BtnPrevious_Click(object sender, EventArgs e) { if (currentPage > 1) currentPage--; RefreshGrid(); }
        private void BtnNext_Click(object sender, EventArgs e) { if (currentPage < totalPages) currentPage++; RefreshGrid(); }
        private void BtnLast_Click(object sender, EventArgs e) { currentPage = totalPages; RefreshGrid(); }

        private void DgvLoaiHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var grid = dgvLoaiHang;
            if (grid.DataSource == null) return;
            var row = ((DataTable)grid.DataSource).Rows[e.RowIndex];
            txtMaLoai.Text = (row.Table.Columns.Contains("MALOAI") && row["MALOAI"] != DBNull.Value) ? row.Field<string>("MALOAI").Trim() : string.Empty;
            txtTenLoai.Text = (row.Table.Columns.Contains("TENLOAI") && row["TENLOAI"] != DBNull.Value) ? row.Field<string>("TENLOAI") : string.Empty;
            try { txtMoTa.Text = (row.Table.Columns.Contains("MOTA") && row["MOTA"] != DBNull.Value) ? Convert.ToString(row["MOTA"]) : string.Empty; } catch { txtMoTa.Text = string.Empty; }
        }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            txtMaLoai.Text = string.Empty;
            txtTenLoai.Text = string.Empty;
            txtMoTa.Text = string.Empty;
            txtMaLoai.Focus();
        }

        private void BtnSua_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Sửa trực tiếp các trường, sau đó nhấn Lưu để cập nhật.", "Hướng dẫn", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            string maloai = txtMaLoai.Text.Trim();

            // Nếu sử dụng DataGridView, lấy mã từ dòng đang chọn
            if (dgvLoaiHang.CurrentRow != null && dgvLoaiHang.CurrentRow.Cells["MALOAI"].Value != null)
            {
                // Trim cả giá trị của cột MALOAI trên Grid vì nó có thể là CHAR(N)
                maloai = dgvLoaiHang.CurrentRow.Cells["MALOAI"].Value.ToString().Trim();
            }

            if (string.IsNullOrEmpty(maloai))
            {
                MessageBox.Show("Chọn loại hàng để xóa.");
                return;
            }
            if (MessageBox.Show($"Bạn có chắc muốn xóa mềm loại hàng [{maloai}]?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes) return;

            try
            {
                if (conn.State != ConnectionState.Open) conn.Open();

                
                string sql = "UPDATE LOAIHANG SET TRANGTHAI = 0 WHERE MALOAI = :MALOAI";
                using (OracleCommand cmd = new OracleCommand(sql, conn))
                {
                    
                    cmd.Parameters.Add("MALOAI", OracleDbType.Char).Value = maloai.PadRight(5);

                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                     
                        ActivityLogger.Log(frmLogin.Tendangnhap, "Soft delete", "Loại hàng", maloai);

                        MessageBox.Show($"Đã xóa mềm loại hàng [{maloai}] thành công. Dữ liệu sẽ không còn hiển thị.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadData();
                    }
                    else
                    {
                        MessageBox.Show($"Không tìm thấy loại hàng có mã [{maloai}] để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

        private void BtnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                string maloai = txtMaLoai.Text.Trim();
                if (string.IsNullOrEmpty(maloai)) { MessageBox.Show("Mã loại không được rỗng."); return; }
                if (string.IsNullOrEmpty(txtTenLoai.Text.Trim())) { MessageBox.Show("Tên loại không được rỗng."); return; }

                DataRow existing = null;
                if (dt.PrimaryKey != null && dt.PrimaryKey.Length > 0)
                {
                    existing = dt.Rows.Find(maloai);
                }
                else
                {
                    var found = dt.Select($"MALOAI = '{maloai.Replace("'", "''")}'");
                    if (found.Length > 0) existing = found[0];
                }

                if (existing != null)
                {
                    if (dt.Columns.Contains("TENLOAI")) existing["TENLOAI"] = txtTenLoai.Text.Trim();
                    if (dt.Columns.Contains("MOTA")) existing["MOTA"] = txtMoTa.Text.Trim();
                }
                else
                {
                    var r = dt.NewRow();
                    if (dt.Columns.Contains("MALOAI")) r["MALOAI"] = maloai;
                    if (dt.Columns.Contains("TENLOAI")) r["TENLOAI"] = txtTenLoai.Text.Trim();
                    if (dt.Columns.Contains("MOTA")) r["MOTA"] = txtMoTa.Text.Trim();
                    dt.Rows.Add(r);
                }



                string actionType = (existing != null) ? "Update" : "Add";
                SaveData();
                ActivityLogger.Log(frmLogin.Tendangnhap, "Add", "Loại hàng", txtMaLoai.Text.Trim());
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu: " + ex.Message);
            }
        }

        private void BtnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void SaveData()
        {
            try
            {
                if (conn.State != ConnectionState.Open) conn.Open();
                var builder = new OracleCommandBuilder(adapter);
                adapter.Update(dt);
                MessageBox.Show("Lưu dữ liệu thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { if (conn.State == ConnectionState.Open) conn.Close(); }
        }

        private void pnlSearch_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnTimKiem_Click_1(object sender, EventArgs e)
        {

        }

        private void btnLamMoi_Click_1(object sender, EventArgs e)
        {

        }

        private void tsbReload_Click(object sender, EventArgs e)
        {

        }
    }
}
