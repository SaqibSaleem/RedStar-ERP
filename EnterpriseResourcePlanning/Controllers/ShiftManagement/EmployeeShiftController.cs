using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using HrisBL;
using HrisBO;
using GeneralSettingBO;
using GeneralSettingBL;
using System.Data;
using SecurityBO;
using SecurityBL;
namespace EnterpriseResourcePlanning.Controllers.ShiftManagement
{
    public class EmployeeShiftController : Controller
    {
        
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10010;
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

            EmployeeShiftBO objEmployeeShiftBO = new EmployeeShiftBO();
            objEmployeeShiftBO.Status = 1;
            EmployeeShiftBL objEmployeeShiftBL = new EmployeeShiftBL();
            DataTable dtEmployeeShift = objEmployeeShiftBL.LoadDtEmployeeShiftByStatus(objEmployeeShiftBO);
            ViewData["EmployeeShift"] = dtEmployeeShift;

            return View();
        }
        public ActionResult ApplyNewShift()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10010;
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
            EmployeeShiftBL objEmployeeShiftBL = new EmployeeShiftBL();
            DataSet dsEmployeeShiftLookup = objEmployeeShiftBL.LoadEmployeeShiftLookup();
            ViewData["EmployeeShiftLookUp"] = dsEmployeeShiftLookup;
           
            return View();
        }
        [HttpGet]
        public JsonResult LoadShiftEmployee(string id,string FactoryId,string GroupId,string DepartmentId)
        {
            EmployeeJobInformationBO objEmployeeJobInformationBO = new EmployeeJobInformationBO();
            objEmployeeJobInformationBO.FactoryId =Convert.ToInt32(FactoryId);
            objEmployeeJobInformationBO.GroupId = Convert.ToInt32(GroupId);
            objEmployeeJobInformationBO.DepartmentId = Convert.ToInt32(DepartmentId);
            /*
            objEmployeeJobInformationBO.FactoryId = 1;
            objEmployeeJobInformationBO.GroupId = 1;
            objEmployeeJobInformationBO.DepartmentId = 2;
            */
            EmployeeBL objEmployeeBL = new EmployeeBL();
            return Json(objEmployeeBL.LoadEmployeeWithJobHistiry(objEmployeeJobInformationBO), JsonRequestBehavior.AllowGet);

        }
        [HttpPost]
        public ActionResult SaveEmployeeShift(FormCollection collection)
        {

            EmployeeShiftBO objEmployeeShiftBO = new EmployeeShiftBO();

            DataTable dtEmployeeShift = new DataTable();
            dtEmployeeShift.Columns.Add("EmployeeId",typeof(int));
            dtEmployeeShift.Columns.Add("ShiftId", typeof(int));
            dtEmployeeShift.Columns.Add("ShiftCode", typeof(string));
            dtEmployeeShift.Columns.Add("ShiftName", typeof(string));
            dtEmployeeShift.Columns.Add("StartTime", typeof(DateTime));
            dtEmployeeShift.Columns.Add("EndTime", typeof(DateTime));

            dtEmployeeShift.Columns.Add("RelaxationTime", typeof(double));

            dtEmployeeShift.Columns.Add("FactoryId", typeof(int));
            dtEmployeeShift.Columns.Add("FactoryName", typeof(string));

            dtEmployeeShift.Columns.Add("GroupId", typeof(int));
            dtEmployeeShift.Columns.Add("GroupName", typeof(string));

            dtEmployeeShift.Columns.Add("DepartmentId", typeof(int));
            dtEmployeeShift.Columns.Add("DepartmentName", typeof(string));

            dtEmployeeShift.Columns.Add("DesignationId", typeof(int));
            dtEmployeeShift.Columns.Add("DesignationName", typeof(string));

            dtEmployeeShift.Columns.Add("EmployeeCategoryId", typeof(int));
            dtEmployeeShift.Columns.Add("EmployeeCategoryName", typeof(string));

            dtEmployeeShift.Columns.Add("ApplyFrom", typeof(DateTime));
            dtEmployeeShift.Columns.Add("ApplyTo", typeof(DateTime));
            dtEmployeeShift.Columns.Add("IsDeduction", typeof(int));
            dtEmployeeShift.Columns.Add("IsApply", typeof(int));

            string[] arrEmployeeId = collection["txtEmpId[]"].Split(',');
            string[] arrShiftId = collection["cmbShiftEmp[]"].Split(',');
            string[] arrShiftCode = collection["txtShiftCodeEmp[]"].Split(',');
            string[] arrShiftName = collection["txtShiftNameEmp[]"].Split(',');
            string[] arrShiftStartTime = collection["txtStartTimeEmp[]"].Split(',');
            string[] arrShiftEndTime = collection["txtEndTimeEmp[]"].Split(',');
            string[] arrRelaxTime = collection["txtRelaxTime[]"].Split(',');
            string[] arrIsDeduction= collection["chkDeduction[]"].Split(',');
            string[] arrIsApply = collection["chkApply[]"].Split(',');

            objEmployeeShiftBO.FactoryId = Convert.ToInt32(collection["cmbFactory"].ToString());
            objEmployeeShiftBO.FactoryName = collection["txtFactory"];

            objEmployeeShiftBO.GroupId = Convert.ToInt32(collection["cmbGroup"]);
            objEmployeeShiftBO.GroupName= collection["txtGroup"];

            objEmployeeShiftBO.DepartmentId = Convert.ToInt32(collection["cmbDepartment"]);
            objEmployeeShiftBO.DepartmentName= collection["txtDepartment"];

            objEmployeeShiftBO.ApplyFrom = Convert.ToDateTime(collection["txtEndDate"].ToString());
            objEmployeeShiftBO.ApplyTo = Convert.ToDateTime(collection["txtEndDate"].ToString());

            for (int i = 0; i < arrEmployeeId.Length; i++)
            {
                if (arrIsApply[i].ToString() == "on")
                {
                    if (arrIsDeduction[i].ToString() == "on")
                    {
                        objEmployeeShiftBO.IsDeduction = 1;
                    }
                    else
                    {
                        objEmployeeShiftBO.IsDeduction = 0;
                    }
                    dtEmployeeShift.Rows.Add(
                        Convert.ToInt32(arrEmployeeId[i].ToString()),
                        Convert.ToInt32(arrShiftId[i].ToString()),
                        arrShiftCode[i].ToString(),
                        arrShiftName[i].ToString(),
                        Convert.ToDateTime(arrShiftStartTime[i].ToString()),
                        Convert.ToDateTime(arrShiftEndTime[i].ToString()),
                        Convert.ToDouble(arrRelaxTime[i].ToString()),

                         objEmployeeShiftBO.FactoryId,
                         objEmployeeShiftBO.FactoryName,
                         objEmployeeShiftBO.GroupId,
                         objEmployeeShiftBO.GroupName,
                         objEmployeeShiftBO.DepartmentId,
                         objEmployeeShiftBO.DepartmentName,
                         0, "", 0, "", objEmployeeShiftBO.ApplyFrom,
                         objEmployeeShiftBO.ApplyTo,
                         objEmployeeShiftBO.IsDeduction,
                         1
                        );
                }
            }


            objEmployeeShiftBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            objEmployeeShiftBO.CreatedDate = System.DateTime.Now;
            objEmployeeShiftBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            objEmployeeShiftBO.ModifiedDate = System.DateTime.Now;
            EmployeeShiftBL objEmployeeShiftBL = new EmployeeShiftBL();
            objEmployeeShiftBL.SaveEmployeeShift(objEmployeeShiftBO, dtEmployeeShift);
            //objEmployeeShiftB
            return RedirectToAction("Index", "EmployeeShift");//View("~/Employee");
           // return View();
        }
        
    }
}