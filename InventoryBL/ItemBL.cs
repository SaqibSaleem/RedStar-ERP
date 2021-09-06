using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using DBConnect.Models.DL.DataAccess;
using System.Data.SqlClient;
using System.Data;
using InventoryBO;
using Dapper;
using GeneralSettingBO;
namespace InventoryBL
{
    public class ItemBL
    {
        public SqlConnection con;
        //To Handle connection related activities      
        private void connection()
        {
            // string constr = ConfigurationManager.ConnectionStrings["SqlConn"].ToString();
            con = new SqlConnection(@"server=" + Common.strLocalDBHost + ";database=" + Common.strLocalDBName + ";uid=" + Common.strLocalDBUser + ";pwd=" + Common.strLocalDBPassword);
            // con = new SqlConnection(constr);
        }
        public List<ItemBO> LoadItem()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_load_item";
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
                        BarCode = dr["BarCode"].ToString(),
                        Picture = dr["Picture"].ToString(),
                        SalePrice = Convert.ToDouble(dr["SalePrice"]),
                        PurchasePrice = Convert.ToDouble(dr["PurchasePrice"]),
                        NetPrice = Convert.ToDouble(dr["NetPrice"]),
                        TaxRate = Convert.ToDouble(dr["TaxRate"]),
                        MinStockValue = Convert.ToDouble(dr["MinStockValue"]),
                        BrandId = Convert.ToInt32(dr["BrandId"].ToString()),
                        BrandName = dr["BrandName"].ToString(),
                        CategoryId = Convert.ToInt32(dr["CategoryId"].ToString()),
                        CategoryName = dr["CategoryName"].ToString(),
                        ItemTypeId = Convert.ToInt32(dr["ItemTypeId"].ToString()),
                        ItemTypeName = dr["ItemTypeName"].ToString(),
                      sStatus = dr["Status"].ToString()
                      

                    });
                }

            }
            return lst;
        }
        public DataTable LoadItemDT()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_load_item";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            return dt;
            
        }
        public DataSet LoadItemPagging(int StartIndex,int TotalRecord,string sKeyword)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataSet dt = new DataSet();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_load_item_pagging";
            sqlCmd.Parameters.AddWithValue("@StartIndex", StartIndex);
            sqlCmd.Parameters.AddWithValue("@TotalRecord", TotalRecord);

            sqlCmd.Parameters.AddWithValue("@sKeyWord", sKeyword);
            dt = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);
            objMSSQLDBHandler.Close();
            return dt;

        }
        public List<ItemBO> SaveItem(ItemBO objItemBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_insert_item";

            sqlCmd.Parameters.AddWithValue("@Code", objItemBO.Code);
            sqlCmd.Parameters.AddWithValue("@Name", objItemBO.Name);
            sqlCmd.Parameters.AddWithValue("@BarCode", objItemBO.BarCode);
            sqlCmd.Parameters.AddWithValue("@Picture", objItemBO.Picture);
            sqlCmd.Parameters.AddWithValue("@SalePrice", objItemBO.SalePrice);
            sqlCmd.Parameters.AddWithValue("@TaxValue", objItemBO.TaxValue);
            sqlCmd.Parameters.AddWithValue("@PurchasePrice", objItemBO.PurchasePrice);
            sqlCmd.Parameters.AddWithValue("@NetPrice", objItemBO.NetPrice);
            sqlCmd.Parameters.AddWithValue("@TaxRate", objItemBO.TaxRate);
            sqlCmd.Parameters.AddWithValue("@MinStockValue", objItemBO.MinStockValue);
            sqlCmd.Parameters.AddWithValue("@BrandId", objItemBO.BrandId);
            sqlCmd.Parameters.AddWithValue("@BrandName", objItemBO.BrandName);
            sqlCmd.Parameters.AddWithValue("@CategoryId", objItemBO.CategoryId);
            sqlCmd.Parameters.AddWithValue("@CategoryName", objItemBO.CategoryName);
            sqlCmd.Parameters.AddWithValue("@ItemTypeId", objItemBO.ItemTypeId);
            sqlCmd.Parameters.AddWithValue("@ItemTypeName", objItemBO.ItemTypeName);
            sqlCmd.Parameters.AddWithValue("@AttributeId", objItemBO.AttributeId);
            sqlCmd.Parameters.AddWithValue("@AttributeName", objItemBO.AttributeName);
            sqlCmd.Parameters.AddWithValue("@Status", objItemBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", objItemBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", objItemBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", objItemBO.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", objItemBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@Location", objItemBO.Location);
            sqlCmd.Parameters.AddWithValue("@RackNo", objItemBO.RackNo);
            sqlCmd.Parameters.AddWithValue("@StoreId", objItemBO.StoreId);
            sqlCmd.Parameters.AddWithValue("@StoreName", objItemBO.StoreName);

            sqlCmd.Parameters.AddWithValue("@UnitId", objItemBO.UnitId);
            sqlCmd.Parameters.AddWithValue("@UnitName", objItemBO.UnitName);

            sqlCmd.Parameters.AddWithValue("@EcomPrice", objItemBO.EcomPrice);
            sqlCmd.Parameters.AddWithValue("@ItemSlug", objItemBO.ItemSlug);

            sqlCmd.Parameters.AddWithValue("@Description", objItemBO.Description);
            sqlCmd.Parameters.AddWithValue("@AvailableForECom", objItemBO.AvailableForECom);
            sqlCmd.Parameters.AddWithValue("@PerUnitPrice", objItemBO.PerUnitPrice);
            sqlCmd.Parameters.AddWithValue("@QuantityBoxLitre", objItemBO.QuantityBoxLitre);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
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
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        BarCode = dr["BarCode"].ToString(),
                        Picture = dr["Picture"].ToString(),
                        SalePrice = Convert.ToDouble(dr["SalePrice"]),
                        //TaxValue = Convert.ToDouble(dr["TaxValue"]),
                        PurchasePrice = Convert.ToDouble(dr["PurchasePrice"]),
                        NetPrice = Convert.ToDouble(dr["NetPrice"]),
                        TaxRate = Convert.ToDouble(dr["TaxRate"]),
                        MinStockValue = Convert.ToDouble(dr["MinStockValue"]),
                        BrandId = Convert.ToInt32(dr["BrandId"].ToString()),
                        BrandName = dr["BrandName"].ToString(),
                        CategoryId = Convert.ToInt32(dr["CategoryId"].ToString()),
                        CategoryName = dr["CategoryName"].ToString(),
                        ItemTypeId = Convert.ToInt32(dr["ItemTypeId"].ToString()),
                        ItemTypeName = dr["ItemTypeName"].ToString(),
                        AttributeId = Convert.ToInt32(dr["AttributeId"].ToString()),
                        AttributeName = dr["AttributeName"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        Location = dr["Location"].ToString(),
                        RackNo = dr["RackNo"].ToString(),
                        //StoreId = Convert.ToInt32(dr["StoreId"].ToString()),
                        StoreName = dr["StoreName"].ToString(),
                    });
                }

            }
            return lst;
        }
        public int SaveInventoryItem(ItemBO objItemBO,DataTable dtStore,DataTable dtVendor,DataTable dtAttribute)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_insert_item_new";

            sqlCmd.Parameters.AddWithValue("@Code", objItemBO.Code);
            sqlCmd.Parameters.AddWithValue("@Name", objItemBO.Name);
            sqlCmd.Parameters.AddWithValue("@BarCode", objItemBO.BarCode);
            sqlCmd.Parameters.AddWithValue("@Picture", objItemBO.Picture);
            sqlCmd.Parameters.AddWithValue("@SalePrice", objItemBO.SalePrice);
            sqlCmd.Parameters.AddWithValue("@TaxValue", objItemBO.TaxValue);
            sqlCmd.Parameters.AddWithValue("@PurchasePrice", objItemBO.PurchasePrice);
            sqlCmd.Parameters.AddWithValue("@NetPrice", objItemBO.NetPrice);
            sqlCmd.Parameters.AddWithValue("@TaxRate", objItemBO.TaxRate);
            sqlCmd.Parameters.AddWithValue("@MinStockValue", objItemBO.MinStockValue);
            sqlCmd.Parameters.AddWithValue("@BrandId", objItemBO.BrandId);
            sqlCmd.Parameters.AddWithValue("@BrandName", objItemBO.BrandName);
            sqlCmd.Parameters.AddWithValue("@CategoryId", objItemBO.CategoryId);
            sqlCmd.Parameters.AddWithValue("@CategoryName", objItemBO.CategoryName);
            sqlCmd.Parameters.AddWithValue("@ItemTypeId", objItemBO.ItemTypeId);
            sqlCmd.Parameters.AddWithValue("@ItemTypeName", objItemBO.ItemTypeName);
            sqlCmd.Parameters.AddWithValue("@Status", objItemBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", objItemBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", objItemBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", objItemBO.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", objItemBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@UnitId", objItemBO.UnitId);
            sqlCmd.Parameters.AddWithValue("@UnitName", objItemBO.UnitName);

            sqlCmd.Parameters.AddWithValue("@EcomPrice", objItemBO.EcomPrice);
            sqlCmd.Parameters.AddWithValue("@ItemSlug", objItemBO.ItemSlug);

            sqlCmd.Parameters.AddWithValue("@Description", objItemBO.Description);
            sqlCmd.Parameters.AddWithValue("@AvailableForECom", objItemBO.AvailableForECom);
            sqlCmd.Parameters.AddWithValue("@PerUnitPrice", objItemBO.PerUnitPrice);
            sqlCmd.Parameters.AddWithValue("@QuantityBoxLitre", objItemBO.QuantityBoxLitre);
            sqlCmd.Parameters.AddWithValue("@FeaturedForECom", objItemBO.FeaturedForECom);
            sqlCmd.Parameters.AddWithValue("@type_item_store", dtStore);
            sqlCmd.Parameters.AddWithValue("@type_item_vendor", dtVendor);
            sqlCmd.Parameters.AddWithValue("@type_item_attribute", dtAttribute);


            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
          
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                return 1;

            }
            else
            {
                return 0;
            }
            
        }
        public int UpdateInventoryItem(ItemBO objItemBO, DataTable dtStore, DataTable dtVendor, DataTable dtAttribute)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_update_item_new";
            sqlCmd.Parameters.AddWithValue("@Id", objItemBO.Id);
            sqlCmd.Parameters.AddWithValue("@Code", objItemBO.Code);
            sqlCmd.Parameters.AddWithValue("@Name", objItemBO.Name);
            sqlCmd.Parameters.AddWithValue("@BarCode", objItemBO.BarCode);
            sqlCmd.Parameters.AddWithValue("@Picture", objItemBO.Picture);
            sqlCmd.Parameters.AddWithValue("@SalePrice", objItemBO.SalePrice);
            sqlCmd.Parameters.AddWithValue("@TaxValue", objItemBO.TaxValue);
            sqlCmd.Parameters.AddWithValue("@PurchasePrice", objItemBO.PurchasePrice);
            sqlCmd.Parameters.AddWithValue("@NetPrice", objItemBO.NetPrice);
            sqlCmd.Parameters.AddWithValue("@TaxRate", objItemBO.TaxRate);
            sqlCmd.Parameters.AddWithValue("@MinStockValue", objItemBO.MinStockValue);
            sqlCmd.Parameters.AddWithValue("@BrandId", objItemBO.BrandId);
            sqlCmd.Parameters.AddWithValue("@BrandName", objItemBO.BrandName);
            sqlCmd.Parameters.AddWithValue("@CategoryId", objItemBO.CategoryId);
            sqlCmd.Parameters.AddWithValue("@CategoryName", objItemBO.CategoryName);
            sqlCmd.Parameters.AddWithValue("@ItemTypeId", objItemBO.ItemTypeId);
            sqlCmd.Parameters.AddWithValue("@ItemTypeName", objItemBO.ItemTypeName);
            sqlCmd.Parameters.AddWithValue("@Status", objItemBO.Status);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", objItemBO.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", objItemBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@UnitId", objItemBO.UnitId);
            sqlCmd.Parameters.AddWithValue("@UnitName", objItemBO.UnitName);
            sqlCmd.Parameters.AddWithValue("@EcomPrice", objItemBO.EcomPrice);
            sqlCmd.Parameters.AddWithValue("@ItemSlug", objItemBO.ItemSlug);
            sqlCmd.Parameters.AddWithValue("@Description", objItemBO.Description);
            sqlCmd.Parameters.AddWithValue("@AvailableForECom", objItemBO.AvailableForECom);
            sqlCmd.Parameters.AddWithValue("@PerUnitPrice", objItemBO.PerUnitPrice);
            sqlCmd.Parameters.AddWithValue("@QuantityBoxLitre", objItemBO.QuantityBoxLitre);
            sqlCmd.Parameters.AddWithValue("@FeaturedForECom", objItemBO.FeaturedForECom);
            sqlCmd.Parameters.AddWithValue("@type_item_store", dtStore);
            sqlCmd.Parameters.AddWithValue("@type_item_vendor", dtVendor);
            sqlCmd.Parameters.AddWithValue("@type_item_attribute", dtAttribute);


            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                return 1;

            }
            else
            {
                return 0;
            }

        }
        public List<ItemBO> UpdateItem(ItemBO objItemBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_update_item";
            sqlCmd.Parameters.AddWithValue("@Id", objItemBO.Id);
            sqlCmd.Parameters.AddWithValue("@Code", objItemBO.Code);
            sqlCmd.Parameters.AddWithValue("@Name", objItemBO.Name);
            sqlCmd.Parameters.AddWithValue("@BarCode", objItemBO.BarCode);
            sqlCmd.Parameters.AddWithValue("@Picture", objItemBO.Picture);
            sqlCmd.Parameters.AddWithValue("@SalePrice", objItemBO.SalePrice);
            sqlCmd.Parameters.AddWithValue("@TaxValue", objItemBO.TaxValue);
            sqlCmd.Parameters.AddWithValue("@PurchasePrice", objItemBO.PurchasePrice);
            sqlCmd.Parameters.AddWithValue("@NetPrice", objItemBO.NetPrice);
            sqlCmd.Parameters.AddWithValue("@TaxRate", objItemBO.TaxRate);
            sqlCmd.Parameters.AddWithValue("@MinStockValue", objItemBO.MinStockValue);
            sqlCmd.Parameters.AddWithValue("@BrandId", objItemBO.BrandId);
            sqlCmd.Parameters.AddWithValue("@BrandName", objItemBO.BrandName);
            sqlCmd.Parameters.AddWithValue("@CategoryId", objItemBO.CategoryId);
            sqlCmd.Parameters.AddWithValue("@CategoryName", objItemBO.CategoryName);
            sqlCmd.Parameters.AddWithValue("@ItemTypeId", objItemBO.ItemTypeId);
            sqlCmd.Parameters.AddWithValue("@ItemTypeName", objItemBO.ItemTypeName);
            sqlCmd.Parameters.AddWithValue("@AttributeId", objItemBO.AttributeId);
            sqlCmd.Parameters.AddWithValue("@AttributeName", objItemBO.AttributeName);
            sqlCmd.Parameters.AddWithValue("@Status", objItemBO.Status);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", objItemBO.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", objItemBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@Location", objItemBO.Location);
            sqlCmd.Parameters.AddWithValue("@RackNo", objItemBO.RackNo);
            sqlCmd.Parameters.AddWithValue("@StoreId", objItemBO.StoreId);
            sqlCmd.Parameters.AddWithValue("@StoreName", objItemBO.StoreName);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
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
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        BarCode = dr["BarCode"].ToString(),
                        Picture = dr["Picture"].ToString(),
                        SalePrice = Convert.ToDouble(dr["SalePrice"]),
                        //TaxValue = Convert.ToDouble(dr["TaxValue"]),
                        PurchasePrice = Convert.ToDouble(dr["PurchasePrice"]),
                        NetPrice = Convert.ToDouble(dr["NetPrice"]),
                        TaxRate = Convert.ToDouble(dr["TaxRate"]),
                        MinStockValue = Convert.ToDouble(dr["MinStockValue"]),
                        BrandId = Convert.ToInt32(dr["BrandId"].ToString()),
                        BrandName = dr["BrandName"].ToString(),
                        CategoryId = Convert.ToInt32(dr["CategoryId"].ToString()),
                        CategoryName = dr["CategoryName"].ToString(),
                        ItemTypeId = Convert.ToInt32(dr["ItemTypeId"].ToString()),
                        ItemTypeName = dr["ItemTypeName"].ToString(),
                        AttributeId = Convert.ToInt32(dr["AttributeId"].ToString()),
                        AttributeName = dr["AttributeName"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        Location = dr["Location"].ToString(),
                        RackNo = dr["RackNo"].ToString(),
                        //StoreId = Convert.ToInt32(dr["StoreId"].ToString()),
                        StoreName = dr["StoreName"].ToString(),

                    });
                }

            }
            return lst;
        }
        public List<ItemBO> DeleteItem(ItemBO objItemBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_delete_item";
            sqlCmd.Parameters.AddWithValue("@Id", objItemBO.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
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

                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<ItemBO> LoadItemById(ItemBO objItemBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_load_item_By_Id";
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
                        BarCode = dr["BarCode"].ToString(),
                        Picture = dr["Picture"].ToString(),
                        SalePrice = Convert.ToDouble(dr["SalePrice"]),
                        //TaxValue = Convert.ToDouble(dr["TaxValue"]),
                        PurchasePrice = Convert.ToDouble(dr["PurchasePrice"]),
                        NetPrice = Convert.ToDouble(dr["NetPrice"]),
                        TaxRate = Convert.ToDouble(dr["TaxRate"]),
                        MinStockValue = Convert.ToDouble(dr["MinStockValue"]),
                        BrandId = Convert.ToInt32(dr["BrandId"].ToString()),
                        BrandName = dr["BrandName"].ToString(),
                        CategoryId = Convert.ToInt32(dr["CategoryId"].ToString()),
                        CategoryName = dr["CategoryName"].ToString(),
                        ItemTypeId = Convert.ToInt32(dr["ItemTypeId"].ToString()),
                        ItemTypeName = dr["ItemTypeName"].ToString(),
                        AttributeId = Convert.ToInt32(dr["AttributeId"].ToString()),
                        AttributeName = dr["AttributeName"].ToString(),
                        Status = Convert.ToInt32(dr["Status"].ToString()),
                        Location = dr["Location"].ToString(),
                        RackNo = dr["RackNo"].ToString(),
                        //StoreId = Convert.ToInt32(dr["StoreId"].ToString()),
                        StoreName = dr["StoreName"].ToString(),
                    });
                }

            }
            return lst;
        }
        public DataSet LoadIventoryLookup()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataSet ds = new DataSet();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_item_lookup";
            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);

            objMSSQLDBHandler.Close();
            return ds;
        }
        public DataSet LoadEditIventoryLookup(ItemBO objItemBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataSet ds = new DataSet();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_item_edit_lookup";
            sqlCmd.Parameters.AddWithValue("@ItemId", objItemBO.Id);
            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);

            objMSSQLDBHandler.Close();
            return ds;
        }
        public DataSet LoadIventoryItemByIdLookup(ItemBO objItemBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataSet ds = new DataSet();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_load_item_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", objItemBO.Id);
            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);

            objMSSQLDBHandler.Close();
            return ds;
        }
        public List<ItemBO> LoadItemByType(ItemBO pObjItemBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_load_item_by_type_id_for_shop";
            sqlCmd.Parameters.AddWithValue("@TypeId", pObjItemBO.ItemTypeId);
            sqlCmd.Parameters.AddWithValue("@CustomerId", pObjItemBO.CustomerId);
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
                        CategoryId = Convert.ToInt32(dr["CategoryId"].ToString()),
                        BarCode = dr["BarCode"].ToString(),
                        Description = dr["Description"].ToString(),
                        MinStockValue = Convert.ToDouble(dr["MinStockValue"]),
                        SalePrice= Convert.ToDouble(dr["SalePrice"]),
                        BrandId = Convert.ToInt32(dr["BrandId"].ToString()),
                        UnitId = Convert.ToInt32(dr["UnitId"].ToString()),
                        TaxRate = Convert.ToDouble(dr["TaxRate"]),
                        TaxValue = Convert.ToDouble(dr["TaxValue"]),
                        UnitName = dr["UnitName"].ToString(),
                        PurchasePrice = Convert.ToDouble(dr["PurchasePrice"]),
                        NetPrice = Convert.ToDouble(dr["NetPrice"]),
                        BranchId = Convert.ToInt32(dr["BranchId"].ToString()),
                        PerUnitPrice = Convert.ToDouble(dr["PerUnitPrice"]),
                        QuantityBoxLitre = Convert.ToDouble(dr["QuantityBoxLitre"]),

                    });
                }

            }
            return lst;
        }
        public List<ItemInventoryBO> LoadItemInventory()
        {
            try
            {
                connection();
                con.Open();
                //DataTable dt=       co( "usp_hr_load_Zone");

                IList<ItemInventoryBO> ItemInventoryList = con.Query<ItemInventoryBO>("usp_rpt_inv_item_inventory", commandType: CommandType.StoredProcedure).ToList();
                con.Close();
                return ItemInventoryList.ToList();
            }
            catch (Exception)
            {
                throw;
            }

        }
        public List<ItemBO> LoadItemDapper()
        {
            try
            {
                connection();
                con.Open();
                //DataTable dt=       co( "usp_hr_load_Zone");

                IList<ItemBO> ItemInventoryList = con.Query<ItemBO>("usp_inv_load_item_dapper", commandType: CommandType.StoredProcedure).ToList();
                con.Close();
                return ItemInventoryList.ToList();
            }
            catch (Exception)
            {
                throw;
            }

        }
        public IEnumerable<ItemLedgerBO> GetItemLedger(ItemBO objItemBO)
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                parameter.Add("@ItemId", objItemBO.Id);
                parameter.Add("@StartDate", objItemBO.StartDate);
                var objDetails = SqlMapper.QueryMultiple(con, "usp_inv_item_ledger", parameter, commandType: CommandType.StoredProcedure);
                ItemLedgerBO ObjMaster = new ItemLedgerBO();
                ObjMaster.cItem = objDetails.Read<ItemBO>().ToList();
                ObjMaster.cItemStoreBO = objDetails.Read<ItemStoreBO>().ToList();
                ObjMaster.cItemGrnLedger = objDetails.Read<ItemGrnLedger>().ToList();

                List<ItemLedgerBO> ObjItemLedgerBO = new List<ItemLedgerBO>();
                //Add list of records into MasterDetails list  
                ObjItemLedgerBO.Add(ObjMaster);
                con.Close();
                return ObjItemLedgerBO;
            }
            catch (Exception)
            {
                con.Close();
                throw;
            }
        }
        public List<ItemBO> UpdateItemOpeningBalance(ItemBO objItemBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_item_opening_balance";
            sqlCmd.Parameters.AddWithValue("@Id", objItemBO.Id);
            sqlCmd.Parameters.AddWithValue("@OpeningBalance", objItemBO.OpeningBalance);
            sqlCmd.Parameters.AddWithValue("@Status", objItemBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", objItemBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", objItemBO.CreatedDate);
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

                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<ItemBO> LoadItemOpeingBalance(ItemBO pObjItemBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_inv_load_item_opening_balance_by_item_id";
            sqlCmd.Parameters.AddWithValue("@Id", pObjItemBO.Id);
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
                     
                        OpeningBalance = Convert.ToDouble(dr["OpeningBalance"]),

                    });
                }

            }
            return lst;
        }
        public List<ItemBO> LoadItemDataPOS(ItemBO objItemBO)
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                parameter.Add("@BarCode", objItemBO.BarCode);

                //DataTable dt=       co( "usp_hr_load_Zone");

                IList<ItemBO> List = con.Query<ItemBO>("usp_pointofsale_Item_load_by_Barcode", parameter, commandType: CommandType.StoredProcedure).ToList();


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
        // For Mobile Application
        public List<ItemBO> LoadItemForMobileApplication()
        {
            try
            {
                connection();
                con.Open();
                IList<ItemBO> List = con.Query<ItemBO>("usp_inv_load_item_for_mobile_app",commandType: CommandType.StoredProcedure).ToList();
                con.Close();
                return List.ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        public List<ItemBO> LoadFeatureItemForMobileApplication()
        {
            try
            {
                connection();
                con.Open();
                IList<ItemBO> List = con.Query<ItemBO>("usp_inv_load_feature_item_for_mobile_app", commandType: CommandType.StoredProcedure).ToList();
                con.Close();
                return List.ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        public List<ItemBO> LoadItemForMobileApplicationById(ItemBO objItemBO)
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@Id", objItemBO.Id);
                IList<ItemBO> List = con.Query<ItemBO>("usp_inv_load_item_By_Id_for_App", parameters,commandType: CommandType.StoredProcedure).ToList();
                con.Close();
                return List.ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        public List<ItemBO> LoadItemForMobileApplicationForSearch(ItemBO objItemBO)
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@Id", objItemBO.Code);
                IList<ItemBO> List = con.Query<ItemBO>("usp_inv_load_item_Search_for_app", parameters, commandType: CommandType.StoredProcedure).ToList();
                con.Close();
                return List.ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        public IEnumerable<HomePageAPIBO> HomePageAPI()
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                parameter.Add("@Status", 1);
                var objDetails = SqlMapper.QueryMultiple(con, "usp_inv_load_home_page_api_mobile_app", parameter, commandType: CommandType.StoredProcedure);
                HomePageAPIBO ObjMaster = new HomePageAPIBO();
                ObjMaster.cItemBO = objDetails.Read<ItemBO>().ToList();
                ObjMaster.cCategoryBO = objDetails.Read<CategoryBO>().ToList();
                ObjMaster.cBrandBO = objDetails.Read<BrandBO>().ToList();
             
                ObjMaster.cFeaturedItemBO= objDetails.Read<ItemBO>().ToList();
                ObjMaster.cAppHeaderSliderImageBO = objDetails.Read<AppHeaderSliderImageBO>().ToList();
                List<HomePageAPIBO> ObjItemLedgerBO = new List<HomePageAPIBO>();
                //Add list of records into MasterDetails list  
                ObjItemLedgerBO.Add(ObjMaster);
                con.Close();
                return ObjItemLedgerBO;
            }
            catch (Exception)
            {
                con.Close();
                throw;
            }
        }
        public IEnumerable<ProductDetailAPIBO> ProductDetailAPI(ProductDetailAPIBO pObjProductDetailAPIBO)
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                parameter.Add("@Id", pObjProductDetailAPIBO.ItemId);
                var objDetails = SqlMapper.QueryMultiple(con, "usp_inv_load_item_By_Id_for_App", parameter, commandType: CommandType.StoredProcedure);
                ProductDetailAPIBO ObjMaster = new ProductDetailAPIBO();
             
                ObjMaster.cItemBO = objDetails.Read<ItemBO>().ToList();
                ObjMaster.ctemAttributeBO = objDetails.Read<ItemAttributeBO>().ToList();
                ObjMaster.cItemSpecificationBO = objDetails.Read<ItemSpecificationBO>().ToList();

                ObjMaster.cItemPictureBO = objDetails.Read<ItemPictureBO>().ToList();
                ObjMaster.cItemReviewBO = objDetails.Read<ItemReviewBO>().ToList();
                List<ProductDetailAPIBO> ObjItemLedgerBO = new List<ProductDetailAPIBO>();
                //Add list of records into MasterDetails list  
                ObjItemLedgerBO.Add(ObjMaster);
                con.Close();
                return ObjItemLedgerBO;
            }
            catch (Exception)
            {
                con.Close();
                throw;
            }
        }
    }
}