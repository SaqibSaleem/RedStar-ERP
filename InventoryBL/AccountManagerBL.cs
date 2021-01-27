using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using DBConnect.Models.DL.DataAccess;
using System.Data.SqlClient;
using System.Data;
using InventoryBO;

namespace InventoryBL
{
    public class AccountManagerBL
    {
        public List<AccountManagerBO> LoadAccountManager()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_key_account_managert_load";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<AccountManagerBO> lst = new List<AccountManagerBO>();

            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new AccountManagerBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        sStatus = dr["Status"].ToString(),

                    });
                }

            }
            return lst;
        }
        public List<AccountManagerBO> SaveAccountManager(AccountManagerBO pObjAccountManagerBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_key_account_manager_insert";
            sqlCmd.Parameters.AddWithValue("@Code", pObjAccountManagerBO.Code);
            sqlCmd.Parameters.AddWithValue("@Name", pObjAccountManagerBO.Name);
            sqlCmd.Parameters.AddWithValue("@Status", pObjAccountManagerBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", pObjAccountManagerBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjAccountManagerBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<AccountManagerBO> lst = new List<AccountManagerBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new AccountManagerBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        sStatus = dr["Status"].ToString(),

                    });
                }

            }
            return lst;
        }
        public List<AccountManagerBO> UpdateAccountManager(AccountManagerBO pObjAccountManagerBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_key_account_manager_Update";
            sqlCmd.Parameters.AddWithValue("@Id", pObjAccountManagerBO.Id);
            sqlCmd.Parameters.AddWithValue("@Name", pObjAccountManagerBO.Name);
            sqlCmd.Parameters.AddWithValue("@Code", pObjAccountManagerBO.Code);
            sqlCmd.Parameters.AddWithValue("@Status", pObjAccountManagerBO.Status);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", pObjAccountManagerBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", pObjAccountManagerBO.ModifiedDate);

            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<AccountManagerBO> lst = new List<AccountManagerBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new AccountManagerBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        sStatus = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<AccountManagerBO> DeleteAccountManager(AccountManagerBO pObjAccountManagerBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_key_account_manager_delete";
            sqlCmd.Parameters.AddWithValue("@Id", pObjAccountManagerBO.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<AccountManagerBO> lst = new List<AccountManagerBO>();

            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new AccountManagerBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<AccountManagerBO> LoadAccountManagerById(AccountManagerBO pObjAccountManagerBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_key_account_manager_load_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", pObjAccountManagerBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<AccountManagerBO> lst = new List<AccountManagerBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new AccountManagerBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Status = Convert.ToInt32(dr["Status"].ToString()),

                    });
                }

            }
            return lst;
        }
    }
}