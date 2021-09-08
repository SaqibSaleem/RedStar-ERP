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
        public List<CastingCardItem> GetItemData(CastingCardItem objCastingCardItem)
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                parameter.Add("@Id", objCastingCardItem.Id);
                //DataTable dt=       co( "usp_hr_load_Zone");

                IList<CastingCardItem> List = con.Query<CastingCardItem>("usp_Production_CoastingCar_Data_By_Item_detail", parameter, commandType: CommandType.StoredProcedure).ToList();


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
        public List<DepartmentMiscellaneousChargesBO> GetMiscByDepartment(DepartmentMiscellaneousChargesBO objDepartmentMiscellaneousChargesBO)
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                parameter.Add("@Id", objDepartmentMiscellaneousChargesBO.Id);
                //DataTable dt=       co( "usp_hr_load_Zone");

                IList<DepartmentMiscellaneousChargesBO> List = con.Query<DepartmentMiscellaneousChargesBO>("usp_Production_CoastingCar_MiscellaneousCharges_By_Department", parameter, commandType: CommandType.StoredProcedure).ToList();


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
        public List<DepartmentOverHeadBO> GetOverHeadByDepartment(DepartmentOverHeadBO objDepartmentOverHeadBO)
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                parameter.Add("@Id", objDepartmentOverHeadBO.Id);
                //DataTable dt=       co( "usp_hr_load_Zone");

                IList<DepartmentOverHeadBO> List = con.Query<DepartmentOverHeadBO>("usp_Production_CoastingCar_OverHead_By_Department", parameter, commandType: CommandType.StoredProcedure).ToList();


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
        public List<CoastingCardBO> SaveCostingCardDetail(CoastingCardBO pObjCoastingCardBO, DepartmentPaperGradeBO objDepartmentPaperGradeBO,
            FepartmentChemicalBO objFepartmentChemicalBO, DepartmentOtherInformationBO objDepartmentOtherInformationBO,
            DataTable dtWages, DataTable dtMaterial, DataTable dtMCharge, DataTable dtOverHead)


        {
            
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                // Costing Card
                parameter.Add("@Code", pObjCoastingCardBO.Code);
                parameter.Add("@Name", pObjCoastingCardBO.Name);
                parameter.Add("@DepartmentId", pObjCoastingCardBO.DepartmentId);
                parameter.Add("@ItemId", pObjCoastingCardBO.ItemId);
                parameter.Add("@TotalCost", pObjCoastingCardBO.TotalCost);
                parameter.Add("@CompanySalePrice", pObjCoastingCardBO.CompanySalePrice);
                parameter.Add("@BrandName", pObjCoastingCardBO.BrandName);
                parameter.Add("@Status", 1);
                parameter.Add("@CreatedDate", pObjCoastingCardBO.CreatedDate);
                parameter.Add("@CreatedBy", pObjCoastingCardBO.CreatedBy);
                //Paper Grade
                parameter.Add("@PaperGradeId", objDepartmentPaperGradeBO.PaperGradeId);
                parameter.Add("@PaperRate", objDepartmentPaperGradeBO.PaperRate);
                parameter.Add("@PaperWeight", objDepartmentPaperGradeBO.PaperWeight);
                parameter.Add("@PaperHeight", objDepartmentPaperGradeBO.PaperHeight);
                parameter.Add("@PaperCrease", objDepartmentPaperGradeBO.PaperCrease);
                parameter.Add("@NoOfCrease", objDepartmentPaperGradeBO.NoOfCrease);
                parameter.Add("@PaperCost", objDepartmentPaperGradeBO.PaperCost);
                //Chemical 
                parameter.Add("@ChemicalId", objFepartmentChemicalBO.ChemicalId);
                parameter.Add("@ChemicalRate", objFepartmentChemicalBO.ChemicalRate);
                parameter.Add("@ChemicalWeight", objFepartmentChemicalBO.ChemicalWeight);
                parameter.Add("@ChemicalCost", objFepartmentChemicalBO.ChemicalCost);
                //Other Information 
                parameter.Add("@ULCoverUnit", objDepartmentOtherInformationBO.ULCoverUnit);
                parameter.Add("@ULCoverPlateWeight", objDepartmentOtherInformationBO.ULCoverPlateWeight);
                parameter.Add("@JaliGolaWight", objDepartmentOtherInformationBO.JaliGolaWight); ;
                parameter.Add("@TotalFilterWeight", objDepartmentOtherInformationBO.TotalFilterWeight);
                parameter.Add("@ProductivityPerDay", objDepartmentOtherInformationBO.ProductivityPerDay);
                parameter.Add("@MasterPacking", objDepartmentOtherInformationBO.MasterPacking);
                parameter.Add("@type_Costing_Card_Wages", dtWages.AsTableValuedParameter("dbo.type_Costing_Card_Wages"));
                parameter.Add("@type_Costing_Card_Material", dtMaterial.AsTableValuedParameter("dbo.type_Costing_Card_Material"));
                parameter.Add("@type_Costing_Card_MCharge", dtMCharge.AsTableValuedParameter("dbo.type_Costing_Card_MCharge"));
                parameter.Add("@type_Costing_Card_OverHead", dtOverHead.AsTableValuedParameter("dbo.type_Costing_Card_OverHead"));
                IList<CoastingCardBO> List = con.Query<CoastingCardBO>("usp_Costing_Card_Insert", parameter, commandType: CommandType.StoredProcedure).ToList();
                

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
        public IEnumerable<CostingCardPrintBO> PrintCostingCard(CastingCardItem objCastingCardItem)
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                parameter.Add("@Id", objCastingCardItem.Id);

                var objDetails = SqlMapper.QueryMultiple(con, "usp_production_CostingCard_Print_load", parameter, commandType: CommandType.StoredProcedure);
                CostingCardPrintBO ObjMaster = new CostingCardPrintBO();
                ObjMaster.cCoastingCardBO = objDetails.Read<CoastingCardBO>().ToList();
                ObjMaster.cFepartmentChemicalBO = objDetails.Read<FepartmentChemicalBO>().ToList();
                ObjMaster.cCastingCardItem = objDetails.Read<CastingCardItem>().ToList();
                ObjMaster.cDepartmentMiscellaneousChargesBO = objDetails.Read<DepartmentMiscellaneousChargesBO>().ToList();
                ObjMaster.cDepartmentOtherInformationBO = objDetails.Read<DepartmentOtherInformationBO>().ToList();
                ObjMaster.cDepartmentPaperGradeBO = objDetails.Read<DepartmentPaperGradeBO>().ToList();
                ObjMaster.cDepartmentWagesBO = objDetails.Read<DepartmentWagesBO>().ToList();
                ObjMaster.cOverHeadPrint = objDetails.Read<OverHeadPrint>().ToList();
                List<CostingCardPrintBO> List = new List<CostingCardPrintBO>();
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
    }
}