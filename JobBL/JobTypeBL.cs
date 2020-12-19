using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using DBConnect.Models.DL.DataAccess;
using System.Data.SqlClient;
using System.Data;
using JobBO;
namespace JobBL
{
    public class JobTypeBL
    {
        public List<JobTypeBO> LoadJobType()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_jobType_load";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<JobTypeBO> lst = new List<JobTypeBO>();
          
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new JobTypeBO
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
        public List<JobTypeBO> SaveJobType(JobTypeBO pObjJobTypeBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_jobType_insert";
            sqlCmd.Parameters.AddWithValue("@Code", pObjJobTypeBO.Code);
            sqlCmd.Parameters.AddWithValue("@Name", pObjJobTypeBO.Name);
            sqlCmd.Parameters.AddWithValue("@Description", pObjJobTypeBO.Description);
            sqlCmd.Parameters.AddWithValue("@Status", pObjJobTypeBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", pObjJobTypeBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjJobTypeBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<JobTypeBO> lst = new List<JobTypeBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new JobTypeBO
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
        public List<JobTypeBO> UpdateJobType(JobTypeBO pObjJobTypeBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_jobType_Update";
            sqlCmd.Parameters.AddWithValue("@Id", pObjJobTypeBO.Id);
            sqlCmd.Parameters.AddWithValue("@Name", pObjJobTypeBO.Name);
            sqlCmd.Parameters.AddWithValue("@Code", pObjJobTypeBO.Code);
            sqlCmd.Parameters.AddWithValue("@Description", pObjJobTypeBO.Description);
            sqlCmd.Parameters.AddWithValue("@Status", pObjJobTypeBO.Status);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", pObjJobTypeBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", pObjJobTypeBO.ModifiedDate);

            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<JobTypeBO> lst = new List<JobTypeBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new JobTypeBO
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
        public List<JobTypeBO> DeleteJobType(JobTypeBO pObjJobTypeBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_jobType_delete";
            sqlCmd.Parameters.AddWithValue("@Id", pObjJobTypeBO.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<JobTypeBO> lst = new List<JobTypeBO>();
           
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new JobTypeBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<JobTypeBO> LoadJobTypeById(JobTypeBO pObjJobTypeBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_jobType_load__By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", pObjJobTypeBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<JobTypeBO> lst = new List<JobTypeBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new JobTypeBO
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