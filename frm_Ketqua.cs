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
    public partial class frm_Ketqua : Form
    {
        SqlConnection conn = new SqlConnection(@"Server=.;Database=StudentDB;Trusted_Connection=True;TrustServerCertificate=True;Encrypt=False;");


        SqlDataAdapter da_KetQua;
        SqlDataAdapter da_SV;
        SqlDataAdapter da_Mon;

        DataTable dt_KetQua = new DataTable();

        DataTable dt_SV = new DataTable();
        DataTable dt_Mon = new DataTable();

        BindingSource bs_KetQua = new BindingSource();
        public frm_Ketqua()
        {
            InitializeComponent();
        }

        private void frm_Ketqua_Load(object sender, EventArgs e)
        {
            try
            {
                da_SV = new SqlDataAdapter("SELECT MaSo, HoTen FROM SinhVien", conn);
                da_SV.Fill(dt_SV);

                cbo_MaSo.DataSource = dt_SV;
                cbo_MaSo.DisplayMember = "MaSo"; // Hiển thị Mã số
                cbo_MaSo.ValueMember = "MaSo";
                da_Mon = new SqlDataAdapter("SELECT MaMH, TenMH FROM Mon", conn);
                da_Mon.Fill(dt_Mon);

                cbo_MaMH.DataSource = dt_Mon;
                cbo_MaMH.DisplayMember = "MaMH"; // Hiển thị Mã môn theo thiết kế
                cbo_MaMH.ValueMember = "MaMH";    // Giá trị thực là Mã môn

                List<double> danhSachDiem = new List<double>();
                for (double i = 0; i <= 10; i += 0.5)
                {
                    danhSachDiem.Add(i);
                }
                cbo_diem.DataSource = danhSachDiem;

                da_KetQua = new SqlDataAdapter("SELECT K.MaSo, S.HoTen, K.MaMH, M.TenMH, K.Diem FROM KetQua K JOIN SinhVien S ON K.MaSo = S.MaSo JOIN Mon M ON K.MaMH = M.MaMH", conn);
                SqlCommandBuilder builder = new SqlCommandBuilder(da_KetQua);
                da_KetQua.Fill(dt_KetQua);
                bs_KetQua.DataSource = dt_KetQua;
                dvg_view.DataSource = bs_KetQua;
                bs_KetQua.PositionChanged += (s, ev) => Cbo_MaSo_SelectedValueChanged(null, null);

                cbo_MaSo.DataBindings.Clear();
                txt_ten.DataBindings.Clear(); // txt_TenSV không bind trực tiếp vào bs_KetQua
                cbo_MaMH.DataBindings.Clear();
                cbo_diem.DataBindings.Clear();

                cbo_MaSo.DataBindings.Add("SelectedValue", bs_KetQua, "MaSo", true, DataSourceUpdateMode.OnPropertyChanged);
                cbo_MaMH.DataBindings.Add("SelectedValue", bs_KetQua, "MaMH", true, DataSourceUpdateMode.OnPropertyChanged);

                cbo_diem.DataBindings.Clear(); 
                cbo_diem.DataBindings.Add("Text", bs_KetQua, "Diem", true, DataSourceUpdateMode.OnPropertyChanged);
                Cbo_MaSo_SelectedValueChanged(cbo_MaSo, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
            }
        }
        private void Cbo_MaSo_SelectedValueChanged(object sender, EventArgs e)
        {
            // 1. Kiểm tra xem có giá trị nào được chọn không
            if (cbo_MaSo.SelectedValue == null || cbo_MaSo.SelectedValue == DBNull.Value)
            {
                txt_ten.Text = "";
                return;
            }

            // 2. Lấy mã số đang chọn
            string maSoDangChon = cbo_MaSo.SelectedValue.ToString();

            // 3. Tìm dòng dữ liệu tương ứng trong bảng Sinh Viên (dt_SV)
            DataRow[] foundRows = dt_SV.Select($"MaSo = '{maSoDangChon}'");

            if (foundRows.Length > 0)
            {
                // 4. Lấy cột HoTen gán vào TextBox Tên
                txt_ten.Text = foundRows[0]["HoTen"].ToString();
            }
            else
            {
                txt_ten.Text = "";
            }
        }

        private void btn_add_Click(object sender, EventArgs e)
        {
            bs_KetQua.AddNew();
        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            try
            {
                this.Validate();
                bs_KetQua.EndEdit(); // Kết thúc chỉnh sửa trên giao diện
                da_KetQua.Update(dt_KetQua); // Đẩy dữ liệu xuống SQL
                MessageBox.Show("Đã lưu kết quả thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu: " + ex.Message);
            }
        }

        private void btn_delete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có muốn xóa dòng này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                bs_KetQua.RemoveCurrent();
            }
        }
        private void btn_sua_Click(object sender, EventArgs e)
        {

        }

        private void dvg_view_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
