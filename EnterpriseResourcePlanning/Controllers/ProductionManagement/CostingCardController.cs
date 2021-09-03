using ProductionBL;
using ProductionBO;
using SecurityBL;
using SecurityBO;
using System;
using System.Data;
using System.Web.Mvc;
using System.Collections.Generic;
using System.Linq;
using InventoryBO;

namespace EnterpriseResourcePlanning.Controllers.ProductionManagement
{
    public class CostingCardController : Controller
    {
        // GET: CostingCard
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10151;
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
        public ActionResult LoadCostingCard()
        {
            CoastingCardBL objCoastingCardBL = new CoastingCardBL();
            return Json(objCoastingCardBL.GetAllCoastingCard(), JsonRequestBehavior.AllowGet);
        }
        public ActionResult AddNewCostingCard()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10151;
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
            CoastingCardBL objCoastingCardBL = new CoastingCardBL();
            return View(objCoastingCardBL.GetCoastingCardLookup().ToList());
        }
        public ActionResult GetDataByItem(int itemId)
        {
            CastingCardItem objCastingCardItem = new CastingCardItem();
            objCastingCardItem.Id = itemId;

            CoastingCardBL objCoastingCardBL = new CoastingCardBL();

            return Json(objCoastingCardBL.GetDataByItem(objCastingCardItem), JsonRequestBehavior.AllowGet);
        }
        public ActionResult GetWagesByDepartment(int DepartmentId)
        {
            DepartmentWagesBO objDepartmentWagesBO = new DepartmentWagesBO();
            objDepartmentWagesBO.Id = DepartmentId;

            CoastingCardBL objCoastingCardBL = new CoastingCardBL();

            return Json(objCoastingCardBL.GetWagesByDepartment(objDepartmentWagesBO), JsonRequestBehavior.AllowGet);
        }
    }
}