using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
namespace DBConnect.Models.DL.DataAccess
{
    public static class ProjectGlobalSetting
    {
        public static SqlConnection myConnection;
        public static bool OpenDbConnection()
        {

            return true;
        }
        public static SqlConnection ConnectDb()
        {
            MSSQLDBHandler objMSSQLDBHandler = new MSSQLDBHandler();
            //MYSQLDBHandler objDataBaseConnectivity = new MYSQLDBHandler();
            //MySqlConnection objMySqlConnection;
            myConnection = objMSSQLDBHandler.InitDBSessionNew(Common.strLocalDBHost, Common.strLocalDBName, Common.strLocalDBUser, Common.strLocalDBPassword);
            return myConnection;

        }
       public static int CloseDB()
        {
            myConnection.Close();
            return 1;
        }
        public static SqlConnection ConnectDbMR()
        {
            MSSQLDBHandler objMSSQLDBHandler = new MSSQLDBHandler();
            //MYSQLDBHandler objDataBaseConnectivity = new MYSQLDBHandler();
            //MySqlConnection objMySqlConnection;
            myConnection = objMSSQLDBHandler.InitDBSessionNew(Common.strMrLocalDBHost, Common.strMrLocalDBName, Common.strMrLocalDBUser, Common.strMrLocalDBPassword);
            return myConnection;

        }
    }
}
