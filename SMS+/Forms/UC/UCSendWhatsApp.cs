using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WhatsAppApi;
namespace SMS_.Forms.UC.UCContact
{
    public partial class UCSendWhatsApp : UserControl
    {
        DataTable dtSource = new DataTable();
        DataTable dtSend = new DataTable();
        ClsContact contact = new ClsContact();
        ClsSegment segSearch = new ClsSegment();
        public UCSendWhatsApp()
        {
            InitializeComponent();
        }

        private void txtObject_OnValueChanged(object sender, EventArgs e)
        {

        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            foreach (DataRow dr in dtSend.Rows)
            {
                WhatsApp wa = new WhatsApp("num", "password", "name", true);
                wa.OnConnectSuccess += () =>
                {
                    txtStatut.Text = "Connected ...";
                    wa.OnLoginSuccess += (phone,data) =>
                    {
                        txtStatut.Text += "\r\nConnection Success !";
                        wa.SendMessage(dr["Number Phone"].ToString(),txtMsg.Text);
                        txtStatut.Text += "\r\nMessage Sent !";
                    };
                    wa.OnLoginFailed += (data) =>
                     {
                         txtStatut.Text += string.Format("\r\nLogin Failed {0}", data);
                     };
                    wa.Login();
                };
                wa.OnConnectFailed += (ex) =>
                {
                    txtStatut.Text = string.Format("\r\nConnect failed {0}", ex.StackTrace);
                };
                wa.Connect();
            }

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

        private void UCSendWhatsApp_Load(object sender, EventArgs e)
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
            foreach (DataGridViewColumn dgvCol in dgvContactSearch.Columns)
            {
                if (dgvSend.Visible) dgvSend.Columns.Add((DataGridViewColumn)dgvCol.Clone());
            }
            dgvContactSearch.Columns[0].Visible = false;
            dgvSend.Columns[0].Visible = false;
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

        private void bunifuImageButton5_Click(object sender, EventArgs e)
        {
            txtSearch.ResetText();
            cmbSeg.selectedIndex = 0;
        }

        private void bunifuImageButton1_Click(object sender, EventArgs e)
        {
            if (dgvContactSearch.RowCount > 0)
            {
                foreach (DataRow drtableOld in dtSource.Rows)
                {
                    if (!Frm.FindValueInDGV(dgvSend,"ID",drtableOld["ID"].ToString()))
                    {
                        dtSend.ImportRow(drtableOld);
                    }
                }
                dgvSend.DataSource = dtSend;
            }
        }
        

        private void bunifuImageButton4_Click(object sender, EventArgs e)
        {
            if (dgvSend.RowCount != 0)
            {
                dtSend.Rows.Remove(Frm.rechInDataTable(dtSend, "ID", dgvSend.CurrentRow.Cells[0].Value.ToString()));
                dgvSend.DataSource = dtSend;
            }
        }

        private void bunifuImageButton3_Click(object sender, EventArgs e)
        {
            dtSend.Clear();
            dgvSend.DataSource = dtSend;
        }

        private void bunifuImageButton2_Click(object sender, EventArgs e)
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

    }
}
