using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;

public partial class Addmin_OrderList : System.Web.UI.Page
{
    SqlConnection con;
    SqlCommand cmd;
    DataSet ds;
    SqlDataAdapter da;
    void mycon()
    {
        con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=|DataDirectory|\EcomerceDataBase.mdf;Integrated Security=True");
        con.Open();
    }
     void OrderList()
    {
        mycon();
        cmd = new SqlCommand("select UserID,BillNo,TotalAmount,TotalQuntity,Paymenttype,EntryDate from OrderTbl ", con);
        da = new SqlDataAdapter(cmd);
        ds = new DataSet();
        da.Fill(ds);
    
        if (ds.Tables[0].Rows.Count > 0)
        {

            GridView1.DataSource = ds;   
            GridView1.DataBind(); 
        }
        con.Close();
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            OrderList();
        }
    }
}