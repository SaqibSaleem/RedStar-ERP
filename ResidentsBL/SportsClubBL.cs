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
    }
}