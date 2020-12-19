using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using HrisBL;
using HrisBO;
using SecurityBL;
using SecurityBO;
using Stimulsoft.Report;

namespace EnterpriseResourcePlanningReporting.HRISReport
{
    public partial class frmDailyAttendanceReportOption : Form
    {
        private string applicationPath = "..\\";

        public frmDailyAttendanceReportOption()
        {
            InitializeComponent();
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            /*SecZoneGate objSecZoneGate = new SecZoneGate();
            SecZoneGateBL objSecZoneGateBL = new SecZoneGateBL();
            objSecZoneGate.ZoneId = 1;
            objSecZoneGate.FormId = 10017;
            DataSet ds= objSecZoneGateBL.LoadSecurityByZoneFormIdTest(objSecZoneGate);
           */
            /*string file = applicationPath + "Reports\\" + "testrpt.mrt";
            StiReport report = new StiReport();
            report.Load(file);
            report.Compile();
            report.Render();
            report.Show();
            */
            /*string file = applicationPath + "Reports\\" + "testzone.mrt";

            Stimulsoft.Report.StiReport report = new Stimulsoft.Report.StiReport();
            report.Load(file);
            report.Compile();
            Stimulsoft.Report.Dictionary.StiDataParameter parameter = new Stimulsoft.Report.Dictionary.StiDataParameter();
            parameter.ZoneId =1;
            parameter.FormId = "932";
            report.DataSources["PersonalInformation"].Parameters["PersonalCode"] = parameter;
            report.Render();
            report.Show();*/
          string file = applicationPath + "Reports\\" + "testzone.mrt";
            StiReport report = new StiReport();
            report.Load(file);
            report.Compile();
            report["@ZoneId"] =21;
            report["@FormId"] = 10017;
            report.Render();
            report.Show();
            // frmAttendanceReportViewer objfrmAttendanceReportViewer = new frmAttendanceReportViewer();
            // objfrmAttendanceReportViewer.Show();
            //frmReportTestViewer objfrmReportTestViewer = new frmReportTestViewer();
            //objfrmReportTestViewer.Show();
            /*       EmployeeBL objEmployeeBL = new EmployeeBL();
                   DataSet dtEmployee = objEmployeeBL.LoadEmployeeDs();
                   if (dtEmployee.Tables[0].Rows.Count > 0)
                   {
                       //string file = applicationPath + "D:\\pwork\\EnterpriseResourcePlanning\\EnterpriseResourcePlanningReporting\\bin\\HRISReport\\empreport.mrt";
                       string file = applicationPath + "Reports\\" + "testrpt.mrt";

                       StiReport report = new StiReport();
                       report.Load(file);
                       report.Compile();
                       report.Render();
                       report.Show();

                   }*/
        }
    }
}
