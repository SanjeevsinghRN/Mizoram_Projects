using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;
using System.Collections;
using System.Data.SqlClient;

/// <summary>
/// Summary description for ZoneDAL
/// </summary>
public class ZoneDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    SqlConnection conn1 = new SqlConnection(ConfigurationManager.ConnectionStrings["sqlConn2"].ConnectionString);
    #endregion

    #region CONSTRUCTOR
    public ZoneDAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PUBLIC METHODS
    public DataTable Fillzonedetails(Aff_ZoneBO objZoneBo)
    {
        DataTable globalDataTable = new DataTable();
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        string query_main = "";
        try
        {
            query_main = " SELECT PAYERCODE ENTITYCODE,b.entityname,a.ZONENAME FROM AFF_ZONE a,HSENTITY_VIEW b WHERE a.PAYERCODE=b.entitycode AND a.PAYERCODE=? ORDER BY b.entityname ";
            cmd = new OleDbCommand(query_main, conn);
            adpt = new OleDbDataAdapter(cmd);
            cmd.Parameters.AddWithValue("vENTITYCODE", objZoneBo.PayerCode);
            adpt.Fill(globalDataTable);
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
        return globalDataTable;
    }

    public void SaveZone(Aff_ZoneBO objZoneBo)
    {

        string sql = "";
        if (objZoneBo.Type)
        {
            sql = "UPDATE AFF_ZONE SET ZONENAME=ZONENAME +'|'+ ? WHERE PAYERCODE=?";
        }
        else
        {
            sql = "INSERT INTO AFF_ZONE(ZONENAME,PAYERCODE) VALUES(?,?)";
        }
        OleDbCommand cmd = new OleDbCommand(sql, conn);
        cmd.Parameters.AddWithValue("vZONENAME", objZoneBo.ZoneName);
        cmd.Parameters.AddWithValue("vEntitycode", objZoneBo.PayerCode);
        try
        {
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (cmd != null) { cmd.Dispose(); }
        }
    }

    public void DeleteZone(Aff_ZoneBO objZoneBo)
    {
        string sql = "";
        OleDbCommand cmd = null;
        if (objZoneBo.ZoneName.Length > 2)
        {
            sql = "UPDATE AFF_ZONE SET ZONENAME=? WHERE PAYERCODE=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("vdistrict", objZoneBo.ZoneName);
            cmd.Parameters.AddWithValue("vEntitycode", objZoneBo.PayerCode);
        }
        else
        {
            sql = "DELETE FROM AFF_ZONE WHERE PAYERCODE=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("vEntitycode", objZoneBo.PayerCode);
        }
        try
        {
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (cmd != null) { cmd.Dispose(); }
        }
    }

    public DataTable GetAffZone()
    {
        SqlCommand cmd = null;
        SqlDataAdapter Adt = null;
        DataTable dt = null;
        try
        {
            string sql = "SELECT ZONENAME,PAYERCODE FROM AFF_ZONE";
            cmd = new SqlCommand(sql, conn1);
            Adt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            Adt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (Adt !=null) Adt.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }

    public DataTable GetTPAZone()
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataTable branchdt = null;
        string sql = "select tpazone from tpazone";
        try
        {
            cmd = new OleDbCommand(sql, conn);
            adpt = new OleDbDataAdapter(cmd);
            branchdt = new DataTable();
            adpt.Fill(branchdt);
        }
        catch (Exception ex)
        {
            throw (ex);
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
        return branchdt;
    }
    #endregion
}
