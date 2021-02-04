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
    public class CartBL
    {
        public List<CartBO> SaveCart(CartBO pObjCartBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_comm_cart_insert";
            sqlCmd.Parameters.AddWithValue("@UserId", pObjCartBO.UserId);
            sqlCmd.Parameters.AddWithValue("@ItemId", pObjCartBO.ItemId);
            sqlCmd.Parameters.AddWithValue("@Quantity", pObjCartBO.Quantity);
            sqlCmd.Parameters.AddWithValue("@Status", pObjCartBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", pObjCartBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjCartBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<CartBO> lst = new List<CartBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new CartBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString())
                    });
                }

            }
            return lst;
        }
        public List<CartBO> LoadCartDetails(CartBO pObjCartBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_comm_cart_Detail";
            sqlCmd.Parameters.AddWithValue("@Id", pObjCartBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<CartBO> lst = new List<CartBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new CartBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Name = dr["Name"].ToString(),
                        Picture = dr["Picture"].ToString(),
                        SalePrice =Convert.ToDouble(dr["SalePrice"].ToString()),
                        Status = Convert.ToInt32(dr["Status"].ToString()),
                        Quantity = Convert.ToInt32(dr["Quantity"].ToString()),

                    }) ;
                }

            }
            return lst;
        }
        //public List<CartBO> LoadCartDetails(CartBO objCartBO)
        //{
        //    DataSet ds = new DataSet();
        //    SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
        //    DBHandler objDBHandler = new DBHandler();
        //    DataTable dt = new DataTable();
        //    SqlCommand sqlCmd = new SqlCommand();
        //    sqlCmd.CommandText = "usp_comm_cart_Detail";
        //    sqlCmd.Parameters.AddWithValue("@Id", objCartBO.Id);
        //    ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);
        //    objMSSQLDBHandler.Close();
        //    List<CartBO> lst = new List<CartBO>();
        //    if (dt.Rows.Count > 0)
        //    {

        //        foreach (DataRow dr in dt.Rows)
        //        {
        //            lst.Add(new CartBO
        //            {
        //                Id = Convert.ToInt32(dr["Id"].ToString()),
                        
        //                Status = Convert.ToInt32(dr["Status"].ToString()),

        //            });
        //        }

        //    }
        //    return lst;
        //}
        public List<CartBO> DeleteCart(CartBO pObjCartBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_comm_cart_Delete";

            sqlCmd.Parameters.AddWithValue("@Id", pObjCartBO.UserId);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<CartBO> lst = new List<CartBO>();
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new CartBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                    });
                }
            }
            else
            {
                lst.Add(new CartBO
                {
                    Id = 0,
                });
            }
            return lst;
        }
        public List<CartBO> DeleteCartById(CartBO pObjCartBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_comm_cart_delete_by_Product";
            sqlCmd.Parameters.AddWithValue("@Id", pObjCartBO.Id);
            sqlCmd.Parameters.AddWithValue("@UserId", pObjCartBO.UserId);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<CartBO> lst = new List<CartBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new CartBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Name = dr["Name"].ToString(),
                        Picture = dr["Picture"].ToString(),
                        SalePrice = Convert.ToDouble(dr["SalePrice"].ToString()),
                        Status = Convert.ToInt32(dr["Status"].ToString()),
                        Quantity = Convert.ToInt32(dr["Quantity"].ToString()),

                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
    }
}