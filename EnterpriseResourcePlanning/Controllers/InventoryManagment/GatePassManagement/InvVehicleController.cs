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

namespace EnterpriseResourcePlanning.Controllers.InventoryManagment.GatePassManagement
{
    public class InvVehicleController : Controller
    {
        // GET: InvVehicle
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 70085;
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
        public ActionResult LoadVehicle()
        {
            VehicleBL VehicleBL = new VehicleBL();
            return Json(VehicleBL.LoadVehicle(), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult LoadVehicleById(string id)
        {
            VehicleBO VehicleBO = new VehicleBO();
            VehicleBO.Id = Convert.ToInt32(id);
            VehicleBL VehicleBL = new VehicleBL();
            return Json(VehicleBL.LoadVehicleById(VehicleBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult DeleteVehicle(string id)
        {
            VehicleBO VehicleBO = new VehicleBO();
            VehicleBO.Id = Convert.ToInt32(id);
            VehicleBL VehicleBL = new VehicleBL();
            return Json(VehicleBL.DeleteVehicle(VehicleBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult SaveVehicle(FormCollection collection)
        {
            VehicleBO VehicleBO = new VehicleBO();
            VehicleBO.OwnerName = collection["OwnerName"];
            VehicleBO.VehcileNo = collection["VehcileNo"];
            VehicleBO.Description = collection["Description"];
            VehicleBO.OwnPrivate = collection["OwnPrivate"];
            if (collection["Status"] == null)
            {
                VehicleBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                VehicleBO.Status = 1;
            }
            VehicleBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            VehicleBO.CreatedDate = System.DateTime.Now;

            VehicleBL VehicleBL = new VehicleBL();
            return Json(VehicleBL.SaveVehicle(VehicleBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult UpdateVehicle(FormCollection collection)
        {
            VehicleBO VehicleBO = new VehicleBO();
            VehicleBO.Id = Convert.ToInt32(collection["hdId"]);
            VehicleBO.OwnerName = collection["OwnerName"];
            VehicleBO.VehcileNo = collection["VehcileNo"];
            VehicleBO.OwnPrivate = collection["OwnPrivate"];
            VehicleBO.Description = collection["Description"];
            if (collection["Status"] == null)
            {
                VehicleBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                VehicleBO.Status = 1;
            }
            VehicleBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            VehicleBO.ModifiedDate = System.DateTime.Now;

            VehicleBL VehicleBL = new VehicleBL();
            return Json(VehicleBL.UpdateVehicle(VehicleBO), JsonRequestBehavior.AllowGet);

        }
    }
}