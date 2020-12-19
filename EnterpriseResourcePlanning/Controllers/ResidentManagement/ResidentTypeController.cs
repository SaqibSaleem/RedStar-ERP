using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SecurityBO;
using SecurityBL;
using System.Data;
using ResidentbBO;
using ResidentsBL;
namespace EnterpriseResourcePlanning.Controllers.ResidentManagement
{
    public class ResidentTypeController : Controller
    {
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10045;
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
            DataTable dtMaxCode = objSecZoneGateBL.LoadMaxCode(6);
            ViewData["ResidentTypeCode"] = dtMaxCode;
            return View();
        }
        [HttpGet]
        public ActionResult LoadResidentType()
        {
            ResidentTypeBL residentTypeBL = new ResidentTypeBL();
            return Json(residentTypeBL.LoadResidentType(), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult LoadResidentTypeById(string id)
        {
            ResidentTypeBO residentTypeBO = new ResidentTypeBO();
            residentTypeBO.Id = Convert.ToInt32(id);
            ResidentTypeBL residentTypeBL = new ResidentTypeBL();
            return Json(residentTypeBL.LoadResidentTypeById(residentTypeBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult DeleteResidentType(string id)
        {
            ResidentTypeBO residentTypeBO = new ResidentTypeBO();
            residentTypeBO.Id = Convert.ToInt32(id);
            ResidentTypeBL residentTypeBL = new ResidentTypeBL();
            return Json(residentTypeBL.DeleteResidentType(residentTypeBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult SaveResidentType(FormCollection collection)
        {
            ResidentTypeBO ResidentTypeBO = new ResidentTypeBO();
            ResidentTypeBO.TypeName = collection["TypeName"];
            ResidentTypeBO.Code = collection["Code"];
            ResidentTypeBO.Description = collection["Description"];
            if (collection["Status"] == null)
            {
                ResidentTypeBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                ResidentTypeBO.Status = 1;
            }
            ResidentTypeBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            ResidentTypeBO.CreatedDate = System.DateTime.Now;

            ResidentTypeBL ResidentTypeBL = new ResidentTypeBL();
            return Json(ResidentTypeBL.SaveResidentType(ResidentTypeBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult UpdateResidentType(FormCollection collection)
        {
            ResidentTypeBO ResidentTypeBO = new ResidentTypeBO();
            ResidentTypeBO.Id = Convert.ToInt32(collection["hdId"]);
            ResidentTypeBO.TypeName = collection["TypeName"];
            ResidentTypeBO.Code = collection["Code"];
            ResidentTypeBO.Description = collection["Description"];
            if (collection["Status"] == null)
            {
                ResidentTypeBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                ResidentTypeBO.Status = 1;
            }
            ResidentTypeBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            ResidentTypeBO.ModifiedDate = System.DateTime.Now;

            ResidentTypeBL ResidentTypeBL = new ResidentTypeBL();
            return Json(ResidentTypeBL.UpdateResidentType(ResidentTypeBO), JsonRequestBehavior.AllowGet);
        }
    }
}