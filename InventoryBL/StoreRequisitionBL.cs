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
    public class StoreRequisitionBL
    {
        public List<StoreRequisitionBO> LoadStoreRequisition()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_store_requisition_load";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<StoreRequisitionBO> lst = new List<StoreRequisitionBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new StoreRequisitionBO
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
        public List<StoreRequisitionBO> DeleteStoreRequisition(StoreRequisitionBO objStoreRequisitionBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_store_requisition_delete";
            sqlCmd.Parameters.AddWithValue("@Id", objStoreRequisitionBO.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<StoreRequisitionBO> lst = new List<StoreRequisitionBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new StoreRequisitionBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<StoreRequisitionBO> LoadStoreRequisitionById(StoreRequisitionBO objStoreRequisitionBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_store_requisition_load_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", objStoreRequisitionBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<StoreRequisitionBO> lst = new List<StoreRequisitionBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new StoreRequisitionBO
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
                        Status = Convert.ToInt32(dr["Status"].ToString()),
                        TotalQty = Convert.ToDouble(dr["TotalQty"].ToString())
                    });
                }

            }
            return lst;
        }
        public List<StoreRequisitionBO> LoadStoreRequisitionDetailById(StoreRequisitionBO objStoreRequisitionBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataSet ds = new DataSet();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_store_requisition_with_detail_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", objStoreRequisitionBO.Id);
            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);

            objMSSQLDBHandler.Close();
            List<StoreRequisitionBO> lst = new List<StoreRequisitionBO>();
            if (ds.Tables[0].Rows.Count > 0)
            {
                List<StoreRequisitionDetailBO> lstDetail = new List<StoreRequisitionDetailBO>();
                if (ds.Tables[1].Rows.Count > 0)
                {

                    foreach (DataRow drDetail in ds.Tables[1].Rows)
                    {
                        lstDetail.Add(new StoreRequisitionDetailBO
                        {
                            Id = Convert.ToInt32(drDetail["Id"].ToString()),
                            ItemId = Convert.ToInt32(drDetail["ItemId"].ToString()),
                            ItemName = drDetail["ItemName"].ToString(),
                            Quantity = Convert.ToDouble(drDetail["Quantity"].ToString())

                        });
                    }
                }
                StoreRequisitionBO objStoreRequisitionLstBO = new StoreRequisitionBO();
                objStoreRequisitionLstBO.Id = Convert.ToInt32(ds.Tables[0].Rows[0]["Id"].ToString());
                objStoreRequisitionLstBO.OrderDate = Convert.ToDateTime(ds.Tables[0].Rows[0]["OrderDate"].ToString());
                objStoreRequisitionLstBO.EmployeeId = Convert.ToInt32(ds.Tables[0].Rows[0]["EmployeeId"].ToString());
                objStoreRequisitionLstBO.FullName = ds.Tables[0].Rows[0]["FullName"].ToString();
                objStoreRequisitionLstBO.BillNo = ds.Tables[0].Rows[0]["BillNo"].ToString();
                objStoreRequisitionLstBO.DiscountId = Convert.ToInt32(ds.Tables[0].Rows[0]["DiscountId"].ToString());
                objStoreRequisitionLstBO.DiscountType = ds.Tables[0].Rows[0]["DiscountType"].ToString();
                objStoreRequisitionLstBO.DiscountValue = Convert.ToDecimal(ds.Tables[0].Rows[0]["DiscountValue"].ToString());
                objStoreRequisitionLstBO.OrderTotal = Convert.ToDecimal(ds.Tables[0].Rows[0]["OrderTotal"].ToString());
                objStoreRequisitionLstBO.DiscountTotal = Convert.ToDecimal(ds.Tables[0].Rows[0]["DiscountTotal"].ToString());
                objStoreRequisitionLstBO.SalesTax = Convert.ToDecimal(ds.Tables[0].Rows[0]["SalesTax"].ToString());
                objStoreRequisitionLstBO.FurtherTax = Convert.ToDecimal(ds.Tables[0].Rows[0]["FurtherTax"].ToString());
                objStoreRequisitionLstBO.NetAmount = Convert.ToDecimal(ds.Tables[0].Rows[0]["NetAmount"].ToString());
                objStoreRequisitionLstBO.YearNo = Convert.ToInt32(ds.Tables[0].Rows[0]["YearNo"].ToString());
                objStoreRequisitionLstBO.MonthNo = Convert.ToInt32(ds.Tables[0].Rows[0]["MonthNo"].ToString());
                objStoreRequisitionLstBO.FinancialYearId = Convert.ToInt32(ds.Tables[0].Rows[0]["FinancialYearId"].ToString());
                objStoreRequisitionLstBO.FinanicialYearNo = Convert.ToInt32(ds.Tables[0].Rows[0]["FinanicialYearNo"].ToString());
                objStoreRequisitionLstBO.Status = Convert.ToInt32(ds.Tables[0].Rows[0]["Status"].ToString());
                objStoreRequisitionLstBO.TotalQty = Convert.ToDouble(ds.Tables[0].Rows[0]["TotalQty"].ToString());

                objStoreRequisitionLstBO.StoreReqDetail = lstDetail;
                lst.Add(objStoreRequisitionLstBO);


            }
            return lst;
        }
        public DataSet LoadStoreRequisitionDetailPrintById(StoreRequisitionBO objStoreRequisitionBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataSet ds = new DataSet();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_store_requisition_with_detail_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", objStoreRequisitionBO.Id);
            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);

            objMSSQLDBHandler.Close();
            return ds;
        }
        public List<StoreRequisitionDetailBO> LoadStoreRequisitionDetailsById(StoreRequisitionDetailBO objStoreRequisitionDetailBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_store_requisition_details_load_By_Id";
            sqlCmd.Parameters.AddWithValue("@StoreRequisitionId", objStoreRequisitionDetailBO.StoreRequisitionId);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<StoreRequisitionDetailBO> lst = new List<StoreRequisitionDetailBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new StoreRequisitionDetailBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        ItemId = Convert.ToInt32(dr["ItemId"].ToString()),
                        ItemName = dr["ItemId"].ToString(),
                        Quantity = Convert.ToDouble(dr["Quantity"].ToString()),

                    });
                }

            }
            return lst;
        }

        public DataSet LoadStoreRequisitionLookup()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataSet ds = new DataSet();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_store_requisition_lookup_load";

            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);

            objMSSQLDBHandler.Close();
            return ds;
        }
        //public List<StoreRequisitionBO> LoadStoreRequisitionByBillNo(StoreRequisitionBO objStoreRequisitionBO)
        //{
        //    SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
        //    DBHandler objDBHandler = new DBHandler();
        //    DataTable dt = new DataTable();
        //    SqlCommand sqlCmd = new SqlCommand();
        //    sqlCmd.CommandText = "usp_inv_store_requisition_load_By_BillNo";
        //    sqlCmd.Parameters.AddWithValue("@BillNo", objStoreRequisitionBO.BillNo);
        //    dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

        //    objMSSQLDBHandler.Close();
        //    List<StoreRequisitionBO> lst = new List<StoreRequisitionBO>();
        //    if (dt.Rows.Count > 0)
        //    {

        //        foreach (DataRow dr in dt.Rows)
        //        {
        //            lst.Add(new StoreRequisitionBO
        //            {
        //                Id = Convert.ToInt32(dr["Id"].ToString()),
        //                OrderDate = Convert.ToDateTime(dr["OrderDate"].ToString()),
        //                EmployeeId = Convert.ToInt32(dr["EmployeeId"].ToString()),
        //                FullName = dr["FullName"].ToString(),
        //                BillNo = dr["BillNo"].ToString(),
        //                DiscountId = Convert.ToInt32(dr["DiscountId"].ToString()),
        //                DiscountType = dr["DiscountType"].ToString(),
        //                DiscountValue = Convert.ToDecimal(dr["DiscountValue"].ToString()),
        //                OrderTotal = Convert.ToDecimal(dr["OrderTotal"].ToString()),
        //                DiscountTotal = Convert.ToDecimal(dr["DiscountTotal"].ToString()),
        //                SalesTax = Convert.ToDecimal(dr["SalesTax"].ToString()),
        //                FurtherTax = Convert.ToDecimal(dr["FurtherTax"].ToString()),
        //                NetAmount = Convert.ToDecimal(dr["NetAmount"].ToString()),
        //                YearNo = Convert.ToInt32(dr["YearNo"].ToString()),
        //                MonthNo = Convert.ToInt32(dr["MonthNo"].ToString()),
        //                FinancialYearId = Convert.ToInt32(dr["FinancialYearId"].ToString()),
        //                FinanicialYearNo = Convert.ToInt32(dr["FinanicialYearNo"].ToString()),
        //                Status = Convert.ToInt32(dr["Status"].ToString()),
        //            });
        //        }

        //    }
        //    return lst;
        //}
        public List<StoreRequisitionBO> SaveStoreRequisitionDetail(StoreRequisitionBO objStoreRequisitionBO, DataTable dtPurchaseOrderDetail)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_store_requisition_insert";

            sqlCmd.Parameters.AddWithValue("@OrderDate", objStoreRequisitionBO.OrderDate);
            sqlCmd.Parameters.AddWithValue("@EmployeeId", objStoreRequisitionBO.EmployeeId);
            sqlCmd.Parameters.AddWithValue("@FullName", objStoreRequisitionBO.FullName);
            sqlCmd.Parameters.AddWithValue("@BillNo", objStoreRequisitionBO.BillNo);
            sqlCmd.Parameters.AddWithValue("@DiscountId", objStoreRequisitionBO.DiscountId);
            sqlCmd.Parameters.AddWithValue("@DiscountType", objStoreRequisitionBO.DiscountType);
            sqlCmd.Parameters.AddWithValue("@DiscountValue", objStoreRequisitionBO.DiscountValue);
            sqlCmd.Parameters.AddWithValue("@OrderTotal", objStoreRequisitionBO.OrderTotal);
            sqlCmd.Parameters.AddWithValue("@DiscountTotal", objStoreRequisitionBO.DiscountTotal);
            sqlCmd.Parameters.AddWithValue("@SalesTax", objStoreRequisitionBO.SalesTax);
            sqlCmd.Parameters.AddWithValue("@FurtherTax", objStoreRequisitionBO.FurtherTax);
            sqlCmd.Parameters.AddWithValue("@NetAmount", objStoreRequisitionBO.NetAmount);
            sqlCmd.Parameters.AddWithValue("@YearNo", objStoreRequisitionBO.YearNo);
            sqlCmd.Parameters.AddWithValue("@MonthNo", objStoreRequisitionBO.MonthNo);
            sqlCmd.Parameters.AddWithValue("@FinancialYearId", objStoreRequisitionBO.FinancialYearId);
            sqlCmd.Parameters.AddWithValue("@FinanicialYearNo", objStoreRequisitionBO.FinanicialYearNo);
            sqlCmd.Parameters.AddWithValue("@Status", objStoreRequisitionBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", objStoreRequisitionBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", objStoreRequisitionBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            sqlCmd.Parameters.AddWithValue("@TotalQty", objStoreRequisitionBO.TotalQty);
            sqlCmd.Parameters.AddWithValue("@typeStoreRequisitiondetail", dtPurchaseOrderDetail);
            sqlCmd.Parameters.AddWithValue("@DepartmentId", objStoreRequisitionBO.DepartmentId);
            sqlCmd.Parameters.AddWithValue("@DepartmentName", objStoreRequisitionBO.DepartmentName);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<StoreRequisitionBO> lst = new List<StoreRequisitionBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new StoreRequisitionBO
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
        public DataSet LoadStoreRequisitionEditById(StoreRequisitionBO objStoreRequisitionBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataSet ds = new DataSet();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_store_requisition_Update_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", objStoreRequisitionBO.Id);
            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);

            objMSSQLDBHandler.Close();
            return ds;
        }
        public List<StoreRequisitionBO> UpdateStoreRequisition(StoreRequisitionBO objStoreRequisitionBO, DataTable dtStoreRequisitionDetail)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_store_requisition_insert";

            sqlCmd.Parameters.AddWithValue("@Id", objStoreRequisitionBO.Id);
            sqlCmd.Parameters.AddWithValue("@OrderDate", objStoreRequisitionBO.OrderDate);
            sqlCmd.Parameters.AddWithValue("@EmployeeId", objStoreRequisitionBO.EmployeeId);
            sqlCmd.Parameters.AddWithValue("@FullName", objStoreRequisitionBO.FullName);
            sqlCmd.Parameters.AddWithValue("@BillNo", objStoreRequisitionBO.BillNo);
            sqlCmd.Parameters.AddWithValue("@DiscountId", objStoreRequisitionBO.DiscountId);
            sqlCmd.Parameters.AddWithValue("@DiscountType", objStoreRequisitionBO.DiscountType);
            sqlCmd.Parameters.AddWithValue("@DiscountValue", objStoreRequisitionBO.DiscountValue);
            sqlCmd.Parameters.AddWithValue("@OrderTotal", objStoreRequisitionBO.OrderTotal);
            sqlCmd.Parameters.AddWithValue("@DiscountTotal", objStoreRequisitionBO.DiscountTotal);
            sqlCmd.Parameters.AddWithValue("@SalesTax", objStoreRequisitionBO.SalesTax);
            sqlCmd.Parameters.AddWithValue("@FurtherTax", objStoreRequisitionBO.FurtherTax);
            sqlCmd.Parameters.AddWithValue("@NetAmount", objStoreRequisitionBO.NetAmount);
            sqlCmd.Parameters.AddWithValue("@YearNo", objStoreRequisitionBO.YearNo);
            sqlCmd.Parameters.AddWithValue("@MonthNo", objStoreRequisitionBO.MonthNo);
            sqlCmd.Parameters.AddWithValue("@FinancialYearId", objStoreRequisitionBO.FinancialYearId);
            sqlCmd.Parameters.AddWithValue("@FinanicialYearNo", objStoreRequisitionBO.FinanicialYearNo);
            sqlCmd.Parameters.AddWithValue("@Status", objStoreRequisitionBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", objStoreRequisitionBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", objStoreRequisitionBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            sqlCmd.Parameters.AddWithValue("@TotalQty", objStoreRequisitionBO.TotalQty);
            sqlCmd.Parameters.AddWithValue("@typeStoreRequisitiondetail", dtStoreRequisitionDetail);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<StoreRequisitionBO> lst = new List<StoreRequisitionBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new StoreRequisitionBO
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

        public DataSet LoadStoreRequisitionMobileByIdLookup(StoreRequisitionBO objStoreRequisitionBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataSet ds = new DataSet();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_store_requisition_mobile_load_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", objStoreRequisitionBO.Id);
            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);

            objMSSQLDBHandler.Close();
            return ds;
        }
    }
}