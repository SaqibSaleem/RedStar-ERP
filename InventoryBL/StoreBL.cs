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
    public class StoreBL
    {
        public List<StoreBO> LoadStore()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_load_store";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<StoreBO> lst = new List<StoreBO>();
        
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new StoreBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Address = dr["Address"].ToString(),
                        Picture = dr["Picture"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        CountryName = dr["CountryName"].ToString(),
                        CountryId = Convert.ToInt32(dr["CountryId"].ToString()),
                        StateName = dr["StateName"].ToString(),
                        StateId = Convert.ToInt32(dr["StateId"].ToString()),
                        CityName = dr["CityName"].ToString(),
                        CityId = Convert.ToInt32(dr["CityId"].ToString()),
                    });
                }

            }
            return lst;
        }
        public List<StoreBO> SaveStore(StoreBO objStoreBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_insert_store";

            sqlCmd.Parameters.AddWithValue("@CountryID", objStoreBO.CountryId);
            sqlCmd.Parameters.AddWithValue("@Code", objStoreBO.Code);
            sqlCmd.Parameters.AddWithValue("@Name", objStoreBO.Name);
            sqlCmd.Parameters.AddWithValue("@Status", objStoreBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", objStoreBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", objStoreBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", objStoreBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", objStoreBO.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@CountryName", objStoreBO.CountryName);
            sqlCmd.Parameters.AddWithValue("@StateId", objStoreBO.StateId);
            sqlCmd.Parameters.AddWithValue("@StateName", objStoreBO.StateName);
            sqlCmd.Parameters.AddWithValue("@CityId", objStoreBO.CityId);
            sqlCmd.Parameters.AddWithValue("@CityName", objStoreBO.CityName);
            sqlCmd.Parameters.AddWithValue("@Address", objStoreBO.Address);
            sqlCmd.Parameters.AddWithValue("@Picture", objStoreBO.Picture);


            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<StoreBO> lst = new List<StoreBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new StoreBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Address = dr["Address"].ToString(),
                        Picture = dr["Picture"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        CountryName = dr["CountryName"].ToString(),
                        CountryId = Convert.ToInt32(dr["CountryId"].ToString()),
                        StateName = dr["StateName"].ToString(),
                        StateId = Convert.ToInt32(dr["StateId"].ToString()),
                        CityName = dr["CityName"].ToString(),
                        CityId = Convert.ToInt32(dr["CityId"].ToString()),
                    });
                }

            }
            return lst;
        }
        public List<StoreBO> UpdateStore(StoreBO objStoreBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_update_store";
            sqlCmd.Parameters.AddWithValue("@Id", objStoreBO.Id);
            sqlCmd.Parameters.AddWithValue("@CountryID", objStoreBO.CountryId);
            sqlCmd.Parameters.AddWithValue("@Code", objStoreBO.Code);
            sqlCmd.Parameters.AddWithValue("@Name", objStoreBO.Name);
            sqlCmd.Parameters.AddWithValue("@Status", objStoreBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", objStoreBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", objStoreBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", objStoreBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", objStoreBO.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@CountryName", objStoreBO.CountryName);
            sqlCmd.Parameters.AddWithValue("@StateId", objStoreBO.StateId);
            sqlCmd.Parameters.AddWithValue("@StateName", objStoreBO.StateName);
            sqlCmd.Parameters.AddWithValue("@CityId", objStoreBO.CityId);
            sqlCmd.Parameters.AddWithValue("@CityName", objStoreBO.CityName);
            sqlCmd.Parameters.AddWithValue("@Address", objStoreBO.Address);
            sqlCmd.Parameters.AddWithValue("@Picture", objStoreBO.Picture);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<StoreBO> lst = new List<StoreBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new StoreBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Address = dr["Address"].ToString(),
                        Picture = dr["Picture"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        CountryName = dr["CountryName"].ToString(),
                        CountryId = Convert.ToInt32(dr["CountryId"].ToString()),
                        StateName = dr["StateName"].ToString(),
                        StateId = Convert.ToInt32(dr["StateId"].ToString()),
                        CityName = dr["CityName"].ToString(),
                        CityId = Convert.ToInt32(dr["CityId"].ToString()),
                    });
                }

            }
            return lst;
        }
        public List<StoreBO> DeleteStore(StoreBO objStoreBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_delete_store";
            sqlCmd.Parameters.AddWithValue("@Id", objStoreBO.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<StoreBO> lst = new List<StoreBO>();
          
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new StoreBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<StoreBO> LoadStoreById(StoreBO objStoreBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_load_store_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", objStoreBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<StoreBO> lst = new List<StoreBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new StoreBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Address = dr["Address"].ToString(),
                        Picture = dr["Picture"].ToString(),
                        Status = Convert.ToInt32(dr["Status"].ToString()),
                        CountryName = dr["CountryName"].ToString(),
                        CountryId = Convert.ToInt32(dr["CountryId"].ToString()),
                        StateName = dr["StateName"].ToString(),
                        StateId = Convert.ToInt32(dr["StateId"].ToString()),
                        CityName = dr["CityName"].ToString(),
                        CityId = Convert.ToInt32(dr["CityId"].ToString()),
                    });
                }

            }
            return lst;
        }
        public DataTable LoadActiveStores()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_load_store";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            return dt;
        }
    }
}