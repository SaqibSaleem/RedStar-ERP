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
    public class EmployeeShortLeaveBL
    {
        public List<EmployeeShortLeaveBO> SaveEmployeeShortLeaveApplication(EmployeeShortLeaveBO pObjEmployeeShortLeaveBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_att_insert_employee_short_leave_application";

            sqlCmd.Parameters.AddWithValue("@EmployeeId", pObjEmployeeShortLeaveBO.EmployeeIdId);
            sqlCmd.Parameters.AddWithValue("@LeaveDate", pObjEmployeeShortLeaveBO.ShortLeaveDate);
            sqlCmd.Parameters.AddWithValue("@StartTime", pObjEmployeeShortLeaveBO.ShortLeaveStartTime);
            sqlCmd.Parameters.AddWithValue("@EndTime", pObjEmployeeShortLeaveBO.ShorLeaveEndTime);
            sqlCmd.Parameters.AddWithValue("@ShortLeaveStatus", pObjEmployeeShortLeaveBO.ShortLeaveStatus);
            sqlCmd.Parameters.AddWithValue("@Remarks", pObjEmployeeShortLeaveBO.Remarks);
            sqlCmd.Parameters.AddWithValue("@Status", pObjEmployeeShortLeaveBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjEmployeeShortLeaveBO.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", pObjEmployeeShortLeaveBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@ModifedBy", pObjEmployeeShortLeaveBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifedDate", pObjEmployeeShortLeaveBO.ModifiedDate);

            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<EmployeeShortLeaveBO> lst = new List<EmployeeShortLeaveBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new EmployeeShortLeaveBO
                    {
                        Id = Convert.ToInt64(dr["Id"].ToString()),
                        EmployeeIdId = Convert.ToInt32(dr["EmployeeId"].ToString()),
                        ShortLeaveDate =Convert.ToDateTime(dr["ShortLeaveDate"].ToString()),
                       
                        ShortLeaveStartTime = Convert.ToDateTime(dr["ShortLeaveStartTime"].ToString()),
                        ShorLeaveEndTime = Convert.ToDateTime(dr["ShorLeaveEndTime"].ToString()),
                        ShortLeaveStatus = dr["ShortLeaveStatus"].ToString(),
                        Status = Convert.ToInt32(dr["Status"].ToString()),
                        CreatedDate = Convert.ToDateTime(dr["CreatedDate"].ToString()),
                        CreatedBy = Convert.ToInt32(dr["CreatedBy"].ToString()),
                        ModifiedDate = Convert.ToDateTime(dr["ModifiedDate"].ToString()),
                        ModifiedBy = Convert.ToInt32(dr["ModifiedBy"].ToString()),
                        Remarks = dr["Remarks"].ToString(),
                        ControlNumber = dr["ControlNumber"].ToString(),
                        FullName = dr["FullName"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<EmployeeShortLeaveBO> LoadEmployeeShortLeaveApplication()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_att_load_employee_short_leave_application";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<EmployeeShortLeaveBO> lst = new List<EmployeeShortLeaveBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new EmployeeShortLeaveBO
                    {
                        Id = Convert.ToInt64(dr["Id"].ToString()),
                        EmployeeIdId = Convert.ToInt32(dr["EmployeeId"].ToString()),
                        ShortLeaveDate = Convert.ToDateTime(dr["ShortLeaveDate"].ToString()),

                        ShortLeaveStartTime = Convert.ToDateTime(dr["ShortLeaveStartTime"].ToString()),
                        ShorLeaveEndTime = Convert.ToDateTime(dr["ShorLeaveEndTime"].ToString()),
                        ShortLeaveStatus = dr["ShortLeaveStatus"].ToString(),
                        Status = Convert.ToInt32(dr["Status"].ToString()),
                        CreatedDate = Convert.ToDateTime(dr["CreatedDate"].ToString()),
                        CreatedBy = Convert.ToInt32(dr["CreatedBy"].ToString()),
                        ModifiedDate = Convert.ToDateTime(dr["ModifiedDate"].ToString()),
                        ModifiedBy = Convert.ToInt32(dr["ModifiedBy"].ToString()),
                        Remarks = dr["Remarks"].ToString(),
                        ControlNumber= dr["ControlNumber"].ToString(),
                        FullName = dr["FullName"].ToString(),
                    });
                }

            }
            return lst;
        }

    }
}