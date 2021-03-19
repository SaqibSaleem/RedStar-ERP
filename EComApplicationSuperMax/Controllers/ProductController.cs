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
            return View();
        }


        [HttpPost]
        //public ActionResult AddCart(FormCollection collection)
        //{
        //    CartBO objCartBO = new CartBO();
        //    objCartBO.ItemId = Convert.ToInt32(collection["hdId"]);
        //    objCartBO.UserId = Convert.ToInt32(Session["UserId"]);
        //    if (collection["quantity"] == null)
        //    {
        //        objCartBO.Quantity = 1;
        //    }
        //    else
        //    {
        //        objCartBO.Quantity = Convert.ToInt32(collection["quantity"]);
        //    }

        //    objCartBO.Status = 1;
        //    objCartBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
        //    objCartBO.CreatedDate = System.DateTime.Now;
        //    CartBL objCartBL = new CartBL();
        //    return Json(objCartBL.SaveCart(objCartBO), JsonRequestBehavior.AllowGet);

        //}
        public ActionResult DeleteAllCart(FormCollection collection)
        {
            CartBO objCartBO = new CartBO();
            objCartBO.UserId = Convert.ToInt32(Session["UserId"].ToString());
            CartBL objCartBL = new CartBL();
            return Json(objCartBL.DeleteCart(objCartBO), JsonRequestBehavior.AllowGet);

        }


        public ActionResult ProductsByCategory(string id)
        {
            ItemBO objItemBO = new ItemBO();
            objItemBO.Id = Convert.ToInt32(id);
            ECommInventoryBL objECommInventoryBL = new ECommInventoryBL();
            DataSet ds = objECommInventoryBL.ProductsByCategory(objItemBO);
            ViewData["ProductsByCategory"] = ds;
            return View();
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
        [HttpPost]
        public ActionResult AddqCart(string id)
        {
            CartBO objCartBO = new CartBO();
            objCartBO.ItemId = Convert.ToInt32(id);
            objCartBO.UserId = Convert.ToInt32(Session["UserId"]);
            objCartBO.Quantity = 1;
            objCartBO.Status = 1;
            objCartBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            objCartBO.CreatedDate = System.DateTime.Now;
            CartBL objCartBL = new CartBL();
            return Json(objCartBL.SaveCart(objCartBO), JsonRequestBehavior.AllowGet);

        }
        public ActionResult ProductsByBrands(string id)
        {
            ItemBO objItemBO = new ItemBO();
            objItemBO.Id = Convert.ToInt32(id);
            ECommInventoryBL objECommInventoryBL = new ECommInventoryBL();
            DataSet ds = objECommInventoryBL.ProductsByBrands(objItemBO);
            ViewData["ProductsByBrands"] = ds;
            return View();
        }
        [HttpPost]
        public ActionResult ProductsSearch(FormCollection collection)
        {
            ItemBO objItemBO = new ItemBO();
            objItemBO.Name = collection["txtSearch"];
            ECommInventoryBL objECommInventoryBL = new ECommInventoryBL();
            DataSet ds = objECommInventoryBL.ProductsSearch(objItemBO);
            if (ds.Tables[0].Rows.Count > 0)
            {
                ViewData["ProductsBySearch"] = ds;
                return View();
            }
            else
            {
                return RedirectToAction("ProductError", "Product");
            }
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
                    objCartDataBO.Total = objCartDataBO.SalePrice * objCartDataBO.Quantity;
                    list.Add(objCartDataBO);
                    Session["Cart"] = list;
                }

            }
            return RedirectToAction("Index");

        }

        [HttpGet]
        public ActionResult Cart()
        {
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
            if (Session["Cart"] != null)
            {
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

            string[] arrItemId = collection["txtItemId[]"].Split(',');
            string[] arrItemName = collection["txtName[]"].Split(',');
            string[] arrSalePrice = collection["txtItemPrice[]"].Split(',');
            string[] arrQuantity = collection["txtItemQty[]"].Split(',');
            string[] arrItemTotal = collection["txtItemTotal[]"].Split(',');
            for (int i = 0; i < arrItemId.Length; i++)
            {
                dtOrderDetail.Rows.Add(

                    Convert.ToInt32(arrItemId[i].ToString()),
                    arrItemName[i].ToString(),
                    Convert.ToDouble(arrSalePrice[i].ToString()),
                    Convert.ToInt32(arrQuantity[i].ToString()),
                    Convert.ToDouble(arrItemTotal[i].ToString())

                    );
            }
            CartBL objCartBL = new CartBL();
            objCartBL.SaveOrderDetail(OrderBO, dtOrderDetail, objBilligAddressBO, objShippingAddressBO);
            return RedirectToAction("Index", "Product");
        }
        private int isExist(int ItemID)
        {
            List<CartDataBO> cart = (List<CartDataBO>)Session["Cart"];
            for (int i = 0; i < cart.Count; i++)
                if (cart[i].ItemId.Equals(ItemID))
                    return cart[i].ItemId;
            return -1;
        }
        //public JsonResult DeleteCart(string id)
        //{

        //    CartDataBO objCartDataBO = new CartDataBO();
        //    objCartDataBO.ItemId = Convert.ToInt32(id);
        //    if (Session["Cart"] == null)
        //    {
        //        int ItemExist = isExist(objCartDataBO.ItemId);
        //        if (objCartDataBO.ItemId == ItemExist)
        //        {
        //            List<CartDataBO> lst = (List<CartDataBO>)Session["Cart"];
        //            foreach (var item in lst)
        //            {
        //                CartDataBO obj = new CartDataBO();
        //                objCartDataBO.Quantity = Convert.ToInt32(collection["quantity"]);
        //                item.Quantity = item.Quantity + objCartDataBO.Quantity;
        //                objCartDataBO.SalePrice = Convert.ToDouble(collection["SalePrice"]);
        //                item.SalePrice = item.SalePrice + objCartDataBO.SalePrice;
        //                item.Total = item.SalePrice * item.Quantity;
        //                string ss = Convert.ToString(Session["Cart"]);
        //            }

        //        }
        //        List<CartDataBO> li = new List<CartDataBO>();
        //        objCartDataBO.SessionId = HttpContext.Session.SessionID;
        //        objCartDataBO.ItemId = Convert.ToInt32(collection["txtItemId"]);
        //        objCartDataBO.Name = collection["Name"];
        //        objCartDataBO.SalePrice = Convert.ToDouble(collection["SalePrice"]);
        //        objCartDataBO.Picture = collection["txtPicture"];
        //        objCartDataBO.Quantity = Convert.ToInt32(collection["quantity"]);
        //        objCartDataBO.Total = objCartDataBO.SalePrice * objCartDataBO.Quantity;
        //        li.Add(objCartDataBO);
        //        Session["Cart"] = li;
        //    }
        //    else
        //    {

        //        int ItemExist = isExist(objCartDataBO.ItemId);
        //        if (objCartDataBO.ItemId == ItemExist)
        //        {
        //            List<CartDataBO> lst = (List<CartDataBO>)Session["Cart"];
        //            foreach (var item in lst)
        //            {
        //                CartDataBO obj = new CartDataBO();
        //                objCartDataBO.Quantity = Convert.ToInt32(collection["quantity"]);
        //                item.Quantity = item.Quantity + objCartDataBO.Quantity;
        //                objCartDataBO.SalePrice = Convert.ToDouble(collection["SalePrice"]);
        //                item.SalePrice = item.SalePrice + objCartDataBO.SalePrice;
        //                item.Total = item.SalePrice * item.Quantity;
        //                string ss = Convert.ToString(Session["Cart"]);
        //            }

        //        }
        //        else
        //        {
        //            List<CartDataBO> list = (List<CartDataBO>)Session["Cart"];

        //            objCartDataBO.SessionId = HttpContext.Session.SessionID;
        //            objCartDataBO.ItemId = Convert.ToInt32(collection["txtItemId"]);
        //            objCartDataBO.Name = collection["Name"];
        //            objCartDataBO.SalePrice = Convert.ToDouble(collection["SalePrice"]);
        //            objCartDataBO.Picture = collection["txtPicture"];
        //            objCartDataBO.Quantity = Convert.ToInt32(collection["quantity"]);
        //            objCartDataBO.Total = objCartDataBO.SalePrice * objCartDataBO.Quantity;
        //            list.Add(objCartDataBO);
        //            Session["Cart"] = list;
        //        }

        //    }
        //    return RedirectToAction("Index");
        //}
        public ActionResult Remove(int id)
        {
            CartDataBO objCartDataBO = new CartDataBO();
            List<CartDataBO> lst = (List<CartDataBO>)Session["Cart"];
            var result = from s in lst where s.ItemId == id select s;
            lst.RemoveAt(result);
            foreach (var item in lst)
            {
                
                int index = isExist(id);
                if (item.ItemId == index)
                {
                    lst.Contains(index);
                    item.Id = Convert.ToInt32(null);
                    //item.ItemId = Convert.ToInt32(null);
                    //item.Quantity = Convert.ToInt32(null);
                    //item.SalePrice = Convert.ToDouble(null);
                    //item.Name = null;
                    //item.Picture = null;
                    //item.Total = Convert.ToDouble(null);
                }
                return RedirectToAction("Index");
            }
            return RedirectToAction("Index");
        }
    }
}