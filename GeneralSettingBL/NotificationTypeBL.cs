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
    public class NotificationTypeBL
    {
        public List<NotificationTypeBO> LoadNotificationType()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_gen_setting_notification_type_load";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<NotificationTypeBO> lst = new List<NotificationTypeBO>();

            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new NotificationTypeBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        NotificationType = dr["NotificationType"].ToString(),
                        sStatus = dr["Status"].ToString(),

                    });
                }

            }
            return lst;
        }
        public List<NotificationTypeBO> SaveNotificationType(NotificationTypeBO pObjNotificationTypeBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_gen_setting_notification_type_insert";
            sqlCmd.Parameters.AddWithValue("@Code", pObjNotificationTypeBO.Code);
            sqlCmd.Parameters.AddWithValue("@NotificationType", pObjNotificationTypeBO.NotificationType);
            sqlCmd.Parameters.AddWithValue("@Status", pObjNotificationTypeBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", pObjNotificationTypeBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjNotificationTypeBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<NotificationTypeBO> lst = new List<NotificationTypeBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new NotificationTypeBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        NotificationType = dr["NotificationType"].ToString(),
                        sStatus = dr["Status"].ToString(),


                    });
                }

            }
            return lst;
        }
        public List<NotificationTypeBO> UpdateNotificationType(NotificationTypeBO pObjNotificationTypeBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_gen_setting_notification_type_Update";
            sqlCmd.Parameters.AddWithValue("@Id", pObjNotificationTypeBO.Id);
            sqlCmd.Parameters.AddWithValue("@Code", pObjNotificationTypeBO.Code);
            sqlCmd.Parameters.AddWithValue("@NotificationType", pObjNotificationTypeBO.NotificationType);
            sqlCmd.Parameters.AddWithValue("@Status", pObjNotificationTypeBO.Status);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", pObjNotificationTypeBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", pObjNotificationTypeBO.ModifiedDate);

            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<NotificationTypeBO> lst = new List<NotificationTypeBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new NotificationTypeBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        NotificationType = dr["NotificationType"].ToString(),
                        sStatus = dr["Status"].ToString(),

                    });
                }

            }
            return lst;
        }
        public List<NotificationTypeBO> DeleteNotificationType(NotificationTypeBO pObjNotificationTypeBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_gen_setting_notification_type_delete";
            sqlCmd.Parameters.AddWithValue("@Id", pObjNotificationTypeBO.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<NotificationTypeBO> lst = new List<NotificationTypeBO>();

            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new NotificationTypeBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<NotificationTypeBO> LoadNotificationTypeById(NotificationTypeBO pObjNotificationTypeBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_gen_setting_notification_type_load_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", pObjNotificationTypeBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<NotificationTypeBO> lst = new List<NotificationTypeBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new NotificationTypeBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        NotificationType = dr["NotificationType"].ToString(),
                        Status = Convert.ToInt32(dr["Status"].ToString()),

                    });
                }

            }
            return lst;
        }
    }
}