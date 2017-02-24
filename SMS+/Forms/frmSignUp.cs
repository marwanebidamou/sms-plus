using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SMS_.Forms
{
    public partial class frmSignUp : Form
    {
        public frmSignUp()
        {
            InitializeComponent();
        }

        private void toSignIn_Click(object sender, EventArgs e)
        {
            //left 596
            if (SlideB.Left== 596)
            {
                Frm.CleanForm(SlideA);
                SlideA.Visible = false; //animator.Show(SlideA);
                SlideA.Left = 596;

                SlideB.Visible = false;
                SlideB.Left = 55;
                SlideB.Visible = true; //animator.ShowSync(SlideB);
                SlideB.Refresh();
                bunifuSeparator1.Left = btnToSignIn.Left;
                bunifuSeparator1.Width = btnToSignIn.Width;
            }
        }

        private void btnToSignUp_Click(object sender, EventArgs e)
        {
            if (SlideA.Left == 596)
            {
                Frm.CleanForm(SlideB);
                SlideB.Visible = false; //animator.ShowSync(SlideB);
                SlideB.Left = 596;

                SlideA.Visible = false;
                SlideA.Left = 55;
                SlideA.Visible = true; //animator.ShowSync(SlideA);
                SlideA.Refresh();
                bunifuSeparator1.Left = btnToSignUp.Left;
                bunifuSeparator1.Width = btnToSignUp.Width;
            }
        }

        private void frmSignUp_Load(object sender, EventArgs e)
        {

        }

        private void btnSignUp_Click(object sender, EventArgs e)
        {
            try
            {
                bool fullfield = !Frm.isEmpty(txtFName, txtLName, txtPassword, txtRPassword, txtUsername);
                bool pass = (txtPassword.Text == txtRPassword.Text);
                if (fullfield)
                {
                    if (pass)
                    {
                        ClsUser user = new ClsUser(txtFName.Text, txtLName.Text, txtUsername.Text, txtRPassword.Text);
                        int res = user.AddUser();
                        switch (res)
                        {
                            case 0:
                                MessageBox.Show("You have registered successfully, , log in here");
                                Frm.CleanForm(SlideA);
                                toSignIn_Click(sender, e);
                                break;
                            case 1:
                                MessageBox.Show("Username already exists, Please choose a different user name.", "Username exists", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                break;
                            case 2:
                                MessageBox.Show("Oops! Something went wrong.", "Unknow Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                break;
                        }
                        //0 : All right
                        //1 : : Username Already in database
                        //2 : Unknow error
                    }
                    else
                    {
                        MessageBox.Show("Password doesn't match confirmation, Please correct and try again.", "Password confirmation", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("Some required information is missing or incomplete.\n Please correct your entries and try again.", "Required field", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch
            {
                MessageBox.Show("Oops! Something went wrong.", "Unknow Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
        }

        private void btnSignIn_Click(object sender, EventArgs e)
        {
            try
            {
                bool fieldNotEmpty = !Frm.isEmpty(txtUsername2, txtPassword2);
                if (fieldNotEmpty)
                {
                    ClsUser user = new ClsUser();
                    int res=user.login(txtUsername2.Text, txtPassword2.Text);
                    switch (res)
                    {
                        
                        case -2://invalid login
                            MessageBox.Show("Sorry, That username doesn't exist. Enter a different username or get a new account.", "Invalid username", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            Frm.CleanForm(SlideB);
                            break;
                        case -1://incorrect password
                            MessageBox.Show("Sorry, the username and password you entered do not match. Please try again", "Incorrect password", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtPassword2.ResetText();
                            break;
                        case 0://-- not active
                            MessageBox.Show("Sorry, Your account is not active.","Account not active",MessageBoxButtons.OK,MessageBoxIcon.Error);
                            toSignIn_Click(sender, e);
                            break;
                        case 1:
                        case 2:
                            Session.user = user.GetUserByLogin(txtUsername2.Text);
                            frmMenu fr = new frmMenu();
                            fr.Show();
                            this.Hide();
                            break;
                            
                    }
                }
                else
                {
                    MessageBox.Show("Some required information is missing or incomplete.\n Please correct your entries and try again.", "Required field", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
                MessageBox.Show("Oops! Something went wrong.", "Unknow Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void SlideA_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
