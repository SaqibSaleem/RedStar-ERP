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

namespace EnterpriseResourcePlanning.Controllers.Setting
{
    public class DocumentController : Controller
    {
        // GET: Document
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10075;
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
            DocumentBL documentBL = new DocumentBL();
            DataSet dtDocument = documentBL.LoadDocumentLookup();
            ViewData["Document"] = dtDocument;

            return View();
        }
        [HttpGet]
        public ActionResult LoadDocument()
        {
            DocumentBL DocumentBL = new DocumentBL();
            return Json(DocumentBL.LoadDocument(), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult LoadDocumentById(string id)
        {
            DocumentBO DocumentBO = new DocumentBO();
            DocumentBO.Id = Convert.ToInt32(id);
            DocumentBL DocumentBL = new DocumentBL();
            return Json(DocumentBL.LoadDocumentById(DocumentBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult DeleteDocument(string id)
        {
            DocumentBO DocumentBO = new DocumentBO();
            DocumentBO.Id = Convert.ToInt32(id);
            DocumentBL DocumentBL = new DocumentBL();
            return Json(DocumentBL.DeleteDocument(DocumentBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost, ValidateInput(false)]
        public ActionResult SaveDocument(FormCollection collection)
        {
            DocumentBO DocumentBO = new DocumentBO();
            DocumentBO.DocumentName = collection["DocumentName"];
            HttpFileCollectionBase files = Request.Files;
            if (files.Count > 0)
            {
                HttpPostedFileBase file = files[0];
                string fname;
                fname = file.FileName;
                fname = Path.Combine(Server.MapPath("~/DocumentPic/"), fname);
                var baseUrl = string.Format("{0}://{1}{2}", Request.Url.Scheme, Request.Url.Authority, Url.Content("~"));
                file.SaveAs(fname);
                DocumentBO.DocumentUrl = baseUrl + "DocumentPic/" + file.FileName;
            }
            else
            {
                DocumentBO.DocumentUrl = "NoUpdate";
            }
            DocumentBO.DocumentTypeId = Convert.ToInt32(collection["DocumentTypeId"]);
            DocumentBO.DocumentTypeName = collection["DocumentTypeName"];
            if (collection["Status"] == null)
            {
                DocumentBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                DocumentBO.Status = 1;
            }
            DocumentBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            DocumentBO.CreatedDate = System.DateTime.Now;

            DocumentBL DocumentBL = new DocumentBL();
            return Json(DocumentBL.SaveDocument(DocumentBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost, ValidateInput(false)]
        public ActionResult UpdateDocument(FormCollection collection)
        {
            DocumentBO DocumentBO = new DocumentBO();
            DocumentBO.Id = Convert.ToInt32(collection["hdId"]);
            DocumentBO.DocumentName = collection["DocumentName"];
            HttpFileCollectionBase files = Request.Files;
            if (files.Count > 0)
            {
                HttpPostedFileBase file = files[0];
                string fname;
                fname = file.FileName;
                fname = Path.Combine(Server.MapPath("~/DocumentPic/"), fname);
                var baseUrl = string.Format("{0}://{1}{2}", Request.Url.Scheme, Request.Url.Authority, Url.Content("~"));
                file.SaveAs(fname);
                DocumentBO.DocumentUrl = baseUrl + "DocumentPic/" + file.FileName;
            }
            else
            {
                DocumentBO.DocumentUrl = "NoUpdate";
            }
            DocumentBO.DocumentTypeId = Convert.ToInt32(collection["DocumentTypeId"]);
            DocumentBO.DocumentTypeName = collection["DocumentTypeName"];
            if (collection["Status"] == null)
            {
                DocumentBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                DocumentBO.Status = 1;
            }
            DocumentBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            DocumentBO.ModifiedDate = System.DateTime.Now;

            DocumentBL DocumentBL = new DocumentBL();
            return Json(DocumentBL.UpdateDocument(DocumentBO), JsonRequestBehavior.AllowGet);
        }

    }
}