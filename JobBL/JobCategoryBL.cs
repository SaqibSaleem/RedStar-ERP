using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using JobBO;
using DBConnect.Models.DL.DataAccess;
using System.Data.SqlClient;
using System.Data;

namespace JobBL
{
    public class JobCategoryBL
    {
        public List<JobCategoryBO> LoadJobCategory()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_jobCategory_load";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<JobCategoryBO> lst = new List<JobCategoryBO>();
         
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new JobCategoryBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),

                    });
                }

            }
            return lst;
        }
        public List<JobCategoryBO> SaveJobCategory(JobCategoryBO pObjJobCategoryBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_jobCategory_insert";
            sqlCmd.Parameters.AddWithValue("@Code", pObjJobCategoryBO.Code);
            sqlCmd.Parameters.AddWithValue("@Name", pObjJobCategoryBO.Name);
            sqlCmd.Parameters.AddWithValue("@Description", pObjJobCategoryBO.Description);
            sqlCmd.Parameters.AddWithValue("@Status", pObjJobCategoryBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", pObjJobCategoryBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjJobCategoryBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<JobCategoryBO> lst = new List<JobCategoryBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new JobCategoryBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),

                    });
                }

            }
            return lst;
        }
        public List<JobCategoryBO> UpdateJobCategory(JobCategoryBO pObjJobCategoryBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_jobCategory_Update";
            sqlCmd.Parameters.AddWithValue("@Id", pObjJobCategoryBO.Id);
            sqlCmd.Parameters.AddWithValue("@Name", pObjJobCategoryBO.Name);
            sqlCmd.Parameters.AddWithValue("@Code", pObjJobCategoryBO.Code);
            sqlCmd.Parameters.AddWithValue("@Description", pObjJobCategoryBO.Description);
            sqlCmd.Parameters.AddWithValue("@Status", pObjJobCategoryBO.Status);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", pObjJobCategoryBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", pObjJobCategoryBO.ModifiedDate);

            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<JobCategoryBO> lst = new List<JobCategoryBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new JobCategoryBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<JobCategoryBO> DeleteJobCategory(JobCategoryBO pObjJobCategoryBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_jobCategory_delete";
            sqlCmd.Parameters.AddWithValue("@Id", pObjJobCategoryBO.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<JobCategoryBO> lst = new List<JobCategoryBO>();
          
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new JobCategoryBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<JobCategoryBO> LoadJobCategoryById(JobCategoryBO pObjJobCategoryBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_jobCategory_load_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", pObjJobCategoryBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<JobCategoryBO> lst = new List<JobCategoryBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new JobCategoryBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),
                        Status = Convert.ToInt32(dr["Status"].ToString()),

                    });
                }

            }
            return lst;
        }
    }
}