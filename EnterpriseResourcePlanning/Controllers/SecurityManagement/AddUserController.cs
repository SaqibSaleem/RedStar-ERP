using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SecurityBO;
using SecurityBL;
using System.Data;

namespace EnterpriseResourcePlanning.Controllers.SecurityManagement
{
    public class AddUserController : Controller
    {
        // GET: AddUser
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User/Login");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10034;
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


            SecZoneBL objSecZoneBL = new SecZoneBL();

            return View(objSecZoneBL.LoadActiveZone().ToList());
        }
        [HttpGet]
        public ActionResult LoadUser()
        {
            UserBL userBL = new UserBL();
            return Json(userBL.LoadUser(), JsonRequestBehavior.AllowGet);

        }
        [HttpGet]
        public ActionResult LoadUsersById(string id)
        {
            Users users = new Users();
            users.Id = Convert.ToInt32(id);

            UserBL userBL = new UserBL();
            return Json(userBL.LoadUsersById(users), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult DeleteUsers(string id)
        {
            {
                Users users = new Users();
                users.Id = Convert.ToInt32(id);

                UserBL userBL = new UserBL();
                return Json(userBL.DeleteUsers(users), JsonRequestBehavior.AllowGet);
            }
        }
        [HttpPost]
        public ActionResult SaveUser(FormCollection collection)
        {
            Users Users = new Users();
            Users.UserName = collection["UserName"];
            Users.UserPassword = collection["UserPassword"];
            if (collection["Status"] == null)
            {
                Users.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                Users.Status = 1;
            }
            Users.ZoneId = Convert.ToInt32(collection["cmbZone"]);
            
            Users.ZoneName = collection["ZoneName"];
            Users.BranchId = Convert.ToInt32(collection["cmbBranch"]);
            Users.BranchName = collection["BranchName"];
            Users.CreatedBy = Convert.ToInt32(Session["UserId"]);
            Users.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            Users.CreatedDate = System.DateTime.Now;
            Users.ModifiedDateTime = System.DateTime.Now;

            UserBL userBL = new UserBL();
            return Json(userBL.SaveUser(Users), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult UpdateUsers(FormCollection collection)
        {
            Users Users = new Users();
            Users.Id = Convert.ToInt32(collection["hdId"]);
            Users.UserName = collection["UserName"];
            Users.UserPassword = collection["UserPassword"];
            if (collection["Status"] == null)
            {
                Users.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                Users.Status = 1;
            }
            Users.ZoneId = Convert.ToInt32(collection["cmbZone"]);
            Users.ZoneName = collection["ZoneName"];
            Users.CreatedBy = Convert.ToInt32(Session["UserId"]);
            Users.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            Users.BranchId = Convert.ToInt32(collection["cmbBranch"]);
            Users.BranchName = collection["BranchName"];
            Users.CreatedDate = System.DateTime.Now;
            Users.ModifiedDateTime = System.DateTime.Now;

            UserBL userBL = new UserBL();
            return Json(userBL.UpdateUsers(Users), JsonRequestBehavior.AllowGet);
        }
    }
}