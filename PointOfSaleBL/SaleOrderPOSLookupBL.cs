using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using PointOfSaleBO;
using System.Data.SqlClient;
using System.Data;
using DBConnect.Models.DL.DataAccess;
using DBConnect;
using Dapper;

namespace PointOfSaleBL
{
    public class SaleOrderPOSLookupBL
    {
        public SqlConnection con;
        //To Handle connection related activities      
        private void connection()
        {
            // string constr = ConfigurationManager.ConnectionStrings["SqlConn"].ToString();
            con = new SqlConnection(@"server=" + Common.strLocalDBHost + ";database=" + Common.strLocalDBName + ";uid=" + Common.strLocalDBUser + ";pwd=" + Common.strLocalDBPassword);
            // con = new SqlConnection(constr);
        }
        public IEnumerable<SaleOrderPOSLookupBO> POSLookup()
        {
            try
            {
                connection();
                con.Open();
                

                var objDetails = SqlMapper.QueryMultiple(con, "usp_app_pos_lookup", commandType: CommandType.StoredProcedure);
                SaleOrderPOSLookupBO ObjMaster = new SaleOrderPOSLookupBO();
                ObjMaster.sPosDiscountType = objDetails.Read<PosDiscountType>().ToList();
                ObjMaster.sPosPaymentType = objDetails.Read<PosPaymentType>().ToList();
                ObjMaster.sPosVechiletype = objDetails.Read<PosVechiletype>().ToList();
                ObjMaster.sPosVehicle = objDetails.Read<PosVehicle>().ToList();


                List<SaleOrderPOSLookupBO> List = new List<SaleOrderPOSLookupBO>();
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