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
    public class ShiftBL
    {
        public List<Shift> LoadShift()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_att_load_shift";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<Shift> lst = new List<Shift>();
          
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new Shift
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),
                        StartTime = Convert.ToDateTime(dr["StartTime"].ToString()),//.ToUniversalTime(),
                        EndTime = Convert.ToDateTime(dr["EndTime"].ToString()),//.ToUniversalTime(),
                        sStatus = dr["Status"].ToString(),
                        sTwentyFourHour = dr["TwentyFourHour"].ToString(),
                          CodeGen = dr["CodeGen"].ToString(),
                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<Shift> SaveShift(Shift objShift)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_att_insert_shift";
            sqlCmd.Parameters.AddWithValue("@Code", objShift.Code);
            sqlCmd.Parameters.AddWithValue("@Name", objShift.Name);
            sqlCmd.Parameters.AddWithValue("@Description", objShift.Description);
            sqlCmd.Parameters.AddWithValue("@Status", objShift.Status);
            sqlCmd.Parameters.AddWithValue("@StartTime", objShift.StartTime);
            sqlCmd.Parameters.AddWithValue("@EndTime", objShift.EndTime);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", objShift.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", objShift.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", objShift.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", objShift.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            sqlCmd.Parameters.AddWithValue("@TwentyFourHour", objShift.TwentyFourHour);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<Shift> lst = new List<Shift>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new Shift
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),
                        StartTime=Convert.ToDateTime(dr["StartTime"].ToString()),
                        EndTime = Convert.ToDateTime(dr["EndTime"].ToString()),
                        sStatus = dr["Status"].ToString(),
                        sTwentyFourHour = dr["TwentyFourHour"].ToString(),
                        CodeGen = dr["CodeGen"].ToString(),
                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<Shift> UpdateShift(Shift objShift)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_att_update_shift";
            sqlCmd.Parameters.AddWithValue("@Id", objShift.Id);
            sqlCmd.Parameters.AddWithValue("@Code", objShift.Code);
            sqlCmd.Parameters.AddWithValue("@Name", objShift.Name);
            sqlCmd.Parameters.AddWithValue("@Description", objShift.Description);
            sqlCmd.Parameters.AddWithValue("@Status", objShift.Status);
            sqlCmd.Parameters.AddWithValue("@StartTime", objShift.StartTime);
            sqlCmd.Parameters.AddWithValue("@EndTime", objShift.EndTime);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", objShift.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", objShift.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", objShift.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", objShift.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            sqlCmd.Parameters.AddWithValue("@TwentyFourHour", objShift.TwentyFourHour);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<Shift> lst = new List<Shift>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new Shift
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),
                        StartTime = Convert.ToDateTime(dr["StartTime"].ToString()),
                        EndTime = Convert.ToDateTime(dr["EndTime"].ToString()),
                        sStatus = dr["Status"].ToString(),

                        sTwentyFourHour = dr["TwentyFourHour"].ToString(),
                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<Shift> DeleteShift(Shift objShift)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_att_delete_shift";
            sqlCmd.Parameters.AddWithValue("@Id", objShift.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<Shift> lst = new List<Shift>();
        
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new Shift
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<Shift> LoadShiftById(Shift objShift)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_att_load_shift_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", objShift.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<Shift> lst = new List<Shift>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new Shift
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),
                        Status = Convert.ToInt32(dr["Status"].ToString()),
                        StartTime = Convert.ToDateTime(dr["StartTime"].ToString()),
                        EndTime = Convert.ToDateTime(dr["EndTime"].ToString()),

                        sTwentyFourHour = dr["TwentyFourHour"].ToString(),
                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }

    }
}