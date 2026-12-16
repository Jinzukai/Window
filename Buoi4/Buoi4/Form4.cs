using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Buoi4
{
    public delegate void SendFileDelegate(string imageFile);
    public partial class Form4 : Form
    {
        public SendFileDelegate SendFile;

        public Form4()
        {
            InitializeComponent();

            SendFile = LoadImage;
            FormClosed += (s, e) => pictureBox1.Image?.Dispose();
        }

        private void LoadImage(string imageFile)
        {
            using (var stream = File.OpenRead(imageFile))
            using (var img = Image.FromStream(stream))
            {
                pictureBox1.Image = new Bitmap(img);
            }

            Text = Path.GetFileName(imageFile);
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
