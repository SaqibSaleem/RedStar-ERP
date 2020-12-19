using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ResidentbBO;
using ResidentsBL;
using SecurityBO;
using SecurityBL;
namespace EnterpriseResourcePlanning.Controllers.ResidentManagement
{
    public class ResidentDomesticStaffController : Controller
    {
        // GET: ResidentDomesticStaff
        public ActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public ActionResult CheckDomesticStickerNumber(FormCollection collection)
        {
            ResidentDomesticStaffBL objResidentDomesticStaffBL = new ResidentDomesticStaffBL();
            ResidentDomesticStaffBO objResidentDomesticStaffBO = new ResidentDomesticStaffBO();
            objResidentDomesticStaffBO.SecCardNo = collection["StickerNo"];
            objResidentDomesticStaffBO.Status =Convert.ToInt32(collection["Status"]);
            return Json(objResidentDomesticStaffBL.CheckStickerCNCIC(objResidentDomesticStaffBO), JsonRequestBehavior.AllowGet);
         
        }
    }
}