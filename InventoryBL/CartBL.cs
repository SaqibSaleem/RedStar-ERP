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
                        ItemId =Convert.ToInt32(dr["ItemId"].ToString()),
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
        public List<OrderBO> SaveOrderDetail(OrderBO objOrderBO, DataTable OrderDetail,BilligAddressBO objBilligAddressBO,ShippingAddressBO objShippingAddressBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_comm_order_insert";

            sqlCmd.Parameters.AddWithValue("@OrderDate", objOrderBO.OrderDate);
            sqlCmd.Parameters.AddWithValue("@OrderNo", objOrderBO.OrderNo);
            sqlCmd.Parameters.AddWithValue("@OrderTotal", objOrderBO.OrderTotal);
            sqlCmd.Parameters.AddWithValue("@Status", objOrderBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", objOrderBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", objOrderBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            // Billing Address
            sqlCmd.Parameters.AddWithValue("@BillName", objBilligAddressBO.BillName);
            sqlCmd.Parameters.AddWithValue("@BillLastName", objBilligAddressBO.BillLastName);
            sqlCmd.Parameters.AddWithValue("@BillCompanyName", objBilligAddressBO.BillCompanyName);
            sqlCmd.Parameters.AddWithValue("@BillAddress", objBilligAddressBO.BillAddress);
            sqlCmd.Parameters.AddWithValue("@BillCity", objBilligAddressBO.BillCity);
            sqlCmd.Parameters.AddWithValue("@BillEmailAddress", objBilligAddressBO.BillEmailAddress);
            sqlCmd.Parameters.AddWithValue("@BillNumber", objBilligAddressBO.BillNumber);
            // Shipping Address
            sqlCmd.Parameters.AddWithValue("@ShipName", objShippingAddressBO.ShipName);
            sqlCmd.Parameters.AddWithValue("@ShipLastName", objShippingAddressBO.ShipLastName);
            sqlCmd.Parameters.AddWithValue("@ShipCompanyName", objShippingAddressBO.ShipCompanyName);
            sqlCmd.Parameters.AddWithValue("@ShipAddress", objShippingAddressBO.ShipAddress);
            sqlCmd.Parameters.AddWithValue("@ShipCity", objShippingAddressBO.ShipCity);
            sqlCmd.Parameters.AddWithValue("@ShipNotes", objShippingAddressBO.ShipNotes);

            sqlCmd.Parameters.AddWithValue("@typeOrderDetail", OrderDetail);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<OrderBO> lst = new List<OrderBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new OrderBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        sStatus = dr["Status"].ToString(),
                    });
                }
            }
            return lst;
        }
        public List<OrderBO> LoadOrder()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_comm_order_load";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<OrderBO> lst = new List<OrderBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new OrderBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        OrderDate =Convert.ToDateTime(dr["OrderDate"].ToString()),
                        OrderNo = dr["OrderNo"].ToString(),
                        OrderTotal =Convert.ToDouble(dr["OrderTotal"].ToString()),
                        sStatus =dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public DataSet LoadOrderById(OrderBO objOrderBOBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataSet ds = new DataSet();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_comm_order_load_by_id";
            sqlCmd.Parameters.AddWithValue("@Id", objOrderBOBO.Id);
            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);

            objMSSQLDBHandler.Close();
            return ds;
        }
        public List<OrderBO> UpdateOrderStatus(OrderBO pObjOrderBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_comm_order_status_update";
            sqlCmd.Parameters.AddWithValue("@Id", pObjOrderBO.Id);
            sqlCmd.Parameters.AddWithValue("@Status", pObjOrderBO.Status);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", pObjOrderBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", pObjOrderBO.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<OrderBO> lst = new List<OrderBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new OrderBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        sStatus = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public DataSet LoadOrderDetailsLookUp(OrderBO objOrderBO)
        {
            DataSet ds = new DataSet();
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_comm_Order_Detail_Lookup";
            sqlCmd.Parameters.AddWithValue("@Id", objOrderBO.Id);
            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);
            objMSSQLDBHandler.Close();
            return ds;
        }
        public DataSet LoadBillingAddressLookup(OrderBO objOrderBO)
        {
            DataSet ds = new DataSet();
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_comm_Address_Lookup";
            sqlCmd.Parameters.AddWithValue("@Id", objOrderBO.Id);
            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);
            objMSSQLDBHandler.Close();
            return ds;
        }
    }
}