using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
namespace SMS_
{
    class ClsCompany
    {
        DataAccessLayer dal = new DataAccessLayer();
        int CompanyID;// int identity       not null,
        String CompanyName;// NVARCHAR(250)    UNIQUE not null,
        DateTime DateOfCreation;//       datetime DEFAULT GETDATE()         not null

        public int CompanyId
        {
            get
            {
                return CompanyID;
            }           
        }

        public string CompanyName1
        {
            get
            {
                return CompanyName;
            }

            set
            {
                CompanyName = value;
            }
        }

        public ClsCompany() { }
        public ClsCompany(int CompanyID,String CompanyName,DateTime DateOfCreation)
        {
            this.CompanyID = CompanyID;
            this.CompanyName1 = CompanyName;
            this.DateOfCreation = DateOfCreation;
        }
        public ClsCompany(int CompanyID, String CompanyName)
        {
            this.CompanyID = CompanyID;
            this.CompanyName1 = CompanyName;
        }
        public ClsCompany(String CompanyName)
        {
            this.CompanyName1 = CompanyName;
        }

        public int AddCompany(String CompanyName)
        {
            int result;
            SqlParameter[] para = new SqlParameter[1];
            para[0] = new SqlParameter("@CompanyName", SqlDbType.NVarChar, 250); para[0].Value = CompanyName;
            result = dal.ValueFromSP("AddCompany", para);
            return result;
            //0 : All right
            //1 : Name Already in table
            //2 : Unknow error
        }
        public int AddCompany(ClsCompany company)
        {
            return AddCompany(company.CompanyName1);
        }

        public int DeleteCompany(int CompanyId)
        {
            int result;
            SqlParameter[] para = new SqlParameter[1];
            para[0] = new SqlParameter("@CompanyID", SqlDbType.Int); para[0].Value = CompanyId;
            result = dal.ValueFromSP("DeleteCompany", para);
            return result;
            //0 : All right
            //1 : Company have a Mail or an Sms
            //2 : Unknow error
        }
        public int DeleteCompany(ClsCompany comp)
        {
            int result;
            SqlParameter[] para = new SqlParameter[1];
            para[0] = new SqlParameter("@CompanyID", SqlDbType.Int); para[0].Value = comp.CompanyID;
            result = dal.ValueFromSP("DeleteCompany", para);
            return result;
            //0 : All right
            //1 : Company have a Mail or an Sms
            //2 : Unknow error
        }

        public int UpdateCompany(int id,string nom)
        {
            int result;
            SqlParameter[] para = new SqlParameter[2];
            para[0] = new SqlParameter("@CompanyID", SqlDbType.Int); para[0].Value = id;
            para[1] = new SqlParameter("@CompanyName", SqlDbType.NVarChar,250); para[1].Value = nom;
            result = dal.ValueFromSP("UpdateCompany", para);
            return result;
            //0 : All right
            //1 : Unknow error
        }
        public int UpdateCompany(ClsCompany comp)
        {
            return UpdateCompany(comp.CompanyID, comp.CompanyName1);
            //0 : All right
            //1 : Unknow error
        }

        public ClsCompany GetCompanybyId(int id)
        {
            DataTable dt = new DataTable();
            dt = dal.SearchinTable("V_Company", "Company ID", id);
            if (dt.Rows.Count==0 || dt==null)
            {
                return null;
            }
            else
            {
                ClsCompany cmp = new ClsCompany(int.Parse(dt.Rows[0][0].ToString()), dt.Rows[0][1].ToString(), DateTime.Parse(dt.Rows[0][2].ToString()));
                return cmp;
            }
        }
        public ClsCompany GetCompanybyName(String Name)
        {
            DataTable dt = new DataTable();
            dt = dal.SearchinTable("V_Company", "Company Name", Name);
            if (dt.Rows.Count == 0)
            {
                return null;
            }
            else
            {
                ClsCompany cmp = new ClsCompany(int.Parse(dt.Rows[0][0].ToString()), dt.Rows[0][1].ToString(), DateTime.Parse(dt.Rows[0][2].ToString()));
                return cmp;
            }
        }

        public DataTable GetAllCompany()
        {
            DataTable dt = new DataTable();
            dt = dal.DataFromSP("GetAllCompany", null);
            return dt;
        }
        public DataTable SearchCompany(string val)
        {
            DataTable dt = new DataTable();
            SqlParameter[] para = new SqlParameter[1];
            para[0] = new SqlParameter("@val", SqlDbType.NVarChar, 250);para[0].Value = val;
            dt = dal.DataFromSP("SearchCompany", para);
            if (dt.Rows.Count == 0)
            {
                return null;
            }
            else
            {
                return dt;
            }
        }
    }
}
