using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using AccountBO;
using System.Data.SqlClient;
using System.Data;
using DBConnect.Models.DL.DataAccess;
using Dapper;

namespace AccountBL
{
    
    public class LedgerEntriesBL
    {
        public SqlConnection con;
        //To Handle connection related activities      
        private void connection()
        {
            // string constr = ConfigurationManager.ConnectionStrings["SqlConn"].ToString();
            con = new SqlConnection(@"server=" + Common.strLocalDBHost + ";database=" + Common.strLocalDBName + ";uid=" + Common.strLocalDBUser + ";pwd=" + Common.strLocalDBPassword);
            // con = new SqlConnection(constr);
        }
        public List<ChartOfAccountBO> GetLedgerEntriesLookup()
        {
            try
            {
                connection();
                con.Open();
                //DataTable dt=       co( "usp_hr_load_Zone");
                IList<ChartOfAccountBO> List = SqlMapper.Query<ChartOfAccountBO>(
                                  con, "usp_app_acct_ledger_entries_lookup_load").ToList();
                con.Close();
                return List.ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        public List<LedgerEntriesBO> SaveLedgerEntries(LedgerEntriesBO pObjLedgerEntriesBO, DataTable dtLedgerEntries)
        {
            try
            {
                
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                parameter.Add("@DocNo", pObjLedgerEntriesBO.DocNo);
                parameter.Add("@BookingDate", pObjLedgerEntriesBO.BookingDate);
                parameter.Add("@Notes", pObjLedgerEntriesBO.Notes);
                parameter.Add("@Ledger_Entries", dtLedgerEntries.AsTableValuedParameter("dbo.Ledger_Entries"));

                //DataTable dt=       co( "usp_hr_load_Zone");

                IList<LedgerEntriesBO> List = con.Query<LedgerEntriesBO>("usp_app_acct_ledger_entries_insert", parameter, commandType: CommandType.StoredProcedure).ToList();


                //IList<SecZoneBO> EmpList = SqlMapper.Query<SecZoneBO>(
                //                   con, "usp_hr_load_Zone_by_Id", parameter).ToList();
                con.Close();
                return List.ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        public List<LedgerEntriesBO> LoadLedgerEntries()
        {
            try
            {
                connection();
                con.Open();
                //DataTable dt=       co( "usp_hr_load_Zone");
                IList<LedgerEntriesBO> List = SqlMapper.Query<LedgerEntriesBO>(
                                  con, "usp_app_acct_ledger_entries_load").ToList();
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