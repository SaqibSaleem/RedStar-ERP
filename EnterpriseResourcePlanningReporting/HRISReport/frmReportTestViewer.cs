using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using HrisBL;
using HrisBO;


namespace EnterpriseResourcePlanningReporting.HRISReport
{
    public partial class frmReportTestViewer : Form
    {
        private string applicationPath = "..\\";

        public frmReportTestViewer()
        {
            InitializeComponent();
            EmployeeBL objEmployeeBL = new EmployeeBL();
            DataSet dtEmployee= objEmployeeBL.LoadEmployeeDs();
            if (dtEmployee.Tables[0].Rows.Count > 0)
            {
                //string file = applicationPath + "D:\\pwork\\EnterpriseResourcePlanning\\EnterpriseResourcePlanningReporting\\bin\\HRISReport\\empreport.mrt";
                string file = applicationPath + "Reports\\" + "testrpt.mrt";

               // StiReport report = new StiReport();
               // report.Load(file);
               // report.Compile();
              //  report.Render();
               // report.Show();
                /*report.Dictionary.Databases.Clear();
                report.RegData( dtEmployee);
                report.Dictionary.Synchronize();

                stiViewerControl1.Report = report;
                *///var dataSet = new Stimulsoft.System.Data.DataSet("root2");
                //dataSet.readJsonFile("http: // localhost: 1516 / api / articles");
                //  report.RegData("root", "root", dataSet);

                // viewer.report = report;

            }
            // string file = "Reports\\" + tvReports.SelectedNode.Tag as string;

        }
    }
}
