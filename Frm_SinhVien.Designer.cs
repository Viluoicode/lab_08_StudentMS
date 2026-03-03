namespace lab_08_StudentMS
{
    partial class Frm_SinhVien
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            dgv_Sinhvien = new DataGridView();
            bindingSource1 = new BindingSource(components);
            label1 = new Label();
            txt_MSSV = new TextBox();
            txt_Fullname = new TextBox();
            label2 = new Label();
            label4 = new Label();
            txt_phone = new TextBox();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            dateTimePicker1 = new DateTimePicker();
            groupBox1 = new GroupBox();
            ra_nu = new RadioButton();
            ra_nam = new RadioButton();
            txt_address = new TextBox();
            cbo_khoa = new ComboBox();
            btn_add = new Button();
            btn_save = new Button();
            button3 = new Button();
            btn_delete = new Button();
            ((System.ComponentModel.ISupportInitialize)dgv_Sinhvien).BeginInit();
            ((System.ComponentModel.ISupportInitialize)bindingSource1).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // dgv_Sinhvien
            // 
            dgv_Sinhvien.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgv_Sinhvien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv_Sinhvien.BackgroundColor = SystemColors.Window;
            dgv_Sinhvien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv_Sinhvien.Location = new Point(12, 296);
            dgv_Sinhvien.Name = "dgv_Sinhvien";
            dgv_Sinhvien.RowHeadersWidth = 51;
            dgv_Sinhvien.Size = new Size(1045, 311);
            dgv_Sinhvien.TabIndex = 0;
            dgv_Sinhvien.CellFormatting += dgv_Sinhvien_CellFormatting;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(35, 27);
            label1.Name = "label1";
            label1.Size = new Size(59, 20);
            label1.TabIndex = 1;
            label1.Text = "Mã SSV";
            // 
            // txt_MSSV
            // 
            txt_MSSV.Location = new Point(108, 20);
            txt_MSSV.Name = "txt_MSSV";
            txt_MSSV.Size = new Size(258, 27);
            txt_MSSV.TabIndex = 2;
            // 
            // txt_Fullname
            // 
            txt_Fullname.Location = new Point(108, 76);
            txt_Fullname.Name = "txt_Fullname";
            txt_Fullname.Size = new Size(258, 27);
            txt_Fullname.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(35, 83);
            label2.Name = "label2";
            label2.Size = new Size(76, 20);
            label2.TabIndex = 3;
            label2.Text = "Họ Và Tên";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(26, 141);
            label4.Name = "label4";
            label4.Size = new Size(76, 20);
            label4.TabIndex = 5;
            label4.Text = "Ngày Sinh";
            // 
            // txt_phone
            // 
            txt_phone.Location = new Point(568, 76);
            txt_phone.Name = "txt_phone";
            txt_phone.Size = new Size(211, 27);
            txt_phone.TabIndex = 12;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(495, 83);
            label5.Name = "label5";
            label5.Size = new Size(36, 20);
            label5.TabIndex = 11;
            label5.Text = "SĐT";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(495, 27);
            label6.Name = "label6";
            label6.Size = new Size(57, 20);
            label6.TabIndex = 9;
            label6.Text = "Địa Chỉ";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(495, 136);
            label7.Name = "label7";
            label7.Size = new Size(43, 20);
            label7.TabIndex = 13;
            label7.Text = "Khoa";
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Format = DateTimePickerFormat.Custom;
            dateTimePicker1.Location = new Point(108, 141);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(243, 27);
            dateTimePicker1.TabIndex = 15;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(ra_nu);
            groupBox1.Controls.Add(ra_nam);
            groupBox1.Location = new Point(35, 187);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(331, 65);
            groupBox1.TabIndex = 16;
            groupBox1.TabStop = false;
            groupBox1.Text = "Giới tính";
            // 
            // ra_nu
            // 
            ra_nu.AutoSize = true;
            ra_nu.Location = new Point(193, 28);
            ra_nu.Name = "ra_nu";
            ra_nu.Size = new Size(50, 24);
            ra_nu.TabIndex = 1;
            ra_nu.TabStop = true;
            ra_nu.Text = "Nữ";
            ra_nu.UseVisualStyleBackColor = true;
            // 
            // ra_nam
            // 
            ra_nam.AutoSize = true;
            ra_nam.Location = new Point(46, 28);
            ra_nam.Name = "ra_nam";
            ra_nam.Size = new Size(62, 24);
            ra_nam.TabIndex = 0;
            ra_nam.TabStop = true;
            ra_nam.Text = "Nam";
            ra_nam.UseVisualStyleBackColor = true;
            // 
            // txt_address
            // 
            txt_address.Location = new Point(568, 24);
            txt_address.Name = "txt_address";
            txt_address.Size = new Size(211, 27);
            txt_address.TabIndex = 17;
            // 
            // cbo_khoa
            // 
            cbo_khoa.FormattingEnabled = true;
            cbo_khoa.Location = new Point(569, 128);
            cbo_khoa.Name = "cbo_khoa";
            cbo_khoa.Size = new Size(210, 28);
            cbo_khoa.TabIndex = 18;
            // 
            // btn_add
            // 
            btn_add.Location = new Point(825, 58);
            btn_add.Name = "btn_add";
            btn_add.Size = new Size(94, 41);
            btn_add.TabIndex = 19;
            btn_add.Text = "Thêm";
            btn_add.UseVisualStyleBackColor = true;
            btn_add.Click += btn_add_Click;
            // 
            // btn_save
            // 
            btn_save.Location = new Point(825, 105);
            btn_save.Name = "btn_save";
            btn_save.Size = new Size(94, 41);
            btn_save.TabIndex = 20;
            btn_save.Text = "Lưu";
            btn_save.UseVisualStyleBackColor = true;
            btn_save.Click += btn_save_Click;
            // 
            // button3
            // 
            button3.Location = new Point(963, 105);
            button3.Name = "button3";
            button3.Size = new Size(94, 41);
            button3.TabIndex = 22;
            button3.Text = "button3";
            button3.UseVisualStyleBackColor = true;
            // 
            // btn_delete
            // 
            btn_delete.Location = new Point(963, 58);
            btn_delete.Name = "btn_delete";
            btn_delete.Size = new Size(94, 41);
            btn_delete.TabIndex = 21;
            btn_delete.Text = "Xóa";
            btn_delete.UseVisualStyleBackColor = true;
            btn_delete.Click += btn_delete_Click;
            // 
            // Frm_SinhVien
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1069, 619);
            Controls.Add(button3);
            Controls.Add(btn_delete);
            Controls.Add(btn_save);
            Controls.Add(btn_add);
            Controls.Add(cbo_khoa);
            Controls.Add(txt_address);
            Controls.Add(groupBox1);
            Controls.Add(dateTimePicker1);
            Controls.Add(label7);
            Controls.Add(txt_phone);
            Controls.Add(label5);
            Controls.Add(label6);
            Controls.Add(label4);
            Controls.Add(txt_Fullname);
            Controls.Add(label2);
            Controls.Add(txt_MSSV);
            Controls.Add(label1);
            Controls.Add(dgv_Sinhvien);
            Name = "Frm_SinhVien";
            Text = "Sinh Viên";
            Load += Frm_SinhVien_Load;
            ((System.ComponentModel.ISupportInitialize)dgv_Sinhvien).EndInit();
            ((System.ComponentModel.ISupportInitialize)bindingSource1).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgv_Sinhvien;
        private BindingSource bindingSource1;
        private Label label1;
        private TextBox txt_MSSV;
        private TextBox txt_Fullname;
        private Label label2;
        private TextBox txt_sex;
        private Label label3;
        private TextBox textBox3;
        private Label label4;
        private TextBox txt_phone;
        private TextBox textBox4;
        private Label label5;
        private TextBox textBox5;
        private Label label6;
        private Label label7;
        private DateTimePicker dateTimePicker1;
        private GroupBox groupBox1;
        private RadioButton ra_nu;
        private RadioButton ra_nam;
        private TextBox txt_address;
        private ComboBox cbo_khoa;
        private Button btn_add;
        private Button btn_save;
        private Button button3;
        private Button btn_delete;
    }
}