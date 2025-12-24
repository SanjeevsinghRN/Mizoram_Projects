using System;
using System.Data;
using System.Web;

public class PEDMasterBAL
{
	
    #region CONSTRUCTOR
    public PEDMasterBAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    #endregion

    #region PRIVATE FIELDS
    PEDMasterDAL DAL = null;
    #endregion

    #region PUBLIC METHODS
    public void GetPEDMASTER()
    {
        DataTable dt = null;
        try
        {
            DAL = new PEDMasterDAL();
            string cachekey1 = "PEDMASTER_";
            string cachekey = "ENABLEPEDMASTER_";
            if (HttpRuntime.Cache[cachekey1] == null)
            {
                dt=DAL.GetPEDMASTER();
                if (dt.Rows.Count > 0)
                {
                    HttpRuntime.Cache.Insert(cachekey, "Y", null, DateTime.MaxValue, TimeSpan.FromMinutes(10));
                    HttpRuntime.Cache.Insert(cachekey1, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(10));
                }
                else
                {
                    HttpRuntime.Cache.Insert(cachekey, "N", null, DateTime.MaxValue, TimeSpan.FromMinutes(10));
                }
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }

    public void UpdateInsertTaxServiceTDS_Insurance(string Claimsddlvalue, string ReImburseddlvalue, string Memberddlvalue, string PEDField, string PEDID, string Flag)
    {
        try
        {
            DAL = new PEDMasterDAL();
            DAL.UpdateInsertTaxServiceTDS_Insurance(Claimsddlvalue,ReImburseddlvalue,Memberddlvalue,PEDField,PEDID,Flag);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    
    }

    public void FillPED()
    {
        DataTable dt = null;
        try
        {
            DAL = new PEDMasterDAL();
            string cachkey = "PEDMASTER_" + HttpContext.Current.Session.SessionID;
            if (HttpRuntime.Cache[cachkey] == null)
            {
                dt = DAL.FillPED();
                HttpRuntime.Cache.Insert(cachkey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }

    #endregion
}
