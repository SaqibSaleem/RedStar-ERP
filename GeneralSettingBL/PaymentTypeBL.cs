using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using DBConnect.Models.DL.DataAccess;
using System.Data.SqlClient;
using System.Data;
using GeneralSettingBO;

namespace GeneralSettingBL
{
    public class PaymentTypeBL
    {
        public List<PaymentTypeBO> LoadPaymentType()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_gen_setting_payment_type_load";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<PaymentTypeBO> lst = new List<PaymentTypeBO>();

            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new PaymentTypeBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        PaymentTypeName = dr["PaymentTypeName"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),

                    });
                }

            }
            return lst;
        }
        public List<PaymentTypeBO> SavePaymentType(PaymentTypeBO pObjPaymentTypeBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_gen_setting_payment_type_insert";
            sqlCmd.Parameters.AddWithValue("@Code", pObjPaymentTypeBO.Code);
            sqlCmd.Parameters.AddWithValue("@PaymentTypeName", pObjPaymentTypeBO.PaymentTypeName);
            sqlCmd.Parameters.AddWithValue("@Description", pObjPaymentTypeBO.Description);
            sqlCmd.Parameters.AddWithValue("@Status", pObjPaymentTypeBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", pObjPaymentTypeBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjPaymentTypeBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<PaymentTypeBO> lst = new List<PaymentTypeBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new PaymentTypeBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        PaymentTypeName = dr["PaymentTypeName"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),

                    });
                }

            }
            return lst;
        }
        public List<PaymentTypeBO> UpdatePaymentType(PaymentTypeBO pObjPaymentTypeBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_gen_setting_payment_type_Update";
            sqlCmd.Parameters.AddWithValue("@Id", pObjPaymentTypeBO.Id);
            sqlCmd.Parameters.AddWithValue("@PaymentTypeName", pObjPaymentTypeBO.PaymentTypeName);
            sqlCmd.Parameters.AddWithValue("@Code", pObjPaymentTypeBO.Code);
            sqlCmd.Parameters.AddWithValue("@Description", pObjPaymentTypeBO.Description);
            sqlCmd.Parameters.AddWithValue("@Status", pObjPaymentTypeBO.Status);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", pObjPaymentTypeBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", pObjPaymentTypeBO.ModifiedDate);

            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<PaymentTypeBO> lst = new List<PaymentTypeBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new PaymentTypeBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        PaymentTypeName = dr["PaymentTypeName"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<PaymentTypeBO> DeletePaymentType(PaymentTypeBO pObjPaymentTypeBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_gen_setting_payment_type_delete";
            sqlCmd.Parameters.AddWithValue("@Id", pObjPaymentTypeBO.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<PaymentTypeBO> lst = new List<PaymentTypeBO>();

            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new PaymentTypeBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<PaymentTypeBO> LoadPaymentTypeById(PaymentTypeBO pObjPaymentTypeBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_gen_setting_payment_type_load_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", pObjPaymentTypeBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<PaymentTypeBO> lst = new List<PaymentTypeBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new PaymentTypeBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        PaymentTypeName = dr["PaymentTypeName"].ToString(),
                        Description = dr["Description"].ToString(),
                        Status = Convert.ToInt32(dr["Status"].ToString()),

                    });
                }

            }
            return lst;
        }
    }
}