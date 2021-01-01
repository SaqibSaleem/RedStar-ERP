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
    public class HeaderFooterBL
    {
        public List<HeaderFooterBO> LoadHeaderFooter()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_gen_setting_header_footer_load";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<HeaderFooterBO> lst = new List<HeaderFooterBO>();

            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new HeaderFooterBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        FaceBookUrl = dr["FaceBookUrl"].ToString(),
                        TwitterUrl = dr["TwitterUrl"].ToString(),
                        YoutubeUrl = dr["YoutubeUrl"].ToString(),
                        OfficeTiming = dr["OfficeTiming"].ToString(),
                        Location = dr["Location"].ToString(),
                        Email = dr["Email"].ToString(),
                        PhonNo = dr["PhonNo"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        Title = dr["Title"].ToString(),
                        SubTitle = dr["SubTitle"].ToString()


                    });
                }

            }
            return lst;
        }
        public List<HeaderFooterBO> UpdateHeaderFooter(HeaderFooterBO objHeaderFooterBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_gen_setting_header_footer_update";
            sqlCmd.Parameters.AddWithValue("@Id", objHeaderFooterBO.Id);
            sqlCmd.Parameters.AddWithValue("@FaceBookUrl", objHeaderFooterBO.FaceBookUrl);
            sqlCmd.Parameters.AddWithValue("@TwitterUrl", objHeaderFooterBO.TwitterUrl);
            sqlCmd.Parameters.AddWithValue("@YoutubeUrl", objHeaderFooterBO.YoutubeUrl);
            sqlCmd.Parameters.AddWithValue("@OfficeTiming", objHeaderFooterBO.OfficeTiming);
            sqlCmd.Parameters.AddWithValue("@Location", objHeaderFooterBO.Location);
            sqlCmd.Parameters.AddWithValue("@Email", objHeaderFooterBO.Email);
            sqlCmd.Parameters.AddWithValue("@PhoneNo", objHeaderFooterBO.PhonNo);
            sqlCmd.Parameters.AddWithValue("@Status", objHeaderFooterBO.Status);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", objHeaderFooterBO.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", objHeaderFooterBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@Title", objHeaderFooterBO.Title);
            sqlCmd.Parameters.AddWithValue("@SubTitle", objHeaderFooterBO.SubTitle);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<HeaderFooterBO> lst = new List<HeaderFooterBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new HeaderFooterBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        FaceBookUrl = dr["FaceBookUrl"].ToString(),
                        TwitterUrl = dr["TwitterUrl"].ToString(),
                        YoutubeUrl = dr["YoutubeUrl"].ToString(),
                        OfficeTiming = dr["OfficeTiming"].ToString(),
                        Location = dr["Location"].ToString(),
                        Email = dr["Email"].ToString(),
                        PhonNo = dr["PhonNo"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        Title = dr["Title"].ToString(),
                        SubTitle = dr["SubTitle"].ToString()

                    });
                }

            }
            return lst;
        }
        public List<HeaderFooterBO> LoadHeaderFooterById(HeaderFooterBO objHeaderFooterBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_gen_setting_header_footer_load_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", objHeaderFooterBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<HeaderFooterBO> lst = new List<HeaderFooterBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new HeaderFooterBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        FaceBookUrl = dr["FaceBookUrl"].ToString(),
                        TwitterUrl = dr["TwitterUrl"].ToString(),
                        YoutubeUrl = dr["YoutubeUrl"].ToString(),
                        OfficeTiming = dr["OfficeTiming"].ToString(),
                        Location = dr["Location"].ToString(),
                        Email = dr["Email"].ToString(),
                        PhonNo = dr["PhonNo"].ToString(),
                        Status =Convert.ToInt32(dr["Status"].ToString()),
                        Title = dr["Title"].ToString(),
                        SubTitle = dr["SubTitle"].ToString()
                    });
                }

            }
            return lst;
        }
    }
}