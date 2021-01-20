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
using GeneralSettingBL;
using System.IO;

namespace EnterpriseResourcePlanning.Controllers.EmployeeManagement
{
    public class EmployeeDocumentController : Controller
    {
        // GET: EmployeeDocument
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10099;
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
        public ActionResult LoadEmployeeDocument()
        {
            EmployeeDocumentBL EmployeeDocumentBL = new EmployeeDocumentBL();
            return Json(EmployeeDocumentBL.LoadEmployeeDocument(), JsonRequestBehavior.AllowGet);
        }
        public ActionResult AddEmployeeDocument()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            EmployeeDocumentBL objEmployeeDocumentBL = new EmployeeDocumentBL();
            DataSet ds = objEmployeeDocumentBL.LoadEmployeeDocumentLookup();
            ViewData["EmployeeDocument"] = ds;
            return View();
        }
        [HttpPost]
        public ActionResult SaveEmployeeDocument(FormCollection collection)
        {
            EmployeeDocumentBO EmployeeDocumentBO = new EmployeeDocumentBO();
            HttpFileCollectionBase files = Request.Files;
            if (files.Count > 0)
            {
                HttpPostedFileBase file = files[0];
                if (file.ContentLength > 0)
                {
                    string fname;
                    fname = file.FileName;
                    fname = Path.Combine(Server.MapPath("~/EmployeeDocuments/"), fname);
                    var baseUrl = string.Format("{0}://{1}{2}", Request.Url.Scheme, Request.Url.Authority, Url.Content("~"));
                    file.SaveAs(fname);
                    EmployeeDocumentBO.DocumentUrl1 = baseUrl + "EmployeeDocuments/" + file.FileName;
                }
                else
                {
                    EmployeeDocumentBO.DocumentUrl1 = "NoUpdate";
                }
            }
            else
            {
                EmployeeDocumentBO.DocumentUrl1 = "NoUpdate";
            }
            EmployeeDocumentBO.EmployeeId = Convert.ToInt32(collection["cmbControlNumber"]);
            EmployeeDocumentBO.EmployeeName = collection["txtControlNo"];
            EmployeeDocumentBO.DocumentTitle = collection["DocumentTitle"];
            EmployeeDocumentBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            EmployeeDocumentBO.CreatedDate = System.DateTime.Now;
            HttpFileCollectionBase Doc2 = Request.Files;
            if (Doc2.Count > 0)
            {
                HttpPostedFileBase file = Doc2[1];
                if (file.ContentLength > 0)
                {
                    string fname;
                    fname = file.FileName;
                    fname = Path.Combine(Server.MapPath("~/EmployeeDocuments/"), fname);
                    var baseUrl = string.Format("{0}://{1}{2}", Request.Url.Scheme, Request.Url.Authority, Url.Content("~"));
                    file.SaveAs(fname);
                    EmployeeDocumentBO.DocumentUrl2 = baseUrl + "EmployeeDocuments/" + file.FileName;
                }
                else
                {
                    EmployeeDocumentBO.DocumentUrl2 = "NoUpdate";
                }
            }
            else
            {
                EmployeeDocumentBO.DocumentUrl2 = "NoUpdate";
            }
            HttpFileCollectionBase Doc3 = Request.Files;
            if (Doc3.Count > 0)
            {
                HttpPostedFileBase file = Doc3[1];
                if (file.ContentLength > 0)
                {
                    string fname;
                    fname = file.FileName;
                    fname = Path.Combine(Server.MapPath("~/EmployeeDocuments/"), fname);
                    var baseUrl = string.Format("{0}://{1}{2}", Request.Url.Scheme, Request.Url.Authority, Url.Content("~"));
                    file.SaveAs(fname);
                    EmployeeDocumentBO.DocumentUrl3 = baseUrl + "EmployeeDocuments/" + file.FileName;
                }
                else
                {
                    EmployeeDocumentBO.DocumentUrl3 = "NoUpdate";
                }
            }
            else
            {
                EmployeeDocumentBO.DocumentUrl3 = "NoUpdate";
            }
            HttpFileCollectionBase Doc4 = Request.Files;
            if (Doc4.Count > 0)
            {
                HttpPostedFileBase file = Doc4[1];
                if (file.ContentLength > 0)
                {
                    string fname;
                    fname = file.FileName;
                    fname = Path.Combine(Server.MapPath("~/EmployeeDocuments/"), fname);
                    var baseUrl = string.Format("{0}://{1}{2}", Request.Url.Scheme, Request.Url.Authority, Url.Content("~"));
                    file.SaveAs(fname);
                    EmployeeDocumentBO.DocumentUrl4 = baseUrl + "EmployeeDocuments/" + file.FileName;
                }
                else
                {
                    EmployeeDocumentBO.DocumentUrl4 = "NoUpdate";
                }
            }
            else
            {
                EmployeeDocumentBO.DocumentUrl4 = "NoUpdate";
            }
            HttpFileCollectionBase Doc5 = Request.Files;
            if (Doc5.Count > 0)
            {
                HttpPostedFileBase file = Doc5[1];
                if (file.ContentLength > 0)
                {
                    string fname;
                    fname = file.FileName;
                    fname = Path.Combine(Server.MapPath("~/EmployeeDocuments/"), fname);
                    var baseUrl = string.Format("{0}://{1}{2}", Request.Url.Scheme, Request.Url.Authority, Url.Content("~"));
                    file.SaveAs(fname);
                    EmployeeDocumentBO.DocumentUrl5 = baseUrl + "EmployeeDocuments/" + file.FileName;
                }
                else
                {
                    EmployeeDocumentBO.DocumentUrl5 = "NoUpdate";
                }
            }
            else
            {
                EmployeeDocumentBO.DocumentUrl5 = "NoUpdate";
            }
            if (collection["Status"] == null)
            {
                EmployeeDocumentBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                EmployeeDocumentBO.Status = 1;
            }
            EmployeeDocumentBL EmployeeDocumentBL = new EmployeeDocumentBL();
            EmployeeDocumentBL.SaveEmployeeDocument(EmployeeDocumentBO);
            return RedirectToAction("Index", "EmployeeDocument");
        }
        [HttpGet]
        public ActionResult EditEmployeeDocument(string id)
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            EmployeeDocumentBO objEmployeeDocumentBO = new EmployeeDocumentBO();
            objEmployeeDocumentBO.Id = Convert.ToInt32(id);
            EmployeeDocumentBL objEmployeeDocumentBL = new EmployeeDocumentBL();
            DataSet ds =  objEmployeeDocumentBL.LoadEmployeeDocumentById(objEmployeeDocumentBO);
            ViewData["EmployeeDoc"] = ds;
            return View();
        }
        [HttpPost]
        public ActionResult UpdateEmployeeDocument(FormCollection collection)
        {
            EmployeeDocumentBO EmployeeDocumentBO = new EmployeeDocumentBO();
            EmployeeDocumentBO.Id = Convert.ToInt32(collection["hdId"]);
            HttpFileCollectionBase files = Request.Files;
            if (files.Count > 0)
            {
                HttpPostedFileBase file = files[0];
                if (file.ContentLength > 0)
                {
                    string fname;
                    fname = file.FileName;
                    fname = Path.Combine(Server.MapPath("~/EmployeeDocuments/"), fname);
                    var baseUrl = string.Format("{0}://{1}{2}", Request.Url.Scheme, Request.Url.Authority, Url.Content("~"));
                    file.SaveAs(fname);
                    EmployeeDocumentBO.DocumentUrl1 = baseUrl + "EmployeeDocuments/" + file.FileName;
                }
                else
                {
                    EmployeeDocumentBO.DocumentUrl1 = "NoUpdate";
                }
            }
            else
            {
                EmployeeDocumentBO.DocumentUrl1 = "NoUpdate";
            }
            EmployeeDocumentBO.DocumentTitle = collection["DocumentTitle"];
            EmployeeDocumentBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            EmployeeDocumentBO.ModifiedDate = System.DateTime.Now;
            HttpFileCollectionBase Doc2 = Request.Files;
            if (Doc2.Count > 0)
            {
                HttpPostedFileBase file = Doc2[1];
                if (file.ContentLength > 0)
                {
                    string fname;
                    fname = file.FileName;
                    fname = Path.Combine(Server.MapPath("~/EmployeeDocuments/"), fname);
                    var baseUrl = string.Format("{0}://{1}{2}", Request.Url.Scheme, Request.Url.Authority, Url.Content("~"));
                    file.SaveAs(fname);
                    EmployeeDocumentBO.DocumentUrl2 = baseUrl + "EmployeeDocuments/" + file.FileName;
                }
                else
                {
                    EmployeeDocumentBO.DocumentUrl2 = "NoUpdate";
                }
            }
            else
            {
                EmployeeDocumentBO.DocumentUrl2 = "NoUpdate";
            }
            HttpFileCollectionBase Doc3 = Request.Files;
            if (Doc3.Count > 0)
            {
                HttpPostedFileBase file = Doc3[1];
                if (file.ContentLength > 0)
                {
                    string fname;
                    fname = file.FileName;
                    fname = Path.Combine(Server.MapPath("~/EmployeeDocuments/"), fname);
                    var baseUrl = string.Format("{0}://{1}{2}", Request.Url.Scheme, Request.Url.Authority, Url.Content("~"));
                    file.SaveAs(fname);
                    EmployeeDocumentBO.DocumentUrl3 = baseUrl + "EmployeeDocuments/" + file.FileName;
                }
                else
                {
                    EmployeeDocumentBO.DocumentUrl3 = "NoUpdate";
                }
            }
            else
            {
                EmployeeDocumentBO.DocumentUrl3 = "NoUpdate";
            }
            HttpFileCollectionBase Doc4 = Request.Files;
            if (Doc4.Count > 0)
            {
                HttpPostedFileBase file = Doc4[1];
                if (file.ContentLength > 0)
                {
                    string fname;
                    fname = file.FileName;
                    fname = Path.Combine(Server.MapPath("~/EmployeeDocuments/"), fname);
                    var baseUrl = string.Format("{0}://{1}{2}", Request.Url.Scheme, Request.Url.Authority, Url.Content("~"));
                    file.SaveAs(fname);
                    EmployeeDocumentBO.DocumentUrl4 = baseUrl + "EmployeeDocuments/" + file.FileName;
                }
                else
                {
                    EmployeeDocumentBO.DocumentUrl4 = "NoUpdate";
                }
            }
            else
            {
                EmployeeDocumentBO.DocumentUrl4 = "NoUpdate";
            }
            HttpFileCollectionBase Doc5 = Request.Files;
            if (Doc5.Count > 0)
            {
                HttpPostedFileBase file = Doc5[1];
                if (file.ContentLength > 0)
                {
                    string fname;
                    fname = file.FileName;
                    fname = Path.Combine(Server.MapPath("~/EmployeeDocuments/"), fname);
                    var baseUrl = string.Format("{0}://{1}{2}", Request.Url.Scheme, Request.Url.Authority, Url.Content("~"));
                    file.SaveAs(fname);
                    EmployeeDocumentBO.DocumentUrl5 = baseUrl + "EmployeeDocuments/" + file.FileName;
                }
                else
                {
                    EmployeeDocumentBO.DocumentUrl5 = "NoUpdate";
                }
            }
            else
            {
                EmployeeDocumentBO.DocumentUrl5 = "NoUpdate";
            }
            if (collection["Status"] == null)
            {
                EmployeeDocumentBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                EmployeeDocumentBO.Status = 1;
            }
            EmployeeDocumentBL EmployeeDocumentBL = new EmployeeDocumentBL();
            EmployeeDocumentBL.UpdateEmployeeDocument(EmployeeDocumentBO);
            return RedirectToAction("Index", "EmployeeDocument");
        }
        [HttpGet]
        public ActionResult DeleteEmployeeDocument(string id)
        {
            EmployeeDocumentBO objEmployeeDocumentBO = new EmployeeDocumentBO();
            objEmployeeDocumentBO.Id = Convert.ToInt32(id);
            EmployeeDocumentBL EmployeeDocumentBL = new EmployeeDocumentBL();
            EmployeeDocumentBL.DeleteEmployeeDocument(objEmployeeDocumentBO);
            return RedirectToAction("Index", "EmployeeDocument");
        }
    }
}