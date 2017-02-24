using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ns1;
namespace SMS_.Forms.UC.UCContact
{
    public partial class UCContactAdd : UserControl
    {
        public UCContactAdd()
        {
            InitializeComponent();
        }

        private void btnAddContact_Click(object sender, EventArgs e)
        {
            try
            {
                bool isEmpty = Frm.isEmpty(txtFName, txtLName);
                if (!isEmpty)
                {
                    ClsContact contact = new ClsContact(txtFName.Text, txtLName.Text, txtEmail.Text, txtPhone.Text, txtAddresse.Text, txtCity.Text, txtCountry.Text, dtpBirthday.Value);

                    int res = contact.AddContact();
                    //0 : All right
                    //1 : Invalid phone number
                    //2 : Invalid email
                    //3 : Unknow error
                    switch (res)
                    {
                        case 0:
                            MessageBox.Show("The Contact have been added successfully", "Add contact", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            Frm.CleanForm(panelForm);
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
                MessageBox.Show("Oops! Something went wrong!", "Unknow Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            Frm.CleanForm(panelForm);
        }

        private void UCContactAdd_Load(object sender, EventArgs e)
        {
            
        }

        private void bunifuThinButton23_Click(object sender, EventArgs e)
        {

        }
    }
}
