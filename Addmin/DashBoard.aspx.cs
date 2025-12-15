using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Addmin_DashBoard : System.Web.UI.Page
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
    // Start Today Report //
    void TodayEarn()
    {
        DateTime today = DateTime.Today;
        mycon();
        cmd = new SqlCommand("select * from OrderTbl where  CONVERT(date,EntryDate) = @EntryDate", con);
        cmd.Parameters.AddWithValue("@EntryDate", today);
        da = new SqlDataAdapter(cmd);
        ds = new DataSet();
        da.Fill(ds);
        if (ds.Tables[0].Rows.Count > 0)
        {
            decimal TodayEarn = 0;
            int Earn = ds.Tables[0].Rows.Count;
            for (int i = 0; i < Earn; i++)
            {
                TodayEarn += Convert.ToDecimal(ds.Tables[0].Rows[i]["TotalAmount"].ToString());
            }

            TodayEarnning.Text = "Rs." + TodayEarn.ToString();


        }
        con.Close();
    }
    void TodayOrder()
    {
        DateTime today = DateTime.Today;
        mycon();
        cmd = new SqlCommand("select * from OrderTbl where  CONVERT(date,EntryDate) = @EntryDate", con);
        cmd.Parameters.AddWithValue("@EntryDate", today);
        da = new SqlDataAdapter(cmd);
        ds = new DataSet();
        da.Fill(ds);
        if (ds.Tables[0].Rows.Count > 0)
        {
            int RowCount = ds.Tables[0].Rows.Count;
            TOrder.Text = Convert.ToString(RowCount);




        }
        con.Close();
    }
    void TodayNewUser()
    {
        DateTime today = DateTime.Today;

        mycon();
        cmd = new SqlCommand("SELECT * FROM RegTbl WHERE CONVERT(date, EntryDate) = @EntryDate", con);
        cmd.Parameters.AddWithValue("@EntryDate", today);
        da = new SqlDataAdapter(cmd);
        ds = new DataSet();
        da.Fill(ds);
        int userCount = ds.Tables[0].Rows.Count;
        NewUsers.Text = userCount.ToString();
        con.Close();
    }

    // End Today Report //

    // Start Month Report // 
    void MonthIncome()
    {
        string month = DateTime.Today.ToString("yyyy-MM");
        mycon();
        cmd = new SqlCommand("select * from OrderTbl where convert(varchar(7), EntryDate, 120) = @EntryDate", con);
        cmd.Parameters.AddWithValue("@EntryDate", month);
        da = new SqlDataAdapter(cmd);
        ds = new DataSet();
        da.Fill(ds);
        if (ds.Tables[0].Rows.Count > 0)
        {
            decimal MonthEarn = 0;
            int Earn = ds.Tables[0].Rows.Count;
            for (int i = 0; i < Earn; i++)
            {
                MonthEarn += Convert.ToDecimal(ds.Tables[0].Rows[i]["TotalAmount"].ToString());
            }

            MIncome.Text = "Rs." + MonthEarn.ToString();


        }
        con.Close();
    }
    void MonthOrder()
    {
        string month = DateTime.Today.ToString("yyyy-MM");
        mycon();
        cmd = new SqlCommand("select * from OrderTbl where convert(varchar(7), EntryDate, 120) = @EntryDate", con);
        cmd.Parameters.AddWithValue("@EntryDate", month);
        da = new SqlDataAdapter(cmd);
        ds = new DataSet();
        da.Fill(ds);
        if (ds.Tables[0].Rows.Count > 0)
        {
            int RowCount = ds.Tables[0].Rows.Count;
            MOrder.Text = Convert.ToString(RowCount);




        }
        con.Close();

    }
    void MonthUser()
    {
        string month = DateTime.Today.ToString("yyyy-MM");

        mycon();
        cmd = new SqlCommand("SELECT * FROM RegTbl where  CONVERT(varchar(7), EntryDate, 120) = @EntryDate", con);
        cmd.Parameters.AddWithValue("@EntryDate", month);
        da = new SqlDataAdapter(cmd);
        ds = new DataSet();
        da.Fill(ds);
        int user = ds.Tables[0].Rows.Count;
        MUser.Text = user.ToString();
        con.Close();
    }
     
    // Month End // 
     // year report Star // 
    void YearIncome()
    {
       string year = DateTime.Today.ToString("yyyy");
        mycon();
        cmd = new SqlCommand("SELECT * FROM OrderTbl WHERE YEAR(EntryDate) = YEAR(@EntryDate)", con);
        cmd.Parameters.AddWithValue("@EntryDate", year);
        da = new SqlDataAdapter(cmd);
        ds = new DataSet();
        da.Fill(ds);
        if (ds.Tables[0].Rows.Count > 0)
        {
            decimal YearEarn = 0;
            int Earn = ds.Tables[0].Rows.Count;
            for (int i = 0; i < Earn; i++)
            {
                YearEarn += Convert.ToDecimal(ds.Tables[0].Rows[i]["TotalAmount"].ToString());
            }

            YIncome.Text = "Rs." + YearEarn.ToString();


        }
        con.Close();
    } 
    void YearOrder()
    {
        string year = DateTime.Today.ToString("yyyy");
        mycon();
        cmd = new SqlCommand("SELECT * FROM OrderTbl WHERE YEAR(EntryDate) = YEAR(@EntryDate)", con);
        cmd.Parameters.AddWithValue("@EntryDate", year);
        da = new SqlDataAdapter(cmd);
        ds = new DataSet();
        da.Fill(ds);
        if (ds.Tables[0].Rows.Count > 0)
        {
            int RowCount = ds.Tables[0].Rows.Count;
            YOrder.Text = Convert.ToString(RowCount);




        }
        con.Close();
    }
    void YearUser()
    {
        string year = DateTime.Today.ToString("yyyy");
        mycon();
        cmd = new SqlCommand("SELECT * FROM RegTbl WHERE YEAR(EntryDate) = YEAR(@EntryDate)", con);
        cmd.Parameters.AddWithValue("@EntryDate", year);
        da = new SqlDataAdapter(cmd);
        ds = new DataSet();
        da.Fill(ds);
        int user = ds.Tables[0].Rows.Count;
        Yuser.Text = user.ToString();
       
        con.Close();
    }
    // Year Report End // 
    protected void Page_Load(object sender, EventArgs e)
    {
        // Today 
        TodayEarn();
        TodayOrder();
        TodayNewUser();
       // Monthh 
        MonthIncome();
        MonthOrder();
        MonthUser();
        // year 
        YearIncome();
        YearOrder();
        YearUser();
     
    }
}