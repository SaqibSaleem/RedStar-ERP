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
    public class EmployeeDeductionBL
    {
        public List<EmployeeDeductionBO> UpdateEmployeeDeduction(DataTable dtEmployeeDeduction)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_payroll_employee_deduction_update";
            sqlCmd.Parameters.AddWithValue("@type_payroll_employee_deduction_update", dtEmployeeDeduction);

            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<EmployeeDeductionBO> lst = new List<EmployeeDeductionBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new EmployeeDeductionBO
                    {

                        DeductionName = dr["DeductionName"].ToString()

                    });
                }

            }
            return lst;
        }
        public DataSet LoadEmployeeDeduction()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataSet ds = new DataSet();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_payroll_load_employee_deduction_lookup_load";
            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);

            objMSSQLDBHandler.Close();
            return ds;
        }
        public List<EmployeeDeductionBO> LoadEmployeeDeductionDetailsById(EmployeeDeductionBO objEmployeeDeductionBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_payroll_load_employee_deduction_load_by_Id";
            sqlCmd.Parameters.AddWithValue("@EmployeeId", objEmployeeDeductionBO.EmployeeId);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<EmployeeDeductionBO> lst = new List<EmployeeDeductionBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new EmployeeDeductionBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        EmployeeId = Convert.ToInt32(dr["EmployeeId"].ToString()),
                        DeductionCode = dr["DeductionCode"].ToString(),
                        DeductionName = dr["DeductionName"].ToString(),
                        DeductionAmount = Convert.ToDouble(dr["DeductionAmount"].ToString()),
                    });
                }

            }
            return lst;
        }
    }
}