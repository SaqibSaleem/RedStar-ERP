using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using CmsBL;
using CmsBO;
using SecurityBO;
using SecurityBL;
namespace EnterpriseResourcePlanning.Controllers.ComplaintManagement
{
    public class TypeController : Controller
    {
        
        // GET: Type
        public ActionResult Index()
        {
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = 1;
            objSecZoneGateBO.FormId = 1;
            SecZoneGateBL objSecZoneGateBL = new SecZoneGateBL();
            DataTable dtSecurity = objSecZoneGateBL.LoadSecurityByZoneFormId(objSecZoneGateBO);
            if (dtSecurity.Rows.Count > 0)
            {
                Session["AddRight"] = dtSecurity.Rows[0]["AddRight"].ToString();
                Session["EditRight"] = dtSecurity.Rows[0]["EditRight"].ToString();
                Session["DeleteRight"] = dtSecurity.Rows[0]["DeleteRight"].ToString();
                Session["ViewRight"] = dtSecurity.Rows[0]["ViewRight"].ToString();
                Session["PrintRight"] = dtSecurity.Rows[0]["PrintRight"].ToString();
            }
            // SecurityBO
            // //  CMSTypeBL objCMSTypeBL = new CMSTypeBL();
            //   DataTable dt = objCMSTypeBL.LoadCMSTypePage();
            //   ViewData["CMSTypeInfo"] = dt;


            return View();
        }
       public JsonResult LoadData()
         {
          CMSTypeBL objCMSTypeBL = new CMSTypeBL();
          return Json(objCMSTypeBL.LoadCMSType(), JsonRequestBehavior.AllowGet);
        //   DataTable dt = objCMSTypeBL.LoadCMSType();
        //  ViewData["CMSTypeInfo"] = dt;
        //  return View();
         }
        public ActionResult AddType()
        {
            return View();
        }
        [HttpPost]
        public JsonResult SaveType(FormCollection collection)
        {
            CMSType cmsType = new CMSType();
            cmsType.Code = collection["Code"];
            cmsType.Name = collection["Name"];
            cmsType.Description = collection["Description"];
            if (collection["Status"]==null)
            {
                cmsType.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                cmsType.Status = 1;
            }
              cmsType.CreatedBy = 1;
             cmsType.CreatedDate = System.DateTime.Now;
             cmsType.ModifiedBy = 1;
             cmsType.ModifiedDate = System.DateTime.Now;
              CMSTypeBL objCMSTypeBL = new CMSTypeBL();
            
            // DataTable dt = objCMSTypeBL.SaveCMSType(cmsType);
            return Json(objCMSTypeBL.SaveCMSType(cmsType), JsonRequestBehavior.AllowGet);
            // ViewData["CMSTypeInfo"] = dt;
            // return View("Index");
        }
        [HttpGet]
        public JsonResult EditType(string id)
        {
            CMSType cmsType = new CMSType();
            cmsType.Id = Convert.ToInt32(id);
            CMSTypeBL objCMSTypeBL = new CMSTypeBL();
            return Json(objCMSTypeBL.LoadCMSTypeById(cmsType), JsonRequestBehavior.AllowGet);
            
        }
        [HttpGet]
        public JsonResult DeleteType(string id)
        {
            CMSType cmsType = new CMSType();
            cmsType.Id = Convert.ToInt32(id);
            CMSTypeBL objCMSTypeBL = new CMSTypeBL();
            return Json(objCMSTypeBL.DeleteCMSType(cmsType), JsonRequestBehavior.AllowGet);
           // DataTable dt = objCMSTypeBL.DeleteCMSType(cmsType);
           // ViewData["CMSTypeInfo"] = dt;
           // return View("Index");
        }
        [HttpPost]
        public ActionResult UpdateType(FormCollection collection)
        {
            CMSType cmsType = new CMSType();
            cmsType.Id= Convert.ToInt32(collection["Id"]);
            cmsType.Code = collection["Code"];
            cmsType.Name = collection["Name"];
            cmsType.Description = collection["Description"];
            if (collection["Status"] == null)
            {
                cmsType.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                cmsType.Status = 1;
            }
           
            cmsType.ModifiedBy = 1;
            cmsType.ModifiedDate = System.DateTime.Now;
            CMSTypeBL objCMSTypeBL = new CMSTypeBL();
            DataTable dt = objCMSTypeBL.UpdateCMSType(cmsType);
            ViewData["CMSTypeInfo"] = dt;
            return View("Index");
        }
    }
}