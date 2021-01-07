using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using HrisBO;
using DBConnect.Models.DL.DataAccess;
using System.Data.SqlClient;
using System.Data;

namespace HrisBL
{
    public class GradeBL
    {
        public List<GradeBO> LoadGrade()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_load_Grade";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<GradeBO> lst = new List<GradeBO>();
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new GradeBO
                    {
                        Id = Convert.ToInt32(dr["Id"]),
                        GradeName = dr["GradeName"].ToString(),
                        CommissionRate = Convert.ToDouble(dr["CommissionRate"]),
                        Type = dr["Type"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        SalaryFrom = Convert.ToDecimal(dr["SalaryFrom"].ToString()),
                        salaryTo = Convert.ToDecimal(dr["salaryTo"].ToString()),
                    });

                }
            }
            return lst;
        }
        public List<GradeBO> SaveGrade(GradeBO objGradeBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_insert_grade";
            sqlCmd.Parameters.AddWithValue("@GradeName", objGradeBO.GradeName);
            sqlCmd.Parameters.AddWithValue("@CommissionRate", objGradeBO.CommissionRate);
            sqlCmd.Parameters.AddWithValue("@Type", objGradeBO.Type);
            sqlCmd.Parameters.AddWithValue("@Description", objGradeBO.Description);
            sqlCmd.Parameters.AddWithValue("@GradeScale", objGradeBO.GradeScale);
            sqlCmd.Parameters.AddWithValue("@SalaryFrom", objGradeBO.SalaryFrom);
            sqlCmd.Parameters.AddWithValue("@salaryTo", objGradeBO.salaryTo);
            sqlCmd.Parameters.AddWithValue("@Status", objGradeBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", objGradeBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", objGradeBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", objGradeBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", objGradeBO.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<GradeBO> lst = new List<GradeBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new GradeBO
                    {
                        Id = Convert.ToInt32(dr["Id"]),
                        GradeName = dr["GradeName"].ToString(),
                        CommissionRate = Convert.ToDouble(dr["CommissionRate"]),
                        Type = dr["Type"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        GradeScale = dr["GradeScale"].ToString(),
                        SalaryFrom = Convert.ToDecimal(dr["SalaryFrom"].ToString()),
                        salaryTo = Convert.ToDecimal(dr["salaryTo"].ToString()),
                    });
                }
            }
            return lst;
        }
        public List<GradeBO> UpdateGrade(GradeBO objgradeBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_Update_grade";
            sqlCmd.Parameters.AddWithValue("@Id", objgradeBO.Id);
            sqlCmd.Parameters.AddWithValue("@GradeName", objgradeBO.GradeName);
            sqlCmd.Parameters.AddWithValue("@CommissionRate", objgradeBO.CommissionRate);
            sqlCmd.Parameters.AddWithValue("@Type", objgradeBO.Type);
            sqlCmd.Parameters.AddWithValue("@GradeScale", objgradeBO.GradeScale);
            sqlCmd.Parameters.AddWithValue("@SalaryFrom", objgradeBO.SalaryFrom);
            sqlCmd.Parameters.AddWithValue("@salaryTo", objgradeBO.salaryTo);
            sqlCmd.Parameters.AddWithValue("@Description", objgradeBO.Description);
            sqlCmd.Parameters.AddWithValue("@Status", objgradeBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", objgradeBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", objgradeBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", objgradeBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", objgradeBO.ModifiedDate);

            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<GradeBO> lst = new List<GradeBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new GradeBO
                    {
                        Id = Convert.ToInt32(dr["Id"]),
                        GradeName = dr["GradeName"].ToString(),
                        CommissionRate = Convert.ToDouble(dr["CommissionRate"]),
                        Type = dr["Type"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        GradeScale = dr["GradeScale"].ToString(),
                        SalaryFrom = Convert.ToDecimal(dr["SalaryFrom"].ToString()),
                        salaryTo = Convert.ToDecimal(dr["salaryTo"].ToString()),
                    });
                }

            }
            return lst;
        }
        public List<GradeBO> DeleteGrade(GradeBO objgradeBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_delete_grade";
            sqlCmd.Parameters.AddWithValue("@Id", objgradeBO.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<GradeBO> lst = new List<GradeBO>();
          
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new GradeBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<GradeBO> LoadGradeById(GradeBO objgradeBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_load_grade_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", objgradeBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<GradeBO> lst = new List<GradeBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new GradeBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        GradeName = dr["GradeName"].ToString(),
                        CommissionRate = Convert.ToDouble(dr["CommissionRate"]),
                        Type = dr["Type"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
    }
}