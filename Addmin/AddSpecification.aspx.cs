using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Addmin_AddSpecification : System.Web.UI.Page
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
    void AddSpeFill()
    {
        mycon();
        cmd = new SqlCommand("Select * from SpecifitaionTbl", con);
        //cmd.Parameters.AddWithValue("@speid", DropDownName.Text);
        da = new SqlDataAdapter(cmd);
        ds = new DataSet();
        da.Fill(ds);
        SpeName.DataSource = ds;
        SpeName.DataTextField = "SpecificationName";
        SpeName.DataValueField = "SpecificationId";
        SpeName.DataBind();

        con.Close();
        SpeName.Items.Insert(0, "-------Select SpecificationName-------");
        SpeName.Items[0].Value = "";
    }
    void addspeType()
    {
        mycon();
        cmd = new SqlCommand("select * from SpecifitaionTbl where SpecificationId=@spname", con);
        cmd.Parameters.AddWithValue("@spname", SpeName.Text);
        da = new SqlDataAdapter(cmd);
        ds = new DataSet();
        da.Fill(ds);
        if (ds.Tables[0].Rows.Count>0)
        {
            string name = "";
            droppanel.Visible = true;
            textpanel.Visible = false;
            name = ds.Tables[0].Rows[0]["SpecificationType"].ToString();
            cmd = new SqlCommand("select * from  SpecifitaionOptionTbl where SpecificationId=@spvalue", con);
            cmd.Parameters.AddWithValue("@spvalue", SpeName.Text);
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            DropDownType.DataSource = ds;
            DropDownType.DataTextField = "SpecificationOptType";
            DropDownType.DataValueField = "SpecificationoptId";
          
            DropDownType.DataBind();

            DropDownType.Items.Insert(0, "-------Select Category-------");
            DropDownType.Items[0].Value = "";
            if (name == "Text")
            {
                textpanel.Visible = true;
                droppanel.Visible = false;
            }
        }
        con.Close();
        
    
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            AddSpeFill();
            if (Request.QueryString["Edit"] != null)
            {
                AddSpeBtn.Text = "Update";
                mycon();
                cmd = new SqlCommand("select * from AddSpeTbl where AddSpeId=@id", con);
                cmd.Parameters.AddWithValue("@id", Request.QueryString["Edit"].ToString());
                da = new SqlDataAdapter(cmd);
                ds = new DataSet();
                da.Fill(ds);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    SpeName.Text = ds.Tables[0].Rows[0]["SpecificationId"].ToString();
                    DropDownType.Text = ds.Tables[0].Rows[0]["SpecificationoptId"].ToString();
                    TextDropStatus.Text = ds.Tables[0].Rows[0]["Status"].ToString();
                }
                addspeType();
            }
        }
        
     
     
    }


    protected void AddSpeBtn_Click(object sender, EventArgs e)
    {
        string id = "0";
        if (Request.QueryString["AddSpeId"] != null)
        {
            id = Request.QueryString["AddSpeId"].ToString();
        }
        mycon();
        cmd = new SqlCommand("select * from AddSpeTbl where SpecificationoptId=@spid and AddSpeId!=@AddSpeId", con);
        cmd.Parameters.AddWithValue("spid", DropDownType.Text);
        cmd.Parameters.AddWithValue("AddSpeId", id);
        da = new SqlDataAdapter(cmd);
        ds = new DataSet();
        da.Fill(ds);
        if (ds.Tables[0].Rows.Count > 0)
        {
            Response.Write("<script>alert('Specification already exists for this product')</script>");
            con.Close();
        }
        else
        {
            if (Request.QueryString["AddSpeId"]!=null)
            {
                
          
            mycon();
            cmd = new SqlCommand("update AddSpeTbl set SpecificationId=@speidname,SpecificationoptId=@speidtype,Status=@status", con);
            cmd.Parameters.AddWithValue("@speidname", SpeName.Text);
            cmd.Parameters.AddWithValue("@speidtype", DropDownType.Text);
            cmd.Parameters.AddWithValue("@status", TextDropStatus.Text);
            cmd.ExecuteNonQuery();

            con.Close();
            Response.Write("<script>window.opener.location.reload();window.close();</script>");
            SpeName.Text = "";
            DropDownType.SelectedIndex = 0;
            TextDropStatus.SelectedIndex = 0;
	  }
            else
	{

            mycon();
            cmd = new SqlCommand("Insert into AddSpeTbl values (@ProductId,@SpecificationId,@SpecificationoptId,@Status)", con);
            cmd.Parameters.AddWithValue("@ProductId", Request.QueryString["ProductId"].ToString());
            cmd.Parameters.AddWithValue("@SpecificationId", SpeName.Text);
            cmd.Parameters.AddWithValue("@SpecificationoptId", DropDownType.Text);
            cmd.Parameters.AddWithValue("@Status", TextDropStatus.Text);
            cmd.ExecuteNonQuery();
            con.Close();
            Response.Write("<script>window.opener.location.reload();window.close();</script>");
            SpeName.Text = "";
            DropDownType.SelectedIndex = 0;
            TextDropStatus.SelectedIndex = 0;
	}

        }
    }
    protected void DropDownName_SelectedIndexChanged(object sender, EventArgs e)
    {
        //string speid = SpeName.SelectedValue;
        addspeType();
       
    }
}
         
