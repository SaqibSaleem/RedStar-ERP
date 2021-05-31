using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SecurityBO;
using SecurityBL;
using System.Data;
using AccountBO;
using AccountBL;
namespace EnterpriseResourcePlanning.Controllers.AccountManagement
{
    public class AccountGroupController : Controller
    {
        // GET: AccountGroup
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10132;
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
        public ActionResult LoadAccountGroup()
        {
            AccountGroupBL objAccountGroupBL = new AccountGroupBL();

            return Json(objAccountGroupBL.GetAllAccountGroup(), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult SaveAccountGroup(FormCollection collection)
        {
            AccountGroupBO objAccountGroupBO = new AccountGroupBO();
            objAccountGroupBO.Code = collection["Code"];
            objAccountGroupBO.Name = collection["Name"];
            objAccountGroupBO.Description = collection["Description"];
            if (collection["Status"] == null)
            {
                objAccountGroupBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                objAccountGroupBO.Status = 1;
            }
            objAccountGroupBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            objAccountGroupBO.CreatedDate = System.DateTime.Now;
            AccountGroupBL objAccountGroupBL = new AccountGroupBL();

            return Json(objAccountGroupBL.SaveAccountGroup(objAccountGroupBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult LoadAccountGroupById(string id)
        {
            AccountGroupBO objAccountGroupBO = new AccountGroupBO();
            objAccountGroupBO.Id = Convert.ToInt32(id);

            AccountGroupBL objAccountGroupBL = new AccountGroupBL();
            return Json(objAccountGroupBL.GetAccountGroupById(objAccountGroupBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult UpdateAccountGroup(FormCollection collection)
        {
            AccountGroupBO objAccountGroupBO = new AccountGroupBO();
            objAccountGroupBO.Id = Convert.ToInt32(collection["hdId"]);
            objAccountGroupBO.Code = collection["Code"];
            objAccountGroupBO.Name = collection["Name"];
            objAccountGroupBO.Description = collection["Description"];
            if (collection["Status"] == null)
            {
                objAccountGroupBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                objAccountGroupBO.Status = 1;
            }
            objAccountGroupBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            objAccountGroupBO.ModifedDate = System.DateTime.Now;
            AccountGroupBL objAccountGroupBL = new AccountGroupBL();

            return Json(objAccountGroupBL.UpdateAccountGroup(objAccountGroupBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult DeleteAccountGroup(string id)
        {
            AccountGroupBO objAccountGroupBO = new AccountGroupBO();
            objAccountGroupBO.Id = Convert.ToInt32(id);

            AccountGroupBL objAccountGroupBL = new AccountGroupBL();
            return Json(objAccountGroupBL.DeleteAccountGroup(objAccountGroupBO), JsonRequestBehavior.AllowGet);
        }
    }
}