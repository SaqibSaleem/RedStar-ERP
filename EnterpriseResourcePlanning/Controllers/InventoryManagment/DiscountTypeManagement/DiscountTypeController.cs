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
namespace EnterpriseResourcePlanning.Controllers.InventoryManagment.DiscountTypeManagement
{
    public class DiscountTypeController : Controller
    {
        // GET: DiscountType
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10070;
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
        public ActionResult LoadDiscountType()
        {
            DiscountTypeBL discountTypeBL = new DiscountTypeBL();
            return Json(discountTypeBL.LoadDiscountType(), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult LoadDiscountTypeById(string id)
        {
            DiscountTypeBO discountTypeBO = new DiscountTypeBO();
            discountTypeBO.Id = Convert.ToInt32(id);
            DiscountTypeBL discountTypeBL = new DiscountTypeBL();
            return Json(discountTypeBL.LoadDiscountTypeById(discountTypeBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult DeleteDiscountType(string id)
        {
            DiscountTypeBO DiscountTypeBO = new DiscountTypeBO();
            DiscountTypeBO.Id = Convert.ToInt32(id);
            DiscountTypeBL DiscountTypeBL = new DiscountTypeBL();
            return Json(DiscountTypeBL.DeleteDiscountType(DiscountTypeBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult SaveDiscountType(FormCollection collection)
        {
            DiscountTypeBO DiscountTypeBO = new DiscountTypeBO();
            DiscountTypeBO.Name = collection["Name"];
            DiscountTypeBO.Code = collection["Code"];
            DiscountTypeBO.Description = collection["Description"];
            if (collection["Status"] == null)
            {
                DiscountTypeBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                DiscountTypeBO.Status = 1;
            }
            DiscountTypeBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            DiscountTypeBO.CreatedDate = System.DateTime.Now;
            DiscountTypeBO.FlatPer = Convert.ToInt32(collection["FlatPer"]);
            DiscountTypeBO.Discount = Convert.ToDecimal(collection["Discount"]);

            DiscountTypeBL DiscountTypeBL = new DiscountTypeBL();
            return Json(DiscountTypeBL.SaveDiscountType(DiscountTypeBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult UpdateDiscountType(FormCollection collection)
        {
            DiscountTypeBO DiscountTypeBO = new DiscountTypeBO();
            DiscountTypeBO.Id = Convert.ToInt32(collection["hdId"]);
            DiscountTypeBO.Name = collection["Name"];
            DiscountTypeBO.Code = collection["Code"];
            DiscountTypeBO.Description = collection["Description"];
            if (collection["Status"] == null)
            {
                DiscountTypeBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                DiscountTypeBO.Status = 1;
            }
            DiscountTypeBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            DiscountTypeBO.ModifiedDate = System.DateTime.Now;
            DiscountTypeBO.FlatPer = Convert.ToInt32(collection["FlatPer"]);
            DiscountTypeBO.Discount = Convert.ToDecimal(collection["Discount"]);

            DiscountTypeBL DiscountTypeBL = new DiscountTypeBL();
            return Json(DiscountTypeBL.UpdateDiscountType(DiscountTypeBO), JsonRequestBehavior.AllowGet);
        }
    }
}