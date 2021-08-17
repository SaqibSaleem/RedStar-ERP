using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using HrisBO;
using DBConnect.Models.DL.DataAccess;
using System.Data.SqlClient;
using System.Data;
using Dapper;
namespace HrisBL
{
    public class EmployeeLeaveApplicationBL
    {
        public DataSet LoadLeaveApplicationLookup()
        {
            DataSet ds = new DataSet();
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_att_load_employee_leave_lookup";
            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);
            objMSSQLDBHandler.Close();
            return ds;
        }

        public List<EmployeeLeaveApplicationBO> SaveEmployeeLeaveApplication(EmployeeLeaveApplicationBO objEmployeeLeaveApplicationBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_att_insert_employee_leave_application";

            sqlCmd.Parameters.AddWithValue("@LeaveTypeId", objEmployeeLeaveApplicationBO.LeaveTypeId);
            sqlCmd.Parameters.AddWithValue("@LeaveTypeCode", objEmployeeLeaveApplicationBO.LeaveTypeCode);
            sqlCmd.Parameters.AddWithValue("@LeaveTypeName", objEmployeeLeaveApplicationBO.LeaveTypeName);
            sqlCmd.Parameters.AddWithValue("@FromDate", objEmployeeLeaveApplicationBO.FromDate);
            sqlCmd.Parameters.AddWithValue("@ToDate", objEmployeeLeaveApplicationBO.ToDate);
            sqlCmd.Parameters.AddWithValue("@EmployeeId", objEmployeeLeaveApplicationBO.EmployeeId);
            sqlCmd.Parameters.AddWithValue("@EmployeeCode", objEmployeeLeaveApplicationBO.EmployeeCode);
            sqlCmd.Parameters.AddWithValue("@EmployeeName", objEmployeeLeaveApplicationBO.EmployeeName);
            sqlCmd.Parameters.AddWithValue("@LeaveStatus", objEmployeeLeaveApplicationBO.LeaveStatus);
            sqlCmd.Parameters.AddWithValue("@FirstSecondHalf", objEmployeeLeaveApplicationBO.FirstSecondHalf);
            sqlCmd.Parameters.AddWithValue("@Remarks", objEmployeeLeaveApplicationBO.Remarks);

            sqlCmd.Parameters.AddWithValue("@Status", objEmployeeLeaveApplicationBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", objEmployeeLeaveApplicationBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", objEmployeeLeaveApplicationBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@ModifedBy", objEmployeeLeaveApplicationBO.ModifedBy);
            sqlCmd.Parameters.AddWithValue("@ModifedDate", objEmployeeLeaveApplicationBO.ModifedDate);

            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<EmployeeLeaveApplicationBO> lst = new List<EmployeeLeaveApplicationBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new EmployeeLeaveApplicationBO
                    {
                        Id = Convert.ToInt64(dr["Id"].ToString()),
                        LeaveTypeId = Convert.ToInt32(dr["LeaveTypeId"].ToString()),
                        LeaveTypeCode = dr["LeaveTypeCode"].ToString(),
                        LeaveTypeName = dr["LeaveTypeName"].ToString(),
                        FromDate = Convert.ToDateTime(dr["FromDate"].ToString()),
                        ToDate = Convert.ToDateTime(dr["ToDate"].ToString()),
                        EmployeeId = Convert.ToInt32(dr["EmployeeId"].ToString()),
                        EmployeeCode = dr["EmployeeCode"].ToString(),
                        EmployeeName= dr["EmployeeName"].ToString(),
                        LeaveStatus = dr["LeaveStatus"].ToString(),
                        FirstSecondHalf = dr["FirstSecondHalf"].ToString(),
                        sStatus = dr["FirstSecondHalf"].ToString(),
                        CreatedDate = Convert.ToDateTime(dr["CreatedDate"].ToString()),
                        CreatedBy = Convert.ToInt32(dr["CreatedBy"].ToString()),
                        ModifedDate = Convert.ToDateTime(dr["ModifedDate"].ToString()),
                        ModifedBy = Convert.ToInt32(dr["ModifedBy"].ToString()),
                        Remarks = dr["Remarks"].ToString(),
                        TotalLeaves = Convert.ToDouble(dr["TotalLeaves"].ToString()),

                    });
                }

            }
            return lst;
        }
        public List<EmployeeLeaveApplicationBO> LoadEmployeeLeaveApplication()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_att_load_employee_leave_application";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<EmployeeLeaveApplicationBO> lst = new List<EmployeeLeaveApplicationBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new EmployeeLeaveApplicationBO
                    {
                        Id = Convert.ToInt64(dr["Id"].ToString()),
                        LeaveTypeId = Convert.ToInt32(dr["LeaveTypeId"].ToString()),
                        LeaveTypeCode = dr["LeaveTypeCode"].ToString(),
                        LeaveTypeName = dr["LeaveTypeName"].ToString(),
                        FromDate = Convert.ToDateTime(dr["FromDate"].ToString()),
                        ToDate = Convert.ToDateTime(dr["ToDate"].ToString()),
                        EmployeeId = Convert.ToInt32(dr["EmployeeId"].ToString()),
                        EmployeeCode = dr["EmployeeCode"].ToString(),
                        EmployeeName = dr["EmployeeName"].ToString(),
                        LeaveStatus = dr["LeaveStatus"].ToString(),
                        FirstSecondHalf = dr["FirstSecondHalf"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        CreatedDate = Convert.ToDateTime(dr["CreatedDate"].ToString()),
                        CreatedBy = Convert.ToInt32(dr["CreatedBy"].ToString()),
                        ModifedDate = Convert.ToDateTime(dr["ModifedDate"].ToString()),
                        ModifedBy = Convert.ToInt32(dr["ModifedBy"].ToString()),
                        Remarks = dr["Remarks"].ToString(),
                        TotalLeaves = Convert.ToDouble(dr["TotalLeaves"].ToString()),

                    });
                }

            }
            return lst;
        }
        public List<EmployeeLeaveApplicationBO> DeleteEmployeeLeaveApplication(EmployeeLeaveApplicationBO objEmployeeLeaveApplicationBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_att_employee_leave_application_delete";
            sqlCmd.Parameters.AddWithValue("@Id", objEmployeeLeaveApplicationBO.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<EmployeeLeaveApplicationBO> lst = new List<EmployeeLeaveApplicationBO>();

            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new EmployeeLeaveApplicationBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public DataSet LoadEmployeeLeaveApplicationById(EmployeeLeaveApplicationBO objEmployeeLeaveApplicationBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataSet ds = new DataSet();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_att_employee_leave_application_load_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", objEmployeeLeaveApplicationBO.Id);
            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);

            objMSSQLDBHandler.Close();
            return ds;
        }
        public List<EmployeeLeaveApplicationBO> UpdateEmployeeLeaveApplication(EmployeeLeaveApplicationBO objEmployeeLeaveApplicationBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_att_employee_leave_application_Update";
            sqlCmd.Parameters.AddWithValue("@Id", objEmployeeLeaveApplicationBO.Id);
            sqlCmd.Parameters.AddWithValue("@LeaveTypeId", objEmployeeLeaveApplicationBO.LeaveTypeId);
            sqlCmd.Parameters.AddWithValue("@LeaveTypeName", objEmployeeLeaveApplicationBO.LeaveTypeName);
            sqlCmd.Parameters.AddWithValue("@FromDate", objEmployeeLeaveApplicationBO.FromDate);
            sqlCmd.Parameters.AddWithValue("@ToDate", objEmployeeLeaveApplicationBO.ToDate);
            sqlCmd.Parameters.AddWithValue("@LeaveStatus", objEmployeeLeaveApplicationBO.LeaveStatus);
            sqlCmd.Parameters.AddWithValue("@FirstSecondHalf", objEmployeeLeaveApplicationBO.FirstSecondHalf);
            sqlCmd.Parameters.AddWithValue("@Remarks", objEmployeeLeaveApplicationBO.Remarks);
            sqlCmd.Parameters.AddWithValue("@Status", objEmployeeLeaveApplicationBO.Status);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", objEmployeeLeaveApplicationBO.ModifedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", objEmployeeLeaveApplicationBO.ModifedDate);

            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<EmployeeLeaveApplicationBO> lst = new List<EmployeeLeaveApplicationBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new EmployeeLeaveApplicationBO
                    {
                        Id = Convert.ToInt64(dr["Id"].ToString()),
                        LeaveTypeName = dr["LeaveTypeName"].ToString(),
                        FromDate = Convert.ToDateTime(dr["FromDate"].ToString()),
                        ToDate = Convert.ToDateTime(dr["ToDate"].ToString()),
                        EmployeeName = dr["EmployeeName"].ToString(),
                        LeaveStatus = dr["LeaveStatus"].ToString(),
                        FirstSecondHalf = dr["FirstSecondHalf"].ToString(),
                        sStatus = dr["FirstSecondHalf"].ToString(),
                        Remarks = dr["Remarks"].ToString(),
                        TotalLeaves = Convert.ToDouble(dr["TotalLeaves"].ToString()),

                    });
                }

            }
            return lst;
        }
    }
}