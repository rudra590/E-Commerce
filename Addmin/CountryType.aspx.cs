using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Addmin_CountryType : System.Web.UI.Page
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
            if (Request.QueryString["CountryId"] != null)
            {
                LinkSave.Text = "Update";
                mycon();
                cmd = new SqlCommand("select * from  CountryTbl where CountryId=@id", con);
                cmd.Parameters.AddWithValue("@id", Request.QueryString["CountryId"].ToString());
                da = new SqlDataAdapter(cmd);
                ds = new DataSet();
                da.Fill(ds);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    TextName.Text = ds.Tables[0].Rows[0]["Name"].ToString();
                    TextDropStatus.Text = ds.Tables[0].Rows[0]["Status"].ToString();

                }
                con.Close();
            }

        }
    }
    protected void LinkSave_Click(object sender, EventArgs e)
    {
        string id = "0";
        if (Request.QueryString["countryid"] != null)
        {
            id = Request.QueryString["countryid"].ToString();

        }
        // same name does not fill--------------------------------------------------------------------------------
        mycon();
        cmd = new SqlCommand("select * from countrytbl where Name=@cname and countryid!=@countryid", con);
        cmd.Parameters.AddWithValue("@cname", TextName.Text);
        cmd.Parameters.AddWithValue("@countryid",id);
        da = new SqlDataAdapter(cmd);
        ds = new DataSet();
        da.Fill(ds);
        if (ds.Tables[0].Rows.Count > 0)
        {
            Response.Write("<script>alert('data is allready exiext')</script>");
            con.Close();
            TextName.Text = "";
            TextDropStatus.SelectedIndex = 0;
        }

        else
        {


            if (Request.QueryString["CountryId"] != null)
            {
                mycon();
                cmd = new SqlCommand("Update CountryTbl set Name=@Cname,Status=@Status where CountryId=@CountryId", con);
                cmd.Parameters.AddWithValue("CountryId", Request.QueryString["CountryId"].ToString());
                cmd.Parameters.AddWithValue("@Cname", TextName.Text);
                cmd.Parameters.AddWithValue("@Status", TextDropStatus.Text);
                cmd.ExecuteNonQuery();
                con.Close();
                Response.Write("<script>alert('SuccessFully update SubCategoryList')</script>");


                TextName.Text = "";
                TextDropStatus.SelectedIndex = 0;
            }

            else
            {


                mycon();
                cmd = new SqlCommand("Insert into CountryTbl values (@Cname,@status)", con);
                cmd.Parameters.AddWithValue("@Cname", TextName.Text);
                cmd.Parameters.AddWithValue("@status", TextDropStatus.Text);
                cmd.ExecuteNonQuery();
                con.Close();
                Response.Write("<script>alert('SuccessFully Add in country')</script>");
                }

            }
        }
    }

