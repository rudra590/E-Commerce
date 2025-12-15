using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Database.Connection;
using System.Configuration;

public partial class E_Client_Cart : System.Web.UI.Page
{
    private dbconector db;

    public void AddProFill()
    {
        if (Session["UserId"] != null)
        {

            db = new dbconector();

            var pro = db.SelectList("select  ct.Qty,ct.CartId, pt.ProductId,(ct.Qty*pt.Price)as Total,pt.Price, pt.Name,pt.Photo,ct.UserId from CartTbl as ct inner join ProductTbl as pt on ct.ProductId=pt.ProductId  where ct.UserId=@Uid GROUP BY  pt.ProductId,pt.Name, pt.Price, pt.Photo, ct.UserId,ct.Qty,ct.CartId ", new Dictionary<string, object>()
            {
                {"@Uid",Session["UserId"].ToString()}

            });
            if (pro.ContainsKey("Data"))
            {
                productcart.DataSource = pro["Data"] as DataTable;
                productcart.DataBind();
            }
            else if (pro.ContainsKey("Error"))
            {
                Response.Write(pro.ContainsKey("Error"));
            }
            db.Dispose();
        }

    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            AddProFill();

        }
    }
    protected void btnUpdate_Click(object sender, EventArgs e)
    {


    }

    protected void productcart_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        // Delete

        db = new dbconector();
        
        if (e.CommandName=="Dele")
        {
            string CartId = e.CommandArgument.ToString();
            var Delete = db.ExecuteQuery("DELETE From CartTbl where CartId=@Cid", new Dictionary<string, object>()

                {
                    {"@Cid",CartId}
                });

            
            Response.Write("<script>alert('Successfully Delete');</script>");
           
            AddProFill();
           

        }

        // Update 

        if (e.CommandName == "Up")
        {
            TextBox txtqty = e.Item.FindControl("TextBox1") as TextBox;
            int Qty = Convert.ToInt32(txtqty.Text);
            String CartId = e.CommandArgument.ToString();
            Label pricelbl = e.Item.FindControl("Lbl1") as Label;
            decimal Price1 = Convert.ToDecimal(pricelbl.Text);

            decimal TotalPrice = Qty * Price1;

            if (Session["UserId"] != null)
            {

                var UpdateQty = db.ExecuteQuery("Update CartTbl set  Qty=@Qty where UserId=@Uid AND CartId=@Cid", new Dictionary<string, object>()
                {
                    {"@Uid",Session["UserId"].ToString()},
                    {"@Qty",Qty},
                    {"@Cid",CartId},
                    //{"@Total",TotalPrice}
                   

                });
                if (!UpdateQty.ContainsKey("Data"))
                {
                    Response.Write("<script>alert('Successfully Updated Your Product  ');</script>");
                    AddProFill();
                }
                else if (UpdateQty.ContainsKey("Error"))
                {
                   Response.Write("<script>alert('Error updating');</script>");
                }
                db.Dispose();

            }
        }




    }

    protected void btndelete_Click(object sender, EventArgs e)
    {
        db = new dbconector();
        foreach (RepeaterItem item in productcart.Items)
        {
            CheckBox chk = item.FindControl("Checkbox") as CheckBox;
            if (chk != null && chk.Checked)
            {
                LinkButton btn = item.FindControl("Button1") as LinkButton; 
                string cartid = btn.CommandArgument;
                db.ExecuteQuery("Delete from CartTbl Where CartId=@Cid", new Dictionary<string, object>()
                {
                    {"@Cid",cartid}
                });

            }
          
        }
        db.Dispose();
        AddProFill();
        Response.Write("<script>alert('Successfully Delete  Your Product');</script>");

        
    }

}