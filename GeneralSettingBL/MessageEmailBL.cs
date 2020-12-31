using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using GeneralSettingBO;
using DBConnect.Models.DL.DataAccess;
using System.Data.SqlClient;
using System.Data;
namespace GeneralSettingBL
{
    public class MessageEmailBL
    {
        public List<MessageEmailBO> LoadMessageEmail()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_gen_setting_msg_email_body_load";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<MessageEmailBO> lst = new List<MessageEmailBO>();

            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new MessageEmailBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Headig = dr["Headig"].ToString(),
                        Detail = dr["Detail"].ToString(),
                        MsgType = dr["MsgType"].ToString(),
                        sStatus = dr["Status"].ToString(),

                    });
                }

            }
            return lst;
        }
        public List<MessageEmailBO> SaveMessageEmail(MessageEmailBO pObjMessageEmailBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_gen_setting_msg_email_body_insert";

            sqlCmd.Parameters.AddWithValue("@Headig", pObjMessageEmailBO.Headig);
            sqlCmd.Parameters.AddWithValue("@Detail", pObjMessageEmailBO.Detail);
            sqlCmd.Parameters.AddWithValue("@MsgType", pObjMessageEmailBO.MsgType);
            sqlCmd.Parameters.AddWithValue("@Status", pObjMessageEmailBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", pObjMessageEmailBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjMessageEmailBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<MessageEmailBO> lst = new List<MessageEmailBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new MessageEmailBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Headig = dr["Headig"].ToString(),
                        Detail = dr["Detail"].ToString(),
                        MsgType = dr["MsgType"].ToString(),
                        sStatus = dr["Status"].ToString(),

                    });
                }

            }
            return lst;
        }
        public List<MessageEmailBO> UpdateMessageEmail(MessageEmailBO pObjMessageEmailBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_gen_setting_msg_email_body_Update";
            sqlCmd.Parameters.AddWithValue("@Id", pObjMessageEmailBO.Id);
            sqlCmd.Parameters.AddWithValue("@Headig", pObjMessageEmailBO.Headig);
            sqlCmd.Parameters.AddWithValue("@Detail", pObjMessageEmailBO.Detail);
            sqlCmd.Parameters.AddWithValue("@MsgType", pObjMessageEmailBO.MsgType);
            sqlCmd.Parameters.AddWithValue("@Status", pObjMessageEmailBO.Status);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", pObjMessageEmailBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", pObjMessageEmailBO.ModifiedDate);

            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<MessageEmailBO> lst = new List<MessageEmailBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new MessageEmailBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Headig = dr["Headig"].ToString(),
                        Detail = dr["Detail"].ToString(),
                        MsgType = dr["MsgType"].ToString(),
                        sStatus = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<MessageEmailBO> DeleteMessageEmail(MessageEmailBO pObjMessageEmailBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_gen_setting_msg_email_body_delete";
            sqlCmd.Parameters.AddWithValue("@Id", pObjMessageEmailBO.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<MessageEmailBO> lst = new List<MessageEmailBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new MessageEmailBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<MessageEmailBO> LoadMessageEmailById(MessageEmailBO pObjMessageEmailBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_gen_setting_msg_email_body_load_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", pObjMessageEmailBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<MessageEmailBO> lst = new List<MessageEmailBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new MessageEmailBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Headig = dr["Headig"].ToString(),
                        Detail = dr["Detail"].ToString(),
                        MsgType = dr["MsgType"].ToString(),
                        Status = Convert.ToInt32(dr["Status"].ToString()),

                    });
                }

            }
            return lst;
        }

    }
}