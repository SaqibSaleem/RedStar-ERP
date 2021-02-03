using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using InventoryBL;
using InventoryBO;
using System.Data;

namespace ECommerceApplication.Controllers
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

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
        public ActionResult Shop()
        {
            ViewBag.Message = "Your application description page.";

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
        public ActionResult WishList()
        {
            WishlistECommBO objWishlistECommBO = new WishlistECommBO();
            objWishlistECommBO.Id = Convert.ToInt32(Session["USerId"].ToString());
            WishlistECommBL objWishlistECommBL = new WishlistECommBL();
            DataSet ds = objWishlistECommBL.LoadWishlistECommDetails(objWishlistECommBO);
            ViewData["WishList"] = ds;
            return View();
        }
        [HttpPost]
        public ActionResult AddWishList(string id)
        {
            WishlistECommBO objWishlistECommBO = new WishlistECommBO();
            objWishlistECommBO.ItemId = Convert.ToInt32(id);
            objWishlistECommBO.UserId = Convert.ToInt32(Session["UserId"]);
            objWishlistECommBO.Status = 1;
            
            objWishlistECommBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            objWishlistECommBO.CreatedDate = System.DateTime.Now;

            WishlistECommBL WishlistECommBL = new WishlistECommBL();
            return Json(WishlistECommBL.SaveWishlistEComm(objWishlistECommBO), JsonRequestBehavior.AllowGet);
            
        }
        //public ActionResult Cart()
        //{
        //    CartBO objCartBO = new CartBO();
        //    objCartBO.Id = Convert.ToInt32(Session["USerId"].ToString());
        //    CartBL objCartBL = new CartBL();
        //    DataSet ds = objCartBL.LoadCartDetails(objCartBO);
        //    ViewData["Cart"] =ds;
        //    return View();
        //}
        [HttpPost]
        public ActionResult AddCart(string id)
        {
            CartBO objCartBO = new CartBO();
            objCartBO.ItemId = Convert.ToInt32(id);
            objCartBO.UserId = Convert.ToInt32(Session["UserId"]);
            objCartBO.Status = 1;
            objCartBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            objCartBO.CreatedDate = System.DateTime.Now;
            CartBL objCartBL = new CartBL();
            return Json(objCartBL.SaveCart(objCartBO), JsonRequestBehavior.AllowGet);

        }
        public ActionResult DeleteCart(FormCollection collection)
        {
            CartBO objCartBO = new CartBO();
            objCartBO.UserId = Convert.ToInt32(Session["UserId"].ToString());
            CartBL objCartBL = new CartBL();
            return Json(objCartBL.DeleteCart(objCartBO), JsonRequestBehavior.AllowGet);

        }
    }
}