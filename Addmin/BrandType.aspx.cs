using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Addmin_BrandType : System.Web.UI.Page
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
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Request.QueryString["BrandId"]!=null)
            {
                mycon();
                LinkSave.Text = "update";
                cmd = new SqlCommand("select * from BrandTbl where BrandId=@id", con);
                cmd.Parameters.AddWithValue("@id", Request.QueryString["BrandId"].ToString());
                da = new SqlDataAdapter(cmd);
                ds = new DataSet();
                da.Fill(ds);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    TextBrand.Text = ds.Tables[0].Rows[0]["Brand"].ToString();
                    TextDropStatus.Text = ds.Tables[0].Rows[0]["Status"].ToString();


                }
                con.Close();
            }
        }
    }
    protected void LinkSave_Click(object sender, EventArgs e)
    {
        
        string id = "0";
        if (Request.QueryString["BrandId"]!=null)
        {
            id = Request.QueryString["BrandId"].ToString();

        }
        mycon();
        cmd = new SqlCommand("select * from BrandTbl where Brand=@Brand and BrandId != @BrandId", con);
        cmd.Parameters.AddWithValue("@BrandId", id);
        cmd.Parameters.AddWithValue("@Brand", TextBrand.Text);
        da = new SqlDataAdapter(cmd);
        ds = new DataSet();
        da.Fill(ds);
        if (ds.Tables[0].Rows.Count > 0)
        {
            Response.Write("<script>alert('data is allready exiext')</script>");
            con.Close();
            TextBrand.Text = "";
            TextDropStatus.SelectedIndex = 0;
        }
       
        else
	{

        // update querry ----------------------------------------------------------------------------------------------------
        if (Request.QueryString["BrandId"]!= null)
        {
        mycon();
        cmd = new SqlCommand ("update BrandTbL set Brand=@bname,Status=@bstatus where BrandId=@BrandId", con);
        cmd.Parameters.AddWithValue("@BrandId", Request.QueryString["BrandId"].ToString());
        cmd.Parameters.AddWithValue("@bname", TextBrand.Text);
        
        cmd.Parameters.AddWithValue("@bstatus", TextDropStatus.Text);
        cmd.ExecuteNonQuery();
        con.Close();
        Response.Write("<script>alert('SuccessFully update CategoryList')</script>");
        TextBrand.Text = "";
        TextDropStatus.SelectedIndex = 0;
        }

        
            // brand insert querry----------------------------------------------------------------------------------------------------------
        else
        {

            
        mycon();
        cmd = new SqlCommand("Insert into BrandTbl values (@bname,@bstatus,@bentd)",con);
        cmd.Parameters.AddWithValue("@bname", TextBrand.Text);
       

        cmd.Parameters.AddWithValue("@bstatus", TextDropStatus.Text);
        cmd.Parameters.AddWithValue("@bentd", System.DateTime.Now);
        cmd.ExecuteNonQuery();

        Response.Write("<script>alert('SuccessFully Add in BrandType')</script>");

        con.Close();
        TextBrand.Text = "";
        TextDropStatus.SelectedIndex = 0;

        }

	}


    }
}