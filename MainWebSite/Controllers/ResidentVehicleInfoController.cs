using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ResidentbBO;
using ResidentsBL;
namespace MainWebSite.Controllers
{
    public class ResidentVehicleInfoController : Controller
    {
        // GET: ResidentVehicleInfo
        public ActionResult Index()
        {
            if (Session["ResidentId"] == null)
            {
                return RedirectToAction("Login", "Home");
            }
            // Get Resident Vehicle LookUp
            ResidentVehicleInfoBL residentVehicleInfoBL = new ResidentVehicleInfoBL();
            System.Data.DataSet dtResidentVehicleInfo = residentVehicleInfoBL.LoadResidentVehicleInfoLookup();
            ViewData["ResidentVehicleInfo"] = dtResidentVehicleInfo;
            return View();
        }
        public ActionResult LoadResidentVehicleInfo()
        {
            ResidentVehicleInfoBL ResidentVehicleInfoBL = new ResidentVehicleInfoBL();
            return Json(ResidentVehicleInfoBL.LoadResidentVehicleInfo(), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult LoadResidentVehicleInfoById(string id)
        {
            ResidentVehicleInfoBO ResidentVehicleInfoBO = new ResidentVehicleInfoBO();
            ResidentVehicleInfoBO.Id = Convert.ToInt32(id);
            ResidentVehicleInfoBL ResidentVehicleInfoBL = new ResidentVehicleInfoBL();
            return Json(ResidentVehicleInfoBL.LoadResidentVehicleInfoById(ResidentVehicleInfoBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult DeleteResidentVehicleInfo(string id)
        {
            ResidentVehicleInfoBO ResidentVehicleInfoBO = new ResidentVehicleInfoBO();
            ResidentVehicleInfoBO.Id = Convert.ToInt32(id);
            ResidentVehicleInfoBL ResidentVehicleInfoBL = new ResidentVehicleInfoBL();
            return Json(ResidentVehicleInfoBL.DeleteResidentVehicleInfo(ResidentVehicleInfoBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult SaveResidentVehicleInfo(FormCollection collection)
        {
            ResidentVehicleInfoBO ResidentVehicleInfoBO = new ResidentVehicleInfoBO();
            HttpFileCollectionBase files = Request.Files;
            if (files.Count > 0)
            {
                HttpPostedFileBase file = files[0];
                if (file.ContentLength > 0)
                {
                    string fname;
                    fname = file.FileName;
                    fname = Path.Combine(Server.MapPath("~/VehiclePicture/"), fname);
                    var baseUrl = string.Format("{0}://{1}{2}", Request.Url.Scheme, Request.Url.Authority, Url.Content("~"));
                    file.SaveAs(fname);
                    ResidentVehicleInfoBO.Picture = baseUrl + "VehiclePicture/" + file.FileName;
                }
                else
                {
                    ResidentVehicleInfoBO.Picture = "NoUpdate";
                }
               
            }
            else
            {
                ResidentVehicleInfoBO.Picture = "NoUpdate";
            }
            if (collection["Status"] == null)
            {
                ResidentVehicleInfoBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                ResidentVehicleInfoBO.Status = 1;
            }
            ResidentVehicleInfoBO.VehcileTypeId = Convert.ToInt32(collection["VehcileTypeId"]);
            ResidentVehicleInfoBO.VehicleTypeName = collection["VehicleTypeName"];
            ResidentVehicleInfoBO.Brand = collection["Brand"];
            ResidentVehicleInfoBO.Model = collection["Model"];
            ResidentVehicleInfoBO.Color = collection["Color"];
            ResidentVehicleInfoBO.ManufactureYear = Convert.ToDateTime("2020-11-15");
            ResidentVehicleInfoBO.VehicleNumber = collection["VehicleNumber"];
            ResidentVehicleInfoBO.ValidTill = Convert.ToDateTime("1900-01-01");
            ResidentVehicleInfoBO.DriverNo = Convert.ToInt32(collection["DriverNo"]);

            ResidentVehicleInfoBO.CreatedBy = Convert.ToInt32(Session["ResidentId"]);
            ResidentVehicleInfoBO.CreatedDate = System.DateTime.Now;
            ResidentVehicleInfoBO.ResidentId = Convert.ToInt32(Session["ResidentId"]);
            //ResidentVehicleInfoBO.ResidentNo = collection["ResidentNo"];

            ResidentVehicleInfoBL ResidentVehicleInfoBL = new ResidentVehicleInfoBL();
            DataTable dt = ResidentVehicleInfoBL.SaveResidentVehicleInfo(ResidentVehicleInfoBO);
            if (dt.Rows.Count > 0)
            {
                return RedirectToAction("MsgPage/2", "Resident");
            }
            else
            {
                return RedirectToAction("MsgPage/3", "Resident");
            }

        }
        [HttpPost]
        public ActionResult UpdateResidentVehicleInfo(FormCollection collection)
        {
            ResidentVehicleInfoBO ResidentVehicleInfoBO = new ResidentVehicleInfoBO();
            ResidentVehicleInfoBO.Id = Convert.ToInt32(collection["hdId"]);
            HttpFileCollectionBase files = Request.Files;
            if (files.Count > 0)
            {
                HttpPostedFileBase file = files[0];
                string fname;
                fname = file.FileName;
                fname = Path.Combine(Server.MapPath("~/VehiclePicture/"), fname);
                var baseUrl = string.Format("{0}://{1}{2}", Request.Url.Scheme, Request.Url.Authority, Url.Content("~"));
                file.SaveAs(fname);
                ResidentVehicleInfoBO.Picture = baseUrl + "VehiclePicture/" + file.FileName;
            }
            else
            {
                ResidentVehicleInfoBO.Picture = "NoUpdate";
            }
            if (collection["Status"] == null)
            {
                ResidentVehicleInfoBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                ResidentVehicleInfoBO.Status = 1;
            }
            ResidentVehicleInfoBO.VehcileTypeId = Convert.ToInt32(collection["VehcileTypeId"]);
            ResidentVehicleInfoBO.VehicleTypeName = collection["VehicleTypeName"];
            ResidentVehicleInfoBO.Brand = collection["Brand"];
            ResidentVehicleInfoBO.Model = collection["Model"];
            ResidentVehicleInfoBO.Color = collection["Color"];
            ResidentVehicleInfoBO.ManufactureYear = Convert.ToDateTime(collection["ManufactureYear"]);
            ResidentVehicleInfoBO.VehicleNumber = collection["VehicleNumber"];
            ResidentVehicleInfoBO.ValidTill = Convert.ToDateTime(collection["ValidTill"]);
            ResidentVehicleInfoBO.DriverNo = Convert.ToInt32(collection["DriverNo"]);
            ResidentVehicleInfoBO.ModifiedBy = Convert.ToInt32(Session["ResidentId"]);
            ResidentVehicleInfoBO.ModifiedDate = System.DateTime.Now;
            ResidentVehicleInfoBO.ResidentId = Convert.ToInt32(Session["ResidentId"]);
            //ResidentVehicleInfoBO.ResidentNo = collection["ResidentNo"];

            ResidentVehicleInfoBL ResidentVehicleInfoBL = new ResidentVehicleInfoBL();
            return Json(ResidentVehicleInfoBL.UpdateResidentVehicleInfo(ResidentVehicleInfoBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult LoadResidentVehicleInfoByResident()
        {
            ResidentVehicleInfoBO ResidentVehicleInfoBO = new ResidentVehicleInfoBO();
            ResidentVehicleInfoBO.ResidentId = Convert.ToInt32(Session["ResidentId"]);
            ResidentVehicleInfoBL ResidentVehicleInfoBL = new ResidentVehicleInfoBL();
            return Json(ResidentVehicleInfoBL.LoadResidentVehicleInfoByResident(ResidentVehicleInfoBO), JsonRequestBehavior.AllowGet);
        }
    }
}