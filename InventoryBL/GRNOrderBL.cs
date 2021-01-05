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
    public class GRNOrderBL
    {
        public List<GRNOrderBO> LoadGRNOrder()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_grn_order_load";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<GRNOrderBO> lst = new List<GRNOrderBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new GRNOrderBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        PurchaseOrderNo = dr["PurchaseOrderNo"].ToString(),
                        VendorName = dr["VendorName"].ToString(),
                        BillNo = dr["BillNo"].ToString(),
                        sStatus = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public DataSet LoadGRNOrderLookup()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataSet ds = new DataSet();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_grn_order_lookup_load";
            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);
            objMSSQLDBHandler.Close();
            return ds;
        }
        public List<GRNOrderBO> SaveGRNOrderDetail(GRNOrderBO objGRNOrderBO, DataTable dtGRNOrderDetail)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_grn_order_insert";

            sqlCmd.Parameters.AddWithValue("@OrderDate", objGRNOrderBO.OrderDate);
            sqlCmd.Parameters.AddWithValue("@VendorId", objGRNOrderBO.VendorId);
            sqlCmd.Parameters.AddWithValue("@VendorName", objGRNOrderBO.VendorName);
            sqlCmd.Parameters.AddWithValue("@PurchaseOrderId", objGRNOrderBO.PurchaseOrderId);
            sqlCmd.Parameters.AddWithValue("@PurchaseOrderNo", objGRNOrderBO.PurchaseOrderNo);
            sqlCmd.Parameters.AddWithValue("@BillNo", objGRNOrderBO.BillNo);
            sqlCmd.Parameters.AddWithValue("@YearNo", objGRNOrderBO.YearNo);
            sqlCmd.Parameters.AddWithValue("@MonthNo", objGRNOrderBO.MonthNo);
            sqlCmd.Parameters.AddWithValue("@FinancialYearId", objGRNOrderBO.FinancialYearId);
            sqlCmd.Parameters.AddWithValue("@FinanicialYearNo", objGRNOrderBO.FinanicialYearNo);
            sqlCmd.Parameters.AddWithValue("@Status", objGRNOrderBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", objGRNOrderBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", objGRNOrderBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            sqlCmd.Parameters.AddWithValue("@typeGRNOrderDetail", dtGRNOrderDetail);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<GRNOrderBO> lst = new List<GRNOrderBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new GRNOrderBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        OrderDate = Convert.ToDateTime(dr["OrderDate"].ToString()),
                        VendorId = Convert.ToInt32(dr["VendorId"].ToString()),
                        VendorName = dr["VendorName"].ToString(),
                        BillNo = dr["BillNo"].ToString(),
                        DiscountId = Convert.ToInt32(dr["DiscountId"].ToString()),
                        DiscountType = dr["DiscountType"].ToString(),
                        DiscountValue = Convert.ToDecimal(dr["DiscountValue"].ToString()),
                        OrderTotal = Convert.ToDecimal(dr["OrderTotal"].ToString()),
                        DiscountTotal = Convert.ToDecimal(dr["DiscountTotal"].ToString()),
                        SalesTax = Convert.ToDecimal(dr["SalesTax"].ToString()),
                        FurtherTax = Convert.ToDecimal(dr["FurtherTax"].ToString()),
                        NetAmount = Convert.ToDecimal(dr["NetAmount"].ToString()),
                        YearNo = Convert.ToInt32(dr["YearNo"].ToString()),
                        MonthNo = Convert.ToInt32(dr["MonthNo"].ToString()),
                        FinancialYearId = Convert.ToInt32(dr["FinancialYearId"].ToString()),
                        FinanicialYearNo = Convert.ToInt32(dr["FinanicialYearNo"].ToString()),
                        sStatus = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public DataSet PrintGRNOrderDetails(GRNOrderBO objGRNOrderBOBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataSet ds = new DataSet();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_grn_order_Print_load";
            sqlCmd.Parameters.AddWithValue("@Id", objGRNOrderBOBO.Id);
            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);

            objMSSQLDBHandler.Close();
            return ds;
        }
    }
}