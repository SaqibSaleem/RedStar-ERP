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
    public class ResidentBL
    {
        public SqlConnection con;
        //To Handle connection related activities      
        private void connection()
        {
            // string constr = ConfigurationManager.ConnectionStrings["SqlConn"].ToString();
            con = new SqlConnection(@"server=" + Common.strLocalDBHost + ";database=" + Common.strLocalDBName + ";uid=" + Common.strLocalDBUser + ";pwd=" + Common.strLocalDBPassword);
            // con = new SqlConnection(constr);

        }
        public List<ResidentBO> LoadResident()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_resident_load";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<ResidentBO> lst = new List<ResidentBO>();

            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ResidentBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        ResidentNo = dr["ResidentNo"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),
                        FirstName= dr["FirstName"].ToString(),
                        BlockNo= dr["BlockNo"].ToString(),
                      
                        ResidentPropertyTypeId = Convert.ToInt32(dr["ResidentPropertyTypeId"].ToString()),
                        ResidentPropertyTypeName = dr["ResidentPropertyTypeName"].ToString(),
                        ResidentPropertyBlock= dr["ResidentPropertyBlock"].ToString(),
                        CellNo = dr["CellNo"].ToString(),
                         
                    });
                }

            }
            return lst;
        }
        public DataTable SaveResident(ResidentBO pObjResidentBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_resident_insert";

            sqlCmd.Parameters.AddWithValue("@ResidentNo", pObjResidentBO.ResidentNo);
            sqlCmd.Parameters.AddWithValue("@Description", pObjResidentBO.Description);
            sqlCmd.Parameters.AddWithValue("@Status", pObjResidentBO.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", pObjResidentBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjResidentBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@ResidentPropertyTypeId", pObjResidentBO.ResidentPropertyTypeId);
            sqlCmd.Parameters.AddWithValue("@ResidentPropertyTypeName", pObjResidentBO.ResidentPropertyTypeName);
            sqlCmd.Parameters.AddWithValue("@FirstName", pObjResidentBO.FirstName);
            sqlCmd.Parameters.AddWithValue("@MiddleName", pObjResidentBO.MiddleName);
            sqlCmd.Parameters.AddWithValue("@LastName", pObjResidentBO.LastName);
            sqlCmd.Parameters.AddWithValue("@CNIC", pObjResidentBO.CNIC);
            sqlCmd.Parameters.AddWithValue("@Documents", pObjResidentBO.Documents);
            sqlCmd.Parameters.AddWithValue("@ExpiryDate", pObjResidentBO.ExpiryDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            sqlCmd.Parameters.AddWithValue("@BlockNo", pObjResidentBO.BlockNo);
            sqlCmd.Parameters.AddWithValue("@DocumentsTwo", pObjResidentBO.DocumentsTwo);
            sqlCmd.Parameters.AddWithValue("@CellNo", pObjResidentBO.CellNo);
            sqlCmd.Parameters.AddWithValue("@EmailAddress", pObjResidentBO.EmailAddress);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<ResidentBO> lst = new List<ResidentBO>();
            objMSSQLDBHandler.Close();
            
            return dt;
        }
        public DataTable UpdateResident(ResidentBO pObjResidentBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_resident_Update";
            sqlCmd.Parameters.AddWithValue("@Id", pObjResidentBO.Id);
            sqlCmd.Parameters.AddWithValue("@ResidentNo", pObjResidentBO.ResidentNo);
            sqlCmd.Parameters.AddWithValue("@Description", pObjResidentBO.Description);
            sqlCmd.Parameters.AddWithValue("@Status", pObjResidentBO.Status);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", pObjResidentBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", pObjResidentBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@ResidentPropertyTypeId", pObjResidentBO.ResidentPropertyTypeId);
            sqlCmd.Parameters.AddWithValue("@ResidentPropertyTypeName", pObjResidentBO.ResidentPropertyTypeName);
            sqlCmd.Parameters.AddWithValue("@FirstName", pObjResidentBO.FirstName);
            sqlCmd.Parameters.AddWithValue("@MiddleName", pObjResidentBO.MiddleName);
            sqlCmd.Parameters.AddWithValue("@LastName", pObjResidentBO.LastName);
            sqlCmd.Parameters.AddWithValue("@CNIC", pObjResidentBO.CNIC);
            sqlCmd.Parameters.AddWithValue("@Documents", pObjResidentBO.Documents);
            sqlCmd.Parameters.AddWithValue("@ExpiryDate", pObjResidentBO.ExpiryDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            sqlCmd.Parameters.AddWithValue("@BlockNo", pObjResidentBO.BlockNo);
            sqlCmd.Parameters.AddWithValue("@DocumentsTwo", pObjResidentBO.DocumentsTwo);
            sqlCmd.Parameters.AddWithValue("@CellNo", pObjResidentBO.CellNo);
            sqlCmd.Parameters.AddWithValue("@EmailAddress", pObjResidentBO.EmailAddress);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
          
            objMSSQLDBHandler.Close();
            return dt;
        }
        public List<ResidentBO> DeleteResident(ResidentBO pObjResidentBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_resident_delete";
            sqlCmd.Parameters.AddWithValue("@Id", pObjResidentBO.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<ResidentBO> lst = new List<ResidentBO>();

            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ResidentBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<ResidentBO> LoadResidentById(ResidentBO pObjResidentBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_resident_load_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", pObjResidentBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<ResidentBO> lst = new List<ResidentBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ResidentBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        ResidentNo = dr["ResidentNo"].ToString(),
                        Description = dr["Description"].ToString(),
                        Status = Convert.ToInt32(dr["Status"].ToString()),
                        ResidentPropertyTypeId = Convert.ToInt32(dr["ResidentPropertyTypeId"].ToString()),
                        ResidentPropertyTypeName = dr["ResidentPropertyTypeName"].ToString(),
                        FirstName = dr["FirstName"].ToString(),
                        MiddleName = dr["MiddleName"].ToString(),
                        LastName = dr["LastName"].ToString(),
                        CNIC = dr["CNIC"].ToString(),
                        Documents = dr["Documents"].ToString(),
                        EmailAddress= dr["EmailAddress"].ToString(),

                        CellNo = dr["CellNo"].ToString(),

                    });
                }

            }
            return lst;
        }
        public DataTable LoadActiveResidents()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_resident_load";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            return dt;
        }
        public List<ResidentBO> CheckResidentEmailCNICMobileNo(ResidentBO pObjResidentBO,string sFieldValue)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_resident_check_email_cnic_mobile";
            sqlCmd.Parameters.AddWithValue("@FieldName", sFieldValue);
            sqlCmd.Parameters.AddWithValue("@Status", pObjResidentBO.Status);
            
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<ResidentBO> lst = new List<ResidentBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ResidentBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                       
                    });
                }

            }
            else
            {
                lst.Add(new ResidentBO
                {
                    Id = 0,

                });
            }
            return lst;
        }
        public List<ResidentBO> CheckResidentBlockHouse(ResidentBO pObjResidentBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_resident_check_email_cnic_mobile";
            
            sqlCmd.Parameters.AddWithValue("@FieldName", pObjResidentBO.ResidentNo);
            sqlCmd.Parameters.AddWithValue("@BlockNo", pObjResidentBO.BlockNo);
            sqlCmd.Parameters.AddWithValue("@Status", pObjResidentBO.Status);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<ResidentBO> lst = new List<ResidentBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ResidentBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                    });
                }

            }
            else
            {
                lst.Add(new ResidentBO
                {
                    Id = 0,

                });
            }
            return lst;
        }

        public DataTable LoadResidentDataTableById(ResidentBO pObjResidentBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_resident_load_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", pObjResidentBO.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<ResidentBO> lst = new List<ResidentBO>();
            if (dt.Rows.Count > 0)
            {

                

            }
            return dt;
        }

        public DataTable LoadActiveResidentsForVehiclePass(ResidentBO pObjResidentBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_resident_load";
            sqlCmd.Parameters.AddWithValue("@Status", pObjResidentBO.Status);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            return dt;
        }

        public List<ResidentBO> LoadResidentList()
        {
            try
            {
                connection();
            
                //DataTable dt=       co( "usp_hr_load_Zone");
                IList<ResidentBO> ExitVehicleList = SqlMapper.Query<ResidentBO>(
                                  con, "usp_resident_load").ToList();
                con.Close();
                return ExitVehicleList.ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        public DataSet ResidentDashboard(Int64 ZoneId)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataSet dt = new DataSet();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_load_resident_dashboard_by_zoneId";
            sqlCmd.Parameters.AddWithValue("@ZoneId", ZoneId);
            dt = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);

            objMSSQLDBHandler.Close();
            return dt;
        }
    }
}