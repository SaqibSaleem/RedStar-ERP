using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using DBConnect.Models.DL.DataAccess;
using System.Data.SqlClient;
using System.Data;
using Dapper;
using InventoryBO;
namespace InventoryBL
{
    public class StoreSaleDashboardBL
    {
        public SqlConnection con;
        //To Handle connection related activities      
        private void connection()
        {
            // string constr = ConfigurationManager.ConnectionStrings["SqlConn"].ToString();
            con = new SqlConnection(@"server=" + Common.strLocalDBHost + ";database=" + Common.strLocalDBName + ";uid=" + Common.strLocalDBUser + ";pwd=" + Common.strLocalDBPassword);
            // con = new SqlConnection(constr);

        }
        public IEnumerable<StoreSaleDashboardBO> GetStoreSaleDashboard(DateTime pStartDate, DateTime pEndDate)
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                parameter.Add("@StartDate", pStartDate);
                parameter.Add("@EndDate", pEndDate);


                var objDetails = SqlMapper.QueryMultiple(con, "usp_Load_Store_Sale_Dashboard", parameter, commandType: CommandType.StoredProcedure);
                StoreSaleDashboardBO ObjMaster = new StoreSaleDashboardBO();
                ObjMaster.dStoreSaleKPI = objDetails.Read<StoreSaleKPI>().ToList();
                /*ObjMaster.DDepartmentPresent = objDetails.Read<DepartmentPresent>().ToList();
                ObjMaster.DDepartmentAbsent = objDetails.Read<DepartmentAbsent>().ToList();
                ObjMaster.DMonthWisePresentAbsent = objDetails.Read<MonthWisePresentAbsent>().ToList();
                */
                List<StoreSaleDashboardBO> CustomerObj = new List<StoreSaleDashboardBO>();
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
        public List<StoreSaleSummary> GetStoreSaleList(DateTime pStartDate, DateTime pEndDate,int Status, string sPaymentType)
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                parameter.Add("@StartDate", pStartDate);
                parameter.Add("@EndDate", pEndDate);
                parameter.Add("@Status", Status);
                parameter.Add("@PaymentType", sPaymentType);
                IList<StoreSaleSummary> attendanceDashboardBOs = SqlMapper.Query<StoreSaleSummary>(
                                 con, "RPT_Daily_Weekly_Yearly_Sale_Invoices", parameter, commandType: CommandType.StoredProcedure).ToList();
                con.Close();
                return attendanceDashboardBOs.ToList();


            }
            catch (Exception)
            {
                con.Close();
                throw;
            }
        }
        public List<StoreBankDepositBO> GetStoreBankDeposit(DateTime pStartDate, DateTime pEndDate)
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                parameter.Add("@StartDate", pStartDate);
                parameter.Add("@EndDate", pEndDate);
          
               
                IList<StoreBankDepositBO> attendanceDashboardBOs = SqlMapper.Query<StoreBankDepositBO>(
                                 con, "usp_Load_Store_Bank_Deposit_List", parameter, commandType: CommandType.StoredProcedure).ToList();
                con.Close();
                return attendanceDashboardBOs.ToList();


            }
            catch (Exception)
            {
                con.Close();
                throw;
            }
        }
        public List<StoreExpenseBO> GetStoreExpenseList(DateTime pStartDate, DateTime pEndDate)
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                parameter.Add("@StartDate", pStartDate);
                parameter.Add("@EndDate", pEndDate);


                IList<StoreExpenseBO> attendanceDashboardBOs = SqlMapper.Query<StoreExpenseBO>(
                                 con, "usp_Load_Store_Expense_List", parameter, commandType: CommandType.StoredProcedure).ToList();
                con.Close();
                return attendanceDashboardBOs.ToList();


            }
            catch (Exception)
            {
                con.Close();
                throw;
            }
        }
    }
}