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
/// Summary description for PackageInvestigationMapBAL
/// </summary>
public class PackageInvestigationMapBAL
{ 

    #region CONSTRUCTORS   
    public PackageInvestigationMapBAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

     #region PUBLIC METHODS

    public DataTable GetDetails(string entitycode)
    {
          PackageInvestigationMapDAL objPackageInvestigationMapDAL = new PackageInvestigationMapDAL();
        DataTable dt = new DataTable();
        try
        {
            dt = objPackageInvestigationMapDAL.GetDetails(entitycode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objPackageInvestigationMapDAL = null;
        }
        return dt;
    }

    public void InsertpkgInvestigationDetails(DataTable exldt, string entitycode,string userid)
    {
        PackageInvestigationMapDAL objPackageInvestigationMapDAL = new PackageInvestigationMapDAL();
        try
        {
            objPackageInvestigationMapDAL.InsertpkgInvestigationDetails(exldt, entitycode, userid);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            objPackageInvestigationMapDAL = null;
        }
    }

    public DataTable GetPrePostOPDetails(string entitycode)
    {
        PackageInvestigationMapDAL objPackageInvestigationMapDAL = new PackageInvestigationMapDAL();
        DataTable dt = new DataTable();
        try
        {
            dt = objPackageInvestigationMapDAL.GetPrePostOPDetails(entitycode);
            //dt = objPackageInvestigationMapDAL.GetPrePostOPDetails();
            string cachekey = entitycode +"PrePostOp";
            HttpRuntime.Cache.Insert(cachekey, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objPackageInvestigationMapDAL = null;
        }
        return dt;
    }


    public void InsertpkgDetails(string Procedurecode,string procName, string PreOP, string PostOP, string entitycode, string userid)
    {
        PackageInvestigationMapDAL objPackageInvestigationMapDAL = new PackageInvestigationMapDAL();
        try
        {
            objPackageInvestigationMapDAL.InsertpkgDetails(Procedurecode, procName,PreOP, PostOP, entitycode, userid);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            objPackageInvestigationMapDAL = null;
        }
    }

    public void DeletepkgDetails(string entitycode,string mapid)
    {
        PackageInvestigationMapDAL objPackageInvestigationMapDAL = new PackageInvestigationMapDAL();
        try
        {
            objPackageInvestigationMapDAL.DeletepkgDetails(entitycode, mapid);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            objPackageInvestigationMapDAL = null;
        }
    }

    public DataTable getpackagedetails(string procCode, string Entitycode, string PreOP, string PostOP)
    {
        PackageInvestigationMapDAL objPackageInvestigationMapDAL = new PackageInvestigationMapDAL();
        DataTable dt = new DataTable();
        try
        {
            dt = objPackageInvestigationMapDAL.getpackagedetails(procCode, Entitycode, PreOP, PostOP);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objPackageInvestigationMapDAL = null;
        }
        return dt;
    }
     #endregion
}
