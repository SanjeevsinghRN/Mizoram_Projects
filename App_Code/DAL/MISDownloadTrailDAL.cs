using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;

/// <summary>
/// Summary description for MISDownloadTrailDAL
/// </summary>
public class MISDownloadTrailDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    #endregion

    #region CONSTRUCTOR
    public MISDownloadTrailDAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
     #endregion

    #region public methods
    public DataTable ShowdownloadTrail(string fromDate)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataTable branchdt = null;
        string sql = "";
        try
        {
            sql = "SELECT USERID,convert(varchar(10), DOWNLOADTIME,103)+' '+RIGHT(convert(varchar, DOWNLOADTIME,100),7)AS DOWNLOADTIME,USERNAME,USERROLE,ENTITYNAME,TIMEFROM,TIMETO,REQTYPE,PAYER,PROVIDER,STATUS,DOWNLOADTIME orderdata FROM  MISDOWNLOAD_TRAIL where CONVERT(varchar(10),downloadtime,103)=CONVERT(varchar(10),?,103) ORDER BY orderdata DESC";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vdate", fromDate);
            adpt = new OleDbDataAdapter(cmd);
            branchdt = new DataTable();
            adpt.Fill(branchdt);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (adpt != null) { adpt.Dispose(); }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return branchdt;
    }

    public DataTable TodaysdownloadTrail()
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataTable branchdt = null;
        string sql = "";
        try
        {
            sql = "SELECT USERID,convert(varchar(10), DOWNLOADTIME,103)+' '+RIGHT(convert(varchar, DOWNLOADTIME,100),7)DOWNLOADTIME,USERNAME,USERROLE,ENTITYNAME,TIMEFROM,TIMETO,REQTYPE,PAYER,PROVIDER,STATUS,DOWNLOADTIME orderdata FROM  MISDOWNLOAD_TRAIL WHERE CONVERT(varchar(10),downloadtime,103)=CONVERT(varchar(10),GETDATE(),103) ORDER BY orderdata DESC";
            cmd = new OleDbCommand(sql, conn);
            adpt = new OleDbDataAdapter(cmd);
            branchdt = new DataTable();
            adpt.Fill(branchdt);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (adpt != null) { adpt.Dispose(); }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return branchdt;
    }

    public DataTable UserMISdownloadTrail(string Userid)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataTable branchdt = null;
        string sql = "";
        try
        {
            sql = "SELECT USERID,convert(varchar(10), DOWNLOADTIME,103)+' '+RIGHT(convert(varchar, DOWNLOADTIME,100),7)DOWNLOADTIME,USERNAME,USERROLE,ENTITYNAME,TIMEFROM,TIMETO,REQTYPE,PAYER,PROVIDER,STATUS,DOWNLOADTIME orderdata FROM  MISDOWNLOAD_TRAIL WHERE USERID=? ORDER BY orderdata DESC";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vUserid", Userid);
            adpt = new OleDbDataAdapter(cmd);
            branchdt = new DataTable();
            adpt.Fill(branchdt);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (adpt != null) { adpt.Dispose(); }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return branchdt;
    }



    #endregion
}
