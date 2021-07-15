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
using AccountBL;

namespace EnterpriseResourcePlanning.Controllers.InventoryManagment.VendorManagement
{
    public class VendorController : Controller
    {
        // GET: Vendor
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10027;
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
            VendorBL objVendorBL = new VendorBL();
            DataSet ds = objVendorBL.LoadVendorLookUpData();
            ViewData["VendorLookUp"] = ds;
            /*
            // Get Countries
            CountryBL objcountryBL = new CountryBL();
            DataTable dtCountry = objcountryBL.LoadActiveCountries();
            ViewData["CountryInfo"] = dtCountry;
            // Get States
            StateBL stateBL = new StateBL();
            DataTable dtStates = stateBL.LoadActiveStates();
            ViewData["StateInfo"] = dtStates;
            // Get Cities
            CityBL cityBL = new CityBL();
            DataTable dtCity = cityBL.LoadActiveCities();
            ViewData["CityInfo"] = dtCity;
            */
          //  ChartOfAccountBL objChartOfAccountBL = new ChartOfAccountBL();
         //   DataTable dtChartOfAccount=

    
             return View();
        }
        [HttpGet]
        public ActionResult LoadVendor()
        {
            VendorBL vendorBL = new VendorBL();
            return Json(vendorBL.LoadVendor(), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult LoadVendorById(string id)
        {
            VendorBO vendorBO = new VendorBO();
            vendorBO.Id = Convert.ToInt32(id);

            VendorBL vendorBL = new VendorBL();
            return Json(vendorBL.LoadVendorById(vendorBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult DeleteVendor(string id)
        {
            VendorBO vendorBO = new VendorBO();
            vendorBO.Id = Convert.ToInt32(id);

            VendorBL vendorBL = new VendorBL();
            return Json(vendorBL.DeleteVendor(vendorBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult SaveVendor(FormCollection collection)
        {
            VendorBO VendorBO = new VendorBO();
            VendorBO.Code = collection["Code"];
            VendorBO.Name = collection["Name"];
            VendorBO.Description = collection["Description"];
            if (collection["Status"] == null)
            {
                VendorBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                VendorBO.Status = 1;
            }
            VendorBO.PhoneNo = collection["PhoneNo"];
            VendorBO.MobileNo = collection["MobileNo"];
            VendorBO.Address = collection["Address"];
            VendorBO.EmailAddress = collection["EmailAddress"];
            VendorBO.CountryId = Convert.ToInt32(collection["cmbCountry"]);
            VendorBO.CountryName = collection["CountryName"];
            VendorBO.StateId = Convert.ToInt32(collection["cmbState"]);
            VendorBO.StateName = collection["StateName"];
            VendorBO.CityId = Convert.ToInt32(collection["cmbCity"]);
            VendorBO.OpeningBalance = Convert.ToDouble(collection["OpeningBalance"]);
            VendorBO.CityName = collection["CityName"];
            VendorBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            VendorBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            VendorBO.CreatedDate = System.DateTime.Now;
            VendorBO.ModifiedDate = System.DateTime.Now;
            if(collection["cmbChartOfAccount"]=="")
            {
                VendorBO.ChartOfAccountId = 0;
            }
            else
            {
                VendorBO.ChartOfAccountId = Convert.ToInt32(collection["cmbChartOfAccount"]);
            }
            
            VendorBL vendorBL = new VendorBL();
            return Json(vendorBL.SaveVendor(VendorBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult UpdateVendor(FormCollection collection)
        {
            VendorBO VendorBO = new VendorBO();
            VendorBO.Id = Convert.ToInt32(collection["hdId"]);
            VendorBO.Code = collection["Code"];
            VendorBO.Name = collection["Name"];
            VendorBO.Description = collection["Description"];
            if (collection["Status"] == null)
            {
                VendorBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                VendorBO.Status = 1;
            }
            VendorBO.PhoneNo = collection["PhoneNo"];
            VendorBO.MobileNo = collection["MobileNo"];
            VendorBO.Address = collection["Address"];
            VendorBO.EmailAddress = collection["EmailAddress"];
            VendorBO.CountryId = Convert.ToInt32(collection["cmbCountry"]);
            VendorBO.CountryName = collection["CountryName"];
            VendorBO.StateId = Convert.ToInt32(collection["cmbState"]);
            VendorBO.StateName = collection["StateName"];
            VendorBO.CityId = Convert.ToInt32(collection["cmbCity"]);
            VendorBO.CityName = collection["CityName"];
            VendorBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            VendorBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            VendorBO.OpeningBalance = Convert.ToDouble(collection["OpeningBalance"]);
            VendorBO.CreatedDate = System.DateTime.Now;
            VendorBO.ModifiedDate = System.DateTime.Now;
            if (collection["cmbChartOfAccount"] == "")
            {
                VendorBO.ChartOfAccountId = 0;
            }
            else
            {
                VendorBO.ChartOfAccountId = Convert.ToInt32(collection["cmbChartOfAccount"]);
            }
            VendorBL vendorBL = new VendorBL();
            return Json(vendorBL.UpdateVendor(VendorBO), JsonRequestBehavior.AllowGet);
        }
        public ActionResult VendorLedgar()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10120;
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

            VendorPaymentBL objVendorPaymentBL = new VendorPaymentBL();

            return View(objVendorPaymentBL.LoadVendorPaymentLookup().ToList());
        }
        public ActionResult VendorLedgarReport(FormCollection collection)
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10120;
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

            VendorrLedgerEntries objVendorrLedgerEntries = new VendorrLedgerEntries();
            if(collection["VendorId"]=="")
            {
                objVendorrLedgerEntries.VendorId = 0;
            }
            else
            { 
            objVendorrLedgerEntries.VendorId = Convert.ToInt32(collection["VendorId"]);
            }
            objVendorrLedgerEntries.MonthNo = Convert.ToInt32(collection["cmbMonth"]);
            objVendorrLedgerEntries.YearNo = Convert.ToInt32(collection["cmbYear"]);
            if (collection["chkAllVendor"] != null)
            {
                if (collection["chkAllVendor"].ToString() == "on")
                {
                    Session["YearNo"] = objVendorrLedgerEntries.YearNo;
                    Session["MonthNo"] = objVendorrLedgerEntries.MonthNo;
                    return RedirectToAction("AllVendorLedgarReport", new { MonthNo = objVendorrLedgerEntries.MonthNo, YearNo = objVendorrLedgerEntries.YearNo });
                }
            }
            VendorPaymentBL objVendorPaymentBL = new VendorPaymentBL();
            return View(objVendorPaymentBL.GetVendorLedger(objVendorrLedgerEntries));
        }
        public ActionResult AllVendorLedgarReport(int MonthNo,int YearNo)
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10120;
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

            VendorrLedgerEntries objVendorrLedgerEntries = new VendorrLedgerEntries();
            
            objVendorrLedgerEntries.MonthNo =Convert.ToInt32(Session["MonthNo"]);
            objVendorrLedgerEntries.YearNo = Convert.ToInt32(Session["YearNo"]);
            VendorPaymentBL objVendorPaymentBL = new VendorPaymentBL();
            return View(objVendorPaymentBL.LoadAllVendorLedgerPrint(objVendorrLedgerEntries));
        }
    }
}