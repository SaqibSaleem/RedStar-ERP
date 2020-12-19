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
using GeneralSettingBL;
using System.IO;

namespace EnterpriseResourcePlanning.Controllers.InventoryManagment.StoreManagement
{
    public class StoreController : Controller
    {
        // GET: Store
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User/Login");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10028;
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
            // Get Countries
            CountryBL objcountryBL = new CountryBL();
            DataTable dtCountry = objcountryBL.LoadActiveCountries();
            ViewData["CountryInfo"] = dtCountry;
            // Get States
            StateBL stateBL = new StateBL();
            DataTable dtStates = stateBL.LoadActiveStates();
            ViewData["StateInfo"] = dtStates;
            // Get Cities
            CityBL cityBL = new CityBL();
            DataTable dtCity = cityBL.LoadActiveCities();
            ViewData["CityInfo"] = dtCity;

            return View();
        }
        [HttpGet]
        public ActionResult LoadStore()
        {
            StoreBL storeBL = new StoreBL();
            return Json(storeBL.LoadStore(), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult LoadStoreById(string id)
        {
            StoreBO storeBO = new StoreBO();
            storeBO.Id = Convert.ToInt32(id);

            StoreBL storeBL = new StoreBL();
            return Json(storeBL.LoadStoreById(storeBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult DeleteStore(string id)
        {
            StoreBO storeBO = new StoreBO();
            storeBO.Id = Convert.ToInt32(id);
            StoreBL storeBL = new StoreBL();
            return Json(storeBL.DeleteStore(storeBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult SaveStore(FormCollection collection)
        {
            StoreBO StoreBO = new StoreBO();
            HttpFileCollectionBase files = Request.Files;
            if (files.Count > 0)
            {
                HttpPostedFileBase file = files[0];
                string fname;
                fname = file.FileName;
                fname = Path.Combine(Server.MapPath("~/StorePicture/"), fname);
                var baseUrl = string.Format("{0}://{1}{2}", Request.Url.Scheme, Request.Url.Authority, Url.Content("~"));
                file.SaveAs(fname);
                StoreBO.Picture = baseUrl + "StorePicture/" + file.FileName;
            }
            else
            {
                StoreBO.Picture = "NoUpdate";
            }
            StoreBO.Code = collection["Code"];
            StoreBO.Name = collection["Name"];
            if (collection["Status"] == null)
            {
                StoreBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                StoreBO.Status = 1;
            }
            StoreBO.Address = collection["Address"];
            StoreBO.CountryId = Convert.ToInt32(collection["CountryId"]);
            StoreBO.CountryName = collection["CountryName"];
            StoreBO.StateId = Convert.ToInt32(collection["StateId"]);
            StoreBO.StateName = collection["StateName"];
            StoreBO.CityId = Convert.ToInt32(collection["CityId"]);
            StoreBO.CityName = collection["CityName"];
            StoreBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            StoreBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            StoreBO.CreatedDate = System.DateTime.Now;
            StoreBO.ModifiedDate = System.DateTime.Now;

            StoreBL storeBL = new StoreBL();
            return Json(storeBL.SaveStore(StoreBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult UpdateStore(FormCollection collection)
        {
            StoreBO StoreBO = new StoreBO();
            HttpFileCollectionBase files = Request.Files;
            if (files.Count > 0)
            {
                HttpPostedFileBase file = files[0];
                string fname;
                fname = file.FileName;
                fname = Path.Combine(Server.MapPath("~/StorePicture/"), fname);
                var baseUrl = string.Format("{0}://{1}{2}", Request.Url.Scheme, Request.Url.Authority, Url.Content("~"));
                file.SaveAs(fname);
                StoreBO.Picture = baseUrl + "StorePicture/" + file.FileName;
            }
            else
            {
                StoreBO.Picture = "NoUpdate";
            }
            StoreBO.Id = Convert.ToInt32(collection["hdId"]);
            StoreBO.Code = collection["Code"];
            StoreBO.Name = collection["Name"];
            if (collection["Status"] == null)
            {
                StoreBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                StoreBO.Status = 1;
            }
            StoreBO.Address = collection["Address"];
            StoreBO.CountryId = Convert.ToInt32(collection["CountryId"]);
            StoreBO.CountryName = collection["CountryName"];
            StoreBO.StateId = Convert.ToInt32(collection["StateId"]);
            StoreBO.StateName = collection["StateName"];
            StoreBO.CityId = Convert.ToInt32(collection["CityId"]);
            StoreBO.CityName = collection["CityName"];
            StoreBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            StoreBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            StoreBO.CreatedDate = System.DateTime.Now;
            StoreBO.ModifiedDate = System.DateTime.Now;
            StoreBL storeBL = new StoreBL();
            return Json(storeBL.UpdateStore(StoreBO), JsonRequestBehavior.AllowGet);
        }

    }
}