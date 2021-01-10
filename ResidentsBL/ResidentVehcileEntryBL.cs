using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using DBConnect.Models.DL.DataAccess;
using System.Data.SqlClient;
using System.Data;
using ResidentbBO;
namespace ResidentsBL
{
    public class ResidentVehcileEntryBL
    {
        public int SaveResidentVehcileEntry(ResidentVechileEntryBO pObjResidentVechileEntryBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_resident_vehicle_entryexit_insert";
            sqlCmd.Parameters.AddWithValue("@VehicleNo", pObjResidentVechileEntryBO.VehicleNo);
            sqlCmd.Parameters.AddWithValue("@ResidentNo", pObjResidentVechileEntryBO.ResidentNo);
            sqlCmd.Parameters.AddWithValue("@ResidentId", pObjResidentVechileEntryBO.ResidentId);
            sqlCmd.Parameters.AddWithValue("@EntryDateTime", pObjResidentVechileEntryBO.EntryDateTime);
            sqlCmd.Parameters.AddWithValue("@BarCodeNo", pObjResidentVechileEntryBO.BarCodeNo);
            sqlCmd.Parameters.AddWithValue("@EntryInOut", pObjResidentVechileEntryBO.EntryInOut);
            sqlCmd.Parameters.AddWithValue("@Status", pObjResidentVechileEntryBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", pObjResidentVechileEntryBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjResidentVechileEntryBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", pObjResidentVechileEntryBO.ModifedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", pObjResidentVechileEntryBO.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@VehicleImage", pObjResidentVechileEntryBO.VechileImage);
            sqlCmd.Parameters.AddWithValue("@CNICImage", pObjResidentVechileEntryBO.CNICImage);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
          objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                return 1;
            }
            return -1;
        }
        public DataTable GetResidentVehcileEntry(ResidentVechileEntryBO pObjResidentVechileEntryBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_load_resident_vehicle_entryexit";
            sqlCmd.Parameters.AddWithValue("@BarCodeNo", pObjResidentVechileEntryBO.BarCodeNo);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                return dt;
            }
            return dt;
        }
        public DataTable GetVehicleEntryLog(ResidentVechileEntryBO pObjResidentVechileEntryBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_load_resident_vehicle_entryexit_log";
            sqlCmd.Parameters.AddWithValue("@EntryExitDate", pObjResidentVechileEntryBO.EntryDateTime);

            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                return dt;
            }
            return dt;
        }
        public List<ResidentVechileEntryBO> SaveResidentVehcileEntryAPI(ResidentVechileEntryBO pObjResidentVechileEntryBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_resident_vehicle_entryexit_insert";
            sqlCmd.Parameters.AddWithValue("@VehicleNo", pObjResidentVechileEntryBO.VehicleNo);
            sqlCmd.Parameters.AddWithValue("@ResidentNo", pObjResidentVechileEntryBO.ResidentNo);
            sqlCmd.Parameters.AddWithValue("@ResidentId", pObjResidentVechileEntryBO.ResidentId);
            sqlCmd.Parameters.AddWithValue("@EntryDateTime", pObjResidentVechileEntryBO.EntryDateTime);
            sqlCmd.Parameters.AddWithValue("@BarCodeNo", pObjResidentVechileEntryBO.BarCodeNo);
            sqlCmd.Parameters.AddWithValue("@EntryInOut", pObjResidentVechileEntryBO.EntryInOut);
            sqlCmd.Parameters.AddWithValue("@Status", pObjResidentVechileEntryBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", pObjResidentVechileEntryBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjResidentVechileEntryBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", pObjResidentVechileEntryBO.ModifedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", pObjResidentVechileEntryBO.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@VehicleImage", pObjResidentVechileEntryBO.VechileImage);
            sqlCmd.Parameters.AddWithValue("@CNICImage", pObjResidentVechileEntryBO.CNICImage);
            sqlCmd.Parameters.AddWithValue("@RemoteId", pObjResidentVechileEntryBO.Id);
            sqlCmd.Parameters.AddWithValue("@VehicleTypeId", pObjResidentVechileEntryBO.VehicleTypeId);
            sqlCmd.Parameters.AddWithValue("@VehicleTypeName", pObjResidentVechileEntryBO.VehicleTypeName);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<ResidentVechileEntryBO> lst = new List<ResidentVechileEntryBO>();
            if (dt.Rows.Count > 0)
            {
                lst.Add(new ResidentVechileEntryBO
                {
                    Id = Convert.ToInt64(dt.Rows[0]["Id"].ToString()),

                });
                //   return lst;
            }
            else
            {
                lst.Add(new ResidentVechileEntryBO
                {
                    Id = 0,

                });
            }
            return lst;
        }
        //public List<ResidentVechileEntryBO> GetVehicleEntryLogList(ResidentVechileEntryBO pObjResidentVechileEntryBO)
        //{
        //    SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
        //    DBHandler objDBHandler = new DBHandler();
        //    DataTable dt = new DataTable();
        //    SqlCommand sqlCmd = new SqlCommand();
        //    sqlCmd.CommandText = "usp_load_resident_vehicle_entryexit_log";
        //    sqlCmd.Parameters.AddWithValue("@EntryExitDate", pObjResidentVechileEntryBO.EntryDateTime);

        //    dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
        //    objMSSQLDBHandler.Close();
        //    List<ResidentVechileEntryBO> lst = new List<ResidentVechileEntryBO>();

        //    if (dt.Rows.Count > 0)
        //    {
        //        foreach (DataRow dr in dt.Rows)
        //        {
        //            lst.Add(new ResidentVechileEntryBO
        //            {
        //                Id = Convert.ToInt32(dr["Id"].ToString()),
        //                VehicleNo = dr["VehicleNo"].ToString(),
        //                TypeName = dr["TypeName"].ToString(),
        //                Description = dr["Description"].ToString(),
        //                sStatus = dr["Status"].ToString(),

        //            });
        //        }
        //    }
        //    return lst;
        //}
    }
}