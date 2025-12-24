using System;
using System.Data;
using System.Data.OleDb;
using System.Configuration;
using System.Web;

public class ClaimsValidationEnableDAL
{ 
   #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    #endregion

   #region PUBLIC METHODS

    public ClaimsValidationEnableDAL()
	{
		//
		// TODO: Add constructor logic here
		//
	}

    public void UpdateInsertClaimsValidationEnable(string entitycode, string entityname, string Status)
    {
        OleDbCommand cmd = null;
        OleDbDataReader odr = null;
        try
        {
            string Query = "";
            string message = "";
            string sql = "select * from PPN_VALIDATIONENGINE_ENABLE where entitycode=? ";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            conn.Open();
            odr = cmd.ExecuteReader();
            if (odr.Read())
            {
                Query = "UPDATE PPN_VALIDATIONENGINE_ENABLE SET VSTATUS=? WHERE entitycode=? ";
                cmd = new OleDbCommand(Query, conn);
                cmd.Parameters.AddWithValue("@VSTATUS", Status);
                cmd.Parameters.AddWithValue("@entitycode",entitycode);
                cmd.ExecuteNonQuery();
            }
            else
            {
                Query ="INSERT INTO PPN_VALIDATIONENGINE_ENABLE(entitycode,entityname,vstatus) VALUES(?,?,?)";
                cmd = new OleDbCommand(Query, conn);
                cmd.Parameters.AddWithValue("@entitycode", entitycode);
                cmd.Parameters.AddWithValue("@entityname", entityname);
                cmd.Parameters.AddWithValue("@vstatus", "Y");
                cmd.ExecuteNonQuery();
               
            }
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (odr != null)
            {
                odr.Close();
                odr.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }

    }

    public DataTable display()
    {
        OleDbDataAdapter da = null;
        DataTable dt=null;
        try
        {
            dt = new DataTable();
            string sql = "SELECT entitycode, entityname,(CASE WHEN vstatus IS NULL THEN 'N' ELSE vstatus END) vstatus FROM(SELECT a.tpacode entitycode,a.tpaname entityname,b.vstatus  FROM MASTERTPA a LEFT OUTER JOIN PPN_VALIDATIONENGINE_ENABLE b ON a.tpacode=b.entitycode)AA order by entityname";
            da = new OleDbDataAdapter(sql, conn);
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

    public  void ClaimsValidationEngineEnable_Entity(string entitycode)
    {
        bool isenable = false;
        OleDbCommand cmd = null;
        OleDbDataReader odr = null;
        string sql = "";
        try
        {
            sql = "SELECT entitycode, entityname, vstatus FROM PPN_VALIDATIONENGINE_ENABLE  where entitycode=? and vstatus=? ";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@ventitycode", entitycode.Trim());
            cmd.Parameters.AddWithValue("@vstatus", "Y");
            conn.Open();
            odr = cmd.ExecuteReader();
     
            if (odr.Read())
                isenable = true;
           
            string cachekey = "VEngineEnable_" + entitycode;
            HttpRuntime.Cache.Insert(cachekey, isenable, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
        }
        finally
        {
            if(cmd != null) cmd.Dispose();
            if (odr != null)
            {
                odr.Close();
                odr.Dispose();
            }

            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
    }
    #endregion
	
}
