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
    public class EmployeeAttendanceBL
    {
        public SqlConnection con;
        //To Handle connection related activities      
        private void connection()
        {
            // string constr = ConfigurationManager.ConnectionStrings["SqlConn"].ToString();
            con = new SqlConnection(@"server=" + Common.strLocalDBHost + ";database=" + Common.strLocalDBName + ";uid=" + Common.strLocalDBUser + ";pwd=" + Common.strLocalDBPassword);
            // con = new SqlConnection(constr);

        }
        public DataSet LoadEmployeeAttendanceLookup()
        {
            DataSet ds = new DataSet();
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_att_load_employee_attendance_lookup";
            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);

            return ds;
        }
        public List<EmployeeAttendanceBO> LoadEmployeeWithJobHistiryAttShift(EmployeeAttendanceBO pObjEmployeeAttendanceBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_load_employee_by_factory_group_department_id_for_attendance";
            sqlCmd.Parameters.AddWithValue("@FactoryId", pObjEmployeeAttendanceBO.FactoryId);
            sqlCmd.Parameters.AddWithValue("@GroupId", pObjEmployeeAttendanceBO.GroupId);
            sqlCmd.Parameters.AddWithValue("@DepartmentId", pObjEmployeeAttendanceBO.DepartmentId);
            sqlCmd.Parameters.AddWithValue("@AttendanceDate", pObjEmployeeAttendanceBO.AttendanceDate);


            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<EmployeeAttendanceBO> lst = new List<EmployeeAttendanceBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new EmployeeAttendanceBO
                    {
                        EmployeeId = Convert.ToInt32(dr["EmployeeId"].ToString()),
                        ControlNo = dr["ControlNumber"].ToString(),
                        FullName = dr["FullName"].ToString(),
                        FactoryId = Convert.ToInt32(dr["FactoryId"].ToString()),
                        FactoryName = dr["FactoryName"].ToString(),
                        GroupId = Convert.ToInt32(dr["GroupId"].ToString()),
                        GroupName = dr["GradeName"].ToString(),
                        DepartmentId = Convert.ToInt32(dr["DepartmentId"].ToString()),
                        DepartmentName = dr["DepartmentName"].ToString(),
                        ShiftId = Convert.ToInt32(dr["ShiftId"].ToString()),
                        ShiftCode = dr["ShiftCode"].ToString(),
                        ShiftName = dr["ShiftName"].ToString(),
                        ShiftStartTime=Convert.ToDateTime(dr["StartTime"].ToString()),
                        ShiftEndTime = Convert.ToDateTime(dr["EndTime"].ToString()),
                        AttendanceDate = Convert.ToDateTime(dr["AttendanceDate"].ToString()),
                        CheckInTime = Convert.ToDateTime(dr["CheckIn"].ToString()),
                        CheckOutTime = Convert.ToDateTime(dr["CheckOutTime"].ToString()),
                        AttendanceStatus= dr["AttendanceStatus"].ToString()

                    });
                }

            }
            return lst;
        }
        public  int SaveEmployeeAttendance(EmployeeAttendanceBO pObjEmployeeAttendanceBO,DataTable pEmployeeAttendance)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_att_insert_employee_attendance";

            sqlCmd.Parameters.AddWithValue("@Status", pObjEmployeeAttendanceBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjEmployeeAttendanceBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", pObjEmployeeAttendanceBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", pObjEmployeeAttendanceBO.ModifedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", pObjEmployeeAttendanceBO.ModifedBy);
            sqlCmd.Parameters.AddWithValue("@type_employee_attendance", pEmployeeAttendance);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {
                return 1;


            }

            return 0;
        }
        public DataSet LoadSignleEmployeeAttendanceLookup()
        {
            DataSet ds = new DataSet();
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_att_load_single_employee_attendance_lookup";
            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);
            objMSSQLDBHandler.Close();
            return ds;
        }
        public int SaveSingleEmployeeAttendance(EmployeeAttendanceBO pObjEmployeeAttendanceBO,DataTable dtEmployeeAttendance)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_att_insert_single_employee_attendance";
            sqlCmd.Parameters.AddWithValue("@CreatedBy", pObjEmployeeAttendanceBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjEmployeeAttendanceBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", pObjEmployeeAttendanceBO.ModifedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", pObjEmployeeAttendanceBO.ModifedDate);

            sqlCmd.Parameters.AddWithValue("@type_insert_single_employee_attendance", dtEmployeeAttendance);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {
            }
                return 0;
        }
        public List<EmployeeAttendanceBO> CheckAttendanceByEmpIdDate(EmployeeAttendanceBO pObjEmployeeAttendanceBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_att_check_employee_attendance_by_date";
            sqlCmd.Parameters.AddWithValue("@YearNo", pObjEmployeeAttendanceBO.YearNo);
            sqlCmd.Parameters.AddWithValue("@MonthNo", pObjEmployeeAttendanceBO.MonthNo);
            sqlCmd.Parameters.AddWithValue("@EmployeeId", pObjEmployeeAttendanceBO.EmployeeId);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<EmployeeAttendanceBO> lst = new List<EmployeeAttendanceBO>();

            if (dt.Rows.Count > 0)
            {
                lst.Add(new EmployeeAttendanceBO
                {
                    Id =Convert.ToInt64(dt.Rows[0][0].ToString())
                });
            }

            return lst ;
        }
        public List<EmployeeAttendanceBO> LoadAttendanceByEmpIdDate(EmployeeAttendanceBO pObjEmployeeAttendanceBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_att_load_employee_attendance_by_employeeId_year_month";
            sqlCmd.Parameters.AddWithValue("@YearNo", pObjEmployeeAttendanceBO.YearNo);
            sqlCmd.Parameters.AddWithValue("@MonthNo", pObjEmployeeAttendanceBO.MonthNo);
            sqlCmd.Parameters.AddWithValue("@EmployeeId", pObjEmployeeAttendanceBO.EmployeeId);



            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<EmployeeAttendanceBO> lst = new List<EmployeeAttendanceBO>();

            if (dt.Rows.Count > 0)
            {
                foreach(DataRow dr in dt.Rows)
                { 
                lst.Add(new EmployeeAttendanceBO
                {
                    Id = Convert.ToInt64(dr["Id"].ToString()),
                    AttendanceDate=Convert.ToDateTime(dr["AttendanceDate"].ToString()),
                    CheckInTime = Convert.ToDateTime(dr["CheckIn"].ToString()),
                    CheckOutTime = Convert.ToDateTime(dr["CheckOut"].ToString()),
                    ShiftId = Convert.ToInt32(dr["ShiftId"].ToString()),
                    ShiftStartTime = Convert.ToDateTime(dr["StartTime"].ToString()),
                    ShiftEndTime = Convert.ToDateTime(dr["EndTime"].ToString()),
                    OverTime = Convert.ToInt32(dr["OverTime"].ToString()),
                    ShiftName= dr["ShiftName"].ToString()
                });
                }
            }

            return lst;
        }
        public int UpdateSingleEmployeeAttendance(EmployeeAttendanceBO pObjEmployeeAttendanceBO, DataTable dtEmployeeAttendance)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_att_update_single_employee_attendance";
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", pObjEmployeeAttendanceBO.ModifedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", pObjEmployeeAttendanceBO.ModifedDate);

            sqlCmd.Parameters.AddWithValue("@type_update_single_employee_attendance_new", dtEmployeeAttendance);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {
            }
            return 0;
        }
        public DataTable LoadEmployeeAttendanceByIds(EmployeeAttendanceBO pObjEmployeeAttendanceBO)
        {
          
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_rpt_attendance_by_date";
            sqlCmd.Parameters.AddWithValue("@FactoryId", pObjEmployeeAttendanceBO.FactoryId);
            sqlCmd.Parameters.AddWithValue("@GroupId", pObjEmployeeAttendanceBO.GroupId);
            sqlCmd.Parameters.AddWithValue("@DepartmentId", pObjEmployeeAttendanceBO.DepartmentId);
            sqlCmd.Parameters.AddWithValue("@AttendanceDate", pObjEmployeeAttendanceBO.AttendanceDate);
            sqlCmd.Parameters.AddWithValue("@Status", pObjEmployeeAttendanceBO.Status);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            return dt;
        }
        public DataTable LoadEmployeeAttendanceRegister(EmployeeAttendanceBO pObjEmployeeAttendanceBO)
        {

            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "RPT_Employee_Attendance_Register";
            sqlCmd.Parameters.AddWithValue("@YearNo", pObjEmployeeAttendanceBO.YearNo);
            sqlCmd.Parameters.AddWithValue("@MonthNo", pObjEmployeeAttendanceBO.MonthNo);
            sqlCmd.Parameters.AddWithValue("@FirsDate", pObjEmployeeAttendanceBO.AttendanceDate);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            return dt;
        }
        public DataTable LoadEmployeeAttendanceRegisterData(EmployeeAttendanceBO pObjEmployeeAttendanceBO)
        {

            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "RPT_Employee_Attendance_Register_Dates";
            sqlCmd.Parameters.AddWithValue("@YearNo", pObjEmployeeAttendanceBO.YearNo);
            sqlCmd.Parameters.AddWithValue("@MonthNo", pObjEmployeeAttendanceBO.MonthNo);
            sqlCmd.Parameters.AddWithValue("@FirsDate", pObjEmployeeAttendanceBO.AttendanceDate);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            return dt;
        }
        public DataSet TestReport()
        {
            DataSet ds = new DataSet();
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_rpt_attendance_by_date";
            sqlCmd.Parameters.AddWithValue("@FactoryId", 1);
            sqlCmd.Parameters.AddWithValue("@GroupId", 1);
            sqlCmd.Parameters.AddWithValue("@DepartmentId", 1);
            sqlCmd.Parameters.AddWithValue("@AttendanceDate", "2020-09-02");
            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);
            objMSSQLDBHandler.Close();
            return ds;
        }
        public int SaveMissingCheckInOut(EmployeeAttendanceBO pObjEmployeeAttendanceBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_att_missing_check_inout_by_employee_id";
            sqlCmd.Parameters.AddWithValue("@EmployeeId", pObjEmployeeAttendanceBO.EmployeeId);
            sqlCmd.Parameters.AddWithValue("@AttendanceDate", pObjEmployeeAttendanceBO.AttendanceDate);
            sqlCmd.Parameters.AddWithValue("@ShiftId", pObjEmployeeAttendanceBO.ShiftId);
            sqlCmd.Parameters.AddWithValue("@CheckInTime", pObjEmployeeAttendanceBO.CheckInTime);
            sqlCmd.Parameters.AddWithValue("@CheckOutTime", pObjEmployeeAttendanceBO.CheckOutTime);
            sqlCmd.Parameters.AddWithValue("@Status", pObjEmployeeAttendanceBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", pObjEmployeeAttendanceBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjEmployeeAttendanceBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", pObjEmployeeAttendanceBO.ModifedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", pObjEmployeeAttendanceBO.ModifedDate);
         dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {
                return 1;
            }
            return 0;
        }
        public int ProcessEmployeeAttendance(EmployeeAttendanceBO pObjEmployeeAttendanceBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_att_process_device_attendance";
            sqlCmd.Parameters.AddWithValue("@AttendanceDate", pObjEmployeeAttendanceBO.AttendanceDate);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", pObjEmployeeAttendanceBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjEmployeeAttendanceBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", pObjEmployeeAttendanceBO.ModifedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", pObjEmployeeAttendanceBO.ModifedDate);
            
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                return 1;

            }

            return 0;
        }
        public int ProcessEmployeeAttendanceByFactoryId(EmployeeAttendanceBO pObjEmployeeAttendanceBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_att_process_device_attendance_by_factory";
            sqlCmd.Parameters.AddWithValue("@AttendanceDate", pObjEmployeeAttendanceBO.AttendanceDate);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", pObjEmployeeAttendanceBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjEmployeeAttendanceBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", pObjEmployeeAttendanceBO.ModifedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", pObjEmployeeAttendanceBO.ModifedDate);
            sqlCmd.Parameters.AddWithValue("@pFactoryId", pObjEmployeeAttendanceBO.FactoryId);


            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                return 1;

            }

            return 0;
        }
        public List<EmployeeAttendanceBO> LoadProcessAttendanceByEmpIdDate(EmployeeAttendanceBO pObjEmployeeAttendanceBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_att_load_employee_process_attendance_by_employeeId_year_month";
            sqlCmd.Parameters.AddWithValue("@YearNo", pObjEmployeeAttendanceBO.YearNo);
            sqlCmd.Parameters.AddWithValue("@MonthNo", pObjEmployeeAttendanceBO.MonthNo);
            sqlCmd.Parameters.AddWithValue("@EmployeeId", pObjEmployeeAttendanceBO.EmployeeId);



            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<EmployeeAttendanceBO> lst = new List<EmployeeAttendanceBO>();

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new EmployeeAttendanceBO
                    {
                        Id = Convert.ToInt64(dr["Id"].ToString()),
                        AttendanceDate = Convert.ToDateTime(dr["AttendanceDate"].ToString()),
                        CheckInTime = Convert.ToDateTime(dr["CheckInTime"].ToString()),
                        CheckOutTime = Convert.ToDateTime(dr["CheckOutTime"].ToString()),
                        ShiftId = Convert.ToInt32(dr["ShiftId"].ToString()),
                        ShiftStartTime = Convert.ToDateTime(dr["ShiftStartTime"].ToString()),
                        ShiftEndTime = Convert.ToDateTime(dr["ShiftEndTime"].ToString()),
                        OverTime = Convert.ToInt32(dr["ApprovedOTHrs"].ToString()),
                        ShiftName = dr["ShiftName"].ToString(),
                        LateIn= Convert.ToInt32(dr["LateIn"].ToString()),
                        EarlyOut = Convert.ToInt32(dr["EarlyOut"].ToString()),
                        ExtraTime = Convert.ToInt32(dr["ExtraTime"].ToString()),
                        ApprovedId = Convert.ToInt32(dr["ApproveId"].ToString()),
                        AttendanceStatus= dr["AttendanceStatus"].ToString()
                    });
                }
            }

            return lst;
        }
        public List<EmployeeAttendanceBO> LoadProcessOverTimeByDate(EmployeeAttendanceBO pObjEmployeeAttendanceBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_att_load_employee_process_attendance_by_date";
            sqlCmd.Parameters.AddWithValue("@AttendanceDate", pObjEmployeeAttendanceBO.AttendanceDate);

            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<EmployeeAttendanceBO> lst = new List<EmployeeAttendanceBO>();

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new EmployeeAttendanceBO
                    {
                        Id = Convert.ToInt64(dr["Id"].ToString()),
                        AttendanceDate = Convert.ToDateTime(dr["AttendanceDate"].ToString()),
                        CheckInTime = Convert.ToDateTime(dr["CheckInTime"].ToString()),
                        CheckOutTime = Convert.ToDateTime(dr["CheckOutTime"].ToString()),
                        ShiftId = Convert.ToInt32(dr["ShiftId"].ToString()),
                        ShiftStartTime = Convert.ToDateTime(dr["ShiftStartTime"].ToString()),
                        ShiftEndTime = Convert.ToDateTime(dr["ShiftEndTime"].ToString()),
                        OverTime = Convert.ToInt32(dr["ApprovedOTHrs"].ToString()),
                        ShiftName = dr["ShiftName"].ToString(),
                        LateIn = Convert.ToInt32(dr["LateIn"].ToString()),
                        EarlyOut = Convert.ToInt32(dr["EarlyOut"].ToString()),
                        ExtraTime = Convert.ToInt32(dr["ExtraTime"].ToString()),
                        ApprovedId = Convert.ToInt32(dr["ApproveId"].ToString()),
                        AttendanceStatus = dr["AttendanceStatus"].ToString(),
                       ControlNo = dr["ControlNo"].ToString(),
                        FullName = dr["FullName"].ToString(),
                        FactoryName = dr["FactoryName"].ToString(),
                        DepartmentName= dr["DepartmentName"].ToString(),
                        HolidayOT = Convert.ToInt32(dr["HolidayOT"].ToString())
                    });
                }
            }

            return lst;
        }
        public int UpdateProcessAttendance(DataTable dtAttendanceUpdate)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_update_employee_process_attendance";
            sqlCmd.Parameters.AddWithValue("@type_employee_process_attendance", dtAttendanceUpdate);
            

            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                return 1;

            }

            return 0;
        }
        public int UpdateProcessAttendanceOverTime(DataTable dtAttendanceUpdate)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_update_employee_process_attendance_over_time";
            sqlCmd.Parameters.AddWithValue("@type_employee_process_attendance_overtime_update", dtAttendanceUpdate);


            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                return 1;

            }

            return 0;
        }
        public List<EmployeeAttendanceBO> LoadAttendanceDailySummary(EmployeeAttendanceBO pObjEmployeeAttendanceBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "Rpt_Daily_Attendance_Summary";
            sqlCmd.Parameters.AddWithValue("@AttendanceDate", pObjEmployeeAttendanceBO.AttendanceDate);
            
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<EmployeeAttendanceBO> lst = new List<EmployeeAttendanceBO>();

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new EmployeeAttendanceBO
                    {
                        TotalPresent = Convert.ToInt32(dr["PresentEmployee"].ToString()),
                        TotalAbsent = Convert.ToInt32(dr["AbsentEmployee"].ToString()),
                        LateIn = Convert.ToInt32(dr["LateComming"].ToString()),
                        EarlyOut = Convert.ToInt32(dr["EarlyOut"].ToString()),
                        LateSitting = Convert.ToInt32(dr["LateSitting"].ToString()),
                        OverTime = Convert.ToInt32(dr["OverTimeRequest"].ToString()),
                    });
                }
            }

            return lst;
        }
        public List<EmployeeAttendanceBO> LoadEmployeeAttendanceStatusByDate(EmployeeAttendanceBO pObjEmployeeAttendanceBO)
        {

            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_rpt_attendance_by_date";
            sqlCmd.Parameters.AddWithValue("@FactoryId", 0);
            sqlCmd.Parameters.AddWithValue("@GroupId", 0);
            sqlCmd.Parameters.AddWithValue("@DepartmentId", 0);
            sqlCmd.Parameters.AddWithValue("@AttendanceDate", pObjEmployeeAttendanceBO.AttendanceDate);
            sqlCmd.Parameters.AddWithValue("@Status", pObjEmployeeAttendanceBO.Status);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<EmployeeAttendanceBO> lst = new List<EmployeeAttendanceBO>();

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new EmployeeAttendanceBO
                    {
                        EmployeeId = Convert.ToInt32(dr["EmployeeId"].ToString()),
                        ControlNo= dr["ControlNo"].ToString(),
                        FullName = dr["FullName"].ToString(),
                        FactoryName = dr["FactoryName"].ToString(),
                        GroupName = dr["GroupName"].ToString(),
                        DepartmentName = dr["DepartmentName"].ToString(),
                        CheckInTime =Convert.ToDateTime( dr["CheckInTime"].ToString()),
                        CheckOutTime = Convert.ToDateTime(dr["CheckOutTime"].ToString()),
                     
                        LateIn = Convert.ToInt32(dr["LateIn"].ToString()),
                        EarlyOut = Convert.ToInt32(dr["EarlyOut"].ToString()),
                        ExtraTime = Convert.ToInt32(dr["ExtraTime"].ToString()),
                        ShiftName =dr["ShiftName"].ToString(),
                        ShiftStartTime = Convert.ToDateTime(dr["ShiftStartTime"].ToString()),
                        ShiftEndTime = Convert.ToDateTime(dr["ShiftEndTime"].ToString()),
                        AttendanceStatus= dr["AttendanceStatus"].ToString(),

                        ApprovedOT = Convert.ToInt32(dr["ApprovedOTHrs"].ToString()),
                        HolidayOT = Convert.ToInt32(dr["HolidayOT"].ToString()),
                        ApprovedId = Convert.ToInt32(dr["ApproveId"].ToString()),
                    });
                }
            }

            return lst;
        }
        public DataSet LoadEmployee()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataSet ds = new DataSet();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_payroll_load_employee_allowance_lookup_load";
            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);

            objMSSQLDBHandler.Close();
            return ds;
        }
        // 01-02-2021
        public DataTable AddEmployeeAttendance(AddEmployeeAttendenceBO pObjAddEmployeeAttendenceBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_att_insert_new_joing_employeee_attendance";

            sqlCmd.Parameters.AddWithValue("@ControlNo", pObjAddEmployeeAttendenceBO.ControlNo);
            sqlCmd.Parameters.AddWithValue("@StartDate", pObjAddEmployeeAttendenceBO.StartDate);
            sqlCmd.Parameters.AddWithValue("@EndDate", pObjAddEmployeeAttendenceBO.EndDate);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            return dt;
        }
        public List<AddEmployeeAttendenceBO> LoadEmployeeDetailLookup(AddEmployeeAttendenceBO pObjAddEmployeeAttendenceBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_load_employee_detail_lookup";
            sqlCmd.Parameters.AddWithValue("@Id", pObjAddEmployeeAttendenceBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<AddEmployeeAttendenceBO> lst = new List<AddEmployeeAttendenceBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new AddEmployeeAttendenceBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        EmployeeId = Convert.ToInt32(dr["Id"].ToString()),
                        ControlNo = dr["ControlNumber"].ToString(),
                        FullName = dr["FirstName"].ToString(),
                        FactoryName = dr["FactoryName"].ToString(),
                        GroupName = dr["GroupName"].ToString(),
                        DepartmentName = dr["DepartmentName"].ToString(),
                        DesignationName = dr["DesignationName"].ToString(),
                        EmployeeCategoryName = dr["EmployeeCategoryName"].ToString(),
                        ShiftId = Convert.ToInt32(dr["ShiftId"].ToString()),
                        ShiftName = dr["ShiftName"].ToString(),
                        ShiftCode = dr["ShiftCode"].ToString(),
                        ShiftStartTime = Convert.ToDateTime(dr["StartTime"].ToString()),
                        ShiftEndTime =Convert.ToDateTime(dr["EndTime"].ToString()),
                        //Status = Convert.ToInt32(dr["Status"].ToString()),

                    });
                }

            }
            return lst;
        }
        
        public DataSet LoadEmployeeInfo()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataSet ds = new DataSet();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_employee_load";
            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);

            objMSSQLDBHandler.Close();
            return ds;
        }
        public IEnumerable<AttendanceDashboardBO> GetAttendanceDashbard(DateTime pStartDate, DateTime pEndDate)
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                parameter.Add("@StartDate", pStartDate);
                parameter.Add("@EndDate", pEndDate);
                
               
                var objDetails = SqlMapper.QueryMultiple(con, "usp_hr_attendance_dashboard", parameter, commandType: CommandType.StoredProcedure);
                AttendanceDashboardBO ObjMaster = new AttendanceDashboardBO();
                ObjMaster.DAttendanceSummary = objDetails.Read<AttendanceSummary>().ToList();
                ObjMaster.DDepartmentPresent = objDetails.Read<DepartmentPresent>().ToList();
                ObjMaster.DDepartmentAbsent = objDetails.Read<DepartmentAbsent>().ToList();
                ObjMaster.DMonthWisePresentAbsent = objDetails.Read<MonthWisePresentAbsent>().ToList();

                List<AttendanceDashboardBO> CustomerObj = new List<AttendanceDashboardBO>();
                //Add list of records into MasterDetails list  
                CustomerObj.Add(ObjMaster);
                con.Close();
                return CustomerObj;
            }
            catch (Exception)
            {
                con.Close();
                throw;
            }
        }
        public List<EmployeeAttendanceBO> GetAttendanceDashbardList(DateTime pStartDate, DateTime pEndDate,string sKeyword)
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                parameter.Add("@StartDate", pStartDate);
                parameter.Add("@EndDate", pEndDate);
                parameter.Add("@Keyword", sKeyword);

                IList<EmployeeAttendanceBO> attendanceDashboardBOs = SqlMapper.Query<EmployeeAttendanceBO>(
                                 con, "usp_hr_attendance_dashboard_list", parameter, commandType: CommandType.StoredProcedure).ToList();
                con.Close();
                return attendanceDashboardBOs.ToList();

              
            }
            catch (Exception)
            {
                con.Close();
                throw;
            }
        }
        public List<EmployeeLeaveReportBO> EmployeeLeaveReport(EmployeeLeaveReportBO objEmployeeLeaveReportBO)
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                parameter.Add("@YearNo", objEmployeeLeaveReportBO.YearNo);

                IList<EmployeeLeaveReportBO> List = SqlMapper.Query<EmployeeLeaveReportBO>(
                                 con, "usp_hr_employee_leave_status", parameter, commandType: CommandType.StoredProcedure).ToList();
                con.Close();
                return List.ToList();


            }
            catch (Exception)
            {
                con.Close();
                throw;
            }
        }
    }
}