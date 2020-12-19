using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using DBConnect.Models.DL.DataAccess;
using System.Data.SqlClient;
using System.Data;
using LoanBO;
namespace LoanBL
{
    public class EmployeeLoanBL
    {
        public List<EmployeeLoanBO> SaveEmployeeLoan(EmployeeLoanBO objEmployeeLoan)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_loan_employee_application_insert";

            sqlCmd.Parameters.AddWithValue("@LoanTypeId", objEmployeeLoan.LoanTypeId);
            sqlCmd.Parameters.AddWithValue("@LoanTypeName", objEmployeeLoan.LoanTypeName);
            sqlCmd.Parameters.AddWithValue("@LoanAmount", objEmployeeLoan.LoanAmount);
            sqlCmd.Parameters.AddWithValue("@LoanBalance", objEmployeeLoan.LoanBalance);
            sqlCmd.Parameters.AddWithValue("@LoanDate", objEmployeeLoan.LoanDate);
            sqlCmd.Parameters.AddWithValue("@InstallmentAmount", objEmployeeLoan.InstallmentAmount);
            sqlCmd.Parameters.AddWithValue("@MarkupRate", objEmployeeLoan.MarkupRate);
            sqlCmd.Parameters.AddWithValue("@MarkupAmount", objEmployeeLoan.MarkupAmount);
            sqlCmd.Parameters.AddWithValue("@MarkupBalance", objEmployeeLoan.MarkupBalance);
            sqlCmd.Parameters.AddWithValue("@MarkupInstallment", objEmployeeLoan.MarkupInstallment);
            sqlCmd.Parameters.AddWithValue("@EmployeeContribution", objEmployeeLoan.EmployeeContribution);
            sqlCmd.Parameters.AddWithValue("@CompanyContribution", objEmployeeLoan.CompanyContribution);
            sqlCmd.Parameters.AddWithValue("@ZakatType", objEmployeeLoan.ZakatType);
            sqlCmd.Parameters.AddWithValue("@ZakatAmount", objEmployeeLoan.ZakatAmount);
            sqlCmd.Parameters.AddWithValue("@Status", objEmployeeLoan.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", objEmployeeLoan.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", objEmployeeLoan.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@ApplicationType", objEmployeeLoan.ApplicationType);
            sqlCmd.Parameters.AddWithValue("@NoOfInstallment", objEmployeeLoan.NoOfInstallment);
            sqlCmd.Parameters.AddWithValue("@ZakatDeduction", objEmployeeLoan.ZakatDeduction);
            sqlCmd.Parameters.AddWithValue("@CashReciveAmt", objEmployeeLoan.CashReciveAmt);
            sqlCmd.Parameters.AddWithValue("@AmountRecivedTillDate", objEmployeeLoan.AmountRecivedTillDate);
            sqlCmd.Parameters.AddWithValue("@OpeningBalanceCurrentYr", objEmployeeLoan.OpeningBalanceCurrentYr);
            sqlCmd.Parameters.AddWithValue("@AmountRecivedCurrentYr", objEmployeeLoan.AmountRecivedCurrentYr);
            sqlCmd.Parameters.AddWithValue("@EmployeeId", objEmployeeLoan.EmployeeId);
            sqlCmd.Parameters.AddWithValue("@EmployeeName", objEmployeeLoan.EmployeeName);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<EmployeeLoanBO> lst = new List<EmployeeLoanBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new EmployeeLoanBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        LoanTypeName = dr["LoanTypeName"].ToString(),
                        LoanAmount = Convert.ToDouble(dr["LoanAmount"].ToString()),
                        sStatus = dr["Status"].ToString(),
                        InstallmentAmount = Convert.ToDouble(dr["InstallmentAmount"].ToString()),
                        NoOfInstallment = Convert.ToDouble(dr["NoOfInstallment"].ToString())
                    });
                }

            }
            return lst;
        }
        public DataSet LoadEmployeeLoanLookup()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataSet ds = new DataSet();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_loan_employee_application_lookup";
            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);

            objMSSQLDBHandler.Close();
            return ds;
        }
        public DataSet LoadEmployeeLoanById(EmployeeLoanBO objEmployeeLoanBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataSet ds = new DataSet();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_loan_employee_application_Load_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", objEmployeeLoanBO.Id);
            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);

            objMSSQLDBHandler.Close();
            return ds;
        }
        public List<EmployeeLoanBO> UpdateEmployeeLoan(EmployeeLoanBO objEmployeeLoan)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_loan_employee_application_Update";
            sqlCmd.Parameters.AddWithValue("@Id", objEmployeeLoan.Id);
            sqlCmd.Parameters.AddWithValue("@LoanTypeId", objEmployeeLoan.LoanTypeId);
            sqlCmd.Parameters.AddWithValue("@LoanTypeName", objEmployeeLoan.LoanTypeName);
            sqlCmd.Parameters.AddWithValue("@LoanAmount", objEmployeeLoan.LoanAmount);
            sqlCmd.Parameters.AddWithValue("@LoanBalance", objEmployeeLoan.LoanBalance);
            sqlCmd.Parameters.AddWithValue("@LoanDate", objEmployeeLoan.LoanDate);
            sqlCmd.Parameters.AddWithValue("@InstallmentAmount", objEmployeeLoan.InstallmentAmount);
            sqlCmd.Parameters.AddWithValue("@MarkupRate", objEmployeeLoan.MarkupRate);
            sqlCmd.Parameters.AddWithValue("@MarkupAmount", objEmployeeLoan.MarkupAmount);
            sqlCmd.Parameters.AddWithValue("@MarkupBalance", objEmployeeLoan.MarkupBalance);
            sqlCmd.Parameters.AddWithValue("@MarkupInstallment", objEmployeeLoan.MarkupInstallment);
            sqlCmd.Parameters.AddWithValue("@EmployeeContribution", objEmployeeLoan.EmployeeContribution);
            sqlCmd.Parameters.AddWithValue("@CompanyContribution", objEmployeeLoan.CompanyContribution);
            sqlCmd.Parameters.AddWithValue("@ZakatType", objEmployeeLoan.ZakatType);
            sqlCmd.Parameters.AddWithValue("@ZakatAmount", objEmployeeLoan.ZakatAmount);
            sqlCmd.Parameters.AddWithValue("@Status", objEmployeeLoan.Status);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", objEmployeeLoan.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", objEmployeeLoan.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@ApplicationType", objEmployeeLoan.ApplicationType);
            sqlCmd.Parameters.AddWithValue("@NoOfInstallment", objEmployeeLoan.NoOfInstallment);
            sqlCmd.Parameters.AddWithValue("@ZakatDeduction", objEmployeeLoan.ZakatDeduction);
            sqlCmd.Parameters.AddWithValue("@CashReciveAmt", objEmployeeLoan.CashReciveAmt);
            sqlCmd.Parameters.AddWithValue("@AmountRecivedTillDate", objEmployeeLoan.AmountRecivedTillDate);
            sqlCmd.Parameters.AddWithValue("@OpeningBalanceCurrentYr", objEmployeeLoan.OpeningBalanceCurrentYr);
            sqlCmd.Parameters.AddWithValue("@AmountRecivedCurrentYr", objEmployeeLoan.AmountRecivedCurrentYr);

            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<EmployeeLoanBO> lst = new List<EmployeeLoanBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new EmployeeLoanBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        LoanTypeName = dr["LoanTypeName"].ToString(),
                        LoanAmount = Convert.ToDouble(dr["LoanAmount"].ToString()),
                        sStatus = dr["Status"].ToString(),
                        InstallmentAmount = Convert.ToDouble(dr["InstallmentAmount"].ToString()),
                        NoOfInstallment = Convert.ToDouble(dr["NoOfInstallment"].ToString())
                    });
                }

            }
            return lst;
        }
        public DataTable LoadLoanApplication()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_loan_employee_application_load";
          
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            return dt;
        }
    }
}