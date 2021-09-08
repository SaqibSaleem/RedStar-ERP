using ProductionBL;
using ProductionBO;
using SecurityBL;
using SecurityBO;
using System;
using System.Data;
using System.Web.Mvc;
using System.Collections.Generic;
using System.Linq;
using InventoryBO;

namespace EnterpriseResourcePlanning.Controllers.ProductionManagement
{
    public class CostingCardController : Controller
    {
        // GET: CostingCard
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10151;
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
        public ActionResult LoadCostingCard()
        {
            CoastingCardBL objCoastingCardBL = new CoastingCardBL();
            return Json(objCoastingCardBL.GetAllCoastingCard(), JsonRequestBehavior.AllowGet);
        }
        public ActionResult AddNewCostingCard()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10151;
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
            CoastingCardBL objCoastingCardBL = new CoastingCardBL();
            return View(objCoastingCardBL.GetCoastingCardLookup().ToList());
        }
        public ActionResult GetDataByItem(int itemId)
        {
            CastingCardItem objCastingCardItem = new CastingCardItem();
            objCastingCardItem.Id = itemId;

            CoastingCardBL objCoastingCardBL = new CoastingCardBL();

            return Json(objCoastingCardBL.GetDataByItem(objCastingCardItem), JsonRequestBehavior.AllowGet);
        }
        public ActionResult GetWagesByDepartment(int DepartmentId)
        {
            DepartmentWagesBO objDepartmentWagesBO = new DepartmentWagesBO();
            objDepartmentWagesBO.Id = DepartmentId;

            CoastingCardBL objCoastingCardBL = new CoastingCardBL();

            return Json(objCoastingCardBL.GetWagesByDepartment(objDepartmentWagesBO), JsonRequestBehavior.AllowGet);
        }
        public ActionResult GetItemData(int itemId)
        {
            CastingCardItem objCastingCardItem = new CastingCardItem();
            objCastingCardItem.Id = itemId;
            CoastingCardBL objCoastingCardBL = new CoastingCardBL();
            return Json(objCoastingCardBL.GetItemData(objCastingCardItem), JsonRequestBehavior.AllowGet);
        }
        public ActionResult GetMiscByDepartment(int DepartmentId)
        {
            DepartmentMiscellaneousChargesBO objDepartmentMiscellaneousChargesBO = new DepartmentMiscellaneousChargesBO();
            objDepartmentMiscellaneousChargesBO.Id = DepartmentId;

            CoastingCardBL objCoastingCardBL = new CoastingCardBL();

            return Json(objCoastingCardBL.GetMiscByDepartment(objDepartmentMiscellaneousChargesBO), JsonRequestBehavior.AllowGet);
        }
        public ActionResult GetOverHeadByDepartment(int DepartmentId)
        {
            DepartmentOverHeadBO objDepartmentOverHeadBO = new DepartmentOverHeadBO();
            objDepartmentOverHeadBO.Id = DepartmentId;

            CoastingCardBL objCoastingCardBL = new CoastingCardBL();

            return Json(objCoastingCardBL.GetOverHeadByDepartment(objDepartmentOverHeadBO), JsonRequestBehavior.AllowGet);
        }
        // Save Costing Card
        public ActionResult SaveCostingCardDetail(FormCollection collection)
        {
            CoastingCardBO CoastingCardBO = new CoastingCardBO();
            CoastingCardBO.Code = collection["Code"]; //1
            CoastingCardBO.Name = collection["Name"]; //2
            CoastingCardBO.DepartmentId =Convert.ToInt32(collection["DepartmentId"]); //3
            CoastingCardBO.ItemId = Convert.ToInt32(collection["ItemId"]); //4
            CoastingCardBO.TotalCost = Convert.ToDouble(collection["txtTotalCost"]); //5
            CoastingCardBO.CompanySalePrice = Convert.ToDouble(collection["txtCompanySale"]);  //6
            CoastingCardBO.BrandName = collection["BrandName"]; //7
            CoastingCardBO.CreatedBy =Convert.ToInt32(Session["UserId"]); //7
            CoastingCardBO.CreatedDate =System.DateTime.Now; //7
            CoastingCardBO.BrandName = collection["BrandName"]; //7
            //Paper Grade
            DepartmentPaperGradeBO objDepartmentPaperGradeBO = new DepartmentPaperGradeBO();
            objDepartmentPaperGradeBO.PaperGradeId =Convert.ToInt32(collection["PaperGradeId"]); //4
            objDepartmentPaperGradeBO.PaperRate = Convert.ToDouble(collection["PaperRate"]);
            objDepartmentPaperGradeBO.PaperWeight = Convert.ToDouble(collection["PaperWeight"]);
            objDepartmentPaperGradeBO.PaperHeight = Convert.ToDouble(collection["PaperHeight"]);
            objDepartmentPaperGradeBO.PaperCrease = Convert.ToDouble(collection["PaperCrease"]);
            objDepartmentPaperGradeBO.NoOfCrease = Convert.ToDouble(collection["NoOfCrease"]);
            objDepartmentPaperGradeBO.PaperCost = 10;
            //Chemical
            FepartmentChemicalBO objFepartmentChemicalBO = new FepartmentChemicalBO();
            objFepartmentChemicalBO.ChemicalId = Convert.ToInt32(collection["ChemicalId"]); //4
            objFepartmentChemicalBO.ChemicalRate = Convert.ToDouble(collection["ChemicalRate"]);
            objFepartmentChemicalBO.ChemicalWeight = Convert.ToDouble(collection["ChemicalWeight"]);
            objFepartmentChemicalBO.ChemicalCost = 11;
            // Other Information
            DepartmentOtherInformationBO objDepartmentOtherInformationBO = new DepartmentOtherInformationBO();
            objDepartmentOtherInformationBO.ULCoverUnit = collection["ULCoverUnit"];
            objDepartmentOtherInformationBO.ULCoverPlateWeight =Convert.ToDouble(collection["ULCoverPlateWeight"]);
            objDepartmentOtherInformationBO.JaliGolaWight =Convert.ToDouble(collection["JaliGolaWight"]);
            objDepartmentOtherInformationBO.TotalFilterWeight =Convert.ToDouble(collection["TotalFilterWeight"]);
            objDepartmentOtherInformationBO.ProductivityPerDay = Convert.ToDouble(collection["ProductivityPerDay"]);
            objDepartmentOtherInformationBO.MasterPacking = Convert.ToDouble(collection["MasterPacking"]);
            // Wages
            DataTable dtWages = new DataTable();
            dtWages.Columns.Add("WagesId", typeof(int));
            dtWages.Columns.Add("WagesAmount", typeof(double));
            string[] arrWagesId = collection["WagesId[]"].Split(',');
            string[] arrWagesAmount = collection["txtWagesPrice[]"].Split(',');
            for (int i = 0; i < arrWagesId.Length; i++)
            {
                double dWages = 0;
                if (arrWagesId[i] == "")
                {
                    dWages = 0;
                }
                else
                {
                    dWages = Convert.ToDouble(arrWagesAmount[i]);
                }
                if(arrWagesAmount[i]=="")
                {
                    dWages = 0;
                }
                else
                {
                    dWages = Convert.ToDouble(arrWagesAmount[i]);
                }
                dtWages.Rows.Add(

                    Convert.ToInt32(arrWagesId[i].ToString()),
                    dWages
                    );
            }
            // Item Detail
            DataTable dtMaterial = new DataTable();
            dtMaterial.Columns.Add("ItemId", typeof(int));
            dtMaterial.Columns.Add("Quantity", typeof(double));
            dtMaterial.Columns.Add("Price", typeof(double));
            dtMaterial.Columns.Add("TotalPrice", typeof(double));
           
            string[] arrItemId = collection["txtdItemId[]"].Split(',');
            string[] arrQty = collection["txtdQty[]"].Split(',');
            string[] arrPrice = collection["txtdPrice[]"].Split(',');
            string[] arrTotal = collection["txtdTotal[]"].Split(',');
           
            for (int i = 0; i < arrItemId.Length; i++)
            {

                dtMaterial.Rows.Add(

                    Convert.ToInt32(arrItemId[i].ToString()),
                  
                    Convert.ToDouble(arrQty[i].ToString()),
                     Convert.ToDouble(arrPrice[i].ToString()),
                    
                    Convert.ToDouble(arrTotal[i].ToString())
                   
                    );
            }
            // Mis Chargers
            DataTable dtMCharge = new DataTable();
            dtMCharge.Columns.Add("Id", typeof(int));
            dtMCharge.Columns.Add("MiscAmount", typeof(double));
            string[] arrMiscId = collection["MiscId[]"].Split(',');
            string[] arrMirscAmount= collection["txtMiscAmount[]"].Split(','); 
            for (int i = 0; i < arrMiscId.Length; i++)
            {
                double dMiscAmount = 0;
                if (arrMirscAmount[i] == "")
                {
                    dMiscAmount = 0;
                }
                else
                {
                    dMiscAmount = Convert.ToDouble(arrMirscAmount[i]);
                }
                dtMCharge.Rows.Add(

                    Convert.ToInt32(arrMiscId[i].ToString()),
                    dMiscAmount
                    );
            }
            // Over Head
            DataTable dtOverHead = new DataTable();
            dtOverHead.Columns.Add("Id", typeof(int));
            dtOverHead.Columns.Add("OvherheadAmount", typeof(double));
            string[] arrOverHead = collection["OverHeadId[]"].Split(',');
            string[] arrOverHeadAmount= collection["txtOverheadAmount[]"].Split(','); 
            for (int i = 0; i < arrMiscId.Length; i++)
            {
                double dOverHeadAmount = 0;
                if(arrOverHeadAmount[i]=="")
                {
                    dOverHeadAmount = 0;
                }
                else
                {
                    dOverHeadAmount = Convert.ToDouble(arrOverHeadAmount[i]);
                }
                dtOverHead.Rows.Add(

                    Convert.ToInt32(arrOverHead[i].ToString()),
                    dOverHeadAmount
                    );
            }

            CoastingCardBL CoastingCardBL = new CoastingCardBL();
            CoastingCardBL.SaveCostingCardDetail(CoastingCardBO, objDepartmentPaperGradeBO,
                objFepartmentChemicalBO, objDepartmentOtherInformationBO,
               dtWages, dtMaterial, dtMCharge,dtOverHead);
            return RedirectToAction("Index", "CostingCard");
        }
        // Print Costing Card
        public ActionResult PrintCostingCard(int id)
        {
            CastingCardItem objCastingCardItem = new CastingCardItem();
            objCastingCardItem.Id = id;
            CoastingCardBL objCoastingCardBL = new CoastingCardBL();
            return View(objCoastingCardBL.PrintCostingCard(objCastingCardItem).ToList());
        }
    }
}