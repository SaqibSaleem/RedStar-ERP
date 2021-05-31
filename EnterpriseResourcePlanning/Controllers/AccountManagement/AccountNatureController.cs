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
    public class AccountNatureController : Controller
    {
        // GET: AccountNature
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10134;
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
            ChartOfAccountBL ChartOfAccountBL = new ChartOfAccountBL();
            return View(ChartOfAccountBL.GetChartsOfAccountLookup().ToList());
        }
        [HttpGet]
        public ActionResult LoadNatureOfAccount()
        {
            AccountNatureBL objAccountNatureBL = new AccountNatureBL();
            return Json(objAccountNatureBL.GetAllNatureOfAccount(), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult SaveNatureOfAccount(FormCollection collection)
        {
            AccountNatureBO objAccountNatureBO = new AccountNatureBO();
            objAccountNatureBO.Code = collection["Code"];
            objAccountNatureBO.Name = collection["Name"];
            objAccountNatureBO.Description = collection["Description"];
            objAccountNatureBO.AccountGroupId = Convert.ToInt32(collection["AccountGroupId"]);
            objAccountNatureBO.AccountGroupName = collection["AccountGroupName"];
            if (collection["Status"] == null)
            {
                objAccountNatureBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                objAccountNatureBO.Status = 1;
            }
            objAccountNatureBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            objAccountNatureBO.CreatedDate = System.DateTime.Now;
            AccountNatureBL objAccountNatureBL = new AccountNatureBL();
            
            return Json(objAccountNatureBL.SaveNatureOfAccount(objAccountNatureBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult LoadNatureOfAccountById(string id)
        {
            AccountNatureBO objAccountNatureBO = new AccountNatureBO();
            objAccountNatureBO.Id = Convert.ToInt32(id);

            AccountNatureBL objAccountNatureBL = new AccountNatureBL();
            return Json(objAccountNatureBL.GetNatureOfAccountById(objAccountNatureBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult DeleteNatureOfAccount(string id)
        {
            AccountNatureBO objAccountNatureBO = new AccountNatureBO();
            objAccountNatureBO.Id = Convert.ToInt32(id);

            AccountNatureBL objAccountNatureBL = new AccountNatureBL();
            return Json(objAccountNatureBL.DeleteNatureOfAccount(objAccountNatureBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult UpdateNatureOfAccount(FormCollection collection)
        {
            AccountNatureBO objAccountNatureBO = new AccountNatureBO();
            objAccountNatureBO.Id =Convert.ToInt32(collection["hdId"]);
            objAccountNatureBO.Code = collection["Code"];
            objAccountNatureBO.Name = collection["Name"];
            objAccountNatureBO.Description = collection["Description"];
            objAccountNatureBO.AccountGroupId = Convert.ToInt32(collection["AccountGroupId"]);
            objAccountNatureBO.AccountGroupName = collection["AccountGroupName"];
            if (collection["Status"] == null)
            {
                objAccountNatureBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                objAccountNatureBO.Status = 1;
            }
            objAccountNatureBO.ModifedBy = Convert.ToInt32(Session["UserId"]);
            objAccountNatureBO.ModifiedDate = System.DateTime.Now;
            AccountNatureBL objAccountNatureBL = new AccountNatureBL();

            return Json(objAccountNatureBL.UpdateNatureOfAccount(objAccountNatureBO), JsonRequestBehavior.AllowGet);
        }

    }
}