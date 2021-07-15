using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using InventoryBL;
using InventoryBO;
using System.Data;

namespace EComApplicationSuperMax.Controllers
{
    public class ProductController : Controller
    {
        // GET: Product
        public ActionResult Index()
        {
            ECommInventoryBL objECommInventoryBL = new ECommInventoryBL();
            DataSet ds = objECommInventoryBL.LoadIndexLookup();
            ViewData["Index"] = ds;
            return View();
        }
        public ActionResult Product_Detail(string id)
        {
            ItemBO objItemBO = new ItemBO();
            objItemBO.Id = Convert.ToInt32(id);
            ECommInventoryBL objECommInventoryBL = new ECommInventoryBL();
            DataSet ds = objECommInventoryBL.LoadProductDetails(objItemBO);
            ViewData["ProductDetail"] = ds;
            if (ds.Tables[0].Rows.Count > 0)
            {
                return View();
            }
            return RedirectToAction("ProductError", "Product");
        }
      
        public ActionResult ProductsByCategory(int id)
        {
            ItemBO objItemBO = new ItemBO();
            objItemBO.Id = id;
            ECommInventoryBL objECommInventoryBL = new ECommInventoryBL();
            DataSet ds = objECommInventoryBL.ProductsByCategory(objItemBO);
            ViewData["ProductsByCategory"] = ds;
            if (ds.Tables[0].Rows.Count>0)
            {
                return View();
            }
            return RedirectToAction("ProductError", "Product");
        }
        // Product Review
        [HttpPost]
        public ActionResult SaveReview(FormCollection collection)
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../Home/Register");
            }
            RatingBO objRatingBO = new RatingBO();
            objRatingBO.UserId = Convert.ToInt32(Session["UserId"]);
            objRatingBO.ItemId = Convert.ToInt32(collection["ReviewId"]);
            objRatingBO.Review = collection["Review"];
            objRatingBO.Name = collection["Name"];
            objRatingBO.EmailAddress = collection["EmailAddress"];
            objRatingBO.Status = 0;
            objRatingBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            objRatingBO.CreatedDate = System.DateTime.Now;
            ECommInventoryBL objECommInventoryBL = new ECommInventoryBL();
            return Json(objECommInventoryBL.SaveReview(objRatingBO), JsonRequestBehavior.AllowGet);

        }
        [HttpGet]
        public ActionResult LoadItemQuickView(string id)
        {
            ItemBO ItemBO = new ItemBO();
            ItemBO.Id = Convert.ToInt32(id);
            ECommInventoryBL ECommInventoryBL = new ECommInventoryBL();
            return Json(ECommInventoryBL.LoadItemQuickView(ItemBO), JsonRequestBehavior.AllowGet);
        }
        public ActionResult ProductsByBrands(string id)
        {
            ItemBO objItemBO = new ItemBO();
            objItemBO.Id = Convert.ToInt32(id);
            ECommInventoryBL objECommInventoryBL = new ECommInventoryBL();
            DataSet ds = objECommInventoryBL.ProductsByBrands(objItemBO);
            ViewData["ProductsByBrands"] = ds;
            if (ds.Tables[0].Rows.Count > 0)
            {
                return View();
            }
            return RedirectToAction("ProductError", "Product");
        }
        [HttpPost]
        public ActionResult ProductsSearch(FormCollection collection)
        {
            ItemBO objItemBO = new ItemBO();
            objItemBO.Name = collection["keyword"];
            ECommInventoryBL objECommInventoryBL = new ECommInventoryBL();
            return Json(objECommInventoryBL.ProductsSearch(objItemBO), JsonRequestBehavior.AllowGet);
           
        }
        [HttpGet]
        public ActionResult WishList()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Register", "Home");
            }
            WishlistECommBO objWishlistECommBO = new WishlistECommBO();
            objWishlistECommBO.Id = Convert.ToInt32(Session["UserId"]);
            WishlistECommBL objWishlistECommBL = new WishlistECommBL();
            DataSet ds = objWishlistECommBL.LoadWishlistECommDetails(objWishlistECommBO);
            ViewData["WishList"] = ds;
            return View();
        }
        public ActionResult Shop()
        {
            ECommInventoryBL objECommInventoryBL = new ECommInventoryBL();
            DataSet ds = objECommInventoryBL.LoadIndexLookup();
            ViewData["Index"] = ds;
            return View();
        }
        public ActionResult ProductError()
        {
            return View();
        }
        public ActionResult UpdateOrderDetails(string id)
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../Home/Register");
            }
            OrderBO objOrderBO = new OrderBO();
            objOrderBO.Id = Convert.ToInt32(id);
            CartBL objCartBL = new CartBL();
            DataSet ds = objCartBL.LoadOrderDetailsLookUp(objOrderBO);
            ViewData["OrderDetails"] = ds;
            return View();
        }
        [HttpPost]
        public ActionResult AddItemInWishList(string id)
        {
            WishlistECommBO objWishlistECommBO = new WishlistECommBO();
            objWishlistECommBO.ItemId = Convert.ToInt32(id);
            objWishlistECommBO.UserId = Convert.ToInt32(Session["UserId"]);
            objWishlistECommBO.Status = 1;
            objWishlistECommBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            objWishlistECommBO.CreatedDate = System.DateTime.Now;
            WishlistECommBL objWishlistECommBL = new WishlistECommBL();
            return Json(objWishlistECommBL.SaveWishlistEComm(objWishlistECommBO), JsonRequestBehavior.AllowGet);

        }
        public ActionResult DeleteWishListItem(string id)
        {
            WishlistECommBO objWishlistECommBO = new WishlistECommBO();
            objWishlistECommBO.Id = Convert.ToInt32(id);
            objWishlistECommBO.UserId = Convert.ToInt32(Session["USerId"].ToString());
            WishlistECommBL objWishlistECommBL = new WishlistECommBL();
            objWishlistECommBL.DeleteWishListItem(objWishlistECommBO);
            return RedirectToAction("WishList", "Product");
        }
        public ActionResult NewArrival()
        {
            ECommInventoryBL objECommInventoryBL = new ECommInventoryBL();
            DataSet ds = objECommInventoryBL.LoadNewArrival();
            ViewData["NewArrival"] = ds;
            return View();
        }
        [HttpPost]
        public ActionResult AddCart(FormCollection collection)
        {
            CartDataBO objCartDataBO = new CartDataBO();
            objCartDataBO.ItemId = Convert.ToInt32(collection["txtItemId"]);
            if (Session["Cart"] == null)
            {
                List<CartDataBO> li = new List<CartDataBO>();
                objCartDataBO.SessionId = HttpContext.Session.SessionID;
                objCartDataBO.ItemId = Convert.ToInt32(collection["txtItemId"]);
                objCartDataBO.Name = collection["Name"];
                objCartDataBO.SalePrice = Convert.ToDouble(collection["SalePrice"]);
                objCartDataBO.Picture = collection["txtPicture"];
                objCartDataBO.Quantity = Convert.ToInt32(collection["quantity"]);
                objCartDataBO.Quantity = Convert.ToInt32(collection["quantity"]);
                objCartDataBO.Attribute = collection["txtattName"];
                objCartDataBO.Total = objCartDataBO.SalePrice * objCartDataBO.Quantity;
                
                li.Add(objCartDataBO);
                Session["Cart"] = li;
                
            }
            else
            {

                int ItemExist = isExist(objCartDataBO.ItemId);
                if (objCartDataBO.ItemId == ItemExist)
                {
                    List<CartDataBO> lst = (List<CartDataBO>)Session["Cart"];
                    foreach (var item in lst)
                    {
                        CartDataBO obj = new CartDataBO();
                        objCartDataBO.Quantity = Convert.ToInt32(collection["quantity"]);
                        item.Quantity = item.Quantity + objCartDataBO.Quantity;
                        objCartDataBO.SalePrice = Convert.ToDouble(collection["SalePrice"]);
                        item.SalePrice = item.SalePrice + objCartDataBO.SalePrice;
                        item.Total = item.SalePrice * item.Quantity;
                        string ss = Convert.ToString(Session["Cart"]);
                    }

                }
                else
                {
                    List<CartDataBO> list = (List<CartDataBO>)Session["Cart"];

                    objCartDataBO.SessionId = HttpContext.Session.SessionID;
                    objCartDataBO.ItemId = Convert.ToInt32(collection["txtItemId"]);
                    objCartDataBO.Name = collection["Name"];
                    objCartDataBO.SalePrice = Convert.ToDouble(collection["SalePrice"]);
                    objCartDataBO.Picture = collection["txtPicture"];
                    objCartDataBO.Quantity = Convert.ToInt32(collection["quantity"]);
                    objCartDataBO.Attribute = collection["txtattName"];
                    objCartDataBO.Total = objCartDataBO.SalePrice * objCartDataBO.Quantity;
                    list.Add(objCartDataBO);
                    Session["Cart"] = list;
                }

            }
            return RedirectToAction("Cart", "Product");
        }

        [HttpGet]
        public ActionResult Cart()
        {
           
            HttpCookie cookie = new HttpCookie("StoredURLFromLastSession");
            cookie["LastVisitedPage"] = "/Product/Order";
            cookie.Expires = DateTime.Now.AddDays(1);
            Response.Cookies.Add(cookie);
            if (Session["Cart"] != null)
            {
                List<CartDataBO> li = (List<CartDataBO>)Session["Cart"];
                return View(li);
            }
            return View();
        }
        [HttpGet]
        public ActionResult Order()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Register", "Home");
            }
            if (Session["Cart"] != null)
            {
                OrderBO objOrderBO = new OrderBO();
                objOrderBO.Id = Convert.ToInt32(Session["UserId"]);
                CartBL objCartBL = new CartBL();
                DataSet ds=  objCartBL.LoadBillingAddressLookup(objOrderBO);
                ViewData["OrderAddress"] = ds;
                List<CartDataBO> li = (List<CartDataBO>)Session["Cart"];
                return View(li);
            }
            return View();
        }
        public ActionResult SaveOrderDetail(FormCollection collection)
        {
            // Order
            OrderBO OrderBO = new OrderBO();
            OrderBO.OrderDate = System.DateTime.Now;
            OrderBO.OrderNo = collection["OrderNo"];
            OrderBO.OrderTotal = Convert.ToDouble(collection["GrandTotal"]);
            OrderBO.Status = 1;
            OrderBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            OrderBO.CreatedDate = System.DateTime.Now;
            // Billing Address
            BilligAddressBO objBilligAddressBO = new BilligAddressBO();
            objBilligAddressBO.BillName = collection["BillName"];
            objBilligAddressBO.BillLastName = collection["BillLastName"];
            objBilligAddressBO.BillCompanyName = collection["BillCompanyName"];
            objBilligAddressBO.BillAddress = collection["BillAddress"];
            objBilligAddressBO.BillCity = collection["BillCity"];
            objBilligAddressBO.BillEmailAddress = collection["BillEmailAddress"];
            objBilligAddressBO.BillNumber = collection["BillNumber"];
            // Shippng Address
            ShippingAddressBO objShippingAddressBO = new ShippingAddressBO();
            objShippingAddressBO.ShipName = collection["ShipName"];
            objShippingAddressBO.ShipLastName = collection["ShipLastName"];
            objShippingAddressBO.ShipCompanyName = collection["ShipCompanyName"];
            objShippingAddressBO.ShipAddress = collection["ShipAddress"];
            objShippingAddressBO.ShipCity = collection["ShipCity"];
            objShippingAddressBO.ShipNotes = collection["ShipNotes"];

            CartBL CartBL = new CartBL();
            DataTable dtOrderDetail = new DataTable();
            dtOrderDetail.Columns.Add("ItemId", typeof(int));
            dtOrderDetail.Columns.Add("ItemName", typeof(string));
            dtOrderDetail.Columns.Add("SalePrice", typeof(double));
            dtOrderDetail.Columns.Add("Quantity", typeof(int));
            dtOrderDetail.Columns.Add("ItemTotal", typeof(double));
            dtOrderDetail.Columns.Add("Attribute", typeof(string));

            string[] arrItemId = collection["txtItemId[]"].Split(',');
            string[] arrItemName = collection["txtName[]"].Split(',');
            string[] arrSalePrice = collection["txtItemPrice[]"].Split(',');
            string[] arrQuantity = collection["txtItemQty[]"].Split(',');
            string[] arrItemTotal = collection["txtItemTotal[]"].Split(',');
            string[] arrAttribute = collection["txtAttribute[]"].Split(',');
            for (int i = 0; i < arrItemId.Length; i++)
            {
                dtOrderDetail.Rows.Add(

                    Convert.ToInt32(arrItemId[i].ToString()),
                    arrItemName[i].ToString(),
                    Convert.ToDouble(arrSalePrice[i].ToString()),
                    Convert.ToInt32(arrQuantity[i].ToString()),
                    Convert.ToDouble(arrItemTotal[i].ToString()),
                    arrAttribute[i].ToString()

                    );
            }
            CartBL objCartBL = new CartBL();
            objCartBL.SaveOrderDetail(OrderBO, dtOrderDetail, objBilligAddressBO, objShippingAddressBO);
            Session["Cart"] = null;
            return RedirectToAction("Index", "Home");
        }
        private int isExist(int ItemID)
        {
            List<CartDataBO> cart = (List<CartDataBO>)Session["Cart"];
            for (int i = 0; i < cart.Count; i++)
                if (cart[i].ItemId.Equals(ItemID))
                    return cart[i].ItemId;
            return -1;
        }
        public ActionResult Remove(int id)
        {
            CartDataBO objCartDataBO = new CartDataBO();
            List<CartDataBO> lst = (List<CartDataBO>)Session["Cart"];
            var indexes = (from item1 in lst
                                        where item1.ItemId == id
                                        select lst.IndexOf(item1));
            int a =Convert.ToInt32(indexes.FirstOrDefault());
            lst.RemoveAt(a);
            return RedirectToAction("Cart", "Product");
        }
        [HttpPost]
        public ActionResult UpdateCart(FormCollection collection)
        {
            Session["Cart"] = null;
            var v = Session["Cart"];
            
            string[] arrItemId = collection["hdId[]"].Split(',');
            string[] arrItemQty = collection["quantity[]"].Split(',');
            string[] arrName = collection["name[]"].Split(',');
            string[] arrSalePrice = collection["SalePrice[]"].Split(',');
            if (arrItemId.Length > 0)
            {
                for (int i = 0; i < arrItemId.Length; i++)
                {
                    if (Session["Cart"] == null)
                    {
                        CartDataBO objCartDataBO = new CartDataBO();
                        List<CartDataBO> li = new List<CartDataBO>();
                        objCartDataBO.SessionId = HttpContext.Session.SessionID;
                        objCartDataBO.ItemId = Convert.ToInt32(arrItemId[i]);
                        objCartDataBO.Quantity = Convert.ToInt32(arrItemQty[i]);
                        objCartDataBO.Name = arrName[i];
                        objCartDataBO.SalePrice = Convert.ToDouble(arrSalePrice[i]);
                        objCartDataBO.Total = objCartDataBO.SalePrice * objCartDataBO.Quantity;
                        li.Add(objCartDataBO);
                        Session["Cart"] = li;

                    }
                    else
                    {
                        CartDataBO objCartDataBO = new CartDataBO();
                        List<CartDataBO> list = (List<CartDataBO>)Session["Cart"];

                        objCartDataBO.SessionId = HttpContext.Session.SessionID;
                        objCartDataBO.ItemId = Convert.ToInt32(arrItemId[i]);
                        objCartDataBO.Name = arrName[i];
                        objCartDataBO.SalePrice = Convert.ToDouble(arrSalePrice[i]);
                        objCartDataBO.Quantity = Convert.ToInt32(arrItemQty[i]);
                        objCartDataBO.Total = objCartDataBO.SalePrice * objCartDataBO.Quantity;
                        list.Add(objCartDataBO);
                        Session["Cart"] = list;
                    }
                }
            }
            return RedirectToAction("Cart", "Product");
        }
        public ActionResult BestSelling()
        {
            ECommInventoryBL objECommInventoryBL = new ECommInventoryBL();
            DataSet ds = objECommInventoryBL.LoadBestSelling();
            ViewData["BestSelling"] = ds;
            return View();
        }
        public ActionResult LoadAllCategories()
        {
            ECommInventoryBL objECommInventoryBL = new ECommInventoryBL();
            DataSet ds = objECommInventoryBL.LoadAllCategories();
            ViewData["AllCategories"] = ds;
            UserBL objUserBL = new UserBL();
            DataSet dsa = objUserBL.LoadECommActiveAppSetting();
            ViewData["FooterCat"] = dsa;
            return View();
        }
        [HttpPost]
        public ActionResult ProductsByCategoryAndBrand(FormCollection collection)
        {
            ItemBO objItemBO = new ItemBO();
            objItemBO.CategoryId = Convert.ToInt32(collection["CategoryId"]);
            objItemBO.BrandId = Convert.ToInt32(collection["BrandId"]);
            ECommInventoryBL objECommInventoryBL = new ECommInventoryBL();
            DataSet ds = objECommInventoryBL.ProductsByCategoryAndBrand(objItemBO);
            ViewData["ProductsByCategoryAndBrand"] = ds;
            if (ds.Tables[0].Rows.Count > 0)
            {
                return View();
            }
            return RedirectToAction("ProductError", "Product");
        }
        public ActionResult OurProduct()
        {
            ECommInventoryBL objECommInventoryBL = new ECommInventoryBL();
            DataSet ds = objECommInventoryBL.LoadOurProducts();
            ViewData["OurProducts"] = ds;
            UserBL objUserBL = new UserBL();
            DataSet dsa = objUserBL.LoadECommActiveAppSetting();
            ViewData["FooterCat"] = dsa;
            return View();
        }
        public ActionResult OurProductSearch(FormCollection collection)
        {
            ECommInventoryBL objECommInventoryBL = new ECommInventoryBL();
            ItemBO objItemBO = new ItemBO();
            if(collection["cmbCategory"]=="")
            {
                objItemBO.CategoryId = 0;
            }
            else
            {
                objItemBO.CategoryId = Convert.ToInt32(collection["cmbCategory"]);
            }
            
            if (collection["cmbBrand"] == "")
            {
                objItemBO.BrandId = 0;
            }
            else
            {
                objItemBO.BrandId = Convert.ToInt32(collection["cmbBrand"]);
            }

            if(collection["cmbAttribute"]=="")
            {
                objItemBO.AttributeId = 0;
            }
            else
            {
                objItemBO.AttributeId =Convert.ToInt32(collection["cmbAttribute"]);
            }
            objItemBO.Name = collection["txtPartNo"];
            ViewData["CategoryId"] = objItemBO.CategoryId;
            ViewData["BrandId"] = objItemBO.BrandId;
            ViewData["AttributeId"] = objItemBO.AttributeId;
            ViewData["Keyword"] = objItemBO.Name;
            DataSet ds = objECommInventoryBL.LoadOurProductsSearch(objItemBO);
            ViewData["OurProducts"] = ds;
            UserBL objUserBL = new UserBL();
            DataSet dsa = objUserBL.LoadECommActiveAppSetting();
            ViewData["FooterCat"] = dsa;
            return View();
        }
        public ActionResult SearchProduct(FormCollection collection)
        {
            ECommInventoryBL objECommInventoryBL = new ECommInventoryBL();
            ItemBO objItemBO = new ItemBO();
            objItemBO.Name = collection["txtSearch"];
            DataSet ds = objECommInventoryBL.SearchProductByKeyword(objItemBO);
            ViewData["OurProducts"] = ds;
            UserBL objUserBL = new UserBL();
            DataSet dsa = objUserBL.LoadECommActiveAppSetting();
            ViewData["FooterCat"] = dsa;
            return View();
        }
    }
}