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
    public class VehicleTypeBL
    {
        public List<VehicleTypeBO> LoadVehicle()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_VechileType_load";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<VehicleTypeBO> lst = new List<VehicleTypeBO>();
    
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new VehicleTypeBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        VechileTypeCode = dr["Code"].ToString(),
                        VechileTypeName = dr["VechileTypeName"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        CodeGen = dr["CodeGen"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<VehicleTypeBO> SaveVehicle(VehicleTypeBO pObjVehicleTypeBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_VechileType_insert";
            sqlCmd.Parameters.AddWithValue("@VechileTypeCode", pObjVehicleTypeBO.VechileTypeCode);
            sqlCmd.Parameters.AddWithValue("@VechileTypeName", pObjVehicleTypeBO.VechileTypeName);
            sqlCmd.Parameters.AddWithValue("@Description", pObjVehicleTypeBO.Description);
            sqlCmd.Parameters.AddWithValue("@Status", pObjVehicleTypeBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", pObjVehicleTypeBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjVehicleTypeBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<VehicleTypeBO> lst = new List<VehicleTypeBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new VehicleTypeBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        VechileTypeCode= dr["Code"].ToString(),
                        VechileTypeName = dr["VechileTypeName"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        CodeGen = dr["CodeGen"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<VehicleTypeBO> UpdateVehicle(VehicleTypeBO pObjVehicleTypeBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_VechileTypeName_Update";
            sqlCmd.Parameters.AddWithValue("@Id", pObjVehicleTypeBO.Id);
            sqlCmd.Parameters.AddWithValue("@VechileTypeCode", pObjVehicleTypeBO.VechileTypeCode);
            sqlCmd.Parameters.AddWithValue("@VechileTypeName", pObjVehicleTypeBO.VechileTypeName);

            sqlCmd.Parameters.AddWithValue("@Description", pObjVehicleTypeBO.Description);
            sqlCmd.Parameters.AddWithValue("@Status", pObjVehicleTypeBO.Status);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", pObjVehicleTypeBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", pObjVehicleTypeBO.ModifiedDate);

            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<VehicleTypeBO> lst = new List<VehicleTypeBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new VehicleTypeBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        VechileTypeCode = dr["Code"].ToString(),
                        VechileTypeName = dr["VechileTypeName"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        CodeGen = dr["CodeGen"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<VehicleTypeBO> DeleteVehicle(VehicleTypeBO pObjVehicleTypeBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_VechileTypeName_delete";
            sqlCmd.Parameters.AddWithValue("@Id", pObjVehicleTypeBO.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<VehicleTypeBO> lst = new List<VehicleTypeBO>();
       
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new VehicleTypeBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<VehicleTypeBO> LoadVehicleById(VehicleTypeBO pObjVehicleTypeBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_VechileType_Load_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", pObjVehicleTypeBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<VehicleTypeBO> lst = new List<VehicleTypeBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new VehicleTypeBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        VechileTypeCode = dr["Code"].ToString(),
                        VechileTypeName = dr["VechileTypeName"].ToString(),
                        Description = dr["Description"].ToString(),
                        Status = Convert.ToInt32(dr["Status"].ToString()),

                    });
                }

            }
            return lst;
        }
    }
}