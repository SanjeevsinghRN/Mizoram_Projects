using System;
using System.Data;
using System.Data.OleDb;
using System.Configuration;
using System.Web;
using System.Data.SqlClient;

public class EnablePayerValidatorRoleDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    SqlConnection conn1 = new SqlConnection(ConfigurationManager.ConnectionStrings["sqlConn2"].ConnectionString);
    #endregion

    #region PUBLIC METHODS

    public EnablePayerValidatorRoleDAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }

    public void UpdateInsertEnablePayerRole(string entitycode, string entityname, string Status)
    {
        OleDbCommand cmd = null;
        OleDbDataReader odr = null;
        try
        {
            string Query = "";
            string message = "";
            string sql = "select * from entity_vrole where entitycode=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@ventitycode", entitycode);
            conn.Open();
            odr = cmd.ExecuteReader();
            if (odr.Read())
            {
                Query = "UPDATE entity_vrole SET VSTATUS=? WHERE entitycode=?";
                cmd = new OleDbCommand(Query, conn);
                cmd.Parameters.AddWithValue("@VSTATUS", Status);
                cmd.Parameters.AddWithValue("@entitycode",entitycode);
                cmd.ExecuteNonQuery();
            }
            else
            {
                Query = "INSERT INTO entity_vrole(entitycode,entityname,vstatus) VALUES(?,?,?)";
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
            if (odr != null) odr.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }

    }

    public void UpdateInsertBillEnable(string entitycode, string entityname, string Status)
    {
        OleDbCommand cmd = null;
        OleDbDataReader odr = null;
        try
        {
            string Query = "";
            string message = "";
            string sql = "select * from entity_vrole where entitycode=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@ventitycode", entitycode);
            conn.Open();
            odr = cmd.ExecuteReader();
            if (odr.Read())
            {
                Query = "UPDATE ENTITY_VROLE SET CL_BILL_VSTATUS=? WHERE ENTITYCODE=?";
                cmd = new OleDbCommand(Query, conn);
                cmd.Parameters.AddWithValue("@VSTATUS", Status);
                cmd.Parameters.AddWithValue("@entitycode", entitycode);
                cmd.ExecuteNonQuery();
            }
            else
            {
                Query = "INSERT INTO ENTITY_VROLE(ENTITYCODE,ENTITYNAME,CL_BILL_VSTATUS) VALUES(?,?,?)";
                cmd = new OleDbCommand(Query, conn);
                cmd.Parameters.AddWithValue("@entitycode", entitycode);
                cmd.Parameters.AddWithValue("@entityname", entityname);               
                cmd.Parameters.AddWithValue("@CL_BILL_VSTATUS", "Y");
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
            if (odr != null) odr.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }

    }

    public void UpdateInsertUserZoneEnable(string entitycode, string entityname, string Status)
    {
        OleDbCommand cmd = null;
        OleDbDataReader odr = null;
        try
        {
            string Query = "";
            string message = "";
            string sql = "select * from entity_vrole where entitycode=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@ventitycode", entitycode);
            conn.Open();
            odr = cmd.ExecuteReader();
            if (odr.Read())
            {
                Query = "UPDATE ENTITY_VROLE SET USERZONEAFF=? WHERE ENTITYCODE=?";
                cmd = new OleDbCommand(Query, conn);
                cmd.Parameters.AddWithValue("@USERZONEAFF", Status);
                cmd.Parameters.AddWithValue("@entitycode", entitycode);
                cmd.ExecuteNonQuery();
            }
            else
            {
                Query = "INSERT INTO ENTITY_VROLE(ENTITYCODE,ENTITYNAME,USERZONEAFF) VALUES(?,?,?)";
                cmd = new OleDbCommand(Query, conn);
                cmd.Parameters.AddWithValue("@entitycode", entitycode);
                cmd.Parameters.AddWithValue("@entityname", entityname);               
                cmd.Parameters.AddWithValue("@USERZONEAFF", "Y");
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
            if (odr != null) odr.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }

    }

    public void UpdateInsertSeniorValidatorrole(string entitycode, string entityname, string Status)
    {
        OleDbCommand cmd = null;
        OleDbDataReader odr = null;
        try
        {
            string Query = "";
            string message = "";
            string sql = "select * from entity_vrole where entitycode=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@ventitycode", entitycode);
            conn.Open();
            odr = cmd.ExecuteReader();
            if (odr.Read())
            {
                Query = "UPDATE ENTITY_VROLE SET SENIORVALIDATORROLE=? WHERE ENTITYCODE=?";
                cmd = new OleDbCommand(Query, conn);
                cmd.Parameters.AddWithValue("@SENIORVALIDATORROLE", Status);
                cmd.Parameters.AddWithValue("@entitycode", entitycode);
                cmd.ExecuteNonQuery();
            }
            else
            {
                Query = "INSERT INTO ENTITY_VROLE(ENTITYCODE,ENTITYNAME,SENIORVALIDATORROLE) VALUES(?,?,?)";
                cmd = new OleDbCommand(Query, conn);
                cmd.Parameters.AddWithValue("@entitycode", entitycode);
                cmd.Parameters.AddWithValue("@entityname", entityname);
                cmd.Parameters.AddWithValue("@SENIORVALIDATORROLE", "Y");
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
            if (odr != null) odr.Dispose();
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
            string sql = "select  entitycode, entityname,(CASE WHEN vstatus IS NULL THEN 'N' ELSE vstatus END) vstatus,(CASE WHEN CL_BILL_VSTATUS IS NULL THEN 'N' ELSE CL_BILL_VSTATUS END) CL_BILL_VSTATUS,(CASE WHEN USERZONEAFF IS NULL THEN 'N' ELSE USERZONEAFF END) USERZONEAFF,(CASE WHEN SENIORVALIDATORROLE IS NULL THEN 'N' ELSE SENIORVALIDATORROLE END) SENIORVALIDATORROLE FROM(SELECT a.tpacode entitycode,a.tpaname entityname,b.vstatus,b.CL_BILL_VSTATUS,b.USERZONEAFF,b.SENIORVALIDATORROLE  FROM MASTERTPA a LEFT OUTER JOIN entity_vrole b ON a.tpacode=b.entitycode)AA order by entityname";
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
  
    public void isvroleEnable_Entity(string entitycode)
    {
        bool isenable = false;
        SqlCommand cmd = null;
        SqlDataReader odr = null;
        try
        {
            string sql = "SELECT entitycode, entityname, vstatus FROM ENTITY_VROLE  where entitycode=@ventitycode and vstatus=@vstatus";
            cmd = new SqlCommand(sql, conn1);
            cmd.Parameters.AddWithValue("@ventitycode", entitycode.Trim());
            cmd.Parameters.AddWithValue("@vstatus", "Y");
            conn1.Open();
            odr = cmd.ExecuteReader();
            if (odr.Read())
                isenable = true;
            string cachekey = "VRoleEnable_" + entitycode;
            HttpRuntime.Cache.Insert(cachekey, isenable, null, DateTime.Now.AddDays(1), TimeSpan.Zero);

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
           
        }

    }

    public bool isPayerPlatformEnable(string entitycode)
    {
        DataTable dt = null;
        SqlCommand cmd = null;
        SqlDataReader odr = null;
        bool isenable = false;
        try
        {
            string sql = "SELECT ENTITYCODE,PLATFORM FROM ENTITY_INVOICE WHERE  ENTITYCODE=@vENTITYCODE AND LOWER(PLATFORM)=LOWER(@vPLATFORM)";
            cmd = new SqlCommand(sql, conn1);
            cmd.Parameters.AddWithValue("@vENTITYCODE", entitycode.Trim());
            cmd.Parameters.AddWithValue("@vPLATFORM", "Payer Information System");
            conn1.Open();
            odr = cmd.ExecuteReader();
            if (odr.Read())
            {
                isenable = true;
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (odr != null) odr.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
            if (cmd != null) cmd.Dispose();
        }
        return isenable;

    }

    public bool isSeniorRoleEnable(string entitycode)
    {
        bool isenable = false;
        SqlCommand cmd = null;
        SqlDataReader odr = null;
        try
        {
            string sql = "SELECT entitycode, entityname,SENIORVALIDATORROLE FROM ENTITY_VROLE  where entitycode=@ventitycode and SENIORVALIDATORROLE=@vstatus";
            cmd = new SqlCommand(sql, conn1);
            cmd.Parameters.AddWithValue("@ventitycode", entitycode.Trim());
            cmd.Parameters.AddWithValue("@vstatus", "Y");
            conn1.Open();
            odr = cmd.ExecuteReader();
            if (odr.Read())
            {
                isenable = true;
            }
            //string cachekey = "VRoleEnable_" + entitycode;
            //HttpRuntime.Cache.Insert(cachekey, isenable, null, DateTime.Now.AddDays(1), TimeSpan.Zero);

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

        }
        return isenable;
    }

    #endregion

}
