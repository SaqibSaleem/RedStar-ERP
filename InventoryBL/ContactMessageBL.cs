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
    }
}