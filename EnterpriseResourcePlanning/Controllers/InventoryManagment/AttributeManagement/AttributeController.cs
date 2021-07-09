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


namespace EnterpriseResourcePlanning.Controllers.InventoryManagment.AttributeManagement
{
    public class AttributeController : Controller
    {
        // GET: Attribute
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User/Login");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10039;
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
        public ActionResult LoadAttribute()
        {
            AttributeBL attributeBL = new AttributeBL();
            return Json(attributeBL.LoadAttribute(), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult DeleteAttribute(string id)
        {
            AttributeBO attributeBO = new AttributeBO();
            attributeBO.Id = Convert.ToInt32(id);

            AttributeBL attributeBL = new AttributeBL();
            return Json(attributeBL.DeleteAttribute(attributeBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult LoadAttributeById(string id)
        {
            AttributeBO attributeBO = new AttributeBO();
            attributeBO.Id = Convert.ToInt32(id);

            AttributeBL attributeBL = new AttributeBL();
            return Json(attributeBL.LoadAttributeById(attributeBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult SaveAttribute(FormCollection collection)
        {
            AttributeBO attributeBO = new AttributeBO();
            HttpFileCollectionBase files = Request.Files;
            if (files.Count > 0)
            {
                HttpPostedFileBase file = files[0];
                string fname;
                fname = file.FileName;
                fname = Path.Combine(Server.MapPath("~/AttributePicture/"), fname);
                var baseUrl = string.Format("{0}://{1}{2}", Request.Url.Scheme, Request.Url.Authority, Url.Content("~"));
                file.SaveAs(fname);
                attributeBO.Picture = baseUrl + "AttributePicture/" + file.FileName;
            }
            else
            {
                attributeBO.Picture = "NoUpdate";
            }
            attributeBO.Code = collection["Code"];
            attributeBO.Name = collection["Name"];
            attributeBO.Description = collection["Description"];
            if (collection["Status"] == null)
            {
                attributeBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                attributeBO.Status = 1;
            }
            attributeBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            attributeBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            attributeBO.CreatedDate = System.DateTime.Now;
            attributeBO.ModifiedDate = System.DateTime.Now;
            if (collection["AvailbleEcom"] == null)
            {
                attributeBO.AvailableEcomm = 0;
            }
            else if (collection["AvailbleEcom"].ToString() == "on")
            {
                attributeBO.AvailableEcomm = 1;
            }

           
            AttributeBL attributeBL = new AttributeBL();
            return Json(attributeBL.SaveAttribute(attributeBO), JsonRequestBehavior.AllowGet);


        }
        [HttpPost]
        public ActionResult UpdateAttribute(FormCollection collection)
        {
            AttributeBO attributeBO = new AttributeBO();
            HttpFileCollectionBase files = Request.Files;
            if (files.Count > 0)
            {
                HttpPostedFileBase file = files[0];
                string fname;
                fname = file.FileName;
                fname = Path.Combine(Server.MapPath("~/AttributePicture/"), fname);
                var baseUrl = string.Format("{0}://{1}{2}", Request.Url.Scheme, Request.Url.Authority, Url.Content("~"));
                file.SaveAs(fname);
                attributeBO.Picture = baseUrl + "AttributePicture/" + file.FileName;
            }
            else
            {
                attributeBO.Picture = "NoUpdate";
            }

            attributeBO.Id = Convert.ToInt32(collection["hdId"]);
            attributeBO.Code = collection["Code"];
            attributeBO.Name = collection["Name"];
            attributeBO.Description = collection["Description"];
            if (collection["Status"] == null)
            {
                attributeBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                attributeBO.Status = 1;
            }
            if (collection["AvailbleEcom"] == null)
            {
                attributeBO.AvailableEcomm = 0;
            }
            else if (collection["AvailbleEcom"].ToString() == "on")
            {
                attributeBO.AvailableEcomm = 1;
            }
            attributeBO.CreatedBy = Convert.ToInt32(Session["UserId"]); ;
            attributeBO.CreatedDate = System.DateTime.Now;
            attributeBO.ModifiedBy = Convert.ToInt32(Session["UserId"]); ;
            attributeBO.ModifiedDate = System.DateTime.Now;

            AttributeBL attributeBL = new AttributeBL();
            return Json(attributeBL.UpdateAttribute(attributeBO), JsonRequestBehavior.AllowGet);
        }
    }
}