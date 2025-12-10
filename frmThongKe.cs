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
    public partial class frmThongKe : Form
    {
        

        public frmThongKe() { InitializeComponent(); }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            try
            {
                if (dtpTuNgay.Value > dtpDenNgay.Value)
                {
                    MessageBox.Show("Ngày bắt đầu không thể lớn hơn ngày kết thúc!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (OracleConnection conn = Database.GetConnection())
                {
                    conn.Open();
                    OracleCommand cmd = new OracleCommand("SP_THONGKE_DOANHTHU", conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("p_TuNgay", OracleDbType.Date).Value = dtpTuNgay.Value;
                    cmd.Parameters.Add("p_DenNgay", OracleDbType.Date).Value = dtpDenNgay.Value;
                    cmd.Parameters.Add("p_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    DataTable dt = new DataTable();
                    new OracleDataAdapter(cmd).Fill(dt);
                    
                    if (dt.Rows.Count == 0)
                    {
                        MessageBox.Show("Không có dữ liệu trong khoảng thời gian này!", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        dgvKetQua.DataSource = null;
                        lblTongDoanhThu.Text = "Tổng: 0 VNĐ";
                        return;
                    }

                    dgvKetQua.DataSource = dt;

                    decimal total = 0;
                    foreach (DataRow row in dt.Rows)
                    {
                        if (row["DoanhThu"] != DBNull.Value)
                            total += Convert.ToDecimal(row["DoanhThu"]);
                    }
                    lblTongDoanhThu.Text = "Tổng: " + total.ToString("N0") + " VNĐ";
                    MessageBox.Show("Thống kê thành công!", "Thành công",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thống kê: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void frmThongKe_Load(object sender, EventArgs e)
        {
            try
            {
                dtpTuNgay.Value = DateTime.Now.AddMonths(-1);
                dtpDenNgay.Value = DateTime.Now;
            }
            catch { }
        }
    }
}
