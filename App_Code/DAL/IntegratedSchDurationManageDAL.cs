using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;

/// <summary>
/// Summary description for IntegratedSchDurationManageDAL
/// </summary>
public class IntegratedSchDurationManageDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    #endregion

    #region CONSTRUCTOR
    public IntegratedSchDurationManageDAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    #endregion

    #region PUBLIC METHODS
    public void SaveScheduleDuration(string BtnText, string txtCon, string txtAR, string entityCode)
    {
        string sql = "";
        string status = "";
        OleDbCommand cmd = null;
        try
        {
            if (BtnText.Equals("Save"))
            {
                sql = "INSERT INTO ENTITY_INTEGRATEDSCHDURATION(AR_R_UNIT,R_CONSULT_UNIT,ENTITYCODE) VALUES(?,?,?)";
            }
            else
            {
                sql = "UPDATE ENTITY_INTEGRATEDSCHDURATION SET AR_R_UNIT=?,R_CONSULT_UNIT=? WHERE ENTITYCODE=?";
            }
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@AR_R_UNIT", txtAR);
            cmd.Parameters.AddWithValue("@R_CONSULT_UNIT", txtCon);
            cmd.Parameters.AddWithValue("@ENTITYCODE", entityCode);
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
            if (cmd != null)
            {
                cmd.Dispose();
            }
        }
    }

    public DataTable CreateIntegratedSchDurationCache(string entitycode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;
        try
        {
            string selectQry = "SELECT (AR_R_UNIT + '|' + R_CONSULT_UNIT) DURATION FROM ENTITY_INTEGRATEDSCHDURATION WHERE ENTITYCODE=?";
            cmd = new OleDbCommand(selectQry, conn);
            cmd.Parameters.AddWithValue("@vENTITYCODE", entitycode);
            da = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            da.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (da != null)
            {
                da.Dispose();
            }
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable FillGrid()
    {
        OleDbDataAdapter da = null;
        DataTable dt = null;
        try
        {
            string selectQry = "SELECT b.ENTITYNAME,a.ENTITYCODE,a.AR_R_UNIT,a.R_CONSULT_UNIT FROM ENTITY_INTEGRATEDSCHDURATION a,HSENTITY_VIEW b WHERE a.ENTITYCODE=b.ENTITYCODE ORDER BY LOWER(ENTITYNAME)";
            da = new OleDbDataAdapter(selectQry, conn);
            dt = new DataTable();
            da.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (da != null)
            {
                da.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }
    #endregion
}
