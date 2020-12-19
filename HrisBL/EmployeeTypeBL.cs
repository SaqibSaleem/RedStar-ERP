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
    public class EmployeeTypeBL
    {
        public List<EmployeeTypeBO> LoadEmployeeType()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "sp_hr_load_employee_type";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<EmployeeTypeBO> lst = new List<EmployeeTypeBO>();
          
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new EmployeeTypeBO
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
        public List<EmployeeTypeBO> SaveEmployeeType(EmployeeTypeBO pObjEmployeeTypeBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_insert_employee_type";
            sqlCmd.Parameters.AddWithValue("@Code", pObjEmployeeTypeBO.Code);
            sqlCmd.Parameters.AddWithValue("@Name", pObjEmployeeTypeBO.Name);
            sqlCmd.Parameters.AddWithValue("@Description", pObjEmployeeTypeBO.Description);
            sqlCmd.Parameters.AddWithValue("@Status", pObjEmployeeTypeBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", pObjEmployeeTypeBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjEmployeeTypeBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", pObjEmployeeTypeBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", pObjEmployeeTypeBO.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<EmployeeTypeBO> lst = new List<EmployeeTypeBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new EmployeeTypeBO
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
        public List<EmployeeTypeBO> UpdateEmployeeType(EmployeeTypeBO pObjEmployeeTypeBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_update_shift_employee_type";
            sqlCmd.Parameters.AddWithValue("@Id", pObjEmployeeTypeBO.Id);
            sqlCmd.Parameters.AddWithValue("@Code", pObjEmployeeTypeBO.Code);
            sqlCmd.Parameters.AddWithValue("@Name", pObjEmployeeTypeBO.Name);
            sqlCmd.Parameters.AddWithValue("@Description", pObjEmployeeTypeBO.Description);
            sqlCmd.Parameters.AddWithValue("@Status", pObjEmployeeTypeBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", pObjEmployeeTypeBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjEmployeeTypeBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", pObjEmployeeTypeBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", pObjEmployeeTypeBO.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<EmployeeTypeBO> lst = new List<EmployeeTypeBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new EmployeeTypeBO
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
        public List<EmployeeTypeBO> DeleteEmployeeType(EmployeeTypeBO pObjEmployeeTypeBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_delete_employee_type";
            sqlCmd.Parameters.AddWithValue("@Id", pObjEmployeeTypeBO.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<EmployeeTypeBO> lst = new List<EmployeeTypeBO>();
         
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new EmployeeTypeBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                    });
                }

            }
            return lst;
        }
        public List<EmployeeTypeBO> LoadEmployeeTypeById(EmployeeTypeBO pObjEmployeeTypeBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_employee_type_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", pObjEmployeeTypeBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<EmployeeTypeBO> lst = new List<EmployeeTypeBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new EmployeeTypeBO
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