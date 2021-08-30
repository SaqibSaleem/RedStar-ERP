using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;

namespace DBConnect.Models.DL.DataAccess
{
    public static class Common
    {
        //     public static XMLParser objXMLParser = new XMLParser(); 
        public static string strTemplateDirectory = "ftempl\\";
        public static string strTemplateExtension = ".fpt";
        public static char cSplitCharacter = '_';
        public static string strEmployeeId = "";

        //public static string strLocalDBHost = objXMLParser.ReadNodeValue("LocalDBH");// "localhost";
        //public static string strLocalDBName = objXMLParser.ReadNodeValue("LocalDBN");//"frtbiom";
        //public static string strLocalDBUser = objXMLParser.ReadNodeValue("LocalDBU");//"sa";
        //public static string strLocalDBPassword = objXMLParser.ReadNodeValue("LocalDBP");//"admin";
        //   51.254.70.229
        /*   public static string strLocalDBHost = "batapakistan.database.windows.net";//"51.254.70.229";// "localhost";
           public static string strLocalDBName = "hdifgfvm_loyalty";//"frtbiom";
           public static string strLocalDBUser = "nabeel";//"sa";
           public static string strLocalDBPassword = "b@t@123456";//"admin";*/


        /*  public static string strLocalDBHost = "51.254.70.229";//"51.254.70.229";// "localhost";
          public static string strLocalDBName = "hdifgfvm_loyalty";//"frtbiom";
          public static string strLocalDBUser = "blc2";//"sa";
          public static string strLocalDBPassword = "Jbigl23^1VQkpazq";//"admin";
          */
        // public static string strLocalDBHost = "WIN-P4RIPTJ9PS5\\MSSQLSERVER17";//"51.254.70.229";// "localhost";
        public static string strLocalDBHost = "95.216.241.20";//"95.216.241.20";////"51.254.70.229";// "localhost"; Local : DESKTOP-6ULA524 / 95.216.241.20

        public static string strLocalDBName = "erp";//"fmelect";//"askari";
        public static string strLocalDBUser = "sa";//"sa";a
        public static string strLocalDBPassword = "Sql_Passw0rd";//"admin";

        //        public static string strMrLocalDBHost = "WIN-P4RIPTJ9PS5\\MSSQLSERVER17";// "localhost";
        public static string strMrLocalDBHost = "95.216.241.20";//"95.216.241.20";// "localhost"; Server Ip 95.216.241.20

        public static string strMrLocalDBName = "erp";//"askari";
        public static string strMrLocalDBUser = "sa";//"sa";
        public static string strMrLocalDBPassword = "Sql_Passw0rd";//"admin";

        /*
         public static string strServerDBHost = objXMLParser.ReadNodeValue("ServerDBH");// "localhost";
         public static string strServerDBName = objXMLParser.ReadNodeValue("ServerDBN");//"frtbiom";
         public static string strServerDBUser = objXMLParser.ReadNodeValue("ServerDBU");//"sa";
         public static string strServerDBPassword = objXMLParser.ReadNodeValue("ServerDBP");//"admin";


         public static string strRfidDBHost = objXMLParser.ReadNodeValue("RfidDBH");// "localhost";
         public static string strRfidDBName = objXMLParser.ReadNodeValue("RfidDBN");//"frtbiom";
         public static string strRfidDBUser = objXMLParser.ReadNodeValue("RfidDBU");//"sa";
         public static string strRfidDBPassword = objXMLParser.ReadNodeValue("RfidDBP");//"admin";


         public static string strAutoSyncTime = objXMLParser.ReadNodeValue("AutoSyncTime");//"5";
         public static string strCheckInTime = objXMLParser.ReadNodeValue("CheckInTime");//"5";
         public static string strCheckOutTime = objXMLParser.ReadNodeValue("CheckOutTime");//"5";
         */
        public static Int64 intUserId;
        public static string strUserName;
        public static Int64 intBranchId;
        public static string strAttendanceOption;
        public static string strFacilityId;
        public static string strRelaxationDays;
        public static string strMemberPersonalId;
        public static string strMembershipTypeId;
        public static string strTaxRatio;
        public static string strGuestId;
        public static string strPostPaidFrzCanAmt;

        public static DataTable dSecurityDataTable;
        public static Int64 UserId
        {
            get { return intUserId; }
            set { intUserId = value; }
        }
        public static string UserName
        {
            get { return strUserName; }
            set { strUserName = value; }
        }
        public static Int64 BranchId
        {
            get { return intBranchId; }
            set { intBranchId = value; }
        }
        public static int intFormHieght = 687;
        public static int intFormWidth = 797;
        //public static Form FormObject
        //{
        //    set { FormObject = value; }
        //    get { return FormObject; }
        //}
        public static string AttendanceFacilityId
        {
            set { strFacilityId = value; }
            get { return strFacilityId; }
        }
        public static string AttendanceOptionSetting
        {
            set { strAttendanceOption = value; }
            get { return strAttendanceOption; }
        }
        public static string RelaxationDays
        {
            set { strRelaxationDays = value; }
            get { return strRelaxationDays; }
        }
        public static string MemberPersonalId
        {
            get { return strMemberPersonalId; }
            set { strMemberPersonalId = value; }
        }
        public static string MembershipTypeId
        {
            get { return strMembershipTypeId; }
            set { strMembershipTypeId = value; }
        }
        public static string TaxRatio
        {
            get { return strTaxRatio; }
            set { strTaxRatio = value; }
        }
        public static string GuestId
        {
            get { return strGuestId; }
            set { strGuestId = value; }
        }
        public static string PostPaidFrzCanAmt
        {
            get { return strPostPaidFrzCanAmt; }
            set { strPostPaidFrzCanAmt = value; }
        }
        public static DataTable SecruityDataTable
        {
            get { return dSecurityDataTable; }
            set { dSecurityDataTable = value; }
        }
        public static string LocalDBHost
        {
            get { return strLocalDBHost; }
            set { strLocalDBHost = value; }
        }
        public static string LocalDBName
        {
            get { return strLocalDBName; }
            set { strLocalDBName = value; }
        }
        public static string LocalDBUser
        {
            get { return strLocalDBUser; }
            set { strLocalDBUser = value; }
        }
        public static string LocalDBPassword
        {
            get { return strLocalDBPassword; }
            set { strLocalDBPassword = value; }
        }

    }
}