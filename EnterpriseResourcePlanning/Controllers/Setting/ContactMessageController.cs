using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SecurityBO;
using SecurityBL;
using System.Data;
using InventoryBL;
using InventoryBO;

namespace EnterpriseResourcePlanning.Controllers.Setting
{
    public class ContactMessageController : Controller
    {
        // GET: ContactMessage
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            HttpCookie cookie = new HttpCookie("StoredURLFromLastSession");
            cookie["LastVisited"] = "Item";
            cookie.Expires = DateTime.Now.AddDays(1);
            Response.Cookies.Add(cookie);
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10111;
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
        public ActionResult LoadContactMessage()
        {
            ContactMessageBL ContactMessageBL = new ContactMessageBL();
            return Json(ContactMessageBL.LoadECommContentType(), JsonRequestBehavior.AllowGet);
        }
        
        public ActionResult LoadContactMessageById(string id)
        {
            ContactMessageBO ContactMessageBO = new ContactMessageBO();
            ContactMessageBO.Id = Convert.ToInt32(id);
            ContactMessageBL ContactMessageBL = new ContactMessageBL();
            DataSet ds = ContactMessageBL.LoadECommContentTypeById(ContactMessageBO);
            ViewData["Message"] = ds;
            return View();
        }
        [HttpPost, ValidateInput(false)]
        public ActionResult UpdateContactMessage(FormCollection collection)
        {
            ContactMessageBO ContactMessageBO = new ContactMessageBO();
            ContactMessageBO.Id = Convert.ToInt32(collection["hdId"]);
            ContactMessageBO.Reply = collection["Reply"];
            ContactMessageBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            ContactMessageBO.ModifiedDate = System.DateTime.Now;

            ContactMessageBL ContactMessageBL = new ContactMessageBL();
            ContactMessageBL.UpdateECommContentType(ContactMessageBO);
            return RedirectToAction("Index", "ContactMessage");
        }
    }
}