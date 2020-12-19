using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SecurityBO;
using SecurityBL;
using System.Data;
using HrisBO;
using HrisBL;

namespace EnterpriseResourcePlanning.Controllers.SkillManagement
{
    public class SkillController : Controller
    {
        // GET: Skill
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10080;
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
            DataTable dtMaxCode = objSecZoneGateBL.LoadMaxCode(7);
            ViewData["SkillCode"] = dtMaxCode;
            return View();
        }
        [HttpGet]
        public ActionResult LoadSkill()
        {
            SkillsBL skillsBL = new SkillsBL();
            return Json(skillsBL.LoadSkills(), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult LoadSkillById(string id)
        {
            SkillsBO SkillsBO = new SkillsBO();
            SkillsBO.Id = Convert.ToInt32(id);
            SkillsBL SkillsBL = new SkillsBL();
            return Json(SkillsBL.LoadSkillsById(SkillsBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult DeleteSkill(string id)
        {
            SkillsBO SkillsBO = new SkillsBO();
            SkillsBO.Id = Convert.ToInt32(id);
            SkillsBL SkillsBL = new SkillsBL();
            return Json(SkillsBL.DeleteSkills(SkillsBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult SaveSkill(FormCollection collection)
        {
            SkillsBO SkillsBO = new SkillsBO();
            SkillsBO.SkillName = collection["SkillName"];
            SkillsBO.SkillCode = collection["SkillCode"];
            SkillsBO.Description = collection["Description"];
            if (collection["Status"] == null)
            {
                SkillsBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                SkillsBO.Status = 1;
            }
            SkillsBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            SkillsBO.CreatedDate = System.DateTime.Now;

            SkillsBL SkillsBL = new SkillsBL();
            return Json(SkillsBL.SaveSkills(SkillsBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult UpdateSkill(FormCollection collection)
        {
            SkillsBO SkillsBO = new SkillsBO();
            SkillsBO.Id = Convert.ToInt32(collection["hdId"]);
            SkillsBO.SkillName = collection["SkillName"];
            SkillsBO.SkillCode = collection["SkillCode"];
            SkillsBO.Description = collection["Description"];
            if (collection["Status"] == null)
            {
                SkillsBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                SkillsBO.Status = 1;
            }
            SkillsBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            SkillsBO.ModifiedDate = System.DateTime.Now;

            SkillsBL SkillsBL = new SkillsBL();
            return Json(SkillsBL.UpdateSkills(SkillsBO), JsonRequestBehavior.AllowGet);
        }
    }
}