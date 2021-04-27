using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SecurityBO;
using SecurityBL;
using System.Data;
using GeneralSettingBO;
using GeneralSettingBL;
namespace EnterpriseResourcePlanning.Controllers.GeneralSettingManagement.CityManagement
{
    public class CityController : Controller
    {
        // GET: City
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User/Login");
            }
            HttpCookie cookie = new HttpCookie("StoredURLFromLastSession");
            cookie["LastVisited"] = "City";
            cookie.Expires = DateTime.Now.AddDays(1);
            Response.Cookies.Add(cookie);
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10031;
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

            CountryBL objcountryBL = new CountryBL();
            DataTable dtCountry = objcountryBL.LoadActiveCountries();
            ViewData["CountryInfo"] = dtCountry;
            StateBL stateBL = new StateBL();
            DataTable dtState = stateBL.LoadActiveStates();
            ViewData["StateInfo"] = dtState;

            ViewData["leftmenuDashboard"] = "";
            ViewData["leftmenuAttendance"] = "";
            ViewData["leftmenuAttendanceOpen"] = "";
            ViewData["leftmenuHRIS"] = "active";
            ViewData["leftmenuHRISOpen"] = "menu-open";
            ViewData["leftmenuPAYROLL"] = "";
            ViewData["leftmenuLOAN"] = "";
            ViewData["leftmenuINVENTORY"] = "";
            ViewData["leftmenuCosting"] = "";
            ViewData["leftmenuVisitor"] = "";
            ViewData["leftmenuSecurity"] = "";

            ViewData["leftmenuHRISDep"] = "active";
            ViewData["leftmenuAttLeaveType"] = "";
            return View();
        }
        [HttpGet]
        public ActionResult LoadCity()
        {
            CityBL cityBL = new CityBL();
            return Json(cityBL.LoadCity(), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult SaveCity(FormCollection collection)
        {
            CityBO cityBO = new CityBO();
            cityBO.Code = collection["Code"];
            cityBO.Name = collection["Name"];
            if (collection["Status"] == null)
            {
                cityBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                cityBO.Status = 1;
            }
            cityBO.CountryId = Convert.ToInt32(collection["cmbCountry"]);
            cityBO.CountryName = collection["CountryName"];
            cityBO.StateId = Convert.ToInt32(collection["cmbState"]);
            cityBO.StateName = collection["StateName"];
            cityBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            cityBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            cityBO.CreatedDate = System.DateTime.Now;
            cityBO.ModifiedDate = System.DateTime.Now;

            CityBL cityBL = new CityBL();
            return Json(cityBL.SaveCity(cityBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult LoadCityBOById(string id)
        {
            CityBO cityBO = new CityBO();
            cityBO.Id = Convert.ToInt32(id);

            CityBL cityBL = new CityBL();
            return Json(cityBL.LoadCityBOById(cityBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult DeleteCityBO(string id)
        {
            CityBO cityBO = new CityBO();
            cityBO.Id = Convert.ToInt32(id);

            CityBL cityBL = new CityBL();
            return Json(cityBL.DeleteCityBO(cityBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult UpdateCityBO(FormCollection collection)
        {
            CityBO cityBO = new CityBO();
            cityBO.Id = Convert.ToInt32(collection["hdId"]);
            cityBO.Code = collection["Code"];
            cityBO.Name = collection["Name"];
            if (collection["Status"] == null)
            {
                cityBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                cityBO.Status = 1;
            }
            cityBO.CountryId = Convert.ToInt32(collection["cmbCountry"]);
            cityBO.CountryName = collection["CountryName"];
            cityBO.StateId = Convert.ToInt32(collection["cmbState"]);
            cityBO.StateName = collection["StateName"];
            cityBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            cityBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            cityBO.CreatedDate = System.DateTime.Now;
            cityBO.ModifiedDate = System.DateTime.Now;

            CityBL cityBL = new CityBL();
            return Json(cityBL.UpdateCityBO(cityBO), JsonRequestBehavior.AllowGet);
        }


    }
}