using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Data.OleDb;
/// <summary>
/// Summary description for HealthCampPackageMasterDAL
/// </summary>
public class HealthCampPackageMasterDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    #endregion

    #region CONSTRUCTOR
    public HealthCampPackageMasterDAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS
    public DataTable SearchDetails(string entitycode, string srchstr)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        string condquery = "";
        string type = "";
        string specialityQuery = "";
        string subcondquery = "";
        try
        {
            if (srchstr.Length > 2)
            {
                specialityQuery += " DECLARE @SPC_ID VARCHAR; SET @SPC_ID = (SELECT TOP 1 SPECIALITYID FROM MEDICALSPECIALITY WHERE SPECIALITYNAME LIKE '%'+?+'%'); ";
                subcondquery += "  or SPECIALITY_ID LIKE '%'+@SPC_ID+'%' ";
            }
            condquery += " AND (UPPER(PACKAGE_NAME) LIKE '%'+?+'%' or UPPER(CAMP_TYPE) LIKE '%'+?+'%'"+ subcondquery+")";            
            string sql = specialityQuery+"SELECT PACKAGE_ID PACKAGEID,PACKAGE_NAME PACKAGENAME,CAMP_TYPE CAMPTYPE,SPECIALITY_ID SPECIALITY,PACKAGE_DESCRIPTION DESCRIPTION,STATUS STATUS,FLOOR(TOTAL_PACKAGE_CHARGES) TOTALCHARGE,CREATED_BY UPDATEDBY,(CONVERT(VARCHAR(10),CREATED_ON,103)+' '+RIGHT(CONVERT(VARCHAR,CREATED_ON,100),7))UPDATETIME FROM HC_PACKAGE_MASTER WHERE ENTITY_CODE=?" + condquery + "ORDER BY PACKAGE_NAME ASC";
            cmd = new OleDbCommand(sql, conn);
            if (srchstr.Length > 0)
            {
                cmd.Parameters.AddWithValue("@param4", srchstr);
            }
            cmd.Parameters.AddWithValue("@vENTITYCODE", entitycode);
            cmd.Parameters.AddWithValue("@param1", srchstr);
            cmd.Parameters.AddWithValue("@param2", srchstr);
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

    public DataTable getSpecialities()
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        try
        {
            string sql = "SELECT SPECIALITYID,SPECIALITYNAME FROM MEDICALSPECIALITY";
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

