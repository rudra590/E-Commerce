using Database.Connection;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class E_Client_Shiping : System.Web.UI.Page
{
    private dbconector db;
    public void Addressrep()
    {
        if (Session["UserId"] != null)
        {
            db = new dbconector();
            var shiAddress = db.SelectList("select Address,Mobile,Email from RegTbl where UserId=@Uid", new Dictionary<string, object>() {
          {"@Uid",Session["UserId"].ToString()}
        });
            if (shiAddress.ContainsKey("Data"))
            {
                repAddress.DataSource = shiAddress["Data"] as DataTable;
                repAddress.DataBind();
            }
            else if (shiAddress.ContainsKey("Error"))
            {
                Response.Write(shiAddress.ContainsKey("Error"));
            }
            db.Dispose();
        }
    }
    public void NewAddress()
    {
        if (Session["UserId"] != null)
        {
            db = new dbconector();
            var shiNewAddress = db.SelectList("select ShippingId,Address,Mobile,AltemateMobile,Landmark from ShipTbl where UserId=@Uid", new Dictionary<string, object>() {
          {"@Uid",Session["UserId"].ToString()}
        });
            if (shiNewAddress.ContainsKey("Data"))
            {
                repNewAddress.DataSource = shiNewAddress["Data"] as DataTable;
                repNewAddress.DataBind();
            }
            else if (shiNewAddress.ContainsKey("Error"))
            {
                Response.Write(shiNewAddress.ContainsKey("Error"));
            }
            db.Dispose();
        }
    }
    public void OrderSummery()
    {
        if (Session["UserId"] != null)
        {
            db = new dbconector();
            var Oredersumerry = db.SelectList("select  ct.Qty,ct.CartId, pt.ProductId,(ct.Qty*pt.Price)as Total,pt.Price, pt.Name,pt.Photo,ct.UserId from CartTbl as ct inner join ProductTbl as pt on ct.ProductId=pt.ProductId  where ct.UserId=@Uid GROUP BY  pt.ProductId,pt.Name, pt.Price, pt.Photo, ct.UserId,ct.Qty,ct.CartId ", new Dictionary<string, object>()
                {
                    {"@Uid",Session["UserId"].ToString()}
                });
            if (Oredersumerry.ContainsKey("Data"))
            {
                repOrderSum.DataSource = Oredersumerry["Data"] as DataTable;
                repOrderSum.DataBind();
            }
            else if (Oredersumerry.ContainsKey("Error"))
            {
                Response.Write(Oredersumerry.ContainsKey("Error"));
            }
            db.Dispose();
        }
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            Addressrep();
            NewAddress();
            OrderSummery();
            SummeryTotal();
            PaymentTotal();
        }

    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        AddressPnl.Visible = true;
        Panel1.Visible = false;
        Panel2.Visible = false;
    }
    protected void Button2_Click(object sender, EventArgs e)
    {
        AddressPnl.Visible = false;
        Panel1.Visible = true;
        Panel2.Visible = false;
    }
    protected void Button3_Click(object sender, EventArgs e)
    {
        Panel2.Visible = true;
        Panel1.Visible = false;
        AddressPnl.Visible = false;
    }
    protected void Button4_Click(object sender, EventArgs e)
    {
        AddressPnl.Visible = true;
        Panel2.Visible = false;
        Panel1.Visible = false;
    }
    public void SummeryTotal()
    {
        if (Session["UserId"] != null)
        {
            decimal Subtotal =0;
            db = new dbconector();
            var Total = db.SelectList("select sum(ct.Qty*pt.Price) as Grandtotal  from CartTbl as ct inner join ProductTbl as pt  on ct.ProductId=pt.ProductId where ct.UserId=@Uid", new Dictionary<string, object>()
            {
                {"@Uid",Session["UserId"].ToString()}
            });
            if (Total.ContainsKey("Data"))
            {
                DataTable dtTotal = Total["Data"] as DataTable;

                if (dtTotal.Rows.Count > 0)
                {
                    Subtotal = Convert.ToDecimal(dtTotal.Rows[0]["Grandtotal"]);
                    subtotalLbl.Text = Subtotal.ToString();

                    decimal shiping = 50;
                    decimal grandTotal = Subtotal + shiping;
                    GrandTotal.Text = grandTotal.ToString();
                }
                db.Dispose();

            }

        }

    }
    public void PaymentTotal()
    {
        if (Session["UserId"] != null)
        {

            db = new dbconector();
            var Total1 = db.SelectList("select sum(ct.Qty*pt.Price) as Grandtotal  from CartTbl as ct inner join ProductTbl as pt  on ct.ProductId=pt.ProductId where ct.UserId=@Uid", new Dictionary<string, object>()
            {
                {"@Uid",Session["UserId"].ToString()}
            });
            if (Total1.ContainsKey("Data"))
            {
                DataTable dtTotal = Total1["Data"] as DataTable;

                if (dtTotal.Rows.Count > 0)
                {
                    decimal Subtotal = Convert.ToDecimal(dtTotal.Rows[0]["Grandtotal"]);
                    subtotalLbl1.Text = Subtotal.ToString();

                    decimal shiping = 50;
                    decimal grandTotal = Subtotal + shiping;
                    GrandTotal1.Text = grandTotal.ToString();
                }
                db.Dispose();

            }

        }
    }




    protected void Button6_Click(object sender, EventArgs e)
    {
        if (Session["UserId"] != null && Session["ShippingId"] != null)
        {
            db = new dbconector();
            string BillNo = DateTime.Now.ToString("ddmmyyyymmssffff");
            string ShippingId = Session["ShippingId"].ToString();
            string Uid = Session["UserId"].ToString();
            string payment = "";
            int qty = 1;
            string payStatus = "";
            string order = "pending";
            if (RadioButton1.Checked)
            {
                payment = "pay with gapy";
                payStatus = "paid";
            }
            else if (RadioButton2.Checked)
            {
                payment = "cod";
                payStatus = "paid";

            }
            var Order = db.ExecuteQuery("Insert into OrderTbl values(@Bno,@Sid,@Uid,@Tamount,@Tqty,@Ostatus,@PStatus,@Ptype,@Edate)", new Dictionary<string, object>()
            {
                {"@Bno",BillNo},
                {"@Sid",ShippingId},
                {"@Uid",Uid},
                {"@Tamount",subtotalLbl1.Text},
                {"@Tqty",qty},
                {"@Ostatus",order},
                {"@PStatus",payStatus},
                {"@Ptype",payment},
                {"@Edate",DateTime.Now}
          





            });
            if (Order.ContainsKey("Success"))
            {
                int oId= Convert.ToInt32(Order["Success"]);
                int OrderId = 0;
                int ProId = 0;
                int price = 0;
                int qty1 = 0;
                decimal total = 0;
                //decimal total = price * qty1;
                db = new dbconector();
                var OderD = db.SelectList("select ct.Qty,ct.ProductId,pt.Price,od.Orderid,(pt.Price*ct.Qty)as total from OrderTbl as od inner join CartTbl as ct on od.Userid=ct.UserId inner join ProductTbl as pt on ct.ProductId=pt.ProductId where ct.UserId=@Uid", new Dictionary<string, object>()
                    {
                      {"@Uid",Session["UserId"]}
                   });
                DataTable dt = OderD["Data"] as DataTable;

                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        OrderId = Convert.ToInt32(dt.Rows[i]["Orderid"].ToString());
                        ProId = Convert.ToInt32(dt.Rows[i]["ProductId"].ToString());
                        price = Convert.ToInt32(dt.Rows[i]["Price"]);
                        qty1 = Convert.ToInt32(dt.Rows[i]["Qty"]);
                        total = Convert.ToDecimal(dt.Rows[i]["total"]);

                        var OrderDetail = db.ExecuteQuery("Insert Into OrderDetails values(@OId,@Pid,@Price,@Qty,@Total)", new Dictionary<string, object>(){
                    {"@OId",OrderId},
                    {"@Pid",ProId},
                    {"@Price",price},
                    {"@Qty",qty1},
                    {"@Total",total},



                    });



                        
                    }

              
                }
               
                db.Dispose();
                Response.Write("<script>alert('SuccessFully Add Product')</script>");

            }
            else if (Order.ContainsKey("Error"))
            {
                Response.Write(Order["Error"].ToString());

            }
            
         
            db.Dispose();

            db = new dbconector();
            int uid = Convert.ToInt32(Session["UserId"]);
            var delecart = db.ExecuteQuery("Delete  from CartTbl where UserId=@Uid", new Dictionary<string, object> { 
            {"@Uid",uid}
            });
            if (delecart.ContainsKey("Success"))
            {
                Response.Write("<script>alert('Order placed & cart cleared successfully');</script>");
            }
            else
            {
                Response.Write(delecart["Error"].ToString());
            }
            db.Dispose();
        }
    }

    protected void repNewAddress_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        if (e.CommandName == "selectAddress")
        {
            string shippingId = e.CommandArgument.ToString();

            Session["ShippingId"] = shippingId;
        }
    }
}
