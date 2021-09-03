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
    public class CoastingCardBL
    {
        public SqlConnection con;
        //To Handle connection related activities      
        private void connection()
        {
            // string constr = ConfigurationManager.ConnectionStrings["SqlConn"].ToString();
            con = new SqlConnection(@"server=" + Common.strLocalDBHost + ";database=" + Common.strLocalDBName + ";uid=" + Common.strLocalDBUser + ";pwd=" + Common.strLocalDBPassword);
            // con = new SqlConnection(constr);
        }
        public List<CoastingCardBO> GetAllCoastingCard()
        {
            try
            {
                connection();
                con.Open();
                //DataTable dt=       co( "usp_hr_load_Zone");
                IList<CoastingCardBO> List = SqlMapper.Query<CoastingCardBO>(
                                  con, "usp_production_CostingCard_load").ToList();
                con.Close();
                return List.ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        public IEnumerable<CastingCardLookupBO> GetCoastingCardLookup()
        {
            try
            {
                connection();
                con.Open();

                
                var objDetails = SqlMapper.QueryMultiple(con, "usp_production_CostingCard_Lookup_load", commandType: CommandType.StoredProcedure);
                CastingCardLookupBO ObjMaster = new CastingCardLookupBO();
                ObjMaster.cCastingCardItem = objDetails.Read<CastingCardItem>().ToList();
                ObjMaster.cCastingCardDepartment = objDetails.Read<CastingCardDepartment>().ToList();
                ObjMaster.cCastingCardBrand = objDetails.Read<CastingCardBrand>().ToList();
                ObjMaster.cPaperGradeBO = objDetails.Read<PaperGradeBO>().ToList();
                ObjMaster.cChemicalTypeBO = objDetails.Read<ChemicalTypeBO>().ToList();
                ObjMaster.cWagesBO = objDetails.Read<WagesBO>().ToList();
                ObjMaster.cOverHeadBO = objDetails.Read<OverHeadBO>().ToList();
                List<CastingCardLookupBO> List = new List<CastingCardLookupBO>();
                //Add list of records into MasterDetails list  
                List.Add(ObjMaster);
                con.Close();
                return List;
            }
            catch (Exception)
            {
                con.Close();
                throw;
            }
        }
        public List<CastingCardItem> GetDataByItem(CastingCardItem objCastingCardItem)
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                parameter.Add("@Id", objCastingCardItem.Id);
                //DataTable dt=       co( "usp_hr_load_Zone");

                IList<CastingCardItem> List = con.Query<CastingCardItem>("usp_Production_CoastingCar_Data_By_Item", parameter, commandType: CommandType.StoredProcedure).ToList();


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
        public List<DepartmentWagesBO> GetWagesByDepartment(DepartmentWagesBO objDepartmentWagesBO)
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                parameter.Add("@Id", objDepartmentWagesBO.Id);
                //DataTable dt=       co( "usp_hr_load_Zone");

                IList<DepartmentWagesBO> List = con.Query<DepartmentWagesBO>("usp_Production_CoastingCar_Wages_By_Department", parameter, commandType: CommandType.StoredProcedure).ToList();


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