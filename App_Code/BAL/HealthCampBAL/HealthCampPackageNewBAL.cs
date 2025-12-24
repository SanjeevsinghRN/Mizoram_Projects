using System;
using System.Data;
using System.Web.UI.WebControls;
using System.Web;

public class HealthCampPackageNewBAL
{
    #region PRIVATE FIELDS
    HealthCampPackageNewDAL ObjHealthCampPackageNewDAL = new HealthCampPackageNewDAL();
    #endregion

    #region CONSTRUCTOR
    public HealthCampPackageNewBAL()
	{
    }
    #endregion

    #region Public Methods
    public DataTable GetMedicalSpeciality()
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjHealthCampPackageNewDAL.GetMedicalSpeciality();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public int SaveUpdateHealthCampPackageNew(HealthCampPackageNewBO objHealthCampPackageNewBO)
    {
        int Result = 0;
        try
        {
            Result = ObjHealthCampPackageNewDAL.SaveUpdateHealthCampPackageNew(objHealthCampPackageNewBO);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return Result;
    }

    public DataTable GetExistingPackage(string ENTITYCODE, string PACKAGENAME)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjHealthCampPackageNewDAL.GetExistingPackage(ENTITYCODE, PACKAGENAME);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable GetPackageItem(string PackageItem)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjHealthCampPackageNewDAL.GetPackageItem(PackageItem);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable GetAllPackageItem(string ENTITYCODE)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjHealthCampPackageNewDAL.GetAllPackageItem(ENTITYCODE);
            string cachekey = "HCCampPackagesItem" + ENTITYCODE;
            HttpRuntime.Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable GetPackageItembyPackageItemID(string PackageID)
    {
        DataTable dt = null;
        ObjHealthCampPackageNewDAL = new HealthCampPackageNewDAL();
        try
        {
            dt = new DataTable();
            dt = ObjHealthCampPackageNewDAL.GetPackageItembyPackageItemID(PackageID);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable GetValidatePackageItem(string EntityCode,string PackageItem)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjHealthCampPackageNewDAL.GetValidatePackageItem(EntityCode, PackageItem);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }
  
    public void SavePackageItemsAffiliate(int PACKAGE_ID, int PACKAGE_ITEM_ID, string CREATED_BY, string opType, int PACKAGE_ITEMS_AFFILIATE_ID)
    {
        try
        {
            ObjHealthCampPackageNewDAL.SavePackageItemsAffiliate(PACKAGE_ID, PACKAGE_ITEM_ID, CREATED_BY, opType, PACKAGE_ITEMS_AFFILIATE_ID);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public DataTable GetPackageItemData(string PackageID, string ENTITY_CODE)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjHealthCampPackageNewDAL.GetPackageItemData(PackageID, ENTITY_CODE);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

 public DataTable GetHCPackage(string PackageID, string ENTITY_CODE)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjHealthCampPackageNewDAL.GetHCPackage(PackageID, ENTITY_CODE);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable GetExistingPackageITEM(int PACKAGE_ID, int PACKAGE_ITEM_ID)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjHealthCampPackageNewDAL.GetExistingPackageITEM(PACKAGE_ID,PACKAGE_ITEM_ID);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable GetBillPackage(string Entity_Code)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjHealthCampPackageNewDAL.GetBillPackage(Entity_Code);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public void EnableBILLPACKAGE(string Status, string Remarks, string CreatedBy, string PACKAGEID, string ENTITYCODE)
    {
        try
        {
            ObjHealthCampPackageNewDAL.EnableBILLPACKAGE(Status,Remarks,CreatedBy, PACKAGEID, ENTITYCODE);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public void CreatePkgNameCache(string entityCode)
    {
        try
        {
            ObjHealthCampPackageNewDAL.CreatePkgNameCache(entityCode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public DataTable GetPackageItemAdd(string PackageItem, string EntityCode)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjHealthCampPackageNewDAL.GetPackageItemAdd(PackageItem, EntityCode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable GetPackageAffiliateID(string PACKAGE_ITEM_ID, string PACKAGE_ID)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjHealthCampPackageNewDAL.GetPackageAffiliateID(PACKAGE_ITEM_ID, PACKAGE_ID);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public void DeletePackageItem(string packageid, string packageitemid)
    {
        try
        {
            ObjHealthCampPackageNewDAL.DeletePackageItem(packageid,packageitemid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    #region Schedule
    public void GetHCPackages(string str, string entitycode)
    {      
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjHealthCampPackageNewDAL.GetHCPackages(str, entitycode);
            string cachekey = "HCCampPackages" + entitycode;
            HttpRuntime.Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjHealthCampPackageNewDAL = null;
            if (dt != null)
                dt.Dispose();
        }
    }


    public DataTable GetPackagName(string pkgid)
    {       
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjHealthCampPackageNewDAL.GetPackagName(pkgid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjHealthCampPackageNewDAL = null;
        }
        return dt;
    }
     #endregion

    #endregion
}
