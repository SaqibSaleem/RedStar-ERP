using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SecurityBO;
using SecurityBL;
using System.Data;
using GeneralSettingBO;
using GeneralSettingBL;
using System.IO;

namespace EnterpriseResourcePlanning.Controllers.Setting
{
    public class HeaderFooterController : Controller
    {
        // GET: HeaderFooter
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10087;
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
        public ActionResult LoadHeaderFooter()
        {
            HeaderFooterBL HeaderFooterBL = new HeaderFooterBL();
            return Json(HeaderFooterBL.LoadHeaderFooter(), JsonRequestBehavior.AllowGet);
        }
        [HttpPost, ValidateInput(false)]
        public ActionResult UpdateHeaderFooter(FormCollection collection)
        {
            HeaderFooterBO HeaderFooterBO = new HeaderFooterBO();
            HeaderFooterBO.Id = Convert.ToInt32(collection["hdId"]);
            HttpFileCollectionBase files = Request.Files;
            if (files.Count > 0)
            {
                HttpPostedFileBase file = files[0];
                if (file.ContentLength > 0)
                {
                    string fname;
                    fname = file.FileName;
                    fname = Path.Combine(Server.MapPath("~/HeaderFooterLogos/"), fname);
                    var baseUrl = string.Format("{0}://{1}{2}", Request.Url.Scheme, Request.Url.Authority, Url.Content("~"));
                    file.SaveAs(fname);
                    HeaderFooterBO.LinkImage1 = baseUrl + "HeaderFooterLogos/" + file.FileName;
                }
                else
                {
                    HeaderFooterBO.LinkImage1 = "NoUpdate";
                }
                HttpPostedFileBase fileDocTow = files[1];
                if (fileDocTow.ContentLength > 0)
                {
                    string fnameDocTwo;
                    fnameDocTwo = fileDocTow.FileName;
                    fnameDocTwo = Path.Combine(Server.MapPath("~/HeaderFooterLogos/"), fnameDocTwo);
                    var baseUrl = string.Format("{0}://{1}{2}", Request.Url.Scheme, Request.Url.Authority, Url.Content("~"));
                    fileDocTow.SaveAs(fnameDocTwo);
                    HeaderFooterBO.LinkImage2 = baseUrl + "HeaderFooterLogos/" + fileDocTow.FileName;
                }
                else
                {
                    HeaderFooterBO.LinkImage2 = "NoUpdate";
                }
                HttpPostedFileBase fileLinkimg3 = files[2];
                if (fileLinkimg3.ContentLength > 0)
                {
                    string fname;
                    fname = fileLinkimg3.FileName;
                    fname = Path.Combine(Server.MapPath("~/HeaderFooterLogos/"), fname);
                    var baseUrl = string.Format("{0}://{1}{2}", Request.Url.Scheme, Request.Url.Authority, Url.Content("~"));
                    fileLinkimg3.SaveAs(fname);
                    HeaderFooterBO.LinkImage3 = baseUrl + "HeaderFooterLogos/" + fileLinkimg3.FileName;
                }
                else
                {
                    HeaderFooterBO.LinkImage3 = "NoUpdate";
                }
            }
            else
            {
                HeaderFooterBO.LinkImage3 = "NoUpdate";
            }

            HeaderFooterBO.OfficeTiming = collection["OfficeTiming"];
            HeaderFooterBO.Location = collection["Location"];
            HeaderFooterBO.Email = collection["Email"];
            HeaderFooterBO.PhonNo = collection["PhonNo"];
            if (collection["Status"] == null)
            {
                HeaderFooterBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                HeaderFooterBO.Status = 1;
            }
            HeaderFooterBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            HeaderFooterBO.ModifiedDate = System.DateTime.Now;

            HeaderFooterBL HeaderFooterBL = new HeaderFooterBL();
            return Json(HeaderFooterBL.UpdateHeaderFooter(HeaderFooterBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult LoadHeaderFooterById(string id)
        {
            HeaderFooterBO HeaderFooterBO = new HeaderFooterBO();
            HeaderFooterBO.Id = Convert.ToInt32(id);
            HeaderFooterBL HeaderFooterBL = new HeaderFooterBL();
            return Json(HeaderFooterBL.LoadHeaderFooterById(HeaderFooterBO), JsonRequestBehavior.AllowGet);
        }
    }
}