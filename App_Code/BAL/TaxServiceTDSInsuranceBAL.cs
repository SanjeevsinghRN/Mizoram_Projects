using System;
using System.Data;

/// <summary>
/// Summary description for TaxServiceTDS_InsuranceBAL
/// </summary>
public class TaxServiceTDSInsuranceBAL
{
    #region CONSTRUCTOR
    public TaxServiceTDSInsuranceBAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PUBLIC METHODS
    public void GetInsertTaxTDSDetails(PayerTDSMasterBO TDSBO, string status)
    {
        TaxServiceTDSInsuranceDAL TDSDAL = new TaxServiceTDSInsuranceDAL();
        try
        {
            TDSDAL.InsertTaxTDSDetails(TDSBO, status);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            TDSDAL = null;
        }
    }

    public DataTable GetFillServiceTax(string userRole, string Country)
    {
        DataTable Dt = null;
        TaxServiceTDSInsuranceDAL TDSDAL = new TaxServiceTDSInsuranceDAL();
        try
        {
            Dt = new DataTable();
            Dt = TDSDAL.FillServiceTax(userRole, Country);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            TDSDAL = null;
        }
        return Dt;
    }
    public DataTable Country(string entitycode)
    {
        DataTable Dt = null;
        TaxServiceTDSInsuranceDAL TDSDAL = new TaxServiceTDSInsuranceDAL();
        try
        {
            Dt = new DataTable();
            Dt = TDSDAL.Country(entitycode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            TDSDAL = null;
        }
        return Dt;
    }

    public DataTable SelectTaxTDSDetails()
    {
        DataTable Dt = null;
        TaxServiceTDSInsuranceDAL TDSDAL = new TaxServiceTDSInsuranceDAL();
        try
        {
            Dt = new DataTable();
            Dt = TDSDAL.SelectTaxTDSDetails();
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        return Dt;
    }

    #endregion
}
