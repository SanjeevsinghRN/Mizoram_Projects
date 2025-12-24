using System;
using System.Data;
using System.Web;

/// <summary>
/// Summary description for HealthCampDrugClassMasterBAL
/// </summary>
public class HealthCampDrugClassMasterBAL
{
    #region PRIVATE FIELDS
    HealthCampDrugClassMasterDAL objHealthCampDrugClassMasterDAL = null;
    #endregion

    #region CONSTRUCTOR
    public HealthCampDrugClassMasterBAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS
    public void SaveUpdateItem(string btnType, string Id, string ClassName, string EntryBy)
    {
        objHealthCampDrugClassMasterDAL = new HealthCampDrugClassMasterDAL();
        try
        {
            objHealthCampDrugClassMasterDAL.SaveUpdateItem(btnType, Id, ClassName, EntryBy);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHealthCampDrugClassMasterDAL = null;
        }
    }

    public DataTable FillDrugClassDetails()
    {
        DataTable dt = null;
        objHealthCampDrugClassMasterDAL = new HealthCampDrugClassMasterDAL();
        try
        {
            dt = new DataTable();
            dt = objHealthCampDrugClassMasterDAL.FillDrugClassDetails();
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (objHealthCampDrugClassMasterDAL != null) { objHealthCampDrugClassMasterDAL = null; }
        }
        return dt;
    }

    public bool CheckIfExists(string DrugClass)
    {
        objHealthCampDrugClassMasterDAL = new HealthCampDrugClassMasterDAL();
        bool flag = false;
        try
        {
            flag = objHealthCampDrugClassMasterDAL.CheckIfExists(DrugClass);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objHealthCampDrugClassMasterDAL != null) { objHealthCampDrugClassMasterDAL = null; }
        }
        return flag;
    }

    public DataTable LoadClassNameList()
    {
        DataTable dt = null;
        objHealthCampDrugClassMasterDAL = new HealthCampDrugClassMasterDAL();
        try
        {
            dt = new DataTable();
            string cachkey = "GetDrugClassAuto";
            dt = objHealthCampDrugClassMasterDAL.LoadClassNameList();
            HttpRuntime.Cache.Insert(cachkey, dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (objHealthCampDrugClassMasterDAL != null) { objHealthCampDrugClassMasterDAL = null; }
        }
        return dt;
    }
    #endregion
}
