using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Addmin_ProductImageList : System.Web.UI.Page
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
    //void fillGrid()
    //{
    //    mycon();
    //    cmd = new SqlCommand("select * from ProductPhotoTbl", con);
    //    da = new SqlDataAdapter(cmd);
    //    ds = new DataSet();
    //    da.Fill(ds);
    //    Gridviesphoto.DataSource = ds;
    //    Gridviesphoto.DataBind();
    //    con.Close();

    //}

    protected void Page_Load(object sender, EventArgs e)
    {
        //if (!IsPostBack)
        //{
        //    fillGrid();
            
        //}
    }
    protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        //if (e.CommandName == "photodelete")
        //{
        //    string newphoto = e.CommandArgument.ToString();

        //    mycon();
        //    cmd = new SqlCommand("Delete from ProductPhotoTbl where ProductPhotoId=@ProductPhotoId", con);
        //    cmd.Parameters.AddWithValue("@ProductPhotoId", newphoto);
        //    cmd.ExecuteNonQuery();
        //    fillGrid();

        //    con.Close();

        //    Response.Write("<script>alert('Your Data SuccessFully Delete')</script>");
        //}
    }
}