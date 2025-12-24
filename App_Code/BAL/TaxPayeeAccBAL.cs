using System;
using System.Data;

public class TaxPayeeAccBAL
{


    #region PRIVATE FIELDS
    TaxPayeeAccDAL ObjTaxPayeeAccDAL = new TaxPayeeAccDAL();
    #endregion

    #region CONSTRUCTOR
    public TaxPayeeAccBAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS
    public DataTable FillPayeeAcc(string entitycode)
    {
        DataTable Gdt = null;
        try
        {
            Gdt = new DataTable();
            Gdt = ObjTaxPayeeAccDAL.FillPayeeAcc(entitycode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return Gdt;
    }

    public string[] FillBankDetail(string entitycode, string payee, string bankcode, string account)
    {
        string[] StrArray = new string[6];
        try
        {
            StrArray = ObjTaxPayeeAccDAL.FillPayeeDetail(entitycode, payee, bankcode, account);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return StrArray;
    }

    public bool IsExistPayee(string entitycode, string bankcode, string account, string existingBankcode, string existingAccNo)
    {
        bool isExistPayee = false;
        try
        {
            isExistPayee = ObjTaxPayeeAccDAL.IsExistPayee(entitycode, bankcode, account, existingBankcode, existingAccNo);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return isExistPayee;
    }

    public void SaveUpdatePayeeDetail(TaxPayeeAccBO ObjTaxPayeeAccBO,string payee,string bankid,string accno, string insert_update)
    {
        try
        {
            ObjTaxPayeeAccDAL.SaveUpdatePayeeDetail(ObjTaxPayeeAccBO, payee, bankid, accno,insert_update);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public DataTable getTaxPayee(string entitycode)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjTaxPayeeAccDAL.getTaxPayee(entitycode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }
    #endregion
}
