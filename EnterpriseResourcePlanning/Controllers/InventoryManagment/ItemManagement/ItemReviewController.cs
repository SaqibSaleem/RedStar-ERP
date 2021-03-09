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
    public class ItemReviewController : Controller
    {
        // GET: ItemReview
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            HttpCookie cookie = new HttpCookie("StoredURLFromLastSession");
            cookie["LastVisited"] = "Item";
            cookie.Expires = DateTime.Now.AddDays(1);
            Response.Cookies.Add(cookie);
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10112;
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
            return View();
        }
        [HttpGet]
        public ActionResult LoadReview()
        {
            ECommInventoryBL objResidentDomesticStaff = new ECommInventoryBL();
            return Json(objResidentDomesticStaff.LoadReview(), JsonRequestBehavior.AllowGet);
        }
        public ActionResult UpdateReview(string id)
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            
            RatingBO objRatingBO = new RatingBO();
            objRatingBO.Id = Convert.ToInt32(id);
            ECommInventoryBL objECommInventoryBL = new ECommInventoryBL();
            DataTable dt = objECommInventoryBL.LoadReviewLookup(objRatingBO);
            ViewData["Review"] = dt;
            return View();
        }
        [HttpPost]
        public ActionResult UpdateReview(FormCollection collection)
        {
            RatingBO objRatingBO = new RatingBO();
            objRatingBO.Id = Convert.ToInt32(collection["hdId"]);
            objRatingBO.Status = Convert.ToInt32(collection["Status"]);
            objRatingBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            objRatingBO.ModifiedDate = System.DateTime.Now;
            ECommInventoryBL objECommInventoryBL = new ECommInventoryBL();
            objECommInventoryBL.UpdateReview(objRatingBO);
            return RedirectToAction("Index", "ItemReview");
        }
    }
}