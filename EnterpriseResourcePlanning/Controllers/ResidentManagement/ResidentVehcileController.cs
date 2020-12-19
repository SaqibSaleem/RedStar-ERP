using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ResidentbBO;
using ResidentsBL;
using SecurityBO;
using SecurityBL;
using System.Data;
namespace EnterpriseResourcePlanning.Controllers.ResidentManagement
{
    public class ResidentVehcileController : Controller
    {
        // GET: ResidentVehcile
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User/Login");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10063;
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
            ResidentVehcileEntryBL objResidentVehcileEntryBL = new ResidentVehcileEntryBL();
            ResidentVechileEntryBO objResidentVechileEntryBO = new ResidentVechileEntryBO();
            objResidentVechileEntryBO.EntryDateTime = System.DateTime.Now;
            DataTable dt = objResidentVehcileEntryBL.GetVehicleEntryLog(objResidentVechileEntryBO);
            ViewData["VehicleLog"] = dt;
            return View();
        }
        [HttpPost]
        public ActionResult CheckVehicleSticker(FormCollection collection)
        {
            ResidentVehicleInfoBO objResidentVehicleInfoBO = new ResidentVehicleInfoBO();
            ResidentVehicleInfoBL objResidentVehicleInfoBL = new ResidentVehicleInfoBL();
            objResidentVehicleInfoBO.StickerNo = collection["StickerNo"];
          // ;
            return Json(objResidentVehicleInfoBL.CheckVehicleSticker(objResidentVehicleInfoBO), JsonRequestBehavior.AllowGet);
         
        }
    }
}