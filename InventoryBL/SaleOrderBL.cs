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
    public class SaleOrderBL
    {
        public List<SaleOrderBO> LoadSaleOrder()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_sale_order_load";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<SaleOrderBO> lst = new List<SaleOrderBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new SaleOrderBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        CustomerName = dr["CustomerName"].ToString(),
                        BillNo = dr["BillNo"].ToString(),
                        sStatus = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public DataSet LoadSaleOrderLookup()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataSet ds = new DataSet();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_sale_order_lookup_load";
            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);
            objMSSQLDBHandler.Close();
            return ds;
        }
        public List<SaleOrderBO> SaveSaleOrderDetail(SaleOrderBO objSaleOrderBO, DataTable dtSaleOrderDetail)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_sale_order_insert";

            sqlCmd.Parameters.AddWithValue("@OrderDate", objSaleOrderBO.OrderDate);
            sqlCmd.Parameters.AddWithValue("@CustomerId", objSaleOrderBO.CustomerId);
            sqlCmd.Parameters.AddWithValue("@CustomerName", objSaleOrderBO.CustomerName);
            sqlCmd.Parameters.AddWithValue("@BillNo", objSaleOrderBO.BillNo);
            sqlCmd.Parameters.AddWithValue("@YearNo", objSaleOrderBO.YearNo);
            sqlCmd.Parameters.AddWithValue("@MonthNo", objSaleOrderBO.MonthNo);
            sqlCmd.Parameters.AddWithValue("@FinancialYearId", objSaleOrderBO.FinancialYearId);
            sqlCmd.Parameters.AddWithValue("@FinanicialYearNo", objSaleOrderBO.FinanicialYearNo);
            sqlCmd.Parameters.AddWithValue("@Status", objSaleOrderBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", objSaleOrderBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", objSaleOrderBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            sqlCmd.Parameters.AddWithValue("@typeSaleOrderDetail", dtSaleOrderDetail);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<SaleOrderBO> lst = new List<SaleOrderBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new SaleOrderBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        OrderDate = Convert.ToDateTime(dr["OrderDate"].ToString()),
                        CustomerName = dr["CustomerName"].ToString(),
                        BillNo = dr["BillNo"].ToString(),
                        sStatus = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public DataSet PrintSaleOrderDetails(SaleOrderBO objSaleOrderBOBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataSet ds = new DataSet();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_sale_order_Print_load";
            sqlCmd.Parameters.AddWithValue("@Id", objSaleOrderBOBO.Id);
            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);

            objMSSQLDBHandler.Close();
            return ds;
        }
    }
}