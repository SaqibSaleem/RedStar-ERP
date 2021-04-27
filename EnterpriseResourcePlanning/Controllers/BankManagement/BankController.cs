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

namespace EnterpriseResourcePlanning.Controllers.BankManagement
{
    public class BankController : Controller
    {
        // GET: Bank
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            HttpCookie cookie = new HttpCookie("StoredURLFromLastSession");
            cookie["LastVisited"] = "Bank";
            cookie.Expires = DateTime.Now.AddDays(1);
            Response.Cookies.Add(cookie);
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10058;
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
        public ActionResult LoadBank()
        {
            BankBL objBankBL = new BankBL();
            return Json(objBankBL.LoadBank(), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult SaveBank(FormCollection collection)
        {
            BankBO objbankBO = new BankBO();
            objbankBO.BankName = collection["BankName"];
            objbankBO.Description = collection["Description"];
            if (collection["Status"] == null)
            {
                objbankBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                objbankBO.Status = 1;
            }
            objbankBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            objbankBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            objbankBO.CreatedDate = System.DateTime.Now;
            objbankBO.ModifiedDate = System.DateTime.Now;
            BankBL objBankBL = new BankBL();
            return Json(objBankBL.SaveBank(objbankBO), JsonRequestBehavior.AllowGet);
        }
        public JsonResult DeleteBank(string id)
        {
            BankBO objbankBO = new BankBO();
            objbankBO.Id = Convert.ToInt32(id);

            BankBL objBankBL = new BankBL();
            return Json(objBankBL.DeleteBank(objbankBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public JsonResult LoadBankById(string id)
        {
            BankBO objbankBO = new BankBO();
            objbankBO.Id = Convert.ToInt32(id);
            BankBL objBankBL = new BankBL();
            return Json(objBankBL.LoadBankById(objbankBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public JsonResult UpdateBank(FormCollection collection)
        {
            BankBO objbankBO = new BankBO();
            objbankBO.Id = Convert.ToInt32(collection["hdId"]);
            objbankBO.BankName = collection["BankName"];
            objbankBO.Description = collection["Description"];
            if (collection["Status"] == null)
            {
                objbankBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                objbankBO.Status = 1;
            }
            objbankBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            objbankBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            objbankBO.CreatedDate = System.DateTime.Now;
            objbankBO.ModifiedDate = System.DateTime.Now;

            BankBL objBankBL = new BankBL();
            return Json(objBankBL.UpdateBank(objbankBO), JsonRequestBehavior.AllowGet);
        }
    }
}