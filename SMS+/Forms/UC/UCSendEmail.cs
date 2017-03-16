using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.RegularExpressions;
namespace SMS_.Forms.UC
{
    public partial class UCSendEmail : UserControl
    {
        DataTable ext = new DataTable();
        public UCSendEmail(DataTable dts)
        {
            InitializeComponent();
            ext = dts;
        }
        DataTable dtSource = new DataTable();
        DataTable dtSend = new DataTable();
        ClsContact contact = new ClsContact();
        ClsSegment segSearch = new ClsSegment();
        private void UCSendEmail_Load(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            dt = segSearch.GetAllSegment();
            cmbSeg.AddItem("All contacts");
            foreach (DataRow dr in dt.Rows)
            {
                cmbSeg.AddItem(dr["Name"].ToString());
            }
            cmbSeg.selectedIndex = 0;
            dtSource = contact.GetAllContact();
            dgvContactSearch.DataSource = dtSource;
            dtSend = dtSource.Clone();
            //foreach (DataGridViewColumn dgvCol in dgvContactSearch.Columns)
            //{
            //    if (dgvSend.Visible) dgvSend.Columns.Add((DataGridViewColumn)dgvCol.Clone());
            //}
            ClsCompany cm = new ClsCompany();
            DataTable dtc = new DataTable();
            dtc = cm.GetAllCompany();
            cmbCompany.AddItem("Select a Company");
            foreach (DataRow dr in dtc.Rows)
            {
                cmbCompany.AddItem(dr["Company Name"].ToString());
            }
            cmbCompany.selectedIndex = 0;
            if (ext != null)
            {
                this.dtSend = ext;
            }

            dgvSend.DataSource = dtSend;
            dgvContactSearch.Columns[0].Visible = false;
            dgvSend.Columns[0].Visible = false;
            dgvContactSearch.Columns[8].Visible = false;
            dgvSend.Columns[8].Visible = false;

        }

        private void txtSearch_OnValueChanged(object sender, EventArgs e)
        {
            if (cmbSeg.selectedIndex == 0)
            {
                dtSource = contact.SearchContactBySegment(txtSearch.Text, null);
            }
            else
            {
                dtSource = contact.SearchContactBySegment(txtSearch.Text, segSearch.SegmentID1);
            }
            dgvContactSearch.DataSource = dtSource;
        }

        private void cmbSeg_onItemSelected(object sender, EventArgs e)
        {
            if (cmbSeg.selectedIndex == 0)
            {
                segSearch = new ClsSegment();
            }
            else
            {
                segSearch = segSearch.getSegmentByName(cmbSeg.selectedValue.ToString());
            }
            txtSearch_OnValueChanged(sender, e);
        }

        private void btnSendOne_Click(object sender, EventArgs e)
        {
            if (dgvContactSearch.RowCount > 0)
            {
                foreach (DataRow drtableOld in dtSource.Rows)
                {
                    if (dgvContactSearch.CurrentRow.Cells[0].Value.ToString() == drtableOld[0].ToString() && !Frm.FindValueInDGV(dgvSend, "ID", dgvContactSearch.CurrentRow.Cells[0].Value.ToString()))
                    {
                        dtSend.ImportRow(drtableOld);
                    }
                }
                dgvSend.DataSource = dtSend;
            }
        }

        private void btnSendAll_Click(object sender, EventArgs e)
        {
            if (dgvContactSearch.RowCount > 0)
            {
                foreach (DataRow drtableOld in dtSource.Rows)
                {
                    if (!Frm.FindValueInDGV(dgvSend, "ID", drtableOld["ID"].ToString()))
                    {
                        dtSend.ImportRow(drtableOld);
                    }
                }
                dgvSend.DataSource = dtSend;
            }
        }

        private void btnRemoveAll_Click(object sender, EventArgs e)
        {
            dtSend.Clear();
            dgvSend.DataSource = dtSend;
        }

        private void btnRemoveOne_Click(object sender, EventArgs e)
        {
            if (dgvSend.RowCount != 0)
            {
                dtSend.Rows.Remove(Frm.rechInDataTable(dtSend, "ID", dgvSend.CurrentRow.Cells[0].Value.ToString()));
                dgvSend.DataSource = dtSend;
            }
        }
        
        private void btnSend_Click(object sender, EventArgs e)
        {
            // Class.GmailSend.SendIt();
            //MessageBox.Show("Done");
            if (Session.email == null || Session.passwordEmail == null)
            {
                MessageBox.Show("Enter a valid gmail in Setting Form and Try again", "Email not valid",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
                SendMail g = new SendMail(dtSend);
            ClsCompany cm = new ClsCompany();
            if (cmbCompany.selectedIndex == 0)
            {
                g.SendEmailByMass(txtObject.Text, txtSms.Text, -1);
            }
            else
            {
                g.SendEmailByMass(txtObject.Text, txtSms.Text, cm.GetCompanybyName(cmbCompany.selectedValue.ToString()).CompanyId);

                //g.SendSMSByMass(txtSms.Text, txtObject.Text, cm.GetCompanybyName(cmbCompany.selectedValue.ToString()).CompanyId);
            }
            //sms.SendSMSByMass(txtSms.Text,txtObject.Text,)
        }

        private void btnAddEmail_Click(object sender, EventArgs e)
        {
            if (Regex.IsMatch(txtEmail.Text, @"\A(?:[a-z0-9!#$%&'*+/=?^_`{|}~-]+(?:\.[a-z0-9!#$%&'*+/=?^_`{|}~-]+)*@(?:[a-z0-9](?:[a-z0-9-]*[a-z0-9])?\.)+[a-z0-9](?:[a-z0-9-]*[a-z0-9])?)\Z", RegexOptions.IgnoreCase))
            {
                dtSend.Rows.Add(null, null, null, txtEmail.Text,null, null, null, null, null);
                dgvSend.DataSource = dtSend;
                txtEmail.Text = "";
            }
            else
            {
                MessageBox.Show("This e-mail address is not valid", "Email not valid", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
