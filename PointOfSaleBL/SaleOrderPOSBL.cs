using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using PointOfSaleBO;
using System.Data.SqlClient;
using System.Data;
using DBConnect.Models.DL.DataAccess;
using DBConnect;
using Dapper;
namespace PointOfSaleBL
{
    public class SaleOrderPOSBL
    {
        public SqlConnection con;
        //To Handle connection related activities      
        private void connection()
        {
            // string constr = ConfigurationManager.ConnectionStrings["SqlConn"].ToString();
            con = new SqlConnection(@"server=" + Common.strLocalDBHost + ";database=" + Common.strLocalDBName + ";uid=" + Common.strLocalDBUser + ";pwd=" + Common.strLocalDBPassword);
            // con = new SqlConnection(constr);
        }
        public List<SaleOrderPOSBO> SavePOSSaleOrder(SaleOrderPOSBO pObjCustomerInvoiceMaster, DataTable dtOrderDetal)
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                parameter.Add("@OrderDate", pObjCustomerInvoiceMaster.OrderDate);
                parameter.Add("@CustomerId", pObjCustomerInvoiceMaster.CustomerId);
                parameter.Add("@EmployeeId", pObjCustomerInvoiceMaster.EmployeeId);
                parameter.Add("@BillNo", pObjCustomerInvoiceMaster.BillNo);
                parameter.Add("@DiscountId", pObjCustomerInvoiceMaster.DiscountId);
                parameter.Add("@DiscountType", pObjCustomerInvoiceMaster.DiscountType);
                parameter.Add("@DiscountValue", pObjCustomerInvoiceMaster.DiscountValue);
                parameter.Add("@OrderTotal", pObjCustomerInvoiceMaster.OrderTotal);
                parameter.Add("@DiscountTotal", pObjCustomerInvoiceMaster.DiscountTotal);
                parameter.Add("@SaleTax", pObjCustomerInvoiceMaster.SaleTax);
                parameter.Add("@NetAmount", pObjCustomerInvoiceMaster.NetAmountNetAmount);
                parameter.Add("@Status", pObjCustomerInvoiceMaster.Status);
                parameter.Add("@CreatedDate", pObjCustomerInvoiceMaster.CreatedDate);
                parameter.Add("@CreatedBy", pObjCustomerInvoiceMaster.CreatedBy);
                parameter.Add("@BranchId", pObjCustomerInvoiceMaster.BranchId);

                parameter.Add("@YearNo", pObjCustomerInvoiceMaster.YearNo);
                parameter.Add("@FinancialYearId", pObjCustomerInvoiceMaster.FinancialYearId);
                parameter.Add("@PointAwarded", pObjCustomerInvoiceMaster.PointAwarded);
                parameter.Add("@RedeemPoint", pObjCustomerInvoiceMaster.RedeemPoint);

                parameter.Add("@RedeemAmount", pObjCustomerInvoiceMaster.RedeemAmount);
                parameter.Add("@PyamentTypeId", pObjCustomerInvoiceMaster.PyamentTypeId);
                parameter.Add("@PaymentAmount", pObjCustomerInvoiceMaster.PaymentAmount);
                parameter.Add("@Balance", pObjCustomerInvoiceMaster.Balance);

                parameter.Add("@RetailWholeSale", pObjCustomerInvoiceMaster.RetailWholeSale);
                parameter.Add("@CompanyId", pObjCustomerInvoiceMaster.CompanyId);
                parameter.Add("@RefundInvoiceNo", pObjCustomerInvoiceMaster.RefundInvoiceNo);
                parameter.Add("@Note", pObjCustomerInvoiceMaster.Note);
                

                parameter.Add("@typepossaleorderdetail", dtOrderDetal.AsTableValuedParameter("dbo.type_pos_sale_order_detail"));
                //DataTable dt=       co( "usp_hr_load_Zone");

                IList<SaleOrderPOSBO> SaleOrderPOSBOList = con.Query<SaleOrderPOSBO>("usp_pos_sale_order_insert", parameter, commandType: CommandType.StoredProcedure).ToList();


                //IList<SecZoneBO> EmpList = SqlMapper.Query<SecZoneBO>(
                //                   con, "usp_hr_load_Zone_by_Id", parameter).ToList();
                con.Close();
                return SaleOrderPOSBOList.ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        public IEnumerable<SaleOrderInvoiceBO> SaleOrderInvoice(SaleOrderPOSBO iSaleOrderId)
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                parameter.Add("@SaleOrderId", iSaleOrderId.Id);
              
                var objDetails = SqlMapper.QueryMultiple(con, "usp_pos_sale_order_invoice_by_order_id", parameter, commandType: CommandType.StoredProcedure);
                SaleOrderInvoiceBO ObjMaster = new SaleOrderInvoiceBO();
                ObjMaster.cSaleOrderPOSBO = objDetails.Read<SaleOrderPOSBO>().ToList();
                ObjMaster.cSaleOrderPOSDetailBO = objDetails.Read<SaleOrderPOSDetailBO>().ToList();

                List<SaleOrderInvoiceBO> CustomerObj = new List<SaleOrderInvoiceBO>();
                //Add list of records into MasterDetails list  
                CustomerObj.Add(ObjMaster);
                //IList<SecZoneBO> EmpList = SqlMapper.Query<SecZoneBO>(
                //                   con, "usp_hr_load_Zone_by_Id", parameter).ToList();
                con.Close();
                return CustomerObj;
            }
            catch (Exception)
            {
                throw;
            }
        }
        public List<SaleOrderPOSBO> DailySaleReportPrint(DateTime pStartDate, DateTime pEndDate)
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                parameter.Add("@StartDate", pStartDate);
                parameter.Add("@EndDate", pEndDate);
                IList<SaleOrderPOSBO> List = con.Query<SaleOrderPOSBO>("usp_Load_Daily_Sale_Report", parameter, commandType: CommandType.StoredProcedure).ToList();
                con.Close();
                return List.ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}