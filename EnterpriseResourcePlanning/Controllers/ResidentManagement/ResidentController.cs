using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SecurityBO;
using SecurityBL;
using System.Data;
using ResidentbBO;
using ResidentsBL;
using System.IO;

namespace EnterpriseResourcePlanning.Controllers.ResidentManagement
{
    public class ResidentController : Controller
    {
        // GET: Resident
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            HttpCookie cookie = new HttpCookie("StoredURLFromLastSession");
            cookie["LastVisited"] = "Resident";
            cookie.Expires = DateTime.Now.AddDays(1);
            Response.Cookies.Add(cookie);
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10054;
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
            ResidentPropertyTypeBL objResidentPropertyTypeBL = new ResidentPropertyTypeBL();
            DataTable dtResidentPropertyType = objResidentPropertyTypeBL.LoadActiveResidentPropertyType();
            ViewData["ResidentPropertyType"] = dtResidentPropertyType;
            return View();
        }
        [HttpGet]
        public ActionResult AddNewResident()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10054;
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
            ResidentPropertyTypeBL objResidentPropertyTypeBL = new ResidentPropertyTypeBL();
            DataTable dtResidentPropertyType = objResidentPropertyTypeBL.LoadActiveResidentPropertyType();
            ViewData["ResidentPropertyType"] = dtResidentPropertyType;
            return View();
        }
        public ActionResult LoadResident()
        {
            ResidentBL residentBL = new ResidentBL();
            return Json(residentBL.LoadResidentList(), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult LoadResidentById(string id)
        {
            ResidentBO residentBO = new ResidentBO();
            residentBO.Id = Convert.ToInt32(id);
            ResidentBL residentBL = new ResidentBL();
            return Json(residentBL.LoadResidentById(residentBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult DeleteResident(string id)
        {
            ResidentBO residentBO = new ResidentBO();
            residentBO.Id = Convert.ToInt32(id);
            ResidentBL residentBL = new ResidentBL();
            return Json(residentBL.DeleteResident(residentBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult SaveResident(FormCollection collection)
        {
            ResidentBO objResidentBO = new ResidentBO();
            objResidentBO.ResidentNo = collection["ResidentNo"];
            objResidentBO.Description = "N/A";
            objResidentBO.ResidentPropertyTypeId = Convert.ToInt32(collection["ResidentPropertyTypeId"]);
            objResidentBO.ResidentPropertyTypeName = collection["ResidentPropertyTypeName"];
            if (collection["Status"] == null)
            {
                objResidentBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                objResidentBO.Status = 1;
            }
            objResidentBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            objResidentBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            objResidentBO.CreatedDate = System.DateTime.Now;
            objResidentBO.ModifiedDate = System.DateTime.Now;
            HttpFileCollectionBase files = Request.Files;
            if (files.Count > 0)
            {
                HttpPostedFileBase file = files[0];
                if (file.ContentLength > 0)
                {
                    string fname;
                    fname = file.FileName;
                    fname = Path.Combine(Server.MapPath("~/ResidentDocuments/"), fname);
                    var baseUrl = string.Format("{0}://{1}{2}", Request.Url.Scheme, Request.Url.Authority, Url.Content("~"));
                    file.SaveAs(fname);
                    objResidentBO.Documents = baseUrl + "ResidentDocuments/" + file.FileName;
                }
                else
                {
                    objResidentBO.Documents = "NoUpdate";
                }
                HttpPostedFileBase fileDocTow = files[1];
                if (fileDocTow.ContentLength > 0)
                {
                    string fnameDocTwo;
                    fnameDocTwo = fileDocTow.FileName;
                    fnameDocTwo = Path.Combine(Server.MapPath("~/ResidentDocuments/"), fnameDocTwo);
                    var baseUrl = string.Format("{0}://{1}{2}", Request.Url.Scheme, Request.Url.Authority, Url.Content("~"));
                    fileDocTow.SaveAs(fnameDocTwo);
                    objResidentBO.DocumentsTwo = baseUrl + "ResidentDocuments/" + fileDocTow.FileName;
                }
                else
                {
                    objResidentBO.DocumentsTwo = "NoUpdate";
                }
            }
            else
            {
                objResidentBO.Documents = "NoUpdate";
            }
            objResidentBO.FirstName = collection["FirstName"];
            objResidentBO.MiddleName = "N/A";
            objResidentBO.LastName = "N/A";
            objResidentBO.CNIC = collection["CNIC"];
            if (collection["ExpiryDate"] == "")
            {
                string sDate = "1900-01-01";
                objResidentBO.ExpiryDate = Convert.ToDateTime(sDate);
            }
            else
            {
                objResidentBO.ExpiryDate = Convert.ToDateTime(collection["ExpiryDate"]);
            }
            objResidentBO.BlockNo = collection["BlockNo"];
            objResidentBO.CellNo= collection["ContactNo"];
            objResidentBO.EmailAddress= collection["EmailAddress"];
            ResidentBL objResidentBL = new ResidentBL();
            DataTable dt = objResidentBL.SaveResident(objResidentBO);
            if (dt.Rows.Count > 0)
            {
                
            }
            return RedirectToAction("Index", "Resident");
        }
        [HttpPost]
        public ActionResult UpdateResident(FormCollection collection)
        {
            ResidentBO objResidentBO = new ResidentBO();
            objResidentBO.Id = Convert.ToInt32(collection["hdId"].Replace(",", ""));
            objResidentBO.ResidentNo = collection["ResidentNo"];
            objResidentBO.Description = "N/A";
            objResidentBO.ResidentPropertyTypeId = Convert.ToInt32(collection["ResidentPropertyTypeId"]);
            objResidentBO.ResidentPropertyTypeName = collection["ResidentPropertyTypeName"];
            if (collection["cmbResStatus"] == null)
            {
                objResidentBO.Status = 0;
            }
            else
            {
                objResidentBO.Status = Convert.ToInt32(collection["cmbResStatus"].ToString());
            }

            objResidentBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            objResidentBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            objResidentBO.CreatedDate = System.DateTime.Now;
            objResidentBO.ModifiedDate = System.DateTime.Now;
            HttpFileCollectionBase files = Request.Files;
            if (files.Count > 0)
            {
                HttpPostedFileBase file = files[0];
                if (file.ContentLength > 0)
                {
                    string fname;
                    fname = file.FileName;
                    fname = Path.Combine(Server.MapPath("~/ResidentDocuments/"), fname);
                    var baseUrl = string.Format("{0}://{1}{2}", Request.Url.Scheme, Request.Url.Authority, Url.Content("~"));
                    file.SaveAs(fname);
                    objResidentBO.Documents = baseUrl + "ResidentDocuments/" + file.FileName;
                }
                else
                {
                    objResidentBO.Documents = "NoUpdate";
                }
                HttpPostedFileBase fileDocTow = files[1];
                if (fileDocTow.ContentLength > 0)
                {
                    string fnameDocTwo;
                    fnameDocTwo = fileDocTow.FileName;
                    fnameDocTwo = Path.Combine(Server.MapPath("~/ResidentDocuments/"), fnameDocTwo);
                    var baseUrl = string.Format("{0}://{1}{2}", Request.Url.Scheme, Request.Url.Authority, Url.Content("~"));
                    fileDocTow.SaveAs(fnameDocTwo);
                    objResidentBO.DocumentsTwo = baseUrl + "ResidentDocuments/" + fileDocTow.FileName;
                }
                else
                {
                    objResidentBO.DocumentsTwo = "NoUpdate";
                }
            }
            else
            {
                objResidentBO.Documents = "NoUpdate";
            }
            objResidentBO.FirstName = collection["FirstName"];
            objResidentBO.MiddleName = "N/A";
            objResidentBO.LastName = "N/A";
            objResidentBO.CNIC = collection["CNIC"];
            if (collection["ExpiryDate"] == "")
            {
                string sDate = "1900-01-01";
                objResidentBO.ExpiryDate = Convert.ToDateTime(sDate);
            }
            else
            {
                objResidentBO.ExpiryDate = Convert.ToDateTime(collection["ExpiryDate"]);
            }
            objResidentBO.BlockNo = collection["BlockNo"];
            objResidentBO.CellNo = collection["ContactNo"];
            objResidentBO.EmailAddress = collection["EmailAddress"];

            ResidentBL objResidentBL = new ResidentBL();
            DataTable dt = objResidentBL.UpdateResident(objResidentBO);
            if (dt.Rows.Count > 0)
            {

            }
            return RedirectToAction("Index", "Resident");

          //  return Json(objResidentBL.UpdateResident(objResidentBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult CheckResidentEmailCNICMobileNo(FormCollection collection)
        {
            ResidentBO residentBO = new ResidentBO();
            residentBO.EmailAddress = collection["EmailAddress"];
            ResidentBL objResidentBL = new ResidentBL();
            residentBO.Status = Convert.ToInt32(collection["Status"]);
            return Json(objResidentBL.CheckResidentEmailCNICMobileNo(residentBO, residentBO.EmailAddress), JsonRequestBehavior.AllowGet);
           

        }
        [HttpPost]
        public ActionResult CheckResidentHouseNo(FormCollection collection)
        {
            ResidentBO residentBO = new ResidentBO();
            residentBO.ResidentNo = collection["HouseNo"];
            residentBO.BlockNo= collection["BlockNo"];
            residentBO.Status = Convert.ToInt32(collection["Status"]);
            ResidentBL objResidentBL = new ResidentBL();
            return Json(objResidentBL.CheckResidentBlockHouse(residentBO), JsonRequestBehavior.AllowGet);


        }
        [HttpGet]
        public ActionResult EditResident(string id)
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10054;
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
            ResidentPropertyTypeBL objResidentPropertyTypeBL = new ResidentPropertyTypeBL();
            ResidentBL objResidentBL=new ResidentBL();
            ResidentBO objResidentBO = new ResidentBO();
            objResidentBO.Id = Convert.ToInt32(id);
            DataTable dtResidentPropertyType = objResidentPropertyTypeBL.LoadActiveResidentPropertyType();
            ViewData["ResidentPropertyType"] = dtResidentPropertyType;
            DataTable dtResident = objResidentBL.LoadResidentDataTableById(objResidentBO);
            ViewData["ResidentProperty"] = dtResident;
            return View();
        }

    }
}