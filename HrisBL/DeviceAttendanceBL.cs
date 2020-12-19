using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using HrisBO;
using DBConnect.Models.DL.DataAccess;
using System.Data.SqlClient;
using System.Data;
namespace HrisBL
{
    public class DeviceAttendanceBL
    {
        public int SaveDeviceAttendance(DataTable pDtDeviceAttendance)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_att_save_device_attendance";
            sqlCmd.Parameters.AddWithValue("@type_load_machine_attendance", pDtDeviceAttendance);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            return 0;
        }
    }
}