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

namespace EnterpriseResourcePlanning.Controllers.InstituteManagement
{
    public class InstituteController : Controller
    {
        // GET: Institute
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User/Login");
            }
            HttpCookie cookie = new HttpCookie("StoredURLFromLastSession");
            cookie["LastVisited"] = "Institute";
            cookie.Expires = DateTime.Now.AddDays(1);
            Response.Cookies.Add(cookie);
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10015;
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
        public ActionResult LoadInstitute()
        {
            InstituteBL objinstituteBL = new InstituteBL();
            return Json(objinstituteBL.LoadInstitute(), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult SaveInstitute(FormCollection collection)
        {
            InstituteBO objinstituteBO = new InstituteBO();
            objinstituteBO.InstituteName = collection["InstituteName"];
            objinstituteBO.Description = collection["Description"];
            if (collection["Status"] == null)
            {
                objinstituteBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                objinstituteBO.Status = 1;
            }
            objinstituteBO.CreatedDate = System.DateTime.Now;
            objinstituteBO.ModifiedDate = System.DateTime.Now;
            objinstituteBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            objinstituteBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            InstituteBL objinstituteBL = new InstituteBL();
            return Json(objinstituteBL.SaveInstitute(objinstituteBO), JsonRequestBehavior.AllowGet);

        }
        [HttpGet]
        public ActionResult DeleteInstitute(string id)
        {
            InstituteBO objinstituteBO = new InstituteBO();
            objinstituteBO.Id = Convert.ToInt32(id);
            InstituteBL objinstituteBL = new InstituteBL();
            return Json(objinstituteBL.DeleteInstitute(objinstituteBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult LoadInstituteById(string id)
        {
            InstituteBO objinstituteBO = new InstituteBO();
            objinstituteBO.Id = Convert.ToInt32(id);
            InstituteBL instituteBLobj = new InstituteBL();
            return Json(instituteBLobj.LoadInstituteById(objinstituteBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult UpdateInstitute(FormCollection collection)
        {
            InstituteBO instituteBOobj = new InstituteBO();
            instituteBOobj.Id = Convert.ToInt32(collection["hdId"]);
            instituteBOobj.InstituteName = collection["InstituteName"];
            instituteBOobj.Description = collection["Description"];
            if (collection["Status"] == null)
            {
                instituteBOobj.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                instituteBOobj.Status = 1;
            }
            instituteBOobj.CreatedDate = System.DateTime.Now;
            instituteBOobj.ModifiedDate = System.DateTime.Now;
            instituteBOobj.CreatedBy = Convert.ToInt32(Session["UserId"]);
            instituteBOobj.ModifiedBy = Convert.ToInt32(Session["UserId"]);

            InstituteBL instituteBLobj = new InstituteBL();
            return Json(instituteBLobj.UpdateInstitute(instituteBOobj), JsonRequestBehavior.AllowGet);
        }

    }
}