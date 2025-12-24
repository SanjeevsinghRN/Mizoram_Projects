using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;
using System.Globalization;

public class EventLogManagementDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    OleDbCommand cmd = null;
    OleDbDataAdapter da = null;
    OleDbDataReader Odr = null;
    EventLogManagementBO objBO = new EventLogManagementBO();
    #endregion

    #region CONSTRUCTOR
    public EventLogManagementDAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PUBLIC METHODS
    public void InsertEventLogInfo(EventLogManagementBO objBO)
    {
        string sql = string.Empty;
        try
        {
            sql = "INSERT INTO Event_Management(EVENTTRANSID,EVENTID,EVENTLOGTYPE,EVENTTYPE,EVENTTIME,LOCATION1,SOURCE1,CATEGORY1,TYPE1,USER1,COMPUTER,MESSAGE) VALUES(sysdb.ssma_oracle.db_get_next_sequence_value(N'HSPRINT', N'dbo', N'SEQ_PAYERPOLICY'),?,?,?,?,?,?,?,?,?,?,?)";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vEVENTID", objBO.EventID);
            cmd.Parameters.AddWithValue("@vEVENTLOGTYPE", objBO.EventLogType);
            cmd.Parameters.AddWithValue("@vEVENTTYPE", objBO.EventType);
            cmd.Parameters.AddWithValue("@vEVENTTIME", objBO.EventTime);
            cmd.Parameters.AddWithValue("@vLOCATION1", objBO.Location1);
            cmd.Parameters.AddWithValue("@vSOURCE1", objBO.Source1);
            cmd.Parameters.AddWithValue("@vCATEGORY1", objBO.Category1);
            cmd.Parameters.AddWithValue("@vTYPE1", objBO.Type1);
            cmd.Parameters.AddWithValue("@vUSER1", objBO.User1);
            cmd.Parameters.AddWithValue("@vCOMPUTER", objBO.Computer);
            cmd.Parameters.AddWithValue("@vMESSAGE", objBO.Message);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();

            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
    }

    public DataTable GetEventLogInfo()
    {
        DataTable dt = new DataTable();
        try
        {
            string sql = string.Empty;
            sql = "SELECT EVENTTRANSID,EVENTLOGTYPE,EVENTTYPE,(convert(varchar(10), EVENTTIME,103)+' '+RIGHT(convert(varchar, EVENTTIME,100),7))EVENTTIME,LOCATION1,SOURCE1 ,CATEGORY1 ,EVENTID,USER1,COMPUTER,MESSAGE FROM EVENT_MANAGEMENT WHERE EVENTTIME>GETDATE()-30 ORDER BY EVENTTIME DESC";
            cmd = new OleDbCommand(sql, conn);
            da = new OleDbDataAdapter(cmd);
            da.Fill(dt);
            return dt;
        }
        catch (Exception ex)   
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (da != null) da.Dispose();
            if (dt != null) dt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
    }

    public string GetMAXEventTime()
    {
        DataTable dt = null;

        try
        {   string MAXEventTime = string.Empty;

            string sql = string.Empty;
            dt = new DataTable();
            dt.Clear();

            sql = "SELECT EVENTTIME FROM EVENT_MANAGEMENT WHERE EVENTTIME =(SELECT MAX(EVENTTIME) FROM EVENT_MANAGEMENT)";
            cmd = new OleDbCommand(sql, conn);
            da = new OleDbDataAdapter(cmd);
            da.Fill(dt);
            if (dt.Rows.Count >0)
                MAXEventTime = Convert.ToString(dt.Rows[0][0]);
            else
                MAXEventTime = null;
            return MAXEventTime;
            
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (da  != null) da.Dispose();
            if (dt != null) dt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
    }

    public bool IsValidDate(string strDate)
    {
        strDate = strDate.Trim().ToString();
        CultureInfo info = new CultureInfo("ru-RU");
        DateTime date;
        if (DateTime.TryParse(strDate, info, DateTimeStyles.None, out date))
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public DataTable SearchEventLog(string Searchkey)
    {
        string condquery = "";
        string condparam = "";
        string btntype = "";
        long result;
        OleDbCommand cmd = null;
        DataTable Dt = null;
        OleDbDataAdapter adpt = null;
        string searchkey = Searchkey.Trim().ToUpper();
        try
        {
            if (IsValidDate(searchkey))
            {
                condquery = " and CONVERT(VARCHAR,EVENTTIME,113) LIKE  '%'+?+'%' OR EVENTTIME LIKE '%'+?+'%'  ";
            }
            else if (Int64.TryParse(searchkey, out result))
            {
                condquery = " and ( EVENTID LIKE '%'+?+'%' OR CATEGORY1  LIKE '%'+?+'%' OR COMPUTER LIKE '%'+?+'%' OR SOURCE1 LIKE '%'+?+'%' OR LOCATION1 LIKE '%'+?+'%' OR MESSAGE LIKE '%'+?+'%') ";
            }
            else if (searchkey == "ERROR" || searchkey == "WARNING" || searchkey == "APPLICATION" || searchkey == "SYSTEM")
            {
                condquery = "";
            }
            else
            {
                condquery = " and ( EVENTID LIKE '%'+?+'%'  OR UPPER(EVENTTYPE) LIKE '%'+?+'%'  OR UPPER(LOCATION1) LIKE '%'+?+'%' OR UPPER(USER1) LIKE '%'+?+'%' OR UPPER(SOURCE1) LIKE '%'+?+'%'  OR UPPER(COMPUTER) LIKE '%'+?+'%' OR UPPER(CATEGORY1) LIKE '%'+?+'%' OR EVENTTIME LIKE '%'+?+'%' OR  UPPER(EVENTLOGTYPE) LIKE '%'+?+'%' OR UPPER(MESSAGE) LIKE '%'+?+'%') ";
            }

            string sql = "";
            switch (searchkey)
            {
                case "APPLICATION":
                    sql = "SELECT EVENTTRANSID,EVENTLOGTYPE,EVENTTYPE ,convert(varchar(10), EVENTTIME,103)+' '+RIGHT(convert(varchar, EVENTTIME,100),7)EVENTTIME,LOCATION1,SOURCE1 ,CATEGORY1 ,EVENTID,USER1,COMPUTER,MESSAGE FROM EVENT_MANAGEMENT WHERE EVENTTRANSID is not null and UPPER(EVENTLOGTYPE)=? AND EVENTTIME>GETDATE()-30 ORDER BY EVENTTIME DESC ";
                    break;
                case "SYSTEM":
                    sql = " SELECT EVENTTRANSID,EVENTLOGTYPE,EVENTTYPE ,convert(varchar(10), EVENTTIME,103)+' '+RIGHT(convert(varchar, EVENTTIME,100),7)EVENTTIME,LOCATION1,SOURCE1 ,CATEGORY1 ,EVENTID,USER1,COMPUTER,MESSAGE FROM EVENT_MANAGEMENT WHERE EVENTTRANSID is not null and UPPER(EVENTLOGTYPE)=?  AND EVENTTIME>GETDATE()-30 ORDER BY EVENTTIME DESC";
                    break;
                case "ERROR":
                    sql = "SELECT EVENTTRANSID,EVENTLOGTYPE,EVENTTYPE ,convert(varchar(10), EVENTTIME,103)+' '+RIGHT(convert(varchar, EVENTTIME,100),7)EVENTTIME,LOCATION1,SOURCE1 ,CATEGORY1 ,EVENTID,USER1,COMPUTER,MESSAGE FROM EVENT_MANAGEMENT WHERE EVENTTRANSID is not null and UPPER(EVENTTYPE)=? AND EVENTTIME>GETDATE()-30 ORDER BY EVENTTIME DESC";
                    break;
                case "WARNING":
                    sql = " SELECT EVENTTRANSID,EVENTLOGTYPE,EVENTTYPE ,convert(varchar(10), EVENTTIME,103)+' '+RIGHT(convert(varchar, EVENTTIME,100),7)EVENTTIME,LOCATION1,SOURCE1 ,CATEGORY1 ,EVENTID,USER1,COMPUTER,MESSAGE FROM EVENT_MANAGEMENT WHERE EVENTTRANSID is not null and UPPER(EVENTTYPE)=?  AND EVENTTIME>GETDATE()-30 ORDER BY EVENTTIME DESC";
                    break;
                default:
                    sql = " SELECT EVENTTRANSID,EVENTLOGTYPE,EVENTTYPE,convert(varchar(10), EVENTTIME,103)+' '+RIGHT(convert(varchar, EVENTTIME,100),7)EVENTTIME,LOCATION1,SOURCE1 ,CATEGORY1 ,EVENTID,USER1,COMPUTER,MESSAGE FROM EVENT_MANAGEMENT WHERE EVENTTRANSID is not null  " + condquery + "  AND EVENTTIME>GETDATE()-30 ORDER BY EVENTTIME DESC ";
                    break;

            }
            cmd = new OleDbCommand(sql,conn);
            if (IsValidDate(searchkey))
            {
                cmd.Parameters.AddWithValue("@vEventTime", searchkey);
                cmd.Parameters.AddWithValue("@vEventTime", searchkey);

            }
            else if (Int64.TryParse(searchkey, out result))
            {
                cmd.Parameters.AddWithValue("@vEVENTID", searchkey);
                cmd.Parameters.AddWithValue("@vCATEGORY1", searchkey);
                cmd.Parameters.AddWithValue("@vCOMPUTER", searchkey);
                cmd.Parameters.AddWithValue("@vSOURCE1", searchkey);
                cmd.Parameters.AddWithValue("@vLOCATION1", searchkey);
                cmd.Parameters.AddWithValue("@vMESSAGE", searchkey);
            }
            else if (searchkey == "ERROR" || searchkey == "WARNING")
            {
                cmd.Parameters.AddWithValue("@vEVENTTYPE", searchkey);
            }
            else if (searchkey == "APPLICATION" || searchkey == "SYSTEM")
            {
                cmd.Parameters.AddWithValue("@vEVENTLOGTYPE", searchkey);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vEVENTID", searchkey);
                cmd.Parameters.AddWithValue("@vEVENTTYPE", searchkey);
                cmd.Parameters.AddWithValue("@vLOCATION1", searchkey);
                cmd.Parameters.AddWithValue("@vUSER1", searchkey);
                cmd.Parameters.AddWithValue("@vSOURCE1", searchkey);
                cmd.Parameters.AddWithValue("@vCOMPUTER", searchkey);
                cmd.Parameters.AddWithValue("@vCATEGORY1", searchkey);
                cmd.Parameters.AddWithValue("@vEVENTIME", searchkey);
                cmd.Parameters.AddWithValue("@vEVENTLOGTYPE", searchkey);
                cmd.Parameters.AddWithValue("@vMESSAGE", searchkey);

            }
            Dt = new DataTable();
            if (sql.Length > 10)
            {
                adpt = new OleDbDataAdapter(cmd);
                adpt.Fill(Dt);
            }
        }
        catch (Exception ex)
        {
            throw ex;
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
        return Dt;
    }

#endregion

}
