using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using DBConnect.Models.DL.DataAccess;
using System.Data.SqlClient;
using System.Data;
using ComplaintBO;
namespace ComplaintBL
{
    public class Cms_incident_Sub_CategoryBL
    {
        public List<Cms_incident_Sub_CategoryBO> LoadIncident_Sub_Category()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_cms_incident_sub_category_load";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<Cms_incident_Sub_CategoryBO> lst = new List<Cms_incident_Sub_CategoryBO>();
           
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new Cms_incident_Sub_CategoryBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        Description = dr["Description"].ToString(),
                        IncidentName = dr["IncidentName"].ToString(),
                        IncidentId = Convert.ToInt32(dr["IncidentId"].ToString())
                    });
                }

            }
            return lst;
        }
        public List<Cms_incident_Sub_CategoryBO> SaveIncident_Sub_Category(Cms_incident_Sub_CategoryBO objCms_incident_Sub_CategoryBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_cms_incident_sub_category_insert";

            sqlCmd.Parameters.AddWithValue("@IncidentId", objCms_incident_Sub_CategoryBO.IncidentId);
            sqlCmd.Parameters.AddWithValue("@Code", objCms_incident_Sub_CategoryBO.Code);
            sqlCmd.Parameters.AddWithValue("@Name", objCms_incident_Sub_CategoryBO.Name);
            sqlCmd.Parameters.AddWithValue("@Status", objCms_incident_Sub_CategoryBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", objCms_incident_Sub_CategoryBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", objCms_incident_Sub_CategoryBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@Description", objCms_incident_Sub_CategoryBO.Description);
            sqlCmd.Parameters.AddWithValue("@IncidentName", objCms_incident_Sub_CategoryBO.IncidentName);

            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<Cms_incident_Sub_CategoryBO> lst = new List<Cms_incident_Sub_CategoryBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new Cms_incident_Sub_CategoryBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        IncidentName = dr["IncidentName"].ToString(),
                        IncidentId = Convert.ToInt32(dr["IncidentId"].ToString())
                    });
                }

            }
            return lst;
        }
        public List<Cms_incident_Sub_CategoryBO> UpdateIncident_Sub_Category(Cms_incident_Sub_CategoryBO objCms_incident_Sub_CategoryBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_cms_incident_sub_category_Update";
            sqlCmd.Parameters.AddWithValue("@Id", objCms_incident_Sub_CategoryBO.Id);
            sqlCmd.Parameters.AddWithValue("@Code", objCms_incident_Sub_CategoryBO.Code);
            sqlCmd.Parameters.AddWithValue("@Name", objCms_incident_Sub_CategoryBO.Name);
            sqlCmd.Parameters.AddWithValue("@Status", objCms_incident_Sub_CategoryBO.Status);
            sqlCmd.Parameters.AddWithValue("@Description", objCms_incident_Sub_CategoryBO.Description);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", objCms_incident_Sub_CategoryBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", objCms_incident_Sub_CategoryBO.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@IncidentId", objCms_incident_Sub_CategoryBO.IncidentId);
            sqlCmd.Parameters.AddWithValue("@IncidentName", objCms_incident_Sub_CategoryBO.IncidentName);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<Cms_incident_Sub_CategoryBO> lst = new List<Cms_incident_Sub_CategoryBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new Cms_incident_Sub_CategoryBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        IncidentName = dr["IncidentName"].ToString(),
                        IncidentId = Convert.ToInt32(dr["IncidentId"].ToString())
                    });
                }

            }
            return lst;
        }
        public List<Cms_incident_Sub_CategoryBO> DeleteIncident_Sub_Category(Cms_incident_Sub_CategoryBO objCms_incident_Sub_CategoryBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_cms_incident_sub_category_delete";
            sqlCmd.Parameters.AddWithValue("@Id", objCms_incident_Sub_CategoryBO.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<Cms_incident_Sub_CategoryBO> lst = new List<Cms_incident_Sub_CategoryBO>();
          
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new Cms_incident_Sub_CategoryBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<Cms_incident_Sub_CategoryBO> LoadIncident_Sub_CategoryById(Cms_incident_Sub_CategoryBO objCms_incident_Sub_CategoryBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_cms_incident_sub_category_load_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", objCms_incident_Sub_CategoryBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<Cms_incident_Sub_CategoryBO> lst = new List<Cms_incident_Sub_CategoryBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new Cms_incident_Sub_CategoryBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),
                        Status = Convert.ToInt32(dr["Status"].ToString()),
                        IncidentName = dr["IncidentName"].ToString(),
                        IncidentId = Convert.ToInt32(dr["IncidentId"].ToString())
                    });
                }

            }
            return lst;
        }
    }
}