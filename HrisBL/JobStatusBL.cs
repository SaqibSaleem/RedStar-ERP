using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using DBConnect.Models.DL.DataAccess;
using System.Data.SqlClient;
using System.Data;
using HrisBO;
namespace HrisBL
{
    public class JobStatusBL
    {
        public List<JobStatusBO> LoadJobStatus()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_job_status_load";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<JobStatusBO> lst = new List<JobStatusBO>();

            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new JobStatusBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),

                    });
                }

            }
            return lst;
        }
        public List<JobStatusBO> SaveJobStatus(JobStatusBO pObjJobStatusBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_job_status_insert";
            sqlCmd.Parameters.AddWithValue("@Name", pObjJobStatusBO.Name);
            sqlCmd.Parameters.AddWithValue("@Description", pObjJobStatusBO.Description);
            sqlCmd.Parameters.AddWithValue("@Status", pObjJobStatusBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", pObjJobStatusBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjJobStatusBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<JobStatusBO> lst = new List<JobStatusBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new JobStatusBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),

                    });
                }

            }
            return lst;
        }
        public List<JobStatusBO> UpdateJobStatus(JobStatusBO pObjJobStatusBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_job_status_Update";
            sqlCmd.Parameters.AddWithValue("@Id", pObjJobStatusBO.Id);
            sqlCmd.Parameters.AddWithValue("@Name", pObjJobStatusBO.Name);
            sqlCmd.Parameters.AddWithValue("@Description", pObjJobStatusBO.Description);
            sqlCmd.Parameters.AddWithValue("@Status", pObjJobStatusBO.Status);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", pObjJobStatusBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", pObjJobStatusBO.ModifiedDate);

            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<JobStatusBO> lst = new List<JobStatusBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new JobStatusBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<JobStatusBO> DeleteJobStatus(JobStatusBO pObjJobStatusBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_job_status_delete";
            sqlCmd.Parameters.AddWithValue("@Id", pObjJobStatusBO.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<JobStatusBO> lst = new List<JobStatusBO>();

            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new JobStatusBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<JobStatusBO> LoadJobStatusById(JobStatusBO pObjJobStatusBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_job_status_load_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", pObjJobStatusBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<JobStatusBO> lst = new List<JobStatusBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new JobStatusBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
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