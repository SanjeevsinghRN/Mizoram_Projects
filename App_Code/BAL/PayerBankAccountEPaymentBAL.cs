using System;
using System.Data;

/// <summary>
/// Summary description for Bank_AC_DataBAL
/// </summary>
public class PayerBankAccountEPaymentBAL
{
    #region PRIVATE FIELDS
    PayerBankAccountEPaymentDAL ObjBankACDAL = new PayerBankAccountEPaymentDAL();
    #endregion

    #region CONSTRUCTOR
    public PayerBankAccountEPaymentBAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PUBLIC METHODS
    public DataTable FillProviderBankAcc(string entitycode, string hospName)
    {
        DataTable Gdt = null;
        try
        {
            Gdt = new DataTable();
            Gdt = ObjBankACDAL.FillProviderBankAcc(entitycode, hospName);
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
