using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Addmin_SubCategoryType : System.Web.UI.Page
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
    void subcategoryFilled()
    {
        mycon();
        cmd = new SqlCommand("select *  from CategoryTbl ", con);
        da = new SqlDataAdapter(cmd);
        ds = new DataSet();
        da.Fill(ds);
        CategoryId.DataSource = ds;
        CategoryId.DataTextField = "Category";
        CategoryId.DataValueField = "CategoryId";

        CategoryId.DataBind();


        con.Close();
        CategoryId.Items.Insert(0, "-------Select Category-------");
        CategoryId.Items[0].Value = "";
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        Image1.Visible = false;
        if (!IsPostBack)
        {
            subcategoryFilled();
            if (Request.QueryString["SubCategoryId"] != null)
            {
                LinkSave.Text = "Update";
                mycon();
                cmd = new SqlCommand("select * from  SubCategoryTbl where SubCategoryId=@id", con);
                cmd.Parameters.AddWithValue("@id", Request.QueryString["SubCategoryId"].ToString());
                da = new SqlDataAdapter(cmd);
                ds = new DataSet();
                da.Fill(ds);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    TextSubCategory.Text = ds.Tables[0].Rows[0]["SubCategory"].ToString();
                    Image1.ImageUrl = ds.Tables[0].Rows[0]["icon"].ToString();
                    TextStatus.Text = ds.Tables[0].Rows[0]["Status"].ToString();

                }
                Image1.Visible = true;
                con.Close();
            }

        }
    }

    protected void LinkSave_Click1(object sender, EventArgs e)
    {
        string id = "0";
        if (Request.QueryString["SubCategoryId"] != null)
        {
            id = Request.QueryString["SubCategoryId"].ToString();

        }
        // same name does not fill--------------------------------------------------------------------------------
        mycon();
        cmd = new SqlCommand("select * from SubCategoryTbl where SubCategory=@SubCategory and SubCategoryId!=@SubCategoryId", con);
        cmd.Parameters.AddWithValue("@SubCategoryId", id);
        cmd.Parameters.AddWithValue("@SubCategory", TextSubCategory.Text);
        da = new SqlDataAdapter(cmd);
        ds = new DataSet();
        da.Fill(ds);
        if (ds.Tables[0].Rows.Count > 0)
        {
            Response.Write("<script>alert('data is allready exiext')</script>");
            con.Close();
            TextSubCategory.Text = "";
            TextStatus.SelectedIndex = 0;
        }

        else
        {


            // update querry
            if (Request.QueryString["SubCategoryId"] != null)
            {
                string path = "";
                mycon();
                cmd = new SqlCommand("update SubCategoryTbl set SubCategory=@subCat,icon=@icon,Status=@Status where SubCategoryId=@SubCategoryId", con);
                cmd.Parameters.AddWithValue("SubCategoryId", Request.QueryString["SubCategoryId"].ToString());
                cmd.Parameters.AddWithValue("@subCat", TextSubCategory.Text);
                if (FileUpload1.HasFile)
                {
                    FileUpload1.SaveAs(Server.MapPath("~/img/" + FileUpload1.FileName));
                    path = "~/img/" + FileUpload1.FileName;
                }
                cmd.Parameters.AddWithValue("@icon", path);
                cmd.Parameters.AddWithValue("@Status", TextStatus.Text);
                cmd.ExecuteNonQuery();
                con.Close();
                Response.Write("<script>alert('SuccessFully update SubCategoryList')</script>");

                CategoryId.Text = "";
                TextSubCategory.Text = "";
                TextStatus.SelectedIndex = 0;
            }




            // Insert Subcategory Values
            else
            {

                string path = "";
                mycon();
                cmd = new SqlCommand("Insert into SubCategoryTbl values(@cat,@subCat,@icon,@Status,@entd)", con);
                cmd.Parameters.AddWithValue("@cat", CategoryId.Text);
                cmd.Parameters.AddWithValue("@subCat", TextSubCategory.Text);
                if (FileUpload1.HasFile)
                {
                    FileUpload1.SaveAs(Server.MapPath("~/img/" + FileUpload1.FileName));
                    path = "~/img/" + FileUpload1.FileName;
                }
                cmd.Parameters.AddWithValue("@icon", path);
                cmd.Parameters.AddWithValue("@Status", TextStatus.Text);
                cmd.Parameters.AddWithValue("@entd", System.DateTime.Now);
                cmd.ExecuteNonQuery();
                con.Close();
                Response.Write("<script>alert('SuccessFully Add in SubCategoryList')</script>");
                CategoryId.Text = "";
                TextSubCategory.Text = "";
                TextStatus.SelectedIndex = 0;
            }
        }


    }
}