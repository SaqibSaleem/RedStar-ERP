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
namespace EnterpriseResourcePlanning.Controllers.Setting
{
    public class DocumentTypeController : Controller
    {
        // GET: DocumentType
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10074;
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
        public ActionResult LoadDocumentType()
        {
            DocumentTypeBL DocumentTypeBL = new DocumentTypeBL();
            return Json(DocumentTypeBL.LoadDocumentType(), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult LoadDocumentTypeById(string id)
        {
            DocumentTypeBO DocumentTypeBO = new DocumentTypeBO();
            DocumentTypeBO.Id = Convert.ToInt32(id);
            DocumentTypeBL DocumentTypeBL = new DocumentTypeBL();
            return Json(DocumentTypeBL.LoadDocumentTypeById(DocumentTypeBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult DeleteDocumentType(string id)
        {
            DocumentTypeBO DocumentTypeBO = new DocumentTypeBO();
            DocumentTypeBO.Id = Convert.ToInt32(id);
            DocumentTypeBL DocumentTypeBL = new DocumentTypeBL();
            return Json(DocumentTypeBL.DeleteDocumentType(DocumentTypeBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult SaveDocumentType(FormCollection collection)
        {
            DocumentTypeBO DocumentTypeBO = new DocumentTypeBO();
            DocumentTypeBO.DocumentTypeName = collection["DocumentTypeName"];
            if (collection["Status"] == null)
            {
                DocumentTypeBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                DocumentTypeBO.Status = 1;
            }
            DocumentTypeBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            DocumentTypeBO.CreatedDate = System.DateTime.Now;

            DocumentTypeBL DocumentTypeBL = new DocumentTypeBL();
            return Json(DocumentTypeBL.SaveDocumentType(DocumentTypeBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult UpdateDocumentType(FormCollection collection)
        {
            DocumentTypeBO DocumentTypeBO = new DocumentTypeBO();
            DocumentTypeBO.Id = Convert.ToInt32(collection["hdId"]);
            DocumentTypeBO.DocumentTypeName = collection["DocumentTypeName"];
            if (collection["Status"] == null)
            {
                DocumentTypeBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                DocumentTypeBO.Status = 1;
            }
            DocumentTypeBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            DocumentTypeBO.ModifiedDate = System.DateTime.Now;

            DocumentTypeBL DocumentTypeBL = new DocumentTypeBL();
            return Json(DocumentTypeBL.UpdateDocumentType(DocumentTypeBO), JsonRequestBehavior.AllowGet);
        }
    }
}