using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Database.Connection;
using System.Configuration;
using System.Data;


public partial class E_Client_Shop : System.Web.UI.Page
{
    private dbconector db;



 //      All  PRODUCT Fill
    public void productFill()
    {
        db = new dbconector();
        var product = db.SelectList("Select * from  ProductTbl", new Dictionary<string, object>());
        if (product.ContainsKey("Data"))
        {
            rptProduct.DataSource = product["Data"] as DataTable;
            rptProduct.DataBind();
        }
        else if (product.ContainsKey("Error"))
        {
            Response.Write(product.ContainsKey("Error"));
        }
        db.Dispose();
    }


    // All Category
    public void catproductFill()
    {
        if (Request.QueryString["Subid"] != null)
        {
             db = new dbconector();
            var SubProduct = db.SelectList("Select * from SubCategoryTbl Where SubCategory=@SId", new Dictionary<string, object>() { 
                {"@SId",Request.QueryString["Subid"].ToString()}
            });
            if (SubProduct.ContainsKey("Data"))
            {
                rptSubCat.DataSource = SubProduct["Data"] as DataTable;
                rptSubCat.DataBind();
            }
            else if (SubProduct.ContainsKey("Error"))
            {
                Response.Write(SubProduct.ContainsKey("Error"));
            }
        }
        if (Request.QueryString["CatId"] != null)
        {
            db = new dbconector();
            var catProduct = db.SelectList("Select * from ProductTbl Where CategoryId=@CatId", new Dictionary<string, object>() { 
                {"@CatId",Request.QueryString["CatId"].ToString()}
            });
            if (catProduct.ContainsKey("Data"))
            {
                rptProduct.DataSource = catProduct["Data"] as DataTable;
                rptProduct.DataBind();
            }
            else if (catProduct.ContainsKey("Error"))
            {
                Response.Write(catProduct.ContainsKey("Error"));
            }
        }
        db.Dispose();
    }

    // All SubCategory
    public void SubCateFILL()
    {

        if (Request.QueryString["SubId"] != null)
        {
            db = new dbconector();
            var sub = db.SelectList("select * from   ProductTbl where SubCategoryId=@SubCateId", new Dictionary<string, object>()
                {
                {"@SubCateId",Request.QueryString["SubId"].ToString()}
                });

                 if (sub.ContainsKey("Data"))
            {
                rptProduct.DataSource = sub["Data"] as DataTable;
                rptProduct.DataBind();
            }
            else if (sub.ContainsKey("Error"))
            {
                Response.Write(sub.ContainsKey("Error"));
            }

               


        }


        if (Request.QueryString["CatId"] != null)
        {
            db = new dbconector();
            var SubCate = db.SelectList("select * from SubCategoryTbl Where CategoryId=@CatId" , new Dictionary<string, object>()
        {
                {"@CatId",Request.QueryString["CatId"].ToString()}
        });

            if (SubCate.ContainsKey("Data"))
            {
                rptSubCat.DataSource = SubCate["Data"] as DataTable;
                rptSubCat.DataBind();
            }
            else if (SubCate.ContainsKey("Error"))
            {
                Response.Write(SubCate.ContainsKey("Error"));
            }

           
           
        }

        db.Dispose();
      
    }
  public void SubCatName()
    {
        if (Request.QueryString["SubId"] != null)
        {
            db = new dbconector();
            var subid = db.SelectList("select * from ThirdCategoryTbl where SubCategoryId=@SubSideId ", new Dictionary<string, object>()
                {
                {"@SubSideId",Request.QueryString["SubId"].ToString()}

                });
            if (subid.ContainsKey("Data"))
            {
                RptThird.DataSource = subid["Data"] as DataTable;
                RptThird.DataBind();
            }
            else if (subid.ContainsKey("Error"))
            {
                Response.Write(subid.ContainsKey("Error"));
            }
        }
    }



    // All ThirdCategory
    public void ThirdCategoryFill()
{
    if (Request.QueryString["ThirdId"] != null)  
    {
        db = new dbconector();
        var ThirdCat = db.SelectList("Select * from ProductTbl where ThirdCategoryId=@Tid",
            new Dictionary<string, object>()
            {
                {"@Tid",Request.QueryString["ThirdId"].ToString()}
            });

        if (ThirdCat.ContainsKey("Data"))
        {
            rptProduct.DataSource = ThirdCat["Data"] as DataTable;
            rptProduct.DataBind();
        }
        else if (ThirdCat.ContainsKey("Error"))
        {
            Response.Write(ThirdCat.ContainsKey("Error"));
        }
        db.Dispose();
    }
      
    if (Request.QueryString["CatId"] != null)   
    {
        db = new dbconector();
        var Tid = db.SelectList("select * from ThirdCategoryTbl Where CategoryId=@CatId",
            new Dictionary<string, object>()
            {
                {"@CatId",Request.QueryString["CatId"].ToString()}
            });

        if (Tid.ContainsKey("Data"))
        {
            RptThird.DataSource = Tid["Data"] as DataTable;
            RptThird.DataBind();
        }
        else if (Tid.ContainsKey("Error"))
        {
            Response.Write(Tid.ContainsKey("Error"));
        }
        db.Dispose();
    }
   

}
    public void thirdCat()
    {
        if (Request.QueryString["ThirdId"] != null)
        {
            db = new dbconector();
            var ThirdCat = db.SelectList("select * from ThirdCategoryTbl where SubCategoryId=@SubSideId ", new Dictionary<string, object>()
                {
                {"@SubSideId",Request.QueryString["ThirdId"].ToString()}

                });
            if (ThirdCat.ContainsKey("Data"))
            {
                RptThird.DataSource = ThirdCat["Data"] as DataTable;
                RptThird.DataBind();
            }
            else if (ThirdCat.ContainsKey("Error"))
            {
                Response.Write(ThirdCat.ContainsKey("Error"));
            }
        }
    }

    public void ThirdCatName()
    {
        if (Request.QueryString["ThirdId"] != null)
        {
            db = new dbconector();
            var subid = db.SelectList("select * from ThirdCategoryTbl where SubCategoryId=@SubSideId ", new Dictionary<string, object>()
                {
                {"@SubSideId",Request.QueryString["ThirdId"].ToString()}

                });
            if (subid.ContainsKey("Data"))
            {
                RptThird.DataSource = subid["Data"] as DataTable;
                RptThird.DataBind();
            }
            else if (subid.ContainsKey("Error"))
            {
                Response.Write(subid.ContainsKey("Error"));
            }
        }
    }
    
   // low to hig 
    public void PriceAsc()
    {
        if (Request.QueryString["CatId"] != null)
        {
            
        if (DropDownList1.SelectedValue == "1")
        {
            db = new dbconector();
            var CatPro = db.SelectList("Select * from ProductTbl where CategoryId=@Cid Order by Price Asc", new Dictionary<string, object>()
                    {
                        {"@Cid",Request.QueryString["CatId"].ToString()}
                    });
            if (CatPro.ContainsKey("Data"))
            {
                rptProduct.DataSource = CatPro["Data"] as DataTable;
                rptProduct.DataBind();
            }
            else if (CatPro.ContainsKey("Error"))
            {
                Response.Write(CatPro.ContainsKey("Error"));
            }
            db.Dispose();
        }

        }
         if (Request.QueryString["SubId"] != null)
        {
            if (DropDownList1.SelectedValue == "1")
        {
            db = new dbconector();
            var SubCatPro = db.SelectList("Select * from ProductTbl where SubCategoryId=@SubCid Order by Price Asc", new Dictionary<string, object>()
                    {
                        {"@SubCid",Request.QueryString["SubId"].ToString()}
                    });
            if (SubCatPro.ContainsKey("Data"))
            {
                rptProduct.DataSource = SubCatPro["Data"] as DataTable;
                rptProduct.DataBind();
            }
            else if (SubCatPro.ContainsKey("Error"))
            {
                Response.Write(SubCatPro.ContainsKey("Error"));
            }
            db.Dispose();
        }
        }
         if (Request.QueryString["ThirdId"] !=null)
         {
             if (DropDownList1.SelectedValue == "1")
        {
            db = new dbconector();
            var ThirdCatPro = db.SelectList("Select * from ProductTbl where ThirdCategoryId=@ThirdCid Order by Price Asc", new Dictionary<string, object>()
                    {
                        {"@ThirdCid",Request.QueryString["ThirdId"].ToString()}
                    });
            if (ThirdCatPro.ContainsKey("Data"))
            {
                rptProduct.DataSource = ThirdCatPro["Data"] as DataTable;
                rptProduct.DataBind();
            }
            else if (ThirdCatPro.ContainsKey("Error"))
            {
                Response.Write(ThirdCatPro.ContainsKey("Error"));
            }
        }
             db.Dispose();

         }

    }
    //  high To low
    public void PriceDesc()
 {
     if (Request.QueryString["CatId"] != null)
     {
                 if (DropDownList1.SelectedValue == "2")
        {
            db = new dbconector();
            var CatPro = db.SelectList("Select * from ProductTbl where CategoryId=@Cid Order by Price Desc", new Dictionary<string, object>()
                    {
                        {"@Cid",Request.QueryString["CatId"].ToString()}
                    });
            if (CatPro.ContainsKey("Data"))
            {
                rptProduct.DataSource = CatPro["Data"] as DataTable;
                rptProduct.DataBind();
            }
            else if (CatPro.ContainsKey("Error"))
            {
                Response.Write(CatPro.ContainsKey("Error"));
            }
            db.Dispose();
        }
     }
     if (Request.QueryString["SubId"] != null)
     {
         if (DropDownList1.SelectedValue == "2")
         {
             db = new dbconector();
             var SubCatPro = db.SelectList("Select * from ProductTbl where SubCategoryId=@SubCid Order by Price Desc", new Dictionary<string, object>()
                    {
                        {"@SubCid",Request.QueryString["SubId"].ToString()}
                    });
             if (SubCatPro.ContainsKey("Data"))
             {
                 rptProduct.DataSource = SubCatPro["Data"] as DataTable;
                 rptProduct.DataBind();
             }
             else if (SubCatPro.ContainsKey("Error"))
             {
                 Response.Write(SubCatPro.ContainsKey("Error"));
             }
             db.Dispose();
         }
     }
     if (Request.QueryString["ThirdId"] != null)
     {
         if (DropDownList1.SelectedValue == "2")
         {
             db = new dbconector();
             var ThirdCatPro = db.SelectList("Select * from ProductTbl where ThirdCategoryId=@ThirdCid Order by Price Desc", new Dictionary<string, object>()
                    {
                        {"@ThirdCid",Request.QueryString["ThirdId"].ToString()}
                    });
             if (ThirdCatPro.ContainsKey("Data"))
             {
                 rptProduct.DataSource = ThirdCatPro["Data"] as DataTable;
                 rptProduct.DataBind();
             }
             else if (ThirdCatPro.ContainsKey("Error"))
             {
                 Response.Write(ThirdCatPro.ContainsKey("Error"));
             }
         }
         db.Dispose();

     }
 }


    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        
       
            productFill();
            catproductFill();
            SubCateFILL();
            ThirdCatName();
            ThirdCategoryFill();
            SubCatName();
            thirdCat();
            PriceAsc();
            PriceDesc();
                
         

        }
    
}