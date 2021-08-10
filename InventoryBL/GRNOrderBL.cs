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
        public DataSet LoadGRNOrderLookupForEdit(GRNOrderBO objGRNOrderBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataSet ds = new DataSet();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_grn_order_lookup_load_for_edit";
            sqlCmd.Parameters.AddWithValue("@Id", objGRNOrderBO.Id);
            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);
            objMSSQLDBHandler.Close();
            return ds;
        }
        public List<GRNOrderBO> SaveGRNOrderDetail(GRNOrderBO objGRNOrderBO, DataTable dtGRNOrderDetail, DataTable dtGRNOtherExpense)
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
            sqlCmd.Parameters.AddWithValue("@DemandNoteId", objGRNOrderBO.DemandNoteId);
            sqlCmd.Parameters.AddWithValue("@DemandNoteNo", objGRNOrderBO.DemandNoteNo);
            sqlCmd.Parameters.AddWithValue("@ReferenceNo", objGRNOrderBO.ReferenceNo);
            sqlCmd.Parameters.AddWithValue("@ModeOfPayment", objGRNOrderBO.ModeOfPayment);
            sqlCmd.Parameters.AddWithValue("@Note", objGRNOrderBO.Note);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            sqlCmd.Parameters.AddWithValue("@typeGRNOrderDetail", dtGRNOrderDetail);
            sqlCmd.Parameters.AddWithValue("@WareHouseId", objGRNOrderBO.WareHoueId);
            sqlCmd.Parameters.AddWithValue("@WareHouseName", objGRNOrderBO.WareHouseName);
            sqlCmd.Parameters.AddWithValue("@IsReturn", objGRNOrderBO.IsReturn);
            sqlCmd.Parameters.AddWithValue("@typeGRNOtherExpense", dtGRNOtherExpense);
            sqlCmd.Parameters.AddWithValue("@CustomerId", objGRNOrderBO.CustomerId);
            sqlCmd.Parameters.AddWithValue("@CustomerName", objGRNOrderBO.CustomerName);
            sqlCmd.Parameters.AddWithValue("@OrderStatus", objGRNOrderBO.OrderStatus);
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
                    });
                }

            }
            return lst;
        }
        public List<GRNOrderBO> UpdateGRNOrderDetail(GRNOrderBO objGRNOrderBO, DataTable dtGRNOrderDetail)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_grn_order_update";
            
            sqlCmd.Parameters.AddWithValue("@Id", objGRNOrderBO.Id);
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
            sqlCmd.Parameters.AddWithValue("@DemandNoteId", objGRNOrderBO.DemandNoteId);
            sqlCmd.Parameters.AddWithValue("@DemandNoteNo", objGRNOrderBO.DemandNoteNo);
            sqlCmd.Parameters.AddWithValue("@ReferenceNo", objGRNOrderBO.ReferenceNo);
            sqlCmd.Parameters.AddWithValue("@ModeOfPayment", objGRNOrderBO.ModeOfPayment);
            sqlCmd.Parameters.AddWithValue("@Note", objGRNOrderBO.Note);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            sqlCmd.Parameters.AddWithValue("@typeGRNOrderDetail", dtGRNOrderDetail);
            sqlCmd.Parameters.AddWithValue("@WareHouseId", objGRNOrderBO.WareHoueId);
            sqlCmd.Parameters.AddWithValue("@WareHouseName", objGRNOrderBO.WareHouseName);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<GRNOrderBO> lst = new List<GRNOrderBO>();
            objMSSQLDBHandler.Close();
            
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
        public List<PurchaseOrderBO> DeleteGRNOrder(GRNOrderBO objGRNOrderBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_grn_order_delete";
            sqlCmd.Parameters.AddWithValue("@Id", objGRNOrderBO.Id);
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
    }
}