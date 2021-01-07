using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SecurityBO;
using SecurityBL;
using System.Data;
using HrisBL;
using HrisBO;
namespace EnterpriseResourcePlanning.Controllers.ShiftManagement
{
    public class ShiftController : Controller
    {
        // GET: Shift
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User/Login");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 3;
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
            DataTable dtMaxCode = objSecZoneGateBL.LoadMaxCode(10);
            ViewData["ShiftCode"] = dtMaxCode;
            return View();
        }
        public JsonResult LoadData()
        {
            ShiftBL objShiftBL = new ShiftBL();
            return Json(objShiftBL.LoadShift(), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public JsonResult SaveShift(FormCollection collection)
        {
            Shift shift = new Shift();
            shift.Code = collection["Code"];
            shift.Name = collection["Name"];
            shift.Description = collection["Description"];
            if (collection["txtStartTime"].ToString()== "")
            {
                shift.StartTime = System.DateTime.Now;
            }
            else
            {
                shift.StartTime = Convert.ToDateTime(collection["txtStartTime"]);
            }
            if (collection["txtEndTime"].ToString() == "")
            {
                shift.EndTime = System.DateTime.Now;
            }
            else
            {
                shift.EndTime = Convert.ToDateTime(collection["txtEndTime"]);
            }
            

            if (collection["Status"] == null)
            {
                shift.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                shift.Status = 1;
            }
            if (collection["chkTwentyFour"] == null)
            {
                shift.TwentyFourHour = 0;
            }
            else if (collection["chkTwentyFour"].ToString() == "on")
            {
                shift.TwentyFourHour = 1;
            }
            
            shift.CreatedBy = Convert.ToInt32(Session["UserId"]); ;
            shift.CreatedDate = System.DateTime.Now;
            shift.ModifiedBy = Convert.ToInt32(Session["UserId"]); ;
            shift.ModifiedDate = System.DateTime.Now;

            ShiftBL objShiftBL = new ShiftBL();


            return Json(objShiftBL.SaveShift(shift), JsonRequestBehavior.AllowGet);
            // ViewData["CMSTypeInfo"] = dt;
            // return View("Index");
        }
        [HttpGet]
        public JsonResult DeleteShift(string id)
        {

            Shift objShift = new Shift();
            objShift.Id = Convert.ToInt32(id);

            ShiftBL objShiftBL = new ShiftBL();
            return Json(objShiftBL.DeleteShift(objShift), JsonRequestBehavior.AllowGet);
            // DataTable dt = objCMSTypeBL.DeleteCMSType(cmsType);
            // ViewData["CMSTypeInfo"] = dt;
            // return View("Index");
        }
        [HttpGet]
        public JsonResult EditShift(string id)
        {
            Shift objShift = new Shift();
            objShift.Id = Convert.ToInt32(id);
            ShiftBL objShiftBL = new ShiftBL();
            return Json(objShiftBL.LoadShiftById(objShift), JsonRequestBehavior.AllowGet);

        }
        [HttpPost]
        public JsonResult UpdateShift(FormCollection collection)
        {

            Shift shift = new Shift();
            shift.Id = Convert.ToInt32(collection["hdId"]);
            shift.Code = collection["Code"];
            shift.Name = collection["Name"];
            shift.Description = collection["Description"];
            shift.StartTime = Convert.ToDateTime(collection["txtStartTime"]);
            shift.EndTime = Convert.ToDateTime(collection["txtEndTime"]);
            if (collection["Status"] == null)
            {
                shift.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                shift.Status = 1;
            }
            shift.CreatedBy = Convert.ToInt32(Session["UserId"]); ;
            shift.CreatedDate = System.DateTime.Now;
            shift.ModifiedBy = Convert.ToInt32(Session["UserId"]); ;
            shift.ModifiedDate = System.DateTime.Now;

            ShiftBL objShiftBL = new ShiftBL();


            return Json(objShiftBL.UpdateShift(shift), JsonRequestBehavior.AllowGet);
            // ViewData["CMSTypeInfo"] = dt;
            // return View("Index");
        }
        [HttpPost]
        public JsonResult LoadShiftById(FormCollection collection)
        {
            Shift objShiftBO = new Shift();
            objShiftBO.Id = Convert.ToInt32(collection["ShiftId"]);
            ShiftBL objShiftBL = new ShiftBL();
            return Json(objShiftBL.LoadShiftById(objShiftBO), JsonRequestBehavior.AllowGet);
        }
    }
}