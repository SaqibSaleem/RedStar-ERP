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


namespace EnterpriseResourcePlanning.Controllers.InventoryManagment.ItemTypeManagement
{
    public class ItemTypeController : Controller
    {
        // GET: ItemType
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User/Login");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10025;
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
        public ActionResult LoadItemType()
        {
            ItemTypeBL itemTypeBL = new ItemTypeBL();
            return Json(itemTypeBL.LoadItemType(), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult SaveItemType(FormCollection collection)
        {
            ItemTypeBO itemTypeBO = new ItemTypeBO();
            HttpFileCollectionBase files = Request.Files;
            if (files.Count > 0)
            {
                HttpPostedFileBase file = files[0];
                string fname;
                fname = file.FileName;
                fname = Path.Combine(Server.MapPath("~/FileTypePictures/"), fname);
                var baseUrl = string.Format("{0}://{1}{2}", Request.Url.Scheme, Request.Url.Authority, Url.Content("~"));
                file.SaveAs(fname);
                itemTypeBO.Picture = baseUrl + "FileTypePictures/" + file.FileName;
            }
            else
            {
                itemTypeBO.Picture = "NoUpdate";
            }
            itemTypeBO.Code = collection["Code"];
            itemTypeBO.Name = collection["Name"];
            itemTypeBO.Description = collection["Description"];
            if (collection["Status"] == null)
            {
                itemTypeBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                itemTypeBO.Status = 1;
            }
            itemTypeBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            itemTypeBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            itemTypeBO.CreatedDate = System.DateTime.Now;
            itemTypeBO.ModifiedDate = System.DateTime.Now;

            ItemTypeBL itemTypeBL = new ItemTypeBL();
            return Json(itemTypeBL.SaveItemType(itemTypeBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult LoadItemTypeById(string id)
        {
            ItemTypeBO itemTypeBO = new ItemTypeBO();
            itemTypeBO.Id = Convert.ToInt32(id);

            ItemTypeBL itemTypeBL = new ItemTypeBL();
            return Json(itemTypeBL.LoadItemTypeById(itemTypeBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult DeleteItemType(string id)
        {
            ItemTypeBO itemTypeBO = new ItemTypeBO();
            itemTypeBO.Id = Convert.ToInt32(id);
            ItemTypeBL itemTypeBL = new ItemTypeBL();
            return Json(itemTypeBL.DeleteItemType(itemTypeBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult UpdateItemType(FormCollection collection)
        {
            ItemTypeBO itemTypeBO = new ItemTypeBO();
            HttpFileCollectionBase files = Request.Files;
            if (files.Count > 0)
            {
                HttpPostedFileBase file = files[0];
                string fname = file.FileName;
                fname = Path.Combine(Server.MapPath("~/FileTypePictures/"), fname);
                var baseUrl = string.Format("{0}://{1}{2}", Request.Url.Scheme, Request.Url.Authority, Url.Content("~"));
                file.SaveAs(fname);
                itemTypeBO.Picture = baseUrl + "FileTypePictures/" + file.FileName;
            }
            else
            {
                itemTypeBO.Picture = "NoUpdate";
            }
            itemTypeBO.Id = Convert.ToInt32(collection["hdId"]);
            itemTypeBO.Code = collection["Code"];
            itemTypeBO.Name = collection["Name"];
            itemTypeBO.Description = collection["Description"];
            if (collection["Status"] == null)
            {
                itemTypeBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                itemTypeBO.Status = 1;
            }
            itemTypeBO.CreatedBy = Convert.ToInt32(Session["UserId"]); ;
            itemTypeBO.CreatedDate = System.DateTime.Now;
            itemTypeBO.ModifiedBy = Convert.ToInt32(Session["UserId"]); ;
            itemTypeBO.ModifiedDate = System.DateTime.Now;

            ItemTypeBL itemTypeBL = new ItemTypeBL();
            return Json(itemTypeBL.UpdateItemType(itemTypeBO), JsonRequestBehavior.AllowGet);
        }
    }
}