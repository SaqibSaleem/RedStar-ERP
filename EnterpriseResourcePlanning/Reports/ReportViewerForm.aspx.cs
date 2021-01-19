using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CrystalDecisions;
using CrystalDecisions.Shared;
using CrystalDecisions.Web;
using CrystalDecisions.CrystalReports.Engine;

using System.Data;
using HrisBL;
using HrisBO;
using GeneralSettingBL;
using GeneralSettingBO;
namespace EnterpriseResourcePlanning.Reports
{
    public partial class ReportViewerForm : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            //CrystalReportViewer1.ToolPanelView = CrystalDecisions.Web.ToolPanelViewType.None;
            ReportDocument objReportDocument = new ReportDocument();
            // objReportDocument.Load(Path.Combine(Server.MapPath("~/Reports"), "crReportNewTest.rpt"));
            objReportDocument.Load(Path.Combine(Server.MapPath("~/Reports"), "rptEmployeeDailyAttendance.rpt"));
            //   objReportDocument.Load(Path.Combine(Server.MapPath("crReportNewTest.rpt")));
            //         string sReportPath = "D:\\pwork\\EnterpriseResourcePlanning\\BiometricAttendanceApplication\\rptTestReport.rpt";
            ///  objReportDocument.Load(@sReportPath);

            //Repo
            // CustomerReport crystalReport = new CustomerReport();
            // NorthwindEntities entities = new NorthwindEntities();
            // crystalReport.SetDataSource(from customer in entities.Customers.Take(10)
            //EmployeeBL objEmployeeBL = new EmployeeBL();
            //DataTable dt= objEmployeeBL.LoadEmployee();



            //            objReportDocument.Database.Tables[0].SetDataSource(dt);
            
            CompanyBL objCompanyBL = new CompanyBL();
            EmployeeAttendanceBO objEmployeeAttendanceBO = new EmployeeAttendanceBO();
            EmployeeAttendanceBL objEmployeeAttendanceBL = new EmployeeAttendanceBL();
            objEmployeeAttendanceBO.FactoryId = 1;
            objEmployeeAttendanceBO.DepartmentId = 1;
            objEmployeeAttendanceBO.GroupId = 1;
            string dtDate = Request.QueryString["sDate"];
            int iStatus =Convert.ToInt32(Request.QueryString["id"]);
           // string dtDate = "2021-01-08";
           // int iStatus = 1;
            objEmployeeAttendanceBO.AttendanceDate = Convert.ToDateTime(dtDate); 
            if (iStatus == 1)
            {
                objEmployeeAttendanceBO.Status = 1; // All
            }
            else if (iStatus == 2)
            {
                objEmployeeAttendanceBO.Status = 2; // Absent
            }
            else if (iStatus == 3)
            {
                objEmployeeAttendanceBO.Status = 3; // Late Comming
            }
            else if (iStatus == 4)
            {
                objEmployeeAttendanceBO.Status = 4; // Early Exist
            }
            else if (iStatus == 5)
            {
                objEmployeeAttendanceBO.Status = 5; // Late Sitting
            }
            else if (iStatus == 6)
            {
                objEmployeeAttendanceBO.Status = 6; // Late Sitting
            }
            DataTable dtAttendance = objEmployeeAttendanceBL.LoadEmployeeAttendanceByIds(objEmployeeAttendanceBO);
            DataTable dtCompany = new DataTable();
            dtCompany = objCompanyBL.LoadCompany();

            objReportDocument.Database.Tables[0].SetDataSource(dtCompany);
            objReportDocument.Database.Tables[1].SetDataSource(dtAttendance);

            //CrystalReportViewer2.ReportSource = objReportDocument;
            //CrystalReportViewer2.RefreshReport();

            // objReportDocument.PrintOptions.PrinterName = "LC";
            // objReportDocument.PrintToPrinter(1, false, 0, 0);// PrintToPrinter(1, false, 0, 0);

        }

        protected void CrystalReportViewer1_Init(object sender, EventArgs e)
        {

        }
    }
}