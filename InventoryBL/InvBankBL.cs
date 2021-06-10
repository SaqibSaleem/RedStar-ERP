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
    public class InvBankBL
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
        public List<InvBankBO> SaveInvBank(InvBankBO pObjInvBankBO)
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                
                parameter.Add("@Status", pObjInvBankBO.Status);
                parameter.Add("@CreatedDate", pObjInvBankBO.CreatedDate);
                parameter.Add("@CreatedBy", pObjInvBankBO.CreatedBy);
                parameter.Add("@Name", pObjInvBankBO.Name);
                parameter.Add("@BranchName", pObjInvBankBO.BranchName);
                parameter.Add("@BranchAddress", pObjInvBankBO.BranchAddress);
                parameter.Add("@AccountNo", pObjInvBankBO.AccountNo);
                parameter.Add("@IbanNo", pObjInvBankBO.IbanNo);
                parameter.Add("@BranchCode", pObjInvBankBO.BranchCode);
                parameter.Add("@AccountManagerId", pObjInvBankBO.AccountManagerId);
                parameter.Add("@AccountManagerName", pObjInvBankBO.AccountManagerName);
                parameter.Add("@RptStatus", 1);
                parameter.Add("@ChartOfAccountId", pObjInvBankBO.ChartOfAccountId);
                //DataTable dt=       co( "usp_hr_load_Zone");

                IList<InvBankBO> lst = con.Query<InvBankBO>("usp_inv_bank_insert", parameter, commandType: CommandType.StoredProcedure).ToList();


                //IList<SecZoneBO> EmpList = SqlMapper.Query<SecZoneBO>(
                //                   con, "usp_hr_load_Zone_by_Id", parameter).ToList();
                con.Close();
                return lst.ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        public List<InvBankBO> UpdateInvBank(InvBankBO pObjInvBankBO)
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                parameter.Add("@Id", pObjInvBankBO.Id);
                parameter.Add("@Status", pObjInvBankBO.Status);
                parameter.Add("@ModifiedBy", pObjInvBankBO.ModifiedBy);
                parameter.Add("@ModifiedDate", pObjInvBankBO.ModifiedDate);
                parameter.Add("@Name", pObjInvBankBO.Name);
                parameter.Add("@BranchName", pObjInvBankBO.BranchName);
                parameter.Add("@BranchAddress", pObjInvBankBO.BranchAddress);
                parameter.Add("@AccountNo", pObjInvBankBO.AccountNo);
                parameter.Add("@IbanNo", pObjInvBankBO.IbanNo);
                parameter.Add("@BranchCode", pObjInvBankBO.BranchCode);
                parameter.Add("@AccountManagerId", pObjInvBankBO.AccountManagerId);
                parameter.Add("@AccountManagerName", pObjInvBankBO.AccountManagerName);
                parameter.Add("@RptStatus", 1);
                parameter.Add("@ChartOfAccountId", pObjInvBankBO.ChartOfAccountId);
                //DataTable dt=       co( "usp_hr_load_Zone");

                IList<InvBankBO> List = con.Query<InvBankBO>("usp_inv_bank_Update", parameter, commandType: CommandType.StoredProcedure).ToList();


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
        public List<InvBankBO> LoadInvBank()
        {
            try
            {
                connection();
                con.Open();
                //DataTable dt=       co( "usp_hr_load_Zone");
                IList<InvBankBO> List = SqlMapper.Query<InvBankBO>(
                                  con, "usp_inv_bank_load").ToList();
                con.Close();
                return List.ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        public List<InvBankBO> DeleteInvBank(InvBankBO objInvBankBO)
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                parameter.Add("@Id", objInvBankBO.Id);

                //DataTable dt=       co( "usp_hr_load_Zone");

                IList<InvBankBO> List = con.Query<InvBankBO>("usp_inv_bank_delete", parameter, commandType: CommandType.StoredProcedure).ToList();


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
        public List<InvBankBO> LoadInvBankById(InvBankBO objInvBankBO)
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                parameter.Add("@Id", objInvBankBO.Id);
                //DataTable dt=       co( "usp_hr_load_Zone");

                IList<InvBankBO> List = con.Query<InvBankBO>("usp_inv_bank_load_By_Id", parameter, commandType: CommandType.StoredProcedure).ToList();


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
        public List<AccountBankBO> GetInvBankLookUp()
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();

                var objDetails = SqlMapper.QueryMultiple(con, "usp_inv_bank_lookup_load", parameter, commandType: CommandType.StoredProcedure);
                AccountBankBO ObjMaster = new AccountBankBO();
                ObjMaster.cAccountManagerBO = objDetails.Read<AccountManagerBO>().ToList();
                ObjMaster.cBankChartOfAccount = objDetails.Read<BankChartOfAccount>().ToList();
               
                List<AccountBankBO> ObjItemLedgerBO = new List<AccountBankBO>();
                //Add list of records into MasterDetails list  
                ObjItemLedgerBO.Add(ObjMaster);
                con.Close();
                return ObjItemLedgerBO;


               
               
               
            }
            catch (Exception)
            {
                throw;
            }
        }
        public List<InvBankBO> LoadBankByKeyAccount(InvBankBO objInvBankBO)
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                parameter.Add("@AccountManagerId", objInvBankBO.AccountManagerId);
                //DataTable dt=       co( "usp_hr_load_Zone");
                IList<InvBankBO> List = SqlMapper.Query<InvBankBO>(
                                  con, "usp_inv_bank_load_By_KeyAccountManagerId", parameter, commandType: CommandType.StoredProcedure).ToList();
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