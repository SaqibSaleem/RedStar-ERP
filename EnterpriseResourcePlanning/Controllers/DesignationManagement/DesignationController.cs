using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SecurityBO;
using SecurityBL;
using System.Data;
using HrisBL;
using HrisBO;

namespace EnterpriseResourcePlanning.Controllers.DesignationManagement
{
    public class DesignationController : Controller
    {
        // GET: Designation
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            HttpCookie cookie = new HttpCookie("StoredURLFromLastSession");
            cookie["LastVisited"] = "Designation";
            cookie.Expires = DateTime.Now.AddDays(1);
            Response.Cookies.Add(cookie);
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10012;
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
            DataTable dtMaxCode = objSecZoneGateBL.LoadMaxCode(3);
            ViewData["DesignationCode"] = dtMaxCode;
            return View();
        }
        public JsonResult LoadData()
        {
            DesignationBL objDesignationBL = new DesignationBL();
            return Json(objDesignationBL.LoadDesignation(), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public JsonResult SaveDesignation(FormCollection collection)
        {
            Designation objDesignation = new Designation();
            objDesignation.Code = collection["Code"];
            objDesignation.DesgnationName = collection["DesgnationName"];
            objDesignation.Description = collection["Description"];
            objDesignation.CreatedDate = System.DateTime.Now;
            objDesignation.ModifiedDate = System.DateTime.Now;
            objDesignation.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            if (collection["Status"] == null)
            {
                objDesignation.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                objDesignation.Status = 1;
            }

            objDesignation.CreatedBy = Convert.ToInt32(Session["UserId"]);

            if (collection["SalDeduction"] == null)
            {
                objDesignation.SalDeduction = 0;
            }
            else if (collection["SalDeduction"].ToString() == "on")
            {
                objDesignation.SalDeduction = 1;
            }
            objDesignation.OrderDes = 1;//Convert.ToInt32(collection["OrderDes"]);
            DesignationBL objDesignationBL = new DesignationBL();
            return Json(objDesignationBL.SaveDesignation(objDesignation), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public JsonResult DeleteDesignation(string id)
        {
            Designation objDesignation = new Designation();
            objDesignation.Id = Convert.ToInt32(id);
            DesignationBL objDesignationBL = new DesignationBL();
            return Json(objDesignationBL.DeleteDesignation(objDesignation), JsonRequestBehavior.AllowGet);

        }
        [HttpGet]
        public JsonResult EditDesignation(string id)
        {
            Designation objDesignation = new Designation();
            objDesignation.Id = Convert.ToInt32(id);

            DesignationBL objDesignationBL = new DesignationBL();
            return Json(objDesignationBL.LoadDesignationById(objDesignation), JsonRequestBehavior.AllowGet);

        }
        [HttpPost]
        public JsonResult UpdateDesignation(FormCollection collection)
        {
            Designation ObjDesignation = new Designation();
            ObjDesignation.Id = Convert.ToInt32(collection["hdId"]);
            ObjDesignation.Code = collection["Code"];
            ObjDesignation.DesgnationName = collection["DesgnationName"];
            ObjDesignation.CreatedBy = Convert.ToInt32(Session["UserId"]);
            ObjDesignation.Description = collection["Description"];
            ObjDesignation.CreatedDate = System.DateTime.Now;
            ObjDesignation.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            ObjDesignation.ModifiedDate = System.DateTime.Now;
            if (collection["Status"] == null)
            {
                ObjDesignation.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                ObjDesignation.Status = 1;
            }

            ObjDesignation.OrderDes = 1;//Convert.ToInt32(collection["OrderDes"]);
            if (collection["SalDeduction"] == null)
            {
                ObjDesignation.SalDeduction = 0;
            }
            else if (collection["SalDeduction"].ToString() == "on")
            {
                ObjDesignation.SalDeduction = 1;
            }
            DesignationBL objDesignationBL = new DesignationBL();
            return Json(objDesignationBL.UpdateDesignation(ObjDesignation), JsonRequestBehavior.AllowGet);

        }
    }
}