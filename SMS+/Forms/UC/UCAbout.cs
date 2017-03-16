using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;

namespace SMS_.Forms.UC
{
    public partial class UCAbout : UserControl
    {
        public UCAbout()
        {
            InitializeComponent();
        }

        private void bunifuSeparator2_Load(object sender, EventArgs e)
        {

        }

        private void bunifuImageButton4_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Contact : contact@example.com");
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            Process.Start("https://www.linkedin.com/in/marwanebidamou/");

        }

        private void bunifuImageButton1_Click(object sender, EventArgs e)
        {
            Process.Start("mailto:contact@example.com");

        }

        private void bunifuImageButton2_Click(object sender, EventArgs e)
        {
            Process.Start("https://www.facebook.com");
        }

        private void bunifuImageButton3_Click(object sender, EventArgs e)
        {
            Process.Start("https://marwanebidamou.com");
        }
    }
}
