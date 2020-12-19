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
    public class StoreRequisitionIssueItemBL
    {
        public List<StoreRequisitionIssueItemBO> LoadStoreRequisitionIssueItem()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_store_requisition_issue_item_load";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<StoreRequisitionIssueItemBO> lst = new List<StoreRequisitionIssueItemBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new StoreRequisitionIssueItemBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        OrderDate = Convert.ToDateTime(dr["OrderDate"].ToString()),
                        EmployeeId = Convert.ToInt32(dr["EmployeeId"].ToString()),
                        FullName = dr["FullName"].ToString(),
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
                        RequistionId = Convert.ToInt32(dr["RequistionId"].ToString()),
                        RequistionNo = dr["RequistionNo"].ToString()

                    });
                }

            }
            return lst;
        }
        public List<StoreRequisitionIssueItemBO> SaveStoreRequisitionIssueItemDetail(StoreRequisitionIssueItemBO objStoreRequisitionIssueItemBO, DataTable dtStoreRequisitionIssueItemBLDetail)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_store_requisition_item_issue_insert";

            //  sqlCmd.Parameters.AddWithValue("@OrderDate", objStoreRequisitionIssueItemBO.OrderDate);
            sqlCmd.Parameters.AddWithValue("@EmployeeId", objStoreRequisitionIssueItemBO.EmployeeId);
            sqlCmd.Parameters.AddWithValue("@FullName", objStoreRequisitionIssueItemBO.FullName);
            sqlCmd.Parameters.AddWithValue("@BillNo", objStoreRequisitionIssueItemBO.BillNo);
            sqlCmd.Parameters.AddWithValue("@RequistionId", objStoreRequisitionIssueItemBO.RequistionId);
            sqlCmd.Parameters.AddWithValue("@RequistionNo", objStoreRequisitionIssueItemBO.RequistionNo);
            sqlCmd.Parameters.AddWithValue("@DiscountId", objStoreRequisitionIssueItemBO.DiscountId);
            sqlCmd.Parameters.AddWithValue("@DiscountType", objStoreRequisitionIssueItemBO.DiscountType);
            sqlCmd.Parameters.AddWithValue("@DiscountValue", objStoreRequisitionIssueItemBO.DiscountValue);
            sqlCmd.Parameters.AddWithValue("@OrderTotal", objStoreRequisitionIssueItemBO.OrderTotal);
            sqlCmd.Parameters.AddWithValue("@DiscountTotal", objStoreRequisitionIssueItemBO.DiscountTotal);
            sqlCmd.Parameters.AddWithValue("@SalesTax", objStoreRequisitionIssueItemBO.SalesTax);
            sqlCmd.Parameters.AddWithValue("@FurtherTax", objStoreRequisitionIssueItemBO.FurtherTax);
            sqlCmd.Parameters.AddWithValue("@NetAmount", objStoreRequisitionIssueItemBO.NetAmount);
            sqlCmd.Parameters.AddWithValue("@YearNo", objStoreRequisitionIssueItemBO.YearNo);
            sqlCmd.Parameters.AddWithValue("@MonthNo", objStoreRequisitionIssueItemBO.MonthNo);
            sqlCmd.Parameters.AddWithValue("@FinancialYearId", objStoreRequisitionIssueItemBO.FinancialYearId);
            sqlCmd.Parameters.AddWithValue("@FinanicialYearNo", objStoreRequisitionIssueItemBO.FinanicialYearNo);
            sqlCmd.Parameters.AddWithValue("@Status", objStoreRequisitionIssueItemBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", objStoreRequisitionIssueItemBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", objStoreRequisitionIssueItemBO.CreatedDate);

            sqlCmd.Parameters.AddWithValue("@TotalQty", objStoreRequisitionIssueItemBO.TotalQty);
            sqlCmd.Parameters.AddWithValue("@OrderDate", objStoreRequisitionIssueItemBO.OrderDueDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            sqlCmd.Parameters.AddWithValue("@typeStoreRequisitionIssueItemdetail", dtStoreRequisitionIssueItemBLDetail);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<StoreRequisitionIssueItemBO> lst = new List<StoreRequisitionIssueItemBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new StoreRequisitionIssueItemBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        OrderDate = Convert.ToDateTime(dr["OrderDate"].ToString()),
                        EmployeeId = Convert.ToInt32(dr["EmployeeId"].ToString()),
                        FullName = dr["FullName"].ToString(),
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
        public DataSet LoadStoreRequisitionIssueItemLookup()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataSet ds = new DataSet();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_store_requisition_item_issue_lookup_load";

            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);

            objMSSQLDBHandler.Close();
            return ds;
        }
        public DataSet LoadIssueItemDetailPrintById(StoreRequisitionIssueItemBO objStoreRequisitionIssueItemBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataSet ds = new DataSet();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_store_requisition_issue_item_with_detail_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", objStoreRequisitionIssueItemBO.Id);
            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);

            objMSSQLDBHandler.Close();
            return ds;
        }
   
}
}