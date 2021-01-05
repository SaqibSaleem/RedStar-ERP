using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.IO;

namespace DBConnect.Models.DL.DataAccess
{
    public class MSSQLDBHandler : DL.DataAccess.IDataAccess
    {
        //Class Properties
        public int iRowsAffected = -1;
        public int iLastErrorNumber = 0;
        public string strLastErrorString = "";
        byte[] barrImage;
        //public string strServer;
        //public string strDataBaseName;
        //public string strUserName;
        //public string strPassword;

        //Object declaration
        private SqlConnection objSQLConnection;
        private SqlDataAdapter objSqlDataAdapter;
        private SqlCommandBuilder objSqlCommandBuilder;
        SqlTransaction objSqlTransaction;



        /// <summary>
        /// Default class constructor
        /// </summary>
        public MSSQLDBHandler()
        {
            //InitDBSession();
        }

        /// <summary>
        /// Initialize DB Session.
        /// </summary>
        /// <param name="strServer"></param>
        /// <param name="strDataBaseName"></param>
        /// <param name="strUserName"></param>
        /// <param name="strPassword"></param>
        public SqlConnection InitDBSessionNew(string strServer, string strDataBaseName, string strUserName, string strPassword)
        {
            Boolean blnRetVal = true;

            //objSQLConnection = new SqlConnection(@"server=localhost;database=MSITest;uid=sa;pwd=admin");


            try
            {
                objSQLConnection = new SqlConnection(@"server=" + strServer + ";database=" + strDataBaseName + ";uid=" + strUserName + ";pwd=" + strPassword);
                objSQLConnection.Open();
                // objSqlTransaction=objSQLConnection.BeginTransaction();
                //string strQuery = "insert into users (UserName, UserDesignation) values ('MSIRAVIAN', 'Senior Software Engineer')";
                //SqlCommand cmd = new SqlCommand(strQuery, objSQLConnection);            
                //cmd.ExecuteNonQuery();

                DBErrors.LAST_ERROR_NUMBER = this.iLastErrorNumber;
                DBErrors.LAST_ERROR_STRING = this.strLastErrorString;
                blnRetVal = true;
            }
            catch (SqlException ex)
            {
                //  objSqlTransaction.Rollback();
                DBErrors.LAST_ERROR_NUMBER = ex.Number;
                DBErrors.LAST_ERROR_STRING = ex.Message;
                WriteData(DBErrors.LAST_ERROR_NUMBER, DBErrors.LAST_ERROR_STRING);
                blnRetVal = false;

            }
            finally
            {

                //objSQLConnection.Close();
            }

            return objSQLConnection;
        }

        /// <summary>
        /// Initialize DB Session.
        /// </summary>
        /// <param name="strServer"></param>
        /// <param name="strDataBaseName"></param>
        /// <param name="strUserName"></param>
        /// <param name="strPassword"></param>
        public Boolean InitDBSession(string strServer, string strDataBaseName, string strUserName, string strPassword)
        {
            Boolean blnRetVal = true;

            //objSQLConnection = new SqlConnection(@"server=localhost;database=MSITest;uid=sa;pwd=admin");


            try
            {
                objSQLConnection = new SqlConnection(@"server=" + strServer + ";database=" + strDataBaseName + ";uid=" + strUserName + ";pwd=" + strPassword);
                objSQLConnection.Open();
               // objSqlTransaction=objSQLConnection.BeginTransaction();
                //string strQuery = "insert into users (UserName, UserDesignation) values ('MSIRAVIAN', 'Senior Software Engineer')";
                //SqlCommand cmd = new SqlCommand(strQuery, objSQLConnection);            
                //cmd.ExecuteNonQuery();

                DBErrors.LAST_ERROR_NUMBER = this.iLastErrorNumber;
                DBErrors.LAST_ERROR_STRING = this.strLastErrorString;
                blnRetVal = true;
            }
            catch (SqlException ex)
            {
              //  objSqlTransaction.Rollback();
                DBErrors.LAST_ERROR_NUMBER = ex.Number;
                DBErrors.LAST_ERROR_STRING = ex.Message;
                WriteData(DBErrors.LAST_ERROR_NUMBER, DBErrors.LAST_ERROR_STRING); 
                blnRetVal = false;

            }
            finally
            {
                
                //objSQLConnection.Close();
            }

            return blnRetVal;
        }

        /// <summary>
        /// End DB Session.
        /// </summary>
        /// <returns></returns>
        public void EndDBSession()
        {
         //   objSqlTransaction.Commit();
            objSQLConnection.Close();
            objSQLConnection.Dispose();
        }

        public void BeginSqlTransaction()
        {
            //objSqlTransaction = objSQLConnection.BeginTransaction(IsolationLevel.Serializable);
            objSqlTransaction = ProjectGlobalSetting.myConnection.BeginTransaction(IsolationLevel.Serializable);
          

            //objSqlTransaction.IsolationLevel = IsolationLevel.Serializable;
        }
        public void RollbackTransaction()
        {
             objSqlTransaction.Rollback();
        }
        public void CommitTransaction()
        {
             objSqlTransaction.Commit();
        }


        /// <summary>
        /// Make SQL query string from given parameters.
        /// </summary>
        /// <param name="strOperation">Any DB table operation e.g. SELECT, INSERT INTO, UPDATE etc</param>
        /// <param name="strJunctionWord">e.g. FROM, SET etc.</param>
        /// <param name="strTable">Database Table Name from where fields are taken.</param>
        /// <param name="strArrFields">Fields names in the form of string array.</param>
        /// <param name="strConstraints">Constraints/Conditions. If there is no query constraint/condition, pass empty string.</param>
        /// <returns> Returns SQL query string</returns>
        private string GetQueryString(string strOperation, string strJunctionWord, string strTable, string[] strArrFields, string strConstraints)
        {
            string strQuery = "";
            string strCols = "";
            try
            {
                foreach (string strCol in strArrFields)
                {
                    strCols += strCol + " , ";
                }

                strCols = strCols.TrimEnd(',', ' ');
                strQuery = strOperation + " " + strCols + " " + strJunctionWord + " " + strTable + " " + strConstraints;
                //strQuery = "SELECT " + strCols + " FROM " + strTable + " " + strConstraints;
                DBErrors.LAST_ERROR_NUMBER = this.iLastErrorNumber;
                DBErrors.LAST_ERROR_STRING = this.strLastErrorString;
            }
            catch (Exception e)
            {
                DBErrors.LAST_ERROR_NUMBER = 1001;
                DBErrors.LAST_ERROR_STRING = "Failed to make query string. " + e.Message;
            }
            return strQuery;
        }



        /// <summary>
        /// Get the fields values in the form of a DataTable.
        /// </summary>
        /// <param name="strTable">Database Table Name, from where fields are being taken.</param>
        /// <param name="strArrFields">Fields names in the form of string array.</param>
        /// <param name="strConstraints">Constraints/Conditions. If there is no query constraint/condition, pass empty string.</param>
        /// <returns>DataTable containing the required fields values.</returns>
        public DataTable GetFieldsValuesTable(string strTable, string[] strArrFields, string strConstraints)
        {
            DataTable dtRetTable = new DataTable();

            string strSQLQuery = GetQueryString("SELECT", "FROM", strTable, strArrFields, strConstraints);

            try
            {
                //objSqlDataAdapter = new SqlDataAdapter(strSQLQuery, objSQLConnection);
                objSqlDataAdapter = new SqlDataAdapter(strSQLQuery, ProjectGlobalSetting.myConnection);
                objSqlCommandBuilder = new SqlCommandBuilder(objSqlDataAdapter);
                objSqlDataAdapter.Fill(dtRetTable);

                DBErrors.LAST_ERROR_NUMBER = this.iLastErrorNumber;
                DBErrors.LAST_ERROR_STRING = this.strLastErrorString;
            }
            catch (SqlException ex)
            {
                //  objSqlTransaction.Rollback();
                DBErrors.LAST_ERROR_NUMBER = ex.Number;

                DBErrors.LAST_ERROR_STRING = "Failed to populate data table. " + ex.Message;
            }

            return dtRetTable;
        }
        /// <summary>
        /// Get the fields values in the form of a DataTable.
        /// </summary>
        /// <param name="strTable">Database Table Name, from where fields are being taken.</param>
        /// <param name="strArrFields">Fields names in the form of string array.</param>
        /// <param name="strConstraints">Constraints/Conditions. If there is no query constraint/condition, pass empty string.</param>
        /// <returns>DataTable containing the required fields values.</returns>
        public DataTable GetFieldsValuesTableWithStPrc(SqlCommand strProcName)
        {
            DataTable dtRetTable = new DataTable();

        //    string strSQLQuery = strProcName;

            try
            {
               // SqlCommand sqlCmd=new SqlCommand();
              //   Dim sqlCmd As New SqlCommand
              //  sqlCmd.CommandText = strProcName;
                objSqlDataAdapter = new SqlDataAdapter(strProcName.CommandText,ProjectGlobalSetting.myConnection);
                objSqlDataAdapter.SelectCommand = strProcName;
                objSqlDataAdapter.SelectCommand.CommandTimeout = 600;
                objSqlDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                objSqlDataAdapter.SelectCommand.Connection = ProjectGlobalSetting.myConnection;
              //  objSqlCommandBuilder = new SqlCommandBuilder(objSqlDataAdapter);
                objSqlDataAdapter.Fill(dtRetTable);

                DBErrors.LAST_ERROR_NUMBER = this.iLastErrorNumber;
                DBErrors.LAST_ERROR_STRING = this.strLastErrorString;
            }
            catch (SqlException ex)
            {
                //  objSqlTransaction.Rollback();
                DBErrors.LAST_ERROR_NUMBER = ex.Number;
                DBErrors.LAST_ERROR_STRING = "Failed to populate data table. " + ex.Message;
            }

            return dtRetTable;
        }
        public DataSet GetFieldsValuesTableWithStPrcWtihDataSet(SqlCommand strProcName)
        {
            DataSet dtRetTable = new DataSet();

            //    string strSQLQuery = strProcName;

            try
            {
                // SqlCommand sqlCmd=new SqlCommand();
                //   Dim sqlCmd As New SqlCommand
                //  sqlCmd.CommandText = strProcName;
                objSqlDataAdapter = new SqlDataAdapter(strProcName.CommandText, ProjectGlobalSetting.myConnection);
                objSqlDataAdapter.SelectCommand = strProcName;
                objSqlDataAdapter.SelectCommand.CommandTimeout = 600;
                objSqlDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                objSqlDataAdapter.SelectCommand.Connection = ProjectGlobalSetting.myConnection;
                //  objSqlCommandBuilder = new SqlCommandBuilder(objSqlDataAdapter);
                objSqlDataAdapter.Fill(dtRetTable);

                DBErrors.LAST_ERROR_NUMBER = this.iLastErrorNumber;
                DBErrors.LAST_ERROR_STRING = this.strLastErrorString;
            }
            catch (SqlException ex)
            {
                //  objSqlTransaction.Rollback();
                DBErrors.LAST_ERROR_NUMBER = ex.Number;
                DBErrors.LAST_ERROR_STRING = "Failed to populate data table. " + ex.Message;
            }

            return dtRetTable;
        }
        /// <summary>
        /// Get the fields values in the form of a DataTable.
        /// </summary>
        /// <param name="strTable">Database Table Name, from where fields are being taken.</param>
        /// <param name="strArrFields">Fields names in the form of string array.</param>
        /// <param name="strConstraints">Constraints/Conditions. If there is no query constraint/condition, pass empty string.</param>
        /// <returns>DataTable containing the required fields values.</returns>
        public SqlDataReader GetFieldsValuesTableTransaction(string strTable, string[] strArrFields, string strConstraints)
        {
            Boolean blnSuccess = true;
            SqlCommand objSqlCommand = null;
            SqlDataReader objSqlReader=null;
            string strSQLQuery = GetQueryString("SELECT", "FROM", strTable, strArrFields, strConstraints);
            try
            {
                objSqlCommand = new SqlCommand(strSQLQuery, ProjectGlobalSetting.myConnection);
                objSqlCommand.Transaction = objSqlTransaction;
                objSqlReader = objSqlCommand.ExecuteReader();
                DBErrors.LAST_ERROR_NUMBER = this.iLastErrorNumber;
                DBErrors.LAST_ERROR_STRING = this.strLastErrorString;
            }
            catch (Exception ex)
            {
                blnSuccess = false;
                DBErrors.LAST_ERROR_NUMBER = 1005;
                DBErrors.LAST_ERROR_STRING = "Failed to insert new row in " + strTable + " table. " + ex.Message;
            }
            finally
            {
                if (objSqlCommand != null)
                {
                    objSqlCommand.Dispose();
                    objSqlCommand = null;
                }
            }

            return objSqlReader;

        }
        /// <summary>
        /// Get the Max field value in the form of a String.
        /// </summary>
        /// <param name="strTable">Database Table Name, from where fields are being taken.</param>
        /// <param name="strArrFields">Fields names in the form of string array.</param>
        /// <param name="strConstraints">Constraints/Conditions. If there is no query constraint/condition, pass empty string.</param>
        /// <returns>DataTable containing the required fields values.</returns>
        public Int64 GetMaxValueScalar(string strTable, string[] strArrFields, string strConstraints)
        {
            int intMaxValue = 0;
            Boolean blnSuccess = true;
            SqlCommand objSqlCommand = null;
            
            SqlDataReader objSqlReader = null;
            string strSQLQuery = GetQueryString("SELECT", "FROM", strTable, strArrFields, strConstraints);
            try
            {
                objSqlCommand = new SqlCommand(strSQLQuery, ProjectGlobalSetting.myConnection);
                objSqlCommand.Transaction = objSqlTransaction;

                intMaxValue =Convert.ToInt32(objSqlCommand.ExecuteScalar());
                DBErrors.LAST_ERROR_NUMBER = this.iLastErrorNumber;
                DBErrors.LAST_ERROR_STRING = this.strLastErrorString;
            }
            catch (Exception ex)
            {
                blnSuccess = false;
                intMaxValue = 0;
                DBErrors.LAST_ERROR_NUMBER = 1005;
                DBErrors.LAST_ERROR_STRING = "Failed to insert new row in " + strTable + " table. " + ex.Message;
            }
            finally
            {
                if (objSqlCommand != null)
                {
                    objSqlCommand.Dispose();
                    objSqlCommand = null;
                }
            }

            return intMaxValue;

        }
        /// <summary>
        /// Get the Image field value in the form of a String.
        /// </summary>
        /// <param name="strTable">Database Table Name, from where fields are being taken.</param>
        /// <param name="strArrFields">Fields names in the form of string array.</param>
        /// <param name="strConstraints">Constraints/Conditions. If there is no query constraint/condition, pass empty string.</param>
        /// <returns>DataTable containing the required fields values.</returns>
        public byte[] GetImageScalar(string strTable, string[] strArrFields, string strConstraints)
        {
            Boolean blnSuccess = true;
            SqlCommand objSqlCommand = null;

            SqlDataReader objSqlReader = null;
            string strSQLQuery = GetQueryString("SELECT", "FROM", strTable, strArrFields, strConstraints);
            try
            {
                objSqlCommand = new SqlCommand(strSQLQuery, objSQLConnection);
                objSqlCommand.Transaction = objSqlTransaction;

                
                barrImage = (byte[])objSqlCommand.ExecuteScalar();
                DBErrors.LAST_ERROR_NUMBER = this.iLastErrorNumber;
                DBErrors.LAST_ERROR_STRING = this.strLastErrorString;
            }
            catch (Exception ex)
            {
                blnSuccess = false;
             //  barrImage = byte[];
                DBErrors.LAST_ERROR_NUMBER = 1005;
                DBErrors.LAST_ERROR_STRING = "Failed to insert new row in " + strTable + " table. " + ex.Message;
            }
            finally
            {
                if (objSqlCommand != null)
                {
                    objSqlCommand.Dispose();
                    objSqlCommand = null;
                }
            }

            return barrImage;

        }
        /// <summary>
        /// Get the fields values in string array form.
        /// </summary>
        /// <param name="strTable">Database Table Name, from where fields are being taken.</param>
        /// <param name="strArrFields">Fields names in the form of string array.</param>
        /// <param name="strConstraints">Constraints/Conditions. If there is no query constraint/condition, pass empty string.</param>
        /// <returns>Two dimentional string array containing the required fields values. Format is strArrFieldValues[row][column]</returns>
        public string[][] GetFieldsValuesArray(string strTable, string[] strArrFields, string strConstraints)
        {
            //string[][] strArrFieldValues = new string[strArrFields.Length][];
            //DataTable dt = this.GetFieldsValuesTable(strTable, strArrFields, strConstraints);

            //try
            //{
            //    for (int r = 0; r < dt.Rows.Count; r++)
            //    {
            //        for (int c = 0; c < dt.Rows[r].ItemArray.Length; c++ )
            //        {
            //            strArrFieldValues[r][c] = dt.Rows[r].ItemArray[c].ToString();
            //            //dt.Rows[i].ItemArray.CopyTo(strArrFieldValues[i],0);
            //        }
            //    }
            //}
            //catch (Exception e)
            //{
            //    this.iLastErrorNumber = 1003;
            //    this.strLastErrorString = "Failed to populate fields values array. " + e.Message;
            //}

            //return strArrFieldValues;



            SqlDataReader objSqlDataReader = null;
            string[] strFieldValues = new string[strArrFields.Length];

            string[][] strArrFieldValues = new string[strArrFields.Length][];

            string strSQLQuery = GetQueryString("SELECT", "FROM", strTable, strArrFields, strConstraints);


            SqlCommand objSqlCommand = new SqlCommand(strSQLQuery, objSQLConnection);

            try
            {
                objSqlDataReader = objSqlCommand.ExecuteReader();

                int i = 0;
                int col = 0;
                while (objSqlDataReader.Read())
                {
                    for (col = 0; col < strArrFields.Length; col++)
                    {
                        try
                        {
                            string strType = objSqlDataReader.GetFieldType(col).ToString();
                            if (strType == "System.Int64")
                            {
                                strFieldValues[col] += objSqlDataReader.GetInt64(col).ToString() + ",";
                            }
                            else
                                if (strType == "System.String")
                                {
                                    strFieldValues[col] += objSqlDataReader.GetString(col) + ",";
                                }
                                else
                                {
                                    strFieldValues[col] += objSqlDataReader.GetString(col) + ",";
                                }
                        }
                        catch (Exception ex)
                        {
                            if (ex.Message.Contains("Data is Null"))
                                strFieldValues[col] += null + ",";
                        }
                    }

                    i++;
                }
                for (int column = 0; column < strArrFields.Length; column++)
                {
                    strArrFieldValues[column] = strFieldValues[column].Split(',');
                    Array.Resize(ref strArrFieldValues[column], strArrFieldValues[column].Length - 1);
                }
            }
            catch (SqlException ex)
            {
                if (objSqlDataReader != null)
                {
                    objSqlDataReader.Close();
                    objSqlDataReader = null;
                }
                this.iLastErrorNumber = 1003;
                this.strLastErrorString = "Failed to populate fields values array. " + ex.Message;
            }
            catch (Exception e)
            {
                this.iLastErrorNumber = 1004;
                this.strLastErrorString = "Failed to populate fields values array. " + e.Message;
            }
            finally
            {
                if (objSqlDataReader != null)
                {
                    objSqlDataReader.Close();
                    objSqlDataReader = null;
                }
                if (objSqlCommand != null)
                {
                    objSqlCommand.Dispose();
                    objSqlCommand = null;
                }
            }


            return strArrFieldValues;
        }


        /// <summary>
        /// Insert a new row in the given table.
        /// </summary>
        /// <param name="strTable">Table Name</param>
        /// <param name="strArrFields"> Fields array to be inserted as new row.</param>
        /// <param name="strArrValues">Values array for each field.</param>
        /// <returns>Returns true if Insertion operation is successfull else false.</returns>
        public Boolean InsertRow(string strTable, string[] strArrFields, string[] strArrValues)
        {
            Boolean blnSuccess = true;
            SqlCommand objSqlCommand = null;

            //Make query
            string strCols = "(";
            string strVals = "(";
            int i = 0;
            foreach (string strCol in strArrFields)
            {
                strCols += strCol + ",";
                string strSting = strArrValues[i].Replace("'", "''");
                strVals += "'" + strSting + "', ";
                i++;
            }
            strCols = strCols.TrimEnd(',', ' ');
            strVals = strVals.TrimEnd(',', ' ');
            strCols += ")";
            strVals += ")";

            string strQuery = "INSERT INTO " + strTable + " " + strCols + " VALUES" + strVals;



            try
            {
                //string strQuery = "insert into users (UserName, UserDesignation) values ('MSIRAVIAN', 'Senior Software Engineer')";
                //string strSQLQuery = GetQueryString("INSERT INTO", "SET", strTable, strArrFields, strConstraints);

                objSqlCommand = new SqlCommand(strQuery, ProjectGlobalSetting.myConnection);
                objSqlCommand.Transaction=objSqlTransaction;
                objSqlCommand.ExecuteNonQuery();

               // DBErrors.LAST_INSERT_ID =Convert.ToInt64(objSqlCommand.ExecuteScalar());

                objSqlCommand = new SqlCommand("select max(Id) from " + strTable + " ", ProjectGlobalSetting.myConnection);
                objSqlCommand.Transaction = objSqlTransaction;
                DBErrors.LAST_INSERT_ID = (Int64)objSqlCommand.ExecuteScalar();
                DBErrors.LAST_ERROR_NUMBER = this.iLastErrorNumber;
                DBErrors.LAST_ERROR_STRING = this.strLastErrorString;
            }
            catch (SqlException ex)
            {
                blnSuccess = false;
                DBErrors.LAST_ERROR_NUMBER = ex.Number;
                DBErrors.LAST_ERROR_STRING = "Failed to insert new row in " + strTable + " table. " + ex.Message;
                WriteData(DBErrors.LAST_ERROR_NUMBER, DBErrors.LAST_ERROR_STRING); 
            }
            finally
            {
                if (objSqlCommand != null)
                {
                    objSqlCommand.Dispose();
                    objSqlCommand = null;
                }
            }

            return blnSuccess;

        }
        public void WriteData( int intErroNo, string strErrorDesc)
        {
            //string strErrorLogFileName = Convert.ToString(System.DateTime.Now.Year) + Convert.ToString(System.DateTime.Now.Month) + Convert.ToString(System.DateTime.Now.Day);
            //string strTime = Convert.ToString(System.DateTime.Now.Hour) + ":" + Convert.ToString(System.DateTime.Now.Minute) + ":" + Convert.ToString(System.DateTime.Now.Second);
            //strErrorLogFileName=strErrorLogFileName+" Error_Log.txt";
            //FileStream fs = new FileStream(strErrorLogFileName, FileMode.Append, FileAccess.Write);

            //StreamWriter sw = new StreamWriter(fs);

            //string str = "Error No: " + Convert.ToString(intErroNo) + "Error Description : " + strErrorDesc + " Time:" + strTime;

            //sw.WriteLine(str);

            //sw.Flush();

            //sw.Close();

            //fs.Close();

        } 


        /// <summary>
        /// Insert a new row with picture in the given table.
        /// </summary>
        /// <param name="strTable">Table Name</param>
        /// <param name="strArrFields"> Fields array to be inserted as new row.</param>
        /// <param name="strArrValues">Values array for each field.</param>
        /// <returns>Returns true if Insertion operation is successfull else false.</returns>
        public Boolean InsertRowPicture(string pStrMemberPersonalId,byte[] pBtrPictureDate,string pStrStatus,string pStrCreatedDate,string pStrUserId,string pStrRecordStatus, string pStrBranchId)
        {
            Boolean blnSuccess = true;
            //SqlCommand objSqlCommand = null;



            //string strQuery = "INSERT INTO mms_member_picture (MemberPersonalId,MemberPicture,Status,CreatedDate,UserId,RecordStatus, BranchId) VALUES (@MemberPersonalId,@MemberPicture,@Status,@CreatedDate,@UserId,@RecordStatus,@BranchId)";



            //try
            //{
            //    //string strQuery = "insert into users (UserName, UserDesignation) values ('MSIRAVIAN', 'Senior Software Engineer')";
            //    //string strSQLQuery = GetQueryString("INSERT INTO", "SET", strTable, strArrFields, strConstraints);

            //    objSqlCommand = new SqlCommand(strQuery, objSQLConnection);
                
            //    objSqlCommand.Parameters.Add("@MemberPersonalId",pStrMemberPersonalId);
            //    objSqlCommand.Parameters.Add("@MemberPicture", pBtrPictureDate);
            //    objSqlCommand.Parameters.Add("@Status", pStrStatus);
            //    objSqlCommand.Parameters.Add("@CreatedDate", pStrCreatedDate);
            //    objSqlCommand.Parameters.Add("@UserId", pStrUserId);
            //    objSqlCommand.Parameters.Add("@RecordStatus", pStrRecordStatus);
            //    objSqlCommand.Parameters.Add("@BranchId", pStrBranchId);

            //    objSqlCommand.Transaction = objSqlTransaction;
            //    objSqlCommand.ExecuteNonQuery();
            //    DBErrors.LAST_ERROR_NUMBER = this.iLastErrorNumber;
            //    DBErrors.LAST_ERROR_STRING = this.strLastErrorString;
            //}
            //catch (SqlException ex)
            //{
            //    blnSuccess = false;
            //    DBErrors.LAST_ERROR_NUMBER = ex.Number;
            //    DBErrors.LAST_ERROR_STRING = "Failed to insert new row in mms_member_picture table. " + ex.Message;

            //}
            //finally
            //{
            //    if (objSqlCommand != null)
            //    {
            //        objSqlCommand.Dispose();
            //        objSqlCommand = null;
            //    }
            //}

            return blnSuccess;

        }

        /// <summary>
        /// Insert a new row with picture of guest in the given table.
        /// </summary>
        /// <param name="strTable">Table Name</param>
        /// <param name="strArrFields"> Fields array to be inserted as new row.</param>
        /// <param name="strArrValues">Values array for each field.</param>
        /// <returns>Returns true if Insertion operation is successfull else false.</returns>
        public Boolean InsertRowGuestPicture(string pStrGuestId, byte[] pBtrPictureDate, string pStrStatus, string pStrCreatedDate, string pStrUserId, string pStrRecordStatus, string pStrBranchId)
        {
            Boolean blnSuccess = true;
            SqlCommand objSqlCommand = null;



            string strQuery = "INSERT INTO mms_guest_picture (GuestId,GuestPicture,Status,CreatedDate,UserId,RecordStatus,BranchId) VALUES (@GuestId,@GuestPicture,@Status,@CreatedDate,@UserId,@RecordStatus,@BranchId)";

            try
            {
                //string strQuery = "insert into users (UserName, UserDesignation) values ('MSIRAVIAN', 'Senior Software Engineer')";
                //string strSQLQuery = GetQueryString("INSERT INTO", "SET", strTable, strArrFields, strConstraints);

                objSqlCommand = new SqlCommand(strQuery, objSQLConnection);

                objSqlCommand.Parameters.Add("@GuestId", pStrGuestId);
                objSqlCommand.Parameters.Add("@GuestPicture", pBtrPictureDate);
                objSqlCommand.Parameters.Add("@Status", pStrStatus);
                objSqlCommand.Parameters.Add("@CreatedDate", pStrCreatedDate);
                objSqlCommand.Parameters.Add("@UserId", pStrUserId);
                objSqlCommand.Parameters.Add("@RecordStatus", pStrRecordStatus);
                objSqlCommand.Parameters.Add("@BranchId", pStrBranchId);

                objSqlCommand.Transaction = objSqlTransaction;
                objSqlCommand.ExecuteNonQuery();
                DBErrors.LAST_ERROR_NUMBER = this.iLastErrorNumber;
                DBErrors.LAST_ERROR_STRING = this.strLastErrorString;
            }
            catch (SqlException ex)
            {
                blnSuccess = false;
                DBErrors.LAST_ERROR_NUMBER = ex.Number;
                DBErrors.LAST_ERROR_STRING = "Failed to insert new row in mms_guest_picture table. " + ex.Message;

            }
            finally
            {
                if (objSqlCommand != null)
                {
                    objSqlCommand.Dispose();
                    objSqlCommand = null;
                }
            }

            return blnSuccess;

        }
        /// <summary>
        /// Update a row with picture in the given table.
        /// </summary>
        /// <param name="strTable">Table Name</param>
        /// <param name="strArrFields"> Fields array to be inserted as new row.</param>
        /// <param name="strArrValues">Values array for each field.</param>
        /// <returns>Returns true if Insertion operation is successfull else false.</returns>
        public Boolean UpdateRowPicture(string pStrMemberPersonalId, byte[] pBtrPictureDate, string pStrStatus, string pStrCreatedDate, string pStrUserId, string pStrRecordStatus, string pStrSinkStatus)
        {
            Boolean blnSuccess = true;
            SqlCommand objSqlCommand = null;

            string strQuery = "UPDATE mms_member_picture SET MemberPicture=@MemberPicture,Status=@Status,CreatedDate=@CreatedDate,UserId=@UserId,RecordStatus=@RecordStatus,SinkStatus=@SinkStatus Where MemberPersonalId=@MemberPersonalId";

            try
            {
                
                objSqlCommand = new SqlCommand(strQuery, objSQLConnection);
               
                /*objSqlCommand.Parameters.Add("@MemberPersonalId", pStrMemberPersonalId);
                objSqlCommand.Parameters.Add("@MemberPicture", pBtrPictureDate);
                objSqlCommand.Parameters.Add("@Status", pStrStatus);
                objSqlCommand.Parameters.Add("@CreatedDate", pStrCreatedDate);
                objSqlCommand.Parameters.Add("@UserId", pStrUserId);
                objSqlCommand.Parameters.Add("@RecordStatus", pStrRecordStatus);
                objSqlCommand.Parameters.Add("@SinkStatus", pStrSinkStatus);
               */
                objSqlCommand.Transaction = objSqlTransaction;
                objSqlCommand.ExecuteNonQuery();
                DBErrors.LAST_ERROR_NUMBER = this.iLastErrorNumber;
                DBErrors.LAST_ERROR_STRING = this.strLastErrorString;
            }
            catch (SqlException ex)
            {
                blnSuccess = false;
                DBErrors.LAST_ERROR_NUMBER = ex.Number;
                DBErrors.LAST_ERROR_STRING = "Failed to insert new row in mms_member_picture table. " + ex.Message;

            }
            finally
            {
                if (objSqlCommand != null)
                {
                    objSqlCommand.Dispose();
                    objSqlCommand = null;
                }
            }

            return blnSuccess;

        }

        /// <summary>
        /// Update table according to the provided constraint. If there is no constraint insert empty string in the strConstraint parameter.
        /// </summary>
        /// <param name="strTable">Table Name</param>
        /// <param name="strArrFields">Fields array to be updated.</param>
        /// <param name="strArrValues">New values array.</param>
        /// <param name="strConstraint">Constraints or criteria to update the table. If there is no constraint insert empty string.</param>
        /// <returns>Tru if update successfull else false.</returns>
        public Boolean UpdateRow(string strTable, string[] strArrFields, string[] strArrValues, string strConstraint)
        {
            Boolean blnSuccess = true;
            SqlCommand objSqlCommand = null;

            //Make query
            //string strCols = "(";
            string strCols = "";
            //string strVals = "(";
            int i = 0;
            foreach (string strCol in strArrFields)
            {

                //strCols += strCol + ",";
                //strVals += "'"+strArrValues[i] + "', ";
                string strSting = strArrValues[i].Replace("'", "''");
                strCols += strCol + " = '" + strSting + "', ";
                i++;
            }
            strCols = strCols.TrimEnd(',', ' ');
            //strVals = strVals.TrimEnd(',', ' ');
            //strCols += ")";
            //strVals += ")";

            //string strQuery = "UPDATE " + strTable + "  SET " + strCols + " VALUES " + strVals + " " + strConstraint;
            string strQuery = "UPDATE " + strTable + "  SET " + strCols + " " + strConstraint;



            try
            {
                //string strQuery = "insert into users (UserName, UserDesignation) values ('MSIRAVIAN', 'Senior Software Engineer')";
                //string strSQLQuery = GetQueryString("INSERT INTO", "SET", strTable, strArrFields, strConstraints);

                objSqlCommand = new SqlCommand(strQuery, ProjectGlobalSetting.myConnection);
                objSqlCommand.Transaction = objSqlTransaction;
                objSqlCommand.ExecuteNonQuery();

                DBErrors.LAST_ERROR_NUMBER = this.iLastErrorNumber;
                DBErrors.LAST_ERROR_STRING = this.strLastErrorString;
            }
            catch (SqlException ex)
            {
                blnSuccess = false;
                DBErrors.LAST_ERROR_NUMBER = ex.Number;
                DBErrors.LAST_ERROR_STRING = "Failed to update " + strTable + " table. " + ex.Message;
                WriteData(DBErrors.LAST_ERROR_NUMBER, DBErrors.LAST_ERROR_STRING); 
            }
            finally
            {
                if (objSqlCommand != null)
                {
                    objSqlCommand.Dispose();
                    objSqlCommand = null;
                }
            }

            return blnSuccess;

        }



        /// <summary>
        /// Delete row(s) from given table where constraint apply.
        /// Warning!!! Be careful about strConstraint parameter. 
        /// If this parameter is set empty string, the entire record from the table will be deleted.
        /// </summary>
        /// <param name="strTable">Table Name.</param>
        /// <param name="strConstraint">Constraint/Condition.</param>
        /// <returns></returns>
        public Boolean DeleteRows(string strTable, string strConstraint)
        {
            Boolean blnSuccess = true;
            SqlCommand objSqlCommand = null;

            //Make query             

            //string strQuery = "UPDATE " + strTable + "  SET " + strCols + " VALUES " + strVals + " " + strConstraint;
            string strQuery = "DELETE FROM " + strTable + " " + strConstraint;

            try
            {
                //string strQuery = "insert into users (UserName, UserDesignation) values ('MSIRAVIAN', 'Senior Software Engineer')";
                //string strSQLQuery = GetQueryString("INSERT INTO", "SET", strTable, strArrFields, strConstraints);

                objSqlCommand = new SqlCommand(strQuery, ProjectGlobalSetting.myConnection);
                objSqlCommand.Transaction = objSqlTransaction;
                objSqlCommand.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                blnSuccess = false;
                this.iLastErrorNumber = DBErrors.LAST_ERROR_NUMBER;
                this.strLastErrorString = "Failed to delete row(s) from " + strTable + " table. " + ex.Message;
                DBErrors.LAST_ERROR_NUMBER = ex.Number;
                DBErrors.LAST_ERROR_STRING = "Failed to delete row(s) from " + strTable + " table. " + ex.Message;
                WriteData(DBErrors.LAST_ERROR_NUMBER, DBErrors.LAST_ERROR_STRING); 
            }
            finally
            {
                if (objSqlCommand != null)
                {
                    objSqlCommand.Dispose();
                    objSqlCommand = null;
                }
            }

            return blnSuccess;

        }


        /// <summary>
        /// Remove all the rows in the table and reset the primary key auto increment index
        /// </summary>
        /// <param name="strTable">Table to be truncated</param>
        /// <returns></returns>
        public Boolean TruncateTable(string strTable)
        {
            Boolean blnSuccess = true;
            SqlCommand objSqlCommand = null;

            //Make query             
            string strQuery = "Truncate table " + strTable;

            try
            {
                //string strQuery = "insert into users (UserName, UserDesignation) values ('MSIRAVIAN', 'Senior Software Engineer')";
                //string strSQLQuery = GetQueryString("INSERT INTO", "SET", strTable, strArrFields, strConstraints);

                objSqlCommand = new SqlCommand(strQuery, objSQLConnection);
                objSqlCommand.Transaction = objSqlTransaction;
                objSqlCommand.ExecuteNonQuery();
                DBErrors.LAST_ERROR_NUMBER = this.iLastErrorNumber;
                DBErrors.LAST_ERROR_STRING = this.strLastErrorString;
            }
            catch (Exception ex)
            {
                blnSuccess = false;
                this.iLastErrorNumber = 1006;
                this.strLastErrorString = "Failed to truncate " + strTable + " table. " + ex.Message;
            }
            finally
            {
                if (objSqlCommand != null)
                {
                    objSqlCommand.Dispose();
                    objSqlCommand = null;
                }
            }

            return blnSuccess;

        }


        /// <summary>
        /// Run anyother query except Select.
        /// </summary>
        /// <param name="strQuery"></param>
        /// <returns>True if query successful else False.</returns>
        public Boolean RunNonSelectQuery(string strQuery)
        {
            Boolean blnSuccess = true;
            SqlCommand objSqlCommand = null;

            //Make query             
            //string strQuery = strQuery;

            try
            {
                objSqlCommand = new SqlCommand(strQuery, objSQLConnection);
                objSqlCommand.Transaction = objSqlTransaction;
                objSqlCommand.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                blnSuccess = false;
                this.iLastErrorNumber = 1006;
                this.strLastErrorString = "Query Failed. [" + strQuery + "] " + ex.Message;
            }
            finally
            {
                if (objSqlCommand != null)
                {
                    objSqlCommand.Dispose();
                    objSqlCommand = null;
                }
            }

            return blnSuccess;

        }



        /// <summary>
        /// Get the maximum value of the provided column/field in a table.
        /// </summary>
        /// <param name="strTable">Table name.</param>
        /// <param name="strField">Field/Column name.</param>
        /// <returns>string containing the maximum value.</returns>
        public string GetMaxValue(string strTable, string strField)
        {
            return this.GetFieldsValuesTable(strTable, new string[] { "Max(" + strField + ")" }, "").Rows[0].ItemArray[0].ToString();
        }



        /// <summary>
        /// Checks if given value belonging to the given table's column/field exists or not.
        /// </summary>
        /// <param name="strTable">Table Name</param>
        /// <param name="strField">Table Field</param>
        /// <param name="strFieldValue">Feild value required to be checked.</param>
        /// <returns>True if exists else False.</returns>
        public Boolean IsExist(string strTable, string strField, string strFieldValue)
        {
            string strCount = this.GetFieldsValuesTable(strTable, new string[] { "Count(" + strField + ")" }, " Where " + strField + "= '" + strFieldValue + "'").Rows[0].ItemArray[0].ToString();
            if (strCount.Equals("0"))
                return false;
            else
                return true;
        }



        /// <summary>
        /// Checks if given value belonging to the given table's column/field exists or not.
        /// </summary>
        /// <param name="strTable">Table Name</param>
        /// <param name="strField">Table Field</param>
        /// <param name="strFieldValue">Feild value required to be checked.</param>
        /// <param name="strCondition">Condition/Constraint</param>
        /// <returns>True if exists else False.</returns>
        public Boolean IsExist(string strTable, string strField, string strFieldValue, string strCondition)
        {
            string strCount = this.GetFieldsValuesTable(strTable, new string[] { "Count(" + strField + ")" }, " Where " + strField + "= '" + strFieldValue + "' and " + strCondition).Rows[0].ItemArray[0].ToString();
            if (strCount.Equals("0"))
                return false;
            else
                return true;
        }
        public DataTable GetFieldsValuesTableNewWOFrom(string strTable, string[] strArrFields, string strConstraints)
        {
            DataTable dtRetTable = new DataTable();

            string strSQLQuery = GetQueryString("SELECT", "", strTable, strArrFields, strConstraints);

            try
            {
                objSqlDataAdapter = new SqlDataAdapter(strSQLQuery, objSQLConnection);
                objSqlCommandBuilder = new SqlCommandBuilder(objSqlDataAdapter);
                objSqlDataAdapter.Fill(dtRetTable);

                DBErrors.LAST_ERROR_NUMBER = this.iLastErrorNumber;
                DBErrors.LAST_ERROR_STRING = this.strLastErrorString;
            }
            catch (SqlException ex)
            {
                //  objSqlTransaction.Rollback();
                DBErrors.LAST_ERROR_NUMBER = ex.Number;

                DBErrors.LAST_ERROR_STRING = "Failed to populate data table. " + ex.Message;
            }

            return dtRetTable;
        }
        public DataTable InsertRowProc(SqlCommand strProcName)
        {
            DataTable dtRetTable = new DataTable();

            //    string strSQLQuery = strProcName;

            try
            {

                // SqlCommand sqlCmd=new SqlCommand();
                //   Dim sqlCmd As New SqlCommand
                //  sqlCmd.CommandText = strProcName;
                strProcName.Transaction = objSqlTransaction;
                objSqlDataAdapter = new SqlDataAdapter(strProcName.CommandText, ProjectGlobalSetting.myConnection);

                objSqlDataAdapter.SelectCommand = strProcName;
                objSqlDataAdapter.SelectCommand.CommandTimeout = 600;
                objSqlDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                objSqlDataAdapter.SelectCommand.Connection = ProjectGlobalSetting.myConnection;
                //  objSqlCommandBuilder = new SqlCommandBuilder(objSqlDataAdapter);
                objSqlDataAdapter.Fill(dtRetTable);

                DBErrors.LAST_ERROR_NUMBER = this.iLastErrorNumber;
                DBErrors.LAST_ERROR_STRING = this.strLastErrorString;
            }
            catch (SqlException ex)
            {
                //  objSqlTransaction.Rollback();
                DBErrors.LAST_ERROR_NUMBER = ex.Number;

                DBErrors.LAST_ERROR_STRING = "Failed to populate data table. " + ex.Message;
            }

            return dtRetTable;


        }
        public DataTable InsertRowProcWithoutTransaction(SqlCommand strProcName)
        {
            DataTable dtRetTable = new DataTable();

            //    string strSQLQuery = strProcName;

            try
            {

                // SqlCommand sqlCmd=new SqlCommand();
                //   Dim sqlCmd As New SqlCommand
                //  sqlCmd.CommandText = strProcName;
                //strProcName.Transaction = objSqlTransaction;
                objSqlDataAdapter = new SqlDataAdapter(strProcName.CommandText, ProjectGlobalSetting.myConnection);

                objSqlDataAdapter.SelectCommand = strProcName;
                objSqlDataAdapter.SelectCommand.CommandTimeout = 600;
                objSqlDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                objSqlDataAdapter.SelectCommand.Connection = ProjectGlobalSetting.myConnection;
                //  objSqlCommandBuilder = new SqlCommandBuilder(objSqlDataAdapter);
                objSqlDataAdapter.Fill(dtRetTable);

                DBErrors.LAST_ERROR_NUMBER = this.iLastErrorNumber;
                DBErrors.LAST_ERROR_STRING = this.strLastErrorString;
            }
            catch (SqlException ex)
            {
                //  objSqlTransaction.Rollback();
                DBErrors.LAST_ERROR_NUMBER = ex.Number;

                DBErrors.LAST_ERROR_STRING = "Failed to populate data table. " + ex.Message;
            }

            return dtRetTable;


        }

    }//class end.
}
