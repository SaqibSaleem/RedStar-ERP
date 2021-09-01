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
    public class WagesController : Controller
    {
        // GET: Wages
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            HttpCookie cookie = new HttpCookie("StoredURLFromLastSession");
            cookie["LastVisited"] = "Wages";
            cookie.Expires = DateTime.Now.AddDays(1);
            Response.Cookies.Add(cookie);
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10148;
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
        public ActionResult LoadWages()
        {
            WagesBL objWagesBL = new WagesBL();
            return Json(objWagesBL.GetWages(), JsonRequestBehavior.AllowGet);
        }
        public ActionResult AddNewWages()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10148;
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
            WagesBL objWagesBL = new WagesBL();
            return View(objWagesBL.GetDepartment().ToList());
        }
        public ActionResult SaveWagesDetail(FormCollection collection)
        {
            WagesBO WagesBO = new WagesBO();
            WagesBO.Code = collection["Code"]; //1
            WagesBO.Name = collection["Name"]; //2
            WagesBO.Price = Convert.ToDouble(collection["Price"]); //3
            WagesBO.Description = collection["Description"]; //4
            
            if (collection["Status"] == null)
            {
                WagesBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                WagesBO.Status = 1;
            }
           
            WagesBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            WagesBO.CreatedDate = System.DateTime.Now;
           
            WagesBL WagesBL = new WagesBL();

            DataTable dtWagesDetail = new DataTable();
            dtWagesDetail.Columns.Add("DepartmentId", typeof(int));
            dtWagesDetail.Columns.Add("Percentage", typeof(string));
            
            string[] arrDepartmentId = collection["txtDepartmentId[]"].Split(',');
            string[] arrPercentage = collection["txtPercentage[]"].Split(',');
            
            for (int i = 0; i < arrDepartmentId.Length; i++)
            {
                
                dtWagesDetail.Rows.Add(

                    Convert.ToInt32(arrDepartmentId[i].ToString()),
                 
                    arrPercentage[i].ToString()
                    
                    );
            }
            WagesBL objWagesBL = new WagesBL();
            objWagesBL.SaveWages(WagesBO, dtWagesDetail);
            return RedirectToAction("Index", "Wages");
        }
    }
}