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
    public class RelationBL
    {
        public List<RelationBO> LoadRelation()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_load_relation";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<RelationBO> lst = new List<RelationBO>();
         
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new RelationBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        RelationName = dr["RelationName"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),

                    });
                }

            }
            return lst;
        }
        public List<RelationBO> SaveRelation(RelationBO pObjRelationBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_insert_relation";

            sqlCmd.Parameters.AddWithValue("@RelationName", pObjRelationBO.RelationName);
            sqlCmd.Parameters.AddWithValue("@Description", pObjRelationBO.Description);
            sqlCmd.Parameters.AddWithValue("@Status", pObjRelationBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", pObjRelationBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjRelationBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", pObjRelationBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", pObjRelationBO.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<RelationBO> lst = new List<RelationBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new RelationBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        RelationName = dr["RelationName"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<RelationBO> UpdateRelation(RelationBO pObjRelationBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_Update_relation";
            sqlCmd.Parameters.AddWithValue("@Id", pObjRelationBO.Id);
            sqlCmd.Parameters.AddWithValue("@RelationName", pObjRelationBO.RelationName);

            sqlCmd.Parameters.AddWithValue("@Description", pObjRelationBO.Description);
            sqlCmd.Parameters.AddWithValue("@Status", pObjRelationBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", pObjRelationBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjRelationBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", pObjRelationBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", pObjRelationBO.ModifiedDate);

            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<RelationBO> lst = new List<RelationBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new RelationBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        RelationName = dr["RelationName"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<RelationBO> DeleteRelation(RelationBO pObjRelationBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_delete_relation";
            sqlCmd.Parameters.AddWithValue("@Id", pObjRelationBO.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<RelationBO> lst = new List<RelationBO>();
           
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new RelationBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                    });
                }

            }
            return lst;
        }
        public List<RelationBO> LoadRelationById(RelationBO pObjRelationBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_load_relation_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", pObjRelationBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<RelationBO> lst = new List<RelationBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new RelationBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        RelationName = dr["RelationName"].ToString(),
                        Description = dr["Description"].ToString(),
                        Status = Convert.ToInt32(dr["Status"].ToString()),

                    });
                }

            }
            return lst;
        }

    }
}