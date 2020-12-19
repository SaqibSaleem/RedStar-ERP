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
    public class ReligionBL
    {
        public List<ReligionBO> LoadReligion()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_load_religion";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<ReligionBO> lst = new List<ReligionBO>();
        
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ReligionBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        ReligionName = dr["ReligionName"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),

                    });
                }

            }
            return lst;
        }
        public List<ReligionBO> SaveReligion(ReligionBO pObjReligionBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_insert_religion";

            sqlCmd.Parameters.AddWithValue("@ReligionName", pObjReligionBO.ReligionName);
            sqlCmd.Parameters.AddWithValue("@Description", pObjReligionBO.Description);
            sqlCmd.Parameters.AddWithValue("@Status", pObjReligionBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", pObjReligionBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjReligionBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", pObjReligionBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", pObjReligionBO.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<ReligionBO> lst = new List<ReligionBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ReligionBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        ReligionName = dr["ReligionName"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),

                    });
                }

            }
            return lst;
        }
        public List<ReligionBO> UpdateReligion(ReligionBO pObjReligionBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_Update_religion";
            sqlCmd.Parameters.AddWithValue("@Id", pObjReligionBO.Id);
            sqlCmd.Parameters.AddWithValue("@ReligionName", pObjReligionBO.ReligionName);

            sqlCmd.Parameters.AddWithValue("@Description", pObjReligionBO.Description);
            sqlCmd.Parameters.AddWithValue("@Status", pObjReligionBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", pObjReligionBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjReligionBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", pObjReligionBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", pObjReligionBO.ModifiedDate);

            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<ReligionBO> lst = new List<ReligionBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ReligionBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        ReligionName = dr["ReligionName"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<ReligionBO> DeleteReligion(ReligionBO pObjReligionBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_delete_religion";
            sqlCmd.Parameters.AddWithValue("@Id", pObjReligionBO.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<ReligionBO> lst = new List<ReligionBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ReligionBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<ReligionBO> LoadReligionById(ReligionBO pObjReligionBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_load_religion_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", pObjReligionBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<ReligionBO> lst = new List<ReligionBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ReligionBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        ReligionName = dr["ReligionName"].ToString(),
                        Description = dr["Description"].ToString(),
                        Status = Convert.ToInt32(dr["Status"].ToString()),

                    });
                }

            }
            return lst;
        }

    }
}