using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Buoi4
{
    public delegate bool LuuNhanVienDelegate(string ma, string ten, decimal luong);
    public partial class Form6 : Form
    {
        public LuuNhanVienDelegate LuuNhanVien;
        public Form6()
        {
            InitializeComponent();
        }

        public void HienThi(string ma, string ten, string luong)
        {
            txtMSNV.Text = ma;
            txtTen.Text = ten;
            txtLuong.Text = luong;
            txtMSNV.ReadOnly = true;  
        }

        private void btnDongY_Click(object sender, EventArgs e)
        {
            string ma = txtMSNV.Text.Trim();
            string ten = txtTen.Text.Trim();

            if (ma == "" || ten == "")
            {
                MessageBox.Show("Vui lòng nhập mã và tên nhân viên.");
                return;
            }

            if (!decimal.TryParse(txtLuong.Text, out decimal luong) || luong < 0)
            {
                MessageBox.Show("Lương căn bản không hợp lệ.");
                return;
            }

            if (LuuNhanVien(ma, ten, luong))
                Close();
        }

        private void btnBoQua_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
