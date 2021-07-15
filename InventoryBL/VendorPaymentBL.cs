using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using DBConnect.Models.DL.DataAccess;
using System.Data.SqlClient;
using System.Data;
using InventoryBO;
using Dapper;

namespace InventoryBL
{
    public class VendorPaymentBL
    {
        public SqlConnection con;
        //To Handle connection related activities      
        private void connection()
        {
            // string constr = ConfigurationManager.ConnectionStrings["SqlConn"].ToString();
            con = new SqlConnection(@"server=" + Common.strLocalDBHost + ";database=" + Common.strLocalDBName + ";uid=" + Common.strLocalDBUser + ";pwd=" + Common.strLocalDBPassword);
            // con = new SqlConnection(constr);
        }
        static string strConnectionString = @"server=" + Common.strLocalDBHost + ";database=" + Common.strLocalDBName + ";uid=" + Common.strLocalDBUser + ";pwd=" + Common.strLocalDBPassword;

        public List<VendorPaymentBO> LoadVendorPayment()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_vendor_payment_load";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<VendorPaymentBO> lst = new List<VendorPaymentBO>();

            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new VendorPaymentBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Amount = Convert.ToDouble(dr["Amount"].ToString()),
                        sStatus = dr["Status"].ToString(),
                        PurchaseOrderNo = dr["PurchaseOrderNo"].ToString(),
                        VendorName = dr["VendorName"].ToString(),
                        BankName = dr["BankName"].ToString(),
                        sPaymentDate= dr["sPaymentDate"].ToString()

                    });
                }

            }
            return lst;
        }
        public List<VendorPaymentBO> SaveVendorPayment(VendorPaymentBO objVendorPaymentBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_vendor_payment_insert";

            sqlCmd.Parameters.AddWithValue("@PurchaseOrderId", objVendorPaymentBO.PurchaseOrderId);
            sqlCmd.Parameters.AddWithValue("@PurchaseOrderNo", objVendorPaymentBO.PurchaseOrderNo);
            sqlCmd.Parameters.AddWithValue("@VendorId", objVendorPaymentBO.VendorId);
            sqlCmd.Parameters.AddWithValue("@VendorName", objVendorPaymentBO.VendorName);
            sqlCmd.Parameters.AddWithValue("@PaymentTypeId", objVendorPaymentBO.PaymentTypeId);
            sqlCmd.Parameters.AddWithValue("@PaymentTypeName", objVendorPaymentBO.PaymentTypeName);
            sqlCmd.Parameters.AddWithValue("@BankId", objVendorPaymentBO.BankId);
            sqlCmd.Parameters.AddWithValue("@BankName", objVendorPaymentBO.BankName);
            sqlCmd.Parameters.AddWithValue("@BankBranch", objVendorPaymentBO.BankBranch);
            sqlCmd.Parameters.AddWithValue("@ChkNo", objVendorPaymentBO.ChkNo);
            sqlCmd.Parameters.AddWithValue("@ChkDate", objVendorPaymentBO.ChkDate);
            sqlCmd.Parameters.AddWithValue("@ChkCashDate", objVendorPaymentBO.ChkCashDate);
            sqlCmd.Parameters.AddWithValue("@PaymentDate", objVendorPaymentBO.PaymentDate);
            sqlCmd.Parameters.AddWithValue("@Amount", objVendorPaymentBO.Amount);
            sqlCmd.Parameters.AddWithValue("@PaymentNote", objVendorPaymentBO.PaymentNote);
            sqlCmd.Parameters.AddWithValue("@Status", objVendorPaymentBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", objVendorPaymentBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", objVendorPaymentBO.CreatedDate);
           
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<VendorPaymentBO> lst = new List<VendorPaymentBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new VendorPaymentBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Amount = Convert.ToDouble(dr["Amount"].ToString()),
                        sStatus = dr["Status"].ToString(),
                        PurchaseOrderNo = dr["PurchaseOrderNo"].ToString(),
                        VendorName = dr["VendorName"].ToString(),
                        BankName = dr["BankName"].ToString(),
                        sPaymentDate = dr["sPaymentDate"].ToString()
                    });
                }

            }
            return lst;
        }
        public List<VendorPaymentBO> UpdateVendorPayment(VendorPaymentBO objVendorPaymentBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_vendor_payment_Update";
            sqlCmd.Parameters.AddWithValue("@Id", objVendorPaymentBO.Id);
            sqlCmd.Parameters.AddWithValue("@PurchaseOrderId", objVendorPaymentBO.PurchaseOrderId);
            sqlCmd.Parameters.AddWithValue("@PurchaseOrderNo", objVendorPaymentBO.PurchaseOrderNo);
            sqlCmd.Parameters.AddWithValue("@VendorId", objVendorPaymentBO.VendorId);
            sqlCmd.Parameters.AddWithValue("@VendorName", objVendorPaymentBO.VendorName);
            sqlCmd.Parameters.AddWithValue("@PaymentTypeId", objVendorPaymentBO.PaymentTypeId);
            sqlCmd.Parameters.AddWithValue("@PaymentTypeName", objVendorPaymentBO.PaymentTypeName);
            sqlCmd.Parameters.AddWithValue("@BankId", objVendorPaymentBO.BankId);
            sqlCmd.Parameters.AddWithValue("@BankName", objVendorPaymentBO.BankName);
            sqlCmd.Parameters.AddWithValue("@BankBranch", objVendorPaymentBO.BankBranch);
            sqlCmd.Parameters.AddWithValue("@ChkNo", objVendorPaymentBO.ChkNo);
            sqlCmd.Parameters.AddWithValue("@ChkDate", objVendorPaymentBO.ChkDate);
            sqlCmd.Parameters.AddWithValue("@ChkCashDate", objVendorPaymentBO.ChkCashDate);
            sqlCmd.Parameters.AddWithValue("@PaymentDate", objVendorPaymentBO.PaymentDate);
            sqlCmd.Parameters.AddWithValue("@Amount", objVendorPaymentBO.Amount);
            sqlCmd.Parameters.AddWithValue("@PaymentNote", objVendorPaymentBO.PaymentNote);
            sqlCmd.Parameters.AddWithValue("@Status", objVendorPaymentBO.Status);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", objVendorPaymentBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", objVendorPaymentBO.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<VendorPaymentBO> lst = new List<VendorPaymentBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new VendorPaymentBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Amount = Convert.ToDouble(dr["Amount"].ToString()),
                        sStatus = dr["Status"].ToString(),
                        PurchaseOrderNo = dr["PurchaseOrderNo"].ToString(),
                        VendorName = dr["VendorName"].ToString(),
                        BankName = dr["BankName"].ToString(),
                        sPaymentDate = dr["sPaymentDate"].ToString()
                    });
                }

            }
            return lst;
        }
        public List<VendorPaymentBO> DeleteVendorPayment(VendorPaymentBO objVendorPaymentBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_vendor_payment_delete";
            sqlCmd.Parameters.AddWithValue("@Id", objVendorPaymentBO.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<VendorPaymentBO> lst = new List<VendorPaymentBO>();

            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new VendorPaymentBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<VendorPaymentBO> LoadVendorPaymentById(VendorPaymentBO objVendorPaymentBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_vendor_payment_load_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", objVendorPaymentBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<VendorPaymentBO> lst = new List<VendorPaymentBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new VendorPaymentBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Amount = Convert.ToDouble(dr["Amount"].ToString()),
                        Status = Convert.ToInt32(dr["Status"].ToString()),
                        PurchaseOrderNo = dr["PurchaseOrderNo"].ToString(),
                        PurchaseOrderId = Convert.ToInt32(dr["PurchaseOrderId"].ToString()),
                        VendorName = dr["VendorName"].ToString(),
                        VendorId = Convert.ToInt32(dr["VendorId"].ToString()),
                        PaymentTypeName = dr["PaymentTypeName"].ToString(),
                        PaymentTypeId = Convert.ToInt32(dr["PaymentTypeId"].ToString()),
                        BankId = Convert.ToInt32(dr["BankId"].ToString()),
                        BankName = dr["BankName"].ToString(),
                        BankBranch = dr["BankBranch"].ToString(),
                        ChkNo = dr["ChkNo"].ToString(),
                        PaymentNote = dr["PaymentNote"].ToString(),
                        ChkDate = Convert.ToDateTime(dr["ChkDate"].ToString()),
                        ChkCashDate = Convert.ToDateTime(dr["ChkCashDate"].ToString()),
                        PaymentDate = Convert.ToDateTime(dr["PaymentDate"].ToString()),
                    });
                }

            }
            return lst;
        }
        public DataSet LoadActiveVendorPayment()
        {
            DataSet ds = new DataSet();
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_vendor_payment_lookup";
            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);
            objMSSQLDBHandler.Close();
            return ds;
        }
        public IEnumerable<VendorPaymentLookUpBO> LoadVendorPaymentLookup()
        {
            try
            {
                connection();
                con.Open();
                var objDetails = SqlMapper.QueryMultiple(con, "usp_inv_vendor_payment_lookup", commandType: CommandType.StoredProcedure);
                VendorPaymentLookUpBO ObjMaster = new VendorPaymentLookUpBO();
                ObjMaster.cVendorInvoice = objDetails.Read<VendorInvoice>().ToList();
                ObjMaster.cVendor = objDetails.Read<Vendor>().ToList();
                ObjMaster.cVendorPaymentType = objDetails.Read<VendorPaymentType>().ToList();
                ObjMaster.cVendorBank = objDetails.Read<VendorBank>().ToList();
                List<VendorPaymentLookUpBO> VendorObj = new List<VendorPaymentLookUpBO>();
                VendorObj.Add(ObjMaster);
                con.Close();
                return VendorObj;
            }
            catch (Exception)
            {
                con.Close();
                throw;
            }
        }
        public IEnumerable<VendorledgerBO> GetVendorLedger(VendorrLedgerEntries objVendorrLedgerEntries)
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                parameter.Add("@VendorId", objVendorrLedgerEntries.VendorId);
                parameter.Add("@MonthNo", objVendorrLedgerEntries.MonthNo);
                parameter.Add("@YearNo", objVendorrLedgerEntries.YearNo);
                var objDetails = SqlMapper.QueryMultiple(con, "usp_inv_load_Vendor_ledger", parameter, commandType: CommandType.StoredProcedure);
                VendorledgerBO ObjMaster = new VendorledgerBO();
                ObjMaster.cLedgerVendor = objDetails.Read<LedgerVendor>().ToList();
                ObjMaster.cVendorrLedgerEntries = objDetails.Read<VendorrLedgerEntries>().ToList();
                ObjMaster.cVendorMaster = objDetails.Read<VendorMaster>().ToList();

                List<VendorledgerBO> VendorObj = new List<VendorledgerBO>();
                //Add list of records into MasterDetails list  
                VendorObj.Add(ObjMaster);
                con.Close();
                return VendorObj;
            }
            catch (Exception)
            {
                con.Close();
                throw;
            }
        }
        public List<VendorPaymentPrintBO> LoadVendorPaymentPrint(VendorPaymentBO pObjVendorPaymentBO)
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                parameter.Add("@Id", pObjVendorPaymentBO.Id);
                //DataTable dt=       co( "usp_hr_load_Zone");

                IList<VendorPaymentPrintBO> VendorPaymenttList = con.Query<VendorPaymentPrintBO>("usp_inv_vendor_payment_load_print_By_Id", parameter, commandType: CommandType.StoredProcedure).ToList();


                //IList<SecZoneBO> EmpList = SqlMapper.Query<SecZoneBO>(
                //                   con, "usp_hr_load_Zone_by_Id", parameter).ToList();
                con.Close();
                return VendorPaymenttList.ToList();
            }
            catch (Exception)
            {
                throw;
            }

        }
        public List<VendorAllLeadgerBO> LoadAllVendorLedgerPrint(VendorrLedgerEntries pObjVendorrLedgerEntries)
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                parameter.Add("@MonthNo", pObjVendorrLedgerEntries.MonthNo);
                parameter.Add("@YearNo", pObjVendorrLedgerEntries.YearNo);
                //DataTable dt=       co( "usp_hr_load_Zone");

                IList<VendorAllLeadgerBO> VendorPaymenttList = con.Query<VendorAllLeadgerBO>("usp_rpt_inv_load_all_Vendor_ledger", parameter, commandType: CommandType.StoredProcedure).ToList();


                //IList<SecZoneBO> EmpList = SqlMapper.Query<SecZoneBO>(
                //                   con, "usp_hr_load_Zone_by_Id", parameter).ToList();
                con.Close();
                return VendorPaymenttList.ToList();
            }
            catch (Exception)
            {
                throw;
            }

        }
    }
}