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
using GeneralSettingBL;
using System.IO;

namespace EnterpriseResourcePlanning.Controllers.InventoryManagment.StoreSalesDashboard
{
    public class StoreSaleDashboardController : Controller
    {
        // GET: StoreSaleDashboard
        public ActionResult Index(FormCollection collection)
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            HttpCookie cookie = new HttpCookie("StoredURLFromLastSession");
            cookie["LastVisited"] = "StoreSaleDashboard";
            cookie.Expires = DateTime.Now.AddDays(1);
            Response.Cookies.Add(cookie);
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10116;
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
            string sStartDate = "";
            if (collection["txtStartDate"] == null || collection["txtStartDate"] == "")
            {
                sStartDate = System.DateTime.Now.ToShortDateString();
            }
            else
            {
                sStartDate = collection["txtStartDate"];
            }
            string sEndDate = "";
            if (collection["txtEndDate"] == null || collection["txtEndDate"] == "")
            {
                sEndDate = System.DateTime.Now.ToShortDateString();
            }
            else
            {
                sEndDate = collection["txtEndDate"];
            }
            ViewData["StartDate"] = sStartDate;
            ViewData["EndDate"] = sEndDate;
            StoreSaleDashboardBL objStoreSaleDashboardBL = new StoreSaleDashboardBL();
             return View(objStoreSaleDashboardBL.GetStoreSaleDashboard(Convert.ToDateTime(sStartDate), Convert.ToDateTime(sEndDate)).ToList()); 
        }
        public ActionResult StoreSaleList(string sStartDate, string sEndDate, string k)
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            HttpCookie cookie = new HttpCookie("StoredURLFromLastSession");
            cookie["LastVisited"] = "StoreSaleDashboard";
            cookie.Expires = DateTime.Now.AddDays(1);
            Response.Cookies.Add(cookie);
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10116;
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
            if (sStartDate == null || sStartDate == "")
            {
                sStartDate = System.DateTime.Now.ToShortDateString();
            }


            if (sEndDate == null || sEndDate == "")
            {
                sEndDate = System.DateTime.Now.ToShortDateString();
            }

            ViewData["StartDate"] = sStartDate;
            ViewData["EndDate"] = sEndDate;
            StoreSaleDashboardBL objStoreSaleDashboardBL = new StoreSaleDashboardBL();
            return View(objStoreSaleDashboardBL.GetStoreSaleList(Convert.ToDateTime(sStartDate), Convert.ToDateTime(sEndDate),1,k).ToList());
        }
        public ActionResult StoreBankDepoistList(string sStartDate, string sEndDate, string k)
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            HttpCookie cookie = new HttpCookie("StoredURLFromLastSession");
            cookie["LastVisited"] = "StoreSaleDashboard";
            cookie.Expires = DateTime.Now.AddDays(1);
            Response.Cookies.Add(cookie);
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10116;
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
            if (sStartDate == null || sStartDate == "")
            {
                sStartDate = System.DateTime.Now.ToShortDateString();
            }


            if (sEndDate == null || sEndDate == "")
            {
                sEndDate = System.DateTime.Now.ToShortDateString();
            }

            ViewData["StartDate"] = sStartDate;
            ViewData["EndDate"] = sEndDate;
            StoreSaleDashboardBL objStoreSaleDashboardBL = new StoreSaleDashboardBL();
            return View(objStoreSaleDashboardBL.GetStoreBankDeposit(Convert.ToDateTime(sStartDate), Convert.ToDateTime(sEndDate)).ToList());

        }
        public ActionResult StoreExpenseList(string sStartDate, string sEndDate, string k)
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            HttpCookie cookie = new HttpCookie("StoredURLFromLastSession");
            cookie["LastVisited"] = "StoreSaleDashboard";
            cookie.Expires = DateTime.Now.AddDays(1);
            Response.Cookies.Add(cookie);
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10116;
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
            if (sStartDate == null || sStartDate == "")
            {
                sStartDate = System.DateTime.Now.ToShortDateString();
            }


            if (sEndDate == null || sEndDate == "")
            {
                sEndDate = System.DateTime.Now.ToShortDateString();
            }

            ViewData["StartDate"] = sStartDate;
            ViewData["EndDate"] = sEndDate;
            StoreSaleDashboardBL objStoreSaleDashboardBL = new StoreSaleDashboardBL();
            return View(objStoreSaleDashboardBL.GetStoreExpenseList(Convert.ToDateTime(sStartDate), Convert.ToDateTime(sEndDate)).ToList());

        }
    }
}