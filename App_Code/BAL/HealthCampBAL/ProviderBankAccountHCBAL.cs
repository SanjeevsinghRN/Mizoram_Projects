using System;
using System.Data;

/// <summary>
/// Summary description for ProviderBankAccountHCBAL
/// </summary>
public class ProviderBankAccountHCBAL
{
    #region PRIVATE FIELDS
    ProviderBankAccountHCDAL ObjBankACDAL = new ProviderBankAccountHCDAL();
    #endregion

    #region CONSTRUCTOR
    public ProviderBankAccountHCBAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PUBLIC METHODS
    public DataTable FillProviderBankAcc(string entitycode)
    {
        DataTable Gdt = null;
        try
        {
            Gdt = new DataTable();
            Gdt = ObjBankACDAL.FillProviderBankAcc(entitycode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return Gdt;
    }

    public string[] FillBankDetail(string entitycode, string provider)
    {
        string[] StrArray = new string[6];
        try
        {
            StrArray = ObjBankACDAL.FillBankDetail(entitycode, provider);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return StrArray;
    }

    public void SaveUpdateBankDetail(ProviderBankBO ObjProBankBO, string insert_update)
    {
        try
        {
            ObjBankACDAL.SaveUpdateBankDetail(ObjProBankBO, insert_update);   
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
    #endregion
}
