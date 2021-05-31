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
    public class AccountGroupBL
    {
        public SqlConnection con;
        //To Handle connection related activities      
        private void connection()
        {
            // string constr = ConfigurationManager.ConnectionStrings["SqlConn"].ToString();
            con = new SqlConnection(@"server=" + Common.strLocalDBHost + ";database=" + Common.strLocalDBName + ";uid=" + Common.strLocalDBUser + ";pwd=" + Common.strLocalDBPassword);
            // con = new SqlConnection(constr);
        }
        public List<AccountGroupBO> SaveAccountGroup(AccountGroupBO pObjAccountGroupBO)
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                parameter.Add("@Code", pObjAccountGroupBO.Code);
                parameter.Add("@Name", pObjAccountGroupBO.Name);

                parameter.Add("@Description", pObjAccountGroupBO.Description);

               

                parameter.Add("@Status", pObjAccountGroupBO.Status);
                parameter.Add("@CreatedBy", pObjAccountGroupBO.CreatedBy);
                parameter.Add("@CreatedDate", pObjAccountGroupBO.CreatedDate);


                //DataTable dt=       co( "usp_hr_load_Zone");

                IList<AccountGroupBO> List = con.Query<AccountGroupBO>("usp_acct_account_group_insert", parameter, commandType: CommandType.StoredProcedure).ToList();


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
        public List<AccountGroupBO> UpdateAccountGroup(AccountGroupBO pObjAccountGroupBO)
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                parameter.Add("@Id", pObjAccountGroupBO.Id);
                parameter.Add("@Code", pObjAccountGroupBO.Code);
                parameter.Add("@Name", pObjAccountGroupBO.Name);

                parameter.Add("@Description", pObjAccountGroupBO.Description);



                parameter.Add("@Status", pObjAccountGroupBO.Status);
                parameter.Add("@ModifiedBy", pObjAccountGroupBO.ModifiedBy);
                parameter.Add("@ModifedDate", pObjAccountGroupBO.ModifedDate);


                //DataTable dt=       co( "usp_hr_load_Zone");

                IList<AccountGroupBO> List = con.Query<AccountGroupBO>("usp_acct_account_group_update", parameter, commandType: CommandType.StoredProcedure).ToList();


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

        public List<AccountGroupBO> GetAllAccountGroup()
        {
            try
            {
                connection();
                con.Open();
                //DataTable dt=       co( "usp_hr_load_Zone");
                IList<AccountGroupBO> List = SqlMapper.Query<AccountGroupBO>(
                                  con, "usp_acct_account_group_load").ToList();
                con.Close();
                return List.ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        //public List<ChartOfAccountBO> DeleteDailyExpense(ChartOfAccountBO pObjChartOfAccountBO)
        //{
        //    SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
        //    DBHandler objDBHandler = new DBHandler();
        //    DataTable dt = new DataTable();
        //    SqlCommand sqlCmd = new SqlCommand();
        //    sqlCmd.CommandText = "usp_acct_chart_of_account_delete";
        //    sqlCmd.Parameters.AddWithValue("@Id", pObjChartOfAccountBO.Id);

        //    dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
        //    objMSSQLDBHandler.Close();
        //    List<ChartOfAccountBO> lst = new List<ChartOfAccountBO>();

        //    if (dt.Rows.Count > 0)
        //    {

        //        foreach (DataRow dr in dt.Rows)
        //        {
        //            lst.Add(new ChartOfAccountBO
        //            {
        //                Id = Convert.ToInt32(dr["Id"].ToString()),

        //                // Status = dr["Status"].ToString(),
        //            });
        //        }

        //    }
        //    return lst;
        //}
        public List<AccountGroupBO> GetAccountGroupById(AccountGroupBO pObjAccountGroupBO)
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                parameter.Add("@Id", pObjAccountGroupBO.Id);
                //DataTable dt=       co( "usp_hr_load_Zone");

                IList<AccountGroupBO> List = con.Query<AccountGroupBO>("usp_acct_account_group_load_by_id", parameter, commandType: CommandType.StoredProcedure).ToList();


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
        public List<AccountGroupBO> DeleteAccountGroup(AccountGroupBO pObjAccountGroupBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_acct_account_group_delete";
            sqlCmd.Parameters.AddWithValue("@Id", pObjAccountGroupBO.Id);

            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<AccountGroupBO> lst = new List<AccountGroupBO>();

            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new AccountGroupBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
    }
}