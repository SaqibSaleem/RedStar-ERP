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

namespace EnterpriseResourcePlanning.Controllers.InterestManagement
{
    public class InterestController : Controller
    {
        // GET: Interest
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User/Login");
            }
            HttpCookie cookie = new HttpCookie("StoredURLFromLastSession");
            cookie["LastVisited"] = "Interest";
            cookie.Expires = DateTime.Now.AddDays(1);
            Response.Cookies.Add(cookie);
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10018;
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
        public ActionResult LoadInterest()
        {
            InterestBL objinterestBL = new InterestBL();
            return Json(objinterestBL.LoadInterest(), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult SaveInterest(FormCollection collection)
        {
            InterestBO objinterestBO = new InterestBO();
            objinterestBO.InterestName = collection["InterestName"];
            objinterestBO.Description = collection["Description"];
            if (collection["Status"] == null)
            {
                objinterestBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                objinterestBO.Status = 1;
            }
            objinterestBO.CreatedDate = System.DateTime.Now;
            objinterestBO.ModifiedDate = System.DateTime.Now;
            objinterestBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            objinterestBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);

            InterestBL objinterestBL = new InterestBL();
            return Json(objinterestBL.SaveInterest(objinterestBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult LoadInterestById(string id)
        {
            InterestBO objinterestBO = new InterestBO();
            objinterestBO.Id = Convert.ToInt32(id);

            InterestBL objinterestBL = new InterestBL();
            return Json(objinterestBL.LoadInterestById(objinterestBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult UpdateInterest(FormCollection collection)
        {
            InterestBO objinterestBO = new InterestBO();
            objinterestBO.Id = Convert.ToInt32(collection["hdId"]);
            objinterestBO.InterestName = collection["InterestName"];
            objinterestBO.Description = collection["Description"];
            if (collection["Status"] == null)
            {
                objinterestBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                objinterestBO.Status = 1;
            }
            objinterestBO.CreatedDate = System.DateTime.Now;
            objinterestBO.ModifiedDate = System.DateTime.Now;
            objinterestBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            objinterestBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);

            InterestBL objinterestBL = new InterestBL();
            return Json(objinterestBL.UpdateInterest(objinterestBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult DeleteInterest(string id)
        {
            InterestBO objinterestBO = new InterestBO();
            objinterestBO.Id = Convert.ToInt32(id);

            InterestBL objinterestBL = new InterestBL();
            return Json(objinterestBL.DeleteInterest(objinterestBO), JsonRequestBehavior.AllowGet);
        }


    }
}