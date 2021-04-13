using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using InventoryBL;
using InventoryBO;
using SecurityBO;
using SecurityBL;
using System.Data;

namespace EnterpriseResourcePlanning.Controllers.InventoryManagment.ItemManagement
{
    public class ProductDiscountController : Controller
    {
        // GET: ProductDiscount
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            HttpCookie cookie = new HttpCookie("StoredURLFromLastSession");
            cookie["LastVisited"] = "ProductDiscount";
            cookie.Expires = DateTime.Now.AddDays(1);
            Response.Cookies.Add(cookie);
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10125;
            SecZoneGateBL objSecZoneGateBL = new SecZoneGateBL();
            DataSet dsLeftMenuSecurity = objSecZoneGateBL.LoadSecLeftMenu(objSecZoneGateBO);
            DataTable dtSecurity = dsLeftMenuSecurity.Tables[2];
            ViewData["dsLoadMenu"] = dsLeftMenuSecurity;
            if (dtSecurity.Rows.Count > 0)
            {
                Session["AddRight"] = dtSecurity.Rows[0]["AddRight"].ToString();
                Session["EditRight"] = dtSecurity.Rows[0]["EditRight"].ToString();
                Session["DeleteRight"] = dtSecurity.Rows[0]["DeleteRight"].ToString();
                Session["ViewRight"] = dtSecurity.Rows[0]["ViewRight"].ToString();
                Session["PrintRight"] = dtSecurity.Rows[0]["PrintRight"].ToString();

                ViewData["leftmenuOpen"] = dtSecurity.Rows[0]["ModuleName"].ToString();
                ViewData["leftmenu"] = dtSecurity.Rows[0]["FormName"].ToString();
            }
            //ProductDiscountBL objProductDiscountBL = new ProductDiscountBL();
            //return View(objProductDiscountBL.LoadProductDiscountLookup().ToList());
            return View();
        }
        [HttpGet]
        public ActionResult LoadProductDiscount()
        {
            ProductDiscountBL ProductDiscountBL = new ProductDiscountBL();
            return Json(ProductDiscountBL.LoadProductDiscount(), JsonRequestBehavior.AllowGet);
        }
        public ActionResult AddProductCoupon()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            HttpCookie cookie = new HttpCookie("StoredURLFromLastSession");
            cookie["LastVisited"] = "ProductDiscount/AddProductCoupon";
            cookie.Expires = DateTime.Now.AddDays(1);
            Response.Cookies.Add(cookie);
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10125;
            SecZoneGateBL objSecZoneGateBL = new SecZoneGateBL();
            DataSet dsLeftMenuSecurity = objSecZoneGateBL.LoadSecLeftMenu(objSecZoneGateBO);
            DataTable dtSecurity = dsLeftMenuSecurity.Tables[2];
            ViewData["dsLoadMenu"] = dsLeftMenuSecurity;
            if (dtSecurity.Rows.Count > 0)
            {
                Session["AddRight"] = dtSecurity.Rows[0]["AddRight"].ToString();
                Session["EditRight"] = dtSecurity.Rows[0]["EditRight"].ToString();
                Session["DeleteRight"] = dtSecurity.Rows[0]["DeleteRight"].ToString();
                Session["ViewRight"] = dtSecurity.Rows[0]["ViewRight"].ToString();
                Session["PrintRight"] = dtSecurity.Rows[0]["PrintRight"].ToString();

                ViewData["leftmenuOpen"] = dtSecurity.Rows[0]["ModuleName"].ToString();
                ViewData["leftmenu"] = dtSecurity.Rows[0]["FormName"].ToString();
            }
            ProductDiscountBL objProductDiscountBL = new ProductDiscountBL();
            return View(objProductDiscountBL.LoadProductDiscountLookup().ToList());
        }
        [HttpPost]
        public ActionResult SaveProductCouponDetail(FormCollection collection)
        {
            ProductDiscountBO ProductDiscountBO = new ProductDiscountBO();
            ProductDiscountBO.DiscountPerFlat = collection["DiscountPerFlat"];
            ProductDiscountBO.Amount = Convert.ToDouble(collection["Amount"]);
            ProductDiscountBO.CouponCode = collection["CouponCode"];
            ProductDiscountBO.CouponExpiry = Convert.ToDateTime(collection["CouponExpiry"]);
            if (collection["OneTime"] == null)
            {
                ProductDiscountBO.OneTime = 0;
            }
            else if (collection["OneTime"].ToString() == "on")
            {
                ProductDiscountBO.OneTime = 1;
            }
            if (collection["MultipleTime"] == null)
            {
                ProductDiscountBO.MultipleTime = 0;
            }
            else if (collection["MultipleTime"].ToString() == "on")
            {
                ProductDiscountBO.MultipleTime = 1;
            }
            if (collection["ApplyOnCart"] == null)
            {
                ProductDiscountBO.ApplyOnCart = 0;
            }
            else if (collection["ApplyOnCart"].ToString() == "on")
            {
                ProductDiscountBO.ApplyOnCart = 1;
            }
            if (collection["ApplyOnProduct"] == null)
            {
                ProductDiscountBO.ApplyOnProduct = 0;
            }
            else if (collection["ApplyOnProduct"].ToString() == "on")
            {
                ProductDiscountBO.ApplyOnProduct = 1;
            }
            if (collection["Status"] == null)
            {
                ProductDiscountBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                ProductDiscountBO.Status = 1;
            }
            ProductDiscountBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            ProductDiscountBO.CreatedDate = System.DateTime.Now;
            ProductDiscountBL ProductDiscountBL = new ProductDiscountBL();

            DataTable dtProductDiscount = new DataTable();
            dtProductDiscount.Columns.Add("ItemId", typeof(int));

            
            string[] arrItemId = collection["txtdItemId[]"].Split(',');

            for (int i = 0; i < arrItemId.Length; i++)
            {
                dtProductDiscount.Rows.Add(

                    Convert.ToInt32(arrItemId[i].ToString())
                    ) ;
            }
            ProductDiscountBL objProductDiscountBL = new ProductDiscountBL();
            objProductDiscountBL.SaveProductDiscount(ProductDiscountBO, dtProductDiscount);
            return RedirectToAction("Index", "ProductDiscount");
        }
    }
}