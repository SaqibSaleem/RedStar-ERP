using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.SqlClient;
namespace DBConnect.Models.DL.DataAccess
{
    public interface IDataAccess
    {
        /// <summary>
        /// Database Server Name
        /// </summary>
        //string strServer;

        /// <summary>
        /// Database Name
        /// </summary>
        //string strDataBaseName;

        /// <summary>
        /// Database User Name
        /// </summary>
        //string strUserName;

        /// <summary>
        /// Database Password
        /// </summary>
        //string strPassword;

        Boolean InitDBSession(string strServer, string strDataBaseName, string strUserName, string strPassword);
        SqlConnection InitDBSessionNew(string strServer, string strDataBaseName, string strUserName, string strPassword);

        /// <summary>
        /// Get the fields values in the form of a DataTable.
        /// </summary>
        /// <param name="strTable">Database Table Name, from where fields are being taken.</param>
        /// <param name="strArrFields">Fields names in the form of string array.</param>
        /// <param name="strConstraints">Constraints/Conditions. If there is no query constraint/condition, pass empty string.</param>
        /// <returns>DataTable containing the required fields values.</returns>
        DataTable GetFieldsValuesTable(string strTable, string[] strArrFields, string strConstraints);

        /// <summary>
        /// Get the fields values in the form of a DataTable.
        /// </summary>
        /// <param name="strTable">Database Table Name, from where fields are being taken.</param>
        /// <param name="strArrFields">Fields names in the form of string array.</param>
        /// <param name="strConstraints">Constraints/Conditions. If there is no query constraint/condition, pass empty string.</param>
        /// <returns>DataTable containing the required fields values.</returns>
        SqlDataReader GetFieldsValuesTableTransaction(string strTable, string[] strArrFields, string strConstraints);


        /// <summary>
        /// Get the Max field value in the form of a Int.
        /// </summary>
        /// <param name="strTable">Database Table Name, from where fields are being taken.</param>
        /// <param name="strArrFields">Fields names in the form of string array.</param>
        /// <param name="strConstraints">Constraints/Conditions. If there is no query constraint/condition, pass empty string.</param>
        /// <returns>DataTable containing the required fields values.</returns>
        Int64 GetMaxValueScalar(string strTable, string[] strArrFields, string strConstraints);

        /// <summary>
        /// Get the fields values in string array form.
        /// </summary>
        /// <param name="strTable">Database Table Name, from where fields are being taken.</param>
        /// <param name="strArrFields">Fields names in the form of string array.</param>
        /// <param name="strConstraints">Constraints/Conditions. If there is no query constraint/condition, pass empty string.</param>
        /// <returns>Two dimentional string array containing the required fields values. Format is strArrFieldValues[row][column]</returns>
        string[][] GetFieldsValuesArray(string strTable, string[] strArrFields, string strConstraints);

        /// <summary>
        /// Get the fields values in string array form.
        /// </summary>
        /// <param name="strTable">Database Table Name, from where fields are being taken.</param>
        /// <param name="strArrFields">Fields names in the form of string array.</param>
        /// <param name="strConstraints">Constraints/Conditions. If there is no query constraint/condition, pass empty string.</param>
        /// <returns>Two dimentional string array containing the required fields values. Format is strArrFieldValues[row][column]</returns>
        DataTable GetFieldsValuesTableWithStPrc(SqlCommand strTable);

        DataSet GetFieldsValuesTableWithStPrcWtihDataSet(SqlCommand strTable);


        /// <summary>
        /// Get the fields values in string array form.
        /// </summary>
        /// <param name="strTable">Database Table Name, from where fields are being taken.</param>
        /// <param name="strArrFields">Fields names in the form of string array.</param>
        /// <param name="strConstraints">Constraints/Conditions. If there is no query constraint/condition, pass empty string.</param>
        /// <returns>Two dimentional string array containing the required fields values. Format is strArrFieldValues[row][column]</returns>
        byte[] GetImageScalar(string strTable, string[] strArrFields, string strConstraints);

        
        /// <summary>
        /// Insert a new row in the given table.
        /// </summary>
        /// <param name="strTable">Table Name</param>
        /// <param name="strArrFields"> Fields array to be inserted as new row.</param>
        /// <param name="strArrValues">Values array for each field.</param>
        /// <returns>Returns true if Insertion operation is successfull else false.</returns>
        Boolean InsertRow(string strTable, string[] strArrFields, string[] strArrValues);

        /// <summary>
        /// Insert a new row with picture in the given table.
        /// </summary>
        /// <param name="strTable">Table Name</param>
        /// <param name="strArrFields"> Fields array to be inserted as new row.</param>
        /// <param name="strArrValues">Values array for each field.</param>
        /// <returns>Returns true if Insertion operation is successfull else false.</returns>
        Boolean InsertRowPicture(string pStrMemberPersonalId, byte[] pBtrPictureDate, string pStrStatus, string pStrCreatedDate, string pStrUserId, string pStrRecordStatus, string pStrBranchId);


        /// <summary>
        /// Insert a new row with guest picture in the given table.
        /// </summary>
        /// <param name="strTable">Table Name</param>
        /// <param name="strArrFields"> Fields array to be inserted as new row.</param>
        /// <param name="strArrValues">Values array for each field.</param>
        /// <returns>Returns true if Insertion operation is successfull else false.</returns>
        Boolean UpdateRowPicture(string pStrMemberPersonalId, byte[] pBtrPictureDate, string pStrStatus, string pStrCreatedDate, string pStrUserId, string pStrRecordStatus, string pStrSinkStatus);


        /// <summary>
        /// Insert a new row with guest picture in the given table.
        /// </summary>
        /// <param name="strTable">Table Name</param>
        /// <param name="strArrFields"> Fields array to be inserted as new row.</param>
        /// <param name="strArrValues">Values array for each field.</param>
        /// <returns>Returns true if Insertion operation is successfull else false.</returns>
        Boolean InsertRowGuestPicture(string pStrGuestId, byte[] pBtrPictureDate, string pStrStatus, string pStrCreatedDate, string pStrUserId, string pStrRecordStatus, string pStrBranchId);
       

        /// <summary>
        /// Update table according to the provided constraint. If there is no constraint insert empty string in the strConstraint parameter.
        /// </summary>
        /// <param name="strTable">Table Name</param>
        /// <param name="strArrFields">Fields array to be updated.</param>
        /// <param name="strArrValues">New values array.</param>
        /// <param name="strConstraint">Constraints or criteria to update the table. If there is no constraint insert empty string.</param>
        /// <returns>Tru if update successfull else false.</returns>       
        Boolean UpdateRow(string strTable, string[] strArrFields, string[] strArrValues, string strConstraint);



        /// <summary>
        /// Delete row(s) from given table where constraint apply.
        /// Warning!!! Be careful about strConstraint parameter. 
        /// If this parameter is set empty string, the entire record fro the table will be deleted.
        /// </summary>
        /// <param name="strTable">Table Name.</param>
        /// <param name="strConstraint">Constraint/Condition.</param>
        /// <returns></returns>
        Boolean DeleteRows(string strTable, string strConstraint);



        /// <summary>
        /// Remove all the rows in the table and reset the primary key auto increment index
        /// </summary>
        /// <param name="strTable">Table to be truncated</param>
        /// <returns></returns>
        Boolean TruncateTable(string strTable);



        /// <summary>
        /// Run anyother query except Select.
        /// </summary>
        /// <param name="strQuery"></param>
        /// <returns>True if query successful else False.</returns>
        Boolean RunNonSelectQuery(string strQuery);



        /// <summary>
        /// Get the maximum value of the provided column/field in a table.
        /// </summary>
        /// <param name="strTable">Table name.</param>
        /// <param name="strField">Field/Column name.</param>
        /// <returns>string containing the maximum value.</returns>
        string GetMaxValue(string strTable, string strField);



        /// <summary>
        /// Checks if given value belonging to the given table's column/field exists or not.
        /// </summary>
        /// <param name="strTable">Table Name</param>
        /// <param name="strField">Table Field</param>
        /// <param name="strFieldValue">Feild value required to be checked.</param>
        /// <returns>True if exists else False.</returns>
        Boolean IsExist(string strTable, string strField, string strFieldValue);



        /// <summary>
        /// Checks if given value belonging to the given table's column/field exists or not.
        /// </summary>
        /// <param name="strTable">Table Name</param>
        /// <param name="strField">Table Field</param>
        /// <param name="strFieldValue">Feild value required to be checked.</param>
        /// <param name="strCondition">Condition/Constraint</param>
        /// <returns>True if exists else False.</returns>
        Boolean IsExist(string strTable, string strField, string strFieldValue, string strCondition);


        /// <summary>
        /// End DB Session.
        /// </summary>
        /// <returns></returns>
        void EndDBSession();

        /// <summary>
        /// Begin Transaction.
        /// </summary>
        /// <returns></returns>
        void BeginSqlTransaction();
        /// <summary>
        /// Rollback Transaction.
        /// </summary>
        /// <returns></returns>
        void RollbackTransaction();
        /// <summary>
        /// Commit Transaction.
        /// </summary>
        /// <returns></returns>
        void CommitTransaction();
        DataTable GetFieldsValuesTableNewWOFrom(string strTable, string[] strArrFields, string strConstraints);
        DataTable InsertRowProc(SqlCommand strTable);
        DataTable InsertRowProcWithoutTransaction(SqlCommand strTable);
    }
}
