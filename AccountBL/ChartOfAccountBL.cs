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
    public class ChartOfAccountBL
    {
        public SqlConnection con;
        //To Handle connection related activities      
        private void connection()
        {
            // string constr = ConfigurationManager.ConnectionStrings["SqlConn"].ToString();
            con = new SqlConnection(@"server=" + Common.strLocalDBHost + ";database=" + Common.strLocalDBName + ";uid=" + Common.strLocalDBUser + ";pwd=" + Common.strLocalDBPassword);
            // con = new SqlConnection(constr);
        }
        public List<ChartOfAccountBO> SaveChartOfAccount(ChartOfAccountBO pObjChartOfAccountBO)
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                parameter.Add("@Code", pObjChartOfAccountBO.Code);
                parameter.Add("@Name", pObjChartOfAccountBO.Name);

                parameter.Add("@Description", pObjChartOfAccountBO.Description);

                parameter.Add("@AccountNatureId", pObjChartOfAccountBO.AccountNatureId);
                parameter.Add("@AccountGroupName", pObjChartOfAccountBO.AccountNatureName);

                parameter.Add("@ParentAccountId", pObjChartOfAccountBO.ParentAccountId);
                parameter.Add("@ParentAccountName", pObjChartOfAccountBO.ParentAccountName);

                parameter.Add("@Status", pObjChartOfAccountBO.Status);
                parameter.Add("@CreatedBy", pObjChartOfAccountBO.CreatedBy);
                parameter.Add("@CreatedDate", pObjChartOfAccountBO.CreatedDate);
                
               
                //DataTable dt=       co( "usp_hr_load_Zone");

                IList<ChartOfAccountBO> List = con.Query<ChartOfAccountBO>("usp_acct_chart_of_account_insert", parameter, commandType: CommandType.StoredProcedure).ToList();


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
        public List<ChartOfAccountBO> UpdateAccountChallanNotes(ChartOfAccountBO pObjChartOfAccountBO)
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                parameter.Add("@Id", pObjChartOfAccountBO.Id);
                parameter.Add("@Code", pObjChartOfAccountBO.Code);
                parameter.Add("@Name", pObjChartOfAccountBO.Name);

                parameter.Add("@Description", pObjChartOfAccountBO.Description);

                parameter.Add("@AccountGroupId", pObjChartOfAccountBO.AccountNatureId);
                parameter.Add("@AccountGroupName", pObjChartOfAccountBO.AccountNatureName);

                parameter.Add("@ParentAccountId", pObjChartOfAccountBO.ParentAccountId);
                parameter.Add("@ParentAccountName", pObjChartOfAccountBO.ParentAccountName);

                parameter.Add("@Status", pObjChartOfAccountBO.Status);
                parameter.Add("@ModifiedBy", pObjChartOfAccountBO.ModifiedBy);
                parameter.Add("@ModifiedDate", pObjChartOfAccountBO.ModifiedDate);
                //DataTable dt=       co( "usp_hr_load_Zone");

                IList<ChartOfAccountBO> List = con.Query<ChartOfAccountBO>("usp_acct_chart_of_account_update", parameter, commandType: CommandType.StoredProcedure).ToList();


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

        public List<ChartOfAccountBO> GetAllChartsOfAccount()
        {
            try
            {
                connection();
                con.Open();
                //DataTable dt=       co( "usp_hr_load_Zone");
                IList<ChartOfAccountBO> List = SqlMapper.Query<ChartOfAccountBO>(
                                  con, "usp_acct_chart_of_account_load").ToList();
                con.Close();
                return List.ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        public List<ChartOfAccountBO> DeleteAccountChallanNotes(ChartOfAccountBO pObjChartOfAccountBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_acct_chart_of_account_delete";
            sqlCmd.Parameters.AddWithValue("@Id", pObjChartOfAccountBO.Id);
           
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<ChartOfAccountBO> lst = new List<ChartOfAccountBO>();

            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ChartOfAccountBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<ChartOfAccountBO> GetAccountChallanNotesById(ChartOfAccountBO pObjChartOfAccountBO)
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                parameter.Add("@Id", pObjChartOfAccountBO.Id);
                //DataTable dt=       co( "usp_hr_load_Zone");

                IList<ChartOfAccountBO> List = con.Query<ChartOfAccountBO>("usp_acct_chart_of_account_load_by_id", parameter, commandType: CommandType.StoredProcedure).ToList();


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
        public IEnumerable<ChartOfAccountDetailBO> GetChartsOfAccountLookup()
        {
            try
            {
                connection();
                con.Open();
               
                var objDetails = SqlMapper.QueryMultiple(con, "usp_acct_chart_of_account_lookup_load", commandType: CommandType.StoredProcedure);
                ChartOfAccountDetailBO ObjMaster = new ChartOfAccountDetailBO();
                ObjMaster.cAccountGroupBO = objDetails.Read<AccountGroupBO>().ToList();
                ObjMaster.cParentAccount = objDetails.Read<ParentAccount>().ToList();
                ObjMaster.cAccountNatureBO = objDetails.Read<AccountNatureBO>().ToList();

                List<ChartOfAccountDetailBO> List = new List<ChartOfAccountDetailBO>();
                //Add list of records into MasterDetails list  
                List.Add(ObjMaster);
                con.Close();
                return List;
            }
            catch (Exception)
            {
                con.Close();
                throw;
            }
        }
    }
}