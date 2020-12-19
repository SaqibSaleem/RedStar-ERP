using DBConnect.Models.DL.DataAccess;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using ResidentbBO;
using System.Data;

namespace ResidentsBL
{
    public class ResidentInterestBL
    {
        public List<ResidentInterestBO> LoadResidentInterest()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_resident_register_interest_load";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<ResidentInterestBO> lst = new List<ResidentInterestBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ResidentInterestBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        ResidentId = Convert.ToInt32(dr["ResidentId"].ToString()),
                        ResidentNo = dr["ResidentNo"].ToString(),
                        InterestName = dr["InterestName"].ToString(),
                        InterestId = Convert.ToInt32(dr["InterestId"].ToString())
                    });
                }

            }
            return lst;
        }
        public List<ResidentInterestBO> SaveResidentInterest(ResidentInterestBO objResidentInterestBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_resident_register_interest_insert";

            sqlCmd.Parameters.AddWithValue("@ResidentId", objResidentInterestBO.ResidentId);
            sqlCmd.Parameters.AddWithValue("@ResidentNo", objResidentInterestBO.ResidentNo);
            sqlCmd.Parameters.AddWithValue("@InterestName", objResidentInterestBO.InterestName);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", objResidentInterestBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", objResidentInterestBO.CreatedDate);

            sqlCmd.Parameters.AddWithValue("@InterestId", objResidentInterestBO.InterestId);

            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<ResidentInterestBO> lst = new List<ResidentInterestBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ResidentInterestBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        ResidentId = Convert.ToInt32(dr["ResidentId"].ToString()),
                        ResidentNo = dr["ResidentNo"].ToString(),
                        InterestName = dr["InterestName"].ToString(),
                        InterestId = Convert.ToInt32(dr["InterestId"].ToString())
                    });
                }

            }
            return lst;
        }
        public List<ResidentInterestBO> UpdateResidentInterest(ResidentInterestBO objResidentInterestBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_resident_register_interest_Update";
            sqlCmd.Parameters.AddWithValue("@Id", objResidentInterestBO.Id);
            sqlCmd.Parameters.AddWithValue("@ResidentId", objResidentInterestBO.ResidentId);
            sqlCmd.Parameters.AddWithValue("@ResidentNo", objResidentInterestBO.ResidentNo);
            sqlCmd.Parameters.AddWithValue("@InterestName", objResidentInterestBO.InterestName);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", objResidentInterestBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", objResidentInterestBO.ModifiedDate);

            sqlCmd.Parameters.AddWithValue("@InterestId", objResidentInterestBO.InterestId);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<ResidentInterestBO> lst = new List<ResidentInterestBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ResidentInterestBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        ResidentId = Convert.ToInt32(dr["ResidentId"].ToString()),
                        ResidentNo = dr["ResidentNo"].ToString(),
                        InterestName = dr["InterestName"].ToString(),
                        InterestId = Convert.ToInt32(dr["InterestId"].ToString())
                    });
                }

            }
            return lst;
        }
        public List<ResidentInterestBO> DeleteResidentInterest(ResidentInterestBO objResidentInterestBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_resident_register_interest_delete";
            sqlCmd.Parameters.AddWithValue("@Id", objResidentInterestBO.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<ResidentInterestBO> lst = new List<ResidentInterestBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ResidentInterestBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<ResidentInterestBO> LoadResidentInterestBy(ResidentInterestBO objResidentInterestBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_resident_register_interest_load_By_Resident";
            sqlCmd.Parameters.AddWithValue("@ResidentId", objResidentInterestBO.ResidentId);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<ResidentInterestBO> lst = new List<ResidentInterestBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ResidentInterestBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        ResidentId = Convert.ToInt32(dr["ResidentId"].ToString()),
                        ResidentNo = dr["ResidentNo"].ToString(),
                        InterestName = dr["InterestName"].ToString(),
                        InterestId = Convert.ToInt32(dr["InterestId"].ToString())
                    });
                }

            }
            return lst;
        }
        public DataSet LoadResidentInterestLookup()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataSet ds = new DataSet();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_resident_register_interest_lookup";

            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);

            objMSSQLDBHandler.Close();
            return ds;
        }
    }
}