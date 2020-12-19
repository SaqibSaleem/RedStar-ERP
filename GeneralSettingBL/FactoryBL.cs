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
    public class FactoryBL
    {
        public DataTable LoadDtFactoryByStaus(FactoryBO pObjFactoryBO)
        {
            DataSet ds = new DataSet();
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_gen_settring_load_factory_By_Status";
            sqlCmd.Parameters.AddWithValue("@Status", pObjFactoryBO.Status);

            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            return dt;
        }
        public DataTable LoadDtFactoryLookUp(FactoryBO pObjFactoryBO)
        {
            DataSet ds = new DataSet();
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_gen_settring_load_factory_lookup";
            sqlCmd.Parameters.AddWithValue("@Status", pObjFactoryBO.Status);

            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            return dt;
        }
    }
   
}