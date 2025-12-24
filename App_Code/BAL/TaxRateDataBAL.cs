using System;
using System.Data;
using System.Web;

/// <summary>
/// Summary description for TaxRateDataBAL
/// </summary>
public class TaxRateDataBAL
{
    #region CONSTRUCTOR
    public TaxRateDataBAL()
	{
		//
		// TODO: Add constructor logic here
		//
	}

        #endregion

    #region PUBLIC METHODS
    public void GetTaxRate(double tax, double vat, double CstTax)
    {
        TaxRateDataDAL TaxDAL = new TaxRateDataDAL();
        try
        {
            TaxDAL.TaxRate(tax, vat, CstTax);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            TaxDAL = null;
        }
    }

    public void CreateTaxRate()
    {
        DataTable dt = new DataTable();
        TaxRateDataDAL TaxDAL = new TaxRateDataDAL();
        string[] TaxRate = new string[3];
        try
        {
            TaxRate = TaxDAL.CreateTaxRate();
            string cachekey = "TaxRate";
            HttpRuntime.Cache.Insert(cachekey, TaxRate, null, DateTime.MaxValue, TimeSpan.FromMinutes(30));
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
          
            TaxDAL = null;
        }     
    }
    #endregion
}
