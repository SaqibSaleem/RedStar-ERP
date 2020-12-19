using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using DBConnect.Models.DL.DataAccess;
using System.Data.SqlClient;
using System.Data;
using ComplaintBO;
namespace ComplaintBL
{
    public class CmsIncidentCategoryBL
    {
        public List<CmsIncidentCategoryBO> LoadCmsIncidentCategory()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_cms_incident_category_load";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<CmsIncidentCategoryBO> lst = new List<CmsIncidentCategoryBO>();
        
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new CmsIncidentCategoryBO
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
        public List<CmsIncidentCategoryBO> SaveCmsIncidentCategory(CmsIncidentCategoryBO pObjCmsIncidentCategoryBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_cms_incident_category_insert";
            sqlCmd.Parameters.AddWithValue("@Code", pObjCmsIncidentCategoryBO.Code);
            sqlCmd.Parameters.AddWithValue("@Name", pObjCmsIncidentCategoryBO.Name);
            sqlCmd.Parameters.AddWithValue("@Description", pObjCmsIncidentCategoryBO.Description);
            sqlCmd.Parameters.AddWithValue("@Status", pObjCmsIncidentCategoryBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", pObjCmsIncidentCategoryBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjCmsIncidentCategoryBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<CmsIncidentCategoryBO> lst = new List<CmsIncidentCategoryBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new CmsIncidentCategoryBO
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
        public List<CmsIncidentCategoryBO> UpdateCmsIncidentCategory(CmsIncidentCategoryBO pObjCmsIncidentCategoryBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_cms_incident_category_Update";
            sqlCmd.Parameters.AddWithValue("@Id", pObjCmsIncidentCategoryBO.Id);
            sqlCmd.Parameters.AddWithValue("@Name", pObjCmsIncidentCategoryBO.Name);
            sqlCmd.Parameters.AddWithValue("@Code", pObjCmsIncidentCategoryBO.Code);
            sqlCmd.Parameters.AddWithValue("@Description", pObjCmsIncidentCategoryBO.Description);
            sqlCmd.Parameters.AddWithValue("@Status", pObjCmsIncidentCategoryBO.Status);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", pObjCmsIncidentCategoryBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", pObjCmsIncidentCategoryBO.ModifiedDate);

            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<CmsIncidentCategoryBO> lst = new List<CmsIncidentCategoryBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new CmsIncidentCategoryBO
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
        public List<CmsIncidentCategoryBO> DeleteCmsIncidentCategory(CmsIncidentCategoryBO pObjCmsIncidentCategoryBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_cms_incident_category_delete";
            sqlCmd.Parameters.AddWithValue("@Id", pObjCmsIncidentCategoryBO.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<CmsIncidentCategoryBO> lst = new List<CmsIncidentCategoryBO>();
           
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new CmsIncidentCategoryBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                    });
                }

            }
            return lst;
        }
        public List<CmsIncidentCategoryBO> LoadCmsIncidentCategoryById(CmsIncidentCategoryBO pObjCmsIncidentCategoryBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_cms_incident_category_Load_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", pObjCmsIncidentCategoryBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<CmsIncidentCategoryBO> lst = new List<CmsIncidentCategoryBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new CmsIncidentCategoryBO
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
        public DataTable LoadCmsIncidentCategories()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_cms_incident_category_load";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            return dt;
        }
    }
}