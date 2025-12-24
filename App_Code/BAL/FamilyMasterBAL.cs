using System;
using System.Data;
using System.Web;

/// <summary>
/// Summary description for VillageCardFamilyMasterBAL
/// </summary>
public class FamilyMasterBAL
{
    #region private fields
    DataTable dt = null;
    #endregion

    #region CONSTRUCTOR
    public FamilyMasterBAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PUBLIC METHODS
    public DataTable CreateFamilyTypeCache(string entitycode)
    {
        dt = new DataTable();
        FamilyMasterDAL FamilyDAL = new FamilyMasterDAL();
        try
        {
            dt = FamilyDAL.CreateFamilyTypeCache(entitycode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            FamilyDAL = null;
        }
        return dt;
    }

    public void SaveFamily(MasterFamilyType family)
    {
        FamilyMasterDAL FamilyDAL = new FamilyMasterDAL();
        try
        {
            FamilyDAL.SaveFamily(family);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            FamilyDAL = null;
        }
    }

    public void GetFamilyType(string entitycode)
    {
        dt = new DataTable();
        FamilyMasterDAL FamilyDAL = new FamilyMasterDAL();
        try
        {
            dt = FamilyDAL.GetFamilyType(entitycode);
            string cachekey = entitycode + "EnablePayerFamilyType";
            if (dt.Rows.Count > 0)
            {
                HttpRuntime.Cache.Insert(cachekey, "Y", null, DateTime.Now.AddDays(1), TimeSpan.Zero);
                string cachekey1 = entitycode + "_PayerFamilyType";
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
            FamilyDAL = null;
        }

    }
    #endregion
}
