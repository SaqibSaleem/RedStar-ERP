using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using ResidentbBO;
using DBConnect.Models.DL.DataAccess;
using System.Data.SqlClient;
using System.Data;
namespace ResidentsBL
{
    public class SportsClubBL
    {
        public List<SportsClubBO> SaveResidentSportsClub(SportsClubBO pObjSportsClubBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_resident_sports_club_insert";

            sqlCmd.Parameters.AddWithValue("@ResidentId", pObjSportsClubBO.ResidentId);
            sqlCmd.Parameters.AddWithValue("@ResidentNo", pObjSportsClubBO.ResidentNo);
            sqlCmd.Parameters.AddWithValue("@SportsId", pObjSportsClubBO.SportsId);
            sqlCmd.Parameters.AddWithValue("@SportsName", pObjSportsClubBO.SportsName);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", pObjSportsClubBO.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjSportsClubBO.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@Status", pObjSportsClubBO.Status);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<SportsClubBO> lst = new List<SportsClubBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new SportsClubBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        ResidentId = Convert.ToInt32(dr["ResidentId"].ToString()),
                        ResidentNo = dr["ResidentNo"].ToString(),
                        SportsId = Convert.ToInt32(dr["SportsId"].ToString()),
                        SportsName = dr["SportsName"].ToString(),
                        sStatus = dr["Status"].ToString(),

                    });
                }

            }
            return lst;
        }
        public List<SportsClubBO> LoadResidentSportsClubById(SportsClubBO pObjSportsClubBO)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_resident_sports_club_load_By_resident";
            sqlCmd.Parameters.AddWithValue("@ResidentId", pObjSportsClubBO.ResidentId);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<SportsClubBO> lst = new List<SportsClubBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new SportsClubBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        ResidentId = Convert.ToInt32(dr["ResidentId"].ToString()),
                        ResidentNo = dr["ResidentNo"].ToString(),
                        SportsId = Convert.ToInt32(dr["SportsId"].ToString()),
                        SportsName = dr["SportsName"].ToString(),
                        sStatus = dr["Status"].ToString(),

                    });
                }

            }
            return lst;
        }
        public DataSet LoadResidentSportsClubLookup()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataSet ds = new DataSet();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_resident_sports_club_lookup";

            ds = objDBHandler.GetFieldsValuesTableWithStPrcWtihDataSet(sqlCmd);

            objMSSQLDBHandler.Close();
            return ds;
        }
        public List<SportsClubBO> LoadSportsClubById(SportsClubBO pObjSportsClub)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_sports_club_load_By_Id";
            sqlCmd.Parameters.AddWithValue("@Id", pObjSportsClub.Id);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);

            objMSSQLDBHandler.Close();
            List<SportsClubBO> lst = new List<SportsClubBO>();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new SportsClubBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),
                        Status = Convert.ToInt32(dr["Status"].ToString()),

                    });
                }

            }
            return lst;
        }
        public List<SportsClubBO> LoadSportsClub()
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_sports_club_load";
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<SportsClubBO> lst = new List<SportsClubBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new SportsClubBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),

                    });
                }

            }
            return lst;
        }
        public List<SportsClubBO> DeleteSportsClub(SportsClubBO pObjSportsClub)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_sports_club_delete";
            sqlCmd.Parameters.AddWithValue("@Id", pObjSportsClub.Id);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            objMSSQLDBHandler.Close();
            List<SportsClubBO> lst = new List<SportsClubBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new SportsClubBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),

                        // Status = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
        public List<SportsClubBO> SaveSportsClub(SportsClubBO pObjSportsClub)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_sports_club_insert";

            sqlCmd.Parameters.AddWithValue("@Code", pObjSportsClub.Code);
            sqlCmd.Parameters.AddWithValue("@Name", pObjSportsClub.Name);
            sqlCmd.Parameters.AddWithValue("@Description", pObjSportsClub.Description);
            sqlCmd.Parameters.AddWithValue("@Status", pObjSportsClub.Status);
            sqlCmd.Parameters.AddWithValue("@CreatedBy", pObjSportsClub.CreatedBy);
            sqlCmd.Parameters.AddWithValue("@CreatedDate", pObjSportsClub.CreatedDate);
            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<SportsClubBO> lst = new List<SportsClubBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new SportsClubBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),

                    });
                }

            }
            return lst;
        }
        public List<SportsClubBO> UpdateSportsClub(SportsClubBO pObjSportsClub)
        {
            SqlConnection objMSSQLDBHandler = ProjectGlobalSetting.ConnectDb();
            DBHandler objDBHandler = new DBHandler();
            DataTable dt = new DataTable();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandText = "usp_sports_club_Update";
            sqlCmd.Parameters.AddWithValue("@Id", pObjSportsClub.Id);
            sqlCmd.Parameters.AddWithValue("@Code", pObjSportsClub.Code);
            sqlCmd.Parameters.AddWithValue("@Name", pObjSportsClub.Name);
            sqlCmd.Parameters.AddWithValue("@Description", pObjSportsClub.Description);
            sqlCmd.Parameters.AddWithValue("@Status", pObjSportsClub.Status);
            sqlCmd.Parameters.AddWithValue("@ModifiedBy", pObjSportsClub.ModifiedBy);
            sqlCmd.Parameters.AddWithValue("@ModifiedDate", pObjSportsClub.ModifiedDate);

            sqlCmd.Parameters.AddWithValue("@RptStatus", 1);
            dt = objDBHandler.GetFieldsValuesTableWithStPrc(sqlCmd);
            List<SportsClubBO> lst = new List<SportsClubBO>();
            objMSSQLDBHandler.Close();
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new SportsClubBO
                    {
                        Id = Convert.ToInt32(dr["Id"].ToString()),
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        Description = dr["Description"].ToString(),
                        sStatus = dr["Status"].ToString(),
                    });
                }

            }
            return lst;
        }
    }

}