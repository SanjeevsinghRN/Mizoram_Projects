using System;
using System.Data;
using System.Web;
using System.Web.UI.WebControls;

public class CSTAffiliationBAL
{
    #region PRIVATE FIELDS
    CSTAffiliationDAL DAL = null;
    #endregion

    #region PUBLIC METHODS
    
    public CSTAffiliationBAL()
	{
		//
		// TODO: Add constructor logic here
		//
	}

    public DataTable GetALLProviders()
    {
        DataTable EntityDT = null;
        DAL = new CSTAffiliationDAL();
        try
        {
            EntityDT = new DataTable();
            EntityDT = DAL.GetALLProviders();
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        return EntityDT;
    }

    public DataTable GetClaimServiceType(string serviceType)
    {
        DataTable dt = null;
        DAL = new CSTAffiliationDAL();
        try
        {
            dt = new DataTable();
            dt = DAL.GetClaimServiceType(serviceType);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        return dt;
    }

    public void SaveClaimServiceType(string payercode, string entitycode, string claimServiceType, string userid)
    {
        try
        {
            DAL = new CSTAffiliationDAL();
            DAL.SaveClaimServiceType(payercode, entitycode, claimServiceType, userid);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
    }

    public bool alreadyExistServType(string payercode, string entitycode, string claimServiceType)
    {
        DAL = new CSTAffiliationDAL();
        bool result = false;
        try
        {
            result = DAL.alreadyExistServType(payercode, entitycode, claimServiceType);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return result;
    }

    public DataTable FillPayerServiceTypeAffGrid(string payercode)
    {
        DataTable dt = null;
        DAL = new CSTAffiliationDAL();
        try
        {
            dt = new DataTable();
            dt = DAL.FillPayerServiceTypeAffGrid(payercode);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        return dt;
    }

    public DataTable FillPayerProviderServiceTypeAffGrid(string entitycode)
    {
        DataTable dt = null;
        DAL = new CSTAffiliationDAL();
        try
        {
            dt = new DataTable();
            dt = DAL.FillPayerProviderServiceTypeAffGrid(entitycode);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        return dt;
    }

    public void DeleteClaimServiceType(string payercode, string entitycode, string claimservicetype)
    {
        DAL = new CSTAffiliationDAL();
        try
        {
            DAL.DeleteClaimServiceType(payercode, entitycode, claimservicetype);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
    }

    public DataTable FillProviderAffGrid(string entitycode, string payercode)
    {
        DataTable dt = null;
        DAL = new CSTAffiliationDAL();
        try
        {
            dt = new DataTable();
            dt = DAL.FillProviderAffGrid(entitycode, payercode);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        return dt;
    }
    #endregion
}
