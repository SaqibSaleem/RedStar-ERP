using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using SecurityBO;
using DBConnect.Models.DL.DataAccess;
using System.Data.SqlClient;
using System.Data;
using DBConnect;
using Dapper;

namespace SecurityBL
{
    public class ModuleBL
    {
        public SqlConnection con;
        //To Handle connection related activities      
        private void connection()
        {
            // string constr = ConfigurationManager.ConnectionStrings["SqlConn"].ToString();
            con = new SqlConnection(@"server=" + Common.strLocalDBHost + ";database=" + Common.strLocalDBName + ";uid=" + Common.strLocalDBUser + ";pwd=" + Common.strLocalDBPassword);
            // con = new SqlConnection(constr);
        }
        public List<ModuleBO> LoadModule()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_sec_load_module";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<ModuleBO> lst = new List<ModuleBO>();
           
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ModuleBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        ModuleName = dr["ModuleName"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),

                    });
                }

            }
            return lst;
        }
        public List<ModuleBO> SaveModule(ModuleBO pObjModuleBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "[dbo].[usp_sec_insert_module]";

            sqlCmd.Parameters.AddWithValue("@ModuleName", pObjModuleBO.ModuleName);
            sqlCmd.Parameters.AddWithValue("@Description", pObjModuleBO.Description);
            sqlCmd.Parameters.AddWithValue("@Status", pObjModuleBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjModuleBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<ModuleBO> lst = new List<ModuleBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ModuleBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        ModuleName = dr["ModuleName"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),

                    });
                }

            }
            return lst;
        }
        public List<ModuleBO> UpdateModule(ModuleBO pObjModuleBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_sec_Update_module";
            sqlCmd.Parameters.AddWithValue("@Id", pObjModuleBO.Id);
            sqlCmd.Parameters.AddWithValue("@ModuleName", pObjModuleBO.ModuleName);
            sqlCmd.Parameters.AddWithValue("@Description", pObjModuleBO.Description);
            sqlCmd.Parameters.AddWithValue("@Status", pObjModuleBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjModuleBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<ModuleBO> lst = new List<ModuleBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ModuleBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        ModuleName = dr["ModuleName"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<ModuleBO> DeleteModule(ModuleBO pObjModuleBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_sec_delete_module";
            sqlCmd.Parameters.AddWithValue("@Id", pObjModuleBO.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<ModuleBO> lst = new List<ModuleBO>();
        
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ModuleBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<ModuleBO> LoadModuleById(ModuleBO pObjModuleBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_sec_load_module_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", pObjModuleBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<ModuleBO> lst = new List<ModuleBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ModuleBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        ModuleName = dr["ModuleName"].ToString(),
                        Description = dr["Description"].ToString(),
                        Status = Convert.ToInt32(dr["Status"].ToString()),

                    });
                }

            }
            return lst;
        }
        public List<ModuleBO> GetModuleForReport()
        {
            try
            {
                connection();
                con.Open();

                IList<ModuleBO> List = con.Query<ModuleBO>("usp_report_load_module", commandType: CommandType.StoredProcedure).ToList();


                //IList<SecZoneBO> EmpList = SqlMapper.Query<SecZoneBO>(
                //                   con, "usp_hr_load_Zone_by_Id", parameter).ToList();
                con.Close();
                return List.ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        public List<FormsBO> GetFormsFromModule(ModuleBO objModuleBO)
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                parameter.Add("@Id", objModuleBO.Id);
                IList<FormsBO> List = con.Query<FormsBO>("usp_load_forms_by_module", parameter ,commandType: CommandType.StoredProcedure).ToList();
                con.Close();
                return List.ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}