using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using DBConnect.Models.DL.DataAccess;
using GeneralSettingBO;
using System.Data;
namespace GeneralSettingBL
{
    public class CountryBL
    {
        public List<CountryBO> LoadCountry()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_gen_setting_load_country";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<CountryBO> lst = new List<CountryBO>();
         
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new CountryBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        sStatus = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<CountryBO> SaveCountry(CountryBO pObjCountryBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_gen_setting_insert_country";
            sqlCmd.Parameters.AddWithValue("@Code", pObjCountryBO.Code);
            sqlCmd.Parameters.AddWithValue("@Name", pObjCountryBO.Name);
            sqlCmd.Parameters.AddWithValue("@Status", pObjCountryBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", pObjCountryBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjCountryBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", pObjCountryBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", pObjCountryBO.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<CountryBO> lst = new List<CountryBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new CountryBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        sStatus = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<CountryBO> UpdateCountry(CountryBO pObjCountryBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_gen_setting_update_country";
            sqlCmd.Parameters.AddWithValue("@Id", pObjCountryBO.Id);
            sqlCmd.Parameters.AddWithValue("@Code", pObjCountryBO.Code);
            sqlCmd.Parameters.AddWithValue("@Name", pObjCountryBO.Name);
            sqlCmd.Parameters.AddWithValue("@Status", pObjCountryBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", pObjCountryBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjCountryBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", pObjCountryBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", pObjCountryBO.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<CountryBO> lst = new List<CountryBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new CountryBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),

                        sStatus = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<CountryBO> DeleteCountry(CountryBO pObjCountryBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_gen_setting_delete_country";
            sqlCmd.Parameters.AddWithValue("@Id", pObjCountryBO.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<CountryBO> lst = new List<CountryBO>();
       
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new CountryBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                    });
                }

            }
            return lst;
        }
        public List<CountryBO> LoadCountryById(CountryBO pObjCountryBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_gen_settring_country_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", pObjCountryBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<CountryBO> lst = new List<CountryBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new CountryBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Status = Convert.ToInt32(dr["Status"].ToString()),

                    });
                }

            }
            return lst;
        }
        public DataTable LoadActiveCountries()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_gen_setting_load_country";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            return dt;
        }

    }
}