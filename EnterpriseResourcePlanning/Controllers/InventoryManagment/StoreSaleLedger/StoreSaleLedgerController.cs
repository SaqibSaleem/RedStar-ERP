using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using InventoryBO;
using InventoryBL;
namespace EnterpriseResourcePlanning.Controllers.InventoryManagment.StoreSaleLedger
{
    public class StoreSaleLedgerController : Controller
    {
        // GET: StoreSaleLedger
        public ActionResult Index()
        {
            StoreSaleLedgerBL objStoreSaleLedgerBL = new StoreSaleLedgerBL();
            return View(objStoreSaleLedgerBL.GetCustomerByTypeId().ToList());
        }
        public ActionResult StoreSaleLedgerReport(FormCollection collection)
        {
            int CustomerId = 0;
            StoreSaleLedgerBL objStoreSaleLedgerBL = new StoreSaleLedgerBL();
            DateTime StartDate = System.DateTime.Now;
            return View(objStoreSaleLedgerBL.GetStoreSaleLedger(CustomerId, StartDate));
        }
    }
}