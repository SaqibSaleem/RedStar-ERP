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
    public class EcommFaqBL
    {
        public List<EcommFaqBO> LoadEcommFaq()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_Ecomm_faqs_load";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<EcommFaqBO> lst = new List<EcommFaqBO>();

            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new EcommFaqBO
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
        public List<EcommFaqBO> SaveEcommFaq(EcommFaqBO pObjEcommFaqBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_Ecomm_faqs_insert";
            sqlCmd.Parameters.AddWithValue("@Question", pObjEcommFaqBO.Question);
            sqlCmd.Parameters.AddWithValue("@QuestionAnswer", pObjEcommFaqBO.QuestionAnswer);
            sqlCmd.Parameters.AddWithValue("@Status", pObjEcommFaqBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", pObjEcommFaqBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjEcommFaqBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<EcommFaqBO> lst = new List<EcommFaqBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new EcommFaqBO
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
        public List<EcommFaqBO> UpdateEcommFaq(EcommFaqBO pObjEcommFaqBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_Ecomm_faqs_Update";
            sqlCmd.Parameters.AddWithValue("@Id", pObjEcommFaqBO.Id);
            sqlCmd.Parameters.AddWithValue("@Question", pObjEcommFaqBO.Question);
            sqlCmd.Parameters.AddWithValue("@QuestionAnswer", pObjEcommFaqBO.QuestionAnswer);
            sqlCmd.Parameters.AddWithValue("@Status", pObjEcommFaqBO.Status);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", pObjEcommFaqBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", pObjEcommFaqBO.ModifiedDate);

            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<EcommFaqBO> lst = new List<EcommFaqBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new EcommFaqBO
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
        public List<EcommFaqBO> DeleteEcommFaq(EcommFaqBO pObjEcommFaqBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_ecomm_faqs_delete";
            sqlCmd.Parameters.AddWithValue("@Id", pObjEcommFaqBO.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<EcommFaqBO> lst = new List<EcommFaqBO>();

            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new EcommFaqBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<EcommFaqBO> LoadEcommFaqById(EcommFaqBO pObjEcommFaqBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_Ecomm_faqs_load_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", pObjEcommFaqBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<EcommFaqBO> lst = new List<EcommFaqBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new EcommFaqBO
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
        public DataTable LoadEcommFaqLookup()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_Ecomm_faq_lookup";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            return dt;
        }
    }
}