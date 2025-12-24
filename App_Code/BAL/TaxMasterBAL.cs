using System;
using System.Data;
using System.Web;



/// <summary>
/// Summary description for TaxMasterBAL
/// </summary>
public class TaxMasterBAL
{
    #region PRIVATE FIELDS
    TaxMasterDAL TaxDAL = new TaxMasterDAL();

    #endregion

    #region CONSTRUCTOR
    public TaxMasterBAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PUBLIC METHODS
    public DataTable FillTaxRates(string entityCode)
    {
        DataTable taxDt = new DataTable();
        string cacheKey = "";
        try
        {
            cacheKey = entityCode + "_HS_TAX";
            if (HttpRuntime.Cache[cacheKey] == null)
            {
                taxDt = TaxDAL.FillTaxRates();
                HttpRuntime.Cache.Insert(cacheKey, taxDt, null, DateTime.MaxValue, TimeSpan.FromMinutes(30));
            }
            else
            {
                taxDt = (DataTable)HttpRuntime.Cache[cacheKey];
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return taxDt;
    }


    public DataTable FillTaxRates1(string entityCode)
    {
        DataTable taxDt = new DataTable();
        string cacheKey = "";
        try
        {
            cacheKey = entityCode + "_TAX";
            taxDt = TaxDAL.FillTaxRates1(entityCode);
           HttpRuntime.Cache.Insert(cacheKey, taxDt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return taxDt;
    }

    public void BtnTaxUpdate(MASTERTAXBO ObjTaxBO)
    {
        try
        {
            TaxDAL.BtnTaxUpdate(ObjTaxBO);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public void BtnTDSUpdate(MASTERTDSBO ObjTdsBO)
    {
        try
        {
            TaxDAL.BtnTDSUpdate(ObjTdsBO);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public void BtnCardUpdate(string entityCode, double txtDebit, double txtCredit)
    {
        try
        {
            TaxDAL.BtnCardUpdate(entityCode, txtDebit, txtCredit);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }


    public DataTable FillTDSRatesOther(string entityCode)
    {
        DataTable tdsDt = new DataTable();
        string cacheKey = "";
        try
        {
            cacheKey = entityCode + "_TDS";
            tdsDt = TaxDAL.FillTDSRatesOther(entityCode);
            HttpRuntime.Cache.Insert(cacheKey, tdsDt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return tdsDt;
    }

    public DataTable FillTDSRatesPowerUser(string entityCode)
    {
        DataTable tdsDt = new DataTable();
        string cacheKey = "";
        try
        {
            cacheKey = entityCode + "_HS_TDS";
            if (HttpRuntime.Cache[cacheKey] == null)
            {
                tdsDt = TaxDAL.FillTDSRatesPowerUser();
                HttpRuntime.Cache.Insert(cacheKey, tdsDt, null, DateTime.MaxValue, TimeSpan.FromMinutes(30));
            }
            else
            {
                tdsDt = (DataTable)HttpRuntime.Cache[cacheKey];
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return tdsDt;
    }

    public DataTable FillCardChargesOther(string entityCode, string entityName)
    {
        DataTable cardDt = new DataTable();
        string cacheKey = "";
        try
        {
            cacheKey = entityCode + "_CardCharges";
            cardDt = TaxDAL.FillCardChargesOther(entityCode, entityName);
            HttpRuntime.Cache.Insert(cacheKey, cardDt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return cardDt;
    }

    public DataTable FillCardChargesPorwe(string entityCode)
    {
        DataTable cardDt = new DataTable();
        string cacheKey = "";
        try
        {
            cacheKey = entityCode + "_HS_CardCharges";
            if (HttpRuntime.Cache[cacheKey] == null)
            {
                cardDt = TaxDAL.FillCardChargesPorwe();
                HttpRuntime.Cache.Insert(cacheKey, cardDt, null, DateTime.MaxValue, TimeSpan.FromMinutes(30));
            }
            else
            {
                cardDt = (DataTable)HttpRuntime.Cache[cacheKey];
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return cardDt;
    }
    #endregion
}
