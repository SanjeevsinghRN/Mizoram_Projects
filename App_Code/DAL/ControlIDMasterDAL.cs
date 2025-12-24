using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;

/// <summary>
/// Summary description for ControlIDMasterDAL
/// </summary>
public class ControlIDMasterDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    #endregion

    #region CONSTRUCTOR
    public ControlIDMasterDAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS
    public DataTable CreateControlIdCache()
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = new DataTable();
        try
        {
            string sql = "SELECT a.FORMNAME,b.*,(convert(varchar(10), b.ENTRYDT,103)+' '+RIGHT(convert(varchar,b.ENTRYDT,100),7)) ENTRYDT1 FROM  MASTER_WEBFORM a,MASTER_WEBCONTROL b WHERE a.FORMID=b.FORMID ORDER BY LOWER(FORMNAME),LOWER(WEBCONTROLID)";

            cmd = new OleDbCommand(sql, conn);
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
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public void InsertUpdateContrilId(string BtnTxt, MASTER_WEBFORMBO objWebFromBO, string userid, string ViewID)
    {
        OleDbCommand cmd = null;
        try
        {
            string sql = "";
            if (BtnTxt.Equals("Save"))
            {
                sql = "INSERT INTO MASTER_WEBCONTROL(WEBCONTROLID,DEFAULTVALUE,CONTROLTYPE,FORMID,ENTRYBY,ENTRYDT,CONTROLID) VALUES(?,?,?,?,?,sysdatetime(),sysdb.ssma_oracle.db_get_next_sequence_value(N'HSPRINT', N'dbo',N'SEQ_SCHDULE_APPOINTMENT'))";
            }
            else
            {
                sql = "UPDATE MASTER_WEBCONTROL SET WEBCONTROLID=?,DEFAULTVALUE=?,CONTROLTYPE=?,FORMID=?,ENTRYBY=?,ENTRYDT=sysdatetime() WHERE CONTROLID=?";
            }
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vWEBCONTROLID", objWebFromBO.ControlRolId);
            cmd.Parameters.AddWithValue("@vWEBCONTROLID", objWebFromBO.DefaultControlValue);
            cmd.Parameters.AddWithValue("@vCONTROLTYPE", objWebFromBO.ControlType);
            cmd.Parameters.AddWithValue("@vFORMID", objWebFromBO.WebControlId);
            cmd.Parameters.AddWithValue("@vENTRYBY", userid);

            if (BtnTxt.Equals("Update"))
            {
                cmd.Parameters.AddWithValue("@vCONTROLID", ViewID);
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
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (cmd != null)
            {
                cmd.Dispose();
            }
        }
    }

    public DataTable  CreateWebFormsCache()
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da=null;
        DataTable dt = new DataTable();
        try
        {
            string sql = "SELECT FORMID,FORMNAME,FORMLOCATION,ENTRYBY,ENTRYDT,(convert(varchar(10), ENTRYDT,103)+' '+RIGHT(convert(varchar, ENTRYDT,100),7)) ENTRYDT1 FROM MASTER_WEBFORM ORDER BY LOWER(FORMNAME)";
            cmd = new OleDbCommand(sql, conn);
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
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }
    #endregion
}
