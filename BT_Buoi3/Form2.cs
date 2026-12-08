using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace BT_Buoi3
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void btn_Ho_Click(object sender, EventArgs e)
        {
            lbl_hovaten.Text = txt_ho.Text;
        }

        private void btn_ten_Click(object sender, EventArgs e)
        {
            lbl_hovaten.Text = txt_ten.Text;
        }

        private void btn_hovaten_Click(object sender, EventArgs e)
        {
            lbl_hovaten.Text = txt_ho.Text + " " + txt_ten.Text;
        }

        private void lbl_hovaten_Click(object sender, EventArgs e)
        {
            lbl_hovaten.Text = "";
        }

        private void btn_ketthuc_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
            "Bạn có muốn thoát chương trình không?",
            "Thông báo",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}
