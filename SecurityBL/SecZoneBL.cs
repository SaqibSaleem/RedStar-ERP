using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using SecurityBO;
using DBConnect.Models.DL.DataAccess;
using System.Data.SqlClient;
using System.Data;

namespace SecurityBL
{
    public class SecZoneBL
    {
        public List<SecZoneBO> LoadZone()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_load_Zone";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<SecZoneBO> lst = new List<SecZoneBO>();
          
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new SecZoneBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        ZoneName = dr["ZoneName"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),

                    });
                }

            }
            return lst;
        }
        public List<SecZoneBO> SaveZone(SecZoneBO pObjSecZoneBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_sec_insert_zone";

            sqlCmd.Parameters.AddWithValue("@ZoneName", pObjSecZoneBO.ZoneName);
            sqlCmd.Parameters.AddWithValue("@Description", pObjSecZoneBO.Description);
            sqlCmd.Parameters.AddWithValue("@Status", pObjSecZoneBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", pObjSecZoneBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjSecZoneBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", pObjSecZoneBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", pObjSecZoneBO.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<SecZoneBO> lst = new List<SecZoneBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new SecZoneBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        ZoneName = dr["ZoneName"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<SecZoneBO> UpdateZone(SecZoneBO pObjSecZoneBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_sec_Update_zone";
            sqlCmd.Parameters.AddWithValue("@Id", pObjSecZoneBO.Id);
            sqlCmd.Parameters.AddWithValue("@ZoneName", pObjSecZoneBO.ZoneName);

            sqlCmd.Parameters.AddWithValue("@Description", pObjSecZoneBO.Description);
            sqlCmd.Parameters.AddWithValue("@Status", pObjSecZoneBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", pObjSecZoneBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjSecZoneBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", pObjSecZoneBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", pObjSecZoneBO.ModifiedDate);

            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<SecZoneBO> lst = new List<SecZoneBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new SecZoneBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        ZoneName = dr["ZoneName"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<SecZoneBO> DeleteZone(SecZoneBO pObjSecZoneBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_sec_delete_zone";
            sqlCmd.Parameters.AddWithValue("@Id", pObjSecZoneBO.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<SecZoneBO> lst = new List<SecZoneBO>();
          
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new SecZoneBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                    });
                }

            }
            return lst;
        }
        public List<SecZoneBO> LoadZoneById(SecZoneBO pObjSecZoneBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_load_zone_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", pObjSecZoneBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<SecZoneBO> lst = new List<SecZoneBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new SecZoneBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        ZoneName = dr["ZoneName"].ToString(),
                        Description = dr["Description"].ToString(),
                        Status = Convert.ToInt32(dr["Status"].ToString()),

                    });
                }

            }
            return lst;
        }
        public DataTable LoadActiveZone()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_sec_active_Zone";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            return dt;
        }
        public List<SecZoneBO> SaveZoneGate(SecZoneBO pObjSecZoneBO, DataTable dtZoneGate)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_sec_insert_zone_gate";

            sqlCmd.Parameters.AddWithValue("@ZoneName", pObjSecZoneBO.ZoneName);
            sqlCmd.Parameters.AddWithValue("@Description", pObjSecZoneBO.Description);
            sqlCmd.Parameters.AddWithValue("@Status", pObjSecZoneBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", pObjSecZoneBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjSecZoneBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", pObjSecZoneBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", pObjSecZoneBO.ModifiedDate);

            sqlCmd.Parameters.AddWithValue("@type_zone_gate", dtZoneGate);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<SecZoneBO> lst = new List<SecZoneBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new SecZoneBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        ZoneName = dr["ZoneName"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public DataSet ZoneLookUp(SecZoneBO objSecZoneBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataSet ds = new DataSet();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_load_zone_lookUp";
            sqlCmd.Parameters.AddWithValue("@Id", objSecZoneBO.Id);
            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);

            objMSSQLDBHandler.Close();
            return ds;
        }

    }
}