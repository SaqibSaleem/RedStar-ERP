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
    public class InterestBL
    {
        public List<InterestBO> LoadInterest()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_load_interest";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<InterestBO> lst = new List<InterestBO>();
        
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new InterestBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        InterestName = dr["InterestName"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),

                    });
                }

            }
            return lst;
        }
        public List<InterestBO> SaveInterest(InterestBO pObjInterestBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_insert_interest";

            sqlCmd.Parameters.AddWithValue("@InterestName", pObjInterestBO.InterestName);
            sqlCmd.Parameters.AddWithValue("@Description", pObjInterestBO.Description);
            sqlCmd.Parameters.AddWithValue("@Status", pObjInterestBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", pObjInterestBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjInterestBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", pObjInterestBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", pObjInterestBO.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<InterestBO> lst = new List<InterestBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new InterestBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        InterestName = dr["InterestName"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<InterestBO> UpdateInterest(InterestBO pObjInterestBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_Update_interest";
            sqlCmd.Parameters.AddWithValue("@Id", pObjInterestBO.Id);
            sqlCmd.Parameters.AddWithValue("@InterestName", pObjInterestBO.InterestName);

            sqlCmd.Parameters.AddWithValue("@Description", pObjInterestBO.Description);
            sqlCmd.Parameters.AddWithValue("@Status", pObjInterestBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", pObjInterestBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjInterestBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", pObjInterestBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", pObjInterestBO.ModifiedDate);

            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<InterestBO> lst = new List<InterestBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new InterestBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        InterestName = dr["InterestName"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<InterestBO> DeleteInterest(InterestBO pObjInterestBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_delete_interest";
            sqlCmd.Parameters.AddWithValue("@Id", pObjInterestBO.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<InterestBO> lst = new List<InterestBO>();
        
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new InterestBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<InterestBO> LoadInterestById(InterestBO pObjInterestBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_load_interest_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", pObjInterestBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<InterestBO> lst = new List<InterestBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new InterestBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        InterestName = dr["InterestName"].ToString(),
                        Description = dr["Description"].ToString(),
                        Status = Convert.ToInt32(dr["Status"].ToString()),

                    });
                }

            }
            return lst;
        }
        public DataTable LoadActiveInterest()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_load_interest";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            return dt;
        }
    }
}