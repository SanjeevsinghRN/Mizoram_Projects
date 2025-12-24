using System;
using System.Data;
using System.Web;

/// <summary>
/// Summary description for DrugListMasterBAL
/// </summary>
public class DrugListMasterBAL
{
	 #region PRIVATE FIELDS
    DrugListMasterDAL objDrugListMasterDAL = null;
    #endregion

    #region CONSTRUCTOR
    public DrugListMasterBAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS
    public DataTable SearchDetails(string entitycode, string srchstr)
    {
        DataTable dt = null;
        objDrugListMasterDAL = new DrugListMasterDAL();
        try
        {
            dt = new DataTable();
            dt = objDrugListMasterDAL.SearchDetails(entitycode, srchstr);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objDrugListMasterDAL = null;
        }
        return dt;
    }

    public bool CheckIfExists(string EntityCode, string GenericName, string BrandName, string ClassName)
    {
        objDrugListMasterDAL = new DrugListMasterDAL();
        bool flag = false;
        try
        {
            flag = objDrugListMasterDAL.CheckIfExists(EntityCode, GenericName, BrandName, ClassName);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objDrugListMasterDAL != null) { objDrugListMasterDAL = null; }
        }
        return flag;
    }

    public void SaveUpdateItem(string btnType, string Id, string EntityCode, string GenericName, string BrandName, string ClassName, string EntryBy)
    {
        objDrugListMasterDAL = new DrugListMasterDAL();
        try
        {
            objDrugListMasterDAL.SaveUpdateItem(btnType, Id, EntityCode, GenericName, BrandName,ClassName, EntryBy);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objDrugListMasterDAL = null;
        }
    }

    public void DeleteItem(string Id, string EntityCode)
    {
        objDrugListMasterDAL = new DrugListMasterDAL();
        try
        {
            objDrugListMasterDAL.DeleteItem(Id, EntityCode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objDrugListMasterDAL != null) { objDrugListMasterDAL = null; }
        }
    }

    public DataTable GetGenericName(string Entitycode)
    {
        DataTable dt = null;
        objDrugListMasterDAL = new DrugListMasterDAL();
        try
        {
            dt = new DataTable();
            dt = objDrugListMasterDAL.GetGenericName(Entitycode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objDrugListMasterDAL = null;
        }
        return dt;
    }

    public DataTable GetBrandName(string payercode)
    {
        DataTable dt = null;
        objDrugListMasterDAL = new DrugListMasterDAL();
        try
        {
            dt = new DataTable();
            dt = objDrugListMasterDAL.GetBrandName(payercode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objDrugListMasterDAL = null;
        }
        return dt;
    }

    public DataTable GetBrandName(string GenericName, string Entitycode)
    {
        DataTable dt = null;
        objDrugListMasterDAL = new DrugListMasterDAL();
        try
        {
            dt = new DataTable();            
            dt = objDrugListMasterDAL.GetBrandName(GenericName, Entitycode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objDrugListMasterDAL = null;
        }
        return dt;
    }

    public DataTable GetDrugClass(string GenericName,string BrandName, string Entitycode)
    {
        DataTable dt = null;
        objDrugListMasterDAL = new DrugListMasterDAL();
        try
        {
            dt = new DataTable();            
            dt = objDrugListMasterDAL.GetDrugClass(GenericName,BrandName, Entitycode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objDrugListMasterDAL = null;
        }
        return dt;
    }

    public string GetDrugListId(string GenericName, string BrandName,string ClassName, string Entitycode)
    {
        String DrugListId = "";
        objDrugListMasterDAL = new DrugListMasterDAL();
        try
        {            
            DrugListId = objDrugListMasterDAL.GetDrugListId(GenericName, BrandName,ClassName, Entitycode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objDrugListMasterDAL = null;
        }
        return DrugListId;
    }

    public bool CheckIfBrandExists(string EntityCode, string BrandName)
    {
        objDrugListMasterDAL = new DrugListMasterDAL();
        bool flag = false;
        try
        {
            flag = objDrugListMasterDAL.CheckIfBrandExists(EntityCode, BrandName);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objDrugListMasterDAL != null) { objDrugListMasterDAL = null; }
        }
        return flag;
    }

    public string GetGenericNameId(string GenericName)
    {
        string Id = "";
        objDrugListMasterDAL = new DrugListMasterDAL();
        try
        {            
            Id = objDrugListMasterDAL.GetGenericNameId(GenericName);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objDrugListMasterDAL = null;
        }
        return Id;
    }

    public string GetDrugClassId(string DrugClass)
    {
        string Id = "";
        objDrugListMasterDAL = new DrugListMasterDAL();
        try
        {
            Id = objDrugListMasterDAL.GetDrugClassId(DrugClass);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objDrugListMasterDAL = null;
        }
        return Id;
    }

    public DataTable GetGenericNClassName(string DrugListId)
    {
        DataTable dt = null;
        objDrugListMasterDAL = new DrugListMasterDAL();
        try
        {
            dt = new DataTable();
            dt = objDrugListMasterDAL.GetGenericNClassName(DrugListId);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objDrugListMasterDAL = null;
        }
        return dt;
    }
    #endregion
}
