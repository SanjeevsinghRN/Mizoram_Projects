using System;
using System.Data;

/// <summary>
/// Summary description for MemberClaimEPaymentBAL
/// </summary>
public class MemberClaimEPaymentBAL
{
    #region PRIVATE FIELDS
    MemberClaimEPaymentDAL ObjCashLessEPayDAL = null;

    #endregion

    #region CONSTRUCTOR
    public MemberClaimEPaymentBAL()
    {

        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PUBLIC METHODS

    #region CASHLESS

    public DataTable CashLessSearch(string entitytype, string entitycode, string userId, string refno, string name, string urnNo, string eftFileId, string eftFileName, string createdBy, string confirmBy, string tpaZone, string hospCode, string paymentStatus, string frmdate, string todate)
    {
        ObjCashLessEPayDAL = new MemberClaimEPaymentDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjCashLessEPayDAL.CashLessSearch(entitytype, entitycode, userId, refno, name, urnNo, eftFileId, eftFileName, createdBy, confirmBy, tpaZone, hospCode, paymentStatus, frmdate, todate);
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

    public DataTable CashLessSearch_EFT(string entitytype, string entitycode, string userId, string eftFileId, string eftFileName, string createdBy, string confirmBy, string paymentStatus, string frmdate, string todate)
    {
        ObjCashLessEPayDAL = new MemberClaimEPaymentDAL();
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

    public DataTable CashLessFillPaymentData(string searchquery, string condquery1, string entitycode, string entitytype, string Provider, string searchstr, bool isShowBtnEFT, string UserZoneGroupAffEnable, string UserId, bool isClaimsHeadEnable, string Zone)
    {
        ObjCashLessEPayDAL = new MemberClaimEPaymentDAL();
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
        ObjCashLessEPayDAL = new MemberClaimEPaymentDAL();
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
    public DataTable FillMemberBankAccountInfo(string entitycode, DataTable dtrefnos, string eftFileId)
    {
        DataTable EftdDt = null;
        ObjCashLessEPayDAL = new MemberClaimEPaymentDAL();
        try
        {
            EftdDt = ObjCashLessEPayDAL.FillMemberBankAccountInfo(entitycode, dtrefnos, eftFileId);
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

    public DataTable ResetFillMemberBankAccountInfo(string entitycode, string refnos)
    {
        DataTable EftdDt = null;
        ObjCashLessEPayDAL = new MemberClaimEPaymentDAL();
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

    public DataTable ResettleCashLessFillPaymentData(string searchquery, string condquery1, string entitycode, string entitytype, string Provider, string searchstr, bool isShowBtnEFT, string UserZoneGroupAffEnable, string UserId, bool isClaimsHeadEnable, string Zone)
    {
        ObjCashLessEPayDAL = new MemberClaimEPaymentDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjCashLessEPayDAL.ResettleCashLessFillPaymentData(searchquery, condquery1, entitycode, entitytype, Provider, searchstr, isShowBtnEFT, UserZoneGroupAffEnable, UserId, isClaimsHeadEnable, Zone);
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

    #region ADVANCE
    public DataTable FillAdvanceBankAccountInfo(string entitycode, string refnos)
    {
        DataTable EftdDt = null;
        ObjCashLessEPayDAL = new MemberClaimEPaymentDAL();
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
        ObjCashLessEPayDAL = new MemberClaimEPaymentDAL();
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
    public DataTable FillMultiplePaymentData(string entitycode, string condquery, string searchquery, string searchstr, int ProvoiderIndex, string Provoider, string UserZoneGroupAffEnable, string UserId)
    {
        DataTable dt = null;
        ObjCashLessEPayDAL = new MemberClaimEPaymentDAL();
        try
        {
            dt = new DataTable();
            dt = ObjCashLessEPayDAL.FillMultiplePaymentData(entitycode, condquery, searchquery, searchstr, ProvoiderIndex, Provoider, UserZoneGroupAffEnable, UserId);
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

    public DataTable GenerateMIS(string entitycode, string entitytype, string provider, string TPAZone, string status, string district, string calender1, string calender2, string UserZoneGroupAffEnable, string userid, string reportType, string userrole)
    {
        DataTable dt = null;
        try
        {
            ObjCashLessEPayDAL = new MemberClaimEPaymentDAL();
            dt = new DataTable();
            dt = ObjCashLessEPayDAL.GenerateMIS(entitycode, entitytype, provider, TPAZone, status, district, calender1, calender2, UserZoneGroupAffEnable, userid, reportType, userrole);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable GenerateResettlementMIS(string entitytype, string entitycode, string userid, string TPAZone, string hospCode, string status, string district, string fromDate, string toDate)
    {
        DataTable dt = null;
        try
        {
            ObjCashLessEPayDAL = new MemberClaimEPaymentDAL();
            dt = new DataTable();
            dt = ObjCashLessEPayDAL.GenerateResettlementMIS(entitytype, entitycode, userid, TPAZone, hospCode, status, district, fromDate, toDate);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable ResetGenerateMIS(string entitycode, string entitytype, string provider, string TPAZone, string status, string district, string calender1, string calender2, string UserZoneGroupAffEnable, string userid)
    {
        DataTable dt = null;
        try
        {
            ObjCashLessEPayDAL = new MemberClaimEPaymentDAL();
            dt = new DataTable();
            dt = ObjCashLessEPayDAL.ResetGenerateMIS(entitycode, entitytype, provider, TPAZone, status, district, calender1, calender2, UserZoneGroupAffEnable, userid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable GenerateDeductionMIS(string entitycode, string entitytype, string provider, string TPAZone, string status, string district, string calender1, string calender2, string UserZoneGroupAffEnable, string userid)
    {
        DataTable dt = null;
        try
        {
            ObjCashLessEPayDAL = new MemberClaimEPaymentDAL();
            dt = new DataTable();
            dt = ObjCashLessEPayDAL.GenerateDeductionMIS(entitycode, entitytype, provider, TPAZone, status, district, calender1, calender2, UserZoneGroupAffEnable, userid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    #region Highend procedure mis
    public DataTable GenerateHighEndMIS(string entitycode, string entitytype, string provider, string TPAZone, string status, string district, string calender1, string calender2, string UserZoneGroupAffEnable, string userid)
    {
        DataTable dt = null;
        try
        {
            ObjCashLessEPayDAL = new MemberClaimEPaymentDAL();
            dt = new DataTable();
            dt = ObjCashLessEPayDAL.GenerateHighEndMIS(entitycode, entitytype, provider, TPAZone, status, district, calender1, calender2, UserZoneGroupAffEnable, userid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }
    #endregion
    #endregion

    #region TAX PAYMENT
    public DataTable FillTaxPayeePaymentData(string tpacode, string userid, string isZoneGroupAff)
    {
        DataTable dt = null;
        try
        {
            ObjCashLessEPayDAL = new MemberClaimEPaymentDAL();
            dt = ObjCashLessEPayDAL.FillTaxPayeePaymentData(tpacode, userid, isZoneGroupAff);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public DataTable FillMemberPayeeBankAccountInfo(string entitycode, string refnos)
    {
        DataTable dt = null;
        try
        {
            ObjCashLessEPayDAL = new MemberClaimEPaymentDAL();
            dt = ObjCashLessEPayDAL.FillMemberPayeeBankAccountInfo(entitycode, refnos);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    #endregion

    #region Other Payment
    public DataTable FillPayeeOtherPaymentData(string searchquery, string condquery1, string entitycode, string entitytype, string Provider, string searchstr, bool isShowBtnEFT, string UserZoneGroupAffEnable, string userid, bool isClaimsHeadEnable, string Zone,string type)
    {
        DataTable dt = null;
        try
        {
            ObjCashLessEPayDAL = new MemberClaimEPaymentDAL();
            dt = ObjCashLessEPayDAL.FillPayeeOtherPaymentData(searchquery, condquery1, entitycode, entitytype, Provider, searchstr, isShowBtnEFT, UserZoneGroupAffEnable, userid, isClaimsHeadEnable, Zone,type);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

 public DataTable FillOtherPaymentBankAccountInfo_KMB(string entitycode, string refnos, string userid)
    {
        DataTable dt = null;
        try
        {
            ObjCashLessEPayDAL = new MemberClaimEPaymentDAL();
            dt = ObjCashLessEPayDAL.FillOtherPaymentBankAccountInfo_KMB(entitycode, refnos, userid);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public DataTable FillOtherPaymentBankAccountInfo(string entitycode, string refnos, string userid)
    {
        DataTable dt = null;
        try
        {
            ObjCashLessEPayDAL = new MemberClaimEPaymentDAL();
            dt = ObjCashLessEPayDAL.FillOtherPaymentBankAccountInfo(entitycode, refnos,userid);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    //Added by Nithya on 5/12/2013
    public DataTable isExistsEftDeduction(DataTable dtRefNos)
    {
        DataTable dt = null;
        try
        {
            ObjCashLessEPayDAL = new MemberClaimEPaymentDAL();
            dt = ObjCashLessEPayDAL.isExistsEftDeduction(dtRefNos);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }


    public DataTable DeductionPaymentSearch(string entitytype, string entitycode, string userId, string refno, string name, string urnNo, string eftFileId, string eftFileName, string createdBy, string confirmBy, string tpaZone, string hospCode, string deductionType, string paymentStatus,string frmdate,string todate,string type)
    {
        ObjCashLessEPayDAL = new MemberClaimEPaymentDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjCashLessEPayDAL.DeductionPaymentSearch(entitytype, entitycode, userId, refno, name, urnNo, eftFileId, eftFileName, createdBy, confirmBy, tpaZone, hospCode, deductionType, paymentStatus, frmdate, todate, type);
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

    public DataTable DeductionPaymentSearch_EFT(string entitytype, string entitycode, string userId, string eftFileId, string eftFileName, string createdBy, string confirmBy)
    {
        ObjCashLessEPayDAL = new MemberClaimEPaymentDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjCashLessEPayDAL.DeductionPaymentSearch_EFT(entitytype, entitycode, userId, eftFileId, eftFileName, createdBy, confirmBy);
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
        ObjCashLessEPayDAL = new MemberClaimEPaymentDAL();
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

    public DataTable CashLessResettlementInbox(string entitycode, string userId, string tpaZone, string hospCode)
    {
        ObjCashLessEPayDAL = new MemberClaimEPaymentDAL();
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

    public DataTable CashLessResettlementSearch(string entitytype, string entitycode, string userId, string refno, string name, string urnNo, string eftFileId, string eftFileName, string createdBy, string confirmBy, string tpaZone, string hospCode, string paymentStatus)
    {
        ObjCashLessEPayDAL = new MemberClaimEPaymentDAL();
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

    public DataTable CashLessResettlementSearch_EFT(string entitytype, string entitycode, string userId, string eftFileId, string eftFileName, string createdBy, string confirmBy, string paymentStatus)
    {
        ObjCashLessEPayDAL = new MemberClaimEPaymentDAL();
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

    public DataTable GeneratePaymentMis(string reportType, string entityType, string entityCode, string hospCode, string city, string tpaZone, string status, string zoneGroupAffiliation, string userId, string userrole, string fromDate, string toDate)
    {
        ObjCashLessEPayDAL = new MemberClaimEPaymentDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjCashLessEPayDAL.GeneratePaymentMis(reportType, entityType, entityCode, hospCode, city, tpaZone, status, zoneGroupAffiliation, userId, userrole, fromDate, toDate);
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
}
