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
    public class IndustryBL
    {
        public List<IndustryBO> LoadIndustry()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_load_industry";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<IndustryBO> lst = new List<IndustryBO>();
         
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new IndustryBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        IndustryName = dr["IndustryName"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),

                    });
                }

            }
            return lst;
        }
        public List<IndustryBO> SaveIndustry(IndustryBO pObjIndustryBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_insert_industry";

            sqlCmd.Parameters.AddWithValue("@IndustryName", pObjIndustryBO.IndustryName);
            sqlCmd.Parameters.AddWithValue("@Description", pObjIndustryBO.Description);
            sqlCmd.Parameters.AddWithValue("@Status", pObjIndustryBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", pObjIndustryBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjIndustryBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", pObjIndustryBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", pObjIndustryBO.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<IndustryBO> lst = new List<IndustryBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new IndustryBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        IndustryName = dr["IndustryName"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<IndustryBO> UpdateIndustry(IndustryBO pObjIndustryBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_Update_industry";
            sqlCmd.Parameters.AddWithValue("@Id", pObjIndustryBO.Id);
            sqlCmd.Parameters.AddWithValue("@IndustryName", pObjIndustryBO.IndustryName);

            sqlCmd.Parameters.AddWithValue("@Description", pObjIndustryBO.Description);
            sqlCmd.Parameters.AddWithValue("@Status", pObjIndustryBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", pObjIndustryBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjIndustryBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", pObjIndustryBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", pObjIndustryBO.ModifiedDate);

            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<IndustryBO> lst = new List<IndustryBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new IndustryBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        IndustryName = dr["IndustryName"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<IndustryBO> DeleteIndustry(IndustryBO pObjIndustryBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_delete_industry";
            sqlCmd.Parameters.AddWithValue("@Id", pObjIndustryBO.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<IndustryBO> lst = new List<IndustryBO>();
        
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new IndustryBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<IndustryBO> LoadIndustryById(IndustryBO pObjIndustryBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_load_industry_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", pObjIndustryBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<IndustryBO> lst = new List<IndustryBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new IndustryBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        IndustryName = dr["IndustryName"].ToString(),
                        Description = dr["Description"].ToString(),
                        Status = Convert.ToInt32(dr["Status"].ToString()),

                    });
                }

            }
            return lst;
        }

    }
}