using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;

public class HMSLabPackageBAL
{
    public HMSLabPackageBAL()
    {

    }

    public HMSLabPackage InsertPackage(HMSLabPackage package)
    {
        HMSLabPackageDAL pDAL = new HMSLabPackageDAL();

        try
        {
            pDAL.InsertPackage(package);
        }
        catch
        {
            package.OpStatus = "Error";
        }
        finally
        {
            pDAL = null;
        }

        return package;
    }
    public bool UpdateEnable(HMSLabPackage package)
    {
        HMSLabPackageDAL pDAL = new HMSLabPackageDAL();
        bool result = true;
        try
        {
            result = pDAL.UpdateEnable(package);
        }
        catch
        {
            result = false;
        }
        finally
        {
            pDAL = null;
        }
        return result;
    }
    public int Load(HMSLabPackage package)
    {
        HMSLabPackageDAL pDAL = new HMSLabPackageDAL();
        int count = 0;
        try
        {
            count = pDAL.Load(package);
        }
        catch
        {
            count = -1;
        }
        finally
        {
            pDAL = null;
        }
        return count;
    }
    public int LoadPackageData(HMSLabPackage package)
    {
        HMSLabPackageDAL pDAL = new HMSLabPackageDAL();
        int count = 0;
        try
        {
            count = pDAL.LoadPackageData(package);
        }
        catch
        {
            count = -1;
        }
        finally
        {
            pDAL = null;
        }
        return count;
    }
    public int DeleteItem(HMSLabPackage package)
    {
        int result = 0;
        HMSLabPackageDAL pDAL = new HMSLabPackageDAL();
        try
        {
            result = pDAL.DeleteItem(package);
        }
        catch
        {
            result = -1;
        }
        finally
        {
            pDAL = null;
        }
        return result;
    }
    public DataTable LoadItemsData(HMSLabPackage package)
    {
        HMSLabPackageDAL pDAL = new HMSLabPackageDAL();
        DataTable dt = new DataTable();
        try
        {
            dt = pDAL.LoadItemsData(package);
        }
        catch
        {
            dt = null;
        }
        finally
        {
            pDAL = null;
        }
        return dt;
    }
    public bool InsertPackageItem(HMSLabPackage package)
    {
        HMSLabPackageDAL pDAL = new HMSLabPackageDAL();
        bool result = true;
        try
        {
            pDAL.InsertPackageItem(package);
        }
        catch
        {
            result = false;
        }
        finally
        {
            pDAL = null;
        }
        return result;
    }

}