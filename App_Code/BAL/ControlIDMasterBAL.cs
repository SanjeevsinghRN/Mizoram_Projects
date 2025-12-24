using System;
using System.Data;
using System.Web;

/// <summary>
/// Summary description for ControlIDMasterBAL
/// </summary>
public class ControlIDMasterBAL
{
    #region PRIVATE FIELDS
    ControlIDMasterDAL ObjControlDAL = new ControlIDMasterDAL();
    #endregion

    #region CONSTRUCTOR
    public ControlIDMasterBAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS
    public void CreateControlIdCache()
    {
        DataTable dt = new DataTable();
        try
        {
            string CacheKey = "HSPPN_WebControlIds";
            dt = ObjControlDAL.CreateControlIdCache();
            HttpRuntime.Cache.Insert(CacheKey, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
        }
    }

    public void InsertUpdateContrilId(string BtnTxt, MASTER_WEBFORMBO objWebFromBO, string userid, string ViewId)
    {
        try
        {
            ObjControlDAL.InsertUpdateContrilId(BtnTxt, objWebFromBO, userid, ViewId);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public void CreateWebFormsCache()
    {
        DataTable dt = new DataTable();
        try
        {
            string CacheKey = "HSPPN_WebForms";
            dt = ObjControlDAL.CreateWebFormsCache();
            HttpRuntime.Cache.Insert(CacheKey, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
        }
    }

    #endregion
}
