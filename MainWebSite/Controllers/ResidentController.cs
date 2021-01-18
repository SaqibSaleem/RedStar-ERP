using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Web;
using System.Web.Mvc;
using ResidentbBO;
using ResidentsBL;
using System.Data;
using System.IO;
using ComplaintBL;
using ComplaintBO;
namespace MainWebSite.Controllers
{
    public class ResidentController : Controller
    {
        // GET: Resident
        public ActionResult Index()
        {
            
            return View();
        }
        public ActionResult Dashboard()
        {
            if (Session["ResidentId"] == null)
            {
                return RedirectToAction("Login", "Home");
            }
            ResidentRegisterBO objResidentRegisterBO = new ResidentRegisterBO();
            ResidentRegisterBL objResidentRegisterBL = new ResidentRegisterBL();
            objResidentRegisterBO.Id = Convert.ToInt32(Session["ResidentId"]);
            System.Data.DataSet dsResidentDashboard = objResidentRegisterBL.LoadResidentDashboardLookup(objResidentRegisterBO);
            ViewData["dsResidentDashboard"] = dsResidentDashboard;
            //ViewData["CurrentDate"] = System.DateTime.Now;
            return View();
        }
        public ActionResult ActivateAccount(string id)
        {
            ResidentRegisterBO objResidentRegisterBO = new ResidentRegisterBO();
            objResidentRegisterBO.RndNo = id;
            objResidentRegisterBO.Status = 3;
           // objResidentRegisterBO.ModifiedBy = objResidentRegisterBO.Id;
            objResidentRegisterBO.ModifiedDate = System.DateTime.Now;
            ResidentRegisterBL objResidentRegisterBL = new ResidentRegisterBL();
            DataTable dt= objResidentRegisterBL.ActivateResidentAccount(objResidentRegisterBO);
            string Id = "0";
            if(dt.Rows.Count>0)
            {
                Id = dt.Rows[0][0].ToString();
            }
            //MemberProfile
            string sControllerName = "MemberProfile/"+ Id;
            return RedirectToAction(sControllerName, "Resident");//View("~/Employee");
 //           return View();
        }
        public ActionResult MemberProfile(string id)
        {

            //  if (Session["ResidentId"] == null)
            //  {
            //     return RedirectToAction("Login", "Home");
            // }
            ResidentRegisterBO objResidentRegisterBO = new ResidentRegisterBO();
            objResidentRegisterBO.Id = Convert.ToInt32(id.ToString());
            ResidentRegisterBL residentRegisterBL = new ResidentRegisterBL();
            System.Data.DataSet dtResident = residentRegisterBL.LoadResidentRegistrationLookup(objResidentRegisterBO);//.LoadResidentRegistrationLookup();
            ViewData["ResidentLookup"] = dtResident;
            return View();
          

        }
        public ActionResult MemberProfileProcess(FormCollection collection)
        {
            ResidentRegisterBO ResidentRegisterBO = new ResidentRegisterBO();
            ResidentRegisterBO.Id = Convert.ToInt32(collection["hdId"]);
            ResidentRegisterBO.FirstName = collection["FirstName"];
            //ResidentRegisterBO.MiddleName = collection["MiddleName"];
            //ResidentRegisterBO.LastName = collection["LastName"];
            //ResidentRegisterBO.Gender = collection["Gender"];
            //ResidentRegisterBO.AboutMe = collection["AboutMe"];
            ResidentRegisterBO.Password = collection["Password"];
            //ResidentRegisterBO.BloodGroup = collection["BloodGroup"];
            //ResidentRegisterBO.Address = collection["Address"];
            //ResidentRegisterBO.LandLineNo = collection["LandLineNo"];
            //ResidentRegisterBO.DateOfBirth = Convert.ToDateTime(collection["DateOfBirth"]);
            //ResidentRegisterBO.ProfessionId = Convert.ToInt32(collection["ProfessionId"]);
            //ResidentRegisterBO.ProfessionName = collection["ProfessionName"];
            //ResidentRegisterBO.InterestId = Convert.ToInt32(collection["InterestId"]);
            //ResidentRegisterBO.InterestName = collection["InterestName"];
            if (collection["Status"] == null)
            {
                ResidentRegisterBO.Status = 3;
            }
            else if (collection["Status"].ToString() == "on")
            {
                ResidentRegisterBO.Status = 3;
            }

            ResidentRegisterBO.ModifiedBy = Convert.ToInt32(collection["hdId"]);
            ResidentRegisterBO.ModifiedDate = System.DateTime.Now;

            ResidentRegisterBL residentRegisterBL = new ResidentRegisterBL();
            residentRegisterBL.UpdateResidentRegisterClient(ResidentRegisterBO);
            return RedirectToAction("Login", "Home");

        }
        public string RandomDigits(int length)
        {
            var random = new Random();
            string s = string.Empty;
            for (int i = 0; i < length; i++)
                s = String.Concat(s, random.Next(10).ToString());
            return s;
        }
        public ActionResult RegisterProcess(FormCollection formCollection)
        {
            string EmailAddress = formCollection["txtEmailAddress"];
            string ResId= formCollection["txtResId"];
            //ResId = 
            string RndNo = RandomDigits(10) + ResId;
            string FullName = formCollection["txtFullName"];

            ResidentRegisterBO objResidentRegisterBO = new ResidentRegisterBO();
            objResidentRegisterBO.Id = Convert.ToInt32(ResId.ToString());
            objResidentRegisterBO.RndNo = RndNo;
            objResidentRegisterBO.Status = 2;
            objResidentRegisterBO.ModifiedBy = objResidentRegisterBO.Id;
            objResidentRegisterBO.ModifiedDate = System.DateTime.Now;
            ResidentRegisterBL objResidentRegisterBL = new ResidentRegisterBL();
            objResidentRegisterBL.UpdateResidentRndNo(objResidentRegisterBO);
            MailMessage mail = new MailMessage();
            SmtpClient SmtpServer = new SmtpClient("mail.quanticsol.com");


            mail.From = new MailAddress("noreply@a5lahore.pk");

            mail.To.Add(EmailAddress);

            mail.Subject = "A5 Portal";
            mail.IsBodyHtml = true;
          
            string sHtml = "<table border='0' width='100%'>";
            sHtml += "<tr>";
            sHtml += "<td align='center'><img src='https://a5lahore.pk/images/logo.png' width='75' height='75'><br>";
            sHtml += "</td>";
            sHtml += "</tr>";
            sHtml += "<tr>";
                sHtml += "<td>";
                    sHtml += "<span style='font:weight:bold'>Dear "+ FullName + ",</span><br>";
                sHtml += "</td>";
            sHtml += "</tr>";

            sHtml += "<tr>";
            sHtml += "<td>";
            sHtml += "Welcome to Askari V, Lahore Residents eServices Portal.";
            sHtml += "</td>";
          
            sHtml += "</tr>";

            sHtml += "<tr>";
            sHtml += "<td>";
            sHtml += "To complete your registration process please click on the following link URL:";
            sHtml += "</td>";

            sHtml += "</tr>";
            
            sHtml += "<tr>";
            sHtml += "<td><br>";
            sHtml+= "<a href='https://a5lahore.pk/Resident/ActivateAccount/" + RndNo + "'>Click Here</a><br>";
           
            sHtml += "</td>";

            sHtml += "</tr>";
            sHtml += "<tr>";
            sHtml += "<td>";
            sHtml += "Thank you.";

            sHtml += "</td>";

            sHtml += "</tr>";
            sHtml += "<tr>";
            sHtml += "<td>";
            sHtml += "REC";

            sHtml += "</td>";

            sHtml += "</tr>";
            sHtml += "<tr>";
            sHtml += "<td>";
            sHtml += "Askari V, Lahore";

            sHtml += "</td>";

            sHtml += "</tr>";
            sHtml += "</table>";
            mail.Body = sHtml;;
            SmtpServer.Port = 587;
            SmtpServer.Credentials = new System.Net.NetworkCredential("mail@quanticsol.com", "mail!@#78666");
            SmtpServer.EnableSsl = true;
            SmtpServer.Send(mail);
            return RedirectToAction("MsgPage/1", "Resident");
        }
        public ActionResult SaveBloodDonationResident(FormCollection collection)
        {
            BloodDonationBO bloodDonationBO = new BloodDonationBO();
            bloodDonationBO.ResidentId = Convert.ToInt32(Session["ResidentId"]);
            bloodDonationBO.BloodGroup = collection["BloodGroup"];
            bloodDonationBO.RequiredDate = Convert.ToDateTime(collection["RequiredDate"]);
            bloodDonationBO.Detail = collection["Detail"];
            bloodDonationBO.CreatedBy = Convert.ToInt32(Session["ResidentId"]);
            bloodDonationBO.CreatedDate = System.DateTime.Now;
            BloodDonationBL bloodDonationBL = new BloodDonationBL();
            DataTable dt = bloodDonationBL.SaveBloodDonationResident(bloodDonationBO);
            if (dt.Rows.Count > 0)
            {
                return RedirectToAction("MsgPage/2", "Resident");
            }
            else
            {
                return RedirectToAction("MsgPage/3", "Resident");
            }
        }
        [HttpGet]
        public ActionResult LoadBloodDonationResidentById()
        {
            BloodDonationBO objBloodDonationBO = new BloodDonationBO();
            objBloodDonationBO.ResidentId = Convert.ToInt32(Session["ResidentId"]);
            BloodDonationBL objBloodDonationBL = new BloodDonationBL();
            return Json(objBloodDonationBL.LoadBloodDonationResidentById(objBloodDonationBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult SaveResidentInterest(FormCollection collection)
        {
            ResidentInterestBO ResidentInterestBO = new ResidentInterestBO();
            ResidentInterestBO.ResidentId = Convert.ToInt32(Session["ResidentId"]);
            ResidentInterestBO.ResidentNo = Session["ResidentNo"].ToString();
            ResidentInterestBO.InterestId = Convert.ToInt32(collection["InterestId"]);
            ResidentInterestBO.InterestName = collection["InterestName"];
            ResidentInterestBO.CreatedBy = Convert.ToInt32(Session["ResidentId"]);
            ResidentInterestBO.CreatedDate = System.DateTime.Now;
            ResidentInterestBL ResidentInterestBL = new ResidentInterestBL();
            return Json(ResidentInterestBL.SaveResidentInterest(ResidentInterestBO), JsonRequestBehavior.AllowGet);

        }
        [HttpGet]
        public ActionResult LoadResidentInterestId()
        {
            ResidentInterestBO ResidentInterestBO = new ResidentInterestBO();
            ResidentInterestBO.ResidentId = Convert.ToInt32(Session["ResidentId"]);

            ResidentInterestBL ResidentInterestBL = new ResidentInterestBL();
            return Json(ResidentInterestBL.LoadResidentInterestBy(ResidentInterestBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult SaveResidentSportsClub(FormCollection collection)
        {
            SportsClubBO sportsClubBO = new SportsClubBO();
            sportsClubBO.ResidentId = Convert.ToInt32(Session["ResidentId"]);
            sportsClubBO.ResidentNo = Session["ResidentNo"].ToString();
            sportsClubBO.SportsId = Convert.ToInt32(collection["SportsId"]);
            sportsClubBO.SportsName = collection["SportsName"];
            sportsClubBO.CreatedBy = Convert.ToInt32(Session["ResidentId"]);
            sportsClubBO.CreatedDate = System.DateTime.Now;
            SportsClubBL sportsClubBL = new SportsClubBL();
            return Json(sportsClubBL.SaveResidentSportsClub(sportsClubBO), JsonRequestBehavior.AllowGet);

        }
        [HttpGet]
        public ActionResult LoadResidentSportsClubById()
        {
            SportsClubBO sportsClubBO = new SportsClubBO();
            sportsClubBO.ResidentId = Convert.ToInt32(Session["ResidentId"]);

            SportsClubBL sportsClubBL = new SportsClubBL();
            return Json(sportsClubBL.LoadResidentSportsClubById(sportsClubBO), JsonRequestBehavior.AllowGet);
        }
        // Domestic Staff
        [HttpPost]
        public ActionResult SaveResidentDomesticStaff(FormCollection collection)
        {
            ResidentDomesticStaffBO residentDomesticStaffBO = new ResidentDomesticStaffBO();
            HttpFileCollectionBase files = Request.Files;
            if (files.Count > 0)
            {
                HttpPostedFileBase file = files[0];
                if (file.ContentLength > 0)
                {
                    string fname;
                    fname = file.FileName;
                    fname = Path.Combine(Server.MapPath("~/DomesticStaffPic/"), fname);
                    var baseUrl = string.Format("{0}://{1}{2}", Request.Url.Scheme, Request.Url.Authority, Url.Content("~"));
                    file.SaveAs(fname);
                    residentDomesticStaffBO.CNICFront = baseUrl + "DomesticStaffPic/" + file.FileName;
                }
                else
                {
                    residentDomesticStaffBO.CNICFront = "NoUpdate";
                }
            }
            else
            {
                residentDomesticStaffBO.CNICFront = "NoUpdate";
            }
            HttpFileCollectionBase backfiles = Request.Files;
            if (backfiles.Count > 0)
            {
                HttpPostedFileBase file = backfiles[1];
                if (file.ContentLength > 0)
                {

                    string fname;
                    fname = file.FileName;
                    fname = Path.Combine(Server.MapPath("~/DomesticStaffPic/"), fname);
                    var baseUrl = string.Format("{0}://{1}{2}", Request.Url.Scheme, Request.Url.Authority, Url.Content("~"));
                    file.SaveAs(fname);
                    residentDomesticStaffBO.CNICBack = baseUrl + "DomesticStaffPic/" + file.FileName;
                }
                else
                {
                    residentDomesticStaffBO.CNICBack = "NoUpdate";
                }
            }
            else
            {
                residentDomesticStaffBO.CNICBack = "NoUpdate";
            }
            HttpFileCollectionBase Picturefiles = Request.Files;
            if (Picturefiles.Count > 0)
            {
                HttpPostedFileBase file = Picturefiles[2];
                if (file.ContentLength > 0)
                {
                    string fname;
                    fname = file.FileName;
                    fname = Path.Combine(Server.MapPath("~/DomesticStaffPic/"), fname);
                    var baseUrl = string.Format("{0}://{1}{2}", Request.Url.Scheme, Request.Url.Authority, Url.Content("~"));
                    file.SaveAs(fname);
                    residentDomesticStaffBO.Picture = baseUrl + "DomesticStaffPic/" + file.FileName;
                }
                else
                {
                    residentDomesticStaffBO.Picture = "NoUpdate";
                }
            }
            else
            {
                residentDomesticStaffBO.Picture = "NoUpdate";
            }
            HttpFileCollectionBase NOCfiles = Request.Files;
            if (NOCfiles.Count > 0)
            {
                HttpPostedFileBase file = NOCfiles[3];
                if (file.ContentLength > 0)
                {
                    string fname;
                    fname = file.FileName;
                    fname = Path.Combine(Server.MapPath("~/DomesticStaffPic/"), fname);
                    var baseUrl = string.Format("{0}://{1}{2}", Request.Url.Scheme, Request.Url.Authority, Url.Content("~"));
                    file.SaveAs(fname);
                    residentDomesticStaffBO.PoliceNOC = baseUrl + "DomesticStaffPic/" + file.FileName;
                }
                else
                {
                    residentDomesticStaffBO.PoliceNOC = "NoUpdate";
                }
            }
            else
            {
                residentDomesticStaffBO.PoliceNOC = "NoUpdate";
            }
            residentDomesticStaffBO.MobileNo = collection["MobileNo"];
            residentDomesticStaffBO.ResidentId = Convert.ToInt32(Session["ResidentId"]);
            residentDomesticStaffBO.ResidentNo = Session["ResidentNo"].ToString();
            residentDomesticStaffBO.FullName = collection["FullName"];
            residentDomesticStaffBO.FatherName = collection["FatherName"];
            residentDomesticStaffBO.DOB = Convert.ToDateTime(collection["DOB"]);
            residentDomesticStaffBO.CNIC = collection["CNIC"];
            residentDomesticStaffBO.Address = collection["Address"];
            residentDomesticStaffBO.BloodGroup = collection["BloodGroup"];
            residentDomesticStaffBO.AlternateContactNo = collection["AlternateContactNo"];
            residentDomesticStaffBO.EmployeementTypeId = Convert.ToInt32(collection["EmployeementTypeId"]);
            residentDomesticStaffBO.EmployeementType = collection["EmployeementType"];
            residentDomesticStaffBO.CreatedBy = Convert.ToInt32(Session["ResidentId"]);
            residentDomesticStaffBO.CreatedDate = System.DateTime.Now;
            residentDomesticStaffBO.NextOfKin = collection["NextOfKin"];
            residentDomesticStaffBO.Gender = collection["Gender"];
            residentDomesticStaffBO.InHousePartTime = collection["InHousePartTime"];
            if (collection["Status"] == null)
            {
                residentDomesticStaffBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                residentDomesticStaffBO.Status = 1;
            }
            ResidentDomesticStaffBL residentDomesticStaffBL = new ResidentDomesticStaffBL();
            DataTable dt = residentDomesticStaffBL.SaveResidentDomesticStaffFromClient(residentDomesticStaffBO);
            if (dt.Rows.Count > 0)
            {
                return RedirectToAction("MsgPage/2", "Resident");
            }
            else
            {
                return RedirectToAction("MsgPage/3", "Resident");
            }

        }
        [HttpGet]
        public ActionResult LoadResidentDomesticStaffByResident()
        {
            ResidentDomesticStaffBO residentDomesticStaffBO = new ResidentDomesticStaffBO();
            residentDomesticStaffBO.ResidentId = Convert.ToInt32(Session["ResidentId"]);
            ResidentDomesticStaffBL residentDomesticStaffBL = new ResidentDomesticStaffBL();
            return Json(residentDomesticStaffBL.LoadResidentDomesticStaffByResident(residentDomesticStaffBO), JsonRequestBehavior.AllowGet);
        }
        public ActionResult MsgPage(string id  )
        {
            if(id=="1")
            {
                ViewData["Msg"] = "Thanks, account activation mail is sent to your email address";
            }
            else if (id == "2")
            {
                ViewData["Msg"] = "Your request is forward please wait for approval";
            }
            else if (id == "3")
            {
                ViewData["Msg"] = "Error ! Please contact administrator";
            }
            return View();

        }
        public ActionResult DomesticStaff()
        {
            if (Session["ResidentId"] == null)
             {
                 return RedirectToAction("Login", "Home");
             }
            ResidentDomesticStaffBL residentDomesticStaffBL = new ResidentDomesticStaffBL();
            System.Data.DataSet dtResidentDomesticStaff = residentDomesticStaffBL.LoadResidentRegistrationLookup();
            ViewData["ResidentDomesticStaff"] = dtResidentDomesticStaff;
            return View();
        }
        public ActionResult MemberProfileUpdate()
        {
            ResidentRegisterBO objResidentRegisterBO = new ResidentRegisterBO();
            objResidentRegisterBO.Id = Convert.ToInt32(Session["ResidentId"]);
            ResidentRegisterBL residentRegisterBL = new ResidentRegisterBL();
            System.Data.DataSet dtResident = residentRegisterBL.LoadResidentRegistrationLookupFromClient(objResidentRegisterBO);
            ViewData["ResidentUpdateLookup"] = dtResident;
            return View();
        }
        [HttpPost]
        public ActionResult MemberProfileUpdate(FormCollection collection)
        {
            ResidentRegisterBO ResidentRegisterBO = new ResidentRegisterBO();
            ResidentRegisterBO.Id = Convert.ToInt32(collection["hdId"]);
            //ResidentRegisterBO.FirstName = collection["FirstName"];
            ResidentRegisterBO.MiddleName = collection["MiddleName"];
            ResidentRegisterBO.LastName = collection["LastName"];
            ResidentRegisterBO.Gender = collection["Gender"];
            ResidentRegisterBO.AboutMe = collection["AboutMe"];
            //ResidentRegisterBO.Password = collection["Password"];
            ResidentRegisterBO.BloodGroup = collection["BloodGroup"];
            ResidentRegisterBO.Address = collection["Address"];
            ResidentRegisterBO.LandLineNo = collection["LandLineNo"];
            if (collection["DateOfBirth"] == "")
            {
                ResidentRegisterBO.DateOfBirth = System.DateTime.Now;
            }
            else
            {
                ResidentRegisterBO.DateOfBirth = Convert.ToDateTime(collection["DateOfBirth"]);
            }
            ResidentRegisterBO.ProfessionId = Convert.ToInt32(collection["ProfessionId"]);
            ResidentRegisterBO.ProfessionName = collection["ProfessionName"];
            ResidentRegisterBO.InterestId = Convert.ToInt32(collection["InterestId"]);
            ResidentRegisterBO.InterestName = collection["InterestName"];
            if (collection["Status"] == null)
            {
                ResidentRegisterBO.Status = 3;
            }
            else if (collection["Status"].ToString() == "on")
            {
                ResidentRegisterBO.Status = 3;
            }

            ResidentRegisterBO.ModifiedBy = Convert.ToInt32(Session["ResidentId"]);
            ResidentRegisterBO.ModifiedDate = System.DateTime.Now;

            ResidentRegisterBL residentRegisterBL = new ResidentRegisterBL();
            residentRegisterBL.UpdateResidentRegisterClient(ResidentRegisterBO);
            return RedirectToAction("MemberProfileUpdate", "Resident");

        }
        // Secondary Resident Form
        public ActionResult AddSecondaryResident()
        {
            if (Session["ResidentId"] == null)
            {
                return RedirectToAction("Login", "Home");
            }
            ResidentRegisterBL residentRegisterBL = new ResidentRegisterBL();
            DataTable dtResident = residentRegisterBL.LoadSecondaryResidentRegistrationLookup();
            ViewData["SecondaryResident"] = dtResident;
            return View();
        }
        [HttpPost]
        public ActionResult SaveResSecForm(FormCollection collection)
        {
            ResSecFormBO resSecFormBO = new ResSecFormBO();
            HttpFileCollectionBase files = Request.Files;
            if (files.Count > 0)
            {
                HttpPostedFileBase file = files[0];
                if (file.ContentLength > 0)
                {
                string fname;
                fname = file.FileName;
                fname = Path.Combine(Server.MapPath("~/ResidentCnic/"), fname);
                var baseUrl = string.Format("{0}://{1}{2}", Request.Url.Scheme, Request.Url.Authority, Url.Content("~"));
                file.SaveAs(fname);
                resSecFormBO.CnicFront = baseUrl + "ResidentCnic/" + file.FileName;
                }
                else
                {
                    resSecFormBO.CnicFront = "NoUpdate";
                }
            }
            else
            {
                resSecFormBO.CnicFront = "NoUpdate";
            }
            resSecFormBO.MobileNo = collection["MobileNo"];
            resSecFormBO.ResidentId = Convert.ToInt32(Session["ResidentId"]);
            resSecFormBO.ResidentNo = Session["ResidentNo"].ToString();
            resSecFormBO.RelationId = Convert.ToInt32(collection["RelationId"]);
            resSecFormBO.RelationName = collection["RelationName"];
            resSecFormBO.CreatedBy = Convert.ToInt32(Session["ResidentId"]);
            resSecFormBO.CreatedDate = System.DateTime.Now;
            resSecFormBO.CreatedDate = System.DateTime.Now;
            HttpFileCollectionBase backfiles = Request.Files;
            if (backfiles.Count > 0)
            {
                HttpPostedFileBase file = backfiles[1];
                if (file.ContentLength > 0)
                {
                    string fname;
                fname = file.FileName;
                fname = Path.Combine(Server.MapPath("~/ResidentCnic/"), fname);
                var baseUrl = string.Format("{0}://{1}{2}", Request.Url.Scheme, Request.Url.Authority, Url.Content("~"));
                file.SaveAs(fname);
                resSecFormBO.CnicBack = baseUrl + "ResidentCnic/" + file.FileName;
                }
                else
                {
                    resSecFormBO.CnicBack = "NoUpdate";
                }
            }
            else
            {
                resSecFormBO.CnicBack = "NoUpdate";
            }
            ResSecFormBL resSecFormBL = new ResSecFormBL();
            DataTable dt = resSecFormBL.SaveResSecForm(resSecFormBO);
            if (dt.Rows.Count > 0)
            {
                return RedirectToAction("MsgPage/2", "Resident");
            }
            else
            {
                return RedirectToAction("MsgPage/3", "Resident");
            }
        }
        // Resdent Complaint Section
        public ActionResult SaveResidentComplaintRegister(FormCollection collection)
        {
            ResidentComplaintRegisterBO objResidentComplaintRegisterBO = new ResidentComplaintRegisterBO();

            objResidentComplaintRegisterBO.ComplaintDate =Convert.ToDateTime(collection["ComplaintDate"]);
            objResidentComplaintRegisterBO.ResidentId = Convert.ToInt32(Session["ResidentId"]);
            objResidentComplaintRegisterBO.ResidentNo = Session["ResidentNo"].ToString();
            objResidentComplaintRegisterBO.ComplaintTypeId = Convert.ToInt32(collection["ComplaintTypeId"]);
            objResidentComplaintRegisterBO.ComplaintTypeName = collection["ComplaintTypeName"];
            objResidentComplaintRegisterBO.DepartmentId = Convert.ToInt32(collection["DepartmentId"]);
            objResidentComplaintRegisterBO.DepartmentName = collection["DepartmentName"];
            objResidentComplaintRegisterBO.CategoryId = Convert.ToInt32(collection["CategoryId"]);
            objResidentComplaintRegisterBO.CategoryName = collection["CategoryName"];
            objResidentComplaintRegisterBO.NatureId = Convert.ToInt32(collection["NatureId"]);
            objResidentComplaintRegisterBO.NatureName = collection["NatureName"];
            objResidentComplaintRegisterBO.SubCategoryId = Convert.ToInt32(collection["SubCategoryId"]);
            objResidentComplaintRegisterBO.SubCategoryName = collection["SubCategoryName"];
            objResidentComplaintRegisterBO.CreatedBy = Convert.ToInt32(Session["ResidentId"]);
            objResidentComplaintRegisterBO.CreatedDate = System.DateTime.Now;
            objResidentComplaintRegisterBO.Description = collection["Description"].ToString();
            ResidentComplaintRegisterBL objResidentComplaintRegisterBL = new ResidentComplaintRegisterBL();
            DataTable dt = objResidentComplaintRegisterBL.SaveResidentComplaintRegister(objResidentComplaintRegisterBO);
            if (dt.Rows.Count > 0)
            {
                return RedirectToAction("MsgPage/2", "Resident");
            }
            else
            {
                return RedirectToAction("MsgPage/3", "Resident");
            }
        }

    }
}