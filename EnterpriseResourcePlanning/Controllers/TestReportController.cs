using Stimulsoft.Report;
using Stimulsoft.Report.Dictionary;
using Stimulsoft.Report.Mvc;
using Stimulsoft.Report.Web;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace EnterpriseResourcePlanning.Controllers
{
    public class TestReportController : Controller
    {
        // GET: TestReport
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult GetReport()
        {
            StiReport report = new StiReport();
            report.LoadDocument(Server.MapPath("~/Content/Reports/newempreport.mdz"));
           // report.Compile();

            //report["@ZoneId"] = 21;
           // report["@FormId"] = 10017;
//            report.Render();
//            report.Show();

            return StiMvcViewer.GetReportResult(report);
        }
        public ActionResult ViewerEvent()
        {
            return StiMvcViewer.ViewerEventResult();
        }
    }
}