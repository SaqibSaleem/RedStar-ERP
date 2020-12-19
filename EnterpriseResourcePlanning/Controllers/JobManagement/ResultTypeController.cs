using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SecurityBO;
using SecurityBL;
using System.Data;
using JobBL;
using JobBO;
namespace EnterpriseResourcePlanning.Controllers.JobManagement
{
    public class ResultTypeController : Controller
    {
        // GET: ResultType
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10060;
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
        public ActionResult LoadResultType()
        {
            ResultTypeBL resultTypeBL = new ResultTypeBL();
            return Json(resultTypeBL.LoadResultType(), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult LoadResultTypeById(string id)
        {
            ResultTypeBO resultTypeBO = new ResultTypeBO();
            resultTypeBO.Id = Convert.ToInt32(id);
            ResultTypeBL resultTypeBL = new ResultTypeBL();
            return Json(resultTypeBL.LoadResultTypeById(resultTypeBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult DeleteResultType(string id)
        {
            ResultTypeBO resultTypeBO = new ResultTypeBO();
            resultTypeBO.Id = Convert.ToInt32(id);
            ResultTypeBL resultTypeBL = new ResultTypeBL();
            return Json(resultTypeBL.DeleteResultType(resultTypeBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult SaveResultType(FormCollection collection)
        {
            ResultTypeBO ResultTypeBO = new ResultTypeBO();
            ResultTypeBO.Name = collection["Name"];
            ResultTypeBO.Description = collection["Description"];
            if (collection["Status"] == null)
            {
                ResultTypeBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                ResultTypeBO.Status = 1;
            }
            ResultTypeBO.CreatedDate = System.DateTime.Now;
            ResultTypeBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            ResultTypeBL ResultTypeBL = new ResultTypeBL();
            return Json(ResultTypeBL.SaveResultType(ResultTypeBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult UpdateResultType(FormCollection collection)
        {
            ResultTypeBO ResultTypeBO = new ResultTypeBO();
            ResultTypeBO.Id = Convert.ToInt32(collection["hdId"]);
            ResultTypeBO.Name = collection["Name"];
            ResultTypeBO.Description = collection["Description"];
            if (collection["Status"] == null)
            {
                ResultTypeBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                ResultTypeBO.Status = 1;
            }
            ResultTypeBO.ModifiedDate = System.DateTime.Now;
            ResultTypeBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            ResultTypeBL ResultTypeBL = new ResultTypeBL();
            return Json(ResultTypeBL.UpdateResultType(ResultTypeBO), JsonRequestBehavior.AllowGet);
        }

    }
}