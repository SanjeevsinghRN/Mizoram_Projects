using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;
using System.Data.SqlClient;

/// <summary>
/// Summary description for PackageSpecialityMappingDAL
/// </summary>
public class PackageSpecialityMappingDAL
{

    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    SqlConnection conn1 = new SqlConnection(ConfigurationManager.ConnectionStrings["sqlConn2"].ConnectionString);
    #endregion

    #region CONSTRUCTOR
    public PackageSpecialityMappingDAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS
    public void InsertSpeacialityMapping(string speciality, string categorty, string entitycode, string proc_code, string Status)
    {
        SqlCommand Cmd = null;
        string Sql = "";
        try
        {
            if (Status == "Insert")
            { 
            Sql = "INSERT INTO PACKAGE_SPECIALITY(SPECIALITY,PKG_CATEGORY,ENTITYCODE,PROCEDURECODE) VALUES(@vSPECIALITY,@vPKG_CATEGORY,@vEntitycode,@vPROCEDURECODE)";
            }
            else if (Status == "Update")
            {
                Sql = "UPDATE  PACKAGE_SPECIALITY SET SPECIALITY=@vSPECIALITY,PKG_CATEGORY=@vPKG_CATEGORY WHERE ENTITYCODE=@vEntitycode AND PROCEDURECODE=@vPROCEDURECODE";           
            }
            Cmd = new SqlCommand(Sql, conn1);
            Cmd.Parameters.AddWithValue("@vSPECIALITY", speciality);
            Cmd.Parameters.AddWithValue("@vPKG_CATEGORY", categorty);
            Cmd.Parameters.AddWithValue("@vEntitycode", entitycode);
            Cmd.Parameters.AddWithValue("@vPROCEDURECODE", proc_code);        
             conn1.Open();
            Cmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
            if (Cmd != null)
            {
                Cmd.Dispose();
            }
        }

    }

    public DataTable FillPkg_SpecialityMapping(string entitycode)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt =null;
       
        try
        {
            dt = new DataTable();
            string selectQry = "SELECT a.PAYERCODE,a.PROCEDURECODE,a.PROCEDURE_DESCRIPTION,a.SPECIALITY,PKG_CATEGORY,(CASE WHEN(b.PROCEDURECODE) IS NULL THEN 0 ELSE 1 END) INSERT_UPDATE FROM PACKAGEDESCRIPTION a LEFT OUTER JOIN PACKAGE_SPECIALITY b ON (a.payercode=b.ENTITYCODE AND a.PROCEDURE_DESCRIPTION=b.PROCEDURECODE) WHERE a.payercode=@vpayercode order by PROCEDURECODE";
            cmd = new SqlCommand(selectQry, conn1);
            cmd.Parameters.AddWithValue("@vpayercode", entitycode); 
            da = new SqlDataAdapter(cmd);
            da.Fill(dt);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (da != null) { da.Dispose(); }
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }
    #endregion
}
