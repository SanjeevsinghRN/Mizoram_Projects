using System;
using System.Data;

/// <summary>
/// Summary description for EPaymentBAL
/// </summary>
public class EPaymentBAL
{
    #region PRIVATE FIELDS
    EPaymentDAL ObjEPAyDAL = null;
    #endregion

    #region CONSTRUCTOR
    public EPaymentBAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PUBLIC METHODS
    #region CASHLESSEPAYMENT
    public DataTable FillEFTFiles(string searchquery, string query_main, string searchstr, string entitycode, string UserZoneGroupAffEnable, string userid)
    {
        DataTable dt = null;
        ObjEPAyDAL = new EPaymentDAL();
        try
        {
            dt = new DataTable();
            dt = ObjEPAyDAL.FillEFTFiles(searchquery, query_main, searchstr, entitycode, UserZoneGroupAffEnable, userid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (ObjEPAyDAL != null)
            {
                ObjEPAyDAL = null;
            }
        }
        return dt;
    }

    //public bool CheckSTTDSCalc(string entitycode)
    //{
    //    bool flag = false;
    //    ObjEPAyDAL = new EPaymentDAL();
    //    try
    //    {
    //        flag = ObjEPAyDAL.CheckSTTDSCalc(entitycode);
    //    }
    //    catch (Exception ex)
    //    {
    //        throw ex;
    //    }
    //    finally
    //    {
    //        if (ObjEPAyDAL != null)
    //        {
    //            ObjEPAyDAL = null;
    //        }
    //    }
    //    return flag;
    //}

    public bool CheckSTTDSCalc(string entitycode, string feetype, string feevalue, double feevalue1, string STEnable)
    {
        bool flag = false;
        ObjEPAyDAL = new EPaymentDAL();
        try
        {
            flag = ObjEPAyDAL.CheckSTTDSCalc(entitycode, feetype, feevalue, feevalue1, STEnable);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return flag;
    }

    public bool CheckSTTDSCalcClaimsHeadEnableRefno(string entitycode, string feetype, string feevalue, double feevalue1, string STEnable, string Refno, string userid)
    {
        bool flag = false;
        ObjEPAyDAL = new EPaymentDAL();
        try
        {
            flag = ObjEPAyDAL.CheckSTTDSCalcClaimsHeadEnableRefno(entitycode, feetype, feevalue, feevalue1, STEnable, Refno, userid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return flag;
    }

    public void ClaimTDSCalculation(string entitycode, string feetype, string feevalue, double feevalue1, string STEnable, string userid,string fromDate, string toDate)
    {
        ObjEPAyDAL = new EPaymentDAL();
        try
        {
            ObjEPAyDAL.ClaimTDSCalculation(entitycode, feetype, feevalue, feevalue1, STEnable, userid,fromDate, toDate);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (ObjEPAyDAL != null)
            {
                ObjEPAyDAL = null;
            }
        }
    }

    public void ClaimResettlementTDSCalculation(string entitycode, string feetype, string feevalue, double feevalue1, string STEnable, string userid)
    {
        ObjEPAyDAL = new EPaymentDAL();
        try
        {
            ObjEPAyDAL.ResettleCheckSTTDSCalcClaimsHeadEnable(entitycode, feetype, feevalue, feevalue1, STEnable, userid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (ObjEPAyDAL != null)
            {
                ObjEPAyDAL = null;
            }
        }
    }

    public void CancelClaimPayment(string entitycode, string UserId, string Eftfileid, string confrem)
    {
        ObjEPAyDAL = new EPaymentDAL();
        try
        {
            ObjEPAyDAL.CancelClaimPayment(entitycode, UserId, Eftfileid, confrem);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (ObjEPAyDAL != null)
            {
                ObjEPAyDAL = null;
            }
        }
    }

    public void ConfirmClaimPayment(string entitycode, string UserId, string Eftfileid, string EFTRefId, string confrem)
    {
        ObjEPAyDAL = new EPaymentDAL();
        try
        {
            ObjEPAyDAL.ConfirmClaimPayment(entitycode, UserId, Eftfileid, EFTRefId, confrem);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (ObjEPAyDAL != null)
            {
                ObjEPAyDAL = null;
            }
        }
    }

    public string GetSequenceNo()
    {
        ObjEPAyDAL = new EPaymentDAL();
        string GetSequNo = "";
        try
        {
            GetSequNo = ObjEPAyDAL.GetSequenceNo();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (ObjEPAyDAL != null)
            {
                ObjEPAyDAL = null;
            }
        }
        return GetSequNo;
    }

    public DataTable EFTFileDataHistory(string eftfileid)
    {
        DataTable dt = null;
        ObjEPAyDAL = new EPaymentDAL();
        try
        {
            dt = new DataTable();
            dt = ObjEPAyDAL.EFTFileDataHistory(eftfileid);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            ObjEPAyDAL = null;
        }
        return dt;
    }

    public DataTable REsetEFTFileDataHistory(string eftfileid)
    {
        DataTable dt = null;
        ObjEPAyDAL = new EPaymentDAL();
        try
        {
            dt = new DataTable();
            dt = ObjEPAyDAL.REsetEFTFileDataHistory(eftfileid);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            ObjEPAyDAL = null;
        }
        return dt;
    }

 public void CreateEftPayment_KMB(PayerEFTFileBO ObjEFTFileBo, DataTable dt, string ipAddress, string entryType, string reqType, DataTable dtBank)
    {
        ObjEPAyDAL = new EPaymentDAL();
        try
        {
            ObjEPAyDAL.CreateEftPayment_KMB(ObjEFTFileBo, dt, ipAddress, entryType, reqType, dtBank);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (ObjEPAyDAL != null)
            {
                ObjEPAyDAL = null;
            }
        }
    }

    public int RefnoCount(string Refno)
    {
        int hid = 0;
        try
        {
            ObjEPAyDAL = new EPaymentDAL();
            hid = ObjEPAyDAL.RefnoCount(Refno);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return hid;
    }

    public void CreateEftPayment(PayerEFTFileBO ObjEFTFileBo, DataTable dt, string ipAddress,  string entryType, string reqType, DataTable dtBank)
    {
        ObjEPAyDAL = new EPaymentDAL();
        try
        {
            ObjEPAyDAL.CreateEftPayment(ObjEFTFileBo, dt, ipAddress, entryType, reqType, dtBank);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (ObjEPAyDAL != null)
            {
                ObjEPAyDAL = null;
            }
        }
    }

    public bool CheckSTTDSCalcClaimsHeadEnable(string entitycode, string feetype, string feevalue, double feevalue1, string STEnable)
    {
        bool flag = false;
        ObjEPAyDAL = new EPaymentDAL();
        try
        {
            flag = ObjEPAyDAL.CheckSTTDSCalcClaimsHeadEnable(entitycode, feetype, feevalue, feevalue1, STEnable);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return flag;
    }
    #endregion

    #region AdvancePayment
    public void CreateEFTAdvancePayment(PayerEFTFileBO ObjEFTFileBo, DataTable dt)
    {
        ObjEPAyDAL = new EPaymentDAL();
        try
        {
            ObjEPAyDAL.CreateEFTAdvancePayment(ObjEFTFileBo, dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (ObjEPAyDAL != null)
            {
                ObjEPAyDAL = null;
            }
        }
    }

    public void CancelAdvanceClaimPayment(string entitycode, string UserId, string Eftfileid, string confrem)
    {
        ObjEPAyDAL = new EPaymentDAL();
        try
        {
            ObjEPAyDAL.CancelAdvanceClaimPayment(entitycode, UserId, Eftfileid, confrem);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (ObjEPAyDAL != null)
            {
                ObjEPAyDAL = null;
            }
        }
    }

    public void ConfirmAdvanceClaimPayment(PayerEFTFileBO ObjEFTFileBo)
    {
        ObjEPAyDAL = new EPaymentDAL();
        try
        {
            ObjEPAyDAL.ConfirmAdvanceClaimPayment(ObjEFTFileBo);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (ObjEPAyDAL != null)
            {
                ObjEPAyDAL = null;
            }
        }
    }

    public DataTable FillAgvancePaymentHistryData(string type, string refno)
    {
        DataTable dt = null;
        ObjEPAyDAL = new EPaymentDAL();
        try
        {
            dt = new DataTable();
            dt = ObjEPAyDAL.FillAgvancePaymentHistryData(type, refno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjEPAyDAL = null;
        }
        return dt;
    }
    #endregion

    #region PAYMENT FAILURE
    public DataTable FillPaymentData(string entitycode, string condquery, int ProvoiderIndex, string Provoider, string UserZoneGroupAffEnable, string UserId)
    {
        DataTable dt = null;
        ObjEPAyDAL = new EPaymentDAL();
        try
        {
            dt = new DataTable();
            dt = ObjEPAyDAL.FillPaymentData(entitycode, condquery, ProvoiderIndex, Provoider, UserZoneGroupAffEnable, UserId);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            ObjEPAyDAL = null;
        }
        return dt;
    }

    public DataTable FillSearchDetails(string entitycode, string condquery, string searchquery, string searchstr, int ProvoiderIndex, string Provoider, string UserZoneGroupAffEnable, string UserId)
    {
        DataTable dt = null;
        ObjEPAyDAL = new EPaymentDAL();
        try
        {
            dt = new DataTable();
            dt = ObjEPAyDAL.FillSearchDetails(entitycode, condquery, searchquery, searchstr, ProvoiderIndex, Provoider, UserZoneGroupAffEnable, UserId);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            ObjEPAyDAL = null;
        }
        return dt;
    }

    public DataTable LoadPayerFailureData(string refno)
    {
        DataTable dt = null;
        ObjEPAyDAL = new EPaymentDAL();
        try
        {
            dt = new DataTable();
            dt = ObjEPAyDAL.LoadPayerFailureData(refno);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            ObjEPAyDAL = null;
        }
        return dt;
    }

    public void UpdateEFTDetails(string EFT, string CanceledBy, string Remarks, string refno)
    {
        ObjEPAyDAL = new EPaymentDAL();
        try
        {
            ObjEPAyDAL.UpdateEFTDetails(EFT, CanceledBy, Remarks, refno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjEPAyDAL = null;
        }
    }

    public DataTable EFTMultipleCount(string refno)
    {
        DataTable dt = null;
        ObjEPAyDAL = new EPaymentDAL();
        try
        {
            dt = new DataTable();
            dt = ObjEPAyDAL.EFTMultipleCount(refno);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            ObjEPAyDAL = null;
        }
        return dt;
    }

    public DataTable EFTDataCount(string refno)
    {
        DataTable dt = null;
        ObjEPAyDAL = new EPaymentDAL();
        try
        {
            dt = new DataTable();
            dt = ObjEPAyDAL.EFTDataCount(refno);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            ObjEPAyDAL = null;
        }
        return dt;
    }

    public DataTable EFTAdvanceCount(string refno)
    {
        DataTable dt = null;
        ObjEPAyDAL = new EPaymentDAL();
        try
        {
            dt = new DataTable();
            dt = ObjEPAyDAL.EFTAdvanceCount(refno);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            ObjEPAyDAL = null;
        }
        return dt;
    }

    public void UpdateNETDetails(string NET, string refno, string eftstatus)
    {
        ObjEPAyDAL = new EPaymentDAL();
        try
        {
            ObjEPAyDAL.UpdateNETDetails(NET, refno, eftstatus);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjEPAyDAL = null;
        }
    }

    public void UpdateEFTdataCount(string EFTid, string eftstatus, string refno)
    {
        ObjEPAyDAL = new EPaymentDAL();
        try
        {
            ObjEPAyDAL.UpdateEFTdataCount(EFTid, eftstatus, refno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjEPAyDAL = null;
        }
    }

    public void UpdateAdvanceDetails(string ADV, string EFTid, string eftstatus, string refno)
    {
        ObjEPAyDAL = new EPaymentDAL();
        try
        {
            ObjEPAyDAL.UpdateAdvanceDetails(ADV, EFTid, eftstatus, refno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjEPAyDAL = null;
        }
    }

    public void UpdateConfirmEFTDetails(string EFT, EPaymentFailureBO FailureBO, string FnStatus, string Hospcode)
    {
        ObjEPAyDAL = new EPaymentDAL();
        try
        {
            ObjEPAyDAL.UpdateConfirmEFTDetails(EFT, FailureBO, FnStatus, Hospcode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjEPAyDAL = null;
        }
    }

    public void UpdateConfirmNETDetails(string NET, string refno, string eftstatus)
    {
        ObjEPAyDAL = new EPaymentDAL();
        try
        {
            ObjEPAyDAL.UpdateConfirmNETDetails(NET, refno, eftstatus);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjEPAyDAL = null;
        }
    }

    public void UpdateConfirmLastPaymentDetails(string ADV, string eftstatus, string refno)
    {
        ObjEPAyDAL = new EPaymentDAL();
        try
        {
            ObjEPAyDAL.UpdateConfirmLastPaymentDetails(ADV, eftstatus, refno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjEPAyDAL = null;
        }
    }


    #endregion

    #region REFUND
    public DataTable FillRefundData(string entitycode, string condquery, string searchquery, int ProvoiderIndex, string Provoider)
    {
        DataTable dt = null;
        ObjEPAyDAL = new EPaymentDAL();
        try
        {
            dt = new DataTable();
            dt = ObjEPAyDAL.FillRefundData(entitycode, condquery, searchquery, ProvoiderIndex, Provoider);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            ObjEPAyDAL = null;
        }
        return dt;
    }

    public DataTable FillRefundSearchDetails(string entitycode, string condquery, string searchquery, string searchstr, int ProvoiderIndex, string Provoider)
    {
        DataTable dt = null;
        ObjEPAyDAL = new EPaymentDAL();
        try
        {
            dt = new DataTable();
            dt = ObjEPAyDAL.FillRefundSearchDetails(entitycode, condquery, searchquery, searchstr, ProvoiderIndex, Provoider);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            ObjEPAyDAL = null;
        }
        return dt;
    }

    public DataTable LoadPayerRefundData(string refno)
    {
        DataTable dt = null;
        ObjEPAyDAL = new EPaymentDAL();
        try
        {
            dt = new DataTable();
            dt = ObjEPAyDAL.LoadPayerRefundData(refno);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            ObjEPAyDAL = null;
        }
        return dt;
    }

    public void BtnCancelYes(string Hid, string userid, string Remarks, string status, string refno)
    {
        ObjEPAyDAL = new EPaymentDAL();
        try
        {
            ObjEPAyDAL.BtnCancelYes(Hid, userid, Remarks, status, refno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjEPAyDAL = null;
        }
    }

    public void ConfirmRefundReq(string Hid, EPaymentRefundBO RefundBO)
    {
        ObjEPAyDAL = new EPaymentDAL();
        try
        {
            ObjEPAyDAL.ConfirmRefundReq(Hid, RefundBO);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjEPAyDAL = null;
        }
    }

    public void InsertConfirmRefundReq(EPaymentRefundBO RefundBO)
    {
        ObjEPAyDAL = new EPaymentDAL();
        try
        {
            ObjEPAyDAL.InsertConfirmRefundReq(RefundBO);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjEPAyDAL = null;
        }
    }

    public void UpdatefundDetails(EPaymentRefundBO RefundBO)
    {
        ObjEPAyDAL = new EPaymentDAL();
        try
        {
            ObjEPAyDAL.UpdatefundDetails(RefundBO);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjEPAyDAL = null;
        }
    }

    public void UpdateEFTMultipleDetails(double netpayble, string paymentstatus, string refno)
    {
        ObjEPAyDAL = new EPaymentDAL();
        try
        {
            ObjEPAyDAL.UpdateEFTMultipleDetails(netpayble, paymentstatus, refno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjEPAyDAL = null;
        }
    }

    public void UpdateEFTDataDetails(double netpayble, string paymentstatus, string refno)
    {
        ObjEPAyDAL = new EPaymentDAL();
        try
        {
            ObjEPAyDAL.UpdateEFTDataDetails(netpayble, paymentstatus, refno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjEPAyDAL = null;
        }
    }

    public void UpdateEFTadvance(double netpayble, string paymentstatus, string refno)
    {
        ObjEPAyDAL = new EPaymentDAL();
        try
        {
            ObjEPAyDAL.UpdateEFTadvance(netpayble, paymentstatus, refno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjEPAyDAL = null;
        }
    }

    public void UpdatefundDetails1(EPaymentRefundBO RefundBO)
    {
        ObjEPAyDAL = new EPaymentDAL();
        try
        {
            ObjEPAyDAL.UpdatefundDetails1(RefundBO);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjEPAyDAL = null;
        }
    }

    public void UpdatefundDetails2(EPaymentRefundBO RefundBO)
    {
        ObjEPAyDAL = new EPaymentDAL();
        try
        {
            ObjEPAyDAL.UpdatefundDetails2(RefundBO);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjEPAyDAL = null;
        }
    }

    public void UpdatefundDetails3(EPaymentRefundBO RefundBO)
    {
        ObjEPAyDAL = new EPaymentDAL();
        try
        {
            ObjEPAyDAL.UpdatefundDetails3(RefundBO);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjEPAyDAL = null;
        }
    }

    public void UpdatefundDetails4(EPaymentRefundBO RefundBO)
    {
        ObjEPAyDAL = new EPaymentDAL();
        try
        {
            ObjEPAyDAL.UpdatefundDetails4(RefundBO);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjEPAyDAL = null;
        }
    }

    public DataTable FillRefundHistory(string refno)
    {
        DataTable dt = null;
        ObjEPAyDAL = new EPaymentDAL();
        try
        {
            dt = new DataTable();
            dt = ObjEPAyDAL.FillRefundHistory(refno);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            ObjEPAyDAL = null;
        }
        return dt;
    }
    #endregion

    #region MUTIPLE
    public void CreateEFTMultiplePayment(PayerEFTFileBO ObjEFTFileBo, DataTable dt)
    {
        ObjEPAyDAL = new EPaymentDAL();
        try
        {
            ObjEPAyDAL.CreateEFTMultiplePayment(ObjEFTFileBo, dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (ObjEPAyDAL != null)
            {
                ObjEPAyDAL = null;
            }

        }
    }

    public void cancelEFTMultiple(string Eftfileid, string entitycode, string userid, string confrem)
    {
        ObjEPAyDAL = new EPaymentDAL();
        try
        {
            ObjEPAyDAL.cancelEFTMultiple(Eftfileid, entitycode, userid, confrem);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjEPAyDAL = null;
        }
    }

    public DataTable EFTMultiple(string Entitycode, string refnos)
    {
        DataTable dt = null;
        ObjEPAyDAL = new EPaymentDAL();
        try
        {
            dt = new DataTable();
            dt = ObjEPAyDAL.EFTMultiple(Entitycode, refnos);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            ObjEPAyDAL = null;
        }
        return dt;
    }

    public void ConfirmationYes(string Eftfileid, string EFTrefField, string entitycode, string userid, string ConfirmTime, string confrem)
    {
        ObjEPAyDAL = new EPaymentDAL();
        try
        {
            ObjEPAyDAL.ConfirmationYes(Eftfileid, EFTrefField, entitycode, userid, ConfirmTime, confrem);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjEPAyDAL = null;
        }
    }

    public DataTable EFTMultipleHisoryData(string status, string refno)
    {
        DataTable dt = null;
        ObjEPAyDAL = new EPaymentDAL();
        try
        {
            dt = new DataTable();
            dt = ObjEPAyDAL.EFTMultipleHisoryData(status, refno);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            ObjEPAyDAL = null;
        }
        return dt;
    }

    #endregion

    #region Individual Payment Confirmation
    public DataTable IndividualEFTFileDataHistory(string eftfileid, string PAGETYPE)
    {
        DataTable dt = null;
        ObjEPAyDAL = new EPaymentDAL();
        try
        {
            dt = new DataTable();
            dt = ObjEPAyDAL.IndividualEFTFileDataHistory(eftfileid, PAGETYPE);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            ObjEPAyDAL = null;
        }
        return dt;
    }


    public void IndConfirmClaimPayment(string refid, string eftid, string UserId, string TrnDate, string EFTRefId, string confrem, string entitycode)
    {
        ObjEPAyDAL = new EPaymentDAL();
        try
        {
            ObjEPAyDAL.IndConfirmClaimPayment(refid, eftid, UserId, TrnDate, EFTRefId, confrem, entitycode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (ObjEPAyDAL != null)
            {
                ObjEPAyDAL = null;
            }
        }
    }

    public void IndCancelClaimPayment(string RefFileid, string UserId, string confrem)
    {
        ObjEPAyDAL = new EPaymentDAL();
        try
        {
            ObjEPAyDAL.IndCancelClaimPayment(RefFileid, UserId, confrem);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (ObjEPAyDAL != null)
            {
                ObjEPAyDAL = null;
            }
        }
    }
    #endregion

    #region Epayment Bulk Update
    public string GetEFTFILEID(string REFNO)
    {
        string EFTFIELID = "";
        ObjEPAyDAL = new EPaymentDAL();
        try
        {
            EFTFIELID = ObjEPAyDAL.GetEFTFILEID(REFNO);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            ObjEPAyDAL = null;
        }
        return EFTFIELID;
    }

    public DataTable GetAllRecord(string refno)
    {
        ObjEPAyDAL = new EPaymentDAL();
        DataTable dt = null;
        try
        {
            dt = ObjEPAyDAL.GetAllRecord(refno);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            if (ObjEPAyDAL != null)
            {
                ObjEPAyDAL = null;
            }
        }
        return dt;
    }
    #endregion
    public bool ResettleCheckSTTDSCalcClaimsHeadEnable(string entitycode, string feetype, string feevalue, double feevalue1, string STEnable, string userid)
    {
        bool flag = false;
        ObjEPAyDAL = new EPaymentDAL();
        try
        {
            flag = ObjEPAyDAL.ResettleCheckSTTDSCalcClaimsHeadEnable(entitycode, feetype, feevalue, feevalue1, STEnable, userid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return flag;
    }

    public bool ResettleCheckSTTDSCalcClaimsHeadEnableRefNo(string entitycode, string feetype, string feevalue, double feevalue1, string STEnable, string refNo, string userid)
    {
        bool flag = false;
        ObjEPAyDAL = new EPaymentDAL();
        try
        {
            flag = ObjEPAyDAL.ResettleCheckSTTDSCalcClaimsHeadEnableRefNo(entitycode, feetype, feevalue, feevalue1, STEnable, refNo, userid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return flag;
    }

    public bool isEFTIdGenerated(string refno)
    {
        bool isExist = false;
        try
        {
            ObjEPAyDAL = new EPaymentDAL();
            isExist = ObjEPAyDAL.isEFTIdGenerated(refno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return isExist;
    }

    public void TdsExemptionCalculation(string refno, string entitycode, string paymentstatus)
    {
        try
        {
            ObjEPAyDAL = new EPaymentDAL();
            ObjEPAyDAL.TdsExemptionCalculation(refno, entitycode, paymentstatus);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    public void ResettleTdsExemptionCalculation(string refno, string entitycode, string paymentstatus)
    {
        try
        {
            ObjEPAyDAL = new EPaymentDAL();
            ObjEPAyDAL.ResettleTdsExemptionCalculation(refno, entitycode, paymentstatus);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }
    #endregion

    #region Tax Payments
    public DataTable FillEFTFilesTax(string searchquery, string query_main, string searchstr, string entitycode, string UserZoneGroupAffEnable, string userid)
    {
        DataTable dt = null;
        ObjEPAyDAL = new EPaymentDAL();
        try
        {
            dt = new DataTable();
            dt = ObjEPAyDAL.FillEFTFilesTax(searchquery, query_main, searchstr, entitycode, UserZoneGroupAffEnable, userid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (ObjEPAyDAL != null)
            {
                ObjEPAyDAL = null;
            }
        }
        return dt;
    }

    public void InsertTaxPayeeDataClaimsHeadEnable(string entitycode)
    {
        ObjEPAyDAL = new EPaymentDAL();
        try
        {
            ObjEPAyDAL.InsertTaxPayeeDataClaimsHeadEnable(entitycode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (ObjEPAyDAL != null)
            {
                ObjEPAyDAL = null;
            }
        }
    }
    #endregion

    #region Other Payments
 public void CreateEftOtherPayment_KMB(PayerEFTFileBO ObjEFTFileBo, DataTable dt)
    {
        ObjEPAyDAL = new EPaymentDAL();
        try
        {
            ObjEPAyDAL.CreateEftOtherPayment_KMB(ObjEFTFileBo, dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (ObjEPAyDAL != null)
            {
                ObjEPAyDAL = null;
            }
        }
    }

    public void CreateEftOtherPayment(PayerEFTFileBO ObjEFTFileBo, DataTable dt)
    {
        ObjEPAyDAL = new EPaymentDAL();
        try
        {
            ObjEPAyDAL.CreateEftOtherPayment(ObjEFTFileBo, dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (ObjEPAyDAL != null)
            {
                ObjEPAyDAL = null;
            }
        }
    }

    public DataTable OtherPaymentIndividualEFTFileDataHistory(string eftfileid, string PAGETYPE)
    {
        DataTable dt = null;
        ObjEPAyDAL = new EPaymentDAL();
        try
        {
            dt = new DataTable();
            dt = ObjEPAyDAL.OtherPaymentIndividualEFTFileDataHistory(eftfileid, PAGETYPE);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            ObjEPAyDAL = null;
        }
        return dt;
    }

    public void IndConfirmClaimOtherPayment(string refno, string eftid, string UserId, string TrnDate, string EFTRefId, string confrem, string entitycode)
    {
        ObjEPAyDAL = new EPaymentDAL();
        try
        {
            ObjEPAyDAL.IndConfirmClaimOtherPayment(refno, eftid, UserId, TrnDate, EFTRefId, confrem, entitycode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (ObjEPAyDAL != null)
            {
                ObjEPAyDAL = null;
            }
        }
    }

    public void OtherPaymentIndCancelClaimPayment(string RefFileid, string UserId, string confrem)
    {
        ObjEPAyDAL = new EPaymentDAL();
        try
        {
            ObjEPAyDAL.OtherPaymentIndCancelClaimPayment(RefFileid, UserId, confrem);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (ObjEPAyDAL != null)
            {
                ObjEPAyDAL = null;
            }
        }
    }

    public DataTable FillOtherPaymentFailureData(string entitycode, string condquery, int ProvoiderIndex, string Provoider, string UserZoneGroupAffEnable, string UserId)
    {
        DataTable dt = null;
        ObjEPAyDAL = new EPaymentDAL();
        try
        {
            dt = new DataTable();
            dt = ObjEPAyDAL.FillOtherPaymentFailureData(entitycode, condquery, ProvoiderIndex, Provoider, UserZoneGroupAffEnable, UserId);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            ObjEPAyDAL = null;
        }
        return dt;
    }

    public DataTable FillSearchOtherPaymentDetails(string entitycode, string condquery, string searchquery, string searchstr, int ProvoiderIndex, string Provoider, string UserZoneGroupAffEnable, string UserId)
    {
        DataTable dt = null;
        ObjEPAyDAL = new EPaymentDAL();
        try
        {
            dt = new DataTable();
            dt = ObjEPAyDAL.FillSearchOtherPaymentDetails(entitycode, condquery, searchquery, searchstr, ProvoiderIndex, Provoider, UserZoneGroupAffEnable, UserId);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            ObjEPAyDAL = null;
        }
        return dt;
    }

    public DataTable LoadOtherPaymentFailureData(string refno)
    {
        DataTable dt = null;
        ObjEPAyDAL = new EPaymentDAL();
        try
        {
            dt = new DataTable();
            dt = ObjEPAyDAL.LoadOtherPaymentFailureData(refno);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            ObjEPAyDAL = null;
        }
        return dt;
    }

    public void UpdateOtherPaymentEFTDetails(string EFT, string CanceledBy, string Remarks, string refno)
    {
        ObjEPAyDAL = new EPaymentDAL();
        try
        {
            ObjEPAyDAL.UpdateOtherPaymentEFTDetails(EFT, CanceledBy, Remarks, refno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjEPAyDAL = null;
        }
    }

    public void UpdateOtherPaymentConfirmEFTDetails(string EFT, EPaymentFailureBO FailureBO, string FnStatus, string Hospcode)
    {
        ObjEPAyDAL = new EPaymentDAL();
        try
        {
            ObjEPAyDAL.UpdateOtherPaymentConfirmEFTDetails(EFT, FailureBO, FnStatus, Hospcode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjEPAyDAL = null;
        }
    }

    public DataTable OtherPaymentEFTDataCount(string refno)
    {
        DataTable dt = null;
        ObjEPAyDAL = new EPaymentDAL();
        try
        {
            dt = new DataTable();
            dt = ObjEPAyDAL.OtherPaymentEFTDataCount(refno);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            ObjEPAyDAL = null;
        }
        return dt;
    }

    public void UpdateOtherPaymentEFTdataCount(string EFTid, string eftstatus, string refno)
    {
        ObjEPAyDAL = new EPaymentDAL();
        try
        {
            ObjEPAyDAL.UpdateOtherPaymentEFTdataCount(EFTid, eftstatus, refno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjEPAyDAL = null;
        }
    }

    public DataTable OtherPaymentEFTFileData(string eftfileid)
    {
        DataTable dt = null;
        ObjEPAyDAL = new EPaymentDAL();
        try
        {
            dt = new DataTable();
            dt = ObjEPAyDAL.OtherPaymentEFTFileData(eftfileid);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            ObjEPAyDAL = null;
        }
        return dt;
    }

    public string GetOtherPaymentEFTFILEID(string REFNO)
    {
        string EFTFIELID = "";
        ObjEPAyDAL = new EPaymentDAL();
        try
        {
            EFTFIELID = ObjEPAyDAL.GetOtherPaymentEFTFILEID(REFNO);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            ObjEPAyDAL = null;
        }
        return EFTFIELID;
    }

    public DataTable GetAllOtherPaymentRecord(string refno)
    {
        ObjEPAyDAL = new EPaymentDAL();
        DataTable dt = null;
        try
        {
            dt = ObjEPAyDAL.GetAllOtherPaymentRecord(refno);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            if (ObjEPAyDAL != null)
            {
                ObjEPAyDAL = null;
            }
        }
        return dt;
    }

    public void OtherPaymentConfirmClaimPayment(string entitycode, string UserId, string Eftfileid, string EFTRefId, string confrem)
    {
        ObjEPAyDAL = new EPaymentDAL();
        try
        {
            ObjEPAyDAL.OtherPaymentConfirmClaimPayment(entitycode, UserId, Eftfileid, EFTRefId, confrem);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            if (ObjEPAyDAL != null)
            {
                ObjEPAyDAL = null;
            }
        }
    }

    public void CancelClaimOtherPayment(string entitycode, string UserId, string Eftfileid, string confrem)
    {
        ObjEPAyDAL = new EPaymentDAL();
        try
        {
            ObjEPAyDAL.CancelClaimOtherPayment(entitycode, UserId, Eftfileid, confrem);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            if (ObjEPAyDAL != null)
            {
                ObjEPAyDAL = null;
            }
        }
    }
    #endregion

    public DataTable CashlessEftFailureInbox(string entitycode, string userId, string tpaZone, string hospCode)
    {
        DataTable dt = null;
        ObjEPAyDAL = new EPaymentDAL();
        try
        {
            dt = new DataTable();
            dt = ObjEPAyDAL.CashlessEftFailureInbox(entitycode, userId, tpaZone, hospCode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable CashlessEftFailureSearch(string entitytype, string entitycode, string userId, string refno, string name, string urnNo, string eftFileId, string eftFileName, string createdBy, string confirmBy, string tpaZone, string hospCode, string paymentStatus, string failureStatus)
    {
        DataTable dt = null;
        ObjEPAyDAL = new EPaymentDAL();
        try
        {
            dt = new DataTable();
            dt = ObjEPAyDAL.CashlessEftFailureSearch(entitytype, entitycode, userId, refno, name, urnNo, eftFileId, eftFileName, createdBy, confirmBy, tpaZone, hospCode, paymentStatus, failureStatus);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable get_NetPayableBlank(string module, string entitycode, string refnoPrefix, string refno, string userrole, string userid)
    {
        DataTable dt = new DataTable();
        ObjEPAyDAL = new EPaymentDAL();
        try
        {
            dt = ObjEPAyDAL.get_NetPayableBlank(module, entitycode, refnoPrefix, refno, userrole, userid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjEPAyDAL = null;
        }
        return dt;
    }

    public DataTable get_DeductionBlank(string module, string entitycode, string refnoPrefix, string refno, string eftFileId, string userrole, string userid)
    {
        DataTable dt = new DataTable();
        ObjEPAyDAL = new EPaymentDAL();
        try
        {
            dt = ObjEPAyDAL.get_DeductionBlank(module, entitycode, refnoPrefix, refno, eftFileId, userrole, userid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjEPAyDAL = null;
        }
        return dt;
    }

    public bool save_DeductionBlank(string module, string entitycode, string refno, string eftFileId)
    {
        bool flag = false;
        ObjEPAyDAL = new EPaymentDAL();
        try
        {
            flag = ObjEPAyDAL.save_DeductionBlank(module, entitycode, refno, eftFileId);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjEPAyDAL = null;
        }
        return flag;
    }

    public bool save_DeductionBlankByEftFileId(string module, string entitycode, string eftFileId)
    {
        bool flag = false;
        ObjEPAyDAL = new EPaymentDAL();
        try
        {
            flag = ObjEPAyDAL.save_DeductionBlankByEftFileId(module, entitycode, eftFileId);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjEPAyDAL = null;
        }
        return flag;
    }

    public bool save_NetPayableBlank(string module, string entitycode,String refnoPrefix)
    {
        bool flag = false;
        ObjEPAyDAL = new EPaymentDAL();
        try
        {
            flag = ObjEPAyDAL.save_NetPayableBlank(module, entitycode, refnoPrefix);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjEPAyDAL = null;
        }
        return flag;
    }
}
