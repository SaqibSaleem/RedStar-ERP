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
    public class StoreSaleInvoiceBL
    {
        public SqlConnection con;
        //To Handle connection related activities      
        private void connection()
        {
            // string constr = ConfigurationManager.ConnectionStrings["SqlConn"].ToString();
            con = new SqlConnection(@"server=" + Common.strLocalDBHost + ";database=" + Common.strLocalDBName + ";uid=" + Common.strLocalDBUser + ";pwd=" + Common.strLocalDBPassword);
            // con = new SqlConnection(constr);

        }
        public IEnumerable<StoreSaleInvoiceBO> GetStoreSaleInvoice(Int64 iInvoiceId)
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();

                parameter.Add("@StoreSaleInvoiceId", iInvoiceId);

                //IList<VehicleSearchRecord> EmpList = SqlMapper.QueryMultiple<VehicleSearchRecord>(
                //                  con, "usp_load_resident_vehicle_entryexit_log_dashboard_search", parameter, commandType: CommandType.StoredProcedure).ToList();
                //
                var objDetails = SqlMapper.QueryMultiple(con, "usp_inv_store_sale_invoice_by_id", parameter, commandType: CommandType.StoredProcedure);

                StoreSaleInvoiceBO ObjMaster = new StoreSaleInvoiceBO();
                ObjMaster.cStoreSaleInvBO = objDetails.Read<StoreSaleInvBO>().ToList();
                ObjMaster.cStoreSaleInvDetailBO = objDetails.Read<StoreSaleInvDetailBO>().ToList();

                List<StoreSaleInvoiceBO> SaleLedgerObj = new List<StoreSaleInvoiceBO>();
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