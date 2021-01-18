using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using DBConnect.Models.DL.DataAccess;
using System.Data.SqlClient;
using System.Data;
using ResidentbBO;
namespace ResidentsBL
{
    public class ResSecFormBL
    {

        public List<ResSecFormBO> LoadResSecForm()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_resident_SecRegForm_load";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<ResSecFormBO> lst = new List<ResSecFormBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ResSecFormBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        MobileNo = dr["MobileNo"].ToString(),
                        ResidentNo = dr["ResidentNo"].ToString(),
                        ResidentId = Convert.ToInt32(dr["ResidentId"].ToString()),
                        RelationName = dr["RelationName"].ToString(),
                        RelationId = Convert.ToInt32(dr["RelationId"].ToString()),
                        CnicFront = dr["CnicFront"].ToString(),
                        CnicBack = dr["CnicBack"].ToString()
                    });
                }

            }
            return lst;
        }
        public DataTable SaveResSecForm(ResSecFormBO objResSecFormBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_resident_SecRegForm_insert";

            sqlCmd.Parameters.AddWithValue("@ResidentId", objResSecFormBO.ResidentId);
            sqlCmd.Parameters.AddWithValue("@ResidentNo", objResSecFormBO.ResidentNo);
            sqlCmd.Parameters.AddWithValue("@RelationId", objResSecFormBO.RelationId);
            sqlCmd.Parameters.AddWithValue("@RelationName", objResSecFormBO.RelationName);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", objResSecFormBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", objResSecFormBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@MobileNo", objResSecFormBO.MobileNo);
            sqlCmd.Parameters.AddWithValue("@CnicFront", objResSecFormBO.CnicFront);
            sqlCmd.Parameters.AddWithValue("@CnicBack", objResSecFormBO.CnicBack);
            sqlCmd.Parameters.AddWithValue("@Status",0);

            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<ResSecFormBO> lst = new List<ResSecFormBO>();
            objMSSQLDBHandler.Close();
            
            return dt;
        }
        public List<ResSecFormBO> UpdateResSecForm(ResSecFormBO objResSecFormBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_resident_SecRegForm_update";
            sqlCmd.Parameters.AddWithValue("@Id", objResSecFormBO.Id);
            sqlCmd.Parameters.AddWithValue("@ResidentId", objResSecFormBO.ResidentId);
            sqlCmd.Parameters.AddWithValue("@ResidentNo", objResSecFormBO.ResidentNo);
            sqlCmd.Parameters.AddWithValue("@RelationId", objResSecFormBO.RelationId);
            sqlCmd.Parameters.AddWithValue("@RelationName", objResSecFormBO.RelationName);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", objResSecFormBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", objResSecFormBO.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@MobileNo", objResSecFormBO.MobileNo);
            sqlCmd.Parameters.AddWithValue("@CnicFront", objResSecFormBO.CnicFront);
            sqlCmd.Parameters.AddWithValue("@CnicBack", objResSecFormBO.CnicBack);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<ResSecFormBO> lst = new List<ResSecFormBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ResSecFormBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        MobileNo = dr["MobileNo"].ToString(),
                        ResidentNo = dr["ResidentNo"].ToString(),
                        ResidentId = Convert.ToInt32(dr["ResidentId"].ToString()),
                        RelationName = dr["RelationName"].ToString(),
                        RelationId = Convert.ToInt32(dr["RelationId"].ToString()),
                        CnicFront = dr["CnicFront"].ToString(),
                        CnicBack = dr["CnicBack"].ToString()
                    });
                }

            }
            return lst;
        }
        public List<ResSecFormBO> DeleteResSecForm(ResSecFormBO objResSecFormBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_resident_SecRegForm_delete";
            sqlCmd.Parameters.AddWithValue("@Id", objResSecFormBO.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<ResSecFormBO> lst = new List<ResSecFormBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ResSecFormBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<ResSecFormBO> LoadResSecFormById(ResSecFormBO objResSecFormBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_resident_SecRegForm_load_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", objResSecFormBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<ResSecFormBO> lst = new List<ResSecFormBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ResSecFormBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                    });
                }

            }
            return lst;
        }
        // For Verification
        public List<ResSecFormBO> LoadResSecFormRequest()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_resident_secondary_verification_lookup_load";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<ResSecFormBO> lst = new List<ResSecFormBO>();

            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ResSecFormBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        ResidentNo = dr["ResidentNo"].ToString(),
                        RelationName = dr["RelationName"].ToString(),
                        MobileNo = dr["MobileNo"].ToString(),
                        sStatus = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public DataTable LoadResSecFormUpdateLookup(ResSecFormBO objResSecFormBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_resident_secondary_varification_update_lookup";
            sqlCmd.Parameters.AddWithValue("@Id", objResSecFormBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            return dt;
        }
        public List<ResSecFormBO> UpdateResSecFormRequest(ResSecFormBO pObjResSecFormBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_resident_secondary_verify";
            sqlCmd.Parameters.AddWithValue("@Id", pObjResSecFormBO.Id);
            sqlCmd.Parameters.AddWithValue("@Status", pObjResSecFormBO.Status);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", pObjResSecFormBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", pObjResSecFormBO.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<ResSecFormBO> lst = new List<ResSecFormBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ResSecFormBO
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