using System;
using System.Data;
using System.Web;

/// <summary>
/// Summary description for MasterVillageBAL
/// </summary>
public class MasterVillageBAL

{
    #region private fields
    DataTable dt = null;
    #endregion

    #region CONSTRUCTOR
    public MasterVillageBAL()
	{
		//
		// TODO: Add constructor logic here
		//
	}
     #endregion

    #region PUBLIC METHODS
    public DataTable CreateVillageTypeCache(string entitycode)
    {
        dt = new DataTable();
        MasterVillageDAL objVillageDAL = new MasterVillageDAL();
        try
        {
            dt = objVillageDAL.CreateVillageTypeCache(entitycode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objVillageDAL = null;
        }
        return dt;
    }

    public void SaveVillage(MasterVillageType village)
    {
        MasterVillageDAL objVillageDAL = new MasterVillageDAL();
        try
        {
            objVillageDAL.SaveVillage(village);
        }
        catch(Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objVillageDAL = null;
        }
    }

    public void GetPayerVillage(string entitycode)
    {
        MasterVillageDAL objVillageDAL = new MasterVillageDAL();
        dt = new DataTable();
      try
        {
           dt = objVillageDAL.GetPayerVillage(entitycode);
            string cachekey = entitycode + "EnablePayerVillage";
            if (dt.Rows.Count > 0)
            {
                HttpRuntime.Cache.Insert(cachekey, "Y", null, DateTime.Now.AddDays(1), TimeSpan.Zero);
                string cachekey1 = entitycode + "_PayerVillage";
                HttpRuntime.Cache.Insert(cachekey1, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
            }
            else
            {
                HttpRuntime.Cache.Insert(cachekey, "N", null, DateTime.Now.AddDays(1), TimeSpan.Zero);
            }
        }
        catch(Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objVillageDAL = null;
        }
    }

    public void GetPayerVillageByTaluk(string entitycode, string DistrictCode, string talukCode)
    {
        MasterVillageDAL objVillageDAL = new MasterVillageDAL();
        dt = new DataTable();
        try
        {
            dt = objVillageDAL.GetPayerVillageByTaluk(entitycode, DistrictCode, talukCode);
            string cachekey = entitycode + "_EnablePayerVillage_" + DistrictCode + "_" + talukCode;
            if (dt.Rows.Count > 0)
            {
                HttpRuntime.Cache.Insert(cachekey, "Y", null, DateTime.Now.AddDays(1), TimeSpan.Zero);
                string cachekey1 = entitycode + "_PayerVillage_" + DistrictCode + "_" + talukCode;
                HttpRuntime.Cache.Insert(cachekey1, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
            }
            else
            {
                HttpRuntime.Cache.Insert(cachekey, "N", null, DateTime.Now.AddDays(1), TimeSpan.Zero);
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objVillageDAL = null;
        }
    }

    public void GetPayerLGDVillageByTaluk(string entitycode, string DistrictCode, string talukCode)
    {
        MasterVillageDAL objVillageDAL = new MasterVillageDAL();
        dt = new DataTable();
        try
        {
            dt = objVillageDAL.GetPayerLGDVillageByTaluk(entitycode, DistrictCode, talukCode);
            string cachekey = entitycode + "_EnablePayerLGDVillage_" + DistrictCode + "_" + talukCode;
            if (dt.Rows.Count > 0)
            {
                HttpRuntime.Cache.Insert(cachekey, "Y", null, DateTime.Now.AddDays(1), TimeSpan.Zero);
                string cachekey1 = entitycode + "_PayerLGDVillage_" + DistrictCode + "_" + talukCode;
                HttpRuntime.Cache.Insert(cachekey1, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
            }
            else
            {
                HttpRuntime.Cache.Insert(cachekey, "N", null, DateTime.Now.AddDays(1), TimeSpan.Zero);
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objVillageDAL = null;
        }
    }
    #endregion
}


