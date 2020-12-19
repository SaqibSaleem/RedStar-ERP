using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using GeneralSettingBO;
using DBConnect.Models.DL.DataAccess;
using System.Data.SqlClient;
using System.Data;

namespace GeneralSettingBL
{
    public class FinancialYearBL
    {
        public List<FinancialYearBO> LoadFinancialYear()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_gen_financial_year_Load";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<FinancialYearBO> lst = new List<FinancialYearBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new FinancialYearBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        YearNo = Convert.ToInt32(dr["YearNo"].ToString()),
                        StartDate = Convert.ToDateTime(dr["StartDate"].ToString()),
                        EndDate = Convert.ToDateTime(dr["EndDate"].ToString()),
                        sStatus = dr["Status"].ToString(),

                    });
                }

            }
            return lst;
        }
        public List<FinancialYearBO> SaveFinancialYear(FinancialYearBO pObjFinancialYearBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_gen_financial_year_insert";

            sqlCmd.Parameters.AddWithValue("@YearNo", pObjFinancialYearBO.YearNo);
            sqlCmd.Parameters.AddWithValue("@StartDate", pObjFinancialYearBO.StartDate);
            sqlCmd.Parameters.AddWithValue("@EndDate", pObjFinancialYearBO.EndDate);
            sqlCmd.Parameters.AddWithValue("@Status", pObjFinancialYearBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", pObjFinancialYearBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjFinancialYearBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<FinancialYearBO> lst = new List<FinancialYearBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new FinancialYearBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        YearNo = Convert.ToInt32(dr["YearNo"].ToString()),
                        StartDate = Convert.ToDateTime(dr["StartDate"].ToString()),
                        EndDate = Convert.ToDateTime(dr["EndDate"].ToString()),
                        sStatus = dr["Status"].ToString(),

                    });
                }

            }
            return lst;
        }
        public List<FinancialYearBO> UpdateFinancialYear(FinancialYearBO pObjFinancialYearBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_gen_financial_year_Update";
            sqlCmd.Parameters.AddWithValue("@Id", pObjFinancialYearBO.Id);
            sqlCmd.Parameters.AddWithValue("@YearNo", pObjFinancialYearBO.YearNo);
            sqlCmd.Parameters.AddWithValue("@StartDate", pObjFinancialYearBO.StartDate);
            sqlCmd.Parameters.AddWithValue("@EndDate", pObjFinancialYearBO.EndDate);
            sqlCmd.Parameters.AddWithValue("@Status", pObjFinancialYearBO.Status);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", pObjFinancialYearBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", pObjFinancialYearBO.ModifiedDate);

            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<FinancialYearBO> lst = new List<FinancialYearBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new FinancialYearBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        YearNo = Convert.ToInt32(dr["YearNo"].ToString()),
                        StartDate = Convert.ToDateTime(dr["StartDate"].ToString()),
                        EndDate = Convert.ToDateTime(dr["EndDate"].ToString()),
                        sStatus = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<FinancialYearBO> DeleteFinancialYear(FinancialYearBO pObjFinancialYearBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_gen_financial_year_delete";
            sqlCmd.Parameters.AddWithValue("@Id", pObjFinancialYearBO.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<FinancialYearBO> lst = new List<FinancialYearBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new FinancialYearBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<FinancialYearBO> LoadFinancialYearById(FinancialYearBO pObjFinancialYearBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_gen_financial_year_load_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", pObjFinancialYearBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<FinancialYearBO> lst = new List<FinancialYearBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new FinancialYearBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        YearNo = Convert.ToInt32(dr["YearNo"].ToString()),
                        StartDate = Convert.ToDateTime(dr["StartDate"].ToString()),
                        EndDate = Convert.ToDateTime(dr["EndDate"].ToString()),
                        Status = Convert.ToInt32(dr["Status"].ToString()),

                    });
                }

            }
            return lst;
        }
    }
}