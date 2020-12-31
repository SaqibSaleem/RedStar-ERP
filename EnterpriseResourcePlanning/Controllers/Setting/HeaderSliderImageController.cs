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
    public class HeaderSliderImageController : Controller
    {
        // GET: HeaderSliderImage
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10087;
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
        public ActionResult LoadHeaderSliderImage()
        {
            HeaderSliderImageBL HeaderSliderImageBL = new HeaderSliderImageBL();
            return Json(HeaderSliderImageBL.LoadHeaderSliderImage(), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult LoadHeaderSliderImageById(string id)
        {
            HeaderSliderImageBO HeaderSliderImageBO = new HeaderSliderImageBO();
            HeaderSliderImageBO.Id = Convert.ToInt32(id);
            HeaderSliderImageBL HeaderSliderImageBL = new HeaderSliderImageBL();
            return Json(HeaderSliderImageBL.LoadHeaderSliderImageById(HeaderSliderImageBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult DeleteHeaderSliderImage(string id)
        {
            HeaderSliderImageBO HeaderSliderImageBO = new HeaderSliderImageBO();
            HeaderSliderImageBO.Id = Convert.ToInt32(id);
            HeaderSliderImageBL HeaderSliderImageBL = new HeaderSliderImageBL();
            return Json(HeaderSliderImageBL.DeleteHeaderSliderImage(HeaderSliderImageBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult SaveHeaderSliderImage(FormCollection collection)
        {
            HeaderSliderImageBO HeaderSliderImageBO = new HeaderSliderImageBO();
            HeaderSliderImageBO.Name = collection["Name"];
            HttpFileCollectionBase files = Request.Files;
            if (files.Count > 0)
            {
                HttpPostedFileBase file = files[0];
                string fname;
                fname = file.FileName;
                if (fname != "")
                {
                    fname = Path.Combine(Server.MapPath("~/HeaderSliderPic/"), fname);
                    var baseUrl = string.Format("{0}://{1}{2}", Request.Url.Scheme, Request.Url.Authority, Url.Content("~"));
                    file.SaveAs(fname);
                    HeaderSliderImageBO.ImagePath = baseUrl + "HeaderSliderPic/" + file.FileName;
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

            HeaderSliderImageBL HeaderSliderImageBL = new HeaderSliderImageBL();
            return Json(HeaderSliderImageBL.SaveHeaderSliderImage(HeaderSliderImageBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult UpdateHeaderSliderImage(FormCollection collection)
        {
            HeaderSliderImageBO HeaderSliderImageBO = new HeaderSliderImageBO();
            HeaderSliderImageBO.Id = Convert.ToInt32(collection["hdId"]);
            HeaderSliderImageBO.Name = collection["Name"];
            HttpFileCollectionBase files = Request.Files;
            if (files.Count > 0)
            {
                HttpPostedFileBase file = files[0];
                string fname;
                fname = file.FileName;
                if (fname != "")
                {
                    fname = Path.Combine(Server.MapPath("~/HeaderSliderPic/"), fname);
                    var baseUrl = string.Format("{0}://{1}{2}", Request.Url.Scheme, Request.Url.Authority, Url.Content("~"));
                    file.SaveAs(fname);
                    HeaderSliderImageBO.ImagePath = baseUrl + "HeaderSliderPic/" + file.FileName;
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

            HeaderSliderImageBL HeaderSliderImageBL = new HeaderSliderImageBL();
            return Json(HeaderSliderImageBL.UpdateHeaderSliderImage(HeaderSliderImageBO), JsonRequestBehavior.AllowGet);
        }

    }
}