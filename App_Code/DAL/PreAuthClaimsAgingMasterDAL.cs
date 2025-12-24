using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Data.OleDb;

/// <summary>
/// Summary description for PreAuthClaimsAgingMasterDAL
/// </summary>
public class PreAuthClaimsAgingMasterDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    #endregion

    #region CONSTRUCTOR
    public PreAuthClaimsAgingMasterDAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PUBLIC METHODS
    public void SaveAging(PAYER_AGINGMASTER ObjPayBO)
    {
        OleDbCommand cmd = null;
        string query = "";
        try
        {
            if (ObjPayBO.Type == "Save")
            {
                query = " INSERT INTO PAYER_AGINGMASTER(PRE_GREEN,PRE_PINK,PRE_ORANGE,PRE_RED,CLA_GREEN,CLA_PINK,CLA_ORANGE,CLA_RED,EPAY_GREEN,EPAY_PINK,EPAY_ORANGE,EPAY_RED,ENTITYCODE) VALUES(?,?,?,?,?,?,?,?,?,?,?,?,?) ";
            }
            else
            {
                query = " UPDATE PAYER_AGINGMASTER SET PRE_GREEN=?,PRE_PINK=?,PRE_ORANGE=?,PRE_RED=?,CLA_GREEN=?,CLA_PINK=?,CLA_ORANGE=?,CLA_RED=?,EPAY_GREEN=?,EPAY_PINK=?,EPAY_ORANGE=?,EPAY_RED=? WHERE ENTITYCODE =?";
            }
            cmd = new OleDbCommand(query, conn);
            cmd.Parameters.AddWithValue("vPRE_GREEN", ObjPayBO.Pre_Green);
            cmd.Parameters.AddWithValue("vPRE_PINK", ObjPayBO.Pre_Pink);
            cmd.Parameters.AddWithValue("vPRE_ORANGE", ObjPayBO.Pre_Orange);
            cmd.Parameters.AddWithValue("vPRE_RED", ObjPayBO.Pre_Orange);
            cmd.Parameters.AddWithValue("vCLA_GREEN", ObjPayBO.Cla_Green);
            cmd.Parameters.AddWithValue("vCLA_PINK", ObjPayBO.Cla_Pink);
            cmd.Parameters.AddWithValue("vCLA_ORANGE", ObjPayBO.Cla_Orange);
            cmd.Parameters.AddWithValue("vCLA_RED", ObjPayBO.Cla_Orange);
            cmd.Parameters.AddWithValue("vEPAY_GREEN", ObjPayBO.Epay_Green);
            cmd.Parameters.AddWithValue("vEPAY_PINK", ObjPayBO.Epay_Pink);
            cmd.Parameters.AddWithValue("vEPAY_ORANGE", ObjPayBO.Epay_Orange);
            cmd.Parameters.AddWithValue("vEPAY_RED", ObjPayBO.Epay_Orange);
            cmd.Parameters.AddWithValue("ventitycode", ObjPayBO.Entitycode);

            conn.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (cmd != null) { cmd.Dispose(); }
        }
    }

    public DataTable Fillagingdata(PAYER_AGINGMASTER ObjPayBO)
    {
        OleDbCommand cmd = null;
        DataTable dt = new DataTable();
        OleDbDataAdapter ada = null;
        string query = "";
        try
        {
            query = "SELECT CAST(PRE_GREEN as int)PRE_GREEN,CAST(PRE_PINK as int)PRE_PINK,CAST(PRE_ORANGE as int)PRE_ORANGE,CAST(PRE_RED as int)PRE_RED,CAST(CLA_GREEN as int)CLA_GREEN,CAST(CLA_PINK as int)CLA_PINK,CAST(CLA_ORANGE as int)CLA_ORANGE,CAST(CLA_RED as int)CLA_RED,CAST(EPAY_GREEN as int)EPAY_GREEN,CAST(EPAY_PINK as int)EPAY_PINK ,CAST(EPAY_ORANGE as int)EPAY_ORANGE,CAST(EPAY_RED as int)EPAY_RED FROM PAYER_AGINGMASTER WHERE ENTITYCODE= ?";
            cmd = new OleDbCommand(query, conn);
            cmd.Parameters.AddWithValue("ventitycode", ObjPayBO.Entitycode);
            ada = new OleDbDataAdapter(cmd);
            ada.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (ada != null) { ada.Dispose(); }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public void GetAgingMaster(string entitycode)
    {
        DataTable dt = new DataTable();
        OleDbDataAdapter da;

        string selectQry = "select * from PAYER_AGINGMASTER where ENTITYCODE=?";
        OleDbCommand cmd = new OleDbCommand(selectQry, conn);
        cmd.Parameters.AddWithValue("@entitycode", entitycode);
        da = new OleDbDataAdapter(cmd);
        try
        {
            da.Fill(dt);
            string cachekey = entitycode + "EnableAgingMaster";
            if (dt.Rows.Count > 0)
            {
                HttpRuntime.Cache.Insert(cachekey, "Y", null, DateTime.Now.AddDays(1), TimeSpan.Zero);
                string cachekey1 = entitycode + "_AgingMaster";
                HttpRuntime.Cache.Insert(cachekey1, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
            }
            else
            {
                HttpRuntime.Cache.Insert(cachekey, "N", null, DateTime.Now.AddDays(1), TimeSpan.Zero);
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            cmd.Dispose();
            dt.Dispose();
            da.Dispose();
        }
    }
    #endregion
}
