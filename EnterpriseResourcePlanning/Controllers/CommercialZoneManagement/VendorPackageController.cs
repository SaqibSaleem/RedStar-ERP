using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SecurityBO;
using SecurityBL;
using System.Data;
using CommercialZoneBO;
using CommercialZoneBL;

namespace EnterpriseResourcePlanning.Controllers.CommercialZoneManagement
{
    public class VendorPackageController : Controller
    {
        // GET: VendorPackage
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10102;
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

            ViewData["leftmenuDashboard"] = "";
            ViewData["leftmenuAttendance"] = "";
            ViewData["leftmenuAttendanceOpen"] = "";
            ViewData["leftmenuHRIS"] = "active";
            ViewData["leftmenuHRISOpen"] = "menu-open";
            ViewData["leftmenuPAYROLL"] = "";
            ViewData["leftmenuLOAN"] = "";
            ViewData["leftmenuINVENTORY"] = "";
            ViewData["leftmenuCosting"] = "";
            ViewData["leftmenuVisitor"] = "";
            ViewData["leftmenuSecurity"] = "";

            ViewData["leftmenuHRISDep"] = "active";
            ViewData["leftmenuAttLeaveType"] = "";
            VendorPackageBL objVendorPackageBL = new VendorPackageBL();
            DataSet ds = objVendorPackageBL.LoadVendorPackageLookup();
            ViewData["VendorPackage"] = ds;
            return View();
        }
        [HttpGet]
        public ActionResult LoadVendorPackage()
        {
            VendorPackageBL objVendorPackageBL = new VendorPackageBL();
            return Json(objVendorPackageBL.LoadVendorPackage(), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult SaveVendorPackage(FormCollection collection)
        {
            VendorPackageBO VendorPackageBO = new VendorPackageBO();
            VendorPackageBO.PackageAmount = Convert.ToDouble(collection["PackageAmount"]);
            VendorPackageBO.PackageId = Convert.ToInt32(collection["PackageId"]);
            VendorPackageBO.PackageName = collection["PackageName"];
            VendorPackageBO.VendorId = Convert.ToInt32(collection["VendorId"]);
            VendorPackageBO.VendorName = collection["VendorName"];
            VendorPackageBO.PackageDuration = Convert.ToInt32(collection["PackageDuration"]);
            if (collection["Status"] == null)
            {
                VendorPackageBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                VendorPackageBO.Status = 1;
            }
            VendorPackageBO.StartDate = Convert.ToDateTime(collection["StartDate"]);
            VendorPackageBO.EndDate = Convert.ToDateTime(collection["EndDate"]);
            if (collection["BannerBottom"] == null)
            {
                VendorPackageBO.BannerBottom = "0";
            }
            else if (collection["BannerBottom"].ToString() == "on")
            {
                VendorPackageBO.BannerBottom = "1";
            }
            if (collection["BannerLeft"] == null)
            {
                VendorPackageBO.BannerLeft = "0";
            }
            else if (collection["BannerLeft"].ToString() == "on")
            {
                VendorPackageBO.BannerLeft = "1";
            }
            if (collection["BannerMiddle"] == null)
            {
                VendorPackageBO.BannerMiddle = "0";
            }
            else if (collection["BannerMiddle"].ToString() == "on")
            {
                VendorPackageBO.BannerMiddle = "1";
            }
            if (collection["BannerRight"] == null)
            {
                VendorPackageBO.BannerRight = "0";
            }
            else if (collection["BannerRight"].ToString() == "on")
            {
                VendorPackageBO.BannerRight = "1";
            }
            if (collection["BannerTop"] == null)
            {
                VendorPackageBO.BannerTop = "0";
            }
            else if (collection["BannerTop"].ToString() == "on")
            {
                VendorPackageBO.BannerTop = "1";
            }

            VendorPackageBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            VendorPackageBO.CreatedDate = System.DateTime.Now;
            VendorPackageBL VendorPackageBL = new VendorPackageBL();
            return Json(VendorPackageBL.SaveVendorPackage(VendorPackageBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult LoadVendorPackageById(string id)
        {
            VendorPackageBO objVendorPackageBO = new VendorPackageBO();
            objVendorPackageBO.Id = Convert.ToInt32(id);

            VendorPackageBL VendorPackageBL = new VendorPackageBL();
            return Json(VendorPackageBL.LoadVendorPackageById(objVendorPackageBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult DeleteVendorPackage(string id)
        {
            VendorPackageBO VendorPackageBO = new VendorPackageBO();
            VendorPackageBO.Id = Convert.ToInt32(id);

            VendorPackageBL VendorPackageBL = new VendorPackageBL();
            return Json(VendorPackageBL.DeleteVendorPackage(VendorPackageBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult UpdateVendorPackage(FormCollection collection)
        {
            VendorPackageBO VendorPackageBO = new VendorPackageBO();
            VendorPackageBO.Id = Convert.ToInt32(collection["hdId"]);
            VendorPackageBO.PackageAmount = Convert.ToDouble(collection["PackageAmount"]);
            VendorPackageBO.PackageId = Convert.ToInt32(collection["PackageId"]);
            VendorPackageBO.PackageName = collection["PackageName"];
            VendorPackageBO.VendorId = Convert.ToInt32(collection["VendorId"]);
            VendorPackageBO.VendorName = collection["VendorName"];
            VendorPackageBO.PackageDuration = Convert.ToInt32(collection["PackageDuration"]);
            if (collection["Status"] == null)
            {
                VendorPackageBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                VendorPackageBO.Status = 1;
            }
            VendorPackageBO.StartDate = Convert.ToDateTime(collection["StartDate"]);
            VendorPackageBO.EndDate = Convert.ToDateTime(collection["EndDate"]);
            if (collection["BannerBottom"] == null)
            {
                VendorPackageBO.BannerBottom = "0";
            }
            else if (collection["BannerBottom"].ToString() == "on")
            {
                VendorPackageBO.BannerBottom = "1";
            }
            if (collection["BannerLeft"] == null)
            {
                VendorPackageBO.BannerLeft = "0";
            }
            else if (collection["BannerLeft"].ToString() == "on")
            {
                VendorPackageBO.BannerLeft = "1";
            }
            if (collection["BannerMiddle"] == null)
            {
                VendorPackageBO.BannerMiddle = "0";
            }
            else if (collection["BannerMiddle"].ToString() == "on")
            {
                VendorPackageBO.BannerMiddle = "1";
            }
            if (collection["BannerRight"] == null)
            {
                VendorPackageBO.BannerRight = "0";
            }
            else if (collection["BannerRight"].ToString() == "on")
            {
                VendorPackageBO.BannerRight = "1";
            }
            if (collection["BannerTop"] == null)
            {
                VendorPackageBO.BannerTop = "0";
            }
            else if (collection["BannerTop"].ToString() == "on")
            {
                VendorPackageBO.BannerTop = "1";
            }
            VendorPackageBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            VendorPackageBO.ModifiedDate = System.DateTime.Now;

            VendorPackageBL VendorPackageBL = new VendorPackageBL();
            return Json(VendorPackageBL.UpdateVendorPackage(VendorPackageBO), JsonRequestBehavior.AllowGet);
        }
    }
}