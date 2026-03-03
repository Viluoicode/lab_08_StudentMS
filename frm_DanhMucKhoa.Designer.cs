namespace lab_08_StudentMS
{
    partial class frm_DanhMucKhoa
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
            label7 = new Label();
            label5 = new Label();
            dataGridView1 = new DataGridView();
            btn_save = new Button();
            btn_add = new Button();
            btn_fix = new Button();
            btn_delete = new Button();
            txt_makhoa = new TextBox();
            bindingSource1 = new BindingSource(components);
            cbo_Khoa = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)bindingSource1).BeginInit();
            SuspendLayout();
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(85, 119);
            label7.Name = "label7";
            label7.Size = new Size(43, 20);
            label7.TabIndex = 21;
            label7.Text = "Khoa";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(85, 40);
            label5.Name = "label5";
            label5.Size = new Size(68, 20);
            label5.TabIndex = 19;
            label5.Text = "Mã Khoa";
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = SystemColors.Window;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(512, 12);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(389, 244);
            dataGridView1.TabIndex = 24;
            // 
            // btn_save
            // 
            btn_save.Location = new Point(162, 215);
            btn_save.Name = "btn_save";
            btn_save.Size = new Size(94, 41);
            btn_save.TabIndex = 26;
            btn_save.Text = "Lưu";
            btn_save.UseVisualStyleBackColor = true;
            btn_save.Click += btn_save_Click;
            // 
            // btn_add
            // 
            btn_add.Location = new Point(62, 215);
            btn_add.Name = "btn_add";
            btn_add.Size = new Size(94, 41);
            btn_add.TabIndex = 25;
            btn_add.Text = "Thêm";
            btn_add.UseVisualStyleBackColor = true;
            btn_add.Click += btn_add_Click;
            // 
            // btn_fix
            // 
            btn_fix.Location = new Point(385, 215);
            btn_fix.Name = "btn_fix";
            btn_fix.Size = new Size(94, 41);
            btn_fix.TabIndex = 28;
            btn_fix.Text = "Sửa";
            btn_fix.UseVisualStyleBackColor = true;
            btn_fix.Click += btn_fix_Click;
            // 
            // btn_delete
            // 
            btn_delete.Location = new Point(276, 215);
            btn_delete.Name = "btn_delete";
            btn_delete.Size = new Size(94, 41);
            btn_delete.TabIndex = 27;
            btn_delete.Text = "Xóa";
            btn_delete.UseVisualStyleBackColor = true;
            btn_delete.Click += btn_delete_Click;
            // 
            // txt_makhoa
            // 
            txt_makhoa.Location = new Point(159, 40);
            txt_makhoa.Name = "txt_makhoa";
            txt_makhoa.Size = new Size(211, 27);
            txt_makhoa.TabIndex = 30;
            // 
            // cbo_Khoa
            // 
            cbo_Khoa.FormattingEnabled = true;
            cbo_Khoa.Location = new Point(159, 111);
            cbo_Khoa.Name = "cbo_Khoa";
            cbo_Khoa.Size = new Size(211, 28);
            cbo_Khoa.TabIndex = 31;
            // 
            // frm_DanhMucKhoa
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(975, 314);
            Controls.Add(cbo_Khoa);
            Controls.Add(txt_makhoa);
            Controls.Add(btn_fix);
            Controls.Add(btn_delete);
            Controls.Add(btn_save);
            Controls.Add(btn_add);
            Controls.Add(dataGridView1);
            Controls.Add(label7);
            Controls.Add(label5);
            Name = "frm_DanhMucKhoa";
            Text = "frm_DanhMucKhoa";
            Load += frm_DanhMucKhoa_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)bindingSource1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label7;
        private Label label5;
        private DataGridView dataGridView1;
        private Button btn_save;
        private Button btn_add;
        private Button btn_fix;
        private Button btn_delete;
        private TextBox txt_makhoa;
        private BindingSource bindingSource1;
        private ComboBox cbo_Khoa;
    }
}