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
    public class MiscellaneousChargesBL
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
        public List<MiscellaneousChargesBO> GetMiscellaneousCharges()
        {
            try
            {
                connection();
                con.Open();
                //DataTable dt=       co( "usp_hr_load_Zone");
                IList<MiscellaneousChargesBO> List = SqlMapper.Query<MiscellaneousChargesBO>(
                                  con, "usp_production_MiscellaneousCharges_load").ToList();
                con.Close();
                return List.ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        public List<MiscellaneousChargesBO> SaveMiscellaneousCharges(MiscellaneousChargesBO objWages, DataTable dtMiscellaneousCharges)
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


                parameter.Add("@production_MiscellaneousCharges_Detail", dtMiscellaneousCharges.AsTableValuedParameter("dbo.production_MiscellaneousCharges_Detail"));

                //DataTable dt=       co( "usp_hr_load_Zone");

                IList<MiscellaneousChargesBO> List = con.Query<MiscellaneousChargesBO>("usp_production_MiscellaneousCharges_insert", parameter, commandType: CommandType.StoredProcedure).ToList();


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