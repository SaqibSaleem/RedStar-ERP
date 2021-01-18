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
    public class ResidentComplaintRegisterBL
    {
        public DataTable SaveResidentComplaintRegister(ResidentComplaintRegisterBO objResidentComplaintRegisterBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_resident_complaint_insert";

            sqlCmd.Parameters.AddWithValue("@ResidentId", objResidentComplaintRegisterBO.ResidentId);
            sqlCmd.Parameters.AddWithValue("@ResidentNo", objResidentComplaintRegisterBO.ResidentNo);
            sqlCmd.Parameters.AddWithValue("@ComplaintTypeId", objResidentComplaintRegisterBO.ComplaintTypeId);
            sqlCmd.Parameters.AddWithValue("@ComplaintTypeName", objResidentComplaintRegisterBO.ComplaintTypeName);
            sqlCmd.Parameters.AddWithValue("@DepartmentId", objResidentComplaintRegisterBO.DepartmentId);
            sqlCmd.Parameters.AddWithValue("@DepartmentName", objResidentComplaintRegisterBO.DepartmentName);
            sqlCmd.Parameters.AddWithValue("@CategoryId", objResidentComplaintRegisterBO.CategoryId);
            sqlCmd.Parameters.AddWithValue("@CategoryName", objResidentComplaintRegisterBO.CategoryName);
            sqlCmd.Parameters.AddWithValue("@SubCategoryId", objResidentComplaintRegisterBO.SubCategoryId);
            sqlCmd.Parameters.AddWithValue("@SubCategoryName", objResidentComplaintRegisterBO.SubCategoryName);
            sqlCmd.Parameters.AddWithValue("@NatureId", objResidentComplaintRegisterBO.NatureId);
            sqlCmd.Parameters.AddWithValue("@NatureName", objResidentComplaintRegisterBO.NatureName);
            sqlCmd.Parameters.AddWithValue("@ComplaintDate", objResidentComplaintRegisterBO.ComplaintDate);
            sqlCmd.Parameters.AddWithValue("@Description", objResidentComplaintRegisterBO.Description);
            sqlCmd.Parameters.AddWithValue("@Status", 0);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", objResidentComplaintRegisterBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", objResidentComplaintRegisterBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<ResidentComplaintRegisterBO> lst = new List<ResidentComplaintRegisterBO>();
            objMSSQLDBHandler.Close();
            return dt;
        }
        // For Varification
        public List<ResidentComplaintRegisterBO> LoadResidentComplaintRequest()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_resident_complaint_verification_lookup_load";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<ResidentComplaintRegisterBO> lst = new List<ResidentComplaintRegisterBO>();

            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ResidentComplaintRegisterBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        ResidentNo = dr["ResidentNo"].ToString(),
                        ComplaintTypeName = dr["ComplaintTypeName"].ToString(),
                        DepartmentName = dr["DepartmentName"].ToString(),
                        CategoryName = dr["CategoryName"].ToString(),
                        NatureName = dr["NatureName"].ToString(),
                        ComplaintDate =Convert.ToDateTime(dr["ComplaintDate"].ToString()),
                        sStatus = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public DataTable LoadResidentComplaintUpdateLookup(ResidentComplaintRegisterBO objResidentComplaintRegisterBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_resident_complaint_varification_update_lookup";
            sqlCmd.Parameters.AddWithValue("@Id", objResidentComplaintRegisterBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            return dt;
        }
        public List<ResidentComplaintRegisterBO> UpdateResidentComplaintRequest(ResidentComplaintRegisterBO pObjResidentComplaintRegisterBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_resident_complaint_verify";
            sqlCmd.Parameters.AddWithValue("@Id", pObjResidentComplaintRegisterBO.Id);
            sqlCmd.Parameters.AddWithValue("@Status", pObjResidentComplaintRegisterBO.Status);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", pObjResidentComplaintRegisterBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", pObjResidentComplaintRegisterBO.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<ResidentComplaintRegisterBO> lst = new List<ResidentComplaintRegisterBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ResidentComplaintRegisterBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        sStatus = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
    }
}