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
    public class EmployeeAllowanceBL
    {
        public List<EmployeeAllowanceBO> UpdateEmployeeAllowance(DataTable dtEmployeeAllowance)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_payroll_employee_allowance_update";
            sqlCmd.Parameters.AddWithValue("@type_payroll_employee_allowance_update", dtEmployeeAllowance);

            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<EmployeeAllowanceBO> lst = new List<EmployeeAllowanceBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new EmployeeAllowanceBO
                    {

                        AllowanceName = dr["AllowanceName"].ToString(),

                    });
                }

            }
            return lst;
        }
        public DataSet LoadEmployeeAllowance()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataSet ds = new DataSet();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_payroll_load_employee_allowance_lookup_load";
            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);

            objMSSQLDBHandler.Close();
            return ds;
        }
        public List<EmployeeAllowanceBO> LoadEmployeeAllowanceDetailsById(EmployeeAllowanceBO objEmployeeAllowanceBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_payroll_load_employee_allowance_load_by_Id";
            sqlCmd.Parameters.AddWithValue("@EmployeeId", objEmployeeAllowanceBO.EmployeeId);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<EmployeeAllowanceBO> lst = new List<EmployeeAllowanceBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new EmployeeAllowanceBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        EmployeeId = Convert.ToInt32(dr["EmployeeId"].ToString()),
                        AllowanceName = dr["AllowanceName"].ToString(),
                        AllowanceCode = dr["AllowanceCode"].ToString(),
                        AllowanceAmount = Convert.ToDouble(dr["AllowanceAmount"].ToString()),
                    });
                }

            }
            return lst;
        }
    }
}