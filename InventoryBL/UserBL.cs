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
    public class UserBL
    {
        //public List<UserBO> LoadExpense()
        //{
        //    SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
        //    DBHandler objDBHandler = new DBHandler();
        //    DataTable dt = new DataTable();
        //    SqlCommand sqlCmd = new SqlCommand();
        //    sqlCmd.CommandText = "usp_acct_expense_load";
        //    dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
        //    objMSSQLDBHandler.Close();
        //    List<UserBO> lst = new List<UserBO>();

        //    if (dt.Rows.Count > 0)
        //    {

        //        foreach (DataRow dr in dt.Rows)
        //        {
        //            lst.Add(new UserBO
        //            {
        //                Id = Convert.ToInt32(dr["Id"].ToString()),
        //                Code = dr["Code"].ToString(),
        //                ExpenseName = dr["ExpenseName"].ToString(),
        //                Description = dr["Description"].ToString(),
        //                sStatus = dr["Status"].ToString(),

        //            });
        //        }

        //    }
        //    return lst;
        //}
        public DataTable SaveUser(UserBO pObjUserBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_comm_users_insert";
            sqlCmd.Parameters.AddWithValue("@FirstName", pObjUserBO.FirstName);
            sqlCmd.Parameters.AddWithValue("@LastName", pObjUserBO.LastName);
            sqlCmd.Parameters.AddWithValue("@EmailAddress", pObjUserBO.EmailAddress);
            sqlCmd.Parameters.AddWithValue("@UserName", pObjUserBO.UserName);
            sqlCmd.Parameters.AddWithValue("@Password", pObjUserBO.Password);
            sqlCmd.Parameters.AddWithValue("@Role", pObjUserBO.Role);
            sqlCmd.Parameters.AddWithValue("@ProfilePicture", pObjUserBO.ProfilePicture);
            sqlCmd.Parameters.AddWithValue("@Status", pObjUserBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", pObjUserBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjUserBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            return dt;
        }
        //public List<UserBO> DeleteExpense(UserBO pObjUserBO)
        //{
        //    SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
        //    DBHandler objDBHandler = new DBHandler();
        //    DataTable dt = new DataTable();
        //    SqlCommand sqlCmd = new SqlCommand();
        //    sqlCmd.CommandText = "usp_acct_expense_delete";
        //    sqlCmd.Parameters.AddWithValue("@Id", pObjUserBO.Id);
        //    sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
        //    dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
        //    objMSSQLDBHandler.Close();
        //    List<UserBO> lst = new List<UserBO>();

        //    if (dt.Rows.Count > 0)
        //    {

        //        foreach (DataRow dr in dt.Rows)
        //        {
        //            lst.Add(new UserBO
        //            {
        //                Id = Convert.ToInt32(dr["Id"].ToString()),

        //                // Status = dr["Status"].ToString(),
        //            });
        //        }

        //    }
        //    return lst;
        //}
        //public List<UserBO> LoadExpenseById(UserBO pObjUserBO)
        //{
        //    SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
        //    DBHandler objDBHandler = new DBHandler();
        //    DataTable dt = new DataTable();
        //    SqlCommand sqlCmd = new SqlCommand();
        //    sqlCmd.CommandText = "usp_acct_expense_load_By_Id";
        //    sqlCmd.Parameters.AddWithValue("@Id", pObjUserBO.Id);
        //    dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

        //    objMSSQLDBHandler.Close();
        //    List<UserBO> lst = new List<UserBO>();
        //    if (dt.Rows.Count > 0)
        //    {

        //        foreach (DataRow dr in dt.Rows)
        //        {
        //            lst.Add(new UserBO
        //            {
        //                Id = Convert.ToInt32(dr["Id"].ToString()),
        //                Code = dr["Code"].ToString(),
        //                ExpenseName = dr["ExpenseName"].ToString(),
        //                Description = dr["Description"].ToString(),
        //                Status = Convert.ToInt32(dr["Status"].ToString()),

        //            });
        //        }

        //    }
        //    return lst;
        //}
        // Check Availability
        public List<UserBO> CheckUserInfo(UserBO pObjUserBO, string sFieldValue)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_comm_check_user_info";
            sqlCmd.Parameters.AddWithValue("@FieldName", sFieldValue);
            sqlCmd.Parameters.AddWithValue("@Status", pObjUserBO.Status);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<UserBO> lst = new List<UserBO>();
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new UserBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                    });
                }
            }
            else
            {
                lst.Add(new UserBO
                {
                    Id = 0,
                });
            }
            return lst;
        }
        public DataTable UserLogin(UserBO objUserBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_comm_user_login";
            sqlCmd.Parameters.AddWithValue("@EmailAddress", objUserBO.EmailAddress);
            sqlCmd.Parameters.AddWithValue("@Password", objUserBO.Password);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            return dt;
        }
        public DataSet LoadECommActiveAppSetting()
        {
            DataSet ds = new DataSet();
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_comm_app_setting_LookUp";
            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);
            objMSSQLDBHandler.Close();
            return ds;
            
        }
        public DataTable UpdateUser(UserBO pObjUserBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_comm_users_update";
            sqlCmd.Parameters.AddWithValue("@Id", pObjUserBO.Id);
            sqlCmd.Parameters.AddWithValue("@FirstName", pObjUserBO.FirstName);
            sqlCmd.Parameters.AddWithValue("@LastName", pObjUserBO.LastName);
            sqlCmd.Parameters.AddWithValue("@EmailAddress", pObjUserBO.EmailAddress);
            sqlCmd.Parameters.AddWithValue("@UserName", pObjUserBO.UserName);
            sqlCmd.Parameters.AddWithValue("@Password", pObjUserBO.Password);
            sqlCmd.Parameters.AddWithValue("@Role", pObjUserBO.Role);
            sqlCmd.Parameters.AddWithValue("@ProfilePicture", pObjUserBO.ProfilePicture);
            sqlCmd.Parameters.AddWithValue("@Status", pObjUserBO.Status);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", pObjUserBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", pObjUserBO.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            return dt;
        }
        public DataSet LoadUserById(UserBO objUserBO)
        {
            DataSet ds = new DataSet();
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_comm_users_load_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", objUserBO.Id);
            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);
            objMSSQLDBHandler.Close();
            return ds;
        }
        public List<UserBO> LoadUsers()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_Ecomm_Users_Load";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<UserBO> lst = new List<UserBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new UserBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        UserName = dr["UserName"].ToString(),
                        EmailAddress = dr["EmailAddress"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        rRole = dr["Role"].ToString(),
                    });
                }

            }
            return lst;
        }
        public DataSet LoadUserByIdAdmin(UserBO objUserBO)
        {
            DataSet ds = new DataSet();
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_comm_users_load_By_Id_admin";
            sqlCmd.Parameters.AddWithValue("@Id", objUserBO.Id);
            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);
            objMSSQLDBHandler.Close();
            return ds;
        }
    }
}