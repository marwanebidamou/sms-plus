using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace SMS_
{
    
    class ClsSms
    {
        private int SmsID;
        private ClsUser user = new ClsUser(); 
        private String SmsSubject;
        private String SmsText;
        private DateTime DateOfCreation;
        private ClsContact contact = new ClsContact();
        private ClsCompany company= null;

        DataAccessLayer dal = new DataAccessLayer();
        
        public ClsSms() { }
        public ClsSms(int SmsId,ClsUser user,ClsContact contact,String SmsSubject,String SmsText,DateTime DateOfCreation,ClsCompany company)
        {
            this.SmsID = SmsId;
            this.user = user;
            this.contact = contact;
            this.SmsSubject = SmsSubject;
            this.SmsText = SmsText;
            this.DateOfCreation = DateOfCreation;
            this.company = company;
        }
        public ClsSms(int SmsId,int UserId,int ContactId, String SmsSubject, String SmsText, DateTime DateOfCreation, int companyId)
        {
            this.SmsID = SmsId;
            this.user = user.GetUserById(UserId);
            this.contact = contact.GetContactByID(ContactId);
            this.SmsSubject = SmsSubject;
            this.SmsText = SmsText;
            this.DateOfCreation = DateOfCreation;
            this.company = company.GetCompanybyId(companyId);
        }
        public ClsSms(int SmsId, ClsUser user, ClsContact contact, String SmsSubject, String SmsText, DateTime DateOfCreation)
        {
            this.SmsID = SmsId;
            this.user = user;
            this.contact = contact;
            this.SmsSubject = SmsSubject;
            this.SmsText = SmsText;
            this.DateOfCreation = DateOfCreation;
        }
        public ClsSms(int SmsId, int UserId, int ContactId, String SmsSubject, String SmsText, DateTime DateOfCreation)
        {
            this.SmsID = SmsId;
            this.user = user.GetUserById(UserId);
            this.contact = contact.GetContactByID(ContactId);
            this.SmsSubject = SmsSubject;
            this.SmsText = SmsText;
            this.DateOfCreation = DateOfCreation;
        }
        public ClsSms(int UserId, int ContactId, String SmsSubject, String SmsText, DateTime DateOfCreation)
        {
            this.user = user.GetUserById(UserId);
            this.contact = contact.GetContactByID(ContactId);
            this.SmsSubject = SmsSubject;
            this.SmsText = SmsText;
            this.DateOfCreation = DateOfCreation;
        }


        public int AddSms(ClsSms SmsS)
        {
            int result;
            SqlParameter[] para = new SqlParameter[6];
            para[0] = new SqlParameter("@UserID", SqlDbType.Int); para[0].Value = SmsS.user.UserID;
            para[1] = new SqlParameter("@SmsSubject", SqlDbType.NVarChar, 500); para[1].Value = SmsS.SmsSubject;
            para[2] = new SqlParameter("@SmsText", SqlDbType.NVarChar, 2000); para[2].Value = SmsS.SmsSubject;
            para[3] = new SqlParameter("@PhoneNumber", SqlDbType.NVarChar, 20); para[3].Value = SmsS.contact.ContactPhoneNumber;
            para[4] = new SqlParameter("@ContactId", SqlDbType.Int); para[4].Value = SmsS.contact.ContactId;
            para[5] = new SqlParameter("@CompanyID", SqlDbType.Int);para[5].Value = (SmsS.company == null) ? -1 : SmsS.company.CompanyId;
            result = dal.ValueFromSP("AddSms", para);
            return result;
            //0 : All right
            //1 : Unknow error
        }
        public int AddSms()
        {
            return AddSms(this);
            //0 : All right
            //1 : Unknow error
        }
    }
}
