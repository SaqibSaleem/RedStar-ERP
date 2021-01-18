using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using DBConnect.Models.DL.DataAccess;
using System.Data.SqlClient;
using System.Data;
using CmsBO;

namespace CmsBL
{
    public class FaqBL
    {
        public List<FaqBO> LoadFaq()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_cms_faqs_load";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<FaqBO> lst = new List<FaqBO>();

            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new FaqBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Question = dr["Question"].ToString(),
                        QuestionAnswer = dr["QuestionAnswer"].ToString(),
                        sStatus = dr["Status"].ToString(),

                    });
                }

            }
            return lst;
        }
        public List<FaqBO> SaveFaq(FaqBO pObjFaqBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_cms_faqs_insert";
            sqlCmd.Parameters.AddWithValue("@Question", pObjFaqBO.Question);
            sqlCmd.Parameters.AddWithValue("@QuestionAnswer", pObjFaqBO.QuestionAnswer);
            sqlCmd.Parameters.AddWithValue("@Status", pObjFaqBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", pObjFaqBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjFaqBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<FaqBO> lst = new List<FaqBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new FaqBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Question = dr["Question"].ToString(),
                        QuestionAnswer = dr["QuestionAnswer"].ToString(),
                        sStatus = dr["Status"].ToString(),

                    });
                }

            }
            return lst;
        }
        public List<FaqBO> UpdateFaq(FaqBO pObjFaqBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_cms_faqs_Update";
            sqlCmd.Parameters.AddWithValue("@Id", pObjFaqBO.Id);
            sqlCmd.Parameters.AddWithValue("@Question", pObjFaqBO.Question);
            sqlCmd.Parameters.AddWithValue("@QuestionAnswer", pObjFaqBO.QuestionAnswer);
            sqlCmd.Parameters.AddWithValue("@Status", pObjFaqBO.Status);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", pObjFaqBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", pObjFaqBO.ModifiedDate);

            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<FaqBO> lst = new List<FaqBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new FaqBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Question = dr["Question"].ToString(),
                        QuestionAnswer = dr["QuestionAnswer"].ToString(),
                        sStatus = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<FaqBO> DeleteFaq(FaqBO pObjFaqBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_cms_faqs_delete";
            sqlCmd.Parameters.AddWithValue("@Id", pObjFaqBO.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<FaqBO> lst = new List<FaqBO>();

            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new FaqBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<FaqBO> LoadFaqById(FaqBO pObjFaqBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_cms_faqs_load_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", pObjFaqBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<FaqBO> lst = new List<FaqBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new FaqBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Question = dr["Question"].ToString(),
                        QuestionAnswer = dr["QuestionAnswer"].ToString(),
                        Status = Convert.ToInt32(dr["Status"].ToString()),

                    });
                }

            }
            return lst;
        }
        public DataTable LoadFAQLookup()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_cms_faq_lookup";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            return dt;
        }
    }
}