using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;

/// <summary>
/// Summary description for HealthCampDrugClassMaster
/// </summary>
public class HealthCampDrugClassMasterDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    #endregion

    #region CONSTRUCTOR
    public HealthCampDrugClassMasterDAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS
    public void SaveUpdateItem(string btnType, string Id,string ClassName, string EntryBy)
    {
        OleDbCommand cmd = null;
        string sql = "";
        try
        {
            if (btnType.Equals("Save"))
            {
                sql = "INSERT INTO HC_DRUG_CLASS_MASTER (CLASS,UPDATED_BY,UPDATE_TIME) VALUES (?,?,sysdatetime())";
            }
            else
            {
                sql = "UPDATE HC_DRUG_CLASS_MASTER SET CLASS=?,UPDATED_BY=?,UPDATE_TIME=sysdatetime() WHERE DRUG_CLASS_ID=?";
            }

            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vClass", ClassName);
            cmd.Parameters.AddWithValue("@vENTRYBY", EntryBy);
            if (btnType.Equals("Update"))
            {
                cmd.Parameters.AddWithValue("@vDrugClassId", Id);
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

    public DataTable FillDrugClassDetails()
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        try
        {
            string sql = "SELECT DRUG_CLASS_ID ,CLASS ,UPDATED_BY,(CONVERT(VARCHAR(10),UPDATE_TIME,103)+' '+RIGHT(CONVERT(VARCHAR,UPDATE_TIME,100),7))UPDATE_TIME FROM HC_DRUG_CLASS_MASTER";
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

    public bool CheckIfExists(string ClassName)
    {
        bool flag = false;
        OleDbDataReader odr = null;
        OleDbCommand cmd = null;
        try
        {
            string selectString = "SELECT CLASS FROM HC_DRUG_CLASS_MASTER WHERE CLASS=?";
            cmd = new OleDbCommand(selectString, conn);
            cmd.Parameters.AddWithValue("@vClass",ClassName);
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

    public DataTable LoadClassNameList()
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        try
        {
            string sql = "SELECT DRUG_CLASS_ID ,CLASS FROM HC_DRUG_CLASS_MASTER";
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
