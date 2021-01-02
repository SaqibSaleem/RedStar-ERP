using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
//using CrystalDecisions;
//using CrystalDecisions.CrystalReports.Engine;
//using CrystalDecisions.Web;

namespace EnterpriseResourcePlanning.Reports
{
    public partial class ReportViewerForm : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
         //   CrystalReportViewer1.ToolPanelView = CrystalDecisions.Web.ToolPanelViewType.None;
            //ReportDocument objReportDocument = new ReportDocument();
            //objReportDocument.Load(Path.Combine(Server.MapPath("~/Reports"), "crReportNewTest.rpt"));
            ////   objReportDocument.Load(Path.Combine(Server.MapPath("crReportNewTest.rpt")));
            ////         string sReportPath = "D:\\pwork\\EnterpriseResourcePlanning\\BiometricAttendanceApplication\\rptTestReport.rpt";
            /////  objReportDocument.Load(@sReportPath);

            ////Repo
            //// CustomerReport crystalReport = new CustomerReport();
            //// NorthwindEntities entities = new NorthwindEntities();
            //// crystalReport.SetDataSource(from customer in entities.Customers.Take(10)

            //CrystalReportViewer1.ReportSource = objReportDocument;
            //CrystalReportViewer1.RefreshReport();

        }
    }
}