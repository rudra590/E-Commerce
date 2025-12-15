using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Addmin_SpecificationType : System.Web.UI.Page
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
            if (Request.QueryString["SpecificationId"]!=null)
            {
                LinkSave.Text = "Update";
                mycon();
                cmd = new SqlCommand("select * from SpecifitaionTbl where SpecificationId=@id ", con);
                cmd.Parameters.AddWithValue("@id", Request.QueryString["SpecificationId"].ToString());
                da = new SqlDataAdapter(cmd);
                ds = new DataSet();
                da.Fill(ds);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    TextspeNm.Text = ds.Tables[0].Rows[0]["SpecificationName"].ToString();
                    DropDownType.Text = ds.Tables[0].Rows[0]["SpecificationType"].ToString();

                    TextDropStatus.Text = ds.Tables[0].Rows[0]["Status"].ToString();
                   
                   

                }
                cmd.ExecuteNonQuery();
                con.Close();
            }
        }
    }
    protected void LinkSave_Click(object sender, EventArgs e)
    {

        string id = "0";

        if (Request.QueryString["SpecificationId"] != null)
        {
            id = Request.QueryString["SpecificationId"].ToString();
        }
        mycon();
        cmd = new SqlCommand("select * from SpecifitaionTbl where SpecificationName=@SpecificationName and SpecificationId!=@speId ", con);
        cmd.Parameters.AddWithValue("@SpecificationName", TextspeNm.Text);
        cmd.Parameters.AddWithValue("@speId", id);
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

        if (Request.QueryString["SpecificationId"] != null)
        {
            mycon();
            cmd = new SqlCommand("update SpecifitaionTbl set SpecificationName=@SpecificationName,SpecificationType=@SpecificationType,Status=@status where SpecificationId=@SpecificationId ", con);
            cmd.Parameters.AddWithValue("@SpecificationName", TextspeNm.Text);
            cmd.Parameters.AddWithValue("@SpecificationType", DropDownType.Text);
            cmd.Parameters.AddWithValue("@Status", TextDropStatus.Text);

            cmd.Parameters.AddWithValue("@SpecificationId", Request.QueryString["SpecificationId"].ToString());

            cmd.ExecuteNonQuery();

            con.Close();
            Response.Write("<script>alert('SuccessFully update Specification')</script>");
            TextspeNm.Text = "";
            DropDownType.SelectedIndex = 0;
            TextDropStatus.SelectedIndex = 0;

        }
        else
        {

        mycon();
        cmd = new SqlCommand("Insert into SpecifitaionTbl values(@SpecificationName,@SpecificationType,@Status,@EntryD)", con);
        cmd.Parameters.AddWithValue("SpecificationName", TextspeNm.Text);
        cmd.Parameters.AddWithValue("@SpecificationType", DropDownType.Text);
        cmd.Parameters.AddWithValue("@Status", TextDropStatus.Text);
        cmd.Parameters.AddWithValue("@EntryD", System.DateTime.Now);
        cmd.ExecuteNonQuery();
        con.Close();
        Response.Write("<script>alert('SuccessFully Add in SubCategoryList')</script>");
        TextspeNm.Text = "";
        DropDownType.SelectedIndex = 0;
        TextDropStatus.SelectedIndex = 0;
        }
        }

    }
   
}