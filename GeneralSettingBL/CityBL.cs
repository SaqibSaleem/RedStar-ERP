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
    public class CityBL
    {
        public List<CityBO> LoadCity()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_load_City";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<CityBO> lst = new List<CityBO>();
           
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new CityBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        CountryName = dr["CountryName"].ToString(),
                        CountryId = Convert.ToInt32(dr["CountryId"].ToString()),
                        StateName = dr["StateName"].ToString(),
                        StateId = Convert.ToInt32(dr["StateId"].ToString())
                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<CityBO> SaveCity(CityBO objCityBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_insert_gen_setting_City";

            sqlCmd.Parameters.AddWithValue("@CountryID", objCityBO.CountryId);
            sqlCmd.Parameters.AddWithValue("@Code", objCityBO.Code);
            sqlCmd.Parameters.AddWithValue("@Name", objCityBO.Name);
            sqlCmd.Parameters.AddWithValue("@Status", objCityBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", objCityBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", objCityBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", objCityBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", objCityBO.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@CountryName", objCityBO.CountryName);
            sqlCmd.Parameters.AddWithValue("@StateId", objCityBO.StateId);
            sqlCmd.Parameters.AddWithValue("@StateName", objCityBO.StateName);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<CityBO> lst = new List<CityBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new CityBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        CountryName = dr["CountryName"].ToString(),
                        CountryId = Convert.ToInt32(dr["CountryId"].ToString()),
                        StateId = Convert.ToInt32(dr["StateId"].ToString()),
                        StateName = dr["StateName"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<CityBO> UpdateCityBO(CityBO objCityBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_Update_gen_setting_City";
            sqlCmd.Parameters.AddWithValue("@Id", objCityBO.Id);
            sqlCmd.Parameters.AddWithValue("@Code", objCityBO.Code);
            sqlCmd.Parameters.AddWithValue("@Name", objCityBO.Name);
            sqlCmd.Parameters.AddWithValue("@Status", objCityBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", objCityBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", objCityBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", objCityBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", objCityBO.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@CountryID", objCityBO.CountryId);
            sqlCmd.Parameters.AddWithValue("@CountryName", objCityBO.CountryName);
            sqlCmd.Parameters.AddWithValue("@StateId", objCityBO.StateId);
            sqlCmd.Parameters.AddWithValue("@StateName", objCityBO.StateName);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<CityBO> lst = new List<CityBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new CityBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        CountryName = dr["CountryName"].ToString(),
                        CountryId = Convert.ToInt32(dr["CountryId"].ToString()),
                        StateId = Convert.ToInt32(dr["StateId"].ToString()),
                        StateName = dr["StateName"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<CityBO> DeleteCityBO(CityBO objCityBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_delete_City";
            sqlCmd.Parameters.AddWithValue("@Id", objCityBO.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<CityBO> lst = new List<CityBO>();
         
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new CityBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<CityBO> LoadCityBOById(CityBO objCityBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_load_City_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", objCityBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<CityBO> lst = new List<CityBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new CityBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Status = Convert.ToInt32(dr["Status"].ToString()),
                        CountryName = dr["CountryName"].ToString(),
                        CountryId = Convert.ToInt32(dr["CountryId"].ToString()),
                        StateId = Convert.ToInt32(dr["StateId"].ToString()),
                        StateName = dr["StateName"].ToString(),
                    });
                }

            }
            return lst;
        }
        public DataTable LoadActiveCities()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_load_City";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            return dt;
        }
    }
}