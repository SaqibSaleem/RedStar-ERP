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
    public class DemandNoteBL
    {
        public List<DemandNoteBO> LoadDemandNote()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_demand_note_load";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<DemandNoteBO> lst = new List<DemandNoteBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new DemandNoteBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        VendorName = dr["VendorName"].ToString(),
                        BillNo = dr["BillNo"].ToString(),
                        sStatus = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public DataSet LoadDemandNoteLookup()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataSet ds = new DataSet();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_demand_note_lookup_load";

            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);

            objMSSQLDBHandler.Close();
            return ds;
        }
        public List<DemandNoteBO> SaveDemandNoteDetail(DemandNoteBO objDemandNoteBO, DataTable dtDemandDetail)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_denabd_note_insert";

            sqlCmd.Parameters.AddWithValue("@OrderDate", objDemandNoteBO.OrderDate);
            sqlCmd.Parameters.AddWithValue("@VendorId", objDemandNoteBO.VendorId);
            sqlCmd.Parameters.AddWithValue("@VendorName", objDemandNoteBO.VendorName);
            sqlCmd.Parameters.AddWithValue("@BillNo", objDemandNoteBO.BillNo);
            sqlCmd.Parameters.AddWithValue("@YearNo", objDemandNoteBO.YearNo);
            sqlCmd.Parameters.AddWithValue("@MonthNo", objDemandNoteBO.MonthNo);
            sqlCmd.Parameters.AddWithValue("@FinancialYearId", objDemandNoteBO.FinancialYearId);
            sqlCmd.Parameters.AddWithValue("@FinanicialYearNo", objDemandNoteBO.FinanicialYearNo);

            //sqlCmd.Parameters.AddWithValue("@OrderTotal", objDemandNoteBO.OrderTotal);
            //sqlCmd.Parameters.AddWithValue("@DiscountTotal", objDemandNoteBO.DiscountTotal);
            //sqlCmd.Parameters.AddWithValue("@SalesTax", objDemandNoteBO.SalesTax);
            //sqlCmd.Parameters.AddWithValue("@FurtherTax", objDemandNoteBO.FurtherTax);
            //sqlCmd.Parameters.AddWithValue("@NetAmount", objDemandNoteBO.NetAmount);


            sqlCmd.Parameters.AddWithValue("@Status", objDemandNoteBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", objDemandNoteBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", objDemandNoteBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@ReferenceNo", objDemandNoteBO.ReferenceNo);
            sqlCmd.Parameters.AddWithValue("@Note", objDemandNoteBO.Note);
            sqlCmd.Parameters.AddWithValue("@ModeOfPayment", objDemandNoteBO.ModeOfPayment);
            sqlCmd.Parameters.AddWithValue("@JobNo", objDemandNoteBO.JobNo);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            sqlCmd.Parameters.AddWithValue("@typedemandnotedetail", dtDemandDetail);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<DemandNoteBO> lst = new List<DemandNoteBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new DemandNoteBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                    });
                }

            }
            return lst;
        }
        public DataSet PrintDemandNoteDetails(DemandNoteBO objDemandNoteBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataSet ds = new DataSet();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_demand_note_Print_load";
            sqlCmd.Parameters.AddWithValue("@Id", objDemandNoteBO.Id);
            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);

            objMSSQLDBHandler.Close();
            return ds;
        }
    }
}