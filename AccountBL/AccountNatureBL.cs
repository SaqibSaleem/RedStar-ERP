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
    public class AccountNatureBL
    {
        public SqlConnection con;
        //To Handle connection related activities      
        private void connection()
        {
            // string constr = ConfigurationManager.ConnectionStrings["SqlConn"].ToString();
            con = new SqlConnection(@"server=" + Common.strLocalDBHost + ";database=" + Common.strLocalDBName + ";uid=" + Common.strLocalDBUser + ";pwd=" + Common.strLocalDBPassword);
            // con = new SqlConnection(constr);
        }
        public List<AccountNatureBO> GetAllNatureOfAccount()
        {
            try
            {
                connection();
                con.Open();
                //DataTable dt=       co( "usp_hr_load_Zone");
                IList<AccountNatureBO> List = SqlMapper.Query<AccountNatureBO>(
                                  con, "usp_acct_nature_of_account_load").ToList();
                con.Close();
                return List.ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        public List<AccountNatureBO> SaveNatureOfAccount(AccountNatureBO pObjAccountNatureBO)
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                parameter.Add("@Code", pObjAccountNatureBO.Code);
                parameter.Add("@Name", pObjAccountNatureBO.Name);

                parameter.Add("@Description", pObjAccountNatureBO.Description);

                parameter.Add("@AccountGroupId", pObjAccountNatureBO.AccountGroupId);
                parameter.Add("@AccountGroupName", pObjAccountNatureBO.AccountGroupName);

               

                parameter.Add("@Status", pObjAccountNatureBO.Status);
                parameter.Add("@CreatedBy", pObjAccountNatureBO.CreatedBy);
                parameter.Add("@CreatedDate", pObjAccountNatureBO.CreatedDate);


                //DataTable dt=       co( "usp_hr_load_Zone");

                IList<AccountNatureBO> List = con.Query<AccountNatureBO>("usp_acct_nature_of_account_insert", parameter, commandType: CommandType.StoredProcedure).ToList();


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
        public List<AccountNatureBO> GetNatureOfAccountById(AccountNatureBO pObjAccountNatureBO)
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                parameter.Add("@Id", pObjAccountNatureBO.Id);
                //DataTable dt=       co( "usp_hr_load_Zone");

                IList<AccountNatureBO> List = con.Query<AccountNatureBO>("usp_acct_nature_of_account_load_by_id", parameter, commandType: CommandType.StoredProcedure).ToList();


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
        public List<AccountNatureBO> DeleteNatureOfAccount(AccountNatureBO pObjAccountNatureBO)
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                parameter.Add("@Id", pObjAccountNatureBO.Id);
                //DataTable dt=       co( "usp_hr_load_Zone");

                IList<AccountNatureBO> List = con.Query<AccountNatureBO>("usp_acct_nature_of_account_Delete", parameter, commandType: CommandType.StoredProcedure).ToList();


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
        public List<AccountNatureBO> UpdateNatureOfAccount(AccountNatureBO pObjAccountNatureBO)
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                parameter.Add("@Code", pObjAccountNatureBO.Code);
                parameter.Add("@Id", pObjAccountNatureBO.Id);
                parameter.Add("@Name", pObjAccountNatureBO.Name);

                parameter.Add("@Description", pObjAccountNatureBO.Description);

                parameter.Add("@AccountGroupId", pObjAccountNatureBO.AccountGroupId);
                parameter.Add("@AccountGroupName", pObjAccountNatureBO.AccountGroupName);



                parameter.Add("@Status", pObjAccountNatureBO.Status);
                parameter.Add("@ModifedBy", pObjAccountNatureBO.ModifedBy);
                parameter.Add("@ModifiedDate", pObjAccountNatureBO.ModifiedDate);


                //DataTable dt=       co( "usp_hr_load_Zone");

                IList<AccountNatureBO> List = con.Query<AccountNatureBO>("usp_acct_nature_of_account_Update", parameter, commandType: CommandType.StoredProcedure).ToList();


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
    }
}