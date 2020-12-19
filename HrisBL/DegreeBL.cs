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
    public class DegreeBL
    {
        public List<DegreeBO> LoadDegree()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_load_degree";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<DegreeBO> lst = new List<DegreeBO>();
          
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new DegreeBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        DegreeName = dr["DegreeName"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),

                    });
                }

            }
            return lst;
        }
        public List<DegreeBO> SaveDegree(DegreeBO pObjDegreeBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_insert_degree";

            sqlCmd.Parameters.AddWithValue("@DegreeName", pObjDegreeBO.DegreeName);
            sqlCmd.Parameters.AddWithValue("@Description", pObjDegreeBO.Description);
            sqlCmd.Parameters.AddWithValue("@Status", pObjDegreeBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", pObjDegreeBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjDegreeBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", pObjDegreeBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", pObjDegreeBO.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<DegreeBO> lst = new List<DegreeBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new DegreeBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        DegreeName = dr["DegreeName"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<DegreeBO> UpdateDegree(DegreeBO pObjDegreeBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_Update_degree";
            sqlCmd.Parameters.AddWithValue("@Id", pObjDegreeBO.Id);
            sqlCmd.Parameters.AddWithValue("@DegreeName", pObjDegreeBO.DegreeName);

            sqlCmd.Parameters.AddWithValue("@Description", pObjDegreeBO.Description);
            sqlCmd.Parameters.AddWithValue("@Status", pObjDegreeBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", pObjDegreeBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjDegreeBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", pObjDegreeBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", pObjDegreeBO.ModifiedDate);

            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<DegreeBO> lst = new List<DegreeBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new DegreeBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        DegreeName = dr["DegreeName"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<DegreeBO> DeleteDegree(DegreeBO pObjDegreeBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_delete_degree";
            sqlCmd.Parameters.AddWithValue("@Id", pObjDegreeBO.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<DegreeBO> lst = new List<DegreeBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new DegreeBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<DegreeBO> LoadDegreeById(DegreeBO pObjDegreeBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_load_degree_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", pObjDegreeBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<DegreeBO> lst = new List<DegreeBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new DegreeBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        DegreeName = dr["DegreeName"].ToString(),
                        Description = dr["Description"].ToString(),
                        Status = Convert.ToInt32(dr["Status"].ToString()),

                    });
                }

            }
            return lst;
        }

    }
}