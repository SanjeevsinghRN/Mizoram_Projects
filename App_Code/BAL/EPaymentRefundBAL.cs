using System;
using System.Data;

/// <summary>
/// Summary description for EPaymentRefundBAL
/// </summary>
public class EPaymentRefundBAL
{
    #region CONSTRUCTOR
    public EPaymentRefundBAL()
	{
		//
		// TODO: Add constructor logic here
		//
	}
    #endregion

    #region PUBLIC METHODS
    public DataTable FillRefundData(string entitycode, string condquery, string searchquery, int ProvoiderIndex, string Provoider)
    {
        DataTable dt = null;
        EpaymentRefundDAL EpayRefundDAL = new EpaymentRefundDAL();
        try
        {
            dt = new DataTable();
            dt = EpayRefundDAL.FillRefundData(entitycode, condquery, searchquery, ProvoiderIndex, Provoider);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            EpayRefundDAL = null;
        }
        return dt;
    }

    public DataTable FillRefundSearchDetails(string entitycode, string condquery, string searchquery, string searchstr,int ProvoiderIndex, string Provoider)
    {
        DataTable dt = null;
        EpaymentRefundDAL EpayRefundDAL = new EpaymentRefundDAL();
        try
        {
            dt = new DataTable();
            dt = EpayRefundDAL.FillRefundSearchDetails(entitycode, condquery, searchquery, searchstr, ProvoiderIndex, Provoider);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            EpayRefundDAL = null;
        }
        return dt;
    }

    public DataTable LoadPayerRefundData(string refno)
    {
        DataTable dt = null;
        EpaymentRefundDAL EpayRefundDAL = new EpaymentRefundDAL();
        try
        {
            dt = new DataTable();
            dt = EpayRefundDAL.LoadPayerRefundData(refno);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            EpayRefundDAL = null;
        }
        return dt;
    }

    public void BtnCancelYes(string Hid, string userid, string Remarks, string status, string refno)
    {
       EpaymentRefundDAL EpayRefundDAL = new EpaymentRefundDAL();
        try
        {
            EpayRefundDAL.BtnCancelYes(Hid, userid, Remarks,status, refno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            EpayRefundDAL = null;
        }
    }

    public void ConfirmRefundReq(string Hid, EPaymentRefundBO RefundBO)
    {
        EpaymentRefundDAL EpayRefundDAL = new EpaymentRefundDAL();
        try
        {
            EpayRefundDAL.ConfirmRefundReq(Hid,RefundBO);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            EpayRefundDAL = null;
        }
    }

    public void InsertConfirmRefundReq(EPaymentRefundBO RefundBO)
    {
        EpaymentRefundDAL EpayRefundDAL = new EpaymentRefundDAL();
        try
        {
            EpayRefundDAL.InsertConfirmRefundReq(RefundBO);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            EpayRefundDAL = null;
        }
    }

    public void UpdatefundDetails(EPaymentRefundBO RefundBO)
    {
        EpaymentRefundDAL EpayRefundDAL = new EpaymentRefundDAL();
        try
        {
            EpayRefundDAL.UpdatefundDetails(RefundBO);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            EpayRefundDAL = null;
        }
    }

    public void UpdateeftmultipleDetails(double netpayble, string paymentstatus, string refno)
    {
        EpaymentRefundDAL EpayRefundDAL = new EpaymentRefundDAL();
        try
        {
            EpayRefundDAL. UpdateeftmultipleDetails(netpayble,paymentstatus,refno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            EpayRefundDAL = null;
        }
    }

    public void UpdateeftDataDetails(double netpayble, string paymentstatus, string refno)
    {
        EpaymentRefundDAL EpayRefundDAL = new EpaymentRefundDAL();
        try
        {
            EpayRefundDAL.UpdateeftDataDetails(netpayble, paymentstatus, refno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            EpayRefundDAL = null;
        }
    }

    public void Updateeftadvance(double netpayble, string paymentstatus, string refno)
    {
        EpaymentRefundDAL EpayRefundDAL = new EpaymentRefundDAL();
        try
        {
            EpayRefundDAL.Updateeftadvance(netpayble, paymentstatus, refno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            EpayRefundDAL = null;
        }
    }

    public void UpdatefundDetails1(EPaymentRefundBO RefundBO)
    {
        EpaymentRefundDAL EpayRefundDAL = new EpaymentRefundDAL();
        try
        {
            EpayRefundDAL.UpdatefundDetails1(RefundBO);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            EpayRefundDAL = null;
        }
    }

    public void UpdatefundDetails2(EPaymentRefundBO RefundBO)
    {
        EpaymentRefundDAL EpayRefundDAL = new EpaymentRefundDAL();
        try
        {
            EpayRefundDAL.UpdatefundDetails2(RefundBO);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            EpayRefundDAL = null;
        }
    }

    public void UpdatefundDetails3(EPaymentRefundBO RefundBO)
    {
        EpaymentRefundDAL EpayRefundDAL = new EpaymentRefundDAL();
        try
        {
            EpayRefundDAL.UpdatefundDetails3(RefundBO);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            EpayRefundDAL = null;
        }
    }

    public void UpdatefundDetails4(EPaymentRefundBO RefundBO)
    {
        EpaymentRefundDAL EpayRefundDAL = new EpaymentRefundDAL();
        try
        {
            EpayRefundDAL.UpdatefundDetails4(RefundBO);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            EpayRefundDAL = null;
        }
    }

    public DataTable FillRefundHistory(string refno)
    {
        DataTable dt = null;
        EpaymentRefundDAL EpayRefundDAL = new EpaymentRefundDAL();
        try
        {
            dt = new DataTable();
            dt = EpayRefundDAL.FillRefundHistory(refno);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            EpayRefundDAL = null;
        }
        return dt;
    }
    #endregion
}
