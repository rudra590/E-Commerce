using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Addmin_ProductImage : System.Web.UI.Page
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
            if (Request.QueryString["ProductPhotoId"] != null)
            {
                Linkphotosave.Text = "Update";
                mycon();
                cmd = new SqlCommand("select * from ProductPhotoTbl where ProductPhotoId=@id", con);
                cmd.Parameters.AddWithValue("@id", Request.QueryString["ProductPhotoId"].ToString());
                da = new SqlDataAdapter(cmd);
                ds = new DataSet();
                da.Fill(ds);
                if (ds.Tables[0].Rows.Count>0)
                {
                    textcolor.Text = ds.Tables[0].Rows[0]["PhotoAltText"].ToString();
                    Image1.ImageUrl = ds.Tables[0].Rows[0]["Photo"].ToString();
                    DropDownStatus.Text = ds.Tables[0].Rows[0]["Status"].ToString();
                }
            }
        }
    }
    protected void LinkSave_Click(object sender, EventArgs e)
    {
        //string id = "0";
        //if (request.querystring["productphotoid"] != null)
        //{
        //    id = request.querystring["productphotoid"].tostring();
        //}
        string id = "0";
        if (Request.QueryString["ProductPhotoId"] != null)
        {
            id = Request.QueryString["ProductPhotoId"].ToString();
        }
        mycon();
        cmd = new SqlCommand("select * from ProductPhotoTbl where PhotoAltText=@PhotoAltText and ProductPhotoId!=@ProductPhotoId ", con);
        cmd.Parameters.AddWithValue("PhotoAltText", textcolor.Text);
        cmd.Parameters.AddWithValue("ProductPhotoId", id);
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

            if (Request.QueryString["ProductPhotoId"] != null)
            {

                string path = "";
                mycon();
                cmd = new SqlCommand("Update  ProductPhotoTbl set PhotoAltText=@PhotoAltText,Photo=@Photo,Status=@status where ProductPhotoId=@ProductPhotoId  ", con);
                cmd.Parameters.AddWithValue("@PhotoAltText", textcolor.Text);
                if (FileUpload1.HasFile)
                {
                    FileUpload1.SaveAs(Server.MapPath("~/img/" + FileUpload1.FileName));
                    path = "~/img/" + FileUpload1.FileName;
                }
                cmd.Parameters.AddWithValue("@Photo", path);
                cmd.Parameters.AddWithValue("@status", DropDownStatus.Text);
                cmd.Parameters.AddWithValue("@ProductPhotoId", id);
                cmd.ExecuteNonQuery();

                con.Close();
                Response.Write("<script>alert('SuccessFully update ProductId')</script>");

            }
            else
            {

                string path = "";
                mycon();
                cmd = new SqlCommand("Insert Into ProductPhotoTbl values(@ProductId,@PhotoAltText,@Photo,@Status,@EntryDate)", con);
                cmd.Parameters.AddWithValue("@ProductId", Request.QueryString["ProductId"].ToString());
                cmd.Parameters.AddWithValue("@PhotoAltText", textcolor.Text);
                if (FileUpload1.HasFile)
                {
                    FileUpload1.SaveAs(Server.MapPath("~/img/" + FileUpload1.FileName));
                    path = "~/img/" + FileUpload1.FileName;
                }
                cmd.Parameters.AddWithValue("@Photo", path);
                cmd.Parameters.AddWithValue("@Status", DropDownStatus.Text);
                cmd.Parameters.AddWithValue("@EntryDate", System.DateTime.Now);
                cmd.ExecuteNonQuery();
                con.Close();
                Response.Write("<script>alert('SuccessFully Add Productimage')</script>");
            }

        }
    
    }


    }