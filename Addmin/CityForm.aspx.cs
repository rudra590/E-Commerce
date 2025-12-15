using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Addmin_CityForm : System.Web.UI.Page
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
    void countryfill()
    {
        mycon();
        cmd = new SqlCommand("select * from CountryTbl", con);
        da = new SqlDataAdapter(cmd);
        ds = new DataSet();
        da.Fill(ds);
        DropDownCountry.DataSource = ds;
        DropDownCountry.DataTextField = "Name";
        DropDownCountry.DataValueField = "CountryId";
        DropDownCountry.DataBind();
        con.Close();
        DropDownCountry.Items.Insert(0, "-------Select Category-------");
        DropDownCountry.Items[0].Value = "0";
    }
    void StateFill()
{
    mycon();
    cmd = new SqlCommand("Select * from StateTbl", con);
    //cmd.Parameters.AddWithValue("CountryId", DropDownstate.Text);
    da = new SqlDataAdapter(cmd);
    ds = new DataSet();
    da.Fill(ds);
    DropDownstate.DataSource = ds;
    DropDownstate.DataTextField = "State";
    DropDownstate.DataValueField = "StateId";


    DropDownstate.DataBind();
    con.Close();
    DropDownstate.Items.Insert(0, "-------Select Category-------");
    DropDownstate.Items[0].Value = "0";

}
  
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            countryfill();
            if (Request.QueryString["CityId"] != null)
            {
                LinkSave.Text = "update";
                mycon();
                cmd = new SqlCommand("select * from CityTbl where CityId=@id", con);
                cmd.Parameters.AddWithValue("@id", Request.QueryString["CityId"].ToString());
                da = new SqlDataAdapter(cmd);
                ds = new DataSet();
                da.Fill(ds);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    DropDownstate.Text = ds.Tables[0].Rows[0]["StateId"].ToString();
                    TextCity.Text = ds.Tables[0].Rows[0]["CityName"].ToString();

                    DropDownCountry.Text = ds.Tables[0].Rows[0]["CountryId"].ToString();
                    StateFill();

                }
                con.Close();
            }
            
        }
    }


    protected void DropDownCountry_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (DropDownCountry.SelectedIndex > 0)
        {
            StateFill();

        }
    }
    protected void LinkSave_Click(object sender, EventArgs e)
    {
        string id = "0";

        if (Request.QueryString["CityId"] != null)
        {
            id = Request.QueryString["CityId"].ToString();
        }
        mycon();
        cmd = new SqlCommand("select * from CityTbl where CityName=@cnm and CityId!=@CityId ", con);
        cmd.Parameters.AddWithValue("@cnm", TextCity.Text);
        cmd.Parameters.AddWithValue("@CityId", id);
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

        if (Request.QueryString["CityId"]!=null)
        {
            mycon();
            cmd = new SqlCommand("update CityTbl set stateId=@stateId,CityName=@cnm,CountryId=@CountryId where CityId=@CityId ", con);
            cmd.Parameters.AddWithValue("@stateId", DropDownstate.Text);
            cmd.Parameters.AddWithValue("@cnm", TextCity.Text);
            cmd.Parameters.AddWithValue("@CountryId", DropDownCountry.Text);
            cmd.Parameters.AddWithValue("@CityId", Request.QueryString["CityId"].ToString());
            cmd.ExecuteNonQuery();
            con.Close();
            Response.Write("<script>alert('SuccessFully update City')</script>");
            DropDownstate.SelectedIndex = 0;
            TextCity.Text = "";
            DropDownCountry.SelectedIndex = 0;
        }
        else
        {
            

        mycon();
        cmd = new SqlCommand("Insert Into CityTbl values(@stateid,@Cname,@countryId)", con);
        cmd.Parameters.AddWithValue("@stateid", DropDownstate.Text);
        cmd.Parameters.AddWithValue("@Cname", TextCity.Text);
        cmd.Parameters.AddWithValue("@countryId", DropDownCountry.Text);
        cmd.ExecuteNonQuery();


        con.Close();
        Response.Write("<script>alert('SuccessFully Add City')</script>");
        DropDownstate.SelectedIndex = 0;
        TextCity.Text = "";
        DropDownCountry.SelectedIndex = 0;

        }
        }
    }
}