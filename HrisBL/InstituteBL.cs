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
    public class InstituteBL
    {
        public List<InstituteBO> LoadInstitute()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_load_institute";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<InstituteBO> lst = new List<InstituteBO>();
        
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new InstituteBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        InstituteName = dr["InstituteName"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),

                    });
                }

            }
            return lst;
        }
        public List<InstituteBO> SaveInstitute(InstituteBO pObjInstituteBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_insert_institute";

            sqlCmd.Parameters.AddWithValue("@InstituteName", pObjInstituteBO.InstituteName);
            sqlCmd.Parameters.AddWithValue("@Description", pObjInstituteBO.Description);
            sqlCmd.Parameters.AddWithValue("@Status", pObjInstituteBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", pObjInstituteBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjInstituteBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", pObjInstituteBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", pObjInstituteBO.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<InstituteBO> lst = new List<InstituteBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new InstituteBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        InstituteName = dr["InstituteName"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<InstituteBO> UpdateInstitute(InstituteBO pObjInstituteBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_Update_institute";
            sqlCmd.Parameters.AddWithValue("@Id", pObjInstituteBO.Id);
            sqlCmd.Parameters.AddWithValue("@InstituteName", pObjInstituteBO.InstituteName);

            sqlCmd.Parameters.AddWithValue("@Description", pObjInstituteBO.Description);
            sqlCmd.Parameters.AddWithValue("@Status", pObjInstituteBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", pObjInstituteBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjInstituteBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", pObjInstituteBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", pObjInstituteBO.ModifiedDate);

            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<InstituteBO> lst = new List<InstituteBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new InstituteBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        InstituteName = dr["InstituteName"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<InstituteBO> DeleteInstitute(InstituteBO pObjInstituteBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_delete_institute";
            sqlCmd.Parameters.AddWithValue("@Id", pObjInstituteBO.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<InstituteBO> lst = new List<InstituteBO>();
        
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new InstituteBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<InstituteBO> LoadInstituteById(InstituteBO pObjInstituteBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_load_institute_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", pObjInstituteBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<InstituteBO> lst = new List<InstituteBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new InstituteBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        InstituteName = dr["InstituteName"].ToString(),
                        Description = dr["Description"].ToString(),
                        Status = Convert.ToInt32(dr["Status"].ToString()),

                    });
                }

            }
            return lst;
        }

    }
}