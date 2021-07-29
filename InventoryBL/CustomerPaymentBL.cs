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
    public class CustomerPaymentBL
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

        public List<CustomerPaymentBO> LoadCustomerPayment()
        {
            try
            {
                connection();
                con.Open();
                //DataTable dt=       co( "usp_hr_load_Zone");
                IList<CustomerPaymentBO> CustomerPaymentList = SqlMapper.Query<CustomerPaymentBO>(
                                  con, "usp_inv_customer_payment_load").ToList();
                con.Close();
                return CustomerPaymentList.ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        public List<CustomerPaymentBO> SaveCustomerPayment(CustomerPaymentBO pObjCustomerPaymentBO)
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                parameter.Add("@CustomerInvoiceId", pObjCustomerPaymentBO.CustomerInvoiceId);
                parameter.Add("@CustomerInvoiceNo", pObjCustomerPaymentBO.CustomerInvoiceNo);
                parameter.Add("@CustomerId", pObjCustomerPaymentBO.CustomerId);
                parameter.Add("@CustomerName", pObjCustomerPaymentBO.CustomerName);
                parameter.Add("@PaymentTypeId", pObjCustomerPaymentBO.PaymentTypeId);
                parameter.Add("@PaymentTypeName", pObjCustomerPaymentBO.PaymentTypeName);
                parameter.Add("@BankId", pObjCustomerPaymentBO.BankId);
                parameter.Add("@BankName", pObjCustomerPaymentBO.BankName);
                parameter.Add("@BankBranch", pObjCustomerPaymentBO.BankBranch);
                parameter.Add("@ChkNo", pObjCustomerPaymentBO.ChkNo);
                parameter.Add("@ChkDate", pObjCustomerPaymentBO.ChkDate);
                parameter.Add("@ChkCashDate", pObjCustomerPaymentBO.ChkCashDate);
                parameter.Add("@PaymentDate", pObjCustomerPaymentBO.PaymentDate);
                parameter.Add("@Amount", pObjCustomerPaymentBO.Amount);
                parameter.Add("@PaymentNote", pObjCustomerPaymentBO.PaymentNote);
                parameter.Add("@Status", pObjCustomerPaymentBO.Status);
                parameter.Add("@CreatedBy", pObjCustomerPaymentBO.CreatedBy);
                parameter.Add("@CreatedDate", pObjCustomerPaymentBO.CreatedDate);
                parameter.Add("@RptStatus", 1);
                //DataTable dt=       co( "usp_hr_load_Zone");

                IList<CustomerPaymentBO> CustomerPaymentList = con.Query<CustomerPaymentBO>("usp_inv_customer_payment_insert", parameter, commandType: CommandType.StoredProcedure).ToList();


                //IList<SecZoneBO> EmpList = SqlMapper.Query<SecZoneBO>(
                //                   con, "usp_hr_load_Zone_by_Id", parameter).ToList();
                con.Close();
                return CustomerPaymentList.ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        public List<CustomerPaymentBO> UpdateCustomerPayment(CustomerPaymentBO pObjCustomerPaymentBO)
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                parameter.Add("@Id", pObjCustomerPaymentBO.Id);
                parameter.Add("@CustomerInvoiceId", pObjCustomerPaymentBO.CustomerInvoiceId);
                parameter.Add("@CustomerInvoiceNo", pObjCustomerPaymentBO.CustomerInvoiceNo);
                parameter.Add("@CustomerId", pObjCustomerPaymentBO.CustomerId);
                parameter.Add("@CustomerName", pObjCustomerPaymentBO.CustomerName);
                parameter.Add("@PaymentTypeId", pObjCustomerPaymentBO.PaymentTypeId);
                parameter.Add("@PaymentTypeName", pObjCustomerPaymentBO.PaymentTypeName);
                parameter.Add("@BankId", pObjCustomerPaymentBO.BankId);
                parameter.Add("@BankName", pObjCustomerPaymentBO.BankName);
                parameter.Add("@BankBranch", pObjCustomerPaymentBO.BankBranch);
                parameter.Add("@ChkNo", pObjCustomerPaymentBO.ChkNo);
                parameter.Add("@ChkDate", pObjCustomerPaymentBO.ChkDate);
                parameter.Add("@ChkCashDate", pObjCustomerPaymentBO.ChkCashDate);
                parameter.Add("@PaymentDate", pObjCustomerPaymentBO.PaymentDate);
                parameter.Add("@Amount", pObjCustomerPaymentBO.Amount);
                parameter.Add("@PaymentNote", pObjCustomerPaymentBO.PaymentNote);
                parameter.Add("@Status", pObjCustomerPaymentBO.Status);
                parameter.Add("@ModifiedBy", pObjCustomerPaymentBO.ModifiedBy);
                parameter.Add("@ModifiedDate", pObjCustomerPaymentBO.ModifiedDate);
                parameter.Add("@RptStatus", 1);
                //DataTable dt=       co( "usp_hr_load_Zone");

                IList<CustomerPaymentBO> CustomerPaymentList = con.Query<CustomerPaymentBO>("usp_inv_customer_payment_Update", parameter, commandType: CommandType.StoredProcedure).ToList();


                //IList<SecZoneBO> EmpList = SqlMapper.Query<SecZoneBO>(
                //                   con, "usp_hr_load_Zone_by_Id", parameter).ToList();
                con.Close();
                return CustomerPaymentList.ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        public List<CustomerPaymentBO> LoadCustomerPaymentById(CustomerPaymentBO pObjCustomerPaymentBO)
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                parameter.Add("@Id", pObjCustomerPaymentBO.Id);
                parameter.Add("@RptStatus", 1);
                //DataTable dt=       co( "usp_hr_load_Zone");

                IList<CustomerPaymentBO> CustomerPaymentList = con.Query<CustomerPaymentBO>("usp_inv_customer_payment_load_By_Id", parameter, commandType: CommandType.StoredProcedure).ToList();


                //IList<SecZoneBO> EmpList = SqlMapper.Query<SecZoneBO>(
                //                   con, "usp_hr_load_Zone_by_Id", parameter).ToList();
                con.Close();
                return CustomerPaymentList.ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        public List<CustomerPaymentBO> DeleteCustomerPayment(CustomerPaymentBO pObjCustomerPaymentBO)
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                parameter.Add("@Id", pObjCustomerPaymentBO.Id);
                parameter.Add("@RptStatus", 1);
                //DataTable dt=       co( "usp_hr_load_Zone");

                IList<CustomerPaymentBO> CustomerPaymentList = con.Query<CustomerPaymentBO>("usp_inv_customer_payment_delete", parameter, commandType: CommandType.StoredProcedure).ToList();


                //IList<SecZoneBO> EmpList = SqlMapper.Query<SecZoneBO>(
                //                   con, "usp_hr_load_Zone_by_Id", parameter).ToList();
                con.Close();
                return CustomerPaymentList.ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        public IEnumerable<CustomerPaymentLookUpBO> LoadCustomerPaymentLookup()
        {
            try
            {
                connection();
                con.Open();
                var objDetails = SqlMapper.QueryMultiple(con, "usp_inv_customer_payment_lookup", commandType: CommandType.StoredProcedure);
                CustomerPaymentLookUpBO ObjMaster = new CustomerPaymentLookUpBO();
                ObjMaster.cCustomerInvoice = objDetails.Read<CustomerInvoice>().ToList();
                ObjMaster.cCustomer = objDetails.Read<Customer>().ToList();
                ObjMaster.cPaymentType = objDetails.Read<PaymentType>().ToList();
                ObjMaster.cBank = objDetails.Read<Bank>().ToList();
                ObjMaster.cCustomerPaymentComputerNo = objDetails.Read<CustomerPaymentComputerNo>().ToList();
                ObjMaster.cAccountManagerBO=objDetails.Read<AccountManagerBO>().ToList();
                List<CustomerPaymentLookUpBO> CustomerObj = new List<CustomerPaymentLookUpBO>();
                CustomerObj.Add(ObjMaster);
                con.Close();
                return CustomerObj;
            }
            catch (Exception)
            {
                con.Close();
                throw;
            }
        }
        public IEnumerable<CustomerPaymentLookUpBO> LoadCustomerCashLedgerPaymentLookup()
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                parameter.Add("@Status", 1);
                var objDetails = SqlMapper.QueryMultiple(con, "usp_inv_customer_payment_lookup", parameter, commandType: CommandType.StoredProcedure);
                CustomerPaymentLookUpBO ObjMaster = new CustomerPaymentLookUpBO();
                ObjMaster.cCustomerInvoice = objDetails.Read<CustomerInvoice>().ToList();
                ObjMaster.cCustomer = objDetails.Read<Customer>().ToList();
                ObjMaster.cPaymentType = objDetails.Read<PaymentType>().ToList();
                ObjMaster.cBank = objDetails.Read<Bank>().ToList();
                ObjMaster.cCustomerPaymentComputerNo = objDetails.Read<CustomerPaymentComputerNo>().ToList();
                List<CustomerPaymentLookUpBO> CustomerObj = new List<CustomerPaymentLookUpBO>();
                CustomerObj.Add(ObjMaster);
                con.Close();
                return CustomerObj;
            }
            catch (Exception)
            {
                con.Close();
                throw;
            }
        }
        public IEnumerable<CustomerledgerBO> GetCustomerLedger(CustomerLedgerEntries objCustomerLedgerEntries)
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                parameter.Add("@CustomerId", objCustomerLedgerEntries.CustomerId);
                parameter.Add("@MonthNo", objCustomerLedgerEntries.MonthNo);
                parameter.Add("@YearNo", objCustomerLedgerEntries.YearNo);
                var objDetails = SqlMapper.QueryMultiple(con, "usp_inv_load_customer_ledger", parameter, commandType: CommandType.StoredProcedure);
                CustomerledgerBO ObjMaster = new CustomerledgerBO();
                ObjMaster.cLedgerCustomer = objDetails.Read<LedgerCustomer>().ToList();
                ObjMaster.cCustomerLedgerEntries = objDetails.Read<CustomerLedgerEntries>().ToList();
                ObjMaster.cCustomerMaster = objDetails.Read<CustomerMaster>().ToList();

                List<CustomerledgerBO> CustomerObj = new List<CustomerledgerBO>();
                //Add list of records into MasterDetails list  
                CustomerObj.Add(ObjMaster);
                con.Close();
                return CustomerObj;
            }
            catch (Exception)
            {
                con.Close();
                throw;
            }
        }
        public List<CustomerPaymentPrintBO> LoadCustomerPaymentPrint(CustomerPaymentBO pObjCustomerPaymentBO)
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                parameter.Add("@Id", pObjCustomerPaymentBO.Id);
                //DataTable dt=       co( "usp_hr_load_Zone");

                IList<CustomerPaymentPrintBO> CustomerPaymentList = con.Query<CustomerPaymentPrintBO>("usp_inv_customer_payment_load_print_By_Id", parameter, commandType: CommandType.StoredProcedure).ToList();


                //IList<SecZoneBO> EmpList = SqlMapper.Query<SecZoneBO>(
                //                   con, "usp_hr_load_Zone_by_Id", parameter).ToList();
                con.Close();
                return CustomerPaymentList.ToList();
            }
            catch (Exception)
            {
                throw;
            }
           
        }
        public List<CustomerAllLeadgerBO> LoadAllCustomerLedgerPrint(CustomerLedgerEntries pObjCustomerPaymentBO,int KeyAccountId)
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                parameter.Add("@MonthNo", pObjCustomerPaymentBO.MonthNo);
                parameter.Add("@YearNo", pObjCustomerPaymentBO.YearNo);
                parameter.Add("@KeyAccountId", KeyAccountId);
                //DataTable dt=       co( "usp_hr_load_Zone");

                IList<CustomerAllLeadgerBO> CustomerPaymentList = con.Query<CustomerAllLeadgerBO>("usp_rpt_inv_load_all_Customer_ledger", parameter, commandType: CommandType.StoredProcedure).ToList();


                //IList<SecZoneBO> EmpList = SqlMapper.Query<SecZoneBO>(
                //                   con, "usp_hr_load_Zone_by_Id", parameter).ToList();
                con.Close();
                return CustomerPaymentList.ToList();
            }
            catch (Exception)
            {
                throw;
            }

        }
    }
}