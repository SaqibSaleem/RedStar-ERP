using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using DBConnect.Models.DL.DataAccess;
using System.Data.SqlClient;
using System.Data;
using ResidentbBO;
using Dapper;
namespace ResidentsBL
{
    public class ResidentRegisterBL
    {
        public SqlConnection con;
        //To Handle connection related activities      
        private void connection()
        {
            // string constr = ConfigurationManager.ConnectionStrings["SqlConn"].ToString();
            con = new SqlConnection(@"server=" + Common.strLocalDBHost + ";database=" + Common.strLocalDBName + ";uid=" + Common.strLocalDBUser + ";pwd=" + Common.strLocalDBPassword);
            // con = new SqlConnection(constr);

        }
        public List<ResidentRegisterBO> LoadResidentRegister()
        {
            try
            {
                connection();
                con.Open();
                //DataTable dt=       co( "usp_hr_load_Zone");
                IList<ResidentRegisterBO> EmpList = SqlMapper.Query<ResidentRegisterBO>(
                                  con, "usp_resident_register_load").ToList();
                con.Close();
                return EmpList.ToList();
            }
            catch (Exception)
            {
                con.Close();
                throw;
            }
            /*
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_resident_register_load";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<ResidentRegisterBO> lst = new List<ResidentRegisterBO>();

            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ResidentRegisterBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        ResidentId = Convert.ToInt32(dr["ResidentId"].ToString()),
                        ResidentNo = dr["ResidentNo"].ToString(),
                        ResidentTypeId = Convert.ToInt32(dr["ResidentTypeId"].ToString()),
                        ResidentTypeName = dr["ResidentTypeName"].ToString(),
                        FirstName = dr["FirstName"].ToString(),
                        MiddleName = dr["MiddleName"].ToString(),
                        LastName = dr["LastName"].ToString(),
                        Gender = dr["Gender"].ToString(),
                        DateOfBirth = Convert.ToDateTime(dr["DateOfBirth"].ToString()),
                        ProfilePicture = dr["ProfilePicture"].ToString(),
                        AboutMe = dr["AboutMe"].ToString(),
                        EmailAddress = dr["EmailAddress"].ToString(),
                        Password = dr["Password"].ToString(),
                        Address = dr["Address"].ToString(),
                        LandLineNo = dr["LandLineNo"].ToString(),
                        MobileNo = dr["MobileNo"].ToString(),
                        CNICNo = dr["CNICNo"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        ProfessionId = Convert.ToInt32(dr["ProfessionId"].ToString()),
                        ProfessionName = dr["ProfessionName"].ToString(),
                        InterestId = Convert.ToInt32(dr["InterestId"].ToString()),
                        InterestName = dr["InterestName"].ToString(),
                        ResidentPropertyBlock = dr["ResidentPropertyBlock"].ToString(),
                    });
                }

            }
            return lst;*/
        }
        public int SaveResidentRegister(ResidentRegisterBO objResidentRegisterBO,DataTable dtResidentVehicle,DataTable dtResidentDomesticStaff)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_resident_register_insert";

            sqlCmd.Parameters.AddWithValue("@ResidentId", objResidentRegisterBO.ResidentId);
            sqlCmd.Parameters.AddWithValue("@ResidentNo", objResidentRegisterBO.ResidentNo);
            sqlCmd.Parameters.AddWithValue("@ResidentTypeId", objResidentRegisterBO.ResidentTypeId);
            sqlCmd.Parameters.AddWithValue("@ResidentTypeName", objResidentRegisterBO.ResidentTypeName);
            sqlCmd.Parameters.AddWithValue("@FirstName", objResidentRegisterBO.FirstName);
            sqlCmd.Parameters.AddWithValue("@MiddleName", objResidentRegisterBO.MiddleName);
            sqlCmd.Parameters.AddWithValue("@LastName", objResidentRegisterBO.LastName);
            sqlCmd.Parameters.AddWithValue("@Gender", objResidentRegisterBO.Gender);
            sqlCmd.Parameters.AddWithValue("@AboutMe", objResidentRegisterBO.AboutMe);
            sqlCmd.Parameters.AddWithValue("@Address", objResidentRegisterBO.Address);
            sqlCmd.Parameters.AddWithValue("@EmailAddress", objResidentRegisterBO.EmailAddress);
            sqlCmd.Parameters.AddWithValue("@Password", objResidentRegisterBO.Password);
            sqlCmd.Parameters.AddWithValue("@LandLineNo", objResidentRegisterBO.LandLineNo);
            sqlCmd.Parameters.AddWithValue("@MobileNo", objResidentRegisterBO.MobileNo);
            sqlCmd.Parameters.AddWithValue("@ProfilePicture", objResidentRegisterBO.ProfilePicture);
            sqlCmd.Parameters.AddWithValue("@ProfessionId", objResidentRegisterBO.ProfessionId);
            sqlCmd.Parameters.AddWithValue("@ProfessionName", objResidentRegisterBO.ProfessionName);
            sqlCmd.Parameters.AddWithValue("@InterestId", objResidentRegisterBO.InterestId);
            sqlCmd.Parameters.AddWithValue("@InterestName", objResidentRegisterBO.InterestName);
            sqlCmd.Parameters.AddWithValue("@CNICNo", objResidentRegisterBO.CNICNo);
            sqlCmd.Parameters.AddWithValue("@Status", objResidentRegisterBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", objResidentRegisterBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", objResidentRegisterBO.CreatedBy);

            sqlCmd.Parameters.AddWithValue("@TotalNumberOfResident", objResidentRegisterBO.TotalNumberOfResident);
            sqlCmd.Parameters.AddWithValue("@TanentAgreement", objResidentRegisterBO.TanentAgreement);
            sqlCmd.Parameters.AddWithValue("@BlockNo", objResidentRegisterBO.BlockNo);
            sqlCmd.Parameters.AddWithValue("@ResidentPropertyTypeName", objResidentRegisterBO.ResidentPropertyTypeName);
            sqlCmd.Parameters.AddWithValue("@IsOwner", objResidentRegisterBO.IsOwner);
            sqlCmd.Parameters.AddWithValue("@type_resident_vehicle", dtResidentVehicle);
            sqlCmd.Parameters.AddWithValue("@type_resident_domestic_staff", dtResidentDomesticStaff);

            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<ResidentRegisterBO> lst = new List<ResidentRegisterBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {
                int Id = Convert.ToInt32(dt.Rows[0][0].ToString());
                if (Id > 0)
                {
                    return 1;
                }
                else
                {
                    return Id;
                }
            }
            return 0;
        }
        public List<ResidentRegisterBO> UpdateResidentRegister(ResidentRegisterBO objResidentRegisterBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_resident_register_update";
            sqlCmd.Parameters.AddWithValue("@Id", objResidentRegisterBO.Id);
            sqlCmd.Parameters.AddWithValue("@ResidentId", objResidentRegisterBO.ResidentId);
            sqlCmd.Parameters.AddWithValue("@ResidentNo", objResidentRegisterBO.ResidentNo);
            sqlCmd.Parameters.AddWithValue("@ResidentTypeId", objResidentRegisterBO.ResidentTypeId);
            sqlCmd.Parameters.AddWithValue("@ResidentTypeName", objResidentRegisterBO.ResidentTypeName);
            sqlCmd.Parameters.AddWithValue("@FirstName", objResidentRegisterBO.FirstName);
            sqlCmd.Parameters.AddWithValue("@MiddleName", objResidentRegisterBO.MiddleName);
            sqlCmd.Parameters.AddWithValue("@LastName", objResidentRegisterBO.LastName);
            sqlCmd.Parameters.AddWithValue("@Gender", objResidentRegisterBO.Gender);
            sqlCmd.Parameters.AddWithValue("@DateOfBirth", objResidentRegisterBO.DateOfBirth);
            sqlCmd.Parameters.AddWithValue("@AboutMe", objResidentRegisterBO.AboutMe);
            sqlCmd.Parameters.AddWithValue("@Address", objResidentRegisterBO.Address);
            sqlCmd.Parameters.AddWithValue("@EmailAddress", objResidentRegisterBO.EmailAddress);
            sqlCmd.Parameters.AddWithValue("@Password", objResidentRegisterBO.Password);
            sqlCmd.Parameters.AddWithValue("@LandLineNo", objResidentRegisterBO.LandLineNo);
            sqlCmd.Parameters.AddWithValue("@MobileNo", objResidentRegisterBO.MobileNo);
            sqlCmd.Parameters.AddWithValue("@ProfilePicture", objResidentRegisterBO.ProfilePicture);
            sqlCmd.Parameters.AddWithValue("@ProfessionId", objResidentRegisterBO.ProfessionId);
            sqlCmd.Parameters.AddWithValue("@ProfessionName", objResidentRegisterBO.ProfessionName);
            sqlCmd.Parameters.AddWithValue("@InterestId", objResidentRegisterBO.InterestId);
            sqlCmd.Parameters.AddWithValue("@InterestName", objResidentRegisterBO.InterestName);
            sqlCmd.Parameters.AddWithValue("@CNICNo", objResidentRegisterBO.CNICNo);
            sqlCmd.Parameters.AddWithValue("@Status", objResidentRegisterBO.Status);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", objResidentRegisterBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", objResidentRegisterBO.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<ResidentRegisterBO> lst = new List<ResidentRegisterBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ResidentRegisterBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        ResidentId = Convert.ToInt32(dr["ResidentId"].ToString()),
                        ResidentNo = dr["ResidentNo"].ToString(),
                        ResidentTypeId = Convert.ToInt32(dr["ResidentTypeId"].ToString()),
                        ResidentTypeName = dr["ResidentTypeName"].ToString(),
                        FirstName = dr["FirstName"].ToString(),
                        MiddleName = dr["MiddleName"].ToString(),
                        LastName = dr["LastName"].ToString(),
                        Gender = dr["Gender"].ToString(),
                        DateOfBirth = Convert.ToDateTime(dr["DateOfBirth"].ToString()),
                        ProfilePicture = dr["ProfilePicture"].ToString(),
                        AboutMe = dr["AboutMe"].ToString(),
                        EmailAddress = dr["EmailAddress"].ToString(),
                        Password = dr["Password"].ToString(),
                        Address = dr["Address"].ToString(),
                        LandLineNo = dr["LandLineNo"].ToString(),
                        MobileNo = dr["MobileNo"].ToString(),
                        CNICNo = dr["CNICNo"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        ProfessionId = Convert.ToInt32(dr["ProfessionId"].ToString()),
                        ProfessionName = dr["ProfessionName"].ToString(),
                        InterestId = Convert.ToInt32(dr["InterestId"].ToString()),
                        InterestName = dr["InterestName"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<ResidentRegisterBO> DeleteResidentRegister(ResidentRegisterBO objResidentRegisterBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_resident_register_delete";
            sqlCmd.Parameters.AddWithValue("@Id", objResidentRegisterBO.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<ResidentRegisterBO> lst = new List<ResidentRegisterBO>();

            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ResidentRegisterBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                    });
                }

            }
            return lst;
        }
        public List<ResidentRegisterBO> LoadResidentRegisterById(ResidentRegisterBO objResidentRegisterBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_resident_register_load_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", objResidentRegisterBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<ResidentRegisterBO> lst = new List<ResidentRegisterBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ResidentRegisterBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        ResidentId = Convert.ToInt32(dr["ResidentId"].ToString()),
                        ResidentNo = dr["ResidentNo"].ToString(),
                        ResidentTypeId = Convert.ToInt32(dr["ResidentTypeId"].ToString()),
                        ResidentTypeName = dr["ResidentTypeName"].ToString(),
                        FirstName = dr["FirstName"].ToString(),
                        MiddleName = dr["MiddleName"].ToString(),
                        LastName = dr["LastName"].ToString(),
                        Gender = dr["Gender"].ToString(),
                        DateOfBirth = Convert.ToDateTime(dr["DateOfBirth"].ToString()),
                        ProfilePicture = dr["ProfilePicture"].ToString(),
                        AboutMe = dr["AboutMe"].ToString(),
                        EmailAddress = dr["EmailAddress"].ToString(),
                        Password = dr["Password"].ToString(),
                        Address = dr["Address"].ToString(),
                        LandLineNo = dr["LandLineNo"].ToString(),
                        MobileNo = dr["MobileNo"].ToString(),
                        CNICNo = dr["CNICNo"].ToString(),
                        Status = Convert.ToInt32(dr["Status"].ToString()),
                        ProfessionId = Convert.ToInt32(dr["ProfessionId"].ToString()),
                        ProfessionName = dr["ProfessionName"].ToString(),
                        InterestId = Convert.ToInt32(dr["InterestId"].ToString()),
                        InterestName = dr["InterestName"].ToString(),
                    });
                }

            }
            return lst;
        }
        public DataTable ResidentRegisterDTOTP(ResidentRegisterBO pObjResidentRegisterBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_load_resident_otp_by_mobileno";
            sqlCmd.Parameters.AddWithValue("@MobileNumber", pObjResidentRegisterBO.MobileNo);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            return dt;
            
        }

        public List<ResidentRegisterBO> ResidentRegisterOTP(ResidentRegisterBO pObjResidentRegisterBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_load_resident_otp_by_mobileno";
            sqlCmd.Parameters.AddWithValue("@MobileNumber", pObjResidentRegisterBO.MobileNo);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<ResidentRegisterBO> lst = new List<ResidentRegisterBO>();
            if (dt.Rows.Count > 0)
            {
                lst.Add(new ResidentRegisterBO
                {
                    Id = Convert.ToInt32(dt.Rows[0]["Id"].ToString()),
                    OTP = Convert.ToInt32(dt.Rows[0]["ResOTP"].ToString()),
                    EmailAddress = dt.Rows[0]["EmailAddress"].ToString(),
                    FirstName= dt.Rows[0]["FirstName"].ToString(),
                    LastName = dt.Rows[0]["LastName"].ToString(),
                });
                //return Convert.ToInt32(dt.Rows[0]["ResOTP"].ToString());
            }
            else
            {
                lst.Add(new ResidentRegisterBO
                {
                    Id = 0,
                    OTP = 0,
                });
            }
            return lst;
        }
        public DataTable ResidentLogin(ResidentRegisterBO objresidentRegisterBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_resident_register_login";
            sqlCmd.Parameters.AddWithValue("@MobileNo", objresidentRegisterBO.MobileNo);
            sqlCmd.Parameters.AddWithValue("@Password", objresidentRegisterBO.Password);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            return dt;
        }
        public List<ResidentRegisterBO> UpdateResidentRegisterPasswordClient(ResidentRegisterBO objResidentRegisterBO)

        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_resident_register_password_client_update";
            sqlCmd.Parameters.AddWithValue("@Id", objResidentRegisterBO.Id);
            sqlCmd.Parameters.AddWithValue("@Status", objResidentRegisterBO.Status);
            sqlCmd.Parameters.AddWithValue("@Password", objResidentRegisterBO.Password);
         
            
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", objResidentRegisterBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", objResidentRegisterBO.ModifiedDate);
           
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<ResidentRegisterBO> lst = new List<ResidentRegisterBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ResidentRegisterBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        //FirstName = dr["FirstName"].ToString(),
                        //MiddleName = dr["MiddleName"].ToString(),
                        //LastName = dr["LastName"].ToString(),
                        //Gender = dr["Gender"].ToString(),
                        //DateOfBirth = Convert.ToDateTime(dr["DateOfBirth"].ToString()),
                        //AboutMe = dr["AboutMe"].ToString(),
                        //Password = dr["Password"].ToString(),
                        //Address = dr["Address"].ToString(),
                        //LandLineNo = dr["LandLineNo"].ToString(),
                        //sStatus = dr["Status"].ToString(),
                        ////ProfessionId = Convert.ToInt32(dr["ProfessionId"].ToString()),
                        //ProfessionName = dr["ProfessionName"].ToString(),
                        ////InterestId = Convert.ToInt32(dr["InterestId"].ToString()),
                        //InterestName = dr["InterestName"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<ResidentRegisterBO> UpdateResidentRegisterClient(ResidentRegisterBO objResidentRegisterBO)

        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_resident_register_client_update";
            sqlCmd.Parameters.AddWithValue("@Id", objResidentRegisterBO.Id);
            //sqlCmd.Parameters.AddWithValue("@FirstName", objResidentRegisterBO.FirstName);
            sqlCmd.Parameters.AddWithValue("@MiddleName", objResidentRegisterBO.MiddleName);
            sqlCmd.Parameters.AddWithValue("@LastName", objResidentRegisterBO.LastName);
            sqlCmd.Parameters.AddWithValue("@Gender", objResidentRegisterBO.Gender);
            sqlCmd.Parameters.AddWithValue("@DateOfBirth", objResidentRegisterBO.DateOfBirth);
            sqlCmd.Parameters.AddWithValue("@AboutMe", objResidentRegisterBO.AboutMe);
            sqlCmd.Parameters.AddWithValue("@Address", objResidentRegisterBO.Address);
            //sqlCmd.Parameters.AddWithValue("@Password", objResidentRegisterBO.Password);
            sqlCmd.Parameters.AddWithValue("@LandLineNo", objResidentRegisterBO.LandLineNo);
            sqlCmd.Parameters.AddWithValue("@ProfessionId", objResidentRegisterBO.ProfessionId);
            sqlCmd.Parameters.AddWithValue("@ProfessionName", objResidentRegisterBO.ProfessionName);
            sqlCmd.Parameters.AddWithValue("@InterestId", objResidentRegisterBO.InterestId);
            sqlCmd.Parameters.AddWithValue("@InterestName", objResidentRegisterBO.InterestName);
            sqlCmd.Parameters.AddWithValue("@Status", objResidentRegisterBO.Status);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", objResidentRegisterBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", objResidentRegisterBO.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@BloodGroup", objResidentRegisterBO.BloodGroup);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<ResidentRegisterBO> lst = new List<ResidentRegisterBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ResidentRegisterBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        //FirstName = dr["FirstName"].ToString(),
                        //MiddleName = dr["MiddleName"].ToString(),
                        //LastName = dr["LastName"].ToString(),
                        //Gender = dr["Gender"].ToString(),
                        //DateOfBirth = Convert.ToDateTime(dr["DateOfBirth"].ToString()),
                        //AboutMe = dr["AboutMe"].ToString(),
                        //Password = dr["Password"].ToString(),
                        //Address = dr["Address"].ToString(),
                        //LandLineNo = dr["LandLineNo"].ToString(),
                        //sStatus = dr["Status"].ToString(),
                        ////ProfessionId = Convert.ToInt32(dr["ProfessionId"].ToString()),
                        //ProfessionName = dr["ProfessionName"].ToString(),
                        ////InterestId = Convert.ToInt32(dr["InterestId"].ToString()),
                        //InterestName = dr["InterestName"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<ResidentRegisterBO> UpdateResidentRegisterProfileClient(ResidentRegisterBO objResidentRegisterBO)
            {
                SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
                DBHandler objDBHandler = new DBHandler();
                DataTable dt = new DataTable();
                SqlCommand sqlCmd = new SqlCommand();
                sqlCmd.CommandText = "usp_resident_register_Member_update_client";
                sqlCmd.Parameters.AddWithValue("@Id", objResidentRegisterBO.Id);
                //// sqlCmd.Parameters.AddWithValue("@FirstName", objResidentRegisterBO.FirstName);
                sqlCmd.Parameters.AddWithValue("@MiddleName", objResidentRegisterBO.MiddleName);
                sqlCmd.Parameters.AddWithValue("@LastName", objResidentRegisterBO.LastName);
                sqlCmd.Parameters.AddWithValue("@Gender", objResidentRegisterBO.Gender);
                sqlCmd.Parameters.AddWithValue("@DateOfBirth", objResidentRegisterBO.DateOfBirth);
                sqlCmd.Parameters.AddWithValue("@AboutMe", objResidentRegisterBO.AboutMe);
                sqlCmd.Parameters.AddWithValue("@Address", objResidentRegisterBO.Address);
                //sqlCmd.Parameters.AddWithValue("@Password", objResidentRegisterBO.Password);
                sqlCmd.Parameters.AddWithValue("@LandLineNo", objResidentRegisterBO.LandLineNo);
                sqlCmd.Parameters.AddWithValue("@ProfessionId", objResidentRegisterBO.ProfessionId);
                sqlCmd.Parameters.AddWithValue("@ProfessionName", objResidentRegisterBO.ProfessionName);
                sqlCmd.Parameters.AddWithValue("@InterestId", objResidentRegisterBO.InterestId);
                sqlCmd.Parameters.AddWithValue("@InterestName", objResidentRegisterBO.InterestName);
                sqlCmd.Parameters.AddWithValue("@Status", objResidentRegisterBO.Status);
                sqlCmd.Parameters.AddWithValue("@ModifiedBy", objResidentRegisterBO.ModifiedBy);
                sqlCmd.Parameters.AddWithValue("@ModifiedDate", objResidentRegisterBO.ModifiedDate);
                sqlCmd.Parameters.AddWithValue("@BloodGroup", objResidentRegisterBO.BloodGroup);
                sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
                dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
                List<ResidentRegisterBO> lst = new List<ResidentRegisterBO>();
                objMSSQLDBHandler.Close();
                if (dt.Rows.Count > 0)
                {

                    foreach (DataRow dr in dt.Rows)
                    {
                        lst.Add(new ResidentRegisterBO
                        {
                            Id = Convert.ToInt32(dr["Id"].ToString()),
                            //FirstName = dr["FirstName"].ToString(),
                            //MiddleName = dr["MiddleName"].ToString(),
                            //LastName = dr["LastName"].ToString(),
                            //Gender = dr["Gender"].ToString(),
                            //DateOfBirth = Convert.ToDateTime(dr["DateOfBirth"].ToString()),
                            //AboutMe = dr["AboutMe"].ToString(),
                            //Password = dr["Password"].ToString(),
                            //Address = dr["Address"].ToString(),
                            //LandLineNo = dr["LandLineNo"].ToString(),
                            //sStatus = dr["Status"].ToString(),
                            ////ProfessionId = Convert.ToInt32(dr["ProfessionId"].ToString()),
                            //ProfessionName = dr["ProfessionName"].ToString(),
                            ////InterestId = Convert.ToInt32(dr["InterestId"].ToString()),
                            //InterestName = dr["InterestName"].ToString(),
                        });
                    }

                }
                return lst;
            }
        public DataSet LoadResidentRegistrationLookup(ResidentRegisterBO objResidentRegisterBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataSet ds = new DataSet();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_resident_register_lookup_load";
            sqlCmd.Parameters.AddWithValue("@Id", objResidentRegisterBO.Id);
            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);

            objMSSQLDBHandler.Close();
            return ds;
        }
        public DataSet LoadResidentRegistrationLookupFromClient(ResidentRegisterBO objResidentRegisterBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataSet ds = new DataSet();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_resident_register_lookup_Update_FromClient";
            sqlCmd.Parameters.AddWithValue("@Id", objResidentRegisterBO.Id);
            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);

            objMSSQLDBHandler.Close();
            return ds;
        }
        public DataTable UpdateResidentRndNo(ResidentRegisterBO objresidentRegisterBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_resident_Update_Rnd_No";
            sqlCmd.Parameters.AddWithValue("@Id", objresidentRegisterBO.Id);
            sqlCmd.Parameters.AddWithValue("@Status", objresidentRegisterBO.Status);
            sqlCmd.Parameters.AddWithValue("@RndNo", objresidentRegisterBO.RndNo);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", objresidentRegisterBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", objresidentRegisterBO.ModifiedDate);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            return dt;
        }
        public DataTable ActivateResidentAccount(ResidentRegisterBO objresidentRegisterBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_resident_Update_Resident_Account";
            
            sqlCmd.Parameters.AddWithValue("@Status", objresidentRegisterBO.Status);
            sqlCmd.Parameters.AddWithValue("@RndNo", objresidentRegisterBO.RndNo);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", objresidentRegisterBO.ModifiedDate);

            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            return dt;
        }
        public DataSet LoadResidentDashboardLookup(ResidentRegisterBO objResidentRegisterBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataSet ds = new DataSet();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_resident_register_dashboard_lookup";
            sqlCmd.Parameters.AddWithValue("@Id", objResidentRegisterBO.Id);
            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);

            objMSSQLDBHandler.Close();
            return ds;
        }

        public List<ResidentRegisterBO> CheckResidentEmailCNICMobileNo(ResidentRegisterBO pObjResidentBO, string sFieldValue)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_resident_register_check_email_cnic_mobile";
            sqlCmd.Parameters.AddWithValue("@FieldName", sFieldValue);
            sqlCmd.Parameters.AddWithValue("@Status", pObjResidentBO.Status);

            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<ResidentRegisterBO> lst = new List<ResidentRegisterBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ResidentRegisterBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                    });
                }

            }
            else
            {
                lst.Add(new ResidentRegisterBO
                {
                    Id = 0,

                });
            }
            return lst;
        }
        public DataSet UpdateResidentRegistrationLookup(ResidentRegisterBO objResidentRegisterBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataSet ds = new DataSet();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_resident_register_lookup_Update";
            sqlCmd.Parameters.AddWithValue("@Id", objResidentRegisterBO.Id);
            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);

            objMSSQLDBHandler.Close();
            return ds;
        }

        public int UpdateResidentRegister(ResidentRegisterBO objResidentRegisterBO, DataTable dtResidentVehicle, DataTable dtResidentDomesticStaff)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_resident_register_Update";
            sqlCmd.Parameters.AddWithValue("@Id", objResidentRegisterBO.Id);
            sqlCmd.Parameters.AddWithValue("@ResidentId", objResidentRegisterBO.ResidentId);
            sqlCmd.Parameters.AddWithValue("@ResidentNo", objResidentRegisterBO.ResidentNo);
            sqlCmd.Parameters.AddWithValue("@ResidentTypeId", objResidentRegisterBO.ResidentTypeId);
            sqlCmd.Parameters.AddWithValue("@ResidentTypeName", objResidentRegisterBO.ResidentTypeName);
            sqlCmd.Parameters.AddWithValue("@FirstName", objResidentRegisterBO.FirstName);
            sqlCmd.Parameters.AddWithValue("@MiddleName", objResidentRegisterBO.MiddleName);
            sqlCmd.Parameters.AddWithValue("@LastName", objResidentRegisterBO.LastName);
            sqlCmd.Parameters.AddWithValue("@Gender", objResidentRegisterBO.Gender);
            sqlCmd.Parameters.AddWithValue("@AboutMe", objResidentRegisterBO.AboutMe);
            sqlCmd.Parameters.AddWithValue("@Address", objResidentRegisterBO.Address);
            sqlCmd.Parameters.AddWithValue("@EmailAddress", objResidentRegisterBO.EmailAddress);
            sqlCmd.Parameters.AddWithValue("@Password", objResidentRegisterBO.Password);
            sqlCmd.Parameters.AddWithValue("@LandLineNo", objResidentRegisterBO.LandLineNo);
            sqlCmd.Parameters.AddWithValue("@MobileNo", objResidentRegisterBO.MobileNo);
            sqlCmd.Parameters.AddWithValue("@ProfilePicture", objResidentRegisterBO.ProfilePicture);
            sqlCmd.Parameters.AddWithValue("@ProfessionId", objResidentRegisterBO.ProfessionId);
            sqlCmd.Parameters.AddWithValue("@ProfessionName", objResidentRegisterBO.ProfessionName);
            sqlCmd.Parameters.AddWithValue("@InterestId", objResidentRegisterBO.InterestId);
            sqlCmd.Parameters.AddWithValue("@InterestName", objResidentRegisterBO.InterestName);
            sqlCmd.Parameters.AddWithValue("@CNICNo", objResidentRegisterBO.CNICNo);
            sqlCmd.Parameters.AddWithValue("@Status", objResidentRegisterBO.Status);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", objResidentRegisterBO.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", objResidentRegisterBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            sqlCmd.Parameters.AddWithValue("@TotalNumberOfResident", objResidentRegisterBO.TotalNumberOfResident);
            sqlCmd.Parameters.AddWithValue("@TanentAgreement", objResidentRegisterBO.TanentAgreement);

            sqlCmd.Parameters.AddWithValue("@type_resident_vehicle_update", dtResidentVehicle);
            sqlCmd.Parameters.AddWithValue("@type_resident_staff_update", dtResidentDomesticStaff);

            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<ResidentRegisterBO> lst = new List<ResidentRegisterBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {
                int Id = Convert.ToInt32(dt.Rows[0][0].ToString());
                if (Id > 0)
                {
                    return 1;
                }
                else
                {
                    return Id;
                }
            }
            return 0;
        }
        //public DataSet LoadSecondaryResidentRegistrationLookup()
        //{
        //    SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
        //    DBHandler objDBHandler = new DBHandler();
        //    DataSet ds = new DataSet();
        //    SqlCommand sqlCmd = new SqlCommand();
        //    sqlCmd.CommandText = "usp_resident_secondary_register_lookup";
        //    ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);

        //    objMSSQLDBHandler.Close();
        //    return ds;
        //}
        public DataTable LoadSecondaryResidentRegistrationLookup()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_resident_secondary_register_lookup";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            return dt;
        }
    }
}