using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;
using System.Globalization;

/// <summary>
/// Summary description for MemberClaimEPaymentHCDAL
/// </summary>
public class MemberClaimEPaymentHCDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    #endregion

    #region CONSTRUCTOR
    public MemberClaimEPaymentHCDAL()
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
        OleDbCommand cmd = null;
        DataTable Gdt = null;
        OleDbDataAdapter adpt = null;
        string condquery = "";
        string datequery = "";
        int inboxsize = 100;
        string query_main = "";
        try
        {
            if (Provider.Length > 1)
            {
                if (entitytype == "H")
                {
                    condquery = " AND PAYER_CODE=? ";
                }
                else
                {
                    condquery = " AND HOSPITAL_CODE=? ";
                }
            }

            if (searchquery.Length < 5)
            {
                datequery = " AND APPROVE_TIME>GETDATE()-" + inboxsize;
            }

            condquery += condquery1;

            if (entitytype == "H")
            {
                query_main = "select *,mh.HOSPNAME from (SELECT a.*,Convert(varchar(10),APPROVE_TIME,103)+' '+ RIGHT(Convert(varchar,APPROVE_TIME,100),7) CLAIMPROTIME1,b.EFTREFID,b.CANCELTIME,b.CREATIONTIME,Convert(varchar(10),b.CREATIONTIME,103)+' '+ RIGHT(Convert(varchar,b.CREATIONTIME,100),7)CREATIONTIME1,b.CREATEDBY,b.CONFIRMBY,b.CONFIRMTIME,Convert(varchar(10),b.CONFIRMTIME,103)+' '+ RIGHT(Convert(varchar,b.CONFIRMTIME,100),7)CONFIRMTIME1,'N' CHKBOX FROM (SELECT a.*,b.EFTFILEID,ROUND(ST,0) ST,round(CLAIMPROCESSFEE,0)CLAIMPROCESSFEE,ROUND(TDS,0) TDS,ROUND(NETPAYBLE,0) NETPAYBLE,(CASE WHEN b.PAYMENTSTATUS IS NULL THEN 'UNPAID' ELSE b.PAYMENTSTATUS END) STATUS,ROUND(ADVANCEAMT,0) ADVANCEAMT FROM (SELECT a.REFNO,HOSPITAL_CODE ENTITYNAME,CURRENT_STATUS,APPROVE_TIME,ROUND(APPROVED_AMOUNT,0) APPROVED_AMOUNT,ROUND(A.TOTAL_BILL_AMOUNT,0) BILLTOT,HOSPITAL_CODE,PAYER_CODE FROM HC_BILL a WHERE APPROVED_AMOUNT>0  AND HOSPITAL_CODE=? AND (REFNO + CONVERT(VARCHAR,HID)) IN (SELECT REFNO + CONVERT(VARCHAR,MAX(HID)) FROM HC_BILL GROUP BY REFNO)" + datequery + ") a  LEFT OUTER JOIN HC_PAYER_EFTDATA b ON(a.REFNO=b.REFNO) WHERE ADVPAYMENTSTATUS <>'UNPAID' OR ADVPAYMENTSTATUS is null) a  LEFT OUTER JOIN HC_PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID))r1 left outer join MASTERHOSPITAL MH on r1.HOSPITAL_CODE=mh.HOSPCODE where refno is not null " + condquery + searchquery;
            }
            else
            {
                query_main = "select *,mh.HOSPNAME from(SELECT a.*,Convert(varchar(10),APPROVE_TIME,103)+' '+ RIGHT(Convert(varchar,APPROVE_TIME,100),7) CLAIMPROTIME1,b.EFTREFID,b.CANCELTIME,b.CREATIONTIME,Convert(varchar(10),b.CREATIONTIME,103)+' '+ RIGHT(Convert(varchar,b.CREATIONTIME,100),7) CREATIONTIME1,b.CREATEDBY,b.CONFIRMBY,b.CONFIRMTIME,Convert(varchar(10),b.CONFIRMTIME,103)+' '+ RIGHT(Convert(varchar,b.CONFIRMTIME,100),7) CONFIRMTIME1,'N' CHKBOX FROM(SELECT a.*,b.EFTFILEID,ROUND(ST,0) ST,round(CLAIMPROCESSFEE,0)CLAIMPROCESSFEE,ROUND(TDS,0) TDS,ROUND(NETPAYBLE,0) NETPAYBLE,(CASE WHEN b.PAYMENTSTATUS IS NULL THEN 'UNPAID' ELSE b.PAYMENTSTATUS END) STATUS,ROUND(ADVANCEAMT,0) ADVANCEAMT FROM( SELECT a.REFNO,HOSPITAL_CODE ENTITYNAME,CURRENT_STATUS,APPROVE_TIME,ROUND(APPROVED_AMOUNT,0) APPROVED_AMOUNT,ROUND(a.TOTAL_BILL_AMOUNT,0) BILLTOT,HOSPITAL_CODE,PAYER_CODE FROM HC_BILL a WHERE  APPROVED_AMOUNT>0  AND PAYER_CODE=? AND (a.REFNO + CONVERT(VARCHAR,a.HID)) IN (SELECT REFNO + CONVERT(VARCHAR,MAX(HID)) FROM HC_BILL GROUP BY REFNO)" + datequery + " ) a  LEFT OUTER JOIN HC_PAYER_EFTDATA b ON(a.refno=b.refno) where ADVPAYMENTSTATUS <>'UNPAID' OR ADVPAYMENTSTATUS is null) a  LEFT OUTER JOIN HC_PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID))r1 left outer join MASTERHOSPITAL MH on r1.HOSPITAL_CODE=mh.HOSPCODE where refno is not null " + condquery + searchquery;
            }

            cmd = new OleDbCommand(query_main, conn);
            cmd.Parameters.AddWithValue("ventitycode", entitycode);

            if (Provider.Length > 1)
            {
                cmd.Parameters.AddWithValue("HOSPITAL_CODE", Provider);
            }
            if (searchquery.Length > 5)
            {
                if (isShowBtnEFT)
                {
                    cmd.Parameters.AddWithValue("vsearchstr1", searchstr);
                    cmd.Parameters.AddWithValue("vsearchstr2", searchstr);
                    cmd.Parameters.AddWithValue("vsearchstr3", searchstr);
                    cmd.Parameters.AddWithValue("vsearchstr4", searchstr);
                    cmd.Parameters.AddWithValue("vsearchstr5", searchstr);
                    cmd.Parameters.AddWithValue("vsearchstr6", searchstr);
                }
                else
                {
                    if ((searchstr.Length == 10) && searchstr.Contains("/"))
                    {
                        cmd.Parameters.AddWithValue("vsearchstr1", searchstr);
                        cmd.Parameters.AddWithValue("vsearchstr2", searchstr);
                        cmd.Parameters.AddWithValue("vsearchstr3", searchstr);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("vsearchstr1", searchstr);
                        cmd.Parameters.AddWithValue("vsearchstr2", searchstr);
                        cmd.Parameters.AddWithValue("vsearchstr3", searchstr);
                        cmd.Parameters.AddWithValue("vsearchstr4", searchstr);
                        cmd.Parameters.AddWithValue("vsearchstr5", searchstr);
                        cmd.Parameters.AddWithValue("vsearchstr6", searchstr);
                    }
                }
            }

            adpt = new OleDbDataAdapter(cmd);
            cmd.CommandTimeout = 300;
            Gdt = new DataTable();
            adpt.Fill(Gdt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return Gdt;
    }

    public DataTable FillMemberBankAccountInfo(string entitycode, string refnos)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataTable EftdDt = null;
        try
        {
            string query_main = "SELECT ROW_NUMBER() OVER (ORDER BY REFNO) AS 'SLNO',IFSCCODE,ACCTYPEID,ACCNO,BENEFICIARY,HNO,STREET,LOC,AREACODE,NETPAYBLE,REFNO +': '+ HOSPITAL_CODE,STATUS,REFNO,HOSPITAL_CODE FROM (SELECT ROW_NUMBER() OVER (ORDER BY REFNO) AS 'SLNO',IFSCCODE,ACCTYPEID,ACCNO,BENEFICIARY,HNO,STREET,LOC,AREACODE,NETPAYBLE,'VALID' STATUS,(CASE WHEN ACCNO IS NULL THEN 1 ELSE 0 END) ORDERDATA,REFNO,HOSPITAL_CODE FROM (SELECT a.REFNO,HOSPITAL_CODE,ROUND(NETPAYBLE,0) NETPAYBLE FROM HC_BILL a,HC_PAYER_EFTDATA c WHERE a.REFNO=c.REFNO AND APPROVE_TIME>0 AND a.PAYER_CODE=? AND EFTFILEID IS NULL and a.REFNO IN(" + refnos + ") AND (a.REFNO + CONVERT(VARCHAR,a.HID)) IN (SELECT REFNO + CONVERT(VARCHAR,MAX(HID)) FROM HC_BILL GROUP BY REFNO)) a LEFT OUTER JOIN (SELECT IFSCCODE,ACCTYPEID,ACCNO,BENEFICIARY,PROVIDERCODE,HNO,STREET,LOC,AREACODE,ENTITYNAME  FROM HC_PROVIDER_BANK a,HSENTITY_VIEW b WHERE a.PROVIDERCODE=b.ENTITYCODE AND a.PAYERCODE=?) b ON b.PROVIDERCODE=a.HOSPITAL_CODE)AK ORDER BY ORDERDATA ASC";
            cmd = new OleDbCommand(query_main, conn);
            cmd.Parameters.AddWithValue("vTPACODE", entitycode);
            cmd.Parameters.AddWithValue("vPAYERCODE", entitycode);
            adpt = new OleDbDataAdapter(cmd);
            EftdDt = new DataTable();
            adpt.Fill(EftdDt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return EftdDt;
    }
    #endregion

    #region MIS
    public DataTable GenerateMIS(string entitycode, string entitytype, string provider, string TPAZone, string status, string district, string calender1, string calender2)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter ada = null;
        DataTable gdt = null;
        string dateQuery = "";
        string query = "";
        string condition = "";
        CultureInfo cul;
        DateTime todate;
        DateTime fromdate;
        try
        {
            gdt = new DataTable();
            cul = new CultureInfo("ru-RU");
            todate = new DateTime();
            fromdate = new DateTime();
            if (provider.Length > 0)
            {
                if (entitytype == "H")
                {
                    condition += " AND a.PAYER_CODE=? ";
                }
                else
                {
                    condition += " AND a.HOSPITAL_CODE=? ";
                }
            }
            if (TPAZone.Length > 0)
            {
                condition += " AND HOSPITAL_ZONE=? ";
            }
            if (status.Length > 0)
            {
                condition += " AND STATUS=? ";
            }
            if (entitytype == "T")
            {
                if (district.Length > 0)
                {
                    condition += " AND HC_DISTRICT=? ";
                }
            }
            if (calender1.Length > 0 && calender2.Length > 0)
            {
                dateQuery = @" and a.APPROVE_TIME between convert(datetime,?,103) and  convert(datetime,?,103)+1 ";
            }
            else
            {
                dateQuery = "  and a.APPROVE_TIME >GETDATE()-15 ";
            }
            if (entitytype == "H")
            {
                query = "SELECT a.*,(CASE WHEN b.STATUS IS NULL THEN 'UNPAID' ELSE b.STATUS END) STATUS,(CONVERT(varchar,APPROVE_TIME,103)+ ' ' + right(CONVERT(varchar,APPROVE_TIME,100),7))CLAIMPROTIME1,b.CREATIONTIME,(CONVERT(varchar,CREATIONTIME,103)+ ' ' + right(CONVERT(varchar,CREATIONTIME,100),7))CREATIONTIME1,(CONVERT(varchar,CONFIRMTIME,103)+ ' ' + right(CONVERT(varchar,CONFIRMTIME,100),7))CONFIRMTIME1,  CONVERT(varchar(6), DATEDIFF(second,APPROVE_TIME,CREATIONTIME)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,APPROVE_TIME,CREATIONTIME) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,APPROVE_TIME,CREATIONTIME) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,APPROVE_TIME,CREATIONTIME) % 60), 2)timediff,''timediff1,b.CREATEDBY,b.CONFIRMBY,b.CONFIRMTIME FROM (SELECT a.REFNO, ENTITYNAME,HOSPITAL_ZONE,TOTAL_BILL_AMOUNT,APPROVED_AMOUNT,round(ST,0)ST,round(TDS,0) TDS,round(NETPAYBLE,0) NETPAYBLE,APPROVE_TIME,a.HOSPITAL_CODE,a.PAYER_CODE,b.EFTFILEID,HC_DISTRICT FROM (SELECT a.REFNO,c.ENTITYNAME ,HOSPITAL_ZONE,TOTAL_BILL_AMOUNT,APPROVED_AMOUNT,a.APPROVE_TIME,a.HOSPITAL_CODE,a.PAYER_CODE,HC_DISTRICT	FROM HC_BILL a LEFT OUTER JOIN HC_SCHEDULE b on a.REFNO = b.REFNO LEFT OUTER JOIN POWER_ENTITYVIEW c ON c.ENTITYCODE = a.PAYER_CODE WHERE (a.REFNO + CONVERT(VARCHAR,a.HID)) IN (SELECT REFNO + CONVERT(VARCHAR,MAX(HID)) FROM HC_BILL GROUP BY REFNO) AND (b.REFNO + CONVERT(VARCHAR,b.HID)) IN (SELECT REFNO + CONVERT(VARCHAR,MAX(HID)) FROM HC_SCHEDULE GROUP BY REFNO)	  AND a.APPROVED_AMOUNT > 0 AND a.HOSPITAL_CODE = ?) a LEFT OUTER JOIN HC_PAYER_EFTDATA b ON(a.refno=b.refno)) a  LEFT OUTER JOIN HC_PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID) WHERE refno IS NOT NULL " + condition + " " + dateQuery + " ORDER BY APPROVE_TIME DESC";
            }
            else
            {
                query = "SELECT a.*,(CASE WHEN b.STATUS IS NULL THEN 'UNPAID' ELSE b.STATUS END) STATUS,(CONVERT(varchar,APPROVE_TIME,103)+ ' ' + right(CONVERT(varchar,APPROVE_TIME,100),7))APPROVE_TIME1,b.CREATIONTIME,(CONVERT(varchar,CREATIONTIME,103)+ ' ' + right(CONVERT(varchar,CREATIONTIME,100),7))CREATIONTIME1,(CONVERT(varchar,CONFIRMTIME,103)+ ' ' + right(CONVERT(varchar,CONFIRMTIME,100),7))CONFIRMTIME1,  CONVERT(varchar(6), DATEDIFF(second,APPROVE_TIME,CREATIONTIME)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,APPROVE_TIME,CREATIONTIME) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,APPROVE_TIME,CREATIONTIME) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,APPROVE_TIME,CREATIONTIME) % 60), 2) timediff,''timediff1,b.CREATEDBY,b.CONFIRMBY,b.CONFIRMTIME FROM (SELECT a.REFNO,HOSPITAL_NAME ENTITYNAME,HOSPITAL_ZONE,TOTAL_BILL_AMOUNT,APPROVED_AMOUNT,round(ST,0)ST,round(TDS,0) TDS,round(NETPAYBLE,0) NETPAYBLE,APPROVE_TIME,a.HOSPITAL_CODE,a.PAYER_CODE,b.EFTFILEID,HC_DISTRICT FROM (SELECT a.REFNO REFNO,c.ENTITYNAME HOSPITAL_NAME,HOSPITAL_ZONE,a.TOTAL_BILL_AMOUNT,a.APPROVED_AMOUNT,a.APPROVE_TIME,a.HOSPITAL_CODE,a.PAYER_CODE,HC_DISTRICT FROM HC_BILL a LEFT OUTER JOIN HC_SCHEDULE b ON a.REFNO = b.REFNO LEFT OUTER JOIN POWER_ENTITYVIEW c ON c.ENTITYCODE = a.HOSPITAL_CODE WHERE a.APPROVED_AMOUNT>0 AND a.PAYER_CODE=? AND (a.REFNO + CONVERT(VARCHAR,a.HID)) IN (SELECT REFNO + CONVERT(VARCHAR,MAX(HID)) FROM HC_BILL GROUP BY REFNO) AND (b.REFNO + CONVERT(VARCHAR,b.HID)) IN (SELECT REFNO + CONVERT(VARCHAR,MAX(HID)) FROM HC_SCHEDULE GROUP BY REFNO)) a LEFT OUTER JOIN HC_PAYER_EFTDATA b ON(a.refno=b.refno)) a LEFT OUTER JOIN HC_PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID) WHERE refno IS NOT NULL " + condition + " " + dateQuery + " ORDER BY APPROVE_TIME DESC";
            }
            cmd = new OleDbCommand(query, conn);
            cmd.Parameters.AddWithValue("ventitycode", entitycode);
            //cmd.Parameters.AddWithValue("ventitycode", entitycode); Bipin commented this on 10th Oct

            if (provider.Length > 0)
            {
                cmd.Parameters.AddWithValue("vhospcode", provider);
            }
            if (TPAZone.Length > 0)
            {
                cmd.Parameters.AddWithValue("vtpazone", TPAZone);
            }
            if (status.Length > 0)
            {
                cmd.Parameters.AddWithValue("vstaus", status);
            }
            if (entitytype == "T")
            {
                if (district.Length > 0)
                {
                    cmd.Parameters.AddWithValue("vDdlDistrict", district);
                }
            }
            if (calender1.Length > 0 && calender2.Length > 0)
            {
                if (DateTime.TryParse(calender1, cul, DateTimeStyles.None, out todate) && DateTime.TryParse(calender2, cul, DateTimeStyles.None, out fromdate))
                {
                    cmd.Parameters.AddWithValue("@fromparam", todate);
                    cmd.Parameters.AddWithValue("@tillparam", fromdate);
                }
            }
            ada = new OleDbDataAdapter(cmd);
            ada.Fill(gdt);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (ada != null) ada.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return gdt;
    }
    #endregion

    #region COMMENTED
    /*
    #region ADVANCE PAYMENT
    public DataTable FillAdvanceBankAccountInfo(string entitycode, string refnos)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataTable EftdDt = null;
        try
        {
            string query_main = " select ROW_NUMBER() OVER (ORDER BY REFNO) AS 'SLNO',IFSCCODE,ACCTYPEID,ACCNO,BENEFICIARY,HNO,STREET,LOC,AREACODE,'' NETPAYBLE,REFNO+': '+PR_NAME,'VALID' STATUS,REFNO,HOSPCODE,HOSPNAME,ST,TDS,'' HISTORYID,'' BILLAMT,'' PAYAMT,'' TOTALST,'' TOTALTDS,'' TOTALNETPAYABLE from(select a.REFNO,PR_NAME,HOSPCODE,ST+(ST*EDUCESS/100)+(ST*OTHERCESS/100) ST,(case when TAXEXEMPT='Y' then 0 else (case when PANNO is null then TDSWITHOUTPAN else TDSWITHPAN end) END) TDS from ( select a.*,PANNO,FROMDATE,TODATE,(case when b.TAXEXEMPT='Y' then  (case when CLAIMSUBTIME>=FROMDATE AND CLAIMSUBTIME<=TODATE THEN 'Y' else 'N' end)  else 'N' end) TAXEXEMPT from (select a.REFNO,a.PR_NAME,HOSPCODE,dateadd(dd,0, datediff(dd,0, h.CLAIMSUBTIME)) CLAIMSUBTIME from claimshistorytable h, patientinfodetails a, tpadetails b where b.refno=h.refno and a.refno=h.refno and HISTORYID=1 and TPACODE=? AND a.refno in(" + refnos + ")) a left outer join  (select a.ENTITYCODE,PANNO,FROMDATE,TODATE,TAXEXEMPT from LABSYNC_ENTITIES a left outer join PAYER_TAXEXEMPT b on(a.ENTITYCODE=b.PROVIDERCODE and b.PAYERCODE=?)) b on (a.HOSPCODE=b.ENTITYCODE)) a left outer join payer_tdsmaster b on (a.CLAIMSUBTIME>=FIN_YEAR_FROM and a.CLAIMSUBTIME<=FIN_YEAR_TO) where b.country='India') ab LEFT OUTER JOIN (SELECT IFSCCODE,ACCTYPEID,ACCNO,BENEFICIARY,PROVIDERCODE,HNO,STREET,LOC,AREACODE,ENTITYNAME HOSPNAME  FROM PROVIDER_BANK a,HSENTITY_VIEW b WHERE a.PROVIDERCODE=b.ENTITYCODE AND a.PAYERCODE=?) bc ON ab.HOSPCODE=bc.PROVIDERCODE ";
            cmd = new OleDbCommand(query_main, conn);
            cmd.Parameters.AddWithValue("ventitycode1", entitycode);
            cmd.Parameters.AddWithValue("ventitycode2", entitycode);
            cmd.Parameters.AddWithValue("ventitycode3", entitycode);
            adpt = new OleDbDataAdapter(cmd);
            EftdDt = new DataTable();
            adpt.Fill(EftdDt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
        }
        return EftdDt;
    }

    public DataTable AdvanceFillPaymentData(string searchquery, string condquery1, string entitycode, string entitytype, string Provider, string searchstr)
        {
            OleDbCommand cmd = null;
            DataTable Gdt = null;
            OleDbDataAdapter adpt = null;
            string condquery = "";
            string datequery = "";
            int inboxsize = 100;
            string query_main = "";
            try
            {
                if (Provider.Length > 1)
                {
                    condquery = " AND HOSPCODE=? ";
                }

                if (searchquery.Length < 5)
                {
                    datequery = " AND CLAIMPROTIME>GETDATE()-" + inboxsize;
                }

                condquery += condquery1;

                query_main = "select AK.* from (SELECT a.*,(CONVERT(VARCHAR,CLAIMSUBTIME,103)+' '+RIGHT(CONVERT(VARCHAR,CLAIMSUBTIME,100),7)) CLAIMSUBTIME1,b.EFTREFID,b.CANCELTIME,b.CREATIONTIME,(CONVERT(VARCHAR,b.CREATIONTIME,103)+' '+RIGHT(CONVERT(VARCHAR,b.CREATIONTIME,100),7)) CREATIONTIME1,b.CREATEDBY,b.CONFIRMBY,b.CONFIRMTIME,(CONVERT(VARCHAR,b.CONFIRMTIME,103)+' '+RIGHT(CONVERT(VARCHAR,b.CONFIRMTIME,100),7)) CONFIRMTIME1,'N' CHKBOX FROM (SELECT a.REFNO,PR_NAME,HOSPNAME ENTITYNAME,PR_TPAID,CLAIMSTATUS,CLAIMSUBTIME,ROUND(CLAIMAPPAMOUNT,0) CLAIMAPPAMOUNT,ROUND(b.BILLTOT,0) BILLTOT,HOSPCODE,TPACODE,ROUND(TOTALST,0) ST,ROUND(TOTALTDS,0) TDS,ROUND(TOTALNETPAYABLE,0) NETPAYBLE,LASTPAYMENTSTATUS STATUS,LASTEFTFILEID EFTFILEID,f.HISTORYID,ISNULL(f.HISTORYID,0) HID,ROUND(TOTALPAID,0) TOTALPAID FROM patientinfodetails a,tpadetails c,hospdetails d,EXTENDED_CLAIMS b left outer join PAYER_EFTADVANCE f on(b.refno=f.refno)  WHERE a.refno=b.refno and a.refno=d.refno and a.refno=c.refno AND CLAIM_HIST_TABLE_SZ=b.HID and claimstatus<>'UNSUBMITTED' AND TPACODE=? AND a.refno NOT in(select refno from PAYER_EFTDATA where eftfileid is not null))  a  LEFT OUTER JOIN PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID))Ak where refno is not null" + condquery + searchquery;
                cmd = new OleDbCommand(query_main, conn);
                cmd.Parameters.AddWithValue("ventitycode", entitycode);

                if (Provider.Length > 1)
                {
                    cmd.Parameters.AddWithValue("HOSPCODE", Provider);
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
                }

                adpt = new OleDbDataAdapter(cmd);
                cmd.CommandTimeout = 300;
                Gdt = new DataTable();
                adpt.Fill(Gdt);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (cmd != null)
                {
                    cmd.Dispose();
                }
                if (adpt != null)
                {
                    adpt.Dispose();
                }
            }
            return Gdt;
        }
    #endregion

    #region MULTIPLE PAYMENT
    public DataTable FillMultiplePaymentData(string entitycode, string condquery, string searchquery, string searchstr, int ProvoiderIndex, string Provoider)
    {
        DataTable dt = null;
        OleDbDataAdapter adpt = null;
        OleDbCommand cmd = null;
        try
        {
            string sql = "select aa.* from(SELECT ac.*,(CONVERT(varchar,CLAIMPROTIME,103)+ '' + RIGHT(CONVERT(varchar,CLAIMPROTIME,100),7))CLAIMPROTIME1,b.EFTREFID,b.CANCELTIME,b.CREATIONTIME,(CONVERT(varchar,b.CREATIONTIME,103) + '' +RIGHT(CONVERT(varchar,b.CREATIONTIME,100),7)) CREATIONTIME1,b.CREATEDBY,b.CONFIRMBY,b.CONFIRMTIME,(CONVERT(varchar,b.CONFIRMTIME,103)+ '' +RIGHT(CONVERT(varchar,b.CONFIRMTIME,100),7))CONFIRMTIME1,'N' CHKBOX FROM(SELECT a.REFNO,PR_NAME,HOSPNAME ENTITYNAME,PR_TPAID,CLAIMSTATUS,CLAIMPROTIME,ROUND(CLAIMAPPAMOUNT,0) CLAIMAPPAMOUNT,ROUND(b.BILLTOT,0) BILLTOT,HOSPCODE,TPACODE,ROUND(ISNULL(TOTALST,ST),0) ST,ROUND(ISNULL(TOTALTDS,TDS),0) TDS,ROUND(ISNULL(TOTALNETPAYABLE,NETPAYBLE),0) NETPAYBLE,LASTPAYMENTSTATUS STATUS,LASTEFTFILEID EFTFILEID,ISNULL(f.HISTORYID,1) HISTORYID,ROUND(ST,0) ST1,ROUND(TDS,0) TDS1,ROUND(NETPAYBLE,0) NETPAYBLE1,ROUND((case when TOTALPAID is null then NETPAYBLE else TOTALPAID end),0) TOTALPAID FROM patientinfodetails a,tpadetails c,hospdetails d,EXTENDED_CLAIMS b,PAYER_EFTDATA e left outer join PAYER_EFTMULTIPLE f on(e.refno=f.refno) WHERE a.refno=b.refno and a.refno=c.refno and a.refno=d.refno and a.refno=e.refno AND CLAIM_HIST_TABLE_SZ=b.HID AND PAYMENTSTATUS='PAID' AND TPACODE=?)ac LEFT OUTER JOIN PAYER_EFTFILE b ON(ac.EFTFILEID=b.EFTFILEID))aa where aa.refno is not null" + condquery + searchquery;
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
        }
        return dt;
    }
    #endregion
     */
    #endregion
    #endregion
}
