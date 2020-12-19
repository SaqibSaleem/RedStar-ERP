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
    public class DocumentTypeBL
    {
        public List<DocumentTypeBO> LoadDocumentType()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_cms_document_type_load";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<DocumentTypeBO> lst = new List<DocumentTypeBO>();

            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new DocumentTypeBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        DocumentTypeName = dr["DocumentTypeName"].ToString(),
                        sStatus = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<DocumentTypeBO> SaveDocumentType(DocumentTypeBO pObjDocumentTypeBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_cms_document_type_insert";
            sqlCmd.Parameters.AddWithValue("@DocumentTypeName", pObjDocumentTypeBO.DocumentTypeName);
            sqlCmd.Parameters.AddWithValue("@Status", pObjDocumentTypeBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", pObjDocumentTypeBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjDocumentTypeBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<DocumentTypeBO> lst = new List<DocumentTypeBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new DocumentTypeBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        DocumentTypeName = dr["DocumentTypeName"].ToString(),
                        sStatus = dr["Status"].ToString(),

                    });
                }

            }
            return lst;
        }
        public List<DocumentTypeBO> UpdateDocumentType(DocumentTypeBO pObjDocumentTypeBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_cms_document_type_Update";
            sqlCmd.Parameters.AddWithValue("@Id", pObjDocumentTypeBO.Id);
            sqlCmd.Parameters.AddWithValue("@DocumentTypeName", pObjDocumentTypeBO.DocumentTypeName);
            sqlCmd.Parameters.AddWithValue("@Status", pObjDocumentTypeBO.Status);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", pObjDocumentTypeBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", pObjDocumentTypeBO.ModifiedDate);

            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<DocumentTypeBO> lst = new List<DocumentTypeBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new DocumentTypeBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        DocumentTypeName = dr["DocumentTypeName"].ToString(),
                        sStatus = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<DocumentTypeBO> DeleteDocumentType(DocumentTypeBO objDocumentTypeBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_cms_document_type_delete";
            sqlCmd.Parameters.AddWithValue("@Id", objDocumentTypeBO.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<DocumentTypeBO> lst = new List<DocumentTypeBO>();

            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new DocumentTypeBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<DocumentTypeBO> LoadDocumentTypeById(DocumentTypeBO objDocumentTypeBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_cms_document_type_load_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", objDocumentTypeBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<DocumentTypeBO> lst = new List<DocumentTypeBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new DocumentTypeBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        DocumentTypeName = dr["DocumentTypeName"].ToString(),
                        Status = Convert.ToInt32(dr["Status"].ToString()),
                    });
                }

            }
            return lst;
        }


    }
}