using System;
using System.Data;
using System.Data.OleDb;
using System.Configuration;

/// <summary>
/// Summary description for EpaymentRefundDAL
/// </summary>
/// 
public class EpaymentRefundDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    #endregion

    #region CONSTRUCTOR
	public EpaymentRefundDAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METODS
    public DataTable FillRefundData(string entitycode, string condquery, string searchquery, int ProvoiderIndex, string Provoider)
    {
        DataTable dt = null;
        OleDbDataAdapter adpt = null;
        OleDbCommand cmd = null;
        try
        {
            string sql = "select a.*,(case when (flag='1' and PAYSTATUSMULTIPLE='PAID') then NETPAYABLEMULTIPLE else (case when (flag='3' and PAYSTATUSADVANCE='PAID') then NETPAYABLEADVANCE else netpayble1 end)end) netpayble,'ST'=(CASE flag WHEN '1' THEN multipleST WHEN '2' THEN eftdataST WHEN '3'THEN advanceST ELSE '' END) ,'TDS'=(CASE flag WHEN '1' THEN multipleTDS WHEN '2' THEN eftdataTDS WHEN '3' THEN advanceTDS ELSE '' END)from(select a.* ,(CASE a.refno WHEN refnomultiple THEN '1'WHEN eftdarefno THEN '2'WHEN refnoadvance THEN '3'ELSE '0' END) as flag,'PAY_STATUS'=(CASE a.refno WHEN refnomultiple THEN PAYSTATUSMULTIPLE WHEN eftdarefno  THEN  paymentstatus WHEN refnoadvance THEN PAYSTATUSADVANCE ELSE'' END)  from (select a.*,b.refno refnoadvance,b.LASTPAYMENTSTATUS PAYSTATUSADVANCE,b.LASTNETPAYABLE NETPAYABLEADVANCE,b.LASTST advanceST,b.LASTTDS advanceTDS from(select a.*,b.refno refnomultiple,b.LASTPAYMENTSTATUS PAYSTATUSMULTIPLE,b.LASTNETPAYABLE NETPAYABLEMULTIPLE,b.LASTST multipleST,b.LASTTDS multipleTDS from(select a.*,b.refno eftdarefno,b.paymentstatus as paymentstatus,round(b.netpayble,0) as netpayble1,round(b.ST,0) as eftdataST,round(b.TDS,0) as eftdataTDS from (select a.*,round(b.refundreqamt,0)refundreqamt,b.reqremarks,reqby,reqtime,round(refundedamt,0)refundedamt,round(refundedst,0)refundedst,refundconfrem,refundconfby,refundconftime,refundtstatus STATUS,'condchkrefno'=(CASE a.refno WHEN  b.refno THEN b.refno ELSE 'N' END) ,b.hid,refundcancelrem from (select a.refno,a.PR_NAME,HOSPNAME ENTITYNAME,a.PR_TPAID,BILLTOT,round(CLAIMAPPAMOUNT,0)CLAIMAPPAMOUNT,HOSPCODE,TPACODE from patientinfodetails a,tpadetails b,HOSPDETAILS c,EXTENDED_CLAIMS d WHERE a.refno=b.refno AND a.refno=c.refno AND a.refno=d.refno  AND CLAIMAPPAMOUNT>0 AND CLAIM_HIST_TABLE_SZ=d.HID AND TPACODE=? )a left outer join payer_eftrefund b on(a.refno=b.refno))a left outer join payer_eftdata b on(a.refno=b.refno)) a left outer join payer_eftmultiple b on(a.refno=b.refno))a left outer join payer_eftadvance b on(a.refno=b.refno))a)a where refno is not null and refundreqamt is not null" + condquery + "  " + searchquery + "";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@ventitycode", entitycode);
            if (ProvoiderIndex > 0)
            {
                cmd.Parameters.AddWithValue("HOSPCODE", Provoider);
            }
            adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (adpt != null) { adpt.Dispose(); }
            if (cmd != null) { cmd.Dispose(); }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable FillRefundSearchDetails(string entitycode, string condquery, string searchquery,string searchstr,int ProvoiderIndex, string Provoider)
    {
        DataTable dt = null;
        OleDbDataAdapter adpt = null;
        OleDbCommand cmd = null;
        try
        {
            string sql = "select a.*,(case when (flag='1' and PAYSTATUSMULTIPLE='PAID') then NETPAYABLEMULTIPLE else (case when (flag='3' and PAYSTATUSADVANCE='PAID') then NETPAYABLEADVANCE else netpayble1 end)end) netpayble,'ST'=(CASE flag WHEN '1' THEN multipleST WHEN '2' THEN eftdataST WHEN '3'THEN advanceST ELSE '' END),'TDS'=(CASE flag WHEN '1' THEN multipleTDS WHEN '2' THEN eftdataTDS WHEN '3' THEN advanceTDS ELSE '' END) from(select a.* , (CASE a.refno WHEN refnomultiple THEN '1'WHEN eftdarefno THEN '2'WHEN refnoadvance THEN '3'ELSE '0' END) as flag,'PAY_STATUS'=(CASE a.refno WHEN refnomultiple THEN PAYSTATUSMULTIPLE WHEN eftdarefno  THEN  paymentstatus WHEN refnoadvance THEN PAYSTATUSADVANCE ELSE'' END) from (select a.*,b.refno refnoadvance,b.LASTPAYMENTSTATUS PAYSTATUSADVANCE,b.LASTNETPAYABLE NETPAYABLEADVANCE,b.LASTST advanceST,b.LASTTDS advanceTDS from(select a.*,b.refno refnomultiple,b.LASTPAYMENTSTATUS PAYSTATUSMULTIPLE,b.LASTNETPAYABLE NETPAYABLEMULTIPLE,b.LASTST multipleST,b.LASTTDS multipleTDS from(select a.*,b.refno eftdarefno,b.paymentstatus as paymentstatus,round(b.netpayble,0) as netpayble1,round(b.ST,0) as eftdataST,round(b.TDS,0) as eftdataTDS from (select a.*,round(b.refundreqamt,0)refundreqamt,b.reqremarks,reqby,convert(varchar,reqtime,103)reqtime,round(refundedamt,0)refundedamt,round(refundedst,0)refundedst,refundconfrem,refundconfby,refundconftime,refundtstatus STATUS,'condchkrefno'=(CASE a.refno WHEN  b.refno THEN b.refno ELSE 'N' END),b.hid,refundcancelrem from (select a.refno,a.PR_NAME,HOSPNAME ENTITYNAME,a.PR_TPAID,BILLTOT,round(CLAIMAPPAMOUNT,0)CLAIMAPPAMOUNT,HOSPCODE,TPACODE from patientinfodetails a,tpadetails b,HOSPDETAILS c,EXTENDED_CLAIMS d WHERE a.refno=b.refno AND a.refno=c.refno AND a.refno=d.refno  AND CLAIMAPPAMOUNT>0 AND CLAIM_HIST_TABLE_SZ=d.HID AND TPACODE=? )a left outer join payer_eftrefund b on(a.refno=b.refno))a left outer join payer_eftdata b on(a.refno=b.refno)) a left outer join payer_eftmultiple b on(a.refno=b.refno))a left outer join payer_eftadvance b on(a.refno=b.refno))a)a where  PAY_STATUS='PAID' " + condquery + searchquery;
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("ventitycode", entitycode);
            if (ProvoiderIndex > 0)
            {
                cmd.Parameters.AddWithValue("vprovidercode", Provoider);
            }
            if (searchquery.Length > 2)
            {
                cmd.Parameters.AddWithValue("vsearchstr1", searchstr);
                cmd.Parameters.AddWithValue("vsearchstr2", searchstr);
                cmd.Parameters.AddWithValue("vsearchstr3", searchstr);
                cmd.Parameters.AddWithValue("vsearchstr4", searchstr);
                cmd.Parameters.AddWithValue("vsearchstr5", searchstr);
                cmd.Parameters.AddWithValue("vsearchstr6", searchstr);
                cmd.Parameters.AddWithValue("vsearchstr7", searchstr);
                cmd.Parameters.AddWithValue("vsearchstr8", searchstr);
                cmd.Parameters.AddWithValue("vsearchstr9", searchstr);
            }
            adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (adpt != null) { adpt.Dispose(); }
            if (cmd != null) { cmd.Dispose(); }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable LoadPayerRefundData(string refno)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter Da = null;
        DataTable Dt = null;
        string sql = "";
        try
        {
            Dt = new DataTable();
            sql = "select * from payer_eftrefund where refno=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("vrefno", refno);
            Da = new OleDbDataAdapter(cmd);
            Da.Fill(Dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }

        finally
        {
            if (Da != null) Da.Dispose();
            if (cmd != null) cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return Dt;
    }

    public void BtnCancelYes(string Hid, string userid, string Remarks, string Status, string refno)
    {
        OleDbCommand cmd = null;
        string sql = "";
        try
        {
            if (Hid == "1")
            {
                sql = "UPDATE payer_eftrefund set REFUNDCANCELREM=?,REFUNDCANCELFBY=?,REFUNDCANCELTIME=SYSDATETIME(),REFUNDTSTATUS=?,REFUNDCANCELREM1=?,REFUNDCANCELFBY1=?,REFUNDCANCELTIME1=SYSDATETIME(),REFUNDTSTATUS1=? where refno=?";
            }
            else if (Hid == "2")
            {
                sql = " UPDATE payer_eftrefund set REFUNDCANCELREM=?,REFUNDCANCELFBY=?,REFUNDCANCELTIME=SYSDATETIME(),REFUNDTSTATUS=?,REFUNDCANCELREM2=?,REFUNDCANCELFBY2=?,REFUNDCANCELTIME2=SYSDATETIME(),REFUNDTSTATUS2=? where refno=? ";
            }
            else if (Hid == "3")
            {
                sql = "UPDATE payer_eftrefund set REFUNDCANCELREM=?,REFUNDCANCELFBY=?,REFUNDCANCELTIME=SYSDATETIME(),REFUNDTSTATUS=?,REFUNDCANCELREM3=?,REFUNDCANCELFBY3=?,REFUNDCANCELTIME3=SYSDATETIME(),REFUNDTSTATUS3=? where refno=? ";
            }
            else if (Hid == "4")
            {
                sql = "UPDATE payer_eftrefund set REFUNDCANCELREM=?,REFUNDCANCELFBY=?,REFUNDCANCELTIME=SYSDATETIME(),REFUNDTSTATUS=?,REFUNDCANCELREM4=?,REFUNDCANCELFBY4=?,REFUNDCANCELTIME4=SYSDATETIME(),REFUNDTSTATUS4=? where refno=?";
            }
            else if (Hid == "5")
            {
                sql = "UPDATE payer_eftrefund set REFUNDCANCELREM=?,REFUNDCANCELFBY=?,REFUNDCANCELTIME=SYSDATETIME(),REFUNDTSTATUS=?,REFUNDCANCELREM5=?,REFUNDCANCELFBY5=?,REFUNDCANCELTIME5=SYSDATETIME(),REFUNDTSTATUS5=? where refno=?";
            }
            string EftStatus = "CANCELLED";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vREFUNDCANCELREM", Remarks);
            cmd.Parameters.AddWithValue("@vREFUNDCANCELFBY", userid);
            cmd.Parameters.AddWithValue("@vREFUNDTSTATUS", Status);
            cmd.Parameters.AddWithValue("@vREFUNDCANCELREM5", Remarks);
            cmd.Parameters.AddWithValue("@vREFUNDCANCELFBY5", userid);
            cmd.Parameters.AddWithValue("@vREFUNDTSTATUS5", Status);
            cmd.Parameters.AddWithValue("@vrefno", refno);
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (cmd != null) { cmd.Dispose(); }
        }
    }

    public void ConfirmRefundReq(string Hid, EPaymentRefundBO RefundBO)
    {
        OleDbCommand cmd = null;
        string sql = "";
        try
        {
            if (Hid == "1")
            {
                sql = "UPDATE payer_eftrefund set HID=HID+1,REFUNDREQAMT=?,REQREMARKS=?,PAIDAMT=?,REQBY=?,REQTIME=SYSDATETIME(),BANKCODE=?,EFTCHECKNO=?,EFTCHECKTIME=CONVERT(datetime,?,103),REFUNDEDAMT=?,REFUNDEDST=?,REFUNDCONFREM=?,REFUNDCONFBY=?,REFUNDCONFTIME=CONVERT(datetime,?,103),REFUNDTSTATUS=?,REFUNDREQAMT2=?,REQREMARKS2=?,PAIDAMT2=?,REQBY2=?,REQTIME2=SYSDATETIME(),REFUNDTSTATUS2=? where refno=?";
            }
            else if (Hid == "2")
            {
                sql = "UPDATE payer_eftrefund set HID=HID+1,REFUNDREQAMT=?,REQREMARKS=?,PAIDAMT=?,REQBY=?,REQTIME=SYSDATETIME(),BANKCODE=?,EFTCHECKNO=?,EFTCHECKTIME=CONVERT(datetime,?,103),REFUNDEDAMT=?,REFUNDEDST=?,REFUNDCONFREM=?,REFUNDCONFBY=?,REFUNDCONFTIME=CONVERT(datetime,?,103),REFUNDTSTATUS=?,REFUNDREQAMT3=?,REQREMARKS3=?,PAIDAMT3=?,REQBY3=?,REQTIME3=SYSDATETIME(),REFUNDTSTATUS3=? where refno=?";
            }
            else if (Hid == "3")
            {
                sql = "UPDATE payer_eftrefund set HID=HID+1,REFUNDREQAMT=?,REQREMARKS=?,PAIDAMT=?,REQBY=?,REQTIME=SYSDATETIME(),BANKCODE=?,EFTCHECKNO=?,EFTCHECKTIME=CONVERT(datetime,?,103),REFUNDEDAMT=?,REFUNDEDST=?,REFUNDCONFREM=?,REFUNDCONFBY=?,REFUNDCONFTIME=CONVERT(datetime,?,103),REFUNDTSTATUS=?,REFUNDREQAMT4=?,REQREMARKS4=?,PAIDAMT4=?,REQBY4=?,REQTIME4=SYSDATETIME(),REFUNDTSTATUS4=? where refno=?";
            }
            else if (Hid == "4")
            {
                sql = "UPDATE payer_eftrefund set HID=HID+1,REFUNDREQAMT=?,REQREMARKS=?,PAIDAMT=?,REQBY=?,SYSDATETIME(),BANKCODE=?,EFTCHECKNO=?,EFTCHECKTIME=CONVERT(datetime,?,103),REFUNDEDAMT=?,REFUNDEDST=?,REFUNDCONFREM=?,REFUNDCONFBY=?,REFUNDCONFTIME=CONVERT(datetime,?,103),REFUNDTSTATUS=?,REFUNDREQAMT5=?,REQREMARKS5=?,PAIDAMT5=?,REQBY5=?,REQTIME5=SYSDATETIME(),REFUNDTSTATUS5=? where refno=?";
            }
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vREFUNDREQAMT", RefundBO.Refundreqamt);
            cmd.Parameters.AddWithValue("@vREQREMARKS", RefundBO.Reqremarks);
            cmd.Parameters.AddWithValue("@vPAIDAMT", RefundBO.Paidamt);
            cmd.Parameters.AddWithValue("@vREQBY", RefundBO.Reqby);
            cmd.Parameters.AddWithValue("@vBANKCODE", RefundBO.Bankcode);
            cmd.Parameters.AddWithValue("@vEFTCHECKNO", RefundBO.Eftcheckno);
            cmd.Parameters.AddWithValue("@vEFTCHECKTIME", RefundBO.Eftchecktime);
            cmd.Parameters.AddWithValue("@vREFUNDEDAMT", RefundBO.Refundreqamt);
            cmd.Parameters.AddWithValue("@vREFUNDEDST", RefundBO.Refundedst );
            cmd.Parameters.AddWithValue("@vREFUNDCONFREM",RefundBO.Refundconfrem);
            cmd.Parameters.AddWithValue("@vREFUNDCONFBY", RefundBO.Refundconftime);
            cmd.Parameters.AddWithValue("@vREFUNDCONFTIME", RefundBO.Refundconftime);
            cmd.Parameters.AddWithValue("@vREFUNDTSTATUS", RefundBO.Refundtstatus);
            cmd.Parameters.AddWithValue("@vREFUNDREQAMT5", RefundBO.Refundreqamt2);
            cmd.Parameters.AddWithValue("@vREQREMARKS5", RefundBO.Reqremarks2);
            cmd.Parameters.AddWithValue("@vPAIDAMT5", RefundBO.Paidamt2);
            cmd.Parameters.AddWithValue("@vREQBY5",RefundBO.Reqby2 );
            cmd.Parameters.AddWithValue("@vREFUNDTSTATUS5", RefundBO.Refundtstatus);
            cmd.Parameters.AddWithValue("@vrefno", RefundBO.Refno);
            conn.Open();
            cmd.ExecuteNonQuery();           
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (cmd != null) { cmd.Dispose(); }
        }
    }

    public void InsertConfirmRefundReq(EPaymentRefundBO RefundBO)
    {
        OleDbCommand cmd = null;
        string sql = "";
        try
        {
            sql = "INSERT INTO payer_eftrefund(PROVIDERCODE,HID,REFUNDREQAMT,REQREMARKS,PAIDAMT,REQBY,REQTIME,REFUNDTSTATUS,REFUNDREQAMT1,REQREMARKS1,PAIDAMT1,REQBY1,REQTIME1,REFUNDTSTATUS1,refno) VALUES (?,?,?,?,?,?,SYSDATETIME(),?,?,?,?,?,SYSDATETIME(),?,?)";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vPROVIDERCODE", RefundBO.Providercode);
            cmd.Parameters.AddWithValue("@vHID", RefundBO.Hid);
            cmd.Parameters.AddWithValue("@vREFUNDREQAMT", RefundBO.Refundreqamt);
            cmd.Parameters.AddWithValue("@vREQREMARKS", RefundBO.Reqremarks);
            cmd.Parameters.AddWithValue("@vPAIDAMT", RefundBO.Paidamt);
            cmd.Parameters.AddWithValue("@vREQBY", RefundBO.Reqby);
            cmd.Parameters.AddWithValue("@vREFUNDTSTATUS", RefundBO.Refundtstatus);
            cmd.Parameters.AddWithValue("@vREFUNDREQAMT1", RefundBO.Refundreqamt1);
            cmd.Parameters.AddWithValue("@vREQREMARKS1", RefundBO.Reqremarks1);
            cmd.Parameters.AddWithValue("@vPAIDAMT1", RefundBO.Paidamt1);
            cmd.Parameters.AddWithValue("@vREQBY1", RefundBO.Reqby1);
            cmd.Parameters.AddWithValue("@vREFUNDTSTATUS1", RefundBO.Refundtstatus1);
            cmd.Parameters.AddWithValue("@vrefno", RefundBO.Refno);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (cmd != null) { cmd.Dispose(); }
        }
    }

    public void UpdatefundDetails(EPaymentRefundBO RefundBO)
    {
        OleDbCommand cmd = null;
        string sql = "";
        try
        {
            sql = "UPDATE payer_eftrefund set BANKCODE=?,EFTCHECKNO=?,EFTCHECKTIME=CONVERT(datetime,?,103),REFUNDEDAMT=?,REFUNDEDST=?,REFUNDCONFREM=?,REFUNDCONFBY=?,REFUNDCONFTIME=CONVERT(datetime,?,104),REFUNDTSTATUS=?,BANKCODE1=?,EFTCHECKNO1=?,EFTCHECKTIME1=CONVERT(datetime,?,103),REFUNDEDAMT1=?,REFUNDEDST1=?,REFUNDCONFREM1=?,REFUNDCONFBY1=?,REFUNDCONFTIME1=CONVERT(datetime,?,103),REFUNDTSTATUS1=? where refno=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vBANKCODE", RefundBO.Bankcode);
            cmd.Parameters.AddWithValue("@vEFTCHECKNO", RefundBO.Eftcheckno);
            cmd.Parameters.AddWithValue("@vEFTCHECKTIME", RefundBO.Eftchecktime);
            cmd.Parameters.AddWithValue("@vREFUNDEDAMT", RefundBO.Refundedamt);
            cmd.Parameters.AddWithValue("@vREFUNDEDST", RefundBO.Refundedst);
            cmd.Parameters.AddWithValue("@vREFUNDCONFREM", RefundBO.Refundconfrem);
            cmd.Parameters.AddWithValue("@vREFUNDCONFBY", RefundBO.Refundconfby);
            cmd.Parameters.AddWithValue("@vREFUNDCONFTIME", RefundBO.Refundconftime);
            cmd.Parameters.AddWithValue("@vREFUNDTSTATUS", RefundBO.Refundtstatus);
            cmd.Parameters.AddWithValue("@vBANKCODE1", RefundBO.Bankcode1);
            cmd.Parameters.AddWithValue("@vEFTCHECKNO1", RefundBO.Eftcheckno1);
            cmd.Parameters.AddWithValue("@vEFTCHECKTIME1", RefundBO.Eftchecktime1);
            cmd.Parameters.AddWithValue("@vREFUNDEDAMT1", RefundBO.Refundedamt1);
            cmd.Parameters.AddWithValue("@vREFUNDEDST1", RefundBO.Refundedst1);
            cmd.Parameters.AddWithValue("@vREFUNDCONFREM1", RefundBO.Refundconfrem1);
            cmd.Parameters.AddWithValue("@vREFUNDCONFBY1", RefundBO.Refundconfby1);
            cmd.Parameters.AddWithValue("@vREFUNDCONFTIME1", RefundBO.Refundconftime1);
            cmd.Parameters.AddWithValue("@vREFUNDTSTATUS1", RefundBO.Refundtstatus1);
            cmd.Parameters.AddWithValue("@vrefno", RefundBO.Refno);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (cmd != null) { cmd.Dispose(); }
        }
    }

    public void UpdateeftmultipleDetails(double netpayble, string paymentstatus, string refno)
    {
        OleDbCommand cmd = null;
        string sql = "";
        try
        {
            sql = "update payer_eftmultiple set LASTNETPAYABLE=?,LASTPAYMENTSTATUS=? where refno=? ";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vLASTNETPAYABLE", netpayble);
            cmd.Parameters.AddWithValue("@vLASTPAYMENTSTATUS", paymentstatus);
            cmd.Parameters.AddWithValue("@vrefno", refno);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (cmd != null) { cmd.Dispose(); }
        }
    }

    public void UpdateeftDataDetails(double netpayble, string paymentstatus, string refno)
    {
        OleDbCommand cmd = null;
        string sql = "";
        try
        {
            sql = "update payer_eftdata set netpayble=?,PAYMENTSTATUS=? where refno=?  ";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vLASTNETPAYABLE", netpayble);
            cmd.Parameters.AddWithValue("@vLASTPAYMENTSTATUS", paymentstatus);
            cmd.Parameters.AddWithValue("@vrefno", refno);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (cmd != null) { cmd.Dispose(); }
        }
    }

    public void Updateeftadvance(double netpayble, string paymentstatus, string refno)
    {
        OleDbCommand cmd = null;
        string sql = "";
        try
        {
            sql = "update payer_eftadvance set LASTNETPAYABLE=?,LASTPAYMENTSTATUS=? where refno=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vLASTNETPAYABLE", netpayble);
            cmd.Parameters.AddWithValue("@vLASTPAYMENTSTATUS", paymentstatus);
            cmd.Parameters.AddWithValue("@vrefno", refno);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (cmd != null) { cmd.Dispose(); }
        }
    }

    public void UpdatefundDetails1(EPaymentRefundBO RefundBO)
    {
        OleDbCommand cmd = null;
        string sql = "";
        try
        {
            sql = "UPDATE payer_eftrefund set BANKCODE=?,EFTCHECKNO=?,EFTCHECKTIME=CONVERT(datetime,?,103),REFUNDEDAMT=?,REFUNDEDST=?,REFUNDCONFREM=?,REFUNDCONFBY=?,REFUNDCONFTIME=CONVERT(datetime,?,103),REFUNDTSTATUS=?,BANKCODE2=?,EFTCHECKNO2=?,EFTCHECKTIME2=CONVERT(datetime,?,103),REFUNDEDAMT2=?,REFUNDEDST2=?,REFUNDCONFREM2=?,REFUNDCONFBY2=?,REFUNDCONFTIME2=CONVERT(datetime,?,103),REFUNDTSTATUS2=? where refno=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vBANKCODE", RefundBO.Bankcode);
            cmd.Parameters.AddWithValue("@vEFTCHECKNO", RefundBO.Eftcheckno);
            cmd.Parameters.AddWithValue("@vEFTCHECKTIME", RefundBO.Eftchecktime);
            cmd.Parameters.AddWithValue("@vREFUNDEDAMT", RefundBO.Refundedamt);
            cmd.Parameters.AddWithValue("@vREFUNDEDST", RefundBO.Refundedst);
            cmd.Parameters.AddWithValue("@vREFUNDCONFREM", RefundBO.Refundconfrem);
            cmd.Parameters.AddWithValue("@vREFUNDCONFBY", RefundBO.Refundconfby);
            cmd.Parameters.AddWithValue("@vREFUNDCONFTIME", RefundBO.Refundconftime);
            cmd.Parameters.AddWithValue("@vREFUNDTSTATUS", RefundBO.Refundtstatus);
            cmd.Parameters.AddWithValue("@vBANKCODE2", RefundBO.Bankcode2);
            cmd.Parameters.AddWithValue("@vEFTCHECKNO2", RefundBO.Eftcheckno2);
            cmd.Parameters.AddWithValue("@vEFTCHECKTIME2", RefundBO.Eftchecktime2);
            cmd.Parameters.AddWithValue("@vREFUNDEDAMT2", RefundBO.Refundedamt2);
            cmd.Parameters.AddWithValue("@vREFUNDEDST2", RefundBO.Refundedst2);
            cmd.Parameters.AddWithValue("@vREFUNDCONFREM2", RefundBO.Refundconfrem2);
            cmd.Parameters.AddWithValue("@vREFUNDCONFBY2", RefundBO.Refundconfby2);
            cmd.Parameters.AddWithValue("@vREFUNDCONFTIME2", RefundBO.Refundconftime2);
            cmd.Parameters.AddWithValue("@vREFUNDTSTATUS2", RefundBO.Refundtstatus2);
            cmd.Parameters.AddWithValue("@vrefno", RefundBO.Refno);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (cmd != null) { cmd.Dispose(); }
        }
    }

    public void UpdatefundDetails2(EPaymentRefundBO RefundBO)
    {
        OleDbCommand cmd = null;
        string sql = "";
        try
        {
            sql = "UPDATE payer_eftrefund set BANKCODE=?,EFTCHECKNO=?,EFTCHECKTIME=CONVERT(datetime,?,103),REFUNDEDAMT=?,REFUNDEDST=?,REFUNDCONFREM=?,REFUNDCONFBY=?,REFUNDCONFTIME=CONVERT(datetime,?,103),REFUNDTSTATUS=?,BANKCODE2=?,EFTCHECKNO2=?,EFTCHECKTIME2=CONVERT(datetime,?,103),REFUNDEDAMT2=?,REFUNDEDST2=?,REFUNDCONFREM2=?,REFUNDCONFBY2=?,REFUNDCONFTIME2=CONVERT(datetime,?,103),REFUNDTSTATUS2=? where refno=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vBANKCODE", RefundBO.Bankcode);
            cmd.Parameters.AddWithValue("@vEFTCHECKNO", RefundBO.Eftcheckno);
            cmd.Parameters.AddWithValue("@vEFTCHECKTIME", RefundBO.Eftchecktime);
            cmd.Parameters.AddWithValue("@vREFUNDEDAMT", RefundBO.Refundedamt);
            cmd.Parameters.AddWithValue("@vREFUNDEDST", RefundBO.Refundedst);
            cmd.Parameters.AddWithValue("@vREFUNDCONFREM", RefundBO.Refundconfrem);
            cmd.Parameters.AddWithValue("@vREFUNDCONFBY", RefundBO.Refundconfby);
            cmd.Parameters.AddWithValue("@vREFUNDCONFTIME", RefundBO.Refundconftime);
            cmd.Parameters.AddWithValue("@vREFUNDTSTATUS", RefundBO.Refundtstatus);
            cmd.Parameters.AddWithValue("@vBANKCODE3", RefundBO.Bankcode3);
            cmd.Parameters.AddWithValue("@vEFTCHECKNO3", RefundBO.Eftcheckno3);
            cmd.Parameters.AddWithValue("@vEFTCHECKTIME3", RefundBO.Eftchecktime3);
            cmd.Parameters.AddWithValue("@vREFUNDEDAMT3", RefundBO.Refundedamt3);
            cmd.Parameters.AddWithValue("@vREFUNDEDST3", RefundBO.Refundedst3);
            cmd.Parameters.AddWithValue("@vREFUNDCONFREM3", RefundBO.Refundconfrem3);
            cmd.Parameters.AddWithValue("@vREFUNDCONFBY3", RefundBO.Refundconfby3);
            cmd.Parameters.AddWithValue("@vREFUNDCONFTIME3", RefundBO.Refundconftime3);
            cmd.Parameters.AddWithValue("@vREFUNDTSTATUS3", RefundBO.Refundtstatus3);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (cmd != null) { cmd.Dispose(); }
        }
    }

    public void UpdatefundDetails3(EPaymentRefundBO RefundBO)
    {
        OleDbCommand cmd = null;
        string sql = "";
        try
        {
            sql = "UPDATE payer_eftrefund set BANKCODE=?,EFTCHECKNO=?,EFTCHECKTIME=CONVERT(datetime,?,103),REFUNDEDAMT=?,REFUNDEDST=?,REFUNDCONFREM=?,REFUNDCONFBY=?,REFUNDCONFTIME=CONVERT(datetime,?,103),REFUNDTSTATUS=?,BANKCODE4=?,EFTCHECKNO4=?,EFTCHECKTIME4=CONVERT(datetime,?,103),REFUNDEDAMT4=?,REFUNDEDST4=?,REFUNDCONFREM4=?,REFUNDCONFBY4=?,REFUNDCONFTIME4=CONVERT(datetime,?,103),REFUNDTSTATUS4=? where refno=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vBANKCODE", RefundBO.Bankcode);
            cmd.Parameters.AddWithValue("@vEFTCHECKNO", RefundBO.Eftcheckno);
            cmd.Parameters.AddWithValue("@vEFTCHECKTIME", RefundBO.Eftchecktime);
            cmd.Parameters.AddWithValue("@vREFUNDEDAMT", RefundBO.Refundedamt);
            cmd.Parameters.AddWithValue("@vREFUNDEDST", RefundBO.Refundedst);
            cmd.Parameters.AddWithValue("@vREFUNDCONFREM", RefundBO.Refundconfrem);
            cmd.Parameters.AddWithValue("@vREFUNDCONFBY", RefundBO.Refundconfby);
            cmd.Parameters.AddWithValue("@vREFUNDCONFTIME", RefundBO.Refundconftime);
            cmd.Parameters.AddWithValue("@vREFUNDTSTATUS", RefundBO.Refundtstatus);
            cmd.Parameters.AddWithValue("@vBANKCODE4", RefundBO.Bankcode4);
            cmd.Parameters.AddWithValue("@vEFTCHECKNO4", RefundBO.Eftcheckno4);
            cmd.Parameters.AddWithValue("@vEFTCHECKTIME4", RefundBO.Eftchecktime4);
            cmd.Parameters.AddWithValue("@vREFUNDEDAMT4", RefundBO.Refundedamt4);
            cmd.Parameters.AddWithValue("@vREFUNDEDST4", RefundBO.Refundedst4);
            cmd.Parameters.AddWithValue("@vREFUNDCONFREM4", RefundBO.Refundconfrem4);
            cmd.Parameters.AddWithValue("@vREFUNDCONFBY4", RefundBO.Refundconfby4);
            cmd.Parameters.AddWithValue("@vREFUNDCONFTIME4", RefundBO.Refundconftime4);
            cmd.Parameters.AddWithValue("@vREFUNDTSTATUS4", RefundBO.Refundtstatus4);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (cmd != null) { cmd.Dispose(); }
        }
    }

    public void UpdatefundDetails4(EPaymentRefundBO RefundBO)
    {
        OleDbCommand cmd = null;
        string sql = "";
        try
        {
            sql = "UPDATE payer_eftrefund set BANKCODE=?,EFTCHECKNO=?,EFTCHECKTIME=CONVERT(datetime,?,103),REFUNDEDAMT=?,REFUNDEDST=?,REFUNDCONFREM=?,REFUNDCONFBY=?,REFUNDCONFTIME=CONVERT(datetime,?,103),REFUNDTSTATUS=?,BANKCODE5=?,EFTCHECKNO5=?,EFTCHECKTIME5=CONVERT(datetime,?,103),REFUNDEDAMT5=?,REFUNDEDST5=?,REFUNDCONFREM5=?,REFUNDCONFBY5=?,REFUNDCONFTIME5=CONVERT(datetime,?,103),REFUNDTSTATUS5=? where refno=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vBANKCODE", RefundBO.Bankcode);
            cmd.Parameters.AddWithValue("@vEFTCHECKNO", RefundBO.Eftcheckno);
            cmd.Parameters.AddWithValue("@vEFTCHECKTIME", RefundBO.Eftchecktime);
            cmd.Parameters.AddWithValue("@vREFUNDEDAMT", RefundBO.Refundedamt);
            cmd.Parameters.AddWithValue("@vREFUNDEDST", RefundBO.Refundedst);
            cmd.Parameters.AddWithValue("@vREFUNDCONFREM", RefundBO.Refundconfrem);
            cmd.Parameters.AddWithValue("@vREFUNDCONFBY", RefundBO.Refundconfby);
            cmd.Parameters.AddWithValue("@vREFUNDCONFTIME", RefundBO.Refundconftime);
            cmd.Parameters.AddWithValue("@vREFUNDTSTATUS", RefundBO.Refundtstatus);
            cmd.Parameters.AddWithValue("@vBANKCODE5", RefundBO.Bankcode5);
            cmd.Parameters.AddWithValue("@vEFTCHECKNO5", RefundBO.Eftcheckno5);
            cmd.Parameters.AddWithValue("@vEFTCHECKTIME5", RefundBO.Eftchecktime5);
            cmd.Parameters.AddWithValue("@vREFUNDEDAMT5", RefundBO.Refundedamt5);
            cmd.Parameters.AddWithValue("@vREFUNDEDST5", RefundBO.Refundedst5);
            cmd.Parameters.AddWithValue("@vREFUNDCONFREM5", RefundBO.Refundconfrem5);
            cmd.Parameters.AddWithValue("@vREFUNDCONFBY5", RefundBO.Refundconfby5);
            cmd.Parameters.AddWithValue("@vREFUNDCONFTIME5", RefundBO.Refundconftime5);
            cmd.Parameters.AddWithValue("@vREFUNDTSTATUS5", RefundBO.Refundtstatus5);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (cmd != null) { cmd.Dispose(); }
        }
    }

    public DataTable FillRefundHistory(string refno)
    {
        DataTable dt = null;
        OleDbDataAdapter adpt = null;
        OleDbCommand cmd = null;
        try
        {
            string sql = "select aa.* from(select '1' hid,round(PAIDAMT1,0) netpayble,round(REFUNDEDAMT1,0) REFUNDEDAMT,REFUNDCONFREM1 REFUNDCONFREM,REFUNDCONFBY1 REFUNDCONFBY,REFUNDCONFTIME1 REFUNDCONFTIME,BANKCODE1 BANKCODE,EFTCHECKNO1 EFTCHECKNO,EFTCHECKTIME1 EFTCHECKTIME,REFUNDTSTATUS1 REFUNDTSTATUS from payer_eftrefund where refno=? union select '2' hid,round(PAIDAMT2,0) netpayble,round(REFUNDEDAMT2,0) REFUNDEDAMT,REFUNDCONFREM2 REFUNDCONFREM,REFUNDCONFBY2 REFUNDCONFBY,REFUNDCONFTIME2 REFUNDCONFTIME,BANKCODE2 BANKCODE,EFTCHECKNO2 EFTCHECKNO,EFTCHECKTIME2 EFTCHECKTIME,REFUNDTSTATUS2 REFUNDTSTATUS from payer_eftrefund where refno= ? union select '3' hid,round(PAIDAMT3,0) netpayble,round(REFUNDEDAMT3,0) REFUNDEDAMT,REFUNDCONFREM3 REFUNDCONFREM,REFUNDCONFBY3 REFUNDCONFBY,REFUNDCONFTIME3 REFUNDCONFTIME,BANKCODE3 BANKCODE,EFTCHECKNO3 EFTCHECKNO,EFTCHECKTIME3 EFTCHECKTIME,REFUNDTSTATUS3 REFUNDTSTATUS from payer_eftrefund where refno=? union select '4' hid,round(PAIDAMT4,0) netpayble,round(REFUNDEDAMT4,0) REFUNDEDAMT,REFUNDCONFREM4 REFUNDCONFREM,REFUNDCONFBY4 REFUNDCONFBY,REFUNDCONFTIME4 REFUNDCONFTIME,BANKCODE4 BANKCODE,EFTCHECKNO4 EFTCHECKNO,EFTCHECKTIME4 EFTCHECKTIME,REFUNDTSTATUS4 REFUNDTSTATUS from payer_eftrefund where refno=? union select '5' hid,round(PAIDAMT5,0) netpayble,round(REFUNDEDAMT5,0) REFUNDEDAMT,REFUNDCONFREM5 REFUNDCONFREM,REFUNDCONFBY5 REFUNDCONFBY,REFUNDCONFTIME5 REFUNDCONFTIME,BANKCODE5 BANKCODE,EFTCHECKNO5 EFTCHECKNO,EFTCHECKTIME5 EFTCHECKTIME,REFUNDTSTATUS5 REFUNDTSTATUS from payer_eftrefund where refno= ? )aa where aa.netpayble is not null  order by HID ";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("vREFNO1", refno);
            cmd.Parameters.AddWithValue("vREFNO2", refno);
            cmd.Parameters.AddWithValue("vREFNO3", refno);
            cmd.Parameters.AddWithValue("vREFNO4", refno);
            cmd.Parameters.AddWithValue("vREFNO5", refno);
            adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (adpt != null) { adpt.Dispose(); }
            if (cmd != null) { cmd.Dispose(); }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    #endregion
}
