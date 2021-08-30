using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using DBConnect.Models.DL.DataAccess;
using System.Data.SqlClient;
using System.Data;
using InventoryBO;
using Dapper;
namespace InventoryBL
{
    public class BrandBL
    {
        public SqlConnection con;
        private void connection()
        {
            // string constr = ConfigurationManager.ConnectionStrings["SqlConn"].ToString();
            con = new SqlConnection(@"server=" + Common.strLocalDBHost + ";database=" + Common.strLocalDBName + ";uid=" + Common.strLocalDBUser + ";pwd=" + Common.strLocalDBPassword);
            // con = new SqlConnection(constr);
        }
        static string strConnectionString = @"server=" + Common.strLocalDBHost + ";database=" + Common.strLocalDBName + ";uid=" + Common.strLocalDBUser + ";pwd=" + Common.strLocalDBPassword;


        public List<BrandBO> LoadBrand()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_load_brand";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<BrandBO> lst = new List<BrandBO>();
         
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new BrandBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),
                        Picture = dr["Picture"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<BrandBO> SaveBrand(BrandBO objBrandBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_insert_brand";
            sqlCmd.Parameters.AddWithValue("@Code", objBrandBO.Code);
            sqlCmd.Parameters.AddWithValue("@Name", objBrandBO.Name);
            sqlCmd.Parameters.AddWithValue("@Description", objBrandBO.Description);
            sqlCmd.Parameters.AddWithValue("@Status", objBrandBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", objBrandBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", objBrandBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", objBrandBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", objBrandBO.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            sqlCmd.Parameters.AddWithValue("@Picture", objBrandBO.Picture);
            sqlCmd.Parameters.AddWithValue("@BrandAvailableForECom", objBrandBO.EcomStatus);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<BrandBO> lst = new List<BrandBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new BrandBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),
                        Picture = dr["Picture"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<BrandBO> UpdateBrand(BrandBO objBrandBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_update_brand";
            sqlCmd.Parameters.AddWithValue("@Id", objBrandBO.Id);
            sqlCmd.Parameters.AddWithValue("@Code", objBrandBO.Code);
            sqlCmd.Parameters.AddWithValue("@Name", objBrandBO.Name);
            sqlCmd.Parameters.AddWithValue("@Description", objBrandBO.Description);
            sqlCmd.Parameters.AddWithValue("@Status", objBrandBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", objBrandBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", objBrandBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", objBrandBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", objBrandBO.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            sqlCmd.Parameters.AddWithValue("@Picture", objBrandBO.Picture);
            sqlCmd.Parameters.AddWithValue("@BrandAvailableForECom", objBrandBO.EcomStatus);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<BrandBO> lst = new List<BrandBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new BrandBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),
                        Picture = dr["Picture"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<BrandBO> DeleteBrand(BrandBO objBrandBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_delete_brand";
            sqlCmd.Parameters.AddWithValue("@Id", objBrandBO.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<BrandBO> lst = new List<BrandBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new BrandBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<BrandBO> LoadBrandById(BrandBO objBrandBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_load_brand_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", objBrandBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<BrandBO> lst = new List<BrandBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new BrandBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Picture = dr["Picture"].ToString(),
                        Description = dr["Description"].ToString(),
                        Status = Convert.ToInt32(dr["Status"].ToString()),
                        EcomStatus = Convert.ToInt32(dr["BrandAvailableForECom"].ToString()),
                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public DataTable LoadActiveBrand()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_load_brand";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            return dt;
        }
        public List<BrandBO> LoadBrandForMobileApp()
        {
            try
            {
                connection();
                con.Open();
               

                //DataTable dt=       co( "usp_hr_load_Zone");

                IList<BrandBO> TrainingCourseList = con.Query<BrandBO>("usp_inv_load_brand_fot_mobile", commandType: CommandType.StoredProcedure).ToList();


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