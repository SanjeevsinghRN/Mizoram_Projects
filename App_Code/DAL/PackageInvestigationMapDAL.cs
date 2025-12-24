using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Data.OleDb;
using System.Data.SqlClient;

/// <summary>
/// Summary description for PackageInvestigationMapDAL
/// </summary>
public class PackageInvestigationMapDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    SqlConnection conn1 = new SqlConnection(ConfigurationManager.ConnectionStrings["SQLconn2"].ConnectionString);
    #endregion

    #region CONSTRUCTORS
    public PackageInvestigationMapDAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS

    public DataTable GetDetails( string entitycode)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        string sql = "";
        try
        { 
            sql ="select * from PACKAGE_INVESTIGATIONS_MAP where entitycode=?";           
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vEntityCode", entitycode);           
            adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (adpt != null) { adpt.Dispose(); }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public void InsertpkgInvestigationDetails(DataTable exldt, string entitycode,string userid)
    {
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("PACKAGE_INVESTIGATION_MAP_BULK_UPLOAD", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            SqlParameter param = cmd.Parameters.AddWithValue("@PKGMAP", SqlDbType.Structured);
            param.Value = exldt;
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            cmd.Parameters.AddWithValue("@UserID", userid);  
            conn1.Open();
            cmd.ExecuteNonQuery();
        }
        catch (SqlException sqlex)
        {
            throw sqlex;
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (conn1.State == ConnectionState.Open)
            {
                conn1.Close();
            }
        }
    }

    public DataTable GetPrePostOPDetails(string entitycode)
    //public DataTable GetPrePostOPDetails()
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        string sql = "";
        try
        {
            sql = "select DCTESTID,DCTESTNAME from HC_DIAG_TEST_MASTER where ENTITY_CODE=?";
            //sql = "select DCTESTID,DCTESTNAME from HC_DIAG_TEST_MASTER ";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vEntityCode", entitycode);
            adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (adpt != null) { adpt.Dispose(); }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public void InsertpkgDetails(string Procedurecode,string procName, string PreOP,string PostOP,string entitycode, string userid)
    {
        OleDbCommand cmd = null;
        string sql = "";
        try
        {

            sql = "INSERT INTO PACKAGE_INVESTIGATIONS_MAP (ENTITYCODE,PROCEDURECODE,PREOPINVESTIGATION,POSTOPINVESTIGATION,UPDATEDBY,UPDATETIME,PROCEDURENAME)VALUES(?,?,?,?,?,SYSDATETIME(),?)";
            cmd = new OleDbCommand( sql, conn);         
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            cmd.Parameters.AddWithValue("@PROCEDURECODE", Procedurecode.Trim());
            if (PreOP.Trim().Length > 0)
            {
                cmd.Parameters.AddWithValue("@PREOPINVESTIGATION", PreOP.Trim());
            }
            else
            {
                cmd.Parameters.AddWithValue("@PREOPINVESTIGATION", DBNull.Value);
            }
            if (PostOP.Trim().Length > 0)
            {
                cmd.Parameters.AddWithValue("@POSTOPINVESTIGATION", PostOP.Trim());
            }
            else
            {
                cmd.Parameters.AddWithValue("@POSTOPINVESTIGATION", DBNull.Value);
            }
            cmd.Parameters.AddWithValue("@UPDATEDBY", userid);
            cmd.Parameters.AddWithValue("@PROCEDURENAME", procName);
            conn.Open();
            cmd.ExecuteNonQuery();
        }      
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
            if (cmd != null) cmd.Dispose();
        }
    }


    public void DeletepkgDetails(string entitycode, string mapid)
    {
        OleDbCommand cmd = null;
        string sql = "";
        try
        {
            sql = "DELETE FROM  PACKAGE_INVESTIGATIONS_MAP WHERE ENTITYCODE=? and PACKAGEINVESTIGATIONSMAPID=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            cmd.Parameters.AddWithValue("@PACKAGEINVESTIGATIONSMAPID", mapid);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
            if (cmd != null) cmd.Dispose();
        }
    }

    public DataTable getpackagedetails(string procCode, string Entitycode, string PreOP, string PostOP)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        string sql = "";
        string subqry = "";
        try
        {
            if (PreOP != "")
            {
                subqry = "and PREOPINVESTIGATION=?";
            }
            if (PostOP != "")
            {
                subqry += " and POSTOPINVESTIGATION=?";
            }
            sql = "select * from PACKAGE_INVESTIGATIONS_MAP where ENTITYCODE=? and PROCEDURECODE=? " + subqry + "";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@EntityCode", Entitycode);
            cmd.Parameters.AddWithValue("@PROCEDURECODE", procCode);
            if (PreOP.Length > 0)
            {
                cmd.Parameters.AddWithValue("@PREOPINVESTIGATION", PreOP);
            }
            if(PostOP.Length>0)
            {
                 cmd.Parameters.AddWithValue("@POSTOPINVESTIGATION", PostOP);
            }
            adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (adpt != null) { adpt.Dispose(); }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }
    #endregion
}
