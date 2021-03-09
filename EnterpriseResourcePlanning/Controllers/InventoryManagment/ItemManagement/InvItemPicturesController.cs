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

namespace EnterpriseResourcePlanning.Controllers.InventoryManagment.ItemManagement
{
    public class InvItemPicturesController : Controller
    {
        // GET: InvItemPictures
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
            objSecZoneGateBO.FormId = 10105;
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
            ItemPictureBL ItemPictureBL = new ItemPictureBL();
            DataSet ds = ItemPictureBL.LoadItemPictureLookup();
            ViewData["ItemPicture"] = ds;

            return View();
        }
        [HttpGet]
        public ActionResult LoadItemPicture()
        {
            ItemPictureBL ItemPictureBL = new ItemPictureBL();
            return Json(ItemPictureBL.LoadItemPicture(), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult LoadItemPictureById(string id)
        {
            ItemPictureBO ItemPictureBO = new ItemPictureBO();
            ItemPictureBO.Id = Convert.ToInt32(id);
            ItemPictureBL ItemPictureBL = new ItemPictureBL();
            return Json(ItemPictureBL.LoadItemPictureById(ItemPictureBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult DeleteItemPicture(string id)
        {
            ItemPictureBO ItemPictureBO = new ItemPictureBO();
            ItemPictureBO.Id = Convert.ToInt32(id);
            ItemPictureBL ItemPictureBL = new ItemPictureBL();
            return Json(ItemPictureBL.DeleteItemPicture(ItemPictureBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult SaveItemPicture(FormCollection collection)
        {
            ItemPictureBO ItemPictureBO = new ItemPictureBO();
            HttpFileCollectionBase files = Request.Files;
            if (files.Count > 0)
            {
                HttpPostedFileBase file = files[0];
                if (file.ContentLength > 0)
                {
                    string fname;
                    fname = file.FileName;
                    fname = Path.Combine(Server.MapPath("~/InvItemPicture/"), fname);
                    var baseUrl = string.Format("{0}://{1}{2}", Request.Url.Scheme, Request.Url.Authority, Url.Content("~"));
                    file.SaveAs(fname);
                    ItemPictureBO.PictureLargePath = baseUrl + "InvItemPicture/" + file.FileName;
                }
                else
                {
                    ItemPictureBO.PictureLargePath = "NoUpdate";
                }
            }
            else
            {
                ItemPictureBO.PictureLargePath = "NoUpdate";
            }
            HttpFileCollectionBase small = Request.Files;
            if (small.Count > 0)
            {
                HttpPostedFileBase file = small[1];
                if (file.ContentLength > 0)
                {
                    string fname;
                    fname = file.FileName;
                    fname = Path.Combine(Server.MapPath("~/InvItemPicture/"), fname);
                    var baseUrl = string.Format("{0}://{1}{2}", Request.Url.Scheme, Request.Url.Authority, Url.Content("~"));
                    file.SaveAs(fname);
                    ItemPictureBO.PictureSmallPath = baseUrl + "InvItemPicture/" + file.FileName;
                }
                else
                {
                    ItemPictureBO.PictureSmallPath = "NoUpdate";
                }
            }
            else
            {
                ItemPictureBO.PictureSmallPath = "NoUpdate";
            }
            ItemPictureBO.ItemId = Convert.ToInt32(collection["ItemId"]);
            if (collection["Status"] == null)
            {
                ItemPictureBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                ItemPictureBO.Status = 1;
            }
            ItemPictureBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            ItemPictureBO.CreatedDate = System.DateTime.Now;

            ItemPictureBL ItemPictureBL = new ItemPictureBL();
            return Json(ItemPictureBL.SaveItemPicture(ItemPictureBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult UpdateItemPicture(FormCollection collection)
        {
            ItemPictureBO ItemPictureBO = new ItemPictureBO();
            ItemPictureBO.Id = Convert.ToInt32(collection["hdId"]);
            HttpFileCollectionBase files = Request.Files;
            if (files.Count > 0)
            {
                HttpPostedFileBase file = files[0];
                if (file.ContentLength > 0)
                {
                    string fname;
                    fname = file.FileName;
                    fname = Path.Combine(Server.MapPath("~/InvItemPicture/"), fname);
                    var baseUrl = string.Format("{0}://{1}{2}", Request.Url.Scheme, Request.Url.Authority, Url.Content("~"));
                    file.SaveAs(fname);
                    ItemPictureBO.PictureLargePath = baseUrl + "InvItemPicture/" + file.FileName;
                }
                else
                {
                    ItemPictureBO.PictureLargePath = "NoUpdate";
                }
            }
            else
            {
                ItemPictureBO.PictureLargePath = "NoUpdate";
            }
            HttpFileCollectionBase small = Request.Files;
            if (small.Count > 0)
            {
                HttpPostedFileBase file = small[1];
                if (file.ContentLength > 0)
                {
                    string fname;
                    fname = file.FileName;
                    fname = Path.Combine(Server.MapPath("~/InvItemPicture/"), fname);
                    var baseUrl = string.Format("{0}://{1}{2}", Request.Url.Scheme, Request.Url.Authority, Url.Content("~"));
                    file.SaveAs(fname);
                    ItemPictureBO.PictureSmallPath = baseUrl + "InvItemPicture/" + file.FileName;
                }
                else
                {
                    ItemPictureBO.PictureSmallPath = "NoUpdate";
                }
            }
            else
            {
                ItemPictureBO.PictureSmallPath = "NoUpdate";
            }
            ItemPictureBO.ItemId = Convert.ToInt32(collection["ItemId"]);
            if (collection["Status"] == null)
            {
                ItemPictureBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                ItemPictureBO.Status = 1;
            }
            ItemPictureBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            ItemPictureBO.ModifiedDate = System.DateTime.Now;

            ItemPictureBL ItemPictureBL = new ItemPictureBL();
            return Json(ItemPictureBL.UpdateItemPicture(ItemPictureBO), JsonRequestBehavior.AllowGet);
        }
    }
}