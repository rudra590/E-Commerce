using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Addmin_YearReport : System.Web.UI.Page
{
    SqlConnection con;
    SqlCommand cmd;
    DataSet ds;
    SqlDataAdapter da;
    void mycon()
    {
        con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=|DataDirectory|\EcomerceDataBase.mdf;Integrated Security=True");
        con.Open();
    }

     void YearDrop()
    {
        mycon();
        cmd = new SqlCommand("select DISTINCT YEAR(EntryDate) as YearValue from OrderTbl  order by YearValue Desc", con);
        da = new SqlDataAdapter(cmd);
        ds = new DataSet();
        da.Fill(ds);
        if (ds.Tables[0].Rows.Count>0)
        {
             DropdownReportYear.Items.Insert(0, new ListItem("-- Select Year --", ""));
               string YearValue = "";
            int count = ds.Tables[0].Rows.Count;
            for (int i = 0; i < count; i++)
            {
                YearValue = ds.Tables[0].Rows[i]["YearValue"].ToString();
                DropdownReportYear.Items.Add(YearValue);

            }
        }

        con.Close();
    }
     void YearFill()
     {
         mycon();
         cmd = new SqlCommand ("select ot.*,rt.Name from OrderTbl as ot inner join RegTbl as rt on ot.Userid=rt.UserId where YEAR(ot.EntryDate)=YEAR(@EntryDate)",con);
         cmd.Parameters.AddWithValue("@EntryDate", DropdownReportYear.Text);
         da = new SqlDataAdapter(cmd);
         ds = new DataSet();
         da.Fill(ds);
         YearReport.DataSource = ds;
         YearReport.DataBind();
         con.Close();
         cmd.Dispose();
         con.Dispose();
        

     }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            YearDrop();
            
        }
    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        YearFill();
     
    }
}