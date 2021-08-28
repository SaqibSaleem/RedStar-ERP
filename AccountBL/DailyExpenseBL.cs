using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using DBConnect.Models.DL.DataAccess;
using System.Data.SqlClient;
using System.Data;
using AccountBO;

namespace AccountBL
{
    public class DailyExpenseBL
    {
        public List<DailyExpenseBO> LoadDailyExpense()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_acct_daily_expense_load";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<DailyExpenseBO> lst = new List<DailyExpenseBO>();

            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new DailyExpenseBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Quantity = Convert.ToDouble(dr["Quantity"].ToString()),
                        Amount = Convert.ToDouble(dr["Amount"].ToString()),
                        sStatus = dr["Status"].ToString(),
                        ExpenseName = dr["ExpenseName"].ToString(),
                        ExpenseId = Convert.ToInt32(dr["ExpenseId"].ToString()),
                        ExpenseDate = Convert.ToDateTime(dr["ExpenseDate"].ToString()),
                        Description = dr["Description"].ToString(),
                        ChartOfAccount = dr["ChartOfAccount"].ToString(),
                        ReffDocNo= dr["ReffDocNo"].ToString()
                    });
                }

            }
            return lst;
        }
        public List<DailyExpenseBO> SaveDailyExpense(DailyExpenseBO objDailyExpenseBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_acct_daily_expense_insert";

            sqlCmd.Parameters.AddWithValue("@ExpenseId", objDailyExpenseBO.ExpenseId);
            sqlCmd.Parameters.AddWithValue("@ExpenseName", objDailyExpenseBO.ExpenseName);
            sqlCmd.Parameters.AddWithValue("@ExpenseDate", objDailyExpenseBO.ExpenseDate);
            sqlCmd.Parameters.AddWithValue("@Quantity", objDailyExpenseBO.Quantity);
            sqlCmd.Parameters.AddWithValue("@Amount", objDailyExpenseBO.Amount);
            sqlCmd.Parameters.AddWithValue("@Status", objDailyExpenseBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", objDailyExpenseBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", objDailyExpenseBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@Description", objDailyExpenseBO.Description);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            sqlCmd.Parameters.AddWithValue("@ChartOfAccountId", objDailyExpenseBO.ChartOfAccountId);
            sqlCmd.Parameters.AddWithValue("@ReffDocNo", objDailyExpenseBO.ReffDocNo);
            
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<DailyExpenseBO> lst = new List<DailyExpenseBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new DailyExpenseBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Quantity = Convert.ToDouble(dr["Quantity"].ToString()),
                        Amount = Convert.ToDouble(dr["Amount"].ToString()),
                        sStatus = dr["Status"].ToString(),
                        ExpenseName = dr["ExpenseName"].ToString(),
                        ExpenseId = Convert.ToInt32(dr["ExpenseId"].ToString()),
                        ExpenseDate = Convert.ToDateTime(dr["ExpenseDate"].ToString()),
                        Description = dr["Description"].ToString(),
                        ChartOfAccount = dr["ChartOfAccount"].ToString(),
                        ReffDocNo = dr["ReffDocNo"].ToString()
                    });
                }

            }
            return lst;
        }
        public List<DailyExpenseBO> UpdateDailyExpense(DailyExpenseBO objDailyExpenseBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_acct_daily_expense_Update";
            sqlCmd.Parameters.AddWithValue("@Id", objDailyExpenseBO.Id);
            sqlCmd.Parameters.AddWithValue("@ExpenseId", objDailyExpenseBO.ExpenseId);
            sqlCmd.Parameters.AddWithValue("@ExpenseName", objDailyExpenseBO.ExpenseName);
            sqlCmd.Parameters.AddWithValue("@Amount", objDailyExpenseBO.Amount);
            sqlCmd.Parameters.AddWithValue("@Quantity", objDailyExpenseBO.Quantity);
            sqlCmd.Parameters.AddWithValue("@ExpenseDate", objDailyExpenseBO.ExpenseDate);
            sqlCmd.Parameters.AddWithValue("@Status", objDailyExpenseBO.Status);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", objDailyExpenseBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", objDailyExpenseBO.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@Description", objDailyExpenseBO.Description);

            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            sqlCmd.Parameters.AddWithValue("@ChartOfAccountId", objDailyExpenseBO.ChartOfAccountId);
            sqlCmd.Parameters.AddWithValue("@ReffDocNo", objDailyExpenseBO.ReffDocNo);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<DailyExpenseBO> lst = new List<DailyExpenseBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new DailyExpenseBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Quantity = Convert.ToDouble(dr["Quantity"].ToString()),
                        Amount = Convert.ToDouble(dr["Amount"].ToString()),
                        sStatus = dr["Status"].ToString(),
                        ExpenseName = dr["ExpenseName"].ToString(),
                        ExpenseId = Convert.ToInt32(dr["ExpenseId"].ToString()),
                        ExpenseDate = Convert.ToDateTime(dr["ExpenseDate"].ToString()),
                        Description = dr["Description"].ToString(),
                        ChartOfAccount= dr["ChartOfAccount"].ToString(),
                        ReffDocNo = dr["ReffDocNo"].ToString()
                    });
                }

            }
            return lst;
        }
        public List<DailyExpenseBO> DeleteDailyExpense(DailyExpenseBO objDailyExpenseBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_acct_daily_expense_delete";
            sqlCmd.Parameters.AddWithValue("@Id", objDailyExpenseBO.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<DailyExpenseBO> lst = new List<DailyExpenseBO>();

            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new DailyExpenseBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<DailyExpenseBO> LoadDailyExpenseById(DailyExpenseBO objDailyExpenseBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_acct_daily_expense_load_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", objDailyExpenseBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<DailyExpenseBO> lst = new List<DailyExpenseBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new DailyExpenseBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Quantity = Convert.ToDouble(dr["Quantity"].ToString()),
                        Amount = Convert.ToDouble(dr["Amount"].ToString()),
                        Status =Convert.ToInt32(dr["Status"].ToString()),
                        ExpenseName = dr["ExpenseName"].ToString(),
                        ExpenseId = Convert.ToInt32(dr["ExpenseId"].ToString()),
                        ExpenseDate = Convert.ToDateTime(dr["ExpenseDate"].ToString()),
                        Description = dr["Description"].ToString(),
                        ChartOfAccountId = Convert.ToInt32(dr["ChartOfAccountId"].ToString()),
                        ChartOfAccount = dr["ChartOfAccount"].ToString(),
                        ReffDocNo = dr["ReffDocNo"].ToString()
                    });
                }

            }
            return lst;
        }
        public DataTable LoadActiveDailyExpense()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_acct_daily_expense_lookup";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            return dt;
        }
        public DataSet LoadActiveDailyExpenseDs()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataSet ds = new DataSet();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_acct_daily_expense_lookup";
            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);

            objMSSQLDBHandler.Close();
            return ds;
        }
        public DataSet PrintDailyExpense(DailyExpenseBO objDailyExpenseBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataSet ds = new DataSet();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_acct_daily_expense_Print_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", objDailyExpenseBO.Id);
            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);

            objMSSQLDBHandler.Close();
            return ds;
        }
    }
}