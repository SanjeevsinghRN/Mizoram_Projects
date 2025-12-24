using System;
using System.Data;


/// <summary>
/// Summary description for OPMemberClaimEPaymentBAL
/// </summary>
public class OPMemberClaimEPaymentBAL
{
    #region PRIVATE FIELDS
    OPMemberClaimEPaymentDAL ObjCashLessEPayDAL = null;

    #endregion

    #region CONSTRUCTOR
    public OPMemberClaimEPaymentBAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS

    #region OPCASHLESS
    public DataTable CashLessFillPaymentData(string searchquery, string condquery1, string entitycode, string entitytype, string Provider, string searchstr, bool isShowBtnEFT, string UserZoneGroupAffEnable, string UserId, bool isClaimsHeadEnable, string Zone)
    {
        ObjCashLessEPayDAL = new OPMemberClaimEPaymentDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjCashLessEPayDAL.CashLessFillPaymentData(searchquery, condquery1, entitycode, entitytype, Provider, searchstr, isShowBtnEFT, UserZoneGroupAffEnable, UserId, isClaimsHeadEnable, Zone);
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

public DataTable FillMemberBankAccountInfo_KMB(string entitycode, string refnos, string eftFileId)
    {
        DataTable EftdDt = null;
        ObjCashLessEPayDAL = new OPMemberClaimEPaymentDAL();
        try
        {
            EftdDt = ObjCashLessEPayDAL.FillMemberBankAccountInfo_KMB(entitycode, refnos, eftFileId);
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

    //public DataTable FillMemberBankAccountInfo(string entitycode, string refnos, string eftFileId)
    public DataTable FillMemberBankAccountInfo(string entitycode, DataTable oedtrefnos, string eftFileId)
    {
        DataTable EftdDt = null;
        ObjCashLessEPayDAL = new OPMemberClaimEPaymentDAL();
        try
        {
            EftdDt = ObjCashLessEPayDAL.FillMemberBankAccountInfo(entitycode, oedtrefnos, eftFileId);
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

    #region op e-payment mis
    public DataTable GenerateMIS(string entitycode, string entitytype, string provider, string TPAZone, string status, string district, string calender1, string calender2, string UserZoneGroupAffEnable, string userid, string userrole)
    {
        DataTable dt = null;
        try
        {
            ObjCashLessEPayDAL = new OPMemberClaimEPaymentDAL();
            dt = new DataTable();
            dt = ObjCashLessEPayDAL.GenerateMIS(entitycode, entitytype, provider, TPAZone, status, district, calender1, calender2, UserZoneGroupAffEnable, userid, userrole);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }
    #endregion
    #endregion


    public DataTable CashLessResettlementInbox(string entitycode, string userId, string tpaZone, string hospCode)
    {
        ObjCashLessEPayDAL = new OPMemberClaimEPaymentDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjCashLessEPayDAL.CashLessResettlementInbox(entitycode, userId, tpaZone, hospCode);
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

    public DataTable ResetFillMemberBankAccountInfo(string entitycode, string refnos)
    {
        DataTable EftdDt = null;
        ObjCashLessEPayDAL = new OPMemberClaimEPaymentDAL();
        try
        {
            EftdDt = ObjCashLessEPayDAL.ResetFillMemberBankAccountInfo(entitycode, refnos);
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

    public DataTable CashLessResettlementSearch_EFT(string entitytype, string entitycode, string userId, string eftFileId, string eftFileName, string createdBy, string confirmBy, string paymentStatus)
    {
        ObjCashLessEPayDAL = new OPMemberClaimEPaymentDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjCashLessEPayDAL.CashLessResettlementSearch_EFT(entitytype, entitycode, userId, eftFileId, eftFileName, createdBy, confirmBy, paymentStatus);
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

    public DataTable CashLessResettlementSearch(string entitytype, string entitycode, string userId, string refno, string name, string urnNo, string eftFileId, string eftFileName, string createdBy, string confirmBy, string tpaZone, string hospCode, string paymentStatus)
    {
        ObjCashLessEPayDAL = new OPMemberClaimEPaymentDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjCashLessEPayDAL.CashLessResettlementSearch(entitytype, entitycode, userId, refno, name, urnNo, eftFileId, eftFileName, createdBy, confirmBy, tpaZone, hospCode, paymentStatus);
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


    public DataTable GenerateResettlementMIS(string entitytype, string entitycode, string userid, string TPAZone, string hospCode, string status, string district, string fromDate, string toDate)
    {
        DataTable dt = null;
        try
        {
            ObjCashLessEPayDAL = new OPMemberClaimEPaymentDAL();
            dt = new DataTable();
            dt = ObjCashLessEPayDAL.GenerateResettlementMIS(entitytype, entitycode, userid, TPAZone, hospCode, status, district, fromDate, toDate);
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

    public DataTable CashLessInbox(string entitycode, string userId, string tpaZone, string hospCode)
    {
        ObjCashLessEPayDAL = new OPMemberClaimEPaymentDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjCashLessEPayDAL.CashLessInbox(entitycode, userId, tpaZone, hospCode);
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

    public DataTable CashLessSearch(string entitytype, string entitycode, string userId, string refno, string name, string urnNo, string eftFileId, string eftFileName, string createdBy, string confirmBy, string tpaZone, string hospCode, string paymentStatus, string frmdate, string todate)
    {
        ObjCashLessEPayDAL = new OPMemberClaimEPaymentDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjCashLessEPayDAL.CashLessSearch(entitytype, entitycode, userId, refno, name, urnNo, eftFileId, eftFileName, createdBy, confirmBy, tpaZone, hospCode, paymentStatus,frmdate, todate);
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

    public DataTable CashLessSearch_EFT(string entitytype, string entitycode, string userId, string eftFileId, string eftFileName, string createdBy, string confirmBy, string paymentStatus,string frmdate, string todate)
    {
        ObjCashLessEPayDAL = new OPMemberClaimEPaymentDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjCashLessEPayDAL.CashLessSearch_EFT(entitytype, entitycode, userId, eftFileId, eftFileName, createdBy, confirmBy, paymentStatus, frmdate, todate);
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
}
