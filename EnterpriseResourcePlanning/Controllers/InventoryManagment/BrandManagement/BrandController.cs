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
using System.IO;
using System.Web.Http.Cors;
namespace EnterpriseResourcePlanning.Controllers.InventoryManagment.BrandManagement
{
    public class BrandController : Controller
    {
        // GET: Brand
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User/Login");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10004;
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

            BrandBL objBrandBL = new BrandBL();
            return Json(objBrandBL.LoadBrand(), JsonRequestBehavior.AllowGet);

        }
        [HttpPost]
        public JsonResult SaveBrand(FormCollection collection)
        {
            BrandBO objBrandBO = new BrandBO();
            HttpFileCollectionBase files = Request.Files;
            if (files.Count > 0)
            {
                HttpPostedFileBase file = files[0];
                string fname;
                fname = file.FileName;
                fname = Path.Combine(Server.MapPath("~/BrandPicture/"), fname);
                var baseUrl = string.Format("{0}://{1}{2}", Request.Url.Scheme, Request.Url.Authority, Url.Content("~"));
                file.SaveAs(fname);
                objBrandBO.Picture = baseUrl + "BrandPicture/" + file.FileName;

            }
            else
            {
                objBrandBO.Picture = "NoUpdate";
            }

            objBrandBO.Code = collection["Code"];
            objBrandBO.Name = collection["Name"];
            objBrandBO.Description = collection["Description"];
            if (collection["Status"] == null)
            {
                objBrandBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                objBrandBO.Status = 1;
            }
            if (collection["EcomStatus"] == null)
            {
                objBrandBO.EcomStatus = 0;
            }
            else if (collection["EcomStatus"].ToString() == "on")
            {
                objBrandBO.EcomStatus = 1;
            }
            
            objBrandBO.CreatedBy = Convert.ToInt32(Session["UserId"]); ;
            objBrandBO.CreatedDate = System.DateTime.Now;
            objBrandBO.ModifiedBy = Convert.ToInt32(Session["UserId"]); ;
            objBrandBO.ModifiedDate = System.DateTime.Now;
            
            BrandBL objBrandBL = new BrandBL();


            return Json(objBrandBL.SaveBrand(objBrandBO), JsonRequestBehavior.AllowGet);

        }
        [HttpGet]
        public JsonResult DeleteBrand(string id)
        {

            BrandBO objBrandBO = new BrandBO();
            objBrandBO.Id = Convert.ToInt32(id);

            BrandBL objBrandBL = new BrandBL();
            return Json(objBrandBL.DeleteBrand(objBrandBO), JsonRequestBehavior.AllowGet);

        }
        [HttpGet]
        public JsonResult EditBrand(string id)
        {

            BrandBO objBrandBO = new BrandBO();
            objBrandBO.Id = Convert.ToInt32(id);
            BrandBL objBrandBL = new BrandBL();
            return Json(objBrandBL.LoadBrandById(objBrandBO), JsonRequestBehavior.AllowGet);

        }
        [HttpPost]
        public JsonResult UpdateBrand(FormCollection collection)
        {
            BrandBO objBrandBO = new BrandBO();

            HttpFileCollectionBase files = Request.Files;
            if (files.Count > 0)
            {
                HttpPostedFileBase file = files[0];
                string fname;
                fname = file.FileName;
                fname = Path.Combine(Server.MapPath("~/BrandPicture/"), fname);
                var baseUrl = string.Format("{0}://{1}{2}", Request.Url.Scheme, Request.Url.Authority, Url.Content("~"));
                file.SaveAs(fname);
                objBrandBO.Picture = baseUrl + "BrandPicture/" + file.FileName;

            }
            else
            {
                objBrandBO.Picture = "NoUpdate";
            }
            objBrandBO.Id = Convert.ToInt32(collection["hdId"]);
            objBrandBO.Code = collection["Code"];
            objBrandBO.Name = collection["Name"];
            objBrandBO.Description = collection["Description"];
            if (collection["Status"] == null)
            {
                objBrandBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                objBrandBO.Status = 1;
            }
            if (collection["EcomStatus"] == null)
            {
                objBrandBO.EcomStatus = 0;
            }
            else if (collection["EcomStatus"].ToString() == "on")
            {
                objBrandBO.EcomStatus = 1;
            }
            
            objBrandBO.CreatedBy = Convert.ToInt32(Session["UserId"]); ;
            objBrandBO.CreatedDate = System.DateTime.Now;
            objBrandBO.ModifiedBy = Convert.ToInt32(Session["UserId"]); ;
            objBrandBO.ModifiedDate = System.DateTime.Now;

            BrandBL objBrandBL = new BrandBL();


            return Json(objBrandBL.UpdateBrand(objBrandBO), JsonRequestBehavior.AllowGet);
            // ViewData["CMSTypeInfo"] = dt;
            // return View("Index");
        }
        [EnableCors(origins: "*", headers: "*", methods: "*")]
        public JsonResult LoadBrandForMobileApp()
        {

            BrandBL objBrandBL = new BrandBL();
            return Json(objBrandBL.LoadBrandForMobileApp(), JsonRequestBehavior.AllowGet);

        }
    }
}