using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SecurityBO;
using SecurityBL;
using System.Data;
using HrisBL;
using HrisBO;
using System.IO;

namespace EnterpriseResourcePlanning.Controllers.EmployeeManagement
{
    public class EmployeeController : Controller
    {
        // GET: Employee
        public ActionResult Index()
        {

            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            HttpCookie cookie = new HttpCookie("StoredURLFromLastSession");
            cookie["LastVisited"] = "Employee";
            cookie.Expires = DateTime.Now.AddDays(1);
            Response.Cookies.Add(cookie);
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10020;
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
            EmployeeBL objEmployeeBL = new EmployeeBL();
            DataTable dt = objEmployeeBL.LoadEmployee();
            ViewData["Employee"] = dt;

           
            return View();
        }
        public ActionResult AddEmployee()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10024;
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
            EmployeeBL objEmployeeBL = new EmployeeBL();
            DataSet ds = objEmployeeBL.LoadEmployeeLookup();
            ViewData["EmployeeLookup"] = ds;
            return View();
        }
        [HttpGet]
        public ActionResult EditEmployee(string id)
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10091;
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
            EmployeeBL objEmployeeBL = new EmployeeBL();
            EmployeeBO objEmployeeBO = new EmployeeBO();
            objEmployeeBO.Id = Convert.ToInt32(id);
            DataSet ds = objEmployeeBL.LoadEmployeeDetailById(objEmployeeBO);
            ViewData["EmployeeLookup"] = ds;
            return View();
        }
        [HttpPost]
        public ActionResult SaveEmployee(FormCollection collection)
        {
            #region EmployeeInformation

            EmployeeBO objEmployeeBO = new EmployeeBO();
            HttpFileCollectionBase files = Request.Files;
            if (files.Count > 0)
            {
                HttpPostedFileBase file = files[0];
                if (file.ContentLength > 0)
                {
                    string fname;
                    fname = file.FileName;
                    fname = Path.Combine(Server.MapPath("~/EmployeePicture/"), fname);
                    var baseUrl = string.Format("{0}://{1}{2}", Request.Url.Scheme, Request.Url.Authority, Url.Content("~"));
                    file.SaveAs(fname);
                    objEmployeeBO.Picture = baseUrl + "EmployeePicture/" + file.FileName;
                }
                else
                {
                    objEmployeeBO.Picture = "NoUpdate";
                }
               
            }
            else
            {
                objEmployeeBO.Picture = "NoUpdate";
            }
            objEmployeeBO.FirstName = collection["txtFirstName"];
            objEmployeeBO.SecondName = collection["txtSecondName"];
            objEmployeeBO.BloodGroup = collection["BloodGroup"];
            objEmployeeBO.FamilyName = collection["txtFamilyName"];
            objEmployeeBO.EmergencyPhone = collection["txtEmergencyNumber"];
            objEmployeeBO.SecutityCardNo = collection["txtSecurityCard"];
            objEmployeeBO.NextOfKin = collection["txtKin"];
            objEmployeeBO.NextOfKinId =Convert.ToInt32(collection["KinId"]);
            objEmployeeBO.KinName =collection["KinName"];

            objEmployeeBO.ControlNumber = collection["txtControlNo"];
            objEmployeeBO.FatherName = collection["txtFatherName"];
            objEmployeeBO.AttendanceMachineNumber= collection["txtAttMachineNo"];
            objEmployeeBO.FullName = collection["txtFirstName"] + " " + collection["txtSecondName"] + " " + collection["txtFamilyName"];
            if (collection["txtDateOfJoining"].ToString() == "")
            {
                objEmployeeBO.DateOfJoining = System.DateTime.Now;
            }
            else
            {
                objEmployeeBO.DateOfJoining = Convert.ToDateTime(collection["txtDateOfJoining"]);
            }
            if (collection["txtDateOfBirth"].ToString() == "")
            {
                objEmployeeBO.DateOfBirth = System.DateTime.Now;
            }
            else
            {
                objEmployeeBO.DateOfBirth = Convert.ToDateTime(collection["txtDateOfBirth"]);
            }
            objEmployeeBO.EmailAddress = collection["txtEmailAddress"];
            objEmployeeBO.CNic = collection["txtCNIC"];
            objEmployeeBO.MobileNumber = collection["txtMobileNumber"];
            objEmployeeBO.PhoneNumber = collection["txtPhoneNumber"];

            if (collection["chkEOBI"] == null)
            {
                objEmployeeBO.isEOBI = 0;
            }
            else if (collection["chkEOBI"].ToString() == "on")
            {
                objEmployeeBO.isEOBI = 1;
            }
            if (collection["chkNTN"] == null)
            {
                objEmployeeBO.isNTN = 0;
            }
            else if (collection["chkNTN"].ToString() == "on")
            {
                objEmployeeBO.isNTN = 1;
            }
            if (collection["chkSecurity"] == null)
            {
                objEmployeeBO.isSSN = 0;
            }
            else if (collection["chkSecurity"].ToString() == "on")
            {
                objEmployeeBO.isSSN = 1;
            }
            if (collection["chkPF"] == null)
            {
                objEmployeeBO.isPF = 0;
            }
            else if (collection["chkPF"].ToString() == "on")
            {
                objEmployeeBO.isPF = 1;
            }
            if (collection["chkOverTime"] == null)
            {
                objEmployeeBO.isOverTime = 0;
            }
            else if (collection["chkOverTime"].ToString() == "on")
            {
                objEmployeeBO.isOverTime = 1;
            }
            if (collection["chkHoliday"] == null)
            {
                objEmployeeBO.isHoliday = 0;
            }
            else if (collection["chkHoliday"].ToString() == "on")
            {
                objEmployeeBO.isHoliday = 1;
            }
            objEmployeeBO.PFNumber = "none";
            objEmployeeBO.EOBIPESSINo = collection["txtEOBINumber"];
            objEmployeeBO.NTNNumber = collection["txtNTNNumber"];
            objEmployeeBO.SSNNumber = collection["txtSocialSecurityNo"];
            objEmployeeBO.AccNumber = collection["txtAcctNo"];
            objEmployeeBO.Address = collection["txtTempAddress"];
            objEmployeeBO.AddressOfNative = collection["txtPerAddress"];
            objEmployeeBO.NationalityId = Convert.ToInt32(collection["cmbNationality"]);
            objEmployeeBO.NationalityName = collection["txtNationality"];
            objEmployeeBO.ReligionId = Convert.ToInt32(collection["cmbReligion"]);
            objEmployeeBO.ReligionName = collection["txtRegligion"];
            objEmployeeBO.MartialStatus = collection["cmbMartialStatus"];
            objEmployeeBO.JobStatus = collection["cmbJobStatus"];
            if (collection["chkEmployeeStatus"] == null)
            {
                objEmployeeBO.Status = 0;
            }
            else if (collection["chkEmployeeStatus"].ToString() == "on")
            {
                objEmployeeBO.Status = 0;
            }
            objEmployeeBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            objEmployeeBO.CreatedDate = System.DateTime.Now;
            objEmployeeBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            objEmployeeBO.ModifiedDate = System.DateTime.Now;
            #endregion
            #region Job Information
            EmployeeJobInformationBO objEmployeeJobInformationBO = new EmployeeJobInformationBO();
            objEmployeeJobInformationBO.FactoryId = Convert.ToInt32(collection["cmbFactory"]);
            objEmployeeJobInformationBO.FactoryName = collection["txtFactory"];
            objEmployeeJobInformationBO.GroupId = Convert.ToInt32(collection["cmbGroup"]);
            objEmployeeJobInformationBO.GroupName = collection["txtGroup"];

            objEmployeeJobInformationBO.DepartmentId = Convert.ToInt32(collection["cmbDepartment"]);
            objEmployeeJobInformationBO.DepartmentName = collection["txtDepartment"];

            objEmployeeJobInformationBO.DesignationId = Convert.ToInt32(collection["cmbDesignation"]);
            objEmployeeJobInformationBO.DesignationName = collection["txtDesignation"];

            objEmployeeJobInformationBO.GradeId = Convert.ToInt32(collection["cmbGrade"]);
            objEmployeeJobInformationBO.GradeName = collection["txtGrade"];
            objEmployeeJobInformationBO.EmployeeCategoryId = Convert.ToInt32(collection["cmbEmployeeCategory"]);
            objEmployeeJobInformationBO.EmployeeCategoryName = collection["txtEmployeeCategory"];
            objEmployeeJobInformationBO.SalaryPayMethodId = Convert.ToInt32(collection["cmbSalaryPayMethod"]);
            objEmployeeJobInformationBO.SalaryPayMethodCode = collection["txtPayMethodName"];
            objEmployeeJobInformationBO.Status = 1;
            objEmployeeJobInformationBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            objEmployeeJobInformationBO.CreatedDate = System.DateTime.Now;
            objEmployeeJobInformationBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            objEmployeeJobInformationBO.ModifiedDate = System.DateTime.Now;


            #endregion
            #region BankInformation
            EmployeeBankBO objEmployeeBankBO = new EmployeeBankBO();
            objEmployeeBankBO.BankName = collection["txtBankName"];
            objEmployeeBankBO.BranchCode = collection["txtBranchCode"];

            objEmployeeBankBO.BranchName = collection["txtBankBranch"];
            objEmployeeBankBO.AccountTitle = collection["txtAccountTitle"];
            objEmployeeBankBO.AccountNumber = collection["txtAccountNumber"];

            objEmployeeBankBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            objEmployeeBankBO.CreatedDate = System.DateTime.Now;
            objEmployeeBankBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            objEmployeeBankBO.ModifiedDate = System.DateTime.Now;


            #endregion
            #region Salary
            DataTable dtAllowance = new DataTable();
            dtAllowance.Columns.Add("AllowanceId", typeof(int));
            dtAllowance.Columns.Add("AllowanceName", typeof(string));
            dtAllowance.Columns.Add("AllowanceCode", typeof(string));
            dtAllowance.Columns.Add("AllowanceAmount", typeof(double));
            if(collection["txtAllowaceId[]"]!=null)
            { 
            string[] arrAllowanceId = collection["txtAllowaceId[]"].Split(',');
            string[] arrAllowanceCode = collection["txtAllowanceCode[]"].Split(',');
            string[] arrAllowanceName = collection["txtAllowanceName[]"].Split(',');
            string[] arrAllowanceAmount = collection["txtAllowance[]"].Split(',');
            for (int i = 0; i < arrAllowanceAmount.Length; i++)
            {
                dtAllowance.Rows.Add(Convert.ToInt32(arrAllowanceId[i].ToString()),
                    arrAllowanceName[i].ToString(), arrAllowanceCode[i].ToString(),
                    Convert.ToDouble(arrAllowanceAmount[i].ToString()));
            }
            }
            DataTable dtDeduction = new DataTable();
            dtDeduction.Columns.Add("DeductionId", typeof(int));
            dtDeduction.Columns.Add("DeductionName", typeof(string));
            dtDeduction.Columns.Add("DeductionCode", typeof(string));
            dtDeduction.Columns.Add("DeductionAmount", typeof(double));
            string[] arrDeductionId = collection["txtDeductionId[]"].Split(',');
            string[] arrDeductionCode = collection["txtDeductionCode[]"].Split(',');
            string[] arrDeductionName = collection["txtDeductionName[]"].Split(',');
            string[] arrDeductionAmount = collection["txtDeduction[]"].Split(',');
            for (int j = 0; j < arrDeductionId.Length; j++)
            {
                dtDeduction.Rows.Add(Convert.ToInt32(arrDeductionId[j].ToString()),
                    arrDeductionName[j].ToString(), arrDeductionCode[j].ToString(),
                    Convert.ToDouble(arrDeductionAmount[j].ToString()));
            }

            #endregion
            #region Leave Information
            DataTable dtEmployeeLeave = new DataTable();
            dtEmployeeLeave.Columns.Add("LeaveTypeId", typeof(int));
            dtEmployeeLeave.Columns.Add("LeaveTypeName", typeof(string));
            dtEmployeeLeave.Columns.Add("LeaveTypeCode", typeof(string));
            dtEmployeeLeave.Columns.Add("LeaveAllowed", typeof(double));
            if (collection["txtLeaveTypeId[]"] != null)
            {
                string[] arrLeaveTypeId = collection["txtLeaveTypeId[]"].Split(',');
                string[] arrLeaveTypeName = collection["txtLeaveTypeName[]"].Split(',');
                string[] arrLeaveTypeCode = collection["txtLeaveTypeCode[]"].Split(',');
                string[] arrLeaveAllowance = collection["txtLeaveType[]"].Split(',');

                for (int k = 0; k < arrLeaveTypeId.Length; k++)
                {
                    dtEmployeeLeave.Rows.Add(Convert.ToInt32(arrLeaveTypeId[k].ToString()),
                        arrLeaveTypeName[k].ToString(), arrLeaveTypeCode[k].ToString(),
                        Convert.ToDouble(arrLeaveAllowance[k].ToString()));
                }
            }
            #endregion
            #region Skills
            DataTable dtSkills = new DataTable();
            dtSkills.Columns.Add("SkillId",typeof(int));
            dtSkills.Columns.Add("SkillName", typeof(string));
            if (collection["txtEmployeeSkillId[]"] != null)
            {
                string[] arrSkillsId = collection["txtEmployeeSkillId[]"].Split(',');
                string[] arrSkillsName = collection["txtEmployeeSkill[]"].Split(',');
                for (int i = 0; i < arrSkillsId.Length; i++)
                {
                    dtSkills.Rows.Add(Convert.ToInt32(arrSkillsId[i].ToString()),
                        arrSkillsName[i].ToString());
                }
            }
            #endregion
            #region Reference
            DataTable dtEmployeeReference = new DataTable();
            dtEmployeeReference.Columns.Add("ReferenceName", typeof(string));
            dtEmployeeReference.Columns.Add("ReferenceAddress", typeof(string));
            dtEmployeeReference.Columns.Add("ReferenceMobile", typeof(string));
            dtEmployeeReference.Columns.Add("ReferencePhone", typeof(string));
            if(collection["txtRName[]"]!=null)
            {
                string[] arrReferenceName = collection["txtRName[]"].Split(',');
                string[] arrReferenceAddress = collection["txtRAddress[]"].Split(',');
                string[] arrReferenceMobile = collection["txtRMobile[]"].Split(',');
                string[] arrReferencePhone = collection["txtRPhone[]"].Split(',');
                for (int i = 0; i < arrReferenceName.Length; i++)
                {
                    dtEmployeeReference.Rows.Add(arrReferenceName[i].ToString(),
                        arrReferenceAddress[i].ToString(),
                        arrReferenceMobile[i].ToString(),
                        arrReferencePhone[i].ToString());
                }
            }
           
          
            #endregion
            #region Education
            DataTable dtEducation = new DataTable();
            dtEducation.Columns.Add("DegreeName", typeof(string));
            dtEducation.Columns.Add("DegreeTitle", typeof(string));
            dtEducation.Columns.Add("MajorSubject", typeof(string));
            dtEducation.Columns.Add("InstituteName", typeof(string));
            dtEducation.Columns.Add("CompletionYear", typeof(string));
            dtEducation.Columns.Add("DegreeLevel", typeof(string));
            if (collection["txtDegreeName[]"] != null)
            {
                string[] arrDegreeName = collection["txtDegreeName[]"].Split(',');
                string[] arrDegreeTitle = collection["txtDegreeTitle[]"].Split(',');
                string[] arrMajorSubject = collection["txtMajorSubject[]"].Split(',');
                string[] arrInstituteName = collection["txtInstituteName[]"].Split(',');
                string[] arrCompletionYear = collection["txtCompletionYear[]"].Split(',');
                string[] arrDegreeLevel = collection["txtDegreeLevel[]"].Split(',');
                for (int i = 0; i < arrDegreeName.Length; i++)
                {
                    dtEducation.Rows.Add(arrDegreeName[i].ToString(),
                        arrDegreeTitle[i].ToString(),
                        arrMajorSubject[i].ToString(),
                        arrInstituteName[i].ToString(),
                        arrCompletionYear[i].ToString(),
                        arrDegreeLevel[i].ToString());
                }
            }
            #endregion
            #region Family
            DataTable dtFamily = new DataTable();
            dtFamily.Columns.Add("FamilyName", typeof(string));
            dtFamily.Columns.Add("FamilyRelation", typeof(string));
            dtFamily.Columns.Add("FamilyAddress", typeof(string));
            dtFamily.Columns.Add("FamilyProfession", typeof(string));
            dtFamily.Columns.Add("FamilySupportHim", typeof(string));
            dtFamily.Columns.Add("FamilyYearOfBirth", typeof(int));
            dtFamily.Columns.Add("FamilyFamilyLiving", typeof(string));
            dtFamily.Columns.Add("FamilyDesignation", typeof(string));
            if (collection["txtEmployeeFamilyName[]"] != null)
            {
                string[] arrEmployeeFamilyName = collection["txtEmployeeFamilyName[]"].Split(',');
                string[] arrRelation = collection["txtRelation[]"].Split(',');
                string[] arrAddress = collection["txtAddress[]"].Split(',');
                string[] arrProfession = collection["txtProfession[]"].Split(',');
                string[] arrSupportHim = collection["txtSupportHim[]"].Split(',');
                string[] arrYearOfBirth = collection["txtYearOfBirth[]"].Split(',');

                string[] arrLiving = collection["txtLiving[]"].Split(',');
                string[] arrDesignation = collection["txtDesignation[]"].Split(',');
                for (int i = 0; i < arrEmployeeFamilyName.Length; i++)
                {
                    dtFamily.Rows.Add(arrEmployeeFamilyName[i].ToString(),
                        arrRelation[i].ToString(),
                        arrAddress[i].ToString(),
                        arrProfession[i].ToString(),
                         arrSupportHim[i].ToString(),
                        Convert.ToInt32(arrYearOfBirth[i].ToString()),
                       
                        arrLiving[i].ToString(),
                        arrDesignation[i].ToString());
                }
            }
            #endregion
            EmployeeBL objEmployeeBL = new EmployeeBL();
            int Status = objEmployeeBL.SaveEmployee(objEmployeeBO, objEmployeeJobInformationBO, objEmployeeBankBO, dtAllowance, dtDeduction, dtEmployeeLeave, dtSkills, dtFamily, dtEmployeeReference, dtEducation);
            if (Status == 1)
            {
                return RedirectToAction("Index", "Employee");//View("~/Employee");
            }
            return View();
        }
        [HttpPost]
        public ActionResult UpdateEmployee(FormCollection collection)
        {
            EmployeeBO objEmployeeBO = new EmployeeBO();
            

            #region Employee Information

            objEmployeeBO.Id = Convert.ToInt32(collection["hdEmpId"]);
            objEmployeeBO.FirstName = collection["txtFirstName"];
            objEmployeeBO.SecondName = collection["txtSecondName"];
            objEmployeeBO.BloodGroup = collection["BloodGroup"];
            objEmployeeBO.FamilyName = collection["txtFamilyName"];
            objEmployeeBO.EmergencyPhone = collection["txtEmergencyNumber"];
            objEmployeeBO.SecutityCardNo = collection["txtSecurityCard"];
            objEmployeeBO.NextOfKin = collection["txtKin"];

            objEmployeeBO.ControlNumber = collection["txtControlNo"];
            objEmployeeBO.FatherName = collection["txtFatherName"];
            objEmployeeBO.AttendanceMachineNumber = collection["txtAttMachineNo"];
            objEmployeeBO.FullName = collection["txtFirstName"] + " " + collection["txtSecondName"] + " " + collection["txtFamilyName"];
            if (collection["txtDateOfJoining"] == null)
            {
                objEmployeeBO.DateOfJoining = System.DateTime.Now;
            }
            else
            {
                objEmployeeBO.DateOfJoining = Convert.ToDateTime(collection["txtDateOfJoining"]);
            }
            if (collection["txtDateOfBirth"].ToString() == "")
            {
                objEmployeeBO.DateOfBirth = System.DateTime.Now;
            }
            else
            {
                objEmployeeBO.DateOfBirth = Convert.ToDateTime(collection["txtDateOfBirth"]);
            }
            objEmployeeBO.EmailAddress = collection["txtEmailAddress"];
            objEmployeeBO.CNic = collection["txtCNIC"];
            objEmployeeBO.MobileNumber = collection["txtMobileNumber"];
            objEmployeeBO.PhoneNumber = collection["txtPhoneNumber"];

            if (collection["chkEOBI"] == null)
            {
                objEmployeeBO.isEOBI = 0;
            }
            else if (collection["chkEOBI"].ToString() == "on")
            {
                objEmployeeBO.isEOBI = 1;
            }
            if (collection["chkNTN"] == null)
            {
                objEmployeeBO.isNTN = 0;
            }
            else if (collection["chkNTN"].ToString() == "on")
            {
                objEmployeeBO.isNTN = 1;
            }
            if (collection["chkSecurity"] == null)
            {
                objEmployeeBO.isSSN = 0;
            }
            else if (collection["chkSecurity"].ToString() == "on")
            {
                objEmployeeBO.isSSN = 1;
            }
            if (collection["chkPF"] == null)
            {
                objEmployeeBO.isPF = 0;
            }
            else if (collection["chkPF"].ToString() == "on")
            {
                objEmployeeBO.isPF = 1;
            }
            if (collection["chkOverTime"] == null)
            {
                objEmployeeBO.isOverTime = 0;
            }
            else if (collection["chkOverTime"].ToString() == "on")
            {
                objEmployeeBO.isOverTime = 1;
            }
            if (collection["chkHoliday"] == null)
            {
                objEmployeeBO.isHoliday = 0;
            }
            else if (collection["chkHoliday"].ToString() == "on")
            {
                objEmployeeBO.isHoliday = 1;
            }
            objEmployeeBO.PFNumber = "none";
            objEmployeeBO.EOBIPESSINo = collection["txtEOBINumber"];
            objEmployeeBO.NTNNumber = collection["txtNTNNumber"];
            objEmployeeBO.SSNNumber = collection["txtSocialSecurityNo"];
            objEmployeeBO.AccNumber = collection["txtAcctNo"];
            objEmployeeBO.Address = collection["txtTempAddress"];
            objEmployeeBO.AddressOfNative = collection["txtPerAddress"];
            objEmployeeBO.NationalityId = Convert.ToInt32(collection["cmbNationality"]);
            objEmployeeBO.NationalityName = collection["txtNationality"];
            objEmployeeBO.ReligionId = Convert.ToInt32(collection["cmbReligion"]);
            objEmployeeBO.ReligionName = collection["txtRegligion"];
            objEmployeeBO.MartialStatus = collection["cmbMartialStatus"];
            objEmployeeBO.JobStatus = collection["cmbJobStatus"];
            objEmployeeBO.Status = Convert.ToInt32(collection["cmbEmployeeStatus"]);

            //if (collection["chkEmployeeStatus"] == null)
            //{
            //    objEmployeeBO.Status = 0;
            //}
            //else if (collection["chkEmployeeStatus"].ToString() == "on")
            //{
            //    objEmployeeBO.Status = 1;
            //}
            objEmployeeBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            objEmployeeBO.CreatedDate = System.DateTime.Now;
            objEmployeeBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            objEmployeeBO.ModifiedDate = System.DateTime.Now;
            #endregion
        
            #region Job Information
            EmployeeJobInformationBO objEmployeeJobInformationBO = new EmployeeJobInformationBO();
            objEmployeeJobInformationBO.Id = Convert.ToInt32(collection["hdJobInformationId"]);
            objEmployeeJobInformationBO.FactoryId = Convert.ToInt32(collection["cmbFactory"]);
            objEmployeeJobInformationBO.FactoryName = collection["txtFactory"];
            objEmployeeJobInformationBO.GroupId = Convert.ToInt32(collection["cmbGroup"]);
            objEmployeeJobInformationBO.GroupName = collection["txtGroup"];

            objEmployeeJobInformationBO.DepartmentId = Convert.ToInt32(collection["cmbDepartment"]);
            objEmployeeJobInformationBO.DepartmentName = collection["txtDepartment"];

            objEmployeeJobInformationBO.DesignationId = Convert.ToInt32(collection["cmbDesignation"]);
            objEmployeeJobInformationBO.DesignationName = collection["txtDesignation"];

            objEmployeeJobInformationBO.GradeId = Convert.ToInt32(collection["cmbGrade"]);
            objEmployeeJobInformationBO.GradeName = collection["txtGrade"];
            objEmployeeJobInformationBO.EmployeeCategoryId = Convert.ToInt32(collection["cmbEmployeeCategory"]);
            objEmployeeJobInformationBO.EmployeeCategoryName = collection["txtEmployeeCategory"];

            objEmployeeJobInformationBO.Status = 1;
            objEmployeeJobInformationBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            objEmployeeJobInformationBO.CreatedDate = System.DateTime.Now;
            objEmployeeJobInformationBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            objEmployeeJobInformationBO.ModifiedDate = System.DateTime.Now;


            #endregion
            #region Education
            DataTable dtEducation = new DataTable();
            dtEducation.Columns.Add("EduId", typeof(int));
            dtEducation.Columns.Add("DegreeName", typeof(string));
            dtEducation.Columns.Add("DegreeTitle", typeof(string));
            dtEducation.Columns.Add("MajorSubject", typeof(string));
            dtEducation.Columns.Add("InstituteName", typeof(string));
            dtEducation.Columns.Add("CompletionYear", typeof(string));
            dtEducation.Columns.Add("DegreeLevel", typeof(string));
            if (collection["txtDegreeName[]"] != null)
            {
                string[] arrEduId = collection["hdEduId[]"].Split(',');
                string[] arrDegreeName = collection["txtDegreeName[]"].Split(',');
                string[] arrDegreeTitle = collection["txtDegreeTitle[]"].Split(',');
                string[] arrMajorSubject = collection["txtMajorSubject[]"].Split(',');
                string[] arrInstituteName = collection["txtInstituteName[]"].Split(',');
                string[] arrCompletionYear = collection["txtCompletionYear[]"].Split(',');
                string[] arrDegreeLevel = collection["txtDegreeLevel[]"].Split(',');
                for (int i = 0; i < arrDegreeName.Length; i++)
                {
                    dtEducation.Rows.Add(
                        Convert.ToInt32 (arrEduId[i].ToString()),
                        arrDegreeName[i].ToString(),
                        arrDegreeTitle[i].ToString(),
                        arrMajorSubject[i].ToString(),
                        arrInstituteName[i].ToString(),
                        arrCompletionYear[i].ToString(),
                        arrDegreeLevel[i].ToString());
                }
            }
            #endregion
            #region Family
            DataTable dtFamily = new DataTable();
            dtFamily.Columns.Add("EmpFamilyId", typeof(int));
            dtFamily.Columns.Add("FamilyName", typeof(string));
            dtFamily.Columns.Add("FamilyRelation", typeof(string));
            dtFamily.Columns.Add("FamilyAddress", typeof(string));
            dtFamily.Columns.Add("FamilyProfession", typeof(string));
            dtFamily.Columns.Add("FamilySupportHim", typeof(string));
            dtFamily.Columns.Add("FamilyYearOfBirth", typeof(int));
            dtFamily.Columns.Add("FamilyFamilyLiving", typeof(string));
            dtFamily.Columns.Add("FamilyDesignation", typeof(string));
            if (collection["txtEmployeeFamilyName[]"] != null)
            {
                string[] arrEmployeeFamilyId = collection["hdFamilyId[]"].Split(',');
                string[] arrEmployeeFamilyName = collection["txtEmployeeFamilyName[]"].Split(',');
                string[] arrRelation = collection["txtRelation[]"].Split(',');
                string[] arrAddress = collection["txtAddress[]"].Split(',');
                string[] arrProfession = collection["txtProfession[]"].Split(',');
                string[] arrSupportHim = collection["txtSupportHim[]"].Split(',');
                string[] arrYearOfBirth = collection["txtYearOfBirth[]"].Split(',');

                string[] arrLiving = collection["txtLiving[]"].Split(',');
                string[] arrDesignation = collection["txtDesignation[]"].Split(',');
                for (int i = 0; i < arrEmployeeFamilyName.Length; i++)
                {
                    dtFamily.Rows.Add(
                        Convert.ToInt32(arrEmployeeFamilyId[i].ToString()),
                        arrEmployeeFamilyName[i].ToString(),
                        arrRelation[i].ToString(),
                        arrAddress[i].ToString(),
                        arrProfession[i].ToString(),
                         arrSupportHim[i].ToString(),
                        Convert.ToInt32(arrYearOfBirth[i].ToString()),

                        arrLiving[i].ToString(),
                        arrDesignation[i].ToString());
                }
            }
            #endregion
            #region Reference
            DataTable dtEmployeeReference = new DataTable();
            dtEmployeeReference.Columns.Add("EmpRefId", typeof(int));
            dtEmployeeReference.Columns.Add("EmployeeId", typeof(int));
            dtEmployeeReference.Columns.Add("ReferenceName", typeof(string));
            dtEmployeeReference.Columns.Add("ReferenceAddress", typeof(string));
            dtEmployeeReference.Columns.Add("ReferenceMobile", typeof(string));
            dtEmployeeReference.Columns.Add("ReferencePhone", typeof(string));
            if (collection["txtRName[]"] != null)
            {
                
                    string[] arrEmpRefId = collection["hdRefId[]"].Split(',');
                string[] arrReferenceName = collection["txtRName[]"].Split(',');
                string[] arrReferenceAddress = collection["txtRAddress[]"].Split(',');
                string[] arrReferenceMobile = collection["txtRMobile[]"].Split(',');
                string[] arrReferencePhone = collection["txtRPhone[]"].Split(',');
                for (int i = 0; i < arrReferenceName.Length; i++)
                {
                    dtEmployeeReference.Rows.Add(
                        Convert.ToInt32(arrEmpRefId[i].ToString()),
                        0,
                        arrReferenceName[i].ToString(),
                        arrReferenceAddress[i].ToString(),
                        arrReferenceMobile[i].ToString(),
                        arrReferencePhone[i].ToString());
                }
            }


            #endregion
            #region BankInformation
            EmployeeBankBO objEmployeeBankBO = new EmployeeBankBO();
            objEmployeeBankBO.Id = Convert.ToInt32(collection["hdBankInfoId"]);
            objEmployeeBankBO.BankName = collection["txtBankName"];
            objEmployeeBankBO.BranchCode = collection["txtBranchCode"];

            objEmployeeBankBO.BranchName = collection["txtBankBranch"];
            objEmployeeBankBO.AccountTitle = collection["txtAccountTitle"];
            objEmployeeBankBO.AccountNumber = collection["txtAccountNumber"];

            objEmployeeBankBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            objEmployeeBankBO.CreatedDate = System.DateTime.Now;
            objEmployeeBankBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            objEmployeeBankBO.ModifiedDate = System.DateTime.Now;


            #endregion
            #region Salary
            DataTable dtAllowance = new DataTable();
            dtAllowance.Columns.Add("Id", typeof(Int64));
            dtAllowance.Columns.Add("AllowanceId", typeof(int));
            dtAllowance.Columns.Add("AllowanceName", typeof(string));
            dtAllowance.Columns.Add("AllowanceCode", typeof(string));
            dtAllowance.Columns.Add("AllowanceAmount", typeof(double));

            string[] arrEmployeeAllowanceId = collection["txtEmployeeAllowaceId[]"].Split(',');
            string[] arrAllowanceId = collection["txtAllowaceId[]"].Split(',');
            string[] arrAllowanceCode = collection["txtAllowanceCode[]"].Split(',');
            string[] arrAllowanceName = collection["txtAllowanceName[]"].Split(',');
            string[] arrAllowanceAmount = collection["txtAllowance[]"].Split(',');
            for (int i = 0; i < arrAllowanceAmount.Length; i++)
            {
                dtAllowance.Rows.Add(Convert.ToInt32(arrEmployeeAllowanceId[i].ToString()),Convert.ToInt32(arrAllowanceId[i].ToString()),
                    arrAllowanceName[i].ToString(), arrAllowanceCode[i].ToString(),
                    Convert.ToDouble(arrAllowanceAmount[i].ToString()));
            }
            DataTable dtDeduction = new DataTable();
            dtDeduction.Columns.Add("Id", typeof(int));
            dtDeduction.Columns.Add("DeductionId", typeof(int));
            dtDeduction.Columns.Add("DeductionName", typeof(string));
            dtDeduction.Columns.Add("DeductionCode", typeof(string));
            dtDeduction.Columns.Add("DeductionAmount", typeof(double));
            string[] arrEmployeeDeductionId = collection["txtEmployeeDeductionId[]"].Split(',');
            string[] arrDeductionId = collection["txtDeductionId[]"].Split(',');
            string[] arrDeductionCode = collection["txtDeductionCode[]"].Split(',');
            string[] arrDeductionName = collection["txtDeductionName[]"].Split(',');
            string[] arrDeductionAmount = collection["txtDeduction[]"].Split(',');
            for (int j = 0; j < arrDeductionId.Length; j++)
            {
                dtDeduction.Rows.Add(Convert.ToInt32(arrEmployeeDeductionId[j].ToString()), Convert.ToInt32(arrDeductionId[j].ToString()),
                    arrDeductionName[j].ToString(), arrDeductionCode[j].ToString(),
                    Convert.ToDouble(arrDeductionAmount[j].ToString()));
            }

            #endregion
            #region Leave Information
            DataTable dtEmployeeLeave = new DataTable();
            dtEmployeeLeave.Columns.Add("Id", typeof(int));
            dtEmployeeLeave.Columns.Add("LeaveTypeId", typeof(int));
            dtEmployeeLeave.Columns.Add("LeaveTypeName", typeof(string));
            dtEmployeeLeave.Columns.Add("LeaveTypeCode", typeof(string));
            dtEmployeeLeave.Columns.Add("LeaveAllowed", typeof(double));

            string[] arrEmployeeLeaveTypeId = collection["txtEmployeeLeaveTypeId[]"].Split(',');
            string[] arrLeaveTypeId = collection["txtLeaveTypeId[]"].Split(',');
            string[] arrLeaveTypeName = collection["txtLeaveTypeName[]"].Split(',');
            string[] arrLeaveTypeCode = collection["txtLeaveTypeCode[]"].Split(',');
            string[] arrLeaveAllowance = collection["txtLeaveType[]"].Split(',');

            for (int k = 0; k < arrLeaveTypeId.Length; k++)
            {
                dtEmployeeLeave.Rows.Add(
                    Convert.ToInt32(arrEmployeeLeaveTypeId[k].ToString()),
                    Convert.ToInt32(arrLeaveTypeId[k].ToString()),
                    arrLeaveTypeName[k].ToString(), arrLeaveTypeCode[k].ToString(),
                    Convert.ToDouble(arrLeaveAllowance[k].ToString()));
            }

            #endregion
            EmployeeBL objEmployeeBL = new EmployeeBL();
            int Status = objEmployeeBL.UpdateEmployee(objEmployeeBO, objEmployeeJobInformationBO, objEmployeeBankBO, dtAllowance, dtDeduction, dtEmployeeLeave, dtEducation, dtFamily, dtEmployeeReference);
           // if (Status == 1)
         ///   {
                return RedirectToAction("Index", "Employee");//View("~/Employee");
           // }
           // return View();
        }
        // Check Email
        [HttpPost]
        public ActionResult CheckEmployeeEmail(FormCollection collection)
        {
            EmployeeBO EmployeeBO = new EmployeeBO();
            EmployeeBO.EmailAddress = collection["EmailAddress"];
            EmployeeBL objResidentBL = new EmployeeBL();
            EmployeeBO.Status = Convert.ToInt32(collection["Status"]);
            return Json(objResidentBL.CheckEmployeeControlMachineCNICNo(EmployeeBO, EmployeeBO.EmailAddress), JsonRequestBehavior.AllowGet);


        }
        // Check CNIC
        [HttpPost]
        public ActionResult CheckEmployeeCNIC(FormCollection collection)
        {
            EmployeeBO EmployeeBO = new EmployeeBO();
            EmployeeBO.CNic = collection["CNic"];
            EmployeeBL objEmployeeBL = new EmployeeBL();
            EmployeeBO.Status = Convert.ToInt32(collection["Status"]);
            return Json(objEmployeeBL.CheckEmployeeControlMachineCNICNo(EmployeeBO, EmployeeBO.CNic), JsonRequestBehavior.AllowGet);


        }
        [HttpPost]
        public ActionResult DeleteEmployeeEducation(FormCollection collection)
        {
            EmployeeBO objEmployeeBO = new EmployeeBO();
            objEmployeeBO.EmployeeEducationId =Convert.ToInt32(collection["EmpEduId"]);
            EmployeeBL objEmployeeBL = new EmployeeBL();
            return Json(objEmployeeBL.DeleteEmployeeEducation(objEmployeeBO), JsonRequestBehavior.AllowGet);

        }
        [HttpPost]
        public ActionResult DeleteEmployeeFamily(FormCollection collection)
        {
            EmployeeBO objEmployeeBO = new EmployeeBO();
            objEmployeeBO.EmployeeFamilyId = Convert.ToInt32(collection["EmpFamilyId"]);
            EmployeeBL objEmployeeBL = new EmployeeBL();
            return Json(objEmployeeBL.DeleteEmployeeFamily(objEmployeeBO), JsonRequestBehavior.AllowGet);

        }
        
    }
}