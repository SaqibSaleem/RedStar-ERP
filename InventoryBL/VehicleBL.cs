using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using DBConnect.Models.DL.DataAccess;
using System.Data.SqlClient;
using System.Data;
using InventoryBO;


namespace InventoryBL
{
    public class VehicleBL
    {
        public List<VehicleBO> LoadVehicle()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_vehicle_load";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<VehicleBO> lst = new List<VehicleBO>();

            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new VehicleBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        VehcileNo = dr["VehcileNo"].ToString(),
                        OwnerName = dr["OwnerName"].ToString(),
                        OwnPrivate = dr["OwnPrivate"].ToString(),
                        sStatus = dr["Status"].ToString(),

                    });
                }

            }
            return lst;
        }
        public List<VehicleBO> SaveVehicle(VehicleBO pObjVehicleBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_vehicle_insert";
            sqlCmd.Parameters.AddWithValue("@VehcileNo", pObjVehicleBO.VehcileNo);
            sqlCmd.Parameters.AddWithValue("@OwnerName", pObjVehicleBO.OwnerName);
            sqlCmd.Parameters.AddWithValue("@OwnPrivate", pObjVehicleBO.OwnPrivate);
            sqlCmd.Parameters.AddWithValue("@Description", pObjVehicleBO.Description);
            sqlCmd.Parameters.AddWithValue("@Status", pObjVehicleBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", pObjVehicleBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjVehicleBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<VehicleBO> lst = new List<VehicleBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new VehicleBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        VehcileNo = dr["VehcileNo"].ToString(),
                        OwnerName = dr["OwnerName"].ToString(),
                        OwnPrivate = dr["OwnPrivate"].ToString(),
                        sStatus = dr["Status"].ToString(),

                    });
                }

            }
            return lst;
        }
        public List<VehicleBO> UpdateVehicle(VehicleBO pObjVehicleBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_vehicle_Update";
            sqlCmd.Parameters.AddWithValue("@Id", pObjVehicleBO.Id);
            sqlCmd.Parameters.AddWithValue("@OwnerName", pObjVehicleBO.OwnerName);
            sqlCmd.Parameters.AddWithValue("@VehcileNo", pObjVehicleBO.VehcileNo);
            sqlCmd.Parameters.AddWithValue("@OwnPrivate", pObjVehicleBO.OwnPrivate);
            sqlCmd.Parameters.AddWithValue("@Description", pObjVehicleBO.Description);
            sqlCmd.Parameters.AddWithValue("@Status", pObjVehicleBO.Status);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", pObjVehicleBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", pObjVehicleBO.ModifiedDate);

            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<VehicleBO> lst = new List<VehicleBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new VehicleBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        VehcileNo = dr["VehcileNo"].ToString(),
                        OwnerName = dr["OwnerName"].ToString(),
                        OwnPrivate = dr["OwnPrivate"].ToString(),
                        sStatus = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<VehicleBO> DeleteVehicle(VehicleBO pObjVehicleBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_vehicle_delete";
            sqlCmd.Parameters.AddWithValue("@Id", pObjVehicleBO.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<VehicleBO> lst = new List<VehicleBO>();

            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new VehicleBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<VehicleBO> LoadVehicleById(VehicleBO pObjVehicleBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_vehicle_load_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", pObjVehicleBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<VehicleBO> lst = new List<VehicleBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new VehicleBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        VehcileNo = dr["VehcileNo"].ToString(),
                        OwnerName = dr["OwnerName"].ToString(),
                        OwnPrivate = dr["OwnPrivate"].ToString(),
                        Description = dr["Description"].ToString(),
                        Status = Convert.ToInt32(dr["Status"].ToString()),

                    });
                }

            }
            return lst;
        }
    }
}