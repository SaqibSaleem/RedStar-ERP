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
namespace EnterpriseResourcePlanning.Controllers.GeneralSettingManagement.NotificationTypeManagement
{
    public class NotificationTypeController : Controller
    {
        // GET: NotificationType
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10072;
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
        public ActionResult LoadNotificationType()
        {
            NotificationTypeBL NotificationTypeBL = new NotificationTypeBL();
            return Json(NotificationTypeBL.LoadNotificationType(), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult LoadNotificationTypeById(string id)
        {
            NotificationTypeBO NotificationTypeBO = new NotificationTypeBO();
            NotificationTypeBO.Id = Convert.ToInt32(id);
            NotificationTypeBL NotificationTypeBL = new NotificationTypeBL();
            return Json(NotificationTypeBL.LoadNotificationTypeById(NotificationTypeBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult DeleteNotificationType(string id)
        {
            NotificationTypeBO NotificationTypeBO = new NotificationTypeBO();
            NotificationTypeBO.Id = Convert.ToInt32(id);
            NotificationTypeBL NotificationTypeBL = new NotificationTypeBL();
            return Json(NotificationTypeBL.DeleteNotificationType(NotificationTypeBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult SaveNotificationType(FormCollection collection)
        {
            NotificationTypeBO NotificationTypeBO = new NotificationTypeBO();
            NotificationTypeBO.NotificationType = collection["NotificationType"];
            NotificationTypeBO.Code = collection["Code"];
            if (collection["Status"] == null)
            {
                NotificationTypeBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                NotificationTypeBO.Status = 1;
            }
            NotificationTypeBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            NotificationTypeBO.CreatedDate = System.DateTime.Now;

            NotificationTypeBL NotificationTypeBL = new NotificationTypeBL();
            return Json(NotificationTypeBL.SaveNotificationType(NotificationTypeBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult UpdateNotificationType(FormCollection collection)
        {
            NotificationTypeBO NotificationTypeBO = new NotificationTypeBO();
            NotificationTypeBO.Id = Convert.ToInt32(collection["hdId"]);
            NotificationTypeBO.NotificationType = collection["NotificationType"];
            NotificationTypeBO.Code = collection["Code"];
            if (collection["Status"] == null)
            {
                NotificationTypeBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                NotificationTypeBO.Status = 1;
            }
            NotificationTypeBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            NotificationTypeBO.ModifiedDate = System.DateTime.Now;

            NotificationTypeBL NotificationTypeBL = new NotificationTypeBL();
            return Json(NotificationTypeBL.UpdateNotificationType(NotificationTypeBO), JsonRequestBehavior.AllowGet);
        }
    }
}