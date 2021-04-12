using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SecurityBO;
using SecurityBL;
using System.Data;
using InventoryBL;
using InventoryBO;

namespace EnterpriseResourcePlanning.Controllers.InventoryManagment.OrderManagement
{
    public class ECommOrderController : Controller
    {
        // GET: ECommOrder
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
            objSecZoneGateBO.FormId = /*130088*/ 10113;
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
        public ActionResult LoadOrder()
        {
            CartBL objCartBL = new CartBL();
            return Json(objCartBL.LoadOrder(), JsonRequestBehavior.AllowGet);
        }
        public ActionResult EditOrder(string id)
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            OrderBO objOrderBO = new OrderBO();
            objOrderBO.Id = Convert.ToInt32(id);
            CartBL objCartBL = new CartBL();
            DataSet ds = objCartBL.LoadOrderById(objOrderBO);
            ViewData["Order"] = ds;
            return View();
        }
        [HttpPost]
        public ActionResult UpdateOrderStatus(FormCollection collection)
        {
            OrderBO objOrderBO = new OrderBO();
            objOrderBO.Id = Convert.ToInt32(collection["hdId"]);
            objOrderBO.Status = Convert.ToInt32(collection["Status"]);
            objOrderBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            objOrderBO.ModifiedDate = System.DateTime.Now;
            CartBL objCartBL = new CartBL();
            objCartBL.UpdateOrderStatus(objOrderBO);
            return RedirectToAction("Index", "ECommOrder");
        }

    }
}