using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Management;
using System.Data.SqlClient;
namespace SMS_.Forms.UC
{
    public partial class UCSetting : UserControl
    {
        ClsUser user = new ClsUser();
        SqlDataAdapter da;
        DataTable dt= new DataTable();
        DataAccessLayer dal = new DataAccessLayer();
        BindingSource SBind;
        public UCSetting()
        {
            InitializeComponent();
            if (!Session.user.isAdmin())
            {
                panelAddUser.Visible = false;
                panelUserMng.Visible = false;
            }
            else
            {
                SBind = new BindingSource();
                da = new SqlDataAdapter("Select * From V_user", dal.SqlConnection);
                da.Fill(dt);
                SBind.DataSource = dt;
                dgvUsers.DataSource = dt;
            }

            
        }

        private void UCSetting_Load(object sender, EventArgs e)
        {
            ManagementObjectSearcher mos = new ManagementObjectSearcher("SELECT * FROM Win32_POTSModem");
            DataTable x = new DataTable();
            x.Columns.Add(new DataColumn("Caption"));
            x.Columns.Add(new DataColumn("AttachedTo"));
            foreach (ManagementObject mo in mos.Get())
            {
                x.Rows.Add(mo["Caption"].ToString(), mo["AttachedTo"].ToString());
                //cmbModem.Items.Add(mo["Caption"].ToString());

            }
            cmbModem.DataSource = x;
            cmbModem.ValueMember = "AttachedTo";
            cmbModem.DisplayMember = "Caption";
            dgvUsers.Columns[0].Visible = false;
            if (Session.email != null && Session.passwordEmail != null)
            {
                txtSelectedEmail.Text = Session.email;
                txtPasswordSEmail.Text = Session.passwordEmail;
            }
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
                        ClsUser user = new ClsUser(txtFName.Text, txtLName.Text, txtUsername.Text, txtRPassword.Text,isAdmin.Checked,isActif.Checked);
                        int res = user.AddUser();
                        switch (res)
                        {
                            case 0:
                                MessageBox.Show("User has registered successfully","User Add",MessageBoxButtons.OK,MessageBoxIcon.Information);
                                Frm.CleanForm(panelAddUser);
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

        private void cmbModems_onItemSelected(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SqlCommandBuilder cmdb = new SqlCommandBuilder(da);
            da.Update(dt);
            MessageBox.Show("The user have been updated successfully", "Updated user", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        private void cmbModem_onItemSelected(object sender, EventArgs e)
        {

        }

        private void cmbModem_SelectedIndexChanged(object sender, EventArgs e)
        {
            Session.port = cmbModem.SelectedValue.ToString();
        }

        private void btnSaveEmail_Click(object sender, EventArgs e)
        {
            Session.email = txtSelectedEmail.Text;
            Session.passwordEmail =  txtPasswordSEmail.Text;
        }
    }
}
