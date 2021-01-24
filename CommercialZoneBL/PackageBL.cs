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
    public class PackageBL
    {
        public List<PackageBO> LoadPackage()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_comm_zone_package_load";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<PackageBO> lst = new List<PackageBO>();

            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new PackageBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        PackageName = dr["PackageName"].ToString(),
                        PackageDuration = Convert.ToInt32(dr["PackageDuration"].ToString()),
                        Amount = Convert.ToDouble(dr["Amount"].ToString()),
                        Description = dr["Description"].ToString(),
                        BannerBottom = dr["BannerBottom"].ToString(),
                        BannerLeft = dr["BannerLeft"].ToString(),
                        BannerMiddle = dr["BannerMiddle"].ToString(),
                        BannerRight = dr["BannerRight"].ToString(),
                        BannerTop = dr["BannerTop"].ToString(),
                        sStatus = dr["Status"].ToString(),

                    });
                }

            }
            return lst;
        }
        public List<PackageBO> SavePackage(PackageBO pObjPackageBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_comm_zone_package_insert";
            sqlCmd.Parameters.AddWithValue("@PackageName", pObjPackageBO.PackageName);
            sqlCmd.Parameters.AddWithValue("@Description", pObjPackageBO.Description);
            sqlCmd.Parameters.AddWithValue("@Amount", pObjPackageBO.Amount);
            sqlCmd.Parameters.AddWithValue("@PackageDuration", pObjPackageBO.PackageDuration);
            sqlCmd.Parameters.AddWithValue("@BannerTop", pObjPackageBO.BannerTop);
            sqlCmd.Parameters.AddWithValue("@BannerBottom", pObjPackageBO.BannerBottom);
            sqlCmd.Parameters.AddWithValue("@BannerLeft", pObjPackageBO.BannerLeft);
            sqlCmd.Parameters.AddWithValue("@BannerMiddle", pObjPackageBO.BannerMiddle);
            sqlCmd.Parameters.AddWithValue("@BannerRight", pObjPackageBO.BannerRight);
            sqlCmd.Parameters.AddWithValue("@Status", pObjPackageBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", pObjPackageBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjPackageBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<PackageBO> lst = new List<PackageBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new PackageBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        PackageName = dr["PackageName"].ToString(),
                        PackageDuration = Convert.ToInt32(dr["PackageDuration"].ToString()),
                        Amount = Convert.ToDouble(dr["Amount"].ToString()),
                        sStatus = dr["Status"].ToString(),

                    });
                }

            }
            return lst;
        }
        public List<PackageBO> UpdatePackage(PackageBO pObjPackageBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_comm_zone_package_Update";
            sqlCmd.Parameters.AddWithValue("@Id", pObjPackageBO.Id);
            sqlCmd.Parameters.AddWithValue("@PackageName", pObjPackageBO.PackageName);
            sqlCmd.Parameters.AddWithValue("@Description", pObjPackageBO.Description);
            sqlCmd.Parameters.AddWithValue("@Amount", pObjPackageBO.Amount);
            sqlCmd.Parameters.AddWithValue("@PackageDuration", pObjPackageBO.PackageDuration);
            sqlCmd.Parameters.AddWithValue("@BannerTop", pObjPackageBO.BannerTop);
            sqlCmd.Parameters.AddWithValue("@BannerBottom", pObjPackageBO.BannerBottom);
            sqlCmd.Parameters.AddWithValue("@BannerLeft", pObjPackageBO.BannerLeft);
            sqlCmd.Parameters.AddWithValue("@BannerMiddle", pObjPackageBO.BannerMiddle);
            sqlCmd.Parameters.AddWithValue("@BannerRight", pObjPackageBO.BannerRight);
            sqlCmd.Parameters.AddWithValue("@Status", pObjPackageBO.Status);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", pObjPackageBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", pObjPackageBO.ModifiedDate);

            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<PackageBO> lst = new List<PackageBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new PackageBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        PackageName = dr["PackageName"].ToString(),
                        PackageDuration = Convert.ToInt32(dr["PackageDuration"].ToString()),
                        Amount = Convert.ToDouble(dr["Amount"].ToString()),
                        sStatus = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<PackageBO> DeletePackage(PackageBO pObjPackageBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_comm_zone_package_delete";
            sqlCmd.Parameters.AddWithValue("@Id", pObjPackageBO.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<PackageBO> lst = new List<PackageBO>();

            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new PackageBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<PackageBO> LoadPackageById(PackageBO pObjPackageBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_comm_zone_package_load_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", pObjPackageBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<PackageBO> lst = new List<PackageBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new PackageBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        PackageName = dr["PackageName"].ToString(),
                        PackageDuration = Convert.ToInt32(dr["PackageDuration"].ToString()),
                        Amount = Convert.ToDouble(dr["Amount"].ToString()),
                        Description = dr["Description"].ToString(),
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
    }
}