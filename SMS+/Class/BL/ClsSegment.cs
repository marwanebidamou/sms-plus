using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;
namespace SMS_
{
    class ClsSegment
    {
        DataAccessLayer dal = new DataAccessLayer();
        private int SegmentID;
        private String SegmentName;
        private DateTime DateOfCreation;

        public int SegmentID1
        {
            get
            {
                return SegmentID;
            }

            set
            {
                SegmentID = value;
            }
        }

        public string SegmentName1
        {
            get
            {
                return SegmentName;
            }

            set
            {
                SegmentName = value;
            }
        }

        public DateTime DateOfCreation1
        {
            get
            {
                return DateOfCreation;
            }

            set
            {
                DateOfCreation = value;
            }
        }

        public ClsSegment()
        { }
        public ClsSegment(int SegmentID, String SegmentName,DateTime DateOfCreation)
        {
            this.SegmentID1 = SegmentID;
            this.SegmentName1 = SegmentName;
            this.DateOfCreation1 = DateOfCreation;
        }
        public ClsSegment(int SegmentID, String SegmentName)
        {
            this.SegmentID1 = SegmentID;
            this.SegmentName1 = SegmentName;
        }
        public ClsSegment( String SegmentName)
        {
            this.SegmentName1 = SegmentName;
        }
        public int AddSegment(ClsSegment segment)
        {
            int result;
            SqlParameter[] para = new SqlParameter[1];
            para[0] = new SqlParameter("@SegmentName", SqlDbType.NVarChar, 250); para[0].Value = segment.SegmentName1;
            result = dal.ValueFromSP("AddSegment", para);
            return result;
            //0 : All right
            //1 : Name Already in table
            //2 : Unknow error
        }
        public int DeleteSegment(int num)
        {
            int result;
            SqlParameter[] para = new SqlParameter[1];
            para[0] = new SqlParameter("@SegmentID", SqlDbType.Int); para[0].Value = num;
            result = dal.ValueFromSP("DeleteSegment", para);
            return result;
            //0 : All right
            //1 : Segment contain contacts
            //2 : Unknow error
        }
        public int DeleteSegment(ClsSegment seg)
        {
            int result;
            SqlParameter[] para = new SqlParameter[1];
            para[0] = new SqlParameter("@SegmentID", SqlDbType.Int); para[0].Value = seg.SegmentID1;
            result = dal.ValueFromSP("DeleteSegment", para);
            return result;
            //0 : All right
            //1 : Segment contain contacts
            //2 : Unknow error
        }
        public int UpdateSegment(ClsSegment seg)
        {
            int result;
            SqlParameter[] para = new SqlParameter[2];
            para[0] = new SqlParameter("@SegmentID", SqlDbType.Int); para[0].Value = seg.SegmentID1;
            para[1] = new SqlParameter("@SegmentName", SqlDbType.NVarChar, 250); para[1].Value = seg.SegmentName1;
            result = dal.ValueFromSP("UpdateSegment", para);
            return result;
        }
        public int UpdateSegment(int id,String name)
        { 
            int result;
            SqlParameter[] para = new SqlParameter[2];
            para[0] = new SqlParameter("@SegmentID", SqlDbType.Int); para[0].Value = id;
            para[1] = new SqlParameter("@SegmentName", SqlDbType.NVarChar, 250); para[1].Value = name;
            result = dal.ValueFromSP("UpdateSegment", para);
            return result;
        }
        public ClsSegment getSegmentByID(int id)
        {
            DataTable dt = dal.SearchinTable("V_Segment", "ID", id.ToString());
            if (dt.Rows.Count == 0)
            {
                return null;//Segment not found
            }
            else
            {
                ClsSegment segment = new ClsSegment(int.Parse(dt.Rows[0][0].ToString()), dt.Rows[0][1].ToString(), DateTime.Parse(dt.Rows[0][2].ToString()));
                return segment; //Segment
            }
        }
        public ClsSegment getSegmentByName(String Name)
        {
            DataTable dt = dal.SearchinTable("V_Segment", "Name", Name);
            if (dt.Rows.Count == 0)
            {
                return null;//Segment not found
            }
            else
            {
                ClsSegment segment = new ClsSegment(int.Parse(dt.Rows[0][0].ToString()), dt.Rows[0][1].ToString(), DateTime.Parse(dt.Rows[0][2].ToString()));
                return segment; //Segment
            }
        }
        public DataTable GetAllSegment()
        {
            DataTable dt = new DataTable();
            dt = dal.DataFromSP("GetAllSegment", null);
            return dt;
        }
        public DataTable GetContactOfSegment(int SegID)
        {
            DataTable dt = new DataTable();
            SqlParameter[] para = new SqlParameter[1];
            para[0] = new SqlParameter("@SegmentID", SqlDbType.Int); para[0].Value = SegID;
            dt = dal.DataFromSP("GetContactOfSegment", para);
            return dt;
        }
        public DataTable GetSegmentByContact(int ContactID)
        {
            DataTable dt = new DataTable();
            SqlParameter[] para = new SqlParameter[1];
            para[0] = new SqlParameter("@ContactID", SqlDbType.Int); para[0].Value = ContactID;
            dt = dal.DataFromSP("GetSegmentOfContact", para);
            return dt;
        }
        public int InsertContactIntoSegment(int ContactId,int SegmentId)
        {
            int result;
            SqlParameter[] para = new SqlParameter[2];
            para[0] = new SqlParameter("@SegmentID", SqlDbType.Int); para[0].Value = SegmentId;
            para[1] = new SqlParameter("@ContactID", SqlDbType.Int); para[1].Value = ContactId;
            result=dal.ValueFromSP("AddContain", para);
            return result;
            //-- 0 : All right
            //-- 1 : Unknow error
            //-- 2 : Contact or Segment non exists
        }
        public int InsertContactIntoSegment(int ContactId, ClsSegment Seg)
        {
            return InsertContactIntoSegment(ContactId, Seg.SegmentID1);
        }
        public int InsertContactIntoSegment(ClsContact con, ClsSegment Seg)
        {
            return InsertContactIntoSegment(con.ContactId, Seg.SegmentID1);
        }
        public int DeleteContactFromSegment(int ContactId, int SegmentId)
        {
            int result;
            SqlParameter[] para = new SqlParameter[2];
            para[0] = new SqlParameter("@SegmentID", SqlDbType.Int); para[0].Value = SegmentId;
            para[1] = new SqlParameter("@ContactID", SqlDbType.Int); para[1].Value = ContactId;
            result = dal.ValueFromSP("DeleteContain", para);
            return result;
            //-- 0 : All right
            //--1 : Unknow error
            //-- 2 : non exist segment or contact
        }
        
        public DataTable SearchCompany(string val)
        {
            DataTable dt = new DataTable();
            SqlParameter[] para = new SqlParameter[1];
            para[0] = new SqlParameter("@val", SqlDbType.NVarChar, 250);para[0].Value = val;
            dt = dal.DataFromSP("SearchSegment", para);
            if (dt.Rows.Count == 0)
            {
                return null;
            }
            else
            {
                return dt;
            }
        }
        public void DeleteAllContactsFromSegment(int SegmentID)
        {
            SqlParameter[] para = new SqlParameter[1];
            para[0] = new SqlParameter("@SegmentID", SqlDbType.Int);para[0].Value = SegmentID;
            dal.ExecuteCommande("DeleteAllContactsSegment", para);
        }
    }
}
