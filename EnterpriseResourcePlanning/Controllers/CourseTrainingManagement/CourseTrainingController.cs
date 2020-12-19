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

namespace EnterpriseResourcePlanning.Controllers.CourseTrainingManagement
{
    public class CourseTrainingController : Controller
    {
        // GET: CourseTraining
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User/Login");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 2;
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
            DataTable dtGroup = objGroupBL.LoadActiveGroup();
          
            return View();
        }

        public JsonResult LoadData()
        {
            TrainingCourseBL objTrainingCoursetBL = new TrainingCourseBL();
            return Json(objTrainingCoursetBL.Load_Training_Course(), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public JsonResult SaveTrainingCourse(FormCollection collection)
        {
            TrainingCourseBO trainingCourseBO = new TrainingCourseBO();
            trainingCourseBO.EmployeeId = Convert.ToInt32(Session["UserId"]);
            trainingCourseBO.CourseId = Convert.ToInt32(collection["Code"]);
            trainingCourseBO.FromDate = Convert.ToDateTime(collection["txtFromdate"]);
            trainingCourseBO.ToDate = Convert.ToDateTime(collection["txtTodate"]);
            trainingCourseBO.Remarks = collection["Remarks"];
            if (collection["Status"] == null)
            {
                trainingCourseBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                trainingCourseBO.Status = 1;
            }
            trainingCourseBO.CreatedDate = System.DateTime.Now;
            TrainingCourseBL trainingCourseBL = new TrainingCourseBL();
            return Json(trainingCourseBL.Save_Training_Course(trainingCourseBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public JsonResult EditTrainingCourse(string id)
        {
            TrainingCourseBO objTrainingCourseBo = new TrainingCourseBO();
            objTrainingCourseBo.Id = Convert.ToInt32(id);
            TrainingCourseBL objTrainingCourseBL = new TrainingCourseBL();
            return Json(objTrainingCourseBL.LoadTrainingCourseById(objTrainingCourseBo), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public JsonResult UpdateTrainingCourse(FormCollection collection)
        {
            TrainingCourseBO objTrainingCourse = new TrainingCourseBO();
            objTrainingCourse.Id = Convert.ToInt32(collection["hdId"]);
            objTrainingCourse.EmployeeId = Convert.ToInt32(Session["UserId"]);
            objTrainingCourse.CourseId = Convert.ToInt32(collection["Code"]);
            objTrainingCourse.FromDate = Convert.ToDateTime(collection["txtFromdate"]);
            objTrainingCourse.ToDate = Convert.ToDateTime(collection["txtTodate"]);
            objTrainingCourse.Remarks = collection["Remarks"];
            if (collection["Status"] == null)
            {
                objTrainingCourse.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                objTrainingCourse.Status = 1;
            }
            objTrainingCourse.CreatedDate = System.DateTime.Now;
            TrainingCourseBL objTrainingCourseBL = new TrainingCourseBL();
            return Json(objTrainingCourseBL.UpdateTrainingCourse(objTrainingCourse), JsonRequestBehavior.AllowGet);

        }
        [HttpGet]
        public JsonResult DeleteTrainingCourse(string id)
        {
            TrainingCourseBO objTrainingCourseBO = new TrainingCourseBO();
            objTrainingCourseBO.Id = Convert.ToInt32(id);

            TrainingCourseBL objTrainingCourseBL = new TrainingCourseBL();
            return Json(objTrainingCourseBL.DeleteTrainingCourse(objTrainingCourseBO), JsonRequestBehavior.AllowGet);

        }




    }
}