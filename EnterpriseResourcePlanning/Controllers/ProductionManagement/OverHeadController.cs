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
    public class OverHeadController : Controller
    {
        // GET: OverHead
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            HttpCookie cookie = new HttpCookie("StoredURLFromLastSession");
            cookie["LastVisited"] = "OverHead";
            cookie.Expires = DateTime.Now.AddDays(1);
            Response.Cookies.Add(cookie);
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10149;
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
        public ActionResult LoadOverHead()
        {
            OverHeadBL objOverHeadBL = new OverHeadBL();
            return Json(objOverHeadBL.GetOverHead(), JsonRequestBehavior.AllowGet);
        }
        public ActionResult AddNewOverHead()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            HttpCookie cookie = new HttpCookie("StoredURLFromLastSession");
            cookie["LastVisited"] = "OverHead";
            cookie.Expires = DateTime.Now.AddDays(1);
            Response.Cookies.Add(cookie);
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10149;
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
            OverHeadBL objOverHeadBL = new OverHeadBL();
            return View(objOverHeadBL.GetDepartment().ToList());
        }
        public ActionResult SaveOverHead(FormCollection collection)
        {
            OverHeadBO OverHeadBO = new OverHeadBO();
            OverHeadBO.Code = collection["Code"]; //1
            OverHeadBO.Name = collection["Name"]; //2
            OverHeadBO.Price = Convert.ToDouble(collection["Price"]); //3
            OverHeadBO.Description = collection["Description"]; //4

            if (collection["Status"] == null)
            {
                OverHeadBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                OverHeadBO.Status = 1;
            }

            OverHeadBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            OverHeadBO.CreatedDate = System.DateTime.Now;

            OverHeadBL OverHeadBL = new OverHeadBL();

            DataTable dtOverHead = new DataTable();
            dtOverHead.Columns.Add("DepartmentId", typeof(int));
            dtOverHead.Columns.Add("Percentage", typeof(string));
            dtOverHead.Columns.Add("pValue", typeof(double));

            string[] arrDepartmentId = collection["txtDepartmentId[]"].Split(',');
            string[] arrPercentage = collection["txtPercentage[]"].Split(',');
            string[] arrValue = collection["txtvalue[]"].Split(',');

            for (int i = 0; i < arrDepartmentId.Length; i++)
            {

                dtOverHead.Rows.Add(

                    Convert.ToInt32(arrDepartmentId[i].ToString()),
                    arrPercentage[i].ToString(),
                    Convert.ToDouble(arrValue[i].ToString())

                    );
            }
            OverHeadBL objOverHeadBL = new OverHeadBL();
            objOverHeadBL.SaveOverHead(OverHeadBO, dtOverHead);
            return RedirectToAction("Index", "OverHead");
        }
    }
}