using System;
using System.Data;
using System.Web;

/// <summary>
/// Summary description for HealthCampDrugGenericNameMasterBAL
/// </summary>
public class HealthCampDrugGenericNameMasterBAL
{
    #region PRIVATE FIELDS
    HealthCampDrugGenericNameMasterDAL objHealthCampDrugGenericNameMasterDAL = null;
    #endregion

    #region CONSTRUCTORS
    public HealthCampDrugGenericNameMasterBAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS
    public void SaveUpdateItem(string btnType, string Id, string GenericName, string EntryBy)
    {
        objHealthCampDrugGenericNameMasterDAL = new HealthCampDrugGenericNameMasterDAL();
        try
        {
            objHealthCampDrugGenericNameMasterDAL.SaveUpdateItem(btnType, Id, GenericName, EntryBy);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHealthCampDrugGenericNameMasterDAL = null;
        }
    }

    public DataTable FillGenericNameDetails()
    {
        DataTable dt = null;
        objHealthCampDrugGenericNameMasterDAL = new HealthCampDrugGenericNameMasterDAL();
        try
        {
            dt = new DataTable();
            dt = objHealthCampDrugGenericNameMasterDAL.FillGenericNameDetails();
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (objHealthCampDrugGenericNameMasterDAL != null) { objHealthCampDrugGenericNameMasterDAL = null; }
        }
        return dt;
    }

    public bool CheckIfExists(string GenericName)
    {
        objHealthCampDrugGenericNameMasterDAL = new HealthCampDrugGenericNameMasterDAL();
        bool flag = false;
        try
        {
            flag = objHealthCampDrugGenericNameMasterDAL.CheckIfExists(GenericName);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objHealthCampDrugGenericNameMasterDAL != null) { objHealthCampDrugGenericNameMasterDAL = null; }
        }
        return flag;
    }

    public DataTable LoadGenericNameList()
    {
        DataTable dt = null;
        objHealthCampDrugGenericNameMasterDAL = new HealthCampDrugGenericNameMasterDAL();
        try
        {
            dt = new DataTable();
            string cachkey = "GetGenericNameAuto";
            dt = objHealthCampDrugGenericNameMasterDAL.LoadGenericNameList();
            HttpRuntime.Cache.Insert(cachkey, dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (objHealthCampDrugGenericNameMasterDAL != null) { objHealthCampDrugGenericNameMasterDAL = null; }
        }
        return dt;
    }
    #endregion
}
