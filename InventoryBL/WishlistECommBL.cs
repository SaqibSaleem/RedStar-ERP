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
    public class WishlistECommBL
    {
        public List<WishlistECommBO> SaveWishlistEComm(WishlistECommBO pObjWishlistECommBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_comm_wishlist_insert";
            sqlCmd.Parameters.AddWithValue("@UserId", pObjWishlistECommBO.UserId);
            sqlCmd.Parameters.AddWithValue("@ItemId", pObjWishlistECommBO.ItemId);
            sqlCmd.Parameters.AddWithValue("@Status", pObjWishlistECommBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", pObjWishlistECommBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjWishlistECommBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<WishlistECommBO> lst = new List<WishlistECommBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new WishlistECommBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString())
                    });
                }

            }
            return lst;
        }
        public DataSet LoadWishlistECommDetails(WishlistECommBO objWishlistECommBO)
        {
            DataSet ds = new DataSet();
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_Ecomm_WishList_Detail";
            sqlCmd.Parameters.AddWithValue("@Id", objWishlistECommBO.Id);
            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);
            objMSSQLDBHandler.Close();
            return ds;
        }
        public DataSet DeleteWishListItem(WishlistECommBO objWishlistECommBO)
        {
            DataSet ds = new DataSet();
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_Ecomm_WishList_Delete";
            sqlCmd.Parameters.AddWithValue("@Id", objWishlistECommBO.Id);
            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);
            objMSSQLDBHandler.Close();
            return ds;
        }
    }
}