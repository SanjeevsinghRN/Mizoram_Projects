using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;


/// <summary>
/// Summary description for PreauthResetDAL
/// </summary>
public class PreauthResetDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    #endregion

	public PreauthResetDAL()
	{
		
	}

    public DataTable getPreauth(string refno, string tpacode)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        string strQry = string.Empty;

        try
        {
            dt = new DataTable();
            strQry = @"select h.HOSPNAME, t.REFNO,pd.PATIENT_NAME, t.PREAUTHSTATUS,pd.AGE, case pd.GENDER when 'M' then 'Male' else 'Female' end Gender ,
                        h.HOSPREQUEST, h.HIST_TABLE_SIZE,pd.PR_TPAID,pd.FAMILY_CARD_NO from TPADETAILS t inner join PREAUTH_DRAFT pd 
                        on pd.REFNO= t.REFNO inner join HOSPDETAILS h on h.REFNO = t.REFNO  
                        where t.CLAIMSTATUS='UNSUBMITTED' and pd.CURRENT_STATUS='SENT' and t.REFNO = ? and pd.TPA_CODE=?";

            cmd = new OleDbCommand(strQry, conn);
            cmd.Parameters.AddWithValue("@vrefno", refno);
            cmd.Parameters.AddWithValue("@vTPACODE", tpacode);
            da = new OleDbDataAdapter(cmd);
            da.Fill(dt);

        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (da != null) da.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public int  ResetPreauthData(string refno, string tpacode, string preauthStatus, string hid, string remarks, string userid)
    {
        int count = 0;
        try
        {
            conn.Open();
           
            using (OleDbTransaction tran = conn.BeginTransaction())
            {
                
                using (OleDbCommand cmd = new OleDbCommand())
                {
                    cmd.Transaction = tran;
                    cmd.CommandText = "RESET_PREAUTHDATA";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = conn;
                    cmd.Parameters.AddWithValue("vrefno", refno);
                    cmd.Parameters.AddWithValue("vTPACODE", tpacode);
                    cmd.Parameters.AddWithValue("vpreauthStatus", preauthStatus);
                    cmd.Parameters.AddWithValue("vhid", hid);
                    cmd.Parameters.AddWithValue("vremarks", remarks);
                    cmd.Parameters.AddWithValue("vuserid", userid);
                    count=  cmd.ExecuteNonQuery();

                    tran.Commit();
                    
                }
            }

        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            
        }
        return count;
    }

    public DataTable getAuditrail(string refno, string tpacode)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        string strQry = string.Empty;

        try
        {
            dt = new DataTable();
            strQry = @"SELECT REFNO,PREAUTHRESET_AUDITAIL_HID,PREAUTHSTATUS,RESETSTATUS ,UPDATEBY,UPDATEDON,RESET_REMARKS FROM PREAUTHRESET_AUDITAIL
                        WHERE REFNO=? AND ENTITYCODE=?  order by PREAUTHRESET_AUDITAIL_HID";

            cmd = new OleDbCommand(strQry, conn);
            cmd.Parameters.AddWithValue("@vrefno", refno);
            cmd.Parameters.AddWithValue("@vTPACODE", tpacode);
            da = new OleDbDataAdapter(cmd);
            da.Fill(dt);

        }
        catch (Exception Ex)
        {
            throw Ex;            
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (da != null) da.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }
     
}
