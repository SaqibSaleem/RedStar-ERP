using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using DBConnect.Models.DL.DataAccess;
using System.Data.SqlClient;
using System.Data;
using InventoryBO;

namespace InventoryBL
{
    public class GatePassBL
    {
        public List<GatePassBO> LoadGatePass()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_gate_pass_load";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<GatePassBO> lst = new List<GatePassBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new GatePassBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        VehicleNo = dr["VehicleNo"].ToString(),
                        GatePassNo = dr["GatePassNo"].ToString(),
                        DriverName = dr["DriverName"].ToString(),
                        sStatus = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public DataSet LoadGatePassLookup()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataSet ds = new DataSet();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_gate_pass_lookup_load";
            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);
            objMSSQLDBHandler.Close();
            return ds;
        }

        public List<GatePassBO> SaveGatePassDetail(GatePassBO objGatePassBO, DataTable dtGatePassDetail)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_gate_pass_insert";

            sqlCmd.Parameters.AddWithValue("@VehicleId", objGatePassBO.VehicleId);
            sqlCmd.Parameters.AddWithValue("@VehicleNo", objGatePassBO.VehicleNo);
            sqlCmd.Parameters.AddWithValue("@DriverName", objGatePassBO.DriverName);
            sqlCmd.Parameters.AddWithValue("@GatePassDate", objGatePassBO.GatePassDate);
            sqlCmd.Parameters.AddWithValue("@GatePassTo", objGatePassBO.GatePassTo);
            sqlCmd.Parameters.AddWithValue("@GatePassNo", objGatePassBO.GatePassNo);
            sqlCmd.Parameters.AddWithValue("@Status", objGatePassBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", objGatePassBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", objGatePassBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@SaleOrderId", objGatePassBO.SaleOrderId);
            sqlCmd.Parameters.AddWithValue("@SaleOrderNo", objGatePassBO.SaleOrderNo);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            sqlCmd.Parameters.AddWithValue("@typeGatePassDetail", dtGatePassDetail);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<GatePassBO> lst = new List<GatePassBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new GatePassBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        VehicleNo = dr["VehicleNo"].ToString(),
                        DriverName = dr["DriverName"].ToString(),
                        GatePassNo = dr["GatePassNo"].ToString(),
                        sStatus = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public DataSet PrintGatePassDetails(GatePassBO objGatePassBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataSet ds = new DataSet();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_gate_pass_Print_load";
            sqlCmd.Parameters.AddWithValue("@Id", objGatePassBO.Id);
            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);

            objMSSQLDBHandler.Close();
            return ds;
        }

        public List<GatePassBO> DeleteGatePass(GatePassBO objGatePassBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_gate_pass_delete";
            sqlCmd.Parameters.AddWithValue("@Id", objGatePassBO.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<GatePassBO> lst = new List<GatePassBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new GatePassBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
    }
}