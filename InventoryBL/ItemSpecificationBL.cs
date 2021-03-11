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
    public class ItemSpecificationBL
    {
        public List<ItemSpecificationBO> LoadItemSpecification()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_item_specification_load";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<ItemSpecificationBO> lst = new List<ItemSpecificationBO>();

            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ItemSpecificationBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        sStatus = dr["Status"].ToString(),
                        ItemName = dr["ItemName"].ToString(),
                        ItemId = Convert.ToInt32(dr["ItemId"].ToString()),
                        Description = dr["Description"].ToString(),
                        Name = dr["Name"].ToString(),
                        SpecificationName = dr["Name"].ToString(),
                        SpecificationId = Convert.ToInt32(dr["SpecificationId"].ToString()),
                        ItemSpecificationValue= dr["ItemSpecificationValue"].ToString()
                    });
                }

            }
            return lst;
        }
        public List<ItemSpecificationBO> SaveItemSpecification(ItemSpecificationBO objItemSpecificationBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_item_specification_insert";

            sqlCmd.Parameters.AddWithValue("@ItemId", objItemSpecificationBO.ItemId);
            sqlCmd.Parameters.AddWithValue("@ItemName", objItemSpecificationBO.ItemName);
            sqlCmd.Parameters.AddWithValue("@Name", objItemSpecificationBO.Name);
            sqlCmd.Parameters.AddWithValue("@Status", objItemSpecificationBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", objItemSpecificationBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", objItemSpecificationBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@Description", objItemSpecificationBO.Description);
            sqlCmd.Parameters.AddWithValue("@SpecificationId", objItemSpecificationBO.SpecificationId);
            sqlCmd.Parameters.AddWithValue("@SpecificationName", objItemSpecificationBO.SpecificationName);
            sqlCmd.Parameters.AddWithValue("@ItemSpecificationValue", objItemSpecificationBO.ItemSpecificationValue);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<ItemSpecificationBO> lst = new List<ItemSpecificationBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ItemSpecificationBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        sStatus = dr["Status"].ToString(),
                        ItemName = dr["ItemName"].ToString(),
                        ItemId = Convert.ToInt32(dr["ItemId"].ToString()),
                        Description = dr["Description"].ToString(),
                        Name = dr["Name"].ToString(),
                        SpecificationName = dr["Name"].ToString(),
                        SpecificationId = Convert.ToInt32(dr["SpecificationId"].ToString()),
                        ItemSpecificationValue = dr["ItemSpecificationValue"].ToString()
                    });
                }

            }
            return lst;
        }
        public List<ItemSpecificationBO> UpdateItemSpecification(ItemSpecificationBO objItemSpecificationBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_item_specification_Update";
            sqlCmd.Parameters.AddWithValue("@Id", objItemSpecificationBO.Id);
            sqlCmd.Parameters.AddWithValue("@ItemId", objItemSpecificationBO.ItemId);
            sqlCmd.Parameters.AddWithValue("@ItemName", objItemSpecificationBO.ItemName);
            sqlCmd.Parameters.AddWithValue("@Name", objItemSpecificationBO.Name);
            sqlCmd.Parameters.AddWithValue("@Status", objItemSpecificationBO.Status);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", objItemSpecificationBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", objItemSpecificationBO.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@Description", objItemSpecificationBO.Description);
            sqlCmd.Parameters.AddWithValue("@SpecificationId", objItemSpecificationBO.SpecificationId);
            sqlCmd.Parameters.AddWithValue("@SpecificationName", objItemSpecificationBO.SpecificationName);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<ItemSpecificationBO> lst = new List<ItemSpecificationBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ItemSpecificationBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        sStatus = dr["Status"].ToString(),
                        ItemName = dr["ItemName"].ToString(),
                        ItemId = Convert.ToInt32(dr["ItemId"].ToString()),
                        Description = dr["Description"].ToString(),
                        Name = dr["Name"].ToString(),
                        SpecificationName = dr["SpecificationName"].ToString(),
                        SpecificationId = Convert.ToInt32(dr["SpecificationId"].ToString()),
                        ItemSpecificationValue = dr["ItemSpecificationValue"].ToString()
                    });
                }

            }
            return lst;
        }
        public List<ItemSpecificationBO> DeleteItemSpecification(ItemSpecificationBO objItemSpecificationBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_item_specification_delete";
            sqlCmd.Parameters.AddWithValue("@Id", objItemSpecificationBO.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<ItemSpecificationBO> lst = new List<ItemSpecificationBO>();

            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ItemSpecificationBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<ItemSpecificationBO> LoadItemSpecificationById(ItemSpecificationBO objItemSpecificationBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_item_specification_load_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", objItemSpecificationBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<ItemSpecificationBO> lst = new List<ItemSpecificationBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ItemSpecificationBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Status = Convert.ToInt32(dr["Status"].ToString()),
                        ItemName = dr["ItemName"].ToString(),
                        ItemId = Convert.ToInt32(dr["ItemId"].ToString()),
                        Description = dr["Description"].ToString(),
                        Name = dr["Name"].ToString(),
                        SpecificationName = dr["SpecificationName"].ToString(),
                        SpecificationId = Convert.ToInt32(dr["SpecificationId"].ToString()),

                    });
                }

            }
            return lst;
        }
        public DataSet LoadActiveItemSpecification()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataSet ds = new DataSet();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_item_specification_lookup";
            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);
            objMSSQLDBHandler.Close();
            return ds;
            
        }
    }
}