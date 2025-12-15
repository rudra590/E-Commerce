using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using Database.Connection;
using System.Data.SqlClient;
using System.Data;
public partial class E_Client_LogInForn : System.Web.UI.Page
{
    private dbconector db;
    protected void Page_Load(object sender, EventArgs e)
    {

    }
    protected void btnLogin_Click(object sender, EventArgs e)
    {
        db = new dbconector();
        var SignUp = db.SelectList("Select * from RegTbl where Email=@em and Paword=@pas", new Dictionary<string, object>()
        {
            {"@em",txt1Email.Text},
            {"@Pas",txt1Password.Text},
        });
        if (SignUp.ContainsKey("Success") != null)
        {
            DataTable dt = (DataTable)SignUp["Data"];

            if (dt.Rows.Count > 0)
            {


                string name = dt.Rows[0]["Name"].ToString();
                string email = dt.Rows[0]["Email"].ToString();
                string UserId = dt.Rows[0]["UserId"].ToString();

                Session["UserName"] = name;
                Session["UserEmail"] = email;
                Session["UserId"] = UserId;

                Response.Write("<script>alert('Login Successful!');</script>");
                string Pid = Request.QueryString["Pid"];

                if (Pid!=null && Pid!="")
                {
                    Response.Redirect("ShopDetail.aspx?Pid=" + Pid);
                    
                }
                else
                {
                    Response.Redirect("Home.aspx");
                }
            }
          
            else
            {

                Response.Write("<script>alert('Invalid Email or Password');</script>");
            }
        }
        else if (SignUp.ContainsKey("Error"))
        {
            Response.Write(SignUp.ContainsKey("Error"));
        }


        db.Dispose();
    }
   

}