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
    public class VendorPackageBL
    {
        public List<VendorPackageBO> LoadVendorPackage()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_comm_zone_vendor_package_load";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<VendorPackageBO> lst = new List<VendorPackageBO>();

            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new VendorPackageBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        PackageName = dr["PackageName"].ToString(),
                        VendorName = dr["VendorName"].ToString(),
                        PackageDuration = Convert.ToInt32(dr["PackageDuration"].ToString()),
                        PackageAmount = Convert.ToDouble(dr["PackageAmount"].ToString()),
                        sStatus = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<VendorPackageBO> SaveVendorPackage(VendorPackageBO objVendorPackageBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_comm_zone_vendor_package_insert";

            sqlCmd.Parameters.AddWithValue("@PackageId", objVendorPackageBO.PackageId);
            sqlCmd.Parameters.AddWithValue("@PackageName", objVendorPackageBO.PackageName);
            sqlCmd.Parameters.AddWithValue("@VendorId", objVendorPackageBO.VendorId);
            sqlCmd.Parameters.AddWithValue("@VendorName", objVendorPackageBO.VendorName);
            sqlCmd.Parameters.AddWithValue("@PackageDuration", objVendorPackageBO.PackageDuration);
            sqlCmd.Parameters.AddWithValue("@PackageAmount", objVendorPackageBO.PackageAmount);
            sqlCmd.Parameters.AddWithValue("@StartDate", objVendorPackageBO.StartDate);
            sqlCmd.Parameters.AddWithValue("@EndDate", objVendorPackageBO.EndDate);
            sqlCmd.Parameters.AddWithValue("@BannerTop", objVendorPackageBO.BannerTop);
            sqlCmd.Parameters.AddWithValue("@BannerBottom", objVendorPackageBO.BannerBottom);
            sqlCmd.Parameters.AddWithValue("@BannerLeft", objVendorPackageBO.BannerLeft);
            sqlCmd.Parameters.AddWithValue("@BannerMiddle", objVendorPackageBO.BannerMiddle);
            sqlCmd.Parameters.AddWithValue("@BannerRight", objVendorPackageBO.BannerRight);
            sqlCmd.Parameters.AddWithValue("@Status", objVendorPackageBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", objVendorPackageBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", objVendorPackageBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<VendorPackageBO> lst = new List<VendorPackageBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new VendorPackageBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        PackageName = dr["PackageName"].ToString(),
                        VendorName = dr["VendorName"].ToString(),
                        PackageDuration = Convert.ToInt32(dr["PackageDuration"].ToString()),
                        PackageAmount = Convert.ToDouble(dr["PackageAmount"].ToString()),
                        sStatus = dr["Status"].ToString(),
                        
                    });
                }

            }
            return lst;
        }
        public List<VendorPackageBO> UpdateVendorPackage(VendorPackageBO objVendorPackageBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_comm_zone_vendor_package_Update";
            sqlCmd.Parameters.AddWithValue("@Id", objVendorPackageBO.Id);
            sqlCmd.Parameters.AddWithValue("@PackageId", objVendorPackageBO.PackageId);
            sqlCmd.Parameters.AddWithValue("@PackageName", objVendorPackageBO.PackageName);
            sqlCmd.Parameters.AddWithValue("@VendorId", objVendorPackageBO.VendorId);
            sqlCmd.Parameters.AddWithValue("@VendorName", objVendorPackageBO.VendorName);
            sqlCmd.Parameters.AddWithValue("@PackageDuration", objVendorPackageBO.PackageDuration);
            sqlCmd.Parameters.AddWithValue("@PackageAmount", objVendorPackageBO.PackageAmount);
            sqlCmd.Parameters.AddWithValue("@StartDate", objVendorPackageBO.StartDate);
            sqlCmd.Parameters.AddWithValue("@EndDate", objVendorPackageBO.EndDate);
            sqlCmd.Parameters.AddWithValue("@BannerTop", objVendorPackageBO.BannerTop);
            sqlCmd.Parameters.AddWithValue("@BannerBottom", objVendorPackageBO.BannerBottom);
            sqlCmd.Parameters.AddWithValue("@BannerLeft", objVendorPackageBO.BannerLeft);
            sqlCmd.Parameters.AddWithValue("@BannerMiddle", objVendorPackageBO.BannerMiddle);
            sqlCmd.Parameters.AddWithValue("@BannerRight", objVendorPackageBO.BannerRight);
            sqlCmd.Parameters.AddWithValue("@Status", objVendorPackageBO.Status);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", objVendorPackageBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", objVendorPackageBO.ModifiedDate);

            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<VendorPackageBO> lst = new List<VendorPackageBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new VendorPackageBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        PackageName = dr["PackageName"].ToString(),
                        VendorName = dr["VendorName"].ToString(),
                        PackageDuration = Convert.ToInt32(dr["PackageDuration"].ToString()),
                        PackageAmount = Convert.ToDouble(dr["PackageAmount"].ToString()),
                        sStatus = dr["Status"].ToString(),
                        
                    });
                }

            }
            return lst;
        }
        public List<VendorPackageBO> DeleteVendorPackage(VendorPackageBO objVendorPackageBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_comm_zone_vendor_package_delete";
            sqlCmd.Parameters.AddWithValue("@Id", objVendorPackageBO.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<VendorPackageBO> lst = new List<VendorPackageBO>();

            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new VendorPackageBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<VendorPackageBO> LoadVendorPackageById(VendorPackageBO objVendorPackageBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_comm_zone_vendor_package_load_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", objVendorPackageBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<VendorPackageBO> lst = new List<VendorPackageBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new VendorPackageBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        PackageName = dr["PackageName"].ToString(),
                        PackageId =Convert.ToInt32(dr["PackageName"].ToString()),
                        VendorName = dr["VendorName"].ToString(),
                        VendorId = Convert.ToInt32(dr["VendorName"].ToString()),
                        PackageDuration = Convert.ToInt32(dr["PackageDuration"].ToString()),
                        PackageAmount = Convert.ToDouble(dr["PackageAmount"].ToString()),
                        StartDate = Convert.ToDateTime(dr["VendorName"].ToString()),
                        EndDate = Convert.ToDateTime(dr["VendorName"].ToString()),
                        BannerBottom = dr["BannerBottom"].ToString(),
                        BannerLeft = dr["BannerLeft"].ToString(),
                        BannerMiddle = dr["BannerMiddle"].ToString(),
                        BannerRight = dr["BannerRight"].ToString(),
                        BannerTop = dr["BannerTop"].ToString(),
                        Status = Convert.ToInt32(dr["Status"].ToString()),
                        
                    });
                }

            }
            return lst;
        }
        public DataSet LoadVendorPackageLookup()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataSet ds = new DataSet();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_comm_zone_vendor_package_lookup";
            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);

            objMSSQLDBHandler.Close();
            return ds;
        }
    }
}