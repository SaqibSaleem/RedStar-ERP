using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using SecurityBO;
using System.Data;
using System.Data.SqlClient;

using DBConnect.Models.DL.DataAccess;

namespace SecurityBL
{
    public class SecZoneGateBL
    {
        public DataTable LoadSecurityByZoneFormId(SecZoneGate pObjSecZoneGate)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_sec_load_form_sec_by_zone_form_id";
            sqlCmd.Parameters.AddWithValue("@ZoneId", pObjSecZoneGate.ZoneId);
            sqlCmd.Parameters.AddWithValue("@FormId", pObjSecZoneGate.FormId);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            return dt;
        }
        public DataSet LoadSecurityByZoneFormIdTest(SecZoneGate pObjSecZoneGate)
        {
            DataSet ds = new DataSet();
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_sec_load_form_sec_by_zone_form_id_test";
            sqlCmd.Parameters.AddWithValue("@ZoneId", pObjSecZoneGate.ZoneId);
            sqlCmd.Parameters.AddWithValue("@FormId", pObjSecZoneGate.FormId);
            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);
            objMSSQLDBHandler.Close();
            return ds;
        }
        public DataSet LoadLeftMenu(SecZoneGate pObjSecZoneGate)
        {
            DataSet ds = new DataSet();
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_sec_load_form_sec_by_zone_zone_id";
            sqlCmd.Parameters.AddWithValue("@ZoneId", pObjSecZoneGate.ZoneId);

            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);
            objMSSQLDBHandler.Close();
            return ds;
        }
        public DataSet LoadSecLeftMenu(SecZoneGate pObjSecZoneGate)
        {
            DataSet ds = new DataSet();
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_sec_load_form_sec_by_zone_form_id";
            sqlCmd.Parameters.AddWithValue("@ZoneId", pObjSecZoneGate.ZoneId);
            sqlCmd.Parameters.AddWithValue("@FormId", pObjSecZoneGate.FormId);
            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);
            objMSSQLDBHandler.Close();
            return ds;
        }

        public DataTable LoadMaxCode(int iStatus)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hris_lookup_table_code_generateor";
            sqlCmd.Parameters.AddWithValue("@Status", iStatus);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            return dt;
        }

        public DataTable LoadActiveAppSetting()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_app_setting_lookup";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            return dt;
        }
        
    }
}