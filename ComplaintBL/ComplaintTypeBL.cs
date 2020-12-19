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
    public class ComplaintTypeBL
    {
        public List<ComplaintTypeBO> LoadComplaintType()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_cms_complaint_type_load";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<ComplaintTypeBO> lst = new List<ComplaintTypeBO>();

            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ComplaintTypeBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),

                    });
                }

            }
            return lst;
        }
        public List<ComplaintTypeBO> SaveComplaintType(ComplaintTypeBO pObjComplaintTypeBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_cms_complaint_type_insert";
            sqlCmd.Parameters.AddWithValue("@Code", pObjComplaintTypeBO.Code);
            sqlCmd.Parameters.AddWithValue("@Name", pObjComplaintTypeBO.Name);
            sqlCmd.Parameters.AddWithValue("@Description", pObjComplaintTypeBO.Description);
            sqlCmd.Parameters.AddWithValue("@Status", pObjComplaintTypeBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", pObjComplaintTypeBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjComplaintTypeBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<ComplaintTypeBO> lst = new List<ComplaintTypeBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ComplaintTypeBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),

                    });
                }

            }
            return lst;
        }
        public List<ComplaintTypeBO> UpdateComplaintType(ComplaintTypeBO pObjComplaintTypeBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_cms_complaint_type_Update";
            sqlCmd.Parameters.AddWithValue("@Id", pObjComplaintTypeBO.Id);
            sqlCmd.Parameters.AddWithValue("@Name", pObjComplaintTypeBO.Name);
            sqlCmd.Parameters.AddWithValue("@Code", pObjComplaintTypeBO.Code);
            sqlCmd.Parameters.AddWithValue("@Description", pObjComplaintTypeBO.Description);
            sqlCmd.Parameters.AddWithValue("@Status", pObjComplaintTypeBO.Status);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", pObjComplaintTypeBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", pObjComplaintTypeBO.ModifiedDate);

            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<ComplaintTypeBO> lst = new List<ComplaintTypeBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ComplaintTypeBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<ComplaintTypeBO> DeleteComplaintType(ComplaintTypeBO pObjComplaintTypeBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_cms_complaint_type_delete";
            sqlCmd.Parameters.AddWithValue("@Id", pObjComplaintTypeBO.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<ComplaintTypeBO> lst = new List<ComplaintTypeBO>();

            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ComplaintTypeBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<ComplaintTypeBO> LoadComplaintTypeById(ComplaintTypeBO pObjComplaintTypeBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_cms_complaint_type_load_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", pObjComplaintTypeBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<ComplaintTypeBO> lst = new List<ComplaintTypeBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ComplaintTypeBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),
                        Status = Convert.ToInt32(dr["Status"].ToString()),

                    });
                }

            }
            return lst;
        }
    }
}