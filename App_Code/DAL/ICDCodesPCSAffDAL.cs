using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;

/// <summary>
/// Summary description for ICDCodesPCSAffDAL
/// </summary>
public class ICDCodesPCSAffDAL
{
    #region private fields
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    #endregion

    #region Constructor
	public ICDCodesPCSAffDAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PublicMethods
    public void Icdpcsaffiliation(string icdcode, string icdcodedesc, string pcscode, string pcscodedesc, string speciality)
    {
        OleDbCommand Cmd = null;
        string sql = "";
        try
        {
            sql = "INSERT INTO ICDPCSAFFILIATION(ICDCODE,ICDCODEDESC,PCSCODE,PCSCODEDESC,SPECIALITY) VALUES(?,?,?,?,?)";
            Cmd = new OleDbCommand(sql, conn);
            Cmd.Parameters.AddWithValue("@vICDCODE", icdcode);
            Cmd.Parameters.AddWithValue("@vICDCODEDESC", icdcodedesc);
            Cmd.Parameters.AddWithValue("@PCSCODE", pcscode);
            Cmd.Parameters.AddWithValue("@PCSCODEDESC", pcscodedesc);
            Cmd.Parameters.AddWithValue("@vSPECIALITY", speciality);
            conn.Open();
            Cmd.ExecuteNonQuery();
            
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
            if (Cmd != null)
            {
                Cmd.Dispose();
            }
        }
    }

    public DataTable Fillic10pcs(string icdcode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter Da = null;
        DataTable Dt = null; 
        string sql = "";       
        try
        {
            Dt =new DataTable();
            sql = "SELECT ICDCODE,ICDCODEDESC,PCSCODE,PCSCODEDESC,SPECIALITY  FROM ICDPCSAFFILIATION where ICDCODE=?  ";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vICDCODE", icdcode);
            Da = new OleDbDataAdapter(cmd);
            Da.Fill(Dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (Da != null) { Da.Dispose(); }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return Dt;
    }

    public void DeleteIcdpcsaffiliation(string icdcode, string pcscode)
    {
        OleDbCommand Cmd = null;
        string sql = "";
        try
        {
            sql = "delete from ICDPCSAFFILIATION where ICDCODE=? and PCSCODE=?";
            Cmd = new OleDbCommand(sql, conn);
            Cmd.Parameters.AddWithValue("@vICDCODE", icdcode);
            Cmd.Parameters.AddWithValue("@VPCSCODE", pcscode);
            conn.Open();
            Cmd.ExecuteNonQuery();
           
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
            if (Cmd != null)
            {
                Cmd.Dispose();
            }
        }
    }
    #endregion
}
