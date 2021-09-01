using ProductionBL;
using ProductionBO;
using SecurityBL;
using SecurityBO;
using System;
using System.Data;
using System.Web.Mvc;

namespace EnterpriseResourcePlanning.Controllers.ProductionManagement
{
    public class ChemicalTypeController : Controller
    {
        // GET: ChemicalType
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10146;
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

            return View();
        }
        [HttpGet]
        public ActionResult LoadChemicalType()
        {
            ChemicalTypeBL ChemicalTypeBL = new ChemicalTypeBL();
            return Json(ChemicalTypeBL.GetAllChemicalType(), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult SaveChemicalType(FormCollection collection)
        {
            ChemicalTypeBO ChemicalTypeBO = new ChemicalTypeBO();

            if (collection["Status"] == null)
            {
                ChemicalTypeBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                ChemicalTypeBO.Status = 1;
            }

            ChemicalTypeBO.Code = collection["txtCode"];
            ChemicalTypeBO.Name = collection["txtName"];
            ChemicalTypeBO.Price = Convert.ToDouble(collection["txtPrice"]);
            ChemicalTypeBO.Description = collection["txtDescription"];
            ChemicalTypeBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            ChemicalTypeBO.CreatedDate = System.DateTime.Now;
            ChemicalTypeBL ChemicalTypeBL = new ChemicalTypeBL();
            return Json(ChemicalTypeBL.SaveChemicalType(ChemicalTypeBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult LoadChemicalTypeById(string id)
        {
            ChemicalTypeBO ChemicalTypeBO = new ChemicalTypeBO();
            ChemicalTypeBO.Id = Convert.ToInt32(id);

            ChemicalTypeBL ChemicalTypeBL = new ChemicalTypeBL();
            return Json(ChemicalTypeBL.GetChemicalTypeById(ChemicalTypeBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult DeleteChemicalType(string id)
        {
            ChemicalTypeBO ChemicalTypeBO = new ChemicalTypeBO();
            ChemicalTypeBO.Id = Convert.ToInt32(id);

            ChemicalTypeBL ChemicalTypeBL = new ChemicalTypeBL();
            return Json(ChemicalTypeBL.DeleteChemicalType(ChemicalTypeBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult UpdateChemicalType(FormCollection collection)
        {
            ChemicalTypeBO ChemicalTypeBO = new ChemicalTypeBO();
            ChemicalTypeBO.Id = Convert.ToInt32(collection["hdId"]);
            if (collection["Status"] == null)
            {
                ChemicalTypeBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                ChemicalTypeBO.Status = 1;
            }

            ChemicalTypeBO.Code = collection["txtCode"];
            ChemicalTypeBO.Name = collection["txtName"];
            ChemicalTypeBO.Price = Convert.ToDouble(collection["txtPrice"]);
            ChemicalTypeBO.Description = collection["txtDescription"];
            ChemicalTypeBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);

            ChemicalTypeBO.ModifiedDate = System.DateTime.Now;
            
            ChemicalTypeBL ChemicalTypeBL = new ChemicalTypeBL();
            return Json(ChemicalTypeBL.UpdateChemicalType(ChemicalTypeBO), JsonRequestBehavior.AllowGet);
        }
    }
}