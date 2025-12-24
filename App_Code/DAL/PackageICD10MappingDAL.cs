using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;
using System.Data.SqlClient;

/// <summary>
/// Summary description for PackageICD10MappingDAL
/// </summary>
public class PackageICD10MappingDAL
{
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    SqlConnection conn1 = new SqlConnection(ConfigurationManager.ConnectionStrings["sqlConn2"].ConnectionString);
    OleDbCommand cmd = null;
    OleDbDataAdapter adpt = null;

	public PackageICD10MappingDAL()
	{
		//
		// TODO: Add constructor logic here
		//
	}

    public DataTable FillPKGIC10PCS(string entityCode, string PkgCode)
    {
        DataTable columnDt = null;
        try
        {
        string sql = "SELECT ENTITYCODE,PKGCODE,a.ICDCODE,PCSCODE,PROCEDURE_DESCRIPTION,DESCRIPTION FROM(SELECT PKGCODE,ICDCODE,PCSCODE,ENTITYCODE,PROCEDURE_DESCRIPTION FROM(SELECT PKGCODE,ICDCODE,PCSCODE,ENTITYCODE   FROM  PKGANDICDMAPPING  WHERE ENTITYCODE=? and PKGCODE=? )a LEFT OUTER JOIN PACKAGEDESCRIPTION b ON(a.PKGCODE=b.PROCEDURECODE AND a.ENTITYCODE=b.PAYERCODE))a LEFT OUTER JOIN ICD10PCS b ON(a.PCSCODE=b.ICDCODE) ";
        cmd = new OleDbCommand(sql, conn);
        cmd.Parameters.AddWithValue("vENTITYCODE", entityCode);
        cmd.Parameters.AddWithValue("vPKGCODE", PkgCode);
         columnDt = new DataTable();
        adpt = new OleDbDataAdapter(cmd);
        adpt.Fill(columnDt);
        }
        catch(Exception Ex)
        {
            throw (Ex);
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (adpt != null) adpt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return columnDt;
    }

    public void DeletePackage(PKGANDICDMAPPING pkg)
    {       
        string query = "delete from PKGANDICDMAPPING where ENTITYCODE=? and PKGCODE=? and ICDCODE=? and PCSCODE =? ";
        try
        {
            cmd = new OleDbCommand(query, conn);
            cmd.Parameters.AddWithValue("@vENTITYCODE", pkg.EntityCode);
            cmd.Parameters.AddWithValue("@vPKGCODE", pkg.PkgCode);
            cmd.Parameters.AddWithValue("@vICDCODE", pkg.ICDCode);
            cmd.Parameters.AddWithValue("@vPCSCODE", pkg.PCSCode);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception Ex)
        {
            throw (Ex);
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if(cmd != null) cmd.Dispose();
        }
    }

    public void InsertPackage(PKGANDICDMAPPING pkg)
    {
        string sql = "INSERT INTO PKGANDICDMAPPING(ENTITYCODE,PKGCODE,ICDCODE,PCSCODE) VALUES(?,?,?,?)";
       try
        {
            cmd = conn.CreateCommand();
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vENTITYCODE", pkg.EntityCode);
            cmd.Parameters.AddWithValue("@vPKGCODE", pkg.PkgCode);
            cmd.Parameters.AddWithValue("@vICDCODE", pkg.ICDCode);
            cmd.Parameters.AddWithValue("@vPCSCODE", pkg.PCSCode);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception Ex)
        {
            throw (Ex);
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if(cmd != null) cmd.Dispose(); 
        }
    }

    public DataTable CPTcode()
    {
        DataTable columnDt = null;
        try
        {
       
        string sql = "SELECT ICDCODE cptcodes, DESCRIPTION GROUPS FROM ICD10PCS order by DESCRIPTION";
        cmd = new OleDbCommand(sql, conn);
        columnDt = new DataTable();
        adpt = new OleDbDataAdapter(cmd);
        adpt.Fill(columnDt);
        }
        catch (Exception Ex)
        {
            throw (Ex);
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (adpt != null) adpt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
           
        }
        return columnDt;
    }
    public DataTable ICDcode()
    {
        DataTable columnDt = null;
        try
        {

            string sql = "SELECT DIAGNOSIS_CODE,DESCRIPTION from micd order by DIAGNOSIS_CODE";
            cmd = new OleDbCommand(sql, conn);
            columnDt = new DataTable();
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(columnDt);
        }
        catch (Exception Ex)
        {
            throw (Ex);
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (adpt != null) adpt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }

        }
        return columnDt;
    }

    public DataTable CPTorPackagecode(string payercode)
    {
        SqlCommand sCmd = null;
        SqlDataAdapter sAdpt = null;
        DataTable columnDt = null;
        try
        {

            string sql = "SELECT PROCEDURECODE cptcodes,PROCEDURE_DESCRIPTION as GROUPS FROM PACKAGEDESCRIPTION WHERE payercode=@vPAYERCODE ORDER BY PROCEDURE_DESCRIPTION";
            sCmd = new SqlCommand(sql, conn1);
            sCmd.Parameters.AddWithValue("@vPAYERCODE", payercode);
            columnDt = new DataTable();
            sAdpt = new SqlDataAdapter(sCmd);
            sAdpt.Fill(columnDt);
        }
        catch (Exception Ex)
        {
            throw (Ex);
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (adpt != null) adpt.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }

        }
        return columnDt;
        
    }
}
