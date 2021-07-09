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
    public class VendorBL
    {
        public List<VendorBO> LoadVendor()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_load_vendor";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<VendorBO> lst = new List<VendorBO>();
           
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new VendorBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),
                        EmailAddress = dr["EmailAddress"].ToString(),
                        PhoneNo = dr["PhoneNo"].ToString(),
                        MobileNo = dr["MobileNo"].ToString(),
                        Address = dr["Address"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        CountryName = dr["CountryName"].ToString(),
                        CountryId = Convert.ToInt32(dr["CountryId"].ToString()),
                        StateName = dr["StateName"].ToString(),
                        StateId = Convert.ToInt32(dr["StateId"].ToString()),
                        CityName = dr["CityName"].ToString(),
                        CityId = Convert.ToInt32(dr["CityId"].ToString()),
                        OpeningBalance = Convert.ToDouble(dr["OpeningBalance"].ToString()),
                        ChartOfAccountName = dr["ChartOfAccountName"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<VendorBO> SaveVendor(VendorBO objVendorBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_insert_vendor";

            sqlCmd.Parameters.AddWithValue("@CountryID", objVendorBO.CountryId);
            sqlCmd.Parameters.AddWithValue("@Code", objVendorBO.Code);
            sqlCmd.Parameters.AddWithValue("@Name", objVendorBO.Name);
            sqlCmd.Parameters.AddWithValue("@Status", objVendorBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", objVendorBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", objVendorBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", objVendorBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", objVendorBO.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@CountryName", objVendorBO.CountryName);
            sqlCmd.Parameters.AddWithValue("@StateId", objVendorBO.StateId);
            sqlCmd.Parameters.AddWithValue("@StateName", objVendorBO.StateName);
            sqlCmd.Parameters.AddWithValue("@CityId", objVendorBO.CityId);
            sqlCmd.Parameters.AddWithValue("@CityName", objVendorBO.CityName);
            sqlCmd.Parameters.AddWithValue("@Address", objVendorBO.Address);
            sqlCmd.Parameters.AddWithValue("@Description", objVendorBO.Description);
            sqlCmd.Parameters.AddWithValue("@PhonNo", objVendorBO.PhoneNo);
            sqlCmd.Parameters.AddWithValue("@MobileNo", objVendorBO.MobileNo);
            sqlCmd.Parameters.AddWithValue("@EmailAddress", objVendorBO.EmailAddress);
            sqlCmd.Parameters.AddWithValue("@OpeningBalance", objVendorBO.OpeningBalance);

            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            sqlCmd.Parameters.AddWithValue("@ChartOfAccountId", objVendorBO.ChartOfAccountId);
            
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<VendorBO> lst = new List<VendorBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new VendorBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),
                        EmailAddress = dr["EmailAddress"].ToString(),
                        PhoneNo = dr["PhoneNo"].ToString(),
                        MobileNo = dr["MobileNo"].ToString(),
                        Address = dr["Address"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        CountryName = dr["CountryName"].ToString(),
                        CountryId = Convert.ToInt32(dr["CountryId"].ToString()),
                        StateName = dr["StateName"].ToString(),
                        StateId = Convert.ToInt32(dr["StateId"].ToString()),
                        CityName = dr["CityName"].ToString(),
                        CityId = Convert.ToInt32(dr["CityId"].ToString()),
                        OpeningBalance = Convert.ToDouble(dr["OpeningBalance"].ToString()),
                        ChartOfAccountName = dr["ChartOfAccountName"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<VendorBO> UpdateVendor(VendorBO objVendorBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_update_vendor";
            sqlCmd.Parameters.AddWithValue("@Id", objVendorBO.Id);
            sqlCmd.Parameters.AddWithValue("@CountryID", objVendorBO.CountryId);
            sqlCmd.Parameters.AddWithValue("@Code", objVendorBO.Code);
            sqlCmd.Parameters.AddWithValue("@Name", objVendorBO.Name);
            sqlCmd.Parameters.AddWithValue("@Status", objVendorBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", objVendorBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", objVendorBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", objVendorBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", objVendorBO.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@CountryName", objVendorBO.CountryName);
            sqlCmd.Parameters.AddWithValue("@StateId", objVendorBO.StateId);
            sqlCmd.Parameters.AddWithValue("@StateName", objVendorBO.StateName);
            sqlCmd.Parameters.AddWithValue("@CityId", objVendorBO.CityId);
            sqlCmd.Parameters.AddWithValue("@CityName", objVendorBO.CityName);
            sqlCmd.Parameters.AddWithValue("@Address", objVendorBO.Address);
            sqlCmd.Parameters.AddWithValue("@Description", objVendorBO.Description);
            sqlCmd.Parameters.AddWithValue("@PhonNo", objVendorBO.PhoneNo);
            sqlCmd.Parameters.AddWithValue("@MobileNo", objVendorBO.MobileNo);
            sqlCmd.Parameters.AddWithValue("@EmailAddress", objVendorBO.EmailAddress);
            sqlCmd.Parameters.AddWithValue("@OpeningBalance", objVendorBO.OpeningBalance);

            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            sqlCmd.Parameters.AddWithValue("@ChartOfAccountId", objVendorBO.ChartOfAccountId);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<VendorBO> lst = new List<VendorBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new VendorBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),
                        EmailAddress = dr["EmailAddress"].ToString(),
                        PhoneNo = dr["PhoneNo"].ToString(),
                        MobileNo = dr["MobileNo"].ToString(),
                        Address = dr["Address"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        CountryName = dr["CountryName"].ToString(),
                        CountryId = Convert.ToInt32(dr["CountryId"].ToString()),
                        StateName = dr["StateName"].ToString(),
                        StateId = Convert.ToInt32(dr["StateId"].ToString()),
                        CityName = dr["CityName"].ToString(),
                        CityId = Convert.ToInt32(dr["CityId"].ToString()),
                        OpeningBalance = Convert.ToDouble(dr["OpeningBalance"].ToString()),
                        ChartOfAccountName = dr["ChartOfAccountName"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<VendorBO> DeleteVendor(VendorBO objVendorBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_delete_vendor";
            sqlCmd.Parameters.AddWithValue("@Id", objVendorBO.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<VendorBO> lst = new List<VendorBO>();
          
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new VendorBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<VendorBO> LoadVendorById(VendorBO objVendorBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_load_vendor_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", objVendorBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<VendorBO> lst = new List<VendorBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new VendorBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),
                        EmailAddress = dr["EmailAddress"].ToString(),
                        PhoneNo = dr["PhoneNo"].ToString(),
                        MobileNo = dr["MobileNo"].ToString(),
                        Address = dr["Address"].ToString(),
                        Status = Convert.ToInt32(dr["Status"].ToString()),
                        CountryName = dr["CountryName"].ToString(),
                        CountryId = Convert.ToInt32(dr["CountryId"].ToString()),
                        StateName = dr["StateName"].ToString(),
                        StateId = Convert.ToInt32(dr["StateId"].ToString()),
                        CityName = dr["CityName"].ToString(),
                        CityId = Convert.ToInt32(dr["CityId"].ToString()),
                        OpeningBalance = Convert.ToDouble(dr["OpeningBalance"].ToString()),
                        ChartOfAccountId = Convert.ToInt32(dr["ChartOfAccountId"].ToString()),
                        ChartOfAccountName = dr["ChartOfAccountName"].ToString(),
                    });
                }

            }
            return lst;
        }
        public DataSet LoadVendorLookUpData()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataSet ds = new DataSet();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_vendor_load_look_up_data";
            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);

            objMSSQLDBHandler.Close();
            return ds;
        }
    }
}