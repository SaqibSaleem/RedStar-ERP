using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using DBConnect.Models.DL.DataAccess;
using System.Data.SqlClient;
using System.Data;
using ProductionBO;
using Dapper;

namespace ProductionBL
{
    public class WagesBL
    {
        public SqlConnection con;
        //To Handle connection related activities      
        private void connection()
        {
            // string constr = ConfigurationManager.ConnectionStrings["SqlConn"].ToString();
            con = new SqlConnection(@"server=" + Common.strLocalDBHost + ";database=" + Common.strLocalDBName + ";uid=" + Common.strLocalDBUser + ";pwd=" + Common.strLocalDBPassword);
            // con = new SqlConnection(constr);
        }
        public List<WagesDepartmentLookup> GetDepartment()
        {
            try
            {
                connection();
                con.Open();
                //DataTable dt=       co( "usp_hr_load_Zone");
                IList<WagesDepartmentLookup> List = SqlMapper.Query<WagesDepartmentLookup>(
                                  con, "usp_production_Department_load").ToList();
                con.Close();
                return List.ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        public List<WagesBO> GetWages()
        {
            try
            {
                connection();
                con.Open();
                //DataTable dt=       co( "usp_hr_load_Zone");
                IList<WagesBO> List = SqlMapper.Query<WagesBO>(
                                  con, "usp_production_Wages_load").ToList();
                con.Close();
                return List.ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        public List<WagesBO> SaveWages(WagesBO objWages, DataTable dtWages)
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                parameter.Add("@Name", objWages.Name);
                parameter.Add("@Code", objWages.Code);
                parameter.Add("@Description", objWages.Description);
                parameter.Add("@Status", objWages.Status);
                parameter.Add("@CreatedDate", objWages.CreatedDate);
                parameter.Add("@CreatedBy", objWages.CreatedBy);
                parameter.Add("@Price", objWages.Price);

               
                parameter.Add("@production_Wages_Detail", dtWages.AsTableValuedParameter("dbo.production_Wages_Detail"));
                
                //DataTable dt=       co( "usp_hr_load_Zone");

                IList<WagesBO> List = con.Query<WagesBO>("usp_production_Wages_insert", parameter, commandType: CommandType.StoredProcedure).ToList();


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