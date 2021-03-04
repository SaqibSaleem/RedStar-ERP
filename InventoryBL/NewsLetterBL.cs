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
    public class NewsLetterBL
    {
        public List<NewsLetterBO> SaveNewsLetter(NewsLetterBO pObjNewsLetterBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_comm_app_newsletter_subscribe_insert";
            sqlCmd.Parameters.AddWithValue("@EmailAddress", pObjNewsLetterBO.EmailAddress);
            sqlCmd.Parameters.AddWithValue("@Status", pObjNewsLetterBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjNewsLetterBO.CreatedDate);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<NewsLetterBO> lst = new List<NewsLetterBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new NewsLetterBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        EmailAddress = dr["EmailAddress"].ToString(), 
                        sStatus = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
    }
}