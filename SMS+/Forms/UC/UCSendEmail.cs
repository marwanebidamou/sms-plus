using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SMS_.Forms.UC
{
    public partial class UCSendEmail : UserControl
    {
        public UCSendEmail()
        {
            InitializeComponent();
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
            foreach (DataGridViewColumn dgvCol in dgvContactSearch.Columns)
            {
                if (dgvSend.Visible) dgvSend.Columns.Add((DataGridViewColumn)dgvCol.Clone());
            }
            dgvContactSearch.Columns[0].Visible = false;
            dgvSend.Columns[0].Visible = false;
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
            Class.GmailSend.SendIt();
            MessageBox.Show("Done");
        }
    }
}
