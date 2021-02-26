using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SecurityBO;
using SecurityBL;
using System.Data;
using ResidentbBO;
using ResidentsBL;
using HrisBL;
using HrisBO;
using System.IO;

namespace EnterpriseResourcePlanning.Controllers.ResidentManagement
{
    public class ResidentRegisterController : Controller
    {
        // GET: ResidentRegister
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10055;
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
            /*
            // Get Resident
            ResidentBL residentBL = new ResidentBL();
            DataTable dtResident = residentBL.LoadActiveResidents();
            ViewData["ResidentInfo"] = dtResident;
            // Get Resident Type
            ResidentTypeBL residentTypeBL = new ResidentTypeBL();
            DataTable dtResidentType = residentTypeBL.LoadActiveResidentType();
            ViewData["ResidentTypeInfo"] = dtResidentType;
            // Get Profession
            ProfessionBL professionBL = new ProfessionBL();
            DataTable dtProfession = professionBL.LoadActiveProfession();
            ViewData["ProfessionInfo"] = dtProfession;
            // Get Interest
            InterestBL interestBL = new InterestBL();
            DataTable dtInterest = interestBL.LoadActiveInterest();
            ViewData["InterestInfo"] = dtInterest;
            */
           
            return View();
        }
        public ActionResult AddNewResidentRegister()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10055;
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
            // Get Resident

            // Get Resident Type
            ResidentRegisterBL residentTypeBL = new ResidentRegisterBL();
            ResidentRegisterBO objResidentRegisterBO = new ResidentRegisterBO();
            objResidentRegisterBO.Id = 1;
            DataSet dsResidentInfo = residentTypeBL.LoadResidentRegistrationLookup(objResidentRegisterBO);
           
          
            ViewData["ResidentInfo"] = dsResidentInfo;
          

            return View();
        }
        [HttpGet]
        public ActionResult LoadResidentRegister()
        {
            ResidentRegisterBL residentRegisterBL = new ResidentRegisterBL();
            return Json(residentRegisterBL.LoadResidentRegister(), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult LoadResidentRegisterById(string id)
        {
            ResidentRegisterBO residentRegisterBO = new ResidentRegisterBO();
            residentRegisterBO.Id = Convert.ToInt32(id);
            ResidentRegisterBL residentRegisterBL = new ResidentRegisterBL();
            return Json(residentRegisterBL.LoadResidentRegisterById(residentRegisterBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult DeleteResidentRegister(string id)
        {
            ResidentRegisterBO residentRegisterBO = new ResidentRegisterBO();
            residentRegisterBO.Id = Convert.ToInt32(id);
            ResidentRegisterBL residentRegisterBL = new ResidentRegisterBL();
            return Json(residentRegisterBL.DeleteResidentRegister(residentRegisterBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult SaveResidentRegister(FormCollection collection)
        {
            ResidentRegisterBO ResidentRegisterBO = new ResidentRegisterBO();
            ResidentRegisterBO.ResidentId = Convert.ToInt32(collection["cmbResidentNo"]);
            ResidentRegisterBO.ResidentNo = collection["ResidentNo"];
            ResidentRegisterBO.ResidentTypeId = 1; //Convert.ToInt32(collection["cmbResidentType"]);
            ResidentRegisterBO.ResidentTypeName = "Primary";//collection["ResidentTypeName"];
            ResidentRegisterBO.FirstName = collection["FirstName"];
            ResidentRegisterBO.BlockNo= collection["BlockNo"];
            ResidentRegisterBO.ResidentPropertyTypeName= collection["PropertyTypeName"];
            ResidentRegisterBO.MiddleName = "";
            ResidentRegisterBO.LastName = "";
            ResidentRegisterBO.Gender = "";
            if (collection["TotalNumberOfResident"] == "")
            {
                ResidentRegisterBO.TotalNumberOfResident = 0;
            }
            else
            {
                ResidentRegisterBO.TotalNumberOfResident = Convert.ToInt32(collection["TotalNumberOfResident"]);
            }
            
            HttpFileCollectionBase files = Request.Files;
            if (files.Count > 0)
            {
                HttpPostedFileBase file = files[0];
                if (file.ContentLength > 0)
                {
                    string fname;
                    fname = file.FileName;
                    fname = Path.Combine(Server.MapPath("~/ResidentRegisterPic/"), fname);
                    var baseUrl = string.Format("{0}://{1}{2}", Request.Url.Scheme, Request.Url.Authority, Url.Content("~"));
                    file.SaveAs(fname);
                    ResidentRegisterBO.ProfilePicture = baseUrl + "ResidentRegisterPic/" + file.FileName;
                }
                else{
                    ResidentRegisterBO.ProfilePicture = "NoUpdate";
                }
                HttpPostedFileBase fileTwo = files[1];
                if (fileTwo.ContentLength > 0)
                {
                    string fnameTwo;
                    fnameTwo = fileTwo.FileName;
                    fnameTwo = Path.Combine(Server.MapPath("~/ResidentRegisterPic/"), fnameTwo);
                    var baseUrl = string.Format("{0}://{1}{2}", Request.Url.Scheme, Request.Url.Authority, Url.Content("~"));
                    fileTwo.SaveAs(fnameTwo);
                    ResidentRegisterBO.TanentAgreement = baseUrl + "ResidentRegisterPic/" + fileTwo.FileName;
                }
                else {
                    ResidentRegisterBO.TanentAgreement = "NoUpdate";
                }
            }
            else
            {
                ResidentRegisterBO.ProfilePicture = "NoUpdate";
                ResidentRegisterBO.TanentAgreement = "NoUpdate";
            }
            ResidentRegisterBO.AboutMe = "";
            ResidentRegisterBO.EmailAddress = collection["EmailAddress"];
            ResidentRegisterBO.Password = "";
            ResidentRegisterBO.Address ="";
            ResidentRegisterBO.LandLineNo = "";
            ResidentRegisterBO.MobileNo = collection["MobileNo"];
            ResidentRegisterBO.ProfessionId = Convert.ToInt32(collection["cmbProfession"]);
            ResidentRegisterBO.ProfessionName = collection["ProfessionName"];
            ResidentRegisterBO.InterestId = -1;
            ResidentRegisterBO.InterestName = "";
            ResidentRegisterBO.CNICNo = collection["CNICNo"];
            if (collection["Status"] == null)
            {
                ResidentRegisterBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                ResidentRegisterBO.Status = 1;
            }
            if (collection["chkOwnerAsResident"] == null)
            {
                ResidentRegisterBO.IsOwner = 0;
            }
            else if (collection["chkOwnerAsResident"].ToString() == "on")
            {
                ResidentRegisterBO.IsOwner = 1;
            }
            
            ResidentRegisterBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            ResidentRegisterBO.CreatedDate = System.DateTime.Now;
            DataTable dtResidentVehicle = new DataTable();
            if (collection["txttbVehicleId[]"] != null)
            {
                string[] arrVehicleTypeId = collection["txttbVehicleId[]"].Split(',');
                string[] arrVehicleTypeName = collection["txttbVehicleName[]"].Split(',');
                string[] arrVehicleStickerNo = collection["txttbSecurityStickerNbr[]"].Split(',');

                
                dtResidentVehicle.Columns.Add("VehicleTypeId", typeof(int));
                dtResidentVehicle.Columns.Add("VehicleTypeName", typeof(string));
                dtResidentVehicle.Columns.Add("StickerNo", typeof(string));
                for (int i = 0; i < arrVehicleTypeId.Length; i++)
                {
                    dtResidentVehicle.Rows.Add(Convert.ToInt32(arrVehicleTypeId[i]),
                        arrVehicleTypeName[i].ToString(),
                        arrVehicleStickerNo[i].ToString()
                        );
                }
            }
            DataTable dtDomesticStaff = new DataTable();
            if (collection["txttbDomesticStaffTypeId[]"]!=null)
            { 
                string[] arrEmploymentTypeId = collection["txttbDomesticStaffTypeId[]"].Split(',');
                string[] arrEmploymentTypeName = collection["txttbDomesticStaffTypeName[]"].Split(',');
                string[] arrName = collection["txttbDomesticStaffName[]"].Split(',');

                string[] arrCNIC = collection["txttbDomesticStaffNameCNIC[]"].Split(',');
                string[] arrSecPassNo = collection["txttbDomesticStaffSecPassNo[]"].Split(',');
                string[] arrSecExpiryDate = collection["txttbDomesticStaffSecExpiry[]"].Split(',');




      
                dtDomesticStaff.Columns.Add("EmploymentTypeId",typeof(int));
                dtDomesticStaff.Columns.Add("EmploymentTypeName", typeof(string));
                dtDomesticStaff.Columns.Add("Name", typeof(string));
                dtDomesticStaff.Columns.Add("CNIC", typeof(string));
                dtDomesticStaff.Columns.Add("SecurityPassNo", typeof(string));
                dtDomesticStaff.Columns.Add("SecurityPassExpiry", typeof(DateTime));

                for (int i = 0; i < arrEmploymentTypeId.Length; i++)
                {
                    dtDomesticStaff.Rows.Add(Convert.ToInt32(arrEmploymentTypeId[i]),
                        arrEmploymentTypeName[i].ToString(),
                        arrName[i].ToString(), arrCNIC[i].ToString(), arrSecPassNo[i].ToString(),
                        Convert.ToDateTime(arrSecExpiryDate[i].ToString())
                        );
                }
            }
            ResidentRegisterBL ResidentRegisterBL = new ResidentRegisterBL();
            int Id=ResidentRegisterBL.SaveResidentRegister(ResidentRegisterBO,dtResidentVehicle,dtDomesticStaff);
            return RedirectToAction("Index", "ResidentRegister");//View("~/Employee");
         //   return View();
      //      return Json(ResidentRegisterBL.SaveResidentRegister(ResidentRegisterBO), JsonRequestBehavior.AllowGet);

        }

        /*[HttpPost]
        public ActionResult UpdateResidentRegister(FormCollection collection)
        {
            ResidentRegisterBO ResidentRegisterBO = new ResidentRegisterBO();
            ResidentRegisterBO.Id = Convert.ToInt32(collection["hdId"]);
            ResidentRegisterBO.ResidentId = Convert.ToInt32(collection["ResidentId"]);
            ResidentRegisterBO.ResidentNo = collection["ResidentNo"];
            ResidentRegisterBO.ResidentTypeId = Convert.ToInt32(collection["ResidentTypeId"]);
            ResidentRegisterBO.ResidentTypeName = collection["ResidentTypeName"];
            ResidentRegisterBO.FirstName = collection["FirstName"];
            ResidentRegisterBO.MiddleName = collection["MiddleName"];
            ResidentRegisterBO.LastName = collection["LastName"];
            ResidentRegisterBO.Gender = collection["Gender"];
            ResidentRegisterBO.DateOfBirth = Convert.ToDateTime(collection["DateOfBirth"]);
            HttpFileCollectionBase files = Request.Files;
            if (files.Count > 0)
            {
                HttpPostedFileBase file = files[0];
                string fname;
                fname = file.FileName;
                fname = Path.Combine(Server.MapPath("~/ResidentRegisterPic/"), fname);
                var baseUrl = string.Format("{0}://{1}{2}", Request.Url.Scheme, Request.Url.Authority, Url.Content("~"));
                file.SaveAs(fname);
                ResidentRegisterBO.ProfilePicture = baseUrl + "ResidentRegisterPic/" + file.FileName;
            }
            else
            {
                ResidentRegisterBO.ProfilePicture = "NoUpdate";
            }
            ResidentRegisterBO.AboutMe = collection["AboutMe"];
            ResidentRegisterBO.EmailAddress = collection["EmailAddress"];
            ResidentRegisterBO.Password = collection["Password"];
            ResidentRegisterBO.Address = collection["Address"];
            ResidentRegisterBO.LandLineNo = collection["LandLineNo"];
            ResidentRegisterBO.MobileNo = collection["MobileNo"];
            ResidentRegisterBO.ProfessionId = Convert.ToInt32(collection["ProfessionId"]);
            ResidentRegisterBO.ProfessionName = collection["ProfessionName"];
            ResidentRegisterBO.InterestId = Convert.ToInt32(collection["InterestId"]);
            ResidentRegisterBO.InterestName = collection["InterestName"];
            ResidentRegisterBO.CNICNo = collection["CNICNo"];
            if (collection["Status"] == null)
            {
                ResidentRegisterBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                ResidentRegisterBO.Status = 1;
            }
            ResidentRegisterBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            ResidentRegisterBO.ModifiedDate = System.DateTime.Now;

            ResidentRegisterBL ResidentRegisterBL = new ResidentRegisterBL();
            return Json(ResidentRegisterBL.UpdateResidentRegister(ResidentRegisterBO), JsonRequestBehavior.AllowGet);
        }*/
        [HttpPost]
        public ActionResult CheckResidentEmailCNICMobileNo(FormCollection collection)
        {
            ResidentRegisterBO ResidentRegisterBO = new ResidentRegisterBO();
            ResidentRegisterBO.EmailAddress = collection["EmailAddress"];
            ResidentRegisterBL objResidentBL = new ResidentRegisterBL();
            ResidentRegisterBO.Status = Convert.ToInt32(collection["Status"]);
            return Json(objResidentBL.CheckResidentEmailCNICMobileNo(ResidentRegisterBO, ResidentRegisterBO.EmailAddress), JsonRequestBehavior.AllowGet);


        }
        [HttpPost]
        public ActionResult CheckResidentHouseNo(FormCollection collection)
        {
            ResidentBO residentBO = new ResidentBO();
            residentBO.ResidentNo = collection["HouseNo"];
            residentBO.BlockNo = collection["BlockNo"];
            residentBO.Status = Convert.ToInt32(collection["Status"]);
            ResidentBL objResidentBL = new ResidentBL();
            return Json(objResidentBL.CheckResidentBlockHouse(residentBO), JsonRequestBehavior.AllowGet);


        }

        public ActionResult EditResidentRegister(string id)
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10055;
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
            ResidentRegisterBL residentTypeBL = new ResidentRegisterBL();
            ResidentRegisterBO objResidentRegisterBO = new ResidentRegisterBO();
            objResidentRegisterBO.Id = Convert.ToInt32(id);
            DataSet dsResidentInfo = residentTypeBL.UpdateResidentRegistrationLookup(objResidentRegisterBO);


            ViewData["UpdateResidentInfo"] = dsResidentInfo;


            return View();
        }
        [HttpPost]
        public ActionResult UpdateResidentRegister(FormCollection collection)
        {
            ResidentRegisterBO ResidentRegisterBO = new ResidentRegisterBO();
            ResidentRegisterBO.Id = Convert.ToInt32(collection["hdId"]);
            ResidentRegisterBO.ResidentId = Convert.ToInt32(collection["cmbResidentNo"]);
            ResidentRegisterBO.ResidentNo = collection["ResidentNo"];
            ResidentRegisterBO.FirstName = collection["FirstName"];
            ResidentRegisterBO.EmailAddress = collection["EmailAddress"];
            ResidentRegisterBO.MobileNo = collection["MobileNo"];
            ResidentRegisterBO.ProfessionId = Convert.ToInt32(collection["cmbProfession"]);
            ResidentRegisterBO.ProfessionName = collection["ProfessionName"];
            ResidentRegisterBO.CNICNo = collection["CNICNo"];
            if (collection["cmbResStatus"] == null)
            {
                ResidentRegisterBO.Status = 0;
            }
            else
            {
                ResidentRegisterBO.Status = Convert.ToInt32(collection["cmbResStatus"].ToString());
            }

            ResidentRegisterBO.ResidentTypeId = 1; //Convert.ToInt32(collection["cmbResidentType"]);
            ResidentRegisterBO.ResidentTypeName = "Primary";//collection["ResidentTypeName"];

            ResidentRegisterBO.MiddleName = "";
            ResidentRegisterBO.LastName = "";
            ResidentRegisterBO.Gender = "";
            if (collection["TotalNumberOfResident"] == "")
            {
                ResidentRegisterBO.TotalNumberOfResident = 0;
            }
            else
            {
                ResidentRegisterBO.TotalNumberOfResident = Convert.ToInt32(collection["TotalNumberOfResident"]);
            }

            HttpFileCollectionBase files = Request.Files;
            if (files.Count > 0)
            {
                HttpPostedFileBase file = files[0];
                if (file.ContentLength > 0)
                {
                    string fname;
                    fname = file.FileName;
                    fname = Path.Combine(Server.MapPath("~/ResidentRegisterPic/"), fname);
                    var baseUrl = string.Format("{0}://{1}{2}", Request.Url.Scheme, Request.Url.Authority, Url.Content("~"));
                    file.SaveAs(fname);
                    ResidentRegisterBO.ProfilePicture = baseUrl + "ResidentRegisterPic/" + file.FileName;
                }
                else
                {
                    ResidentRegisterBO.ProfilePicture = "NoUpdate";
                }
                HttpPostedFileBase fileTwo = files[1];
                if (fileTwo.ContentLength > 0)
                {
                    string fnameTwo;
                    fnameTwo = fileTwo.FileName;
                    fnameTwo = Path.Combine(Server.MapPath("~/ResidentRegisterPic/"), fnameTwo);
                    var baseUrl = string.Format("{0}://{1}{2}", Request.Url.Scheme, Request.Url.Authority, Url.Content("~"));
                    fileTwo.SaveAs(fnameTwo);
                    ResidentRegisterBO.TanentAgreement = baseUrl + "ResidentRegisterPic/" + fileTwo.FileName;
                }
                else
                {
                    ResidentRegisterBO.TanentAgreement = "NoUpdate";
                }
            }
            else
            {
                ResidentRegisterBO.ProfilePicture = "NoUpdate";
                ResidentRegisterBO.TanentAgreement = "NoUpdate";
            }
            ResidentRegisterBO.AboutMe = "";

            ResidentRegisterBO.Password = "";
            ResidentRegisterBO.Address = "";
            ResidentRegisterBO.LandLineNo = "";

            ResidentRegisterBO.InterestId = -1;
            ResidentRegisterBO.InterestName = "";

            ResidentRegisterBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            ResidentRegisterBO.ModifiedDate = System.DateTime.Now;
            DataTable dtResidentVehicle = new DataTable();
            dtResidentVehicle.Columns.Add("VehicleId", typeof(int));
            dtResidentVehicle.Columns.Add("VehicleTypeId", typeof(int));
            dtResidentVehicle.Columns.Add("VehicleTypeName", typeof(string));
            dtResidentVehicle.Columns.Add("StickerNo", typeof(string));
            DataTable dtDomesticStaff = new DataTable();
            dtDomesticStaff.Columns.Add("StaffId", typeof(int));
            dtDomesticStaff.Columns.Add("EmploymentTypeId", typeof(int));
            dtDomesticStaff.Columns.Add("EmploymentTypeName", typeof(string));
            dtDomesticStaff.Columns.Add("Name", typeof(string));
            dtDomesticStaff.Columns.Add("CNIC", typeof(string));
            dtDomesticStaff.Columns.Add("SecurityPassNo", typeof(string));
            dtDomesticStaff.Columns.Add("SecurityPassExpiry", typeof(DateTime));

            if (collection["txtResidentVehicleId[]"]!=null)
            {
                string[] arrVehicleId = collection["txtResidentVehicleId[]"].Split(',');
                string[] arrVehicleTypeId = collection["txttbVehicleId[]"].Split(',');
                string[] arrVehicleTypeName = collection["VehicleTypeName[]"].Split(',');
                string[] arrVehicleStickerNo = collection["txtStickerNo[]"].Split(',');

                
               
                for (int i = 0; i < arrVehicleTypeId.Length; i++)
                {
                    dtResidentVehicle.Rows.Add(Convert.ToInt32(arrVehicleId[i]),
                        Convert.ToInt32(arrVehicleTypeId[i]),
                        arrVehicleTypeName[i].ToString(),
                        arrVehicleStickerNo[i].ToString()
                        );
                }

            }
            if(collection["txtResidentStaffId[]"]!=null)
            {

                string[] arrStaffId = collection["txtResidentStaffId[]"].Split(',');
                string[] arrEmploymentTypeId = collection["cmbEmployeementType[]"].Split(',');
                string[] arrEmploymentTypeName = collection["txtEmployeementType[]"].Split(',');
                string[] arrName = collection["txtStaffName[]"].Split(',');
                string[] arrCNIC = collection["txtStaffCnic[]"].Split(',');
                string[] arrSecPassNo = collection["txtStaffCardNo[]"].Split(',');
                string[] arrSecExpiryDate = collection["txtStaffCardExpiry[]"].Split(',');

              

                for (int i = 0; i < arrEmploymentTypeId.Length; i++)
                {
                    DateTime dtSecExpDate;
                    if (arrSecExpiryDate[i].ToString() == "")
                    {
                        dtSecExpDate = Convert.ToDateTime("1900-01-01");
                    }
                    else
                    {
                        dtSecExpDate = Convert.ToDateTime(arrSecExpiryDate[i].ToString());
                    }
                    dtDomesticStaff.Rows.Add(Convert.ToInt32(arrStaffId[i]),
                        Convert.ToInt32(arrEmploymentTypeId[i]),
                        arrEmploymentTypeName[i].ToString(),
                        arrName[i].ToString(), arrCNIC[i].ToString(), arrSecPassNo[i].ToString(),
                       dtSecExpDate
                        );
                }
            }
            

            ResidentRegisterBL ResidentRegisterBL = new ResidentRegisterBL();
            int Id = ResidentRegisterBL.UpdateResidentRegister(ResidentRegisterBO, dtResidentVehicle, dtDomesticStaff);
            return RedirectToAction("Index", "ResidentRegister");

        }

        public ActionResult DeleteResidentVehicleById(FormCollection collection)
        {
            List<ResidentVechileEntryBO> lst = new List<ResidentVechileEntryBO>();
            ResidentVechileEntryBO objResidentVechileEntryBO = new ResidentVechileEntryBO();
            objResidentVechileEntryBO.Id =Convert.ToInt32(collection["Id"]);
            ResidentVehicleInfoBL objResidentVehicleInfoBL = new ResidentVehicleInfoBL();
           int AffectedRow= objResidentVehicleInfoBL.DeleteResidentVehicle(objResidentVechileEntryBO);
            if(AffectedRow>0)
            {
                lst.Add(new ResidentVechileEntryBO
                {
                    Id = 1
                });
            }
            else
            {
                lst.Add(new ResidentVechileEntryBO
                {
                    Id = 0
                });
            }
            return Json(lst, JsonRequestBehavior.AllowGet);


        }
    }
}