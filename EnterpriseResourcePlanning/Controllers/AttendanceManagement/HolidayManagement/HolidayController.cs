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
namespace EnterpriseResourcePlanning.Controllers.AttendanceManagement.HolidayManagement
{
    public class HolidayController : Controller
    {
        // GET: Holiday
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User/Login");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10006;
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
        public JsonResult LoadData()
        {

            HolidayBL objHolidayBL = new HolidayBL();
            return Json(objHolidayBL.LoadHoliday(), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public JsonResult SaveHoliday(FormCollection collection)
        {
            HolidayBO objHolidayBO = new HolidayBO();
            objHolidayBO.Code = collection["Code"];
            objHolidayBO.Name = collection["Name"];
            objHolidayBO.Description = collection["Description"];
            if (collection["txtStartDate"] == "")
            {
                objHolidayBO.StartDate = System.DateTime.Now;
            }
            else
            {
                objHolidayBO.StartDate = Convert.ToDateTime(collection["txtStartDate"]);
            }
            if (collection["txtEndDate"] == "")
            {
                objHolidayBO.EndDate = System.DateTime.Now;
            }
            else
            {
                objHolidayBO.EndDate = Convert.ToDateTime(collection["txtEndDate"]);
            }
            
            
            if (collection["Status"] == null)
            {
                objHolidayBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                objHolidayBO.Status = 1;
            }
            objHolidayBO.CreatedBy = Convert.ToInt32(Session["UserId"]); ;
            objHolidayBO.CreatedDate = System.DateTime.Now;
            objHolidayBO.ModifiedBy = Convert.ToInt32(Session["UserId"]); ;
            objHolidayBO.ModifiedDate = System.DateTime.Now;

            HolidayBL objHolidayBL = new HolidayBL();


            return Json(objHolidayBL.SaveHoliday(objHolidayBO), JsonRequestBehavior.AllowGet);
            // ViewData["CMSTypeInfo"] = dt;
            // return View("Index");
        }
        [HttpGet]
        public JsonResult DeleteHoliday(string id)
        {

            HolidayBO objHolidayBO = new HolidayBO();
            objHolidayBO.Id = Convert.ToInt32(id);

            HolidayBL objHolidayBL = new HolidayBL();
            return Json(objHolidayBL.DeleteHoliday(objHolidayBO), JsonRequestBehavior.AllowGet);
           
        }
        [HttpGet]
        public JsonResult EditHoliday(string id)
        {
            HolidayBO objHolidayBO = new HolidayBO();
            objHolidayBO.Id = Convert.ToInt32(id);
            HolidayBL objHolidayBL = new HolidayBL();
            return Json(objHolidayBL.LoadHolidayById(objHolidayBO), JsonRequestBehavior.AllowGet);

        }
        [HttpPost]
        public JsonResult UpdateHoliday(FormCollection collection)
        {

            HolidayBO objHolidayBO = new HolidayBO();
            objHolidayBO.Id = Convert.ToInt32(collection["hdId"]);
            objHolidayBO.Code = collection["Code"];
            objHolidayBO.Name = collection["Name"];
            objHolidayBO.Description = collection["Description"];
            objHolidayBO.StartDate = Convert.ToDateTime(collection["txtStartDate"]);
            objHolidayBO.EndDate = Convert.ToDateTime(collection["txtEndDate"]);
            if (collection["Status"] == null)
            {
                objHolidayBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                objHolidayBO.Status = 1;
            }
            objHolidayBO.CreatedBy = Convert.ToInt32(Session["UserId"]); ;
            objHolidayBO.CreatedDate = System.DateTime.Now;
            objHolidayBO.ModifiedBy = Convert.ToInt32(Session["UserId"]); ;
            objHolidayBO.ModifiedDate = System.DateTime.Now;
            HolidayBL objHolidayBL = new HolidayBL();
            return Json(objHolidayBL.UpdateHoliday(objHolidayBO), JsonRequestBehavior.AllowGet);
          
        }
    }
}