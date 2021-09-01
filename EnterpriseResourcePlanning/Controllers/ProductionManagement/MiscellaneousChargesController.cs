using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SecurityBO;
using SecurityBL;
using System.Data;
using ProductionBL;
using ProductionBO;

namespace EnterpriseResourcePlanning.Controllers.ProductionManagement
{
    public class MiscellaneousChargesController : Controller
    {
        // GET: MiscellaneousCharges
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            HttpCookie cookie = new HttpCookie("StoredURLFromLastSession");
            cookie["LastVisited"] = "MiscellaneousCharges";
            cookie.Expires = DateTime.Now.AddDays(1);
            Response.Cookies.Add(cookie);
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10150;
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
        public ActionResult LoadMiscellaneousCharges()
        {
            MiscellaneousChargesBL objMiscellaneousChargesBL = new MiscellaneousChargesBL();
            return Json(objMiscellaneousChargesBL.GetMiscellaneousCharges(), JsonRequestBehavior.AllowGet);
        }
        public ActionResult AddNewMiscellaneousCharges()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            HttpCookie cookie = new HttpCookie("StoredURLFromLastSession");
            cookie["LastVisited"] = "MiscellaneousCharges";
            cookie.Expires = DateTime.Now.AddDays(1);
            Response.Cookies.Add(cookie);
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10150;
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
            MiscellaneousChargesBL objMiscellaneousChargesBL = new MiscellaneousChargesBL();
            return View(objMiscellaneousChargesBL.GetDepartment().ToList());
        }
        public ActionResult SaveMiscellaneousCharges(FormCollection collection)
        {
            MiscellaneousChargesBO MiscellaneousChargesBO = new MiscellaneousChargesBO();
            MiscellaneousChargesBO.Code = collection["Code"]; //1
            MiscellaneousChargesBO.Name = collection["Name"]; //2
            MiscellaneousChargesBO.Price = Convert.ToDouble(collection["Price"]); //3
            MiscellaneousChargesBO.Description = collection["Description"]; //4

            if (collection["Status"] == null)
            {
                MiscellaneousChargesBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                MiscellaneousChargesBO.Status = 1;
            }

            MiscellaneousChargesBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            MiscellaneousChargesBO.CreatedDate = System.DateTime.Now;

            MiscellaneousChargesBL MiscellaneousChargesBL = new MiscellaneousChargesBL();

            DataTable dtMiscellaneousCharges = new DataTable();
            dtMiscellaneousCharges.Columns.Add("DepartmentId", typeof(int));
            dtMiscellaneousCharges.Columns.Add("Percentage", typeof(string));
            dtMiscellaneousCharges.Columns.Add("pValue", typeof(double));

            string[] arrDepartmentId = collection["txtDepartmentId[]"].Split(',');
            string[] arrPercentage = collection["txtPercentage[]"].Split(',');
            string[] arrValue = collection["txtvalue[]"].Split(',');

            for (int i = 0; i < arrDepartmentId.Length; i++)
            {

                dtMiscellaneousCharges.Rows.Add(

                    Convert.ToInt32(arrDepartmentId[i].ToString()),
                    arrPercentage[i].ToString(),
                    Convert.ToDouble(arrValue[i].ToString())

                    );
            }
            MiscellaneousChargesBL objMiscellaneousChargesBL = new MiscellaneousChargesBL();
            objMiscellaneousChargesBL.SaveMiscellaneousCharges(MiscellaneousChargesBO, dtMiscellaneousCharges);
            return RedirectToAction("Index", "MiscellaneousCharges");
        }
    }
}