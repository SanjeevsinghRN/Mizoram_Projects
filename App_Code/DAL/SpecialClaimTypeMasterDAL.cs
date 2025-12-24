using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Data.OleDb;

/// <summary>
/// Summary description for SpecialClaimTypeMasterDAL
/// </summary>
public class SpecialClaimTypeMasterDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    #endregion

    #region CONSTRUCTOR
    public SpecialClaimTypeMasterDAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PUBLIC METHODS
    public void ItemUpdate(PAYER_SPECIALCLAIMTYPE ClaimBo)
    {
        string query = "";
        OleDbCommand cmd = null;
        try
        {
            if (ClaimBo.BtnType.Equals("Save"))
            {
                query = "INSERT INTO PAYER_SPECIALCLAIMTYPE(CLAIMTYPEID,CLAIMTYPE,NOPERPOLICY,VALUEPERPOLICY,NOPERMEMBER,VALUEPERMEMBER,UPDATEDBY,UPDATEDON,ENTITYCODE ) VALUES(sysdb.ssma_oracle.db_get_next_sequence_value(N'HSPRINT', N'dbo', N'SEQ_HRNEWSID'),?,?,?,?,?,?,sysdatetime(),?)";
            }
            else
            {
                query = "UPDATE PAYER_SPECIALCLAIMTYPE set  CLAIMTYPE=?,NOPERPOLICY=?,VALUEPERPOLICY=?,NOPERMEMBER=?,VALUEPERMEMBER=?,UPDATEDBY=?,UPDATEDON=sysdatetime() where ENTITYCODE=? and CLAIMTYPEID =? ";
            }
            cmd = new OleDbCommand(query, conn);
            cmd.Parameters.AddWithValue("vCLAIMTYPE", ClaimBo.ClaimType);
            cmd.Parameters.AddWithValue("vNOPERPOLICY", ClaimBo.NoPerPolicy);
            cmd.Parameters.AddWithValue("vVALUEPERPOLICY", ClaimBo.ValuePerPolicy);
            cmd.Parameters.AddWithValue("vNOPERMEMBER", ClaimBo.NoPerMember);
            cmd.Parameters.AddWithValue("vVALUEPERMEMBER", ClaimBo.ValuerPerMember);
            cmd.Parameters.AddWithValue("vUPDATEDBY", ClaimBo.UpdatedBy);
            cmd.Parameters.AddWithValue("vENTITYCODE", ClaimBo.EntityCode);
            if (ClaimBo.BtnType.Equals("Update"))
            {
                cmd.Parameters.AddWithValue("vCLAIMTYPEID", ClaimBo.ClaimTId);
            }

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

    public DataTable FillClaimData(PAYER_SPECIALCLAIMTYPE ClaimBo)
    {
        DataTable dt = new DataTable();
        OleDbCommand cmd = null;
        OleDbDataAdapter ada = null;
        string sql = "SELECT * FROM PAYER_SPECIALCLAIMTYPE where ENTITYCODE=? ";
        try
        {
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("ventitycode", ClaimBo.EntityCode);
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

    public DataTable GetPayerSpecialClaimType(string EntityCode)
    {
       
        OleDbCommand cmd = null;
        OleDbDataAdapter oda = null;
        DataTable dt = null;
        try
        {
            string sql = "SELECT CLAIMTYPEID,CLAIMTYPE,NOPERPOLICY,VALUEPERPOLICY,NOPERMEMBER,VALUEPERMEMBER from PAYER_SPECIALCLAIMTYPE where ENTITYCODE=? ";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("ventitycode", EntityCode);
            oda = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            oda.Fill(dt);
           
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (oda != null)
            {
                oda.Dispose();
            }
        }
        return dt;
    }

    #endregion
}
