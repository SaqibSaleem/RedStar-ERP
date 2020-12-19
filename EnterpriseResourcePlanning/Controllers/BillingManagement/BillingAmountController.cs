using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SecurityBO;
using SecurityBL;
using System.Data;
using BillingBL;
using BillingBO;
namespace EnterpriseResourcePlanning.Controllers.BillingManagement
{
    public class BillingAmountController : Controller
    {
        // GET: BillingAmount
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10057;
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


            BillingCategoryBL billingCategoryBL = new BillingCategoryBL();
            DataTable dtBillingCategory = billingCategoryBL.LoadActiveBillingCategory();
            ViewData["BillingCategoryInfo"] = dtBillingCategory;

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
        public ActionResult LoadBillingAmount()
        {
            BillingAmountBL BillingAmountBL = new BillingAmountBL();
            return Json(BillingAmountBL.LoadBillingAmount(), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult SaveBillingAmount(FormCollection collection)
        {
            BillingAmountBO BillingAmountBO = new BillingAmountBO();
            BillingAmountBO.Amount = Convert.ToDecimal(collection["Amount"]);
            BillingAmountBO.Description = collection["Description"];
            if (collection["Status"] == null)
            {
                BillingAmountBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                BillingAmountBO.Status = 1;
            }
            BillingAmountBO.BillingCategoryId = Convert.ToInt32(collection["cmbBillingCategory"]);
            BillingAmountBO.BillingCategoryName = collection["BillingCategoryName"];
            BillingAmountBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            BillingAmountBO.CreatedDate = System.DateTime.Now;
            BillingAmountBL BillingAmountBL = new BillingAmountBL();
            return Json(BillingAmountBL.SaveBillingAmount(BillingAmountBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult LoadBillingAmountById(string id)
        {
            BillingAmountBO BillingAmountBO = new BillingAmountBO();
            BillingAmountBO.Id = Convert.ToInt32(id);

            BillingAmountBL BillingAmountBL = new BillingAmountBL();
            return Json(BillingAmountBL.LoadBillingAmountById(BillingAmountBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult DeleteBillingAmount(string id)
        {
            BillingAmountBO BillingAmountBO = new BillingAmountBO();
            BillingAmountBO.Id = Convert.ToInt32(id);

            BillingAmountBL BillingAmountBL = new BillingAmountBL();
            return Json(BillingAmountBL.DeleteBillingAmount(BillingAmountBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult UpdateBillingAmount(FormCollection collection)
        {
            BillingAmountBO BillingAmountBO = new BillingAmountBO();
            BillingAmountBO.Id = Convert.ToInt32(collection["hdId"]);
            BillingAmountBO.Amount = Convert.ToDecimal(collection["Amount"]);
            BillingAmountBO.Description = collection["Description"];
            if (collection["Status"] == null)
            {
                BillingAmountBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                BillingAmountBO.Status = 1;
            }
            BillingAmountBO.BillingCategoryId = Convert.ToInt32(collection["cmbBillingCategory"]);
            BillingAmountBO.BillingCategoryName = collection["BillingCategoryName"];
            BillingAmountBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            BillingAmountBO.ModifiedDate = System.DateTime.Now;

            BillingAmountBL BillingAmountBL = new BillingAmountBL();
            return Json(BillingAmountBL.UpdateBillingAmount(BillingAmountBO), JsonRequestBehavior.AllowGet);
        }
    }
}