using System; 
using System.Collections.Generic; 
using System.ComponentModel; 
using System.Data; 
using System.Drawing; 
using System.Text; 
using System.IO.Ports; 
using System.Threading; 
using System.Text.RegularExpressions;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Net;
using System.Net.Mail;
namespace SMS_
{
    public class SendMail
    {
        SerialPort serialport = new SerialPort();
        DataAccessLayer dal = new DataAccessLayer();
        public static DataTable dtmail = null;
        public SendMail(DataTable dt)
        {
            dtmail = dt;
        }
        private void sendMail(string Subject, string msg, string mail)
        {
            
            try
            {
                var fromAddress = new MailAddress(Session.email, "SMS+ App");
                var toAddress = new MailAddress(mail, "To Name");
                string fromPassword = Session.passwordEmail;
                string subject = Subject;
                string body = msg;

                var smtp = new SmtpClient
                {
                    Host = "smtp.gmail.com",
                    Port = 587,
                    EnableSsl = true,
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    UseDefaultCredentials = false,
                    Credentials = new NetworkCredential(fromAddress.Address, fromPassword)
                };
                using (var message = new MailMessage(fromAddress, toAddress)
                {
                    Subject = subject,
                    Body = body
                })
                {
                    smtp.Send(message);
                }
            }
            catch
            {
                
            }
        }
        public void SendEmailByMass(string subject, string msgText, int company)
        {
            for (int i = 0; i < dtmail.Rows.Count; i++)
            {
                if (dtmail.Rows[i]["Email"].ToString() != "" && dtmail.Rows[i]["Email"]!=null)
                {
                    sendMail(subject, msgText, dtmail.Rows[i]["Email"].ToString());
                    //@UserID, @MailSubject, @MailBody, @EmailAdress, @ContactID, @CompanyID
                    SqlParameter[] para = new SqlParameter[6];
                    para[0] = new SqlParameter("@UserID", SqlDbType.Int);
                    para[0].Value = Session.user.UserID;
                    para[1] = new SqlParameter("@MailSubject", SqlDbType.NVarChar, 2000);
                    para[1].Value = subject;
                    para[2] = new SqlParameter("@MailBody", SqlDbType.NVarChar, 2000);
                    para[2].Value = msgText;
                    para[3] = new SqlParameter("@EmailAdress", SqlDbType.NVarChar, 20);
                    para[3].Value = dtmail.Rows[i]["Email"].ToString();
                    para[4] = new SqlParameter("@ContactId", SqlDbType.Int);
                    para[4].Value = int.Parse(dtmail.Rows[i]["ID"].ToString());
                    para[5] = new SqlParameter("@CompanyID", SqlDbType.Int);
                    para[5].Value = company;
                    DataAccessLayer dal = new DataAccessLayer();
                    dal.ExecuteCommande("AddMail", para);
                }                  
            }
            MessageBox.Show("email sent successfully","Email Sent",MessageBoxButtons.OK,MessageBoxIcon.Information);
        }
    }
}

