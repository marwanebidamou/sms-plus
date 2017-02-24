using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ns1;
namespace SMS_.Forms
{
    public partial class frmMenu : Form
    {
        public frmMenu()
        {
            InitializeComponent();
            if (frmMain==null)
            {
                frmMain = this;
            }

        }
        public static frmMenu frmMain;
        static void frmMain_FormClosed(object sender, FormClosedEventArgs e)
        {
            frmMain = null;
        }
        public static frmMenu getMain
        {
            get
            {
                if (frmMain == null)
                {
                    frmMain = new frmMenu();
                    frmMain.FormClosed += new FormClosedEventHandler(frmMain_FormClosed);
                }
                return frmMain;
            }
        }
        private void btnContactMng_Click(object sender, EventArgs e)
        {

            UC.UCContact.UCContacts uc = new UC.UCContact.UCContacts();
            MainPanel.Controls.Clear();
            MainPanel.Controls.Add(uc);
        }

        private void bunifuImageButton2_Click(object sender, EventArgs e)
        {
            Environment.Exit(0);
            this.Close();
        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            //Using Animator
                //1-Hide logo
                //2-Slide the panel
            if (panelMenu.Width==50)
            {
                panelMenu.Visible = false;
                panelMenu.Width = 278;
                PanelAnimator2.ShowSync(panelMenu);
                LogoAnimator.ShowSync(logo);
            }
            else
            {
                LogoAnimator.Hide(logo);
                panelMenu.Visible = false;
                panelMenu.Width = 50;
                PanelAnimator.ShowSync(panelMenu);
            }
        }

        private void MainPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnSegmentMng_Click(object sender, EventArgs e)
        {
            UC.UCSegment uc = new UC.UCSegment();
            MainPanel.Controls.Clear();
            MainPanel.Controls.Add(uc);
        }

        private void btnCompanyMng_Click(object sender, EventArgs e)
        {
            UC.UCompany uc = new UC.UCompany();
            MainPanel.Controls.Clear();
            MainPanel.Controls.Add(uc);
        }

        private void btnSendWhatsAppMsg_Click(object sender, EventArgs e)
        {
            UC.UCContact.UCSendWhatsApp uc = new UC.UCContact.UCSendWhatsApp();
            MainPanel.Controls.Clear();
            MainPanel.Controls.Add(uc);
        }

        private void btnSendSms_Click(object sender, EventArgs e)
        {
            UC.UCSendSMS uc = new UC.UCSendSMS(null);
            MainPanel.Controls.Clear();
            MainPanel.Controls.Add(uc);
        }

        private void btnSendMail_Click(object sender, EventArgs e)
        {
            UC.UCSendEmail uc = new UC.UCSendEmail();
            MainPanel.Controls.Clear();
            MainPanel.Controls.Add(uc);
        }

        private void btnSetting_Click(object sender, EventArgs e)
        {
            UC.UCSetting uc = new UC.UCSetting();
            MainPanel.Controls.Clear();
            MainPanel.Controls.Add(uc);
        }

        private void header_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
