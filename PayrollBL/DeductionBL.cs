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
    public class DeductionBL
    {
        public List<DeductionBO> LoadDeduction()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_payroll_load_deduction";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<DeductionBO> lst = new List<DeductionBO>();
          
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new DeductionBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        DeductionName = dr["DeductionName"].ToString(),
                        DeductionCode = dr["DeductionCode"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),

                    });
                }

            }
            return lst;
        }
        public List<DeductionBO> SaveDeduction(DeductionBO pObjDeductionBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_payroll_insert_deduction";

            sqlCmd.Parameters.AddWithValue("@DeductionName", pObjDeductionBO.DeductionName);
            sqlCmd.Parameters.AddWithValue("@DeductionCode", pObjDeductionBO.DeductionCode);
            sqlCmd.Parameters.AddWithValue("@Description", pObjDeductionBO.Description);
            sqlCmd.Parameters.AddWithValue("@Status", pObjDeductionBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", pObjDeductionBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjDeductionBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", pObjDeductionBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", pObjDeductionBO.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<DeductionBO> lst = new List<DeductionBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new DeductionBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        DeductionName = dr["DeductionName"].ToString(),
                        DeductionCode = dr["DeductionCode"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<DeductionBO> UpdateDeduction(DeductionBO pObjDeductionBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_payroll_Update_deduction";
            sqlCmd.Parameters.AddWithValue("@Id", pObjDeductionBO.Id);
            sqlCmd.Parameters.AddWithValue("@DeductionName", pObjDeductionBO.DeductionName);
            sqlCmd.Parameters.AddWithValue("@DeductionCode", pObjDeductionBO.DeductionCode);

            sqlCmd.Parameters.AddWithValue("@Description", pObjDeductionBO.Description);
            sqlCmd.Parameters.AddWithValue("@Status", pObjDeductionBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", pObjDeductionBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjDeductionBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", pObjDeductionBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", pObjDeductionBO.ModifiedDate);

            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<DeductionBO> lst = new List<DeductionBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new DeductionBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        DeductionName = dr["DeductionName"].ToString(),
                        DeductionCode = dr["DeductionCode"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<DeductionBO> DeleteDeduction(DeductionBO pObjDeductionBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_payroll_delete_deduction";
            sqlCmd.Parameters.AddWithValue("@Id", pObjDeductionBO.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<DeductionBO> lst = new List<DeductionBO>();
          
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new DeductionBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<DeductionBO> LoadDeductionById(DeductionBO pObjDeductionBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_payroll_load_deduction_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", pObjDeductionBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<DeductionBO> lst = new List<DeductionBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new DeductionBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        DeductionCode = dr["DeductionCode"].ToString(),
                        DeductionName = dr["DeductionName"].ToString(),
                        Description = dr["Description"].ToString(),
                        Status = Convert.ToInt32(dr["Status"].ToString()),

                    });
                }

            }
            return lst;
        }

    }
}