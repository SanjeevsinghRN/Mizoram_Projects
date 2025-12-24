using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;

/// <summary>
/// Summary description for ScheduleReminderTimeGap
/// </summary>
public class ScheduleReminderTimeGapDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    #endregion

    #region CONSTRUCTOR
    public ScheduleReminderTimeGapDAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS

    public void InsertScheduleReminderTimeGap(string entitycode, int schedulemingap, int schedulemaxgap, int remindermingap, int remindermaxgap, string Userid)
    {
        OleDbCommand cmd = null;
        string sql = "";
        try
        {
            sql = "INSERT INTO HC_SCHEDULE_REMINDER_TIME_GAP_MASTER(ENTITY_CODE,SCHEDULE_MIN_GAP,SCHEDULE_MAX_GAP,REMINDER_MIN_GAP,REMINDER_MAX_GAP,UPDATED_BY,UPDATE_TIME) VALUES(?,?,?,?,?,?,SYSDATETIME()) ";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vENTITY_CODE", entitycode);
            cmd.Parameters.AddWithValue("@vSCHEDULE_MIN_GAP", schedulemingap);
            cmd.Parameters.AddWithValue("@vSCHEDULE_MAX_GAP", schedulemaxgap);
            cmd.Parameters.AddWithValue("@vREMINDER_MIN_GAP", remindermingap);
            cmd.Parameters.AddWithValue("@vREMINDER_MAX_GAP", remindermaxgap);
            cmd.Parameters.AddWithValue("@vUPDATED_BY", Userid);
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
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
            if (cmd != null) { cmd.Dispose(); }
        }
    }

    public void UpdateScheduleReminderTimeGap(string entitycode, int schedulemingap, int schedulemaxgap, int remindermingap, int remindermaxgap, string Userid)
    {
        OleDbCommand cmd = null;
        string sql = "";
        try
        {
            sql = "UPDATE HC_SCHEDULE_REMINDER_TIME_GAP_MASTER SET SCHEDULE_MIN_GAP=?,SCHEDULE_MAX_GAP=?,REMINDER_MIN_GAP=?,REMINDER_MAX_GAP=?,UPDATED_BY=?,UPDATE_TIME=sysdatetime() WHERE ENTITY_CODE=? ";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vSCHEDULE_MIN_GAP", schedulemingap);
            cmd.Parameters.AddWithValue("@vSCHEDULE_MAX_GAP", schedulemaxgap);
            cmd.Parameters.AddWithValue("@vREMINDER_MIN_GAP", remindermingap);
            cmd.Parameters.AddWithValue("@vREMINDER_MAX_GAP", remindermaxgap);
            cmd.Parameters.AddWithValue("@vUPDATED_BY", Userid);
            cmd.Parameters.AddWithValue("@vENTITY_CODE", entitycode);
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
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
            if (cmd != null) { cmd.Dispose(); }
        }
    }

    public DataTable FillScheduleReminderTimeGap(string entitycode)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        try
        {
            dt = new DataTable();
            string strQry = "select SCHEDULE_MIN_GAP,SCHEDULE_MAX_GAP,REMINDER_MIN_GAP,REMINDER_MAX_GAP from  HC_SCHEDULE_REMINDER_TIME_GAP_MASTER where  ENTITY_CODE  = ?";
            cmd = new OleDbCommand(strQry, conn);
            cmd.Parameters.AddWithValue("@vENTITYCODE", entitycode);
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(dt);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (adpt != null) adpt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    #endregion
}
