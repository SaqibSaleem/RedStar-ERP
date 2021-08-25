using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LoanBO;
using DBConnect.Models.DL.DataAccess;
using System.Data.SqlClient;
using System.Data;
using Dapper;

namespace LoanBL
{
    public class LoanRegisterBL
    {
        public SqlConnection con;
        //To Handle connection related activities      
        private void connection()
        {
            // string constr = ConfigurationManager.ConnectionStrings["SqlConn"].ToString();
            con = new SqlConnection(@"server=" + Common.strLocalDBHost + ";database=" + Common.strLocalDBName + ";uid=" + Common.strLocalDBUser + ";pwd=" + Common.strLocalDBPassword);
            // con = new SqlConnection(constr);

        }
        public List<LoanRegisterBO> GetLoanRegisterReport(LoanRegisterBO objLoanRegisterBO)
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                parameter.Add("@YearNo", objLoanRegisterBO.YearNo);

                IList<LoanRegisterBO> List = SqlMapper.Query<LoanRegisterBO>(
                                 con, "RPT_payroll_employee_loan_register", parameter, commandType: CommandType.StoredProcedure).ToList();
                con.Close();
                return List.ToList();


            }
            catch (Exception)
            {
                con.Close();
                throw;
            }
        }
    }
}