using DBConnect.Models.DL.DataAccess;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using CmsBO;
using System.Data;

namespace CmsBL
{
    public class CMSTypeBL
    {
        //  SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
        //   DBHandler objDBHandler = new DBHandler();
        public DataTable LoadCMSTypePage()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_cms_load_type";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            return dt;
        }
        public List<CMSType> LoadCMSType()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_cms_load_type";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<CMSType> lst = new List<CMSType>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new CMSType
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        // Status = dr["Status"].ToString(),
                    });
                }
                
            }
            return lst;
        }
        public List<CMSType> LoadCMSTypeById(CMSType objCMSType)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_cms_load_type_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", objCMSType.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
        
            objMSSQLDBHandler.Close();
            List<CMSType> lst = new List<CMSType>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new CMSType
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),
                        Status = Convert.ToInt32(dr["Status"].ToString()),
                        // Status = dr["Status"].ToString(),
                    });
                }
               
            }
            return lst;
        }
        public List<CMSType> SaveCMSType(CMSType objCMSType)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_cms_insert_type";
            sqlCmd.Parameters.AddWithValue("@Code", objCMSType.Code);
            sqlCmd.Parameters.AddWithValue("@Name", objCMSType.Name);
            sqlCmd.Parameters.AddWithValue("@Description", objCMSType.Description);
            sqlCmd.Parameters.AddWithValue("@Status", objCMSType.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", objCMSType.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", objCMSType.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", objCMSType.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", objCMSType.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus",1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<CMSType> lst = new List<CMSType>();
            objMSSQLDBHandler.Close();
            if(dt.Rows.Count>0)
            {
               
                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new CMSType
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code= dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        // Status = dr["Status"].ToString(),
                    });
                }
            //    if(Convert.ToInt64(dt.Rows[0][0].ToString())>0)
            //    {
            //        return true;
            //    }
            //    else
            //    {
            //        return false;   
            //    }
            }
            return lst;
        }
        public DataTable UpdateCMSType(CMSType objCMSType)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_cms_update_type";
            sqlCmd.Parameters.AddWithValue("@Id", objCMSType.Id);
            sqlCmd.Parameters.AddWithValue("@Code", objCMSType.Code);
            sqlCmd.Parameters.AddWithValue("@Name", objCMSType.Name);
            sqlCmd.Parameters.AddWithValue("@Description", objCMSType.Description);
            sqlCmd.Parameters.AddWithValue("@Status", objCMSType.Status);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", objCMSType.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", objCMSType.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            //if(dt.Rows.Count>0)
            //{
            //    if(Convert.ToInt64(dt.Rows[0][0].ToString())>0)
            //    {
            //        return true;
            //    }
            //    else
            //    {
            //        return false;   
            //    }
            //}
            return dt;
        }
        public List<CMSType> DeleteCMSType(CMSType objCMSType)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_cms_delete_type";
            sqlCmd.Parameters.AddWithValue("@Id", objCMSType.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<CMSType> lst = new List<CMSType>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new CMSType
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        
                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
    }
}