using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;

/// <summary>
/// Summary description for WebFormMasterDAL
/// </summary>
public class WebFormMasterDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    #endregion

    #region CONSTRUCTORS
    public WebFormMasterDAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS
    public void InsertUpdateFormDetails(string status,string webForm, string webLoc,string userid,string id)
    {
        OleDbCommand cmd =null;
        string sql = "";
        try
        {
            if (status.Equals("Save"))
            {
                sql = "INSERT INTO MASTER_WEBFORM(FORMNAME,FORMLOCATION,ENTRYBY,ENTRYDT,FORMID) VALUES(?,?,?,SYSDATETIME(),sysdb.ssma_oracle.db_get_next_sequence_value(N'HSPRINT', N'dbo', N'SEQ_SCHDULE_APPOINTMENT'))";
            }
            else if (status.Equals("Update"))
            {
                sql = "UPDATE MASTER_WEBFORM SET FORMNAME=?,FORMLOCATION=?,ENTRYBY=?,ENTRYDT=SYSDATETIME() WHERE FORMID=?";
            }
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vWEBFORM", webForm);
            cmd.Parameters.AddWithValue("@vWEBFORMLOC", webLoc);
            cmd.Parameters.AddWithValue("@vENTRYBY", userid);
            if (status.Equals("Update"))
            {
                cmd.Parameters.AddWithValue("@vWebID", id);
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
            if (cmd != null) { cmd.Dispose(); }
            if (conn.State != ConnectionState.Closed) { conn.Close(); }
            

        }
    }

    public string GetFormID(string WebForm, string Location)
    {
        string formid = "";
        OleDbDataReader dr = null;
        OleDbCommand cmd = null;
        try
        {
            string sql = " SELECT FORMID FROM  MASTER_WEBFORM WHERE FORMNAME=? AND FORMLOCATION=? ";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vFORMNAME", WebForm.Trim().ToLower());
            cmd.Parameters.AddWithValue("@vFORMLOCATION", Location.Trim().ToLower());
            conn.Open();
            dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                formid = Convert.ToString(dr["FORMID"]);
            }
            dr.Close();
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (dr != null)
                dr.Close();
        }
        return formid;
    }
#endregion
}
