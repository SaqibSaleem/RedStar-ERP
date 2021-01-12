using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using HrisBL;
using HrisBO;
using GeneralSettingBL;
using GeneralSettingBO;
using CrystalDecisions;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using CrystalDecisions.Web;
using System.IO;

namespace EnterpriseResourcePlanning.Reports
{
    public partial class AttendanceRegisterViewer : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            int YearNo = Convert.ToInt32(Request.QueryString["YearNo"]);
            int MonthNo = Convert.ToInt32(Request.QueryString["MonthNo"]);
           ReportDocument objReportDocument = new ReportDocument();
           objReportDocument.Load(Path.Combine(Server.MapPath("~/Reports"), "rptAttendanceRegister.rpt"));
            EmployeeAttendanceBO objEmployeeAttendanceBO = new EmployeeAttendanceBO();
            EmployeeAttendanceBL objEmployeeAttendanceBL = new EmployeeAttendanceBL();
            objEmployeeAttendanceBO.YearNo = YearNo;
            objEmployeeAttendanceBO.MonthNo = MonthNo;
            var firstDayOfMonth = new DateTime(objEmployeeAttendanceBO.YearNo, objEmployeeAttendanceBO.MonthNo, 1);
            objEmployeeAttendanceBO.AttendanceDate = firstDayOfMonth;
            DataTable dtAttDates = objEmployeeAttendanceBL.LoadEmployeeAttendanceRegisterData(objEmployeeAttendanceBO);
            DataTable dtAttendance = objEmployeeAttendanceBL.LoadEmployeeAttendanceRegister(objEmployeeAttendanceBO);

            if (dtAttendance.Rows.Count > 0)
            {
                dtAttendance.Columns[7].ColumnName = "Day1";
                dtAttendance.Columns[8].ColumnName = "Day2";
                dtAttendance.Columns[9].ColumnName = "Day3";
                dtAttendance.Columns[10].ColumnName = "Day4";
                dtAttendance.Columns[11].ColumnName = "Day5";
                dtAttendance.Columns[12].ColumnName = "Day6";
                dtAttendance.Columns[13].ColumnName = "Day7";
                dtAttendance.Columns[14].ColumnName = "Day8";
                dtAttendance.Columns[15].ColumnName = "Day9";
                dtAttendance.Columns[16].ColumnName = "Day10";
                dtAttendance.Columns[17].ColumnName = "Day11";
                dtAttendance.Columns[18].ColumnName = "Day12";
                dtAttendance.Columns[19].ColumnName = "Day13";
                dtAttendance.Columns[20].ColumnName = "Day14";
                dtAttendance.Columns[21].ColumnName = "Day15";
                dtAttendance.Columns[22].ColumnName = "Day16";
                dtAttendance.Columns[23].ColumnName = "Day17";
                dtAttendance.Columns[24].ColumnName = "Day18";
                dtAttendance.Columns[25].ColumnName = "Day19";
                dtAttendance.Columns[26].ColumnName = "Day20";
                dtAttendance.Columns[27].ColumnName = "Day21";
                dtAttendance.Columns[28].ColumnName = "Day22";
                dtAttendance.Columns[29].ColumnName = "Day23";
                dtAttendance.Columns[30].ColumnName = "Day24";
                dtAttendance.Columns[31].ColumnName = "Day25";
                dtAttendance.Columns[32].ColumnName = "Day26";
                dtAttendance.Columns[33].ColumnName = "Day27";
                dtAttendance.Columns[34].ColumnName = "Day28";
                dtAttendance.Columns[35].ColumnName = "Day29";
                dtAttendance.Columns[36].ColumnName = "Day30";
                if (dtAttendance.Columns.Count == 38)
                {
                    dtAttendance.Columns[37].ColumnName = "Day31";
                }
                CompanyBL objCompanyBL = new CompanyBL();
                DataTable dtCompany = new DataTable();
                dtCompany = objCompanyBL.LoadCompany();
                objReportDocument.Database.Tables[0].SetDataSource(dtAttDates);
                objReportDocument.Database.Tables[1].SetDataSource(dtAttendance);
                objReportDocument.Database.Tables[2].SetDataSource(dtCompany);
                
                
                //CrystalReportViewer1.ReportSource = objReportDocument;
                //CrystalReportViewer1.RefreshReport();
            }

           

           // CrystalReportViewer1.ReportSource = objReportDocument;
          //  CrystalReportViewer1.RefreshReport();


        }
    }
}