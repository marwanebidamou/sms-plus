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
    public partial class UCompany : UserControl
    {
        public UCompany()
        {
            InitializeComponent();
        }
        ClsCompany company = new ClsCompany();
        
        private void UCompany_Load(object sender, EventArgs e)
        {
            dgv.DataSource = company.GetAllCompany();
            dgv.Columns[0].Visible = false;

        }

        private void btnAddContact_Click(object sender, EventArgs e)
        {
            try
            {
                bool isEmpty = Frm.isEmpty(txtNameAdd);
                if (!isEmpty)
                {

                    int res = company.AddCompany(txtNameAdd.Text);
                    //0 : All right
                    //1 : Name Already in table		
                    //2 : Unknow error
                    switch (res)
                    {
                        case 0:
                            MessageBox.Show("The Company have been added successfully", "Add Company", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            Frm.CleanForm(panelAdd);
                            dgv.DataSource = company.GetAllCompany();
                            break;
                        case 1:
                            MessageBox.Show("An company with this name already exists, Please choose another one and try again", "Name already exist", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private void bunifuThinButton21_Click(object sender, EventArgs e)
        {
            try
            {
                    int res = company.DeleteCompany(int.Parse(dgv.CurrentRow.Cells[0].Value.ToString()));
                    //0 : All right
                    //1 : Name Already in table		
                    //2 : Unknow error
                    switch (res)
                    {
                        case 0:
                            MessageBox.Show("The Company have been deleted successfully", "Delete Company", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            Frm.CleanForm(panelUpdate);
                            dgv.DataSource = company.GetAllCompany();

                        break;
                        case 1:
                            MessageBox.Show("Cannot Delete This Company because Concern  Emails or Sms", "Can't delete Company", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private void dgv_SelectionChanged(object sender, EventArgs e)
        {
            if (dgv.Rows.Count != 0 && dgv.CurrentRow.Cells[0].Value != null)
            {
                company = new ClsCompany();
                //MessageBox.Show(dgv.CurrentRow.Cells[0].Value.ToString());
                company = company.GetCompanybyId(int.Parse(dgv.CurrentRow.Cells[0].Value.ToString()));
                if (company != null)
                {
                    txtNameUpdate.Text = company.CompanyName1;                    
                }
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                bool isEmpty = Frm.isEmpty(txtNameUpdate);
                if (!isEmpty && dgv.Rows.Count!=0)
                {
                    int res = company.UpdateCompany(company.CompanyId, txtNameUpdate.Text);
                    //0 : All right
                    //1 : Name Already in table		
                    //2 : Unknow error
                    switch (res)
                    {
                        case 0:
                            MessageBox.Show("The Company have been updated successfully", "Add Company", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            Frm.CleanForm(panelUpdate);
                            dgv.DataSource = company.GetAllCompany();
                            break;
                        case 1:
                            MessageBox.Show("An company with this name already exists, Please choose another one and try again", "Name already exist", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private void txtSearch_OnValueChanged(object sender, EventArgs e)
        {
            dgv.DataSource = company.SearchCompany(txtSearch.Text);
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.ResetText();
        }
    }
}
