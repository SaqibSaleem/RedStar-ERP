using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SecurityBO;
using SecurityBL;
using System.Data;
using ResidentbBO;
using ResidentsBL;
namespace EnterpriseResourcePlanning.Controllers.ResidentManagement
{
    public class VehicleTypeController : Controller
    {
        // GET: Vehicle
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            HttpCookie cookie = new HttpCookie("StoredURLFromLastSession");
            cookie["LastVisited"] = "VehicleType";
            cookie.Expires = DateTime.Now.AddDays(1);
            Response.Cookies.Add(cookie);
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10046;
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
            DataTable dtMaxCode = objSecZoneGateBL.LoadMaxCode(8);
            ViewData["VehicleTypeCode"] = dtMaxCode;
            return View();
        }
        [HttpGet]
        public ActionResult LoadVehicle()
        {
            VehicleTypeBL vehicleTypeBL = new VehicleTypeBL();
            return Json(vehicleTypeBL.LoadVehicle(), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult LoadVehicleById(string id)
        {
            VehicleTypeBO vehicleTypeBO = new VehicleTypeBO();
            vehicleTypeBO.Id = Convert.ToInt32(id);
            VehicleTypeBL vehicleTypeBL = new VehicleTypeBL();
            return Json(vehicleTypeBL.LoadVehicleById(vehicleTypeBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult DeleteVehicle(string id)
        {
            VehicleTypeBO vehicleTypeBO = new VehicleTypeBO();
            vehicleTypeBO.Id = Convert.ToInt32(id);
            VehicleTypeBL vehicleTypeBL = new VehicleTypeBL();
            return Json(vehicleTypeBL.DeleteVehicle(vehicleTypeBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult SaveVehicle(FormCollection collection)
        {
            
            VehicleTypeBO vehicleTypeBO = new VehicleTypeBO();
            vehicleTypeBO.VechileTypeCode= collection["VechileTypeCode"];
            vehicleTypeBO.VechileTypeName = collection["VechileTypeName"];
            vehicleTypeBO.Description = collection["Description"];
            vehicleTypeBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            vehicleTypeBO.CreatedDate = System.DateTime.Now;
            if (collection["Status"] == null)
            {
                vehicleTypeBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                vehicleTypeBO.Status = 1;
            }
            VehicleTypeBL vehicleTypeBL = new VehicleTypeBL();
            return Json(vehicleTypeBL.SaveVehicle(vehicleTypeBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult UpdateVehicle(FormCollection collection)
        {
            VehicleTypeBO vehicleTypeBO = new VehicleTypeBO();
            vehicleTypeBO.Id = Convert.ToInt32(collection["hdId"]);
            vehicleTypeBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            vehicleTypeBO.ModifiedDate = System.DateTime.Now;
            vehicleTypeBO.VechileTypeCode = collection["VechileTypeCode"];
            vehicleTypeBO.VechileTypeName = collection["VechileTypeName"];
            vehicleTypeBO.Description = collection["Description"];
            if (collection["Status"] == null)
            {
                vehicleTypeBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                vehicleTypeBO.Status = 1;
            }
            VehicleTypeBL vehicleTypeBL = new VehicleTypeBL();
            return Json(vehicleTypeBL.UpdateVehicle(vehicleTypeBO), JsonRequestBehavior.AllowGet);
        }

    }
}