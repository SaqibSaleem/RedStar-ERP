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
    public class EcommAppSettingBL
    {
        public List<AppSettingBO> LoadECommAppSetting()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_comm_app_setting_load";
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
                        FaceBook = dr["FaceBook"].ToString(),
                        Instagram = dr["Instagram"].ToString(),
                        Twitter = dr["Twitter"].ToString(),
                        sStatus = dr["Status"].ToString(),

                    });
                }

            }
            return lst;
        }
        public List<AppSettingBO> LoadECommAppSettingById(AppSettingBO objAppSettingBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_comm_app_setting_load_By_Id";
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
                        Status = Convert.ToInt32(dr["Status"].ToString()),
                        FaceBook = dr["FaceBook"].ToString(),
                        Instagram = dr["Instagram"].ToString(),
                        Twitter = dr["Twitter"].ToString(),
                        Address = dr["Address"].ToString(),
                        Phone = dr["Phone"].ToString(),
                        EmailAddress = dr["EmailAddress"].ToString(),
                        Timing = dr["Timing"].ToString(),
                        WhatsApp = dr["WhatsappNo"].ToString(),
                    });
                }

            }
            return lst;
        }
        public DataTable UpdateECommAppSetting(AppSettingBO objAppSettingBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_comm_app_setting_update";
            sqlCmd.Parameters.AddWithValue("@Id", objAppSettingBO.Id);
            sqlCmd.Parameters.AddWithValue("@AppTitle", objAppSettingBO.AppTitle);
            sqlCmd.Parameters.AddWithValue("@AppLogo", objAppSettingBO.AppLogo);
            sqlCmd.Parameters.AddWithValue("@AppFVIcon", objAppSettingBO.AppFVIcon);
            sqlCmd.Parameters.AddWithValue("@CopyRights", objAppSettingBO.CopyRights);
            sqlCmd.Parameters.AddWithValue("@Status", objAppSettingBO.Status);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", objAppSettingBO.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", objAppSettingBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@FaceBook", objAppSettingBO.FaceBook);
            sqlCmd.Parameters.AddWithValue("@Instagram", objAppSettingBO.Instagram);
            sqlCmd.Parameters.AddWithValue("@Twitter", objAppSettingBO.Twitter);
            sqlCmd.Parameters.AddWithValue("@Address", objAppSettingBO.Address);
            sqlCmd.Parameters.AddWithValue("@Phone", objAppSettingBO.Phone);
            sqlCmd.Parameters.AddWithValue("@EmailAddress", objAppSettingBO.EmailAddress);
            sqlCmd.Parameters.AddWithValue("@Timing", objAppSettingBO.Timing);
            sqlCmd.Parameters.AddWithValue("@WhatsappNo", objAppSettingBO.WhatsApp);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();

            return dt;
        }
    }
}