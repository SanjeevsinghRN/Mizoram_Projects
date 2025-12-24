using System;
using System.Data;
using System.Web;

public class TaxServiceTDS_InsuranceBAL
{
   #region PRIVATE FIELDS
    TaxServiceTDS_InsuranceDAL DAL = null;
    PayerTDSMasterBO BO=new PayerTDSMasterBO();
   #endregion

   #region PUBLIC METHODS
    public TaxServiceTDS_InsuranceBAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }

    public void UpdateInsertTaxServiceTDS_Insurance(PayerTDSMasterBO BO,string Flag)
    {
        try
        {
            DAL = new TaxServiceTDS_InsuranceDAL();
            DAL.UpdateInsertTaxServiceTDS_Insurance(BO,Flag);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
    }

    public DataTable FillServiceTax(string country, string userRole)
    {
        DataTable dt = null;
        try
        {
            DAL = new TaxServiceTDS_InsuranceDAL();
            dt = DAL.FillServiceTax(country, userRole);
            string cachkey = "PPNTDSMASTER_" + HttpContext.Current.Session.SessionID;
            HttpRuntime.Cache.Insert(cachkey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        return dt;
    }

   
   #endregion
}
