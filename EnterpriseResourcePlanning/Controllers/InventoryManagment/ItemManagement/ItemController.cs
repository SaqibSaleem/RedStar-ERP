using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SecurityBO;
using SecurityBL;
using System.Data;
using InventoryBL;
using InventoryBO;
using GeneralSettingBL;
using System.IO;
using System.Web.Http.Cors;
namespace EnterpriseResourcePlanning.Controllers.InventoryManagment.ItemManagement
{
    public class ItemController : Controller
    {
        // GET: Item
        public ActionResult Index(string id, FormCollection collection)
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            HttpCookie cookie = new HttpCookie("StoredURLFromLastSession");
            cookie["LastVisited"] = "Item";
            cookie.Expires = DateTime.Now.AddDays(1);
            Response.Cookies.Add(cookie);
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10037;
            SecZoneGateBL objSecZoneGateBL = new SecZoneGateBL();
            DataSet dsLeftMenuSecurity = objSecZoneGateBL.LoadSecLeftMenu(objSecZoneGateBO);
            DataTable dtSecurity = dsLeftMenuSecurity.Tables[2];
            ViewData["dsLoadMenu"] = dsLeftMenuSecurity;
            if (dtSecurity.Rows.Count > 0)
            {
                Session["AddRight"] = dtSecurity.Rows[0]["AddRight"].ToString();
                Session["EditRight"] = dtSecurity.Rows[0]["EditRight"].ToString();
                Session["DeleteRight"] = dtSecurity.Rows[0]["DeleteRight"].ToString();
                Session["ViewRight"] = dtSecurity.Rows[0]["ViewRight"].ToString();
                Session["PrintRight"] = dtSecurity.Rows[0]["PrintRight"].ToString();

                ViewData["leftmenuOpen"] = dtSecurity.Rows[0]["ModuleName"].ToString();
                ViewData["leftmenu"] = dtSecurity.Rows[0]["FormName"].ToString();
            }
            int StartIndex = 0;
            if(id==null)
            {
                StartIndex = 0;
            }
            else
            {
                StartIndex = Convert.ToInt32(id);
            }
            ItemBL objItemBL = new ItemBL();
            DataSet dtItem = new DataSet();
            string sKeyWord = "";
            if (collection["txtSearchKeyWord"] != null)
            {
                sKeyWord = collection["txtSearchKeyWord"];
            }
                dtItem = objItemBL.LoadItemPagging(StartIndex, 30, sKeyWord);
            ViewData["dtItem"] = dtItem;
            return View();
        }
        public ActionResult AddNewItem()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            HttpCookie cookie = new HttpCookie("StoredURLFromLastSession");
            cookie["LastVisited"] = "Item";
            cookie.Expires = DateTime.Now.AddDays(1);
            Response.Cookies.Add(cookie);
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10064;
            SecZoneGateBL objSecZoneGateBL = new SecZoneGateBL();
            DataSet dsLeftMenuSecurity = objSecZoneGateBL.LoadSecLeftMenu(objSecZoneGateBO);
            DataTable dtSecurity = dsLeftMenuSecurity.Tables[2];
            ViewData["dsLoadMenu"] = dsLeftMenuSecurity;
            if (dtSecurity.Rows.Count > 0)
            {
                Session["AddRight"] = dtSecurity.Rows[0]["AddRight"].ToString();
                Session["EditRight"] = dtSecurity.Rows[0]["EditRight"].ToString();
                Session["DeleteRight"] = dtSecurity.Rows[0]["DeleteRight"].ToString();
                Session["ViewRight"] = dtSecurity.Rows[0]["ViewRight"].ToString();
                Session["PrintRight"] = dtSecurity.Rows[0]["PrintRight"].ToString();

                ViewData["leftmenuOpen"] = dtSecurity.Rows[0]["ModuleName"].ToString();
                ViewData["leftmenu"] = dtSecurity.Rows[0]["FormName"].ToString();
            }
            ItemBL objItemBL = new ItemBL();
            DataSet dsItemLookUp = objItemBL.LoadIventoryLookup();
            ViewData["ItemLookUp"] = dsItemLookUp;
            return View();
        }
        public ActionResult EditItem(string id)
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            HttpCookie cookie = new HttpCookie("StoredURLFromLastSession");
            cookie["LastVisited"] = "Item";
            cookie.Expires = DateTime.Now.AddDays(1);
            Response.Cookies.Add(cookie);
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10065;
            SecZoneGateBL objSecZoneGateBL = new SecZoneGateBL();
            DataSet dsLeftMenuSecurity = objSecZoneGateBL.LoadSecLeftMenu(objSecZoneGateBO);
            DataTable dtSecurity = dsLeftMenuSecurity.Tables[2];
            ViewData["dsLoadMenu"] = dsLeftMenuSecurity;
            if (dtSecurity.Rows.Count > 0)
            {
                Session["AddRight"] = dtSecurity.Rows[0]["AddRight"].ToString();
                Session["EditRight"] = dtSecurity.Rows[0]["EditRight"].ToString();
                Session["DeleteRight"] = dtSecurity.Rows[0]["DeleteRight"].ToString();
                Session["ViewRight"] = dtSecurity.Rows[0]["ViewRight"].ToString();
                Session["PrintRight"] = dtSecurity.Rows[0]["PrintRight"].ToString();

                ViewData["leftmenuOpen"] = dtSecurity.Rows[0]["ModuleName"].ToString();
                ViewData["leftmenu"] = dtSecurity.Rows[0]["FormName"].ToString();
            }
            ItemBL objItemBL = new ItemBL();
            ItemBO objItemBO = new ItemBO();
            objItemBO.Id = Convert.ToInt32(id);
            DataSet dsItemLookUp = objItemBL.LoadEditIventoryLookup(objItemBO);
            ViewData["ItemLookUp"] = dsItemLookUp;
            return View();
        }
        [HttpGet]
        public ActionResult LoadItem()
        {
            ItemBL itemBL = new ItemBL();
            var jsonResult = Json(itemBL.LoadItem(), JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
           // return Json(itemBL.LoadItem(), JsonRequestBehavior.AllowGet);
        }
        public ActionResult LoadItemByTypeForRemote(ItemBO pObjItemBO)
        {
            ItemBL itemBL = new ItemBL();
            var jsonResult = Json(itemBL.LoadItemByType(pObjItemBO), JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
            // return Json(itemBL.LoadItem(), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult LoadItemById(string id)
        {
            ItemBO itemBO = new ItemBO();
            itemBO.Id = Convert.ToInt32(id);
            ItemBL itemBL = new ItemBL();
            return Json(itemBL.LoadItemById(itemBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult LoadItemByCode(string id)
        {
            ItemBO itemBO = new ItemBO();
            itemBO.BarCode = id;
            ItemBL itemBL = new ItemBL();
            return Json(itemBL.LoadItemDataPOS(itemBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult DeleteItem(string id)
        {
            ItemBO itemBO = new ItemBO();
            itemBO.Id = Convert.ToInt32(id);
            ItemBL itemBL = new ItemBL();
            return Json(itemBL.DeleteItem(itemBO), JsonRequestBehavior.AllowGet);
        }
//        [HttpPost]
        [HttpPost, ValidateInput(false)]
        public ActionResult SaveItem(FormCollection collection)
        {
            ItemBO itemBO = new ItemBO();
            itemBO.Code = collection["Code"];
            itemBO.Name = collection["Name"];
            itemBO.BarCode = collection["BarCode"];
            HttpFileCollectionBase files = Request.Files;
            if (files.Count > 0)
            {
                HttpPostedFileBase file = files[0];
                string fname;
                fname = file.FileName;
                fname = Path.Combine(Server.MapPath("~/ItemPicture/"), fname);
                var baseUrl = string.Format("{0}://{1}{2}", Request.Url.Scheme, Request.Url.Authority, Url.Content("~"));
                file.SaveAs(fname);
                itemBO.Picture = baseUrl + "ItemPicture/" + file.FileName;
            }
            else
            {
                itemBO.Picture = "NoUpdate";
            }
            if (collection["Status"] == null)
            {
                itemBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                itemBO.Status = 1;
            }
            itemBO.BrandId = Convert.ToInt32(collection["cmbBrand"]);
            itemBO.BrandName = collection["BrandName"];
            itemBO.CategoryId = Convert.ToInt32(collection["CategoryId"]);
            itemBO.CategoryName = collection["CategoryName"];
            itemBO.ItemTypeId = Convert.ToInt32(collection["ItemTypeId"]);
            itemBO.ItemTypeName = collection["ItemTypeName"];
            itemBO.AttributeId = Convert.ToInt32(collection["cmbAttribute"]);
            itemBO.AttributeName = collection["AttributeName"];
            itemBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            itemBO.CreatedDate = System.DateTime.Now;
            itemBO.ModifiedDate = System.DateTime.Now;
            itemBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            itemBO.SalePrice = Convert.ToDouble(collection["SalePrice"]);
            itemBO.TaxValue = Convert.ToDouble(collection["TaxValue"]);
            itemBO.PurchasePrice = Convert.ToDouble(collection["PurchasePrice"]);
            itemBO.NetPrice = Convert.ToDouble(collection["NetPrice"]);
            itemBO.TaxRate = Convert.ToDouble(collection["TaxRate"]);
            itemBO.MinStockValue = Convert.ToDouble(collection["MinStockValue"]);
            itemBO.Location = collection["Location"];
            itemBO.RackNo = collection["RackNo"];
            itemBO.StoreId = Convert.ToInt32(collection["StoreId"]);
            itemBO.StoreName = collection["StoreName"];
            itemBO.PerUnitPrice =Convert.ToDouble(collection["PerUnitPrice"]);
            itemBO.EcomPrice= Convert.ToDouble(collection["ECommPrice"]);
            if (collection["ChkAvailableForEcom"] == null)
            {
                itemBO.AvailableForECom = 0;
            }
            else
            {
                itemBO.AvailableForECom = 1;
            }
            itemBO.ItemSlug = collection["ItemSlug"];
            itemBO.Description = collection["Description"];
            itemBO.QuantityBoxLitre=Convert.ToDouble(collection["txtQuntityLtrBox"]);
            ItemBL itemBL = new ItemBL();
            return Json(itemBL.SaveItem(itemBO), JsonRequestBehavior.AllowGet);

        }
        [HttpPost, ValidateInput(false)]
        public ActionResult SaveInventoryItem(FormCollection collection)
        {
            ItemBO itemBO = new ItemBO();
            //if(collection["Code"])
            itemBO.Code = collection["Code"];
            itemBO.Name = collection["Name"];
            itemBO.BarCode = collection["BarCode"];
            HttpFileCollectionBase files = Request.Files;
            if (files.Count > 0)
            {
                HttpPostedFileBase file = files[0];
                string fname;
                fname = file.FileName;
                if (fname != "")
                {
                    fname = Path.Combine(Server.MapPath("~/ItemPicture/"), fname);
                    var baseUrl = string.Format("{0}://{1}{2}", Request.Url.Scheme, Request.Url.Authority, Url.Content("~"));
                    file.SaveAs(fname);
                    itemBO.Picture = baseUrl + "ItemPicture/" + file.FileName;
                }
                else
                {
                    itemBO.Picture = "NoUpdate";
                }
            }
            else
            {
                itemBO.Picture = "NoUpdate";
            }
            if (collection["Status"] == null)
            {
                itemBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                itemBO.Status = 1;
            }
            itemBO.BrandId = Convert.ToInt32(collection["cmbBrand"]);
            itemBO.BrandName = collection["BrandName"];
            itemBO.CategoryId = Convert.ToInt32(collection["cmbCategory"]);
            itemBO.CategoryName = collection["CategoryName"];
            itemBO.ItemTypeId = Convert.ToInt32(collection["cmbItemType"]);
            itemBO.ItemTypeName = collection["ItemTypeName"];
            //itemBO.AttributeId = Convert.ToInt32(collection["AttributeId"]);
            //itemBO.AttributeName = collection["AttributeName"];
            itemBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            itemBO.CreatedDate = System.DateTime.Now;
            itemBO.ModifiedDate = System.DateTime.Now;
            itemBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            if(collection["SalePrice"]==null || collection["SalePrice"] =="")
            {
                itemBO.SalePrice = 0;
            }
            else
            {
                itemBO.SalePrice = Convert.ToDouble(collection["SalePrice"]);
            }
           if(collection["TaxValue"]==null || collection["TaxValue"] =="")
            {
                itemBO.TaxValue = 0;
            }
           else
            {
                itemBO.TaxValue = Convert.ToDouble(collection["TaxValue"]);
            }
           if(collection["PurchasePrice"]==null || collection["PurchasePrice"] =="")
            {
                itemBO.PurchasePrice = 0;
            }
           else
            {
                itemBO.PurchasePrice = Convert.ToDouble(collection["PurchasePrice"]);
            }
            if (collection["NetPrice"] == null || collection["NetPrice"] == "")
            {
                itemBO.NetPrice = 0;
            }
            else
            {
                itemBO.NetPrice = Convert.ToDouble(collection["NetPrice"]);
            }
            if (collection["TaxRate"] == null || collection["TaxRate"]=="")
            {
                itemBO.TaxRate = 0;
            }
            else
            {
                itemBO.TaxRate = Convert.ToDouble(collection["TaxRate"]);
            }
            if(collection["MinStockValue"]==null || collection["MinStockValue"] == "")
            {
                itemBO.MinStockValue = 0;
            }
            else
            {
                itemBO.MinStockValue = Convert.ToDouble(collection["MinStockValue"]);
            }
            if (collection["cmbUnit"] == null || collection["cmbUnit"] == "")
            {
                itemBO.UnitId = 0;
            }
            else {
                itemBO.UnitId = Convert.ToInt32(collection["cmbUnit"]);
            }
            if (collection["UnitName"] == null || collection["UnitName"]=="")
            {
                itemBO.UnitName = "";
            }
            else
            {
                itemBO.UnitName = collection["UnitName"];
            }
            if(collection["PerUnitPrice"]==null || collection["PerUnitPrice"]=="")
            {
                itemBO.PerUnitPrice = 0;
            }
            else
            {
                itemBO.PerUnitPrice = Convert.ToDouble(collection["PerUnitPrice"]);
            }
            if (collection["ECommPrice"] == null || collection["ECommPrice"] == "")
            {
                itemBO.EcomPrice = 0;
            }
            else
            {
                itemBO.EcomPrice = Convert.ToDouble(collection["ECommPrice"]);
            }
            if (collection["ChkAvailableForEcom"] == null)
            {
                itemBO.AvailableForECom = 0;
            }
            else
            {
                itemBO.AvailableForECom = 1;
            }
            if(collection["chkFeaturedEcom"]==null)
            {
                itemBO.FeaturedForECom = 0;
            }
            else
            {
                itemBO.FeaturedForECom = 1;
            }
            itemBO.ItemSlug = collection["ItemSlug"];
            itemBO.Description = collection["Description"];
            if(collection["txtQuntityLtrBox"]=="" || collection["txtQuntityLtrBox"]==null)
            {
                itemBO.QuantityBoxLitre =0;
            }
            else
            {
                itemBO.QuantityBoxLitre = Convert.ToDouble(collection["txtQuntityLtrBox"]);
            }
            
            /* itemBO.Location = collection["Location"];
             itemBO.RackNo = collection["RackNo"];
             itemBO.StoreId = Convert.ToInt32(collection["StoreId"]);
             itemBO.StoreName = collection["StoreName"];
             */
            //txtStoreId
            DataTable dtStore = new DataTable();
            dtStore.Columns.Add("StoreId",typeof(int));
            dtStore.Columns.Add("StoreName", typeof(string));
            dtStore.Columns.Add("RackNo", typeof(int));
            dtStore.Columns.Add("Location", typeof(string));
            if(collection["txtStoreId[]"]!=null)
            { 
            string[] arrStoreId = collection["txtStoreId[]"].Split(',');
                string[] arrStoreName = collection["txtStoreName[]"].Split(',');
                string[] arrRackNo = collection["txtRackNo[]"].Split(',');
                string[] arrLocation = collection["txtLocation[]"].Split(',');

                if (arrStoreId.Length > 0)
                {
                    for (int k = 0; k < arrStoreId.Length; k++)
                    {
                        int StoreId = 0;
                        int RockNo = 0;
                        string StoreName = "";
                        string Location = "";
                        if (arrStoreId[k] == null || arrStoreId[k] == "")
                        {
                            StoreId = 0;
                        }
                        else
                        {
                            StoreId = Convert.ToInt32(arrStoreId[k].ToString());
                        }
                        if (arrStoreName[k] == null || arrStoreName[k] == "")
                        {
                            StoreName = "";
                        }
                        else
                        {
                            StoreName = arrStoreName[k].ToString();
                        }
                        if (arrRackNo[k] == null || arrRackNo[k] == "")
                        {
                            RockNo = 0;
                        }
                        else
                        {
                            RockNo = Convert.ToInt32(arrRackNo[k].ToString());
                        }
                        if (arrLocation[k] == null || arrLocation[k] == "")
                        {
                            Location = "";
                        }
                        else
                        {
                            Location = arrLocation[k].ToString();
                        }
                        dtStore.Rows.Add(StoreId,
                            StoreName,
                            RockNo,
                          Location);
                    }
                }
            }

            DataTable dtVendor = new DataTable();
            dtVendor.Columns.Add("VendorId", typeof(int));
            dtVendor.Columns.Add("VendorName", typeof(string));
            if (collection["txtVendorId[]"]!=null)
            { 
            string[] arrVendorId = collection["txtVendorId[]"].Split(',');
            string[] arrVendorName = collection["txtVendorName[]"].Split(',');

            if (arrVendorId.Length>0)
            {
                for (int k = 0; k < arrVendorId.Length; k++)
                {
                    int VendorId = 0;
                    string VendorName = "";
                    if(arrVendorId[k]==null || arrVendorId[k] =="")
                    {
                        VendorId = 0;
                    }
                    else
                    {
                        VendorId=Convert.ToInt32(arrVendorId[k].ToString());
                    }
                    if (arrVendorName[k] == null || arrVendorName[k] == "")
                    {
                        VendorName = "";
                    }
                    else
                    {
                        VendorName = arrVendorName[k].ToString();
                    }
                    dtVendor.Rows.Add(VendorId,
                      VendorName
                        );
                }
                }
            }


            DataTable dtAttribute = new DataTable();
            dtAttribute.Columns.Add("AttributeId", typeof(int));
            dtAttribute.Columns.Add("AttributeName", typeof(string));
            dtAttribute.Columns.Add("AttributeValue", typeof(string));
            if(collection["txtAttributeId[]"]!=null)
            { 
            string[] arrAttributeId = collection["txtAttributeId[]"].Split(',');
            string[] arrAttributeName = collection["txtAttributeName[]"].Split(',');
            string[] arrAttributeValue = collection["txtAttributeValue[]"].Split(',');
                if (arrAttributeId.Length > 0)
                {
                    for (int k = 0; k < arrAttributeId.Length; k++)
                    {
                        int AttributerId = 0;
                        string AttributeName = "";
                        string AttributeValue = "";
                        if (arrAttributeId[k] == null || arrAttributeId[k] == "")
                        {
                            AttributerId = 0;
                        }
                        else
                        {
                            AttributerId = Convert.ToInt32(arrAttributeId[k].ToString());
                        }
                        if (arrAttributeName[k] == null || arrAttributeName[k] == "")
                        {
                            AttributeName = "";
                        }
                        else
                        {
                            AttributeName = arrAttributeName[k].ToString();
                        }
                        if (arrAttributeValue[k] == null || arrAttributeValue[k] == "")
                        {
                            AttributeValue = "";
                        }
                        else
                        {
                            AttributeValue = arrAttributeValue[k].ToString();
                        }
                        dtAttribute.Rows.Add(AttributerId,
                            AttributeName,
                           AttributeValue
                            );
                    }
                }
            }
            ItemBL itemBL = new ItemBL();
            int Status = itemBL.SaveInventoryItem(itemBO,dtStore,dtVendor,dtAttribute);
            if (Status == 1)
            {
                return RedirectToAction("Index", "Item");//View("~/Employee");
            }
            return View();

        }
        [HttpPost, ValidateInput(false)]
        public ActionResult UpdateInventoryItem(FormCollection collection)
        {
            ItemBO itemBO = new ItemBO();
            itemBO.Id = Convert.ToInt32(collection["hdId"]);
            itemBO.Code = collection["Code"];
            itemBO.Name = collection["Name"];
            itemBO.BarCode = collection["BarCode"];
            HttpFileCollectionBase files = Request.Files;
            if (files.Count > 0)
            {
                HttpPostedFileBase file = files[0];
                string fname;
                fname = file.FileName;
                if (fname != "")
                {
                    fname = Path.Combine(Server.MapPath("~/ItemPicture/"), fname);
                    var baseUrl = string.Format("{0}://{1}{2}", Request.Url.Scheme, Request.Url.Authority, Url.Content("~"));
                    file.SaveAs(fname);
                    itemBO.Picture = baseUrl + "ItemPicture/" + file.FileName;
                }
                else
                {
                    itemBO.Picture = "NoUpdate";
                }
            }
            else
            {
                itemBO.Picture = "NoUpdate";
            }
            if (collection["Status"] == null)
            {
                itemBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                itemBO.Status = 1;
            }
            itemBO.BrandId = Convert.ToInt32(collection["cmbBrand"]);
            itemBO.BrandName = collection["BrandName"];
            itemBO.CategoryId = Convert.ToInt32(collection["cmbCategory"]);
            itemBO.CategoryName = collection["CategoryName"];
            itemBO.ItemTypeId = Convert.ToInt32(collection["cmbItemType"]);
            itemBO.ItemTypeName = collection["ItemTypeName"];
            //itemBO.AttributeId = Convert.ToInt32(collection["AttributeId"]);
            //itemBO.AttributeName = collection["AttributeName"];
            itemBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            itemBO.CreatedDate = System.DateTime.Now;
            itemBO.ModifiedDate = System.DateTime.Now;
            itemBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            if (collection["SalePrice"] == "" || collection["SalePrice"] == null)
            {
                itemBO.SalePrice = 0;
            }
            else
            {
                itemBO.SalePrice = Convert.ToDouble(collection["SalePrice"]);
            }
            if (collection["TaxValue"] == "" || collection["TaxValue"] == null)
            {
                itemBO.TaxValue = 0;
            }
            else
            {
                itemBO.TaxValue = Convert.ToDouble(collection["TaxValue"]);
            }
            if (collection["PurchasePrice"] == "" || collection["PurchasePrice"] == null)
            {
                itemBO.PurchasePrice = 0;
            }
            else
            {
                itemBO.PurchasePrice = Convert.ToDouble(collection["PurchasePrice"]);
            }
            if (collection["NetPrice"] == "" || collection["NetPrice"] == null)
            {
                itemBO.NetPrice = 0;
            }
            else
            {
                itemBO.NetPrice = Convert.ToDouble(collection["NetPrice"]);
            }
            if (collection["TaxRate"] == "" || collection["TaxRate"] == null)
            {
                itemBO.TaxRate = 0;
            }
            else
            {
                itemBO.TaxRate = Convert.ToDouble(collection["TaxRate"]);
            }
            if (collection["MinStockValue"] == "" || collection["MinStockValue"] == null)
            {
                itemBO.MinStockValue = 0;
            }
            else
            {
                itemBO.MinStockValue = Convert.ToDouble(collection["MinStockValue"]);
            }

            if (collection["cmbUnit"] == null || collection["cmbUnit"] == "")
            {
                itemBO.UnitId = 0;
            }
            else
            {
                itemBO.UnitId = Convert.ToInt32(collection["cmbUnit"]);
            }
            if (collection["UnitName"] == null || collection["UnitName"] == "")
            {
                itemBO.UnitName = "";
            }
            else
            {
                itemBO.UnitName = collection["UnitName"];
            }
            if (collection["PerUnitPrice"] == "" || collection["PerUnitPrice"] == null)
            {
                itemBO.PerUnitPrice = 0;
            }
            else
            {
                itemBO.PerUnitPrice = Convert.ToDouble(collection["PerUnitPrice"]);
            }
            
            if(collection["ECommPrice"]==null || collection["ECommPrice"]=="")
            {
                itemBO.EcomPrice = 0;
            }
            else
            {
                itemBO.EcomPrice = Convert.ToDouble(collection["ECommPrice"]);
            }
            if (collection["ChkAvailableForEcom"] == null)
            {
                itemBO.AvailableForECom = 0;
            }
            else
            {
                itemBO.AvailableForECom = 1;
            }
            if (collection["chkFeaturedEcom"] == null)
            {
                itemBO.FeaturedForECom = 0;
            }
            else
            {
                itemBO.FeaturedForECom = 1;
            }
            itemBO.ItemSlug = collection["ItemSlug"];
            itemBO.Description = collection["Description"];
            if (collection["txtQuntityLtrBox"] == "" || collection["txtQuntityLtrBox"] == null)
            {
                itemBO.QuantityBoxLitre = 0;
            }
            else
            {
                itemBO.QuantityBoxLitre = Convert.ToDouble(collection["txtQuntityLtrBox"]);
            }

            /* itemBO.Location = collection["Location"];
             itemBO.RackNo = collection["RackNo"];
             itemBO.StoreId = Convert.ToInt32(collection["StoreId"]);
             itemBO.StoreName = collection["StoreName"];
             */
            //txtStoreId
            DataTable dtStore = new DataTable();
            dtStore.Columns.Add("StoreId", typeof(int));
            dtStore.Columns.Add("StoreName", typeof(string));
            dtStore.Columns.Add("RackNo", typeof(int));
            dtStore.Columns.Add("Location", typeof(string));
           
            if (collection["txtStoreId[]"] != null)
            {

                string[] arrStoreId = collection["txtStoreId[]"].Split(',');

                string[] arrStoreName = collection["txtStoreName[]"].Split(',');
                string[] arrRackNo = collection["txtRackNo[]"].Split(',');
                string[] arrLocation = collection["txtLocation[]"].Split(',');
                if (arrStoreId.Length > 0)
                {
                    for (int k = 0; k < arrStoreId.Length; k++)
                    {
                        dtStore.Rows.Add(Convert.ToInt32(arrStoreId[k].ToString()),
                            arrStoreName[k].ToString(), Convert.ToInt32(arrRackNo[k].ToString()),
                           arrLocation[k].ToString());
                    }
                }
            }
            DataTable dtVendor = new DataTable();
            dtVendor.Columns.Add("VendorId", typeof(int));
            dtVendor.Columns.Add("VendorName", typeof(string));

            if (collection["txtVendorId[]"] != null)
            {
                string[] arrVendorId = collection["txtVendorId[]"].Split(',');
                string[] arrVendorName = collection["txtVendorName[]"].Split(',');

                if (arrVendorId.Length > 0)
                {
                    for (int k = 0; k < arrVendorId.Length; k++)
                    {
                        dtVendor.Rows.Add(Convert.ToInt32(arrVendorId[k].ToString()),
                            arrVendorName[k].ToString()
                            );
                    }
                }
            }
            DataTable dtAttribute = new DataTable();
            dtAttribute.Columns.Add("AttributeId", typeof(int));
            dtAttribute.Columns.Add("AttributeName", typeof(string));
            dtAttribute.Columns.Add("AttributeValue", typeof(string));
            if (collection["txtAttributeId[]"] != null)
            {
                string[] arrAttributeId = collection["txtAttributeId[]"].Split(',');
                string[] arrAttributeName = collection["txtAttributeName[]"].Split(',');
                string[] arrAttributeValue = collection["txtAttributeValue[]"].Split(',');
                if (arrAttributeId.Length > 0)
                {
                    for (int k = 0; k < arrAttributeId.Length; k++)
                    {
                        dtAttribute.Rows.Add(Convert.ToInt32(arrAttributeId[k].ToString()),
                            arrAttributeName[k].ToString(),
                            arrAttributeValue[k].ToString()
                            );
                    }
                }
            }
            ItemBL itemBL = new ItemBL();
            int Status = itemBL.UpdateInventoryItem(itemBO, dtStore, dtVendor, dtAttribute);
            if (Status == 1)
            {
                return RedirectToAction("Index", "Item");//View("~/Employee");
            }
            return View();

        }
        [HttpPost]
        public ActionResult UpdateItem(FormCollection collection)
        {
            ItemBO itemBO = new ItemBO();
            itemBO.Id = Convert.ToInt32(collection["hdId"]);
            itemBO.Code = collection["Code"];
            itemBO.Name = collection["Name"];
            itemBO.BarCode = collection["BarCode"];
            HttpFileCollectionBase files = Request.Files;
            if (files.Count > 0)
            {
                HttpPostedFileBase file = files[0];
                string fname;
                fname = file.FileName;
                fname = Path.Combine(Server.MapPath("~/ItemPicture/"), fname);
                var baseUrl = string.Format("{0}://{1}{2}", Request.Url.Scheme, Request.Url.Authority, Url.Content("~"));
                file.SaveAs(fname);
                itemBO.Picture = baseUrl + "ItemPicture/" + file.FileName;
            }
            else
            {
                itemBO.Picture = "NoUpdate";
            }
            if (collection["Status"] == null)
            {
                itemBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                itemBO.Status = 1;
            }
            itemBO.BrandId = Convert.ToInt32(collection["BrandId"]);
            itemBO.BrandName = collection["BrandName"];
            itemBO.CategoryId = Convert.ToInt32(collection["CategoryId"]);
            itemBO.CategoryName = collection["CategoryName"];
            itemBO.ItemTypeId = Convert.ToInt32(collection["ItemTypeId"]);
            itemBO.ItemTypeName = collection["ItemTypeName"];
            itemBO.AttributeId = Convert.ToInt32(collection["AttributeId"]);
            itemBO.AttributeName = collection["AttributeName"];
            itemBO.ModifiedDate = System.DateTime.Now;
            itemBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            itemBO.SalePrice = Convert.ToDouble(collection["SalePrice"]);
            itemBO.TaxValue = Convert.ToDouble(collection["TaxValue"]);
            itemBO.PurchasePrice = Convert.ToDouble(collection["PurchasePrice"]);
            itemBO.NetPrice = Convert.ToDouble(collection["NetPrice"]);
            itemBO.TaxRate = Convert.ToDouble(collection["TaxRate"]);
            itemBO.MinStockValue = Convert.ToDouble(collection["MinStockValue"]);
            itemBO.Location = collection["Location"];
            itemBO.RackNo = collection["RackNo"];
            itemBO.StoreId = Convert.ToInt32(collection["StoreId"]);
            itemBO.StoreName = collection["StoreName"];

            ItemBL itemBL = new ItemBL();
            return Json(itemBL.UpdateItem(itemBO), JsonRequestBehavior.AllowGet);
        }
        // Inventory
        public ActionResult InverntoryMobile()
        {
            return View();
        }
        // Inventory Item
        public ActionResult InverntoryItem()
        {
            return View();
        }
        public ActionResult InverntoryItemDetails(string id)
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10037;
            SecZoneGateBL objSecZoneGateBL = new SecZoneGateBL();
            DataSet dsLeftMenuSecurity = objSecZoneGateBL.LoadSecLeftMenu(objSecZoneGateBO);
            DataTable dtSecurity = dsLeftMenuSecurity.Tables[2];
            ViewData["dsLoadMenu"] = dsLeftMenuSecurity;
            if (dtSecurity.Rows.Count > 0)
            {
                Session["AddRight"] = dtSecurity.Rows[0]["AddRight"].ToString();
                Session["EditRight"] = dtSecurity.Rows[0]["EditRight"].ToString();
                Session["DeleteRight"] = dtSecurity.Rows[0]["DeleteRight"].ToString();
                Session["ViewRight"] = dtSecurity.Rows[0]["ViewRight"].ToString();
                Session["PrintRight"] = dtSecurity.Rows[0]["PrintRight"].ToString();

                ViewData["leftmenuOpen"] = dtSecurity.Rows[0]["ModuleName"].ToString();
                ViewData["leftmenu"] = dtSecurity.Rows[0]["FormName"].ToString();
            }
            ItemBO itemBO = new ItemBO();
            itemBO.Id = Convert.ToInt32(id);
            ItemBL itemBL = new ItemBL();
            DataSet dsItemDetail = itemBL.LoadIventoryItemByIdLookup(itemBO);
            ViewData["ItemDetail"] = dsItemDetail;
            return View();
        }
        [HttpGet]
        public ActionResult LoadItemByIdCustomerId(string id,string cid)
        {
            ItemBO itemBO = new ItemBO();
            itemBO.Id = Convert.ToInt32(id);
            ItemBL itemBL = new ItemBL();
            return Json(itemBL.LoadItemById(itemBO), JsonRequestBehavior.AllowGet);
        }
        public ActionResult InverntoryItemList()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            HttpCookie cookie = new HttpCookie("StoredURLFromLastSession");
            cookie["LastVisited"] = "Item/InverntoryItemList";
            cookie.Expires = DateTime.Now.AddDays(1);
            Response.Cookies.Add(cookie);
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10122;
            SecZoneGateBL objSecZoneGateBL = new SecZoneGateBL();
            DataSet dsLeftMenuSecurity = objSecZoneGateBL.LoadSecLeftMenu(objSecZoneGateBO);
            DataTable dtSecurity = dsLeftMenuSecurity.Tables[2];
            ViewData["dsLoadMenu"] = dsLeftMenuSecurity;
            if (dtSecurity.Rows.Count > 0)
            {
                Session["AddRight"] = dtSecurity.Rows[0]["AddRight"].ToString();
                Session["EditRight"] = dtSecurity.Rows[0]["EditRight"].ToString();
                Session["DeleteRight"] = dtSecurity.Rows[0]["DeleteRight"].ToString();
                Session["ViewRight"] = dtSecurity.Rows[0]["ViewRight"].ToString();
                Session["PrintRight"] = dtSecurity.Rows[0]["PrintRight"].ToString();
                ViewData["leftmenuOpen"] = dtSecurity.Rows[0]["ModuleName"].ToString();
                ViewData["leftmenu"] = dtSecurity.Rows[0]["FormName"].ToString();
            }
            ItemBL objItemBL = new ItemBL();
            return View(objItemBL.LoadItemInventory().ToList());
        }

        public ActionResult InverntoryItemListPrint()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            
            ItemBL objItemBL = new ItemBL();
            return View(objItemBL.LoadItemInventory().ToList());
        }
        public ActionResult InventoryItemLedger()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            HttpCookie cookie = new HttpCookie("StoredURLFromLastSession");
            cookie["LastVisited"] = "Item/InventoryItemLedger";
            cookie.Expires = DateTime.Now.AddDays(1);
            Response.Cookies.Add(cookie);
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10123;
            SecZoneGateBL objSecZoneGateBL = new SecZoneGateBL();
            DataSet dsLeftMenuSecurity = objSecZoneGateBL.LoadSecLeftMenu(objSecZoneGateBO);
            DataTable dtSecurity = dsLeftMenuSecurity.Tables[2];
            ViewData["dsLoadMenu"] = dsLeftMenuSecurity;
            if (dtSecurity.Rows.Count > 0)
            {
                Session["AddRight"] = dtSecurity.Rows[0]["AddRight"].ToString();
                Session["EditRight"] = dtSecurity.Rows[0]["EditRight"].ToString();
                Session["DeleteRight"] = dtSecurity.Rows[0]["DeleteRight"].ToString();
                Session["ViewRight"] = dtSecurity.Rows[0]["ViewRight"].ToString();
                Session["PrintRight"] = dtSecurity.Rows[0]["PrintRight"].ToString();
                ViewData["leftmenuOpen"] = dtSecurity.Rows[0]["ModuleName"].ToString();
                ViewData["leftmenu"] = dtSecurity.Rows[0]["FormName"].ToString();
            }
            ItemBL objItemBL = new ItemBL();
            return View(objItemBL.LoadItemDapper().ToList());
        }
        [HttpPost]
        public ActionResult InventoryItemLedgerReport(FormCollection formCollection)
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            HttpCookie cookie = new HttpCookie("StoredURLFromLastSession");
            cookie["LastVisited"] = "Item/InventoryItemLedger";
            cookie.Expires = DateTime.Now.AddDays(1);
            Response.Cookies.Add(cookie);
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10123;
            SecZoneGateBL objSecZoneGateBL = new SecZoneGateBL();
            DataSet dsLeftMenuSecurity = objSecZoneGateBL.LoadSecLeftMenu(objSecZoneGateBO);
            DataTable dtSecurity = dsLeftMenuSecurity.Tables[2];
            ViewData["dsLoadMenu"] = dsLeftMenuSecurity;
            if (dtSecurity.Rows.Count > 0)
            {
                Session["AddRight"] = dtSecurity.Rows[0]["AddRight"].ToString();
                Session["EditRight"] = dtSecurity.Rows[0]["EditRight"].ToString();
                Session["DeleteRight"] = dtSecurity.Rows[0]["DeleteRight"].ToString();
                Session["ViewRight"] = dtSecurity.Rows[0]["ViewRight"].ToString();
                Session["PrintRight"] = dtSecurity.Rows[0]["PrintRight"].ToString();
                ViewData["leftmenuOpen"] = dtSecurity.Rows[0]["ModuleName"].ToString();
                ViewData["leftmenu"] = dtSecurity.Rows[0]["FormName"].ToString();
            }
            ItemBL objItemBL = new ItemBL();
            ItemBO objItemBO = new ItemBO();
            objItemBO.Id = Convert.ToInt32(formCollection["ItemId"]); ;
            objItemBO.StartDate = Convert.ToDateTime(formCollection["txtStartDate"]);
            return View(objItemBL.GetItemLedger(objItemBO).ToList());
        }
        [HttpGet]
        public ActionResult InventoryLinkItemLedgerReport(string id,string sDate)
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            HttpCookie cookie = new HttpCookie("StoredURLFromLastSession");
            cookie["LastVisited"] = "Item/InventoryItemLedger";
            cookie.Expires = DateTime.Now.AddDays(1);
            Response.Cookies.Add(cookie);
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10123;
            SecZoneGateBL objSecZoneGateBL = new SecZoneGateBL();
            DataSet dsLeftMenuSecurity = objSecZoneGateBL.LoadSecLeftMenu(objSecZoneGateBO);
            DataTable dtSecurity = dsLeftMenuSecurity.Tables[2];
            ViewData["dsLoadMenu"] = dsLeftMenuSecurity;
            if (dtSecurity.Rows.Count > 0)
            {
                Session["AddRight"] = dtSecurity.Rows[0]["AddRight"].ToString();
                Session["EditRight"] = dtSecurity.Rows[0]["EditRight"].ToString();
                Session["DeleteRight"] = dtSecurity.Rows[0]["DeleteRight"].ToString();
                Session["ViewRight"] = dtSecurity.Rows[0]["ViewRight"].ToString();
                Session["PrintRight"] = dtSecurity.Rows[0]["PrintRight"].ToString();
                ViewData["leftmenuOpen"] = dtSecurity.Rows[0]["ModuleName"].ToString();
                ViewData["leftmenu"] = dtSecurity.Rows[0]["FormName"].ToString();
            }
            ItemBL objItemBL = new ItemBL();
            ItemBO objItemBO = new ItemBO();
            objItemBO.Id = Convert.ToInt32(id); ;
            objItemBO.StartDate = Convert.ToDateTime(sDate);
            return View(objItemBL.GetItemLedger(objItemBO).ToList());
        }
        public ActionResult ItemOpeningBalance()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            HttpCookie cookie = new HttpCookie("StoredURLFromLastSession");
            cookie["LastVisited"] = "Item/InventoryItemLedger";
            cookie.Expires = DateTime.Now.AddDays(1);
            Response.Cookies.Add(cookie);
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10135;
            SecZoneGateBL objSecZoneGateBL = new SecZoneGateBL();
            DataSet dsLeftMenuSecurity = objSecZoneGateBL.LoadSecLeftMenu(objSecZoneGateBO);
            DataTable dtSecurity = dsLeftMenuSecurity.Tables[2];
            ViewData["dsLoadMenu"] = dsLeftMenuSecurity;
            if (dtSecurity.Rows.Count > 0)
            {
                Session["AddRight"] = dtSecurity.Rows[0]["AddRight"].ToString();
                Session["EditRight"] = dtSecurity.Rows[0]["EditRight"].ToString();
                Session["DeleteRight"] = dtSecurity.Rows[0]["DeleteRight"].ToString();
                Session["ViewRight"] = dtSecurity.Rows[0]["ViewRight"].ToString();
                Session["PrintRight"] = dtSecurity.Rows[0]["PrintRight"].ToString();
                ViewData["leftmenuOpen"] = dtSecurity.Rows[0]["ModuleName"].ToString();
                ViewData["leftmenu"] = dtSecurity.Rows[0]["FormName"].ToString();
            }
            ItemBL objItemBL = new ItemBL();
            return View(objItemBL.LoadItemDapper().ToList());
           
        }
        public ActionResult ItemOpeningBalanceProcess(FormCollection formCollection)
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            HttpCookie cookie = new HttpCookie("StoredURLFromLastSession");
            cookie["LastVisited"] = "Item/InventoryItemLedger";
            cookie.Expires = DateTime.Now.AddDays(1);
            Response.Cookies.Add(cookie);
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10135;
            SecZoneGateBL objSecZoneGateBL = new SecZoneGateBL();
            DataSet dsLeftMenuSecurity = objSecZoneGateBL.LoadSecLeftMenu(objSecZoneGateBO);
            DataTable dtSecurity = dsLeftMenuSecurity.Tables[2];
            ViewData["dsLoadMenu"] = dsLeftMenuSecurity;
            if (dtSecurity.Rows.Count > 0)
            {
                Session["AddRight"] = dtSecurity.Rows[0]["AddRight"].ToString();
                Session["EditRight"] = dtSecurity.Rows[0]["EditRight"].ToString();
                Session["DeleteRight"] = dtSecurity.Rows[0]["DeleteRight"].ToString();
                Session["ViewRight"] = dtSecurity.Rows[0]["ViewRight"].ToString();
                Session["PrintRight"] = dtSecurity.Rows[0]["PrintRight"].ToString();
                ViewData["leftmenuOpen"] = dtSecurity.Rows[0]["ModuleName"].ToString();
                ViewData["leftmenu"] = dtSecurity.Rows[0]["FormName"].ToString();
            }
            ItemBO itemBO = new ItemBO();
            ItemBL objItemBL = new ItemBL();
            itemBO.Id = Convert.ToInt32(formCollection["ItemId"]);
            itemBO.OpeningBalance = Convert.ToDouble(formCollection["txtOpeningBalance"]);
            itemBO.Status = 1;
            itemBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            itemBO.CreatedDate = System.DateTime.Now;
            itemBO.ModifiedDate = System.DateTime.Now;
            itemBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            List<ItemBO> objItemBO  = objItemBL.UpdateItemOpeningBalance(itemBO);
            return RedirectToAction("ItemOpeningBalance", "Item");
        }
        [HttpGet]
        public ActionResult LoadItemOpeingBalance(string id)
        {
            ItemBO itemBO = new ItemBO();
            itemBO.Id = Convert.ToInt32(id);
            ItemBL itemBL = new ItemBL();
            return Json(itemBL.LoadItemOpeingBalance(itemBO), JsonRequestBehavior.AllowGet);
        }
        // For Mobile Application
        [EnableCors(origins: "*", headers: "*", methods: "*")]
        public ActionResult LoadItemForMobileApplication()
        {
            ItemBL itemBL = new ItemBL();
            var jsonResult = Json(itemBL.LoadItemForMobileApplication(), JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
            // return Json(itemBL.LoadItem(), JsonRequestBehavior.AllowGet);
        }
        [EnableCors(origins: "*", headers: "*", methods: "*")]
        public ActionResult LoadFeatureItemForMobileApplication()
        {
            ItemBL itemBL = new ItemBL();
            var jsonResult = Json(itemBL.LoadFeatureItemForMobileApplication(), JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
            // return Json(itemBL.LoadItem(), JsonRequestBehavior.AllowGet);
        }
        [EnableCors(origins: "*", headers: "*", methods: "*")]
        public ActionResult LoadItemForMobileApplicationById(string id)
        {
            ItemBO objItemBO = new ItemBO();
            objItemBO.Id = Convert.ToInt32(id);
            ItemBL itemBL = new ItemBL();
            var jsonResult = Json(itemBL.LoadItemForMobileApplicationById(objItemBO), JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
            // return Json(itemBL.LoadItem(), JsonRequestBehavior.AllowGet);
        }
        [EnableCors(origins: "*", headers: "*", methods: "*")]
        public ActionResult LoadItemForMobileApplicationForSearch(string id)
        {
            ItemBO objItemBO = new ItemBO();
            objItemBO.Code = id;
            ItemBL itemBL = new ItemBL();
            var jsonResult = Json(itemBL.LoadItemForMobileApplicationForSearch(objItemBO), JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
            // return Json(itemBL.LoadItem(), JsonRequestBehavior.AllowGet);
        }
    }
}