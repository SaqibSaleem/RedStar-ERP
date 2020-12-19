using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace DBConnect.Models.DL.DataAccess
{
    public class DBHandler
    {
        private string strDBServer;
        private string strDBName;
        private string strDBUser;
        private string strDBPasword;
        private string strLastError = "";

        IDataAccess objIDataAccess = null;

        public DBHandler()
        {
            objIDataAccess = new MSSQLDBHandler();
            //objIDataAccess = FrtErp.Core.Utils.ObjectFactory.CreateObject("MSSQLDBHandler, FrtErp.Core.DataAccess") as IDataAccess;
            //InitDBSession("192.168.3.36", "frterp", "sa", "admin");

        }

        public DBHandler(string strDBServer, string strDatabaseName, string strUser, string strPassword)
        {
            InitDBSession(strDBServer, strDatabaseName, strUser, strPassword);

        }


        /// <summary>
        /// Start new DB Session. Overwritten function.
        /// </summary>
        /// <param name="strDBServer"></param>
        /// <param name="strDatabaseName"></param>
        /// <param name="strUser"></param>
        /// <param name="strPassword"></param>
        public Boolean InitDBSession(string strDBServer, string strDatabaseName, string strUser, string strPassword)
        {

            //objIDataAccess = FrtErp.Core.Utils.ObjectFactory.CreateObject("MSSQLDBHandler, FrtErp.Core.DataAccess") as IDataAccess;


            objIDataAccess = new MSSQLDBHandler();

            if (objIDataAccess.InitDBSession(strDBServer, strDatabaseName, strUser, strPassword))
            {
                this.strDBServer = strDBServer;
                this.strDBName = strDatabaseName;
                this.strDBUser = strUser;
                this.strDBPasword = strPassword;
                return true;
            }
            else
            {
                return false;
            }

        }

        /// <summary>
        /// Start new DB Session. Overwritten function.
        /// </summary>
        public Boolean InitDBSession()
        {


            if (this.strDBServer != null)
            {
                return InitDBSession(this.strDBServer, this.strDBName, this.strDBUser, this.strDBPasword);
            }
            else
            {

                //InitDBSession(Common.strDBHost, Common.strDBName, Common.strDBUser, Common.strDBPassword);
                objIDataAccess = new MSSQLDBHandler();
                return objIDataAccess.InitDBSession(Common.strLocalDBHost, Common.strLocalDBName, Common.strLocalDBUser, Common.strLocalDBPassword);
            }
        }

    
        /// <summary>
        /// End DB Session.
        /// </summary>
        /// <returns></returns>
        public void EndDBSession()
        {
            objIDataAccess.EndDBSession();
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
            // if (this.InitDBSession())
            // {
            objIDataAccess = new MSSQLDBHandler();
            dtRetTable = objIDataAccess.GetFieldsValuesTable(strTable, strArrFields, strConstraints);
            //   this.EndDBSession();
            //}
            return dtRetTable;

        }
        /// <summary>
        /// Get the fields values in the form of a Data Reader.
        /// </summary>
        /// <param name="strTable">Database Table Name, from where fields are being taken.</param>
        /// <param name="strArrFields">Fields names in the form of string array.</param>
        /// <param name="strConstraints">Constraints/Conditions. If there is no query constraint/condition, pass empty string.</param>
        /// <returns>DataTable containing the required fields values.</returns>
        public SqlDataReader GetFieldsValuesTableTransaction(string strTable, string[] strArrFields, string strConstraints)
        {
            
            // if (this.InitDBSession())
            // {
            objIDataAccess = new MSSQLDBHandler();
            SqlDataReader dtRetTable = objIDataAccess.GetFieldsValuesTableTransaction(strTable, strArrFields, strConstraints);
            //   this.EndDBSession();
            //}
            return dtRetTable;

        }
      
        /// <summary>
        /// Get the Max field value in the form of a Int.
        /// </summary>
        /// <param name="strTable">Database Table Name, from where fields are being taken.</param>
        /// <param name="strArrFields">Fields names in the form of string array.</param>
        /// <param name="strConstraints">Constraints/Conditions. If there is no query constraint/condition, pass empty string.</param>
        /// <returns>DataTable containing the required fields values.</returns>
        public Int64 GetMaxValueScalar(string strTable, string[] strArrFields, string strConstraints)
        {

            // if (this.InitDBSession())
            // {
            objIDataAccess = new MSSQLDBHandler();
            return objIDataAccess.GetMaxValueScalar(strTable, strArrFields, strConstraints);
            //   this.EndDBSession();
            //}
            

        }

        /// <summary>
        /// get the Max field value in the form of a Int with DB connestion
        /// </summary>
        /// <param name="strTable"></param>
        /// <param name="strArrFields"></param>
        /// <param name="strConstraints"></param>
        /// <returns></returns>
        public Int64 GetMaxValueScalarNew(string strTable, string[] strArrFields, string strConstraints)
        {
            Int64 intMaxValue = 0;
            if (this.InitDBSession())
            {
                intMaxValue = objIDataAccess.GetMaxValueScalar(strTable, strArrFields, strConstraints);
                this.EndDBSession();
            }
            return intMaxValue;
        }

        /// <summary>
        /// Get the fields values in the form of a dataTable with database connection open and close.
        /// </summary>
        /// <param name="strTable"></param>
        /// <param name="strArrFields"></param>
        /// <param name="strConstraints"></param>
        /// <returns></returns>
        public DataTable GetFieldsValuesTableNew(string strTable, string[] strArrFields, string strConstraints)
        {
            DataTable dtRetTable = new DataTable();
           // if (this.InitDBSession())
          //  {
            objIDataAccess = new MSSQLDBHandler();
               dtRetTable = objIDataAccess.GetFieldsValuesTable(strTable, strArrFields, strConstraints);
          //     this.EndDBSession();
           // }
            return dtRetTable;
        }

        /// <summary>
        /// Get the fields values in the form of a dataTable with database connection open and close.
        /// </summary>
        /// <param name="strTable"></param>
        /// <param name="strArrFields"></param>
        /// <param name="strConstraints"></param>
        /// <returns></returns>
        public DataTable GetFieldsValuesTableWithStPrc(SqlCommand strTable)
        {
            DataTable dtRetTable = new DataTable();
        //    if (this.InitDBSession())
          //  {
            objIDataAccess = new MSSQLDBHandler();
                dtRetTable = objIDataAccess.GetFieldsValuesTableWithStPrc(strTable);
                //this.EndDBSession();
          //  }
            return dtRetTable;
        }
        public DataSet GetFieldsValuesTableWithStPrcWtihDataSet(SqlCommand strTable)
        {
            DataSet dtRetTable = new DataSet();
            //    if (this.InitDBSession())
            //  {
            objIDataAccess = new MSSQLDBHandler();
            dtRetTable = objIDataAccess.GetFieldsValuesTableWithStPrcWtihDataSet(strTable);
            //this.EndDBSession();
            //  }
            return dtRetTable;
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
            Boolean blnRetVal = false;
            //   if (this.InitDBSession())
            //  {
            blnRetVal = objIDataAccess.InsertRow(strTable, strArrFields, strArrValues);
            //     this.EndDBSession();
            // }
            return blnRetVal;
        }

        /// <summary>
        /// Insert a new row with picture in the given table.
        /// </summary>
        /// <param name="strTable">Table Name</param>
        /// <param name="strArrFields"> Fields array to be inserted as new row.</param>
        /// <param name="strArrValues">Values array for each field.</param>
        /// <returns>Returns true if Insertion operation is successfull else false.</returns>
        public Boolean InsertRowPicture(string pStrMemberPersonalId, byte[] pBtrPictureDate, string pStrStatus, string pStrCreatedDate, string pStrUserId, string pStrRecordStatus, string pStrBranchId)
        {
            Boolean blnRetVal = false;
            //   if (this.InitDBSession())
            //  {
            blnRetVal = objIDataAccess.InsertRowPicture(pStrMemberPersonalId, pBtrPictureDate, pStrStatus, pStrCreatedDate, pStrUserId, pStrRecordStatus, pStrBranchId);
            //     this.EndDBSession();
            // }
            return blnRetVal;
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
            Boolean blnRetVal = false;
            //   if (this.InitDBSession())
            //  {
            blnRetVal = objIDataAccess.UpdateRowPicture(pStrMemberPersonalId, pBtrPictureDate, pStrStatus, pStrCreatedDate, pStrUserId, pStrRecordStatus, pStrSinkStatus);
            //     this.EndDBSession();
            // }
            return blnRetVal;
        }

        /// <summary>
        /// Insert a new row with guest picture in the given table.
        /// </summary>
        /// <param name="strTable">Table Name</param>
        /// <param name="strArrFields"> Fields array to be inserted as new row.</param>
        /// <param name="strArrValues">Values array for each field.</param>
        /// <returns>Returns true if Insertion operation is successfull else false.</returns>
        public Boolean InsertRowGuestPicture(string pStrGuestId, byte[] pBtrPictureDate, string pStrStatus, string pStrCreatedDate, string pStrUserId, string pStrRecordStatus, string pStrBranchId)
        {
            Boolean blnRetVal = false;
            //   if (this.InitDBSession())
            //  {
            blnRetVal = objIDataAccess.InsertRowGuestPicture(pStrGuestId, pBtrPictureDate, pStrStatus, pStrCreatedDate, pStrUserId, pStrRecordStatus, pStrBranchId);
            //     this.EndDBSession();
            // }
            return blnRetVal;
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
            Boolean blnRetVal = false;
            //if (this.InitDBSession())
            //{
            blnRetVal = objIDataAccess.UpdateRow(strTable, strArrFields, strArrValues, strConstraint);
            //    this.EndDBSession();
            //}
            return blnRetVal;
        }



        /// <summary>
        /// Delete row(s) from given table where constraint apply.
        /// Warning!!! Be careful about strConstraint parameter. 
        /// If this parameter is set empty string, the entire record fro the table will be deleted.
        /// </summary>
        /// <param name="strTable">Table Name.</param>
        /// <param name="strConstraint">Constraint/Condition.</param>
        /// <returns></returns>
        public Boolean DeleteRows(string strTable, string strConstraint)
        {
            Boolean blnRetVal = false;
            //if (this.InitDBSession())
            //{
                blnRetVal = objIDataAccess.DeleteRows(strTable, strConstraint);
            //    this.EndDBSession();
            //}
            return blnRetVal;
        }


        /// <summary>
        /// Remove all the rows in the table and reset the primary key auto increment index
        /// </summary>
        /// <param name="strTable">Table to be truncated</param>
        /// <returns></returns>
        public Boolean TruncateTable(string strTable)
        {
            Boolean blnRetVal = false;
            blnRetVal = objIDataAccess.TruncateTable(strTable);
            return blnRetVal;
        }



        /// <summary>
        /// Run anyother query except Select.
        /// </summary>
        /// <param name="strQuery"></param>
        /// <returns>True if query successful else False.</returns>
        public Boolean RunNonSelectQuery(string strQuery)
        {
            Boolean blnRetVal = false;
           // if (this.InitDBSession())
           // {
                blnRetVal = objIDataAccess.RunNonSelectQuery(strQuery);
          //      this.EndDBSession();
           // }
            return blnRetVal;
        }



        /// <summary>
        /// Get the maximum value of the provided column/field in a table without dbhandler
        /// </summary>
        /// <param name="strTable">Table name.</param>
        /// <param name="strField">Field/Column name.</param>
        /// <returns>string containing the maximum value.</returns>
        public string GetMaxValue(string strTable, string strField)
        {
            string strRetVal = "";
            //if (this.InitDBSession())
            //{
            strRetVal = objIDataAccess.GetMaxValue(strTable, strField);
             //   this.EndDBSession();
            //}
            return strRetVal;
        }
        /// <summary>
        /// Get the Image value of the provided column/field in a table.
        /// </summary>
        /// <param name="strTable">Table name.</param>
        /// <param name="strField">Field/Column name.</param>
        /// <returns>string containing the maximum value.</returns>
        public byte[] GetImageScalar(string strTable, string[] strArrFields, string strConstraints)
        {
            
           this.InitDBSession();
           return objIDataAccess.GetImageScalar(strTable,strArrFields, strConstraints);
           this.EndDBSession();
           
        }
          //byte[] GetImageScalar(string strTable, string[] strArrFields, string strConstraints)
        /// <summary>
        /// Checks if given value belonging to the given table's column/field exists or not.
        /// </summary>
        /// <param name="strTable">Table Name</param>
        /// <param name="strField">Table Field</param>
        /// <param name="strFieldValue">Feild value required to be checked.</param>
        /// <returns>True if exists else False.</returns>
        public Boolean IsExist(string strTable, string strField, string strFieldValue)
        {
            this.InitDBSession();
            Boolean blnRetVal = objIDataAccess.IsExist(strTable, strField, strFieldValue);
            this.EndDBSession();
            return blnRetVal;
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
            this.InitDBSession();
            Boolean blnRetVal = objIDataAccess.IsExist(strTable, strField, strFieldValue, strCondition);
            this.EndDBSession();
            return blnRetVal;
        }

        public void BeginSqlTransaction()
        {
             

            objIDataAccess.BeginSqlTransaction();
           
        }
        public void RollbackTransaction()
        {

           objIDataAccess.RollbackTransaction();

        }
        public void CommitTransaction()
        {

            objIDataAccess.CommitTransaction();

        }
        public DataTable GetFieldsValuesTableNewWOFrom(string strTable, string[] strArrFields, string strConstraints)
        {
            DataTable dtRetTable = new DataTable();
            if (this.InitDBSession())
            {
                dtRetTable = objIDataAccess.GetFieldsValuesTableNewWOFrom(strTable, strArrFields, strConstraints);
                this.EndDBSession();
            }
            return dtRetTable;
        }

        public DataTable InsertRowProc(SqlCommand strTable)
        {
            DataTable dtRetTable = new DataTable();

            dtRetTable = objIDataAccess.InsertRowProc(strTable);
            return dtRetTable;
        }
        public DataTable InsertRowProcWithoutTransaction(SqlCommand strTable)
        {
            DataTable dtRetTable = new DataTable();

            dtRetTable = objIDataAccess.InsertRowProcWithoutTransaction(strTable);
            return dtRetTable;
        }
    }
}
