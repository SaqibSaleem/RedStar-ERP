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
        public ActionResult Index(string id, FormCollection collection)
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            HttpCookie cookie = new HttpCookie("StoredURLFromLastSession");
            cookie["LastVisited"] = "ResidentVehcile";
            cookie.Expires = DateTime.Now.AddDays(1);
            Response.Cookies.Add(cookie);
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
            int StartIndex = 0;
            if (id == null)
            {
                StartIndex = 0;
            }
            else
            {
                StartIndex = Convert.ToInt32(id);
            }
            string sKeyword = "";
            if (collection["txtKeyword"] == null)
            {
                sKeyword = "n/a";
            }
            else
            {
                sKeyword = collection["txtKeyword"];
            }
            DataSet dt = objResidentVehcileEntryBL.GetVehicleEntryLogPagingDashboard(objResidentVechileEntryBO,StartIndex, 50, sKeyword);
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

        public ActionResult VehicleVerification()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10083;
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
            //ResidentVehicleInfoBL objResidentVehicleInfoBL = new ResidentVehicleInfoBL();
            //DataSet dsResidentVehicleInfoBL = objResidentVehicleInfoBL.LoadResidentVehicleVerificationLookup();
            //ViewData["ResidentVehicleVerification"] = dsResidentVehicleInfoBL; 
            return View();
        }
        [HttpGet]
        public ActionResult LoadVehicleRequest()
        {
            ResidentVehicleInfoBL objResidentVehicleInfoBL = new ResidentVehicleInfoBL();
            return Json(objResidentVehicleInfoBL.LoadVehicleRequest(), JsonRequestBehavior.AllowGet);
        }
        public ActionResult VehicleVerificationUpdate(string id)
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10083;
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
            ResidentVehicleInfoBO objResidentVehicleInfoBO = new ResidentVehicleInfoBO();
            objResidentVehicleInfoBO.Id = Convert.ToInt32(id);
            ResidentVehicleInfoBL objResidentVehicleInfoBL = new ResidentVehicleInfoBL();
            DataSet dsResidentVehicleInfo = objResidentVehicleInfoBL.LoadResidentVehicleUpdateLookup(objResidentVehicleInfoBO);
            ViewData["ResidentVehicleVerify"] = dsResidentVehicleInfo;
            return View();
        }
        [HttpPost]
        public ActionResult UpdateResidentVehicleVarification(FormCollection collection)
        {
            ResidentVehicleInfoBO objResidentVehicleInfoBO = new ResidentVehicleInfoBO();
            objResidentVehicleInfoBO.Id = Convert.ToInt32(collection["hdId"]);
            objResidentVehicleInfoBO.Status = Convert.ToInt32(collection["Status"]);
            objResidentVehicleInfoBO.StickerNo = collection["StickerNo"];
            objResidentVehicleInfoBO.CardExpiryDate =Convert.ToDateTime(collection["txtDomesticStaffSecExpiry"]);
            objResidentVehicleInfoBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            objResidentVehicleInfoBO.ModifiedDate = System.DateTime.Now;
            if (collection["txtRemarks"] == null || collection["txtRemarks"] == "")
            {
                objResidentVehicleInfoBO.RemarksStatus = 0;
                objResidentVehicleInfoBO.Remarks = "";
            }
            else
            {
                objResidentVehicleInfoBO.RemarksStatus = 1;
                objResidentVehicleInfoBO.Remarks = collection["txtRemarks"];

            }

            ResidentVehicleInfoBL objreligionBL = new ResidentVehicleInfoBL();
            objreligionBL.UpdateVerification(objResidentVehicleInfoBO);
            return RedirectToAction("VehicleVerification", "ResidentVehcile");
        }
        public ActionResult SaveUnSyncSaveResidentVehcileEntry(ResidentVechileEntryBO pObjResidentVechileEntryBO)
        {
            ResidentVehcileEntryBL objResidentVehcileEntryBL = new ResidentVehcileEntryBL();
            return Json(objResidentVehcileEntryBL.SaveResidentVehcileEntryAPI(pObjResidentVechileEntryBO), JsonRequestBehavior.AllowGet);
        }
        public ActionResult VehicleLogDetails(string id)
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10083;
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
            ResidentVehicleInfoBO objResidentVehicleInfoBO = new ResidentVehicleInfoBO();
            objResidentVehicleInfoBO.Id = Convert.ToInt32(id);
            ResidentVehicleInfoBL objResidentVehicleInfoBL = new ResidentVehicleInfoBL();
            DataSet ds = objResidentVehicleInfoBL.VehicleLogDetails(objResidentVehicleInfoBO);
            ViewData["VehicleLog"] = ds;
            //ResidentVehicleInfoBL objResidentVehicleInfoBL = new ResidentVehicleInfoBL();
            //DataSet dsResidentVehicleInfoBL = objResidentVehicleInfoBL.LoadResidentVehicleVerificationLookup();
            //ViewData["ResidentVehicleVerification"] = dsResidentVehicleInfoBL; 
            return View();
        }
        public ActionResult LoadVehicleBlacklist(string Id)
        {
            ResidentVehicleInfoBL objResidentVehicleInfoBL = new ResidentVehicleInfoBL();
            VehicleBlackList objVehicleBlackList = new VehicleBlackList();
            objVehicleBlackList.VehicleNo = Id;
            return Json(objResidentVehicleInfoBL.LoadVehicleBlackList(objVehicleBlackList), JsonRequestBehavior.AllowGet);
            
        }
        public ActionResult SaveVehicleBlacklist(VehicleBlackList pObjVehicleBlackList)
        {
            pObjVehicleBlackList.CreatedBy = Convert.ToInt32(Session["UserId"]);
            pObjVehicleBlackList.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            pObjVehicleBlackList.CreatedDate = System.DateTime.Now;
            pObjVehicleBlackList.ModifiedDate = System.DateTime.Now;
            pObjVehicleBlackList.BlackListDate = System.DateTime.Now;
            ResidentVehicleInfoBL objResidentVehicleInfoBL = new ResidentVehicleInfoBL();
           int AffectedRow= objResidentVehicleInfoBL.SaveVehicleBlackList(pObjVehicleBlackList);
            if(AffectedRow>0)
            {
                pObjVehicleBlackList.Id = 1;
            }
            else
            {
                pObjVehicleBlackList.Id = 0;
            }
            return Json(pObjVehicleBlackList, JsonRequestBehavior.AllowGet);
        }
        // Get All BlackListed Vehicles
        public ActionResult BlackListedVehicle()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            HttpCookie cookie = new HttpCookie("StoredURLFromLastSession");
            cookie["LastVisited"] = "ResidentVehcile";
            cookie.Expires = DateTime.Now.AddDays(1);
            Response.Cookies.Add(cookie);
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
            return View();
        }
        public ActionResult GetAllVehicleBlackList()
        {
            VehicleBlackList objVehicleBlackList = new VehicleBlackList();
            objVehicleBlackList.Status = 2;
            ResidentVehicleInfoBL objResidentVehicleInfoBL = new ResidentVehicleInfoBL();
            return Json(objResidentVehicleInfoBL.GetAllVehicleBlackList(objVehicleBlackList), JsonRequestBehavior.AllowGet);
        }
        // Vehicles Under Observation
        public ActionResult ObervationVehicles()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            HttpCookie cookie = new HttpCookie("StoredURLFromLastSession");
            cookie["LastVisited"] = "ResidentVehcile";
            cookie.Expires = DateTime.Now.AddDays(1);
            Response.Cookies.Add(cookie);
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
            return View();
        }
        public ActionResult GetAllVehicleUnderObervation()
        {
            VehicleBlackList objVehicleBlackList = new VehicleBlackList();
            objVehicleBlackList.Status = 3;
            ResidentVehicleInfoBL objResidentVehicleInfoBL = new ResidentVehicleInfoBL();
            return Json(objResidentVehicleInfoBL.GetAllVehicleBlackList(objVehicleBlackList), JsonRequestBehavior.AllowGet);
        }
        // Resident Vehicle Not Exit
        public ActionResult VehiclesNotExit()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            HttpCookie cookie = new HttpCookie("StoredURLFromLastSession");
            cookie["LastVisited"] = "ResidentVehcile";
            cookie.Expires = DateTime.Now.AddDays(1);
            Response.Cookies.Add(cookie);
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
            return View();
        }
        public ActionResult GetResidentVechileNotExit()
        {
            ResidentVehicleInfoBL objResidentVehicleInfoBL = new ResidentVehicleInfoBL();
            return Json(objResidentVehicleInfoBL.GetResidentVechileNotExit(), JsonRequestBehavior.AllowGet);
        }
        public ActionResult GetResidentVechileByKeyword(FormCollection collection)
        {
            ResidentVehicleInfoBL objResidentVehicleInfoBL = new ResidentVehicleInfoBL();
            string sKeyword = collection["sKeyword"];
          
            string StartDate = collection["KeyStartDate"];
            string EndDate = collection["KeyEndDate"];
            string StartTime= collection["KeyStartTime"];
            string EndTime = collection["KeyEndTime"];

            if (StartDate=="")
            {
                StartDate = "2021-02-01";
            }
           if(EndDate=="")
            {
                EndDate = Convert.ToString(System.DateTime.Now);
            }
            if(StartTime=="")
            {
                StartTime = "00:00:00";
            }
            if(EndTime=="")
            {
                EndTime = "23:59:00";
            }
            return Json(objResidentVehicleInfoBL.GetResidentVechileByKeyword(sKeyword, Convert.ToDateTime(StartDate),Convert.ToDateTime(EndDate), Convert.ToDateTime(StartTime), Convert.ToDateTime(EndTime)), JsonRequestBehavior.AllowGet);
        }
        public ActionResult GetBlackWhiteUnderObservationList()
        {
            ResidentVehicleInfoBL objResidentVehicleInfoBL = new ResidentVehicleInfoBL();
            return Json(objResidentVehicleInfoBL.GetBlackWhiteUnderObservationList(), JsonRequestBehavior.AllowGet);
        }

        public ActionResult VehicleInOutLog(string id)
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            HttpCookie cookie = new HttpCookie("StoredURLFromLastSession");
            cookie["LastVisited"] = "ResidentVehcile";
            cookie.Expires = DateTime.Now.AddDays(1);
            Response.Cookies.Add(cookie);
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
            ResidentVehicleInfoBL objResidentVehcileEntryBL = new ResidentVehicleInfoBL();
           // ResidentVechileEntryBO objResidentVechileEntryBO = new ResidentVechileEntryBO();
           // objResidentVechileEntryBO.EntryDateTime = System.DateTime.Now;
            int StartIndex = 0;
            if (id == null)
            {
                StartIndex = 0;
            }
            else
            {
                StartIndex = Convert.ToInt32(id);
            }
            //  DataSet dt = objResidentVehcileEntryBL.GetResidentVechileInOutLog( StartIndex, 50);
            //  ViewData["VehicleLog"] = dt;
            List<ResidentVechileEntryBO> objResidentVechileEntryBO = objResidentVehcileEntryBL.GetResidentVechileInOutLog(StartIndex, 50);
            return View(objResidentVechileEntryBO);
        }
    }
}