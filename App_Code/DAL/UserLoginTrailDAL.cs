using System;
using System.Data;
using System.Data.OleDb;
using System.Configuration;

public class UserLoginTrailDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    #endregion
   
    #region PUBLIC METHODS
    public UserLoginTrailDAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    public DataTable GetLoginTrailInfo(string userid)
    {
        OleDbDataAdapter adpt = null;
        OleDbCommand cmd = null;
        DataTable dt = new DataTable();
        try
        {
            conn.Open();
            string query_main = "select convert(varchar(10), logintime,103)+' '+RIGHT(convert(varchar, logintime,100),7)logintime,convert(varchar(10), logouttime,103)+' '+RIGHT(convert(varchar, logouttime,100),7)logouttime,duration,logintime logintime1 from logintrail where loginsize not in (select min(loginsize) from logintrail where userid=?)  and   userid=? order by logintime1 desc";
            cmd = new OleDbCommand(query_main, conn);
            cmd.Parameters.AddWithValue("@userid", userid);
            cmd.Parameters.AddWithValue("@userid", userid);
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(dt);

        }
        catch (Exception ex)
        {
            throw (ex);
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


