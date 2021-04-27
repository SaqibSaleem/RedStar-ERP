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

namespace EnterpriseResourcePlanning.Controllers.RelationManagement
{
    public class RelationController : Controller
    {
        // GET: Relation
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User/Login");
            }
            HttpCookie cookie = new HttpCookie("StoredURLFromLastSession");
            cookie["LastVisited"] = "Relation";
            cookie.Expires = DateTime.Now.AddDays(1);
            Response.Cookies.Add(cookie);
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10019;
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
        public ActionResult SaveRelation(FormCollection collection)
        {
            RelationBO objrelationBO = new RelationBO();
            objrelationBO.RelationName = collection["RelationName"];
            objrelationBO.Description = collection["Description"];
            if (collection["Status"] == null)
            {
                objrelationBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                objrelationBO.Status = 1;
            }
            objrelationBO.CreatedDate = System.DateTime.Now;
            objrelationBO.ModifiedDate = System.DateTime.Now;
            objrelationBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            objrelationBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);

            RelationBL objrelationBL = new RelationBL();
            return Json(objrelationBL.SaveRelation(objrelationBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult LoadRelation()
        {
            RelationBL objrelationBL = new RelationBL();
            return Json(objrelationBL.LoadRelation(), JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult LoadRelationById(string id)
        {
            RelationBO objrelationBO = new RelationBO();
            objrelationBO.Id = Convert.ToInt32(id);
            RelationBL objrelationBL = new RelationBL();
            return Json(objrelationBL.LoadRelationById(objrelationBO), JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult UpdateRelation(FormCollection collection)
        {
            RelationBO objrelationBO = new RelationBO();
            objrelationBO.Id = Convert.ToInt32(collection["hdId"]);
            objrelationBO.RelationName = collection["RelationName"];
            objrelationBO.Description = collection["Description"];
            if (collection["Status"] == null)
            {
                objrelationBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                objrelationBO.Status = 1;
            }
            objrelationBO.CreatedDate = System.DateTime.Now;
            objrelationBO.ModifiedDate = System.DateTime.Now;
            objrelationBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            objrelationBO.CreatedBy = Convert.ToInt32(Session["UserId"]);

            RelationBL objrelationBL = new RelationBL();
            return Json(objrelationBL.UpdateRelation(objrelationBO), JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult DeleteRelation(string id)
        {
            RelationBO objrelationBO = new RelationBO();
            objrelationBO.Id = Convert.ToInt32(id);

            RelationBL objrelationBL = new RelationBL();
            return Json(objrelationBL.DeleteRelation(objrelationBO), JsonRequestBehavior.AllowGet);
        }
    }
}