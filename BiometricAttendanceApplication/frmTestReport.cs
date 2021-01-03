//using System;
//using System.Collections.Generic;
//using System.ComponentModel;
//using System.Data;
//using System.Drawing;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using System.Windows.Forms;
////using CrystalDecisions.CrystalReports;
////using CrystalDecisions.Windows;
////using CrystalDecisions.Shared;
////using CrystalDecisions.ReportSource;
////using CrystalDecisions.CrystalReports.Engine;
//using HrisBL;
//using HrisBO;
//using System.Data.SqlClient;
//namespace BiometricAttendanceApplication
//{
//    public partial class frmTestReport : Form
//    {
//        public frmTestReport()
//        {
//            InitializeComponent();
//        }
//        public ReportDocument ReportDocument { get; set; }
//        private void frmTestReport_Load(object sender, EventArgs e)
//        {
//            ReportDocument objReportDocument = new ReportDocument();
//            string sReportPath = "D:\\pwork\\EnterpriseResourcePlanning\\BiometricAttendanceApplication\\rptTestReport.rpt";
//            objReportDocument.Load(@sReportPath);
//             CategoryBL objCategoryBL = new CategoryBL();
//            DataTable dtCategory = objCategoryBL.LoadDataTableCategory();
            
//            //objReportDocument.SetDataSource(dtCategory);

//            ReportDocument = objReportDocument;
//            objReportDocument.Database.Tables[0].SetDataSource(dtCategory);
//            crystalReportViewer1.ReportSource = objReportDocument;
// //           objReportDocument.SetParameterValue();
//            //ReportDocument = objReportDocument;
//        }
//    }
//}
