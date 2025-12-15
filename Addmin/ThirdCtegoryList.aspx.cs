using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Addmin_ThirdCtegoryList : System.Web.UI.Page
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
    void fillGrid()
    {
        mycon();
        cmd = new SqlCommand("select Tct.*,ct.Category,sct.SubCategory from ThirdCategoryTbl as Tct inner join CategoryTbl as ct on Tct.CategoryId=ct.CategoryId inner join SubCategoryTbl as sct on Tct.SubCategoryId=sct.SubCategoryId", con);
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
        string id = e.CommandArgument.ToString();
        mycon();
        cmd = new SqlCommand("Delete from ThirdCategoryTbl where ThirdCategoryId=@ThirdCategoryId", con);
        cmd.Parameters.AddWithValue("@ThirdCategoryId", id);
        cmd.ExecuteNonQuery();

        con.Close();
        fillGrid();

        Response.Write("<script>alert('Your Data SuccessFully Delete')</script>");

    }
}