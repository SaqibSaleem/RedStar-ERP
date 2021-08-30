using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using PointOfSaleBO;
using System.Data.SqlClient;
using System.Data;
using DBConnect.Models.DL.DataAccess;
using Dapper;

namespace PointOfSaleBL
{
    public class PosCustomerBL
    {
        public SqlConnection con;
        //To Handle connection related activities      
        private void connection()
        {
            // string constr = ConfigurationManager.ConnectionStrings["SqlConn"].ToString();
            con = new SqlConnection(@"server=" + Common.strLocalDBHost + ";database=" + Common.strLocalDBName + ";uid=" + Common.strLocalDBUser + ";pwd=" + Common.strLocalDBPassword);
            // con = new SqlConnection(constr);
        }
        public List<PosCustomerBO> GetAllPosCustomer()
        {
            try
            {
                connection();
                con.Open();
                //DataTable dt=       co( "usp_hr_load_Zone");
                IList<PosCustomerBO> List = SqlMapper.Query<PosCustomerBO>(
                                  con, "usp_pos_branch_load").ToList();
                con.Close();
                return List.ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        public List<PosCustomerBO> SavePosCustomer(PosCustomerBO pObjPosCustomerBO)
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                parameter.Add("@Code", pObjPosCustomerBO.Code);
                parameter.Add("@Name", pObjPosCustomerBO.Name);
                parameter.Add("@Address", pObjPosCustomerBO.Address);
                parameter.Add("@Status", pObjPosCustomerBO.Status);
                parameter.Add("@CreatedBy", pObjPosCustomerBO.CreatedBy);
                parameter.Add("@CreatedDate", pObjPosCustomerBO.CreatedDate);


                //DataTable dt=       co( "usp_hr_load_Zone");

                IList<PosCustomerBO> List = con.Query<PosCustomerBO>("usp_pos_branch_insert", parameter, commandType: CommandType.StoredProcedure).ToList();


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
        public List<PosCustomerBO> GetPosCustomerById(PosCustomerBO pObjPosCustomerBO)
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                parameter.Add("@Id", pObjPosCustomerBO.Id);
                //DataTable dt=       co( "usp_hr_load_Zone");

                IList<PosCustomerBO> List = con.Query<PosCustomerBO>("usp_pos_branch_load_By_Id", parameter, commandType: CommandType.StoredProcedure).ToList();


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
        public List<PosCustomerBO> DeletePosCustomer(PosCustomerBO pObjPosCustomerBO)
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                parameter.Add("@Id", pObjPosCustomerBO.Id);
                //DataTable dt=       co( "usp_hr_load_Zone");

                IList<PosCustomerBO> List = con.Query<PosCustomerBO>("usp_pos_branch_delete", parameter, commandType: CommandType.StoredProcedure).ToList();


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
        public List<PosCustomerBO> UpdatePosCustomer(PosCustomerBO pObjPosCustomerBO)
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                
                parameter.Add("@Id", pObjPosCustomerBO.Id);
                parameter.Add("@Code", pObjPosCustomerBO.Code);
                parameter.Add("@Name", pObjPosCustomerBO.Name);
                parameter.Add("@Address", pObjPosCustomerBO.Address);
                parameter.Add("@Status", pObjPosCustomerBO.Status);
                parameter.Add("@ModifiedBy", pObjPosCustomerBO.ModifiedBy);
                parameter.Add("@ModifiedDate", pObjPosCustomerBO.ModifiedDate);


                //DataTable dt=       co( "usp_hr_load_Zone");

                IList<PosCustomerBO> List = con.Query<PosCustomerBO>("usp_pos_branch_Update", parameter, commandType: CommandType.StoredProcedure).ToList();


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