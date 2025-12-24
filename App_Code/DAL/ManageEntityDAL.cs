using System;
using System.Data;
using System.Data.OleDb;
using System.Configuration;
using System.Web;

public class ManageEntityDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    #endregion

    #region PUBLIC METHODS
    public ManageEntityDAL()
	{
		//
		// TODO: Add constructor logic here
		//
	}
    public DataTable FillEntitydetails(string Textsearch, string entitycode, string userRole)
    {
        string conquery = "";
        string query_main = "";
        string serachkey = Textsearch.Trim().ToUpper();
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataTable globalDataTable = null;

        try
        {
            globalDataTable = new DataTable();

            if (serachkey.Contains("'"))
            {
                serachkey = serachkey.Replace("'", "''");
            }

            if (userRole.Contains("Power User"))
            {
                if (!userRole.Contains("HS"))
                {
                    conquery = " and CREATEDBY=? ";
                }
            }
            if (serachkey.Length > 2)
            {
                conquery = conquery + " and ( UPPER(ENTITYNAME) like '%'+?+'%' or UPPER(ENTITYCODE) like '%'+?+'%' OR UPPER(LOC) like '%'+?+'%' OR UPPER(ENTITYTYPE_DISPLAY) like '%'+?+'%'  OR UPPER(PHONE1) like '%'+?+'%'  OR UPPER(EMAIL) like '%'+?+'%') ";
            }
            if (userRole.Contains("LabSync Power User"))
            {
                query_main = "SELECT ENTITYCODE,ENTITYNAME,ENTITYTYPE,(case(substring(ENTITYCODE,0,2)) when 'L_' Then 'Lab' when 'V_' THEN 'Vendor' END) ENTITYTYPE_DISPLAY,LOC,PHONE1,EMAIL FROM power_entityview WHERE (substring(ENTITYCODE,0,2) ='L_'  OR substring(ENTITYCODE,0,2) ='V_') and entitycode IS NOT NULL";
            }
            else
            {
                query_main = "SELECT ENTITYCODE,ENTITYNAME,ENTITYTYPE,ENTITYTYPE_DISPLAY,LOC,PHONE1,EMAIL FROM power_entityview WHERE entitycode IS NOT NULL";
            }

            query_main = query_main + conquery + " order by ENTITYNAME asc";
            cmd = new OleDbCommand(query_main, conn);

            if (userRole.Contains("Power User"))
            {
                if (!userRole.Contains("HS"))
                {
                    cmd.Parameters.AddWithValue("@CREATEDBY", entitycode);

                }
            }
            if (serachkey.Length > 2)
            {
                cmd.Parameters.AddWithValue("@param1", serachkey);
                cmd.Parameters.AddWithValue("@param2", serachkey);
                cmd.Parameters.AddWithValue("@param3", serachkey);
                cmd.Parameters.AddWithValue("@param4", serachkey);
                cmd.Parameters.AddWithValue("@param5", serachkey);
                cmd.Parameters.AddWithValue("@param6", serachkey);
            }
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(globalDataTable);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (adpt != null) adpt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }

        return globalDataTable;
    }
    #endregion
}
