using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using SecurityBO;
using System.Data;
using System.Data.SqlClient;
using DBConnect.Models.DL.DataAccess;

namespace SecurityBL
{
    public class UserBL
    {
        public DataTable GetUserLogin(Users pObjUsers)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_sec_validate_user_login";
            sqlCmd.Parameters.AddWithValue("@UserName", pObjUsers.UserName);
            sqlCmd.Parameters.AddWithValue("@UserPassword", pObjUsers.UserPassword);
            sqlCmd.Parameters.AddWithValue("@Status", pObjUsers.Status);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            return dt;
        }
        public List<Users> GetUserLoginMobileApp(Users pObjUsers)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_sec_validate_user_login";
            sqlCmd.Parameters.AddWithValue("@UserName", pObjUsers.UserName);
            sqlCmd.Parameters.AddWithValue("@UserPassword", pObjUsers.UserPassword);
            sqlCmd.Parameters.AddWithValue("@Status", pObjUsers.Status);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<Users> lst = new List<Users>();
            if (dt.Rows.Count>0)
            {
                lst.Add(new Users
                {
                    Id = Convert.ToInt32(dt.Rows[0]["Id"].ToString()),
                    UserName= dt.Rows[0]["UserName"].ToString(),
                    ZoneId = Convert.ToInt32(dt.Rows[0]["ZoneId"].ToString()),
                });
            }
            else
            {
                lst.Add(new Users
                {
                    Id = 0,
                    UserName = "",
                    ZoneId = 0,
                });
            }
            return lst;
        }

        public List<Users> LoadUser()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_sec_load_users";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<Users> lst = new List<Users>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new Users
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        UserName = dr["UserName"].ToString(),
                        UserPassword = dr["UserPassword"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        ZoneName = dr["ZoneName"].ToString(),
                        ZoneId = Convert.ToInt32(dr["ZoneId"].ToString())
                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<Users> SaveUser(Users objUsers)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_insert_sec_users";

            sqlCmd.Parameters.AddWithValue("@ZoneId", objUsers.ZoneId);
            sqlCmd.Parameters.AddWithValue("@UserName", objUsers.UserName);
            sqlCmd.Parameters.AddWithValue("@UserPassword", objUsers.UserPassword);
            sqlCmd.Parameters.AddWithValue("@Status", objUsers.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", objUsers.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", objUsers.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", objUsers.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", objUsers.ModifiedDateTime);
            sqlCmd.Parameters.AddWithValue("@ZoneName", objUsers.ZoneName);
            sqlCmd.Parameters.AddWithValue("@BranchId", objUsers.BranchId);
            sqlCmd.Parameters.AddWithValue("@BranchName", objUsers.BranchName);

            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<Users> lst = new List<Users>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new Users
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        UserName = dr["UserName"].ToString(),
                        UserPassword = dr["UserPassword"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        ZoneName = dr["ZoneName"].ToString(),
                        ZoneId = Convert.ToInt32(dr["ZoneId"].ToString())
                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<Users> UpdateUsers(Users objUsers)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_sec_Update_user";
            sqlCmd.Parameters.AddWithValue("@Id", objUsers.Id);
            sqlCmd.Parameters.AddWithValue("@ZoneId", objUsers.ZoneId);
            sqlCmd.Parameters.AddWithValue("@UserName", objUsers.UserName);
            sqlCmd.Parameters.AddWithValue("@UserPassword", objUsers.UserPassword);
            sqlCmd.Parameters.AddWithValue("@Status", objUsers.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", objUsers.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", objUsers.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", objUsers.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", objUsers.ModifiedDateTime);
            sqlCmd.Parameters.AddWithValue("@ZoneName", objUsers.ZoneName);
            sqlCmd.Parameters.AddWithValue("@BranchId", objUsers.BranchId);
            sqlCmd.Parameters.AddWithValue("@BranchName", objUsers.BranchName);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<Users> lst = new List<Users>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new Users
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        UserName = dr["UserName"].ToString(),
                        UserPassword = dr["UserPassword"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        ZoneName = dr["ZoneName"].ToString(),
                        ZoneId = Convert.ToInt32(dr["ZoneId"].ToString())
                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<Users> DeleteUsers(Users objUsers)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_sec_delete_users";
            sqlCmd.Parameters.AddWithValue("@Id", objUsers.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<Users> lst = new List<Users>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new Users
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<Users> LoadUsersById(Users objUsers)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_sec_load_user_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", objUsers.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<Users> lst = new List<Users>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new Users
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        UserName = dr["UserName"].ToString(),
                        UserPassword = dr["UserPassword"].ToString(),
                        Status = Convert.ToInt32(dr["Status"].ToString()),
                        ZoneName = dr["ZoneName"].ToString(),
                        ZoneId = Convert.ToInt32(dr["ZoneId"].ToString()),
                        BranchId = Convert.ToInt32(dr["BranchId"].ToString()),
                        BranchName = dr["BranchName"].ToString()
                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
       
    }
}