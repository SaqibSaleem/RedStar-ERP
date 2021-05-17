using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SecurityBO;
using SecurityBL;
using System.Data;
using GeneralSettingBO;
using GeneralSettingBL;
using System.IO;

namespace EnterpriseResourcePlanning.Controllers.Setting
{
    public class ECommHeaderSliderImageController : Controller
    {
        // GET: ECommHeaderSliderImage
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10107;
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
        public ActionResult LoadECommSliderImage()
        {
            ECommHeaderSliderImageBL ECommHeaderSliderImageBL = new ECommHeaderSliderImageBL();
            return Json(ECommHeaderSliderImageBL.LoadECommHeaderSliderImage(), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult LoadECommSliderImageById(string id)
        {
            HeaderSliderImageBO HeaderSliderImageBO = new HeaderSliderImageBO();
            HeaderSliderImageBO.Id = Convert.ToInt32(id);
            ECommHeaderSliderImageBL ECommHeaderSliderImageBL = new ECommHeaderSliderImageBL();
            return Json(ECommHeaderSliderImageBL.LoadECommHeaderSliderImageById(HeaderSliderImageBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult DeleteECommSliderImage(string id)
        {
            HeaderSliderImageBO HeaderSliderImageBO = new HeaderSliderImageBO();
            HeaderSliderImageBO.Id = Convert.ToInt32(id);
            ECommHeaderSliderImageBL ECommHeaderSliderImageBL = new ECommHeaderSliderImageBL();
            return Json(ECommHeaderSliderImageBL.DeleteECommHeaderSliderImage(HeaderSliderImageBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult SaveECommSliderImage(FormCollection collection)
        {
            HeaderSliderImageBO HeaderSliderImageBO = new HeaderSliderImageBO();
            HeaderSliderImageBO.Name = collection["Name"];
            HeaderSliderImageBO.TextOne = collection["TextOne"];
            HeaderSliderImageBO.TextTwo = collection["TextTwo"];
            HeaderSliderImageBO.TextThree = collection["TextThree"];
            HeaderSliderImageBO.Color1 = collection["Color1"];
            HeaderSliderImageBO.Color2 = collection["Color2"];
            HeaderSliderImageBO.Color3 = collection["Color3"];
            HttpFileCollectionBase files = Request.Files;
            if (files.Count > 0)
            {
                HttpPostedFileBase file = files[0];
                string fname;
                fname = file.FileName;
                if (fname != "")
                {
                    fname = Path.Combine(Server.MapPath("~/ECommHeaderSliderPic/"), fname);
                    var baseUrl = string.Format("{0}://{1}{2}", Request.Url.Scheme, Request.Url.Authority, Url.Content("~"));
                    file.SaveAs(fname);
                    HeaderSliderImageBO.ImagePath = baseUrl + "ECommHeaderSliderPic/" + file.FileName;
                }
                else
                {
                    HeaderSliderImageBO.ImagePath = "NoUpdate";
                }
            }
            else
            {
                HeaderSliderImageBO.ImagePath = "NoUpdate";
            }
            HeaderSliderImageBO.Title = collection["Title"];
            if (collection["Status"] == null)
            {
                HeaderSliderImageBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                HeaderSliderImageBO.Status = 1;
            }
            HeaderSliderImageBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            HeaderSliderImageBO.CreatedDate = System.DateTime.Now;

            ECommHeaderSliderImageBL ECommHeaderSliderImageBL = new ECommHeaderSliderImageBL();
            return Json(ECommHeaderSliderImageBL.SaveECommHeaderSliderImage(HeaderSliderImageBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult UpdateECommSliderImage(FormCollection collection)
        {
            HeaderSliderImageBO HeaderSliderImageBO = new HeaderSliderImageBO();
            HeaderSliderImageBO.Id = Convert.ToInt32(collection["hdId"]);
            HeaderSliderImageBO.Name = collection["Name"];
            HeaderSliderImageBO.TextOne = collection["TextOne"];
            HeaderSliderImageBO.TextTwo = collection["TextTwo"];
            HeaderSliderImageBO.TextThree = collection["TextThree"];
            HeaderSliderImageBO.Color1 = collection["Color1"];
            HeaderSliderImageBO.Color2 = collection["Color2"];
            HeaderSliderImageBO.Color3 = collection["Color3"];
            HttpFileCollectionBase files = Request.Files;
            if (files.Count > 0)
            {
                HttpPostedFileBase file = files[0];
                string fname;
                fname = file.FileName;
                if (fname != "")
                {
                    fname = Path.Combine(Server.MapPath("~/ECommHeaderSliderPic/"), fname);
                    var baseUrl = string.Format("{0}://{1}{2}", Request.Url.Scheme, Request.Url.Authority, Url.Content("~"));
                    file.SaveAs(fname);
                    HeaderSliderImageBO.ImagePath = baseUrl + "ECommHeaderSliderPic/" + file.FileName;
                }
                else
                {
                    HeaderSliderImageBO.ImagePath = "NoUpdate";
                }
            }
            else
            {
                HeaderSliderImageBO.ImagePath = "NoUpdate";
            }
            HeaderSliderImageBO.Title = collection["Title"];
            if (collection["Status"] == null)
            {
                HeaderSliderImageBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                HeaderSliderImageBO.Status = 1;
            }
            HeaderSliderImageBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            HeaderSliderImageBO.ModifiedDate = System.DateTime.Now;

            ECommHeaderSliderImageBL ECommHeaderSliderImageBL = new ECommHeaderSliderImageBL();
            return Json(ECommHeaderSliderImageBL.UpdateECommHeaderSliderImage(HeaderSliderImageBO), JsonRequestBehavior.AllowGet);
        }
    }
}