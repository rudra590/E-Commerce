using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Database.Connection;    
using System.Configuration;

public partial class E_Client_ClientMasterPage : System.Web.UI.MasterPage
{
    private dbconector db;
   



    public void FillMenu()
    {

        db = new dbconector();
        var MenuData = db.SelectList("select * from CategoryTbl", new Dictionary<string, object>());
        if (MenuData.ContainsKey("Data"))
        {
            rtpMunu.DataSource = MenuData["Data"] as DataTable;
            rtpMunu.DataBind();
        }
        else if (MenuData.ContainsKey("Error"))
        {
            Response.Write(MenuData.ContainsKey("Error"));
        }

        db.Dispose();
    }

    public void CatFillDrop()
    {
        db = new dbconector();
        var CatFill = db.SelectList("select * from CategoryTbl ", new Dictionary<string, object>());
        if (CatFill.ContainsKey("Data"))
        {
            catgoName.DataSource = CatFill["Data"] as DataTable;
            catgoName.DataBind();
        }
        else if (CatFill.ContainsKey("Error"))
        {
            Response.Write(CatFill.ContainsKey("Error"));
        }
        db.Dispose();
    }
   
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            FillMenu();
            CatFillDrop();
            if (Session["UserName"] != null)
            {
                lblUserName.Text =Session["UserName"].ToString();

                // Login hone par Registration/Login link hide kar do
                reg.Visible = false;
                Panel1.Visible = true;

            }
            else
            {
                // Agar login nahi hua
                reg.Visible = true;
                Panel1.Visible = false;

            }

        }
        if (!IsPostBack)
        {
        Addtocart();
            
        }

    }


    

    protected void catgoName_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        Repeater RSub = e.Item.FindControl("RepSub") as Repeater;
        HiddenField HSub= e.Item.FindControl("SubCate") as HiddenField;
        db = new dbconector();
        var SubdData = db.SelectList("select * from SubCategoryTbl where CategoryId=@Cid", new Dictionary<string, object>() { 
            {"@Cid",HSub.Value}        });
        if (SubdData.ContainsKey("Data"))
        {
            RSub.DataSource = SubdData["Data"] as DataTable;
            RSub.DataBind();
        }
        else if (SubdData.ContainsKey("Error"))
        {
            Response.Write(SubdData.ContainsKey("Error"));
          }

            db.Dispose();
    }
  
    protected void RepSub_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        Repeater Rthird = e.Item.FindControl("ThirdCate") as Repeater;
        HiddenField HThird = e.Item.FindControl("HidThirdCate") as HiddenField;
        db = new dbconector();
        var ThirdData = db.SelectList("select * from ThirdCategoryTbl where SubCategoryId=@SubCid", new Dictionary<string, object>() { 
            {"@SubCid",HThird.Value}        });
        if (ThirdData.ContainsKey("Data"))
        {
            Rthird.DataSource = ThirdData["Data"] as DataTable;
            Rthird.DataBind();
        }
        else if (ThirdData.ContainsKey("Error"))
        {
            Response.Write(ThirdData.ContainsKey("Error"));
        }

        db.Dispose();
    }

    protected void btnLogout_Click(object sender, EventArgs e)
    {
        Session.Clear();
        reg.Visible = true;
        Panel1.Visible = false;

    }
    public void Addtocart()
    {
        if (Session["UserId"] != null)
        {
            db = new dbconector();
            var total = db.SelectList("select sum(ct.Qty*pt.Price) as Grandtotal  from CartTbl as ct inner join ProductTbl as pt  on ct.ProductId=pt.ProductId where ct.UserId=@Uid", new Dictionary<string, object>()
            {
                {"@Uid",Session["UserId"].ToString()}

            });
            if (total.ContainsKey("Data"))
            {
                DataTable dtTotal = total["Data"] as DataTable;

                if (dtTotal.Rows.Count > 0)
                {
                    Grandtotal.Text = dtTotal.Rows[0]["Grandtotal"].ToString();
                }
            }
            





            
          
            var pro = db.SelectList("select (ct.Qty*pt.Price) as subtotal, pt.ProductId, pt.Name,pt.Price,pt.Photo,ct.UserId,(select sum(ct2.Qty*pt2.Price)  from CartTbl as ct2 inner join ProductTbl as pt2 on ct2.ProductId=pt2.ProductId) as grandtotal from CartTbl as ct inner join ProductTbl as pt on ct.ProductId=pt.ProductId where ct.UserId=@Uid GROUP BY pt.ProductId,pt.Name, pt.Price, pt.Photo, ct.UserId,ct.Qty", new Dictionary<string, object>()
             
            {
                {"@Uid",Session["UserId"].ToString()}

            });
            if (pro.ContainsKey("Data"))
            {
                reptemyCart.DataSource = pro["Data"] as DataTable;
                reptemyCart.DataBind();
    
            }
            else if (pro.ContainsKey("Error"))
            {
                Response.Write(pro.ContainsKey("Error"));
            }
            db.Dispose();
        }
    }

  
}
