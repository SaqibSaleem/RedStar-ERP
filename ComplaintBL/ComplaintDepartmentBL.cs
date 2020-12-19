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
    public class ComplaintDepartmentBL
    {
        public List<ComplaintDepartmentBO> LoadComplaintDepartment()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_cms_complaint_department_load";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<ComplaintDepartmentBO> lst = new List<ComplaintDepartmentBO>();

            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ComplaintDepartmentBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        ComplaintTypeId = Convert.ToInt32(dr["ComplaintTypeId"].ToString()),
                        ComplaintTypeName = dr["ComplaintTypeName"].ToString(),

                    });
                }

            }
            return lst;
        }
        public List<ComplaintDepartmentBO> SaveComplaintDepartment(ComplaintDepartmentBO pObjComplaintDepartmentBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_cms_complaint_department_insert";
            sqlCmd.Parameters.AddWithValue("@Code", pObjComplaintDepartmentBO.Code);
            sqlCmd.Parameters.AddWithValue("@Name", pObjComplaintDepartmentBO.Name);
            sqlCmd.Parameters.AddWithValue("@Description", pObjComplaintDepartmentBO.Description);
            sqlCmd.Parameters.AddWithValue("@ComplaintTypeId", pObjComplaintDepartmentBO.ComplaintTypeId);
            sqlCmd.Parameters.AddWithValue("@ComplaintTypeName", pObjComplaintDepartmentBO.ComplaintTypeName);
            sqlCmd.Parameters.AddWithValue("@Status", pObjComplaintDepartmentBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", pObjComplaintDepartmentBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjComplaintDepartmentBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<ComplaintDepartmentBO> lst = new List<ComplaintDepartmentBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ComplaintDepartmentBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        ComplaintTypeId = Convert.ToInt32(dr["ComplaintTypeId"].ToString()),
                        ComplaintTypeName = dr["ComplaintTypeName"].ToString(),

                    });
                }

            }
            return lst;
        }
        public List<ComplaintDepartmentBO> UpdateComplaintDepartment(ComplaintDepartmentBO pObjComplaintDepartmentBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_cms_complaint_department_Update";
            sqlCmd.Parameters.AddWithValue("@Id", pObjComplaintDepartmentBO.Id);
            sqlCmd.Parameters.AddWithValue("@Code", pObjComplaintDepartmentBO.Code);
            sqlCmd.Parameters.AddWithValue("@Name", pObjComplaintDepartmentBO.Name);
            sqlCmd.Parameters.AddWithValue("@Description", pObjComplaintDepartmentBO.Description);
            sqlCmd.Parameters.AddWithValue("@ComplaintTypeId", pObjComplaintDepartmentBO.ComplaintTypeId);
            sqlCmd.Parameters.AddWithValue("@ComplaintTypeName", pObjComplaintDepartmentBO.ComplaintTypeName);
            sqlCmd.Parameters.AddWithValue("@Status", pObjComplaintDepartmentBO.Status);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", pObjComplaintDepartmentBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", pObjComplaintDepartmentBO.ModifiedDate);

            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<ComplaintDepartmentBO> lst = new List<ComplaintDepartmentBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ComplaintDepartmentBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        ComplaintTypeId = Convert.ToInt32(dr["ComplaintTypeId"].ToString()),
                        ComplaintTypeName = dr["ComplaintTypeName"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<ComplaintDepartmentBO> DeleteComplaintDepartment(ComplaintDepartmentBO pObjComplaintDepartmentBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_cms_complaint_department_delete";
            sqlCmd.Parameters.AddWithValue("@Id", pObjComplaintDepartmentBO.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<ComplaintDepartmentBO> lst = new List<ComplaintDepartmentBO>();

            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ComplaintDepartmentBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<ComplaintDepartmentBO> LoadComplaintDepartmentById(ComplaintDepartmentBO pObjComplaintDepartmentBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_cms_complaint_department_load_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", pObjComplaintDepartmentBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<ComplaintDepartmentBO> lst = new List<ComplaintDepartmentBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ComplaintDepartmentBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),
                        Status = Convert.ToInt32(dr["Status"].ToString()),
                        ComplaintTypeId = Convert.ToInt32(dr["ComplaintTypeId"].ToString()),
                        ComplaintTypeName = dr["ComplaintTypeName"].ToString(),

                    });
                }

            }
            return lst;
        }
        public DataSet LoadActiveComplaintDepartment()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataSet ds = new DataSet();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_cms_complaint_department_lookup";
            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);

            objMSSQLDBHandler.Close();
            return ds;
        }
    }
}