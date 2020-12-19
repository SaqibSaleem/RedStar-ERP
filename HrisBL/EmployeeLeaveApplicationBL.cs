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
        public List<EmployeeLeaveApplicationBO> SaveEmployeeLeaveApplication(EmployeeLeaveApplicationBO pObjEmployeeLeaveApplicationBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_att_insert_employee_leave_application";

            sqlCmd.Parameters.AddWithValue("@LeaveTypeId", pObjEmployeeLeaveApplicationBO.LeaveTypeId);
            sqlCmd.Parameters.AddWithValue("@LeaveTypeCode", pObjEmployeeLeaveApplicationBO.LeaveTypeCode);
            sqlCmd.Parameters.AddWithValue("@LeaveTypeName", pObjEmployeeLeaveApplicationBO.LeaveTypeName);
            sqlCmd.Parameters.AddWithValue("@FromDate", pObjEmployeeLeaveApplicationBO.FromDate);
            sqlCmd.Parameters.AddWithValue("@ToDate", pObjEmployeeLeaveApplicationBO.ToDate);
            sqlCmd.Parameters.AddWithValue("@EmployeeId", pObjEmployeeLeaveApplicationBO.EmployeeId);
            sqlCmd.Parameters.AddWithValue("@EmployeeCode", pObjEmployeeLeaveApplicationBO.EmployeeCode);
            sqlCmd.Parameters.AddWithValue("@EmployeeName", pObjEmployeeLeaveApplicationBO.EmployeeName);
            sqlCmd.Parameters.AddWithValue("@LeaveStatus", pObjEmployeeLeaveApplicationBO.LeaveStatus);
            sqlCmd.Parameters.AddWithValue("@FirstSecondHalf", pObjEmployeeLeaveApplicationBO.FirstSecondHalf);
            sqlCmd.Parameters.AddWithValue("@Remarks", pObjEmployeeLeaveApplicationBO.Remarks);

            sqlCmd.Parameters.AddWithValue("@Status", pObjEmployeeLeaveApplicationBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", pObjEmployeeLeaveApplicationBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjEmployeeLeaveApplicationBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@ModifedBy", pObjEmployeeLeaveApplicationBO.ModifedBy);
            sqlCmd.Parameters.AddWithValue("@ModifedDate", pObjEmployeeLeaveApplicationBO.ModifedDate);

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
    }
}