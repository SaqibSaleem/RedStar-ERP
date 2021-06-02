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
    public class StoreLocatorBL
    {
        public List<StoreLocatorBO> LoadStoreLocator()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_comm_store_locator_load";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<StoreLocatorBO> lst = new List<StoreLocatorBO>();

            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new StoreLocatorBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        StoreName = dr["StoreName"].ToString(),
                        StoreAddress = dr["StoreAddress"].ToString(),
                        ContactNo = dr["ContactNo"].ToString(),
                        sStatus = dr["Status"].ToString()


                    });
                }

            }
            return lst;
        }
        public List<StoreLocatorBO> SaveStoreLocator(StoreLocatorBO objStoreLocatorBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_comm_store_locator_insert";

            sqlCmd.Parameters.AddWithValue("@StoreName", objStoreLocatorBO.StoreName);
            sqlCmd.Parameters.AddWithValue("@StoreAddress", objStoreLocatorBO.StoreAddress);
            sqlCmd.Parameters.AddWithValue("@ContactNo", objStoreLocatorBO.ContactNo);
            sqlCmd.Parameters.AddWithValue("@MobileNo", objStoreLocatorBO.MobileNo);
            sqlCmd.Parameters.AddWithValue("@WhatsappNo", objStoreLocatorBO.WhatsappNo);
            sqlCmd.Parameters.AddWithValue("@Longitude", objStoreLocatorBO.Longitude);
            sqlCmd.Parameters.AddWithValue("@Latitude", objStoreLocatorBO.Latitude);
            sqlCmd.Parameters.AddWithValue("@EmailAddress", objStoreLocatorBO.EmailAddress);
            sqlCmd.Parameters.AddWithValue("@StorePicture", objStoreLocatorBO.StorePicture);
            sqlCmd.Parameters.AddWithValue("@Status", objStoreLocatorBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", objStoreLocatorBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", objStoreLocatorBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<StoreLocatorBO> lst = new List<StoreLocatorBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new StoreLocatorBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        StoreName = dr["StoreName"].ToString(),
                        StoreAddress = dr["StoreAddress"].ToString(),
                        ContactNo = dr["ContactNo"].ToString(),
                        sStatus = dr["Status"].ToString()
                    });
                }

            }
            return lst;
        }
        public List<StoreLocatorBO> UpdateStoreLocator(StoreLocatorBO objStoreLocatorBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_comm_store_locator_update";
            sqlCmd.Parameters.AddWithValue("@Id", objStoreLocatorBO.Id);
            sqlCmd.Parameters.AddWithValue("@StoreName", objStoreLocatorBO.StoreName);
            sqlCmd.Parameters.AddWithValue("@StoreAddress", objStoreLocatorBO.StoreAddress);
            sqlCmd.Parameters.AddWithValue("@ContactNo", objStoreLocatorBO.ContactNo);
            sqlCmd.Parameters.AddWithValue("@MobileNo", objStoreLocatorBO.MobileNo);
            sqlCmd.Parameters.AddWithValue("@WhatsappNo", objStoreLocatorBO.WhatsappNo);
            sqlCmd.Parameters.AddWithValue("@Longitude", objStoreLocatorBO.Longitude);
            sqlCmd.Parameters.AddWithValue("@Latitude", objStoreLocatorBO.Latitude);
            sqlCmd.Parameters.AddWithValue("@EmailAddress", objStoreLocatorBO.EmailAddress);
            sqlCmd.Parameters.AddWithValue("@StorePicture", objStoreLocatorBO.StorePicture);
            sqlCmd.Parameters.AddWithValue("@Status", objStoreLocatorBO.Status);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", objStoreLocatorBO.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", objStoreLocatorBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<StoreLocatorBO> lst = new List<StoreLocatorBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new StoreLocatorBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        StoreName = dr["StoreName"].ToString(),
                        StoreAddress = dr["StoreAddress"].ToString(),
                        ContactNo = dr["ContactNo"].ToString(),
                        sStatus = dr["Status"].ToString()

                    });
                }

            }
            return lst;
        }
        public List<StoreLocatorBO> DeleteStoreLocator(StoreLocatorBO objStoreLocatorBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_comm_store_locator_delete";
            sqlCmd.Parameters.AddWithValue("@Id", objStoreLocatorBO.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<StoreLocatorBO> lst = new List<StoreLocatorBO>();

            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new StoreLocatorBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<StoreLocatorBO> LoadStoreLocatorById(StoreLocatorBO objStoreLocatorBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_comm_store_locator_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", objStoreLocatorBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<StoreLocatorBO> lst = new List<StoreLocatorBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new StoreLocatorBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        StoreName = dr["StoreName"].ToString(),
                        StoreAddress = dr["StoreAddress"].ToString(),
                        ContactNo = dr["ContactNo"].ToString(),
                        Status =Convert.ToInt32(dr["Status"].ToString()),
                        MobileNo=dr["MobileNo"].ToString(),
                        WhatsappNo = dr["WhatsappNo"].ToString(),
                        Latitude = dr["Latitude"].ToString(),
                        Longitude= dr["Longitude"].ToString(),
                        EmailAddress = dr["EmailAddress"].ToString(),
                        StorePicture = dr["StorePicture"].ToString(),
                        
                    });
                }

            }
            return lst;
        }
        public DataTable LoadStoreLocatorDT()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_comm_store_locator_load";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            return dt;
        }
        public DataSet LoadStoreLocatorDS()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataSet ds = new DataSet();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_comm_store_locator_load";
            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);
            objMSSQLDBHandler.Close();
            return ds;
        }
    }
}