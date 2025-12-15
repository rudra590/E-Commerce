using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Addmin_SpecitionList : System.Web.UI.Page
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
    void fillGridAdd()
    {
        mycon();
        cmd = new SqlCommand("select * from SpecifitaionTbl", con);
        da = new SqlDataAdapter(cmd);
        ds = new DataSet();
        da.Fill(ds);
        GridCategory.DataSource = ds;
        GridCategory.DataBind();
        con.Close();

    }
    protected void Page_Load(object sender, EventArgs e)
    {

        fillGridAdd();
    }
  
    protected void GridCategory_RowCommand1(object sender, GridViewCommandEventArgs e)
    {
        string Spe = e.CommandArgument.ToString();
        mycon();
        cmd = new SqlCommand("Delete from SpecifitaionTbl where SpecificationId=@SpecificationId", con);
        cmd.Parameters.AddWithValue("@SpecificationId", Spe);
        cmd.ExecuteNonQuery();

        con.Close();

        Response.Write("<script>alert('Your Data SuccessFully Delete')</script>");
    }
}