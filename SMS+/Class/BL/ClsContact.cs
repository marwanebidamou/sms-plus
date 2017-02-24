using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;

namespace SMS_
{
    
    class ClsContact
    {
        DataAccessLayer dal = new DataAccessLayer();
        private int ContactID;
        private String ContactFName;
        private String ContactLName;
        private String ContactMail;
        private String ContactPhone;
        private String ContactAddress;
        private String ContactCity;
        private String ContactCountry;
        private DateTime DateOfBirthContact;

        public int ContactId
        {
            get
            {
                return ContactID;
            }
        }

        public string ContactPhoneNumber
        {
            get
            {
                return ContactPhone;
            }

            set
            {
                ContactPhone = value;
            }
        }

        public string Contactmail
        {
            get
            {
                return ContactMail;
            }
        }

        public string ContactFName1
        {
            get
            {
                return ContactFName;
            }

            set
            {
                ContactFName = value;
            }
        }

        public string ContactLName1
        {
            get
            {
                return ContactLName;
            }

            set
            {
                ContactLName = value;
            }
        }

        public string ContactAddress1
        {
            get
            {
                return ContactAddress;
            }

            set
            {
                ContactAddress = value;
            }
        }

        public string ContactCity1
        {
            get
            {
                return ContactCity;
            }

            set
            {
                ContactCity = value;
            }
        }

        public string ContactCountry1
        {
            get
            {
                return ContactCountry;
            }

            set
            {
                ContactCountry = value;
            }
        }

        public DateTime DateOfBirthContact1
        {
            get
            {
                return DateOfBirthContact;
            }

            set
            {
                DateOfBirthContact = value;
            }
        }

        public ClsContact() { }
        public ClsContact(int ContactID, String ContactFName , String ContactLName, String ContactMail,
            String ContactPhone, String ContactAddress, String ContactCity, String ContactCountry,DateTime DateOfBirthContact)
        {
            this.ContactID=ContactID;
            this.ContactFName=ContactFName;
            this.ContactLName1= ContactLName;
            this.ContactMail= ContactMail;
            this.ContactPhone= ContactPhone;
            this.ContactAddress1= ContactAddress;
            this.ContactCity1= ContactCity;
            this.ContactCountry1= ContactCountry;
            this.DateOfBirthContact1= DateOfBirthContact;
        }
        public ClsContact(String ContactFName, String ContactLName, String ContactMail,
            String ContactPhone, String ContactAddress, String ContactCity, String ContactCountry, DateTime DateOfBirthContact)
        {
            this.ContactFName = ContactFName;
            this.ContactLName1 = ContactLName;
            this.ContactMail = ContactMail;
            this.ContactPhone = ContactPhone;
            this.ContactAddress1 = ContactAddress;
            this.ContactCity1 = ContactCity;
            this.ContactCountry1 = ContactCountry;
            this.DateOfBirthContact1 = DateOfBirthContact;
        }
        public int AddContact(ClsContact co)
        {
            int result;
            SqlParameter[] para = new SqlParameter[8];
            para[0] = new SqlParameter("@ContactFName", SqlDbType.NVarChar, 300); para[0].Value = co.ContactFName;
            para[1] = new SqlParameter("@ContactLName", SqlDbType.NVarChar, 300); para[1].Value = co.ContactLName1;
            para[2] = new SqlParameter("@ContactMail", SqlDbType.NVarChar, 100); para[2].Value = !string.IsNullOrEmpty(ContactMail) ? ContactMail : (object)DBNull.Value; ;

            para[3] = new SqlParameter("@ContactPhone", SqlDbType.NVarChar, 20); para[3].Value = !string.IsNullOrEmpty(ContactPhone) ? ContactPhone : (object)DBNull.Value;
            para[4] = new SqlParameter("@ContactAddress", SqlDbType.NVarChar, 500); para[4].Value = co.ContactAddress1;
            para[5] = new SqlParameter("@ContactCity", SqlDbType.NVarChar, 100); para[5].Value = co.ContactCity1;
            para[6] = new SqlParameter("@ContactCountry", SqlDbType.NVarChar, 100); para[6].Value = co.ContactCountry1;
            para[7] = new SqlParameter("@DateOfBirthContact", SqlDbType.Date); para[7].Value = co.DateOfBirthContact1;
            
            result = dal.ValueFromSP("AddContact", para);
            return result;
            //0 : All right
            //1 : Invalid phone number
            //2 : Invalid email
            //3 : Unknow error
            //4 : Contact phone already in databases
            //5 : Contact mail already in databases

        }
        public int AddContact()
        {
            return AddContact(this);
            //0 : All right
            //1 : Invalid phone number
            //2 : Invalid email
            //3 : Unknow error
        }
        public int DeleteContact(int id)
        {
            int result;
            SqlParameter[] para = new SqlParameter[1];
            para[0] = new SqlParameter("@ContactID", SqlDbType.Int); para[0].Value = id;         

            result = dal.ValueFromSP("DeleteContact", para);
            return result;
            //0 : All right
            //1 : Unknow error
        }
        public int DeleteContact(ClsContact contact)
        {
            int result;
            SqlParameter[] para = new SqlParameter[1];
            para[0] = new SqlParameter("@ContactID", SqlDbType.Int); para[0].Value = contact.ContactID;

            result = dal.ValueFromSP("DeleteContact", para);
            return result;
            //0 : All right
            //1 : Unknow error
        }
        public int DeleteContact()
        {
            int result;
            SqlParameter[] para = new SqlParameter[1];
            para[0] = new SqlParameter("@ContactID", SqlDbType.Int); para[0].Value = this.ContactID;

            result = dal.ValueFromSP("DeleteContact", para);
            return result;
            //0 : All right
            //1 : Unknow error
        }
        public int UpdateContact(ClsContact Contact)
        {
            int result;
            SqlParameter[] para = new SqlParameter[9];
            para[0] = new SqlParameter("@ContactID", SqlDbType.Int); para[0].Value = Contact.ContactID;
            para[1] = new SqlParameter("@ContactFName", SqlDbType.NVarChar, 300); para[1].Value = Contact.ContactFName;
            para[2] = new SqlParameter("@ContactLName", SqlDbType.NVarChar, 300); para[2].Value = Contact.ContactLName1;
            para[3] = new SqlParameter("@ContactMail", SqlDbType.NVarChar, 100); para[3].Value = Contact.ContactMail;
            para[4] = new SqlParameter("@ContactPhone", SqlDbType.NVarChar, 20); para[4].Value = Contact.ContactPhone;
            para[5] = new SqlParameter("@ContactAddress", SqlDbType.NVarChar, 500); para[5].Value = Contact.ContactAddress1;
            para[6] = new SqlParameter("@ContactCity", SqlDbType.NVarChar, 100); para[6].Value = Contact.ContactCity1;
            para[7] = new SqlParameter("@ContactCountry", SqlDbType.NVarChar, 100); para[7].Value = Contact.ContactCountry1;
            para[8] = new SqlParameter("@DateOfBirthContact", SqlDbType.Date); para[8].Value = Contact.DateOfBirthContact1;

            result = dal.ValueFromSP("UpdateContact", para);
            return result;
            //0 : All right
            //1 : Invalid phone number
            //2 : Invalid email
            //3 : Unknow error
        }
        public ClsContact GetContactByID(int id)
        {
            SqlParameter[] para = new SqlParameter[1];
            para[0] = new SqlParameter("@ContactID", SqlDbType.Int); para[0].Value = id;
            DataTable dt = new DataTable();
            dt = dal.DataFromSP("GetContactById", para);
            if (dt.Rows.Count==0)
            {
                return null;//Contact not found
            }
            else
            {
                ClsContact contact = new ClsContact(int.Parse(dt.Rows[0][0].ToString()), dt.Rows[0][1].ToString(),  dt.Rows[0][2].ToString(), dt.Rows[0][3].ToString(), dt.Rows[0][4].ToString(), dt.Rows[0][5].ToString(), dt.Rows[0][6].ToString(), dt.Rows[0][7].ToString(), DateTime.Parse(dt.Rows[0][8].ToString()));
                return contact; //Contact
            }
        }
        public DataTable GetAllContact()
        {
            DataTable dt = new DataTable();
            dt = dal.DataFromSP("GetAllContact", null);
            return dt;
        }
        public DataTable SearchContact(String val)
        {
            DataTable dt = new DataTable();
            SqlParameter[] para = new SqlParameter[1];
            para[0] = new SqlParameter("@var", SqlDbType.NVarChar,200); para[0].Value = val;
            dt = dal.DataFromSP("SearchContact", para);
            return dt;
        }
        public DataTable SearchContactBySegment(String val,object segid)
        {
            DataTable dt = new DataTable();
            SqlParameter[] para = new SqlParameter[2];
            para[0] = new SqlParameter("@var", SqlDbType.NVarChar, 200);
            para[0].Value = val;
            para[1] = new SqlParameter("@SegmentId", SqlDbType.Int); 
            para[1].Value = (object)segid ?? DBNull.Value;
            dt = dal.DataFromSP("SearchContactBySeg", para);
            return dt;
        }
    }
}
