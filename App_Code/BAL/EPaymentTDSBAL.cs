using System;
using System.Data;

/// <summary>
/// Summary description for TaxServiceTDS_InsuranceBAL
/// </summary>
/// 
public class EPaymentTDSBAL
{
    #region CONSTRUCTOR
    public EPaymentTDSBAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PUBLIC METHODS
    public void GetInsertTaxTDSDetails(EPaymentTDSBO TDSBO, string status)
    {
        EPaymentTDSDAL TDSDAL = new EPaymentTDSDAL();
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
        EPaymentTDSDAL TDSDAL = new EPaymentTDSDAL();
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

    public DataTable SelectTaxTDSDetails()
    {
        DataTable Dt = null;
        EPaymentTDSDAL TDSDAL = new EPaymentTDSDAL();
        try
        {
            Dt = new DataTable();
            Dt = TDSDAL.SelectTaxTDSDetails();
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            TDSDAL = null;
        }
        return Dt;
    }

    #endregion
}
