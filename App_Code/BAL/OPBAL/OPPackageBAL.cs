using System;
using System.Data;
using System.Web.UI.WebControls;

public class OPPackageBAL
{
    #region PRIVATE FIELDS

    OPPackageDAL objOPPackageDAL = new OPPackageDAL();
    HelperUI objHelperUI = new HelperUI();

    #endregion

    #region CONSTRUCTOR

    public OPPackageBAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }

    #endregion

    #region PackageRate Update Management

    public void DeleteExistingTemplate(string PayerCode)
    {
        try
        {
            objOPPackageDAL.DeleteExistingTemplate(PayerCode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public void InsertExcelTemplate(string excelFileLocation, string PayerCode,string userid)
    {
        try
        {
            objOPPackageDAL.InsertExcelTemplate(excelFileLocation, PayerCode,userid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public DataTable GetValidatedExcelTemplate(string excelFileLocation)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objHelperUI.GetValidatedExcelTemplate(excelFileLocation);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public double GetTemplateAlreadyExist(string PayerCode)
    {
        double result = 0;
        try
        {
            result = 0;
            result = objOPPackageDAL.GetTemplateAlreadyExist(PayerCode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return result;
    }

    public DataTable GetUploadedExcelSheetInfo(string payercode)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objOPPackageDAL.GetUploadedExcelSheetInfo(payercode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable GetIsTemplateUpload(string PayerCode)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objOPPackageDAL.GetIsTemplateUpload(PayerCode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public double GetPackageAlreadyUpload(string PayerCode, string ProviderCode)
    {
        double result = 0;
        try
        {
            result = 0;
            result = objOPPackageDAL.GetPackageAlreadyUpload(PayerCode, ProviderCode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return result;
    }

    public void InsertPackageData(string excelFileLocation, string payercode, string providercode, string Grade, string userid)
    {
        try
        {
            objOPPackageDAL.InsertPackageData(excelFileLocation, payercode, providercode, Grade, userid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public void CreatePackageRateCache(string payercode, string providercode)
    {
        try
        {
            objOPPackageDAL.CreatePackageRateCache(payercode, providercode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public DataTable ShowProviderInfo(string entitycode, string hospName)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objOPPackageDAL.ShowProviderInfo(entitycode, hospName);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public void RemovePackage(string payer, string provider, string userid)
    {
        try
        {
            objOPPackageDAL.RemovePackage(payer, provider, userid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public void UpdatePackageGrade(string Grade, string payercode, string providercode)
    {
        try
        {
            objOPPackageDAL.UpdatePackageGrade(Grade, payercode, providercode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public void InsertTPAPackageData(string excelFileLocation, string payercode, string providercode, string userid)
    {
        try
        {
            objOPPackageDAL.InsertTPAPackageData(excelFileLocation, payercode, providercode, userid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public void UpdateTPAPackageData(string payercode, string providercode, string Rate_General, string Rate_SemiPvt, string Rate_Pvt, string procedurecode, string userid)
    {
        try
        {
            objOPPackageDAL.UpdateTPAPackageData(payercode, providercode, Rate_General, Rate_SemiPvt, Rate_Pvt, procedurecode, userid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public string BulkPackageImport(string entityCode, string hospCode1, string hospCode2, string userid)
    {
        string Result = "";
        try
        {
            Result = objOPPackageDAL.BulkPackageImport(entityCode, hospCode1, hospCode2, userid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return Result;
    }

    public DataTable ShowPackageData(string providercode, string PayerCode)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objOPPackageDAL.ShowPackageData(providercode, PayerCode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    #region TPAPREAUTH

    public bool Check_PackageRateAvailable(string payercode, string providercode)
    {
        bool result = false;
        try
        {
            result = objOPPackageDAL.Check_PackageRateAvailable(payercode, providercode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return result;
    }

    #endregion

    #region Advance Search
    public void AdvancePackageSearchCache(string payercode)
    {
        try
        {
            objOPPackageDAL.AdvancePackageSearchCache(payercode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    #endregion

    #endregion
}
