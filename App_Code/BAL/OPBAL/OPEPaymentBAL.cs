using System;
using System.Data;


/// <summary>
/// Summary description for OPEPaymentBAL
/// </summary>
public class OPEPaymentBAL
{
    #region PRIVATE FIELDS
    OPEPaymentDAL ObjOPEPAyDAL = null;
    #endregion

    #region CONSTRUCTOR
    public OPEPaymentBAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PUBLIC METHODS

    #region CASHLESSEPAYMENT
    public bool CheckSTTDSCalcClaimsHeadEnable(string entitycode, string feetype, string feevalue, double feevalue1, string STEnable)
    {
        bool flag = false;
        ObjOPEPAyDAL = new OPEPaymentDAL();
        try
        {
            flag = ObjOPEPAyDAL.CheckSTTDSCalcClaimsHeadEnable(entitycode, feetype, feevalue, feevalue1, STEnable);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return flag;
    }

    public bool CheckSTTDSCalcClaimsHeadEnableRefNo(string entitycode, string feetype, string feevalue, double feevalue1, string STEnable, string refNo, string userid)
    {
        bool flag = false;
        ObjOPEPAyDAL = new OPEPaymentDAL();
        try
        {
            flag = ObjOPEPAyDAL.CheckSTTDSCalcClaimsHeadEnableRefNo(entitycode, feetype, feevalue, feevalue1, STEnable, refNo, userid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return flag;
    }

    //public void OPClaimTDSCalculation(string entitycode, string feetype, string feevalue, double feevalue1, string STEnable, string userid)
    //{
    //    ObjOPEPAyDAL = new OPEPaymentDAL();
    //    try
    //    {
    //        ObjOPEPAyDAL.OPClaimTDSCalculation(entitycode, feetype, feevalue, feevalue1, STEnable, userid);
    //    }
    //    catch (Exception ex)
    //    {
    //        throw ex;
    //    }
    //    finally
    //    {
    //        if (ObjOPEPAyDAL != null)
    //        {
    //            ObjOPEPAyDAL = null;
    //        }
    //    }
    //}

    public void OPClaimTDSCalculation(string entitycode, string feetype, string feevalue, double feevalue1, string STEnable, string userid, string fromDate, string toDate)
    {
        ObjOPEPAyDAL = new OPEPaymentDAL();
        try
        {
            ObjOPEPAyDAL.OPClaimTDSCalculation(entitycode, feetype, feevalue, feevalue1, STEnable, userid, fromDate, toDate);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (ObjOPEPAyDAL != null)
            {
                ObjOPEPAyDAL = null;
            }
        }
    }
    public DataTable FillEFTFiles(string searchquery, string query_main, string searchstr, string entitycode, string UserZoneGroupAffEnable, string userid)
    {
        DataTable dt = null;
        ObjOPEPAyDAL = new OPEPaymentDAL();
        try
        {
            dt = new DataTable();
            dt = ObjOPEPAyDAL.FillEFTFiles(searchquery, query_main, searchstr, entitycode, UserZoneGroupAffEnable, userid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (ObjOPEPAyDAL != null)
            {
                ObjOPEPAyDAL = null;
            }
        }
        return dt;
    }

public void CreateEftPayment_KMB(PayerEFTFileBO ObjEFTFileBo, DataTable dt, string ipAddress, string entryType, string reqType, DataTable dtBank)
    {
        ObjOPEPAyDAL = new OPEPaymentDAL();
        try
        {
            ObjOPEPAyDAL.CreateEftPayment_KMB(ObjEFTFileBo, dt, ipAddress, entryType, reqType, dtBank);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (ObjOPEPAyDAL != null)
            {
                ObjOPEPAyDAL = null;
            }
        }
    }

    public int RefnoCount(string Refno)
    {
        int hid = 0;
        try
        {
            ObjOPEPAyDAL = new OPEPaymentDAL();
            hid = ObjOPEPAyDAL.RefnoCount(Refno);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return hid;
    }

    public void CreateEftPayment(PayerEFTFileBO ObjEFTFileBo, DataTable dt, string ipAddress, string entryType, string reqType, DataTable dtBank)
    {
        ObjOPEPAyDAL = new OPEPaymentDAL();
        try
        {
            ObjOPEPAyDAL.CreateEftPayment(ObjEFTFileBo, dt, ipAddress, entryType, reqType, dtBank);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (ObjOPEPAyDAL != null)
            {
                ObjOPEPAyDAL = null;
            }
        }
    }

    public void CancelClaimPayment(string entitycode, string UserId, string Eftfileid, string confrem)
    {
        ObjOPEPAyDAL = new OPEPaymentDAL();
        try
        {
            ObjOPEPAyDAL.CancelClaimPayment(entitycode, UserId, Eftfileid, confrem);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (ObjOPEPAyDAL != null)
            {
                ObjOPEPAyDAL = null;
            }
        }
    }

    public void ConfirmClaimPayment(string entitycode, string UserId, string Eftfileid, string EFTRefId, string confrem)
    {
        ObjOPEPAyDAL = new OPEPaymentDAL();
        try
        {
            ObjOPEPAyDAL.ConfirmClaimPayment(entitycode, UserId, Eftfileid, EFTRefId, confrem);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (ObjOPEPAyDAL != null)
            {
                ObjOPEPAyDAL = null;
            }
        }
    }

    public DataTable EFTFileDataHistory(string eftfileid)
    {
        DataTable dt = null;
        ObjOPEPAyDAL = new OPEPaymentDAL();
        try
        {
            dt = new DataTable();
            dt = ObjOPEPAyDAL.EFTFileDataHistory(eftfileid);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            ObjOPEPAyDAL = null;
        }
        return dt;
    }

    public void TdsExemptionCalculation(string refno, string entitycode, string paymentstatus)
    {
        ObjOPEPAyDAL = new OPEPaymentDAL();
        try
        {
            ObjOPEPAyDAL.TdsExemptionCalculation(refno, entitycode, paymentstatus);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            ObjOPEPAyDAL = null;
        }
    }
    #endregion

    #region PAYMENT FAILURE
    public DataTable FillPaymentData(string entitycode, string condquery, int ProvoiderIndex, string Provoider, string UserZoneGroupAffEnable, string UserId)
    {
        DataTable dt = null;
        ObjOPEPAyDAL = new OPEPaymentDAL();
        try
        {
            dt = new DataTable();
            dt = ObjOPEPAyDAL.FillPaymentData(entitycode, condquery, ProvoiderIndex, Provoider, UserZoneGroupAffEnable, UserId);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            ObjOPEPAyDAL = null;
        }
        return dt;
    }

    public DataTable FillSearchDetails(string entitycode, string condquery, string searchquery, string searchstr, int ProvoiderIndex, string Provoider, string UserZoneGroupAffEnable, string UserId)
    {
        DataTable dt = null;
        ObjOPEPAyDAL = new OPEPaymentDAL();
        try
        {
            dt = new DataTable();
            dt = ObjOPEPAyDAL.FillSearchDetails(entitycode, condquery, searchquery, searchstr, ProvoiderIndex, Provoider, UserZoneGroupAffEnable, UserId);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            ObjOPEPAyDAL = null;
        }
        return dt;
    }

    public DataTable LoadPayerFailureData(string refno)
    {
        DataTable dt = null;
        ObjOPEPAyDAL = new OPEPaymentDAL();
        try
        {
            dt = new DataTable();
            dt = ObjOPEPAyDAL.LoadPayerFailureData(refno);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            ObjOPEPAyDAL = null;
        }
        return dt;
    }

    public void UpdateEFTDetails(string EFT, string CanceledBy, string Remarks, string refno)
    {
        ObjOPEPAyDAL = new OPEPaymentDAL();
        try
        {
            ObjOPEPAyDAL.UpdateEFTDetails(EFT, CanceledBy, Remarks, refno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjOPEPAyDAL = null;
        }
    }

    public DataTable EFTMultipleCount(string refno)
    {
        DataTable dt = null;
        ObjOPEPAyDAL = new OPEPaymentDAL();
        try
        {
            dt = new DataTable();
            dt = ObjOPEPAyDAL.EFTMultipleCount(refno);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            ObjOPEPAyDAL = null;
        }
        return dt;
    }

    public DataTable EFTDataCount(string refno)
    {
        DataTable dt = null;
        ObjOPEPAyDAL = new OPEPaymentDAL();
        try
        {
            dt = new DataTable();
            dt = ObjOPEPAyDAL.EFTDataCount(refno);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            ObjOPEPAyDAL = null;
        }
        return dt;
    }

    public DataTable EFTAdvanceCount(string refno)
    {
        DataTable dt = null;
        ObjOPEPAyDAL = new OPEPaymentDAL();
        try
        {
            dt = new DataTable();
            dt = ObjOPEPAyDAL.EFTAdvanceCount(refno);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            ObjOPEPAyDAL = null;
        }
        return dt;
    }

    public void UpdateNETDetails(string NET, string refno, string eftstatus)
    {
        ObjOPEPAyDAL = new OPEPaymentDAL();
        try
        {
            ObjOPEPAyDAL.UpdateNETDetails(NET, refno, eftstatus);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjOPEPAyDAL = null;
        }
    }

    public void UpdateEFTdataCount(string EFTid, string eftstatus, string refno)
    {
        ObjOPEPAyDAL = new OPEPaymentDAL();
        try
        {
            ObjOPEPAyDAL.UpdateEFTdataCount(EFTid, eftstatus, refno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjOPEPAyDAL = null;
        }
    }

    public void UpdateAdvanceDetails(string ADV, string EFTid, string eftstatus, string refno)
    {
        ObjOPEPAyDAL = new OPEPaymentDAL();
        try
        {
            ObjOPEPAyDAL.UpdateAdvanceDetails(ADV, EFTid, eftstatus, refno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjOPEPAyDAL = null;
        }
    }

    public void UpdateConfirmEFTDetails(string EFT, EPaymentFailureBO FailureBO, string FnStatus, string Hospcode)
    {
        ObjOPEPAyDAL = new OPEPaymentDAL();
        try
        {
            ObjOPEPAyDAL.UpdateConfirmEFTDetails(EFT, FailureBO, FnStatus, Hospcode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjOPEPAyDAL = null;
        }
    }

    public void UpdateConfirmNETDetails(string NET, string refno, string eftstatus)
    {
        ObjOPEPAyDAL = new OPEPaymentDAL();
        try
        {
            ObjOPEPAyDAL.UpdateConfirmNETDetails(NET, refno, eftstatus);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjOPEPAyDAL = null;
        }
    }

    public void UpdateConfirmLastPaymentDetails(string ADV, string eftstatus, string refno)
    {
        ObjOPEPAyDAL = new OPEPaymentDAL();
        try
        {
            ObjOPEPAyDAL.UpdateConfirmLastPaymentDetails(ADV, eftstatus, refno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjOPEPAyDAL = null;
        }
    }


    #endregion

    #region Individual Payment Confirmation
    public DataTable IndividualEFTFileDataHistory(string eftfileid, string PAGETYPE)
    {
        DataTable dt = null;
        ObjOPEPAyDAL = new OPEPaymentDAL();
        try
        {
            dt = new DataTable();
            dt = ObjOPEPAyDAL.IndividualEFTFileDataHistory(eftfileid, PAGETYPE);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            ObjOPEPAyDAL = null;
        }
        return dt;
    }


    public void IndConfirmClaimPayment(string refid, string eftid, string UserId, string TrnDate, string EFTRefId, string confrem,string entitycode)
    {
        ObjOPEPAyDAL = new OPEPaymentDAL();
        try
        {
            ObjOPEPAyDAL.IndConfirmClaimPayment(refid, eftid, UserId, TrnDate, EFTRefId, confrem, entitycode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (ObjOPEPAyDAL != null)
            {
                ObjOPEPAyDAL = null;
            }
        }
    }

    public void IndCancelClaimPayment(string RefFileid, string UserId,string confrem)
    {
        ObjOPEPAyDAL = new OPEPaymentDAL();
        try
        {
            ObjOPEPAyDAL.IndCancelClaimPayment(RefFileid, UserId, confrem);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (ObjOPEPAyDAL != null)
            {
                ObjOPEPAyDAL = null;
            }
        }
    }
    #endregion

    #region Epayment Bulk Update
    public string GetEFTFILEID(string REFNO)
    {
        string EFTFIELID = "";
        ObjOPEPAyDAL = new OPEPaymentDAL();
        try
        {
            EFTFIELID = ObjOPEPAyDAL.GetEFTFILEID(REFNO);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            ObjOPEPAyDAL = null;
        }
        return EFTFIELID;
    }

    public DataTable GetAllRecord(string refno)
    {
        ObjOPEPAyDAL = new OPEPaymentDAL();
        DataTable dt = null;
        try
        {
            dt = ObjOPEPAyDAL.GetAllRecord(refno);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            if (ObjOPEPAyDAL != null)
            {
                ObjOPEPAyDAL = null;
            }
        }
        return dt;
    }

    public string GetSequenceNo()
    {
        try
        {
            return ObjOPEPAyDAL.GetSequenceNo();
        }
        catch (Exception E)
        {
            throw E;
        }

    }
    #endregion
    #endregion

    public bool ResettleCheckSTTDSCalcClaimsHeadEnableRefNo(string entitycode, string feetype, string feevalue, double feevalue1, string STEnable, string refNo, string userid)
    {
        bool flag = false;
        ObjOPEPAyDAL = new OPEPaymentDAL();
        try
        {
            flag = ObjOPEPAyDAL.ResettleCheckSTTDSCalcClaimsHeadEnableRefNo(entitycode, feetype, feevalue, feevalue1, STEnable, refNo, userid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return flag;
    }

    public void ResettleTdsExemptionCalculation(string refno, string entitycode, string paymentstatus)
    {
        try
        {
            ObjOPEPAyDAL = new OPEPaymentDAL();
            ObjOPEPAyDAL.ResettleTdsExemptionCalculation(refno, entitycode, paymentstatus);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    public void ClaimResettlementTDSCalculation(string entitycode, string feetype, string feevalue, double feevalue1, string STEnable, string userid)
    {
        ObjOPEPAyDAL = new OPEPaymentDAL();
        try
        {
            ObjOPEPAyDAL.ResettleCheckSTTDSCalcClaimsHeadEnable(entitycode, feetype, feevalue, feevalue1, STEnable, userid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (ObjOPEPAyDAL != null)
            {
                ObjOPEPAyDAL = null;
            }
        }
    }

    public bool ResettleCheckSTTDSCalcClaimsHeadEnable(string entitycode, string feetype, string feevalue, double feevalue1, string STEnable, string userid)
    {
        bool flag = false;
        ObjOPEPAyDAL = new OPEPaymentDAL();
        try
        {
            flag = ObjOPEPAyDAL.ResettleCheckSTTDSCalcClaimsHeadEnable(entitycode, feetype, feevalue, feevalue1, STEnable, userid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return flag;
    }

    public bool CheckSTTDSCalc(string entitycode, string feetype, string feevalue, double feevalue1, string STEnable)
    {
        bool flag = false;
        ObjOPEPAyDAL = new OPEPaymentDAL();
        try
        {
            flag = ObjOPEPAyDAL.CheckSTTDSCalc(entitycode, feetype, feevalue, feevalue1, STEnable);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return flag;
    }

    public DataTable REsetEFTFileDataHistory(string eftfileid)
    {
        DataTable dt = null;
        ObjOPEPAyDAL = new OPEPaymentDAL();
        try
        {
            dt = new DataTable();
            dt = ObjOPEPAyDAL.REsetEFTFileDataHistory(eftfileid);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            ObjOPEPAyDAL = null;
        }
        return dt;
    }

    public DataTable OtherPaymentEFTFileData(string eftfileid)
    {
        DataTable dt = null;
        ObjOPEPAyDAL = new OPEPaymentDAL();
        try
        {
            dt = new DataTable();
            dt = ObjOPEPAyDAL.OtherPaymentEFTFileData(eftfileid);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            ObjOPEPAyDAL = null;
        }
        return dt;
    }

    public DataTable FillResettlementEFTFiles(string entitycode, string UserZoneGroupAffEnable, string userid)
    {
        DataTable dt = null;
        ObjOPEPAyDAL = new OPEPaymentDAL();
        try
        {
            dt = new DataTable();
            dt = ObjOPEPAyDAL.FillResettlementEFTFiles(entitycode, UserZoneGroupAffEnable, userid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (ObjOPEPAyDAL != null)
            {
                ObjOPEPAyDAL = null;
            }
        }
        return dt;
    }

    public bool isEFTIdGenerated(string refno)
    {
        bool isExist = false;
        try
        {
            ObjOPEPAyDAL = new OPEPaymentDAL();
            isExist = ObjOPEPAyDAL.isEFTIdGenerated(refno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (ObjOPEPAyDAL != null)
            {
                ObjOPEPAyDAL = null;
            }
        }
        return isExist;
    }
}
