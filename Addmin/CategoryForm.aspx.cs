using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;
public partial class Addmin_CategoryForm : System.Web.UI.Page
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
        // page load data fill when click edit-----------------------------------------------------------------------------

        Image1.Visible = false;
        if (!IsPostBack)
        {

            if (Request.QueryString["CategoryId"] != null)
        {
            Image1.Visible = true;
            mycon();
            LinkSave.Text = "update";

            cmd = new SqlCommand("select *  from CategoryTbl where CategoryId=@id ", con);
            cmd.Parameters.AddWithValue("@id", Request.QueryString["CategoryId"].ToString());

            da = new SqlDataAdapter(cmd);
            ds = new DataSet ();
            da.Fill(ds);

            if (ds.Tables[0].Rows.Count>0)
            {
                TextCategory.Text = ds.Tables[0].Rows[0]["Category"].ToString();
                TextCatDropStatus.Text = ds.Tables[0].Rows[0]["Status"].ToString();
                Image1.ImageUrl = ds.Tables[0].Rows[0]["icon"].ToString();


            }
            con.Close();


        }



    }

    }







    protected void LinkSave_Click(object sender, EventArgs e)

    {
        string id = "0";
        if (Request.QueryString["CategoryId"]!= null)
        {
            id = Request.QueryString["CategoryId"].ToString();
        }
          
            // same name does not fill--------------------------------------------------------------------------------
             mycon();
            cmd = new SqlCommand("select * from CategoryTbl where Category=@Category and CategoryId != @CategoryId",con);
            cmd.Parameters.AddWithValue("@CategoryId",id);
            cmd.Parameters.AddWithValue("@Category", TextCategory.Text);
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                Response.Write("<script>alert('data is allready exiext')</script>");
                con.Close();
                TextCategory.Text = "";
                TextCatDropStatus.SelectedIndex = 0;
            }

            else
            {
                // update--------------------------------------------------------------------------------------------- 

                if (Request.QueryString["CategoryId"] != null)
                {
                    string path = "";
                    mycon();
                    cmd = new SqlCommand("update CategoryTbl set Category=@cat,icon=@icon,status=@status where CategoryId=@CategoryId", con);
                    cmd.Parameters.AddWithValue("@CategoryId", Request.QueryString["CategoryId"].ToString());
                    cmd.Parameters.AddWithValue("@cat", TextCategory.Text);
                    if (FileUpload1.HasFile)
                    {
                        FileUpload1.SaveAs(Server.MapPath("~/img/" + FileUpload1.FileName));
                        path = "~/img/" + FileUpload1.FileName;
                    }
                    cmd.Parameters.AddWithValue("@icon", path);
                    cmd.Parameters.AddWithValue("@status", TextCatDropStatus.SelectedIndex);

                    cmd.ExecuteNonQuery();
                    con.Close();
                    Response.Write("<script>alert('SuccessFully update CategoryList')</script>");


                    TextCategory.Text = "";
                    TextCatDropStatus.SelectedIndex = 0;
                }

                // insert value----------------------------------------------------------------------------------------
                else
                {

                    string path = "";
                    mycon();
                    cmd = new SqlCommand("Insert into CategoryTbl values(@cat,@icon,@status,@entd) ", con);
                    cmd.Parameters.AddWithValue("@cat", TextCategory.Text);
                    if (FileUpload1.HasFile)
                    {
                        FileUpload1.SaveAs(Server.MapPath("~/img/" + FileUpload1.FileName));
                        path = "~/img/" + FileUpload1.FileName;
                    }
                    cmd.Parameters.AddWithValue("@icon", path);
                    cmd.Parameters.AddWithValue("@status", TextCatDropStatus.Text);
                    cmd.Parameters.AddWithValue("@entd", System.DateTime.Now);
                    cmd.ExecuteNonQuery();
                    Response.Write("<script>alert('SuccessFully Add in CategoryList')</script>");
                    con.Close();
                    TextCategory.Text = "";
                    TextCatDropStatus.SelectedIndex = 0;


                }
              

            }

    

    }
    protected void TextCatDropStatus_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
}


