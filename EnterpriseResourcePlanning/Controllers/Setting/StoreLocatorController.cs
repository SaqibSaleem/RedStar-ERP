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

namespace EnterpriseResourcePlanning.Controllers.Setting
{
    public class StoreLocatorController : Controller
    {
        // GET: StoreLocator
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            HttpCookie cookie = new HttpCookie("StoredURLFromLastSession");
            cookie["LastVisited"] = "Item";
            cookie.Expires = DateTime.Now.AddDays(1);
            Response.Cookies.Add(cookie);
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10110;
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
        public ActionResult LoadStoreLocator()
        {
            StoreLocatorBL StoreLocatorBL = new StoreLocatorBL();
            return Json(StoreLocatorBL.LoadStoreLocator(), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult LoadStoreLocatorById(string id)
        {
            StoreLocatorBO StoreLocatorBO = new StoreLocatorBO();
            StoreLocatorBO.Id = Convert.ToInt32(id);
            StoreLocatorBL StoreLocatorBL = new StoreLocatorBL();
            return Json(StoreLocatorBL.LoadStoreLocatorById(StoreLocatorBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult DeleteStoreLocator(string id)
        {
            StoreLocatorBO StoreLocatorBO = new StoreLocatorBO();
            StoreLocatorBO.Id = Convert.ToInt32(id);
            StoreLocatorBL StoreLocatorBL = new StoreLocatorBL();
            return Json(StoreLocatorBL.DeleteStoreLocator(StoreLocatorBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult SaveStoreLocator(FormCollection collection)
        {
            StoreLocatorBO StoreLocatorBO = new StoreLocatorBO();
            StoreLocatorBO.StoreName = collection["StoreName"];
            StoreLocatorBO.StoreAddress = collection["StoreAddress"];
            StoreLocatorBO.ContactNo = collection["ContactNo"];
            StoreLocatorBO.MobileNo = collection["MobileNo"];
            StoreLocatorBO.WhatsappNo = collection["WhatsappNo"];
            StoreLocatorBO.Longitude = collection["Longitude"];
            StoreLocatorBO.Latitude = collection["Latitude"];
            StoreLocatorBO.EmailAddress = collection["EmailAddress"];
            HttpFileCollectionBase files = Request.Files;
            if (files.Count > 0)
            {
                HttpPostedFileBase file = files[0];
                string fname;
                fname = file.FileName;
                if (fname != "")
                {
                    fname = Path.Combine(Server.MapPath("~/StoreLocatorPic/"), fname);
                    var baseUrl = string.Format("{0}://{1}{2}", Request.Url.Scheme, Request.Url.Authority, Url.Content("~"));
                    file.SaveAs(fname);
                    StoreLocatorBO.StorePicture = baseUrl + "StoreLocatorPic/" + file.FileName;
                }
                else
                {
                    StoreLocatorBO.StorePicture = "NoUpdate";
                }
            }
            else
            {
                StoreLocatorBO.StorePicture = "NoUpdate";
            }
            if (collection["Status"] == null)
            {
                StoreLocatorBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                StoreLocatorBO.Status = 1;
            }
            StoreLocatorBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            StoreLocatorBO.CreatedDate = System.DateTime.Now;

            StoreLocatorBL StoreLocatorBL = new StoreLocatorBL();
            return Json(StoreLocatorBL.SaveStoreLocator(StoreLocatorBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult UpdateStoreLocator(FormCollection collection)
        {
            StoreLocatorBO StoreLocatorBO = new StoreLocatorBO();
            StoreLocatorBO.Id = Convert.ToInt32(collection["hdId"]);
            StoreLocatorBO.StoreName = collection["StoreName"];
            StoreLocatorBO.StoreAddress = collection["StoreAddress"];
            StoreLocatorBO.ContactNo = collection["ContactNo"];
            StoreLocatorBO.MobileNo = collection["MobileNo"];
            StoreLocatorBO.WhatsappNo = collection["WhatsappNo"];
            StoreLocatorBO.Longitude = collection["Longitude"];
            StoreLocatorBO.Latitude = collection["Latitude"];
            StoreLocatorBO.EmailAddress = collection["EmailAddress"];
            HttpFileCollectionBase files = Request.Files;
            if (files.Count > 0)
            {
                HttpPostedFileBase file = files[0];
                string fname;
                fname = file.FileName;
                if (fname != "")
                {
                    fname = Path.Combine(Server.MapPath("~/StoreLocatorPic/"), fname);
                    var baseUrl = string.Format("{0}://{1}{2}", Request.Url.Scheme, Request.Url.Authority, Url.Content("~"));
                    file.SaveAs(fname);
                    StoreLocatorBO.StorePicture = baseUrl + "StoreLocatorPic/" + file.FileName;
                }
                else
                {
                    StoreLocatorBO.StorePicture = "NoUpdate";
                }
            }
            else
            {
                StoreLocatorBO.StorePicture = "NoUpdate";
            }
            if (collection["Status"] == null)
            {
                StoreLocatorBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                StoreLocatorBO.Status = 1;
            }
            StoreLocatorBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            StoreLocatorBO.ModifiedDate = System.DateTime.Now;

            StoreLocatorBL StoreLocatorBL = new StoreLocatorBL();
            return Json(StoreLocatorBL.UpdateStoreLocator(StoreLocatorBO), JsonRequestBehavior.AllowGet);
        }
    }
}