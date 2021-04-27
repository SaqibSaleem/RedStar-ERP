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
namespace EnterpriseResourcePlanning.Controllers.DepartmentManagement
{
    public class DepartmentController : Controller
    {
        // GET: Department
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            HttpCookie cookie = new HttpCookie("StoredURLFromLastSession");
            cookie["LastVisited"] = "Department";
            cookie.Expires = DateTime.Now.AddDays(1);
            Response.Cookies.Add(cookie);
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10003;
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
            GroupBL objGroupBL = new GroupBL();
            DataTable dtGroup=objGroupBL.LoadActiveGroup();
            ViewData["GroupInfo"] = dtGroup;

            DataTable dtMaxCode = objSecZoneGateBL.LoadMaxCode(2);
            ViewData["GroupCode"] = dtMaxCode;
            return View();
        }
        public JsonResult LoadData()
        {
             DepartmentBL objDepartmentBL = new DepartmentBL();
            return Json(objDepartmentBL.LoadDepartment(), JsonRequestBehavior.AllowGet);

        }
        [HttpPost]
        public JsonResult SaveDepartment(FormCollection collection)
        {
            Department department = new Department();
            department.Code = collection["Code"];
            department.Name = collection["Name"];
            department.Description = collection["Description"];
            department.GroupId=Convert.ToInt32(collection["cmbGroup"]);
            department.GroupName = collection["txtGroupName"];
            department.Area= collection["txtAreaName"];
            if (collection["Status"] == null)
            {
                department.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                department.Status = 1;
            }
            department.CreatedBy = Convert.ToInt32(Session["UserId"]); 
            department.CreatedDate = System.DateTime.Now;
            department.ModifiedBy = Convert.ToInt32(Session["UserId"]); 
            department.ModifiedDate = System.DateTime.Now;
            DepartmentBL objDepartmentBL = new DepartmentBL();

           
            return Json(objDepartmentBL.SaveDepartment(department), JsonRequestBehavior.AllowGet);
            // ViewData["CMSTypeInfo"] = dt;
            // return View("Index");
        }
        [HttpGet]
        public JsonResult EditDepartment(string id)
        {
            Department objDepartment = new Department();
            objDepartment.Id = Convert.ToInt32(id);
            DepartmentBL objDepartmentBL = new DepartmentBL();
            return Json(objDepartmentBL.LoadDepartmentById(objDepartment), JsonRequestBehavior.AllowGet);

        }
        [HttpPost]
        public JsonResult UpdateDepartment(FormCollection collection)
        {
            Department department = new Department();
            department.Id = Convert.ToInt32(collection["hdId"]);
            department.Code = collection["Code"];
            department.Name = collection["Name"];
            department.Description = collection["Description"];
            department.GroupId = Convert.ToInt32(collection["cmbGroup"]);
            department.GroupName = collection["txtGroupName"];
            department.Area = collection["txtAreaName"];
            if (collection["Status"] == null)
            {
                department.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                department.Status = 1;
            }
            department.CreatedBy = Convert.ToInt32(Session["UserId"]); ;
            department.CreatedDate = System.DateTime.Now;
            department.ModifiedBy = Convert.ToInt32(Session["UserId"]); ;
            department.ModifiedDate = System.DateTime.Now;
            DepartmentBL objDepartmentBL = new DepartmentBL();


            return Json(objDepartmentBL.UpdateDepartment(department), JsonRequestBehavior.AllowGet);

        }
        [HttpGet]
        public JsonResult DeleteDepartment(string id)
        {

            Department department = new Department();
            department.Id = Convert.ToInt32(id);
            
            DepartmentBL objDepartmentBL = new DepartmentBL();
            return Json(objDepartmentBL.DeleteDepartment(department), JsonRequestBehavior.AllowGet);
            // DataTable dt = objCMSTypeBL.DeleteCMSType(cmsType);
            // ViewData["CMSTypeInfo"] = dt;
            // return View("Index");
        }
        [HttpPost]
        public JsonResult LoadDepartmentByGroupId(FormCollection collection)
        {
            Department objDepartment = new Department();
            objDepartment.GroupId = Convert.ToInt32(collection["GroupId"]);
            DepartmentBL objDepartmentBL = new DepartmentBL();
            return Json(objDepartmentBL.LoadDepartmentByGroupId(objDepartment), JsonRequestBehavior.AllowGet);

        }
    }
}