namespace lab_08_StudentMS
{
    partial class frm_Ketqua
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
            btn_sua = new Button();
            btn_delete = new Button();
            btn_save = new Button();
            btn_add = new Button();
            dvg_view = new DataGridView();
            label7 = new Label();
            label5 = new Label();
            label6 = new Label();
            cbo_diem = new ComboBox();
            bindingSource1 = new BindingSource(components);
            cbo_MaMH = new ComboBox();
            cbo_MaSo = new ComboBox();
            label1 = new Label();
            txt_ten = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dvg_view).BeginInit();
            ((System.ComponentModel.ISupportInitialize)bindingSource1).BeginInit();
            SuspendLayout();
            // 
            // btn_sua
            // 
            btn_sua.Location = new Point(166, 287);
            btn_sua.Name = "btn_sua";
            btn_sua.Size = new Size(94, 41);
            btn_sua.TabIndex = 40;
            btn_sua.Text = "Sửa";
            btn_sua.UseVisualStyleBackColor = true;
            btn_sua.Click += btn_sua_Click;
            // 
            // btn_delete
            // 
            btn_delete.Location = new Point(166, 240);
            btn_delete.Name = "btn_delete";
            btn_delete.Size = new Size(94, 41);
            btn_delete.TabIndex = 39;
            btn_delete.Text = "Xóa";
            btn_delete.UseVisualStyleBackColor = true;
            btn_delete.Click += btn_delete_Click;
            // 
            // btn_save
            // 
            btn_save.Location = new Point(28, 287);
            btn_save.Name = "btn_save";
            btn_save.Size = new Size(94, 41);
            btn_save.TabIndex = 38;
            btn_save.Text = "Lưu";
            btn_save.UseVisualStyleBackColor = true;
            btn_save.Click += btn_save_Click;
            // 
            // btn_add
            // 
            btn_add.Location = new Point(28, 240);
            btn_add.Name = "btn_add";
            btn_add.Size = new Size(94, 41);
            btn_add.TabIndex = 37;
            btn_add.Text = "Thêm";
            btn_add.UseVisualStyleBackColor = true;
            btn_add.Click += btn_add_Click;
            // 
            // dvg_view
            // 
            dvg_view.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dvg_view.BackgroundColor = SystemColors.Window;
            dvg_view.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dvg_view.Location = new Point(319, 65);
            dvg_view.Name = "dvg_view";
            dvg_view.RowHeadersWidth = 51;
            dvg_view.Size = new Size(737, 252);
            dvg_view.TabIndex = 36;
            dvg_view.CellContentClick += dvg_view_CellContentClick;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(15, 191);
            label7.Name = "label7";
            label7.Size = new Size(45, 20);
            label7.TabIndex = 33;
            label7.Text = "Điểm";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 150);
            label5.Name = "label5";
            label5.Size = new Size(58, 20);
            label5.TabIndex = 31;
            label5.Text = "Mã MH";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(13, 78);
            label6.Name = "label6";
            label6.Size = new Size(51, 20);
            label6.TabIndex = 30;
            label6.Text = "Mã Số";
            // 
            // cbo_diem
            // 
            cbo_diem.FormattingEnabled = true;
            cbo_diem.Location = new Point(83, 191);
            cbo_diem.Name = "cbo_diem";
            cbo_diem.Size = new Size(164, 28);
            cbo_diem.TabIndex = 41;
            // 
            // cbo_MaMH
            // 
            cbo_MaMH.FormattingEnabled = true;
            cbo_MaMH.Location = new Point(83, 147);
            cbo_MaMH.Name = "cbo_MaMH";
            cbo_MaMH.Size = new Size(164, 28);
            cbo_MaMH.TabIndex = 42;
            // 
            // cbo_MaSo
            // 
            cbo_MaSo.FormattingEnabled = true;
            cbo_MaSo.Location = new Point(83, 75);
            cbo_MaSo.Name = "cbo_MaSo";
            cbo_MaSo.Size = new Size(164, 28);
            cbo_MaSo.TabIndex = 43;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(13, 112);
            label1.Name = "label1";
            label1.Size = new Size(53, 20);
            label1.TabIndex = 44;
            label1.Text = "Tên SV";
            // 
            // txt_ten
            // 
            txt_ten.Location = new Point(83, 114);
            txt_ten.Name = "txt_ten";
            txt_ten.Size = new Size(164, 27);
            txt_ten.TabIndex = 45;
            // 
            // frm_Ketqua
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1084, 442);
            Controls.Add(txt_ten);
            Controls.Add(label1);
            Controls.Add(cbo_MaSo);
            Controls.Add(cbo_MaMH);
            Controls.Add(cbo_diem);
            Controls.Add(btn_sua);
            Controls.Add(btn_delete);
            Controls.Add(btn_save);
            Controls.Add(btn_add);
            Controls.Add(dvg_view);
            Controls.Add(label7);
            Controls.Add(label5);
            Controls.Add(label6);
            Name = "frm_Ketqua";
            Text = "frm_Ketqua";
            Load += frm_Ketqua_Load;
            ((System.ComponentModel.ISupportInitialize)dvg_view).EndInit();
            ((System.ComponentModel.ISupportInitialize)bindingSource1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btn_sua;
        private Button btn_delete;
        private Button btn_save;
        private Button btn_add;
        private DataGridView dvg_view;
        private Label label7;
        private Label label5;
        private Label label6;
        private ComboBox cbo_diem;
        private BindingSource bindingSource1;
        private ComboBox cbo_MaMH;
        private ComboBox cbo_MaSo;
        private Label label1;
        private TextBox txt_ten;
    }
}