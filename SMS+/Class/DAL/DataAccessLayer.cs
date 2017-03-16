using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;
using System.Windows.Forms;
using Bunifu.Framework;
using System.Configuration;
namespace SMS_
{
    class DataAccessLayer
    {
        public SqlConnection SqlConnection;
        //This constructor initialize sqlConnexion object
        public DataAccessLayer()
        {
            SqlConnection = new SqlConnection("Data Source=localhost;Initial Catalog=SMS+;Integrated Security=TRUE;");
            //SqlConnection = new SqlConnection(Properties.Settings.Default.SMSConnectionString);


        }
        //Method for open connection
        public void Connect()
        {
            if (SqlConnection.State!=ConnectionState.Open)
            {
                SqlConnection.Open();
            }
        }
        //Method for close connection
        public void Disconnect()
        {
            if (SqlConnection.State == ConnectionState.Open)
            {
                SqlConnection.Close();
            }
        }
        //Method to read data from database
        public DataTable DataFromSP(string Stored_Procedure,SqlParameter[] Parameters)
        {
            Connect();
            SqlCommand SqlCmd = new SqlCommand();
            SqlDataAdapter da = new SqlDataAdapter();
            SqlCmd.Connection = SqlConnection;
            SqlCmd.CommandType = CommandType.StoredProcedure;
            SqlCmd.CommandText = Stored_Procedure;
            if (Parameters!=null)
            {
                //Meth 1
                for (int i = 0; i < Parameters.Length; i++)
                {
                    SqlCmd.Parameters.Add(Parameters[i]);
                }
                //Meth 2
                //SqlCmd.Parameters.AddRange(Parameters);
            }
            da = new SqlDataAdapter(SqlCmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            Disconnect();
            return dt;
        }
        public int ValueFromSP(string Stored_Procedure, SqlParameter[] Parameters)
        {
            SqlCommand SqlCmd = new SqlCommand();
            Connect();
            SqlCmd.Connection = SqlConnection;
            SqlCmd.CommandType = CommandType.StoredProcedure;
            SqlCmd.CommandText = Stored_Procedure;
            if (Parameters != null)
            {
                
                for (int i = 0; i < Parameters.Length; i++)
                {
                    Parameters[i].Value=!string.IsNullOrEmpty(Parameters[i].Value.ToString()) ? Parameters[i].Value : (object)DBNull.Value;
                    SqlCmd.Parameters.Add(Parameters[i]);                    
                }
            }
            int res=(int)SqlCmd.ExecuteScalar();
            Disconnect();
            return res;
        }

        //Method to Insert , update , delete data from database
        public void ExecuteCommande(string Stored_Procedure, SqlParameter[] Parameters)
        {
            Connect();
            SqlCommand SqlCmd = new SqlCommand();
            SqlCmd.Connection = SqlConnection;
            SqlCmd.CommandType = CommandType.StoredProcedure;
            SqlCmd.CommandText = Stored_Procedure;
            if (Parameters != null)
            {
                SqlCmd.Parameters.AddRange(Parameters);
            }
            SqlCmd.ExecuteNonQuery();
            Disconnect();
        }

        

        public DataTable DataFromTable(String Table)
        {
            Connect();
            SqlDataAdapter da = new SqlDataAdapter();
            SqlCommand SqlCmd = new SqlCommand();
            SqlCmd.CommandText = "SELECT * FROM " + Table;
            SqlCmd.Connection = SqlConnection;
            da.SelectCommand = SqlCmd;
            DataTable dt= new DataTable();
            da.Fill(dt);
            Disconnect();
            return dt;
        }

        public DataTable DTFromCmd(String Command)
        {
            Connect();
            SqlCommand SqlCmd = new SqlCommand();
            SqlDataAdapter da = new SqlDataAdapter();
            SqlCmd.CommandText = Command;
            SqlCmd.Connection = SqlConnection;
            da.SelectCommand = SqlCmd;
            DataTable d = new DataTable();
            da.Fill(d);
            Disconnect();
            return d;
        }
        public void RemplirDataGrid(DataGridView dgv, String Table)
        {
            dgv.DataSource = DataFromTable(Table);
        }
        public void RemplirDataGrid(DataGridView dgv, DataTable DataTable)
        {
            dgv.DataSource = DataTable;
        }
        public void RemplirComboBox(ComboBox ComboBox, String ValueMember, String DisplayMember, DataTable DataTable)
        {
            ComboBox.DataSource = DataTable;
            ComboBox.ValueMember = ValueMember;
            ComboBox.DisplayMember = DisplayMember;
        }
        public void RemplirComboBox(ComboBox ComboBox, String ValueMember, String DisplayMember, String Table)
        {
            Connect();
            SqlCommand SqlCmd = new SqlCommand();
            SqlDataAdapter da = new SqlDataAdapter();
            SqlCmd = new SqlCommand();
            da = new SqlDataAdapter();
            SqlCmd.CommandText = "SELECT DISTINCT " + ValueMember + " , " + DisplayMember + " FROM " + Table;
            SqlCmd.Connection = SqlConnection;
            da.SelectCommand = SqlCmd;
            DataTable dt = new DataTable();
            da.Fill(dt);
            ComboBox.DataSource = dt;
            ComboBox.ValueMember = ValueMember;
            ComboBox.DisplayMember = DisplayMember;
            Disconnect();
        }
        
        
        SqlDataReader dr;
        public void RemplirComboBoxDR(ComboBox ComboBox, String ValueMember, String DisplayMember, String Table,String firstDisplay)
        {
            Connect();
            SqlCommand SqlCmd = new SqlCommand();
            SqlCmd.CommandText = "SELECT DISTINCT " + ValueMember + " , " + DisplayMember + " FROM " + Table;
            SqlCmd.Connection = SqlConnection;
            dr = SqlCmd.ExecuteReader();
            ComboBox.Items.Add(firstDisplay);
            ComboBox.SelectedIndex = 0;
            //ComboBox.SelectedIndex = 0;
            while (dr.Read())
            {
                ComboBox.Items.Add(dr[DisplayMember]);
                ComboBox.ValueMember = dr[ValueMember].ToString();
                ComboBox.DisplayMember = dr[DisplayMember].ToString();
            }
            dr.Close();
            Disconnect();
            
        }
        
        public void RemplirFormFromDgv(DataGridView dgv, Panel panel)
        {
            foreach (Control c in panel.Controls)
            {
                if (c.GetType() == typeof(TextBox) || c.GetType() == typeof(DateTimePicker))
                {
                    c.Text = dgv.CurrentRow.Cells[c.Name.Substring(3)].Value.ToString();
                }
            }
        }
        public DataTable SearchinTable(String TableName,String Column,String Value)
        {
            
            SqlCommand SqlCmd = new SqlCommand();
            SqlDataAdapter da = new SqlDataAdapter();
            SqlCmd = new SqlCommand();
            da = new SqlDataAdapter();
            
            SqlCmd.CommandText = "SELECT DISTINCT *  FROM " + TableName + " Where [" + Column + "] = '" + Value+"'";
            //MessageBox.Show(SqlCmd.CommandText);
            SqlCmd.Connection = SqlConnection;
            da.SelectCommand = SqlCmd;
            Connect();
            DataTable dt = new DataTable();
            da.Fill(dt);
            Disconnect();
            return dt;
        }
        public DataTable SearchinTable(String TableName, String Column, int Value)
        {

            SqlCommand SqlCmd = new SqlCommand();
            SqlDataAdapter da = new SqlDataAdapter();
            SqlCmd = new SqlCommand();
            da = new SqlDataAdapter();

            SqlCmd.CommandText = "SELECT DISTINCT *  FROM " + TableName + " Where [" + Column + "] = " + Value;
            //MessageBox.Show(SqlCmd.CommandText);
            SqlCmd.Connection = SqlConnection;
            da.SelectCommand = SqlCmd;
            Connect();
            DataTable dt = new DataTable();
            da.Fill(dt);
            Disconnect();
            return dt;
        }
    }
}
