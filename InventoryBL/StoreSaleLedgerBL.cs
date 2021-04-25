using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Dapper;
using DBConnect.Models.DL.DataAccess;
using System.Data.SqlClient;
using System.Data;
using InventoryBO;

namespace InventoryBL
{
    public class StoreSaleLedgerBL
    {
        public SqlConnection con;
        //To Handle connection related activities      
        private void connection()
        {
            // string constr = ConfigurationManager.ConnectionStrings["SqlConn"].ToString();
            con = new SqlConnection(@"server=" + Common.strLocalDBHost + ";database=" + Common.strLocalDBName + ";uid=" + Common.strLocalDBUser + ";pwd=" + Common.strLocalDBPassword);
            // con = new SqlConnection(constr);

        }
        public List<CustomerBO> GetCustomerByTypeId()
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                parameter.Add("@CustomerTypeId", 2);

                IList<CustomerBO> CustomerList = SqlMapper.Query<CustomerBO>(
                                  con, "usp_inv_customer_load_by_type_Id", parameter, commandType: CommandType.StoredProcedure).ToList();
                con.Close();
                return CustomerList.ToList();
            }
            catch (Exception)
            {
                con.Close();
                throw;
            }
        }
        public IEnumerable<StoreSaleLedgerBO> GetStoreSaleLedger(StoreLedgerBO objStoreLedgerBO)
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                
                parameter.Add("@StartDate", objStoreLedgerBO.StartDate);
                parameter.Add("@StoreId", objStoreLedgerBO.CustomerId);

                //IList<VehicleSearchRecord> EmpList = SqlMapper.QueryMultiple<VehicleSearchRecord>(
                //                  con, "usp_load_resident_vehicle_entryexit_log_dashboard_search", parameter, commandType: CommandType.StoredProcedure).ToList();
                //
                var objDetails = SqlMapper.QueryMultiple(con, "usp_Load_Store_Ledger_by_date", parameter, commandType: CommandType.StoredProcedure);

                StoreSaleLedgerBO ObjMaster = new StoreSaleLedgerBO();
                ObjMaster.cCustomerBO = objDetails.Read<CustomerBO>().ToList();
                ObjMaster.cStoreLedgerBO = objDetails.Read<StoreLedgerBO>().ToList();
              
                List<StoreSaleLedgerBO> SaleLedgerObj = new List<StoreSaleLedgerBO>();
                //Add list of records into MasterDetails list  
                SaleLedgerObj.Add(ObjMaster);
                con.Close();
                return SaleLedgerObj;
            }
            catch (Exception)
            {
                con.Close();
                throw;
            }
        }

    }
}