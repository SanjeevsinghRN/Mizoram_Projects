using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;

/// <summary>
/// Summary description for ZoneGroupBAL
/// </summary>
public class ZoneGroupBAL
{
    #region CONSTRUCTOR
    public ZoneGroupBAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS
    public void SaveZone(string type, string zone, string entitycode, string userid,string zonegroupid)
    {
        ZoneGroupDAL ObjZoneGroupDAL = new ZoneGroupDAL();
        try
        {
            ObjZoneGroupDAL.SaveZone(type, zone, entitycode, userid, zonegroupid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjZoneGroupDAL = null;
        }
    }
    public DataTable LoadZoneGroup(string entitycode)
    {
        DataTable Dt = null;
        ZoneGroupDAL ObjZoneGroupDAL = new ZoneGroupDAL();
        try
        {
            Dt = new DataTable();
            Dt = ObjZoneGroupDAL.LoadZoneGroup(entitycode);
            string Cachekey = entitycode + "ZoneGroupMaster";
            HttpRuntime.Cache.Insert(Cachekey, Dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjZoneGroupDAL = null;
        }
        return Dt;
    }

    #region ZONEGROUPZONE
    public void SaveZoneGroupZone(string zone, string entitycode, string userid, string zonegroupid)
    {
        ZoneGroupDAL ObjZoneGroupDAL = new ZoneGroupDAL();
        try
        {
            ObjZoneGroupDAL.SaveZoneGroupZone(zone, entitycode, userid, zonegroupid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjZoneGroupDAL = null;
        }
    }

    public DataTable LoadZoneGroupZone(string entitycode)
    {
        DataTable Dt = null;
        ZoneGroupDAL ObjZoneGroupDAL = new ZoneGroupDAL();
        try
        {
            Dt = new DataTable();
            Dt = ObjZoneGroupDAL.LoadZoneGroupZone(entitycode);
            string Cachekey = entitycode + "ZoneGroupZoneMaster";
            HttpRuntime.Cache.Insert(Cachekey, Dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjZoneGroupDAL = null;
        }
        return Dt;
    }

    public void DeleteZoneGroupZone(string Zonegroupid, string zone)
    {
        ZoneGroupDAL ObjZoneGroupDAL = new ZoneGroupDAL();
        try
        {
            ObjZoneGroupDAL.DeleteZoneGroupZone(Zonegroupid, zone);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjZoneGroupDAL = null;
        }
    }

    public bool ChkZoneGroupZoneExists(string Zonegroupid, string ZONENAME, string entitycode)
    {
        bool flag = true;
        DataTable Dt = null;
        ZoneGroupDAL ObjZoneGroupDAL = new ZoneGroupDAL();
        try
        {
            Dt = new DataTable();
            Dt = ObjZoneGroupDAL.ChkZoneGroupZoneExists(Zonegroupid, ZONENAME, entitycode);
            if (Dt.Rows.Count > 0)
            {
                flag = false;
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjZoneGroupDAL = null;
        }
        return flag;
    }
    #endregion

    #region ZoneUserIdAff
    public void CreateAllUserID_Cache(string ENTITYCODE)
    {
        DataTable dt = null;
        ZoneGroupDAL ObjZoneGroupDAL = new ZoneGroupDAL();
        try
        {
            dt = new DataTable();
            dt = ObjZoneGroupDAL.CreateAllUserID_Cache(ENTITYCODE);
            if (dt.Rows.Count > 0)
            {
                string cachekey = ENTITYCODE + "_ALL_USERID";
                HttpRuntime.Cache.Insert(cachekey, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (dt != null)
                dt.Dispose();
        }
    }


    public void SaveZoneGroupUserid(string USERID, string entitycode, string updatedby, string Zonegroupid)
    {
        ZoneGroupDAL ObjZoneGroupDAL = new ZoneGroupDAL();
        try
        {
            ObjZoneGroupDAL.SaveZoneGroupUserid(USERID, entitycode, updatedby, Zonegroupid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjZoneGroupDAL = null;
        }
    }

    public DataTable LoadZoneGroupUserid(string entitycode)
    {
        DataTable Dt = null;
        ZoneGroupDAL ObjZoneGroupDAL = new ZoneGroupDAL();
        try
        {
            Dt = new DataTable();
            Dt = ObjZoneGroupDAL.LoadZoneGroupUserid(entitycode);
            string Cachekey = entitycode + "ZoneGroupUseridAff";
            HttpRuntime.Cache.Insert(Cachekey, Dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjZoneGroupDAL = null;
        }
        return Dt;
    }

    public DataTable LoadZoneGroupUseridGrid(string entitycode)
    {
        DataTable Dt = null;
        ZoneGroupDAL ObjZoneGroupDAL = new ZoneGroupDAL();
        try
        {
            Dt = new DataTable();
            Dt = ObjZoneGroupDAL.LoadZoneGroupUserid(entitycode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjZoneGroupDAL = null;
        }
        return Dt;
    }

    public void DeleteZoneGroupUserid(string Zonegroupid, string USERID)
    {
        ZoneGroupDAL ObjZoneGroupDAL = new ZoneGroupDAL();
        try
        {
            ObjZoneGroupDAL.DeleteZoneGroupUserid(Zonegroupid, USERID);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjZoneGroupDAL = null;
        }
    }

    public bool ChkZoneGroupUseridExists(string Zonegroupid, string USERID, string entitycode)
    {
        bool flag = true;
        DataTable Dt = null;
        ZoneGroupDAL ObjZoneGroupDAL = new ZoneGroupDAL();
        try
        {
            Dt = new DataTable();
            Dt = ObjZoneGroupDAL.ChkZoneGroupUseridExists(Zonegroupid, USERID, entitycode);
            if (Dt.Rows.Count > 0)
            {
                flag = false;
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjZoneGroupDAL = null;
        }
        return flag;
    }


    #endregion
    #endregion

}
