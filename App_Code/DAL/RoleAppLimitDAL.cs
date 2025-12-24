using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;

public class RoleAppLimitDAL
{ 
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    #endregion

    #region PUBLIC METHODS
    public RoleAppLimitDAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    public void UpdateEntityAppRoleLmt(string entitytype, string role, string entitycode, int approvallimit, string flag)
    {
        OleDbCommand cmd = null;
        try
        {
            cmd = new OleDbCommand("hs_entityapprovallimit", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new OleDbParameter("@v_entitytype", entitytype));
            cmd.Parameters.Add(new OleDbParameter("@v_role", role));
            cmd.Parameters.Add(new OleDbParameter("@v_entitycode", entitycode));
            cmd.Parameters.Add(new OleDbParameter("@v_approvallimit", Convert.ToDouble(approvallimit.ToString().Trim())));

            if (flag == "Update")
            {
                cmd.Parameters.Add(new OleDbParameter("@v_flag", "Update"));

            }
            else
            {
                cmd.Parameters.Add(new OleDbParameter("@v_flag", "Insert"));

            }
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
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

    public int GetApprovalLimit(string entitycode ,string userrole,string entitytype)
    { 
       OleDbDataReader odr=null;
       OleDbCommand Cmd = null;
       int applimit = 0;
       try
       {
           string sql = "SELECT approvallimit FROM ENTITYAPPROVALLIMIT WHERE role=? and entitytype=? and entitycode=?";
           Cmd = new OleDbCommand(sql, conn);
           Cmd.Parameters.AddWithValue("@userrole", userrole);
           Cmd.Parameters.AddWithValue("@entitytype", entitytype);
           Cmd.Parameters.AddWithValue("@entitycode", entitycode);
           conn.Open();
           odr = Cmd.ExecuteReader();
           if (odr.Read())
           {
               if (odr["approvallimit"].ToString().Trim().Length > 0)
               {
                   applimit = Convert.ToInt32(odr["approvallimit"].ToString());
               }
           }
       }
       catch (Exception ex)
       {
           throw (ex);
       }
       finally
       {
           if (odr != null) odr.Dispose();
           if (Cmd != null) Cmd.Dispose();
           if (conn.State != ConnectionState.Closed)
           {
               conn.Close();
           }
       }
        return applimit;
    }

    public DataTable FillRole(string entitytype)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;
        try
        {
            string SqlQuery = "SELECT role FROM ENTITY_URL_VIEW where entitytype=? order by LOWER(role) asc ";
            cmd = new OleDbCommand(SqlQuery, conn);
            cmd.Parameters.AddWithValue("@entitytype", entitytype);
            da = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            da.Fill(dt);
        }

        catch (Exception ex)
        {
            throw (ex);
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

    public DataTable CreateUserRoleCache()
    {
        OleDbDataAdapter da = null;
        DataTable dt = null;
        try
        {
            string selectQry = "SELECT ROLE,ENTITYTYPE FROM ENTITY_URL_VIEW ORDER BY LOWER(ROLE)";
            da = new OleDbDataAdapter(selectQry, conn);
            dt = new DataTable();
            da.Fill(dt);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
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
