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
    public class SaleOrderPOSBL
    {
        public SqlConnection con;
        //To Handle connection related activities      
        private void connection()
        {
            // string constr = ConfigurationManager.ConnectionStrings["SqlConn"].ToString();
            con = new SqlConnection(@"server=" + Common.strLocalDBHost + ";database=" + Common.strLocalDBName + ";uid=" + Common.strLocalDBUser + ";pwd=" + Common.strLocalDBPassword);
            // con = new SqlConnection(constr);
        }

    }
}