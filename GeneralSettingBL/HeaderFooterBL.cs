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
                        LinkImage1 = dr["LinkImage1"].ToString(),
                        LinkImage2 = dr["LinkImage2"].ToString(),
                        LinkImage3 = dr["LinkImage3"].ToString(),
                        OfficeTiming = dr["OfficeTiming"].ToString(),
                        Location = dr["Location"].ToString(),
                        Email = dr["Email"].ToString(),
                        PhonNo = dr["PhonNo"].ToString(),
                        sStatus = dr["Status"].ToString()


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
            sqlCmd.Parameters.AddWithValue("@LinkImage1", objHeaderFooterBO.LinkImage1);
            sqlCmd.Parameters.AddWithValue("@LinkImage2", objHeaderFooterBO.LinkImage2);
            sqlCmd.Parameters.AddWithValue("@LinkImage3", objHeaderFooterBO.LinkImage3);
            sqlCmd.Parameters.AddWithValue("@OfficeTiming", objHeaderFooterBO.OfficeTiming);
            sqlCmd.Parameters.AddWithValue("@Location", objHeaderFooterBO.Location);
            sqlCmd.Parameters.AddWithValue("@Email", objHeaderFooterBO.Email);
            sqlCmd.Parameters.AddWithValue("@PhoneNo", objHeaderFooterBO.PhonNo);
            sqlCmd.Parameters.AddWithValue("@Status", objHeaderFooterBO.Status);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", objHeaderFooterBO.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", objHeaderFooterBO.ModifiedBy);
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
                        LinkImage1 = dr["LinkImage1"].ToString(),
                        LinkImage2 = dr["LinkImage2"].ToString(),
                        LinkImage3 = dr["LinkImage3"].ToString(),
                        OfficeTiming = dr["OfficeTiming"].ToString(),
                        Location = dr["Location"].ToString(),
                        Email = dr["Email"].ToString(),
                        PhonNo = dr["PhonNo"].ToString(),
                        sStatus = dr["Status"].ToString()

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
                        LinkImage1 = dr["LinkImage1"].ToString(),
                        LinkImage2 = dr["LinkImage2"].ToString(),
                        LinkImage3 = dr["LinkImage3"].ToString(),
                        OfficeTiming = dr["OfficeTiming"].ToString(),
                        Location = dr["Location"].ToString(),
                        Email = dr["Email"].ToString(),
                        PhonNo = dr["PhonNo"].ToString(),
                        Status = Convert.ToInt32(dr["Status"].ToString())
                    });
                }

            }
            return lst;
        }
    }
}