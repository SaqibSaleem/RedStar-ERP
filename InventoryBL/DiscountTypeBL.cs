using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using InventoryBO;
using System.Data;
using System.Data.SqlClient;
using DBConnect.Models.DL.DataAccess;

namespace InventoryBL
{
    public class DiscountTypeBL
    {
        public List<DiscountTypeBO> LoadDiscountType()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_discount_type_load";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<DiscountTypeBO> lst = new List<DiscountTypeBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new DiscountTypeBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        FlatPer = Convert.ToInt32(dr["FlatPer"].ToString()),
                        Discount = Convert.ToDecimal(dr["Discount"].ToString())

                    });
                }

            }
            return lst;
        }
        public List<DiscountTypeBO> SaveDiscountType(DiscountTypeBO pObjDiscountTypeBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_discount_type_insert";
            sqlCmd.Parameters.AddWithValue("@Code", pObjDiscountTypeBO.Code);
            sqlCmd.Parameters.AddWithValue("@Name", pObjDiscountTypeBO.Name);
            sqlCmd.Parameters.AddWithValue("@Description", pObjDiscountTypeBO.Description);
            sqlCmd.Parameters.AddWithValue("@Status", pObjDiscountTypeBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", pObjDiscountTypeBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjDiscountTypeBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@FlatPer", pObjDiscountTypeBO.FlatPer);
            sqlCmd.Parameters.AddWithValue("@Discount", pObjDiscountTypeBO.Discount);

            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<DiscountTypeBO> lst = new List<DiscountTypeBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new DiscountTypeBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        FlatPer = Convert.ToInt32(dr["FlatPer"].ToString()),
                        Discount = Convert.ToDecimal(dr["Discount"].ToString())

                    });
                }

            }
            return lst;
        }
        public List<DiscountTypeBO> UpdateDiscountType(DiscountTypeBO pObjDiscountTypeBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_discount_type_Update";
            sqlCmd.Parameters.AddWithValue("@Id", pObjDiscountTypeBO.Id);
            sqlCmd.Parameters.AddWithValue("@Name", pObjDiscountTypeBO.Name);
            sqlCmd.Parameters.AddWithValue("@Code", pObjDiscountTypeBO.Code);
            sqlCmd.Parameters.AddWithValue("@Description", pObjDiscountTypeBO.Description);
            sqlCmd.Parameters.AddWithValue("@Status", pObjDiscountTypeBO.Status);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", pObjDiscountTypeBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", pObjDiscountTypeBO.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@FlatPer", pObjDiscountTypeBO.FlatPer);
            sqlCmd.Parameters.AddWithValue("@Discount", pObjDiscountTypeBO.Discount);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<DiscountTypeBO> lst = new List<DiscountTypeBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new DiscountTypeBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        FlatPer = Convert.ToInt32(dr["FlatPer"].ToString()),
                        Discount = Convert.ToDecimal(dr["Discount"].ToString())
                    });
                }

            }
            return lst;
        }
        public List<DiscountTypeBO> DeleteDiscountType(DiscountTypeBO pObjDiscountTypeBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_discount_type_delete";
            sqlCmd.Parameters.AddWithValue("@Id", pObjDiscountTypeBO.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<DiscountTypeBO> lst = new List<DiscountTypeBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new DiscountTypeBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                    });
                }

            }
            return lst;
        }
        public List<DiscountTypeBO> LoadDiscountTypeById(DiscountTypeBO pObjDiscountTypeBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_discount_type_load_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", pObjDiscountTypeBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<DiscountTypeBO> lst = new List<DiscountTypeBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new DiscountTypeBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),
                        Status = Convert.ToInt32(dr["Status"].ToString()),
                        FlatPer = Convert.ToInt32(dr["FlatPer"].ToString()),
                        Discount = Convert.ToDecimal(dr["Discount"].ToString())

                    });
                }

            }
            return lst;
        }
    }
}