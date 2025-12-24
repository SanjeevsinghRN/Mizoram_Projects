using System;
using System.Data;
using System.Web;


/// <summary>
/// Summary description for HealthInsuranceSchemeBAL
/// </summary>
public class HealthInsuranceSchemeBAL
{
    #region CONSTRUCTOR
	public HealthInsuranceSchemeBAL()
	{
		//
		// TODO: Add constructor logic here
		//
	}
     #endregion

    #region PUBLIC METHODS
    public DataTable FillPayerHealthScheme()
    {
        DataTable EntityDT = null;
        HealthInsuranceSchemeDAL objHealthInsuranceSchemeDAL = new HealthInsuranceSchemeDAL();
        try
        {
            EntityDT = new DataTable();
            EntityDT = objHealthInsuranceSchemeDAL.FillPayerHealthScheme();
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            objHealthInsuranceSchemeDAL = null;
        }
        return EntityDT;
    }

    public DataTable GetPayerPolicyScheme(string entitycode)
    {
        DataTable EntityDT = null;
        HealthInsuranceSchemeDAL objHealthInsuranceSchemeDAL = new HealthInsuranceSchemeDAL();
        try
        {
            EntityDT = new DataTable();
            EntityDT = objHealthInsuranceSchemeDAL.GetPayerPolicyScheme(entitycode);
            string cachekey = entitycode + "_PayerPolicy";
            if (EntityDT.Rows.Count > 0)
            {
                HttpRuntime.Cache.Insert(cachekey, EntityDT, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
            }
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            objHealthInsuranceSchemeDAL = null;
        }
        return EntityDT;
    }

    public string SaveUpdate(string btnType, HealthInsuranceSchemeBO objHealthInsuranceSchemeBO, string OldSchemeID)
    {
        string str="";
        HealthInsuranceSchemeDAL objHealthInsuranceSchemeDAL = new HealthInsuranceSchemeDAL();
        try
        {
            str =  objHealthInsuranceSchemeDAL.SaveUpdate(btnType, objHealthInsuranceSchemeBO, OldSchemeID);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objHealthInsuranceSchemeDAL = null;
        }
        return str;
    }

    public void GetHealthschemeSumAssured(string entitycode)
    {
      
        HealthInsuranceSchemeDAL objHealthInsuranceSchemeDAL = new HealthInsuranceSchemeDAL();
        try
        {
            double sumassured = objHealthInsuranceSchemeDAL.GetHealthschemeSumAssured(entitycode);
            string cachekey = "PolicySumAssured_" + entitycode;
            HttpRuntime.Cache.Insert(cachekey, sumassured, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objHealthInsuranceSchemeDAL = null;
        }
       
    }

    public DataTable GetHealthSchemeScheme(string entitycode)
    {
         HealthInsuranceSchemeDAL objHealthInsuranceSchemeDAL = new HealthInsuranceSchemeDAL();
         DataTable EntityDT = null;
        try
        {
            EntityDT = new DataTable();
            EntityDT =objHealthInsuranceSchemeDAL.GetHealthSchemeScheme(entitycode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return EntityDT;
    }
    #endregion
}
