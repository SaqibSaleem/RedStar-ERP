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
    public class EmployeeBL
    {

        public int SaveEmployee(EmployeeBO pObjEmployeeBO, EmployeeJobInformationBO pObjEmployeeJobInformationBO, EmployeeBankBO pObjEmployeeBankBO, DataTable dtEmployeeAllowance, DataTable dtEmployeeDeduction, DataTable dtEpmloyeeLeave,DataTable dtSkills, DataTable dtEmployeeFamily, DataTable dtEmployeeReference, DataTable dtEmployeeEducation)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_insert_employee";

            sqlCmd.Parameters.AddWithValue("@FirstName", pObjEmployeeBO.FirstName);
            sqlCmd.Parameters.AddWithValue("@SecondName", pObjEmployeeBO.SecondName);
            sqlCmd.Parameters.AddWithValue("@BloodGroup", pObjEmployeeBO.BloodGroup);
            sqlCmd.Parameters.AddWithValue("@FamilyName", pObjEmployeeBO.FamilyName);
            sqlCmd.Parameters.AddWithValue("@NextOfKin", pObjEmployeeBO.NextOfKin);
            sqlCmd.Parameters.AddWithValue("@NextOfKinId", pObjEmployeeBO.NextOfKinId);
            sqlCmd.Parameters.AddWithValue("@KinName", pObjEmployeeBO.KinName);
            sqlCmd.Parameters.AddWithValue("@SecutityCardNo", pObjEmployeeBO.SecutityCardNo);
            sqlCmd.Parameters.AddWithValue("@EmergencyPhone", pObjEmployeeBO.EmergencyPhone);
            sqlCmd.Parameters.AddWithValue("@AttendanceMachineNo", pObjEmployeeBO.AttendanceMachineNumber);
            sqlCmd.Parameters.AddWithValue("@Picture", pObjEmployeeBO.Picture);
            
            sqlCmd.Parameters.AddWithValue("@ControlNumber", pObjEmployeeBO.ControlNumber);
            sqlCmd.Parameters.AddWithValue("@PFNumber", pObjEmployeeBO.PFNumber);
            sqlCmd.Parameters.AddWithValue("@Address", pObjEmployeeBO.Address);
            sqlCmd.Parameters.AddWithValue("@DateOfJoining", pObjEmployeeBO.DateOfJoining);
            sqlCmd.Parameters.AddWithValue("@DateOfBirth", pObjEmployeeBO.DateOfBirth);
            sqlCmd.Parameters.AddWithValue("@AddressOfNative", pObjEmployeeBO.AddressOfNative);
            sqlCmd.Parameters.AddWithValue("@NationalityId", pObjEmployeeBO.NationalityId);
            sqlCmd.Parameters.AddWithValue("@NationalityName", pObjEmployeeBO.NationalityName);
            sqlCmd.Parameters.AddWithValue("@FullName", pObjEmployeeBO.FullName);
            sqlCmd.Parameters.AddWithValue("@FatherName", pObjEmployeeBO.FatherName);

            sqlCmd.Parameters.AddWithValue("@ReligionId", pObjEmployeeBO.ReligionId);
            sqlCmd.Parameters.AddWithValue("@ReligionName", pObjEmployeeBO.ReligionName);

            sqlCmd.Parameters.AddWithValue("@MartialStatus", pObjEmployeeBO.MartialStatus);
            sqlCmd.Parameters.AddWithValue("@EOBIPESSINo", pObjEmployeeBO.EOBIPESSINo);
            sqlCmd.Parameters.AddWithValue("@CNic", pObjEmployeeBO.CNic);
            sqlCmd.Parameters.AddWithValue("@MobileNumber", pObjEmployeeBO.MobileNumber);
            sqlCmd.Parameters.AddWithValue("@PhoneNumber", pObjEmployeeBO.PhoneNumber);
            sqlCmd.Parameters.AddWithValue("@EmailAddress", pObjEmployeeBO.EmailAddress);
            sqlCmd.Parameters.AddWithValue("@JobStatus", pObjEmployeeBO.JobStatus);
            sqlCmd.Parameters.AddWithValue("@Status", pObjEmployeeBO.Status);

            sqlCmd.Parameters.AddWithValue("@CreatedBy", pObjEmployeeBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjEmployeeBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", pObjEmployeeBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", pObjEmployeeBO.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@isNTN", pObjEmployeeBO.isNTN);
            sqlCmd.Parameters.AddWithValue("@isEOBI", pObjEmployeeBO.isEOBI);
            sqlCmd.Parameters.AddWithValue("@isSSN", pObjEmployeeBO.isSSN);
            sqlCmd.Parameters.AddWithValue("@isPF", pObjEmployeeBO.isSSN);
            sqlCmd.Parameters.AddWithValue("@RptStatus", pObjEmployeeBO.isSSN);
            sqlCmd.Parameters.AddWithValue("@AdonisNumber", pObjEmployeeBO.AccNumber);
            sqlCmd.Parameters.AddWithValue("@NTNNumber", pObjEmployeeBO.NTNNumber);
            sqlCmd.Parameters.AddWithValue("@SSNNumber", pObjEmployeeBO.SSNNumber);

            sqlCmd.Parameters.AddWithValue("@FactoryId", pObjEmployeeJobInformationBO.FactoryId);
            sqlCmd.Parameters.AddWithValue("@FactoryName", pObjEmployeeJobInformationBO.FactoryName);
            sqlCmd.Parameters.AddWithValue("@GroupId", pObjEmployeeJobInformationBO.GroupId);
            sqlCmd.Parameters.AddWithValue("@GroupName", pObjEmployeeJobInformationBO.GroupName);
            sqlCmd.Parameters.AddWithValue("@DepartmentId", pObjEmployeeJobInformationBO.DepartmentId);
            sqlCmd.Parameters.AddWithValue("@DepartmentName", pObjEmployeeJobInformationBO.DepartmentName);
            sqlCmd.Parameters.AddWithValue("@DesignationId", pObjEmployeeJobInformationBO.DesignationId);
            sqlCmd.Parameters.AddWithValue("@DesignationName", pObjEmployeeJobInformationBO.DesignationName);
            sqlCmd.Parameters.AddWithValue("@GradeId", pObjEmployeeJobInformationBO.GradeId);
            sqlCmd.Parameters.AddWithValue("@GradeName", pObjEmployeeJobInformationBO.GradeName);
            sqlCmd.Parameters.AddWithValue("@EmployeeCategoryId", pObjEmployeeJobInformationBO.EmployeeCategoryId);
            sqlCmd.Parameters.AddWithValue("@EmployeeCategoryName", pObjEmployeeJobInformationBO.EmployeeCategoryName);
            sqlCmd.Parameters.AddWithValue("@SalaryPayMethodId", pObjEmployeeJobInformationBO.SalaryPayMethodId);
            sqlCmd.Parameters.AddWithValue("@SalaryPayMethodCode", pObjEmployeeJobInformationBO.SalaryPayMethodCode);


            sqlCmd.Parameters.AddWithValue("@BankName", pObjEmployeeBankBO.BankName);
            sqlCmd.Parameters.AddWithValue("@BranchName", pObjEmployeeBankBO.BranchName);
            sqlCmd.Parameters.AddWithValue("@BranchCode", pObjEmployeeBankBO.BranchCode);
            sqlCmd.Parameters.AddWithValue("@AccountTitle", pObjEmployeeBankBO.AccountTitle);
            sqlCmd.Parameters.AddWithValue("@AccountNumber", pObjEmployeeBankBO.AccountNumber);
            sqlCmd.Parameters.AddWithValue("@type_employee_allowance", dtEmployeeAllowance);
            sqlCmd.Parameters.AddWithValue("@type_employee_deduction", dtEmployeeDeduction);
            sqlCmd.Parameters.AddWithValue("@type_employee_leave_entitlement", dtEpmloyeeLeave);
            sqlCmd.Parameters.AddWithValue("@isHoliday", pObjEmployeeBO.isHoliday);
            sqlCmd.Parameters.AddWithValue("@isOverTime", pObjEmployeeBO.isOverTime);
            sqlCmd.Parameters.AddWithValue("@type_employee_skills", dtSkills);
            sqlCmd.Parameters.AddWithValue("@type_employee_education", dtEmployeeEducation);
            sqlCmd.Parameters.AddWithValue("@type_employee_reference", dtEmployeeReference);
            sqlCmd.Parameters.AddWithValue("@type_employee_family", dtEmployeeFamily);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {
                if (dt.Rows[0]["RecordId"].ToString() == "1")
                {
                    return 1;
                }
            }
            return 0;
        }

        public int UpdateEmployee(EmployeeBO pObjEmployeeBO, EmployeeJobInformationBO pObjEmployeeJobInformationBO, EmployeeBankBO pObjEmployeeBankBO, DataTable dtEmployeeAllowance, DataTable dtEmployeeDeduction, DataTable dtEpmloyeeLeave,DataTable dtEmpEducation,DataTable dtEmpFamily,DataTable dtEmployeeReference)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_update_employee";
            sqlCmd.Parameters.AddWithValue("@EmployeeId", pObjEmployeeBO.Id);

            sqlCmd.Parameters.AddWithValue("@FirstName", pObjEmployeeBO.FirstName);
            sqlCmd.Parameters.AddWithValue("@SecondName", pObjEmployeeBO.SecondName);
            sqlCmd.Parameters.AddWithValue("@ControlNumber", pObjEmployeeBO.ControlNumber);
            sqlCmd.Parameters.AddWithValue("@PFNumber", pObjEmployeeBO.PFNumber);
            sqlCmd.Parameters.AddWithValue("@Address", pObjEmployeeBO.Address);
            sqlCmd.Parameters.AddWithValue("@DateOfJoining", pObjEmployeeBO.DateOfJoining);
            sqlCmd.Parameters.AddWithValue("@DateOfBirth", pObjEmployeeBO.DateOfBirth);


            sqlCmd.Parameters.AddWithValue("@AddressOfNative", pObjEmployeeBO.AddressOfNative);
            sqlCmd.Parameters.AddWithValue("@NationalityId", pObjEmployeeBO.NationalityId);
            sqlCmd.Parameters.AddWithValue("@NationalityName", pObjEmployeeBO.NationalityName);
            sqlCmd.Parameters.AddWithValue("@ReligionId", pObjEmployeeBO.ReligionId);
            sqlCmd.Parameters.AddWithValue("@ReligionName", pObjEmployeeBO.ReligionName);

            sqlCmd.Parameters.AddWithValue("@MartialStatus", pObjEmployeeBO.MartialStatus);
            sqlCmd.Parameters.AddWithValue("@EOBIPESSINo", pObjEmployeeBO.EOBIPESSINo);

            sqlCmd.Parameters.AddWithValue("@CNic", pObjEmployeeBO.CNic);
            sqlCmd.Parameters.AddWithValue("@MobileNumber", pObjEmployeeBO.MobileNumber);

            sqlCmd.Parameters.AddWithValue("@PhoneNumber", pObjEmployeeBO.PhoneNumber);
            sqlCmd.Parameters.AddWithValue("@EmailAddress", pObjEmployeeBO.EmailAddress);
            sqlCmd.Parameters.AddWithValue("@JobStatus", pObjEmployeeBO.JobStatus);
            sqlCmd.Parameters.AddWithValue("@Status", pObjEmployeeBO.Status);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", pObjEmployeeBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", pObjEmployeeBO.ModifiedDate);

            sqlCmd.Parameters.AddWithValue("@isNTN", pObjEmployeeBO.isNTN);
            sqlCmd.Parameters.AddWithValue("@isEOBI", pObjEmployeeBO.isEOBI);
            sqlCmd.Parameters.AddWithValue("@isSSN", pObjEmployeeBO.isSSN);
            sqlCmd.Parameters.AddWithValue("@isPF", pObjEmployeeBO.isPF);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            sqlCmd.Parameters.AddWithValue("@AdonisNumber", pObjEmployeeBO.AccNumber);
            sqlCmd.Parameters.AddWithValue("@NTNNumber", pObjEmployeeBO.NTNNumber);
            sqlCmd.Parameters.AddWithValue("@SSNNumber", pObjEmployeeBO.SSNNumber);
            sqlCmd.Parameters.AddWithValue("@FactoryId", pObjEmployeeJobInformationBO.FactoryId);
            sqlCmd.Parameters.AddWithValue("@FactoryName", pObjEmployeeJobInformationBO.FactoryName);
            sqlCmd.Parameters.AddWithValue("@GroupId", pObjEmployeeJobInformationBO.GroupId);
            sqlCmd.Parameters.AddWithValue("@GroupName", pObjEmployeeJobInformationBO.GroupName);
            sqlCmd.Parameters.AddWithValue("@DepartmentId", pObjEmployeeJobInformationBO.DepartmentId);
            sqlCmd.Parameters.AddWithValue("@DepartmentName", pObjEmployeeJobInformationBO.DepartmentName);
            sqlCmd.Parameters.AddWithValue("@DesignationId", pObjEmployeeJobInformationBO.DesignationId);
            sqlCmd.Parameters.AddWithValue("@DesignationName", pObjEmployeeJobInformationBO.DesignationName);
            sqlCmd.Parameters.AddWithValue("@GradeId", pObjEmployeeJobInformationBO.GradeId);
            sqlCmd.Parameters.AddWithValue("@GradeName", pObjEmployeeJobInformationBO.GradeName);
            sqlCmd.Parameters.AddWithValue("@EmployeeCategoryId", pObjEmployeeJobInformationBO.EmployeeCategoryId);
            sqlCmd.Parameters.AddWithValue("@EmployeeCategoryName", pObjEmployeeJobInformationBO.EmployeeCategoryName);

          

            sqlCmd.Parameters.AddWithValue("@BankName", pObjEmployeeBankBO.BankName);
            sqlCmd.Parameters.AddWithValue("@BranchName", pObjEmployeeBankBO.BranchName);
            sqlCmd.Parameters.AddWithValue("@BranchCode", pObjEmployeeBankBO.BranchCode);
            sqlCmd.Parameters.AddWithValue("@AccountTitle", pObjEmployeeBankBO.AccountTitle);
            sqlCmd.Parameters.AddWithValue("@AccountNumber", pObjEmployeeBankBO.AccountNumber);
            sqlCmd.Parameters.AddWithValue("@JobInformationId", pObjEmployeeJobInformationBO.Id);
            sqlCmd.Parameters.AddWithValue("@BankInfoId", pObjEmployeeBankBO.Id);


            sqlCmd.Parameters.AddWithValue("@BloodGroup", pObjEmployeeBO.BloodGroup);
            sqlCmd.Parameters.AddWithValue("@FamilyName", pObjEmployeeBO.FamilyName);
            sqlCmd.Parameters.AddWithValue("@NextOfKin", pObjEmployeeBO.NextOfKin);
            sqlCmd.Parameters.AddWithValue("@SecutityCardNo", pObjEmployeeBO.SecutityCardNo);
            sqlCmd.Parameters.AddWithValue("@EmergencyPhone", pObjEmployeeBO.EmergencyPhone);
            sqlCmd.Parameters.AddWithValue("@AttendanceMachineNo", pObjEmployeeBO.AttendanceMachineNumber);
            sqlCmd.Parameters.AddWithValue("@FullName", pObjEmployeeBO.FullName);
            sqlCmd.Parameters.AddWithValue("@FatherName", pObjEmployeeBO.FatherName);

            sqlCmd.Parameters.AddWithValue("@type_employee_allowance_update", dtEmployeeAllowance);
            sqlCmd.Parameters.AddWithValue("@type_employee_deduction_update", dtEmployeeDeduction);
            sqlCmd.Parameters.AddWithValue("@type_employee_leave_entitlement_update", dtEpmloyeeLeave);
            sqlCmd.Parameters.AddWithValue("@isHoliday", pObjEmployeeBO.isHoliday);
            sqlCmd.Parameters.AddWithValue("@isOverTime", pObjEmployeeBO.isOverTime);
            sqlCmd.Parameters.AddWithValue("@type_employee_education_update", dtEmpEducation);
            sqlCmd.Parameters.AddWithValue("@type_employee_family_update", dtEmpFamily);
            sqlCmd.Parameters.AddWithValue("@type_employee_reference_update", dtEmployeeReference);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                return 1;

            }
            return 0;
        }
        public DataSet LoadEmployeeLookup()
        {
            DataSet ds = new DataSet();
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hris_load_employee_lookup";
            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);
            objMSSQLDBHandler.Close();
            return ds;
        }
        public DataSet LoadEmployeeDetailById(EmployeeBO pObjEmployeeBO)
        {
            DataSet ds = new DataSet();
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hris_load_employee_detail_with_lookup";
            sqlCmd.Parameters.AddWithValue("@EmployeeId", pObjEmployeeBO.Id);

            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);
            objMSSQLDBHandler.Close();
            return ds;
        }
        public DataTable LoadEmployee()
        {
            DataSet ds = new DataSet();
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_load_employee";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            return dt;
        }
        public DataSet LoadEmployeeDs()
        {
            DataSet ds = new DataSet();
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_load_employee";
            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);
            objMSSQLDBHandler.Close();
            return ds;
        }
        public List<EmployeeJobInformationBO> LoadEmployeeWithJobHistiry(EmployeeJobInformationBO pObjEmployeeJobInformationBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_load_employee_by_factory_group_department_id";
            sqlCmd.Parameters.AddWithValue("@FactoryId", pObjEmployeeJobInformationBO.FactoryId);
            sqlCmd.Parameters.AddWithValue("@GroupId", pObjEmployeeJobInformationBO.GroupId);
            sqlCmd.Parameters.AddWithValue("@DepartmentId", pObjEmployeeJobInformationBO.DepartmentId);

            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
           
            objMSSQLDBHandler.Close();
            List<EmployeeJobInformationBO> lst = new List<EmployeeJobInformationBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new EmployeeJobInformationBO
                    {
                        EmployeeId = Convert.ToInt32(dr["Id"].ToString()),
                        ControlNumber = dr["ControlNumber"].ToString(),
                        FullName = dr["FullName"].ToString(),
                        FactoryId =Convert.ToInt32(dr["FactoryId"].ToString()),
                        FactoryName = dr["FactoryName"].ToString(),
                        GroupId = Convert.ToInt32(dr["GroupId"].ToString()),
                        GradeName = dr["GradeName"].ToString(),
                        DepartmentId = Convert.ToInt32(dr["DepartmentId"].ToString()),
                        DepartmentName = dr["DepartmentName"].ToString(),
                        JobStatus= dr["JobStatus"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<EmployeeJobInformationBO> LoadEmployeeWithJobHistiryAttShift(EmployeeJobInformationBO pObjEmployeeJobInformationBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_load_employee_by_factory_group_department_id_for_attendance";
            sqlCmd.Parameters.AddWithValue("@FactoryId", pObjEmployeeJobInformationBO.FactoryId);
            sqlCmd.Parameters.AddWithValue("@GroupId", pObjEmployeeJobInformationBO.GroupId);
            sqlCmd.Parameters.AddWithValue("@DepartmentId", pObjEmployeeJobInformationBO.DepartmentId);


            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<EmployeeJobInformationBO> lst = new List<EmployeeJobInformationBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new EmployeeJobInformationBO
                    {
                        EmployeeId = Convert.ToInt32(dr["Id"].ToString()),
                        ControlNumber = dr["ControlNumber"].ToString(),
                        FullName = dr["FullName"].ToString(),
                        FactoryId = Convert.ToInt32(dr["FactoryId"].ToString()),
                        FactoryName = dr["FactoryName"].ToString(),
                        GroupId = Convert.ToInt32(dr["GroupId"].ToString()),
                        GradeName = dr["GradeName"].ToString(),
                        DepartmentId = Convert.ToInt32(dr["DepartmentId"].ToString()),
                        DepartmentName = dr["DepartmentName"].ToString(),
                        JobStatus = dr["JobStatus"].ToString(),
                        ShiftId = Convert.ToInt32(dr["ShiftId"].ToString()),
                        ShiftCode = dr["ShiftCode"].ToString(),
                        ShiftName = dr["ShiftName"].ToString(),
                        StartTime =Convert.ToDateTime(dr["StartTime"].ToString()),
                        EndTime = Convert.ToDateTime(dr["StartTime"].ToString())

                    });
                }

            }
            return lst;
        }
        // Check Availability of Control No, Machine No and CNIC No.
        public List<EmployeeBO> CheckEmployeeControlMachineCNICNo(EmployeeBO pObjEmployeeBO, string sFieldValue)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_employee_register_check_controlno_cnic_machineNo";
            sqlCmd.Parameters.AddWithValue("@FieldName", sFieldValue);
            sqlCmd.Parameters.AddWithValue("@Status", pObjEmployeeBO.Status);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<EmployeeBO> lst = new List<EmployeeBO>();
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new EmployeeBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                    });
                }
            }
            else
            {
                lst.Add(new EmployeeBO
                {
                    Id = 0,
                });
            }
            return lst;
        }
        public List<EmployeeBO> DeleteEmployeeEducation(EmployeeBO pObjEmployeeBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_employee_delete_education";
          
            sqlCmd.Parameters.AddWithValue("@EmployeeEduId", pObjEmployeeBO.EmployeeEducationId);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<EmployeeBO> lst = new List<EmployeeBO>();
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new EmployeeBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                    });
                }
            }
            else
            {
                lst.Add(new EmployeeBO
                {
                    Id = 0,
                });
            }
            return lst;
        }
        public List<EmployeeBO> DeleteEmployeeFamily(EmployeeBO pObjEmployeeBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_employee_delete_family";

            sqlCmd.Parameters.AddWithValue("@EmployeeFamilyId", pObjEmployeeBO.EmployeeFamilyId);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<EmployeeBO> lst = new List<EmployeeBO>();
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new EmployeeBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                    });
                }
            }
            else
            {
                lst.Add(new EmployeeBO
                {
                    Id = 0,
                });
            }
            return lst;
        }
    }
}