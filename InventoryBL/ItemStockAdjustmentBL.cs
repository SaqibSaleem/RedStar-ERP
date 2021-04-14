using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using InventoryBO;
using System.Data.SqlClient;
using System.Data;
using Dapper;
using DBConnect;
using DBConnect.Models.DL.DataAccess;

namespace InventoryBL
{
    public class ItemStockAdjustmentBL
    {
        public SqlConnection con;
        //To Handle connection related activities      
        private void connection()
        {
            // string constr = ConfigurationManager.ConnectionStrings["SqlConn"].ToString();
            con = new SqlConnection(@"server=" + Common.strLocalDBHost + ";database=" + Common.strLocalDBName + ";uid=" + Common.strLocalDBUser + ";pwd=" + Common.strLocalDBPassword);
            // con = new SqlConnection(constr);
        }
        static string strConnectionString = @"server=" + Common.strLocalDBHost + ";database=" + Common.strLocalDBName + ";uid=" + Common.strLocalDBUser + ";pwd=" + Common.strLocalDBPassword;

        public List<ItemStockAdjustmentBO> LoadItemStockAdjustment()
        {
            try
            {
                connection();
                con.Open();
                IList<ItemStockAdjustmentBO> List = SqlMapper.Query<ItemStockAdjustmentBO>(
                                  con, "usp_inv_item_stock_adjustment_load").ToList();
                con.Close();
                return List.ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        public List<ItemStockAdjustmentLookUp> LoadItemStockAdjustmentLookup()
        {
            try
            {
                connection();
                con.Open();
                var objDetails = SqlMapper.QueryMultiple(con, "usp_inv_item_stock_adjustment_load_lookup", commandType: CommandType.StoredProcedure);
                ItemStockAdjustmentLookUp ObjMaster = new ItemStockAdjustmentLookUp();
                ObjMaster.iItemStockAdjustmentItem = objDetails.Read<ItemStockAdjustmentItem>().ToList();
                ObjMaster.iItemStockAdjustmentReason = objDetails.Read<ItemStockAdjustmentReason>().ToList();
                List<ItemStockAdjustmentLookUp> ItemStockAdjustment = new List<ItemStockAdjustmentLookUp>();
                ItemStockAdjustment.Add(ObjMaster);
                con.Close();
                return ItemStockAdjustment;
            }
            catch (Exception)
            {
                con.Close();
                throw;
            }
        }
        public List<ItemStockAdjustmentBO> SaveItemStockAdjustment(ItemStockAdjustmentBO pObjItemStockAdjustmentBO)
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                parameter.Add("@Status", pObjItemStockAdjustmentBO.Status);
                parameter.Add("@RptStatus", 1);
                parameter.Add("@ItemId", pObjItemStockAdjustmentBO.ItemId);
                parameter.Add("@ItemCode", pObjItemStockAdjustmentBO.ItemCode);
                parameter.Add("@Quantity", pObjItemStockAdjustmentBO.Quantity);
                parameter.Add("@CreatedBy", pObjItemStockAdjustmentBO.CreatedBy);
                parameter.Add("@CreatedDate", pObjItemStockAdjustmentBO.CreatedDate);
                parameter.Add("@ReasonId", pObjItemStockAdjustmentBO.ReasonId);
                parameter.Add("@Reason", pObjItemStockAdjustmentBO.Reason);
                IList<ItemStockAdjustmentBO> List = con.Query<ItemStockAdjustmentBO>("usp_inv_item_stock_adjustment_insert", parameter, commandType: CommandType.StoredProcedure).ToList();
                con.Close();
                return List.ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        public List<ItemStockAdjustmentBO> UpdateItemStockAdjustment(ItemStockAdjustmentBO pObjItemStockAdjustmentBO)
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                parameter.Add("@Status", pObjItemStockAdjustmentBO.Status);
                parameter.Add("@RptStatus", 1);
                parameter.Add("@Id", pObjItemStockAdjustmentBO.Id);
                parameter.Add("@ItemId", pObjItemStockAdjustmentBO.ItemId);
                parameter.Add("@ItemCode", pObjItemStockAdjustmentBO.ItemCode);
                parameter.Add("@Quantity", pObjItemStockAdjustmentBO.Quantity);
                parameter.Add("@ModifiedBy", pObjItemStockAdjustmentBO.ModifiedBy);
                parameter.Add("@ModifiedDate", pObjItemStockAdjustmentBO.ModifiedDate);
                parameter.Add("@ReasonId", pObjItemStockAdjustmentBO.ReasonId);
                parameter.Add("@Reason", pObjItemStockAdjustmentBO.Reason);
                IList<ItemStockAdjustmentBO> List = con.Query<ItemStockAdjustmentBO>("usp_inv_item_stock_adjustment_Update", parameter, commandType: CommandType.StoredProcedure).ToList();
                con.Close();
                return List.ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        public List<ItemStockAdjustmentBO> LoadItemStockAdjustmentById(ItemStockAdjustmentBO pObjItemStockAdjustmentBO)
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                parameter.Add("@Id", pObjItemStockAdjustmentBO.Id);
                IList<ItemStockAdjustmentBO> List = con.Query<ItemStockAdjustmentBO>("usp_inv_item_stock_adjustment_load_By_Id", parameter, commandType: CommandType.StoredProcedure).ToList();
                con.Close();
                return List.ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        public List<ItemStockAdjustmentBO> DeleteItemStockAdjustment(ItemStockAdjustmentBO pObjItemStockAdjustmentBO)
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                parameter.Add("@Id", pObjItemStockAdjustmentBO.Id);
                IList<ItemStockAdjustmentBO> List = con.Query<ItemStockAdjustmentBO>("usp_inv_item_stock_adjustment_delete", parameter, commandType: CommandType.StoredProcedure).ToList();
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