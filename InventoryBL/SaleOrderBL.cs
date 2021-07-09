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
    public class SaleOrderBL
    {
        public SqlConnection con;
        //To Handle connection related activities      
        private void connection()
        {
            // string constr = ConfigurationManager.ConnectionStrings["SqlConn"].ToString();
            con = new SqlConnection(@"server=" + Common.strLocalDBHost + ";database=" + Common.strLocalDBName + ";uid=" + Common.strLocalDBUser + ";pwd=" + Common.strLocalDBPassword);
            // con = new SqlConnection(constr);

        }
        public List<SaleOrderBO> LoadSaleOrder()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_sale_order_load";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<SaleOrderBO> lst = new List<SaleOrderBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new SaleOrderBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        CustomerName = dr["CustomerName"].ToString(),
                        BillNo = dr["BillNo"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        sSaleOrderDate = dr["sSaleOrderDate"].ToString(),
                    });
                }

            }
            return lst;
        }
        public DataSet LoadSaleOrderLookup()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataSet ds = new DataSet();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_sale_order_lookup_load";
            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);
            objMSSQLDBHandler.Close();
            return ds;
        }
        public DataSet LoadSaleOrderLookupVendor()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataSet ds = new DataSet();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_sale_order_lookup_load_vendor";
            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);
            objMSSQLDBHandler.Close();
            return ds;
        }
        public List<SaleOrderBO> SaveSaleOrderDetail(SaleOrderBO objSaleOrderBO, DataTable dtSaleOrderDetail)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_sale_order_insert";

            sqlCmd.Parameters.AddWithValue("@OrderDate", objSaleOrderBO.OrderDate);
            sqlCmd.Parameters.AddWithValue("@CustomerId", objSaleOrderBO.CustomerId);
            sqlCmd.Parameters.AddWithValue("@CustomerName", objSaleOrderBO.CustomerName);
            sqlCmd.Parameters.AddWithValue("@BillNo", objSaleOrderBO.BillNo);
            sqlCmd.Parameters.AddWithValue("@Note", objSaleOrderBO.Note);
            sqlCmd.Parameters.AddWithValue("@YearNo", objSaleOrderBO.YearNo);
            sqlCmd.Parameters.AddWithValue("@MonthNo", objSaleOrderBO.MonthNo);
            sqlCmd.Parameters.AddWithValue("@FinancialYearId", objSaleOrderBO.FinancialYearId);
            sqlCmd.Parameters.AddWithValue("@FinanicialYearNo", objSaleOrderBO.FinanicialYearNo);
            sqlCmd.Parameters.AddWithValue("@Status", objSaleOrderBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", objSaleOrderBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", objSaleOrderBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@WarehouseId", objSaleOrderBO.WarehouseId);
            sqlCmd.Parameters.AddWithValue("@WarehouseName", objSaleOrderBO.WarehouseName);
            sqlCmd.Parameters.AddWithValue("@LocalExport", objSaleOrderBO.LocalExport);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            sqlCmd.Parameters.AddWithValue("@typeSaleOrderDetail", dtSaleOrderDetail);
            sqlCmd.Parameters.AddWithValue("@DiscountType", objSaleOrderBO.DiscountType);
            sqlCmd.Parameters.AddWithValue("@DiscountValue", objSaleOrderBO.DiscountValue);
            sqlCmd.Parameters.AddWithValue("@OrderTotal", objSaleOrderBO.OrderTotal);
            sqlCmd.Parameters.AddWithValue("@DiscountTotal", objSaleOrderBO.DiscountTotal);
            sqlCmd.Parameters.AddWithValue("@NetAmount", objSaleOrderBO.NetAmount);
            sqlCmd.Parameters.AddWithValue("@SaleTax", objSaleOrderBO.SalesTax);
            sqlCmd.Parameters.AddWithValue("@FurtherTax", objSaleOrderBO.FurtherTax);
            sqlCmd.Parameters.AddWithValue("@IsReturn", objSaleOrderBO.IsReturn);
            sqlCmd.Parameters.AddWithValue("@IsTaxable", objSaleOrderBO.IsTaxable);
            sqlCmd.Parameters.AddWithValue("@SaleOrderStatus", objSaleOrderBO.SaleOrderStatus);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<SaleOrderBO> lst = new List<SaleOrderBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new SaleOrderBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        OrderDate = Convert.ToDateTime(dr["OrderDate"].ToString()),
                        CustomerName = dr["CustomerName"].ToString(),
                        BillNo = dr["BillNo"].ToString(),
                        sStatus = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public DataSet PrintSaleOrderDetails(SaleOrderBO objSaleOrderBOBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataSet ds = new DataSet();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_sale_order_Print_load";
            sqlCmd.Parameters.AddWithValue("@Id", objSaleOrderBOBO.Id);
            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);

            objMSSQLDBHandler.Close();
            return ds;
        }
        public List<SaleOrderBO> LoadSaleOrderForRemoteByCustomerId(SaleOrderBO objSaleOrderBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataSet ds = new DataSet();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_sale_order_load_customer_id";
            sqlCmd.Parameters.AddWithValue("@CustomerId", objSaleOrderBO.CustomerId);
            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);
            objMSSQLDBHandler.Close();
            List<SaleOrderBO> lst = new List<SaleOrderBO>();
          //  List<SaleOrderDetail> saleorderdetail = new List<SaleOrderDetail>();
            if (ds.Tables[0].Rows.Count > 0)
            {
                
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    string expression = "";
                    expression = "SaleOrderId='" + dr["Id"].ToString() + "'";
                    DataRow[] foundRows;
                    foundRows = ds.Tables[1].Select(expression);
                    List<SaleOrderDetail> saleorderdetail = new List<SaleOrderDetail>();
                    if (foundRows.Length > 0)
                    {
                        for (int i = 0; i < foundRows.Length; i++)
                        {
                            saleorderdetail.Add(new SaleOrderDetail
                            {
                                Id = Convert.ToInt32(foundRows[i][0].ToString()),
                                SaleOrderId= Convert.ToInt32(foundRows[i][1].ToString()),
                                ItemId= Convert.ToInt32(foundRows[i][2].ToString()),
                                ItemName= foundRows[i][3].ToString(),
                                SalePrice=Convert.ToDouble(foundRows[i][4].ToString()),
                                TaxValue= Convert.ToDouble(foundRows[i][5].ToString()),
                                TaxRate= Convert.ToDouble(foundRows[i][6].ToString()),
                                PurchasePrice= Convert.ToDouble(foundRows[i][7].ToString()),
                                BrandId= Convert.ToInt32(foundRows[i][8].ToString()),
                                BrnadName = foundRows[i][9].ToString(),
                                CategoryId = Convert.ToInt32(foundRows[i][10].ToString()),
                                CategoryName = foundRows[i][11].ToString(),
                                ItemTypeId = Convert.ToInt32(foundRows[i][12].ToString()),
                                ItemTypeName = foundRows[i][13].ToString(),
                                UnitId = Convert.ToInt32(foundRows[i][14].ToString()),
                                UnitName = foundRows[i][15].ToString(),
                                DiscountId = Convert.ToInt32(foundRows[i][16].ToString()),
                                DiscountType = foundRows[i][17].ToString(),
                                DiscountValue = Convert.ToDouble(foundRows[i][18].ToString()),
                                DiscPerFlat = Convert.ToDouble(foundRows[i][19].ToString()),
                                TotalAmount = Convert.ToDouble(foundRows[i][20].ToString()),
                                NetAmount = Convert.ToDouble(foundRows[i][21].ToString()),
                                Status= Convert.ToInt32(foundRows[i][22].ToString()),
                                CreatedBy = Convert.ToInt32(foundRows[i][23].ToString()),
                                CreatedDate=Convert.ToDateTime(foundRows[i][24].ToString()),
                                ModifiedBy = Convert.ToInt32(foundRows[i][25].ToString()),
                                ModifiedDate = Convert.ToDateTime(foundRows[i][26].ToString()),
                                Quantity= Convert.ToDouble(foundRows[i][27].ToString()),
                            });
                        }
                    }
                    lst.Add(new SaleOrderBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        OrderDate = Convert.ToDateTime(dr["OrderDate"].ToString()),
                        CustomerId = Convert.ToInt32(dr["CustomerId"].ToString()),
                        CustomerName = dr["CustomerName"].ToString(),
                        SaleOrderDate = Convert.ToDateTime(dr["SaleOrderDate"].ToString()),
                        BillNo = dr["BillNo"].ToString(),
                        DiscountId = Convert.ToInt32(dr["DiscountId"].ToString()),
                        DiscountType = dr["DiscountType"].ToString(),
                        DiscountValue = Convert.ToDecimal(dr["DiscountValue"].ToString()),
                        OrderTotal = Convert.ToDecimal(dr["OrderTotal"].ToString()),
                        SalesTax = Convert.ToDecimal(dr["SalesTax"].ToString()),

                        FurtherTax = Convert.ToDecimal(dr["FurtherTax"].ToString()),
                        NetAmount = Convert.ToDecimal(dr["NetAmount"].ToString()),
                        YearNo = Convert.ToInt32(dr["YearNo"].ToString()),
                        MonthNo = Convert.ToInt32(dr["MonthNo"].ToString()),

                        FinancialYearId = Convert.ToInt32(dr["FinancialYearId"].ToString()),
                        FinanicialYearNo = Convert.ToInt32(dr["FinanicialYearNo"].ToString()),
                        Status = Convert.ToInt32(dr["Status"].ToString()),
                        CreatedBy = Convert.ToInt32(dr["CreatedBy"].ToString()),
                        CreatedDate = Convert.ToDateTime(dr["CreatedDate"].ToString()),
                        ModifiedBy = Convert.ToInt32(dr["ModifiedBy"].ToString()),
                        ModifiedDate = Convert.ToDateTime(dr["ModifiedDate"].ToString()),
                        saleorderdetail = saleorderdetail

                    });
                }

            }
            return lst;
        }
        public DataSet LoadPSaleOrderLookupForEdit(SaleOrderBO objSaleOrderBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataSet ds = new DataSet();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_sale_order_lookup_load_for_edit";
            sqlCmd.Parameters.AddWithValue("@Id", objSaleOrderBO.Id);
            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);
            objMSSQLDBHandler.Close();
            return ds;
        }
        public List<SaleOrderDetail> LoadSaleOrderDetailBySaleOrderId(int SaleOrderId)
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                parameter.Add("@SaleOrderId", SaleOrderId);
                


                IList<SaleOrderDetail> EmpList = SqlMapper.Query<SaleOrderDetail>(
                                  con, "usp_inv_load_sale_order_detail_by_Id", parameter, commandType: CommandType.StoredProcedure).ToList();
                con.Close();
                return EmpList.ToList();
            }
            catch (Exception)
            {
                con.Close();
                throw;
            }
        }
        public List<CustomerDiscuountBO> GetDiscountValue(SaleOrderBO objSaleOrderBOBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable ds = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_customer_get_discount_value";
            sqlCmd.Parameters.AddWithValue("@Id", objSaleOrderBOBO.Id);
            sqlCmd.Parameters.AddWithValue("@CustomerId", objSaleOrderBOBO.CustomerId);
            ds = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<CustomerDiscuountBO> lst = new List<CustomerDiscuountBO>();
            objMSSQLDBHandler.Close();
            if(ds.Rows.Count>0)
            {
                lst.Add(new CustomerDiscuountBO
                {
                    Id=Convert.ToInt32(ds.Rows[0]["Id"].ToString()),
                    DiscountValue = Convert.ToDouble(ds.Rows[0]["DiscountValue"].ToString()),
                    Code = ds.Rows[0]["Code"].ToString(),
                    Name = ds.Rows[0]["Name"].ToString(),
                    BarCode = ds.Rows[0]["BarCode"].ToString(),
                    SalePrice = Convert.ToDouble(ds.Rows[0]["SalePrice"].ToString()),
                    TaxValue= Convert.ToDouble(ds.Rows[0]["TaxValue"].ToString()),
                    PurchasePrice= Convert.ToDouble(ds.Rows[0]["PurchasePrice"].ToString()),
                    NetPrice = Convert.ToDouble(ds.Rows[0]["NetPrice"].ToString()),
                    TaxRate = Convert.ToDouble(ds.Rows[0]["TaxRate"].ToString()),
                    MinStockValue = Convert.ToDouble(ds.Rows[0]["MinStockValue"].ToString())
                });
            }
            return lst;
        }
        public List<SaleOrderBO> UpdateSaleOrderForRemoteByCustomerId(SaleOrderBO objSaleOrderBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataSet ds = new DataSet();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_sale_order_sync_update_by_saleOrderId";
            sqlCmd.Parameters.AddWithValue("@SaleOrderId", objSaleOrderBO.Id);
            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);
            objMSSQLDBHandler.Close();
            List<SaleOrderBO> lst = new List<SaleOrderBO>();
            //  List<SaleOrderDetail> saleorderdetail = new List<SaleOrderDetail>();
            if (ds.Tables[0].Rows.Count > 0)
            {

                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    
                    lst.Add(new SaleOrderBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                    });
                }

            }
            return lst;
        }
    }
}