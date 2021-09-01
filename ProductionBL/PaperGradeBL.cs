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
    public class PaperGradeBL
    {
        public SqlConnection con;
        //To Handle connection related activities      
        private void connection()
        {
            // string constr = ConfigurationManager.ConnectionStrings["SqlConn"].ToString();
            con = new SqlConnection(@"server=" + Common.strLocalDBHost + ";database=" + Common.strLocalDBName + ";uid=" + Common.strLocalDBUser + ";pwd=" + Common.strLocalDBPassword);
            // con = new SqlConnection(constr);
        }
        public List<PaperGradeBO> SavePaperGrade(PaperGradeBO pObjPaperGradeBO)
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                parameter.Add("@Name", pObjPaperGradeBO.Name);
                parameter.Add("@Code", pObjPaperGradeBO.Code);
                parameter.Add("@Description", pObjPaperGradeBO.Description);
                parameter.Add("@Price", pObjPaperGradeBO.Price);
                parameter.Add("@Status", pObjPaperGradeBO.Status);
                parameter.Add("@CreatedDate", pObjPaperGradeBO.CreatedDate);
                parameter.Add("@CreatedBy", pObjPaperGradeBO.CreatedBy);
                
                //DataTable dt=       co( "usp_hr_load_Zone");

                IList<PaperGradeBO> List = con.Query<PaperGradeBO>("usp_production_paper_grade_insert", parameter, commandType: CommandType.StoredProcedure).ToList();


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
        public List<PaperGradeBO> UpdatePaperGrade(PaperGradeBO pObjPaperGradeBO)
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                parameter.Add("@Id", pObjPaperGradeBO.Id);
                parameter.Add("@Name", pObjPaperGradeBO.Name);
                parameter.Add("@Code", pObjPaperGradeBO.Code);
                parameter.Add("@Price", pObjPaperGradeBO.Price);
                parameter.Add("@Description", pObjPaperGradeBO.Description);
                parameter.Add("@Status", pObjPaperGradeBO.Status);
                parameter.Add("@ModifiedBy", pObjPaperGradeBO.ModifiedBy);
                parameter.Add("@ModifiedDate", pObjPaperGradeBO.ModifiedDate);
                
                //DataTable dt=       co( "usp_hr_load_Zone");

                IList<PaperGradeBO> List = con.Query<PaperGradeBO>("usp_production_paper_grade_Update", parameter, commandType: CommandType.StoredProcedure).ToList();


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
        public List<PaperGradeBO> GetAllPaperGrade()
        {
            try
            {
                connection();
                con.Open();
                //DataTable dt=       co( "usp_hr_load_Zone");
                IList<PaperGradeBO> List = SqlMapper.Query<PaperGradeBO>(
                                  con, "usp_production_paper_grade_load").ToList();
                con.Close();
                return List.ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        public List<PaperGradeBO> DeletePaperGrade(PaperGradeBO objPaperGradeBO)
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                parameter.Add("@Id", objPaperGradeBO.Id);

                //DataTable dt=       co( "usp_hr_load_Zone");

                IList<PaperGradeBO> List = con.Query<PaperGradeBO>("usp_production_paper_grade_delete", parameter, commandType: CommandType.StoredProcedure).ToList();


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
        public List<PaperGradeBO> GetPaperGradeById(PaperGradeBO objPaperGradeBO)
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                parameter.Add("@Id", objPaperGradeBO.Id);
                //DataTable dt=       co( "usp_hr_load_Zone");

                IList<PaperGradeBO> List = con.Query<PaperGradeBO>("usp_production_paper_grade_By_Id", parameter, commandType: CommandType.StoredProcedure).ToList();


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