using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using PayrollBO;
using DBConnect.Models.DL.DataAccess;
using System.Data.SqlClient;
using System.Data;
namespace PayrollBL
{
    public class AllowanceBL
    {
        public List<AllowanceBO> LoadAllowance()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_payroll_load_allowance";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<AllowanceBO> lst = new List<AllowanceBO>();
          
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new AllowanceBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        AllowanceName = dr["AllowanceName"].ToString(),
                        AllowanceCode = dr["AllowanceCode"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),

                    });
                }

            }
            return lst;
        }
        public List<AllowanceBO> SaveAllowance(AllowanceBO pObjAllowanceBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_payroll_insert_allowance";

            sqlCmd.Parameters.AddWithValue("@AllowanceName", pObjAllowanceBO.AllowanceName);
            sqlCmd.Parameters.AddWithValue("@AllowanceCode", pObjAllowanceBO.AllowanceCode);
            sqlCmd.Parameters.AddWithValue("@Description", pObjAllowanceBO.Description);
            sqlCmd.Parameters.AddWithValue("@Status", pObjAllowanceBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", pObjAllowanceBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjAllowanceBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", pObjAllowanceBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", pObjAllowanceBO.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<AllowanceBO> lst = new List<AllowanceBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new AllowanceBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        AllowanceName = dr["AllowanceName"].ToString(),
                        AllowanceCode= dr["AllowanceCode"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<AllowanceBO> UpdateAllowance(AllowanceBO pObjAllowanceBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_payroll_Update_allowance";
            sqlCmd.Parameters.AddWithValue("@Id", pObjAllowanceBO.Id);
            sqlCmd.Parameters.AddWithValue("@AllowanceName", pObjAllowanceBO.AllowanceName);
            sqlCmd.Parameters.AddWithValue("@AllowanceCode", pObjAllowanceBO.AllowanceCode);

            sqlCmd.Parameters.AddWithValue("@Description", pObjAllowanceBO.Description);
            sqlCmd.Parameters.AddWithValue("@Status", pObjAllowanceBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", pObjAllowanceBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjAllowanceBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", pObjAllowanceBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", pObjAllowanceBO.ModifiedDate);

            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<AllowanceBO> lst = new List<AllowanceBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new AllowanceBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        AllowanceName = dr["AllowanceName"].ToString(),
                        AllowanceCode = dr["AllowanceCode"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<AllowanceBO> DeleteAllowance(AllowanceBO pObjAllowanceBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_payroll_delete_allowance";
            sqlCmd.Parameters.AddWithValue("@Id", pObjAllowanceBO.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<AllowanceBO> lst = new List<AllowanceBO>();
         
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new AllowanceBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<AllowanceBO> LoadAllowanceById(AllowanceBO pObjAllowanceBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_payroll_load_allowance_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", pObjAllowanceBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<AllowanceBO> lst = new List<AllowanceBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new AllowanceBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        AllowanceCode = dr["AllowanceCode"].ToString(),
                        AllowanceName = dr["AllowanceName"].ToString(),
                        Description = dr["Description"].ToString(),
                        Status = Convert.ToInt32(dr["Status"].ToString()),

                    });
                }

            }
            return lst;
        }


    }
}