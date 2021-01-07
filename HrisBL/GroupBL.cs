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
    public class GroupBL
    {
        public List<GroupBO> LoadGroup()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_load_group";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<GroupBO> lst = new List<GroupBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new GroupBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        CodeGen = dr["CodeGen"].ToString(),
                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<GroupBO> LoadGroupByFactoryId(GroupBO pObjGroupBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_load_group_factory_id";
            sqlCmd.Parameters.AddWithValue("@FactoryId", pObjGroupBO.FactoryId);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<GroupBO> lst = new List<GroupBO>();
          
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new GroupBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<GroupBO> SaveGroup(GroupBO objGroup)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_insert_group";
            sqlCmd.Parameters.AddWithValue("@Code", objGroup.Code);
            sqlCmd.Parameters.AddWithValue("@Name", objGroup.Name);
            sqlCmd.Parameters.AddWithValue("@Description", objGroup.Description);
            sqlCmd.Parameters.AddWithValue("@Status", objGroup.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", objGroup.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", objGroup.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", objGroup.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", objGroup.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<GroupBO> lst = new List<GroupBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new GroupBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),
                      
                        sStatus = dr["Status"].ToString(),
                        CodeGen = dr["CodeGen"].ToString(),
                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<GroupBO> UpdateGroup(GroupBO objGroup)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_update_group";
            sqlCmd.Parameters.AddWithValue("@Id", objGroup.Id);
            sqlCmd.Parameters.AddWithValue("@Code", objGroup.Code);
            sqlCmd.Parameters.AddWithValue("@Name", objGroup.Name);
            sqlCmd.Parameters.AddWithValue("@Description", objGroup.Description);
            sqlCmd.Parameters.AddWithValue("@Status", objGroup.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", objGroup.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", objGroup.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", objGroup.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", objGroup.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<GroupBO> lst = new List<GroupBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new GroupBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<GroupBO> DeleteGroup(GroupBO objGroup)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_delete_group";
            sqlCmd.Parameters.AddWithValue("@Id", objGroup.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<GroupBO> lst = new List<GroupBO>();
       
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new GroupBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<GroupBO> LoadGroupById(GroupBO objGroup)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_group_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", objGroup.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<GroupBO> lst = new List<GroupBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new GroupBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),
                        Status = Convert.ToInt32(dr["Status"].ToString())
                    
                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public DataTable LoadActiveGroup()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_load_group";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            return dt;
        }
        public DataTable LoadMaxGroupCode()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hris_lookup_table_code_generateor";
            sqlCmd.Parameters.AddWithValue("@Status", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            return dt;
        }
    }
}