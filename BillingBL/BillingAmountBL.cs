using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using DBConnect.Models.DL.DataAccess;
using System.Data.SqlClient;
using System.Data;
using BillingBO;
namespace BillingBL
{
    public class BillingAmountBL
    {
        public List<BillingAmountBO> LoadBillingAmount()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_billingAmount_load";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<BillingAmountBO> lst = new List<BillingAmountBO>();
          
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new BillingAmountBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Description = dr["Description"].ToString(),
                        Amount = Convert.ToDecimal(dr["Amount"].ToString()),
                        sStatus = dr["Status"].ToString(),
                        BillingCategoryName = dr["BillingCategoryName"].ToString(),
                        BillingCategoryId = Convert.ToInt32(dr["BillingCategoryId"].ToString())
                    });
                }

            }
            return lst;
        }
        public List<BillingAmountBO> SaveBillingAmount(BillingAmountBO objBillingAmounBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_billingAmount_insert";

            sqlCmd.Parameters.AddWithValue("@BillingCategoryId", objBillingAmounBO.BillingCategoryId);
            sqlCmd.Parameters.AddWithValue("@Amount", objBillingAmounBO.Amount);
            sqlCmd.Parameters.AddWithValue("@Description", objBillingAmounBO.Description);
            sqlCmd.Parameters.AddWithValue("@Status", objBillingAmounBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", objBillingAmounBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", objBillingAmounBO.CreatedDate);

            sqlCmd.Parameters.AddWithValue("@BillingCategoryName", objBillingAmounBO.BillingCategoryName);

            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<BillingAmountBO> lst = new List<BillingAmountBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new BillingAmountBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Description = dr["Description"].ToString(),
                        Amount = Convert.ToDecimal(dr["Amount"].ToString()),
                        sStatus = dr["Status"].ToString(),
                        BillingCategoryName = dr["BillingCategoryName"].ToString(),
                        BillingCategoryId = Convert.ToInt32(dr["BillingCategoryId"].ToString())
                    });
                }

            }
            return lst;
        }
        public List<BillingAmountBO> UpdateBillingAmount(BillingAmountBO objBillingAmounBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_billingAmount_Update";
            sqlCmd.Parameters.AddWithValue("@Id", objBillingAmounBO.Id);
            sqlCmd.Parameters.AddWithValue("@BillingCategoryId", objBillingAmounBO.BillingCategoryId);
            sqlCmd.Parameters.AddWithValue("@Amount", objBillingAmounBO.Amount);
            sqlCmd.Parameters.AddWithValue("@Description", objBillingAmounBO.Description);
            sqlCmd.Parameters.AddWithValue("@Status", objBillingAmounBO.Status);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", objBillingAmounBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", objBillingAmounBO.ModifiedDate);

            sqlCmd.Parameters.AddWithValue("@BillingCategoryName", objBillingAmounBO.BillingCategoryName);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<BillingAmountBO> lst = new List<BillingAmountBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new BillingAmountBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Description = dr["Description"].ToString(),
                        Amount = Convert.ToDecimal(dr["Amount"].ToString()),
                        sStatus = dr["Status"].ToString(),
                        BillingCategoryName = dr["BillingCategoryName"].ToString(),
                        BillingCategoryId = Convert.ToInt32(dr["BillingCategoryId"].ToString())
                    });
                }

            }
            return lst;
        }
        public List<BillingAmountBO> DeleteBillingAmount(BillingAmountBO objBillingAmounBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_billingAmount_delete";
            sqlCmd.Parameters.AddWithValue("@Id", objBillingAmounBO.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<BillingAmountBO> lst = new List<BillingAmountBO>();
         
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new BillingAmountBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<BillingAmountBO> LoadBillingAmountById(BillingAmountBO objBillingAmounBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_billingAmount_load_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", objBillingAmounBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<BillingAmountBO> lst = new List<BillingAmountBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new BillingAmountBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Description = dr["Description"].ToString(),
                        Amount = Convert.ToDecimal(dr["Amount"].ToString()),
                        Status = Convert.ToInt32(dr["Status"].ToString()),
                        BillingCategoryName = dr["BillingCategoryName"].ToString(),
                        BillingCategoryId = Convert.ToInt32(dr["BillingCategoryId"].ToString())
                    });
                }

            }
            return lst;
        }
    }
}