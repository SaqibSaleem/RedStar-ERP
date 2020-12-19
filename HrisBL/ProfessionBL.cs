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
    public class ProfessionBL
    {
        public List<ProfessionBO> LoadProfession()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_load_profession";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<ProfessionBO> lst = new List<ProfessionBO>();
         
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ProfessionBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        ProfessionName = dr["ProfessionName"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),

                    });
                }

            }
            return lst;
        }
        public List<ProfessionBO> SaveProfession(ProfessionBO pObjProfessionBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_insert_profession";

            sqlCmd.Parameters.AddWithValue("@ProfessionName", pObjProfessionBO.ProfessionName);
            sqlCmd.Parameters.AddWithValue("@Description", pObjProfessionBO.Description);
            sqlCmd.Parameters.AddWithValue("@Status", pObjProfessionBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", pObjProfessionBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjProfessionBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", pObjProfessionBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", pObjProfessionBO.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<ProfessionBO> lst = new List<ProfessionBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ProfessionBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        ProfessionName = dr["ProfessionName"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),

                    });
                }

            }
            return lst;
        }
        public List<ProfessionBO> UpdateProfession(ProfessionBO pObjProfessionBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_Update_profession";
            sqlCmd.Parameters.AddWithValue("@Id", pObjProfessionBO.Id);
            sqlCmd.Parameters.AddWithValue("@ProfessionName", pObjProfessionBO.ProfessionName);

            sqlCmd.Parameters.AddWithValue("@Description", pObjProfessionBO.Description);
            sqlCmd.Parameters.AddWithValue("@Status", pObjProfessionBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", pObjProfessionBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjProfessionBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", pObjProfessionBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", pObjProfessionBO.ModifiedDate);

            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<ProfessionBO> lst = new List<ProfessionBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ProfessionBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        ProfessionName = dr["ProfessionName"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<ProfessionBO> DeleteProfession(ProfessionBO pObjProfessionBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_delete_profession";
            sqlCmd.Parameters.AddWithValue("@Id", pObjProfessionBO.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<ProfessionBO> lst = new List<ProfessionBO>();
         
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ProfessionBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<ProfessionBO> LoadProfessionById(ProfessionBO pObjProfessionBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_load_profession_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", pObjProfessionBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<ProfessionBO> lst = new List<ProfessionBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ProfessionBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        ProfessionName = dr["ProfessionName"].ToString(),
                        Description = dr["Description"].ToString(),
                        Status = Convert.ToInt32(dr["Status"].ToString()),

                    });
                }

            }
            return lst;
        }
        public DataTable LoadActiveProfession()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_load_profession";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            return dt;
        }
    }
}