using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using DBConnect.Models.DL.DataAccess;
using System.Data.SqlClient;
using System.Data;
using ResidentbBO;
namespace ResidentsBL
{
    public class ResidentPropertyTypeBL
    {
        public List<ResidentPropertyTypeBO> LoadResidentPropertyType()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_residentPropertyType_load";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<ResidentPropertyTypeBO> lst = new List<ResidentPropertyTypeBO>();
          
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ResidentPropertyTypeBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        TypeName = dr["TypeName"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        CodeGen = dr["CodeGen"].ToString(),

                    });
                }

            }
            return lst;
        }
        public List<ResidentPropertyTypeBO> SaveResidentPropertyType(ResidentPropertyTypeBO pObjResidentPropertyTypeBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_residentPropertyType_insert";
            sqlCmd.Parameters.AddWithValue("@Code", pObjResidentPropertyTypeBO.Code);
            sqlCmd.Parameters.AddWithValue("@TypeName", pObjResidentPropertyTypeBO.TypeName);
            sqlCmd.Parameters.AddWithValue("@Description", pObjResidentPropertyTypeBO.Description);
            sqlCmd.Parameters.AddWithValue("@Status", pObjResidentPropertyTypeBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", pObjResidentPropertyTypeBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjResidentPropertyTypeBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<ResidentPropertyTypeBO> lst = new List<ResidentPropertyTypeBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ResidentPropertyTypeBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        TypeName = dr["TypeName"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        CodeGen = dr["CodeGen"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<ResidentPropertyTypeBO> UpdateResidentPropertyType(ResidentPropertyTypeBO pObjResidentPropertyTypeBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_residentPropertyType_Update";
            sqlCmd.Parameters.AddWithValue("@Id", pObjResidentPropertyTypeBO.Id);
            sqlCmd.Parameters.AddWithValue("@TypeName", pObjResidentPropertyTypeBO.TypeName);
            sqlCmd.Parameters.AddWithValue("@Code", pObjResidentPropertyTypeBO.Code);
            sqlCmd.Parameters.AddWithValue("@Description", pObjResidentPropertyTypeBO.Description);
            sqlCmd.Parameters.AddWithValue("@Status", pObjResidentPropertyTypeBO.Status);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", pObjResidentPropertyTypeBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", pObjResidentPropertyTypeBO.ModifiedDate);

            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<ResidentPropertyTypeBO> lst = new List<ResidentPropertyTypeBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ResidentPropertyTypeBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        TypeName = dr["TypeName"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        CodeGen = dr["CodeGen"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<ResidentPropertyTypeBO> DeleteResidentPropertyType(ResidentPropertyTypeBO pObjResidentPropertyTypeBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_residentPropertyType_delete";
            sqlCmd.Parameters.AddWithValue("@Id", pObjResidentPropertyTypeBO.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<ResidentPropertyTypeBO> lst = new List<ResidentPropertyTypeBO>();
          
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ResidentPropertyTypeBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<ResidentPropertyTypeBO> LoadResidentPropertyTypeById(ResidentPropertyTypeBO pObjResidentPropertyTypeBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_residentPropertyType_load_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", pObjResidentPropertyTypeBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<ResidentPropertyTypeBO> lst = new List<ResidentPropertyTypeBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ResidentPropertyTypeBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        TypeName = dr["TypeName"].ToString(),
                        Description = dr["Description"].ToString(),
                        Status = Convert.ToInt32(dr["Status"].ToString()),

                    });
                }

            }
            return lst;
        }

        public DataTable LoadActiveResidentPropertyType()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_residentPropertyType_load_active";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
          
            return dt;
        }

    }
}