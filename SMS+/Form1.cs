using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SMS_
{
    public partial class Form1 : Form
    {
        ClsUser us = new ClsUser();
        public Form1()
        {
            InitializeComponent();
        }

        private void close_Click(object sender, EventArgs e)
        {
            
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSignIn_Click(object sender, EventArgs e)
        {
            int a = us.login(txtUsername.Text, txtPassword.Text);
            MessageBox.Show(a.ToString());
        }

        private void bunifuCustomLabel5_Click(object sender, EventArgs e)
        {

        }
    }
}
