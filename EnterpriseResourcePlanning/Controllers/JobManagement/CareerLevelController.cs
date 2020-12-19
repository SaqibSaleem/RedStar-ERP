using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SecurityBO;
using SecurityBL;
using System.Data;
using JobBL;
using JobBO;
namespace EnterpriseResourcePlanning.Controllers.JobManagement
{
    public class CareerLevelController : Controller
    {
        // GET: CareerLevel
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10059;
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
        public ActionResult LoadCareerLevel()
        {
            CareerLevelBL careerLevelBL = new CareerLevelBL();
            return Json(careerLevelBL.LoadCareerLevel(), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult LoadCareerLevelById(string id)
        {
            CareerLevelBO careerLevelBO = new CareerLevelBO();
            careerLevelBO.Id = Convert.ToInt32(id);

            CareerLevelBL careerLevelBL = new CareerLevelBL();
            return Json(careerLevelBL.LoadCareerLevelById(careerLevelBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult DeleteCareerLevel(string id)
        {
            CareerLevelBO careerLevelBO = new CareerLevelBO();
            careerLevelBO.Id = Convert.ToInt32(id);

            CareerLevelBL careerLevelBL = new CareerLevelBL();
            return Json(careerLevelBL.DeleteCareerLevel(careerLevelBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult SaveCareerLevel(FormCollection collection)
        {
            CareerLevelBO CareerLevelBO = new CareerLevelBO();
            CareerLevelBO.Name = collection["Name"];
            CareerLevelBO.Description = collection["Description"];
            if (collection["Status"] == null)
            {
                CareerLevelBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                CareerLevelBO.Status = 1;
            }
            CareerLevelBO.CreatedDate = System.DateTime.Now;
            CareerLevelBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            CareerLevelBL CareerLevelBL = new CareerLevelBL();
            return Json(CareerLevelBL.SaveCareerLevel(CareerLevelBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult UpdateCareerLevel(FormCollection collection)
        {
            CareerLevelBO CareerLevelBO = new CareerLevelBO();
            CareerLevelBO.Id = Convert.ToInt32(collection["hdId"]);
            CareerLevelBO.Name = collection["Name"];
            CareerLevelBO.Description = collection["Description"];
            if (collection["Status"] == null)
            {
                CareerLevelBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                CareerLevelBO.Status = 1;
            }
            CareerLevelBO.ModifiedDate = System.DateTime.Now;
            CareerLevelBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            CareerLevelBL CareerLevelBL = new CareerLevelBL();
            return Json(CareerLevelBL.UpdateCareerLevel(CareerLevelBO), JsonRequestBehavior.AllowGet);
        }
    }
}