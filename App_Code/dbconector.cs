using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
/// <summary>
/// Summary description for dbconector
/// </summary>
/// 

namespace Database.Connection
{


    public class dbconector : IDisposable
    {
        private SqlConnection con;
        private SqlCommand cmd;
        private SqlDataAdapter da;
        private DataTable dt;

        private void MyCon()
        {
            con = new SqlConnection(ConfigurationManager.ConnectionStrings["dbcon"].ToString());
            con.Open();
        }
        public dbconector()
        {
            MyCon();
        }


      public  Dictionary<string, object> SelectList(string SQLQuery, Dictionary<string, object> InParameter = null)
        {
            try
            {
                cmd = new SqlCommand(SQLQuery, con);
                if (InParameter != null)
                {
                    foreach (var item in InParameter)
                    {
                        cmd.Parameters.AddWithValue(item.Key, item.Value);
                    }
                }
                da = new SqlDataAdapter(cmd);
                dt = new DataTable();
                da.Fill(dt);
                return new Dictionary<string, object>() { 
                    {"Data" , dt }
                };
            }
            catch (Exception Ex)
            {
                return new Dictionary<string, object>(){
                    {"Error", Ex.ToString()}
                };
            }
        }


      public Dictionary<string, object> ExecuteQuery(string SQLQuery, Dictionary<string, object> InParameter = null)
      {
          try
          {
              cmd = new SqlCommand(SQLQuery, con);
              if (InParameter != null)
              {
                  foreach (var item in InParameter)
                  {
                      cmd.Parameters.AddWithValue(item.Key, item.Value);
                  }
              }

              if (con.State != ConnectionState.Open)
                  con.Open();

              int rowsAffected = cmd.ExecuteNonQuery();

              con.Close();

              return new Dictionary<string, object>()
        {
            {"Success", true},
            {"RowsAffected", rowsAffected}
        };
          }
          catch (Exception ex)
          {
              if (con.State == ConnectionState.Open)
                  con.Close();

              return new Dictionary<string, object>()
        {
            {"Success", false},
            {"Error", ex.ToString()}
        };
          }
      }
  public bool CheckLogin(string email, string password, out DataRow userData)
        {
            userData = null;

            var result = SelectList("SELECT * FROM RegTbl WHERE Email=@em AND Paword=@pas",
                new Dictionary<string, object>()
                {
                    {"@em", email },
                    {"@pas", password }
                });

            if (result.ContainsKey("Data"))
            {
                DataTable dt = (DataTable)result["Data"];
                if (dt.Rows.Count > 0)
                {
                    userData = dt.Rows[0]; // return first matched row
                    return true;           // login successful
                }
            }

            return false; // login failed
        }

        public void Dispose()
        {
            if (con != null)
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
                con.Dispose();
            }
            if (da != null)
            {
                da.Dispose();
            }
            if (dt != null)
            {
                dt.Dispose();
            }
            if (cmd != null)
            {
                cmd.Dispose();
            }
            GC.SuppressFinalize(this);
        }
    }
}


 