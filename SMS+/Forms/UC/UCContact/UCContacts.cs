using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SMS_.Forms.UC.UCContact
{
    public partial class UCContacts : UserControl
    {
        public UCContacts()
        {
            InitializeComponent();
        }

        private void UCContacts_Load(object sender, EventArgs e)
        {
            UCContactAdd add = new UCContactAdd();
            panelMenu.Controls.Clear();
            panelMenu.Controls.Add(add);
        }

        private void bunifuThinButton21_Click(object sender, EventArgs e)
        {
            UCContactAdd add = new UCContactAdd();
            panelMenu.Controls.Clear();
            panelMenu.Controls.Add(add);
            sepa.Left = btnADD.Left;
            sepa.Width = btnADD.Width;
        }

        private void bunifuThinButton22_Click(object sender, EventArgs e)
        {
            UCContactUpdateDelete updelete = new UCContactUpdateDelete();
            panelMenu.Controls.Clear();
            panelMenu.Controls.Add(updelete);
            sepa.Left = btnUpdateDelete.Left;
            sepa.Width = btnUpdateDelete.Width;
        }

        private void bunifuThinButton23_Click(object sender, EventArgs e)
        {
            UCContactSearch search = new UCContactSearch();
            panelMenu.Controls.Clear();
            panelMenu.Controls.Add(search);
            sepa.Left = btnSearch.Left;
            sepa.Width = btnSearch.Width;

        }
    }
}
