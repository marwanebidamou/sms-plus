using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
namespace SMS_
{
    class ClsMail
    {
        /*     MailID                int             identity     not null,
               UserID        int                  not null,
               MailSubject                NVARCHAR(500)         null,
               MailBody                 NVARCHAR(MAX)        null,
               DateOfCreation         datetime      DEFAULT GETDATE()       not null,
               EmailAdress       NVARCHAR(20)          not null
         */
        private int MailID;
        private ClsUser user = new ClsUser();
        private String MailSubject;
        private String MailBody;
        private DateTime DateOfCreation;
        private ClsContact contact = new ClsContact();
        private ClsCompany company = null;

        DataAccessLayer dal = new DataAccessLayer();

        public ClsMail() { }
        public ClsMail(int MailID, ClsUser user, ClsContact contact, String MailSubject, String MailBody, ClsCompany company)
        {
            this.MailID = MailID;
            this.user = user;
            this.contact = contact;
            this.MailSubject = MailSubject;
            this.MailBody = MailBody;
            this.company = company;
        }
        public ClsMail(int MailID, int UserId, int ContactId, String MailSubject, String MailBody, int companyId)
        {
            this.MailID = MailID;
            this.user = user.GetUserById(UserId);
            this.contact = contact.GetContactByID(ContactId);
            this.MailSubject = MailSubject;
            this.MailBody = MailBody;
            this.company = company.GetCompanybyId(companyId);
        }
        public ClsMail(int MailID, ClsUser user, ClsContact contact, String MailSubject, String MailBody, DateTime DateOfCreation, ClsCompany company)
        {
            this.MailID = MailID;
            this.user = user;
            this.contact = contact;
            this.MailSubject = MailSubject;
            this.MailBody = MailBody;
            this.DateOfCreation = DateOfCreation;
            this.company = company;
        }
        public ClsMail(int MailID, int UserId, int ContactId, String MailSubject, String MailBody, DateTime DateOfCreation, int companyId)
        {
            this.MailID = MailID;
            this.user = user.GetUserById(UserId);
            this.contact = contact.GetContactByID(ContactId);
            this.MailSubject = MailSubject;
            this.MailBody = MailBody;
            this.DateOfCreation = DateOfCreation;
            this.company = company.GetCompanybyId(companyId);
        }
        public ClsMail(int MailId, ClsUser user, ClsContact contact, String MailSubject, String MailBody, DateTime DateOfCreation)
        {
            this.MailID = MailId;
            this.user = user;
            this.contact = contact;
            this.MailSubject = MailSubject;
            this.MailBody = MailBody;
            this.DateOfCreation = DateOfCreation;
        }
        public ClsMail(int MailId, int UserId, int ContactId, String MailSubject, String MailBody, DateTime DateOfCreation)
        {
            this.MailID = MailId;
            this.user = user.GetUserById(UserId);
            this.contact = contact.GetContactByID(ContactId);
            this.MailSubject = MailSubject;
            this.MailBody = MailBody;
            this.DateOfCreation = DateOfCreation;
        }

        public ClsMail(int UserId, int ContactId, String MailSubject, String MailBody)
        {
            this.user = user.GetUserById(UserId);
            this.contact = contact.GetContactByID(ContactId);
            this.MailSubject = MailSubject;
            this.MailBody = MailBody;
        }

        public int AddMail(ClsMail Maill)
        {
            int result;
            SqlParameter[] para = new SqlParameter[6];
            para[0] = new SqlParameter("@UserID", SqlDbType.Int); para[0].Value = Maill.user.UserID;
            para[1] = new SqlParameter("@MailSubject", SqlDbType.NVarChar, 500); para[1].Value = Maill.MailSubject;
            para[2] = new SqlParameter("@MailBody", SqlDbType.NVarChar, 5000); para[2].Value = Maill.MailBody;
            para[3] = new SqlParameter("@EmailAdress", SqlDbType.NVarChar, 20); para[3].Value = Maill.contact.Contactmail;
            para[4] = new SqlParameter("@ContactId", SqlDbType.Int); para[4].Value = Maill.contact.ContactId;
            para[5] = new SqlParameter("@CompanyID", SqlDbType.Int); para[5].Value = (Maill.company == null) ? -1 : Maill.company.CompanyId;
            result = dal.ValueFromSP("Mail", para);
            return result;
            //0 : All right
            //1 : Unknow error
        }
        public int AddMail()
        {
            return AddMail(this);
            //0 : All right
            //1 : Unknow error
        }
    }
}
