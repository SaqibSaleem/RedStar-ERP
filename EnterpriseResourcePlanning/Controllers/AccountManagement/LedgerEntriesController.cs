using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SecurityBO;
using SecurityBL;
using System.Data;
using AccountBL;
using AccountBO;

namespace EnterpriseResourcePlanning.Controllers.AccountManagement
{
    public class LedgerEntriesController : Controller
    {
        // GET: LedgerEntries
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10133;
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
            // GRN Order LookUp
            return View();
        }
        public ActionResult LedgerEntry()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10133;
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
            // GRN Order LookUp
            
            LedgerEntriesBL LedgerEntriesBL = new LedgerEntriesBL();
            return View(LedgerEntriesBL.GetLedgerEntriesLookup().ToList());
        }
        public ActionResult SaveLedgerEntries(FormCollection collection)
        {
            LedgerEntriesBO LedgerEntriesBO = new LedgerEntriesBO();
            LedgerEntriesBO.BookingDate = Convert.ToDateTime(collection["BookingDate"]); 
            LedgerEntriesBO.DocNo = collection["DocNo"]; 
            LedgerEntriesBO.Notes = collection["Notes"];

            DataTable dtLedgerEntries = new DataTable();
            dtLedgerEntries.Columns.Add("AccountId", typeof(int));
            dtLedgerEntries.Columns.Add("AccountName", typeof(string));
            dtLedgerEntries.Columns.Add("DebitAmount", typeof(double));
            dtLedgerEntries.Columns.Add("CreditAmount", typeof(double));
            

            string[] arrAccountId = collection["AccountId[]"].Split(',');
            string[] arrAccountName = collection["AccountName[]"].Split(',');
            string[] arrDebitAmount = collection["DebitAmount[]"].Split(',');
            string[] CreditAmount = collection["CreditAmount[]"].Split(',');
           
            for (int i = 0; i < arrAccountId.Length; i++)
            {
                double dDebitAmount = 0;
                double dCreditAmount = 0;
                if (arrDebitAmount[i].ToString() == "")
                {
                    dDebitAmount = 0;
                }
                else
                {
                    dDebitAmount = Convert.ToDouble(arrDebitAmount[i].ToString());
                }
                if (CreditAmount[i].ToString() == "")
                {
                    dCreditAmount = 0;
                }
                else
                {
                    dCreditAmount = Convert.ToDouble(CreditAmount[i].ToString());
                }

                dtLedgerEntries.Rows.Add(

                    Convert.ToInt32(arrAccountId[i].ToString()),
                    arrAccountName[i].ToString(),
                    dDebitAmount
                    ,
                   dCreditAmount
                   

                    );
            }
            LedgerEntriesBL LedgerEntriesBL = new LedgerEntriesBL();
            LedgerEntriesBL.SaveLedgerEntries(LedgerEntriesBO, dtLedgerEntries);
            return RedirectToAction("Index", "LedgerEntries");
        }
        [HttpGet]
        public ActionResult LoadLedgerEntries()
        {
            LedgerEntriesBL LedgerEntriesBL = new LedgerEntriesBL();
            return Json(LedgerEntriesBL.LoadLedgerEntries(), JsonRequestBehavior.AllowGet);
        }
    }
}