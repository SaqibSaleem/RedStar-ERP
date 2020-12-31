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
namespace EnterpriseResourcePlanning.Controllers.Setting
{
    public class MessageEmailController : Controller
    {
        // GET: MessageEmail
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10088;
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
        public ActionResult LoadMessageEmail()
        {
            MessageEmailBL objMessageEmailBL = new MessageEmailBL();
            return Json(objMessageEmailBL.LoadMessageEmail(), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult SaveMessageEmail(FormCollection collection)
        {
            MessageEmailBO objMessageEmailBO = new MessageEmailBO();
            objMessageEmailBO.Headig = collection["Headig"];
            objMessageEmailBO.Detail = collection["Detail"];
            objMessageEmailBO.MsgType = collection["MsgType"];
            if (collection["Status"] == null)
            {
                objMessageEmailBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                objMessageEmailBO.Status = 1;
            }
            objMessageEmailBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            objMessageEmailBO.CreatedDate = System.DateTime.Now;
            MessageEmailBL objMessageEmailBL = new MessageEmailBL();
            return Json(objMessageEmailBL.SaveMessageEmail(objMessageEmailBO), JsonRequestBehavior.AllowGet);
        }
        public JsonResult DeleteMessageEmail(string id)
        {
            MessageEmailBO objMessageEmailBO = new MessageEmailBO();
            objMessageEmailBO.Id = Convert.ToInt32(id);

            MessageEmailBL objMessageEmailBL = new MessageEmailBL();
            return Json(objMessageEmailBL.DeleteMessageEmail(objMessageEmailBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public JsonResult LoadMessageEmailById(string id)
        {
            MessageEmailBO objMessageEmailBO = new MessageEmailBO();
            objMessageEmailBO.Id = Convert.ToInt32(id);
            MessageEmailBL objMessageEmailBL = new MessageEmailBL();
            return Json(objMessageEmailBL.LoadMessageEmailById(objMessageEmailBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public JsonResult UpdateMessageEmail(FormCollection collection)
        {
            MessageEmailBO objMessageEmailBO = new MessageEmailBO();
            objMessageEmailBO.Id = Convert.ToInt32(collection["hdId"]);
            objMessageEmailBO.Headig = collection["Headig"];
            objMessageEmailBO.Detail = collection["Detail"];
            objMessageEmailBO.MsgType = collection["MsgType"];
            if (collection["Status"] == null)
            {
                objMessageEmailBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                objMessageEmailBO.Status = 1;
            }
            objMessageEmailBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            objMessageEmailBO.ModifiedDate = System.DateTime.Now;

            MessageEmailBL objMessageEmailBL = new MessageEmailBL();
            return Json(objMessageEmailBL.UpdateMessageEmail(objMessageEmailBO), JsonRequestBehavior.AllowGet);
        }
    }
}