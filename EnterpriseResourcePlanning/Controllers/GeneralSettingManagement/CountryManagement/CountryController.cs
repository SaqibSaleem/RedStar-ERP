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

namespace EnterpriseResourcePlanning.Controllers.GeneralSettingManagement.CountryManagement
{
    public class CountryController : Controller
    {
        // GET: Country
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User/Login");
            }
            HttpCookie cookie = new HttpCookie("StoredURLFromLastSession");
            cookie["LastVisited"] = "Country";
            cookie.Expires = DateTime.Now.AddDays(1);
            Response.Cookies.Add(cookie);
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10029;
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
        public ActionResult LoadCountry()
        {
            CountryBL objcountryBL = new CountryBL();
            return Json(objcountryBL.LoadCountry(), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult SaveCountry(FormCollection collection)
        {
            CountryBO countryBO = new CountryBO();
            countryBO.Code = collection["Code"];
            countryBO.Name = collection["Name"];
            if (collection["Status"] == null)
            {
                countryBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                countryBO.Status = 1;
            }
            countryBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            countryBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            countryBO.CreatedDate = System.DateTime.Now;
            countryBO.ModifiedDate = System.DateTime.Now;

            CountryBL countryBL = new CountryBL();
            return Json(countryBL.SaveCountry(countryBO), JsonRequestBehavior.AllowGet);

        }
        [HttpGet]
        public ActionResult LoadCountryById(string id)
        {
            CountryBO countryBO = new CountryBO();
            countryBO.Id = Convert.ToInt32(id);

            CountryBL countryBL = new CountryBL();
            return Json(countryBL.LoadCountryById(countryBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult DeleteCountry(string id)
        {
            CountryBO countryBO = new CountryBO();
            countryBO.Id = Convert.ToInt32(id);

            CountryBL countryBL = new CountryBL();
            return Json(countryBL.DeleteCountry(countryBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult UpdateCountry(FormCollection collection)
        {
            CountryBO countryBO = new CountryBO();
            countryBO.Id = Convert.ToInt32(collection["hdId"]);
            countryBO.Code = collection["Code"];
            countryBO.Name = collection["Name"];
            if (collection["Status"] == null)
            {
                countryBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                countryBO.Status = 1;
            }
            countryBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            countryBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            countryBO.CreatedDate = System.DateTime.Now;
            countryBO.ModifiedDate = System.DateTime.Now;

            CountryBL countryBL = new CountryBL();
            return Json(countryBL.UpdateCountry(countryBO), JsonRequestBehavior.AllowGet);
        }
    }
}