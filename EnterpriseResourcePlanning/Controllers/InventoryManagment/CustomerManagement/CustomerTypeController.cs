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

namespace EnterpriseResourcePlanning.Controllers.InventoryManagment.CustomerManagement
{
    public class CustomerTypeController : Controller
    {
        // GET: CustomerType
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 80084;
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
        public ActionResult LoadCustomerType()
        {
            CustomerTypeBL CustomerTypeBL = new CustomerTypeBL();
            return Json(CustomerTypeBL.LoadCustomerType(), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult LoadCustomerTypeById(string id)
        {
            CustomerTypeBO CustomerTypeBO = new CustomerTypeBO();
            CustomerTypeBO.Id = Convert.ToInt32(id);
            CustomerTypeBL CustomerTypeBL = new CustomerTypeBL();
            return Json(CustomerTypeBL.LoadCustomerTypeById(CustomerTypeBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult DeleteCustomerType(string id)
        {
            CustomerTypeBO CustomerTypeBO = new CustomerTypeBO();
            CustomerTypeBO.Id = Convert.ToInt32(id);
            CustomerTypeBL CustomerTypeBL = new CustomerTypeBL();
            return Json(CustomerTypeBL.DeleteCustomerType(CustomerTypeBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult SaveCustomerType(FormCollection collection)
        {
            CustomerTypeBO CustomerTypeBO = new CustomerTypeBO();
            CustomerTypeBO.CustomerTypeName = collection["CustomerTypeName"];
            CustomerTypeBO.Code = collection["Code"];
            CustomerTypeBO.Description = collection["Description"];
            if (collection["Status"] == null)
            {
                CustomerTypeBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                CustomerTypeBO.Status = 1;
            }
            CustomerTypeBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            CustomerTypeBO.CreatedDate = System.DateTime.Now;

            CustomerTypeBL CustomerTypeBL = new CustomerTypeBL();
            return Json(CustomerTypeBL.SaveCustomerType(CustomerTypeBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult UpdateCustomerType(FormCollection collection)
        {
            CustomerTypeBO CustomerTypeBO = new CustomerTypeBO();
            CustomerTypeBO.Id = Convert.ToInt32(collection["hdId"]);
            CustomerTypeBO.CustomerTypeName = collection["CustomerTypeName"];
            CustomerTypeBO.Code = collection["Code"];
            CustomerTypeBO.Description = collection["Description"];
            if (collection["Status"] == null)
            {
                CustomerTypeBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                CustomerTypeBO.Status = 1;
            }
            CustomerTypeBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            CustomerTypeBO.ModifiedDate = System.DateTime.Now;

            CustomerTypeBL CustomerTypeBL = new CustomerTypeBL();
            return Json(CustomerTypeBL.UpdateCustomerType(CustomerTypeBO), JsonRequestBehavior.AllowGet);

        }
    }
}