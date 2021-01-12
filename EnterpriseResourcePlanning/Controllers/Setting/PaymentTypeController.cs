using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SecurityBO;
using SecurityBL;
using System.Data;
using GeneralSettingBO;
using GeneralSettingBL;

namespace EnterpriseResourcePlanning.Controllers.Setting
{
    public class PaymentTypeController : Controller
    {
        // GET: PaymentType
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 90086;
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
        public ActionResult LoadPaymentType()
        {
            PaymentTypeBL PaymentTypeBL = new PaymentTypeBL();
            return Json(PaymentTypeBL.LoadPaymentType(), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult LoadPaymentTypeById(string id)
        {
            PaymentTypeBO PaymentTypeBO = new PaymentTypeBO();
            PaymentTypeBO.Id = Convert.ToInt32(id);
            PaymentTypeBL PaymentTypeBL = new PaymentTypeBL();
            return Json(PaymentTypeBL.LoadPaymentTypeById(PaymentTypeBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult DeletePaymentType(string id)
        {
            PaymentTypeBO PaymentTypeBO = new PaymentTypeBO();
            PaymentTypeBO.Id = Convert.ToInt32(id);
            PaymentTypeBL PaymentTypeBL = new PaymentTypeBL();
            return Json(PaymentTypeBL.DeletePaymentType(PaymentTypeBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult SavePaymentType(FormCollection collection)
        {
            PaymentTypeBO PaymentTypeBO = new PaymentTypeBO();
            PaymentTypeBO.PaymentTypeName = collection["PaymentTypeName"];
            PaymentTypeBO.Code = collection["Code"];
            PaymentTypeBO.Description = collection["Description"];
            if (collection["Status"] == null)
            {
                PaymentTypeBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                PaymentTypeBO.Status = 1;
            }
            PaymentTypeBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            PaymentTypeBO.CreatedDate = System.DateTime.Now;

            PaymentTypeBL PaymentTypeBL = new PaymentTypeBL();
            return Json(PaymentTypeBL.SavePaymentType(PaymentTypeBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult UpdatePaymentType(FormCollection collection)
        {
            PaymentTypeBO PaymentTypeBO = new PaymentTypeBO();
            PaymentTypeBO.Id = Convert.ToInt32(collection["hdId"]);
            PaymentTypeBO.PaymentTypeName = collection["PaymentTypeName"];
            PaymentTypeBO.Code = collection["Code"];
            PaymentTypeBO.Description = collection["Description"];
            if (collection["Status"] == null)
            {
                PaymentTypeBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                PaymentTypeBO.Status = 1;
            }
            PaymentTypeBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            PaymentTypeBO.ModifiedDate = System.DateTime.Now;

            PaymentTypeBL PaymentTypeBL = new PaymentTypeBL();
            return Json(PaymentTypeBL.UpdatePaymentType(PaymentTypeBO), JsonRequestBehavior.AllowGet);

        }
    }
}