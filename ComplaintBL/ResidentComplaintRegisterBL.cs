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
            sqlCmd.Parameters.AddWithValue("@Status", 1);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", objResidentComplaintRegisterBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", objResidentComplaintRegisterBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<ResidentComplaintRegisterBO> lst = new List<ResidentComplaintRegisterBO>();
            objMSSQLDBHandler.Close();
            return dt;
        }
    }
}