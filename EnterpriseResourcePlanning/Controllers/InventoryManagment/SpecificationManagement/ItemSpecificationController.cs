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

namespace EnterpriseResourcePlanning.Controllers.InventoryManagment.SpecificationManagement
{
    public class ItemSpecificationController : Controller
    {
        // GET: ItemSpecification
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            HttpCookie cookie = new HttpCookie("StoredURLFromLastSession");
            cookie["LastVisited"] = "ItemSpecification";
            cookie.Expires = DateTime.Now.AddDays(1);
            Response.Cookies.Add(cookie);
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10098;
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


            ItemSpecificationBL objItemSpecificationBL = new ItemSpecificationBL();
            DataSet ds = objItemSpecificationBL.LoadActiveItemSpecification();
            ViewData["ItemSpecification"] = ds;

           
            return View();
        }
        [HttpGet]
        public ActionResult LoadItemSpecification()
        {
            ItemSpecificationBL ItemSpecificationBL = new ItemSpecificationBL();
            return Json(ItemSpecificationBL.LoadItemSpecification(), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult SaveItemSpecification(FormCollection collection)
        {
            ItemSpecificationBO ItemSpecificationBO = new ItemSpecificationBO();
            if (collection["Status"] == null)
            {
                ItemSpecificationBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                ItemSpecificationBO.Status = 1;
            }
            ItemSpecificationBO.ItemId = Convert.ToInt32(collection["ItemId"]);
            ItemSpecificationBO.ItemName = collection["ItemName"];
            ItemSpecificationBO.SpecificationId = Convert.ToInt32(collection["SpecificationId"]);
            ItemSpecificationBO.SpecificationName = collection["SpecificationName"];
            ItemSpecificationBO.Name = collection["Name"];
            ItemSpecificationBO.Description = collection["Description"];
            ItemSpecificationBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            ItemSpecificationBO.CreatedDate = System.DateTime.Now;
            ItemSpecificationBO.ItemSpecificationValue= collection["SpecificationValue"];
            ItemSpecificationBL ItemSpecificationBL = new ItemSpecificationBL();
            return Json(ItemSpecificationBL.SaveItemSpecification(ItemSpecificationBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult LoadItemSpecificationById(string id)
        {
            ItemSpecificationBO ItemSpecificationBO = new ItemSpecificationBO();
            ItemSpecificationBO.Id = Convert.ToInt32(id);

            ItemSpecificationBL ItemSpecificationBL = new ItemSpecificationBL();
            return Json(ItemSpecificationBL.LoadItemSpecificationById(ItemSpecificationBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult DeleteItemSpecification(string id)
        {
            ItemSpecificationBO ItemSpecificationBO = new ItemSpecificationBO();
            ItemSpecificationBO.Id = Convert.ToInt32(id);

            ItemSpecificationBL ItemSpecificationBL = new ItemSpecificationBL();
            return Json(ItemSpecificationBL.DeleteItemSpecification(ItemSpecificationBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult UpdateItemSpecification(FormCollection collection)
        {
            ItemSpecificationBO ItemSpecificationBO = new ItemSpecificationBO();
            ItemSpecificationBO.Id = Convert.ToInt32(collection["hdId"]);
            if (collection["Status"] == null)
            {
                ItemSpecificationBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                ItemSpecificationBO.Status = 1;
            }
            ItemSpecificationBO.ItemId = Convert.ToInt32(collection["ItemId"]);
            ItemSpecificationBO.ItemName = collection["ItemName"];
            ItemSpecificationBO.SpecificationId = Convert.ToInt32(collection["SpecificationId"]);
            ItemSpecificationBO.SpecificationName = collection["SpecificationName"];
            ItemSpecificationBO.Name = collection["Name"];
            ItemSpecificationBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            ItemSpecificationBO.Description = collection["Description"];
            ItemSpecificationBO.ModifiedDate = System.DateTime.Now;

            ItemSpecificationBL ItemSpecificationBL = new ItemSpecificationBL();
            return Json(ItemSpecificationBL.UpdateItemSpecification(ItemSpecificationBO), JsonRequestBehavior.AllowGet);
        }
    }
}