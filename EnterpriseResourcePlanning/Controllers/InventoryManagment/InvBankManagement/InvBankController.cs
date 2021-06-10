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


namespace EnterpriseResourcePlanning.Controllers.InventoryManagment.InvBankManagement
{
    public class InvBankController : Controller
    {
        // GET: InvBank
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10121;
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
            InvBankBL objInvBankBL = new InvBankBL();
            return View(objInvBankBL.GetInvBankLookUp().ToList());
        }
        [HttpGet]
        public ActionResult LoadInvBank()
        {
            InvBankBL InvBankBL = new InvBankBL();
            return Json(InvBankBL.LoadInvBank(), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult SaveInvBank(FormCollection collection)
        {
            InvBankBO InvBankBO = new InvBankBO();
            InvBankBO.Name = collection["Name"];
            InvBankBO.BranchName = collection["BranchName"];
            if (collection["Status"] == null)
            {
                InvBankBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                InvBankBO.Status = 1;
            }
            InvBankBO.BranchAddress = collection["BranchAddress"];
            InvBankBO.AccountNo = collection["AccountNo"];
            InvBankBO.IbanNo = collection["IbanNo"];
            InvBankBO.BranchCode = Convert.ToInt32(collection["BranchCode"]);
            InvBankBO.AccountManagerId = Convert.ToInt32(collection["AccountManagerId"]);
            InvBankBO.AccountManagerName = collection["AccountManagerName"];

            
            InvBankBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            InvBankBO.CreatedDate = System.DateTime.Now;
            InvBankBO.ChartOfAccountId = Convert.ToInt32(collection["cmbChartOfAccount"]);
            InvBankBL InvBankBL = new InvBankBL();
            return Json(InvBankBL.SaveInvBank(InvBankBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult LoadInvBankById(string id)
        {
            InvBankBO InvBankBO = new InvBankBO();
            InvBankBO.Id = Convert.ToInt32(id);

            InvBankBL InvBankBL = new InvBankBL();
            return Json(InvBankBL.LoadInvBankById(InvBankBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult DeleteInvBank(string id)
        {
            InvBankBO InvBankBO = new InvBankBO();
            InvBankBO.Id = Convert.ToInt32(id);

            InvBankBL InvBankBL = new InvBankBL();
            return Json(InvBankBL.DeleteInvBank(InvBankBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult UpdateInvBank(FormCollection collection)
        {
            InvBankBO InvBankBO = new InvBankBO();
            InvBankBO.Id = Convert.ToInt32(collection["hdId"]);
            InvBankBO.Name = collection["Name"];
            InvBankBO.BranchName = collection["BranchName"];
            if (collection["Status"] == null)
            {
                InvBankBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                InvBankBO.Status = 1;
            }
            InvBankBO.BranchAddress = collection["BranchAddress"];
            InvBankBO.AccountNo = collection["AccountNo"];
            InvBankBO.IbanNo = collection["IbanNo"];
            InvBankBO.BranchCode = Convert.ToInt32(collection["BranchCode"]);
            InvBankBO.AccountManagerId = Convert.ToInt32(collection["AccountManagerId"]);
            InvBankBO.AccountManagerName = collection["AccountManagerName"];
            InvBankBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            InvBankBO.ModifiedDate = System.DateTime.Now;
            InvBankBO.ChartOfAccountId = Convert.ToInt32(collection["cmbChartOfAccount"]);
            InvBankBL InvBankBL = new InvBankBL();
            return Json(InvBankBL.UpdateInvBank(InvBankBO), JsonRequestBehavior.AllowGet);
        }
        public ActionResult LoadBankByKeyAccount(InvBankBO objInvBankBO)
        {
            InvBankBL InvBankBL = new InvBankBL();
            return Json(InvBankBL.LoadBankByKeyAccount(objInvBankBO), JsonRequestBehavior.AllowGet);
        }
    }
}