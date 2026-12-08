namespace BT_Buoi3
{
    partial class Form3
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
            txtmasv = new TextBox();
            txttensv = new TextBox();
            txtphone = new TextBox();
            btn_bo = new Button();
            lvsinhvien = new ListView();
            First_Name = new ColumnHeader();
            Last_Name = new ColumnHeader();
            Phone = new ColumnHeader();
            btn_them = new Button();
            btn_sua = new Button();
            lblmasv = new Label();
            lbltensv = new Label();
            lblphone = new Label();
            SuspendLayout();
            // 
            // txtmasv
            // 
            txtmasv.Location = new Point(486, 50);
            txtmasv.Name = "txtmasv";
            txtmasv.Size = new Size(100, 23);
            txtmasv.TabIndex = 0;
            // 
            // txttensv
            // 
            txttensv.Location = new Point(486, 92);
            txttensv.Name = "txttensv";
            txttensv.Size = new Size(100, 23);
            txttensv.TabIndex = 1;
            // 
            // txtphone
            // 
            txtphone.Location = new Point(486, 135);
            txtphone.Name = "txtphone";
            txtphone.Size = new Size(100, 23);
            txtphone.TabIndex = 2;
            // 
            // btn_bo
            // 
            btn_bo.Location = new Point(549, 186);
            btn_bo.Name = "btn_bo";
            btn_bo.Size = new Size(75, 23);
            btn_bo.TabIndex = 3;
            btn_bo.Text = "Bỏ";
            btn_bo.UseVisualStyleBackColor = true;
            btn_bo.Click += btn_bo_Click;
            // 
            // lvsinhvien
            // 
            lvsinhvien.Columns.AddRange(new ColumnHeader[] { First_Name, Last_Name, Phone });
            lvsinhvien.FullRowSelect = true;
            lvsinhvien.GridLines = true;
            lvsinhvien.Location = new Point(36, 36);
            lvsinhvien.Name = "lvsinhvien";
            lvsinhvien.Size = new Size(360, 189);
            lvsinhvien.TabIndex = 4;
            lvsinhvien.UseCompatibleStateImageBehavior = false;
            lvsinhvien.View = View.Details;
            lvsinhvien.SelectedIndexChanged += lsvsinhvien_SelectedIndexChanged;
            // 
            // First_Name
            // 
            First_Name.Text = "First_Name";
            First_Name.Width = 120;
            // 
            // Last_Name
            // 
            Last_Name.Text = "Last_Name";
            Last_Name.Width = 120;
            // 
            // Phone
            // 
            Phone.Text = "Phone";
            Phone.Width = 120;
            // 
            // btn_them
            // 
            btn_them.Location = new Point(429, 186);
            btn_them.Name = "btn_them";
            btn_them.Size = new Size(75, 23);
            btn_them.TabIndex = 5;
            btn_them.Text = "Thêm";
            btn_them.TextAlign = ContentAlignment.TopCenter;
            btn_them.UseVisualStyleBackColor = true;
            btn_them.Click += btn_them_Click;
            // 
            // btn_sua
            // 
            btn_sua.Location = new Point(486, 229);
            btn_sua.Name = "btn_sua";
            btn_sua.Size = new Size(75, 23);
            btn_sua.TabIndex = 6;
            btn_sua.Text = "Sửa";
            btn_sua.UseVisualStyleBackColor = true;
            btn_sua.Click += btn_sua_Click;
            // 
            // lblmasv
            // 
            lblmasv.AutoSize = true;
            lblmasv.Location = new Point(429, 53);
            lblmasv.Name = "lblmasv";
            lblmasv.Size = new Size(40, 15);
            lblmasv.TabIndex = 7;
            lblmasv.Text = "Mã SV";
            // 
            // lbltensv
            // 
            lbltensv.AutoSize = true;
            lbltensv.Location = new Point(429, 95);
            lbltensv.Name = "lbltensv";
            lbltensv.Size = new Size(41, 15);
            lbltensv.TabIndex = 8;
            lbltensv.Text = "Tên SV";
            // 
            // lblphone
            // 
            lblphone.AutoSize = true;
            lblphone.Location = new Point(429, 138);
            lblphone.Name = "lblphone";
            lblphone.Size = new Size(41, 15);
            lblphone.TabIndex = 9;
            lblphone.Text = "Phone";
            // 
            // Form3
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(648, 286);
            Controls.Add(lblphone);
            Controls.Add(lbltensv);
            Controls.Add(lblmasv);
            Controls.Add(btn_sua);
            Controls.Add(btn_them);
            Controls.Add(lvsinhvien);
            Controls.Add(btn_bo);
            Controls.Add(txtphone);
            Controls.Add(txttensv);
            Controls.Add(txtmasv);
            Name = "Form3";
            Text = "Form3";
            Load += Form3_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private TextBox txtmasv;
        private TextBox txttensv;
        private TextBox txtphone;
        private Button btn_bo;
        private ListView lvsinhvien;
        private ColumnHeader First_Name;
        private ColumnHeader Last_Name;
        private ColumnHeader Phone;
        private Button btn_them;
        private Button btn_sua;
        private Label lblmasv;
        private Label lbltensv;
        private Label lblphone;
    }
}