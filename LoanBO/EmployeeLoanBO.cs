using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LoanBO
{
    public class EmployeeLoanBO
    {
        public int Id { set; get; }
        public int LoanTypeId { set; get; }
        public string LoanTypeName { set; get; }
        public double LoanAmount { set; get; }
        public double LoanBalance { set; get; }
        public DateTime LoanDate { set; get; }
        public double InstallmentAmount { set; get; }
        public double MarkupRate { set; get; }
        public double MarkupAmount { set; get; }
        public double MarkupBalance { set; get; }
        public double MarkupInstallment { set; get; }
        public double EmployeeContribution { set; get; }
        public double CompanyContribution { set; get; }
        public string ZakatType { set; get; }
        public double ZakatAmount { set; get; }
        public int Status { set; get; }
        public int CreatedBy { set; get; }
        public DateTime CreatedDate { set; get; }
        public int ModifiedBy { set; get; }
        public DateTime ModifiedDate { set; get; }
        public string ApplicationType { set; get; }
        public double NoOfInstallment { set; get; }
        public string ZakatDeduction { set; get; }
        public double CashReciveAmt { set; get; }
        public double AmountRecivedTillDate { set; get; }
        public double OpeningBalanceCurrentYr { set; get; }
        public double AmountRecivedCurrentYr { set; get; }
        public string sStatus { set; get; }
        public int EmployeeId { get; set; }
        public string EmployeeName { set; get; }
    }
}