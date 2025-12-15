using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Addmin_SpecificationOptionList : System.Web.UI.Page
{
    SqlConnection con;
    SqlCommand cmd;
    SqlDataAdapter da;
    DataSet ds;
    void mycon()
    {
        con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=|DataDirectory|\EcomerceDataBase.mdf;Integrated Security=True");
        con.Open();
    }
    void fillGrid()
    {
        mycon();
        cmd = new SqlCommand("select opt.*,st.SpecificationName from SpecifitaionOptionTbl as opt inner join SpecifitaionTbl as st on opt.SpecificationId=st.SpecificationId", con);
        da = new SqlDataAdapter(cmd);
        ds = new DataSet();
        da.Fill(ds);
        GridCategory.DataSource = ds;
        GridCategory.DataBind();
        con.Close();

    }
    protected void Page_Load(object sender, EventArgs e)
    {
        fillGrid();
    }
    protected void GridCategory_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        string SpeOpt = e.CommandArgument.ToString();
        mycon();
        cmd = new SqlCommand("Delete from SpecifitaionOptionTbl where SpecificationoptId=@SpecificationoptId", con);
        cmd.Parameters.AddWithValue("@SpecificationoptId", SpeOpt);
        cmd.ExecuteNonQuery();

        con.Close();
        fillGrid();
        Response.Write("<script>alert('Your Data SuccessFully Delete')</script>");
    }
}