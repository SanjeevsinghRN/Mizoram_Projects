using System;
using System.Data;
using System.Web;

/// <summary>
/// Summary description for PackageICD10MappingBAL
/// </summary>
public class PackageICD10MappingBAL
{
	public PackageICD10MappingBAL()
	{
		//
		// TODO: Add constructor logic here
		//
	}

    public DataTable FillPKGIC10PCS(string entityCode, string PkgCode)
    {
        PackageICD10MappingDAL pkgDAL = new PackageICD10MappingDAL();
        DataTable dt = new DataTable();
        try
        {
            dt = pkgDAL.FillPKGIC10PCS(entityCode, PkgCode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            pkgDAL = null;
        }
        return dt;
    }

    public void DeletePackage(PKGANDICDMAPPING pkg)
    {
        PackageICD10MappingDAL pkgDAL = new PackageICD10MappingDAL();
        try
        {
            pkgDAL.DeletePackage(pkg);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            pkgDAL = null;
        }
    }

    public void InsertPackage(PKGANDICDMAPPING pkg)
    {
        PackageICD10MappingDAL pkgDAL = new PackageICD10MappingDAL();
        try
        {
            pkgDAL.InsertPackage(pkg);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            pkgDAL = null;
        }
    }

    public void  GetCPTcode()
    {
        PackageICD10MappingDAL pkgDAL = new PackageICD10MappingDAL();
        DataTable dt = new DataTable();
        try
        {
            dt = pkgDAL.CPTcode();
            string cachkey = "CPTCODE";
            HttpRuntime.Cache.Insert(cachkey, dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            pkgDAL = null;
        }
       
    }

    public void  GetICDcode()
    {
        PackageICD10MappingDAL pkgDAL = new PackageICD10MappingDAL();
        DataTable dt = new DataTable();
        try
        {
            dt = pkgDAL.ICDcode();
            string cachkey = "ICDCODE";
            HttpRuntime.Cache.Insert(cachkey, dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            pkgDAL = null;
        }
       
    }

    public void GetCPTorPackagecode(string payercode)
    {
        PackageICD10MappingDAL pkgDAL = new PackageICD10MappingDAL();
        DataTable dt = new DataTable();
        try
        {
            dt = pkgDAL.CPTorPackagecode(payercode);
            string cachekey = payercode + "_PackageCodes";
            HttpRuntime.Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            pkgDAL = null;
        }
      
    }
}
