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
    public class ItemTypeBL
    {
        public List<ItemTypeBO> LoadItemType()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_load_ItemType";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<ItemTypeBO> lst = new List<ItemTypeBO>();
        
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ItemTypeBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),
                        Picture = dr["Picture"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<ItemTypeBO> SaveItemType(ItemTypeBO objItemTypeBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_insert_ItemType";
            sqlCmd.Parameters.AddWithValue("@Code", objItemTypeBO.Code);
            sqlCmd.Parameters.AddWithValue("@Name", objItemTypeBO.Name);
            sqlCmd.Parameters.AddWithValue("@Description", objItemTypeBO.Description);
            sqlCmd.Parameters.AddWithValue("@Status", objItemTypeBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", objItemTypeBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", objItemTypeBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", objItemTypeBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", objItemTypeBO.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            sqlCmd.Parameters.AddWithValue("@Picture", objItemTypeBO.Picture);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<ItemTypeBO> lst = new List<ItemTypeBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ItemTypeBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),
                        Picture = dr["Picture"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<ItemTypeBO> UpdateItemType(ItemTypeBO objItemTypeBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_update_ItemType";
            sqlCmd.Parameters.AddWithValue("@Id", objItemTypeBO.Id);
            sqlCmd.Parameters.AddWithValue("@Code", objItemTypeBO.Code);
            sqlCmd.Parameters.AddWithValue("@Name", objItemTypeBO.Name);
            sqlCmd.Parameters.AddWithValue("@Description", objItemTypeBO.Description);
            sqlCmd.Parameters.AddWithValue("@Status", objItemTypeBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", objItemTypeBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", objItemTypeBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", objItemTypeBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", objItemTypeBO.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            sqlCmd.Parameters.AddWithValue("@Picture", objItemTypeBO.Picture);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<ItemTypeBO> lst = new List<ItemTypeBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ItemTypeBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),
                        Picture = dr["Picture"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<ItemTypeBO> DeleteItemType(ItemTypeBO objItemTypeBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_delete_ItemType";
            sqlCmd.Parameters.AddWithValue("@Id", objItemTypeBO.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<ItemTypeBO> lst = new List<ItemTypeBO>();
         
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ItemTypeBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<ItemTypeBO> LoadItemTypeById(ItemTypeBO objItemTypeBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_load_ItemType_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", objItemTypeBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<ItemTypeBO> lst = new List<ItemTypeBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ItemTypeBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Picture = dr["Picture"].ToString(),
                        Description = dr["Description"].ToString(),
                        Status = Convert.ToInt32(dr["Status"].ToString())
                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public DataTable LoadActiveItemType()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_load_ItemType";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            return dt;
        }
    }
}