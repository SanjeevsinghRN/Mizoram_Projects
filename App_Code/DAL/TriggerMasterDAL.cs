using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for TriggerMasterDAL
/// </summary>
public class TriggerMasterDAL
{
    #region Event Field
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    SqlConnection conn1 = new SqlConnection(ConfigurationManager.ConnectionStrings["sqlConn2"].ConnectionString);

    #endregion
    public TriggerMasterDAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    public DataTable FillGrid()
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        string qry = "";
        try
        {
            qry = @"SELECT TRIGGERID, TRIGGER_NAME, ENABLED, UPDATEDBY, UPDATETIME, IP, [Trigger Input], [Description], [Trigger output] 
FROM TBL_TRIGGER_CONFIG order by TRIGGER_NAME asc";

            cmd = new OleDbCommand(qry, conn);

            // Add parameters in the order they appear in the query


            adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex; // Consider using a more specific exception handling
        }
        finally
        {
            if (adpt != null) { adpt.Dispose(); }
            if (cmd != null) { cmd.Dispose(); }
            if (conn.State == ConnectionState.Open) { conn.Close(); }
        }
        return dt;
    }

    public void SaveDetails(string triggerName, string ENABLED, string updatedBy)
    {
        OleDbCommand cmd = null;
        string triggerId = string.Empty; // Declare triggerId here
        try
        {
            // Open the connection if it's not already open
            if (conn.State != ConnectionState.Open)
            {
                conn.Open();
            }

            // Get the next value from the sequence
            string idQuery = "SELECT CAST(NEXT VALUE FOR SEQ_OTHERS AS VARCHAR(50))";

            cmd = new OleDbCommand(idQuery, conn);
            triggerId = cmd.ExecuteScalar().ToString();

            // Prepare the insert statement
            string qry = @"INSERT INTO TBL_TRIGGER_CONFIG (TRIGGERID, TRIGGER_NAME, ENABLED, UPDATEDBY, UPDATETIME) 
                       VALUES (?, ?, ?, ?, ?)";

            cmd = new OleDbCommand(qry, conn);
            cmd.Parameters.AddWithValue("@TRIGGERID", triggerId);
            cmd.Parameters.AddWithValue("@TRIGGER_NAME", triggerName);
            cmd.Parameters.AddWithValue("@ENABLED", ENABLED);
            cmd.Parameters.AddWithValue("@UPDATEDBY", updatedBy);
            cmd.Parameters.AddWithValue("?", DateTime.Now);

            cmd.ExecuteNonQuery();
        }
        catch (OleDbException ex) // Catch database-specific exceptions
        {
            // Check if the exception is due to a unique constraint violation
            if (ex.Message.Contains("duplicate key"))
            {
                throw new Exception(string.Format("A record with the name '{0}' already exists. Please choose a different name.", triggerName, triggerId));
            }
            else
            {
                throw; // Rethrow the original exception if it's not a duplicate key issue
            }
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (conn.State == ConnectionState.Open) { conn.Close(); }
        }
    }



    public void UpdateMandatoryFlag(string triggerId, string enabled, string updatedBy, DateTime updateTime, string ip)
    {
        OleDbCommand cmd = null;
        try
        {
            // Open the connection if it's not already open
            if (conn.State != ConnectionState.Open)
            {
                conn.Open();
            }

            string qry = @"UPDATE TBL_TRIGGER_CONFIG 
                       SET ENABLED = ?, UPDATEDBY = ?, UPDATETIME = ?, IP = ? 
                       WHERE TRIGGERID = ?";

            cmd = new OleDbCommand(qry, conn);

            // Add parameters in the correct order
            cmd.Parameters.AddWithValue("?", enabled);
            cmd.Parameters.AddWithValue("?", updatedBy);
            cmd.Parameters.AddWithValue("?", updateTime);
            cmd.Parameters.AddWithValue("?", ip);
            cmd.Parameters.AddWithValue("?", triggerId);

            cmd.ExecuteNonQuery(); // Execute the update command
        }
        catch (Exception ex)
        {
            throw ex; // Consider using a more specific exception handling
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (conn.State == ConnectionState.Open) { conn.Close(); }
        }
    }


    public string getTriggerStatus(string triggerName)
    {
        string status = string.Empty;

        OleDbCommand cmd = null;

        string qry = "";
        try
        {
            if (conn.State != ConnectionState.Open)
            {
                conn.Open();
            }
            qry = @"select ENABLED from TBL_TRIGGER_CONFIG where TRIGGER_NAME=?";

            cmd = new OleDbCommand(qry, conn);
            cmd.Parameters.AddWithValue("@TRIGGER_NAME", triggerName);

            status = cmd.ExecuteScalar().ToString();
        }
        catch (Exception ex)
        {
            throw ex; // Consider using a more specific exception handling
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (conn.State == ConnectionState.Open) { conn.Close(); }
        }
        return status;
    }

    public DataTable FillGridReport()
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        string qry = "";
        try
        {
            qry = @"SELECT 
    TriggerMsg,
    COUNT(*) AS MessageCount,
    MAX(Id) AS Id, 
    MAX(UserId) AS UserId,  
    MAX(RefNo) AS RefNo,  
    MAX(TriggerType) AS TriggerType,  
    MAX(TriggerName) AS TriggerName, 
    MAX(CreatedAt) AS CreatedAt,
MAX(ProcedureName) AS ProcedureName,
Max(Module) AS Module
FROM 
    Tbl_TriggerLogs
WHERE 
    CreatedAt >= DATEADD(DAY, -3, GETDATE())
GROUP BY 
    TriggerMsg
ORDER BY 
    CreatedAt DESC";

            cmd = new OleDbCommand(qry, conn);

            // Add parameters in the order they appear in the query


            adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex; // Consider using a more specific exception handling
        }
        finally
        {
            if (adpt != null) { adpt.Dispose(); }
            if (cmd != null) { cmd.Dispose(); }
            if (conn.State == ConnectionState.Open) { conn.Close(); }
        }
        return dt;
    }

}