using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using DBConnect.Models.DL.DataAccess;
using System.Data.SqlClient;
using System.Data;
using CmsBO;
using Dapper;

namespace CmsBL
{
    public class EcommNewsLetterBL
    {
        public SqlConnection con;
        //To Handle connection related activities      
        private void connection()
        {
            // string constr = ConfigurationManager.ConnectionStrings["SqlConn"].ToString();
            con = new SqlConnection(@"server=" + Common.strLocalDBHost + ";database=" + Common.strLocalDBName + ";uid=" + Common.strLocalDBUser + ";pwd=" + Common.strLocalDBPassword);
            // con = new SqlConnection(constr);
        }
        static string strConnectionString = @"server=" + Common.strLocalDBHost + ";database=" + Common.strLocalDBName + ";uid=" + Common.strLocalDBUser + ";pwd=" + Common.strLocalDBPassword;

        public List<EcommNewsLetterBO> LoadEcommNewsLetter()
        {
            try
            {
                connection();
                con.Open();
                //DataTable dt=       co( "usp_hr_load_Zone");
                IList<EcommNewsLetterBO> NewsLetter = SqlMapper.Query<EcommNewsLetterBO>(
                                  con, "usp_comm_newsletter_load").ToList();
                con.Close();
                return NewsLetter.ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        public List<EcommNewsLetterBO> SaveEcommNewsLetter(EcommNewsLetterBO pObjEcommNewsLetterBO)
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                
                parameter.Add("@Title", pObjEcommNewsLetterBO.Title);
                parameter.Add("@NewsLetterFile", pObjEcommNewsLetterBO.NewsLetterFile);
                parameter.Add("@Status", pObjEcommNewsLetterBO.Status);
                parameter.Add("@CreatedDate", pObjEcommNewsLetterBO.CreatedDate);
                parameter.Add("@RptStatus", 1);
                //DataTable dt=       co( "usp_hr_load_Zone");

                IList<EcommNewsLetterBO> NewsLetter = con.Query<EcommNewsLetterBO>("usp_comm_newsletter_insert", parameter, commandType: CommandType.StoredProcedure).ToList();


                //IList<SecZoneBO> EmpList = SqlMapper.Query<SecZoneBO>(
                //                   con, "usp_hr_load_Zone_by_Id", parameter).ToList();
                con.Close();
                return NewsLetter.ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        public List<EcommNewsLetterBO> UpdateEcommNewsLetter(EcommNewsLetterBO pObjEcommNewsLetterBO)
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                parameter.Add("@Id", pObjEcommNewsLetterBO.Id);
                parameter.Add("@Title", pObjEcommNewsLetterBO.Title);
                parameter.Add("@NewsLetterFile", pObjEcommNewsLetterBO.NewsLetterFile);
                parameter.Add("@Status", pObjEcommNewsLetterBO.Status);
                parameter.Add("@CreatedDate", pObjEcommNewsLetterBO.CreatedDate);
                parameter.Add("@RptStatus", 1);
                //DataTable dt=       co( "usp_hr_load_Zone");

                IList<EcommNewsLetterBO> NewsLetter = con.Query<EcommNewsLetterBO>("usp_comm_newsletter_update", parameter, commandType: CommandType.StoredProcedure).ToList();


                //IList<SecZoneBO> EmpList = SqlMapper.Query<SecZoneBO>(
                //                   con, "usp_hr_load_Zone_by_Id", parameter).ToList();
                con.Close();
                return NewsLetter.ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        public List<EcommNewsLetterBO> LoadEcommNewsLetterById(EcommNewsLetterBO pObjEcommNewsLetterBO)
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                parameter.Add("@Id", pObjEcommNewsLetterBO.Id);
                //DataTable dt=       co( "usp_hr_load_Zone");

                IList<EcommNewsLetterBO> NewsLetter = con.Query<EcommNewsLetterBO>("usp_comm_newsletter_load_By_Id", parameter, commandType: CommandType.StoredProcedure).ToList();


                //IList<SecZoneBO> EmpList = SqlMapper.Query<SecZoneBO>(
                //                   con, "usp_hr_load_Zone_by_Id", parameter).ToList();
                con.Close();
                return NewsLetter.ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        public List<EcommNewsLetterBO> DeleteEcommNewsLetter(EcommNewsLetterBO pObjEcommNewsLetterBO)
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                parameter.Add("@Id", pObjEcommNewsLetterBO.Id);
                parameter.Add("@RptStatus", 1);
                //DataTable dt=       co( "usp_hr_load_Zone");

                IList<EcommNewsLetterBO> NewsLetter = con.Query<EcommNewsLetterBO>("usp_comm_newsletter_delete", parameter, commandType: CommandType.StoredProcedure).ToList();


                //IList<SecZoneBO> EmpList = SqlMapper.Query<SecZoneBO>(
                //                   con, "usp_hr_load_Zone_by_Id", parameter).ToList();
                con.Close();
                return NewsLetter.ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}