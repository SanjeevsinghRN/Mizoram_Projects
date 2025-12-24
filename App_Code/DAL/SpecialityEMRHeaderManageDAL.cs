using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;

/// <summary>
/// Summary description for SpecialityEMRHeaderManageDAL
/// </summary>
public class SpecialityEMRHeaderManageDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    #endregion

    #region CONSTRUCTOR

    public SpecialityEMRHeaderManageDAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PUBLIC METHODS

    public DataTable FillEMRGrid()
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataTable branchdt = null;

        try
        {
            branchdt = new DataTable();
            string sql = "SELECT a.SPECIALITYID MDID,a.SPECIALITYNAME MDNAME,b.HEADER_UNIT1,b.HEADER_UNIT2,b.HEADER_UNIT3 FROM SPECIALITY_EMRHEADER b,MEDICALSPECIALITY a WHERE a.SPECIALITYID=b.MDID";
            cmd = new OleDbCommand(sql, conn);
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(branchdt);
        }
        catch (Exception Ex)
        {
            throw Ex;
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

    public void SaveEMRDetails(string Header1, string Header2, string Header3, string mdId, string Flag)
    {
        OleDbCommand Cmd = null;
        string Sql = "";

        try
        {
            if (Flag == "Save")
            {
                Sql = "INSERT INTO SPECIALITY_EMRHEADER(HEADER_UNIT1,HEADER_UNIT2,HEADER_UNIT3,MDID) VALUES(?,?,?,?)";
            }
            else if (Flag == "Update")
            {
                Sql = "UPDATE SPECIALITY_EMRHEADER SET HEADER_UNIT1=?,HEADER_UNIT2=?,HEADER_UNIT3=? WHERE MDID=?";
            }
            Cmd = new OleDbCommand(Sql, conn);
            Cmd.Parameters.AddWithValue("@HEADER_UNIT1", Header1);
            Cmd.Parameters.AddWithValue("@HEADER_UNIT2", Header2);
            Cmd.Parameters.AddWithValue("@HEADER_UNIT3", Header3);
            Cmd.Parameters.AddWithValue("@MDID", mdId);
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
            if (Cmd != null) { Cmd.Dispose(); }
        }

    }

    public DataTable CreateSpecialityEMRHeaderCache(string mdId)
    {
        OleDbDataAdapter da = null;
        DataTable dt = new DataTable();
        OleDbCommand cmd = null;
        try
        {
            string sql = "SELECT b.HEADER_UNIT1,b.HEADER_UNIT2,b.HEADER_UNIT3,a.SPECIALITYID MDID FROM SPECIALITY_EMRHEADER b,MEDICALSPECIALITY a WHERE a.SPECIALITYID=b.MDID AND b.MDID=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@MDID", mdId);
            da = new OleDbDataAdapter(cmd);
            da.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (da != null)
            {
                da.Dispose();
            }
            if (cmd != null) { cmd.Dispose(); }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }
    #endregion
}
