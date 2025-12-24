using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Data.OleDb;
using System.Data.SqlClient;

public class EnablePayerClaimsHeadPaymentDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    SqlConnection conn1 = new SqlConnection(ConfigurationManager.ConnectionStrings["sqlConn2"].ConnectionString);
    #endregion

    #region PUBLIC METHODS
    public EnablePayerClaimsHeadPaymentDAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    public void UpdateInsertEnablePayerClaimsHeadPay(string entitycode, string entityname, string Status)
    {
        OleDbCommand cmd = null;
        OleDbDataReader odr = null;
        try
        {
            string Query = "";
            string message = "";
            string sql = "select * from ENTITY_CLAIMHEADROLE where entitycode=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@ventitycode", entitycode);
            conn.Open();
            odr = cmd.ExecuteReader();
            if (odr.Read())
            {
                Query = "UPDATE ENTITY_CLAIMHEADROLE SET VSTATUS=? WHERE entitycode=?";
                cmd = new OleDbCommand(Query, conn);
                cmd.Parameters.AddWithValue("@VSTATUS", Status);
                cmd.Parameters.AddWithValue("@entitycode",entitycode);
                cmd.ExecuteNonQuery();
            }
            else
            {
                Query = "INSERT INTO ENTITY_CLAIMHEADROLE(entitycode,entityname,vstatus) VALUES(?,?,?)";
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
            string sql = "SELECT entitycode, entityname,(CASE WHEN vstatus IS NULL THEN 'N' ELSE vstatus END) vstatus FROM(SELECT a.tpacode entitycode,a.tpaname entityname,b.vstatus  FROM MASTERTPA a LEFT OUTER JOIN ENTITY_CLAIMHEADROLE b ON a.tpacode=b.entitycode)AA order by entityname";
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

    public void ClaimsheadroleEnable_Entity(string entitycode)
    {
        bool emailsend = false;
        bool isenable = false;
        SqlCommand cmd = null;
        SqlDataReader odr = null;
        try
        {
            string sql = "SELECT entitycode, entityname, vstatus FROM ENTITY_CLAIMHEADROLE  where entitycode=@ventitycode and vstatus=@vstatus";
            cmd = new SqlCommand(sql, conn1);
            cmd.Parameters.AddWithValue("@ventitycode", entitycode.Trim());
            cmd.Parameters.AddWithValue("@vstatus", "Y");
            conn1.Open();
            odr = cmd.ExecuteReader();
            emailsend = true;
            if (odr.Read())
                isenable = true;
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            if (odr != null)
            {
                odr.Close();
                odr.Dispose();
            }
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
            if (cmd != null) cmd = null;
            if (emailsend)
            {
                string cachekey = "CLAIMSHEADEnable_" + entitycode;
                HttpRuntime.Cache.Insert(cachekey, isenable, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
            }
        }

    }

    #endregion

	
}
