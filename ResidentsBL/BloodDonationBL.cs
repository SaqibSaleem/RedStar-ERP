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
    public class BloodDonationBL
    {
        public List<BloodDonationBO> LoadBloodDonation()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_gen_blood_donation_request_load";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<BloodDonationBO> lst = new List<BloodDonationBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new BloodDonationBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        BloodGroup = dr["BloodGroup"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        Detail = dr["Detail"].ToString(),
                        RequiredDate = Convert.ToDateTime(dr["RequiredDate"].ToString()),
                    });
                }

            }
            return lst;
        }
        public List<BloodDonationBO> SaveBloodDonation(BloodDonationBO pObjBloodDonationBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_gen_blood_donation_request_insert";
            sqlCmd.Parameters.AddWithValue("@CreatedBy", pObjBloodDonationBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjBloodDonationBO.CreatedDate);

            sqlCmd.Parameters.AddWithValue("@BloodGroup", pObjBloodDonationBO.BloodGroup);
            sqlCmd.Parameters.AddWithValue("@Name", pObjBloodDonationBO.Name);
            sqlCmd.Parameters.AddWithValue("@Status", pObjBloodDonationBO.Status);
            sqlCmd.Parameters.AddWithValue("@Address", pObjBloodDonationBO.Address);
            sqlCmd.Parameters.AddWithValue("@EmailAddress", pObjBloodDonationBO.EmailAddress);
            sqlCmd.Parameters.AddWithValue("@MobileNumber", pObjBloodDonationBO.MobileNumber);
            sqlCmd.Parameters.AddWithValue("@RequiredDate", pObjBloodDonationBO.RequiredDate);
            sqlCmd.Parameters.AddWithValue("@Detail", pObjBloodDonationBO.Detail);

            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<BloodDonationBO> lst = new List<BloodDonationBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new BloodDonationBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        BloodGroup = dr["BloodGroup"].ToString(),
                        Name = dr["Name"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        Address = dr["Address"].ToString(),
                        EmailAddress = dr["EmailAddress"].ToString(),
                        MobileNumber = dr["MobileNumber"].ToString(),
                        Detail = dr["Detail"].ToString(),

                    });
                }

            }
            return lst;
        }
        public List<BloodDonationBO> UpdateBloodDonation(BloodDonationBO pObjBloodDonationBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_gen_blood_donation_request_Update";
            sqlCmd.Parameters.AddWithValue("@Id", pObjBloodDonationBO.Id);

            sqlCmd.Parameters.AddWithValue("@BloodGroup", pObjBloodDonationBO.BloodGroup);
            sqlCmd.Parameters.AddWithValue("@Name", pObjBloodDonationBO.Name);
            sqlCmd.Parameters.AddWithValue("@Status", pObjBloodDonationBO.Status);
            sqlCmd.Parameters.AddWithValue("@Address", pObjBloodDonationBO.Address);
            sqlCmd.Parameters.AddWithValue("@EmailAddress", pObjBloodDonationBO.EmailAddress);
            sqlCmd.Parameters.AddWithValue("@MobileNumber", pObjBloodDonationBO.MobileNumber);
            sqlCmd.Parameters.AddWithValue("@RequiredDate", pObjBloodDonationBO.RequiredDate);
            sqlCmd.Parameters.AddWithValue("@Detail", pObjBloodDonationBO.Detail);

            sqlCmd.Parameters.AddWithValue("@ModifiedBy", pObjBloodDonationBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", pObjBloodDonationBO.ModifiedDate);

            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<BloodDonationBO> lst = new List<BloodDonationBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new BloodDonationBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        BloodGroup = dr["BloodGroup"].ToString(),
                        Name = dr["Name"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        Address = dr["Address"].ToString(),
                        EmailAddress = dr["EmailAddress"].ToString(),
                        MobileNumber = dr["MobileNumber"].ToString(),
                        Detail = dr["Detail"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<BloodDonationBO> DeleteBloodDonation(BloodDonationBO pObjBloodDonationBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_gen_blood_donation_request_delete";
            sqlCmd.Parameters.AddWithValue("@Id", pObjBloodDonationBO.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<BloodDonationBO> lst = new List<BloodDonationBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new BloodDonationBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<BloodDonationBO> LoadBloodDonationById(BloodDonationBO pObjBloodDonationBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_gen_blood_donation_request_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", pObjBloodDonationBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<BloodDonationBO> lst = new List<BloodDonationBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new BloodDonationBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        BloodGroup = dr["BloodGroup"].ToString(),
                        Name = dr["Name"].ToString(),
                        Address = dr["Address"].ToString(),
                        EmailAddress = dr["EmailAddress"].ToString(),
                        MobileNumber = dr["MobileNumber"].ToString(),
                        Detail = dr["Detail"].ToString(),
                        Status = Convert.ToInt32(dr["Status"].ToString()),

                    });
                }

            }
            return lst;
        }
        public DataTable SaveBloodDonationResident(BloodDonationBO pObjBloodDonationBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_gen_blood_donation_request_resident_insert";
            sqlCmd.Parameters.AddWithValue("@CreatedBy", pObjBloodDonationBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjBloodDonationBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@BloodGroup", pObjBloodDonationBO.BloodGroup);
            sqlCmd.Parameters.AddWithValue("@ResidentId", pObjBloodDonationBO.ResidentId);
            sqlCmd.Parameters.AddWithValue("@RequiredDate", pObjBloodDonationBO.RequiredDate);
            sqlCmd.Parameters.AddWithValue("@Detail", pObjBloodDonationBO.Detail);
            sqlCmd.Parameters.AddWithValue("@Status", 0);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<BloodDonationBO> lst = new List<BloodDonationBO>();
            objMSSQLDBHandler.Close();
            return dt;
        }
        public List<BloodDonationBO> LoadBloodDonationResidentById(BloodDonationBO pObjBloodDonationBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_gen_blood_donation_request_resident_By_Id";
            sqlCmd.Parameters.AddWithValue("@ResidentId", pObjBloodDonationBO.ResidentId);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<BloodDonationBO> lst = new List<BloodDonationBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new BloodDonationBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        BloodGroup = dr["BloodGroup"].ToString(),
                        RequiredDate = Convert.ToDateTime(dr["RequiredDate"].ToString()),

                    });
                }

            }
            return lst;
        }
        public DataTable LoadBloodDonationUpdateLookup(BloodDonationBO pObjBloodDonationBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_blood_donation_varification_update_lookup";
            sqlCmd.Parameters.AddWithValue("@Id", pObjBloodDonationBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            return dt;
        }
        public List<BloodDonationBO> UpdateBloodDonationVerification(BloodDonationBO pObjBloodDonationBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_blood_donation_register_verify";
            sqlCmd.Parameters.AddWithValue("@Id", pObjBloodDonationBO.Id);
            sqlCmd.Parameters.AddWithValue("@Status", pObjBloodDonationBO.Status);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", pObjBloodDonationBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", pObjBloodDonationBO.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<BloodDonationBO> lst = new List<BloodDonationBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new BloodDonationBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        sStatus = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<BloodDonationBO> LoadBloodDonationRequest()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_gen_blood_donation_load";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<BloodDonationBO> lst = new List<BloodDonationBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new BloodDonationBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        BloodGroup = dr["BloodGroup"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        Detail = dr["Detail"].ToString(),
                        RequiredDate = Convert.ToDateTime(dr["RequiredDate"].ToString()),
                    });
                }

            }
            return lst;
        }
    }
}