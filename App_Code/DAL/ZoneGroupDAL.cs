using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;

/// <summary>
/// Summary description for ZoneGroupDAL
/// </summary>
public class ZoneGroupDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    #endregion

    #region CONSTRUCTOR
    public ZoneGroupDAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS
    public void SaveZone(string type,string zone,string entitycode,string userid,string Zonegroupid)
    {
        OleDbCommand cmd = null;
        string sql = "";
        try
        {
        if (type=="Update")
        {
            sql = "UPDATE ZONEGROUPMASTER SET ZONEGROUPNAME=? ,ENTITYCODE=?,UPDATEDBY=? WHERE ZONEGROUPID=?";
        }
        else if (type == "Insert")
        {
            sql = "INSERT INTO ZONEGROUPMASTER(ZONEGROUPNAME,ENTITYCODE,UPDATEDBY) VALUES(?,?,?)";
        }
        cmd = new OleDbCommand(sql, conn);
        cmd.Parameters.AddWithValue("vZONENAME", zone);
        cmd.Parameters.AddWithValue("vEntitycode", entitycode);
        cmd.Parameters.AddWithValue("vUPDATEDBY", userid);
        if (type == "Update")
        {
            cmd.Parameters.AddWithValue("vZONEGROUPID",Convert.ToDouble(Zonegroupid));
        }
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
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
            if (cmd != null) { cmd.Dispose(); }
        }
    }

    public DataTable LoadZoneGroup(string entitycode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataTable branchdt = null;
        string sql = "";
        try
        {
            sql = "select zm.ZONEGROUPID,zm.ZONEGROUPNAME,zm.UPDATEDTIME,ZM.UPDATEDBY,zm.ENTITYCODE,HV.ENTITYNAME from ZONEGROUPMASTER ZM LEFT OUTER JOIN HSENTITY_VIEW HV ON ZM.ENTITYCODE=HV.ENTITYCODE where ZM.ENTITYCODE=? ORDER BY ZM.ZONEGROUPNAME ASC";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vENTITYCODE", entitycode);
            adpt = new OleDbDataAdapter(cmd);
            branchdt = new DataTable();
            adpt.Fill(branchdt);
        }
        catch (Exception ex)
        {
            throw (ex);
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


    #region ZONEGROUPZONE
    public void SaveZoneGroupZone(string zone, string entitycode, string userid, string Zonegroupid)
    {
        OleDbCommand cmd = null;
        string sql = "";
        try
        {
            sql = "INSERT INTO ZONEGROUPZONEAFFILIATION(ZONEGROUPID,ZONENAME,ENTITYCODE,UPDATEDBY) VALUES(?,?,?,?)";           
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("vZONEGROUPID", Convert.ToDouble(Zonegroupid));
            cmd.Parameters.AddWithValue("vZONENAME", zone);
            cmd.Parameters.AddWithValue("vEntitycode", entitycode);
            cmd.Parameters.AddWithValue("vUPDATEDBY", userid); 
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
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
            if (cmd != null) { cmd.Dispose(); }
        }
    }

    public DataTable LoadZoneGroupZone(string entitycode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataTable branchdt = null;
        string sql = "";
        try
        {
            sql = "select ZG.ZONEGROUPID,ZG.ZONENAME,ZG.UPDATEDBY,(CONVERT(VARCHAR(10),ZG.UPDATEDTIME ,103)+' '+RIGHT(CONVERT(VARCHAR,ZG.UPDATEDTIME ,100),7))UPDATEDTIME ,ZM.ZONEGROUPNAME from ZONEGROUPZONEAFFILIATION ZG INNER JOIN ZONEGROUPMASTER ZM ON ZG.ZONEGROUPID=ZM.ZONEGROUPID where ZG.ENTITYCODE=? ";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vENTITYCODE", entitycode);
            adpt = new OleDbDataAdapter(cmd);
            branchdt = new DataTable();
            adpt.Fill(branchdt);
        }
        catch (Exception ex)
        {
            throw (ex);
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

    public void DeleteZoneGroupZone(string Zonegroupid, string zone)
    {
        OleDbCommand cmd = null;
        string sql = "";
        try
        {
            sql = "DELETE FROM ZONEGROUPZONEAFFILIATION WHERE ZONEGROUPID=? AND ZONENAME=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("vZONEGROUPID", Convert.ToDouble(Zonegroupid));
            cmd.Parameters.AddWithValue("vZONENAME", zone);
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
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
            if (cmd != null) { cmd.Dispose(); }
        }
    }

    public DataTable ChkZoneGroupZoneExists(string Zonegroupid, string ZONENAME, string entitycode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataTable branchdt = null;
        string sql = "";
        try
        {
            sql = "select * from ZONEGROUPZONEAFFILIATION where ZONENAME=? AND ZONEGROUPID=? AND ENTITYCODE=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vZONENAME", ZONENAME);
            cmd.Parameters.AddWithValue("@vZONEGROUPID", Zonegroupid);            
            cmd.Parameters.AddWithValue("@vENTITYCODE", entitycode);
            adpt = new OleDbDataAdapter(cmd);
            branchdt = new DataTable();
            adpt.Fill(branchdt);
        }
        catch (Exception ex)
        {
            throw (ex);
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
    #endregion

    #region ZoneUserIDAff
    public DataTable CreateAllUserID_Cache(string ENTITYCODE)
    {        
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataTable dt = null;
        try
        {
            string sql = "select USERID,USERNAME,ENTITYCODE from LOGINDETAILS where ENTITYCODE=? and ACTIVE=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vENTITYCODE", ENTITYCODE);
            cmd.Parameters.AddWithValue("@vACTIVE", "Y");
            adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        finally
        {
            if (adpt != null)
                adpt.Dispose();
            if (cmd != null)
                cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public void SaveZoneGroupUserid(string USERID,string entitycode, string updatedby, string Zonegroupid)
    {
        OleDbCommand cmd = null;
        string sql = "";
        try
        {
            sql = "INSERT INTO ZONEGROUPUSERIDAFFILIATION(USERID,ZONEGROUPID,ENTITYCODE,UPDATEDBY) VALUES(?,?,?,?)";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("vUSERID", USERID);
            cmd.Parameters.AddWithValue("vZONEGROUPID", Convert.ToDouble(Zonegroupid));          
            cmd.Parameters.AddWithValue("vEntitycode", entitycode);
            cmd.Parameters.AddWithValue("vUPDATEDBY", updatedby);
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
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
            if (cmd != null) { cmd.Dispose(); }
        }
    }

    public DataTable LoadZoneGroupUserid(string entitycode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataTable branchdt = null;
        string sql = "";
        try
        {
            sql = "SELECT ZU.USERID,LD.USERNAME,ZU.ZONEGROUPID,ZG.ZONEGROUPNAME,ZU.ENTITYCODE,ZU.UPDATEDBY,(CONVERT(VARCHAR(10),ZU.UPDATEDTIME ,103)+' '+RIGHT(CONVERT(VARCHAR,ZU.UPDATEDTIME ,100),7))UPDATEDTIME FROM ZONEGROUPUSERIDAFFILIATION ZU LEFT OUTER JOIN LOGINDETAILS LD ON ZU.USERID=LD.USERID LEFT OUTER JOIN ZONEGROUPMASTER ZG ON ZU.ZONEGROUPID=ZG.ZONEGROUPID WHERE ZU.ENTITYCODE=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vENTITYCODE", entitycode);
            adpt = new OleDbDataAdapter(cmd);
            branchdt = new DataTable();
            adpt.Fill(branchdt);
        }
        catch (Exception ex)
        {
            throw (ex);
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

    public void DeleteZoneGroupUserid(string Zonegroupid, string USERID)
    {
        OleDbCommand cmd = null;
        string sql = "";
        try
        {
            sql = "DELETE FROM ZONEGROUPUSERIDAFFILIATION WHERE USERID=? AND ZONEGROUPID=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("vZONENAME", USERID);
            cmd.Parameters.AddWithValue("vZONEGROUPID", Convert.ToDouble(Zonegroupid));           
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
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
            if (cmd != null) { cmd.Dispose(); }
        }
    }

    public DataTable ChkZoneGroupUseridExists(string Zonegroupid, string USERID,string entitycode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataTable branchdt = null;
        string sql = "";
        try
        {
            sql = "select * from ZONEGROUPUSERIDAFFILIATION where USERID=? AND ZONEGROUPID=? AND ENTITYCODE=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vUSERID", USERID);
            cmd.Parameters.AddWithValue("@vZONEGROUPID", Zonegroupid);
            cmd.Parameters.AddWithValue("@vENTITYCODE", entitycode);
            adpt = new OleDbDataAdapter(cmd);
            branchdt = new DataTable();
            adpt.Fill(branchdt);           
        }
        catch (Exception ex)
        {
            throw (ex);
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

    #endregion
    #endregion
}
