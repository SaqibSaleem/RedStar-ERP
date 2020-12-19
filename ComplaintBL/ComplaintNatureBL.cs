using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using DBConnect.Models.DL.DataAccess;
using ComplaintBO;
using System.Data;
using System.Data.SqlClient;

namespace ComplaintBL
{
    public class ComplaintNatureBL
    {
        public List<ComplaintNatureBO> LoadComplaintNature()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_cms_complaint_nature_load";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<ComplaintNatureBO> lst = new List<ComplaintNatureBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ComplaintNatureBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        sStatus = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<ComplaintNatureBO> SaveComplaintNature(ComplaintNatureBO pObjComplaintNature)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_cms_complaint_nature_insert";
            sqlCmd.Parameters.AddWithValue("@Code", pObjComplaintNature.Code);
            sqlCmd.Parameters.AddWithValue("@Name", pObjComplaintNature.Name);
            sqlCmd.Parameters.AddWithValue("@Description", pObjComplaintNature.Description);
            sqlCmd.Parameters.AddWithValue("@Status", pObjComplaintNature.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", pObjComplaintNature.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjComplaintNature.CreatedDate);

            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<ComplaintNatureBO> lst = new List<ComplaintNatureBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ComplaintNatureBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        sStatus = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<ComplaintNatureBO> UpdateComplaintNature(ComplaintNatureBO pObjComplaintNature)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_cms_complaint_nature_Update";
            sqlCmd.Parameters.AddWithValue("@Id", pObjComplaintNature.Id);
            sqlCmd.Parameters.AddWithValue("@Code", pObjComplaintNature.Code);
            sqlCmd.Parameters.AddWithValue("@Name", pObjComplaintNature.Name);
            sqlCmd.Parameters.AddWithValue("@Description", pObjComplaintNature.Description);
            sqlCmd.Parameters.AddWithValue("@Status", pObjComplaintNature.Status);

            sqlCmd.Parameters.AddWithValue("@ModifiedBy", pObjComplaintNature.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", pObjComplaintNature.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<ComplaintNatureBO> lst = new List<ComplaintNatureBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ComplaintNatureBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),

                        sStatus = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<ComplaintNatureBO> DeleteComplaintNature(ComplaintNatureBO pObjComplaintNature)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_cms_complaint_nature_delete";
            sqlCmd.Parameters.AddWithValue("@Id", pObjComplaintNature.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<ComplaintNatureBO> lst = new List<ComplaintNatureBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ComplaintNatureBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                    });
                }

            }
            return lst;
        }
        public List<ComplaintNatureBO> LoadComplaintNatureById(ComplaintNatureBO pObjComplaintNature)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_cms_complaint_nature_load_by_Id";
            sqlCmd.Parameters.AddWithValue("@Id", pObjComplaintNature.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<ComplaintNatureBO> lst = new List<ComplaintNatureBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ComplaintNatureBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Status = Convert.ToInt32(dr["Status"].ToString()),
                        Description = dr["Description"].ToString(),
                    });
                }

            }
            return lst;
        }
    }
}