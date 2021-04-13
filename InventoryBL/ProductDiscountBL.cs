using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using DBConnect.Models.DL.DataAccess;
using System.Data.SqlClient;
using System.Data;
using InventoryBO;
using Dapper;

namespace InventoryBL
{
    public class ProductDiscountBL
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

        public List<ProductDiscountBO> SaveProductDiscount(ProductDiscountBO pObjProductDiscountBO, DataTable dtProductDiscount)
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                parameter.Add("@DiscountPerFlat", pObjProductDiscountBO.DiscountPerFlat);
                parameter.Add("@Status", pObjProductDiscountBO.Status);
                parameter.Add("@CreatedDate", pObjProductDiscountBO.CreatedDate);
                parameter.Add("@CreatedBy", pObjProductDiscountBO.CreatedBy);
                parameter.Add("@Amount", pObjProductDiscountBO.Amount);
                parameter.Add("@OneTime", pObjProductDiscountBO.OneTime);
                parameter.Add("@MultipleTime", pObjProductDiscountBO.MultipleTime);
                parameter.Add("@CouponCode", pObjProductDiscountBO.CouponCode);
                parameter.Add("@CouponExpiry", pObjProductDiscountBO.CouponExpiry);
                parameter.Add("@ApplyOnCart", pObjProductDiscountBO.ApplyOnCart);
                parameter.Add("@ApplyOnProduct", pObjProductDiscountBO.ApplyOnProduct);
                parameter.Add("@typeProductDiscount", dtProductDiscount.AsTableValuedParameter("dbo.discount_coupon_detail"));
                IList<ProductDiscountBO> ProductDiscountList = con.Query<ProductDiscountBO>("usp_comm_discount_copoun_insert", parameter, commandType: CommandType.StoredProcedure).ToList();
                con.Close();
                return ProductDiscountList.ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        public List<ProductDiscountBO> LoadProductDiscount()
        {
            try
            {
                connection();
                con.Open();
                IList<ProductDiscountBO> ProductDiscountList = SqlMapper.Query<ProductDiscountBO>(
                                  con, "usp_comm_product_discount_load").ToList();
                con.Close();
                return ProductDiscountList.ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        public List<ItemBO> LoadProductDiscountLookup()
        {
            try
            {
                connection();
                con.Open();
                IList<ItemBO> List = SqlMapper.Query<ItemBO>(
                                  con, "usp_comm_product_discount_load_lookup").ToList();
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