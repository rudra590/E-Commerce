using Database.Connection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class E_Client_AddressAdd : System.Web.UI.Page
{
    private dbconector db;

     // Dropdown For Address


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
    // Insert Address
    protected void btnregister_Click(object sender, EventArgs e)
    {
        if (Session["UserId"]!=null)
        {
            
            db = new dbconector();
            var ShipAddress = db.ExecuteQuery("Insert Into ShipTbl values(@UId,@Name,@Mob,@AltMob,@Address,@Locil,@LandMark,@Pin,@Cid,@Sid,@CityId,@Status,@EntryDate)", new Dictionary<string, object>() { 
            {"@UId",Session["UserId"].ToString()},
            {"@Name",txtName.Text},
            {"@Mob",txtMobile.Text},
            {"@AltMob",TextAltMob.Text},
            {"@Address",txtAddress.Text},
            {"@Locil",TextLocality.Text},
            {"@LandMark",txtLandMark.Text},
            {"@Pin",TextPin.Text},
            {"@Cid",ddlCountry.SelectedValue},
            {"@Sid",DdState.SelectedValue},
            {"@CityId",DdCity.SelectedValue},
            {"@Status",ddlStatus.SelectedValue},
            {"@EntryDate",System.DateTime.Now}
            
            });
            if (ShipAddress.ContainsKey("Success"))
            {
                Response.Write("<script>alert('SuccessFully Add Your Address')</script>");

            }
            else if (ShipAddress.ContainsKey("Error"))
            {
                Response.Write(ShipAddress["Error"].ToString());

            }

            db.Dispose();
            Response.Redirect("Shiping.aspx");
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
}