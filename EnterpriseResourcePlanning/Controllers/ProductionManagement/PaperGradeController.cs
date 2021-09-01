using ProductionBL;
using ProductionBO;
using SecurityBL;
using SecurityBO;
using System;
using System.Data;
using System.Web.Mvc;
namespace EnterpriseResourcePlanning.Controllers.ProductionManagement
{
    public class PaperGradeController : Controller
    {
        // GET: PaperGrade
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
        public ActionResult LoadPaperGrade()
        {
            PaperGradeBL PaperGradeBL = new PaperGradeBL();
            return Json(PaperGradeBL.GetAllPaperGrade(), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult SavePaperGrade(FormCollection collection)
        {
            PaperGradeBO PaperGradeBO = new PaperGradeBO();
           
            if (collection["Status"] == null)
            {
                PaperGradeBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                PaperGradeBO.Status = 1;
            }
            
            PaperGradeBO.Code = collection["txtCode"];
            PaperGradeBO.Name = collection["txtName"];
            PaperGradeBO.Price =Convert.ToDouble(collection["txtPrice"]);
            PaperGradeBO.Description = collection["txtDescription"];
            PaperGradeBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            //PaperGradeBO.ChartOfAccountId= Convert.ToInt32(collection["ChartOfAccountId"]);
            PaperGradeBO.CreatedDate = System.DateTime.Now;
            ///PaperGradeBO.ReffDocNo = collection["txtRefDocNo"];
            PaperGradeBL PaperGradeBL = new PaperGradeBL();
            return Json(PaperGradeBL.SavePaperGrade(PaperGradeBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult LoadPaperGradeById(string id)
        {
            PaperGradeBO PaperGradeBO = new PaperGradeBO();
            PaperGradeBO.Id = Convert.ToInt32(id);

            PaperGradeBL PaperGradeBL = new PaperGradeBL();
            return Json(PaperGradeBL.GetPaperGradeById(PaperGradeBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult DeletePaperGrade(string id)
        {
            PaperGradeBO PaperGradeBO = new PaperGradeBO();
            PaperGradeBO.Id = Convert.ToInt32(id);

            PaperGradeBL PaperGradeBL = new PaperGradeBL();
            return Json(PaperGradeBL.DeletePaperGrade(PaperGradeBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult UpdatePaperGrade(FormCollection collection)
        {
            PaperGradeBO PaperGradeBO = new PaperGradeBO();
            PaperGradeBO.Id = Convert.ToInt32(collection["hdId"]);
            if (collection["Status"] == null)
            {
                PaperGradeBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                PaperGradeBO.Status = 1;
            }

            PaperGradeBO.Code = collection["txtCode"];
            PaperGradeBO.Name = collection["txtName"];
            PaperGradeBO.Price = Convert.ToDouble(collection["txtPrice"]);
            PaperGradeBO.Description = collection["txtDescription"];
            PaperGradeBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            
            PaperGradeBO.ModifiedDate = System.DateTime.Now;
            //PaperGradeBO.ChartOfAccountId = Convert.ToInt32(collection["ChartOfAccountId"]);
            //PaperGradeBO.ReffDocNo = collection["txtRefDocNo"];
            PaperGradeBL PaperGradeBL = new PaperGradeBL();
            return Json(PaperGradeBL.UpdatePaperGrade(PaperGradeBO), JsonRequestBehavior.AllowGet);
        }
    }
}