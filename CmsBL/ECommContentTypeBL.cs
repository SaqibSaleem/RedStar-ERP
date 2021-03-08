using DBConnect.Models.DL.DataAccess;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using CmsBO;
using System.Data;

namespace CmsBL
{
    public class ECommContentTypeBL
    {
        public List<ECommContentTypeBO> LoadECommContentType()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_ecomm_content_type_load";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<ECommContentTypeBO> lst = new List<ECommContentTypeBO>();

            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ECommContentTypeBO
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
        public List<ECommContentTypeBO> SaveECommContentType(ECommContentTypeBO pObjECommContentTypeBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_ecomm_content_type_insert";
            sqlCmd.Parameters.AddWithValue("@Code", pObjECommContentTypeBO.Code);
            sqlCmd.Parameters.AddWithValue("@Name", pObjECommContentTypeBO.Name);
            sqlCmd.Parameters.AddWithValue("@Description", pObjECommContentTypeBO.Description);
            sqlCmd.Parameters.AddWithValue("@Status", pObjECommContentTypeBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", pObjECommContentTypeBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjECommContentTypeBO.CreatedDate);
         
            
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<ECommContentTypeBO> lst = new List<ECommContentTypeBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ECommContentTypeBO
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
        public List<ECommContentTypeBO> UpdateECommContentType(ECommContentTypeBO pObjECommContentTypeBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_ecomm_content_type_update";
            sqlCmd.Parameters.AddWithValue("@Id", pObjECommContentTypeBO.Id);
            sqlCmd.Parameters.AddWithValue("@Code", pObjECommContentTypeBO.Code);
            sqlCmd.Parameters.AddWithValue("@Name", pObjECommContentTypeBO.Name);
            sqlCmd.Parameters.AddWithValue("@Description", pObjECommContentTypeBO.Description);
            sqlCmd.Parameters.AddWithValue("@Status", pObjECommContentTypeBO.Status);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", pObjECommContentTypeBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", pObjECommContentTypeBO.ModifiedDate);

            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<ECommContentTypeBO> lst = new List<ECommContentTypeBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ECommContentTypeBO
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
        public List<ECommContentTypeBO> DeleteECommContentType(ECommContentTypeBO objECommContentTypeBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_usp_ecomm_content_type_delete";
            sqlCmd.Parameters.AddWithValue("@Id", objECommContentTypeBO.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<ECommContentTypeBO> lst = new List<ECommContentTypeBO>();

            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ECommContentTypeBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<ECommContentTypeBO> LoadECommContentTypeById(ECommContentTypeBO objECommContentTypeBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_ecomm_content_type_load_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", objECommContentTypeBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<ECommContentTypeBO> lst = new List<ECommContentTypeBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ECommContentTypeBO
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