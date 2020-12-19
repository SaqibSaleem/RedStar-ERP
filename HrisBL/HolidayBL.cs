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
    public class HolidayBL
    {
        public List<HolidayBO> LoadHoliday()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_load_holiday";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<HolidayBO> lst = new List<HolidayBO>();
         
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new HolidayBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        StartDate = Convert.ToDateTime(dr["StartDate"].ToString()),
                        EndDate = Convert.ToDateTime(dr["EndDate"].ToString()),
                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<HolidayBO> SaveHoliday(HolidayBO pObjHolidayBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_att_insert_holiday";

            sqlCmd.Parameters.AddWithValue("@Code", pObjHolidayBO.Code);
            sqlCmd.Parameters.AddWithValue("@Name", pObjHolidayBO.Name);
            sqlCmd.Parameters.AddWithValue("@Description", pObjHolidayBO.Description);
            sqlCmd.Parameters.AddWithValue("@Status", pObjHolidayBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", pObjHolidayBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjHolidayBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", pObjHolidayBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", pObjHolidayBO.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@StartDate", pObjHolidayBO.StartDate);
            sqlCmd.Parameters.AddWithValue("@EndDate", pObjHolidayBO.EndDate);

            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<HolidayBO> lst = new List<HolidayBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new HolidayBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        StartDate = Convert.ToDateTime(dr["StartDate"].ToString()),
                        EndDate = Convert.ToDateTime(dr["EndDate"].ToString()),
                        
                    });
                }

            }
            return lst;
        }
        public List<HolidayBO> UpdateHoliday(HolidayBO pObjHolidayBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_att_Update_holiday";
            sqlCmd.Parameters.AddWithValue("@Id", pObjHolidayBO.Id);
            sqlCmd.Parameters.AddWithValue("@Code", pObjHolidayBO.Code);
            sqlCmd.Parameters.AddWithValue("@Name", pObjHolidayBO.Name);
            sqlCmd.Parameters.AddWithValue("@Description", pObjHolidayBO.Description);
            sqlCmd.Parameters.AddWithValue("@Status", pObjHolidayBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", pObjHolidayBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjHolidayBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", pObjHolidayBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", pObjHolidayBO.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@StartDate", pObjHolidayBO.StartDate);
            sqlCmd.Parameters.AddWithValue("@EndDate", pObjHolidayBO.EndDate);

            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<HolidayBO> lst = new List<HolidayBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new HolidayBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        StartDate = Convert.ToDateTime(dr["StartDate"].ToString()),
                        EndDate = Convert.ToDateTime(dr["EndDate"].ToString()),
                    });
                }

            }
            return lst;
        }
        public List<HolidayBO> DeleteHoliday(HolidayBO pObjHolidayBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_delete_holiday";
            sqlCmd.Parameters.AddWithValue("@Id", pObjHolidayBO.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<HolidayBO> lst = new List<HolidayBO>();
          
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new HolidayBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<HolidayBO> LoadHolidayById(HolidayBO objHolidayBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_att_load_holiday_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", objHolidayBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<HolidayBO> lst = new List<HolidayBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new HolidayBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),
                        Status =Convert.ToInt32( dr["Status"].ToString()),
                        StartDate = Convert.ToDateTime(dr["StartDate"].ToString()),
                        EndDate = Convert.ToDateTime(dr["EndDate"].ToString()),

                    });
                }

            }
            return lst;
        }

    }
}