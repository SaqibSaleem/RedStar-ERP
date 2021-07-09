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
    public class AttributeBL
    {
        public List<AttributeBO> LoadAttribute()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_load_attribute";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<AttributeBO> lst = new List<AttributeBO>();
         
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new AttributeBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),
                        Picture = dr["Picture"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        sAvailableEcomm = dr["sAvailableEcomm"].ToString()
                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<AttributeBO> SaveAttribute(AttributeBO objAttributeBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_insert_attribute";
            sqlCmd.Parameters.AddWithValue("@Code", objAttributeBO.Code);
            sqlCmd.Parameters.AddWithValue("@Name", objAttributeBO.Name);
            sqlCmd.Parameters.AddWithValue("@Description", objAttributeBO.Description);
            sqlCmd.Parameters.AddWithValue("@Status", objAttributeBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", objAttributeBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", objAttributeBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", objAttributeBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", objAttributeBO.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            sqlCmd.Parameters.AddWithValue("@Picture", objAttributeBO.Picture);
            sqlCmd.Parameters.AddWithValue("@AvailableEcomm", objAttributeBO.AvailableEcomm);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<AttributeBO> lst = new List<AttributeBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new AttributeBO
                    {
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),
                        Picture = dr["Picture"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        sAvailableEcomm = dr["sAvailableEcomm"].ToString()
                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<AttributeBO> UpdateAttribute(AttributeBO objAttributeBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_update_attribute";
            sqlCmd.Parameters.AddWithValue("@Id", objAttributeBO.Id);
            sqlCmd.Parameters.AddWithValue("@Code", objAttributeBO.Code);
            sqlCmd.Parameters.AddWithValue("@Name", objAttributeBO.Name);
            sqlCmd.Parameters.AddWithValue("@Description", objAttributeBO.Description);
            sqlCmd.Parameters.AddWithValue("@Status", objAttributeBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", objAttributeBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", objAttributeBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", objAttributeBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", objAttributeBO.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            sqlCmd.Parameters.AddWithValue("@Picture", objAttributeBO.Picture);
            sqlCmd.Parameters.AddWithValue("@AvailableEcomm", objAttributeBO.AvailableEcomm);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<AttributeBO> lst = new List<AttributeBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new AttributeBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),
                        Picture = dr["Picture"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        sAvailableEcomm = dr["sAvailableEcomm"].ToString()
                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<AttributeBO> DeleteAttribute(AttributeBO objAttributeBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_delete_attribute";
            sqlCmd.Parameters.AddWithValue("@Id", objAttributeBO.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<AttributeBO> lst = new List<AttributeBO>();
         
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new AttributeBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<AttributeBO> LoadAttributeById(AttributeBO objAttributeBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_load_attribute_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", objAttributeBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<AttributeBO> lst = new List<AttributeBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new AttributeBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Picture = dr["Picture"].ToString(),
                        Description = dr["Description"].ToString(),
                        Status = Convert.ToInt32(dr["Status"].ToString()),
                           sAvailableEcomm = dr["sAvailableEcomm"].ToString(),
                              AvailableEcomm =Convert.ToInt32(dr["AvailableEcomm"].ToString())
                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public DataTable LoadActiveAttribute()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_load_attribute";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            return dt;
        }
    }
}