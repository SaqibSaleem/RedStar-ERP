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
    public class CmsComplaintCategoryBL
    {
        public List<CmsComplaintCategoryBO> LoadCmsComplaintCategory()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_cms_complaint_category_load";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<CmsComplaintCategoryBO> lst = new List<CmsComplaintCategoryBO>();
          
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new CmsComplaintCategoryBO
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
        public List<CmsComplaintCategoryBO> SaveCmsComplaintCategory(CmsComplaintCategoryBO pObjCmsComplaintCategoryBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_cms_complaint_category_insert";
            sqlCmd.Parameters.AddWithValue("@Code", pObjCmsComplaintCategoryBO.Code);
            sqlCmd.Parameters.AddWithValue("@Name", pObjCmsComplaintCategoryBO.Name);
            sqlCmd.Parameters.AddWithValue("@Description", pObjCmsComplaintCategoryBO.Description);
            sqlCmd.Parameters.AddWithValue("@Status", pObjCmsComplaintCategoryBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", pObjCmsComplaintCategoryBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjCmsComplaintCategoryBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<CmsComplaintCategoryBO> lst = new List<CmsComplaintCategoryBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new CmsComplaintCategoryBO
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
        public List<CmsComplaintCategoryBO> UpdateCmsComplaintCategory(CmsComplaintCategoryBO pObjCmsComplaintCategoryBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_cms_complaint_category_Update";
            sqlCmd.Parameters.AddWithValue("@Id", pObjCmsComplaintCategoryBO.Id);
            sqlCmd.Parameters.AddWithValue("@Name", pObjCmsComplaintCategoryBO.Name);
            sqlCmd.Parameters.AddWithValue("@Code", pObjCmsComplaintCategoryBO.Code);
            sqlCmd.Parameters.AddWithValue("@Description", pObjCmsComplaintCategoryBO.Description);
            sqlCmd.Parameters.AddWithValue("@Status", pObjCmsComplaintCategoryBO.Status);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", pObjCmsComplaintCategoryBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", pObjCmsComplaintCategoryBO.ModifiedDate);

            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<CmsComplaintCategoryBO> lst = new List<CmsComplaintCategoryBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new CmsComplaintCategoryBO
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
        public List<CmsComplaintCategoryBO> DeleteCmsComplaintCategory(CmsComplaintCategoryBO pObjCmsComplaintCategoryBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_cms_complaint_category_delete";
            sqlCmd.Parameters.AddWithValue("@Id", pObjCmsComplaintCategoryBO.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<CmsComplaintCategoryBO> lst = new List<CmsComplaintCategoryBO>();
         
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new CmsComplaintCategoryBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                    });
                }

            }
            return lst;
        }
        public List<CmsComplaintCategoryBO> LoadCmsComplaintCategoryById(CmsComplaintCategoryBO pObjCmsComplaintCategoryBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_cms_complaint_category_Load_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", pObjCmsComplaintCategoryBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<CmsComplaintCategoryBO> lst = new List<CmsComplaintCategoryBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new CmsComplaintCategoryBO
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
        public DataTable LoadCmsComplaintCategories()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_cms_complaint_category_load";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            return dt;
        }
    }
}