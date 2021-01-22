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
    public class EmployeeDocumentBL
    {
        public List<EmployeeDocumentBO> LoadEmployeeDocument()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_employee_document_load";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<EmployeeDocumentBO> lst = new List<EmployeeDocumentBO>();

            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new EmployeeDocumentBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        DocumentTitle = dr["DocumentTitle"].ToString(),
                        DocumentUrl1 = dr["DocumentUrl1"].ToString(),
                        EmployeeId = Convert.ToInt32(dr["EmployeeId"].ToString()),
                        EmployeeName = dr["EmployeeName"].ToString(),
                        sStatus = dr["Status"].ToString()


                    });
                }

            }
            return lst;
        }
        public DataTable SaveEmployeeDocument(EmployeeDocumentBO objEmployeeDocumentBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_employee_document_insert";

            sqlCmd.Parameters.AddWithValue("@DocumentTitle", objEmployeeDocumentBO.DocumentTitle);
            sqlCmd.Parameters.AddWithValue("@DocumentUrl1", objEmployeeDocumentBO.DocumentUrl1);
            sqlCmd.Parameters.AddWithValue("@DocumentUrl2", objEmployeeDocumentBO.DocumentUrl2);
            sqlCmd.Parameters.AddWithValue("@DocumentUrl3", objEmployeeDocumentBO.DocumentUrl3);
            sqlCmd.Parameters.AddWithValue("@DocumentUrl4", objEmployeeDocumentBO.DocumentUrl4);
            sqlCmd.Parameters.AddWithValue("@DocumentUrl5", objEmployeeDocumentBO.DocumentUrl5);
            sqlCmd.Parameters.AddWithValue("@EmployeeId", objEmployeeDocumentBO.EmployeeId);
            sqlCmd.Parameters.AddWithValue("@EmployeeName", objEmployeeDocumentBO.EmployeeName);
            sqlCmd.Parameters.AddWithValue("@Status", objEmployeeDocumentBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", objEmployeeDocumentBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", objEmployeeDocumentBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();

            return dt;
        }
        public List<EmployeeDocumentBO> LoadEmployeeDocumentById(EmployeeDocumentBO pObEmployeeDocumentBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_employee_document_load_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", pObEmployeeDocumentBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<EmployeeDocumentBO> lst = new List<EmployeeDocumentBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new EmployeeDocumentBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        DocumentTitle = dr["DocumentTitle"].ToString(),
                        DocumentUrl1 = dr["DocumentUrl1"].ToString(),
                        EmployeeId = Convert.ToInt32(dr["EmployeeId"].ToString()),
                        EmployeeName = dr["EmployeeName"].ToString(),
                        Status = Convert.ToInt32(dr["Status"].ToString()),
                        DocumentUrl2 = dr["DocumentUrl2"].ToString(),
                        DocumentUrl3 = dr["DocumentUrl3"].ToString(),
                        DocumentUrl4 = dr["DocumentUrl4"].ToString(),
                        DocumentUrl5 = dr["DocumentUrl5"].ToString(),

                    });
                }

            }
            return lst;
        }
        public DataSet LoadEmployeeDocumentLookUp(EmployeeDocumentBO objEmployeeDocumentBO)
        {
            DataSet ds = new DataSet();
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_employee_document_lookup";
            sqlCmd.Parameters.AddWithValue("@Id", objEmployeeDocumentBO.Id);

            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);
            objMSSQLDBHandler.Close();
            return ds;
        }
        public DataTable UpdateEmployeeDocument(EmployeeDocumentBO objEmployeeDocumentBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_employee_document_update";

            sqlCmd.Parameters.AddWithValue("@Id", objEmployeeDocumentBO.Id);
            sqlCmd.Parameters.AddWithValue("@DocumentTitle", objEmployeeDocumentBO.DocumentTitle);
            sqlCmd.Parameters.AddWithValue("@DocumentUrl1", objEmployeeDocumentBO.DocumentUrl1);
            sqlCmd.Parameters.AddWithValue("@DocumentUrl2", objEmployeeDocumentBO.DocumentUrl2);
            sqlCmd.Parameters.AddWithValue("@DocumentUrl3", objEmployeeDocumentBO.DocumentUrl3);
            sqlCmd.Parameters.AddWithValue("@DocumentUrl4", objEmployeeDocumentBO.DocumentUrl4);
            sqlCmd.Parameters.AddWithValue("@DocumentUrl5", objEmployeeDocumentBO.DocumentUrl5);
            sqlCmd.Parameters.AddWithValue("@Status", objEmployeeDocumentBO.Status);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", objEmployeeDocumentBO.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", objEmployeeDocumentBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();

            return dt;
        }
       
        public List<EmployeeDocumentBO> DeleteEmployeeDocument(EmployeeDocumentBO objEmployeeDocumentBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_employee_document_delete";
            sqlCmd.Parameters.AddWithValue("@Id", objEmployeeDocumentBO.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<EmployeeDocumentBO> lst = new List<EmployeeDocumentBO>();

            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new EmployeeDocumentBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public DataSet LoadEmployeeDocumentLookup()
        {
            DataSet ds = new DataSet();
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_employee_document_lookup";
            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);
            objMSSQLDBHandler.Close();
            return ds;
        }
    }
}