using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Addmin_AreaList : System.Web.UI.Page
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
        cmd = new SqlCommand("select ae.*,st.State,ct.CityName from AreaTbl as ae inner join StateTbl as st on ae.StateId=st.StateId inner join CityTbl as ct on ae.CityId=ct.CityId", con);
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
        string AreaId = e.CommandArgument.ToString();
        mycon();
        cmd = new SqlCommand("Delete from AreaTbl where AreaId=@Aid", con);
        cmd.Parameters.AddWithValue("@Aid", AreaId);
        cmd.ExecuteNonQuery();

        con.Close();
        fillGrid();
        Response.Write("<script>alert('Your Area Data SuccessFully Delete')</script>");
    }
}