using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Database.Connection;
using System.Configuration;
using System.Data;

public partial class E_Client_ShopDetail : System.Web.UI.Page
{
      private dbconector db;
    public void productFill()
    {
        if (Request.QueryString["pId"] != null)
        {
            

            int Pid = Convert.ToInt32(Request.QueryString["pId"].ToString());
        db = new dbconector();
        var product = db.SelectList("Select * from  ProductTbl where ProductId=@Prod ", new Dictionary<string, object>()
            {
                {"@Prod",Request.QueryString["Pid"]}

            });
        if (product.ContainsKey("Data"))
        {
            prodD.DataSource = product["Data"] as DataTable;
            prodD.DataBind();
        }
        else if (product.ContainsKey("Error"))
        {
            Response.Write(product.ContainsKey("Error"));
        }
        db.Dispose();
        }

    }
    protected void Page_Load(object sender, EventArgs e)
    {
        productFill();
    }
    protected void AddTocart_Click(object sender, EventArgs e)
    {
        //Response.Redirect("Cart.aspx");
        //db = new dbconector();
        // var AddCart = db.ExecuteQuery("")
        //db.Dispose();


        if (Session["UserId"] == null)
        {
            string Pid = Request.QueryString["Pid"].ToString();
            
            Response.Redirect("LogInForn.aspx?Pid=" +Pid);
        }
            //var UserId = Session["UserId"].ToString();
      
       
            var UserId = Session["UserId"].ToString();

            string UId = "null";
            db = new dbconector();
            var cartupdate = db.ExecuteQuery("INSERT INTO CartTbl (UniqId, UserId, ProductId, Qty) VALUES (@UniqId, @UserId, @ProductId, @Qty)", new Dictionary<string, object>() { 
                {"@UniqId",UId},
                {"@UserId",Session["UserId"].ToString()},
             {"@ProductId", Request.QueryString["Pid"].ToString()},
            {"@Qty", TextBox1.Text}




           

        });
           

            db.Dispose();
            Response.Write("<script>alert('Successfully Updated'); window.location='Cart.aspx';</script>");
        
    }

    //public object Qty { get; set; }
}