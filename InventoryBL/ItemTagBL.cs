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
    public class ItemTagBL
    {
        public List<ItemTagBO> LoadItemTag()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_item_tag_load";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<ItemTagBO> lst = new List<ItemTagBO>();

            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ItemTagBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        sStatus = dr["Status"].ToString(),
                        ItemName = dr["ItemName"].ToString(),
                        ItemId = Convert.ToInt32(dr["ItemId"].ToString()),
                        TagName = dr["TagName"].ToString(),
                        Name = dr["Name"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<ItemTagBO> SaveItemTag(ItemTagBO objItemTagBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_item_tag_insert";

            sqlCmd.Parameters.AddWithValue("@ItemId", objItemTagBO.ItemId);
            sqlCmd.Parameters.AddWithValue("@ItemName", objItemTagBO.ItemName);
            sqlCmd.Parameters.AddWithValue("@Name", objItemTagBO.Name);
            sqlCmd.Parameters.AddWithValue("@Status", objItemTagBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", objItemTagBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", objItemTagBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@Description", objItemTagBO.Description);
            sqlCmd.Parameters.AddWithValue("@TagId", objItemTagBO.TagId);
            sqlCmd.Parameters.AddWithValue("@TagName", objItemTagBO.TagName);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<ItemTagBO> lst = new List<ItemTagBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ItemTagBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        sStatus = dr["Status"].ToString(),
                        ItemName = dr["ItemName"].ToString(),
                        ItemId = Convert.ToInt32(dr["ItemId"].ToString()),
                        TagName = dr["TagName"].ToString(),
                        Name = dr["Name"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<ItemTagBO> UpdateItemTag(ItemTagBO objItemTagBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_item_tag_Update";
            sqlCmd.Parameters.AddWithValue("@Id", objItemTagBO.Id);
            sqlCmd.Parameters.AddWithValue("@ItemId", objItemTagBO.ItemId);
            sqlCmd.Parameters.AddWithValue("@ItemName", objItemTagBO.ItemName);
            sqlCmd.Parameters.AddWithValue("@Name", objItemTagBO.Name);
            sqlCmd.Parameters.AddWithValue("@Status", objItemTagBO.Status);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", objItemTagBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", objItemTagBO.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@Description", objItemTagBO.Description);
            sqlCmd.Parameters.AddWithValue("@TagId", objItemTagBO.TagId);
            sqlCmd.Parameters.AddWithValue("@TagName", objItemTagBO.TagName);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<ItemTagBO> lst = new List<ItemTagBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ItemTagBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        sStatus = dr["Status"].ToString(),
                        ItemName = dr["ItemName"].ToString(),
                        ItemId = Convert.ToInt32(dr["ItemId"].ToString()),
                        TagName = dr["TagName"].ToString(),
                        Name = dr["Name"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<ItemTagBO> DeleteItemTag(ItemTagBO objItemTagBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_item_tag_delete";
            sqlCmd.Parameters.AddWithValue("@Id", objItemTagBO.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<ItemTagBO> lst = new List<ItemTagBO>();

            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ItemTagBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<ItemTagBO> LoadItemTagById(ItemTagBO objItemTagBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_item_tag_load_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", objItemTagBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<ItemTagBO> lst = new List<ItemTagBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ItemTagBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Status = Convert.ToInt32(dr["Status"].ToString()),
                        ItemName = dr["ItemName"].ToString(),
                        ItemId = Convert.ToInt32(dr["ItemId"].ToString()),
                        TagName = dr["TagName"].ToString(),
                        TagId = Convert.ToInt32(dr["TagId"].ToString()),
                        Name = dr["Name"].ToString(),

                    });
                }

            }
            return lst;
        }
        public DataSet LoadActiveItemTag()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataSet ds = new DataSet();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_item_tag_lookup";
            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);
            objMSSQLDBHandler.Close();
            return ds;
        }
    }
}