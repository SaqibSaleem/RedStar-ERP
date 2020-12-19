using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using HrisBO;
using DBConnect.Models.DL.DataAccess;
using System.Data.SqlClient;
using System.Data;

namespace HrisBL
{
    public class EmployeeShiftBL
    {
        public DataTable LoadDtEmployeeShiftByStatus(EmployeeShiftBO pObjEmployeeShiftBO)
        {
            DataSet ds = new DataSet();
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_load_employee_shift_by_status";
            sqlCmd.Parameters.AddWithValue("@Status", pObjEmployeeShiftBO.Status);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            return dt;
        }
        public DataSet LoadEmployeeShiftLookup()
        {
            DataSet ds = new DataSet();
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hris_load_employee_shift_lookup";
            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);
            objMSSQLDBHandler.Close();
            return ds;
        }
        public int SaveEmployeeShift(EmployeeShiftBO pObjEmployeeShiftBO,DataTable pDtEmployeeShift)
        {
            DataSet ds = new DataSet();
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_att_insert_employee_shift";
            sqlCmd.Parameters.AddWithValue("@Status", pObjEmployeeShiftBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjEmployeeShiftBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", pObjEmployeeShiftBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", pObjEmployeeShiftBO.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", pObjEmployeeShiftBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@type_employee_shift", pDtEmployeeShift);


            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count>0)
            {
                if(Convert.ToInt32(dt.Rows[0][0].ToString())==1)
                {
                    return 1;
                }
                else
                {
                    return 0;
                }
            }
            return 0;
        }
       
    }
}