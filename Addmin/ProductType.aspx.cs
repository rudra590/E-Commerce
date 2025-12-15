using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Addmin_ProductType : System.Web.UI.Page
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
    //    void fillgrid()
    //{
    //    mycon();
    //    cmd = new SqlCommand("select * from AddSpeTbl", con);
    //    da = new SqlDataAdapter(cmd);
    //    ds = new DataSet();
    //    da.Fill(ds);
    //    GidcategoryAdd.DataSource = ds;
    //    GidcategoryAdd.DataBind();
    //    con.Close();
    //}
    void fillgridspe()
    {
    

            mycon();
            //cmd = new SqlCommand("select at.*,pt.Name,st.SpecificationName,stt.SpecificationOptType from AddSpeTbl as at left join ProductTbl as pt on at.proid=pt.ProductId left join SpecifitaionTbl as st on at.SpecificationId=st.SpecificationId inner join SpecifitaionOptionTbl as stt on at.SpecificationoptId=stt.SpecificationoptId where proid=@pid ", con);
            //cmd.Parameters.AddWithValue("@pid", Request.QueryString["ProductId"].ToString());
            cmd = new SqlCommand("select at.*,pt.Name,st.SpecificationName,stt.SpecificationOptType from AddSpeTbl as at left join ProductTbl as pt on at.proid=pt.ProductId left join SpecifitaionTbl as st on at.SpecificationId=st.SpecificationId left join SpecifitaionOptionTbl as stt on at.SpecificationoptId=stt.SpecificationoptId where proid=@pid", con);
            cmd.Parameters.AddWithValue("@pid", Request.QueryString["ProductId"].ToString());
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            Gridspe.DataSource = ds;
            Gridspe.DataBind();
            con.Close();
        
    }
    void phtotgrid()
    {
        mycon();
        cmd = new SqlCommand("select pt.*,ptt.Name from ProductPhotoTbl as pt inner join ProductTbl as ptt on pt.proid=ptt.ProductId where proid=@pid", con);
        cmd.Parameters.AddWithValue("@pid", Request.QueryString["ProductId"].ToString());
        da = new SqlDataAdapter(cmd);
        ds = new DataSet();
        da.Fill(ds);
        Gridviesphoto.DataSource = ds;
        Gridviesphoto.DataBind();
        con.Close();
        con.Close();

    }
    void CategoryFillGrid()
    {
        mycon();
        cmd = new SqlCommand("select * from  CategoryTbl ", con);
        da = new SqlDataAdapter(cmd);
        ds = new DataSet();
        da.Fill(ds);
        DropDownCat.DataSource = ds;
        DropDownCat.DataTextField = "Category";
        DropDownCat.DataValueField = "CategoryId";
        DropDownCat.DataBind();

        con.Close();
        DropDownCat.Items.Insert(0, "-------Select Category-------");
        DropDownCat.Items[0].Value = "";
    }
    void SubCategoryFill()
    {
        mycon();
        cmd = new SqlCommand("select * from  SubCategoryTbl where CategoryId=@catId", con);
        cmd.Parameters.AddWithValue("@catId", DropDownCat.Text);
        da = new SqlDataAdapter(cmd);
        ds = new DataSet();
        da.Fill(ds);
        DropDownSubCat.DataSource = ds;
        DropDownSubCat.DataTextField = "SubCategory";
        DropDownSubCat.DataValueField = "SubCategoryId";
        DropDownSubCat.DataBind();

        con.Close();
        DropDownSubCat.Items.Insert(0, "-------Select Category-------");
        DropDownSubCat.Items[0].Value = "";
    }
    void ThirdCategoryFill()
    {
        mycon();
        cmd = new SqlCommand("select * from  ThirdCategoryTbl", con);
        da = new SqlDataAdapter(cmd);
        ds = new DataSet();
        da.Fill(ds);
        DropDownThird.DataSource = ds;
        DropDownThird.DataTextField = "ThirdCategory";
        DropDownThird.DataValueField = "ThirdCategoryId";
        DropDownThird.DataBind();

        con.Close();
        DropDownThird.Items.Insert(0, "-------Select Category-------");
        DropDownThird.Items[0].Value = "";
    }
    void Brandfill()
    {
        mycon();
        cmd = new SqlCommand("select * from BrandTbl", con);
        da = new SqlDataAdapter(cmd);
        ds = new DataSet();
        da.Fill(ds);
        DropDownBrand.DataSource = ds;
        DropDownBrand.DataTextField = "Brand";
        DropDownBrand.DataValueField = "BrandId";
        DropDownBrand.DataBind();

        con.Close();
        DropDownBrand.Items.Insert(0, "-------Select Category-------");
        DropDownBrand.Items[0].Value = "";
    }
    protected void Page_Load(object sender, EventArgs e)
    {

        if (!IsPostBack)
        {
            Image1.Visible = false;
         
            CategoryFillGrid();
            Brandfill();
            if (Request.QueryString["ProductId"] != null)
            {
                phtotgrid();

                fillgridspe();
                Panel1.Visible = true;
                Panel2.Visible = true;
                Panel3.Visible = true;
                Panel4.Visible = true;
                LinkSave.Text = "Update";
                mycon();
                cmd = new SqlCommand("select * from ProductTbl where ProductId=@Pid", con);
                cmd.Parameters.AddWithValue("@Pid", Request.QueryString["ProductId"].ToString());
                da = new SqlDataAdapter(cmd);
                ds = new DataSet();
                da.Fill(ds);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    TextName.Text = ds.Tables[0].Rows[0]["Name"].ToString();
                    TextPrice.Text = ds.Tables[0].Rows[0]["Price"].ToString();

                    DropDownCat.Text = ds.Tables[0].Rows[0]["CategoryId"].ToString();
                    DropDownSubCat.Text = ds.Tables[0].Rows[0]["SubCategoryId"].ToString();
                    DropDownThird.Text = ds.Tables[0].Rows[0]["ThirdCategoryId"].ToString();
                    DropDownBrand.Text = ds.Tables[0].Rows[0]["BrandId"].ToString();
                    Image1.ImageUrl = ds.Tables[0].Rows[0]["Photo"].ToString();
                    TextDiscription.Text = ds.Tables[0].Rows[0]["Description"].ToString();
                    TextDropStatus.Text = ds.Tables[0].Rows[0]["Status"].ToString();
                    Image1.Visible = true;
                    con.Close();
                }
                SubCategoryFill();
                ThirdCategoryFill();

            }
        }
    }
    protected void DropDownCat_SelectedIndexChanged(object sender, EventArgs e)
    {

        if (DropDownCat.SelectedIndex > 0)
        {
            SubCategoryFill();
        }
    }

    protected void DropDownSubCat_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (DropDownSubCat.SelectedIndex > 0)
        {
            ThirdCategoryFill();


        }
    }
    protected void LinkSave_Click(object sender, EventArgs e)
    {
        string id = "0";

        if (Request.QueryString["ProductId"] != null)
        {
            id = Request.QueryString["ProductId"].ToString();
        }
        mycon();
        cmd = new SqlCommand("select * from ProductTbl where Name=@nm and ProductId!=@ProductId ", con);
        cmd.Parameters.AddWithValue("nm", TextName.Text);
        cmd.Parameters.AddWithValue("ProductId", id);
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

            if (Request.QueryString["ProductId"] != null)
            {
                string path = "";
                mycon();
                cmd = new SqlCommand("update ProductTbl set Name=@nm,Price=@Price,CategoryId=@cat,SubCategoryId=@subcat,ThirdCategoryId=@ThirdCat,BrandId=@Brand,Photo=@Icon,Description=@Dec,Status=@Status where ProductId=@ProId", con);
                cmd.Parameters.AddWithValue("@nm", TextName.Text);
                cmd.Parameters.AddWithValue("@Price", TextPrice.Text);
                cmd.Parameters.AddWithValue("@cat", DropDownCat.Text);
                cmd.Parameters.AddWithValue("@subcat", DropDownSubCat.Text);
                cmd.Parameters.AddWithValue("@ThirdCat", DropDownThird.Text);
                cmd.Parameters.AddWithValue("@Brand", DropDownBrand.Text);
                if (FileUpload1.HasFile)
                {
                    FileUpload1.SaveAs(Server.MapPath("~/img/" + FileUpload1.FileName));
                    path = "~/img/" + FileUpload1.FileName;
                }
                cmd.Parameters.AddWithValue("@Icon", path);
                cmd.Parameters.AddWithValue("@Dec", TextDiscription.Text);
                cmd.Parameters.AddWithValue("@Status", TextDropStatus.Text);
                cmd.Parameters.AddWithValue("@ProId", Request.QueryString["ProductId"].ToString());

                cmd.ExecuteNonQuery();

                con.Close();
                Response.Write("<script>alert('SuccessFully update ProductId')</script>");
                TextName.Text = "";
                TextPrice.Text = "";
                DropDownCat.SelectedIndex = 0;
                DropDownSubCat.SelectedIndex = 0;
                DropDownThird.SelectedIndex = 0;
                DropDownBrand.SelectedIndex = 0;
                TextDiscription.Text = "";
                TextDropStatus.SelectedIndex = 0;
            }
            else
            {

                string path = "";

                mycon();
                cmd = new SqlCommand("Insert into ProductTbl values(@Name,@Price,@Cat,@Sub,@ThirdCat,@Brand,@icon,@Dec,@Status,@EntDate)", con);
                cmd.Parameters.AddWithValue("@Name", TextName.Text);
                cmd.Parameters.AddWithValue("@price", TextPrice.Text);
                cmd.Parameters.AddWithValue("@Cat", DropDownCat.Text);
                cmd.Parameters.AddWithValue("@Sub", DropDownSubCat.Text);
                cmd.Parameters.AddWithValue("@ThirdCat", DropDownThird.Text);
                cmd.Parameters.AddWithValue("@Brand", DropDownBrand.Text);
                if (FileUpload1.HasFile)
                {
                    FileUpload1.SaveAs(Server.MapPath("~/img/" + FileUpload1.FileName));
                    path = "~/img/" + FileUpload1.FileName;
                }
                cmd.Parameters.AddWithValue("@icon", path);
                cmd.Parameters.AddWithValue("@Dec", TextDiscription.Text);
                cmd.Parameters.AddWithValue("@Status", TextDropStatus.Text);
                cmd.Parameters.AddWithValue("@EntDate", System.DateTime.Now);
                cmd.ExecuteNonQuery();
                con.Close();
                Response.Write("<script>alert('SuccessFully Add Product')</script>");
                TextName.Text = "";
                TextPrice.Text = "";
                DropDownCat.SelectedIndex = 0;
                DropDownSubCat.SelectedIndex = 0;
                DropDownThird.SelectedIndex = 0;
                DropDownBrand.SelectedIndex = 0;
                TextDiscription.Text = "";
                TextDropStatus.SelectedIndex = 0;



            }
        }

    }





    //protected void Gridphoto_RowCommand(object sender, GridViewCommandEventArgs e)
    //{
    //    string newphoto = e.CommandArgument.ToString();
    //    mycon();
    //    cmd = new SqlCommand("Delete from ProductPhotoTbl where ProductPhotoId=@ProductPhotoId", con);
    //    cmd.Parameters.AddWithValue("@ProductPhotoId", newphoto);
    //    cmd.ExecuteNonQuery();

    //    con.Close();
    //    fillgridspe();

    //    Response.Write("<script>alert('Your Data SuccessFully Delete')</script>");
    //}


   
    protected void Gridspe_RowCommand(object sender, GridViewCommandEventArgs e)
    {

        if (e.CommandName == "DeleteSpe")
        {
            string newspe = e.CommandArgument.ToString();

            mycon();
            cmd = new SqlCommand("Delete from AddSpeTbl where AddSpeId=@AddSpeId", con);
            cmd.Parameters.AddWithValue("@AddSpeId", newspe);
            cmd.ExecuteNonQuery();
            fillgridspe();

            con.Close();

            Response.Write("<script>alert('Your Data SuccessFully Delete')</script>");
        }
    }
  
    protected void Gridviesphoto_RowCommand1(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "photodelete")
        {
            string newphoto = e.CommandArgument.ToString();

            mycon();
            cmd = new SqlCommand("Delete from ProductPhotoTbl where ProductPhotoId=@ProductPhotoId", con);
            cmd.Parameters.AddWithValue("@ProductPhotoId", newphoto);
            cmd.ExecuteNonQuery();
            phtotgrid();
            con.Close();

            Response.Write("<script>alert('Your Data SuccessFully Delete')</script>");
        }
    }
}