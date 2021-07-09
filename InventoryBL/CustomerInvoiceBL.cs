using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using InventoryBO;
using System.Data.SqlClient;
using System.Data;
using Dapper;
using DBConnect;
using DBConnect.Models.DL.DataAccess;

namespace InventoryBL
{
    public class CustomerInvoiceBL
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

        public List<CustomerInvoiceMaster> LoadCustomerInvoice()
        {
            try
            {
                connection();
                con.Open();
                //DataTable dt=       co( "usp_hr_load_Zone");
                IList<CustomerInvoiceMaster> CustomerInvoiceList = SqlMapper.Query<CustomerInvoiceMaster>(
                                  con, "usp_inv_customer_invoice_load").ToList();
                con.Close();
                return CustomerInvoiceList.ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        public IEnumerable<CustomerInvoiceBO> GetCustomerInvoiceDetails(CustomerInvoiceMaster objCustomerInvoiceMaster)
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                parameter.Add("@Id", objCustomerInvoiceMaster.Id);
                var objDetails = SqlMapper.QueryMultiple(con, "usp_inv_customer_invoice_load_Details_by_id",parameter, commandType: CommandType.StoredProcedure);
                CustomerInvoiceBO ObjMaster = new CustomerInvoiceBO();
                ObjMaster.cCustomerInvoiceMaster = objDetails.Read<CustomerInvoiceMaster>().ToList();
                ObjMaster.cCustomerInvoiceMasterDetail = objDetails.Read<CustomerInvoiceMasterDetail>().ToList();

                List<CustomerInvoiceBO> CustomerObj = new List<CustomerInvoiceBO>();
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
        public List<CustomerInvoiceMaster> SaveCustomerInvoiceStatus(CustomerInvoiceMaster pObjCustomerInvoiceMaster,DataTable dtCustomerInvDetal)
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                parameter.Add("@Status", pObjCustomerInvoiceMaster.Status);
                parameter.Add("@Id", pObjCustomerInvoiceMaster.Id);
                parameter.Add("@RptStatus", 1);
                parameter.Add("@BookingDate", pObjCustomerInvoiceMaster.BookingDate);
                parameter.Add("@GrossAmount", pObjCustomerInvoiceMaster.GrossAmount);
                parameter.Add("@DiscountAmount", pObjCustomerInvoiceMaster.DiscountValue);
                parameter.Add("@NetAmount", pObjCustomerInvoiceMaster.NetAmount);
                parameter.Add("@CustomerId", pObjCustomerInvoiceMaster.CustomerId);
                parameter.Add("@type_customer_invoice_detail_update_status", dtCustomerInvDetal.AsTableValuedParameter("dbo.customer_invoice_detail_update_status"));
                //DataTable dt=       co( "usp_hr_load_Zone");

                IList<CustomerInvoiceMaster> TrainingCourseList = con.Query<CustomerInvoiceMaster>("usp_inv_customer_invoice_load_Details_status_update", parameter, commandType: CommandType.StoredProcedure).ToList();


                //IList<SecZoneBO> EmpList = SqlMapper.Query<SecZoneBO>(
                //                   con, "usp_hr_load_Zone_by_Id", parameter).ToList();
                con.Close();
                return TrainingCourseList.ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        public IEnumerable<CustomerInvoiceBO> CustomerInvoicePrint(CustomerInvoiceMaster objCustomerInvoiceMaster)
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                parameter.Add("@Id", objCustomerInvoiceMaster.Id);
                var objDetails = SqlMapper.QueryMultiple(con, "usp_inv_customer_invoice_Print_load", parameter, commandType: CommandType.StoredProcedure);
                CustomerInvoiceBO ObjMaster = new CustomerInvoiceBO();
                ObjMaster.cCustomerInvoiceMaster = objDetails.Read<CustomerInvoiceMaster>().ToList();
                ObjMaster.cCustomerInvoiceMasterDetail = objDetails.Read<CustomerInvoiceMasterDetail>().ToList();

                List<CustomerInvoiceBO> CustomerObj = new List<CustomerInvoiceBO>();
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

    }

}