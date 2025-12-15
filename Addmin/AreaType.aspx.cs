using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Addmin_AreaType : System.Web.UI.Page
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
    void stateFill()
{
    mycon();
    cmd = new SqlCommand("select * from StateTbl", con);
    da = new SqlDataAdapter(cmd);
    ds = new DataSet();
    da.Fill(ds);
    DropDownState.DataSource = ds;
    DropDownState.DataTextField = "State";
    DropDownState.DataValueField = "StateId";
    DropDownState.DataBind();
    con.Close();
    DropDownState.Items.Insert(0, "-------Select State-------");
    DropDownState.Items[0].Value = "0";
}
    void CityFIll()
    {
        mycon();
        cmd = new SqlCommand("select * from CityTbl where StateId=@StateId", con);
        cmd.Parameters.AddWithValue("@StateId", DropDownState.Text);
        da = new SqlDataAdapter(cmd);
        ds = new DataSet();
        da.Fill(ds);
        DropDownCity.DataSource = ds;
        DropDownCity.DataTextField = "CityName";
        DropDownCity.DataValueField = "CityId";
         
        DropDownCity.DataBind();
        con.Close();
        DropDownCity.Items.Insert(0, "-------Select State-------");
        DropDownCity.Items[0].Value = "0";
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            stateFill();
            if (Request.QueryString["AreaId"]!=null)
            {
                LinkSave.Text = "update";
                mycon();
             
                cmd = new SqlCommand("select * from AreaTbl where AreaId=@Id ", con);
                cmd.Parameters.AddWithValue("@Id", Request.QueryString["AreaId"].ToString());
                da = new SqlDataAdapter(cmd);
                ds = new DataSet();
                da.Fill(ds);
                if (ds.Tables[0].Rows.Count>0)
                {
                    DropDownState.Text = ds.Tables[0].Rows[0]["StateId"].ToString();
                    DropDownCity.Text = ds.Tables[0].Rows[0]["CityId"].ToString();
                    TextArea.Text = ds.Tables[0].Rows[0]["Area"].ToString();
                    TextDropStatus.Text = ds.Tables[0].Rows[0]["Status"].ToString();
                    CityFIll();
                }
                con.Close();
            }
        }
     
    }
    protected void LinkSave_Click(object sender, EventArgs e)
    {
        string id = "0";
        if (Request.QueryString["AreaId"]!=null)

        {
            id = Request.QueryString["AreaId"].ToString();
        }
        mycon();
        cmd = new SqlCommand("select * from  AreaTbl where Area=@Area and Area!=@AreaId", con);
        cmd.Parameters.AddWithValue("@Area", TextArea.Text);
        cmd.Parameters.AddWithValue("@AreaId", id);
        da = new SqlDataAdapter(cmd);
        ds = new DataSet();
        da.Fill(ds);
        if (ds.Tables[0].Rows.Count > 0)
        {
            Response.Write("<script>alert('data is allready exiext')</script>");
            con.Close();
            TextArea.Text = "";
        }
        
        else
	{

        if (Request.QueryString["AreaId"]!=null)
        {
            mycon();
            cmd = new SqlCommand("Update AreaTbl set StateId=@Sid,CityId=@CId,Area=@Area,@Status=@Status where AreaId=@Aid ", con);
            cmd.Parameters.AddWithValue("Sid", DropDownState.Text);
            cmd.Parameters.AddWithValue("@CId", DropDownCity.Text);
            cmd.Parameters.AddWithValue("@Area", TextArea.Text);
            cmd.Parameters.AddWithValue("@Status", TextDropStatus.Text);
            cmd.Parameters.AddWithValue("Aid", Request.QueryString["AreaId"].ToString());
            cmd.ExecuteNonQuery();

            con.Close();
            Response.Write("<script>alert('SuccessFully update AreaTbl')</script>");

        }
        else
        {

    
        mycon();
        cmd = new SqlCommand("Insert into AreaTbl values(@StateId,@CityId,@Area,@Status) ", con);
        cmd.Parameters.AddWithValue("@StateId", DropDownState.Text);
        cmd.Parameters.AddWithValue("@CityId", DropDownCity.Text);
        cmd.Parameters.AddWithValue("@Area", TextArea.Text);
        cmd.Parameters.AddWithValue("@Status", TextDropStatus.Text);
        cmd.ExecuteNonQuery();
        con.Close();
        Response.Write("<script>alert('SuccessFully Add AreaTbl')</script>");
    }
	}
    }
    protected void DropDownState_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (DropDownState.SelectedIndex > 0)
        {
            CityFIll();
        }
    }
    protected void TextDropStatus_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
}