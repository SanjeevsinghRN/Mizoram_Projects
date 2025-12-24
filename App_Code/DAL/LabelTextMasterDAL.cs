using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.OleDb;

public class LabelTextMasterDAL
{
    #region PRIVATE METHODS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    int CacheExp = 60;
    #endregion

    #region CONSTRUCTOR
    public LabelTextMasterDAL()
    {

    }
    #endregion

    #region PUBLIC METHODS
    public void FillGrid(string entitycode)
    {
        string sql = "";
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = new DataTable();

        try
        {
            sql = "SELECT w.FORMNAME,c.WEBCONTROLID,l.CONTROLIDTEXT,l.ENTRYBY,(CONVERT(VARCHAR(10),l.ENTRYDT,103)+' '+RIGHT(CONVERT(VARCHAR,l.ENTRYDT,100),7)) ENTRYDT,l.CONTROLID,l.FORMID FROM MASTER_LABELTEXT l,MASTER_WEBCONTROL c,MASTER_WEBFORM w WHERE ENTITYCODE=? AND l.CONTROLID=c.CONTROLID AND w.FORMID=l.FORMID ORDER BY w.FORMNAME";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vENTITYCODE", entitycode);
            da = new OleDbDataAdapter(cmd);
            da.Fill(dt);
            string Cachekey = entitycode + "_LabelMaster";
            HttpContext.Current.Cache.Insert(Cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(CacheExp));
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (cmd != null) { cmd.Dispose(); }
            if (da != null) { da.Dispose(); }
            if (dt != null) { dt.Dispose(); }
        }
    }

    public DataTable FillLabelID(string formid)
    {
         string sql = "";
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = new DataTable();

        try
        {
            sql = "SELECT CONTROLID,WEBCONTROLID FROM MASTER_WEBCONTROL WHERE CONTROLTYPE LIKE 'Label-%' AND FORMID=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@FORMID", formid);
            da = new OleDbDataAdapter(cmd);
            da.Fill(dt);
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (da != null) { da.Dispose(); }
            if (dt != null) { dt.Dispose(); }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public void SaveUpdate(MASTER_LABELTEXT label)
    {
        string sql = "";
        OleDbCommand cmd = null;
        
        try
        {
            if (label.BtnType == "Save")
            {
                sql = "INSERT INTO MASTER_LABELTEXT(CONTROLIDTEXT,ENTRYBY,ENTRYDT,ENTITYCODE,FORMID,CONTROLID) VALUES(?,?,SYSDATETIME(),?,?,?)";
            }
            else
            {
                sql = "UPDATE MASTER_LABELTEXT SET CONTROLIDTEXT=?,ENTRYBY=?, ENTRYDT=SYSDATETIME() WHERE ENTITYCODE=? AND FORMID=? AND CONTROLID=?";
            }
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@CONTROLIDTEXT", label.CONTROLIDTEXT);
            cmd.Parameters.AddWithValue("@ENTRYBY", label.ENTRYBY);
            cmd.Parameters.AddWithValue("@ENTITYCODE", label.ENTITYCODE);
            cmd.Parameters.AddWithValue("@FORMID", label.FORMID);
            cmd.Parameters.AddWithValue("@CONTROLID", label.CONTROLID);

            conn.Open();
            cmd.ExecuteNonQuery();
            cmd.Dispose();
            conn.Close();
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (cmd != null) { cmd.Dispose(); }
        }
    }

    public void GetLabelTextCache(string Formid, string Entitycode)
    {        
        string Sql = "";
        DataTable dt = null;
        OleDbDataAdapter da = null;
        OleDbCommand cmd = null;
        try
        {
            Sql = " SELECT WEBCONTROLID,CONTROLIDTEXT FROM MASTER_LABELTEXT A,MASTER_WEBCONTROL B WHERE A.CONTROLID=B.CONTROLID AND A.FORMID=? AND A.ENTITYCODE=? ";
            cmd = new OleDbCommand(Sql, conn);
            cmd.Parameters.AddWithValue("@vFORMID", Formid);
            cmd.Parameters.AddWithValue("@vENTITYCODE", Entitycode);
            da = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            da.Fill(dt);
            string cachkey = "LabelText_" + Formid + "_" + Entitycode;
            HttpRuntime.Cache.Insert(cachkey, dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));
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
            if (da != null)
            {
                da.Dispose();
            }
            if (dt != null)
            {
                dt.Dispose();
            }
        }
    }

    public void CreateWebFormsCache()
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;
        try
        {
            string sql = "SELECT FORMID,FORMNAME,FORMLOCATION,ENTRYBY,ENTRYDT,(CONVERT(VARCHAR(10),ENTRYDT,103)+' '+RIGHT(CONVERT(VARCHAR,ENTRYDT,100),7)) ENTRYDT1 FROM MASTER_WEBFORM ORDER BY LOWER(FORMNAME)";
            cmd = new OleDbCommand(sql, conn);
            da = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            da.Fill(dt);

            string CacheKey = "HSPPN_WebForms";
            HttpRuntime.Cache.Insert(CacheKey, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);

            da.Dispose();
            cmd.Dispose();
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
            if (da != null)
            {
                da.Dispose();
            }
            if (dt != null)
            {
                dt.Dispose();
            }
        }
    }
    #endregion
}
