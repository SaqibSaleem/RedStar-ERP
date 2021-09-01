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
    public class ChemicalTypeBL
    {
        public SqlConnection con;
        //To Handle connection related activities      
        private void connection()
        {
            // string constr = ConfigurationManager.ConnectionStrings["SqlConn"].ToString();
            con = new SqlConnection(@"server=" + Common.strLocalDBHost + ";database=" + Common.strLocalDBName + ";uid=" + Common.strLocalDBUser + ";pwd=" + Common.strLocalDBPassword);
            // con = new SqlConnection(constr);
        }
        public List<ChemicalTypeBO> SaveChemicalType(ChemicalTypeBO pObjChemicalTypeBO)
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                parameter.Add("@Name", pObjChemicalTypeBO.Name);
                parameter.Add("@Code", pObjChemicalTypeBO.Code);
                parameter.Add("@Description", pObjChemicalTypeBO.Description);
                parameter.Add("@Price", pObjChemicalTypeBO.Price);
                parameter.Add("@Status", pObjChemicalTypeBO.Status);
                parameter.Add("@CreatedDate", pObjChemicalTypeBO.CreatedDate);
                parameter.Add("@CreatedBy", pObjChemicalTypeBO.CreatedBy);

                //DataTable dt=       co( "usp_hr_load_Zone");

                IList<ChemicalTypeBO> List = con.Query<ChemicalTypeBO>("usp_production_ChemicalType_insert", parameter, commandType: CommandType.StoredProcedure).ToList();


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
        public List<ChemicalTypeBO> UpdateChemicalType(ChemicalTypeBO pObjChemicalTypeBO)
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                parameter.Add("@Id", pObjChemicalTypeBO.Id);
                parameter.Add("@Name", pObjChemicalTypeBO.Name);
                parameter.Add("@Code", pObjChemicalTypeBO.Code);
                parameter.Add("@Price", pObjChemicalTypeBO.Price);
                parameter.Add("@Description", pObjChemicalTypeBO.Description);
                parameter.Add("@Status", pObjChemicalTypeBO.Status);
                parameter.Add("@ModifiedBy", pObjChemicalTypeBO.ModifiedBy);
                parameter.Add("@ModifiedDate", pObjChemicalTypeBO.ModifiedDate);

                //DataTable dt=       co( "usp_hr_load_Zone");

                IList<ChemicalTypeBO> List = con.Query<ChemicalTypeBO>("usp_production_ChemicalType_Update", parameter, commandType: CommandType.StoredProcedure).ToList();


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
        public List<ChemicalTypeBO> GetAllChemicalType()
        {
            try
            {
                connection();
                con.Open();
                //DataTable dt=       co( "usp_hr_load_Zone");
                IList<ChemicalTypeBO> List = SqlMapper.Query<ChemicalTypeBO>(
                                  con, "usp_production_ChemicalType_load").ToList();
                con.Close();
                return List.ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        public List<ChemicalTypeBO> DeleteChemicalType(ChemicalTypeBO objChemicalTypeBO)
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                parameter.Add("@Id", objChemicalTypeBO.Id);

                //DataTable dt=       co( "usp_hr_load_Zone");

                IList<ChemicalTypeBO> List = con.Query<ChemicalTypeBO>("usp_production_ChemicalType_delete", parameter, commandType: CommandType.StoredProcedure).ToList();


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
        public List<ChemicalTypeBO> GetChemicalTypeById(ChemicalTypeBO objChemicalTypeBO)
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                parameter.Add("@Id", objChemicalTypeBO.Id);
                //DataTable dt=       co( "usp_hr_load_Zone");

                IList<ChemicalTypeBO> List = con.Query<ChemicalTypeBO>("usp_production_ChemicalType_By_Id", parameter, commandType: CommandType.StoredProcedure).ToList();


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