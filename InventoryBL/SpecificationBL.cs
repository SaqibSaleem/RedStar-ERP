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
    public class SpecificationBL
    {
        public List<SpecificationBO> LoadSpecification()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_specification_load";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<SpecificationBO> lst = new List<SpecificationBO>();

            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new SpecificationBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),

                    });
                }

            }
            return lst;
        }
        public List<SpecificationBO> SaveSpecification(SpecificationBO pObjSpecificationBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_specification_insert";
            sqlCmd.Parameters.AddWithValue("@Name", pObjSpecificationBO.Name);
            sqlCmd.Parameters.AddWithValue("@Description", pObjSpecificationBO.Description);
            sqlCmd.Parameters.AddWithValue("@Status", pObjSpecificationBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", pObjSpecificationBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjSpecificationBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<SpecificationBO> lst = new List<SpecificationBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new SpecificationBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),

                    });
                }

            }
            return lst;
        }
        public List<SpecificationBO> UpdateSpecification(SpecificationBO pObjSpecificationBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_specification_Update";
            sqlCmd.Parameters.AddWithValue("@Id", pObjSpecificationBO.Id);
            sqlCmd.Parameters.AddWithValue("@Name", pObjSpecificationBO.Name);
            sqlCmd.Parameters.AddWithValue("@Description", pObjSpecificationBO.Description);
            sqlCmd.Parameters.AddWithValue("@Status", pObjSpecificationBO.Status);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", pObjSpecificationBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", pObjSpecificationBO.ModifiedDate);

            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<SpecificationBO> lst = new List<SpecificationBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new SpecificationBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<SpecificationBO> DeleteSpecification(SpecificationBO pObjSpecificationBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_specification_delete";
            sqlCmd.Parameters.AddWithValue("@Id", pObjSpecificationBO.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<SpecificationBO> lst = new List<SpecificationBO>();

            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new SpecificationBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<SpecificationBO> LoadSpecificationById(SpecificationBO pObjSpecificationBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_specification_load_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", pObjSpecificationBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<SpecificationBO> lst = new List<SpecificationBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new SpecificationBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),
                        Status = Convert.ToInt32(dr["Status"].ToString()),

                    });
                }

            }
            return lst;
        }
    }
}