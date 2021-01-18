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

namespace EnterpriseResourcePlanning.Controllers.InventoryManagment.TagManagement
{
    public class ItemTagController : Controller
    {
        // GET: ItemTag
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 90091;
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


            ItemTagBL objItemTagBL = new ItemTagBL();
            DataTable dt = objItemTagBL.LoadActiveItemTag();
            ViewData["ItemTag"] = dt;

            ViewData["leftmenuDashboard"] = "";
            ViewData["leftmenuAttendance"] = "";
            ViewData["leftmenuAttendanceOpen"] = "";
            ViewData["leftmenuHRIS"] = "active";
            ViewData["leftmenuHRISOpen"] = "menu-open";
            ViewData["leftmenuPAYROLL"] = "";
            ViewData["leftmenuLOAN"] = "";
            ViewData["leftmenuINVENTORY"] = "";
            ViewData["leftmenuCosting"] = "";
            ViewData["leftmenuVisitor"] = "";
            ViewData["leftmenuSecurity"] = "";

            ViewData["leftmenuHRISDep"] = "active";
            ViewData["leftmenuAttLeaveType"] = "";
            return View();
        }
        [HttpGet]
        public ActionResult LoadItemTag()
        {
            ItemTagBL ItemTagBL = new ItemTagBL();
            return Json(ItemTagBL.LoadItemTag(), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult SaveItemTag(FormCollection collection)
        {
            ItemTagBO ItemTagBO = new ItemTagBO();
            if (collection["Status"] == null)
            {
                ItemTagBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                ItemTagBO.Status = 1;
            }
            ItemTagBO.ItemId = Convert.ToInt32(collection["ItemId"]);
            ItemTagBO.ItemName = collection["ItemName"];
            ItemTagBO.Name = collection["Name"];
            ItemTagBO.Description = collection["Description"];
            ItemTagBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            ItemTagBO.CreatedDate = System.DateTime.Now;
            ItemTagBL ItemTagBL = new ItemTagBL();
            return Json(ItemTagBL.SaveItemTag(ItemTagBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult LoadItemTagById(string id)
        {
            ItemTagBO ItemTagBO = new ItemTagBO();
            ItemTagBO.Id = Convert.ToInt32(id);

            ItemTagBL ItemTagBL = new ItemTagBL();
            return Json(ItemTagBL.LoadItemTagById(ItemTagBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult DeleteItemTag(string id)
        {
            ItemTagBO ItemTagBO = new ItemTagBO();
            ItemTagBO.Id = Convert.ToInt32(id);

            ItemTagBL ItemTagBL = new ItemTagBL();
            return Json(ItemTagBL.DeleteItemTag(ItemTagBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult UpdateItemTag(FormCollection collection)
        {
            ItemTagBO ItemTagBO = new ItemTagBO();
            ItemTagBO.Id = Convert.ToInt32(collection["hdId"]);
            if (collection["Status"] == null)
            {
                ItemTagBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                ItemTagBO.Status = 1;
            }
            ItemTagBO.ItemId = Convert.ToInt32(collection["ItemId"]);
            ItemTagBO.ItemName = collection["ItemName"];
            ItemTagBO.Name = collection["Name"];
            ItemTagBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            ItemTagBO.Description = collection["Description"];
            ItemTagBO.ModifiedDate = System.DateTime.Now;

            ItemTagBL ItemTagBL = new ItemTagBL();
            return Json(ItemTagBL.UpdateItemTag(ItemTagBO), JsonRequestBehavior.AllowGet);
        }
    }
}