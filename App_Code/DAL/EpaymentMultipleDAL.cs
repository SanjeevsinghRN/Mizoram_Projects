using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;

/// <summary>
/// Summary description for EpaymentMultipleDAL
/// </summary>
public class EpaymentMultipleDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    #endregion

    #region CONSTRUCTOR
    public EpaymentMultipleDAL()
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
        OleDbDataAdapter adpt = null;
        OleDbCommand cmd = null;
        try
        {
            string sql = "select aa.* from(SELECT ac.*,(CONVERT(varchar,CLAIMPROTIME,103)+ '' + CONVERT(varchar,CLAIMPROTIME,108))CLAIMPROTIME1,b.EFTREFID,b.CANCELTIME,b.CREATIONTIME,(CONVERT(varchar,b.CREATIONTIME,103) + '' + CONVERT(varchar,b.CREATIONTIME,108)) CREATIONTIME1,b.CREATEDBY,b.CONFIRMBY,b.CONFIRMTIME,(CONVERT(varchar,b.CONFIRMTIME,103)+ '' + CONVERT(varchar,b.CONFIRMTIME,103))CONFIRMTIME1,'N' CHKBOX FROM(SELECT a.REFNO,PR_NAME,HOSPNAME ENTITYNAME,PR_TPAID,CLAIMSTATUS,CLAIMPROTIME,ROUND(CLAIMAPPAMOUNT,0) CLAIMAPPAMOUNT,ROUND(b.BILLTOT,0) BILLTOT,HOSPCODE,TPACODE,ROUND(ISNULL(TOTALST,ST),0) ST,ROUND(ISNULL(TOTALTDS,TDS),0) TDS,ROUND(ISNULL(TOTALNETPAYABLE,NETPAYBLE),0) NETPAYBLE,LASTPAYMENTSTATUS STATUS,LASTEFTFILEID EFTFILEID,ISNULL(f.HISTORYID,1) HISTORYID,ROUND(ST,0) ST1,ROUND(TDS,0) TDS1,ROUND(NETPAYBLE,0) NETPAYBLE1,ROUND((case when TOTALPAID is null then NETPAYBLE else TOTALPAID end),0) TOTALPAID FROM patientinfodetails a,tpadetails c,hospdetails d,EXTENDED_CLAIMS b,PAYER_EFTDATA e left outer join PAYER_EFTMULTIPLE f on(e.refno=f.refno) WHERE a.refno=b.refno and a.refno=c.refno and a.refno=d.refno and a.refno=e.refno AND CLAIM_HIST_TABLE_SZ=b.HID AND PAYMENTSTATUS='PAID' AND TPACODE=?)ac LEFT OUTER JOIN PAYER_EFTFILE b ON(ac.EFTFILEID=b.EFTFILEID))aa where aa.refno is not null" + condquery + searchquery;
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("ventitycode", entitycode);
            if (ProvoiderIndex > 0)
            {
                cmd.Parameters.AddWithValue("vHOSPCODE", Provoider);
            }
            if (searchquery.Length > 5)
            {
                if ((searchstr.Length == 10) && searchstr.Contains("/"))
                {
                    cmd.Parameters.AddWithValue("vsearchstr1", searchstr);
                    cmd.Parameters.AddWithValue("vsearchstr2", searchstr);
                    cmd.Parameters.AddWithValue("vsearchstr3", searchstr);
                }
                else
                {
                    cmd.Parameters.AddWithValue("vsearchstr4", searchstr);
                    cmd.Parameters.AddWithValue("vsearchstr5", searchstr);
                    cmd.Parameters.AddWithValue("vsearchstr6", searchstr);
                    cmd.Parameters.AddWithValue("vsearchstr7", searchstr);
                    cmd.Parameters.AddWithValue("vsearchstr5", searchstr);
                    cmd.Parameters.AddWithValue("vsearchstr6", searchstr);
                    cmd.Parameters.AddWithValue("vsearchstr7", searchstr);
                    cmd.Parameters.AddWithValue("vsearchstr6", searchstr);
                    cmd.Parameters.AddWithValue("vsearchstr7", searchstr);
                }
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

    public DataTable FillMultiplePaymentEFTFiles(string entitycode, string condquery, string searchquery, string searchstr)
    {
        DataTable dt = null;
        OleDbDataAdapter adpt = null;
        OleDbCommand cmd = null;
        try
        {
            string sql = "SELECT a.*,ROUND(TOTALAMT,0) TOTALAMT1,(CONVERT(varchar,CREATIONTIME,103)+ ''+ CONVERT(varchar,CREATIONTIME,103)) CREATIONTIME1,(CONVERT(varchar,CONFIRMTIME,103)+ ''+ CONVERT(varchar,CONFIRMTIME,103))CONFIRMTIME1 FROM PAYER_EFTFILE a WHERE PAYMENTTYPE='MULTIPLE' and PAYERCODE=?" + condquery + searchquery;
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("ventitycode", entitycode);           
           
            if (searchquery.Length > 5)       
            {              
                cmd.Parameters.AddWithValue("vsearchstr1", searchstr);
                cmd.Parameters.AddWithValue("vsearchstr2", searchstr);
                cmd.Parameters.AddWithValue("vsearchstr3", searchstr);
                cmd.Parameters.AddWithValue("vsearchstr4", searchstr);
                cmd.Parameters.AddWithValue("vsearchstr5", searchstr);
                cmd.Parameters.AddWithValue("vsearchstr6", searchstr);
                cmd.Parameters.AddWithValue("vsearchstr7", searchstr);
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

    public void cancel_eftmultiple(string Eftfileid, string entitycode, string userid, string confrem)
    {
        OleDbCommand cmd = null;
        try 
        {
            cmd = new OleDbCommand("PAYER_CANCEL_EFTMULTIPLE", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("vEftfileid", Eftfileid);
            cmd.Parameters.AddWithValue("vPAYERCODE", entitycode);
            cmd.Parameters.AddWithValue("vCONFIRMBY", userid);
            cmd.Parameters.AddWithValue("vCONFIRMREM", confrem);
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

    public DataTable eftmultiple(string Entitycode, string refnos)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter Da = null;
        DataTable Dt = null;
        string sql = "";
        try
        {
            Dt = new DataTable();
            sql = "select ROW_NUMBER() OVER (ORDER BY REFNO) AS 'SLNO',IFSCCODE,ACCTYPEID,ACCNO,BENEFICIARY,HNO,STREET,LOC,AREACODE,'' NETPAYBLE,REFNO+': '+PR_NAME,'VALID' STATUS,REFNO,HOSPCODE,HOSPNAME,ST,TDS,'' HISTORYID, '' BILLAMT,'' PAYAMT,'' TOTALST,'' TOTALTDS,'' TOTALNETPAYABLE from(select a.REFNO,PR_NAME, HOSPCODE,ST+(ST*EDUCESS/100)+(ST*OTHERCESS/100) ST,(case when TAXEXEMPT='Y' then 0 else  (case when PANNO is null then TDSWITHOUTPAN else TDSWITHPAN end) END) TDS from  ( select a.*,PANNO,FROMDATE,TODATE,(case when b.TAXEXEMPT='Y' then   (case when CLAIMPROTIME>=FROMDATE AND CLAIMPROTIME<=TODATE THEN 'Y' else 'N' end)  else 'N' end) TAXEXEMPT  from (select a.REFNO,a.PR_NAME,HOSPCODE, dateadd(dd,0, datediff(dd,0, h.CLAIMSUBTIME))CLAIMSUBTIME, dateadd(dd,0, datediff(dd,0, b.CLAIMPROTIME))CLAIMPROTIME  from claimshistorytable h, patientinfodetails a, tpadetails b,payer_eftdata c  where b.refno=h.refno and a.refno=h.refno and h.refno=c.refno and HISTORYID=1 and TPACODE=? and PAYMENTSTATUS='PAID'  AND c.refno in(" + refnos + ")) a  left outer join  (select a.ENTITYCODE,PANNO,FROMDATE,TODATE,TAXEXEMPT from LABSYNC_ENTITIES a  left outer join PAYER_TAXEXEMPT b on(a.ENTITYCODE=b.PROVIDERCODE and b.PAYERCODE=?)) b  on (a.HOSPCODE=b.ENTITYCODE)) a left outer join payer_tdsmaster b on  (a.CLAIMSUBTIME>=FIN_YEAR_FROM and a.CLAIMSUBTIME<=FIN_YEAR_TO) where b.country='India') ab  LEFT OUTER JOIN (SELECT IFSCCODE,ACCTYPEID,ACCNO,BENEFICIARY,PROVIDERCODE,HNO,STREET,LOC, AREACODE,ENTITYNAME HOSPNAME  FROM PROVIDER_BANK a,HSENTITY_VIEW b  WHERE a.PROVIDERCODE=b.ENTITYCODE AND a.PAYERCODE=?) bc ON ab.HOSPCODE=bc.PROVIDERCODE ";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("ventitycode1", Entitycode);
            cmd.Parameters.AddWithValue("ventitycode2", Entitycode);
            cmd.Parameters.AddWithValue("ventitycode3", Entitycode);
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
            if (cmd != null) { cmd.Dispose(); }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return Dt;
    }

    public void ConfirmationYes(string Eftfileid, string entitycode, string userid, string ConfirmTime, string confrem)
    {
        OleDbCommand cmd = null;
        try 
        {
            cmd = new OleDbCommand("PAYER_CONFIRM_EFTMULTIPLE", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("vEftfileid", Eftfileid);
            cmd.Parameters.AddWithValue("vPAYERCODE", entitycode);
            cmd.Parameters.AddWithValue("vCONFIRMBY", userid);
            cmd.Parameters.AddWithValue("vCONFIRMTime", ConfirmTime);
            cmd.Parameters.AddWithValue("vCONFIRMBY", confrem);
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


    public DataTable eftmultipleHisoryData(string status, string refno)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter Da = null;
        DataTable Dt = null;
        string sql = "";
        try
        {
            if (status == "ADVANCE")
            {
                sql = "select aa.* from( select 0 HID,pr_name EFTFILEID,round(CLAIMAPPAMOUNT,0) PAYABLEAMT,0 ST,0 TDS,0 NETPAYBLE,CLAIMSTATUS PAYMENTSTATUS,hospname EFTREFID,null CREATIONTIME,'' CREATEDBY, '' CONFIRMBY,null CONFIRMTIME  from patientinfodetails a,tpadetails b,masterhospital c where a.refno=b.refno and b.hospcode=c.hospcode and a.refno=? UNION select 1 HID,EFTFILEID1 EFTFILEID,round(ADVAMT1,0) PAYABLEAMT,round(ST1,0) ST,round(TDS1,0) TDS,round(NETPAYABLE1,0) NETPAYABLE,ADVSTATUS1 PAYMENTSTATUS,b.EFTREFID,b.CREATIONTIME CREATIONTIME,b.CREATEDBY,b.CONFIRMBY,b.CONFIRMTIME CONFIRMTIME from payer_eftadvance a left outer join payer_eftfile b on(a.EFTFILEID1=b.eftfileid) where refno=? UNION select 2 HID,EFTFILEID2 EFTFILEID,round(ADVAMT2,0) PAYABLEAMT,round(ST2,0) ST,round(TDS2,0) TDS,round(NETPAYABLE2,0) NETPAYABLE,ADVSTATUS2 PAYMENTSTATUS,b.EFTREFID,b.CREATIONTIME CREATIONTIME,b.CREATEDBY,b.CONFIRMBY,b.CONFIRMTIME CONFIRMTIME from payer_eftadvance a left outer join payer_eftfile b on(a.EFTFILEID2=b.eftfileid) where refno=? UNION select 3 HID,EFTFILEID3 EFTFILEID,round(ADVAMT3,0) PAYABLEAMT,round(ST3,0) ST,round(TDS3,0) TDS,round(NETPAYABLE3,0) NETPAYABLE,ADVSTATUS3 PAYMENTSTATUS,b.EFTREFID,b.CREATIONTIME CREATIONTIME,b.CREATEDBY,b.CONFIRMBY,b.CONFIRMTIME CONFIRMTIME from payer_eftadvance a left outer join payer_eftfile b on(a.EFTFILEID3=b.eftfileid) where refno=? UNION select 4 HID,EFTFILEID4 EFTFILEID,round(ADVAMT4,0) PAYABLEAMT,round(ST4,0) ST,round(TDS4,0) TDS,round(NETPAYABLE4,0) NETPAYABLE,ADVSTATUS4 PAYMENTSTATUS,b.EFTREFID,b.CREATIONTIME CREATIONTIME,b.CREATEDBY,b.CONFIRMBY,b.CONFIRMTIME CONFIRMTIME from payer_eftadvance a left outer join payer_eftfile b on(a.EFTFILEID4=b.eftfileid) where refno=? UNION select 5 HID,EFTFILEID5 EFTFILEID,round(ADVAMT5,0) PAYABLEAMT,round(ST5,0) ST,round(TDS5,0) TDS,round(NETPAYABLE5,0) NETPAYABLE,ADVSTATUS5 PAYMENTSTATUS,b.EFTREFID,b.CREATIONTIME CREATIONTIME,b.CREATEDBY,b.CONFIRMBY,b.CONFIRMTIME CONFIRMTIME from payer_eftadvance a left outer join payer_eftfile b on(a.EFTFILEID5=b.eftfileid) where refno=? )aa where NETPAYBLE is not null  order by HID";
            }
            else
            {
                sql = "select aa.* from( select 0 HID,pr_name EFTFILEID,round(CLAIMAPPAMOUNT,0) PAYABLEAMT,0 ST,0 TDS,0 NETPAYBLE,CLAIMSTATUS PAYMENTSTATUS,hospname EFTREFID,null CREATIONTIME,'' CREATEDBY, '' CONFIRMBY,null CONFIRMTIME from patientinfodetails a,tpadetails b,masterhospital c where a.refno=b.refno and b.hospcode=c.hospcode and a.refno=? UNION select 1 HID,a.EFTFILEID,(NETPAYBLE-ST+TDS) PAYABLEAMT,round(ST,0) ST,round(TDS,0)TDS,round(NETPAYBLE,0) NETPAYBLE,PAYMENTSTATUS,b.EFTREFID,b.CREATIONTIME CREATIONTIME,b.CREATEDBY,b.CONFIRMBY,b.CONFIRMTIME CONFIRMTIME from payer_eftdata a left outer join payer_eftfile b on(a.eftfileid=b.eftfileid)where refno=? UNION select 2 HID,EFTFILEID1 EFTFILEID,round(PAYABLEAMT1,0) PAYABLEAMT,round(ST1,0) ST,round(TDS1,0) TDS,round(NETPAYABLE1,0) NETPAYABLE,PAYMENTSTATUS1 PAYMENTSTATUS,b.EFTREFID,b.CREATIONTIME CREATIONTIME,b.CREATEDBY,b.CONFIRMBY,b.CONFIRMTIME CONFIRMTIME from payer_eftmultiple a left outer join payer_eftfile b on(a.EFTFILEID1=b.eftfileid)where refno=? UNION select 3 HID,EFTFILEID2 EFTFILEID,round(PAYABLEAMT2,0) PAYABLEAMT,round(ST2,0) ST,round(TDS2,0) TDS,round(NETPAYABLE2,0) NETPAYABLE,PAYMENTSTATUS2 PAYMENTSTATUS,b.EFTREFID,b.CREATIONTIME CREATIONTIME,b.CREATEDBY,b.CONFIRMBY,b.CONFIRMTIME CONFIRMTIME from payer_eftmultiple a left outer join payer_eftfile b on(a.EFTFILEID2=b.eftfileid) where refno=? UNION select 4 HID,EFTFILEID3 EFTFILEID,round(PAYABLEAMT3,0) PAYABLEAMT,round(ST3,0) ST,round(TDS3,0) TDS,round(NETPAYABLE3,0) NETPAYABLE,PAYMENTSTATUS3 PAYMENTSTATUS,b.EFTREFID,b.CREATIONTIME CREATIONTIME,b.CREATEDBY,b.CONFIRMBY,b.CONFIRMTIME CONFIRMTIME from payer_eftmultiple a left outer join payer_eftfile b on(a.EFTFILEID3=b.eftfileid)where refno=? UNION select 5 HID,EFTFILEID4 EFTFILEID,round(PAYABLEAMT4,0) PAYABLEAMT,round(ST4,0) ST,round(TDS4,0) TDS,round(NETPAYABLE4,0) NETPAYABLE,PAYMENTSTATUS4 PAYMENTSTATUS,b.EFTREFID,b.CREATIONTIME CREATIONTIME,b.CREATEDBY,b.CONFIRMBY,b.CONFIRMTIME CONFIRMTIME from payer_eftmultiple a left outer join payer_eftfile b on(a.EFTFILEID4=b.eftfileid) where refno=? UNION select 6 HID,EFTFILEID5 EFTFILEID,round(PAYABLEAMT5,0) PAYABLEAMT,round(ST5,0) ST,round(TDS5,0) TDS,round(NETPAYABLE5,0) NETPAYABLE,PAYMENTSTATUS5 PAYMENTSTATUS,b.EFTREFID,b.CREATIONTIME CREATIONTIME,b.CREATEDBY,b.CONFIRMBY,b.CONFIRMTIME CONFIRMTIME from payer_eftmultiple a left outer join payer_eftfile b on(a.EFTFILEID5=b.eftfileid)where refno=? )aa where NETPAYBLE is not null order by HID ";
            }        
            
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("vREFNO1", refno);
            cmd.Parameters.AddWithValue("vREFNO2", refno);
            cmd.Parameters.AddWithValue("vREFNO3", refno);
            cmd.Parameters.AddWithValue("vREFNO4", refno);
            cmd.Parameters.AddWithValue("vREFNO5", refno);
            cmd.Parameters.AddWithValue("vREFNO6", refno);
            cmd.Parameters.AddWithValue("vREFNO7", refno);  
            Da = new OleDbDataAdapter(cmd);
            Dt = new DataTable();         
            Da.Fill(Dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }

        finally
        {
            if (Da != null) Da.Dispose();
            if (cmd != null) { cmd.Dispose(); }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return Dt;
    }

    #endregion

}
