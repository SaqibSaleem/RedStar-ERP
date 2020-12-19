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

namespace EnterpriseResourcePlanning.Controllers.NationalityManagement
{
    public class NationalityController : Controller
    {
        // GET: Nationality

        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User/Login");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10016;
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
        [HttpPost]
        public ActionResult SaveNataionality(FormCollection collection)
        {
            NationalityBO objnationalityBO = new NationalityBO();
            objnationalityBO.Nationality = collection["Nationality"];
            objnationalityBO.Description = collection["Description"];
            if (collection["Status"] == null)
            {
                objnationalityBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                objnationalityBO.Status = 1;
            }
            objnationalityBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            objnationalityBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            objnationalityBO.CreatedDate = System.DateTime.Now;
            objnationalityBO.ModifiedDate = System.DateTime.Now;

            NationalityBL objnationalityBL = new NationalityBL();
            return Json(objnationalityBL.SaveNataionality(objnationalityBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult LoadNataionality()
        {
            NationalityBL objnationalityBL = new NationalityBL();
            return Json(objnationalityBL.LoadNataionality(), JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult LoadNationalityById(string id)
        {
            NationalityBO objnationalityBO = new NationalityBO();
            objnationalityBO.Id = Convert.ToInt32(id);

            NationalityBL objnationalityBL = new NationalityBL();
            return Json(objnationalityBL.LoadNationalityById(objnationalityBO), JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult UpdateNationality(FormCollection collection)
        {
            NationalityBO objnationalityBO = new NationalityBO();
            objnationalityBO.Id = Convert.ToInt32(collection["hdId"]);
            objnationalityBO.Nationality = collection["Nationality"];
            objnationalityBO.Description = collection["Description"];
            if (collection["Status"] == null)
            {
                objnationalityBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                objnationalityBO.Status = 1;
            }
            objnationalityBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            objnationalityBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            objnationalityBO.ModifiedDate = System.DateTime.Now;
            objnationalityBO.CreatedDate = System.DateTime.Now;

            NationalityBL objnationalityBL = new NationalityBL();
            return Json(objnationalityBL.UpdateNationality(objnationalityBO), JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult DeleteNationality(string id)
        {
            NationalityBO objnationalityBO = new NationalityBO();
            objnationalityBO.Id = Convert.ToInt32(id);

            NationalityBL objnationalityBL = new NationalityBL();
            return Json(objnationalityBL.DeleteNationality(objnationalityBO), JsonRequestBehavior.AllowGet);
        }
    }
}