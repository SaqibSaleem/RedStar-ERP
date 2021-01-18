using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using DBConnect.Models.DL.DataAccess;
using GeneralSettingBO;
using System.Data;
using System.Data.SqlClient;

namespace GeneralSettingBL
{
    public class YearMonthBL
    {
        public DataSet LoadYearMonthLookup()
        {
            DataSet ds = new DataSet();
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_gen_load_year_month_lookup";
            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);
            objMSSQLDBHandler.Close();
            return ds;
        }
        public DataTable LoadFortNightByMonthNoYearNo(YearMonthBO pObjYearMonthBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_gen_setting_load_FortNight_By_Year_Month";
            sqlCmd.Parameters.AddWithValue("@YearNo", pObjYearMonthBO.YearNo);
            sqlCmd.Parameters.AddWithValue("@MonthNo", pObjYearMonthBO.MonthNo);
            sqlCmd.Parameters.AddWithValue("@Status", pObjYearMonthBO.Status);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            return dt;
        }

    }
}