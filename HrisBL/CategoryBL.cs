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
    public class CategoryBL
    {
        public List<CategoryBO> LoadCategory()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_load_category";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<CategoryBO> lst = new List<CategoryBO>();
          
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new CategoryBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        CategoryName = dr["CategoryName"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),

                    });
                }

            }
            return lst;
        }
        public List<CategoryBO> SaveCategory(CategoryBO pObjCategoryBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_insert_category";

            sqlCmd.Parameters.AddWithValue("@CategoryName", pObjCategoryBO.CategoryName);
            sqlCmd.Parameters.AddWithValue("@Description", pObjCategoryBO.Description);
            sqlCmd.Parameters.AddWithValue("@Status", pObjCategoryBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", pObjCategoryBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjCategoryBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", pObjCategoryBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", pObjCategoryBO.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<CategoryBO> lst = new List<CategoryBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new CategoryBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        CategoryName = dr["CategoryName"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),

                    });
                }

            }
            return lst;
        }
        public List<CategoryBO> UpdateCategory(CategoryBO pObjCategoryBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_Update_category";
            sqlCmd.Parameters.AddWithValue("@Id", pObjCategoryBO.Id);
            sqlCmd.Parameters.AddWithValue("@CategoryName", pObjCategoryBO.CategoryName);

            sqlCmd.Parameters.AddWithValue("@Description", pObjCategoryBO.Description);
            sqlCmd.Parameters.AddWithValue("@Status", pObjCategoryBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", pObjCategoryBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjCategoryBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", pObjCategoryBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", pObjCategoryBO.ModifiedDate);

            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<CategoryBO> lst = new List<CategoryBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new CategoryBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        CategoryName = dr["CategoryName"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<CategoryBO> DeleteCategory(CategoryBO pObjCategoryBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_delete_category";
            sqlCmd.Parameters.AddWithValue("@Id", pObjCategoryBO.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<CategoryBO> lst = new List<CategoryBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new CategoryBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<CategoryBO> LoadCategoryById(CategoryBO pObjCategoryBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_load_category_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", pObjCategoryBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<CategoryBO> lst = new List<CategoryBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new CategoryBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        CategoryName = dr["CategoryName"].ToString(),
                        Description = dr["Description"].ToString(),
                        Status = Convert.ToInt32(dr["Status"].ToString()),

                    });
                }

            }
            return lst;
        }
        public DataTable LoadDataTableCategory()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_load_category";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
           
            return dt;
        }
    }
}