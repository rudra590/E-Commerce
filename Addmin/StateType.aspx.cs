using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Addmin_StateType : System.Web.UI.Page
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
    void Countryfilled()
    {
        mycon();
        cmd = new SqlCommand("select * from CountryTbl", con);
        da = new SqlDataAdapter(cmd);
        ds = new DataSet();
        da.Fill(ds);
        CountryId.DataSource = ds;
        CountryId.DataTextField = "Name";
        CountryId.DataValueField = "CountryId";
        CountryId.DataBind();

        con.Close();
        CountryId.Items.Insert(0, "-------Select Steate-------");
        CountryId.Items[0].Value = "0";
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        
        if (!IsPostBack)
        {
            Countryfilled();
            if (Request.QueryString["StateId"] != null)
            {
                LinkSave.Text = "Update";
                mycon();
                cmd = new SqlCommand("select * from  StateTbl where StateId=@id", con);
                cmd.Parameters.AddWithValue("@id", Request.QueryString["StateId"].ToString());
                da = new SqlDataAdapter(cmd);
                ds = new DataSet();
                da.Fill(ds);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    TextCategory.Text = ds.Tables[0].Rows[0]["State"].ToString();
                    CountryId.Text = ds.Tables[0].Rows[0]["CountryId"].ToString();
                }
                con.Close();
            }

        }
    }
    protected void LinkSave_Click(object sender, EventArgs e)
    {
        string id = "0";
        if (Request.QueryString["StateId"] != null)
        {
            id = Request.QueryString["StateId"].ToString();

        }
        mycon();
        cmd = new SqlCommand("select * from StateTbl where State=@State and StateId!=@StateId", con);
        cmd.Parameters.AddWithValue("@State", TextCategory.Text);
        cmd.Parameters.AddWithValue("@StateId", id);
        da = new SqlDataAdapter(cmd);
        ds = new DataSet();
        da.Fill(ds);
        if (ds.Tables[0].Rows.Count > 0)
        {
            Response.Write("<script>alert('data is allready exiext')</script>");
            con.Close();
            TextCategory.Text = "";
        }

        else
        {

        if (Request.QueryString["StateId"] != null)
        {
            mycon();
            cmd = new SqlCommand("update StateTbl set State=@State,CountryId=@CountryId where StateId=@StateId", con);
            cmd.Parameters.AddWithValue("StateId", Request.QueryString["StateId"].ToString());
            cmd.Parameters.AddWithValue("@State", TextCategory.Text);
            cmd.Parameters.AddWithValue("@CountryId", CountryId.Text);
           
            cmd.ExecuteNonQuery();
            con.Close();
            Response.Write("<script>alert('SuccessFully update SubCategoryList')</script>");


            TextCategory.Text = "";
            CountryId.SelectedIndex = 0;
        }
            else
        {


        mycon();
        cmd = new SqlCommand("Insert into StateTbl values(@State,@CountryId)", con);
        cmd.Parameters.AddWithValue("@State", TextCategory.Text);
        cmd.Parameters.AddWithValue("@CountryId", CountryId.Text);
        cmd.ExecuteNonQuery();
        con.Close();
        Response.Write("<script>alert('SuccessFully Add in SubCategoryList')</script>");
        TextCategory.Text = "";
        CountryId.SelectedIndex = 0;
        }
        }


    }
}