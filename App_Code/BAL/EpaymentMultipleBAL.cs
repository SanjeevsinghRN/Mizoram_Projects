using System;
using System.Data;

/// <summary>
/// Summary description for EpaymentMultipleBAL
/// </summary>
public class EpaymentMultipleBAL
{
    #region CONSTRUCTOR
    public EpaymentMultipleBAL()
	{
		//
		// TODO: Add constructor logic here
		//
	}
     #endregion

    #region PUBLICMETHODS
    public DataTable FillMultiplePaymentData(string entitycode, string condquery, string searchquery, string searchstr, int ProvoiderIndex, string Provoider)
    {
        DataTable dt = null;
        EpaymentMultipleDAL MultupleDAL = new EpaymentMultipleDAL();
        try
        {
            dt = new DataTable();
            dt = MultupleDAL.FillMultiplePaymentData(entitycode, condquery, searchquery, searchstr, ProvoiderIndex, Provoider);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            MultupleDAL = null;
        }
        return dt;
    }

    public DataTable FillMultiplePaymentEFTFiles(string entitycode, string condquery, string searchquery, string searchstr)
    {
        DataTable dt = null;
        EpaymentMultipleDAL MultupleDAL = new EpaymentMultipleDAL();
        try
        {
            dt = new DataTable();
            dt = MultupleDAL.FillMultiplePaymentEFTFiles(entitycode,condquery,searchquery,searchstr);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            MultupleDAL = null;
        }
        return dt;
    }

    public void cancel_eftmultiple(string Eftfileid, string entitycode, string userid, string confrem)
    {
        EpaymentMultipleDAL MultupleDAL = new EpaymentMultipleDAL();
        try
        {
            MultupleDAL.cancel_eftmultiple(Eftfileid, entitycode, userid, confrem);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            MultupleDAL = null;
        }
    }

    public DataTable eftmultiple(string Entitycode, string refnos)
    {
        DataTable dt = null;
        EpaymentMultipleDAL MultupleDAL = new EpaymentMultipleDAL();
        try
        {
            dt = new DataTable();
            dt = MultupleDAL.eftmultiple(Entitycode, refnos);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            MultupleDAL = null;
        }
        return dt;
    }

    public void ConfirmationYes(string Eftfileid, string entitycode, string userid,string ConfirmTime, string confrem)
    {
        EpaymentMultipleDAL MultupleDAL = new EpaymentMultipleDAL();
        try
        {
            MultupleDAL.ConfirmationYes(Eftfileid, entitycode, userid, ConfirmTime, confrem);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            MultupleDAL = null;
        }
    }

    public DataTable eftmultipleHisoryData(string status, string refno)

    {
        DataTable dt = null;
        EpaymentMultipleDAL MultupleDAL = new EpaymentMultipleDAL();
        try
        {
            dt = new DataTable();
            dt = MultupleDAL.eftmultipleHisoryData(status,refno);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            MultupleDAL = null;
        }
        return dt;
    }
    
    #endregion

}
