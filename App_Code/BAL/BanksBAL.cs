using System;
using System.Data;
using System.Collections;


/// <summary>
/// Summary description for Banks
/// </summary>
public class BanksBAL
{
    #region PRIVATE FIELDS
    BanksDAL ObjBankDAL = new BanksDAL();

    #endregion

    #region CONSTRUCTOR
    public BanksBAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PUBLIC METHODS
    public DataTable Fillbankdetails(string serachkey)
    {
        DataTable dt = new DataTable();
        try
        {
            dt = ObjBankDAL.Fillbankdetails(serachkey);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public ArrayList FillEntityDetails(string EntityCode, string EntityType)
    {
        DataTable dt = new DataTable();
        ArrayList Boarray = new ArrayList();
        try
        {
            Boarray = ObjBankDAL.FillEntityDetails(EntityCode, EntityType);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return Boarray;
    }

    public void BtnSaveEdit(MASTERBANKBO ObjMBankBO, LABSYNC_ENTITIESBO ObjLabBO,string Flag)
    {
        try
        {
            ObjBankDAL.BtnSaveEdit(ObjMBankBO, ObjLabBO,Flag);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public DataTable GetALLBank()
    {
        DataTable dt = new DataTable();
        try
        {
            dt = ObjBankDAL.GetALLBank();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public bool ValidateBankName(string bankName)
    {
        bool bankexist;
        bankexist = ObjBankDAL.ValidateBankName(bankName);
        return bankexist;
    }
    #endregion

}
