using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
namespace lab_08_StudentMS
{
    public partial class frm_MonHoc : Form
    {
        SqlConnection conn = new SqlConnection(@"Server=.;Database=StudentDB;Trusted_Connection=True;TrustServerCertificate=True;Encrypt=False;");
        SqlDataAdapter da_Mon;
        DataTable dt_Mon = new DataTable();
        BindingSource bs_Mon = new BindingSource();
        public frm_MonHoc()
        {
            InitializeComponent();
        }

        private void frm_MonHoc_Load(object sender, EventArgs e)
        {
            try
            {
                da_Mon = new SqlDataAdapter("SELECT * FROM Mon", conn);
                SqlCommandBuilder builder = new SqlCommandBuilder(da_Mon);

                da_Mon.Fill(dt_Mon);

                // 3. Gán nguồn dữ liệu cho BindingSource
                bs_Mon.DataSource = dt_Mon;

                
                 dvg_Monhoc.DataSource = bs_Mon; 

                // 4. Xóa binding cũ (tránh lỗi lặp binding)
                txt_Ma.DataBindings.Clear();
                txt_Ten.DataBindings.Clear();
                txt_tiet.DataBindings.Clear();

                // 5. Binding dữ liệu vào các ô TextBox (dựa theo tên cột trong ảnh CSDL của bạn)
                txt_Ma.DataBindings.Add("Text", bs_Mon, "MaMH", true);
                txt_Ten.DataBindings.Add("Text", bs_Mon, "TenMH", true);
                txt_tiet.DataBindings.Add("Text", bs_Mon, "SoTiet", true);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
            }
        }

        private void btn_add_Click(object sender, EventArgs e)
        {
            bs_Mon.AddNew();
            txt_Ma.Focus();
        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            try
            {
                this.Validate();
                bs_Mon.EndEdit();
                da_Mon.Update(dt_Mon);  
                MessageBox.Show("Lưu dữ liệu thành công!");
            }
            catch(Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu (Trùng mã hoặc lỗi dữ liệu): " + ex.Message);
                dt_Mon.Clear();
                da_Mon.Fill(dt_Mon);

            }
        }

        private void btn_delete_Click(object sender, EventArgs e)
        {
            if(bs_Mon.Current == null)
            {
                return;
            }
            DataRowView currentRow = (DataRowView)bs_Mon.Current;
            string tenMH = currentRow["TenMH"].ToString();
            if (MessageBox.Show("Bạn có chắc muốn xóa môn học: " + tenMH + "?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try {
                    bs_Mon.RemoveCurrent();
                    da_Mon.Update(dt_Mon);
                    MessageBox.Show("Xóa môn học thành công!");
                }
                catch(Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa môn học: " + ex.Message);
                    dt_Mon.Clear();
                    da_Mon.Fill(dt_Mon);
                }
            }

        }

        private void btn_sua_Click(object sender, EventArgs e)
        {

        }
    }
}
