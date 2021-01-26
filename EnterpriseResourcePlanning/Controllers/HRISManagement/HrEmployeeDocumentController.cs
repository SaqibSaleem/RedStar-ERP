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
using GeneralSettingBL;
using System.IO;

namespace EnterpriseResourcePlanning.Controllers.HRISManagement
{
    public class HrEmployeeDocumentController : Controller
    {
        // GET: HrEmployeeDocument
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
            EmployeeDocumentBL objEmployeeDocumentBL = new EmployeeDocumentBL();
            DataSet ds = objEmployeeDocumentBL.LoadEmployeeDocumentLookup();
            ViewData["EmployeeDocument"] = ds;

            return View();
        }
        [HttpGet]
        public ActionResult LoadDocument()
        {
            EmployeeDocumentBL EmployeeDocumentBL = new EmployeeDocumentBL();
            return Json(EmployeeDocumentBL.LoadEmployeeDocument(), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult LoadDocumentById(string id)
        {
            EmployeeDocumentBO EmployeeDocumentBO = new EmployeeDocumentBO();
            EmployeeDocumentBO.Id = Convert.ToInt32(id);
            EmployeeDocumentBL EmployeeDocumentBL = new EmployeeDocumentBL();
            return Json(EmployeeDocumentBL.LoadEmployeeDocumentById(EmployeeDocumentBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult DeleteDocument(string id)
        {
            EmployeeDocumentBO EmployeeDocumentBO = new EmployeeDocumentBO();
            EmployeeDocumentBO.Id = Convert.ToInt32(id);
            EmployeeDocumentBL EmployeeDocumentBL = new EmployeeDocumentBL();
            return Json(EmployeeDocumentBL.DeleteEmployeeDocument(EmployeeDocumentBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult SaveDocument(FormCollection collection)
        {
            EmployeeDocumentBO EmployeeDocumentBO = new EmployeeDocumentBO();
            EmployeeDocumentBO.DocumentTitle = collection["DocumentTitle"];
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
            HttpFileCollectionBase files1 = Request.Files;
            if (files1.Count > 0)
            {
                HttpPostedFileBase file = files1[1];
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
            HttpFileCollectionBase files2 = Request.Files;
            if (files2.Count > 0)
            {
                HttpPostedFileBase file = files2[2];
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
            HttpFileCollectionBase files3 = Request.Files;
            if (files3.Count > 0)
            {
                HttpPostedFileBase file = files3[3];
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
            HttpFileCollectionBase files4 = Request.Files;
            if (files4.Count > 0)
            {
                HttpPostedFileBase file = files4[3];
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
            EmployeeDocumentBO.EmployeeId = Convert.ToInt32(collection["cmbEmployee"]);
            EmployeeDocumentBO.EmployeeName = collection["txtEmployeeName"];
            if (collection["Status"] == null)
            {
                EmployeeDocumentBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                EmployeeDocumentBO.Status = 1;
            }
            EmployeeDocumentBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            EmployeeDocumentBO.CreatedDate = System.DateTime.Now;

            EmployeeDocumentBL EmployeeDocumentBL = new EmployeeDocumentBL();
            EmployeeDocumentBL.SaveEmployeeDocument(EmployeeDocumentBO);
            return RedirectToAction("Index", "HrEmployeeDocument");
        }
        [HttpPost]
        public ActionResult UpdateDocument(FormCollection collection)
        {
            EmployeeDocumentBO EmployeeDocumentBO = new EmployeeDocumentBO();
            EmployeeDocumentBO.Id = Convert.ToInt32(collection["hdId"]);
            EmployeeDocumentBO.DocumentTitle = collection["DocumentTitle"];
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
            HttpFileCollectionBase files1 = Request.Files;
            if (files1.Count > 0)
            {
                HttpPostedFileBase file = files1[1];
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
            HttpFileCollectionBase files2 = Request.Files;
            if (files2.Count > 0)
            {
                HttpPostedFileBase file = files2[2];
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
            HttpFileCollectionBase files3 = Request.Files;
            if (files3.Count > 0)
            {
                HttpPostedFileBase file = files3[3];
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
            HttpFileCollectionBase files4 = Request.Files;
            if (files4.Count > 0)
            {
                HttpPostedFileBase file = files4[3];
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
            EmployeeDocumentBO.EmployeeId = Convert.ToInt32(collection["EmployeeId"]);
            EmployeeDocumentBO.EmployeeName = collection["EmployeeName"];
            if (collection["Status"] == null)
            {
                EmployeeDocumentBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                EmployeeDocumentBO.Status = 1;
            }
            EmployeeDocumentBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            EmployeeDocumentBO.ModifiedDate = System.DateTime.Now;

            EmployeeDocumentBL EmployeeDocumentBL = new EmployeeDocumentBL();
            return Json(EmployeeDocumentBL.UpdateEmployeeDocument(EmployeeDocumentBO), JsonRequestBehavior.AllowGet);
        }
    }
}