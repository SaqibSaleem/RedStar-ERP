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
    public class ResidentPropertyTypeController : Controller
    {
        // GET: ResidentPropertyType
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            HttpCookie cookie = new HttpCookie("StoredURLFromLastSession");
            cookie["LastVisited"] = "ResidentPropertyType";
            cookie.Expires = DateTime.Now.AddDays(1);
            Response.Cookies.Add(cookie);
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10044;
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
           // DataTable dtMaxCode = objSecZoneGateBL.LoadMaxCode(5);
           // ViewData["PropertyTypeCode"] = dtMaxCode;
            return View();
        }
        [HttpGet]
        public ActionResult LoadResidentPropertyType()
        {
            ResidentPropertyTypeBL residentPropertyTypeBL = new ResidentPropertyTypeBL();
            return Json(residentPropertyTypeBL.LoadResidentPropertyType(), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult LoadResidentPropertyTypeById(string id)
        {
            ResidentPropertyTypeBO residentPropertyTypeBO = new ResidentPropertyTypeBO();
            residentPropertyTypeBO.Id = Convert.ToInt32(id);
            ResidentPropertyTypeBL residentPropertyTypeBL = new ResidentPropertyTypeBL();
            return Json(residentPropertyTypeBL.LoadResidentPropertyTypeById(residentPropertyTypeBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult DeleteResidentPropertyType(string id)
        {
            ResidentPropertyTypeBO residentPropertyTypeBO = new ResidentPropertyTypeBO();
            residentPropertyTypeBO.Id = Convert.ToInt32(id);
            ResidentPropertyTypeBL residentPropertyTypeBL = new ResidentPropertyTypeBL();
            return Json(residentPropertyTypeBL.DeleteResidentPropertyType(residentPropertyTypeBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult SaveResidentPropertyType(FormCollection collection)
        {
            ResidentPropertyTypeBO residentPropertyTypeBO = new ResidentPropertyTypeBO();
            residentPropertyTypeBO.TypeName = collection["TypeName"];
            residentPropertyTypeBO.Code = collection["Code"];
            residentPropertyTypeBO.Description = collection["Description"];
            if (collection["Status"] == null)
            {
                residentPropertyTypeBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                residentPropertyTypeBO.Status = 1;
            }
            residentPropertyTypeBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            residentPropertyTypeBO.CreatedDate = System.DateTime.Now;

            ResidentPropertyTypeBL residentPropertyTypeBL = new ResidentPropertyTypeBL();
            return Json(residentPropertyTypeBL.SaveResidentPropertyType(residentPropertyTypeBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult UpdateResidentPropertyType(FormCollection collection)
        {
            ResidentPropertyTypeBO residentPropertyTypeBO = new ResidentPropertyTypeBO();
            residentPropertyTypeBO.Id = Convert.ToInt32(collection["hdId"]);
            residentPropertyTypeBO.TypeName = collection["TypeName"];
            residentPropertyTypeBO.Code = collection["Code"];
            residentPropertyTypeBO.Description = collection["Description"];
            if (collection["Status"] == null)
            {
                residentPropertyTypeBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                residentPropertyTypeBO.Status = 1;
            }
            residentPropertyTypeBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            residentPropertyTypeBO.ModifiedDate = System.DateTime.Now;

            ResidentPropertyTypeBL residentPropertyTypeBL = new ResidentPropertyTypeBL();
            return Json(residentPropertyTypeBL.UpdateResidentPropertyType(residentPropertyTypeBO), JsonRequestBehavior.AllowGet);
        }

    }
}