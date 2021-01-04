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
    public class PurchaseOrderBL
    {
        public List<PurchaseOrderBO> LoadPurchaseOrder()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_purchase_order_load";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<PurchaseOrderBO> lst = new List<PurchaseOrderBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new PurchaseOrderBO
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
        public List<PurchaseOrderBO> SavePurchaseOrder(PurchaseOrderBO objPurchaseOrderBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_purchase_order_insert";

            sqlCmd.Parameters.AddWithValue("@OrderDate", objPurchaseOrderBO.OrderDate);
            sqlCmd.Parameters.AddWithValue("@VendorId", objPurchaseOrderBO.VendorId);
            sqlCmd.Parameters.AddWithValue("@VendorName", objPurchaseOrderBO.VendorName);
            sqlCmd.Parameters.AddWithValue("@BillNo", objPurchaseOrderBO.BillNo);
            //sqlCmd.Parameters.AddWithValue("@DiscountId", objPurchaseOrderBO.DiscountId);
            //sqlCmd.Parameters.AddWithValue("@DiscountType", objPurchaseOrderBO.DiscountType);
            //sqlCmd.Parameters.AddWithValue("@DiscountValue", objPurchaseOrderBO.DiscountValue);
            //sqlCmd.Parameters.AddWithValue("@OrderTotal", objPurchaseOrderBO.OrderTotal);
            //sqlCmd.Parameters.AddWithValue("@DiscountTotal", objPurchaseOrderBO.DiscountTotal);
            //sqlCmd.Parameters.AddWithValue("@SalesTax", objPurchaseOrderBO.SalesTax);
            //sqlCmd.Parameters.AddWithValue("@FurtherTax", objPurchaseOrderBO.FurtherTax);
            //sqlCmd.Parameters.AddWithValue("@NetAmount", objPurchaseOrderBO.NetAmount);
            sqlCmd.Parameters.AddWithValue("@YearNo", objPurchaseOrderBO.YearNo);
            sqlCmd.Parameters.AddWithValue("@MonthNo", objPurchaseOrderBO.MonthNo);
            sqlCmd.Parameters.AddWithValue("@FinancialYearId", objPurchaseOrderBO.FinancialYearId);
            sqlCmd.Parameters.AddWithValue("@FinanicialYearNo", objPurchaseOrderBO.FinanicialYearNo);
            sqlCmd.Parameters.AddWithValue("@Status", objPurchaseOrderBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", objPurchaseOrderBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", objPurchaseOrderBO.CreatedDate);



            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<PurchaseOrderBO> lst = new List<PurchaseOrderBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new PurchaseOrderBO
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
        public List<PurchaseOrderBO> UpdatePurchaseOrder(PurchaseOrderBO objPurchaseOrderBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_purchase_order_Update";
            sqlCmd.Parameters.AddWithValue("@Id", objPurchaseOrderBO.Id);

            sqlCmd.Parameters.AddWithValue("@OrderDate", objPurchaseOrderBO.OrderDate);
            sqlCmd.Parameters.AddWithValue("@VendorId", objPurchaseOrderBO.VendorId);
            sqlCmd.Parameters.AddWithValue("@VendorName", objPurchaseOrderBO.VendorName);
            sqlCmd.Parameters.AddWithValue("@BillNo", objPurchaseOrderBO.BillNo);
            //sqlCmd.Parameters.AddWithValue("@DiscountId", objPurchaseOrderBO.DiscountId);
            //sqlCmd.Parameters.AddWithValue("@DiscountType", objPurchaseOrderBO.DiscountType);
            //sqlCmd.Parameters.AddWithValue("@DiscountValue", objPurchaseOrderBO.DiscountValue);
            //sqlCmd.Parameters.AddWithValue("@OrderTotal", objPurchaseOrderBO.OrderTotal);
            //sqlCmd.Parameters.AddWithValue("@DiscountTotal", objPurchaseOrderBO.DiscountTotal);
            //sqlCmd.Parameters.AddWithValue("@SalesTax", objPurchaseOrderBO.SalesTax);
            //sqlCmd.Parameters.AddWithValue("@FurtherTax", objPurchaseOrderBO.FurtherTax);
            //sqlCmd.Parameters.AddWithValue("@NetAmount", objPurchaseOrderBO.NetAmount);
            sqlCmd.Parameters.AddWithValue("@YearNo", objPurchaseOrderBO.YearNo);
            sqlCmd.Parameters.AddWithValue("@MonthNo", objPurchaseOrderBO.MonthNo);
            sqlCmd.Parameters.AddWithValue("@FinancialYearId", objPurchaseOrderBO.FinancialYearId);
            sqlCmd.Parameters.AddWithValue("@FinanicialYearNo", objPurchaseOrderBO.FinanicialYearNo);
            sqlCmd.Parameters.AddWithValue("@Status", objPurchaseOrderBO.Status);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", objPurchaseOrderBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", objPurchaseOrderBO.ModifiedDate);

            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<PurchaseOrderBO> lst = new List<PurchaseOrderBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new PurchaseOrderBO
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
        public List<PurchaseOrderBO> DeletePurchaseOrder(PurchaseOrderBO objPurchaseOrderBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_purchase_order_delete";
            sqlCmd.Parameters.AddWithValue("@Id", objPurchaseOrderBO.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<PurchaseOrderBO> lst = new List<PurchaseOrderBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new PurchaseOrderBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<PurchaseOrderBO> LoadPurchaseOrderById(PurchaseOrderBO objPurchaseOrderBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_purchase_order_load_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", objPurchaseOrderBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<PurchaseOrderBO> lst = new List<PurchaseOrderBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new PurchaseOrderBO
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
                        Status = Convert.ToInt32(dr["Status"].ToString()),
                    });
                }

            }
            return lst;
        }
        public DataSet LoadPurchaseOrderLookup()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataSet ds = new DataSet();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_purchase_order_lookup_load";

            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);

            objMSSQLDBHandler.Close();
            return ds;
        }
        public List<PurchaseOrderBO> SavePurchaseOrderDetail(PurchaseOrderBO objPurchaseOrderBO, DataTable dtPurchaseOrderDetail)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_purchase_order_insert";

            sqlCmd.Parameters.AddWithValue("@OrderDate", objPurchaseOrderBO.OrderDate);
            sqlCmd.Parameters.AddWithValue("@VendorId", objPurchaseOrderBO.VendorId);
            sqlCmd.Parameters.AddWithValue("@VendorName", objPurchaseOrderBO.VendorName);
            sqlCmd.Parameters.AddWithValue("@BillNo", objPurchaseOrderBO.BillNo);
            sqlCmd.Parameters.AddWithValue("@DiscountId", objPurchaseOrderBO.DiscountId);
            sqlCmd.Parameters.AddWithValue("@DiscountType", objPurchaseOrderBO.DiscountType);
            sqlCmd.Parameters.AddWithValue("@DiscountValue", objPurchaseOrderBO.DiscountValue);
            sqlCmd.Parameters.AddWithValue("@OrderTotal", objPurchaseOrderBO.OrderTotal);
            sqlCmd.Parameters.AddWithValue("@DiscountTotal", objPurchaseOrderBO.DiscountTotal);
            sqlCmd.Parameters.AddWithValue("@SalesTax", objPurchaseOrderBO.SalesTax);
            sqlCmd.Parameters.AddWithValue("@FurtherTax", objPurchaseOrderBO.FurtherTax);
            sqlCmd.Parameters.AddWithValue("@NetAmount", objPurchaseOrderBO.NetAmount);
            sqlCmd.Parameters.AddWithValue("@YearNo", objPurchaseOrderBO.YearNo);
            sqlCmd.Parameters.AddWithValue("@MonthNo", objPurchaseOrderBO.MonthNo);
            sqlCmd.Parameters.AddWithValue("@FinancialYearId", objPurchaseOrderBO.FinancialYearId);
            sqlCmd.Parameters.AddWithValue("@FinanicialYearNo", objPurchaseOrderBO.FinanicialYearNo);
            sqlCmd.Parameters.AddWithValue("@Status", objPurchaseOrderBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", objPurchaseOrderBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", objPurchaseOrderBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            sqlCmd.Parameters.AddWithValue("@typepruchaseorderdetail", dtPurchaseOrderDetail);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<PurchaseOrderBO> lst = new List<PurchaseOrderBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new PurchaseOrderBO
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

    }
}