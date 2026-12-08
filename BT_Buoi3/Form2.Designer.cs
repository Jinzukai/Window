namespace BT_Buoi3
{
    partial class Form2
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
            lbl_hovaten = new Label();
            lbl_ten = new Label();
            lbl_Ho = new Label();
            btn_Ho = new Button();
            txt_ten = new TextBox();
            txt_ho = new TextBox();
            btn_ten = new Button();
            btn_hovaten = new Button();
            btn_ketthuc = new Button();
            SuspendLayout();
            // 
            // lbl_hovaten
            // 
            lbl_hovaten.AutoSize = true;
            lbl_hovaten.BackColor = SystemColors.ButtonHighlight;
            lbl_hovaten.Location = new Point(148, 36);
            lbl_hovaten.Name = "lbl_hovaten";
            lbl_hovaten.Size = new Size(110, 15);
            lbl_hovaten.TabIndex = 11;
            lbl_hovaten.Text = "        Họ và Tên         ";
            lbl_hovaten.Click += lbl_hovaten_Click;
            // 
            // lbl_ten
            // 
            lbl_ten.AutoSize = true;
            lbl_ten.Location = new Point(63, 156);
            lbl_ten.Name = "lbl_ten";
            lbl_ten.Size = new Size(25, 15);
            lbl_ten.TabIndex = 10;
            lbl_ten.Text = "Tên";
            // 
            // lbl_Ho
            // 
            lbl_Ho.AutoSize = true;
            lbl_Ho.Location = new Point(63, 95);
            lbl_Ho.Name = "lbl_Ho";
            lbl_Ho.Size = new Size(23, 15);
            lbl_Ho.TabIndex = 9;
            lbl_Ho.Text = "Họ";
            // 
            // btn_Ho
            // 
            btn_Ho.Location = new Point(63, 210);
            btn_Ho.Name = "btn_Ho";
            btn_Ho.Size = new Size(63, 24);
            btn_Ho.TabIndex = 8;
            btn_Ho.Text = "Họ";
            btn_Ho.UseVisualStyleBackColor = true;
            btn_Ho.Click += btn_Ho_Click;
            // 
            // txt_ten
            // 
            txt_ten.BackColor = SystemColors.Window;
            txt_ten.ForeColor = SystemColors.ScrollBar;
            txt_ten.Location = new Point(108, 153);
            txt_ten.Name = "txt_ten";
            txt_ten.Size = new Size(204, 23);
            txt_ten.TabIndex = 7;
            txt_ten.Text = "Nhập tên";
            // 
            // txt_ho
            // 
            txt_ho.ForeColor = SystemColors.ScrollBar;
            txt_ho.Location = new Point(108, 92);
            txt_ho.Name = "txt_ho";
            txt_ho.Size = new Size(204, 23);
            txt_ho.TabIndex = 6;
            txt_ho.Text = "Nhập họ";
            // 
            // btn_ten
            // 
            btn_ten.Location = new Point(148, 210);
            btn_ten.Name = "btn_ten";
            btn_ten.Size = new Size(59, 24);
            btn_ten.TabIndex = 12;
            btn_ten.Text = "Tên";
            btn_ten.UseVisualStyleBackColor = true;
            btn_ten.Click += btn_ten_Click;
            // 
            // btn_hovaten
            // 
            btn_hovaten.Location = new Point(232, 210);
            btn_hovaten.Name = "btn_hovaten";
            btn_hovaten.Size = new Size(80, 24);
            btn_hovaten.TabIndex = 13;
            btn_hovaten.Text = "Họ và Tên";
            btn_hovaten.UseVisualStyleBackColor = true;
            btn_hovaten.Click += btn_hovaten_Click;
            // 
            // btn_ketthuc
            // 
            btn_ketthuc.Location = new Point(122, 255);
            btn_ketthuc.Name = "btn_ketthuc";
            btn_ketthuc.Size = new Size(136, 24);
            btn_ketthuc.TabIndex = 14;
            btn_ketthuc.Text = "Thoát chương trình";
            btn_ketthuc.UseVisualStyleBackColor = true;
            btn_ketthuc.Click += btn_ketthuc_Click;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(408, 304);
            Controls.Add(btn_ketthuc);
            Controls.Add(btn_hovaten);
            Controls.Add(btn_ten);
            Controls.Add(lbl_hovaten);
            Controls.Add(lbl_ten);
            Controls.Add(lbl_Ho);
            Controls.Add(btn_Ho);
            Controls.Add(txt_ten);
            Controls.Add(txt_ho);
            ForeColor = SystemColors.ActiveCaptionText;
            Name = "Form2";
            Text = "Form2";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbl_hovaten;
        private Label lbl_ten;
        private Label lbl_Ho;
        private Button btn_Ho;
        private TextBox txt_ten;
        private TextBox txt_ho;
        private Button btn_ten;
        private Button btn_hovaten;
        private Button btn_ketthuc;
    }
}