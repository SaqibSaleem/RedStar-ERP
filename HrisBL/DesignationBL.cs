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
    public class DesignationBL
    {
        public List<Designation> LoadDesignation()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_load_designation";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<Designation> lst = new List<Designation>();
           
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new Designation
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        DesgnationName = dr["DesgnationName"].ToString(),
                        Description = dr["Description"].ToString(),
                        sSalDeduction = dr["SalDeduction"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        OrderDes = Convert.ToInt32(dr["OrderDes"].ToString()),
                        CodeGen = dr["CodeGen"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<Designation> SaveDesignation(Designation objDesignation)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_att_insert_designation";

            sqlCmd.Parameters.AddWithValue("@Code", objDesignation.Code);
            sqlCmd.Parameters.AddWithValue("@DesgnationName", objDesignation.DesgnationName);
            sqlCmd.Parameters.AddWithValue("@Description", objDesignation.Description);
            sqlCmd.Parameters.AddWithValue("@Status", objDesignation.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", objDesignation.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", objDesignation.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", objDesignation.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", objDesignation.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@SalDeduction", objDesignation.SalDeduction);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            sqlCmd.Parameters.AddWithValue("@OrderDes", objDesignation.OrderDes);

            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<Designation> lst = new List<Designation>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new Designation
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        DesgnationName = dr["DesgnationName"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        //SalDeduction = Convert.ToInt32(dr["SalDeduction"].ToString()),
                        sSalDeduction = dr["SalDeduction"].ToString(),
                        CreatedBy = Convert.ToInt32(dr["CreatedBy"].ToString()),
                        ModifiedBy = Convert.ToInt32(dr["ModifiedBy"].ToString()),
                        ModifiedDate = Convert.ToDateTime(dr["ModifiedDate"].ToString()),
                        CreatedDate = Convert.ToDateTime(dr["CreatedDate"].ToString()),
                        OrderDes = Convert.ToInt32(dr["OrderDes"].ToString()),
                        CodeGen = dr["CodeGen"].ToString(),
                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<Designation> UpdateDesignation(Designation objDesignation)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_att_update_Designation";
            sqlCmd.Parameters.AddWithValue("@Id", objDesignation.Id);
            sqlCmd.Parameters.AddWithValue("@Code", objDesignation.Code);
            sqlCmd.Parameters.AddWithValue("@DesgnationName", objDesignation.DesgnationName);
            sqlCmd.Parameters.AddWithValue("@Description", objDesignation.Description);
            sqlCmd.Parameters.AddWithValue("@Status", objDesignation.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", objDesignation.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", objDesignation.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", objDesignation.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", objDesignation.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@OrderDes", objDesignation.OrderDes);
            sqlCmd.Parameters.AddWithValue("@SalDeduction", objDesignation.SalDeduction);

            ;
            //sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<Designation> lst = new List<Designation>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new Designation
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        DesgnationName = dr["DesgnationName"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        //SalDeduction = Convert.ToInt32(dr["SalDeduction"].ToString()),
                        sSalDeduction = dr["SalDeduction"].ToString(),
                        //CreatedBy = Convert.ToInt32(dr["CreatedBy"].ToString()),
                        //ModifiedBy = Convert.ToInt32(dr["ModifiedBy"].ToString()),
                        //ModifiedDate = Convert.ToDateTime(dr["ModifiedDate"].ToString()),
                        //CreatedDate = Convert.ToDateTime(dr["CreatedDate"].ToString()),
                        OrderDes = Convert.ToInt32(dr["OrderDes"].ToString()),
                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<Designation> DeleteDesignation(Designation objDesignation)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_delete_Designation";
            sqlCmd.Parameters.AddWithValue("@Id", objDesignation.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<Designation> lst = new List<Designation>();
     
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new Designation
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<Designation> LoadDesignationById(Designation objDesignation)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_hr_att_load_Designation_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", objDesignation.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<Designation> lst = new List<Designation>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new Designation
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        DesgnationName = dr["DesgnationName"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        sSalDeduction = dr["SalDeduction"].ToString(),
                        SalDeduction = Convert.ToInt32(dr["SalDeduction"].ToString()),
                        OrderDes = Convert.ToInt32(dr["OrderDes"].ToString()),
                        Status = Convert.ToInt32(dr["Status"].ToString()),
                    });
                }

            }
            return lst;
        }

    }
}