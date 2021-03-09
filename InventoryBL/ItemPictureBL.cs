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
    public class ItemPictureBL
    {
        public List<ItemPictureBO> LoadItemPicture()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_item_picture_load";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<ItemPictureBO> lst = new List<ItemPictureBO>();

            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ItemPictureBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        PictureSmallPath = dr["PictureSmallPath"].ToString(),
                        PictureLargePath = dr["PictureLargePath"].ToString(),
                        ItemId = Convert.ToInt32(dr["ItemId"].ToString()),
                        sStatus = dr["Status"].ToString(),
                        Name = dr["Name"].ToString(),


                    });
                }

            }
            return lst;
        }
        public int SaveItemPicture(ItemPictureBO objItemPictureBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_item_picture_insert";

            sqlCmd.Parameters.AddWithValue("@PictureSmallPath", objItemPictureBO.PictureSmallPath);
            sqlCmd.Parameters.AddWithValue("@PictureLargePath", objItemPictureBO.PictureLargePath);

            sqlCmd.Parameters.AddWithValue("@PictureSmallPathTwo", objItemPictureBO.PictureSmallPathTwo);
            sqlCmd.Parameters.AddWithValue("@PictureLargePathTwo", objItemPictureBO.PictureLargePathTwo);

            sqlCmd.Parameters.AddWithValue("@PictureSmallPathThree", objItemPictureBO.PictureSmallPathThree);
            sqlCmd.Parameters.AddWithValue("@PictureLargePathThree", objItemPictureBO.PictureLargePathThree);

            sqlCmd.Parameters.AddWithValue("@PictureSmallPathFour", objItemPictureBO.PictureSmallPathFour);
            sqlCmd.Parameters.AddWithValue("@PictureLargePathFour", objItemPictureBO.PictureLargePathFour);

            sqlCmd.Parameters.AddWithValue("@PictureSmallPathFive", objItemPictureBO.PictureSmallPathFive);
            sqlCmd.Parameters.AddWithValue("@PictureLargePathFive", objItemPictureBO.PictureLargePathFive);



            sqlCmd.Parameters.AddWithValue("@ItemId", objItemPictureBO.ItemId);
            sqlCmd.Parameters.AddWithValue("@Status", objItemPictureBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", objItemPictureBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", objItemPictureBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<ItemPictureBO> lst = new List<ItemPictureBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {
                if(Convert.ToInt32(dt.Rows[0][0].ToString())>1)
                {
                    return 1;
                }
                else
                {
                    return 0;
                }
                

            }
            return 0;
        }
        public List<ItemPictureBO> UpdateItemPicture(ItemPictureBO objItemPictureBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_item_picture_update";
            sqlCmd.Parameters.AddWithValue("@Id", objItemPictureBO.Id);
            sqlCmd.Parameters.AddWithValue("@PictureSmallPath", objItemPictureBO.PictureSmallPath);
            sqlCmd.Parameters.AddWithValue("@PictureLargePath", objItemPictureBO.PictureLargePath);
            sqlCmd.Parameters.AddWithValue("@ItemId", objItemPictureBO.ItemId);
            sqlCmd.Parameters.AddWithValue("@Status", objItemPictureBO.Status);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", objItemPictureBO.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", objItemPictureBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<ItemPictureBO> lst = new List<ItemPictureBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ItemPictureBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        PictureSmallPath = dr["PictureSmallPath"].ToString(),
                        PictureLargePath = dr["PictureLargePath"].ToString(),
                        ItemId = Convert.ToInt32(dr["ItemId"].ToString()),
                        sStatus = dr["Status"].ToString(),
                        Name = dr["Name"].ToString(),

                    });
                }

            }
            return lst;
        }
        public List<ItemPictureBO> DeleteItemPicture(ItemPictureBO objItemPictureBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_item_picture_delete";
            sqlCmd.Parameters.AddWithValue("@Id", objItemPictureBO.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<ItemPictureBO> lst = new List<ItemPictureBO>();

            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ItemPictureBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<ItemPictureBO> LoadItemPictureById(ItemPictureBO objItemPictureBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_item_picture_load_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", objItemPictureBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<ItemPictureBO> lst = new List<ItemPictureBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ItemPictureBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        PictureSmallPath = dr["PictureSmallPath"].ToString(),
                        PictureLargePath = dr["PictureLargePath"].ToString(),
                        ItemId = Convert.ToInt32(dr["ItemId"].ToString()),
                        Status = Convert.ToInt32(dr["Status"].ToString())
                    });
                }

            }
            return lst;
        }
        public DataSet LoadItemPictureLookup()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataSet ds = new DataSet();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_item_picture_lookup";
            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);

            objMSSQLDBHandler.Close();
            return ds;
        }
        public DataSet LoadItemPictureLookupForECom()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataSet ds = new DataSet();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_item_picture_lookup_ECom";
            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);

            objMSSQLDBHandler.Close();
            return ds;
        }
    }
}