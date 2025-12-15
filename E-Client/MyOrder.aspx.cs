using Database.Connection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;


public partial class E_Client_MyOrder : System.Web.UI.Page
{
    private dbconector db;

    public void MyOrder()
    {
        if (Session["UserId"] != null)
        {
            

            db = new dbconector();
            var oderHistory = db.SelectList("select Orderid,EntryDate,TotalAmount from OrderTbl where Userid=@Uid", new Dictionary<string, object>()
                {
                    {"@Uid",Session["UserId"]}
                });
            if (oderHistory.ContainsKey("Data"))
            {

                DataTable dt = oderHistory["Data"] as DataTable;
                if (dt != null && dt.Rows.Count > 0)
                {
                    oderh.DataSource = dt;
                    oderh.DataBind();
                }
                Response.Write("<script>alert(Check Your OrderHistory)</script>");
            }
            else if (oderHistory.ContainsKey("Error"))
            {
                Response.Write(oderHistory.ContainsKey("Error"));
            }
            db.Dispose();
        }
        

    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            MyOrder();
        }
    }
}