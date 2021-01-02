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
    public class ExpenseBL
    {
        public List<ExpenseBO> LoadExpense()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_acct_expense_load";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<ExpenseBO> lst = new List<ExpenseBO>();

            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ExpenseBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        ExpenseName = dr["ExpenseName"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),

                    });
                }

            }
            return lst;
        }
        public List<ExpenseBO> SaveExpense(ExpenseBO pObjExpenseBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_acct_expense_insert";
            sqlCmd.Parameters.AddWithValue("@Code", pObjExpenseBO.Code);
            sqlCmd.Parameters.AddWithValue("@ExpenseName", pObjExpenseBO.ExpenseName);
            sqlCmd.Parameters.AddWithValue("@Description", pObjExpenseBO.Description);
            sqlCmd.Parameters.AddWithValue("@Status", pObjExpenseBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", pObjExpenseBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjExpenseBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<ExpenseBO> lst = new List<ExpenseBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ExpenseBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        ExpenseName = dr["ExpenseName"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),

                    });
                }

            }
            return lst;
        }
        public List<ExpenseBO> UpdateExpense(ExpenseBO pObjExpenseBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_acct_expense_Update";
            sqlCmd.Parameters.AddWithValue("@Id", pObjExpenseBO.Id);
            sqlCmd.Parameters.AddWithValue("@ExpenseName", pObjExpenseBO.ExpenseName);
            sqlCmd.Parameters.AddWithValue("@Code", pObjExpenseBO.Code);
            sqlCmd.Parameters.AddWithValue("@Description", pObjExpenseBO.Description);
            sqlCmd.Parameters.AddWithValue("@Status", pObjExpenseBO.Status);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", pObjExpenseBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", pObjExpenseBO.ModifiedDate);

            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<ExpenseBO> lst = new List<ExpenseBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ExpenseBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        ExpenseName = dr["ExpenseName"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<ExpenseBO> DeleteExpense(ExpenseBO pObjExpenseBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_acct_expense_delete";
            sqlCmd.Parameters.AddWithValue("@Id", pObjExpenseBO.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<ExpenseBO> lst = new List<ExpenseBO>();

            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ExpenseBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<ExpenseBO> LoadExpenseById(ExpenseBO pObjExpenseBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_acct_expense_load_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", pObjExpenseBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<ExpenseBO> lst = new List<ExpenseBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ExpenseBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        ExpenseName = dr["ExpenseName"].ToString(),
                        Description = dr["Description"].ToString(),
                        Status = Convert.ToInt32(dr["Status"].ToString()),

                    });
                }

            }
            return lst;
        }
    }
}