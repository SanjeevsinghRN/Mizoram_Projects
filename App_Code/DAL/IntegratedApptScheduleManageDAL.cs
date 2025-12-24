using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;
using System.Web;

public class IntegratedApptScheduleManageDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    #endregion

    #region PUBLIC METHODS
    public IntegratedApptScheduleManageDAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }

    public DataTable FillGrid()
    { 
       OleDbCommand cmd = null;
       OleDbDataAdapter da = null;
       DataTable dt = null;
        try
        {
            string selectQry = "SELECT b.ENTITYNAME,a.ENTITYCODE,a.VSTATUS FROM ENTITY_INTEGRATEDSCHEDULE a,HSENTITY_VIEW b WHERE a.ENTITYCODE=b.ENTITYCODE ORDER BY LOWER(ENTITYNAME)";
            cmd = new OleDbCommand(selectQry, conn);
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
            if (cmd != null) cmd.Dispose();
            if (da != null) da.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public void InsertIntegratedApptSchedule( string entitycode)
    {
        OleDbCommand cmd = null;
        try
        {
            cmd = new OleDbCommand("INSERT INTO ENTITY_INTEGRATEDSCHEDULE(ENTITYCODE,VSTATUS) VALUES(?,?)", conn);
            cmd.Parameters.AddWithValue("@ENTITYTCODE", entitycode);
            cmd.Parameters.AddWithValue("@Status", "Y");
            conn.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw (ex);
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

    public void UpdateIntegratedApptSchedule(string entitycode,string status)
    {
        OleDbCommand cmd = null;
        try
        {
            string sql = "UPDATE ENTITY_INTEGRATEDSCHEDULE SET VSTATUS=? WHERE ENTITYCODE=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@STATUS", status);
            cmd.Parameters.AddWithValue("@ENTITYCODE", entitycode);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw (ex);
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

    public  void CreateIntegratedSchEnableCache(string entityCode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;
        try
        {
            string selectQry = "SELECT VSTATUS FROM ENTITY_INTEGRATEDSCHEDULE WHERE ENTITYCODE=?";
            cmd = new OleDbCommand(selectQry, conn);
            cmd.Parameters.AddWithValue("@ENTITYCODE", entityCode);
            da = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            da.Fill(dt);
            string status = "N";
            if (dt.Rows.Count > 0)
            {
                status = Convert.ToString(dt.Rows[0].ItemArray.GetValue(0));
            }
            string Cachekey = entityCode + "_IntegratedSchEnabled";
            HttpRuntime.Cache.Insert(Cachekey, status, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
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
    #endregion

}
