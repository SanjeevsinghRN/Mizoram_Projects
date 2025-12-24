using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;

/// <summary>
/// Summary description for MasterPenalityDal
/// </summary>
public class PenaltyMasterDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    #endregion

    #region CONSTRUCTOR
    public PenaltyMasterDAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PUBLIC METHODS

    public void DeletePenaltyRecord(MasterPenalityBO objpanBO)
    {
        OleDbCommand cmd = null;
        string sql = "";
        try
        {
            sql = "DELETE FROM MASTERPENALTY WHERE POLICYID=? AND ENTITYCODE=? AND DELAYSTARTRANGE=? ";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vPOLICYID", objpanBO.POLICYID);
            cmd.Parameters.AddWithValue("@vENTITYCODE", objpanBO.ENTITYCODE);
            cmd.Parameters.AddWithValue("@vDELAYSTARTRANGE", objpanBO.DELAYSTARTRANGE);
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
            { cmd.Dispose(); }
        }
    }

    public int SaveUpdatePenaltyDal(MasterPenalityBO objpenBo, string opType)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da;
        string strsql = "";
        int nid = 0;
        try
        {
            strsql = "PENALTYMASTER_UPDATE";
            cmd = new OleDbCommand(strsql, conn);
            cmd.CommandType = CommandType.StoredProcedure;
            if (opType.Equals("Save"))
            {
                cmd.Parameters.AddWithValue("@vFLAG", 1);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vFLAG", 0);
            }
            cmd.Parameters.AddWithValue("@vDELAYSTARTRANGE", objpenBo.DELAYSTARTRANGE);
            cmd.Parameters.AddWithValue("@vDELAYENDRANGE", objpenBo.DELAYENDRANGE);
            cmd.Parameters.AddWithValue("@vPENALTY", objpenBo.PENALTY);
            cmd.Parameters.AddWithValue("@vUPDATEDBY", objpenBo.UPDATEDBY);
            cmd.Parameters.AddWithValue("@vPOLICYID", objpenBo.POLICYID);
            cmd.Parameters.AddWithValue("@ventitycode", objpenBo.ENTITYCODE);

            conn.Open();
            nid = cmd.ExecuteNonQuery();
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
            { cmd.Dispose(); }
        }
        return nid;
    }

    public bool Existrow(MasterPenalityBO objpenBo)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter dap = null;
        string strsql = "";
        bool isenable = true;
        int i = 0;
        try
        {
            strsql = " SELECT COUNT(*) FROM MASTERPENALTY WHERE ENTITYCODE =? AND POLICYID =?  AND DELAYSTARTRANGE =? ";
            cmd = new OleDbCommand(strsql, conn);
            cmd.Parameters.AddWithValue("@ventitycode", objpenBo.ENTITYCODE);
            cmd.Parameters.AddWithValue("@vPOLICYID", objpenBo.POLICYID);
            cmd.Parameters.AddWithValue("@vDELAYSTARTRANGE", objpenBo.DELAYSTARTRANGE);
            conn.Open();
            i = Convert.ToInt16(cmd.ExecuteScalar());
            if (i > 0)
            {
                isenable = false;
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
            if (dap != null)
            { dap.Dispose(); }
        }
        return isenable;
    }

    public DataTable GetPenaltyMaster(string EntityCode)
    {
        DataTable dt = new DataTable();
        OleDbDataAdapter da =null;
        OleDbCommand cmd = null;
        try
        {
            string selectQry = "SELECT  A.POLICYID,B.POLICYNAME,DELAYSTARTRANGE,DELAYENDRANGE,PENALTY,UPDATEDBY,(convert(varchar(10), UPDATEDTIME,103)+' '+RIGHT(convert(varchar, UPDATEDTIME,100),7))UPDATEDTIME  FROM MASTERPENALTY A ,PAYER_POLICY B  WHERE A.POLICYID=B.POLICYID AND A.ENTITYCODE=?  " +
                               " UNION SELECT  A.POLICYID ,'All' POLICYNAME , DELAYSTARTRANGE,DELAYENDRANGE,PENALTY,UPDATEDBY,(convert(varchar(10), UPDATEDTIME,103)+' '+RIGHT(convert(varchar, UPDATEDTIME,100),7))UPDATEDTIME  FROM MASTERPENALTY A   WHERE  A.ENTITYCODE=? AND A.POLICYID='0' ";
            cmd = new OleDbCommand(selectQry, conn);
            cmd.Parameters.AddWithValue("@entitycode", EntityCode);
            cmd.Parameters.AddWithValue("@entitycode", EntityCode);
            da = new OleDbDataAdapter(cmd);
            da.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
           if(cmd !=null) cmd.Dispose();
           if (da != null) da.Dispose();
           if (conn.State != ConnectionState.Closed)
           {
               conn.Close();
           }
        }
        return dt;
    }
    #endregion
}
