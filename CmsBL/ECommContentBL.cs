using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using DBConnect.Models.DL.DataAccess;
using System.Data.SqlClient;
using System.Data;
using CmsBO;

namespace CmsBL
{
    public class ECommContentBL
    {
        public List<ECommContentBO> LoadECommContent()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_ecomm_content_load";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<ECommContentBO> lst = new List<ECommContentBO>();

            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ECommContentBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),
                        ContentTypeId = Convert.ToInt32(dr["ContentTypeId"].ToString()),
                        ContentTypeName = dr["ContentTypeName"].ToString(),
                        sStatus = dr["Status"].ToString()


                    });
                }

            }
            return lst;
        }
        public List<ECommContentBO> SaveECommContent(ECommContentBO objECommContentBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_ecomm_content_insert";

            sqlCmd.Parameters.AddWithValue("@Code", objECommContentBO.Code);
            sqlCmd.Parameters.AddWithValue("@Name", objECommContentBO.Name);
            sqlCmd.Parameters.AddWithValue("@Description", objECommContentBO.Description);
            sqlCmd.Parameters.AddWithValue("@ContentTypeId", objECommContentBO.ContentTypeId);
            sqlCmd.Parameters.AddWithValue("@ContentTypeName", objECommContentBO.ContentTypeName);
            sqlCmd.Parameters.AddWithValue("@Status", objECommContentBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", objECommContentBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", objECommContentBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<ECommContentBO> lst = new List<ECommContentBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ECommContentBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),
                        ContentTypeId = Convert.ToInt32(dr["ContentTypeId"].ToString()),
                        ContentTypeName = dr["ContentTypeName"].ToString(),
                        sStatus = dr["Status"].ToString()
                    });
                }

            }
            return lst;
        }
        public List<ECommContentBO> UpdateECommContent(ECommContentBO objECommContentBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_ecomm_content_Update";
            sqlCmd.Parameters.AddWithValue("@Id", objECommContentBO.Id);
            sqlCmd.Parameters.AddWithValue("@Code", objECommContentBO.Code);
            sqlCmd.Parameters.AddWithValue("@Name", objECommContentBO.Name);
            sqlCmd.Parameters.AddWithValue("@Description", objECommContentBO.Description);
            sqlCmd.Parameters.AddWithValue("@ContentTypeId", objECommContentBO.ContentTypeId);
            sqlCmd.Parameters.AddWithValue("@ContentTypeName", objECommContentBO.ContentTypeName);
            sqlCmd.Parameters.AddWithValue("@Status", objECommContentBO.Status);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", objECommContentBO.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", objECommContentBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<ECommContentBO> lst = new List<ECommContentBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ECommContentBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),
                        ContentTypeId = Convert.ToInt32(dr["ContentTypeId"].ToString()),
                        ContentTypeName = dr["ContentTypeName"].ToString(),
                        sStatus = dr["Status"].ToString()

                    });
                }

            }
            return lst;
        }
        public List<ECommContentBO> DeleteECommContent(ECommContentBO objECommContentBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_ecomm_content_delete";
            sqlCmd.Parameters.AddWithValue("@Id", objECommContentBO.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<ECommContentBO> lst = new List<ECommContentBO>();

            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ECommContentBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<ECommContentBO> LoadECommContentById(ECommContentBO objECommContentBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_ecomm_content_load_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", objECommContentBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<ECommContentBO> lst = new List<ECommContentBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ECommContentBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),
                        ContentTypeId = Convert.ToInt32(dr["ContentTypeId"].ToString()),
                        ContentTypeName = dr["ContentTypeName"].ToString(),
                        Status = Convert.ToInt32(dr["Status"].ToString())
                    });
                }

            }
            return lst;
        }
        public DataSet LoadECommContentLookup()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataSet ds = new DataSet();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_ecomm_content_lookup";
            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);

            objMSSQLDBHandler.Close();
            return ds;
        }
        public DataSet LoadECommContentLookupAboutUs()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataSet ds = new DataSet();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_ecomm_content_load_about_us";
            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);

            objMSSQLDBHandler.Close();
            return ds;
        }
        public DataTable LoadWebECommContentById(ECommContentBO objECommContentBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_ecomm_content_load_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", objECommContentBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            return dt;
        }
        }
}