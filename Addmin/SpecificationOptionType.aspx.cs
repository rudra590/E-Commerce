using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Addmin_SpecificationOptionType : System.Web.UI.Page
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
    void SpecificationFill()
    {

        mycon();
        cmd = new SqlCommand("select * from SpecifitaionTbl where SpecificationType='Option'", con);
        da = new SqlDataAdapter(cmd);
        ds = new DataSet();
        da.Fill(ds);
        DropDownName.DataSource = ds;
        DropDownName.DataTextField = "SpecificationName";
        DropDownName.DataValueField = "SpecificationId";
        DropDownName.DataBind();
        con.Close();
        DropDownName.Items.Insert(0, "-------Select Category-------");
        DropDownName.Items[0].Value = "0";
    }
    
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            SpecificationFill();
            if (Request.QueryString["SpecificationoptId"] != null)
            {
                LinkSave.Text = "update";
                mycon();
                cmd = new SqlCommand("select * from SpecifitaionOptionTbl where SpecificationoptId=@id", con);
                cmd.Parameters.AddWithValue("@id", Request.QueryString["SpecificationoptId"].ToString());
                da = new SqlDataAdapter(cmd);
                ds = new DataSet();
                da.Fill(ds);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    DropDownName.Text = ds.Tables[0].Rows[0]["SpecificationId"].ToString();
                    TextCategory.Text = ds.Tables[0].Rows[0]["SpecificationOptType"].ToString();

                    TextDropStatus.Text = ds.Tables[0].Rows[0]["Status"].ToString();
              

                }
                con.Close();
            }
        }
    }



    protected void LinkSave_Click(object sender, EventArgs e)
    {
        string id = "0";

        if (Request.QueryString["SpecificationoptId"] != null)
        {
            id = Request.QueryString["SpecificationoptId"].ToString();
        }
        mycon();
        cmd = new SqlCommand("select * from SpecifitaionOptionTbl where SpecificationOptType=@SpeType and SpecificationoptId!=@SpecificationoptId", con);
        cmd.Parameters.AddWithValue("@SpeType", TextCategory.Text);
        cmd.Parameters.AddWithValue("@SpecificationoptId", id);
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

            if (Request.QueryString["SpecificationoptId"] != null)
            {
                mycon();
                cmd = new SqlCommand("update SpecifitaionOptionTbl set SpecificationId=@speName,SpecificationOptType=@SpeType,Status=@status where SpecificationoptId=@SpecificationoptId ", con);
                cmd.Parameters.AddWithValue("@speName", DropDownName.Text);
                cmd.Parameters.AddWithValue("@SpeType", TextCategory.Text);
                cmd.Parameters.AddWithValue("@status", TextDropStatus.Text);

                cmd.Parameters.AddWithValue("@SpecificationoptId", Request.QueryString["SpecificationoptId"].ToString());

                cmd.ExecuteNonQuery();

                con.Close();
                Response.Write("<script>alert('SuccessFully update SubCategoryList')</script>");

            }
            else
            {

            mycon();
            cmd = new SqlCommand("Insert into SpecifitaionOptionTbl values(@speName,@SpeType,@Status,@EntryDate)", con);

            cmd.Parameters.AddWithValue("@speName", DropDownName.Text);
            cmd.Parameters.AddWithValue("@SpeType", TextCategory.Text);
            cmd.Parameters.AddWithValue("@Status", TextDropStatus.Text);
            cmd.Parameters.AddWithValue("@EntryDate", System.DateTime.Now);

            cmd.ExecuteNonQuery();

            con.Close();
            Response.Write("<script>alert('SuccessFully Add in SpecificationOption')</script>");
        }
        }

    }
}