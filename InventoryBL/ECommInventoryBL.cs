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
    public class ECommInventoryBL
    {
        public DataSet LoadIndexLookup()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataSet ds = new DataSet();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_Ecomm_Index_lookup";
            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);
            objMSSQLDBHandler.Close();
            return ds;
        }
        public DataSet LoadProductDetails(ItemBO objItemBO)
        {
            DataSet ds = new DataSet();
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_Ecomm_Product_Detail";
            sqlCmd.Parameters.AddWithValue("@Id", objItemBO.Id);
            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);
            objMSSQLDBHandler.Close();
            return ds;
        }
        public DataSet ProductsByCategory(ItemBO objItemBO)
        {
            DataSet ds = new DataSet();
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_Ecomm_Products_By_Category";
            sqlCmd.Parameters.AddWithValue("@Id", objItemBO.Id);
            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);
            objMSSQLDBHandler.Close();
            return ds;
        }
        public List<RatingBO> SaveReview(RatingBO pObjRatingBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_comm_review_insert";
            sqlCmd.Parameters.AddWithValue("@UserId", pObjRatingBO.UserId);
            sqlCmd.Parameters.AddWithValue("@ItemId", pObjRatingBO.ItemId);
            sqlCmd.Parameters.AddWithValue("@Review", pObjRatingBO.Review);
            sqlCmd.Parameters.AddWithValue("@EmailAddress", pObjRatingBO.EmailAddress);
            sqlCmd.Parameters.AddWithValue("@Name", pObjRatingBO.Name);
            sqlCmd.Parameters.AddWithValue("@Status", pObjRatingBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", pObjRatingBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjRatingBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<RatingBO> lst = new List<RatingBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new RatingBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString())
                    });
                }

            }
            return lst;
        }
        public List<RatingBO> UpdateReview(RatingBO pObjRatingBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_comm_review_update";
            sqlCmd.Parameters.AddWithValue("@Id", pObjRatingBO.Id);
            sqlCmd.Parameters.AddWithValue("@Status", pObjRatingBO.Status);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", pObjRatingBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", pObjRatingBO.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<RatingBO> lst = new List<RatingBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new RatingBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        sStatus = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<RatingBO> LoadReview()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_comm_review_load";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<RatingBO> lst = new List<RatingBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new RatingBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Name = dr["Name"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        EmailAddress = dr["EmailAddress"].ToString(),
                        Review = dr["Review"].ToString(),
                    });
                }

            }
            return lst;
        }
        public DataTable LoadReviewLookup(RatingBO pObjRatingBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_usp_comm_review_load_lookup";
            sqlCmd.Parameters.AddWithValue("@Id", pObjRatingBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            return dt;
        }
        public List<ItemBO> LoadItemQuickView(ItemBO objItemBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_Ecomm_Product_Detail_quick_view";
            sqlCmd.Parameters.AddWithValue("@Id", objItemBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<ItemBO> lst = new List<ItemBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ItemBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Picture = dr["Picture"].ToString(),
                        SalePrice =Convert.ToDouble(dr["SalePrice"].ToString()),
                        sStatus =dr["Status"].ToString(),
                        Description = dr["Description"].ToString()
                    });
                }

            }
            return lst;
        }
        public DataSet ProductsByBrands(ItemBO objItemBO)
        {
            DataSet ds = new DataSet();
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_Ecomm_Products_By_Brand";
            sqlCmd.Parameters.AddWithValue("@Id", objItemBO.Id);
            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);
            objMSSQLDBHandler.Close();
            return ds;
        }
        public List<ItemBO> ProductsSearch(ItemBO objItemBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_Ecomm_Products_By_Search";
            sqlCmd.Parameters.AddWithValue("@Name", objItemBO.Name);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<ItemBO> lst = new List<ItemBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ItemBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Name = dr["Name"].ToString(),
                        Code = dr["Code"].ToString(),
                        SalePrice =Convert.ToDouble(dr["SalePrice"].ToString()),
                       

                    });
                }

            }
            return lst;
        }
        public DataSet LoadNewArrival()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataSet ds = new DataSet();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_Ecomm_new_arrival_lookup";
            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);
            objMSSQLDBHandler.Close();
            return ds;
        }
        public DataSet LoadBestSelling ()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataSet ds = new DataSet();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_Ecomm_best_selling_lookup";
            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);
            objMSSQLDBHandler.Close();
            return ds;
        }
        public DataSet LoadAllCategories()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataSet ds = new DataSet();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_Ecomm_all_categories_lookup";
            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);
            objMSSQLDBHandler.Close();
            return ds;
        }
        public DataSet ProductsByCategoryAndBrand(ItemBO objItemBO)
        {
            DataSet ds = new DataSet();
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_Ecomm_Products_By_Category_and_brand";
            sqlCmd.Parameters.AddWithValue("@CategoryId", objItemBO.CategoryId);
            sqlCmd.Parameters.AddWithValue("@BrandId", objItemBO.BrandId);
            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);
            objMSSQLDBHandler.Close();
            return ds;
        }
        public DataSet LoadOurProducts()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataSet ds = new DataSet();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_Ecomm_Our_products_lookup";
            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);
            objMSSQLDBHandler.Close();
            return ds;
        }
        public DataSet LoadOurProductsSearch(ItemBO objItemBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataSet ds = new DataSet();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_Ecomm_Our_products_lookup_search";
            sqlCmd.Parameters.AddWithValue("@CategoryId", objItemBO.CategoryId);
            sqlCmd.Parameters.AddWithValue("@BrandId", objItemBO.BrandId);
            sqlCmd.Parameters.AddWithValue("@AttributeId", objItemBO.AttributeId);
            sqlCmd.Parameters.AddWithValue("@Keyword", objItemBO.Name);
            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);
            objMSSQLDBHandler.Close();
            return ds;
        }
        public DataSet SearchProductByKeyword(ItemBO objItemBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataSet ds = new DataSet();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_Ecomm_Our_products_lookup_search_by_keyword";
            sqlCmd.Parameters.AddWithValue("@Keyord", objItemBO.Name);
          
            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);
            objMSSQLDBHandler.Close();
            return ds;
        }

    }
}