using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using DBConnect.Models.DL.DataAccess;
using System.Data.SqlClient;
using System.Data;
using ResidentbBO;
namespace ResidentsBL
{
    public class ResidentDomesticStaffBL
    {
        public List<ResidentDomesticStaffBO> SaveResidentDomesticStaff(ResidentDomesticStaffBO objResidentDomesticStaffBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_resident_domestic_staff_insert";

            sqlCmd.Parameters.AddWithValue("@ResidentId", objResidentDomesticStaffBO.ResidentId);
            sqlCmd.Parameters.AddWithValue("@ResidentNo", objResidentDomesticStaffBO.ResidentNo);
            sqlCmd.Parameters.AddWithValue("@FullName", objResidentDomesticStaffBO.FullName);
            sqlCmd.Parameters.AddWithValue("@FatherName", objResidentDomesticStaffBO.FatherName);
            sqlCmd.Parameters.AddWithValue("@DOB", objResidentDomesticStaffBO.DOB);
            sqlCmd.Parameters.AddWithValue("@CNIC", objResidentDomesticStaffBO.CNIC);
            sqlCmd.Parameters.AddWithValue("@Address", objResidentDomesticStaffBO.Address);
            sqlCmd.Parameters.AddWithValue("@BloodGroup", objResidentDomesticStaffBO.BloodGroup);
            sqlCmd.Parameters.AddWithValue("@MobileNo", objResidentDomesticStaffBO.MobileNo);
            sqlCmd.Parameters.AddWithValue("@AlternateContactNo", objResidentDomesticStaffBO.AlternateContactNo);
            sqlCmd.Parameters.AddWithValue("@EmployeementTypeId", objResidentDomesticStaffBO.EmployeementTypeId);
            sqlCmd.Parameters.AddWithValue("@EmployeementType", objResidentDomesticStaffBO.EmployeementType);
            sqlCmd.Parameters.AddWithValue("@CNICFront", objResidentDomesticStaffBO.CNICFront);
            sqlCmd.Parameters.AddWithValue("@CNICBack", objResidentDomesticStaffBO.CNICBack);
            sqlCmd.Parameters.AddWithValue("@Picture", objResidentDomesticStaffBO.Picture);
            sqlCmd.Parameters.AddWithValue("@PoliceNOC", objResidentDomesticStaffBO.PoliceNOC);
            sqlCmd.Parameters.AddWithValue("@Status", objResidentDomesticStaffBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", objResidentDomesticStaffBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", objResidentDomesticStaffBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@NextOfKin", objResidentDomesticStaffBO.NextOfKin);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<ResidentDomesticStaffBO> lst = new List<ResidentDomesticStaffBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ResidentDomesticStaffBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                    });
                }

            }
            return lst;
        }
        public DataTable SaveResidentDomesticStaffFromClient(ResidentDomesticStaffBO objResidentDomesticStaffBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_resident_domestic_staff_insert";

            sqlCmd.Parameters.AddWithValue("@ResidentId", objResidentDomesticStaffBO.ResidentId);
            sqlCmd.Parameters.AddWithValue("@ResidentNo", objResidentDomesticStaffBO.ResidentNo);
            sqlCmd.Parameters.AddWithValue("@FullName", objResidentDomesticStaffBO.FullName);
            sqlCmd.Parameters.AddWithValue("@FatherName", objResidentDomesticStaffBO.FatherName);
            sqlCmd.Parameters.AddWithValue("@DOB", objResidentDomesticStaffBO.DOB);
            sqlCmd.Parameters.AddWithValue("@CNIC", objResidentDomesticStaffBO.CNIC);
            sqlCmd.Parameters.AddWithValue("@Address", objResidentDomesticStaffBO.Address);
            sqlCmd.Parameters.AddWithValue("@BloodGroup", objResidentDomesticStaffBO.BloodGroup);
            sqlCmd.Parameters.AddWithValue("@MobileNo", objResidentDomesticStaffBO.MobileNo);
            sqlCmd.Parameters.AddWithValue("@AlternateContactNo", objResidentDomesticStaffBO.AlternateContactNo);
            sqlCmd.Parameters.AddWithValue("@EmployeementTypeId", objResidentDomesticStaffBO.EmployeementTypeId);
            sqlCmd.Parameters.AddWithValue("@EmployeementType", objResidentDomesticStaffBO.EmployeementType);
            sqlCmd.Parameters.AddWithValue("@CNICFront", objResidentDomesticStaffBO.CNICFront);
            sqlCmd.Parameters.AddWithValue("@CNICBack", objResidentDomesticStaffBO.CNICBack);
            sqlCmd.Parameters.AddWithValue("@Picture", objResidentDomesticStaffBO.Picture);
            sqlCmd.Parameters.AddWithValue("@PoliceNOC", objResidentDomesticStaffBO.PoliceNOC);
            sqlCmd.Parameters.AddWithValue("@Status", objResidentDomesticStaffBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", objResidentDomesticStaffBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", objResidentDomesticStaffBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@NextOfKin", objResidentDomesticStaffBO.NextOfKin);
            sqlCmd.Parameters.AddWithValue("@Gender", objResidentDomesticStaffBO.Gender);
            sqlCmd.Parameters.AddWithValue("@InHousePartTime", objResidentDomesticStaffBO.InHousePartTime);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 2);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();

            return dt;
        }
        public List<ResidentDomesticStaffBO> LoadResidentDomesticStaffByResident(ResidentDomesticStaffBO objResidentDomesticStaffBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_resident_domestic_staff_load_By_Resident";
            sqlCmd.Parameters.AddWithValue("@ResidentId", objResidentDomesticStaffBO.ResidentId);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<ResidentDomesticStaffBO> lst = new List<ResidentDomesticStaffBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ResidentDomesticStaffBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        FullName = dr["FullName"].ToString(),
                        CNIC = dr["CNIC"].ToString(),
                        MobileNo = dr["MobileNo"].ToString(),
                        EmployeementType = dr["EmployeementType"].ToString(),
                    });
                }

            }
            return lst;
        }
        public DataSet LoadResidentRegistrationLookup()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataSet ds = new DataSet();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_resident_domestic_staff_lookup_load";

            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);

            objMSSQLDBHandler.Close();
            return ds;
        }

        public List<ResidentDomesticStaffBO> CheckStickerCNCIC(ResidentDomesticStaffBO objResidentDomesticStaffBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_resident_register_domestict_staff_seccardno_cnic";
            sqlCmd.Parameters.AddWithValue("@FieldName", objResidentDomesticStaffBO.SecCardNo);
            sqlCmd.Parameters.AddWithValue("@Status", objResidentDomesticStaffBO.Status);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<ResidentDomesticStaffBO> lst = new List<ResidentDomesticStaffBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ResidentDomesticStaffBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString())
                    });
                }

            }
            else {
                lst.Add(new ResidentDomesticStaffBO
                {
                    Id = 0
                });
            }
            return lst;
        }
        public List<ResidentDomesticStaffBO> LoadDomesticStaffRequest()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_resident_domestic_staff_verification_lookup_load";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<ResidentDomesticStaffBO> lst = new List<ResidentDomesticStaffBO>();

            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ResidentDomesticStaffBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        ResidentNo = dr["ResidentNo"].ToString(),
                        FullName = dr["FullName"].ToString(),
                        CNIC = dr["CNIC"].ToString(),
                        EmployeementType = dr["EmployeementType"].ToString(),
                        sStatus = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public DataSet LoadResidenDomesticStaffUpdateLookup(ResidentDomesticStaffBO objResidentDomesticStaffBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataSet ds = new DataSet();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_resident_domestic_staff_varification_update_lookup";
            sqlCmd.Parameters.AddWithValue("@Id", objResidentDomesticStaffBO.Id);
            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);

            objMSSQLDBHandler.Close();
            return ds;
        }
        public DataSet LoadResidenDomesticStaffUpdateLookupDT(ResidentDomesticStaffBO objResidentDomesticStaffBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataSet dt = new DataSet();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_resident_domestic_staff_varification_update_lookup";
            sqlCmd.Parameters.AddWithValue("@Id", objResidentDomesticStaffBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);

            objMSSQLDBHandler.Close();
            return dt;
        }
        public List<ResidentDomesticStaffBO> UpdateStaffVerification(ResidentDomesticStaffBO pObjResidentDomesticStaffBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_resident_domestic_staff_register_verify";
            sqlCmd.Parameters.AddWithValue("@Id", pObjResidentDomesticStaffBO.Id);
            sqlCmd.Parameters.AddWithValue("@Status", pObjResidentDomesticStaffBO.Status);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", pObjResidentDomesticStaffBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", pObjResidentDomesticStaffBO.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@SecCardNo", pObjResidentDomesticStaffBO.SecCardNo);
            sqlCmd.Parameters.AddWithValue("@CardExpiryDate", pObjResidentDomesticStaffBO.CardExpiryDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            sqlCmd.Parameters.AddWithValue("@Remarks", pObjResidentDomesticStaffBO.Remarks);
            sqlCmd.Parameters.AddWithValue("@RemarksStatus", pObjResidentDomesticStaffBO.RemarksStatus);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<ResidentDomesticStaffBO> lst = new List<ResidentDomesticStaffBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ResidentDomesticStaffBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        sStatus = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }

    }
}