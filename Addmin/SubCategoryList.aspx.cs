using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Addmin_SubCategoryList : System.Web.UI.Page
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
        cmd = new SqlCommand("select sct.*,cct.Category from SubCategoryTbl as sct inner join CategoryTbl as cct on sct.CategoryId=cct.CategoryId", con);
        da = new SqlDataAdapter(cmd);
        ds = new DataSet();
        da.Fill(ds);
        GridSubCategory.DataSource = ds;
        GridSubCategory.DataBind();
        con.Close();
      
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        fillGrid();
    }
    protected void GridSubCategory_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        string subcatagoryid = e.CommandArgument.ToString();
        mycon();
        cmd = new SqlCommand("Delete from SubCategoryTbl where SubCategoryId=@SubCategoryId", con);
        cmd.Parameters.AddWithValue("@SubCategoryId", subcatagoryid);
        cmd.ExecuteNonQuery();

        con.Close();
        fillGrid();
        Response.Write("<script>alert('Your Data SuccessFully Delete')</script>");
    }
}