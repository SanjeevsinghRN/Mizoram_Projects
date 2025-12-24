using System;
using System.Data;
using System.Data.OleDb;
using System.Configuration;

/// <summary>
/// Summary description for PayerReferalTypeMasterDAL
/// </summary>
public class PayerReferalTypeMasterDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    #endregion

    #region CONSTRUCTOR
    public PayerReferalTypeMasterDAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PUBLIC METHODS
    public void InsertReferalType(string entitycode, string referaltype, string userid)
    {
        //try
        //{
        //    string sql = "INSERT INTO MASTER_REFERAL_TYPE_TABLE(ENTITY_CODE,REFERAL_TYPE,CREATED_BY,CREATED_ON) VALUES(?,?,?,?)";
        //    OleDbCommand cmd = new OleDbCommand(sql, conn);
        //    cmd.Parameters.AddWithValue("vReferalType", referaltype);
        //    cmd.Parameters.AddWithValue("vEntitycode", entitycode);
        //    cmd.Parameters.AddWithValue("vCreatedBy", userid);
        //    cmd.Parameters.AddWithValue("vCreatedOn", DateTime.Now);

        //    conn.Open();
        //    cmd.ExecuteNonQuery();
        //    conn.Close();
        //}
        //catch (Exception ex)
        //{
        //    throw ex;
        //}
        //finally
        //{
        //    if (conn.State != ConnectionState.Closed)
        //    {
        //        conn.Close();
        //    }
        //    if (cmd != null) { cmd.Dispose(); }
        //}
    }


    #endregion

}
