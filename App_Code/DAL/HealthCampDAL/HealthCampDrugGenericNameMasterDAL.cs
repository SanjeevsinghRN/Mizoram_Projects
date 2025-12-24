using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;

/// <summary>
/// Summary description for HealthCampDrugGenericNameDAL
/// </summary>
public class HealthCampDrugGenericNameMasterDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    #endregion

    #region CONSTRUCTORS
    public HealthCampDrugGenericNameMasterDAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS
    public void SaveUpdateItem(string btnType, string Id, string GenericName, string EntryBy)
    {
        OleDbCommand cmd = null;
        string sql = "";
        try
        {
            if (btnType.Equals("Save"))
            {
                sql = "INSERT INTO HC_DRUG_GENERIC_NAME_MASTER (GENERIC_NAME,UPDATED_BY,UPDATE_TIME) VALUES (?,?,sysdatetime())";
            }
            else
            {
                sql = "UPDATE HC_DRUG_GENERIC_NAME_MASTER SET GENERIC_NAME=?,UPDATED_BY=?,UPDATE_TIME=sysdatetime() WHERE GENERIC_NAME_ID=?";
            }

            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vGenericName", GenericName);
            cmd.Parameters.AddWithValue("@vENTRYBY", EntryBy);
            if (btnType.Equals("Update"))
            {
                cmd.Parameters.AddWithValue("@vDrugGENERIC_NAMEId", Id);
            }
            conn.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (conn.State != ConnectionState.Closed) { conn.Close(); }
            if (cmd != null) { cmd.Dispose(); }
        }
    }

    public DataTable FillGenericNameDetails()
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        try
        {
            string sql = "SELECT GENERIC_NAME_ID ,GENERIC_NAME ,UPDATED_BY,(CONVERT(VARCHAR(10),UPDATE_TIME,103)+' '+RIGHT(CONVERT(VARCHAR,UPDATE_TIME,100),7))UPDATE_TIME FROM HC_DRUG_GENERIC_NAME_MASTER";
            cmd = new OleDbCommand(sql, conn);
            adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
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
        return dt;
    }

    public bool CheckIfExists(string GenericName)
    {
        bool flag = false;
        OleDbDataReader odr = null;
        OleDbCommand cmd = null;
        try
        {
            string selectString = "SELECT GENERIC_NAME FROM HC_DRUG_GENERIC_NAME_MASTER WHERE GENERIC_NAME=?";
            cmd = new OleDbCommand(selectString, conn);
            cmd.Parameters.AddWithValue("@vGenericName", GenericName);
            conn.Open();
            odr = cmd.ExecuteReader();
            if (odr.Read())
            {
                flag = true;
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (odr != null) { odr.Close(); odr.Dispose(); }
            if (cmd != null) { cmd.Dispose(); }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return flag;
    }

    public DataTable LoadGenericNameList()
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        try
        {
            string sql = "SELECT GENERIC_NAME_ID ,GENERIC_NAME FROM HC_DRUG_GENERIC_NAME_MASTER";
            cmd = new OleDbCommand(sql, conn);
            adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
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
        return dt;
    }
    #endregion
}
