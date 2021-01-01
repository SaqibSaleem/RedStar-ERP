using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using DBConnect.Models.DL.DataAccess;
using System.Data.SqlClient;
using System.Data;
using LoanBO;

namespace LoanBL
{
    public class LoanCashEntryBL
    {
        public List<LoanCashEntryBO> LoadLoanCashEntry()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_loan_employee_cash_entry_load";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<LoanCashEntryBO> lst = new List<LoanCashEntryBO>();

            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new LoanCashEntryBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        EmployeeName = dr["EmployeeName"].ToString(),
                        EmployeeId = Convert.ToInt32(dr["EmployeeId"].ToString()),
                        LoanName = dr["LoanName"].ToString(),
                        LoanId = Convert.ToInt32(dr["LoanId"].ToString()),
                        LoanAmount =Convert.ToDouble(dr["LoanAmount"].ToString()),
                        LoanBalance =Convert.ToDouble(dr["LoanBalance"].ToString()),
                        InstallmentAmount = Convert.ToDouble(dr["InstallmentAmount"].ToString()),
                        CashAmount = Convert.ToDouble(dr["CashAmount"].ToString()),
                        LoanDate = Convert.ToDateTime(dr["LoanDate"].ToString()),
                        sStatus = dr["Status"].ToString(),
                        LaonMarkup = dr["LaonMarkup"].ToString(),

                    });
                }

            }
            return lst;
        }
        public List<LoanCashEntryBO> SaveLoanCashEntry(LoanCashEntryBO objLoanCashEntryBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_loan_employee_cash_entry_insert";

            sqlCmd.Parameters.AddWithValue("@EmployeeId", objLoanCashEntryBO.EmployeeId);
            sqlCmd.Parameters.AddWithValue("@EmployeeName", objLoanCashEntryBO.EmployeeName);
            sqlCmd.Parameters.AddWithValue("@LoanId", objLoanCashEntryBO.LoanId);
            sqlCmd.Parameters.AddWithValue("@LoanName", objLoanCashEntryBO.LoanName);
            sqlCmd.Parameters.AddWithValue("@LoanAmount", objLoanCashEntryBO.LoanAmount);
            sqlCmd.Parameters.AddWithValue("@LoanBalance", objLoanCashEntryBO.LoanBalance);
            sqlCmd.Parameters.AddWithValue("@LoanDate", objLoanCashEntryBO.LoanDate);
            sqlCmd.Parameters.AddWithValue("@InstallmentAmount", objLoanCashEntryBO.InstallmentAmount);
            sqlCmd.Parameters.AddWithValue("@CashAmount", objLoanCashEntryBO.CashAmount);
            sqlCmd.Parameters.AddWithValue("@LaonMarkup", objLoanCashEntryBO.LaonMarkup);
            sqlCmd.Parameters.AddWithValue("@Status", objLoanCashEntryBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", objLoanCashEntryBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", objLoanCashEntryBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<LoanCashEntryBO> lst = new List<LoanCashEntryBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new LoanCashEntryBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        EmployeeName = dr["EmployeeName"].ToString(),
                        EmployeeId = Convert.ToInt32(dr["EmployeeId"].ToString()),
                        LoanName = dr["LoanName"].ToString(),
                        LaonMarkup = dr["LaonMarkup"].ToString(),
                        LoanId = Convert.ToInt32(dr["LoanId"].ToString()),
                        LoanAmount = Convert.ToDouble(dr["LoanAmount"].ToString()),
                        LoanBalance = Convert.ToDouble(dr["LoanBalance"].ToString()),
                        InstallmentAmount = Convert.ToDouble(dr["InstallmentAmount"].ToString()),
                        CashAmount = Convert.ToDouble(dr["CashAmount"].ToString()),
                        LoanDate = Convert.ToDateTime(dr["LoanDate"].ToString()),
                        sStatus = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<LoanCashEntryBO> UpdateLoanCashEntry(LoanCashEntryBO objLoanCashEntryBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_loan_employee_cash_entry_Update";
            sqlCmd.Parameters.AddWithValue("@Id", objLoanCashEntryBO.Id);
            sqlCmd.Parameters.AddWithValue("@EmployeeId", objLoanCashEntryBO.EmployeeId);
            sqlCmd.Parameters.AddWithValue("@EmployeeName", objLoanCashEntryBO.EmployeeName);
            sqlCmd.Parameters.AddWithValue("@LoanId", objLoanCashEntryBO.LoanId);
            sqlCmd.Parameters.AddWithValue("@LoanName", objLoanCashEntryBO.LoanName);
            sqlCmd.Parameters.AddWithValue("@LoanAmount", objLoanCashEntryBO.LoanAmount);
            sqlCmd.Parameters.AddWithValue("@LoanBalance", objLoanCashEntryBO.LoanBalance);
            sqlCmd.Parameters.AddWithValue("@LoanDate", objLoanCashEntryBO.LoanDate);
            sqlCmd.Parameters.AddWithValue("@InstallmentAmount", objLoanCashEntryBO.InstallmentAmount);
            sqlCmd.Parameters.AddWithValue("@CashAmount", objLoanCashEntryBO.CashAmount);
            sqlCmd.Parameters.AddWithValue("@LaonMarkup", objLoanCashEntryBO.LaonMarkup);
            sqlCmd.Parameters.AddWithValue("@Status", objLoanCashEntryBO.Status);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", objLoanCashEntryBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", objLoanCashEntryBO.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<LoanCashEntryBO> lst = new List<LoanCashEntryBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new LoanCashEntryBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        EmployeeName = dr["EmployeeName"].ToString(),
                        EmployeeId = Convert.ToInt32(dr["EmployeeId"].ToString()),
                        LoanName = dr["LoanName"].ToString(),
                        LoanId = Convert.ToInt32(dr["LoanId"].ToString()),
                        LoanAmount = Convert.ToDouble(dr["LoanAmount"].ToString()),
                        LoanBalance = Convert.ToDouble(dr["LoanBalance"].ToString()),
                        InstallmentAmount = Convert.ToDouble(dr["InstallmentAmount"].ToString()),
                        CashAmount = Convert.ToDouble(dr["CashAmount"].ToString()),
                        LoanDate = Convert.ToDateTime(dr["LoanDate"].ToString()),
                        sStatus = dr["Status"].ToString(),
                        LaonMarkup = dr["LaonMarkup"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<LoanCashEntryBO> DeleteLoanCashEntry(LoanCashEntryBO objLoanCashEntryBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_loan_employee_cash_entry_delete";
            sqlCmd.Parameters.AddWithValue("@Id", objLoanCashEntryBO.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<LoanCashEntryBO> lst = new List<LoanCashEntryBO>();

            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new LoanCashEntryBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<LoanCashEntryBO> LoadLoanCashEntryById(LoanCashEntryBO objLoanCashEntryBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_loan_employee_cash_entry_load_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", objLoanCashEntryBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<LoanCashEntryBO> lst = new List<LoanCashEntryBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new LoanCashEntryBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        EmployeeName = dr["EmployeeName"].ToString(),
                        EmployeeId = Convert.ToInt32(dr["EmployeeId"].ToString()),
                        LoanName = dr["LoanName"].ToString(),
                        LoanId = Convert.ToInt32(dr["LoanId"].ToString()),
                        LoanAmount = Convert.ToDouble(dr["LoanAmount"].ToString()),
                        LoanBalance = Convert.ToDouble(dr["LoanBalance"].ToString()),
                        InstallmentAmount = Convert.ToDouble(dr["InstallmentAmount"].ToString()),
                        CashAmount = Convert.ToDouble(dr["CashAmount"].ToString()),
                        LoanDate = Convert.ToDateTime(dr["LoanDate"].ToString()),
                        LaonMarkup = dr["LaonMarkup"].ToString(),
                        sStatus = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public DataSet LoadLoanCashEntryLookup()
        {
            DataSet ds = new DataSet();
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_loan_employee_cash_entry_lookup";
            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);
            objMSSQLDBHandler.Close();
            return ds;
        }
    }
}