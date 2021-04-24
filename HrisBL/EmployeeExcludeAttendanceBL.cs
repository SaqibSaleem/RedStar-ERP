using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using DBConnect.Models.DL.DataAccess;
using System.Data.SqlClient;
using System.Data;
using HrisBO;
using Dapper;

namespace HrisBL
{
    public class EmployeeExcludeAttendanceBL
    {
        public SqlConnection con;
        //To Handle connection related activities      
        private void connection()
        {
            // string constr = ConfigurationManager.ConnectionStrings["SqlConn"].ToString();
            con = new SqlConnection(@"server=" + Common.strLocalDBHost + ";database=" + Common.strLocalDBName + ";uid=" + Common.strLocalDBUser + ";pwd=" + Common.strLocalDBPassword);
            // con = new SqlConnection(constr);

        }
        static string strConnectionString = @"server=" + Common.strLocalDBHost + ";database=" + Common.strLocalDBName + ";uid=" + Common.strLocalDBUser + ";pwd=" + Common.strLocalDBPassword;
        public List<EmployeeExcludeAttendanceBO> SaveEmployeeExcludeAttendance(EmployeeExcludeAttendanceBO pObjEmployeeExcludeAttendanceBO)
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                parameter.Add("@EmployeeId", pObjEmployeeExcludeAttendanceBO.EmployeeId);
                parameter.Add("@ControlNo", pObjEmployeeExcludeAttendanceBO.ControlNo);
                parameter.Add("@Status", pObjEmployeeExcludeAttendanceBO.Status);
                parameter.Add("@CreatedDate", pObjEmployeeExcludeAttendanceBO.CreatedDate);
                parameter.Add("@CreatedBy", pObjEmployeeExcludeAttendanceBO.CreatedBy);
                parameter.Add("@RptStatus", 1);
                //DataTable dt=       co( "usp_hr_load_Zone");

                IList<EmployeeExcludeAttendanceBO> List = con.Query<EmployeeExcludeAttendanceBO>("usp_Employee_exclude_attendance_insert", parameter, commandType: CommandType.StoredProcedure).ToList();


                //IList<SecZoneBO> EmpList = SqlMapper.Query<SecZoneBO>(
                //                   con, "usp_hr_load_Zone_by_Id", parameter).ToList();
                con.Close();
                return List.ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        
        public List<EmployeeExcludeAttendanceBO> GetAllEmployeeExcludeAttendance()
        {
            try
            {
                connection();
                con.Open();
                //DataTable dt=       co( "usp_hr_load_Zone");
                IList<EmployeeExcludeAttendanceBO> List = SqlMapper.Query<EmployeeExcludeAttendanceBO>(
                                  con, "usp_Employee_exclude_attendance_load").ToList();
                con.Close();
                return List.ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
       
        
        public List<EmployeeBO> GetEmployeeExcludeAttendanceLookup()
        {
            try
            {
                connection();
                con.Open();
                //DataTable dt=       co( "usp_hr_load_Zone");
                IList<EmployeeBO> List = SqlMapper.Query<EmployeeBO>(
                                  con, "usp_Employee_exclude_attendance_lookUp_load").ToList();
                con.Close();
                return List.ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public List<EmployeeBO> GetEmployeeExcludeAttendanceLookupbyId(EmployeeBO objEmployeeBO)
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                parameter.Add("@Id", objEmployeeBO.Id);
                //DataTable dt=       co( "usp_hr_load_Zone");

                IList<EmployeeBO> List = con.Query<EmployeeBO>("usp_Employee_exclude_attendance_lookUp_load_by_id", parameter, commandType: CommandType.StoredProcedure).ToList();


                //IList<SecZoneBO> EmpList = SqlMapper.Query<SecZoneBO>(
                //                   con, "usp_hr_load_Zone_by_Id", parameter).ToList();
                con.Close();
                return List.ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}