using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SecurityBO;
using SecurityBL;
using System.Data;


namespace EnterpriseResourcePlanning.Controllers.SecurityManagement
{
    public class ZoneController : Controller
    {
        // GET: Zone
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User/Login");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10035;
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
        public ActionResult LoadZone()
        {
            SecZoneBL secZoneBL = new SecZoneBL();
            return Json(secZoneBL.LoadZone(), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult DeleteZone(string id)
        {
            SecZoneBO secZoneBO = new SecZoneBO();
            secZoneBO.Id = Convert.ToInt32(id);
            SecZoneBL secZoneBL = new SecZoneBL();
            return Json(secZoneBL.DeleteZone(secZoneBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult LoadZoneById(string id)
        {
            SecZoneBO secZoneBO = new SecZoneBO();
            secZoneBO.Id = Convert.ToInt32(id);
            SecZoneBL secZoneBL = new SecZoneBL();
            return Json(secZoneBL.LoadZoneById(secZoneBO), JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult SaveZone(FormCollection collection)
        {
            SecZoneBO secZoneBO = new SecZoneBO();
            secZoneBO.ZoneName = collection["ZoneName"];
            secZoneBO.Description = collection["Description"];
            secZoneBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            secZoneBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            secZoneBO.ModifiedDate = System.DateTime.Now;
            secZoneBO.CreatedDate = System.DateTime.Now;
            if (collection["Status"] == null)
            {
                secZoneBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                secZoneBO.Status = 1;
            }
            SecZoneBL secZoneBL = new SecZoneBL();
            return Json(secZoneBL.SaveZone(secZoneBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult UpdateZone(FormCollection collection)
        {
            SecZoneBO secZoneBO = new SecZoneBO();
            secZoneBO.Id = Convert.ToInt32(collection["hdId"]);
            secZoneBO.ZoneName = collection["ZoneName"];
            secZoneBO.Description = collection["Description"];
            secZoneBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            secZoneBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            secZoneBO.ModifiedDate = System.DateTime.Now;
            secZoneBO.CreatedDate = System.DateTime.Now;
            if (collection["Status"] == null)
            {
                secZoneBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                secZoneBO.Status = 1;
            }
            SecZoneBL secZoneBL = new SecZoneBL();
            return Json(secZoneBL.UpdateZone(secZoneBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult SaveZoneGate(FormCollection collection)
        {
            DataTable dtZoneGate = new DataTable();
            dtZoneGate.Columns.Add("FormId", typeof(int));
            //dtZoneGate.Columns.Add("ZoneId", typeof(int));
            dtZoneGate.Columns.Add("AddRight", typeof(bool));
            dtZoneGate.Columns.Add("EditRight", typeof(bool));
            dtZoneGate.Columns.Add("DeleteRight", typeof(bool));
            dtZoneGate.Columns.Add("ViewRight", typeof(bool));
            dtZoneGate.Columns.Add("PrintRight", typeof(bool));

            string[] arrFormId = collection["hdFormId[]"].Split(',');
            // string[] arrZoneId = collection["hdFormId[]"].Split(',');
           /* string[] arrAdd = collection["chkAdd[]"].Split(',');
            string[] arrEdit = collection["chkEdit[]"].Split(',');
            string[] arrDelete = collection["chkDelete[]"].Split(',');
            string[] arrView = collection["chkView[]"].Split(',');
            string[] arrPrint = collection["chkPrint[]"].Split(',');
         */   for (int i = 0; i < arrFormId.Length; i++)
            {
                bool blnAdd = false;
                bool blnEdit = false;
                bool blnDelete = false;
                bool blnView = false;
                bool blnPrint = false;
                string chkAddName = arrFormId[i].ToString() + "_chkAdd";// + collection["chkAdd"]
                string chkEditName = arrFormId[i].ToString() + "_chkEdit";
                string chkDeleteName = arrFormId[i].ToString() + "_chkDelete";
                string chkView = arrFormId[i].ToString() + "_chkView";
                string chkPrint = arrFormId[i].ToString() + "_chkPrint";
                
                if (collection[chkAddName] == "on")
                {
                    blnAdd = true;
                }
                if (collection[chkEditName] == "on")
                {
                    blnEdit = true;
                }
                if (collection[chkDeleteName] == "on")
                {
                    blnDelete = true;
                }
                if (collection[chkView] == "on")
                {
                    blnView = true;
                }
                if (collection[chkPrint] == "on")
                {
                    blnPrint = true;
                }
                dtZoneGate.Rows.Add(Convert.ToInt32(arrFormId[i].ToString()), blnAdd, blnEdit, blnDelete, blnView, blnPrint);
            }
            SecZoneBO secZoneBO = new SecZoneBO();
            secZoneBO.ZoneName = collection["ZoneName"];
            secZoneBO.Description = collection["Description"];
            secZoneBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            secZoneBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            secZoneBO.ModifiedDate = System.DateTime.Now;
            secZoneBO.CreatedDate = System.DateTime.Now;
            if (collection["Status"] == null)
            {
                secZoneBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                secZoneBO.Status = 1;
            }
            SecZoneBL secZoneBL = new SecZoneBL();
            secZoneBL.SaveZoneGate(secZoneBO, dtZoneGate);
            return Json(dtZoneGate);
        }
        public ActionResult AddZone()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            FormBL formBL = new FormBL();
            DataTable dtForms = formBL.LoadActiveForms();
            ViewData["LoadForms"] = dtForms;
            return View();
        }
        public ActionResult ZoneUpdateView(string id)
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneBO objSecZoneBO = new SecZoneBO();
            objSecZoneBO.Id = Convert.ToInt32(id);
            SecZoneBL objSecZoneBL = new SecZoneBL();
            DataSet ds = objSecZoneBL.ZoneLookUp(objSecZoneBO);
            ViewData["ZoneLookup"] = ds;
            return View();
        }

    }
}
