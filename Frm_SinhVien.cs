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
    public partial class Frm_SinhVien : Form
    {
        SqlConnection conn = new SqlConnection(@"Server=.;Database=StudentDB;Trusted_Connection=True;TrustServerCertificate=True;Encrypt=False;");
        SqlDataAdapter da;
        DataTable dtsv = new DataTable();
        BindingSource bs = new BindingSource();
        DataTable dt_khoa = new DataTable();


        public Frm_SinhVien()
        {
            InitializeComponent();
        }

        private void Frm_SinhVien_Load(object sender, EventArgs e)
        {
            try
            {
                SqlDataAdapter da_khoa = new SqlDataAdapter("SELECT MaKhoa, TenKhoa FROM Khoa", conn);
                da_khoa.Fill(dt_khoa);

                cbo_khoa.DataSource = dt_khoa;
                cbo_khoa.DisplayMember = "TenKhoa";
                cbo_khoa.ValueMember = "MaKhoa";
                //
                da = new SqlDataAdapter("SELECT * FROM SinhVien", conn);
                SqlCommandBuilder builder = new SqlCommandBuilder(da);
                da.Fill(dtsv);
                //
                bs.DataSource = dtsv;
                dgv_Sinhvien.DataSource = bs;
                //
                txt_MSSV.DataBindings.Clear();
                txt_Fullname.DataBindings.Clear();
                dateTimePicker1.DataBindings.Clear();
                txt_address.DataBindings.Clear();
                txt_phone.DataBindings.Clear();
                cbo_khoa.DataBindings.Clear();
                ra_nam.DataBindings.Clear();

                // Tham số: "Thuộc tính control", nguồn dữ liệu, "Tên cột trong SQL", format, update mode
                txt_MSSV.DataBindings.Add("Text", bs, "MaSo", true);
                txt_Fullname.DataBindings.Add("Text", bs, "HoTen", true);
                dateTimePicker1.DataBindings.Add("Value", bs, "NgaySinh", true);
                txt_address.DataBindings.Add("Text", bs, "DiaChi", true);
                txt_phone.DataBindings.Add("Text", bs, "DienThoai", true);

                // Binding ComboBox: Khi chọn grid, combo tự nhảy theo MaKhoa
                cbo_khoa.DataBindings.Add("SelectedValue", bs, "MaKhoa", true, DataSourceUpdateMode.OnPropertyChanged);

                // Binding RadioButton:
                // Giả sử cột GioiTinh trong SQL là bit (True=Nam, False=Nữ)
                // Ta chỉ cần bind cho nút Nam, nút Nữ sẽ tự đảo ngược bằng code sự kiện bên dưới
                ra_nam.DataBindings.Add("Checked", bs, "GioiTinh", true, DataSourceUpdateMode.OnPropertyChanged);

                // Logic hiển thị: Khi nút Nam thay đổi, nút Nữ sẽ ngược lại
                ra_nam.CheckedChanged += (s, args) => { ra_nu.Checked = !ra_nam.Checked; };


            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi CSDL: " + ex.Message);
            }
        }

        private void dgv_Sinhvien_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {

        }

  
        private void btn_add_Click(object sender, EventArgs e)
        {            
                // 3. Tạo dòng mới
                bs.AddNew();
                if(bs.Current != null)
                {
                    DataRowView currentRow = (DataRowView)bs.Current;
                    currentRow["GioiTinh"] = true;
                    currentRow["NgaySinh"] = DateTime.Now;
                    if(dt_khoa.Rows.Count > 0)
                    {
                        currentRow["MaKhoa"] = dt_khoa.Rows[0]["MaKhoa"];
                    }
                }   
                bs.ResetCurrentItem();
                txt_MSSV.Focus();
        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            try
            {
                // Xác nhận dữ liệu từ các TextBox đã nạp vào dòng hiện tại của DataTable
                this.Validate();
                bs.EndEdit();

                // Tự động sinh lệnh INSERT/UPDATE
                SqlCommandBuilder builder = new SqlCommandBuilder(da);

                // Đẩy dữ liệu xuống SQL
                da.Update(dtsv);

                MessageBox.Show("Đã lưu dữ liệu thành công!", "Thông báo");
            }
            catch (Exception ex)
            {

                MessageBox.Show("Lỗi CSDL: " + ex.Message);

                // Nạp lại dữ liệu để xóa các dòng lỗi trên giao diện
                dtsv.Clear();
                da.Fill(dtsv);
            }
        }

        private void btn_delete_Click(object sender, EventArgs e)
        {
            if(bs.Current == null || bs.Count == 0)
            {
                MessageBox.Show("Không có sinh viên để xóa!", "Thông báo");
                return;
            }
            // 1. Lấy thông tin sinh viên hiện tại đang chọn
            DataRowView currentRow = (DataRowView)bs.Current;
            string tenSV = currentRow["HoTen"].ToString();

            // 2. Hiển thị hộp thoại xác nhận (Confirm)
            DialogResult result = MessageBox.Show($"Bạn có chắc chắn muốn xóa sinh viên {tenSV} không?",
                                                 "Xác nhận xóa",
                                                 MessageBoxButtons.YesNo,
                                                 MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    // 3. Xóa dòng khỏi BindingSource
                    bs.RemoveCurrent();

                    // 4. Cập nhật ngay lập tức xuống CSDL
                    SqlCommandBuilder builder = new SqlCommandBuilder(da);
                    da.Update(dtsv);

                    MessageBox.Show("Đã xóa sinh viên thành công!", "Thông báo");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa: " + ex.Message, "Lỗi");
                    // Nếu lỗi (vướng khóa ngoại), nạp lại dữ liệu để đồng bộ grid
                    dtsv.Clear();
                    da.Fill(dtsv);
                }
            }

        }
    }
}
