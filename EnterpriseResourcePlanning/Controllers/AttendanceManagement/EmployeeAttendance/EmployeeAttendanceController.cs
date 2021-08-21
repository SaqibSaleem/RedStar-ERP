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
using GeneralSettingBL;
using GeneralSettingBO;
using Stimulsoft.Report;
using Stimulsoft.Report.Dictionary;
using Stimulsoft.Report.Mvc;
using Stimulsoft.Report.Web;
namespace EnterpriseResourcePlanning.Controllers.AttendanceManagement.EmployeeAttendance
{
    public class EmployeeAttendanceController : Controller
    {
        // GET: EmployeeAttendance
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            HttpCookie cookie = new HttpCookie("StoredURLFromLastSession");
            cookie["LastVisited"] = "EmployeeAttendance";
            cookie.Expires = DateTime.Now.AddDays(1);
            Response.Cookies.Add(cookie);
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10011;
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

            EmployeeAttendanceBL objEmployeeAttendanceBL = new EmployeeAttendanceBL();
            DataSet ds = objEmployeeAttendanceBL.LoadEmployeeAttendanceLookup();
            ViewData["EmployeeAttendanceLookup"] = ds;


            return View();
        }
        public ActionResult AddNewDepartmentAttendance()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10011;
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

            EmployeeAttendanceBL objEmployeeAttendanceBL = new EmployeeAttendanceBL();
            DataSet ds = objEmployeeAttendanceBL.LoadEmployeeAttendanceLookup();
            ViewData["EmployeeAttendanceLookup"] = ds;
            return View();
        }
        [HttpGet]
        public JsonResult LoadAttendanceEmployee(string id, string GroupId, string FactoryId, string DepartmentId)
        {
            EmployeeAttendanceBO objEmployeeAttendanceBO = new EmployeeAttendanceBO();
            objEmployeeAttendanceBO.FactoryId = Convert.ToInt32(FactoryId);
            objEmployeeAttendanceBO.GroupId = Convert.ToInt32(GroupId);
            objEmployeeAttendanceBO.DepartmentId = Convert.ToInt32(DepartmentId);
            /*
               objEmployeeAttendanceBO.FactoryId = 1;
               objEmployeeAttendanceBO.GroupId= 1;
               objEmployeeAttendanceBO.DepartmentId = 2;
              */
            objEmployeeAttendanceBO.AttendanceDate = Convert.ToDateTime(id);
            EmployeeAttendanceBL objEmployeeAttendanceBL = new EmployeeAttendanceBL();
            return Json(objEmployeeAttendanceBL.LoadEmployeeWithJobHistiryAttShift(objEmployeeAttendanceBO), JsonRequestBehavior.AllowGet);

        }
        [HttpPost]
        public ActionResult SaveAttendance(FormCollection collection)
        {
            EmployeeAttendanceBO objEmployeeAttendanceBO = new EmployeeAttendanceBO();
            DataTable dtEmployeeAttendance = new DataTable();
            dtEmployeeAttendance.Columns.Add("EmployeeId", typeof(int));
            dtEmployeeAttendance.Columns.Add("ControlNo", typeof(string));
            dtEmployeeAttendance.Columns.Add("FullName", typeof(string));

            dtEmployeeAttendance.Columns.Add("FactoryId", typeof(int));
            dtEmployeeAttendance.Columns.Add("FactoryName", typeof(string));

            dtEmployeeAttendance.Columns.Add("GroupId", typeof(int));
            dtEmployeeAttendance.Columns.Add("GroupName", typeof(string));

            dtEmployeeAttendance.Columns.Add("DepartmentId", typeof(int));
            dtEmployeeAttendance.Columns.Add("DepartmentName", typeof(string));

            dtEmployeeAttendance.Columns.Add("CheckInTime", typeof(DateTime));
            dtEmployeeAttendance.Columns.Add("CheckOutTime", typeof(DateTime));
            dtEmployeeAttendance.Columns.Add("AttendanceDate", typeof(DateTime));
            dtEmployeeAttendance.Columns.Add("AttendanceStatus", typeof(string));
            dtEmployeeAttendance.Columns.Add("Remarks", typeof(string));
            dtEmployeeAttendance.Columns.Add("ShiftId", typeof(int));
            dtEmployeeAttendance.Columns.Add("ShiftCode", typeof(string));
            dtEmployeeAttendance.Columns.Add("ShiftName", typeof(string));

            dtEmployeeAttendance.Columns.Add("ShiftStartTime", typeof(DateTime));
            dtEmployeeAttendance.Columns.Add("ShiftEndTime", typeof(DateTime));

            objEmployeeAttendanceBO.FactoryId = Convert.ToInt32(collection["cmbFactory"]);
            objEmployeeAttendanceBO.FactoryName = collection["txtFactory"];

            objEmployeeAttendanceBO.GroupId = Convert.ToInt32(collection["cmbGroup"]);
            objEmployeeAttendanceBO.GroupName = collection["txtGroup"];

            objEmployeeAttendanceBO.DepartmentId = Convert.ToInt32(collection["cmbDepartment"]);
            objEmployeeAttendanceBO.DepartmentName = collection["txtDepartment"];

            objEmployeeAttendanceBO.AttendanceDate = Convert.ToDateTime(collection["txtAttendanceDate"]);

            string[] arrEmployeeId = collection["txtEmpId[]"].Split(',');
            string[] arrEmployeeControlNo = collection["txtEmpControlNo[]"].Split(',');
            string[] arrEmployeeName = collection["txtEmpName[]"].Split(',');
            string[] arrChckIn = collection["txtCheckIn[]"].Split(',');
            string[] arrChckOut = collection["txtCheckOut[]"].Split(',');
            string[] arrShiftId = collection["txtShiftId[]"].Split(',');
            string[] arrShiftCode = collection["txtShiftCode[]"].Split(',');
            string[] arrShiftName = collection["txtShiftName[]"].Split(',');
            string[] arrRemarks = collection["txtRemarks[]"].Split(',');
            string[] arrAttendanceStatus = collection["cmbAttendanceStatus[]"].Split(',');
            for (int i = 0; i < arrEmployeeId.Length; i++)
            {
                dtEmployeeAttendance.Rows.Add(arrEmployeeId[i],
                    arrEmployeeControlNo[i],
                    arrEmployeeName[i],
                    objEmployeeAttendanceBO.FactoryId,
                    objEmployeeAttendanceBO.FactoryName,
                    objEmployeeAttendanceBO.GroupId,
                    objEmployeeAttendanceBO.GroupName,
                    objEmployeeAttendanceBO.DepartmentId,
                    objEmployeeAttendanceBO.DepartmentName,
                  Convert.ToDateTime(arrChckIn[i]),
                   Convert.ToDateTime(arrChckOut[i]),
                   objEmployeeAttendanceBO.AttendanceDate,
                   arrAttendanceStatus[i],
                   arrRemarks[i],
                   Convert.ToInt32(arrShiftId[i]),
                   arrShiftCode[i],
                   arrShiftName[i],
                     Convert.ToDateTime(arrChckIn[i]),
                   Convert.ToDateTime(arrChckOut[i])
                    );
            }

            objEmployeeAttendanceBO.Status = 1;
            objEmployeeAttendanceBO.CreatedBy = Convert.ToInt32(Session["UserId"]); ;
            objEmployeeAttendanceBO.CreatedDate = System.DateTime.Now;
            objEmployeeAttendanceBO.ModifedBy = Convert.ToInt32(Session["UserId"]); ;
            objEmployeeAttendanceBO.ModifedDate = System.DateTime.Now;
            EmployeeAttendanceBL objEmployeeAttendanceBL = new EmployeeAttendanceBL();
            objEmployeeAttendanceBL.SaveEmployeeAttendance(objEmployeeAttendanceBO, dtEmployeeAttendance);
            //if (Status == 1)
            //{
            return RedirectToAction("Index", "EmployeeAttendance");//View("~/Employee");
                                                                   //}

            // return View();
        }
        public ActionResult AddNewAttendance()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10040;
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
            EmployeeAttendanceBL objEmployeeAttendanceBL = new EmployeeAttendanceBL();
            EmployeeLeaveApplicationBL objEmployeeLeaveApplicationBL = new EmployeeLeaveApplicationBL();
            DataSet dsLeaveApplicationLookup = objEmployeeAttendanceBL.LoadSignleEmployeeAttendanceLookup();


            ViewData["LeaveApplicationLookup"] = dsLeaveApplicationLookup;
            return View();
        }
        public ActionResult SaveSingleEmployeeAttendance(FormCollection collection)
        {
            string[] arrCounter = collection["txtCounter[]"].Split(',');
            string[] arrAttendanceDate = collection["txtAttendanceDate[]"].Split(',');
            string[] arrEmployeeIds = collection["txtControlNo[]"].Split(',');
            string[] arrEmpCheckIns = collection["txtStartTimeEmp[]"].Split(',');
            string[] arrEmpCheckOuts = collection["txtEndTimeEmp[]"].Split(',');
            string[] arrEmpShiftIds = collection["cmbShiftEmpNew[]"].Split(',');
            string[] arrYearNo = collection["txtYearNo[]"].Split(',');
            string[] arrMonthNo = collection["txtMonthNo[]"].Split(',');
           // string[] arrOvertime = collection["chkOverTime[]"].Split(',');
            DataTable dtEmployeeAttendance = new DataTable();
            dtEmployeeAttendance.Columns.Add("AttendanceDate", typeof(DateTime));
            dtEmployeeAttendance.Columns.Add("EmployeeId", typeof(int));
            dtEmployeeAttendance.Columns.Add("CheckIn", typeof(DateTime));
            dtEmployeeAttendance.Columns.Add("CheckOut", typeof(DateTime));
            dtEmployeeAttendance.Columns.Add("ShiftId", typeof(int));
            dtEmployeeAttendance.Columns.Add("YearNo", typeof(int));
            dtEmployeeAttendance.Columns.Add("MonthNo", typeof(int));
            dtEmployeeAttendance.Columns.Add("OverTime", typeof(int));
            int iNewCounter = 1;
            for (int i = 0; i < arrEmployeeIds.Length; i++)
            {
                int iOverTime = 0;
                string sName = "chkOverTime" + iNewCounter.ToString();//collection["chkOverTime2"]
                    //collection[sName]
                if (collection[sName] == null)
                {
                    iOverTime = 0;
                }
                else
                {
                    iOverTime = 1;
                }
                iNewCounter++;
                dtEmployeeAttendance.Rows.Add(
                    Convert.ToDateTime(arrAttendanceDate[i].ToString()),
                    Convert.ToInt32(arrEmployeeIds[i].ToString()),
                    Convert.ToDateTime(arrEmpCheckIns[i].ToString()),
                    Convert.ToDateTime(arrEmpCheckOuts[i].ToString()),
                     Convert.ToInt32(arrEmpShiftIds[i].ToString()),
                     Convert.ToInt32(arrYearNo[i].ToString()),
                     Convert.ToInt32(arrMonthNo[i].ToString()),
                     iOverTime
                    );
            }
            EmployeeAttendanceBO objEmployeeAttendanceBO = new EmployeeAttendanceBO();
            objEmployeeAttendanceBO.CreatedBy = Convert.ToInt32(Session["UserId"]); ;
            objEmployeeAttendanceBO.CreatedDate = System.DateTime.Now;
            objEmployeeAttendanceBO.ModifedBy = Convert.ToInt32(Session["UserId"]); ;
            objEmployeeAttendanceBO.ModifedDate = System.DateTime.Now;


            EmployeeAttendanceBL objEmployeeAttendanceBL = new EmployeeAttendanceBL();
            int iStatus = objEmployeeAttendanceBL.SaveSingleEmployeeAttendance(objEmployeeAttendanceBO, dtEmployeeAttendance);
            return RedirectToAction("Index", "EmployeeAttendance");
            // return View();
        }
        [HttpPost]
        public JsonResult CheckAttendanceByEmpIdDate(FormCollection collection)
        {
            EmployeeAttendanceBO objEmployeeAttendanceBO = new EmployeeAttendanceBO();
            objEmployeeAttendanceBO.EmployeeId = Convert.ToInt32(collection["EmployeeId"]);
            objEmployeeAttendanceBO.YearNo = Convert.ToInt32(collection["YearNo"]);
            objEmployeeAttendanceBO.MonthNo = Convert.ToInt32(collection["MonthNo"]);
            EmployeeAttendanceBL objEmployeeAttendanceBL = new EmployeeAttendanceBL();
            return Json(objEmployeeAttendanceBL.CheckAttendanceByEmpIdDate(objEmployeeAttendanceBO), JsonRequestBehavior.AllowGet);
            //  return 0;
        }
        public ActionResult EditEmployeeAttendance()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10043;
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
            EmployeeAttendanceBL objEmployeeAttendanceBL = new EmployeeAttendanceBL();

            EmployeeLeaveApplicationBL objEmployeeLeaveApplicationBL = new EmployeeLeaveApplicationBL();
            DataSet dsLeaveApplicationLookup = objEmployeeAttendanceBL.LoadSignleEmployeeAttendanceLookup();


            ViewData["LeaveApplicationLookup"] = dsLeaveApplicationLookup;

            return View();
        }
        [HttpPost]
        public JsonResult LoadAttendanceByEmpIdDate(FormCollection collection)
        {
            EmployeeAttendanceBO objEmployeeAttendanceBO = new EmployeeAttendanceBO();
            objEmployeeAttendanceBO.EmployeeId = Convert.ToInt32(collection["EmployeeId"]);
            objEmployeeAttendanceBO.YearNo = Convert.ToInt32(collection["YearNo"]);
            objEmployeeAttendanceBO.MonthNo = Convert.ToInt32(collection["MonthNo"]);
            EmployeeAttendanceBL objEmployeeAttendanceBL = new EmployeeAttendanceBL();
            return Json(objEmployeeAttendanceBL.LoadAttendanceByEmpIdDate(objEmployeeAttendanceBO), JsonRequestBehavior.AllowGet);
            //  return 0;
        }
        public ActionResult UpdateSingleEmployeeAttendance(FormCollection collection)
        {
            string[] arrIds = collection["hdIds[]"].Split(',');
            string[] arrNewIds = collection["NewhdIds[]"].Split(',');
            
            string[] arrEmpCheckIns = collection["txtCheckinTime[]"].Split(',');
            string[] arrEmpCheckOuts = collection["txtCheckoutTime[]"].Split(',');
            
            
            DataTable dtEmployeeAttendance = new DataTable();
             dtEmployeeAttendance.Columns.Add("Ids", typeof(Int64));
            dtEmployeeAttendance.Columns.Add("CheckIn", typeof(DateTime));
            dtEmployeeAttendance.Columns.Add("CheckOut", typeof(DateTime));
            dtEmployeeAttendance.Columns.Add("OverTime", typeof(int));
            dtEmployeeAttendance.Columns.Add("NewIds", typeof(int));
            //dtEmployeeAttendance.Columns.Add("DelStatus", typeof(int));
            int iNewCounter = 1;
            for (int i = 0; i < arrIds.Length; i++)
            {
                int iOverTime = 0;
                string sName = "chkOverTime" + iNewCounter.ToString();//collection["chkOverTime2"]
                                                                      //collection[sName]
                if (collection[sName] == null)
                {
                    iOverTime = 0;
                }
                else
                {
                    iOverTime = 1;
                }
                iNewCounter++;
                dtEmployeeAttendance.Rows.Add(
                    Convert.ToInt64(arrIds[i].ToString()),
                    Convert.ToDateTime(arrEmpCheckIns[i].ToString()),
                    Convert.ToDateTime(arrEmpCheckOuts[i].ToString()),
                    iOverTime, Convert.ToInt32(arrNewIds[i].ToString()));
            }
            EmployeeAttendanceBO objEmployeeAttendanceBO = new EmployeeAttendanceBO();
            objEmployeeAttendanceBO.ModifedBy = Convert.ToInt32(Session["UserId"]); ;
            objEmployeeAttendanceBO.ModifedDate = System.DateTime.Now;
            EmployeeAttendanceBL objEmployeeAttendanceBL = new EmployeeAttendanceBL();
            int iStatus = objEmployeeAttendanceBL.UpdateSingleEmployeeAttendance(objEmployeeAttendanceBO, dtEmployeeAttendance);
            return RedirectToAction("Index", "EmployeeAttendance");

          
        }
        public ActionResult EmployeeDailyAttendanceRepotView()
        {
            return View(); 
        }
        public ActionResult GetReport()
        {
            StiReport report = new StiReport();
            report.LoadDocument(Server.MapPath("~/Content/Reports/rptEmployeeAttendance.mrt"));
            DataSet data = new DataSet();
            EmployeeAttendanceBL objEmployeeAttendanceBL = new EmployeeAttendanceBL();
            data = objEmployeeAttendanceBL.TestReport();
            report.RegData(data);
            // report.Compile();

           // report["@FactoryId"] = 21;
          //   report["@GroupId"] = 10017;
           // report["@DepartmentId"] = 21;
           // report["@AttendanceDate"] = "2020-09-10";

                     //   report.Render();
                     //  report.Show();

            return StiMvcViewer.GetReportResult(report);
        }
        public ActionResult ViewerEvent()
        {
            return StiMvcViewer.ViewerEventResult();
        }
        public ActionResult MissingCheckInOut()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10049;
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
            EmployeeAttendanceBL objEmployeeAttendanceBL = new EmployeeAttendanceBL();

            EmployeeLeaveApplicationBL objEmployeeLeaveApplicationBL = new EmployeeLeaveApplicationBL();
            DataSet dsLeaveApplicationLookup = objEmployeeAttendanceBL.LoadSignleEmployeeAttendanceLookup();


            ViewData["LeaveApplicationLookup"] = dsLeaveApplicationLookup;

            return View();
        }
        public ActionResult SaveMissingCheckInOut(FormCollection collection)
        {
            EmployeeAttendanceBO objEmployeeAttendanceBO = new EmployeeAttendanceBO();
            objEmployeeAttendanceBO.EmployeeId = Convert.ToInt32(collection["cmbControlNumber"]);
            objEmployeeAttendanceBO.AttendanceDate = Convert.ToDateTime(collection["dtAttendanceDate"]);
            objEmployeeAttendanceBO.ShiftId = Convert.ToInt32(collection["cmbShift"]);
            objEmployeeAttendanceBO.CheckInTime = Convert.ToDateTime(collection["txtStartTime"]);
            objEmployeeAttendanceBO.CheckOutTime = Convert.ToDateTime(collection["txtEndTime"]);

            objEmployeeAttendanceBO.CreatedBy = Convert.ToInt32(Session["UserId"]); ;
            objEmployeeAttendanceBO.CreatedDate = System.DateTime.Now;
            objEmployeeAttendanceBO.ModifedBy = Convert.ToInt32(Session["UserId"]); ;
            objEmployeeAttendanceBO.ModifedDate = System.DateTime.Now;


            EmployeeAttendanceBL objEmployeeAttendanceBL = new EmployeeAttendanceBL();
            int iStatus = objEmployeeAttendanceBL.SaveMissingCheckInOut(objEmployeeAttendanceBO);
            return RedirectToAction("Index", "EmployeeAttendance");

         
        }
        public ActionResult OverTimeApproval()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10066;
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
        public ActionResult EditProcessAttendance()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10043;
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
            EmployeeAttendanceBL objEmployeeAttendanceBL = new EmployeeAttendanceBL();

            EmployeeLeaveApplicationBL objEmployeeLeaveApplicationBL = new EmployeeLeaveApplicationBL();
            DataSet dsLeaveApplicationLookup = objEmployeeAttendanceBL.LoadSignleEmployeeAttendanceLookup();


            ViewData["LeaveApplicationLookup"] = dsLeaveApplicationLookup;

            return View();
        }
        [HttpPost]
        public JsonResult LoadProcessAttendanceByEmpIdDate(FormCollection collection)
        {
            EmployeeAttendanceBO objEmployeeAttendanceBO = new EmployeeAttendanceBO();
            objEmployeeAttendanceBO.EmployeeId = Convert.ToInt32(collection["EmployeeId"]);
            objEmployeeAttendanceBO.YearNo = Convert.ToInt32(collection["YearNo"]);
            objEmployeeAttendanceBO.MonthNo = Convert.ToInt32(collection["MonthNo"]);
            EmployeeAttendanceBL objEmployeeAttendanceBL = new EmployeeAttendanceBL();
            return Json(objEmployeeAttendanceBL.LoadProcessAttendanceByEmpIdDate(objEmployeeAttendanceBO), JsonRequestBehavior.AllowGet);
            //  return 0;
        }
        [HttpPost]
        public JsonResult LoadProcessOverTimeByDate(FormCollection collection)
        {
            EmployeeAttendanceBO objEmployeeAttendanceBO = new EmployeeAttendanceBO();
            objEmployeeAttendanceBO.AttendanceDate = Convert.ToDateTime(collection["AttendanceDate"]);
            EmployeeAttendanceBL objEmployeeAttendanceBL = new EmployeeAttendanceBL();
            return Json(objEmployeeAttendanceBL.LoadProcessOverTimeByDate(objEmployeeAttendanceBO), JsonRequestBehavior.AllowGet);
            //  return 0;
        }
        [HttpPost]
        public ActionResult UpdateProcessAttendance(FormCollection collection)
        {
            DataTable dtEditAttendance = new DataTable();
            string[] arrIds = collection["hdIds[]"].Split(',');
            string[] arrShiftId = collection["cmbShiftEmp[]"].Split(',');
            string[] arrShiftStartTime = collection["txtShiftStartTime[]"].Split(',');
            string[] arrShiftEndTime = collection["txtShiftEndTime[]"].Split(',');

            string[] arrCheckInTime = collection["txtCheckinTime[]"].Split(',');
            string[] arrCheckOutTime = collection["txtCheckoutTime[]"].Split(',');

            string[] arrLateIn = collection["txtLateIn[]"].Split(',');
            string[] arrEarlyOut = collection["txtEarlyOut[]"].Split(',');
            string[] arrExtraTime = collection["txtExtraTime[]"].Split(',');
            string[] arrApprovedOT = collection["txtApprovedOT[]"].Split(',');
            string[] arrAttendanceStatus= collection["cmbAttendanceStatus[]"].Split(',');
            // string[] arrApprovedOT = collection["chkOverTime"].Split(',');

            dtEditAttendance.Columns.Add("Ids", typeof(Int64));
            dtEditAttendance.Columns.Add("ShiftId", typeof(int));
            dtEditAttendance.Columns.Add("ShiftStartTime", typeof(DateTime));
            dtEditAttendance.Columns.Add("ShiftEndTime", typeof(DateTime));
            dtEditAttendance.Columns.Add("CheckIn", typeof(DateTime));
            dtEditAttendance.Columns.Add("CheckOut", typeof(DateTime));
            dtEditAttendance.Columns.Add("LateIn", typeof(int));
            dtEditAttendance.Columns.Add("EarlyOut", typeof(int));
            dtEditAttendance.Columns.Add("ExtraTime", typeof(int));
            dtEditAttendance.Columns.Add("ApprovedOT", typeof(int));
            dtEditAttendance.Columns.Add("IsApprovedOT", typeof(int));
            dtEditAttendance.Columns.Add("AttendanceStatus", typeof(string));
            int iCounter = 1;
            for (int i=0; i<arrIds.Length;i++)
            {
                string sTxtApprovedOT = "chkOverTime";
                sTxtApprovedOT = sTxtApprovedOT + iCounter.ToString();
                int iIsApproved = 0;
                if (collection[sTxtApprovedOT]==null)
                {
                    iIsApproved = 0;
                }
                else
                {
                    iIsApproved = 1;
                }
  
                int iLateIn = 0;
                int iEarlyOut = 0;
                int iExtraTime = 0;
                int iApprovedOT = 0;
                if (arrLateIn[i] == "")
                {
                    iLateIn = 0;
                }
                else
                {
                    iLateIn =Convert.ToInt32(arrLateIn[i]);
                }

                if (arrEarlyOut[i] == "")
                {
                    iEarlyOut = 0;
                }
                else
                {
                    iEarlyOut = Convert.ToInt32(arrEarlyOut[i]);
                }

                if (arrExtraTime[i] == "")
                {
                    iExtraTime = 0;
                }
                else
                {
                    iExtraTime = Convert.ToInt32(arrExtraTime[i]);
                }
                if (arrApprovedOT[i] == "")
                {
                    iApprovedOT = 0;
                }
                else
                {
                    iApprovedOT = Convert.ToInt32(arrApprovedOT[i]);
                }
                
                dtEditAttendance.Rows.Add(
                   Convert.ToInt64(arrIds[i]),
                   Convert.ToInt32(arrShiftId[i]),
                   Convert.ToDateTime(arrShiftStartTime[i]),
                   Convert.ToDateTime(arrShiftEndTime[i]),
                   Convert.ToDateTime(arrCheckInTime[i]),
                   Convert.ToDateTime(arrCheckOutTime[i]),
                   iLateIn,
                  iEarlyOut,
                   iExtraTime,
                   iApprovedOT, iIsApproved,
                   arrAttendanceStatus[i].ToString()
                    );
                iCounter = iCounter + 1;
            }
            //hdIds
            EmployeeAttendanceBL objEmployeeAttendanceBL = new EmployeeAttendanceBL();
            objEmployeeAttendanceBL.UpdateProcessAttendance(dtEditAttendance);
            return RedirectToAction("Index", "EmployeeAttendance");
           
        }
        [HttpPost]
        public ActionResult UpdateProcessAttendanceOverTime(FormCollection collection)
        {
            DataTable dtEditAttendance = new DataTable();
            string[] arrIds = collection["hdIds[]"].Split(',');
           
            string[] arrApprovedOT = collection["txtApprovedOT[]"].Split(',');
            string[] arrHolidayOT = collection["txtHolidayOT[]"].Split(',');
            // string[] arrApprovedOT = collection["chkOverTime"].Split(',');

            dtEditAttendance.Columns.Add("Ids", typeof(Int64));
          
            dtEditAttendance.Columns.Add("ApprovedOT", typeof(int));
            dtEditAttendance.Columns.Add("IsApprovedOT", typeof(int));
            dtEditAttendance.Columns.Add("HolidayOT", typeof(int));
            int iCounter = 1;
            for (int i = 0; i < arrIds.Length; i++)
            {
                string sTxtApprovedOT = "chkOverTime";
                sTxtApprovedOT = sTxtApprovedOT + iCounter.ToString();
                int iIsApproved = 0;
                int iHolidayOT = 0;
                int iApprovedOT = 0;
                if (collection[sTxtApprovedOT] == null)
                {
                    iIsApproved = 0;
                }
                else
                {
                    iIsApproved = 1;
                }

              
                
                if (arrApprovedOT[i] == "")
                {
                    iApprovedOT = 0;
                }
                else
                {
                    iApprovedOT = Convert.ToInt32(arrApprovedOT[i]);
                }
                if(arrHolidayOT[i]=="")
                {
                    iHolidayOT = 0;
                }
                else
                {
                    iHolidayOT = Convert.ToInt32(arrHolidayOT[i]);
                }
                dtEditAttendance.Rows.Add(
                   Convert.ToInt64(arrIds[i]),
                   iApprovedOT, iIsApproved,
                   iHolidayOT);
                iCounter = iCounter + 1;
            }
            //hdIds
            EmployeeAttendanceBL objEmployeeAttendanceBL = new EmployeeAttendanceBL();
            objEmployeeAttendanceBL.UpdateProcessAttendanceOverTime(dtEditAttendance);
            return RedirectToAction("Index", "EmployeeAttendance");

        }
        public ActionResult LoadAttendanceDailySummary(EmployeeAttendanceBO pObjEmployeeAttendanceBO)
        {
            EmployeeAttendanceBL objEmployeeAttendance = new EmployeeAttendanceBL();
            return Json(objEmployeeAttendance.LoadAttendanceDailySummary(pObjEmployeeAttendanceBO), JsonRequestBehavior.AllowGet);
           
        }
        public ActionResult LoadEmployeeAttendanceStatusByDate(EmployeeAttendanceBO pObjEmployeeAttendanceBO)
        {
            EmployeeAttendanceBL objEmployeeAttendance = new EmployeeAttendanceBL();
            return Json(objEmployeeAttendance.LoadEmployeeAttendanceStatusByDate(pObjEmployeeAttendanceBO), JsonRequestBehavior.AllowGet);

        }
        public ActionResult AttendanceStatusReport()
        {
            return View();
        }
        public ActionResult AttendanceReport()
        {
            return View();
        }
        public ActionResult AttendanceStatusDetail(string id, string sDate)
        {
            ViewBag.Status = id;
            ViewBag.sDate = sDate;
            EmployeeAttendanceBL objEmployeeAttendanceBL = new EmployeeAttendanceBL();
            DataSet dsEmployee = objEmployeeAttendanceBL.LoadEmployee();
            ViewData["EmployeeInfo"] = dsEmployee;
            return View();
        }
        public ActionResult AttendanceRegister() {
            return View();
        }
        public ActionResult AttendanceDashboard()
        {
            return View();
        }
        public ActionResult AddNewEmployeeAttendence()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10103;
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

            EmployeeAttendanceBL objEmployeeAttendanceBL = new EmployeeAttendanceBL();
            DataSet ds = objEmployeeAttendanceBL.LoadEmployeeInfo();
            ViewData["EmployeeInfo"] = ds;
            return View();
        }
        [HttpGet]
        public JsonResult LoadEmployeeDetailById(string id)
        {
            AddEmployeeAttendenceBO objAddEmployeeAttendenceBO = new AddEmployeeAttendenceBO();
            objAddEmployeeAttendenceBO.Id = Convert.ToInt32(id);
            EmployeeAttendanceBL objEmployeeAttendanceBL = new EmployeeAttendanceBL();
            return Json(objEmployeeAttendanceBL.LoadEmployeeDetailLookup(objAddEmployeeAttendenceBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult AddNewEmployeeAttendence(FormCollection collection)
        {
            AddEmployeeAttendenceBO objAddEmployeeAttendenceBO = new AddEmployeeAttendenceBO();
            objAddEmployeeAttendenceBO.ControlNo = collection["ControlNo"];
            objAddEmployeeAttendenceBO.StartDate =Convert.ToDateTime(collection["StartDate"]);
            objAddEmployeeAttendenceBO.EndDate =Convert.ToDateTime(collection["EndDate"]);
            EmployeeAttendanceBL objEmployeeAttendanceBL = new EmployeeAttendanceBL();
            objEmployeeAttendanceBL.AddEmployeeAttendance(objAddEmployeeAttendenceBO);
            return RedirectToAction("Index", "EmployeeAttendance");
        }
        public ActionResult EmployeeLeaveReport()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            HttpCookie cookie = new HttpCookie("StoredURLFromLastSession");
            cookie["LastVisited"] = "EmployeeAttendance";
            cookie.Expires = DateTime.Now.AddDays(1);
            Response.Cookies.Add(cookie);
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10140;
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
        [HttpPost]
        public ActionResult EmployeeLeaveReportPrint(FormCollection collection)
        {
            EmployeeLeaveReportBO objEmployeeLeaveReportBO = new EmployeeLeaveReportBO();
            objEmployeeLeaveReportBO.YearNo = collection["txtYearNo"];
            EmployeeAttendanceBL objEmployeeAttendanceBL = new EmployeeAttendanceBL();
            return View(objEmployeeAttendanceBL.EmployeeLeaveReport(objEmployeeLeaveReportBO).ToList());
        }

    }
}