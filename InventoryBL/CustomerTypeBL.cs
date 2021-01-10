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
    public class CustomerTypeBL
    {
        public List<CustomerTypeBO> LoadCustomerType()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_customer_type_load";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<CustomerTypeBO> lst = new List<CustomerTypeBO>();

            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new CustomerTypeBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        CustomerTypeName = dr["CustomerTypeName"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),

                    });
                }

            }
            return lst;
        }
        public List<CustomerTypeBO> SaveCustomerType(CustomerTypeBO pObjCustomerTypeBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_customer_type_insert";
            sqlCmd.Parameters.AddWithValue("@Code", pObjCustomerTypeBO.Code);
            sqlCmd.Parameters.AddWithValue("@CustomerTypeName", pObjCustomerTypeBO.CustomerTypeName);
            sqlCmd.Parameters.AddWithValue("@Description", pObjCustomerTypeBO.Description);
            sqlCmd.Parameters.AddWithValue("@Status", pObjCustomerTypeBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", pObjCustomerTypeBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjCustomerTypeBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<CustomerTypeBO> lst = new List<CustomerTypeBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new CustomerTypeBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        CustomerTypeName = dr["CustomerTypeName"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),

                    });
                }

            }
            return lst;
        }
        public List<CustomerTypeBO> UpdateCustomerType(CustomerTypeBO pObjCustomerTypeBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_customer_type_Update";
            sqlCmd.Parameters.AddWithValue("@Id", pObjCustomerTypeBO.Id);
            sqlCmd.Parameters.AddWithValue("@CustomerTypeName", pObjCustomerTypeBO.CustomerTypeName);
            sqlCmd.Parameters.AddWithValue("@Code", pObjCustomerTypeBO.Code);
            sqlCmd.Parameters.AddWithValue("@Description", pObjCustomerTypeBO.Description);
            sqlCmd.Parameters.AddWithValue("@Status", pObjCustomerTypeBO.Status);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", pObjCustomerTypeBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", pObjCustomerTypeBO.ModifiedDate);

            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<CustomerTypeBO> lst = new List<CustomerTypeBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new CustomerTypeBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        CustomerTypeName = dr["CustomerTypeName"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<CustomerTypeBO> DeleteCustomerType(CustomerTypeBO pObjCustomerTypeBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_customer_type_delete";
            sqlCmd.Parameters.AddWithValue("@Id", pObjCustomerTypeBO.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<CustomerTypeBO> lst = new List<CustomerTypeBO>();

            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new CustomerTypeBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<CustomerTypeBO> LoadCustomerTypeById(CustomerTypeBO pObjCustomerTypeBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_customer_type_load_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", pObjCustomerTypeBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<CustomerTypeBO> lst = new List<CustomerTypeBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new CustomerTypeBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        CustomerTypeName = dr["CustomerTypeName"].ToString(),
                        Description = dr["Description"].ToString(),
                        Status = Convert.ToInt32(dr["Status"].ToString()),

                    });
                }

            }
            return lst;
        }
    }
}