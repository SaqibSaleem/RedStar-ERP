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
    public class ChartOfAccountController : Controller
    {
        // GET: ChartOfAccount
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10131;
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
        public ActionResult LoadChartOfAccount()
        {
            ChartOfAccountBL ChartOfAccountBL = new ChartOfAccountBL();
            return Json(ChartOfAccountBL.GetAllChartsOfAccount(), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult SaveChartOfAccount(FormCollection collection)
        {
            ChartOfAccountBO ChartOfAccountBO = new ChartOfAccountBO();
            ChartOfAccountBO.Code = collection["Code"];
            ChartOfAccountBO.Name = collection["Name"];
            ChartOfAccountBO.Description = collection["Description"];
            if(collection["AccountGroupId"]=="")
            {
                ChartOfAccountBO.AccountNatureId = 0;
            }
            else
            {
                ChartOfAccountBO.AccountNatureId = Convert.ToInt32(collection["AccountGroupId"]);
            }
            
            ChartOfAccountBO.AccountNatureName = collection["AccountGroupName"];
            if (collection["ParentAccountId"] == "")
            {
                ChartOfAccountBO.ParentAccountId = -1;
            }
            else
            {
                ChartOfAccountBO.ParentAccountId = Convert.ToInt32(collection["ParentAccountId"]);
            }
            ChartOfAccountBO.ParentAccountName = collection["ParentAccountName"];
            if (collection["Status"] == null)
            {
                ChartOfAccountBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                ChartOfAccountBO.Status = 1;
            }
            ChartOfAccountBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            ChartOfAccountBO.CreatedDate = System.DateTime.Now;
            ChartOfAccountBL ChartOfAccountBL = new ChartOfAccountBL();
            return Json(ChartOfAccountBL.SaveChartOfAccount(ChartOfAccountBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult LoadChartOfAccountById(string id)
        {
            ChartOfAccountBO ChartOfAccountBO = new ChartOfAccountBO();
            ChartOfAccountBO.Id = Convert.ToInt32(id);

            ChartOfAccountBL ChartOfAccountBL = new ChartOfAccountBL();
            return Json(ChartOfAccountBL.GetAccountChallanNotesById(ChartOfAccountBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult DeleteChartOfAccount(string id)
        {
            ChartOfAccountBO ChartOfAccountBO = new ChartOfAccountBO();
            ChartOfAccountBO.Id = Convert.ToInt32(id);

            ChartOfAccountBL ChartOfAccountBL = new ChartOfAccountBL();
            return Json(ChartOfAccountBL.DeleteAccountChallanNotes(ChartOfAccountBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult UpdateChartOfAccount(FormCollection collection)
        {
            ChartOfAccountBO ChartOfAccountBO = new ChartOfAccountBO();
            ChartOfAccountBO.Id = Convert.ToInt32(collection["hdId"]);
            ChartOfAccountBO.Code = collection["Code"];
            ChartOfAccountBO.Name = collection["Name"];
            ChartOfAccountBO.Description = collection["Description"];
            ChartOfAccountBO.AccountNatureId = Convert.ToInt32(collection["AccountGroupId"]);
            ChartOfAccountBO.AccountNatureName = collection["AccountGroupName"];
            ChartOfAccountBO.ParentAccountId = Convert.ToInt32(collection["ParentAccountId"]);
            ChartOfAccountBO.ParentAccountName = collection["ParentAccountName"];
            if (collection["Status"] == null)
            {
                ChartOfAccountBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                ChartOfAccountBO.Status = 1;
            }
            
            ChartOfAccountBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            ChartOfAccountBO.Description = collection["Description"];
            ChartOfAccountBO.ModifiedDate = System.DateTime.Now;

            ChartOfAccountBL ChartOfAccountBL = new ChartOfAccountBL();
            return Json(ChartOfAccountBL.UpdateAccountChallanNotes(ChartOfAccountBO), JsonRequestBehavior.AllowGet);
        }
        
    }
}