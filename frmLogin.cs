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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace BanHang
{
    public partial class frmLogin : Form
    {
        OracleDataAdapter adapter;
        
        public static string Tendangnhap { get; set; }
        
        public static string Vaitro { get; set; }

        public frmLogin()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {
        }

        private void btnDangnhap_Click(object sender, EventArgs e)
        {
            if (!ValidateLoginInput())
                return;

            try
            {
                AuthenticateUser();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi đăng nhập: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateLoginInput()
        {
            if (string.IsNullOrWhiteSpace(txtUser.Text))
            {
                MessageBox.Show("Hãy nhập tên đăng nhập", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUser.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPass.Text))
            {
                MessageBox.Show("Hãy nhập mật khẩu", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPass.Focus();
                return false;
            }

            if (cboVaitro.SelectedValue == null)
            {
                MessageBox.Show("Hãy chọn vai trò đăng nhập", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboVaitro.Focus();
                return false;
            }

            return true;
        }

        private void AuthenticateUser()
        {
            string username = txtUser.Text.Trim();
            string passwordInput = txtPass.Text;
            string selectedRole = cboVaitro.SelectedValue.ToString();

            try
            {
                using (OracleConnection conn = Database.GetConnection())
                {
                    conn.Open();

                    string sql = "SELECT USERID, USERNAME, PASSWORD, ROLE, TRANGTHAI FROM APP_USER " +
                                 "WHERE UPPER(USERNAME) = :username AND ROLE = :role";

                    using (OracleCommand cmd = new OracleCommand(sql, conn))
                    {
                        cmd.Parameters.Add(new OracleParameter(":username", OracleDbType.NVarchar2)).Value = username.ToUpper();
                        cmd.Parameters.Add(new OracleParameter(":role", OracleDbType.NVarchar2)).Value = selectedRole;

                        using (OracleDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                string storedUsername = dr["USERNAME"].ToString();
                                string storedHash = dr["PASSWORD"].ToString();
                                string storedRole = dr["ROLE"].ToString();
                                int trangthai = Convert.ToInt32(dr["TRANGTHAI"]);

                                if (trangthai == 0)
                                {
                                    MessageBox.Show("Tài khoản này đã bị khóa!", "Lỗi đăng nhập",
                                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    txtPass.Clear();
                                    txtPass.Focus();
                                    return;
                                }

                                if (AESCrypto.VerifyPassword(passwordInput, storedHash))
                                {
                                    Tendangnhap = storedUsername;
                                    Vaitro = storedRole;

                                    ActivityLogger.Log(Tendangnhap, "Login", "Đăng nhập", $"Role: {Vaitro}");

                                    MessageBox.Show("Đăng nhập thành công!", "Thông báo",
                                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                                    try
                                    {
                                        frmMain main = new frmMain();
                                        this.Hide();
                                        main.ShowDialog();
                                        this.Close();
                                    }
                                    catch (Exception formEx)
                                    {
                                        MessageBox.Show($"Lỗi khi mở form chính: {formEx.Message}\n\n{formEx.StackTrace}", "Lỗi",
                                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                                        this.Show();
                                    }
                                }
                                else
                                {
                                    MessageBox.Show("Sai tên đăng nhập, mật khẩu hoặc vai trò!", "Lỗi đăng nhập",
                                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    txtPass.Clear();
                                    txtPass.Focus();

                                    ActivityLogger.Log(username, "Failed Login", "Đăng nhập thất bại", $"Role: {selectedRole}");
                                }
                            }
                            else
                            {
                                MessageBox.Show("Sai tên đăng nhập, mật khẩu hoặc vai trò!", "Lỗi đăng nhập",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                                txtPass.Clear();
                                txtPass.Focus();

                                ActivityLogger.Log(username, "Failed Login", "Đăng nhập thất bại", $"Role: {selectedRole}");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi đăng nhập: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            LoadRoles();
            txtUser.Focus();
            txtUser.Text = "admin01";
            txtPass.Text = "Admin123456";
        }

        private void LoadRoles()
        {
            try
            {
                using (OracleConnection conn = Database.GetConnection())
                {
                    conn.Open();
                    string sql = "SELECT DISTINCT ROLE FROM APP_USER WHERE TRANGTHAI = 1 ORDER BY ROLE";
                    adapter = new OracleDataAdapter(sql, conn);
                    DataTable dtbVT = new DataTable();
                    adapter.Fill(dtbVT);

                    if (dtbVT.Rows.Count > 0)
                    {
                        cboVaitro.DataSource = dtbVT;
                        cboVaitro.DisplayMember = "ROLE";
                        cboVaitro.ValueMember = "ROLE";
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy vai trò nào!", "Lỗi",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải vai trò: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDangKi_Click(object sender, EventArgs e)
        {
            this.Hide();

            FrmDangKi frm = new FrmDangKi();
            frm.Fromdn = this;

            frm.ShowDialog();

            this.Show();
            LoadRoles();
        }
    }
}
