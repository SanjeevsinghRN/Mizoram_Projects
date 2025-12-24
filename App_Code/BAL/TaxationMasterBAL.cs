using System;
using System.Data;

/// <summary>
/// Summary description for TaxationMasterBAL
/// </summary>
public class TaxationMasterBAL
{
    #region Constructor
    public TaxationMasterBAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region public methods
    public void GetSaveTax(TaxationMasterBO TAXBO, string [] TxtTax)
    {
        TaxationMasterDAL TAXDAL = new TaxationMasterDAL();
        try
        {
            TAXDAL.SaveTax(TAXBO, TxtTax);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            TAXDAL = null;
        }
    }

    public DataTable GetFillTaxDate()
    {
        TaxationMasterDAL TAXDAL = new TaxationMasterDAL();
        DataTable dt = new DataTable();
        try
        {
            dt = TAXDAL.FillTaxDate();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            TAXDAL = null;
        }
        return dt;
    }
    public DataTable GetGVTaxation(string Country, string FIN_YEAR)
    {
        TaxationMasterDAL TAXDAL = new TaxationMasterDAL();
        DataTable dt = new DataTable();
        try
        {
            dt = TAXDAL.GVTaxation(Country,FIN_YEAR);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            TAXDAL = null;
        }
        return dt;
    }

    #endregion
}
