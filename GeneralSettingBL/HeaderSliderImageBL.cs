using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using DBConnect.Models.DL.DataAccess;
using System.Data.SqlClient;
using System.Data;
using GeneralSettingBO;

namespace GeneralSettingBL
{
    public class HeaderSliderImageBL
    {
        public List<HeaderSliderImageBO> LoadHeaderSliderImage()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_gen_setting_header_slider_images_load";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<HeaderSliderImageBO> lst = new List<HeaderSliderImageBO>();

            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new HeaderSliderImageBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Name = dr["Name"].ToString(),
                        Title = dr["Title"].ToString(),
                        ImagePath = dr["ImagePath"].ToString(),
                        sStatus = dr["Status"].ToString()


                    });
                }

            }
            return lst;
        }
        public List<HeaderSliderImageBO> SaveHeaderSliderImage(HeaderSliderImageBO objHeaderSliderImageBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_gen_setting_header_slider_images_insert";

            sqlCmd.Parameters.AddWithValue("@Name", objHeaderSliderImageBO.Name);
            sqlCmd.Parameters.AddWithValue("@Title", objHeaderSliderImageBO.Title);
            sqlCmd.Parameters.AddWithValue("@ImagePath", objHeaderSliderImageBO.ImagePath);
            sqlCmd.Parameters.AddWithValue("@Status", objHeaderSliderImageBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", objHeaderSliderImageBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", objHeaderSliderImageBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<HeaderSliderImageBO> lst = new List<HeaderSliderImageBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new HeaderSliderImageBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Name = dr["Name"].ToString(),
                        Title = dr["Title"].ToString(),
                        ImagePath = dr["ImagePath"].ToString(),
                        sStatus = dr["Status"].ToString()
                    });
                }

            }
            return lst;
        }
        public List<HeaderSliderImageBO> UpdateHeaderSliderImage(HeaderSliderImageBO objHeaderSliderImageBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_gen_setting_header_slider_images_update";
            sqlCmd.Parameters.AddWithValue("@Id", objHeaderSliderImageBO.Id);
            sqlCmd.Parameters.AddWithValue("@Name", objHeaderSliderImageBO.Name);
            sqlCmd.Parameters.AddWithValue("@Title", objHeaderSliderImageBO.Title);
            sqlCmd.Parameters.AddWithValue("@ImagePath", objHeaderSliderImageBO.ImagePath);
            sqlCmd.Parameters.AddWithValue("@Status", objHeaderSliderImageBO.Status);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", objHeaderSliderImageBO.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", objHeaderSliderImageBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<HeaderSliderImageBO> lst = new List<HeaderSliderImageBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new HeaderSliderImageBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Name = dr["Name"].ToString(),
                        Title = dr["Title"].ToString(),
                        ImagePath = dr["ImagePath"].ToString(),
                        sStatus = dr["Status"].ToString()

                    });
                }

            }
            return lst;
        }
        public List<HeaderSliderImageBO> DeleteHeaderSliderImage(HeaderSliderImageBO objHeaderSliderImageBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_gen_setting_header_slider_images_delete";
            sqlCmd.Parameters.AddWithValue("@Id", objHeaderSliderImageBO.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<HeaderSliderImageBO> lst = new List<HeaderSliderImageBO>();

            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new HeaderSliderImageBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<HeaderSliderImageBO> LoadHeaderSliderImageById(HeaderSliderImageBO objHeaderSliderImageBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_gen_setting_header_slider_images_load_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", objHeaderSliderImageBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<HeaderSliderImageBO> lst = new List<HeaderSliderImageBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new HeaderSliderImageBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Name = dr["Name"].ToString(),
                        Title = dr["Title"].ToString(),
                        ImagePath = dr["ImagePath"].ToString(),
                        Status = Convert.ToInt32(dr["Status"].ToString())
                    });
                }

            }
            return lst;
        }
    }
}