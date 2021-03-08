using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using DBConnect.Models.DL.DataAccess;
using System.Data.SqlClient;
using System.Data;
using InventoryBO;


namespace InventoryBL
{
    public class ContactMessageBL
    {
        public List<ContactMessageBO> SaveContactMessage(ContactMessageBO pObjContactMessageBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_comm_contact_message_insert";
            sqlCmd.Parameters.AddWithValue("@Name", pObjContactMessageBO.Name);
            sqlCmd.Parameters.AddWithValue("@Status", pObjContactMessageBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjContactMessageBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@EmailAddress", pObjContactMessageBO.EmailAddress);
            sqlCmd.Parameters.AddWithValue("@Subject", pObjContactMessageBO.Subject);
            sqlCmd.Parameters.AddWithValue("@Message", pObjContactMessageBO.Message);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<ContactMessageBO> lst = new List<ContactMessageBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ContactMessageBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Name = dr["Name"].ToString(),
                        sStatus = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<ContactMessageBO> LoadECommContentType()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_Ecomm_Contact_Message_Load";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<ContactMessageBO> lst = new List<ContactMessageBO>();

            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ContactMessageBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        EmailAddress = dr["EmailAddress"].ToString(),
                        Name = dr["Name"].ToString(),
                        Subject = dr["Subject"].ToString(),
                        Message = dr["Message"].ToString(),
                        sStatus = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public DataSet LoadECommContentTypeById(ContactMessageBO objContactMessageBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataSet ds = new DataSet();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_Ecomm_Contact_Message_Load_by_id";
            sqlCmd.Parameters.AddWithValue("@Id", objContactMessageBO.Id);
            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);
            objMSSQLDBHandler.Close();
            return ds;
        }
        
        public List<ContactMessageBO> UpdateECommContentType(ContactMessageBO pObjContactMessageBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_comm_contact_message_update";
            sqlCmd.Parameters.AddWithValue("@Id", pObjContactMessageBO.Id);
            sqlCmd.Parameters.AddWithValue("@Reply", pObjContactMessageBO.Reply);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", pObjContactMessageBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", pObjContactMessageBO.ModifiedDate);

            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<ContactMessageBO> lst = new List<ContactMessageBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ContactMessageBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        EmailAddress = dr["EmailAddress"].ToString(),
                        Name = dr["Name"].ToString(),
                        Subject = dr["Subject"].ToString(),
                        Message = dr["Message"].ToString(),
                        sStatus = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
    }
}