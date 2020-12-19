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
    public class UnitBL
    {
        public List<UnitBO> LoadUnit()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_load_Unit";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<UnitBO> lst = new List<UnitBO>();
          
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new UnitBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),
                        Picture = dr["Picture"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<UnitBO> SaveUnit(UnitBO objUnitBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_insert_Unit";
            sqlCmd.Parameters.AddWithValue("@Code", objUnitBO.Code);
            sqlCmd.Parameters.AddWithValue("@Name", objUnitBO.Name);
            sqlCmd.Parameters.AddWithValue("@Description", objUnitBO.Description);
            sqlCmd.Parameters.AddWithValue("@Status", objUnitBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", objUnitBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", objUnitBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", objUnitBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", objUnitBO.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            sqlCmd.Parameters.AddWithValue("@Picture", objUnitBO.Picture);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<UnitBO> lst = new List<UnitBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new UnitBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),
                        Picture = dr["Picture"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<UnitBO> UpdateUnit(UnitBO objUnitBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_update_Unit";
            sqlCmd.Parameters.AddWithValue("@Id", objUnitBO.Id);
            sqlCmd.Parameters.AddWithValue("@Code", objUnitBO.Code);
            sqlCmd.Parameters.AddWithValue("@Name", objUnitBO.Name);
            sqlCmd.Parameters.AddWithValue("@Description", objUnitBO.Description);
            sqlCmd.Parameters.AddWithValue("@Status", objUnitBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", objUnitBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", objUnitBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", objUnitBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", objUnitBO.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            sqlCmd.Parameters.AddWithValue("@Picture", objUnitBO.Picture);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<UnitBO> lst = new List<UnitBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new UnitBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),
                        Picture = dr["Picture"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<UnitBO> DeleteUnit(UnitBO objUnitBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_delete_Unit";
            sqlCmd.Parameters.AddWithValue("@Id", objUnitBO.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<UnitBO> lst = new List<UnitBO>();
        
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new UnitBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<UnitBO> LoadUnitById(UnitBO objUnitBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_load_Unit_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", objUnitBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<UnitBO> lst = new List<UnitBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new UnitBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Picture = dr["Picture"].ToString(),
                        Description = dr["Description"].ToString(),
                        Status = Convert.ToInt32(dr["Status"].ToString())
                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
    }
}