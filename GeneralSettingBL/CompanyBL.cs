using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using GeneralSettingBO;
using DBConnect.Models.DL.DataAccess;
using System.Data.SqlClient;
using System.Data;
namespace GeneralSettingBL
{
    public class CompanyBL
    {
        public DataTable LoadCompany()
        {
            DataSet ds = new DataSet();
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "RPT_Company_Info";
            //sqlCmd.Parameters.AddWithValue("@Status", pObjFactoryBO.Status);

            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            return dt;
        }

    }
}