namespace lab_08_StudentMS
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }



        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void khoaToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {

        }

        private void toolStripLabel1_Click(object sender, EventArgs e)
        {

            Form frm = this.MdiChildren.FirstOrDefault(f => f is Frm_SinhVien);

            if (frm == null)
            {
                Frm_SinhVien fSinhVien = new Frm_SinhVien();
                fSinhVien.MdiParent = this;
                fSinhVien.WindowState = FormWindowState.Maximized;
                fSinhVien.Show();
            }
            else
            {

                frm.Activate();
            }
        }

        private void toolStripLabel2_Click(object sender, EventArgs e)
        {
            Form frm = this.MdiChildren.FirstOrDefault(f => f is frm_DanhMucKhoa);

            if (frm == null)
            {
                frm_DanhMucKhoa fkhoa = new frm_DanhMucKhoa();
                fkhoa.MdiParent = this;
                fkhoa.WindowState = FormWindowState.Maximized;
                fkhoa.Show();
            }
            else
            {

                frm.Activate();
            }
        }

        private void toolStripLabel3_Click(object sender, EventArgs e)
        {
            Form frm = this.MdiChildren.FirstOrDefault(f => f is frm_MonHoc);

            if (frm == null)
            {

                frm_MonHoc fmon = new frm_MonHoc();
                fmon.MdiParent = this;
                fmon.WindowState = FormWindowState.Maximized;
                fmon.Show();
            }
            else
            {

                frm.Activate();
            }
        }

        private void toolStripLabel4_Click(object sender, EventArgs e)
        {
            Form frm = this.MdiChildren.FirstOrDefault(f => f is frm_Ketqua);

            if (frm == null)
            {

                frm_Ketqua fresult = new frm_Ketqua();
                fresult.MdiParent = this;
                fresult.WindowState = FormWindowState.Maximized;
                fresult.Show();
            }
            else
            {

                frm.Activate();
            }
        }

        private void toolStripLabel5_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
