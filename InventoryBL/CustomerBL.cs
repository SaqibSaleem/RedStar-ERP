using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using DBConnect.Models.DL.DataAccess;
using System.Data.SqlClient;
using System.Data;
using InventoryBO;
using Dapper;
namespace InventoryBL
{
    public class CustomerBL
    {
        public SqlConnection con;
        //To Handle connection related activities      
        private void connection()
        {
            // string constr = ConfigurationManager.ConnectionStrings["SqlConn"].ToString();
            con = new SqlConnection(@"server=" + Common.strLocalDBHost + ";database=" + Common.strLocalDBName + ";uid=" + Common.strLocalDBUser + ";pwd=" + Common.strLocalDBPassword);
            // con = new SqlConnection(constr);
        }
        static string strConnectionString = @"server=" + Common.strLocalDBHost + ";database=" + Common.strLocalDBName + ";uid=" + Common.strLocalDBUser + ";pwd=" + Common.strLocalDBPassword;

        public List<CustomerBO> LoadCustomer()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_customer_load";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<CustomerBO> lst = new List<CustomerBO>();

            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new CustomerBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        CustomerName = dr["CustomerName"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        CustomerTypeName = dr["CustomerTypeName"].ToString(),
                        CustomerTypeId = Convert.ToInt32(dr["CustomerTypeId"].ToString()),
                        MobileNo = dr["MobileNo"].ToString(),
                        PhoneNo = dr["PhoneNo"].ToString(),
                        EmailAddress = dr["EmailAddress"].ToString(),
                        TempAddress = dr["TempAddress"].ToString(),
                        PermanentAddress = dr["PermanentAddress"].ToString(),
                        OpeningBalance = Convert.ToDouble(dr["OpeningBalance"].ToString()),
                        KeyAccountManagerName = dr["KeyAccountManagerName"].ToString(),
                        KeyAccountManagerId = Convert.ToInt32(dr["KeyAccountManagerId"].ToString()),
                        ContactPerson = dr["ContactPerson"].ToString(),
                        CustomerCode = dr["CustomerCode"].ToString(),
                        DiscountValue = Convert.ToDouble(dr["DiscountValue"].ToString()),
                        CreditLimit =Convert.ToDouble(dr["CreditLimit"].ToString()),
                        
                    });
                }

            }
            return lst;
        }
        public List<CustomerBO> SaveCustomer(CustomerBO objCustomerBO, DataTable dtCategoryDiscount)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_customer_insert";

            sqlCmd.Parameters.AddWithValue("@CustomerTypeId", objCustomerBO.CustomerTypeId);
            sqlCmd.Parameters.AddWithValue("@CustomerTypeName", objCustomerBO.CustomerTypeName);
            sqlCmd.Parameters.AddWithValue("@KeyAccountManagerId", objCustomerBO.KeyAccountManagerId);
            sqlCmd.Parameters.AddWithValue("@KeyAccountManagerName", objCustomerBO.KeyAccountManagerName);
            sqlCmd.Parameters.AddWithValue("@CustomerCode", objCustomerBO.CustomerCode);
            sqlCmd.Parameters.AddWithValue("@ContactPerson", objCustomerBO.ContactPerson);
            sqlCmd.Parameters.AddWithValue("@CustomerName", objCustomerBO.CustomerName);
            sqlCmd.Parameters.AddWithValue("@MobileNo", objCustomerBO.MobileNo);
            sqlCmd.Parameters.AddWithValue("@PhoneNo", objCustomerBO.PhoneNo);
            sqlCmd.Parameters.AddWithValue("@EmailAddress", objCustomerBO.EmailAddress);
            sqlCmd.Parameters.AddWithValue("@TempAddress", objCustomerBO.TempAddress);
            sqlCmd.Parameters.AddWithValue("@PermanentAddress", objCustomerBO.PermanentAddress);
            sqlCmd.Parameters.AddWithValue("@OpeningBalance", objCustomerBO.OpeningBalance);
            sqlCmd.Parameters.AddWithValue("@Status", objCustomerBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", objCustomerBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", objCustomerBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@DiscountValue", objCustomerBO.DiscountValue);
            sqlCmd.Parameters.AddWithValue("@CreditLimit", objCustomerBO.CreditLimit);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            sqlCmd.Parameters.AddWithValue("@TaxStatus", objCustomerBO.TaxStaus);
            sqlCmd.Parameters.AddWithValue("@ChartOfAccountId", objCustomerBO.ChartOfAccountId);
            sqlCmd.Parameters.AddWithValue("@typeCategoryDiscount", dtCategoryDiscount);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<CustomerBO> lst = new List<CustomerBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new CustomerBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        CustomerName = dr["CustomerName"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        CustomerTypeName = dr["CustomerTypeName"].ToString(),
                        CustomerTypeId = Convert.ToInt32(dr["CustomerTypeId"].ToString()),
                        MobileNo = dr["MobileNo"].ToString(),
                        PhoneNo = dr["PhoneNo"].ToString(),
                        EmailAddress = dr["EmailAddress"].ToString(),
                        TempAddress = dr["TempAddress"].ToString(),
                        PermanentAddress = dr["PermanentAddress"].ToString(),
                        OpeningBalance = Convert.ToDouble(dr["OpeningBalance"].ToString()),
                        KeyAccountManagerName = dr["KeyAccountManagerName"].ToString(),
                        KeyAccountManagerId = Convert.ToInt32(dr["KeyAccountManagerId"].ToString()),
                        ContactPerson = dr["ContactPerson"].ToString(),
                        CustomerCode = dr["CustomerCode"].ToString(),
                        DiscountValue = Convert.ToDouble(dr["DiscountValue"].ToString()),
                        CreditLimit = Convert.ToDouble(dr["CreditLimit"].ToString()),
                    });
                }

            }
            return lst;
        }
        public List<CustomerBO> UpdateCustomer(CustomerBO objCustomerBO, DataTable dtCategoryDiscount)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_customer_Update";
            sqlCmd.Parameters.AddWithValue("@Id", objCustomerBO.Id);
            sqlCmd.Parameters.AddWithValue("@CustomerTypeId", objCustomerBO.CustomerTypeId);
            sqlCmd.Parameters.AddWithValue("@CustomerTypeName", objCustomerBO.CustomerTypeName);
            sqlCmd.Parameters.AddWithValue("@KeyAccountManagerId", objCustomerBO.KeyAccountManagerId);
            sqlCmd.Parameters.AddWithValue("@KeyAccountManagerName", objCustomerBO.KeyAccountManagerName);
            sqlCmd.Parameters.AddWithValue("@CustomerCode", objCustomerBO.CustomerCode);
            sqlCmd.Parameters.AddWithValue("@ContactPerson", objCustomerBO.ContactPerson);
            sqlCmd.Parameters.AddWithValue("@CustomerName", objCustomerBO.CustomerName);
            sqlCmd.Parameters.AddWithValue("@MobileNo", objCustomerBO.MobileNo);
            sqlCmd.Parameters.AddWithValue("@PhoneNo", objCustomerBO.PhoneNo);
            sqlCmd.Parameters.AddWithValue("@EmailAddress", objCustomerBO.EmailAddress);
            sqlCmd.Parameters.AddWithValue("@TempAddress", objCustomerBO.TempAddress);
            sqlCmd.Parameters.AddWithValue("@PermanentAddress", objCustomerBO.PermanentAddress);
            sqlCmd.Parameters.AddWithValue("@OpeningBalance", objCustomerBO.OpeningBalance);
            sqlCmd.Parameters.AddWithValue("@Status", objCustomerBO.Status);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", objCustomerBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", objCustomerBO.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@DiscountValue", objCustomerBO.DiscountValue);
            sqlCmd.Parameters.AddWithValue("@CreditLimit", objCustomerBO.CreditLimit);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            sqlCmd.Parameters.AddWithValue("@TaxStatus", objCustomerBO.TaxStaus);

            sqlCmd.Parameters.AddWithValue("@ChartOfAccountId", objCustomerBO.ChartOfAccountId);
            sqlCmd.Parameters.AddWithValue("@typeCategoryDiscountEdit", dtCategoryDiscount);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<CustomerBO> lst = new List<CustomerBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new CustomerBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                       
                    });
                }

            }
            return lst;
        }
        public List<CustomerBO> DeleteCustomer(CustomerBO objCustomerBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_customer_delete";
            sqlCmd.Parameters.AddWithValue("@Id", objCustomerBO.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<CustomerBO> lst = new List<CustomerBO>();

            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new CustomerBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<CustomerBO> LoadCustomerById(CustomerBO objCustomerBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_customer_load_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", objCustomerBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<CustomerBO> lst = new List<CustomerBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new CustomerBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        CustomerName = dr["CustomerName"].ToString(),
                        Status =Convert.ToInt32(dr["Status"].ToString()),
                        CustomerTypeName = dr["CustomerTypeName"].ToString(),
                        CustomerTypeId = Convert.ToInt32(dr["CustomerTypeId"].ToString()),
                        MobileNo = dr["MobileNo"].ToString(),
                        PhoneNo = dr["PhoneNo"].ToString(),
                        EmailAddress = dr["EmailAddress"].ToString(),
                        TempAddress = dr["TempAddress"].ToString(),
                        PermanentAddress = dr["PermanentAddress"].ToString(),
                        OpeningBalance = Convert.ToDouble(dr["OpeningBalance"].ToString()),
                        KeyAccountManagerName = dr["KeyAccountManagerName"].ToString(),
                        KeyAccountManagerId = Convert.ToInt32(dr["KeyAccountManagerId"].ToString()),
                        ContactPerson = dr["ContactPerson"].ToString(),
                        CustomerCode = dr["CustomerCode"].ToString(),
                        CreditLimit = Convert.ToDouble(dr["CreditLimit"].ToString()),
                        DiscountValue = Convert.ToDouble(dr["DiscountValue"].ToString()),
                        TaxStaus = Convert.ToInt32(dr["TaxStatus"].ToString()),
                    });
                }

            }
            return lst;
        }
        public DataSet LoadActiveCustomer()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataSet ds = new DataSet();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_customer_lookup";
            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);

            objMSSQLDBHandler.Close();
            return ds;
        }
        public List<CustomerBO> LoadCustomersByTypeForStore(CustomerBO objCustomerBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_customer_load_by_type";
            sqlCmd.Parameters.AddWithValue("@CustomerTypeId", objCustomerBO.CustomerTypeId);
            sqlCmd.Parameters.AddWithValue("@KeyAccountManagerId", objCustomerBO.KeyAccountManagerId);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<CustomerBO> lst = new List<CustomerBO>();

            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new CustomerBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        CustomerName = dr["CustomerName"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        CustomerTypeName = dr["CustomerTypeName"].ToString(),
                        CustomerTypeId = Convert.ToInt32(dr["CustomerTypeId"].ToString()),
                        MobileNo = dr["MobileNo"].ToString(),
                        PhoneNo = dr["PhoneNo"].ToString(),
                        EmailAddress = dr["EmailAddress"].ToString(),
                        TempAddress = dr["TempAddress"].ToString(),
                        PermanentAddress = dr["PermanentAddress"].ToString(),
                        OpeningBalance = Convert.ToDouble(dr["OpeningBalance"].ToString()),
                        KeyAccountManagerName = dr["KeyAccountManagerName"].ToString(),
                        KeyAccountManagerId = Convert.ToInt32(dr["KeyAccountManagerId"].ToString()),
                        ContactPerson = dr["ContactPerson"].ToString(),
                        CustomerCode = dr["CustomerCode"].ToString(),
                        DiscountValue = Convert.ToDouble(dr["DiscountValue"].ToString()),
                        CreditLimit = Convert.ToDouble(dr["CreditLimit"].ToString()),
                    });
                }

            }
            return lst;
        }
        public DataSet LoadCustomerForEdit(CustomerBO objCustomerBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataSet ds = new DataSet();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_customer_Edit_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", objCustomerBO.Id);
            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);
            objMSSQLDBHandler.Close();
            return ds;
        }
        public List<CustomerBO> DeleteCustomerDiscountCategory(CustomerBO objCustomerBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_customer_category_discount";
            sqlCmd.Parameters.AddWithValue("@Id", objCustomerBO.Id);
  
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<CustomerBO> lst = new List<CustomerBO>();

            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new CustomerBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<CustomerBO> LoadCustomerByCode(CustomerBO objCustomerBO)
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                parameter.Add("@CustomerCode", objCustomerBO.CustomerCode);
              
                //DataTable dt=       co( "usp_hr_load_Zone");

                IList<CustomerBO> CustomerPaymentList = con.Query<CustomerBO>("usp_inv_load_customer_By_Code", parameter, commandType: CommandType.StoredProcedure).ToList();


                //IList<SecZoneBO> EmpList = SqlMapper.Query<SecZoneBO>(
                //                   con, "usp_hr_load_Zone_by_Id", parameter).ToList();
                con.Close();
                return CustomerPaymentList.ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}