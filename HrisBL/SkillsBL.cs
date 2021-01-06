using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using DBConnect.Models.DL.DataAccess;
using System.Data.SqlClient;
using System.Data;
using HrisBO;
namespace HrisBL
{
    public class SkillsBL
    {
        public List<SkillsBO> LoadSkills()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_skills_load";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<SkillsBO> lst = new List<SkillsBO>();

            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new SkillsBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        SkillCode = dr["SkillCode"].ToString(),
                        SkillName = dr["SkillName"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        CodeGen = dr["CodeGen"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<SkillsBO> SaveSkills(SkillsBO pObjSkillsBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_skills_insert";
            sqlCmd.Parameters.AddWithValue("@SkillCode", pObjSkillsBO.SkillCode);
            sqlCmd.Parameters.AddWithValue("@SkillName", pObjSkillsBO.SkillName);
            sqlCmd.Parameters.AddWithValue("@Description", pObjSkillsBO.Description);
            sqlCmd.Parameters.AddWithValue("@Status", pObjSkillsBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", pObjSkillsBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjSkillsBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<SkillsBO> lst = new List<SkillsBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new SkillsBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        SkillCode = dr["SkillCode"].ToString(),
                        SkillName = dr["SkillName"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        CodeGen = dr["CodeGen"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<SkillsBO> UpdateSkills(SkillsBO pObjSkillsBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_skills_Update";
            sqlCmd.Parameters.AddWithValue("@Id", pObjSkillsBO.Id);
            sqlCmd.Parameters.AddWithValue("@SkillName", pObjSkillsBO.SkillName);
            sqlCmd.Parameters.AddWithValue("@SkillCode", pObjSkillsBO.SkillCode);
            sqlCmd.Parameters.AddWithValue("@Description", pObjSkillsBO.Description);
            sqlCmd.Parameters.AddWithValue("@Status", pObjSkillsBO.Status);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", pObjSkillsBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", pObjSkillsBO.ModifiedDate);

            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<SkillsBO> lst = new List<SkillsBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new SkillsBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        SkillCode = dr["SkillCode"].ToString(),
                        SkillName = dr["SkillName"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<SkillsBO> DeleteSkills(SkillsBO pObjSkillsBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_skills_delete";
            sqlCmd.Parameters.AddWithValue("@Id", pObjSkillsBO.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<SkillsBO> lst = new List<SkillsBO>();

            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new SkillsBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<SkillsBO> LoadSkillsById(SkillsBO pObjSkillsBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_skills_load_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", pObjSkillsBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<SkillsBO> lst = new List<SkillsBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new SkillsBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        SkillCode = dr["SkillCode"].ToString(),
                        SkillName = dr["SkillName"].ToString(),
                        Description = dr["Description"].ToString(),
                        Status = Convert.ToInt32(dr["Status"].ToString()),

                    });
                }

            }
            return lst;
        }
    }
}