using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace BT_Buoi3
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            lvsinhvien.View = View.Details;
            lvsinhvien.FullRowSelect = true;
            lvsinhvien.GridLines = true;

            lvsinhvien.Columns.Add("Mã SV", 100);
            lvsinhvien.Columns.Add("Tên SV", 180);
            lvsinhvien.Columns.Add("Phone", 130);
        }

        private void btn_them_Click(object sender, EventArgs e)
        {
            ListViewItem item = new ListViewItem(txtmasv.Text);

            item.SubItems.Add(txttensv.Text);
            item.SubItems.Add(txtphone.Text);

            lvsinhvien.Items.Add(item);

            txtmasv.Clear();
            txttensv.Clear();
            txtphone.Clear();
        }

        private void lsvsinhvien_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lvsinhvien.SelectedItems.Count > 0)
            {
                ListViewItem item = lvsinhvien.SelectedItems[0];
                txtmasv.Text = item.SubItems[0].Text;
                txttensv.Text = item.SubItems[1].Text;
                txtphone.Text = item.SubItems[2].Text;
            }
        }

        private void btn_sua_Click(object sender, EventArgs e)
        {
            ListViewItem item = lvsinhvien.SelectedItems[0];

            item.SubItems[0].Text = txtmasv.Text;
            item.SubItems[1].Text = txttensv.Text;
            item.SubItems[2].Text = txtphone.Text;

            MessageBox.Show("Sửa thông tin thành công!");
        }

        private void btn_bo_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
            "Bạn có chắc chắn muốn xóa sinh viên này không?",
            "Xác nhận",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
        );

            if (result == DialogResult.Yes)
            {
                lvsinhvien.Items.Remove(
                    lvsinhvien.SelectedItems[0]
                );

                txtmasv.Clear();
                txttensv.Clear();
                txtphone.Clear();
            }
        }
    }
}
