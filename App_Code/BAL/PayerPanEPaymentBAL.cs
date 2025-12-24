using System;
using System.Data;

/// <summary>
/// Summary description for PAN_TAN_ServiceTax_PayerBAL
/// </summary>
public class PayerPanEPaymentBAL
{
    #region PRIVATE FIELDS
    PayerPanEPaymentDAL ObjPayerTaxDAL = new PayerPanEPaymentDAL();
    #endregion

    #region CONSTRUCTOR
    public PayerPanEPaymentBAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    #endregion

    #region PUBLIC METHODS
    public string[] FillPayerPanDetails(string entitycode)
    {

        string[] strArry = new string[4];
        try
        {
            strArry = ObjPayerTaxDAL.FillPayerPanDetails(entitycode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return strArry;
    }

    public void BtnSaveUpdate_Click(LABSYNC_ENTITIESBO ObjlabEntityBO, string entityname)
    {
        try
        {
            ObjPayerTaxDAL.BtnSaveUpdate_Click(ObjlabEntityBO,entityname);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
    #endregion
}
