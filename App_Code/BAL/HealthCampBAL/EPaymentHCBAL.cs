using System;
using System.Data;

/// <summary>
/// Summary description for EPaymentHCBAL
/// </summary>
public class EPaymentHCBAL
{
    #region PRIVATE FIELDS
    EPaymentHCDAL ObjEPAyDAL = null;
    #endregion

    #region CONSTRUCTOR
    public EPaymentHCBAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PUBLIC METHODS
    #region CASHLESSEPAYMENT
    public DataTable FillEFTFiles(string searchquery, string query_main, string searchstr, string entitycode)
    {
        DataTable dt = null;
        ObjEPAyDAL = new EPaymentHCDAL();
        try
        {
            dt = new DataTable();
            dt = ObjEPAyDAL.FillEFTFiles(searchquery, query_main, searchstr, entitycode);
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
    //    ObjEPAyDAL = new EPaymentHCDAL();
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
        ObjEPAyDAL = new EPaymentHCDAL();
        try
        {
           flag=ObjEPAyDAL.CheckSTTDSCalc(entitycode, feetype, feevalue, feevalue1, STEnable);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return flag;
    }

    public void ClaimTDSCalculation(string entitycode, string feetype, string feevalue, double feevalue1, string STEnable)
    {
        ObjEPAyDAL = new EPaymentHCDAL();
        try
        {
            ObjEPAyDAL.ClaimTDSCalculation(entitycode,feetype,feevalue,feevalue1,STEnable);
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
        ObjEPAyDAL = new EPaymentHCDAL();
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
        ObjEPAyDAL = new EPaymentHCDAL();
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
        ObjEPAyDAL = new EPaymentHCDAL();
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
        ObjEPAyDAL = new EPaymentHCDAL();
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

    public void CreateEftPayment(PayerEFTFileBO ObjEFTFileBo, DataTable dt)
    {
        ObjEPAyDAL = new EPaymentHCDAL();
        try
        {
            ObjEPAyDAL.CreateEftPayment(ObjEFTFileBo, dt);  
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

    #region PAYMENT FAILURE
    public DataTable FillPaymentData(string entitycode, string condquery, int ProvoiderIndex, string Provoider)
    {
        DataTable dt = null;
        ObjEPAyDAL = new EPaymentHCDAL();
        try
        {
            dt = new DataTable();
            dt = ObjEPAyDAL.FillPaymentData(entitycode, condquery, ProvoiderIndex, Provoider);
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

    public DataTable FillSearchDetails(string entitycode, string condquery, string searchquery, string searchstr, int ProvoiderIndex, string Provoider)
    {
        DataTable dt = null;
        ObjEPAyDAL = new EPaymentHCDAL();
        try
        {
            dt = new DataTable();
            dt = ObjEPAyDAL.FillSearchDetails(entitycode, condquery, searchquery, searchstr, ProvoiderIndex, Provoider);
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
        ObjEPAyDAL = new EPaymentHCDAL();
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
        ObjEPAyDAL = new EPaymentHCDAL();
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
        ObjEPAyDAL = new EPaymentHCDAL();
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
        ObjEPAyDAL = new EPaymentHCDAL();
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
        ObjEPAyDAL = new EPaymentHCDAL();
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
        ObjEPAyDAL = new EPaymentHCDAL();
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
        ObjEPAyDAL = new EPaymentHCDAL();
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
        ObjEPAyDAL = new EPaymentHCDAL();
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
        ObjEPAyDAL = new EPaymentHCDAL();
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
        ObjEPAyDAL = new EPaymentHCDAL();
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
        ObjEPAyDAL = new EPaymentHCDAL();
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

    #region COMMENTS
    /*
    #region AdvancePayment
    public void CreateEFTAdvancePayment(PayerEFTFileBO ObjEFTFileBo, DataTable dt)
    {
        ObjEPAyDAL = new EPaymentHCDAL();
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
        ObjEPAyDAL = new EPaymentHCDAL();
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
        ObjEPAyDAL = new EPaymentHCDAL();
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
        ObjEPAyDAL = new EPaymentHCDAL();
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

    #region REFUND
    public DataTable FillRefundData(string entitycode, string condquery, string searchquery, int ProvoiderIndex, string Provoider)
    {
        DataTable dt = null;
        ObjEPAyDAL = new EPaymentHCDAL();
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
        ObjEPAyDAL = new EPaymentHCDAL();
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
        ObjEPAyDAL = new EPaymentHCDAL();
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
        ObjEPAyDAL = new EPaymentHCDAL();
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
        ObjEPAyDAL = new EPaymentHCDAL();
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
        ObjEPAyDAL = new EPaymentHCDAL();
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
        ObjEPAyDAL = new EPaymentHCDAL();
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
        ObjEPAyDAL = new EPaymentHCDAL();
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
        ObjEPAyDAL = new EPaymentHCDAL();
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
        ObjEPAyDAL = new EPaymentHCDAL();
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
        ObjEPAyDAL = new EPaymentHCDAL();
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
        ObjEPAyDAL = new EPaymentHCDAL();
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
        ObjEPAyDAL = new EPaymentHCDAL();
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
        ObjEPAyDAL = new EPaymentHCDAL();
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
        ObjEPAyDAL = new EPaymentHCDAL();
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
        ObjEPAyDAL = new EPaymentHCDAL();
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
        ObjEPAyDAL = new EPaymentHCDAL();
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
        ObjEPAyDAL = new EPaymentHCDAL();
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
        ObjEPAyDAL = new EPaymentHCDAL();
        try
        {
            ObjEPAyDAL.ConfirmationYes(Eftfileid,EFTrefField,entitycode,userid,ConfirmTime,confrem);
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
        ObjEPAyDAL = new EPaymentHCDAL();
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
     */
    #endregion
    #endregion
}
