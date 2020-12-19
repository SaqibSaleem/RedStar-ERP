using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SecurityBO;
using SecurityBL;
using System.Data;
namespace EnterpriseResourcePlanning.Controllers.SecurityManagement
{
    public class ModuleController : Controller
    {
        // GET: Module
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User/Login");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10033;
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
        public ActionResult LoadModule()
        {
            ModuleBL moduleBL = new ModuleBL();
            return Json(moduleBL.LoadModule(), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult DeleteModule(string id)
        {
            ModuleBO moduleBO = new ModuleBO();
            moduleBO.Id = Convert.ToInt32(id);
            ModuleBL moduleBL = new ModuleBL();
            return Json(moduleBL.DeleteModule(moduleBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult LoadModuleById(string id)
        {
            ModuleBO moduleBO = new ModuleBO();
            moduleBO.Id = Convert.ToInt32(id);
            ModuleBL moduleBL = new ModuleBL();
            return Json(moduleBL.LoadModuleById(moduleBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult SaveModule(FormCollection collection)
        {
            ModuleBO moduleBO = new ModuleBO();
            moduleBO.ModuleName = collection["ModuleName"];
            moduleBO.Description = collection["Description"];
            moduleBO.CreatedDate = System.DateTime.Now;
            if (collection["Status"] == null)
            {
                moduleBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                moduleBO.Status = 1;
            }
            ModuleBL moduleBL = new ModuleBL();
            return Json(moduleBL.SaveModule(moduleBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult UpdateModule(FormCollection collection)
        {
            ModuleBO moduleBO = new ModuleBO();
            moduleBO.Id = Convert.ToInt32(collection["hdId"]);
            moduleBO.ModuleName = collection["ModuleName"];
            moduleBO.Description = collection["Description"];
            moduleBO.CreatedDate = System.DateTime.Now;
            if (collection["Status"] == null)
            {
                moduleBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                moduleBO.Status = 1;
            }
            ModuleBL moduleBL = new ModuleBL();
            return Json(moduleBL.UpdateModule(moduleBO), JsonRequestBehavior.AllowGet);
        }


    }
}