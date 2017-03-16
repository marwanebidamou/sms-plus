using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ns1;
using System.Windows.Forms;
using System.Data;
using System.Data.SqlClient;

namespace SMS_
{
    class Frm
    {
        public static void CleanForm(Panel p)
        {
            foreach (Control c in p.Controls)
            {
                if (c is BunifuMetroTextbox || c is TextBox || c is BunifuMaterialTextbox || c is BunifuTextbox)
                {
                    c.ResetText();
                }
                if (c is Panel)
                {
                    CleanForm((Panel)c);
                }
                if (c is BunifuDatepicker)
                {
                    ((BunifuDatepicker)c).Value = new DateTime(1990, 1, 1);
                }

                
            }
        }
        public static bool isEmpty(params Control[] controls)
        {
            foreach (Control c in controls)
            {
                if (c.Text == "")
                {
                    return true;
                }
            }           
            return false;
        }
        public static DataRow rechInDataTable(DataTable dt, string champ, string val)
        {
            foreach (DataRow dr in dt.Rows)
            {
                if (dr[champ].ToString() == val)
                {
                    return dr;
                }
            }
            return null;
        }
        public static bool FindValueInDGV(DataGridView dgv, string column, string value)
        {
            for (int i = 0; i < dgv.RowCount; i++)
            {
                if (dgv.Rows[i].Cells[column].Value.ToString() == value)
                {
                    return true;
                }
            }
            return false;
        }
    }
}
