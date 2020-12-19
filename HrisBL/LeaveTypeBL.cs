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
    public class LeaveTypeBL
    {
        public List<LeaveType> LoadLeaveType()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_att_load_leave_type";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<LeaveType> lst = new List<LeaveType>();
         
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new LeaveType
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),
                        SalDedShow = dr["SalDeduction"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<LeaveType> SaveLeaveType(LeaveType objCMSType)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_att_insert_leave_type";
            sqlCmd.Parameters.AddWithValue("@Code", objCMSType.Code);
            sqlCmd.Parameters.AddWithValue("@Name", objCMSType.Name);
            sqlCmd.Parameters.AddWithValue("@Description", objCMSType.Description);
            sqlCmd.Parameters.AddWithValue("@Status", objCMSType.Status);
            sqlCmd.Parameters.AddWithValue("@SalDeduction", objCMSType.SalDeduction);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", objCMSType.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", objCMSType.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", objCMSType.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", objCMSType.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<LeaveType> lst = new List<LeaveType>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new LeaveType
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),
                        SalDedShow = dr["SalDeduction"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        // Status = dr["Status"].ToString(),
                    });
                }
                
            }
            return lst;
        }
        public List<LeaveType> UpdateLeaveType(LeaveType objCMSType)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_att_update_leave_type";
            sqlCmd.Parameters.AddWithValue("@Id", objCMSType.Id);
            sqlCmd.Parameters.AddWithValue("@Code", objCMSType.Code);
            sqlCmd.Parameters.AddWithValue("@Name", objCMSType.Name);
            sqlCmd.Parameters.AddWithValue("@Description", objCMSType.Description);
            sqlCmd.Parameters.AddWithValue("@Status", objCMSType.Status);
            sqlCmd.Parameters.AddWithValue("@SalDeduction", objCMSType.SalDeduction);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", objCMSType.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", objCMSType.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", objCMSType.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", objCMSType.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<LeaveType> lst = new List<LeaveType>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new LeaveType
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),
                        SalDedShow = dr["SalDeduction"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<LeaveType> DeleteLeaveType(LeaveType objLeaveType)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_att_delete_leave_type";
            sqlCmd.Parameters.AddWithValue("@Id", objLeaveType.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<LeaveType> lst = new List<LeaveType>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new LeaveType
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<LeaveType> LoadLeaveTypeById(LeaveType objLeaveType)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_att_load_leave_type_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", objLeaveType.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<LeaveType> lst = new List<LeaveType>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new LeaveType
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),
                        Status = Convert.ToInt32(dr["Status"].ToString()),
                        SalDeduction= Convert.ToInt32(dr["SalDeduction"].ToString()),
                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
    }

}