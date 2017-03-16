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
    public partial class UCContactUpdateDelete : UserControl
    {
        public UCContactUpdateDelete()
        {
            InitializeComponent();
            dgv.DataSource = c.GetAllContact();

        }
        ClsContact c = new ClsContact();
        private void txtSearch_OnValueChanged(object sender, EventArgs e)
        {
            dgv.DataSource = c.SearchContact(txtSearch.Text);
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            dgv.DataSource = c.GetAllContact();
        }

        private void dgv_SelectionChanged(object sender, EventArgs e)
        {
            if (dgv.Rows.Count!=0 && dgv.CurrentRow.Cells[0].Value!=null)
            {
                c = new ClsContact();
                c = c.GetContactByID(int.Parse(dgv.CurrentRow.Cells[0].Value.ToString()));
                if (c!=null)
                {
                    txtFName.Text = c.ContactFName1;
                    txtLName.Text = c.ContactLName1;
                    txtPhone.Text = c.ContactPhoneNumber;
                    txtEmail.Text = c.Contactmail;
                    txtAddress.Text = c.ContactAddress1;
                    txtCity.Text = c.ContactCity1;
                    txtCountry.Text = c.ContactCountry1;
                    dtpBirthday.Value = c.DateOfBirthContact1;
                }                
            }
        }

        private void dgv_AllowUserToAddRowsChanged(object sender, EventArgs e)
        {
        }
        private void btnUpdate_Click(object sender, EventArgs e)
        {
           
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                bool isEmpty = Frm.isEmpty(txtFName, txtLName);
                if (!isEmpty)
                {
                    int res = c.DeleteContact(c.ContactId);
                    //0 : All right
                    //1 : Invalid phone number
                    //2 : Invalid email
                    //3 : Unknow error
                    switch (res)
                    {
                        case 0:
                            MessageBox.Show("The Contact have been updated successfully", "Updated contact", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            Frm.CleanForm(panelForm);
                            dgv.DataSource = c.GetAllContact();
                            break;
                        case 1:
                            MessageBox.Show("Error invalid phone number ,Please enter a valid phone number and try again\n", "Invalid phone number", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            break;
                        case 2:
                            MessageBox.Show("Error  email address is invalid. Please enter a valid address and try again", "Invalid email address", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            break;
                        case 3:
                            MessageBox.Show("Oops! Something went wrong!", "Unknow Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            break;
                        case 4:
                            MessageBox.Show("An contact with this phone number already exists, Please choose another one and try again", "Phone already exist", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            break;
                        case 5:
                            MessageBox.Show("An contact with this email address already exists, Please choose another one and try again", "Email address already exist", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                ///MessageBox.Show("Oops! Something went wrong!", "Unknow Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click_1(object sender, EventArgs e)
        {
            try
            {
                bool isEmpty = Frm.isEmpty(txtFName, txtLName);
                if (!isEmpty)
                {

                    ClsContact contact = new ClsContact(c.ContactId, txtFName.Text, txtLName.Text, txtEmail.Text, txtPhone.Text, txtAddress.Text, txtCity.Text, txtCountry.Text, dtpBirthday.Value);

                    int res = contact.UpdateContact(contact);
                    //0 : All right
                    //1 : Invalid phone number
                    //2 : Invalid email
                    //3 : Unknow error
                    switch (res)
                    {

                        case 0:
                            MessageBox.Show("The Contact have been updated successfully", "Updated contact", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            Frm.CleanForm(panelForm);
                            dgv.DataSource = c.GetAllContact();
                            break;
                        case 1:
                            MessageBox.Show("Error invalid phone number ,Please enter a valid phone number and try again\n", "Invalid phone number", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            break;
                        case 2:
                            MessageBox.Show("Error  email address is invalid. Please enter a valid address and try again", "Invalid email address", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            break;
                        case 3:
                            MessageBox.Show("Oops! Something went wrong!", "Unknow Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            break;
                        case 4:
                            MessageBox.Show("An contact with this phone number already exists, Please choose another one and try again", "Phone already exist", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            break;
                        case 5:
                            MessageBox.Show("An contact with this email address already exists, Please choose another one and try again", "Email address already exist", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            break;
                    }
                }
                else
                {
                    MessageBox.Show("Some required information is missing or incomplete.\n Please correct your entries and try again.", "Required field", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
           catch(Exception ec)
            {
                MessageBox.Show("Oops! Something went wrong!", "Unknow Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                MessageBox.Show(ec.Message);
            }
        }

        private void bunifuCustomLabel11_Click(object sender, EventArgs e)
        {
           
        }

        private void btnSave_Click(object sender, EventArgs e)
        {

        }

        private void UCContactUpdateDelete_Load(object sender, EventArgs e)
        {
            dgv.Columns[0].Visible = false;
        }
    }

}