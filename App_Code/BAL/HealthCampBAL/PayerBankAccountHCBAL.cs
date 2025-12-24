using System;
using System.Data;

/// <summary>
/// Summary description for PayerBankAccountHCBAL
/// </summary>
public class PayerBankAccountHCBAL
{
    #region Constructor
    public PayerBankAccountHCBAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PublicMethods
    public void InsertPayerAccDetails(PayerBankAccountBO BankBO, string status)
    {
        PayerBankAccountHCDAL BankDAL = new PayerBankAccountHCDAL();
        try
        {
            BankDAL.InsertPayerAccDetails(BankBO, status);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            BankDAL = null;
        }
    }

    public void InsertPayerAccDetails2(PayerBankAccountBO BankBO, string status)
    {
        PayerBankAccountHCDAL BankDAL = new PayerBankAccountHCDAL();
        try
        {
            BankDAL.InsertPayerAccDetails2(BankBO, status);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            BankDAL = null;
        }
    }

    public void InsertPayerAccDetails3(PayerBankAccountBO BankBO, string status)
    {
        PayerBankAccountHCDAL BankDAL = new PayerBankAccountHCDAL();
        try
        {
            BankDAL.InsertPayerAccDetails3(BankBO, status);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            BankDAL = null;
        }
    }

    public void InsertPayerAccDetails4(PayerBankAccountBO BankBO, string status)
    {
        PayerBankAccountHCDAL BankDAL = new PayerBankAccountHCDAL();
        try
        {
            BankDAL.InsertPayerAccDetails4(BankBO, status);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            BankDAL = null;
        }
    }

    public void InsertPayerAccDetails5(PayerBankAccountBO BankBO, string status)
    {
        PayerBankAccountHCDAL BankDAL = new PayerBankAccountHCDAL();
        try
        {
            BankDAL.InsertPayerAccDetails5(BankBO, status);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            BankDAL = null;
        }
    }

    public DataTable GetBankAccountDetails(string payerCode)
    {
        DataTable Dt = null;
        PayerBankAccountHCDAL BankDAL = new PayerBankAccountHCDAL();
        try
        {
            Dt = new DataTable();
            Dt = BankDAL.GetBankAccountDetails(payerCode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            BankDAL = null;
        }
        return Dt;
    }

    public DataTable SelectMemberBankInformation(string entitycode)
    {
        DataTable dt = null;
        PayerBankAccountHCDAL BankDAL = new PayerBankAccountHCDAL();
        try
        {
            dt = new DataTable();
            dt = BankDAL.SelectMemberBankInformation(entitycode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            BankDAL = null;
        }
        return dt;
    }
    #endregion
}
