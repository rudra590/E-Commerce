using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Database.Connection;
using System.Data;
using System.Configuration;

public partial class E_Client_Registrion : System.Web.UI.Page
{
    private dbconector db;

    public void CountryFill()
    {
        db = new dbconector();
        var DCountry = db.SelectList("Select * from CountryTbl");
        if (DCountry.ContainsKey("Data"))
        {
            ddlCountry.DataSource = DCountry["Data"];
            ddlCountry.DataTextField = "Name";
            ddlCountry.DataValueField = "CountryId";
            ddlCountry.DataBind();


            ddlCountry.Items.Insert(0, "-------Select Category-------");
            ddlCountry.Items[0].Value = "";
        }
        else if (DCountry.ContainsKey("Error"))
        {
            Response.Write(DCountry.ContainsKey("Error"));
        }
        db.Dispose();
    }
    public void StateFill()
    {
        db = new dbconector();
        var DState = db.SelectList("select * from StateTbl   where CountryId=@Cid", new Dictionary<string, object>()
        {
            {"@Cid",ddlCountry.Text}
        });
        if (DState.ContainsKey("Data"))
        {
            DdState.DataSource = DState["Data"];
            DdState.DataTextField = "State";
            DdState.DataValueField = "StateId";
            DdState.DataBind();


            DdState.Items.Insert(0, "-------Select Category-------");
            DdState.Items[0].Value = "";
        }
        else if (DState.ContainsKey("Error"))
        {
            Response.Write(DState.ContainsKey("Error"));
        }
        db.Dispose();
    }

    public void CityFill()
    {
        db = new dbconector();
        var DCity = db.SelectList("select * from CityTbl Where StateId=@Sid", new Dictionary<string, object>() { 
        
            {"@Sid",DdState.Text}

        });
        if (DCity.ContainsKey("Data"))
        {
            DdCity.DataSource = DCity["Data"];
            DdCity.DataTextField = "CityName";
            DdCity.DataValueField = "CityId";
            DdCity.DataBind();


            DdCity.Items.Insert(0, "-------Select Category-------");
            DdCity.Items[0].Value = "";
        }
        else if (DCity.ContainsKey("Error"))
        {
            Response.Write(DCity.ContainsKey("Error"));
        }
        db.Dispose();
    }
   
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            CountryFill();

        }


    }
  
    protected void ddlCountry_SelectedIndexChanged(object sender, EventArgs e)
    {
        StateFill();
    }
    protected void DdState_SelectedIndexChanged(object sender, EventArgs e)
    {
        CityFill();
    }

    protected void btnRegister_Click1(object sender, EventArgs e)
    {

        db = new dbconector();
        string usertype = "Client";
        var Reg = db.ExecuteQuery("Insert Into RegTbl values(@UserType,@Name,@Email,@Paword,@Mobile,@Gender,@CityId,@StateId,@CountryId,@IsVerify,@Address,@Status,@EntryDate)", new Dictionary<string, object>() {
            {"@UserType",usertype},
          {"@Name",txtName.Text},
          {"@Email",txtEmail.Text},
          {"@Paword",txtPassword.Text},
          {"@Mobile",txtMobile.Text},
          {"@Gender",rblGender.Text},
          {"@CityId",DdCity.Text},
          {"@StateId",DdState.Text},
          {"@CountryId",ddlCountry.Text},
          {"@IsVerify",0},
          {"@Address",txtAddress.Text},
          {"@Status",ddlStatus.Text},
          {"@EntryDate",DateTime.Now}


          






        });

        if (Reg.ContainsKey("Success") != null)
        {
            Response.Write("<script>alert('Congratulation Your SuccessFully  Registrete')</script>");
            Response.Redirect("LogInForn.aspx");

        }
        else if (Reg.ContainsKey("Error") != null)
        {
            Response.Write(Reg["Error"].ToString());
            
        }
      

        db.Dispose();
        txtName.Text = "";
        txtEmail.Text = "";
        txtPassword.Text = "";
        txtMobile.Text = "";
        rblGender.SelectedIndex = -1;
        DdCity.SelectedIndex = 0;
        DdState.SelectedIndex = 0;
        ddlCountry.SelectedIndex = 0;
    }
}