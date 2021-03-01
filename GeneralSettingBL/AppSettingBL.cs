using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using DBConnect.Models.DL.DataAccess;
using System.Data.SqlClient;
using System.Data;
using GeneralSettingBO;

namespace GeneralSettingBL
{
    public class AppSettingBL
    {
        public DataTable SaveAppSetting(AppSettingBO objAppSettingBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_sec_app_setting_insert";

            sqlCmd.Parameters.AddWithValue("@AppTitle", objAppSettingBO.AppTitle);
            sqlCmd.Parameters.AddWithValue("@AppLogo", objAppSettingBO.AppLogo);
            sqlCmd.Parameters.AddWithValue("@AppFVIcon", objAppSettingBO.AppFVIcon);
            sqlCmd.Parameters.AddWithValue("@CopyRights", objAppSettingBO.CopyRights);
            sqlCmd.Parameters.AddWithValue("@Status", objAppSettingBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", objAppSettingBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", objAppSettingBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@RptStatus",1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();

            return dt;
        }
        public List<AppSettingBO> LoadAppSetting()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_sec_app_setting_load";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<AppSettingBO> lst = new List<AppSettingBO>();

            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new AppSettingBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        AppTitle = dr["AppTitle"].ToString(),
                        AppLogo = dr["AppLogo"].ToString(),
                        AppFVIcon = dr["AppFVIcon"].ToString(),
                        CopyRights = dr["CopyRights"].ToString(),
                        sStatus = dr["Status"].ToString(),

                    });
                }

            }
            return lst;
        }
        public List<AppSettingBO> LoadAppSettingById(AppSettingBO objAppSettingBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_sec_app_setting_load_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", objAppSettingBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<AppSettingBO> lst = new List<AppSettingBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new AppSettingBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        AppTitle = dr["AppTitle"].ToString(),
                        AppLogo = dr["AppLogo"].ToString(),
                        AppFVIcon = dr["AppFVIcon"].ToString(),
                        CopyRights = dr["CopyRights"].ToString(),
                        Status = Convert.ToInt32(dr["Status"].ToString())
                    });
                }

            }
            return lst;
        }
        public DataTable UpdateAppSetting(AppSettingBO objAppSettingBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_sec_app_setting_update";
            sqlCmd.Parameters.AddWithValue("@Id", objAppSettingBO.Id);
            sqlCmd.Parameters.AddWithValue("@AppTitle", objAppSettingBO.AppTitle);
            sqlCmd.Parameters.AddWithValue("@AppLogo", objAppSettingBO.AppLogo);
            sqlCmd.Parameters.AddWithValue("@AppFVIcon", objAppSettingBO.AppFVIcon);
            sqlCmd.Parameters.AddWithValue("@CopyRights", objAppSettingBO.CopyRights);
            sqlCmd.Parameters.AddWithValue("@Status", objAppSettingBO.Status);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", objAppSettingBO.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", objAppSettingBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();

            return dt;
        }

    }
}