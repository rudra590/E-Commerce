using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Addmin_ProductList : System.Web.UI.Page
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
        cmd = new SqlCommand("select pt.*,ct.Category,st.SubCategory,tt.ThirdCategory,bt.Brand from ProductTbl AS pt inner join CategoryTbl as ct on pt.CategoryId=ct.CategoryId inner join SubCategoryTbl as st on pt.SubCategoryId=st.SubCategoryId inner join ThirdCategoryTbl as tt on pt.ThirdCategoryId=tt.ThirdCategoryId inner join BrandTbl as bt on  pt.BrandId=bt.BrandId", con);
        da = new SqlDataAdapter(cmd);
        ds = new DataSet();
        da.Fill(ds);
        GridCategory.DataSource = ds;
        GridCategory.DataBind();
        con.Close();

    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            fillGrid();
        }

    }


    protected void GridCategory_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        string productId = e.CommandArgument.ToString();
        mycon();
        cmd = new SqlCommand("Delete from ProductTbl where ProductId=@ProductId", con);
        cmd.Parameters.AddWithValue("@ProductId", productId);
        cmd.ExecuteNonQuery();

        con.Close();
        fillGrid();
        Response.Write("<script>alert('Your Data SuccessFully Delete')</script>");
    }
}