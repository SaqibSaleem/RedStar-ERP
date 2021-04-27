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
namespace EnterpriseResourcePlanning.Controllers.GroupManagement
{
    public class GroupController : Controller
    {
        // GET: Group
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            HttpCookie cookie = new HttpCookie("StoredURLFromLastSession");
            cookie["LastVisited"] = "Group";
            cookie.Expires = DateTime.Now.AddDays(1);
            Response.Cookies.Add(cookie);
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10014;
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
        
            DataTable dtMaxCode = objSecZoneGateBL.LoadMaxCode(1);
            ViewData["GroupCode"] = dtMaxCode;
            return View();
        }
        public JsonResult LoadData()
        {

            GroupBL objGroupBL = new GroupBL();
            return Json(objGroupBL.LoadGroup(), JsonRequestBehavior.AllowGet);

        }
        [HttpPost]
        public JsonResult SaveGroup(FormCollection collection)
        {

            GroupBO objGroupBO = new GroupBO();
            objGroupBO.Code = collection["Code"];
            objGroupBO.Name = collection["Name"];
            objGroupBO.Description = collection["Description"];
           
            if (collection["Status"] == null)
            {
                objGroupBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                objGroupBO.Status = 1;
            }
            objGroupBO.CreatedBy = Convert.ToInt32(Session["UserId"]); ;
            objGroupBO.CreatedDate = System.DateTime.Now;
            objGroupBO.ModifiedBy = Convert.ToInt32(Session["UserId"]); ;
            objGroupBO.ModifiedDate = System.DateTime.Now;
            GroupBL objGroupBL = new GroupBL();


            return Json(objGroupBL.SaveGroup(objGroupBO), JsonRequestBehavior.AllowGet);
            // ViewData["CMSTypeInfo"] = dt;
            // return View("Index");
        }
        [HttpGet]
        public JsonResult DeleteGroup(string id)
        {

            GroupBO objGroupBO = new GroupBO();
            objGroupBO.Id = Convert.ToInt32(id);


            GroupBL objGroupBL = new GroupBL();
            return Json(objGroupBL.DeleteGroup(objGroupBO), JsonRequestBehavior.AllowGet);
            // DataTable dt = objCMSTypeBL.DeleteCMSType(cmsType);
            // ViewData["CMSTypeInfo"] = dt;
            // return View("Index");
        }
        [HttpGet]
        public JsonResult EditGroup(string id)
        {
            GroupBO objGroupBO = new GroupBO();
            objGroupBO.Id = Convert.ToInt32(id);
            GroupBL objGroupBL = new GroupBL();
            return Json(objGroupBL.LoadGroupById(objGroupBO), JsonRequestBehavior.AllowGet);

        }
        [HttpPost]
        public JsonResult UpdateGroup(FormCollection collection)
        {
            GroupBO objGroupBO = new GroupBO();
            objGroupBO.Id = Convert.ToInt32(collection["hdId"]);
            objGroupBO.Code = collection["Code"];
            objGroupBO.Name = collection["Name"];
            objGroupBO.Description = collection["Description"];
            
            if (collection["Status"] == null)
            {
                objGroupBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                objGroupBO.Status = 1;
            }
            objGroupBO.CreatedBy = Convert.ToInt32(Session["UserId"]); ;
            objGroupBO.CreatedDate = System.DateTime.Now;
            objGroupBO.ModifiedBy = Convert.ToInt32(Session["UserId"]); ;
            objGroupBO.ModifiedDate = System.DateTime.Now;
            GroupBL objGroupBL = new GroupBL();


            return Json(objGroupBL.UpdateGroup(objGroupBO), JsonRequestBehavior.AllowGet);
            // ViewData["CMSTypeInfo"] = dt;
            // return View("Index");
        }
        [HttpPost]
        public JsonResult LoadGroupByFactoryId(FormCollection collection)
        {
            GroupBO objGroupBO = new GroupBO();
            objGroupBO.FactoryId = Convert.ToInt32(collection["cmbFactory"]);
            GroupBL objGroupBL = new GroupBL();
            return Json(objGroupBL.LoadGroupByFactoryId(objGroupBO), JsonRequestBehavior.AllowGet);

        }
      
    }
}