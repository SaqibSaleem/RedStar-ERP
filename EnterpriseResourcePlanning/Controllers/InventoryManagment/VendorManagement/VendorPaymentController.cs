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

namespace EnterpriseResourcePlanning.Controllers.InventoryManagment.VendorManagement
{
    public class VendorPaymentController : Controller
    {
        // GET: VendorPayment
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10097;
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

            VendorPaymentBL objVendorPaymentBL = new VendorPaymentBL();
            DataSet ds = objVendorPaymentBL.LoadActiveVendorPayment();
            ViewData["VendorPayment"] = ds;

            return View();
        }
        [HttpGet]
        public ActionResult LoadVendorPayment()
        {
            VendorPaymentBL VendorPaymentBL = new VendorPaymentBL();
            return Json(VendorPaymentBL.LoadVendorPayment(), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult SaveVendorPayment(FormCollection collection)
        {
            VendorPaymentBO VendorPaymentBO = new VendorPaymentBO();
            VendorPaymentBO.Amount = Convert.ToDouble(collection["Amount"]);
            if (collection["Status"] == null)
            {
                VendorPaymentBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                VendorPaymentBO.Status = 1;
            }
            if (collection["ChkDate"].ToString() == null || collection["ChkDate"].ToString() == "")
            {
                VendorPaymentBO.ChkDate = System.DateTime.Now;
            }
            else
            {
                VendorPaymentBO.ChkDate = Convert.ToDateTime(collection["ChkDate"]);
            }
            if (collection["ChkCashDate"].ToString() == null || collection["ChkCashDate"].ToString() == "")
            {
                VendorPaymentBO.ChkCashDate = System.DateTime.Now;
            }
            else
            {
                VendorPaymentBO.ChkCashDate = Convert.ToDateTime(collection["ChkCashDate"]);
            }
           
            if (collection["PaymentDate"].ToString() == null || collection["PaymentDate"].ToString() == "")
            {
                VendorPaymentBO.PaymentDate = System.DateTime.Now;
            }
            else
            {
                VendorPaymentBO.PaymentDate = Convert.ToDateTime(collection["PaymentDate"]);
            }

            VendorPaymentBO.PurchaseOrderId = Convert.ToInt32(collection["PurchaseOrderId"]);
            VendorPaymentBO.PurchaseOrderNo = collection["PurchaseOrderNo"];
            VendorPaymentBO.ChkNo = collection["ChkNo"];
            VendorPaymentBO.VendorId = Convert.ToInt32(collection["VendorId"]);
            VendorPaymentBO.VendorName = collection["VendorName"];
            VendorPaymentBO.PaymentTypeId = Convert.ToInt32(collection["PaymentTypeId"]);
            VendorPaymentBO.PaymentTypeName = collection["PaymentTypeName"];
            VendorPaymentBO.BankId = Convert.ToInt32(collection["BankId"]);
            VendorPaymentBO.BankName = collection["BankName"];
            VendorPaymentBO.BankBranch = collection["BankBranch"];
            VendorPaymentBO.PaymentNote = collection["PaymentNote"];
            VendorPaymentBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            VendorPaymentBO.CreatedDate = System.DateTime.Now;
            VendorPaymentBL VendorPaymentBL = new VendorPaymentBL();
            return Json(VendorPaymentBL.SaveVendorPayment(VendorPaymentBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult LoadVendorPaymentById(string id)
        {
            VendorPaymentBO VendorPaymentBO = new VendorPaymentBO();
            VendorPaymentBO.Id = Convert.ToInt32(id);

            VendorPaymentBL VendorPaymentBL = new VendorPaymentBL();
            return Json(VendorPaymentBL.LoadVendorPaymentById(VendorPaymentBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult DeleteVendorPayment(string id)
        {
            VendorPaymentBO VendorPaymentBO = new VendorPaymentBO();
            VendorPaymentBO.Id = Convert.ToInt32(id);

            VendorPaymentBL VendorPaymentBL = new VendorPaymentBL();
            return Json(VendorPaymentBL.DeleteVendorPayment(VendorPaymentBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult UpdateVendorPayment(FormCollection collection)
        {
            VendorPaymentBO VendorPaymentBO = new VendorPaymentBO();
            VendorPaymentBO.Id = Convert.ToInt32(collection["hdId"]);
            VendorPaymentBO.Amount = Convert.ToDouble(collection["Amount"]);
            if (collection["Status"] == null)
            {
                VendorPaymentBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                VendorPaymentBO.Status = 1;
            }
            if (collection["ChkDate"].ToString() == null || collection["ChkDate"].ToString() == "")
            {
                VendorPaymentBO.ChkDate = System.DateTime.Now;
            }
            else
            {
                VendorPaymentBO.ChkDate = Convert.ToDateTime(collection["ChkDate"]);
            }
            if (collection["ChkCashDate"].ToString() == null || collection["ChkCashDate"].ToString() == "")
            {
                VendorPaymentBO.ChkCashDate = System.DateTime.Now;
            }
            else
            {
                VendorPaymentBO.ChkCashDate = Convert.ToDateTime(collection["ChkCashDate"]);
            }

            if (collection["PaymentDate"].ToString() == null || collection["PaymentDate"].ToString() == "")
            {
                VendorPaymentBO.PaymentDate = System.DateTime.Now;
            }
            else
            {
                VendorPaymentBO.PaymentDate = Convert.ToDateTime(collection["PaymentDate"]);
            }

            VendorPaymentBO.PurchaseOrderId = Convert.ToInt32(collection["PurchaseOrderId"]);
            VendorPaymentBO.PurchaseOrderNo = collection["PurchaseOrderNo"];
            VendorPaymentBO.ChkNo = collection["ChkNo"];
            VendorPaymentBO.VendorId = Convert.ToInt32(collection["VendorId"]);
            VendorPaymentBO.VendorName = collection["VendorName"];
            VendorPaymentBO.PaymentTypeId = Convert.ToInt32(collection["PaymentTypeId"]);
            VendorPaymentBO.PaymentTypeName = collection["PaymentTypeName"];
            VendorPaymentBO.BankId = Convert.ToInt32(collection["BankId"]);
            VendorPaymentBO.BankName = collection["BankName"];
            VendorPaymentBO.BankBranch = collection["BankBranch"];
            VendorPaymentBO.PaymentNote = collection["PaymentNote"];
            VendorPaymentBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            VendorPaymentBO.ModifiedDate = System.DateTime.Now;

            VendorPaymentBL VendorPaymentBL = new VendorPaymentBL();
            return Json(VendorPaymentBL.UpdateVendorPayment(VendorPaymentBO), JsonRequestBehavior.AllowGet);
        }
        public ActionResult LoadVendorPaymentPrint(string id)
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            VendorPaymentBO objVendorPaymentBO = new VendorPaymentBO();
            objVendorPaymentBO.Id = Convert.ToInt32(id);
            VendorPaymentBL objVendorPaymentBL = new VendorPaymentBL();
            return View(objVendorPaymentBL.LoadVendorPaymentPrint(objVendorPaymentBO));
        }
         
} 
}