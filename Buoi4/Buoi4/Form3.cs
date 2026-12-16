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
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
            IsMdiContainer = true;
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (var oFile = new OpenFileDialog())
            {
                oFile.Filter = "Image files|*.bmp;*.jpg;*.jpeg;*.png;*.gif";

                if (oFile.ShowDialog() == DialogResult.OK)
                {
                    Form4 frm = new Form4();
                    frm.MdiParent = this;
                    frm.SendFile(oFile.FileName); 
                    frm.Show();
                }
            }
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void cascadeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.Cascade);
        }

        private void tileHorizontalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void tileVerticalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.TileVertical);
        }
    }
}
