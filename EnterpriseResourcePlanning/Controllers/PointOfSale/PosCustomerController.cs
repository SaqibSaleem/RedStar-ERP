using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SecurityBO;
using SecurityBL;
using System.Data;
using PointOfSaleBO;
using PointOfSaleBL;

namespace EnterpriseResourcePlanning.Controllers.PointOfSale
{
    public class PosCustomerController : Controller
    {
        // GET: PosCustomer
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User/Login");
            }
            HttpCookie cookie = new HttpCookie("StoredURLFromLastSession");
            cookie["LastVisited"] = "PosCustomer";
            cookie.Expires = DateTime.Now.AddDays(1);
            Response.Cookies.Add(cookie);
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10145;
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
        public ActionResult LoadPosCustomer()
        {
            PosCustomerBL objPosCustomerBL = new PosCustomerBL();
            return Json(objPosCustomerBL.GetAllPosCustomer(), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult SavePosCustomer(FormCollection collection)
        {
            PosCustomerBO objPosCustomerBO = new PosCustomerBO();
            objPosCustomerBO.Code = collection["Code"];
            objPosCustomerBO.Name = collection["Name"];
            objPosCustomerBO.Address = collection["Address"];
            if (collection["Status"] == null)
            {
                objPosCustomerBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                objPosCustomerBO.Status = 1;
            }
            objPosCustomerBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            
            objPosCustomerBO.CreatedDate = System.DateTime.Now;
            
            PosCustomerBL objPosCustomerBL = new PosCustomerBL();
            return Json(objPosCustomerBL.SavePosCustomer(objPosCustomerBO), JsonRequestBehavior.AllowGet);
        }
        public JsonResult DeletePosCustomer(string id)
        {
            PosCustomerBO objPosCustomerBO = new PosCustomerBO();
            objPosCustomerBO.Id = Convert.ToInt32(id);

            PosCustomerBL objPosCustomerBL = new PosCustomerBL();
            return Json(objPosCustomerBL.DeletePosCustomer(objPosCustomerBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public JsonResult LoadPosCustomerById(string id)
        {
            PosCustomerBO objPosCustomerBO = new PosCustomerBO();
            objPosCustomerBO.Id = Convert.ToInt32(id);
            PosCustomerBL objPosCustomerBL = new PosCustomerBL();
            return Json(objPosCustomerBL.GetPosCustomerById(objPosCustomerBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public JsonResult UpdatePosCustomer(FormCollection collection)
        {
            PosCustomerBO objPosCustomerBO = new PosCustomerBO();
            objPosCustomerBO.Id = Convert.ToInt32(collection["hdId"]);
            objPosCustomerBO.Code = collection["Code"];
            objPosCustomerBO.Name = collection["Name"];
            objPosCustomerBO.Address = collection["Address"];
            if (collection["Status"] == null)
            {
                objPosCustomerBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                objPosCustomerBO.Status = 1;
            }
            
            objPosCustomerBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            
            objPosCustomerBO.ModifiedDate = System.DateTime.Now;

            PosCustomerBL objPosCustomerBL = new PosCustomerBL();
            return Json(objPosCustomerBL.UpdatePosCustomer(objPosCustomerBO), JsonRequestBehavior.AllowGet);
        }
    }
}