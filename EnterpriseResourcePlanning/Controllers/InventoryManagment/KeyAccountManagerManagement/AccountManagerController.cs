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

namespace EnterpriseResourcePlanning.Controllers.InventoryManagment.KeyAccountManagerManagement
{
    public class AccountManagerController : Controller
    {
        // GET: AccountManager
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 110088;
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
        public ActionResult LoadAccountManager()
        {
            AccountManagerBL AccountManagerBL = new AccountManagerBL();
            return Json(AccountManagerBL.LoadAccountManager(), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult LoadAccountManagerById(string id)
        {
            AccountManagerBO AccountManagerBO = new AccountManagerBO();
            AccountManagerBO.Id = Convert.ToInt32(id);
            AccountManagerBL AccountManagerBL = new AccountManagerBL();
            return Json(AccountManagerBL.LoadAccountManagerById(AccountManagerBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult DeleteAccountManager(string id)
        {
            AccountManagerBO AccountManagerBO = new AccountManagerBO();
            AccountManagerBO.Id = Convert.ToInt32(id);
            AccountManagerBL AccountManagerBL = new AccountManagerBL();
            return Json(AccountManagerBL.DeleteAccountManager(AccountManagerBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult SaveAccountManager(FormCollection collection)
        {
            AccountManagerBO AccountManagerBO = new AccountManagerBO();
            AccountManagerBO.Name = collection["Name"];
            AccountManagerBO.Code = collection["Code"];
            if (collection["Status"] == null)
            {
                AccountManagerBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                AccountManagerBO.Status = 1;
            }
            AccountManagerBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            AccountManagerBO.CreatedDate = System.DateTime.Now;

            AccountManagerBL AccountManagerBL = new AccountManagerBL();
            return Json(AccountManagerBL.SaveAccountManager(AccountManagerBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult UpdateAccountManager(FormCollection collection)
        {
            AccountManagerBO AccountManagerBO = new AccountManagerBO();
            AccountManagerBO.Id = Convert.ToInt32(collection["hdId"]);
            AccountManagerBO.Name = collection["Name"];
            AccountManagerBO.Code = collection["Code"];
            if (collection["Status"] == null)
            {
                AccountManagerBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                AccountManagerBO.Status = 1;
            }
            AccountManagerBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            AccountManagerBO.ModifiedDate = System.DateTime.Now;

            AccountManagerBL AccountManagerBL = new AccountManagerBL();
            return Json(AccountManagerBL.UpdateAccountManager(AccountManagerBO), JsonRequestBehavior.AllowGet);

        }
    }
}