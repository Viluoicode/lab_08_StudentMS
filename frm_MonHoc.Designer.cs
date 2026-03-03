namespace lab_08_StudentMS
{
    partial class frm_MonHoc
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
            txt_Ma = new TextBox();
            label7 = new Label();
            txt_Ten = new TextBox();
            label5 = new Label();
            label6 = new Label();
            txt_tiet = new TextBox();
            dvg_Monhoc = new DataGridView();
            btn_sua = new Button();
            btn_delete = new Button();
            btn_save = new Button();
            btn_add = new Button();
            bindingSource1 = new BindingSource(components);
            ((System.ComponentModel.ISupportInitialize)dvg_Monhoc).BeginInit();
            ((System.ComponentModel.ISupportInitialize)bindingSource1).BeginInit();
            SuspendLayout();
            // 
            // txt_Ma
            // 
            txt_Ma.Location = new Point(120, 111);
            txt_Ma.Name = "txt_Ma";
            txt_Ma.Size = new Size(161, 27);
            txt_Ma.TabIndex = 23;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(47, 223);
            label7.Name = "label7";
            label7.Size = new Size(55, 20);
            label7.TabIndex = 22;
            label7.Text = "Số Tiết";
            // 
            // txt_Ten
            // 
            txt_Ten.Location = new Point(120, 163);
            txt_Ten.Name = "txt_Ten";
            txt_Ten.Size = new Size(161, 27);
            txt_Ten.TabIndex = 21;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(47, 170);
            label5.Name = "label5";
            label5.Size = new Size(60, 20);
            label5.TabIndex = 20;
            label5.Text = "Tên MH";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(47, 114);
            label6.Name = "label6";
            label6.Size = new Size(58, 20);
            label6.TabIndex = 19;
            label6.Text = "Mã MH";
            // 
            // txt_tiet
            // 
            txt_tiet.Location = new Point(120, 216);
            txt_tiet.Name = "txt_tiet";
            txt_tiet.Size = new Size(161, 27);
            txt_tiet.TabIndex = 24;
            // 
            // dvg_Monhoc
            // 
            dvg_Monhoc.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dvg_Monhoc.BackgroundColor = SystemColors.Window;
            dvg_Monhoc.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dvg_Monhoc.Location = new Point(353, 101);
            dvg_Monhoc.Name = "dvg_Monhoc";
            dvg_Monhoc.RowHeadersWidth = 51;
            dvg_Monhoc.Size = new Size(460, 274);
            dvg_Monhoc.TabIndex = 25;
            // 
            // btn_sua
            // 
            btn_sua.Location = new Point(187, 334);
            btn_sua.Name = "btn_sua";
            btn_sua.Size = new Size(94, 41);
            btn_sua.TabIndex = 29;
            btn_sua.Text = "Sửa";
            btn_sua.UseVisualStyleBackColor = true;
            btn_sua.Click += btn_sua_Click;
            // 
            // btn_delete
            // 
            btn_delete.Location = new Point(187, 287);
            btn_delete.Name = "btn_delete";
            btn_delete.Size = new Size(94, 41);
            btn_delete.TabIndex = 28;
            btn_delete.Text = "Xóa";
            btn_delete.UseVisualStyleBackColor = true;
            btn_delete.Click += btn_delete_Click;
            // 
            // btn_save
            // 
            btn_save.Location = new Point(49, 334);
            btn_save.Name = "btn_save";
            btn_save.Size = new Size(94, 41);
            btn_save.TabIndex = 27;
            btn_save.Text = "Lưu";
            btn_save.UseVisualStyleBackColor = true;
            btn_save.Click += btn_save_Click;
            // 
            // btn_add
            // 
            btn_add.Location = new Point(49, 287);
            btn_add.Name = "btn_add";
            btn_add.Size = new Size(94, 41);
            btn_add.TabIndex = 26;
            btn_add.Text = "Thêm";
            btn_add.UseVisualStyleBackColor = true;
            btn_add.Click += btn_add_Click;
            // 
            // frm_MonHoc
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(855, 427);
            Controls.Add(btn_sua);
            Controls.Add(btn_delete);
            Controls.Add(btn_save);
            Controls.Add(btn_add);
            Controls.Add(dvg_Monhoc);
            Controls.Add(txt_tiet);
            Controls.Add(txt_Ma);
            Controls.Add(label7);
            Controls.Add(txt_Ten);
            Controls.Add(label5);
            Controls.Add(label6);
            Name = "frm_MonHoc";
            Text = "frm_MonHoc";
            Load += frm_MonHoc_Load;
            ((System.ComponentModel.ISupportInitialize)dvg_Monhoc).EndInit();
            ((System.ComponentModel.ISupportInitialize)bindingSource1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txt_Ma;
        private Label label7;
        private TextBox txt_Ten;
        private Label label5;
        private Label label6;
        private TextBox txt_tiet;
        private DataGridView dvg_Monhoc;
        private Button btn_sua;
        private Button btn_delete;
        private Button btn_save;
        private Button btn_add;
        private BindingSource bindingSource1;
    }
}