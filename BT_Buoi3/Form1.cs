namespace BT_Buoi3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        
        private void button1_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
            "Bạn có muốn xác nhận và đóng chương trình không?",
            "Xác nhận",
            MessageBoxButtons.YesNoCancel,
            MessageBoxIcon.Question
        );

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
            else if (result == DialogResult.No)
            {
                Application.Exit();
            }
            else if (result == DialogResult.Cancel)
            {
                Application.Exit();
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.Text = "sau khi load";
            this.BackColor = Color.Purple;
        }

        private void frm1_Click(object sender, EventArgs e)
        {
            this.Text = "sau khi click";
            this.BackColor = Color.YellowGreen;
        }

        
    }
}
