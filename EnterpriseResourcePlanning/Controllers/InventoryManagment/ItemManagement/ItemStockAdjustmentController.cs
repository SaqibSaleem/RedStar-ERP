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
    public class ItemStockAdjustmentController : Controller
    {
        // GET: ItemStockAdjustment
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
            objSecZoneGateBO.FormId = 10124;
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
            ItemStockAdjustmentBL objItemStockAdjustmentBL = new ItemStockAdjustmentBL();
            return View(objItemStockAdjustmentBL.LoadItemStockAdjustmentLookup().ToList());
        }
        [HttpGet]
        public ActionResult LoadItemStockAdjustment()
        {
            ItemStockAdjustmentBL ItemStockAdjustmentBL = new ItemStockAdjustmentBL();
            return Json(ItemStockAdjustmentBL.LoadItemStockAdjustment(), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult LoadItemStockAdjustmentById(string id)
        {
            ItemStockAdjustmentBO ItemStockAdjustmentBO = new ItemStockAdjustmentBO();
            ItemStockAdjustmentBO.Id = Convert.ToInt32(id);
            ItemStockAdjustmentBL ItemStockAdjustmentBL = new ItemStockAdjustmentBL();
            return Json(ItemStockAdjustmentBL.LoadItemStockAdjustmentById(ItemStockAdjustmentBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult DeleteItemStockAdjustment(string id)
        {
            ItemStockAdjustmentBO ItemStockAdjustmentBO = new ItemStockAdjustmentBO();
            ItemStockAdjustmentBO.Id = Convert.ToInt32(id);
            ItemStockAdjustmentBL ItemStockAdjustmentBL = new ItemStockAdjustmentBL();
            return Json(ItemStockAdjustmentBL.DeleteItemStockAdjustment(ItemStockAdjustmentBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult SaveItemStockAdjustment(FormCollection collection)
        {
            ItemStockAdjustmentBO ItemStockAdjustmentBO = new ItemStockAdjustmentBO();
            ItemStockAdjustmentBO.ItemId =Convert.ToInt32(collection["ItemId"]);
            ItemStockAdjustmentBO.ItemCode = collection["ItemCode"];
            ItemStockAdjustmentBO.ReasonId = Convert.ToInt32(collection["ReasonId"]);
            ItemStockAdjustmentBO.Reason = collection["Reason"];
            ItemStockAdjustmentBO.Quantity =Convert.ToDouble(collection["Quantity"]);
            if (collection["Status"] == null)
            {
                ItemStockAdjustmentBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                ItemStockAdjustmentBO.Status = 1;
            }
            ItemStockAdjustmentBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            ItemStockAdjustmentBO.CreatedDate = System.DateTime.Now;

            ItemStockAdjustmentBL ItemStockAdjustmentBL = new ItemStockAdjustmentBL();
            return Json(ItemStockAdjustmentBL.SaveItemStockAdjustment(ItemStockAdjustmentBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult UpdateItemStockAdjustment(FormCollection collection)
        {
            ItemStockAdjustmentBO ItemStockAdjustmentBO = new ItemStockAdjustmentBO();
            ItemStockAdjustmentBO.Id = Convert.ToInt32(collection["hdId"]);
            ItemStockAdjustmentBO.ItemId = Convert.ToInt32(collection["ItemId"]);
            ItemStockAdjustmentBO.ItemCode = collection["ItemCode"];
            ItemStockAdjustmentBO.ReasonId = Convert.ToInt32(collection["ReasonId"]);
            ItemStockAdjustmentBO.Reason = collection["Reason"];
            ItemStockAdjustmentBO.Quantity = Convert.ToDouble(collection["Quantity"]);
            if (collection["Status"] == null)
            {
                ItemStockAdjustmentBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                ItemStockAdjustmentBO.Status = 1;
            }
            ItemStockAdjustmentBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            ItemStockAdjustmentBO.ModifiedDate = System.DateTime.Now;

            ItemStockAdjustmentBL ItemStockAdjustmentBL = new ItemStockAdjustmentBL();
            return Json(ItemStockAdjustmentBL.UpdateItemStockAdjustment(ItemStockAdjustmentBO), JsonRequestBehavior.AllowGet);

        }
    }
}