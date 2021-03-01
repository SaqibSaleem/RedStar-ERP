using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.SqlClient;
using System.Data;
using ResidentbBO;
using DBConnect.Models.DL.DataAccess;
using Dapper;
namespace ResidentsBL
{
    public class ResidentVehicleInfoBL
    {
        public SqlConnection con;
        //To Handle connection related activities      
        private void connection()
        {
            // string constr = ConfigurationManager.ConnectionStrings["SqlConn"].ToString();
            con = new SqlConnection(@"server=" + Common.strLocalDBHost + ";database=" + Common.strLocalDBName + ";uid=" + Common.strLocalDBUser + ";pwd=" + Common.strLocalDBPassword);
            // con = new SqlConnection(constr);

        }
        public List<ResidentVehicleInfoBO> LoadResidentVehicleInfo()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_resident_vehicle_info_load";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<ResidentVehicleInfoBO> lst = new List<ResidentVehicleInfoBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ResidentVehicleInfoBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        VehcileTypeId = Convert.ToInt32(dr["VehcileTypeId"].ToString()),
                        VehicleTypeName = dr["VehicleTypeName"].ToString(),
                        Brand = dr["Brand"].ToString(),
                        Model = dr["Model"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        Color = dr["Color"].ToString(),
                        ManufactureYear = Convert.ToDateTime(dr["ManufactureYear"].ToString()),
                        VehicleNumber = dr["VehicleNumber"].ToString(),
                        ValidTill = Convert.ToDateTime(dr["ValidTill"].ToString()),
                        DriverNo = Convert.ToInt32(dr["DriverNo"].ToString()),
                        ResidentId = Convert.ToInt32(dr["ResidentId"].ToString()),
                        //ResidentNo = dr["ResidentNo"].ToString(),
                    });
                }

            }
            return lst;
        }
        public DataTable SaveResidentVehicleInfo(ResidentVehicleInfoBO objResidentVehicleInfoBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_resident_vehicle_info_insert";

            sqlCmd.Parameters.AddWithValue("@VehcileTypeId", objResidentVehicleInfoBO.VehcileTypeId);
            sqlCmd.Parameters.AddWithValue("@VehicleTypeName", objResidentVehicleInfoBO.VehicleTypeName);
            sqlCmd.Parameters.AddWithValue("@Brand", objResidentVehicleInfoBO.Brand);
            sqlCmd.Parameters.AddWithValue("@VehicleDocument", objResidentVehicleInfoBO.Picture);
            sqlCmd.Parameters.AddWithValue("@Model", objResidentVehicleInfoBO.Model);
            sqlCmd.Parameters.AddWithValue("@Color", objResidentVehicleInfoBO.Color);
            sqlCmd.Parameters.AddWithValue("@ManufactureYear", objResidentVehicleInfoBO.ManufactureYear);
            sqlCmd.Parameters.AddWithValue("@VehichleNo", objResidentVehicleInfoBO.VehicleNumber);
            sqlCmd.Parameters.AddWithValue("@ValidTill", objResidentVehicleInfoBO.ValidTill);
            sqlCmd.Parameters.AddWithValue("@DriverNo", objResidentVehicleInfoBO.DriverNo);
            sqlCmd.Parameters.AddWithValue("@Status", objResidentVehicleInfoBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", objResidentVehicleInfoBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", objResidentVehicleInfoBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@ResidentId", objResidentVehicleInfoBO.ResidentId);
            //sqlCmd.Parameters.AddWithValue("@ResidentNo", objResidentVehicleInfoBO.ResidentNo);

            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<ResidentVehicleInfoBO> lst = new List<ResidentVehicleInfoBO>();
            objMSSQLDBHandler.Close();

            return dt;
        }
        public List<ResidentVehicleInfoBO> UpdateResidentVehicleInfo(ResidentVehicleInfoBO objResidentVehicleInfoBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_resident_vehicle_info_Update";
            sqlCmd.Parameters.AddWithValue("@Id", objResidentVehicleInfoBO.Id);
            sqlCmd.Parameters.AddWithValue("@VehcileTypeId", objResidentVehicleInfoBO.VehcileTypeId);
            sqlCmd.Parameters.AddWithValue("@VehicleTypeName", objResidentVehicleInfoBO.VehicleTypeName);
            sqlCmd.Parameters.AddWithValue("@Brand", objResidentVehicleInfoBO.Brand);
            sqlCmd.Parameters.AddWithValue("@VehicleDocument", objResidentVehicleInfoBO.Picture);
            sqlCmd.Parameters.AddWithValue("@Model", objResidentVehicleInfoBO.Model);
            sqlCmd.Parameters.AddWithValue("@Color", objResidentVehicleInfoBO.Color);
            sqlCmd.Parameters.AddWithValue("@ManufactureYear", objResidentVehicleInfoBO.ManufactureYear);
            sqlCmd.Parameters.AddWithValue("@VehicleNumber", objResidentVehicleInfoBO.VehicleNumber);
            sqlCmd.Parameters.AddWithValue("@ValidTill", objResidentVehicleInfoBO.ValidTill);
            sqlCmd.Parameters.AddWithValue("@DriverNo", objResidentVehicleInfoBO.DriverNo);
            sqlCmd.Parameters.AddWithValue("@Status", objResidentVehicleInfoBO.Status);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", objResidentVehicleInfoBO.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", objResidentVehicleInfoBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ResidentId", objResidentVehicleInfoBO.ResidentId);
            //sqlCmd.Parameters.AddWithValue("@ResidentNo", objResidentVehicleInfoBO.ResidentNo);

            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<ResidentVehicleInfoBO> lst = new List<ResidentVehicleInfoBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ResidentVehicleInfoBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        VehcileTypeId = Convert.ToInt32(dr["VehcileTypeId"].ToString()),
                        VehicleTypeName = dr["VehicleTypeName"].ToString(),
                        Brand = dr["Brand"].ToString(),
                        Model = dr["Model"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        Color = dr["Color"].ToString(),
                        ManufactureYear = Convert.ToDateTime(dr["ManufactureYear"].ToString()),
                        VehicleNumber = dr["VehicleNumber"].ToString(),
                        ValidTill = Convert.ToDateTime(dr["ValidTill"].ToString()),
                        DriverNo = Convert.ToInt32(dr["DriverNo"].ToString()),
                        //ResidentId = Convert.ToInt32(dr["ResidentId"].ToString()),
                        //ResidentNo = dr["ResidentNo"].ToString(),

                    });
                }

            }
            return lst;
        }
        public List<ResidentVehicleInfoBO> DeleteResidentVehicleInfo(ResidentVehicleInfoBO objResidentVehicleInfoBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_resident_vehicle_info_delete";
            sqlCmd.Parameters.AddWithValue("@Id", objResidentVehicleInfoBO.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<ResidentVehicleInfoBO> lst = new List<ResidentVehicleInfoBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ResidentVehicleInfoBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<ResidentVehicleInfoBO> LoadResidentVehicleInfoById(ResidentVehicleInfoBO objResidentVehicleInfoBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_resident_vehicle_info_load_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", objResidentVehicleInfoBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<ResidentVehicleInfoBO> lst = new List<ResidentVehicleInfoBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ResidentVehicleInfoBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        VehcileTypeId = Convert.ToInt32(dr["VehcileTypeId"].ToString()),
                        VehicleTypeName = dr["VehicleTypeName"].ToString(),
                        Brand = dr["Brand"].ToString(),
                        Model = dr["Model"].ToString(),
                        Status = Convert.ToInt32(dr["Status"].ToString()),
                        Color = dr["Color"].ToString(),
                        ManufactureYear = Convert.ToDateTime(dr["ManufactureYear"].ToString()),
                        VehicleNumber = dr["VehicleNumber"].ToString(),
                        ValidTill = Convert.ToDateTime(dr["ValidTill"].ToString()),
                        DriverNo = Convert.ToInt32(dr["DriverNo"].ToString()),
                        ResidentId = Convert.ToInt32(dr["ResidentId"].ToString()),
                        //ResidentNo = dr["ResidentNo"].ToString(),
                    });
                }

            }
            return lst;
        }
        public DataSet LoadResidentVehicleInfoLookup()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataSet ds = new DataSet();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_resident_vehicle_register_lookup_load";

            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);

            objMSSQLDBHandler.Close();
            return ds;
        }
        public List<ResidentVehicleInfoBO> LoadResidentVehicleInfoByResident(ResidentVehicleInfoBO objResidentVehicleInfoBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_resident_vehicle_info_load_By_Resident";
            sqlCmd.Parameters.AddWithValue("@ResidentId", objResidentVehicleInfoBO.ResidentId);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<ResidentVehicleInfoBO> lst = new List<ResidentVehicleInfoBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ResidentVehicleInfoBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        VehcileTypeId = Convert.ToInt32(dr["VehcileTypeId"].ToString()),
                        VehicleTypeName = dr["VehicleTypeName"].ToString(),
                        Brand = dr["Brand"].ToString(),
                        Model = dr["Model"].ToString(),
                        Status = Convert.ToInt32(dr["Status"].ToString()),
                        Color = dr["Color"].ToString(),
                        ManufactureYear = Convert.ToDateTime(dr["ManufactureYear"].ToString()),
                        VehicleNumber = dr["VehicleNumber"].ToString(),
                        ValidTill = Convert.ToDateTime(dr["ValidTill"].ToString()),
                        DriverNo = Convert.ToInt32(dr["DriverNo"].ToString()),
                        ResidentId = Convert.ToInt32(dr["ResidentId"].ToString()),
                        //ResidentNo = dr["ResidentNo"].ToString(),
                    });
                }

            }
            return lst;
        }

        public List<ResidentVehicleInfoBO> CheckVehicleSticker(ResidentVehicleInfoBO objResidentVehicleInfoBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_resident_register_vehicle_sec_no";
            sqlCmd.Parameters.AddWithValue("@StickerNo", objResidentVehicleInfoBO.StickerNo);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<ResidentVehicleInfoBO> lst = new List<ResidentVehicleInfoBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ResidentVehicleInfoBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                    });
                }

            }
            else
            {
                lst.Add(new ResidentVehicleInfoBO
                {
                    Id = 0,

                });
            }
            return lst;
        }
        public DataSet LoadResidentVehicleVerificationLookup()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataSet ds = new DataSet();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_resident_vehicle_verification_lookup_load";

            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);

            objMSSQLDBHandler.Close();
            return ds;
        }
        public List<ResidentVehicleInfoBO> LoadVehicleRequest()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_resident_vehicle_verification_lookup_load";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<ResidentVehicleInfoBO> lst = new List<ResidentVehicleInfoBO>();

            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ResidentVehicleInfoBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        ResidentNo = dr["ResidentNo"].ToString(),
                        VehicleTypeName = dr["VehicleTypeName"].ToString(),
                        VehicleNumber = dr["VehichleNo"].ToString(),
                        StickerNo = dr["StickerNo"].ToString(),
                        sStatus = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public DataSet LoadResidentVehicleUpdateLookup(ResidentVehicleInfoBO objResidentVehicleInfoBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataSet ds = new DataSet();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_resident_vehicle_varification_update_lookup";
            sqlCmd.Parameters.AddWithValue("@Id", objResidentVehicleInfoBO.Id);
            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);

            objMSSQLDBHandler.Close();
            return ds;
        }
        public List<ResidentVehicleInfoBO> UpdateVerification(ResidentVehicleInfoBO pObjReligionBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_resident_vehicle_register_verify";
            sqlCmd.Parameters.AddWithValue("@Id", pObjReligionBO.Id);
            sqlCmd.Parameters.AddWithValue("@Status", pObjReligionBO.Status);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", pObjReligionBO.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", pObjReligionBO.ModifiedDate);
            sqlCmd.Parameters.AddWithValue("@StickerNo", pObjReligionBO.StickerNo);
            sqlCmd.Parameters.AddWithValue("@ExpiryDate", pObjReligionBO.CardExpiryDate);

            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            sqlCmd.Parameters.AddWithValue("@Remarks", pObjReligionBO.Remarks);
            sqlCmd.Parameters.AddWithValue("@RemarksStatus", pObjReligionBO.RemarksStatus);

            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<ResidentVehicleInfoBO> lst = new List<ResidentVehicleInfoBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ResidentVehicleInfoBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        sStatus = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public DataSet VehicleLogDetails(ResidentVehicleInfoBO objResidentVehicleInfoBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataSet ds = new DataSet();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_resident_vehicle_Log_Details_lookup";
            sqlCmd.Parameters.AddWithValue("@Id", objResidentVehicleInfoBO.Id);
            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);

            objMSSQLDBHandler.Close();
            return ds;
        }
        public List<VehicleBlackList> LoadVehicleBlackList(VehicleBlackList pObjVehicleBlackList)
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                parameter.Add("@VehicleNo", pObjVehicleBlackList.VehicleNo);

                IList<VehicleBlackList> EmpList = SqlMapper.Query<VehicleBlackList>(
                                  con, "usp_load_vehicle_blacklist_by_vehicleNo",parameter, commandType: CommandType.StoredProcedure).ToList();
                con.Close();
                return EmpList.ToList();
            }
            catch (Exception)
            {
                con.Close();
                throw;
            }
        }
        public int SaveVehicleBlackList(VehicleBlackList pObjVehicleBlackList)
        {
            int rowAffected = 0;
            try
            {

                connection();
                con.Open();
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@VehicleNo", pObjVehicleBlackList.VehicleNo);
                parameters.Add("@BlackListDate", pObjVehicleBlackList.BlackListDate);
                parameters.Add("@Status", pObjVehicleBlackList.Status);
                parameters.Add("@CreatedDate", pObjVehicleBlackList.CreatedDate);
                parameters.Add("@CreatedBy", pObjVehicleBlackList.CreatedBy);
                parameters.Add("@Reason", pObjVehicleBlackList.Reason);
                rowAffected = con.Execute("usp_insert_vehicle_blacklist", parameters, commandType: CommandType.StoredProcedure);
                // con.Execute("usp_sec_insert_zone", pObjSecZoneBO, commandType: CommandType.StoredProcedure);
                con.Close();
            }
            catch (Exception)
            {
                con.Close();
                throw;
            }
            return rowAffected;
        }

        public int DeleteResidentVehicle(ResidentVechileEntryBO pObjResidentVechileEntryBO)
        {
            int rowAffected = 0;
            try
            {

                connection();
                con.Open();
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@Id", pObjResidentVechileEntryBO.Id);
                rowAffected = con.Execute("usp_delete_resident_vehicle", parameters, commandType: CommandType.StoredProcedure);
                // con.Execute("usp_sec_insert_zone", pObjSecZoneBO, commandType: CommandType.StoredProcedure);
                con.Close();
            }
            catch (Exception)
            {
                con.Close();
                throw;
            }
            return rowAffected;
        }


        // Load BlackListed Vehicles
        public List<VehicleBlackList> GetAllVehicleBlackList(VehicleBlackList objVehicleBlackList)
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                parameter.Add("@Status", objVehicleBlackList.Status);
                //DataTable dt=       co( "usp_hr_load_Zone");

                IList<VehicleBlackList> VehicleBlackListList = con.Query<VehicleBlackList>("usp_load_vehicle_blacklist_by_status", parameter, commandType: CommandType.StoredProcedure).ToList();


                //IList<SecZoneBO> EmpList = SqlMapper.Query<SecZoneBO>(
                //                   con, "usp_hr_load_Zone_by_Id", parameter).ToList();
                con.Close();
                return VehicleBlackListList.ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        // Exit Vehicles
        public List<ResidentVechileEntryBO> GetResidentVechileNotExit()
        {
            try
            {
                connection();
                con.Open();
                //DataTable dt=       co( "usp_hr_load_Zone");
                IList<ResidentVechileEntryBO> ExitVehicleList = SqlMapper.Query<ResidentVechileEntryBO>(
                                  con, "usp_load_vehicle_not_out").ToList();
                con.Close();
                return ExitVehicleList.ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        public IEnumerable<VehicleSearchRecord> GetResidentVechileByKeyword(string pSkeyword,DateTime pStartDate,DateTime pEndDate,DateTime pStartTime,DateTime pEndTime)
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                parameter.Add("@StartIndex", 0);
                parameter.Add("@TotalRecord", 50);
                parameter.Add("@sKeyWord", pSkeyword);
                parameter.Add("@StartDate", pStartDate);
                parameter.Add("@EndDate", pEndDate);
                parameter.Add("@StartTime", pStartTime);
                parameter.Add("@EndTime", pEndTime);

                //IList<VehicleSearchRecord> EmpList = SqlMapper.QueryMultiple<VehicleSearchRecord>(
                //                  con, "usp_load_resident_vehicle_entryexit_log_dashboard_search", parameter, commandType: CommandType.StoredProcedure).ToList();
                //
                var objDetails = SqlMapper.QueryMultiple(con, "usp_load_resident_vehicle_entryexit_log_dashboard_search", parameter, commandType: CommandType.StoredProcedure);
                VehicleSearchRecord ObjMaster = new VehicleSearchRecord();
                ObjMaster.VResidentVehicleEntryBO = objDetails.Read<ResidentVechileEntryBO>().ToList();
                ObjMaster.VDashboardKPI = objDetails.Read<VehicleDashboardKPI>().ToList();
                ObjMaster.VVehicleTypeDasboardBO = objDetails.Read<VehicleTypeDasboardBO>().ToList();
                ObjMaster.VResidentPropertyTypeDashboard = objDetails.Read<ResidentPropertyTypeDashboard>().ToList();

                List<VehicleSearchRecord> CustomerObj = new List<VehicleSearchRecord>();
                //Add list of records into MasterDetails list  
                CustomerObj.Add(ObjMaster);
                con.Close();
                return CustomerObj;
            }
            catch (Exception)
            {
                con.Close();
                throw;
            }
        }
        public List<VehicleBlackList> GetBlackWhiteUnderObservationList()
        {
            try
            {
                connection();
                con.Open();
             
                //DataTable dt=       co( "usp_hr_load_Zone");

                IList<VehicleBlackList> VehicleBlackListList = con.Query<VehicleBlackList>("usp_load_vehicle_blacklist", commandType: CommandType.StoredProcedure).ToList();


                //IList<SecZoneBO> EmpList = SqlMapper.Query<SecZoneBO>(
                //                   con, "usp_hr_load_Zone_by_Id", parameter).ToList();
                con.Close();
                return VehicleBlackListList.ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        public List<ResidentVechileEntryBO> GetResidentVechileInOutLog(int StartIndex,int EndIndex)
        {
            try
            {
                connection();
                con.Open();
                DynamicParameters parameter = new DynamicParameters();
                parameter.Add("@StartIndex", StartIndex);
                parameter.Add("@TotalRecord", EndIndex);
               

                IList<ResidentVechileEntryBO> EmpList = SqlMapper.Query<ResidentVechileEntryBO>(
                                  con, "usp_load_resident_vehicle_inout_log_paging", parameter, commandType: CommandType.StoredProcedure).ToList();
                con.Close();
                return EmpList.ToList();
            }
            catch (Exception)
            {
                con.Close();
                throw;
            }
        }
    }
}