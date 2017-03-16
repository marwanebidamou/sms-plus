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

namespace SMS_.Forms.UC.UCContact
{
    public partial class UCContactSearch : UserControl
    {
        public UCContactSearch()
        {
            InitializeComponent();
        }
        DataTable dtResult = new DataTable();
        ClsSegment SegSearch = new ClsSegment();
        ClsContact contact = new ClsContact();
        private void UCContactSearch_Load(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            dt = SegSearch.GetAllSegment();
            cmbSegmentSearch.AddItem("All contacts");
            foreach (DataRow dr in dt.Rows)
            {
                cmbSegmentSearch.AddItem(dr["Name"].ToString());
                cmbIntoSegment.AddItem(dr["Name"].ToString());
            }
            cmbSegmentSearch.selectedIndex = 0;
            if (cmbIntoSegment.Items.Length != -1)
            {
                cmbSegmentSearch.selectedIndex = 0;
            }
            dtResult = contact.GetAllContact();
            dgvContactSearch.DataSource = dtResult;
            dgvContactSearch.Columns[0].Visible = false;
        }

        private void cmbSegmentSearch_onItemSelected(object sender, EventArgs e)
        {
 
            if (cmbSegmentSearch.selectedIndex==0)
            {
                SegSearch = new ClsSegment();
            }
            else
            {
                SegSearch = SegSearch.getSegmentByName(cmbSegmentSearch.selectedValue.ToString());
            }
            txtSearch_OnValueChanged(sender, e);
        }

        private void txtSearch_OnValueChanged(object sender, EventArgs e)
        {            
            if (cmbSegmentSearch.selectedIndex==0)
            {
                dtResult = contact.SearchContactBySegment(txtSearch.Text, null);
            }
            else
            {
                dtResult = contact.SearchContactBySegment(txtSearch.Text, SegSearch.SegmentID1);
            }
            dgvContactSearch.DataSource = dtResult;
        }

        private void bunifuImageButton2_Click(object sender, EventArgs e)
        {
            txtSearch.ResetText();
            cmbSegmentSearch.selectedIndex = 0;
        }

        private void btnSaveIntoSegment_Click(object sender, EventArgs e)
        {
            if (dgvContactSearch.Rows.Count!=0 && cmbIntoSegment.selectedIndex!=-1)
            {
                foreach (DataRow dr in dtResult.Rows)
                {
                    SegSearch.InsertContactIntoSegment(int.Parse(dr[0].ToString()), SegSearch.getSegmentByName(cmbIntoSegment.selectedValue.ToString()));
                }
                MessageBox.Show("The operation completed successfully", "Add Contacts into segment " + cmbIntoSegment.selectedValue, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void bunifuCustomLabel1_Click(object sender, EventArgs e)
        {

        }

        private void btnSendSMS_Click(object sender, EventArgs e)
        {
            if (dtResult.Rows.Count!=0)
            {
                UCSendSMS uc = new UCSendSMS(dtResult);
                frmMenu.getMain.MainPanel.Controls.Clear();
                frmMenu.getMain.MainPanel.Controls.Add(uc);
                
            }
            else
            {
                MessageBox.Show("You can't send sms ! the result of search is empty", "Empty result", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void btnSendEmail_Click(object sender, EventArgs e)
        {

            if (dtResult.Rows.Count != 0)
            {
                UCSendEmail uc = new UCSendEmail(dtResult);
                frmMenu.getMain.MainPanel.Controls.Clear();
                frmMenu.getMain.MainPanel.Controls.Add(uc);

            }
            else
            {
                MessageBox.Show("You can't send sms ! the result of search is empty", "Empty result", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }
    }
}
