using System;
using System.Data;

/// <summary>
/// Summary description for PackageitemMasterBAL
/// </summary>
public class PackageitemMasterBAL
{
    #region CONSTRUCTOR
    public PackageitemMasterBAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS
    public void SavePkgItemMaster(string btnType, string packageitem, string entitycode, string description, double itemcharges, string remarks, string Userid, string packageitemid)
    {
        PackageitemMasterDAL objPackageitemMasterDAL = new PackageitemMasterDAL();
        try
        {
            objPackageitemMasterDAL.SavePkgItemMaster(btnType, packageitem, entitycode,description, itemcharges, remarks, Userid, packageitemid);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objPackageitemMasterDAL = null;
        }
    }

    public DataTable FillPkgItemMaster(String entitycode)
    {
        PackageitemMasterDAL objPackageitemMasterDAL = new PackageitemMasterDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objPackageitemMasterDAL.FillPkgItemMaster(entitycode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objPackageitemMasterDAL = null;
        }
        return dt;
    }
    public string[] GetPkgItemMaster(String packageitemid)
    {
        string[] str = new string[4];
        PackageitemMasterDAL objPackageitemMasterDAL = new PackageitemMasterDAL();
        try
        {

            str = objPackageitemMasterDAL.GetPkgItemMaster(packageitemid);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objPackageitemMasterDAL = null;
        }
        return str;
    }


    public bool ExistsData(string packageItem, string Desc, double  itemCharge, string entitycode)
    {
        PackageitemMasterDAL objPackageitemMasterDAL = new PackageitemMasterDAL();
        bool flag = false;
        try
        {
            flag = objPackageitemMasterDAL.ExistsData(packageItem, Desc, itemCharge, entitycode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objPackageitemMasterDAL = null;
        }
        return flag;
    }

    #endregion

}
