using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SecurityBO;
using SecurityBL;
using System.Data;
using CmsBO;
using CmsBL;
using GeneralSettingBL;
using System.IO;

namespace EnterpriseResourcePlanning.Controllers.ECommerceManagement
{
    public class EcommNewsLetteeController : Controller
    {
        // GET: EcommNewsLettee
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 140100;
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
        public ActionResult LoadEcommNewsLettee()
        {
            EcommNewsLetterBL EcommNewsLetterBL = new EcommNewsLetterBL();
            return Json(EcommNewsLetterBL.LoadEcommNewsLetter(), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult LoadEcommNewsLetteeById(string id)
        {
            EcommNewsLetterBO EcommNewsLetterBO = new EcommNewsLetterBO();
            EcommNewsLetterBO.Id = Convert.ToInt32(id);

            EcommNewsLetterBL EcommNewsLetterBL = new EcommNewsLetterBL();
            return Json(EcommNewsLetterBL.LoadEcommNewsLetterById(EcommNewsLetterBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult DeleteEcommNewsLettee(string id)
        {
            EcommNewsLetterBO EcommNewsLetterBO = new EcommNewsLetterBO();
            EcommNewsLetterBO.Id = Convert.ToInt32(id);

            EcommNewsLetterBL EcommNewsLetterBL = new EcommNewsLetterBL();
            return Json(EcommNewsLetterBL.DeleteEcommNewsLetter(EcommNewsLetterBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult SaveEcommNewsLettee(FormCollection collection)
        {
            EcommNewsLetterBO EcommNewsLetterBO = new EcommNewsLetterBO();
            EcommNewsLetterBO.Title = collection["Title"];
            HttpFileCollectionBase files = Request.Files;
            if (files.Count > 0)
            {
                HttpPostedFileBase file = files[0];
                string fname;
                fname = file.FileName;
                if (fname != "")
                {
                    fname = Path.Combine(Server.MapPath("~/NewsLetterFile/"), fname);
                    var baseUrl = string.Format("{0}://{1}{2}", Request.Url.Scheme, Request.Url.Authority, Url.Content("~"));
                    file.SaveAs(fname);
                    EcommNewsLetterBO.NewsLetterFile = baseUrl + "NewsLetterFile/" + file.FileName;
                }
                else
                {
                    EcommNewsLetterBO.NewsLetterFile = "NoUpdate";
                }
            }
            else
            {
                EcommNewsLetterBO.NewsLetterFile = "NoUpdate";
            }
            if (collection["Status"] == null)
            {
                EcommNewsLetterBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                EcommNewsLetterBO.Status = 1;
            }
            EcommNewsLetterBO.CreatedDate = System.DateTime.Now;
            EcommNewsLetterBL EcommNewsLetterBL = new EcommNewsLetterBL();
            return Json(EcommNewsLetterBL.SaveEcommNewsLetter(EcommNewsLetterBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult UpdateEcommNewsLettee(FormCollection collection)
        {
            EcommNewsLetterBO EcommNewsLetterBO = new EcommNewsLetterBO();
            EcommNewsLetterBO.Id = Convert.ToInt32(collection["hdId"]);
            EcommNewsLetterBO.Title = collection["Title"];
            HttpFileCollectionBase files = Request.Files;
            if (files.Count > 0)
            {
                HttpPostedFileBase file = files[0];
                string fname;
                fname = file.FileName;
                if (fname != "")
                {
                    fname = Path.Combine(Server.MapPath("~/NewsLetterFile/"), fname);
                    var baseUrl = string.Format("{0}://{1}{2}", Request.Url.Scheme, Request.Url.Authority, Url.Content("~"));
                    file.SaveAs(fname);
                    EcommNewsLetterBO.NewsLetterFile = baseUrl + "NewsLetterFile/" + file.FileName;
                }
                else
                {
                    EcommNewsLetterBO.NewsLetterFile = "NoUpdate";
                }
            }
            else
            {
                EcommNewsLetterBO.NewsLetterFile = "NoUpdate";
            }
            if (collection["Status"] == null)
            {
                EcommNewsLetterBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                EcommNewsLetterBO.Status = 1;
            }
            EcommNewsLetterBO.CreatedDate = System.DateTime.Now;
            EcommNewsLetterBL EcommNewsLetterBL = new EcommNewsLetterBL();
            return Json(EcommNewsLetterBL.UpdateEcommNewsLetter(EcommNewsLetterBO), JsonRequestBehavior.AllowGet);
        }
    }
}