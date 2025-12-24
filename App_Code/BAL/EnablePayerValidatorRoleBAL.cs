using System;
using System.Data;
using System.Configuration;
using System.Web;

public class EnablePayerValidatorRoleBAL
{
    #region PRIVATE FIELDS
    EnablePayerValidatorRoleDAL DAL = null;
    #endregion

    #region PUBLIC METHODS
    public EnablePayerValidatorRoleBAL()
	{
		//
		// TODO: Add constructor logic here
		//
	}

    public void UpdateInsertEnablePayerRole(string entitycode, string entityname, string Status)
    {
        try
        {
            DAL = new EnablePayerValidatorRoleDAL();
            DAL.UpdateInsertEnablePayerRole(entitycode,entityname,Status);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public void UpdateInsertBillEnable(string entitycode, string entityname, string Status)
    {
        try
        {
            DAL = new EnablePayerValidatorRoleDAL();
            DAL.UpdateInsertBillEnable(entitycode, entityname, Status);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public void UpdateInsertUserZoneEnable(string entitycode, string entityname, string Status)
    {
        try
        {
            DAL = new EnablePayerValidatorRoleDAL();
            DAL.UpdateInsertUserZoneEnable(entitycode, entityname, Status);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public void UpdateInsertSeniorValidatorrole(string entitycode, string entityname, string Status)
    {
        try
        {
            DAL = new EnablePayerValidatorRoleDAL();
            DAL.UpdateInsertSeniorValidatorrole(entitycode, entityname, Status);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public DataTable display()
    {
        DataTable dt = null;
        try
        {
            DAL = new EnablePayerValidatorRoleDAL();
            dt = DAL.display();
            
        }
        catch (Exception ex)
        {
            throw(ex);
        }
        return dt;
    }

    public  void isvroleEnable_Entity(string entitycode)
    {
        DAL = new EnablePayerValidatorRoleDAL();
        try
        {
            DAL.isvroleEnable_Entity(entitycode);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
    }

    public void isPayerPlatformEnable(string entitycode)
    {

        try
        {
            DAL = new EnablePayerValidatorRoleDAL();
            bool isenable = DAL.isPayerPlatformEnable(entitycode);
            string cachekey = "PISEnable_" + entitycode;
            HttpRuntime.Cache.Insert(cachekey, isenable, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public bool isSeniorRoleEnable(string entitycode)
    {
        bool isenable = false;
        DAL = new EnablePayerValidatorRoleDAL();
        try
        {
           isenable= DAL.isSeniorRoleEnable(entitycode);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        return isenable;
    }
    #endregion
}
