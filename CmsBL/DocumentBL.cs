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
    public class DocumentBL
    {
        public List<DocumentBO> LoadDocument()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_cms_documents_load";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<DocumentBO> lst = new List<DocumentBO>();

            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new DocumentBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        DocumentName = dr["DocumentName"].ToString(),
                        DocumentUrl = dr["DocumentUrl"].ToString(),
                        DocumentTypeId = Convert.ToInt32(dr["DocumentTypeId"].ToString()),
                        DocumentTypeName = dr["DocumentTypeName"].ToString(),
                        sStatus = dr["Status"].ToString()


                    });
                }

            }
            return lst;
        }
        public List<DocumentBO> SaveDocument(DocumentBO objDocumentBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_cms_documents_insert";

            sqlCmd.Parameters.AddWithValue("@DocumentName", objDocumentBO.DocumentName);
            sqlCmd.Parameters.AddWithValue("@DocumentUrl", objDocumentBO.DocumentUrl);
            sqlCmd.Parameters.AddWithValue("@DocumentTypeId", objDocumentBO.DocumentTypeId);
            sqlCmd.Parameters.AddWithValue("@DocumentTypeName", objDocumentBO.DocumentTypeName);
            sqlCmd.Parameters.AddWithValue("@Status", objDocumentBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", objDocumentBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", objDocumentBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<DocumentBO> lst = new List<DocumentBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new DocumentBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        DocumentName = dr["DocumentName"].ToString(),
                        DocumentUrl = dr["DocumentUrl"].ToString(),
                        DocumentTypeId = Convert.ToInt32(dr["DocumentTypeId"].ToString()),
                        DocumentTypeName = dr["DocumentTypeName"].ToString(),
                        sStatus = dr["Status"].ToString()
                    });
                }

            }
            return lst;
        }
        public List<DocumentBO> UpdateDocument(DocumentBO objDocumentBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_cms_documents_update";
            sqlCmd.Parameters.AddWithValue("@Id", objDocumentBO.Id);
            sqlCmd.Parameters.AddWithValue("@DocumentName", objDocumentBO.DocumentName);
            sqlCmd.Parameters.AddWithValue("@DocumentUrl", objDocumentBO.DocumentUrl);
            sqlCmd.Parameters.AddWithValue("@DocumentTypeId", objDocumentBO.DocumentTypeId);
            sqlCmd.Parameters.AddWithValue("@DocumentTypeName", objDocumentBO.DocumentTypeName);
            sqlCmd.Parameters.AddWithValue("@Status", objDocumentBO.Status);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", objDocumentBO.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", objDocumentBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<DocumentBO> lst = new List<DocumentBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new DocumentBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        DocumentName = dr["DocumentName"].ToString(),
                        DocumentUrl = dr["DocumentUrl"].ToString(),
                        DocumentTypeId = Convert.ToInt32(dr["DocumentTypeId"].ToString()),
                        DocumentTypeName = dr["DocumentTypeName"].ToString(),
                        sStatus = dr["Status"].ToString()

                    });
                }

            }
            return lst;
        }
        public List<DocumentBO> DeleteDocument(DocumentBO objDocumentBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_cms_documents_delete";
            sqlCmd.Parameters.AddWithValue("@Id", objDocumentBO.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<DocumentBO> lst = new List<DocumentBO>();

            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new DocumentBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<DocumentBO> LoadDocumentById(DocumentBO objDocumentBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_cms_documents_load_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", objDocumentBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<DocumentBO> lst = new List<DocumentBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new DocumentBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        DocumentName = dr["DocumentName"].ToString(),
                        DocumentUrl = dr["DocumentUrl"].ToString(),
                        DocumentTypeId = Convert.ToInt32(dr["DocumentTypeId"].ToString()),
                        DocumentTypeName = dr["DocumentTypeName"].ToString(),
                        Status = Convert.ToInt32(dr["Status"].ToString())
                    });
                }

            }
            return lst;
        }
        public DataSet LoadDocumentLookup()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataSet ds = new DataSet();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_cms_documents_lookup";
            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);

            objMSSQLDBHandler.Close();
            return ds;
        }
    }
}