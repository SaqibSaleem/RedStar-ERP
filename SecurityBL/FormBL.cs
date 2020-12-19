using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using SecurityBO;
using DBConnect.Models.DL.DataAccess;
using System.Data.SqlClient;
using System.Data;

namespace SecurityBL
{
    public class FormBL
    {
        public List<FormsBO> LoadForm()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_load_sec_forms";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<FormsBO> lst = new List<FormsBO>();
         
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new FormsBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        FormName = dr["FormName"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),

                    });
                }

            }
            return lst;
        }
        public List<FormsBO> SaveForm(FormsBO pObjFormsBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_sec_insert_forms";

            sqlCmd.Parameters.AddWithValue("@FormName", pObjFormsBO.FormName);
            sqlCmd.Parameters.AddWithValue("@Description", pObjFormsBO.Description);
            sqlCmd.Parameters.AddWithValue("@Status", pObjFormsBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjFormsBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<FormsBO> lst = new List<FormsBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new FormsBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        FormName = dr["FormName"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),

                    });
                }

            }
            return lst;
        }
        public List<FormsBO> UpdateForm(FormsBO pObjFormsBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_sec_Update_form";
            sqlCmd.Parameters.AddWithValue("@Id", pObjFormsBO.Id);
            sqlCmd.Parameters.AddWithValue("@FormName", pObjFormsBO.FormName);
            sqlCmd.Parameters.AddWithValue("@Description", pObjFormsBO.Description);
            sqlCmd.Parameters.AddWithValue("@Status", pObjFormsBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjFormsBO.CreatedDate);

            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<FormsBO> lst = new List<FormsBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new FormsBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        FormName = dr["FormName"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<FormsBO> DeleteForm(FormsBO pObjFormsBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_delete_sec_forms";
            sqlCmd.Parameters.AddWithValue("@Id", pObjFormsBO.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<FormsBO> lst = new List<FormsBO>();
      
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new FormsBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<FormsBO> LoadFormById(FormsBO pObjFormsBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_load_sec_forms_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", pObjFormsBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<FormsBO> lst = new List<FormsBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new FormsBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        FormName = dr["FormName"].ToString(),
                        Description = dr["Description"].ToString(),
                        Status = Convert.ToInt32(dr["Status"].ToString()),

                    });
                }

            }
            return lst;
        }
        public DataTable LoadActiveForms()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_load_sec_forms";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            return dt;
        }
    }
}