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
    public partial class frmAdmin : Form
    {
        public frmAdmin()
        {
            InitializeComponent();
        }

        private void frmAdmin_Load(object sender, EventArgs e)
        {
            LoadData();
            if (cboRole.Items.Count > 0)
                cboRole.SelectedIndex = 0;
        }

        void LoadData()
        {
            try
            {
                using (OracleConnection conn = Database.GetConnection())
                {
                    conn.Open();
                    string sql = "SELECT USERID, USERNAME, ROLE, TRANGTHAI FROM APP_USER WHERE TRANGTHAI = 1 ORDER BY USERNAME";
                    OracleDataAdapter da = new OracleDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvUser.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvUser_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                try
                {
                    DataGridViewRow row = dgvUser.Rows[e.RowIndex];

                    txtID.Text = row.Cells["USERID"].Value.ToString();
                    txtUsername.Text = row.Cells["USERNAME"].Value.ToString();
                    cboRole.SelectedItem = row.Cells["ROLE"].Value.ToString();

                    txtPassword.Text = "";
                    txtID.Enabled = false;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message, "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnXoa_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtID.Text))
            {
                MessageBox.Show("Vui lòng chọn tài khoản cần khóa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string userID = txtID.Text.Trim();
            string username = txtUsername.Text.Trim();

            DialogResult thongbao = MessageBox.Show(
                $"Bạn có chắc muốn KHÓA tài khoản [{username}] này không?",
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (thongbao == DialogResult.Yes)
            {
                try
                {
                    using (OracleConnection conn = Database.GetConnection())
                    {
                        conn.Open();
                        string sql = "UPDATE APP_USER SET TRANGTHAI = 0 WHERE USERID = :id";

                        using (OracleCommand cmd = new OracleCommand(sql, conn))
                        {
                            cmd.Parameters.Add(":id", OracleDbType.Int32).Value = int.Parse(userID);
                            int kq = cmd.ExecuteNonQuery();

                            if (kq > 0)
                            {
                                ActivityLogger.Log(frmLogin.Tendangnhap, "Soft delete", "Tài khoản", username);
                                MessageBox.Show("Đã khóa tài khoản thành công!", "Thông báo",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                                LoadData();

                                txtID.Enabled = true;
                                txtID.Text = "";
                                txtUsername.Text = "";
                                txtPassword.Text = "";
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khóa tài khoản: " + ex.Message, "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnSua_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtID.Text))
            {
                MessageBox.Show("Vui lòng chọn tài khoản cần sửa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(txtPassword.Text) && cboRole.SelectedValue == null)
            {
                MessageBox.Show("Hãy nhập mật khẩu mới hoặc chọn vai trò!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string userID = txtID.Text.Trim();
            string username = txtUsername.Text.Trim();

            try
            {
                using (OracleConnection conn = Database.GetConnection())
                {
                    conn.Open();

                    string sql = "UPDATE APP_USER SET ";
                    List<string> updates = new List<string>();

                    if (!string.IsNullOrEmpty(txtPassword.Text))
                    {
                        updates.Add("PASSWORD = :password");
                    }

                    if (cboRole.SelectedValue != null)
                    {
                        updates.Add("ROLE = :role");
                    }

                    if (updates.Count == 0)
                    {
                        MessageBox.Show("Không có thay đổi nào!", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    sql += string.Join(", ", updates) + " WHERE USERID = :id";

                    using (OracleCommand cmd = new OracleCommand(sql, conn))
                    {
                        if (!string.IsNullOrEmpty(txtPassword.Text))
                        {
                            string passwordHash = AESCrypto.HashPassword(txtPassword.Text.Trim());
                            cmd.Parameters.Add(":password", OracleDbType.NVarchar2).Value = passwordHash;
                        }

                        if (cboRole.SelectedValue != null)
                        {
                            cmd.Parameters.Add(":role", OracleDbType.NVarchar2).Value = cboRole.SelectedValue.ToString();
                        }

                        cmd.Parameters.Add(":id", OracleDbType.Int32).Value = int.Parse(userID);

                        int kq = cmd.ExecuteNonQuery();

                        if (kq > 0)
                        {
                            ActivityLogger.Log(frmLogin.Tendangnhap, "Update", "Tài khoản", username);
                            MessageBox.Show("Cập nhật tài khoản thành công!", "Thông báo",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadData();

                            txtID.Enabled = true;
                            txtID.Text = "";
                            txtUsername.Text = "";
                            txtPassword.Text = "";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi cập nhật: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThem_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtID.Text))
            {
                MessageBox.Show("Vui lòng nhập ID tài khoản!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(txtUsername.Text))
            {
                MessageBox.Show("Vui lòng nhập tên đăng nhập!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(txtPassword.Text))
            {
                MessageBox.Show("Vui lòng nhập mật khẩu!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cboRole.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn vai trò!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (OracleConnection conn = Database.GetConnection())
                {
                    conn.Open();

                    string passwordHash = AESCrypto.HashPassword(txtPassword.Text.Trim());

                    string sql = "INSERT INTO APP_USER (USERID, USERNAME, PASSWORD, ROLE, TRANGTHAI) " +
                                 "VALUES (:id, :user, :pass, :role, 1)";

                    using (OracleCommand cmd = new OracleCommand(sql, conn))
                    {
                        cmd.Parameters.Add(":id", OracleDbType.Int32).Value = int.Parse(txtID.Text);
                        cmd.Parameters.Add(":user", OracleDbType.NVarchar2).Value = txtUsername.Text.Trim();
                        cmd.Parameters.Add(":pass", OracleDbType.NVarchar2).Value = passwordHash;
                        cmd.Parameters.Add(":role", OracleDbType.NVarchar2).Value = cboRole.SelectedValue.ToString();

                        int kq = cmd.ExecuteNonQuery();

                        if (kq > 0)
                        {
                            ActivityLogger.Log(frmLogin.Tendangnhap, "Add", "Tài khoản", txtUsername.Text.Trim());
                            MessageBox.Show("Thêm tài khoản thành công!", "Thành công",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadData();

                            txtID.Text = "";
                            txtUsername.Text = "";
                            txtPassword.Text = "";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm tài khoản: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
