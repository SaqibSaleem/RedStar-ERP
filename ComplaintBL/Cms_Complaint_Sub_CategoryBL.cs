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
    public class Cms_Complaint_Sub_CategoryBL
    {
        public List<Cms_Complaint_Sub_CategoryBO> LoadComplaint_Sub_Category()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_cms_complaint_sub_category_load";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<Cms_Complaint_Sub_CategoryBO> lst = new List<Cms_Complaint_Sub_CategoryBO>();
          
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new Cms_Complaint_Sub_CategoryBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        Description = dr["Description"].ToString(),
                        CategoryName = dr["CategoryName"].ToString(),
                        CategoryId = Convert.ToInt32(dr["CategoryId"].ToString())
                    });
                }

            }
            return lst;
        }
        public List<Cms_Complaint_Sub_CategoryBO> SaveComplaint_Sub_Category(Cms_Complaint_Sub_CategoryBO objCms_Complaint_Sub_CategoryBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_cms_complaint_sub_category_insert";

            sqlCmd.Parameters.AddWithValue("@CategoryId", objCms_Complaint_Sub_CategoryBO.CategoryId);
            sqlCmd.Parameters.AddWithValue("@Code", objCms_Complaint_Sub_CategoryBO.Code);
            sqlCmd.Parameters.AddWithValue("@Name", objCms_Complaint_Sub_CategoryBO.Name);
            sqlCmd.Parameters.AddWithValue("@Status", objCms_Complaint_Sub_CategoryBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", objCms_Complaint_Sub_CategoryBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", objCms_Complaint_Sub_CategoryBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@Description", objCms_Complaint_Sub_CategoryBO.Description);
            sqlCmd.Parameters.AddWithValue("@CategoryName", objCms_Complaint_Sub_CategoryBO.CategoryName);

            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<Cms_Complaint_Sub_CategoryBO> lst = new List<Cms_Complaint_Sub_CategoryBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new Cms_Complaint_Sub_CategoryBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        CategoryName = dr["CategoryName"].ToString(),
                        CategoryId = Convert.ToInt32(dr["CategoryId"].ToString())
                    });
                }

            }
            return lst;
        }
        public List<Cms_Complaint_Sub_CategoryBO> UpdateComplaint_Sub_Category(Cms_Complaint_Sub_CategoryBO objCms_Complaint_Sub_CategoryBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_cms_complaint_sub_category_Update";
            sqlCmd.Parameters.AddWithValue("@Id", objCms_Complaint_Sub_CategoryBO.Id);
            sqlCmd.Parameters.AddWithValue("@Code", objCms_Complaint_Sub_CategoryBO.Code);
            sqlCmd.Parameters.AddWithValue("@Name", objCms_Complaint_Sub_CategoryBO.Name);
            sqlCmd.Parameters.AddWithValue("@Status", objCms_Complaint_Sub_CategoryBO.Status);
            sqlCmd.Parameters.AddWithValue("@Description", objCms_Complaint_Sub_CategoryBO.Description);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", objCms_Complaint_Sub_CategoryBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", objCms_Complaint_Sub_CategoryBO.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@CategoryId", objCms_Complaint_Sub_CategoryBO.CategoryId);
            sqlCmd.Parameters.AddWithValue("@CategoryName", objCms_Complaint_Sub_CategoryBO.CategoryName);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<Cms_Complaint_Sub_CategoryBO> lst = new List<Cms_Complaint_Sub_CategoryBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new Cms_Complaint_Sub_CategoryBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        CategoryName = dr["CategoryName"].ToString(),
                        CategoryId = Convert.ToInt32(dr["CategoryId"].ToString())
                    });
                }

            }
            return lst;
        }
        public List<Cms_Complaint_Sub_CategoryBO> DeleteComplaint_Sub_Category(Cms_Complaint_Sub_CategoryBO objCms_Complaint_Sub_CategoryBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_cms_complaint_sub_category_delete";
            sqlCmd.Parameters.AddWithValue("@Id", objCms_Complaint_Sub_CategoryBO.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<Cms_Complaint_Sub_CategoryBO> lst = new List<Cms_Complaint_Sub_CategoryBO>();
      
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new Cms_Complaint_Sub_CategoryBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<Cms_Complaint_Sub_CategoryBO> LoadComplaint_Sub_CategoryById(Cms_Complaint_Sub_CategoryBO objCms_Complaint_Sub_CategoryBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_cms_complaint_sub_category_load_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", objCms_Complaint_Sub_CategoryBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<Cms_Complaint_Sub_CategoryBO> lst = new List<Cms_Complaint_Sub_CategoryBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new Cms_Complaint_Sub_CategoryBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),
                        Status = Convert.ToInt32(dr["Status"].ToString()),
                        CategoryName = dr["CategoryName"].ToString(),
                        CategoryId = Convert.ToInt32(dr["CategoryId"].ToString())
                    });
                }

            }
            return lst;
        }
    }
}