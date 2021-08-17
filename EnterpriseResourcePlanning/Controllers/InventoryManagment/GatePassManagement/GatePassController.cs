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

namespace EnterpriseResourcePlanning.Controllers.InventoryManagment.GatePassManagement
{
    public class GatePassController : Controller
    {
        // GET: GatePass
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            HttpCookie cookie = new HttpCookie("StoredURLFromLastSession");
            cookie["LastVisited"] = "GatePass";
            cookie.Expires = DateTime.Now.AddDays(1);
            Response.Cookies.Add(cookie);
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10101;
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
        public ActionResult LoadGatePass()
        {
            GatePassBL objGatePassBL = new GatePassBL();
            return Json(objGatePassBL.LoadGatePass(), JsonRequestBehavior.AllowGet);
        }
        public ActionResult AddNewGatePass()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            HttpCookie cookie = new HttpCookie("StoredURLFromLastSession");
            cookie["LastVisited"] = "GatePass";
            cookie.Expires = DateTime.Now.AddDays(1);
            Response.Cookies.Add(cookie);
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10101;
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
            GatePassBL objGatePass = new GatePassBL();
            DataSet dsGatePass = objGatePass.LoadGatePassLookup();
            ViewData["GatePassInfo"] = dsGatePass;
            return View();
        }
        [HttpPost]
        public ActionResult SaveGatePassDetail(FormCollection collection)
        {
            GatePassBO GatePassBO = new GatePassBO();
            GatePassBO.VehicleId = Convert.ToInt32(collection["VehicleId"]);
            GatePassBO.VehicleNo = collection["VehicleNo"];
            GatePassBO.DriverName = collection["DriverName"];
            GatePassBO.GatePassDate = Convert.ToDateTime(collection["GatePassDate"]);
            GatePassBO.GatePassTo = System.DateTime.Now.Year.ToString();
            GatePassBO.GatePassNo = collection["GatePassNo"];
            GatePassBO.SaleOrderId =Convert.ToInt32(collection["SaleOrderId"]);
            GatePassBO.SaleOrderNo = collection["SaleOrderNo"];

            if (collection["Status"] == null)
            {
                GatePassBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                GatePassBO.Status = 1;
            }
            GatePassBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            GatePassBO.CreatedDate = System.DateTime.Now;
            GatePassBL GatePassBL = new GatePassBL();

            DataTable dtGatePassDetail = new DataTable();
            dtGatePassDetail.Columns.Add("ItemId", typeof(int));
            dtGatePassDetail.Columns.Add("ItemName", typeof(string));
            dtGatePassDetail.Columns.Add("ItemCode", typeof(string));
            dtGatePassDetail.Columns.Add("Cartoon", typeof(double));
            dtGatePassDetail.Columns.Add("PcsPerCartoon", typeof(double));
            dtGatePassDetail.Columns.Add("Qty", typeof(double));

            string[] arrItemId = collection["hdId[]"].Split(',');
            string[] arrName = collection["txtName[]"].Split(',');
            string[] arrCode = collection["txtdItemCode[]"].Split(',');
            string[] arrCarton = collection["txtdCartoon[]"].Split(',');
            string[] arrPcsPerCarton = collection["txtdPcsPerCartoon[]"].Split(',');
            string[] arrQuantity = collection["txtdQty[]"].Split(',');
            
            for (int i = 0; i < arrItemId.Length; i++)
            {
                dtGatePassDetail.Rows.Add(

                    Convert.ToInt32(arrItemId[i].ToString()),
                    arrName[i].ToString(),
                    arrCode[i].ToString(),
                    Convert.ToDouble(arrCarton[i].ToString()),
                    Convert.ToDouble(arrPcsPerCarton[i].ToString()),
                    Convert.ToDouble(arrQuantity[i].ToString())

                    );
            }
            GatePassBL objGatePassBL = new GatePassBL();
            objGatePassBL.SaveGatePassDetail(GatePassBO, dtGatePassDetail);
            return RedirectToAction("Index", "GatePass");
        }
        public ActionResult PrintGatePassDetails(string id)
        {
            GatePassBO objGatePassBO = new GatePassBO();
            objGatePassBO.Id = Convert.ToInt32(id);
            GatePassBL objGatePassBL = new GatePassBL();
            DataSet dsGatePass = objGatePassBL.PrintGatePassDetails(objGatePassBO);
            ViewData["GatePass"] = dsGatePass;
            return View();
        }
        [HttpGet]
        public ActionResult DeleteGatePass(string id)
        {

            GatePassBO GatePassBO = new GatePassBO();
            GatePassBO.Id = Convert.ToInt32(id);

            GatePassBL objGatePassBL = new GatePassBL();
            return Json(objGatePassBL.DeleteGatePass(GatePassBO), JsonRequestBehavior.AllowGet);
        }
    }
}