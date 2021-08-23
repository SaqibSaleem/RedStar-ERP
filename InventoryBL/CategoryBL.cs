using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.SqlClient;
using System.Data;
using InventoryBO;
using DBConnect.Models.DL.DataAccess;
using Dapper;
using DBConnect;
namespace InventoryBL
{
    public class CategoryBL
    {
        public SqlConnection con;
        //To Handle connection related activities      
        private void connection()
        {
            // string constr = ConfigurationManager.ConnectionStrings["SqlConn"].ToString();
            con = new SqlConnection(@"server=" + Common.strLocalDBHost + ";database=" + Common.strLocalDBName + ";uid=" + Common.strLocalDBUser + ";pwd=" + Common.strLocalDBPassword);
            // con = new SqlConnection(constr);
        }
        static string strConnectionString = @"server=" + Common.strLocalDBHost + ";database=" + Common.strLocalDBName + ";uid=" + Common.strLocalDBUser + ";pwd=" + Common.strLocalDBPassword;

        public List<CategoryBO> SaveCategory(CategoryBO objCategoryBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_insert_category";
            sqlCmd.Parameters.AddWithValue("@Code", objCategoryBO.Code);
            sqlCmd.Parameters.AddWithValue("@Name", objCategoryBO.Name);
            sqlCmd.Parameters.AddWithValue("@Description", objCategoryBO.Description);
            sqlCmd.Parameters.AddWithValue("@Status", objCategoryBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", objCategoryBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", objCategoryBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", objCategoryBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", objCategoryBO.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            sqlCmd.Parameters.AddWithValue("@ParentCategoryId", objCategoryBO.ParentCategoryId);
            sqlCmd.Parameters.AddWithValue("@ParentCategoryName", objCategoryBO.ParentCategoryName);
            sqlCmd.Parameters.AddWithValue("@Picture", objCategoryBO.Picture);
            sqlCmd.Parameters.AddWithValue("@AvailableForECom", objCategoryBO.AvailableForECom);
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
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        ParentCategoryId = Convert.ToInt32(dr["ParentCategoryId"].ToString()),
                        ParentCategoryName = dr["ParentCategoryName"].ToString(),
                        Picture = dr["Picture"].ToString(),
                        CategoryLevel = Convert.ToInt32(dr["CategoryLevel"].ToString())
                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<CategoryBO> LoadCategory()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_load_category";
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
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        ParentCategoryId = Convert.ToInt32(dr["ParentCategoryId"].ToString()),
                        ParentCategoryName = dr["ParentCategoryName"].ToString(),
                        Picture = dr["Picture"].ToString(),
                        CategoryLevel = Convert.ToInt32(dr["CategoryLevel"].ToString())
                    });
                }

            }
            return lst;
        }
        public DataTable LoadDtCategoryStatus(CategoryBO pObjCategoryBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_load_category_with_status";
            sqlCmd.Parameters.AddWithValue("@Status", pObjCategoryBO.Status);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            return dt;
        }
        public List<CategoryBO> DeleteCategory(CategoryBO pObjCategoryBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_delete_category";
            sqlCmd.Parameters.AddWithValue("@Id", pObjCategoryBO.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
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
            sqlCmd.CommandText = "usp_inv_load_category_By_Id";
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
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),
                        Status = Convert.ToInt32(dr["Status"].ToString()),
                        ParentCategoryId = Convert.ToInt32(dr["ParentCategoryId"].ToString()),
                        ParentCategoryName = dr["ParentCategoryName"].ToString(),
                        Picture = dr["Picture"].ToString(),
                        AvailableForECom = Convert.ToInt32(dr["AvailableForECom"].ToString()),
                        CategoryLevel = Convert.ToInt32(dr["CategoryLevel"].ToString())
                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<CategoryBO> UpdateCategory(CategoryBO objCategoryBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_udpate_category";
            sqlCmd.Parameters.AddWithValue("@Id", objCategoryBO.Id);
            sqlCmd.Parameters.AddWithValue("@Code", objCategoryBO.Code);
            sqlCmd.Parameters.AddWithValue("@Name", objCategoryBO.Name);
            sqlCmd.Parameters.AddWithValue("@Description", objCategoryBO.Description);
            sqlCmd.Parameters.AddWithValue("@Status", objCategoryBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", objCategoryBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", objCategoryBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", objCategoryBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", objCategoryBO.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            sqlCmd.Parameters.AddWithValue("@ParentCategoryId", objCategoryBO.ParentCategoryId);
            sqlCmd.Parameters.AddWithValue("@ParentCategoryName", objCategoryBO.ParentCategoryName);
            sqlCmd.Parameters.AddWithValue("@Picture", objCategoryBO.Picture);
            sqlCmd.Parameters.AddWithValue("@AvailableForECom", objCategoryBO.AvailableForECom);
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
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        ParentCategoryId = Convert.ToInt32(dr["ParentCategoryId"].ToString()),
                        ParentCategoryName = dr["ParentCategoryName"].ToString(),
                        Picture = dr["Picture"].ToString(),
                        CategoryLevel = Convert.ToInt32(dr["CategoryLevel"].ToString())
                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public DataTable LoadActiveCategory()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_load_category";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            return dt;
        }

        public List<CategoryBO> LoadCategoryForMobileApp()
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
 
                parameter.Add("@RptStatus", 1);
              
               //DataTable dt=       co( "usp_hr_load_Zone");

                IList<CategoryBO> TrainingCourseList = con.Query<CategoryBO>("usp_inv_load_category", parameter, commandType: CommandType.StoredProcedure).ToList();


                //IList<SecZoneBO> EmpList = SqlMapper.Query<SecZoneBO>(
                //                   con, "usp_hr_load_Zone_by_Id", parameter).ToList();
                con.Close();
                return TrainingCourseList.ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}