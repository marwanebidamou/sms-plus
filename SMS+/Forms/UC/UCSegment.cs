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
    public partial class UCSegment : UserControl
    {
        ClsSegment segment = new ClsSegment();
        ClsContact cn = new ClsContact();
        public UCSegment()
        {
            InitializeComponent();

            dgvAllContact.DataSource = cn.GetAllContact();
        }

        private void btnUpdateContact_Click(object sender, EventArgs e)
        {
            try
            {
                bool isEmpty = Frm.isEmpty(txtUpdate);
                if (!isEmpty && dgvSeg.Rows.Count != 0)
                {
                    int res = segment.UpdateSegment(segment.SegmentID1, txtUpdate.Text);
                    //0 : All right
                    //1 : Name Already in table		
                    //2 : Unknow error
                    switch (res)
                    {
                        case 0:
                            MessageBox.Show("The Segment have been updated successfully", "Add Segment", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            Frm.CleanForm(panelUpdate);
                            dgvSeg.DataSource = segment.GetAllSegment();
                            break;
                        case 1:
                            MessageBox.Show("An segment with this name already exists, Please choose another one and try again", "Name already exist", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            break;
                        case 2:
                            MessageBox.Show("Oops! Something went wrong!", "Unknow Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            break;
                    }
                }
                else
                {
                    MessageBox.Show("Some required information is missing or incomplete.\n Please correct your entries and try again.", "Required field", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch
            {
                MessageBox.Show("Oops! Something went wrong!", "Unknow Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                //MessageBox.Show(ex.Message);
            }
        }

        private void bunifuThinButton21_Click(object sender, EventArgs e)
        {
            try
            {
                start:
                int res = segment.DeleteSegment(segment.SegmentID1);
                //0 : All right
                //1 : Name Already in table		
                //2 : Unknow error
                switch (res)
                {
                    case 0:
                        MessageBox.Show("The Segment have been deleted successfully", "Delete Segment", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Frm.CleanForm(panelUpdate);
                        dgvSeg.DataSource = segment.GetAllSegment();

                        break;
                    case 1:
                        DialogResult rep=MessageBox.Show("This Segment contain some contacts , Are you sure you want to delete this ?", "Delete Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                        if (rep==DialogResult.Yes)
                        {
                            segment.DeleteAllContactsFromSegment(segment.SegmentID1);
                            goto start;


                        }
                        break;
                    case 2:
                        MessageBox.Show("Oops! Something went wrong!", "Unknow Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        break;
                }
            }
            catch
            {
                MessageBox.Show("Oops! Something went wrong!", "Unknow Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void bunifuThinButton25_Click(object sender, EventArgs e)
        {
            btnAddCnInSe.Visible = false;
            pnlAddContact.Visible = true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                bool isEmpty = Frm.isEmpty(txtName);
                if (!isEmpty)
                {

                    int res = segment.AddSegment(new ClsSegment(txtName.Text));
                    //0 : All right
                    //1 : Name Already in table		
                    //2 : Unknow error
                    switch (res)
                    {
                        case 0:
                            MessageBox.Show("The Segment have been added successfully", "Add Segment", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            Frm.CleanForm(panelAdd);
                            dgvSeg.DataSource = segment.GetAllSegment();
                            break;
                        case 1:
                            MessageBox.Show("An segment with this name already exists, Please choose another one and try again", "Name already exist", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            break;
                        case 2:
                            MessageBox.Show("Oops! Something went wrong!", "Unknow Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            break;
                    }
                }
                else
                {
                    MessageBox.Show("Some required information is missing or incomplete.\n Please correct your entries and try again.", "Required field", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch
            {
                MessageBox.Show("Oops! Something went wrong!", "Unknow Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvSeg_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvSeg.Rows.Count != 0 && dgvSeg.CurrentRow.Cells[0].Value != null)
            {
                segment = new ClsSegment();
                //MessageBox.Show(dgv.CurrentRow.Cells[0].Value.ToString());
                segment = segment.getSegmentByID(int.Parse(dgvSeg.CurrentRow.Cells[0].Value.ToString()));
                if (segment != null)
                {
                    txtUpdate.Text = segment.SegmentName1;
                    dgvContactOfSegment.DataSource = segment.GetContactOfSegment(segment.SegmentID1);

                }
            }
        }

        private void panel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void UCSegment_Load(object sender, EventArgs e)
        {
            dgvSeg.DataSource = segment.GetAllSegment();
            dgvAllContact.Columns[0].Visible = false;
            dgvContactOfSegment.Columns[0].Visible = false;
            dgvSeg.Columns[0].Visible = false;
        }

        private void txtSearch_OnValueChanged(object sender, EventArgs e)
        {
            if (segment.SearchCompany(txtSearch.Text)!=null)
            dgvSeg.DataSource = segment.SearchCompany(txtSearch.Text);

        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.ResetText();
        }

        private void btnAddContactIntSeg_Click(object sender, EventArgs e)
        {
            if (dgvAllContact.Rows.Count!=0)
            {
                int res=segment.InsertContactIntoSegment(int.Parse(dgvAllContact.CurrentRow.Cells[0].Value.ToString()), segment.SegmentID1);
                dgvContactOfSegment.DataSource = segment.GetContactOfSegment(segment.SegmentID1);
            }
        }

        private void btnDeleteContactFromSeg_Click(object sender, EventArgs e)
        {

            if (dgvAllContact.Rows.Count != 0)
            {
                int res = segment.DeleteContactFromSegment(int.Parse(dgvAllContact.CurrentRow.Cells[0].Value.ToString()), segment.SegmentID1);
                dgvContactOfSegment.DataSource = segment.GetContactOfSegment(segment.SegmentID1);
                MessageBox.Show(res.ToString());
            }
        }
    }
}
