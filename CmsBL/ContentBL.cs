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
    public class ContentBL
    {
        public List<ContentBO> LoadContent()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_cms_content_load";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<ContentBO> lst = new List<ContentBO>();

            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ContentBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),
                        CmsTypeId = Convert.ToInt32(dr["CmsTypeId"].ToString()),
                        CmsName = dr["CmsName"].ToString(),
                        sStatus = dr["Status"].ToString()


                    });
                }

            }
            return lst;
        }
        public List<ContentBO> SaveContent(ContentBO objContentBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_cms_content_insert";

            sqlCmd.Parameters.AddWithValue("@Code", objContentBO.Code);
            sqlCmd.Parameters.AddWithValue("@Name", objContentBO.Name);
            sqlCmd.Parameters.AddWithValue("@Description", objContentBO.Description);
            sqlCmd.Parameters.AddWithValue("@CmsTypeId", objContentBO.CmsTypeId);
            sqlCmd.Parameters.AddWithValue("@CmsName", objContentBO.CmsName);
            sqlCmd.Parameters.AddWithValue("@Status", objContentBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", objContentBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", objContentBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<ContentBO> lst = new List<ContentBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ContentBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),
                        CmsTypeId = Convert.ToInt32(dr["CmsTypeId"].ToString()),
                        CmsName = dr["CmsName"].ToString(),
                        sStatus = dr["Status"].ToString()
                    });
                }

            }
            return lst;
        }
        public List<ContentBO> UpdateContent(ContentBO objContentBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_cms_content_Update";
            sqlCmd.Parameters.AddWithValue("@Id", objContentBO.Id);
            sqlCmd.Parameters.AddWithValue("@Code", objContentBO.Code);
            sqlCmd.Parameters.AddWithValue("@Name", objContentBO.Name);
            sqlCmd.Parameters.AddWithValue("@Description", objContentBO.Description);
            sqlCmd.Parameters.AddWithValue("@CmsTypeId", objContentBO.CmsTypeId);
            sqlCmd.Parameters.AddWithValue("@CmsName", objContentBO.CmsName);
            sqlCmd.Parameters.AddWithValue("@Status", objContentBO.Status);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", objContentBO.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", objContentBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<ContentBO> lst = new List<ContentBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ContentBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),
                        CmsTypeId = Convert.ToInt32(dr["CmsTypeId"].ToString()),
                        CmsName = dr["CmsName"].ToString(),
                        sStatus = dr["Status"].ToString()

                    });
                }

            }
            return lst;
        }
        public List<ContentBO> DeleteContent(ContentBO objContentBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_cms_content_delete";
            sqlCmd.Parameters.AddWithValue("@Id", objContentBO.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<ContentBO> lst = new List<ContentBO>();

            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ContentBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<ContentBO> LoadContentById(ContentBO objContentBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_cms_content_load_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", objContentBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<ContentBO> lst = new List<ContentBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ContentBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),
                        CmsTypeId = Convert.ToInt32(dr["CmsTypeId"].ToString()),
                        CmsName = dr["CmsName"].ToString(),
                        Status = Convert.ToInt32(dr["Status"].ToString())
                    });
                }

            }
            return lst;
        }
        public DataSet LoadContentLookup()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataSet ds = new DataSet();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_cms_content_lookup";
            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);

            objMSSQLDBHandler.Close();
            return ds;
        }
        public DataTable LoadHomePageLookup()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_cms_content_HomePage_lookup";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            return dt;
        }
        public DataTable LoadContentDataTableById(ContentBO objContentBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_cms_content_load_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", objContentBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            
            return dt;
        }
    }
}