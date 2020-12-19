using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using DBConnect.Models.DL.DataAccess;
using System.Data.SqlClient;
using System.Data;
using HrisBO;
namespace HrisBL
{
    public class BankBL
    {
        public List<BankBO> LoadBank()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_load_bank";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<BankBO> lst = new List<BankBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new BankBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        BankName = dr["BankName"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),

                    });
                }

            }
            return lst;
        }
        public List<BankBO> SaveBank(BankBO pObjBankBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_insert_bank";

            sqlCmd.Parameters.AddWithValue("@BankName", pObjBankBO.BankName);
            sqlCmd.Parameters.AddWithValue("@Description", pObjBankBO.Description);
            sqlCmd.Parameters.AddWithValue("@Status", pObjBankBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", pObjBankBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjBankBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", pObjBankBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", pObjBankBO.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<BankBO> lst = new List<BankBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new BankBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        BankName = dr["BankName"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),

                    });
                }

            }
            return lst;
        }
        public List<BankBO> UpdateBank(BankBO pObjBankBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_Update_bank";
            sqlCmd.Parameters.AddWithValue("@Id", pObjBankBO.Id);
            sqlCmd.Parameters.AddWithValue("@BankName", pObjBankBO.BankName);

            sqlCmd.Parameters.AddWithValue("@Description", pObjBankBO.Description);
            sqlCmd.Parameters.AddWithValue("@Status", pObjBankBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", pObjBankBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjBankBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", pObjBankBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", pObjBankBO.ModifiedDate);

            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<BankBO> lst = new List<BankBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new BankBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        BankName = dr["BankName"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<BankBO> DeleteBank(BankBO pObjBankBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_delete_bank";
            sqlCmd.Parameters.AddWithValue("@Id", pObjBankBO.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<BankBO> lst = new List<BankBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new BankBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<BankBO> LoadBankById(BankBO pObjBankBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_load_bank_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", pObjBankBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<BankBO> lst = new List<BankBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new BankBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        BankName = dr["BankName"].ToString(),
                        Description = dr["Description"].ToString(),
                        Status = Convert.ToInt32(dr["Status"].ToString()),

                    });
                }

            }
            return lst;
        }
    }
}