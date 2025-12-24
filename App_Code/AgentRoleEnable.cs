using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Data.OleDb;

public class AgentRoleEnable
{

    #region CONSTRUCTOR
    public AgentRoleEnable()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS
    public static void AgentroleEnable_Entity(string entitycode)
    {
        OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
        bool emailsend = false;
        bool isenable = false;
        OleDbCommand cmd = null;
        OleDbDataReader odr=null;
        double cachexp = 1;
        try
        {
            string sql = "SELECT ENTITYCODE,ENTITYNAME,VSTATUS FROM AGENTROLE_ENABLE  where entitycode=? and vstatus=? ";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@ventitycode", entitycode.Trim());
            cmd.Parameters.AddWithValue("@vstatus", "Y");
            conn.Open();
            odr = cmd.ExecuteReader();
            emailsend = true;
            if (odr.Read())
            {
                isenable = true;
            }
            string cachekey = "AgentRoleEnable_" + entitycode;
            HttpRuntime.Cache.Insert(cachekey, isenable, null, DateTime.Now.AddDays(cachexp), TimeSpan.Zero);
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
            if (odr != null)
            {
                odr.Close();
                odr.Dispose();
            }
        }
    }
    #endregion
}
