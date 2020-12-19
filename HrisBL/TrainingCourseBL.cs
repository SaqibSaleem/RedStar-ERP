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
    public class TrainingCourseBL
    {
        public List<TrainingCourseBO> Load_Training_Course()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_load_Training_Course";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<TrainingCourseBO> lst = new List<TrainingCourseBO>();

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new TrainingCourseBO
                    {
                        Id = Convert.ToInt64(dr["Id"].ToString()),
                        EmployeeId = Convert.ToInt32(dr["EmployeeId"].ToString()),
                        CourseId = Convert.ToInt32(dr["CourseId"].ToString()),
                        FromDate = Convert.ToDateTime(dr["FromDate"].ToString()),
                        ToDate = Convert.ToDateTime(dr["ToDate"].ToString()),
                        Remarks = dr["Remarks"].ToString(),
                        Status = Convert.ToInt32(dr["Status"].ToString()),
                        CreatedDate = Convert.ToDateTime(dr["CreatedDate"].ToString()),
                    }
                        );
                }
            }
            return lst;
        }
        public List<TrainingCourseBO> Save_Training_Course(TrainingCourseBO pObjTrainingCourseBO)
        {
            SqlConnection ObjMSSQLHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_att_insert_training_course";
            sqlCmd.Parameters.AddWithValue("@EmployeeId", pObjTrainingCourseBO.EmployeeId);
            sqlCmd.Parameters.AddWithValue("@CourseId", pObjTrainingCourseBO.CourseId);
            sqlCmd.Parameters.AddWithValue("@FromDate", pObjTrainingCourseBO.FromDate);
            sqlCmd.Parameters.AddWithValue("@ToDate", pObjTrainingCourseBO.ToDate);
            sqlCmd.Parameters.AddWithValue("@Remarks", pObjTrainingCourseBO.Remarks);
            sqlCmd.Parameters.AddWithValue("@Status", pObjTrainingCourseBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjTrainingCourseBO.CreatedDate);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<TrainingCourseBO> lst = new List<TrainingCourseBO>();
            ObjMSSQLHandler.Close();
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new TrainingCourseBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        EmployeeId = Convert.ToInt32(dr["EmployeeId"].ToString()),
                        CourseId = Convert.ToInt32(dr["CourseId"].ToString()),
                        FromDate = Convert.ToDateTime(dr["FromDate"].ToString()),
                        ToDate = Convert.ToDateTime(dr["ToDate"].ToString()),
                        Remarks = dr["Remarks"].ToString(),
                        Status = Convert.ToInt32(dr["Status"].ToString()),
                        CreatedDate = Convert.ToDateTime(dr["CreatedDate"].ToString()),
                    });


                }
            }
            return lst;
        }
        public List<TrainingCourseBO> UpdateTrainingCourse(TrainingCourseBO objTrainingCourse)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_att_update_TrainingCourse";
            sqlCmd.Parameters.AddWithValue("@Id", objTrainingCourse.Id);
            sqlCmd.Parameters.AddWithValue("@EmployeeId", objTrainingCourse.EmployeeId);
            sqlCmd.Parameters.AddWithValue("@CourseId", objTrainingCourse.CourseId);
            sqlCmd.Parameters.AddWithValue("@FromDate", objTrainingCourse.FromDate);
            sqlCmd.Parameters.AddWithValue("@ToDate", objTrainingCourse.ToDate);
            sqlCmd.Parameters.AddWithValue("@Remarks", objTrainingCourse.Remarks);
            sqlCmd.Parameters.AddWithValue("@Status", objTrainingCourse.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", objTrainingCourse.CreatedDate);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<TrainingCourseBO> lst = new List<TrainingCourseBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new TrainingCourseBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        EmployeeId = Convert.ToInt32(dr["EmployeeId"].ToString()),
                        CourseId = Convert.ToInt32(dr["CourseId"].ToString()),
                        FromDate = Convert.ToDateTime(dr["FromDate"].ToString()),
                        ToDate = Convert.ToDateTime(dr["ToDate"].ToString()),
                        Remarks = dr["Remarks"].ToString(),
                        Status = Convert.ToInt32(dr["Status"].ToString()),
                        CreatedDate = Convert.ToDateTime(dr["CreatedDate"].ToString()),

                    }
                        );

                }
            }
            return lst;
        }
        public List<TrainingCourseBO> DeleteTrainingCourse(TrainingCourseBO objTrainingCourse)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_delete_Training_Course";
            sqlCmd.Parameters.AddWithValue("@Id", objTrainingCourse.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<TrainingCourseBO> lst = new List<TrainingCourseBO>();
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new TrainingCourseBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                    });
                }
            }
            return lst;

        }
        public List<TrainingCourseBO> LoadTrainingCourseById(TrainingCourseBO objTrainingCourse)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_att_load_Training_Course_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", objTrainingCourse.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<TrainingCourseBO> lst = new List<TrainingCourseBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new TrainingCourseBO
                    {
                        Id = Convert.ToInt64(dr["Id"].ToString()),
                        EmployeeId = Convert.ToInt32(dr["EmployeeId"].ToString()),
                        CourseId = Convert.ToInt32(dr["CourseId"].ToString()),
                        FromDate = Convert.ToDateTime(dr["FromDate"].ToString()),
                        ToDate = Convert.ToDateTime(dr["ToDate"].ToString()),
                        Remarks = dr["Remarks"].ToString(),
                        Status = Convert.ToInt32(dr["Status"].ToString()),
                        CreatedDate = Convert.ToDateTime(dr["CreatedDate"].ToString()),
                    });
                }

            }
            return lst;
        }
    }
}