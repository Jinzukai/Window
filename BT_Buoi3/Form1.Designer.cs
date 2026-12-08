namespace BT_Buoi3
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txt_taikhoan = new TextBox();
            txt_matkhau = new TextBox();
            button1 = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            SuspendLayout();
            // 
            // txt_taikhoan
            // 
            txt_taikhoan.ForeColor = SystemColors.ScrollBar;
            txt_taikhoan.Location = new Point(150, 89);
            txt_taikhoan.Name = "txt_taikhoan";
            txt_taikhoan.Size = new Size(204, 23);
            txt_taikhoan.TabIndex = 0;
            txt_taikhoan.Text = "Tài khoản";
            // 
            // txt_matkhau
            // 
            txt_matkhau.BackColor = SystemColors.Window;
            txt_matkhau.ForeColor = SystemColors.ScrollBar;
            txt_matkhau.Location = new Point(150, 150);
            txt_matkhau.Name = "txt_matkhau";
            txt_matkhau.Size = new Size(204, 23);
            txt_matkhau.TabIndex = 1;
            txt_matkhau.Text = "Mật Khẩu";
            // 
            // button1
            // 
            button1.Location = new Point(134, 206);
            button1.Name = "button1";
            button1.Size = new Size(91, 24);
            button1.TabIndex = 2;
            button1.Text = "save";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(105, 92);
            label1.Name = "label1";
            label1.Size = new Size(38, 15);
            label1.TabIndex = 3;
            label1.Text = "label1";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(105, 153);
            label2.Name = "label2";
            label2.Size = new Size(38, 15);
            label2.TabIndex = 4;
            label2.Text = "label2";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(202, 34);
            label3.Name = "label3";
            label3.Size = new Size(38, 15);
            label3.TabIndex = 5;
            label3.Text = "label3";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(516, 339);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(button1);
            Controls.Add(txt_matkhau);
            Controls.Add(txt_taikhoan);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txt_taikhoan;
        private TextBox txt_matkhau;
        private Button button1;
        private Label label1;
        private Label label2;
        private Label label3;
    }
}
