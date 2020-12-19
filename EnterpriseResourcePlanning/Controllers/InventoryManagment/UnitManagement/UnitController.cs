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

namespace EnterpriseResourcePlanning.Controllers.InventoryManagment.UnitManagement
{
    public class UnitController : Controller
    {
        // GET: Unit
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User/Login");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10027;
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
        public ActionResult LoadUnit()
        {
            UnitBL unitBL = new UnitBL();
            return Json(unitBL.LoadUnit(), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult SaveUnit(FormCollection collection)
        {
            UnitBO unitBO = new UnitBO();
            HttpFileCollectionBase files = Request.Files;
            if (files.Count > 0)
            {
                HttpPostedFileBase file = files[0];
                string fname;
                fname = file.FileName;
                fname = Path.Combine(Server.MapPath("~/UnitPicture/"), fname);
                var baseUrl = string.Format("{0}://{1}{2}", Request.Url.Scheme, Request.Url.Authority, Url.Content("~"));
                file.SaveAs(fname);
                unitBO.Picture = baseUrl + "UnitPicture/" + file.FileName;
            }
            else
            {
                unitBO.Picture = "NoUpdate";
            }
            unitBO.Code = collection["Code"];
            unitBO.Name = collection["Name"];
            unitBO.Description = collection["Description"];
            if (collection["Status"] == null)
            {
                unitBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                unitBO.Status = 1;
            }
            unitBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            unitBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            unitBO.CreatedDate = System.DateTime.Now;
            unitBO.ModifiedDate = System.DateTime.Now;

            UnitBL unitBL = new UnitBL();
            return Json(unitBL.SaveUnit(unitBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult LoadUnitById(string id)
        {
            UnitBO unitBO = new UnitBO();
            unitBO.Id = Convert.ToInt32(id);

            UnitBL unitBL = new UnitBL();
            return Json(unitBL.LoadUnitById(unitBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult DeleteUnit(string id)
        {
            UnitBO unitBO = new UnitBO();
            unitBO.Id = Convert.ToInt32(id);

            UnitBL unitBL = new UnitBL();
            return Json(unitBL.DeleteUnit(unitBO), JsonRequestBehavior.AllowGet);

        }
        [HttpPost]
        public ActionResult UpdateUnit(FormCollection collection)
        {
            UnitBO unitBO = new UnitBO();
            HttpFileCollectionBase files = Request.Files;
            if (files.Count > 0)
            {
                HttpPostedFileBase file = files[0];
                string fname;
                fname = file.FileName;
                fname = Path.Combine(Server.MapPath("~/UnitPicture/"), fname);
                var baseUrl = string.Format("{0}://{1}{2}", Request.Url.Scheme, Request.Url.Authority, Url.Content("~"));
                file.SaveAs(fname);
                unitBO.Picture = baseUrl + "UnitPicture/" + file.FileName;
            }
            else
            {
                unitBO.Picture = "NoUpdate";
            }
            unitBO.Id = Convert.ToInt32(collection["hdId"]);
            unitBO.Code = collection["Code"];
            unitBO.Name = collection["Name"];
            unitBO.Description = collection["Description"];
            if (collection["Status"] == null)
            {
                unitBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                unitBO.Status = 1;
            }
            unitBO.CreatedBy = Convert.ToInt32(Session["UserId"]); ;
            unitBO.CreatedDate = System.DateTime.Now;
            unitBO.ModifiedBy = Convert.ToInt32(Session["UserId"]); ;
            unitBO.ModifiedDate = System.DateTime.Now;

            UnitBL unitBL = new UnitBL();
            return Json(unitBL.UpdateUnit(unitBO), JsonRequestBehavior.AllowGet);
        }


    }
}