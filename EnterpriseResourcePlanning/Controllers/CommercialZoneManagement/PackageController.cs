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
    public class PackageController : Controller
    {
        // GET: Package
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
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
        public ActionResult LoadPackage()
        {
            PackageBL PackageBL = new PackageBL();
            return Json(PackageBL.LoadPackage(), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult LoadPackageById(string id)
        {
            PackageBO PackageBO = new PackageBO();
            PackageBO.Id = Convert.ToInt32(id);
            PackageBL PackageBL = new PackageBL();
            return Json(PackageBL.LoadPackageById(PackageBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult DeletePackage(string id)
        {
            PackageBO PackageBO = new PackageBO();
            PackageBO.Id = Convert.ToInt32(id);
            PackageBL PackageBL = new PackageBL();
            return Json(PackageBL.DeletePackage(PackageBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult SavePackage(FormCollection collection)
        {
            PackageBO PackageBO = new PackageBO();
            PackageBO.PackageName = collection["PackageName"];
            PackageBO.Description = collection["Description"];
            PackageBO.PackageDuration = Convert.ToInt32(collection["PackageDuration"]);
            if (collection["BannerBottom"] == null)
            {
                PackageBO.BannerBottom = "0";
            }
            else if (collection["BannerBottom"].ToString() == "on")
            {
                PackageBO.BannerBottom = "1";
            }
            if (collection["BannerLeft"] == null)
            {
                PackageBO.BannerLeft = "0";
            }
            else if (collection["BannerLeft"].ToString() == "on")
            {
                PackageBO.BannerLeft = "1";
            }
            if (collection["BannerMiddle"] == null)
            {
                PackageBO.BannerMiddle = "0";
            }
            else if (collection["BannerMiddle"].ToString() == "on")
            {
                PackageBO.BannerMiddle = "1";
            }
            if (collection["BannerRight"] == null)
            {
                PackageBO.BannerRight = "0";
            }
            else if (collection["BannerRight"].ToString() == "on")
            {
                PackageBO.BannerRight = "1";
            }
            if (collection["BannerTop"] == null)
            {
                PackageBO.BannerTop = "0";
            }
            else if (collection["BannerTop"].ToString() == "on")
            {
                PackageBO.BannerTop = "1";
            }

            PackageBO.Amount = Convert.ToDouble(collection["Amount"]);
            if (collection["Status"] == null)
            {
                PackageBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                PackageBO.Status = 1;
            }
            PackageBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            PackageBO.CreatedDate = System.DateTime.Now;

            PackageBL objPackageBL = new PackageBL();
            return Json(objPackageBL.SavePackage(PackageBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult UpdatePackage(FormCollection collection)
        {
            PackageBO PackageBO = new PackageBO();
            PackageBO.Id = Convert.ToInt32(collection["hdId"]);
            PackageBO.PackageName = collection["PackageName"];
            PackageBO.Description = collection["Description"];
            PackageBO.PackageDuration = Convert.ToInt32(collection["PackageDuration"]);
            if (collection["BannerBottom"] == null)
            {
                PackageBO.BannerBottom = "0";
            }
            else if (collection["BannerBottom"].ToString() == "on")
            {
                PackageBO.BannerBottom = "1";
            }
            if (collection["BannerLeft"] == null)
            {
                PackageBO.BannerLeft = "0";
            }
            else if (collection["BannerLeft"].ToString() == "on")
            {
                PackageBO.BannerLeft = "1";
            }
            if (collection["BannerMiddle"] == null)
            {
                PackageBO.BannerMiddle = "0";
            }
            else if (collection["BannerMiddle"].ToString() == "on")
            {
                PackageBO.BannerMiddle = "1";
            }
            if (collection["BannerRight"] == null)
            {
                PackageBO.BannerRight = "0";
            }
            else if (collection["BannerRight"].ToString() == "on")
            {
                PackageBO.BannerRight = "1";
            }
            if (collection["BannerTop"] == null)
            {
                PackageBO.BannerTop = "0";
            }
            else if (collection["BannerTop"].ToString() == "on")
            {
                PackageBO.BannerTop = "1";
            }

            PackageBO.Amount = Convert.ToDouble(collection["Amount"]);
            if (collection["Status"] == null)
            {
                PackageBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                PackageBO.Status = 1;
            }
            PackageBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            PackageBO.ModifiedDate = System.DateTime.Now;

            PackageBL PackageBL = new PackageBL();
            return Json(PackageBL.UpdatePackage(PackageBO), JsonRequestBehavior.AllowGet);

        }
    }
}