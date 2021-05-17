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
using System.Web.Helpers;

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
            cookie["LastVisited"] = "InvItemPictures";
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
           
            return View();
        }
        public ActionResult AddItemPicture()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
           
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
            DataSet ds = ItemPictureBL.LoadItemPictureLookupForECom();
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

                   

                    ItemPictureBO.PictureLargePath = baseUrl + "InvItemPicture/LRG" + file.FileName;
                    ItemPictureBO.PictureSmallPath = baseUrl + "InvItemPicture/SML" + file.FileName;
                    
                    WebImage img = new WebImage(file.InputStream);
                    //if (img.Width > 1280)
                    //{
                    //    img.Resize(1280, 720);
                    //}
                    img.Save("~/InvItemPicture/LRG" + file.FileName);
                  //  img.Resize(278, 278);
                    img.Save("~/InvItemPicture/SML" + file.FileName);
                }
                else
                {
                    ItemPictureBO.PictureLargePath = "NoUpdate";
                    ItemPictureBO.PictureSmallPath = "NoUpdate";
                }
                HttpPostedFileBase fileTwo = files[1];
                if (fileTwo.ContentLength > 0)
                {
                    string fname;
                    fname = fileTwo.FileName;
                    fname = Path.Combine(Server.MapPath("~/InvItemPicture/"), fname);
                    var baseUrl = string.Format("{0}://{1}{2}", Request.Url.Scheme, Request.Url.Authority, Url.Content("~"));



                    ItemPictureBO.PictureLargePathTwo = baseUrl + "InvItemPicture/LRG" + fileTwo.FileName;
                    ItemPictureBO.PictureSmallPathTwo = baseUrl + "InvItemPicture/SML" + fileTwo.FileName;

                    WebImage img = new WebImage(fileTwo.InputStream);
                    //if (img.Width > 1280)
                    //{
                    //    img.Resize(1280, 720);
                    //}
                    img.Save("~/InvItemPicture/LRG" + fileTwo.FileName);
                   // img.Resize(150, 150);
                    img.Save("~/InvItemPicture/SML" + fileTwo.FileName);
                }
                else
                {
                    ItemPictureBO.PictureLargePathTwo = "NoUpdate";
                    ItemPictureBO.PictureSmallPathTwo = "NoUpdate";
                }

                HttpPostedFileBase fileThree = files[2];
                if (fileThree.ContentLength > 0)
                {
                    string fname;
                    fname = fileThree.FileName;
                    fname = Path.Combine(Server.MapPath("~/InvItemPicture/"), fname);
                    var baseUrl = string.Format("{0}://{1}{2}", Request.Url.Scheme, Request.Url.Authority, Url.Content("~"));



                    ItemPictureBO.PictureLargePathThree = baseUrl + "InvItemPicture/LRG" + fileThree.FileName;
                    ItemPictureBO.PictureSmallPathThree = baseUrl + "InvItemPicture/SML" + fileThree.FileName;

                    WebImage img = new WebImage(fileThree.InputStream);
                    //if (img.Width > 1280)
                    //{
                    //    img.Resize(1280, 720);
                    //}
                    img.Save("~/InvItemPicture/LRG" + fileThree.FileName);
                   // img.Resize(150, 150);
                    img.Save("~/InvItemPicture/SML" + fileThree.FileName);
                }
                else
                {
                    ItemPictureBO.PictureLargePathThree = "NoUpdate";
                    ItemPictureBO.PictureSmallPathThree = "NoUpdate";
                }
                HttpPostedFileBase fileFour = files[3];
                if (fileFour.ContentLength > 0)
                {
                    string fname;
                    fname = fileFour.FileName;
                    fname = Path.Combine(Server.MapPath("~/InvItemPicture/"), fname);
                    var baseUrl = string.Format("{0}://{1}{2}", Request.Url.Scheme, Request.Url.Authority, Url.Content("~"));



                    ItemPictureBO.PictureLargePathFour = baseUrl + "InvItemPicture/LRG" + fileFour.FileName;
                    ItemPictureBO.PictureSmallPathFour = baseUrl + "InvItemPicture/SML" + fileFour.FileName;

                    WebImage img = new WebImage(fileFour.InputStream);
                    //if (img.Width > 1280)
                    //{
                    //    img.Resize(1280, 720);
                    //}
                    img.Save("~/InvItemPicture/LRG" + fileFour.FileName);
                 //   img.Resize(150, 150);
                    img.Save("~/InvItemPicture/SML" + fileFour.FileName);
                }
                else
                {
                    ItemPictureBO.PictureLargePathFour = "NoUpdate";
                    ItemPictureBO.PictureSmallPathFour = "NoUpdate";
                }
                HttpPostedFileBase fileFive = files[4];
                if (fileFive.ContentLength > 0)
                {
                    string fname;
                    fname = fileFive.FileName;
                    fname = Path.Combine(Server.MapPath("~/InvItemPicture/"), fname);
                    var baseUrl = string.Format("{0}://{1}{2}", Request.Url.Scheme, Request.Url.Authority, Url.Content("~"));



                    ItemPictureBO.PictureLargePathFive = baseUrl + "InvItemPicture/LRG" + fileFive.FileName;
                    ItemPictureBO.PictureSmallPathFive = baseUrl + "InvItemPicture/SML" + fileFive.FileName;

                    WebImage img = new WebImage(fileFour.InputStream);
                    if (img.Width > 1280)
                    {
                        img.Resize(1280, 720);
                    }
                    img.Save("~/InvItemPicture/LRG" + fileFive.FileName);
                  //  img.Resize(150, 150);
                    img.Save("~/InvItemPicture/SML" + fileFive.FileName);
                }
                else
                {
                    ItemPictureBO.PictureLargePathFive = "NoUpdate";
                    ItemPictureBO.PictureSmallPathFive = "NoUpdate";
                }

            }
            else
            {
                ItemPictureBO.PictureLargePath = "NoUpdate";
                ItemPictureBO.PictureSmallPath = "NoUpdate";

                ItemPictureBO.PictureLargePathTwo = "NoUpdate";
                ItemPictureBO.PictureSmallPathTwo = "NoUpdate";

                ItemPictureBO.PictureLargePathThree = "NoUpdate";
                ItemPictureBO.PictureSmallPathThree = "NoUpdate";

                ItemPictureBO.PictureLargePathFour = "NoUpdate";
                ItemPictureBO.PictureSmallPathFour = "NoUpdate";

                ItemPictureBO.PictureLargePathFive = "NoUpdate";
                ItemPictureBO.PictureSmallPathFive = "NoUpdate";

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
            if(ItemPictureBL.SaveItemPicture(ItemPictureBO)>0)
            {
               
            }
            return RedirectToAction("Index", "InvItemPictures");
            // return Json(ItemPictureBL.SaveItemPicture(ItemPictureBO), JsonRequestBehavior.AllowGet);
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