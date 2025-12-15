using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Addmin_ThirdCategoryType : System.Web.UI.Page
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
    void categoryFilled()
    {
        mycon();
        cmd = new SqlCommand("select * from CategoryTbl",con);
        da = new SqlDataAdapter(cmd);
        ds = new DataSet();
        da.Fill(ds);
        categorydrop.DataSource = ds;
        categorydrop.DataTextField = "Category";
        categorydrop.DataValueField = "CategoryId";
        categorydrop.DataBind();

        con.Close();
        categorydrop.Items.Insert(0, "-------Select Category-------");
        categorydrop.Items[0].Value = "0";
    }
    void subcategoryFilled()
    {
        
        mycon();
        cmd = new SqlCommand("select * from SubCategoryTbl  where CategoryId=@CatId", con);
        cmd.Parameters.AddWithValue("@CatId", categorydrop.Text);
        da = new SqlDataAdapter(cmd);
        ds = new DataSet();
        da.Fill(ds);
        SubCategorydrop.DataSource = ds;
        SubCategorydrop.DataTextField = "SubCategory";
        SubCategorydrop.DataValueField = "SubCategoryId";
        SubCategorydrop.DataBind();
        con.Close();
        SubCategorydrop.Items.Insert(0, "-------Select Category-------");
        SubCategorydrop.Items[0].Value = "0";
    }
    protected void Page_Load(object sender, EventArgs e)
    {
    
        if (!IsPostBack)
        {
            categoryFilled();
            if (Request.QueryString["ThirdCategoryId"]!=null)
            {
                LinkSave.Text = "update";
                mycon();
                cmd = new SqlCommand("select * from ThirdCategoryTbl where ThirdCategoryId=@id", con);
                cmd.Parameters.AddWithValue("@id", Request.QueryString["ThirdCategoryId"].ToString());
                da = new SqlDataAdapter(cmd);
                ds = new DataSet();
                da.Fill(ds);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    categorydrop.Text = ds.Tables[0].Rows[0]["CategoryId"].ToString();
                    SubCategorydrop.Text = ds.Tables[0].Rows[0]["SubCategoryId"].ToString();

                    TextThirdCategory.Text = ds.Tables[0].Rows[0]["ThirdCategory"].ToString();
                    TextDropStatus.Text = ds.Tables[0].Rows[0]["Status"].ToString();
                    subcategoryFilled();

                }
                con.Close();
            }
        }
    }

    protected void LinkSave_Click(object sender, EventArgs e)
    {
        string id = "0";

        if (Request.QueryString["ThirdCategoryId"] != null)
        {
            id = Request.QueryString["ThirdCategoryId"].ToString();
        }
        mycon();
        cmd = new SqlCommand("select * from ThirdCategoryTbl where ThirdCategory=@ThirdCat and ThirdCategoryId!=@ThirdCategoryId ", con);
        cmd.Parameters.AddWithValue("ThirdCat", TextThirdCategory.Text);
        cmd.Parameters.AddWithValue("ThirdCategoryId", id);
        da = new SqlDataAdapter(cmd);
        ds = new DataSet();
        da.Fill(ds);
        if (ds.Tables[0].Rows.Count > 0)
        {
            Response.Write("<script>alert('data is allready exiext')</script>");
            con.Close();
        }
        else
	{

        if (Request.QueryString["ThirdCategoryId"]!=null)
        {
            mycon();
            cmd = new SqlCommand("update ThirdCategoryTbl set CategoryId=@cat,SubCategoryId=@SubCat,Status=@status where ThirdCategoryId=@ThirdCategoryId ", con);
            cmd.Parameters.AddWithValue("@cat", categorydrop.Text);
            cmd.Parameters.AddWithValue("@SubCat", SubCategorydrop.Text);
            cmd.Parameters.AddWithValue("@ThirdCat", TextThirdCategory.Text);
            cmd.Parameters.AddWithValue("@status", TextDropStatus.Text);
            cmd.Parameters.AddWithValue("@ThirdCategoryId", Request.QueryString["ThirdCategoryId"].ToString());

            cmd.ExecuteNonQuery();

            con.Close();
            Response.Write("<script>alert('SuccessFully update SubCategoryList')</script>");

        }

        else
        {

        mycon();
        cmd = new SqlCommand("Insert into ThirdCategoryTbl values(@catId,@SubCategoryId,@ThirdCategory,@Status,@EntryDate)", con);
        cmd.Parameters.AddWithValue("@catId", categorydrop.Text);
        cmd.Parameters.AddWithValue("@SubCategoryId", SubCategorydrop.Text);
        cmd.Parameters.AddWithValue("@ThirdCategory", TextThirdCategory.Text);
        cmd.Parameters.AddWithValue("@Status", TextDropStatus.Text);
        cmd.Parameters.AddWithValue("@EntryDate", System.DateTime.Now);
        cmd.ExecuteNonQuery();
         
        con.Close();
        Response.Write("<script>alert('SuccessFully Add in ThirdCategory')</script>");
        }
	}


    }
    protected void categorydrop_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (categorydrop.SelectedIndex>0)
        {
            subcategoryFilled();

        }

    }
}