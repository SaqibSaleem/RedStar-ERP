using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using DBConnect.Models.DL.DataAccess;
using System.Data.SqlClient;
using System.Data;
using GeneralSettingBO;
using DBConnect;
using Dapper;

namespace GeneralSettingBL
{
    public class AppHeaderSliderImageBL
    {
        public SqlConnection con;
        //To Handle connection related activities      
        private void connection()
        {
            // string constr = ConfigurationManager.ConnectionStrings["SqlConn"].ToString();
            con = new SqlConnection(@"server=" + Common.strLocalDBHost + ";database=" + Common.strLocalDBName + ";uid=" + Common.strLocalDBUser + ";pwd=" + Common.strLocalDBPassword);
            // con = new SqlConnection(constr);

        }
        public List<AppHeaderSliderImageBO> SaveAppHeaderSliderImage(AppHeaderSliderImageBO pObjAppHeaderSliderImageBO)
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                parameter.Add("@Name", pObjAppHeaderSliderImageBO.Name);
                parameter.Add("@Title", pObjAppHeaderSliderImageBO.Title);
                parameter.Add("@ImagePath", pObjAppHeaderSliderImageBO.ImagePath);
                parameter.Add("@TextOne", pObjAppHeaderSliderImageBO.TextOne);
                parameter.Add("@TextTwo", pObjAppHeaderSliderImageBO.TextTwo);
                parameter.Add("@TextThree", pObjAppHeaderSliderImageBO.TextThree);
                parameter.Add("@Color1", pObjAppHeaderSliderImageBO.Color1);
                parameter.Add("@Color2", pObjAppHeaderSliderImageBO.Color2);
                parameter.Add("@Color3", pObjAppHeaderSliderImageBO.Color3);
                parameter.Add("@Status", pObjAppHeaderSliderImageBO.Status);
                parameter.Add("@CreatedDate", pObjAppHeaderSliderImageBO.CreatedDate);
                parameter.Add("@CreatedBy", pObjAppHeaderSliderImageBO.CreatedBy);
                parameter.Add("@RptStatus", 1);
                //DataTable dt=       co( "usp_hr_load_Zone");

                IList<AppHeaderSliderImageBO> List = con.Query<AppHeaderSliderImageBO>("usp_mobileApp_header_slider_images_insert", parameter, commandType: CommandType.StoredProcedure).ToList();


                //IList<SecZoneBO> EmpList = SqlMapper.Query<SecZoneBO>(
                //                   con, "usp_hr_load_Zone_by_Id", parameter).ToList();
                con.Close();
                return List.ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        public List<AppHeaderSliderImageBO> UpdateAppHeaderSliderImage(AppHeaderSliderImageBO pObjAppHeaderSliderImageBO)
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                parameter.Add("@Id", pObjAppHeaderSliderImageBO.Id);
                parameter.Add("@Name", pObjAppHeaderSliderImageBO.Name);
                parameter.Add("@Title", pObjAppHeaderSliderImageBO.Title);
                parameter.Add("@ImagePath", pObjAppHeaderSliderImageBO.ImagePath);
                parameter.Add("@TextOne", pObjAppHeaderSliderImageBO.TextOne);
                parameter.Add("@TextTwo", pObjAppHeaderSliderImageBO.TextTwo);
                parameter.Add("@TextThree", pObjAppHeaderSliderImageBO.TextThree);
                parameter.Add("@Color1", pObjAppHeaderSliderImageBO.Color1);
                parameter.Add("@Color2", pObjAppHeaderSliderImageBO.Color2);
                parameter.Add("@Color3", pObjAppHeaderSliderImageBO.Color3);
                parameter.Add("@Status", pObjAppHeaderSliderImageBO.Status);
                parameter.Add("@ModifiedBy", pObjAppHeaderSliderImageBO.ModifiedBy);
                parameter.Add("@ModifiedDate", pObjAppHeaderSliderImageBO.ModifiedDate);
                parameter.Add("@RptStatus", 1);
                //DataTable dt=       co( "usp_hr_load_Zone");

                IList<AppHeaderSliderImageBO> List = con.Query<AppHeaderSliderImageBO>("usp_mobileApp_header_slider_images_update", parameter, commandType: CommandType.StoredProcedure).ToList();


                //IList<SecZoneBO> EmpList = SqlMapper.Query<SecZoneBO>(
                //                   con, "usp_hr_load_Zone_by_Id", parameter).ToList();
                con.Close();
                return List.ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        public List<AppHeaderSliderImageBO> GetAllAppHeaderSliderImage()
        {
            try
            {
                connection();
                con.Open();
                //DataTable dt=       co( "usp_hr_load_Zone");
                IList<AppHeaderSliderImageBO> List = SqlMapper.Query<AppHeaderSliderImageBO>(
                                  con, "usp_mobileApp_header_slider_images_load").ToList();
                con.Close();
                return List.ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        public List<AppHeaderSliderImageBO> DeleteAppHeaderSliderImage(AppHeaderSliderImageBO objAppHeaderSliderImageBO)
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                parameter.Add("@Id", objAppHeaderSliderImageBO.Id);

                //DataTable dt=       co( "usp_hr_load_Zone");

                IList<AppHeaderSliderImageBO> List = con.Query<AppHeaderSliderImageBO>("usp_mobileApp_header_slider_images", parameter, commandType: CommandType.StoredProcedure).ToList();


                //IList<SecZoneBO> EmpList = SqlMapper.Query<SecZoneBO>(
                //                   con, "usp_hr_load_Zone_by_Id", parameter).ToList();
                con.Close();
                return List.ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        public List<AppHeaderSliderImageBO> GetAppHeaderSliderImageById(AppHeaderSliderImageBO objAppHeaderSliderImageBO)
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                parameter.Add("@Id", objAppHeaderSliderImageBO.Id);
                //DataTable dt=       co( "usp_hr_load_Zone");

                IList<AppHeaderSliderImageBO> List = con.Query<AppHeaderSliderImageBO>("usp_mobileApp_header_slider_images_load_By_Id", parameter, commandType: CommandType.StoredProcedure).ToList();


                //IList<SecZoneBO> EmpList = SqlMapper.Query<SecZoneBO>(
                //                   con, "usp_hr_load_Zone_by_Id", parameter).ToList();
                con.Close();
                return List.ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}