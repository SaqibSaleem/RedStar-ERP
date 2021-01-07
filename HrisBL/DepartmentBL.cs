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
    public class DepartmentBL
    {
        public List<Department> LoadDepartment()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_load_department";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<Department> lst = new List<Department>();
         
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new Department
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        Area = dr["Area"].ToString(),
                        GroupName= dr["GroupName"].ToString(),
                        GroupId = Convert.ToInt32(dr["GroupId"].ToString()),
                        CodeGen = dr["CodeGen"].ToString(),
                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<Department> SaveDepartment(Department objDepartment)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_att_insert_department";

            sqlCmd.Parameters.AddWithValue("@GroupID", objDepartment.GroupId);
            sqlCmd.Parameters.AddWithValue("@Code", objDepartment.Code);
            sqlCmd.Parameters.AddWithValue("@Name", objDepartment.Name);
            sqlCmd.Parameters.AddWithValue("@Description", objDepartment.Description);
            sqlCmd.Parameters.AddWithValue("@Status", objDepartment.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", objDepartment.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", objDepartment.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", objDepartment.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", objDepartment.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@Area", objDepartment.Area);
            sqlCmd.Parameters.AddWithValue("@GroupName", objDepartment.GroupName);

            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<Department> lst = new List<Department>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new Department
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        Area = dr["Area"].ToString(),
                        GroupName = dr["GroupName"].ToString(),
                        GroupId = Convert.ToInt32(dr["GroupId"].ToString()),
                        CodeGen = dr["CodeGen"].ToString(),

                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<Department> UpdateDepartment(Department objDepartment)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_att_update_department";
            sqlCmd.Parameters.AddWithValue("@Id", objDepartment.Id);
            sqlCmd.Parameters.AddWithValue("@Code", objDepartment.Code);
            sqlCmd.Parameters.AddWithValue("@Name", objDepartment.Name);
            sqlCmd.Parameters.AddWithValue("@Description", objDepartment.Description);
            sqlCmd.Parameters.AddWithValue("@Status", objDepartment.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", objDepartment.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", objDepartment.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", objDepartment.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", objDepartment.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@Area", objDepartment.Area);
            sqlCmd.Parameters.AddWithValue("@GroupName", objDepartment.GroupName);
            sqlCmd.Parameters.AddWithValue("@GroupID", objDepartment.GroupId);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<Department> lst = new List<Department>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new Department
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        Area = dr["Area"].ToString(),
                        GroupName = dr["GroupName"].ToString(),
                        GroupId = Convert.ToInt32(dr["GroupId"].ToString())
                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<Department> DeleteDepartment(Department objDepartment)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_delete_department";
            sqlCmd.Parameters.AddWithValue("@Id", objDepartment.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<Department> lst = new List<Department>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new Department
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<Department> LoadDepartmentById(Department objDepartment)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_att_load_department_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", objDepartment.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<Department> lst = new List<Department>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new Department
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),
                        Status =Convert.ToInt32(dr["Status"].ToString()),
                        Area = dr["Area"].ToString(),
                        GroupName = dr["GroupName"].ToString(),
                        GroupId = Convert.ToInt32(dr["GroupId"].ToString())
                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<Department> LoadDepartmentByGroupId(Department objDepartment)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_load_department_by_group_id";

            sqlCmd.Parameters.AddWithValue("@GroupId", objDepartment.GroupId);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<Department> lst = new List<Department>();
          
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new Department
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        Area = dr["Area"].ToString(),
                        GroupName = dr["GroupName"].ToString(),
                        GroupId = Convert.ToInt32(dr["GroupId"].ToString())
                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }

        public DataTable LoadMaxDepartmentCode()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hris_lookup_table_code_generateor";
            sqlCmd.Parameters.AddWithValue("@Status", 2);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            return dt;
        }
    }
}