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
    public class BusinessTypeBL
    {
        public List<BusinessTypeBO> LoadBusiness()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_load_business_type";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<BusinessTypeBO> lst = new List<BusinessTypeBO>();
            
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new BusinessTypeBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        BusinessTypeName = dr["BusinessTypeName"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),

                    });
                }

            }
            return lst;
        }
        public List<BusinessTypeBO> SaveBusiness(BusinessTypeBO pObjBusinessTypeBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_insert_business_type";

            sqlCmd.Parameters.AddWithValue("@BusinessTypeName", pObjBusinessTypeBO.BusinessTypeName);
            sqlCmd.Parameters.AddWithValue("@Description", pObjBusinessTypeBO.Description);
            sqlCmd.Parameters.AddWithValue("@Status", pObjBusinessTypeBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", pObjBusinessTypeBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjBusinessTypeBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", pObjBusinessTypeBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", pObjBusinessTypeBO.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<BusinessTypeBO> lst = new List<BusinessTypeBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new BusinessTypeBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        BusinessTypeName = dr["BusinessTypeName"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),

                    });
                }

            }
            return lst;
        }
        public List<BusinessTypeBO> UpdateBusiness(BusinessTypeBO pObjBusinessTypeBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_Update_business_type";
            sqlCmd.Parameters.AddWithValue("@Id", pObjBusinessTypeBO.Id);
            sqlCmd.Parameters.AddWithValue("@BusinessTypeName", pObjBusinessTypeBO.BusinessTypeName);

            sqlCmd.Parameters.AddWithValue("@Description", pObjBusinessTypeBO.Description);
            sqlCmd.Parameters.AddWithValue("@Status", pObjBusinessTypeBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", pObjBusinessTypeBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjBusinessTypeBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", pObjBusinessTypeBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", pObjBusinessTypeBO.ModifiedDate);

            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<BusinessTypeBO> lst = new List<BusinessTypeBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new BusinessTypeBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        BusinessTypeName = dr["BusinessTypeName"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<BusinessTypeBO> DeleteBusiness(BusinessTypeBO pObjBusinessTypeBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_delete_business_type";
            sqlCmd.Parameters.AddWithValue("@Id", pObjBusinessTypeBO.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<BusinessTypeBO> lst = new List<BusinessTypeBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new BusinessTypeBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<BusinessTypeBO> LoadBusinessById(BusinessTypeBO pObjBusinessTypeBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_load_business_type_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", pObjBusinessTypeBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<BusinessTypeBO> lst = new List<BusinessTypeBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new BusinessTypeBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        BusinessTypeName = dr["BusinessTypeName"].ToString(),
                        Description = dr["Description"].ToString(),
                        Status = Convert.ToInt32(dr["Status"].ToString()),

                    });
                }

            }
            return lst;
        }
    }
}