using Database.Connection;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class E_Client_OrderInvoice : System.Web.UI.Page
{
    private dbconector db;

    public void InvoiceFill()
    {
        if (Session["UserId"] != null && Request.QueryString["oid"] != null)
        {
            string billNo = Request.QueryString["oid"].ToString();
            db = new dbconector();
            var Bill = db.SelectList("select ot.BillNo,ot.EntryDate,st.Name as UserName,st.Address,st.AltemateMobile,st.Mobile,ott.Price,ott.Quntity,pt.Name as ProductName, (ott.Price*ott.Quntity)as Total from OrderTbl as ot inner join ShipTbl as st on ot.Userid=st.UserId inner join OrderDetails as ott on ot.Orderid=ott.OrderId inner join ProductTbl as pt on ott.ProductId=pt.ProductId  where ot.UserId=@UId AND ot.Orderid=@Oid", new Dictionary<string, object>() {
                {"@UId",Session["UserId"]},
                     {"@Oid",billNo}
            });
            DataTable dt = Bill["Data"] as DataTable;

            if (Bill.ContainsKey("Data"))
            {
                if (dt.Rows.Count>0)
	{
		               lBLBill.Text = dt.Rows[0]["BillNo"].ToString();
                       lBLDate.Text = dt.Rows[0]["EntryDate"].ToString();
                     ShiName.Text = dt.Rows[0]["UserName"].ToString();
                          ShipMob.Text = dt.Rows[0]["Mobile"].ToString();
                          ShiAddress.Text = dt.Rows[0]["Address"].ToString();
                          AltMob.Text = dt.Rows[0]["AltemateMobile"].ToString();

                    

                          GTotal.Text = dt.Rows[0]["Total"].ToString();
	}
                InvBill.DataSource = Bill["Data"] as DataTable;
                InvBill.DataBind();
            }
            else if (Bill.ContainsKey("Error"))
            {
                Response.Write(Bill.ContainsKey("Error"));
            }
            db.Dispose();
        }
       
        }


    
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            InvoiceFill();
       
        }
            
        
    }

}