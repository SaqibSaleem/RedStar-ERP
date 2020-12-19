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
    public class StateBL
    {
        public List<StateBO> LoadState()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_load_State";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<StateBO> lst = new List<StateBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new StateBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        CountryName = dr["CountryName"].ToString(),
                        CountryId = Convert.ToInt32(dr["CountryId"].ToString())
                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<StateBO> SaveState(StateBO objstateBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_insert_gen_setting_state";

            sqlCmd.Parameters.AddWithValue("@CountryID", objstateBO.CountryId);
            sqlCmd.Parameters.AddWithValue("@Code", objstateBO.Code);
            sqlCmd.Parameters.AddWithValue("@Name", objstateBO.Name);
            sqlCmd.Parameters.AddWithValue("@Status", objstateBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", objstateBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", objstateBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", objstateBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", objstateBO.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@CountryName", objstateBO.CountryName);

            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<StateBO> lst = new List<StateBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new StateBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        CountryName = dr["CountryName"].ToString(),
                        CountryId = Convert.ToInt32(dr["CountryId"].ToString())
                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<StateBO> UpdateStateBO(StateBO objStateBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_Update_gen_setting_state";
            sqlCmd.Parameters.AddWithValue("@Id", objStateBO.Id);
            sqlCmd.Parameters.AddWithValue("@Code", objStateBO.Code);
            sqlCmd.Parameters.AddWithValue("@Name", objStateBO.Name);
            sqlCmd.Parameters.AddWithValue("@Status", objStateBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", objStateBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", objStateBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", objStateBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", objStateBO.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@CountryID", objStateBO.CountryId);
            sqlCmd.Parameters.AddWithValue("@CountryName", objStateBO.CountryName);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<StateBO> lst = new List<StateBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new StateBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        CountryName = dr["CountryName"].ToString(),
                        CountryId = Convert.ToInt32(dr["CountryId"].ToString())
                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<StateBO> DeleteStateBO(StateBO objStateBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_delete_State";
            sqlCmd.Parameters.AddWithValue("@Id", objStateBO.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<StateBO> lst = new List<StateBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new StateBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<StateBO> LoadStateBOById(StateBO objStateBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_load_State_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", objStateBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<StateBO> lst = new List<StateBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new StateBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Status = Convert.ToInt32(dr["Status"].ToString()),
                        CountryName = dr["CountryName"].ToString(),
                        CountryId = Convert.ToInt32(dr["CountryId"].ToString())
                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public DataTable LoadActiveStates()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_load_State";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            return dt;
        }
    }
}