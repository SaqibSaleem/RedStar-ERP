using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using DBConnect;
using DBConnect.Models.DL.DataAccess;
using LoanBO;
namespace LoanBL
{
    public class LoanTypeBL
    {
        public List<LoanTypeBO> LoadLoanType()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_loan_load_LoanType";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<LoanTypeBO> lst = new List<LoanTypeBO>();

            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new LoanTypeBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),

                        sStatus = dr["Status"].ToString(),
                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<LoanTypeBO> SaveLoanType(LoanTypeBO objLoanTypeBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_loan_insert_Type";
            sqlCmd.Parameters.AddWithValue("@Code", objLoanTypeBO.Code);
            sqlCmd.Parameters.AddWithValue("@Name", objLoanTypeBO.Name);
            sqlCmd.Parameters.AddWithValue("@Description", objLoanTypeBO.Description);
            sqlCmd.Parameters.AddWithValue("@Status", objLoanTypeBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", objLoanTypeBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", objLoanTypeBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", objLoanTypeBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", objLoanTypeBO.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);

            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<LoanTypeBO> lst = new List<LoanTypeBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new LoanTypeBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),

                        sStatus = dr["Status"].ToString(),
                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<LoanTypeBO> UpdateLoanType(LoanTypeBO objItemTypeBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_update_LoanType";
            sqlCmd.Parameters.AddWithValue("@Id", objItemTypeBO.Id);
            sqlCmd.Parameters.AddWithValue("@Code", objItemTypeBO.Code);
            sqlCmd.Parameters.AddWithValue("@Name", objItemTypeBO.Name);
            sqlCmd.Parameters.AddWithValue("@Description", objItemTypeBO.Description);
            sqlCmd.Parameters.AddWithValue("@Status", objItemTypeBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", objItemTypeBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", objItemTypeBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", objItemTypeBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", objItemTypeBO.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<LoanTypeBO> lst = new List<LoanTypeBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new LoanTypeBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<LoanTypeBO> DeleteLoanType(LoanTypeBO objLoanTypeBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_delete_Loantype";
            sqlCmd.Parameters.AddWithValue("@Id", objLoanTypeBO.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<LoanTypeBO> lst = new List<LoanTypeBO>();

            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new LoanTypeBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<LoanTypeBO> LoadLoanTypeById(LoanTypeBO objLoanTypeBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_load_ItemType_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", objLoanTypeBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<LoanTypeBO> lst = new List<LoanTypeBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new LoanTypeBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),

                        Description = dr["Description"].ToString(),
                        Status = Convert.ToInt32(dr["Status"].ToString())
                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public DataTable LoadActiveLoanType()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_loan_load__Active_LoanType";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            return dt;
        }

    }
}