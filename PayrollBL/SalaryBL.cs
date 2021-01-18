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
    public class SalaryBL
    {
        public DataTable LoadSalaryReport(SalaryBO pObjSalaryBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "RPT_salary_sheet";
            sqlCmd.Parameters.AddWithValue("@MonthNo", pObjSalaryBO.MonthNo);
            sqlCmd.Parameters.AddWithValue("@YearNo", pObjSalaryBO.YearNo);
            sqlCmd.Parameters.AddWithValue("@FactoryId", pObjSalaryBO.FactoryId);
            sqlCmd.Parameters.AddWithValue("@DepartmentId", pObjSalaryBO.DepartmentId);
            sqlCmd.Parameters.AddWithValue("@ManagerWorkerAll", pObjSalaryBO.ManagerWorkerAll);
            sqlCmd.Parameters.AddWithValue("@FortNightNo", pObjSalaryBO.FortNightNo);

            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            return dt;
        }
        public DataSet LoadSalarySlipReport(SalaryBO pObjSalaryBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataSet ds = new DataSet();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "RPT_salary_slip";
            sqlCmd.Parameters.AddWithValue("@MonthNo", pObjSalaryBO.MonthNo);
            sqlCmd.Parameters.AddWithValue("@YearNo", pObjSalaryBO.YearNo);
            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);
            objMSSQLDBHandler.Close();
            return ds;
        }

        public DataTable ProcessSalary(SalaryBO pObjSalaryBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_payroll_salary_process";
            sqlCmd.Parameters.AddWithValue("@MonthNo", pObjSalaryBO.MonthNo);
            sqlCmd.Parameters.AddWithValue("@YearNo", pObjSalaryBO.YearNo);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            return dt;
        }
        public DataTable ProcessSalaryFortNight(SalaryBO pObjSalaryBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_payroll_salary_fortnightly_process";
            sqlCmd.Parameters.AddWithValue("@YearNo", pObjSalaryBO.YearNo);
            sqlCmd.Parameters.AddWithValue("@MonthNo", pObjSalaryBO.MonthNo);
            sqlCmd.Parameters.AddWithValue("@WeekNo", pObjSalaryBO.WeekNo);
            sqlCmd.Parameters.AddWithValue("@FortNightNo", pObjSalaryBO.FortNightNo);

            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            return dt;
        }
    }
}