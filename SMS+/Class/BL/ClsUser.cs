using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
namespace SMS_
{
    class ClsUser
    {
        DataAccessLayer dal = new DataAccessLayer();

        private int UserId;
        private String UserFName;
        private String UserLName;
        private String UserLogin;
        private String UserPassword;
        private bool Admin;
        private bool Active;

        public int UserID
        {
            get
            {
                return UserId;
            }            
        }

        public ClsUser()
        { }
        public ClsUser(int UserId,String UserFName, String UserLName, String UserLogin,
            String UserPassword, bool Admin, bool Active)
        {
            this.UserId = UserId;
            this.UserLName = UserLName;
            this.UserFName = UserFName;
            this.UserLogin = UserLogin;
            this.UserPassword = UserPassword;
            this.Admin = Admin;
            this.Active = Active;
        }
        public ClsUser( String UserFName, String UserLName, String UserLogin,
            String UserPassword, bool Admin, bool Active)
        {
            this.UserLName = UserLName;
            this.UserFName = UserFName;
            this.UserLogin = UserLogin;
            this.UserPassword = UserPassword;
            this.Admin = Admin;
            this.Active = Active;
        }
        public ClsUser( String UserFName, String UserLName, String UserLogin,
            String UserPassword)
        {
            this.UserLName = UserLName;
            this.UserFName = UserFName;
            this.UserLogin = UserLogin;
            this.UserPassword = UserPassword;
            this.Admin = false;
            this.Active = true;
        }
        public ClsUser(int UserId, String UserFName, String UserLName, String UserLogin, bool Admin, bool Active)
        {
            this.UserId = UserId;
            this.UserLName = UserLName;
            this.UserFName = UserFName;
            this.UserLogin = UserLogin;
            this.Admin = Admin;
            this.Active = Active;
        }
        public int AddUser(ClsUser user)
        {
            int result;
            SqlParameter[] para = new SqlParameter[6];
            para[0] = new SqlParameter("@UserFName", SqlDbType.NVarChar, 500); para[0].Value = user.UserFName;
            para[1] = new SqlParameter("@UserLName", SqlDbType.NVarChar, 500); para[1].Value = user.UserLName;
            para[2] = new SqlParameter("@UserLogin", SqlDbType.NVarChar, 200); para[2].Value = user.UserLogin;
            para[3] = new SqlParameter("@UserPassword", SqlDbType.NVarChar, 50); para[3].Value = user.UserPassword;
            para[4] = new SqlParameter("@Admin", SqlDbType.Bit); para[4].Value = user.Admin;
            para[5] = new SqlParameter("@Active", SqlDbType.Bit); para[5].Value = user.Active;
            result = dal.ValueFromSP("AddUser", para);
            return result;
            //0 : All right
            //1 : : Username Already in database
            //2 : Unknow error
        }
        public int AddUser()
        {
            int result;
            SqlParameter[] para = new SqlParameter[6];
            para[0] = new SqlParameter("@UserFName", SqlDbType.NVarChar, 500); para[0].Value = this.UserFName;
            para[1] = new SqlParameter("@UserLName", SqlDbType.NVarChar, 500); para[1].Value = this.UserLName;
            para[2] = new SqlParameter("@UserLogin", SqlDbType.NVarChar, 200); para[2].Value = this.UserLogin;
            para[3] = new SqlParameter("@UserPassword", SqlDbType.NVarChar, 50); para[3].Value = this.UserPassword;
            para[4] = new SqlParameter("@Admin", SqlDbType.Bit); para[4].Value = this.Admin;
            para[5] = new SqlParameter("@Active", SqlDbType.Bit); para[5].Value = this.Active;
            result = dal.ValueFromSP("AddUser", para);
            return result;
            //0 : All right
            //1 : : Username Already in database
            //2 : Unknow error
        }
        public int DeleteUser(int Id)
        {
            int result;
            SqlParameter[] para = new SqlParameter[1];
            para[0] = new SqlParameter("@UserId", SqlDbType.Int); para[0].Value = Id;
            result = dal.ValueFromSP("DeleteUser", para);
            return result;
            //0 : All right
            //1 : Unknow error
        }
        public int DeleteUser()
        {
            return DeleteUser(this.UserId);
            //0 : All right
            //1 : Unknow error
        }
        public int DeleteUser(ClsUser user)
        {
            return DeleteUser(user.UserId);
            //0 : All right
            //1 : Unknow error
        }

        public int UpdateUser(ClsUser user)
        {
            int result;
            SqlParameter[] para = new SqlParameter[7];
            para[0] = new SqlParameter("@UserId", SqlDbType.Int); para[0].Value = user.UserId;
            para[1] = new SqlParameter("@UserFName", SqlDbType.NVarChar, 500); para[1].Value = user.UserFName;
            para[2] = new SqlParameter("@UserLName", SqlDbType.NVarChar, 500); para[2].Value = user.UserLName;
            para[3] = new SqlParameter("@UserLogin", SqlDbType.NVarChar, 200); para[3].Value = user.UserLogin;
            para[4] = new SqlParameter("@UserPassword", SqlDbType.NVarChar, 50); para[4].Value = user.UserPassword;
            para[5] = new SqlParameter("@Admin", SqlDbType.Bit); para[5].Value = user.Active;
            para[6] = new SqlParameter("@Active", SqlDbType.Bit); para[6].Value = user.Active;
            result = dal.ValueFromSP("UpdateUser", para);
            return result;
            //-- 0 : All right
            //-- 1 : Unknow error
        }

        public ClsUser GetUserById(int id)
        {
            DataTable dt = new DataTable();
            dt = dal.SearchinTable("V_User", "User ID", id.ToString());
            if (dt.Rows.Count == 0)
            {
                return null;
            }
            else
            {
                ClsUser user = new ClsUser(int.Parse(dt.Rows[0][0].ToString()), dt.Rows[0][1].ToString(), dt.Rows[0][2].ToString(), dt.Rows[0][3].ToString(),
                    dt.Rows[0][4].ToString(), bool.Parse(dt.Rows[0][5].ToString()), bool.Parse(dt.Rows[0][6].ToString()));
                return user;
            }
        }
        public ClsUser GetUserByLogin(String login)
        {
            DataTable dt = new DataTable();
            dt = dal.SearchinTable("V_User", "Login", login);
            if (dt.Rows.Count == 0)
            {
                return null;
            }
            else
            {
                ClsUser user = new ClsUser(int.Parse(dt.Rows[0][0].ToString()), dt.Rows[0][1].ToString(), dt.Rows[0][2].ToString(), dt.Rows[0][3].ToString(),
                    bool.Parse(dt.Rows[0][4].ToString()), bool.Parse(dt.Rows[0][5].ToString()));
                return user;
            }
        }
        public DataTable getAllUsers()
        {
            DataTable dt = new DataTable();
            dt = dal.DataFromSP("GetAllUsers", null);
            return dt;
        }
        public int login(String userName,String Password)
        {
            int result;
            SqlParameter[] para = new SqlParameter[2];
            para[0] = new SqlParameter("@UserLogin", SqlDbType.NVarChar, 200); para[0].Value = userName;
            para[1] = new SqlParameter("@UserPassword",SqlDbType.NVarChar,50); para[1].Value = Password;            
            result = dal.ValueFromSP("UserLogin", para);
            return result;
            //Return -2     -- Invalid login
            //Return -1     -- Incorrect password
            //Return 0      -- not active
            //Return 1      -- active & admin so All right
            //Return 2      -- active & not admin so No Problem
        }
        public bool isActive()
        {
            return this.Active;
        }
        public bool isAdmin()
        {
            return this.Admin;
        }
    }
}
