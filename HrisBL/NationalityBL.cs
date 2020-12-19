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
    public class NationalityBL
    {
        public List<NationalityBO> LoadNataionality()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_load_nationality";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<NationalityBO> lst = new List<NationalityBO>();
         
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new NationalityBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Nationality = dr["Nationality"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),

                    });
                }

            }
            return lst;
        }
        public List<NationalityBO> SaveNataionality(NationalityBO pObjNationalityBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_insert_nationality";

            sqlCmd.Parameters.AddWithValue("@Nationality", pObjNationalityBO.Nationality);
            sqlCmd.Parameters.AddWithValue("@Description", pObjNationalityBO.Description);
            sqlCmd.Parameters.AddWithValue("@Status", pObjNationalityBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", pObjNationalityBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjNationalityBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", pObjNationalityBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", pObjNationalityBO.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<NationalityBO> lst = new List<NationalityBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new NationalityBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Nationality = dr["Nationality"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<NationalityBO> UpdateNationality(NationalityBO pObjNationalityBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_Update_nationality";
            sqlCmd.Parameters.AddWithValue("@Id", pObjNationalityBO.Id);
            sqlCmd.Parameters.AddWithValue("@Nationality", pObjNationalityBO.Nationality);

            sqlCmd.Parameters.AddWithValue("@Description", pObjNationalityBO.Description);
            sqlCmd.Parameters.AddWithValue("@Status", pObjNationalityBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", pObjNationalityBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjNationalityBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", pObjNationalityBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", pObjNationalityBO.ModifiedDate);

            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<NationalityBO> lst = new List<NationalityBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new NationalityBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Nationality = dr["Nationality"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<NationalityBO> DeleteNationality(NationalityBO pObjHolidayBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_delete_nationality";
            sqlCmd.Parameters.AddWithValue("@Id", pObjHolidayBO.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<NationalityBO> lst = new List<NationalityBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new NationalityBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<NationalityBO> LoadNationalityById(NationalityBO pObjNationalityBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_load_nationality_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", pObjNationalityBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<NationalityBO> lst = new List<NationalityBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new NationalityBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Nationality = dr["Nationality"].ToString(),
                        Description = dr["Description"].ToString(),
                        Status = Convert.ToInt32(dr["Status"].ToString()),

                    });
                }

            }
            return lst;
        }

    }
}