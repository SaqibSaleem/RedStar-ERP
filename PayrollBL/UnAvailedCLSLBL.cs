using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using PayrollBO;
using DBConnect.Models.DL.DataAccess;
using System.Data.SqlClient;
using System.Data;
namespace PayrollBL
{
    public class UnAvailedCLSLBL
    {
        public DataTable LoadUnAvailedCLSLReport(UnAvailedCLSLBO pObjUnAvailedCLSLBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "RPT_unavialed_employee_sl_cl";
            sqlCmd.Parameters.AddWithValue("@MonthNo", pObjUnAvailedCLSLBO.MonthNo);
            sqlCmd.Parameters.AddWithValue("@YearNo", pObjUnAvailedCLSLBO.YearNo);
            sqlCmd.Parameters.AddWithValue("@Status", pObjUnAvailedCLSLBO.Status);


            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            return dt;
        }
    }
}