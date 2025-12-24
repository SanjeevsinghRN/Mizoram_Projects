using System;
using System.Data;

/// <summary>
/// Summary description for PowerUserEntityAffBAL
/// </summary>
public class PowerUserEntityAffBAL
{
    #region PRIVATE FIELDS
    PowerUserEntityAffDAL ObjPUserAffDAL = new PowerUserEntityAffDAL();
    #endregion

    #region CONSTRUCTOR
    public PowerUserEntityAffBAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS
    public DataTable FillEntityDetails(string role, string entitycode)
    {
        DataTable dt = new DataTable();
        try
        {
           dt= ObjPUserAffDAL.FillEntityDetails(role, entitycode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable FillPowerUserEntity()
    {
        DataTable dt = new DataTable();
        try
        {
           dt= ObjPUserAffDAL.FillPowerUserEntity();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
        }
        return dt;
    }

    public void AffiliatePUserAff(string entitycode, string createdby, string entitytype)
    {
        try
        {
            ObjPUserAffDAL.AffiliatePUserAff(entitycode, createdby, entitytype);
        }
        catch(Exception ex)
        {
            throw ex;
        }
    }
    #endregion
}
