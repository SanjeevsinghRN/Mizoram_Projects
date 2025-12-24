using System;
using System.Data;

/// <summary>
/// Summary description for MemberClaimEPaymentHCBAL
/// </summary>
public class MemberClaimEPaymentHCBAL
{
    #region PRIVATE FIELDS
    MemberClaimEPaymentHCDAL ObjCashLessEPayDAL = null;
   
    #endregion

    #region CONSTRUCTOR
    public MemberClaimEPaymentHCBAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS
    
    #region CASHLESS
    public DataTable CashLessFillPaymentData(string searchquery, string condquery1, string entitycode, string entitytype, string Provider, string searchstr, bool isShowBtnEFT)
    {
        ObjCashLessEPayDAL = new MemberClaimEPaymentHCDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjCashLessEPayDAL.CashLessFillPaymentData(searchquery, condquery1, entitycode, entitytype, Provider, searchstr, isShowBtnEFT);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (ObjCashLessEPayDAL != null)
            {
                ObjCashLessEPayDAL = null;
            }
        }
        return dt;
    }

    public DataTable FillMemberBankAccountInfo(string entitycode,string refnos)
    {
        DataTable EftdDt = null;
        ObjCashLessEPayDAL = new MemberClaimEPaymentHCDAL();
        try
        {
            EftdDt=ObjCashLessEPayDAL.FillMemberBankAccountInfo(entitycode, refnos);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (ObjCashLessEPayDAL != null)
            {
                ObjCashLessEPayDAL = null;
            }
        }
        return EftdDt;
    }
    #endregion

    #region MIS
    public DataTable GenerateMIS(string entitycode, string entitytype, string provider, string TPAZone, string status, string district, string calender1, string calender2)
    {
        DataTable dt = null;
        try
        {
            ObjCashLessEPayDAL = new MemberClaimEPaymentHCDAL();
            dt = new DataTable();
            dt = ObjCashLessEPayDAL.GenerateMIS(entitycode, entitytype, provider, TPAZone, status, district, calender1, calender2);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }
    #endregion

    #region COMMENTS
    /*
    #region ADVANCE
    public DataTable FillAdvanceBankAccountInfo(string entitycode, string refnos)
    {
        DataTable EftdDt = null;
        ObjCashLessEPayDAL = new MemberClaimEPaymentHCDAL();
        try
        {
            EftdDt = ObjCashLessEPayDAL.FillAdvanceBankAccountInfo(entitycode, refnos);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (ObjCashLessEPayDAL != null)
            {
                ObjCashLessEPayDAL = null;
            }
        }
        return EftdDt;
    }

    public DataTable AdvanceFillPaymentData(string searchquery, string condquery1, string entitycode, string entitytype, string Provider, string searchstr)
    {
        ObjCashLessEPayDAL = new MemberClaimEPaymentHCDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjCashLessEPayDAL.AdvanceFillPaymentData(searchquery, condquery1, entitycode, entitytype, Provider, searchstr);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (ObjCashLessEPayDAL != null)
            {
                ObjCashLessEPayDAL = null;
            }
        }
        return dt;
    }
    #endregion

    #region MULTIPLE PAYMENT
    public DataTable FillMultiplePaymentData(string entitycode, string condquery, string searchquery, string searchstr, int ProvoiderIndex, string Provoider)
    {
        DataTable dt = null;
        ObjCashLessEPayDAL = new MemberClaimEPaymentHCDAL();
        try
        {
            dt = new DataTable();
            dt = ObjCashLessEPayDAL.FillMultiplePaymentData(entitycode, condquery, searchquery, searchstr, ProvoiderIndex, Provoider);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            ObjCashLessEPayDAL = null;
        }
        return dt;
    }

    #endregion
    */
    #endregion
     #endregion
}
