using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using Oracle.ManagedDataAccess.Client;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace BanHang
{
    public partial class FrmDangKi : Form
    {
        private const string DEFAULT_ROLE = "Nhân viên";
        private OracleConnection conn;
        public frmLogin Fromdn { get; set; }

        public FrmDangKi()
        {
            InitializeComponent();
            SetupEventHandlers();
            CenterToScreen();

            try
            {
                textBox2.UseSystemPasswordChar = true;
                textBox3.UseSystemPasswordChar = true;
            }
            catch { }

            conn = Database.GetConnection();
        }

        private void SetupEventHandlers()
        {
            button1.Click += BtnDangKi_Click;
            button2.Click += BtnHuy_Click;
            this.Load += FrmDangKi_Load;
            textBox1.Leave += TxtUsername_Leave;
        }

        private void FrmDangKi_Load(object sender, EventArgs e)
        {
            textBox1.Focus();
        }

        private void TxtUsername_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                textBox1.BackColor = SystemColors.Window;
                return;
            }

            bool exists = false;
            try
            {
                exists = CheckUsernameExists(textBox1.Text.Trim());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi kiểm tra username: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            textBox1.BackColor = exists ? Color.MistyRose : Color.Honeydew;
        }

        private void BtnDangKi_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
                return;

            string username = textBox1.Text.Trim();

            try
            {
                if (CheckUsernameExists(username))
                {
                    MessageBox.Show("Tên đăng nhập đã tồn tại!", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    textBox1.Focus();
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi kiểm tra username: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (textBox2.Text != textBox3.Text)
            {
                MessageBox.Show("Mật khẩu xác nhận không khớp!", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox3.Focus();
                return;
            }

            if (RegisterUser(username, textBox2.Text.Trim()))
            {
                MessageBox.Show("Đăng ký tài khoản thành công!\nBạn có thể đăng nhập ngay bây giờ.",
                    "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Vui lòng nhập tên đăng nhập!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Focus();
                return false;
            }

            if (textBox1.Text.Length < 4)
            {
                MessageBox.Show("Tên đăng nhập phải có ít nhất 4 ký tự!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Focus();
                return false;
            }

            if (!Regex.IsMatch(textBox1.Text, @"^[a-zA-Z0-9_]+$"))
            {
                MessageBox.Show("Tên đăng nhập chỉ được chứa chữ cái, số và dấu gạch dưới!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Vui lòng nhập mật khẩu!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox2.Focus();
                return false;
            }

            if (textBox2.Text.Length < 6)
            {
                MessageBox.Show("Mật khẩu phải có ít nhất 6 ký tự!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox2.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(textBox3.Text))
            {
                MessageBox.Show("Vui lòng xác nhận mật khẩu!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox3.Focus();
                return false;
            }

            return true;
        }

        private bool CheckUsernameExists(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                return false;

            try
            {
                if (conn.State != ConnectionState.Open)
                    conn.Open();

                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT COUNT(*) FROM APP_USER WHERE UPPER(USERNAME) = :username";
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.Add(new OracleParameter(":username", OracleDbType.NVarchar2)).Value = username.ToUpper();

                    var result = cmd.ExecuteScalar();
                    int count = (result != null && result != DBNull.Value) ? Convert.ToInt32(result) : 0;

                    return count > 0;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"CheckUsernameExists error: {ex.Message}");
                return true;
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }
        }

        private bool RegisterUser(string username, string password)
        {
            OracleTransaction transaction = null;
            try
            {
                if (conn.State != ConnectionState.Open)
                    conn.Open();

                transaction = conn.BeginTransaction();

                string passwordHash = AESCrypto.HashPassword(password);

                string queryUser = @"INSERT INTO APP_USER (USERID, USERNAME, PASSWORD, ROLE, TRANGTHAI) 
                                    VALUES (APP_USER_SEQ.NEXTVAL, :username, :password, :role, 1) 
                                    RETURNING USERID INTO :userid";

                using (var cmdUser = new OracleCommand(queryUser, conn))
                {
                    cmdUser.Transaction = transaction;

                    cmdUser.Parameters.Add(new OracleParameter(":username", OracleDbType.NVarchar2)).Value = username.Trim();
                    cmdUser.Parameters.Add(new OracleParameter(":password", OracleDbType.NVarchar2)).Value = passwordHash;
                    cmdUser.Parameters.Add(new OracleParameter(":role", OracleDbType.NVarchar2)).Value = DEFAULT_ROLE;

                    OracleParameter userIdParam = new OracleParameter(":userid", OracleDbType.Int32);
                    userIdParam.Direction = ParameterDirection.Output;
                    cmdUser.Parameters.Add(userIdParam);

                    cmdUser.ExecuteNonQuery();
                    
                    // Fix: Convert OracleDecimal sang Int32
                    int newUserId = 0;
                    if (userIdParam.Value != null && userIdParam.Value != DBNull.Value)
                    {
                        if (userIdParam.Value is Oracle.ManagedDataAccess.Types.OracleDecimal)
                        {
                            var oracleDecimal = (Oracle.ManagedDataAccess.Types.OracleDecimal)userIdParam.Value;
                            newUserId = (int)oracleDecimal.Value;
                        }
                        else
                        {
                            newUserId = Convert.ToInt32(userIdParam.Value);
                        }
                    }
                    System.Diagnostics.Debug.WriteLine($"New user registered with ID: {newUserId}");
                }

                transaction.Commit();

                ActivityLogger.Log(username, "Register", "Đăng ký tài khoản mới", $"Role: {DEFAULT_ROLE}");

                return true;
            }
            catch (Exception ex)
            {
                transaction?.Rollback();
                MessageBox.Show($"Lỗi đăng ký: {ex.Message}\n\nNếu lỗi về sequence, hãy chạy SQL:\nCREATE SEQUENCE APP_USER_SEQ START WITH 1 INCREMENT BY 1;", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                System.Diagnostics.Debug.WriteLine($"RegisterUser error: {ex.Message}\n{ex.StackTrace}");
                return false;
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }
        }

        private void BtnHuy_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void label4_Click(object sender, EventArgs e)
        {
        }

        private void FrmDangKi_Load_1(object sender, EventArgs e)
        {
        }
    }
}
