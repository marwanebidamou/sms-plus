using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
namespace SMS_.Forms.UC
{
    public partial class UCSmsMng : UserControl
    {
        DataAccessLayer dal = new DataAccessLayer();
        public UCSmsMng()
        {
            InitializeComponent();
            DataTable dt = new DataTable();
            dt = dal.DataFromTable("V_UserDD");
            dt.Rows.Add(-1, "All Users", "none");
            cmbUsers.DataSource = dt;
            cmbUsers.DisplayMember = "FullName";
            cmbUsers.ValueMember = "ID";
            cmbUsers.SelectedIndex = cmbUsers.Items.Count - 1;
            
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {/* @val nvarchar(100),
            @tel nvarchar(20),
            @userID int
            */
            SqlParameter[] pa = new SqlParameter[3];
            pa[0] = new SqlParameter("@val", SqlDbType.NVarChar, 100);pa[0].Value = txtVal.Text;
            pa[1] = new SqlParameter("@tel", SqlDbType.NVarChar, 20); pa[1].Value = txtPhoneNumb.Text;
            pa[2] = new SqlParameter("@userID", SqlDbType.Int); pa[2].Value = cmbUsers.SelectedValue;
            dgvContactSearch.DataSource = dal.DataFromSP("SearchSms",pa);

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            UCSendSMS uc = new UCSendSMS(null);
            frmMenu.getMain.MainPanel.Controls.Clear();
            frmMenu.getMain.MainPanel.Controls.Add(uc);
        }
    }
}
