using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
namespace lab_08_StudentMS
{
    public partial class frm_DanhMucKhoa : Form
    {
        SqlConnection conn = new SqlConnection(@"Server=.;Database=StudentDB;Trusted_Connection=True;TrustServerCertificate=True;Encrypt=False;");
        SqlDataAdapter da;
        BindingSource bs = new BindingSource();
        DataTable dt_khoa = new DataTable();
        public frm_DanhMucKhoa()
        {
            InitializeComponent();

        }

        private void frm_DanhMucKhoa_Load(object sender, EventArgs e)
        {
            try
            {
                da = new SqlDataAdapter("SELECT * FROM Khoa", conn);
                SqlCommandBuilder builder = new SqlCommandBuilder(da);
                da.Fill(dt_khoa);

                bs.DataSource = dt_khoa;
                dataGridView1.DataSource = bs;

                txt_makhoa.DataBindings.Clear();
                cbo_Khoa.DataBindings.Clear();

                txt_makhoa.DataBindings.Add("Text", bs, "MaKhoa", true);
                cbo_Khoa.DataBindings.Add("Text", bs, "TenKhoa", true);
            }
            catch
            {
                MessageBox.Show("Lỗi kết nối dữ liệu", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_add_Click(object sender, EventArgs e)
        {
            bs.AddNew();
            txt_makhoa.Focus();

        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            try
            {
                this.Validate();
                bs.EndEdit();
                SqlCommandBuilder sqlCommandBuilder = new SqlCommandBuilder(da);
                da.Update(dt_khoa);
                MessageBox.Show("Lưu dữ liệu thành công", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            catch
            {
                MessageBox.Show("Lỗi lưu dữ liệu", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_delete_Click(object sender, EventArgs e)
        {
            if (bs.Current == null) return;

            DataRowView row = (DataRowView)bs.Current;
            string tenKhoa = row["TenKhoa"].ToString();

            if (MessageBox.Show($"Bạn có chắc muốn xóa khoa {tenKhoa}?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    bs.RemoveCurrent();

                    // Cập nhật ngay xuống CSDL
                    SqlCommandBuilder builder = new SqlCommandBuilder(da);
                    da.Update(dt_khoa);

                    MessageBox.Show("Xóa thành công!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Không thể xóa khoa này (có thể đang có sinh viên thuộc khoa này): " + ex.Message);
                    dt_khoa.Clear();
                    da.Fill(dt_khoa);
                }
            }
        }

        private void btn_fix_Click(object sender, EventArgs e)
        {

        }
    }
}
