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
    public partial class Form5 : Form
    {
        public Form5()
        {
            InitializeComponent();

            dgvNhanVien.AllowUserToAddRows = false;
            dgvNhanVien.ReadOnly = true;
            dgvNhanVien.MultiSelect = false;
            dgvNhanVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvNhanVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private bool ThemNV(string ma, string ten, decimal luong)
        {
            foreach (DataGridViewRow row in dgvNhanVien.Rows)
            {
                if (string.Equals(row.Cells["MSNV"].Value.ToString(), ma,
                                  StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("Mã nhân viên đã tồn tại.");
                    return false;
                }
            }

            dgvNhanVien.Rows.Add(ma, ten, luong);
            return true;
        }

        private bool SuaNV(string ma, string ten, decimal luong)
        {
            dgvNhanVien.CurrentRow.Cells["TenNV"].Value = ten;
            dgvNhanVien.CurrentRow.Cells["LuongCB"].Value = luong;
            return true;
        }

        private void btnthem_Click(object sender, EventArgs e)
        {
            Form6 frm = new Form6();
            frm.LuuNhanVien = ThemNV;
            frm.ShowDialog();
        }

        private void btnsua_Click(object sender, EventArgs e)
        {
            DataGridViewRow row = dgvNhanVien.CurrentRow;
            if (row == null) return;

            Form6 frm = new Form6();
            frm.HienThi(row.Cells["MSNV"].Value.ToString(),
                        row.Cells["TenNV"].Value.ToString(),
                        row.Cells["LuongCB"].Value.ToString());
            frm.LuuNhanVien = SuaNV;
            frm.ShowDialog();
        }

        private void btnxoa_Click(object sender, EventArgs e)
        {
            if (dgvNhanVien.CurrentRow == null) return;

            if (MessageBox.Show("Bạn có chắc muốn xóa?", "Xác nhận",
                    MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                dgvNhanVien.Rows.Remove(dgvNhanVien.CurrentRow);
            }
        }

        private void btndong_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
