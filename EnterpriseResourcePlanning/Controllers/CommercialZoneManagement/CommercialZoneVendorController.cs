using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SecurityBO;
using SecurityBL;
using System.Data;
using CommercialZoneBO;
using CommercialZoneBL;

namespace EnterpriseResourcePlanning.Controllers.CommercialZoneManagement
{
    public class CommercialZoneVendorController : Controller
    {
        // GET: CommercialZoneVendor
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10103;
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
        public ActionResult LoadCommercialZoneVendor()
        {
            VendorCommBL VendorCommBL = new VendorCommBL();
            return Json(VendorCommBL.LoadVendorComm(), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult LoadCommercialZoneVendorById(string id)
        {
            VendorCommBO VendorCommBO = new VendorCommBO();
            VendorCommBO.Id = Convert.ToInt32(id);
            VendorCommBL VendorCommBL = new VendorCommBL();
            return Json(VendorCommBL.LoadVendorCommById(VendorCommBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult DeleteCommercialZoneVendor(string id)
        {
            VendorCommBO VendorCommBO = new VendorCommBO();
            VendorCommBO.Id = Convert.ToInt32(id);
            VendorCommBL VendorCommBL = new VendorCommBL();
            return Json(VendorCommBL.DeleteVendorComm(VendorCommBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult SaveCommercialZoneVendor(FormCollection collection)
        {
            VendorCommBO VendorCommBO = new VendorCommBO();
            VendorCommBO.MobileNo = collection["MobileNo"];
            VendorCommBO.VendorName = collection["VendorName"];
            VendorCommBO.PhoneNumber = collection["PhoneNumber"];
            VendorCommBO.EmailAddress = collection["EmailAddress"];
            VendorCommBO.Address = collection["Address"];
            VendorCommBO.OpeningBalance = Convert.ToDouble(collection["OpeningBalance"]);
            if (collection["Status"] == null)
            {
                VendorCommBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                VendorCommBO.Status = 1;
            }
            VendorCommBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            VendorCommBO.CreatedDate = System.DateTime.Now;

            VendorCommBL VendorCommBL = new VendorCommBL();
            return Json(VendorCommBL.SaveVendorComm(VendorCommBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult UpdateCommercialZoneVendor(FormCollection collection)
        {
            VendorCommBO VendorCommBO = new VendorCommBO();
            VendorCommBO.Id = Convert.ToInt32(collection["hdId"]);
            VendorCommBO.MobileNo = collection["MobileNo"];
            VendorCommBO.VendorName = collection["VendorName"];
            VendorCommBO.PhoneNumber = collection["PhoneNumber"];
            VendorCommBO.EmailAddress = collection["EmailAddress"];
            VendorCommBO.Address = collection["Address"];
            VendorCommBO.OpeningBalance = Convert.ToDouble(collection["OpeningBalance"]);
            if (collection["Status"] == null)
            {
                VendorCommBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                VendorCommBO.Status = 1;
            }
            VendorCommBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            VendorCommBO.ModifiedDate = System.DateTime.Now;

            VendorCommBL VendorCommBL = new VendorCommBL();
            return Json(VendorCommBL.UpdateVendorComm(VendorCommBO), JsonRequestBehavior.AllowGet);

        }
    }
}