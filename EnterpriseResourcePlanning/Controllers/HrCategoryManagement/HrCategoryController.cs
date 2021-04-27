using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SecurityBO;
using SecurityBL;
using System.Data;
using HrisBL;
using HrisBO;

namespace EnterpriseResourcePlanning.Controllers.CategoryManagement
{
    public class HrCategoryController : Controller
    {
        // GET: Category
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User/Login");
            }
            HttpCookie cookie = new HttpCookie("StoredURLFromLastSession");
            cookie["LastVisited"] = "HrCategory";
            cookie.Expires = DateTime.Now.AddDays(1);
            Response.Cookies.Add(cookie);
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10038;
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
        public ActionResult LoadCategory()
        {
            CategoryBL categoryBL = new CategoryBL();
            return Json(categoryBL.LoadCategory(), JsonRequestBehavior.AllowGet);

        }
        [HttpGet]
        public ActionResult LoadCategoryById(string id)
        {
            CategoryBO categoryBO = new CategoryBO();
            categoryBO.Id = Convert.ToInt32(id);

            CategoryBL categoryBL = new CategoryBL();
            return Json(categoryBL.LoadCategoryById(categoryBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult DeleteCategory(string id)
        {
            CategoryBO categoryBO = new CategoryBO();
            categoryBO.Id = Convert.ToInt32(id);
            CategoryBL categoryBL = new CategoryBL();
            return Json(categoryBL.DeleteCategory(categoryBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult SaveCategory(FormCollection collection)
        {
            CategoryBO categoryBO = new CategoryBO();
            categoryBO.CategoryName = collection["CategoryName"];
            categoryBO.Description = collection["Description"];
            if (collection["Status"] == null)
            {
                categoryBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                categoryBO.Status = 1;
            }
            categoryBO.CreatedDate = System.DateTime.Now;
            categoryBO.ModifiedDate = System.DateTime.Now;
            categoryBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            categoryBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);

            CategoryBL categoryBL = new CategoryBL();
            return Json(categoryBL.SaveCategory(categoryBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult UpdateCategory(FormCollection collection)
        {
            CategoryBO categoryBO = new CategoryBO();
            categoryBO.Id = Convert.ToInt32(collection["hdId"]);
            categoryBO.CategoryName = collection["CategoryName"];
            categoryBO.Description = collection["Description"];
            if (collection["Status"] == null)
            {
                categoryBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                categoryBO.Status = 1;
            }
            categoryBO.CreatedDate = System.DateTime.Now;
            categoryBO.ModifiedDate = System.DateTime.Now;
            categoryBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            categoryBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);

            CategoryBL categoryBL = new CategoryBL();
            return Json(categoryBL.UpdateCategory(categoryBO), JsonRequestBehavior.AllowGet);
        }
    }
}