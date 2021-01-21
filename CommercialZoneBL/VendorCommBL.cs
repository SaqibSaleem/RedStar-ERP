using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using DBConnect.Models.DL.DataAccess;
using System.Data.SqlClient;
using System.Data;
using CommercialZoneBO;

namespace CommercialZoneBL
{
    public class VendorCommBL
    {
        public List<VendorCommBO> LoadVendorComm()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_comm_zone_vendor_load";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<VendorCommBO> lst = new List<VendorCommBO>();

            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new VendorCommBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        VendorName = dr["VendorName"].ToString(),
                        MobileNo = dr["MobileNo"].ToString(),
                        PhoneNumber = dr["PhoneNumber"].ToString(),
                        EmailAddress = dr["EmailAddress"].ToString(),
                        Address = dr["Address"].ToString(),
                        OpeningBalance =Convert.ToDouble(dr["OpeningBalance"].ToString()),
                        sStatus = dr["Status"].ToString(),

                    });
                }

            }
            return lst;
        }
        public List<VendorCommBO> SaveVendorComm(VendorCommBO pObjVendorCommBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_comm_zone_vendor_insert";
            sqlCmd.Parameters.AddWithValue("@VendorName", pObjVendorCommBO.VendorName);
            sqlCmd.Parameters.AddWithValue("@MobileNo", pObjVendorCommBO.MobileNo);
            sqlCmd.Parameters.AddWithValue("@PhoneNumber", pObjVendorCommBO.PhoneNumber);
            sqlCmd.Parameters.AddWithValue("@EmailAddress", pObjVendorCommBO.EmailAddress);
            sqlCmd.Parameters.AddWithValue("@Address", pObjVendorCommBO.Address);
            sqlCmd.Parameters.AddWithValue("@OpeningBalance", pObjVendorCommBO.OpeningBalance);
            sqlCmd.Parameters.AddWithValue("@Status", pObjVendorCommBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", pObjVendorCommBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjVendorCommBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<VendorCommBO> lst = new List<VendorCommBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new VendorCommBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        VendorName = dr["VendorName"].ToString(),
                        MobileNo = dr["MobileNo"].ToString(),
                        PhoneNumber = dr["PhoneNumber"].ToString(),
                        EmailAddress = dr["EmailAddress"].ToString(),
                        Address = dr["Address"].ToString(),
                        OpeningBalance = Convert.ToDouble(dr["OpeningBalance"].ToString()),
                        sStatus = dr["Status"].ToString(),

                    });
                }

            }
            return lst;
        }
        public List<VendorCommBO> UpdateVendorComm(VendorCommBO pObjVendorCommBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_comm_zone_vendor_Update";
            sqlCmd.Parameters.AddWithValue("@Id", pObjVendorCommBO.Id);
            sqlCmd.Parameters.AddWithValue("@MobileNo", pObjVendorCommBO.MobileNo);
            sqlCmd.Parameters.AddWithValue("@VendorName", pObjVendorCommBO.VendorName);
            sqlCmd.Parameters.AddWithValue("@PhoneNumber", pObjVendorCommBO.PhoneNumber);
            sqlCmd.Parameters.AddWithValue("@EmailAddress", pObjVendorCommBO.EmailAddress);
            sqlCmd.Parameters.AddWithValue("@Address", pObjVendorCommBO.Address);
            sqlCmd.Parameters.AddWithValue("@OpeningBalance", pObjVendorCommBO.OpeningBalance);
            sqlCmd.Parameters.AddWithValue("@Status", pObjVendorCommBO.Status);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", pObjVendorCommBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", pObjVendorCommBO.ModifiedDate);

            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<VendorCommBO> lst = new List<VendorCommBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new VendorCommBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        VendorName = dr["VendorName"].ToString(),
                        MobileNo = dr["MobileNo"].ToString(),
                        PhoneNumber = dr["PhoneNumber"].ToString(),
                        EmailAddress = dr["EmailAddress"].ToString(),
                        Address = dr["Address"].ToString(),
                        OpeningBalance = Convert.ToDouble(dr["OpeningBalance"].ToString()),
                        sStatus = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<VendorCommBO> DeleteVendorComm(VendorCommBO pObjVendorCommBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_comm_zone_vendor_delete";
            sqlCmd.Parameters.AddWithValue("@Id", pObjVendorCommBO.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<VendorCommBO> lst = new List<VendorCommBO>();

            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new VendorCommBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<VendorCommBO> LoadVendorCommById(VendorCommBO pObjVendorCommBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_comm_zone_vendor_load_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", pObjVendorCommBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<VendorCommBO> lst = new List<VendorCommBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new VendorCommBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        VendorName = dr["VendorName"].ToString(),
                        MobileNo = dr["MobileNo"].ToString(),
                        PhoneNumber = dr["PhoneNumber"].ToString(),
                        EmailAddress = dr["EmailAddress"].ToString(),
                        Address = dr["Address"].ToString(),
                        OpeningBalance = Convert.ToDouble(dr["OpeningBalance"].ToString()),
                        Status = Convert.ToInt32(dr["Status"].ToString()),

                    });
                }

            }
            return lst;
        }
    }
}