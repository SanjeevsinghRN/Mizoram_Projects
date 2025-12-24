using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;
using System.Globalization;
using System.Data.SqlClient;

/// <summary>
/// Summary description for OPMemberClaimEPaymentDAL
/// </summary>
public class OPMemberClaimEPaymentDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    SqlConnection conn1 = new SqlConnection(ConfigurationManager.ConnectionStrings["sqlConn2"].ConnectionString);
    #endregion

    #region CONSTRUCTOR
    public OPMemberClaimEPaymentDAL()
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
        OleDbCommand cmd = null;
        DataTable Gdt = null;
        OleDbDataAdapter adpt = null;
        string condquery = "";
        string datequery = "";
        int inboxsize = 100;
        string query_main = "";
        try
        {
            //condquery1 = " AND HOSPCODE NOT IN ('H_22112') " + condquery1;

            if (Provider.Length > 1)
            {
                if (entitytype == "H")
                {
                    condquery = " AND TPACODE=? ";
                }
                else
                {
                    condquery = " AND HOSPCODE=? ";
                }
            }
            //Added by Nithya on 22/1/2015 - Zone Filtration
            if (Zone.Length > 1)
            {
                condquery = " AND TPAZONE=? ";
            }
            if (searchquery.Length < 5)
            {
                datequery = " AND CLAIMPROTIME>GETDATE()-" + inboxsize;
            }

            if (UserZoneGroupAffEnable != "Y")
            {
                condquery += condquery1;
                if (entitytype == "H")
                {
                    query_main = "select * from(SELECT a.*,Convert(varchar(10),CLAIMPROTIME,103)+' '+ RIGHT(Convert(varchar,CLAIMPROTIME,100),7) CLAIMPROTIME1,b.EFTREFID,b.CANCELTIME,b.CREATIONTIME,Convert(varchar(10),b.CREATIONTIME,103)+' '+ RIGHT(Convert(varchar,b.CREATIONTIME,100),7)CREATIONTIME1,b.CREATEDBY,b.CONFIRMBY,b.CONFIRMTIME,Convert(varchar(10),b.CONFIRMTIME,103)+' '+ RIGHT(Convert(varchar,b.CONFIRMTIME,100),7)CONFIRMTIME1,'N' CHKBOX FROM(SELECT a.*,b.EFTFILEID,FLOOR(ST) ST,FLOOR(CLAIMPROCESSFEE)CLAIMPROCESSFEE,FLOOR(TDS) TDS,FLOOR(NETPAYBLE) NETPAYBLE,(CASE WHEN b.PAYMENTSTATUS IS NULL THEN 'UNPAID' WHEN b.PAYMENTSTATUS = 'CANCELLED' THEN 'NEFT RETURN' ELSE b.PAYMENTSTATUS END) STATUS,FLOOR(ADVANCEAMT) ADVANCEAMT,OTHER_DEDUCTION_AMT  FROM( SELECT a.REFNO,PR_NAME,DCNAME ENTITYNAME,PR_TPAID,CLAIMSTATUS,CLAIMPROTIME,FLOOR(CLAIMAPPAMOUNT) CLAIMAPPAMOUNT,FLOOR(b.BILLTOT) BILLTOT,DCCODE HOSPCODE,TPACODE,TPAZONE,d.PACKAGE_PRO,d.PACKAGE_RATE,p.PACKAGE_PROC2,p.PACKAGE_RATE2,p.PACKAGE_PROC3,p.PACKAGE_RATE3,p.PACKAGE_PROC4,p.PACKAGE_RATE4,p.PACKAGE_PROC5,p.PACKAGE_RATE5 FROM OP_patientinfodetails a,OP_tpadetails c,OP_hospdetails d,OP_EXTENDED_CLAIMS b,OP_PPN_PATADDINFO p WHERE a.refno=b.refno and a.refno=c.refno and a.refno=d.refno and a.REFNO=p.REFNO AND CLAIM_HIST_TABLE_SZ=b.HID AND CLAIMAPPAMOUNT>0  AND DCCODE =? " + datequery + " ) a  LEFT OUTER JOIN OP_PAYER_EFTDATA b ON(a.refno=b.refno) where ADVPAYMENTSTATUS <>'UNPAID' OR ADVPAYMENTSTATUS is null) a  LEFT OUTER JOIN OP_PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID))r1 where refno is not null " + condquery + searchquery;
                }
                else
                {
                    if (isClaimsHeadEnable)
                    {
                        query_main = "select * from(SELECT a.*, Convert(varchar(10),CLAIMPROTIME,103)+' '+ RIGHT(Convert(varchar,CLAIMPROTIME,100),7)  CLAIMPROTIME1,b.EFTREFID,b.CANCELTIME,b.CREATIONTIME,Convert(varchar(10),CREATIONTIME,103)+' '+ RIGHT(Convert(varchar,CREATIONTIME,100),7) CREATIONTIME1,b.CREATEDBY,b.CONFIRMBY,b.CONFIRMTIME,Convert(varchar(10),CONFIRMTIME,103)+' '+ RIGHT(Convert(varchar,CONFIRMTIME,100),7) CONFIRMTIME1,'N' CHKBOX FROM (SELECT a.*,b.EFTFILEID,FLOOR(ST) ST,FLOOR(CLAIMPROCESSFEE)CLAIMPROCESSFEE,FLOOR(TDS) TDS,FLOOR(NETPAYBLE) NETPAYBLE,(CASE WHEN b.PAYMENTSTATUS IS NULL THEN 'UNPAID' WHEN b.PAYMENTSTATUS = 'CANCELLED' THEN 'NEFT RETURN' ELSE b.PAYMENTSTATUS END) STATUS,FLOOR(ADVANCEAMT) ADVANCEAMT,OTHER_DEDUCTION_AMT FROM ( SELECT a.REFNO,PR_NAME,DCNAME ENTITYNAME,PR_TPAID,CLAIMSTATUS,CLAIMPROTIME,FLOOR(CLAIMAPPAMOUNT) CLAIMAPPAMOUNT,FLOOR(b.BILLTOT) BILLTOT,DCCODE HOSPCODE,TPACODE,TPAZONE,d.PACKAGE_PRO,d.PACKAGE_RATE,p.PACKAGE_PROC2,p.PACKAGE_RATE2,p.PACKAGE_PROC3,p.PACKAGE_RATE3,p.PACKAGE_PROC4,p.PACKAGE_RATE4,p.PACKAGE_PROC5,p.PACKAGE_RATE5 FROM OP_patientinfodetails a,OP_tpadetails c,OP_hospdetails d,OP_EXTENDED_CLAIMS b,OP_PPN_PATADDINFO p WHERE a.refno=b.refno and a.refno=c.refno and a.refno=d.refno and a.REFNO=p.REFNO AND CLAIM_HIST_TABLE_SZ=b.HID AND CLAIMAPPAMOUNT>0 and CLAIMHEAD_STATUS is not null and  TPACODE=?  " + datequery + ") a  LEFT OUTER JOIN OP_PAYER_EFTDATA b ON(a.refno=b.refno) where ADVPAYMENTSTATUS <>'UNPAID' OR ADVPAYMENTSTATUS is null) a  LEFT OUTER JOIN OP_PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID)) a where refno is not null " + condquery + searchquery;
                    }
                    else
                    {
                        //query_main = "select * from(SELECT a.*,Convert(varchar(10),CLAIMPROTIME,103)+' '+ RIGHT(Convert(varchar,CLAIMPROTIME,100),7) CLAIMPROTIME1,b.EFTREFID,b.CANCELTIME,b.CREATIONTIME,Convert(varchar(10),b.CREATIONTIME,103)+' '+ RIGHT(Convert(varchar,b.CREATIONTIME,100),7) CREATIONTIME1,b.CREATEDBY,b.CONFIRMBY,b.CONFIRMTIME,Convert(varchar(10),b.CONFIRMTIME,103)+' '+ RIGHT(Convert(varchar,b.CONFIRMTIME,100),7) CONFIRMTIME1,'N' CHKBOX FROM(SELECT a.*,b.EFTFILEID,FLOOR(ST) ST,FLOOR(CLAIMPROCESSFEE)CLAIMPROCESSFEE,FLOOR(TDS) TDS,FLOOR(NETPAYBLE) NETPAYBLE,(CASE WHEN b.PAYMENTSTATUS IS NULL THEN 'UNPAID' ELSE b.PAYMENTSTATUS END) STATUS,FLOOR(ADVANCEAMT) ADVANCEAMT FROM( SELECT a.REFNO,PR_NAME,HOSPNAME ENTITYNAME,PR_TPAID,CLAIMSTATUS,CLAIMPROTIME,FLOOR(CLAIMAPPAMOUNT) CLAIMAPPAMOUNT,FLOOR(b.BILLTOT) BILLTOT,HOSPCODE,TPACODE FROM patientinfodetails a,tpadetails c,hospdetails d,EXTENDED_CLAIMS b WHERE a.refno=b.refno and a.refno=c.refno and a.refno=d.refno AND CLAIM_HIST_TABLE_SZ=b.HID AND CLAIMAPPAMOUNT>0  AND TPACODE=? " + datequery + " ) a  LEFT OUTER JOIN PAYER_EFTDATA b ON(a.refno=b.refno) where ADVPAYMENTSTATUS <>'UNPAID' OR ADVPAYMENTSTATUS is null) a  LEFT OUTER JOIN PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID))r1 where refno is not null " + condquery + searchquery;
                        query_main = "select * from(SELECT a.*,Convert(varchar(10),CLAIMPROTIME,103)+' '+ RIGHT(Convert(varchar,CLAIMPROTIME,100),7) CLAIMPROTIME1,b.EFTREFID,b.CANCELTIME,b.CREATIONTIME,Convert(varchar(10),b.CREATIONTIME,103)+' '+ RIGHT(Convert(varchar,b.CREATIONTIME,100),7) CREATIONTIME1,b.CREATEDBY,b.CONFIRMBY,b.CONFIRMTIME,Convert(varchar(10),b.CONFIRMTIME,103)+' '+ RIGHT(Convert(varchar,b.CONFIRMTIME,100),7) CONFIRMTIME1,'N' CHKBOX FROM(SELECT a.*,b.EFTFILEID,FLOOR(ST) ST,FLOOR(CLAIMPROCESSFEE)CLAIMPROCESSFEE,FLOOR(TDS) TDS,FLOOR(NETPAYBLE) NETPAYBLE,(CASE WHEN b.PAYMENTSTATUS IS NULL THEN 'UNPAID' WHEN b.PAYMENTSTATUS = 'CANCELLED' THEN 'NEFT RETURN' ELSE b.PAYMENTSTATUS END) STATUS,FLOOR(ADVANCEAMT) ADVANCEAMT,OTHER_DEDUCTION_AMT FROM( SELECT a.REFNO,PR_NAME,DCNAME ENTITYNAME,PR_TPAID,CLAIMSTATUS,CLAIMPROTIME,FLOOR(CLAIMAPPAMOUNT) CLAIMAPPAMOUNT,b.BILLTOT BILLTOT,DCCODE HOSPCODE,TPACODE,TPAZONE,d.PACKAGE_PRO,d.PACKAGE_RATE,p.PACKAGE_PROC2,p.PACKAGE_RATE2,p.PACKAGE_PROC3,p.PACKAGE_RATE3,p.PACKAGE_PROC4,p.PACKAGE_RATE4,p.PACKAGE_PROC5,p.PACKAGE_RATE5 FROM OP_patientinfodetails a,OP_tpadetails c,OP_hospdetails d,OP_EXTENDED_CLAIMS b,OP_PPN_PATADDINFO p WHERE a.refno=b.refno and a.refno=c.refno and a.refno=d.refno and a.REFNO=p.REFNO AND CLAIM_HIST_TABLE_SZ=b.HID AND CLAIMAPPAMOUNT>0  AND TPACODE=? " + datequery + " ) a  LEFT OUTER JOIN OP_PAYER_EFTDATA b ON(a.refno=b.refno) where ADVPAYMENTSTATUS <>'UNPAID' OR ADVPAYMENTSTATUS is null) a  LEFT OUTER JOIN OP_PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID))r1 where refno is not null " + condquery + searchquery;
                    }
                }
            }
            else
            {
                if (entitytype == "H")
                {

                }
                else
                {
                    if (isClaimsHeadEnable)
                    {
                        query_main = " select *,zu.USERID from (select * from(SELECT a.*, Convert(varchar(10),CLAIMPROTIME,103)+' '+ RIGHT(Convert(varchar,CLAIMPROTIME,100),7)  CLAIMPROTIME1,b.EFTREFID,b.CANCELTIME,b.CREATIONTIME,Convert(varchar(10),CREATIONTIME,103)+' '+ RIGHT(Convert(varchar,CREATIONTIME,100),7) CREATIONTIME1,b.CREATEDBY,b.CONFIRMBY,b.CONFIRMTIME,Convert(varchar(10),CONFIRMTIME,103)+' '+ RIGHT(Convert(varchar,CONFIRMTIME,100),7) CONFIRMTIME1,'N' CHKBOX FROM (SELECT a.*,b.EFTFILEID,FLOOR(ST) ST,FLOOR(CLAIMPROCESSFEE)CLAIMPROCESSFEE,FLOOR(TDS) TDS,FLOOR(NETPAYBLE) NETPAYBLE,(CASE WHEN b.PAYMENTSTATUS IS NULL THEN 'UNPAID' WHEN b.PAYMENTSTATUS = 'CANCELLED' THEN 'NEFT RETURN' ELSE b.PAYMENTSTATUS END) STATUS,FLOOR(ADVANCEAMT) ADVANCEAMT,OTHER_DEDUCTION_AMT FROM ( SELECT a.REFNO,PR_NAME,DCNAME ENTITYNAME,PR_TPAID,CLAIMSTATUS,CLAIMPROTIME,FLOOR(CLAIMAPPAMOUNT) CLAIMAPPAMOUNT,FLOOR(b.BILLTOT) BILLTOT,DCCODE HOSPCODE,TPACODE,TPAZONE,CLAIMHEAD_BY,d.PACKAGE_PRO,d.PACKAGE_RATE,p.PACKAGE_PROC2,p.PACKAGE_RATE2,p.PACKAGE_PROC3,p.PACKAGE_RATE3,p.PACKAGE_PROC4,p.PACKAGE_RATE4,p.PACKAGE_PROC5,p.PACKAGE_RATE5 FROM OP_patientinfodetails a,OP_tpadetails c,OP_hospdetails d,OP_EXTENDED_CLAIMS b,OP_PPN_PATADDINFO p WHERE a.refno=b.refno and a.refno=c.refno and a.refno=d.refno and a.REFNO=p.REFNO AND CLAIM_HIST_TABLE_SZ=b.HID AND CLAIMAPPAMOUNT>0 and CLAIMHEAD_STATUS is not null and  TPACODE=? " + datequery + " ) a  LEFT OUTER JOIN OP_PAYER_EFTDATA b ON(a.refno=b.refno) where ADVPAYMENTSTATUS <>'UNPAID' OR ADVPAYMENTSTATUS is null) a  LEFT OUTER JOIN OP_PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID)) a where refno is not null " + condquery + searchquery + " ) z LEFT OUTER JOIN ZONEGROUPZONEAFFILIATION ZZ on z.TPAZONE=ZZ.ZONENAME LEFT OUTER JOIN ZONEGROUPUSERIDAFFILIATION ZU on ZZ.ZONEGROUPID=ZU.ZONEGROUPID where  zu.USERID=?  and CLAIMHEAD_BY in (select ch.USERID from ZONEGROUPUSERIDAFFILIATION ch inner join LOGINDETAILS u on u.USERID=ch.USERID and ch.ENTITYCODE=u.ENTITYCODE where ch.ZONEGROUPID=zz.ZONEGROUPID and u.USERROLE='Claims Head' and ch.ENTITYCODE=TPACODE) " + condquery1;
                    }
                    else
                    {
                        query_main = " select *,zu.USERID from (select r1.* from(SELECT a.*,Convert(varchar(10),CLAIMPROTIME,103)+' '+ RIGHT(Convert(varchar,CLAIMPROTIME,100),7) CLAIMPROTIME1,b.EFTREFID,b.CANCELTIME,b.CREATIONTIME,Convert(varchar(10),b.CREATIONTIME,103)+' '+ RIGHT(Convert(varchar,b.CREATIONTIME,100),7) CREATIONTIME1,b.CREATEDBY,b.CONFIRMBY,b.CONFIRMTIME,Convert(varchar(10),b.CONFIRMTIME,103)+' '+ RIGHT(Convert(varchar,b.CONFIRMTIME,100),7) CONFIRMTIME1,'N' CHKBOX FROM(SELECT a.*,b.EFTFILEID,FLOOR(ST) ST,FLOOR(CLAIMPROCESSFEE)CLAIMPROCESSFEE,FLOOR(TDS) TDS,FLOOR(NETPAYBLE) NETPAYBLE,(CASE WHEN b.PAYMENTSTATUS IS NULL THEN 'UNPAID' WHEN b.PAYMENTSTATUS = 'CANCELLED' THEN 'NEFT RETURN' ELSE b.PAYMENTSTATUS END) STATUS,FLOOR(ADVANCEAMT) ADVANCEAMT,OTHER_DEDUCTION_AMT FROM( SELECT a.REFNO,PR_NAME,DCNAME ENTITYNAME,PR_TPAID,CLAIMSTATUS,CLAIMPROTIME,FLOOR(CLAIMAPPAMOUNT) CLAIMAPPAMOUNT,b.BILLTOT BILLTOT,DCCODE HOSPCODE,TPACODE,TPAZONE,CLAIMHEAD_BY,d.PACKAGE_PRO,d.PACKAGE_RATE,p.PACKAGE_PROC2,p.PACKAGE_RATE2,p.PACKAGE_PROC3,p.PACKAGE_RATE3,p.PACKAGE_PROC4,p.PACKAGE_RATE4,p.PACKAGE_PROC5,p.PACKAGE_RATE5 FROM OP_patientinfodetails a,OP_tpadetails c,OP_hospdetails d,OP_EXTENDED_CLAIMS b,OP_PPN_PATADDINFO p WHERE a.refno=b.refno and a.refno=c.refno and a.refno=d.refno and a.REFNO=p.REFNO AND CLAIM_HIST_TABLE_SZ=b.HID AND CLAIMAPPAMOUNT>0  AND TPACODE=? " + datequery + " ) a  LEFT OUTER JOIN OP_PAYER_EFTDATA b ON(a.refno=b.refno) where ADVPAYMENTSTATUS <>'UNPAID' OR ADVPAYMENTSTATUS is null) a  LEFT OUTER JOIN OP_PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID))r1 where refno is not null " + condquery + searchquery + " ) z LEFT OUTER JOIN ZONEGROUPZONEAFFILIATION ZZ on z.TPAZONE=ZZ.ZONENAME LEFT OUTER JOIN ZONEGROUPUSERIDAFFILIATION ZU on ZZ.ZONEGROUPID=ZU.ZONEGROUPID where zu.USERID=?  and CLAIMHEAD_BY in (select ch.USERID from ZONEGROUPUSERIDAFFILIATION ch inner join LOGINDETAILS u on u.USERID=ch.USERID and ch.ENTITYCODE=u.ENTITYCODE where ch.ZONEGROUPID=zz.ZONEGROUPID and u.USERROLE='Claims Head' and ch.ENTITYCODE=TPACODE) " + condquery1;
                    }
                }

            }

            cmd = new OleDbCommand(query_main, conn);
            cmd.Parameters.AddWithValue("ventitycode", entitycode);

            if (Provider.Length > 1)
            {
                cmd.Parameters.AddWithValue("HOSPCODE", Provider);
            }
            //Added by Nithya on 21/1/2015 - Zone Filtration
            if (Zone.Length > 1)
            {
                cmd.Parameters.AddWithValue("TPAZONE", Zone);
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
                    cmd.Parameters.AddWithValue("vsearchstr7", searchstr);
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
                        cmd.Parameters.AddWithValue("vsearchstr7", searchstr);
                        cmd.Parameters.AddWithValue("vsearchstr8", searchstr);
                        cmd.Parameters.AddWithValue("vsearchstr9", searchstr);
                    }
                }
            }
            if (UserZoneGroupAffEnable == "Y")
            {
                cmd.Parameters.AddWithValue("vUSERID", UserId);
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

public DataTable FillMemberBankAccountInfo_KMB(string entitycode, string refnos, string eftFileId)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataTable EftdDt = null;
        try
        {
            string eftQry = string.Empty;
            if (!String.IsNullOrEmpty(eftFileId))
            {
                eftQry = "EFTFILEID='" + eftFileId + "'";
            }
            else
            {
                eftQry = "(EFTFILEID IS NULL or EFTFILEID='')";
            }
            //string query_main = "SELECT ROW_NUMBER() OVER (ORDER BY REFNO) AS 'SLNO',IFSCCODE,ACCTYPEID,ACCNO,BENEFICIARY,HNO,STREET,LOC,AREACODE,NETPAYBLE,REFNO +': '+ PR_NAME,STATUS,REFNO,HOSPCODE,HOSPNAME FROM (SELECT ROW_NUMBER() OVER (ORDER BY REFNO) AS 'SLNO',IFSCCODE,ACCTYPEID,ACCNO,BENEFICIARY,HNO,STREET,LOC,AREACODE,NETPAYBLE,PR_NAME,'VALID' STATUS,(CASE WHEN ACCNO IS NULL THEN 1 ELSE 0 END) ORDERDATA,REFNO,HOSPCODE,ENTITYNAME HOSPNAME  FROM (SELECT a.REFNO,PR_NAME,PROVIDERCODE,HOSPCODE,ROUND(NETPAYBLE,0) NETPAYBLE FROM patientinfodetails a,tpadetails b,payer_eftdata c WHERE a.REFNO=b.refno and  a.REFNO=c.refno AND CLAIMAPPAMOUNT>0 AND TPACODE=? AND EFTFILEID IS NULL and a.refno IN(" + refnos + ")) a LEFT OUTER JOIN (SELECT IFSCCODE,ACCTYPEID,ACCNO,BENEFICIARY,PROVIDERCODE,HNO,STREET,LOC,AREACODE,ENTITYNAME  FROM PROVIDER_BANK a,HSENTITY_VIEW b WHERE a.PROVIDERCODE=b.ENTITYCODE AND a.PAYERCODE=?) b ON b.PROVIDERCODE=a.HOSPCODE)AK ORDER BY ORDERDATA ASC ";
            // string query_main = "select a.*,c.hno hno1,c.street street1,c.loc loc1,mh.EMAIL from (SELECT ROW_NUMBER() OVER (ORDER BY REFNO) AS 'SLNO',IFSCCODE,ACCTYPEID,ACCNO,BENEFICIARY,HNO,STREET,LOC,AREACODE,NETPAYBLE,REFNO +': '+ PR_NAME REfName,STATUS,REFNO,HOSPCODE,HOSPNAME,bankcode FROM (SELECT ROW_NUMBER() OVER (ORDER BY REFNO) AS 'SLNO',bankcode,IFSCCODE,ACCTYPEID,ACCNO,BENEFICIARY,HNO,STREET,LOC,AREACODE,NETPAYBLE,PR_NAME,'VALID' STATUS,(CASE WHEN ACCNO IS NULL THEN 1 ELSE 0 END) ORDERDATA,REFNO,HOSPCODE,ENTITYNAME HOSPNAME  FROM (SELECT a.REFNO,PR_NAME,PROVIDERCODE,HOSPCODE,ROUND(NETPAYBLE,0) NETPAYBLE FROM patientinfodetails a,tpadetails b,payer_eftdata c WHERE a.REFNO=b.refno and  a.REFNO=c.refno AND CLAIMAPPAMOUNT>0 AND TPACODE=? AND (EFTFILEID IS NULL or EFTFILEID='')s and a.refno IN(" + refnos + ")) a LEFT OUTER JOIN (SELECT IFSCCODE,ACCTYPEID,ACCNO,BENEFICIARY,PROVIDERCODE,HNO,STREET,LOC,AREACODE,ENTITYNAME,bankcode  FROM PROVIDER_BANK a,HSENTITY_VIEW b WHERE a.PROVIDERCODE=b.ENTITYCODE AND a.PAYERCODE=?) b ON b.PROVIDERCODE=a.HOSPCODE)a)a LEFT OUTER JOIN MASTERBANK c ON (a.BANKCODE=c.entitycode)left outer join MASTERHOSPITAL MH on(a.HOSPCODE=mh.HOSPCODE)";
            // string query_main = "select a.*,c.hno hno1,c.street street1,c.loc loc1,mh.EMAIL from (SELECT ROW_NUMBER() OVER (ORDER BY REFNO) AS 'SLNO',IFSCCODE,ACCTYPEID,ACCNO,BENEFICIARY,HNO,STREET,LOC,AREACODE,NETPAYBLE,REFNO +': '+ PR_NAME REfName,STATUS,REFNO,HOSPCODE,HOSPNAME,bankcode FROM (SELECT ROW_NUMBER() OVER (ORDER BY REFNO) AS 'SLNO',bankcode,IFSCCODE,ACCTYPEID,ACCNO,BENEFICIARY,HNO,STREET,LOC,AREACODE,NETPAYBLE,PR_NAME,'VALID' STATUS,(CASE WHEN ACCNO IS NULL THEN 1 ELSE 0 END) ORDERDATA,REFNO,HOSPCODE,ENTITYNAME HOSPNAME  FROM (SELECT a.REFNO,PR_NAME,PROVIDERCODE,HOSPCODE,ROUND(NETPAYBLE,0) NETPAYBLE FROM patientinfodetails a,tpadetails b,payer_eftdata c WHERE a.REFNO=b.refno and  a.REFNO=c.refno AND CLAIMAPPAMOUNT>0 AND TPACODE=? AND (EFTFILEID IS NULL or EFTFILEID='') and a.refno IN(" + refnos + ")) a LEFT OUTER JOIN (SELECT IFSCCODE,ACCTYPEID,ACCNO,BENEFICIARY,PROVIDERCODE,HNO,STREET,LOC,AREACODE,ENTITYNAME,bankcode  FROM PROVIDER_BANK a,HSENTITY_VIEW b WHERE a.PROVIDERCODE=b.ENTITYCODE AND a.PAYERCODE=?) b ON b.PROVIDERCODE=a.HOSPCODE)a)a LEFT OUTER JOIN MASTERBANK c ON (a.BANKCODE=c.entitycode)left outer join MASTERHOSPITAL MH on(a.HOSPCODE=mh.HOSPCODE)";
            //string query_main = "select a.*,c.hno hno1,c.street street1,c.loc loc1,MD.EMAIL from (SELECT ROW_NUMBER() OVER (ORDER BY REFNO) AS 'SLNO',IFSCCODE,ACCTYPEID,ACCNO,BENEFICIARY,HNO,STREET,LOC,AREACODE,NETPAYBLE,REFNO +': '+ PR_NAME REfName,STATUS,REFNO,HOSPCODE,HOSPNAME,bankcode FROM (SELECT ROW_NUMBER() OVER (ORDER BY REFNO) AS 'SLNO',bankcode,IFSCCODE,ACCTYPEID,ACCNO,BENEFICIARY,HNO,STREET,LOC,AREACODE,NETPAYBLE,PR_NAME,'VALID' STATUS,(CASE WHEN ACCNO IS NULL THEN 1 ELSE 0 END) ORDERDATA,REFNO,DCCODE HOSPCODE,ENTITYNAME HOSPNAME  FROM (SELECT a.REFNO,PR_NAME,PROVIDERCODE,DCCODE HOSPCODE,ROUND(NETPAYBLE,0) NETPAYBLE FROM op_patientinfodetails a,OP_tpadetails b,OP_payer_eftdata c WHERE a.REFNO=b.refno and  a.REFNO=c.refno AND CLAIMAPPAMOUNT>0 AND TPACODE=? AND (EFTFILEID IS NULL or EFTFILEID='') and a.refno IN(" + refnos + ")) a LEFT OUTER JOIN (SELECT IFSCCODE,ACCTYPEID,ACCNO,BENEFICIARY,PROVIDERCODE,HNO,STREET,LOC,AREACODE,ENTITYNAME,bankcode  FROM OP_PROVIDER_BANK a,HSENTITY_VIEW b WHERE a.PROVIDERCODE=b.ENTITYCODE AND a.PAYERCODE=?) b ON b.PROVIDERCODE=a.DCCODE)a)a LEFT OUTER JOIN MASTERBANK c ON (a.BANKCODE=c.entitycode)left outer join MASTERDCLAB MD on(a.HOSPCODE=md.DCLABCODE)";
            string query_main = "select a.refno PARENT_REFNO,a.*,c.hno hno1,c.street street1,c.loc loc1,MD.EMAIL from (SELECT ROW_NUMBER() OVER (ORDER BY REFNO) AS 'SLNO',IFSCCODE,ACCTYPEID,ACCNO,BENEFICIARY,HNO,STREET,LOC,AREACODE,NETPAYBLE,REFNO +': '+ PR_NAME REfName,STATUS,REFNO,HOSPCODE,HOSPNAME,bankcode,CreatedBy FROM (SELECT ROW_NUMBER() OVER (ORDER BY REFNO) AS 'SLNO',bankcode,IFSCCODE,ACCTYPEID,ACCNO,BENEFICIARY,HNO,STREET,LOC,AREACODE,NETPAYBLE,PR_NAME,'VALID' STATUS,(CASE WHEN ACCNO IS NULL THEN 1 ELSE 0 END) ORDERDATA,REFNO,DCCODE HOSPCODE,ENTITYNAME HOSPNAME,CreatedBy  FROM (SELECT a.REFNO,PR_NAME,PROVIDERCODE DCCODE,ROUND(NETPAYBLE,0) NETPAYBLE,d.CreatedBy FROM op_patientinfodetails a,OP_tpadetails b,OP_payer_eftdata c,KMBL_Payment_Response d  WHERE a.REFNO=b.refno and  a.REFNO=c.refno and c.REFNO=d.Refno AND CLAIMAPPAMOUNT>0 AND TPACODE=? AND  a.refno IN(" + refnos + ")) a LEFT OUTER JOIN (SELECT IFSCCODE,ACCTYPEID,ACCNO,BENEFICIARY,PROVIDERCODE,HNO,STREET,LOC,AREACODE,ENTITYNAME,bankcode  FROM OP_PROVIDER_BANK a,HSENTITY_VIEW b WHERE a.PROVIDERCODE=b.ENTITYCODE AND a.PAYERCODE=?) b ON b.PROVIDERCODE=a.DCCODE)a)a LEFT OUTER JOIN MASTERBANK c ON (a.BANKCODE=c.entitycode)left outer join MASTERDCLAB MD on(a.HOSPCODE=md.DCLABCODE)";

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

    //public DataTable FillMemberBankAccountInfo(string entitycode, string refnos, string eftFileId)
    //{
    //    OleDbCommand cmd = null;
    //    OleDbDataAdapter adpt = null;
    //    DataTable EftdDt = null;
    //    try
    //    {
    //        string eftQry = string.Empty;
    //        if(!String.IsNullOrEmpty(eftFileId))
    //        {
    //            eftQry = "EFTFILEID='" + eftFileId + "'";
    //        }
    //        else
    //        {
    //            eftQry = "(EFTFILEID IS NULL or EFTFILEID='')";
    //        }
    //        //string query_main = "SELECT ROW_NUMBER() OVER (ORDER BY REFNO) AS 'SLNO',IFSCCODE,ACCTYPEID,ACCNO,BENEFICIARY,HNO,STREET,LOC,AREACODE,NETPAYBLE,REFNO +': '+ PR_NAME,STATUS,REFNO,HOSPCODE,HOSPNAME FROM (SELECT ROW_NUMBER() OVER (ORDER BY REFNO) AS 'SLNO',IFSCCODE,ACCTYPEID,ACCNO,BENEFICIARY,HNO,STREET,LOC,AREACODE,NETPAYBLE,PR_NAME,'VALID' STATUS,(CASE WHEN ACCNO IS NULL THEN 1 ELSE 0 END) ORDERDATA,REFNO,HOSPCODE,ENTITYNAME HOSPNAME  FROM (SELECT a.REFNO,PR_NAME,PROVIDERCODE,HOSPCODE,ROUND(NETPAYBLE,0) NETPAYBLE FROM patientinfodetails a,tpadetails b,payer_eftdata c WHERE a.REFNO=b.refno and  a.REFNO=c.refno AND CLAIMAPPAMOUNT>0 AND TPACODE=? AND EFTFILEID IS NULL and a.refno IN(" + refnos + ")) a LEFT OUTER JOIN (SELECT IFSCCODE,ACCTYPEID,ACCNO,BENEFICIARY,PROVIDERCODE,HNO,STREET,LOC,AREACODE,ENTITYNAME  FROM PROVIDER_BANK a,HSENTITY_VIEW b WHERE a.PROVIDERCODE=b.ENTITYCODE AND a.PAYERCODE=?) b ON b.PROVIDERCODE=a.HOSPCODE)AK ORDER BY ORDERDATA ASC ";
    //        // string query_main = "select a.*,c.hno hno1,c.street street1,c.loc loc1,mh.EMAIL from (SELECT ROW_NUMBER() OVER (ORDER BY REFNO) AS 'SLNO',IFSCCODE,ACCTYPEID,ACCNO,BENEFICIARY,HNO,STREET,LOC,AREACODE,NETPAYBLE,REFNO +': '+ PR_NAME REfName,STATUS,REFNO,HOSPCODE,HOSPNAME,bankcode FROM (SELECT ROW_NUMBER() OVER (ORDER BY REFNO) AS 'SLNO',bankcode,IFSCCODE,ACCTYPEID,ACCNO,BENEFICIARY,HNO,STREET,LOC,AREACODE,NETPAYBLE,PR_NAME,'VALID' STATUS,(CASE WHEN ACCNO IS NULL THEN 1 ELSE 0 END) ORDERDATA,REFNO,HOSPCODE,ENTITYNAME HOSPNAME  FROM (SELECT a.REFNO,PR_NAME,PROVIDERCODE,HOSPCODE,ROUND(NETPAYBLE,0) NETPAYBLE FROM patientinfodetails a,tpadetails b,payer_eftdata c WHERE a.REFNO=b.refno and  a.REFNO=c.refno AND CLAIMAPPAMOUNT>0 AND TPACODE=? AND (EFTFILEID IS NULL or EFTFILEID='')s and a.refno IN(" + refnos + ")) a LEFT OUTER JOIN (SELECT IFSCCODE,ACCTYPEID,ACCNO,BENEFICIARY,PROVIDERCODE,HNO,STREET,LOC,AREACODE,ENTITYNAME,bankcode  FROM PROVIDER_BANK a,HSENTITY_VIEW b WHERE a.PROVIDERCODE=b.ENTITYCODE AND a.PAYERCODE=?) b ON b.PROVIDERCODE=a.HOSPCODE)a)a LEFT OUTER JOIN MASTERBANK c ON (a.BANKCODE=c.entitycode)left outer join MASTERHOSPITAL MH on(a.HOSPCODE=mh.HOSPCODE)";
    //        // string query_main = "select a.*,c.hno hno1,c.street street1,c.loc loc1,mh.EMAIL from (SELECT ROW_NUMBER() OVER (ORDER BY REFNO) AS 'SLNO',IFSCCODE,ACCTYPEID,ACCNO,BENEFICIARY,HNO,STREET,LOC,AREACODE,NETPAYBLE,REFNO +': '+ PR_NAME REfName,STATUS,REFNO,HOSPCODE,HOSPNAME,bankcode FROM (SELECT ROW_NUMBER() OVER (ORDER BY REFNO) AS 'SLNO',bankcode,IFSCCODE,ACCTYPEID,ACCNO,BENEFICIARY,HNO,STREET,LOC,AREACODE,NETPAYBLE,PR_NAME,'VALID' STATUS,(CASE WHEN ACCNO IS NULL THEN 1 ELSE 0 END) ORDERDATA,REFNO,HOSPCODE,ENTITYNAME HOSPNAME  FROM (SELECT a.REFNO,PR_NAME,PROVIDERCODE,HOSPCODE,ROUND(NETPAYBLE,0) NETPAYBLE FROM patientinfodetails a,tpadetails b,payer_eftdata c WHERE a.REFNO=b.refno and  a.REFNO=c.refno AND CLAIMAPPAMOUNT>0 AND TPACODE=? AND (EFTFILEID IS NULL or EFTFILEID='') and a.refno IN(" + refnos + ")) a LEFT OUTER JOIN (SELECT IFSCCODE,ACCTYPEID,ACCNO,BENEFICIARY,PROVIDERCODE,HNO,STREET,LOC,AREACODE,ENTITYNAME,bankcode  FROM PROVIDER_BANK a,HSENTITY_VIEW b WHERE a.PROVIDERCODE=b.ENTITYCODE AND a.PAYERCODE=?) b ON b.PROVIDERCODE=a.HOSPCODE)a)a LEFT OUTER JOIN MASTERBANK c ON (a.BANKCODE=c.entitycode)left outer join MASTERHOSPITAL MH on(a.HOSPCODE=mh.HOSPCODE)";
    //        //string query_main = "select a.*,c.hno hno1,c.street street1,c.loc loc1,MD.EMAIL from (SELECT ROW_NUMBER() OVER (ORDER BY REFNO) AS 'SLNO',IFSCCODE,ACCTYPEID,ACCNO,BENEFICIARY,HNO,STREET,LOC,AREACODE,NETPAYBLE,REFNO +': '+ PR_NAME REfName,STATUS,REFNO,HOSPCODE,HOSPNAME,bankcode FROM (SELECT ROW_NUMBER() OVER (ORDER BY REFNO) AS 'SLNO',bankcode,IFSCCODE,ACCTYPEID,ACCNO,BENEFICIARY,HNO,STREET,LOC,AREACODE,NETPAYBLE,PR_NAME,'VALID' STATUS,(CASE WHEN ACCNO IS NULL THEN 1 ELSE 0 END) ORDERDATA,REFNO,DCCODE HOSPCODE,ENTITYNAME HOSPNAME  FROM (SELECT a.REFNO,PR_NAME,PROVIDERCODE,DCCODE HOSPCODE,ROUND(NETPAYBLE,0) NETPAYBLE FROM op_patientinfodetails a,OP_tpadetails b,OP_payer_eftdata c WHERE a.REFNO=b.refno and  a.REFNO=c.refno AND CLAIMAPPAMOUNT>0 AND TPACODE=? AND (EFTFILEID IS NULL or EFTFILEID='') and a.refno IN(" + refnos + ")) a LEFT OUTER JOIN (SELECT IFSCCODE,ACCTYPEID,ACCNO,BENEFICIARY,PROVIDERCODE,HNO,STREET,LOC,AREACODE,ENTITYNAME,bankcode  FROM OP_PROVIDER_BANK a,HSENTITY_VIEW b WHERE a.PROVIDERCODE=b.ENTITYCODE AND a.PAYERCODE=?) b ON b.PROVIDERCODE=a.DCCODE)a)a LEFT OUTER JOIN MASTERBANK c ON (a.BANKCODE=c.entitycode)left outer join MASTERDCLAB MD on(a.HOSPCODE=md.DCLABCODE)";
    //        string query_main = "select a.refno PARENT_REFNO,a.*,c.hno hno1,c.street street1,c.loc loc1,MD.EMAIL from (SELECT ROW_NUMBER() OVER (ORDER BY REFNO) AS 'SLNO',IFSCCODE,ACCTYPEID,ACCNO,BENEFICIARY,HNO,STREET,LOC,AREACODE,NETPAYBLE,REFNO +': '+ PR_NAME REfName,STATUS,REFNO,HOSPCODE,HOSPNAME,bankcode FROM (SELECT ROW_NUMBER() OVER (ORDER BY REFNO) AS 'SLNO',bankcode,IFSCCODE,ACCTYPEID,ACCNO,BENEFICIARY,HNO,STREET,LOC,AREACODE,NETPAYBLE,PR_NAME,'VALID' STATUS,(CASE WHEN ACCNO IS NULL THEN 1 ELSE 0 END) ORDERDATA,REFNO,DCCODE HOSPCODE,ENTITYNAME HOSPNAME  FROM (SELECT a.REFNO,PR_NAME,PROVIDERCODE DCCODE,ROUND(NETPAYBLE,0) NETPAYBLE FROM op_patientinfodetails a,OP_tpadetails b,OP_payer_eftdata c WHERE a.REFNO=b.refno and  a.REFNO=c.refno AND CLAIMAPPAMOUNT>0 AND TPACODE=? AND " + eftQry + " and a.refno IN(" + refnos + ")) a LEFT OUTER JOIN (SELECT IFSCCODE,ACCTYPEID,ACCNO,BENEFICIARY,PROVIDERCODE,HNO,STREET,LOC,AREACODE,ENTITYNAME,bankcode  FROM OP_PROVIDER_BANK a,HSENTITY_VIEW b WHERE a.PROVIDERCODE=b.ENTITYCODE AND a.PAYERCODE=?) b ON b.PROVIDERCODE=a.DCCODE)a)a LEFT OUTER JOIN MASTERBANK c ON (a.BANKCODE=c.entitycode)left outer join MASTERDCLAB MD on(a.HOSPCODE=md.DCLABCODE)";

    //        cmd = new OleDbCommand(query_main, conn);
    //        cmd.Parameters.AddWithValue("vTPACODE", entitycode);
    //        cmd.Parameters.AddWithValue("vPAYERCODE", entitycode);
    //        adpt = new OleDbDataAdapter(cmd);
    //        EftdDt = new DataTable();
    //        adpt.Fill(EftdDt);
    //    }
    //    catch (Exception ex)
    //    {
    //        throw ex;
    //    }
    //    finally
    //    {
    //        if (cmd != null)
    //        {
    //            cmd.Dispose();
    //        }
    //        if (adpt != null)
    //        {
    //            adpt.Dispose();
    //        }
    //        if (conn.State != ConnectionState.Closed)
    //        {
    //            conn.Close();
    //        }
    //    }
    //    return EftdDt;
    //}

    public DataTable FillMemberBankAccountInfo(string entitycode, DataTable oedtrefnos, string eftFileId)
    {

        SqlCommand cmd = null;
        SqlDataAdapter sda = null;
        DataTable EftdDt = null;

        try
        {
            cmd = new SqlCommand("GET_op_FillMemberBankAccountInfo", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@vPAYERCODE", entitycode);
            SqlParameter param1 = cmd.Parameters.AddWithValue("@ARR_EFT_REFNOS", SqlDbType.Structured);
            param1.Value = oedtrefnos;
            cmd.CommandTimeout = 1000;
            sda = new SqlDataAdapter(cmd);
            EftdDt = new DataTable();
            sda.Fill(EftdDt);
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
            if (sda != null)
            {
                sda.Dispose();
            }
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return EftdDt;
    }
    public DataTable GenerateMIS(string entitycode, string entitytype, string provider, string TPAZone, string status, string district, string calender1, string calender2, string UserZoneGroupAffEnable, string userid, string userrole)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;
        try
        {
            cmd = new SqlCommand("USP_DC_PAYMENT_MIS", conn1);
            cmd.CommandType = CommandType.StoredProcedure;


            if (entitytype.Length > 0)
            {
                cmd.Parameters.AddWithValue("@entityType", entitytype);
            }
            else
            {
                cmd.Parameters.AddWithValue("@entityType", DBNull.Value);
            }

            if (entitycode.Length > 2)
            {
                cmd.Parameters.AddWithValue("@entityCode", entitycode);
            }
            else
            {
                cmd.Parameters.AddWithValue("@entityCode", DBNull.Value);
            }

            if (provider.Length > 2)
            {
                cmd.Parameters.AddWithValue("@hospCode", provider);
            }
            else
            {
                cmd.Parameters.AddWithValue("@hospCode", DBNull.Value);
            }

            if (district.Length > 2)
            {
                cmd.Parameters.AddWithValue("@city", district);
            }
            else
            {
                cmd.Parameters.AddWithValue("@city", DBNull.Value);
            }

            if (TPAZone.Length > 3)
            {
                cmd.Parameters.AddWithValue("@tpaZone", TPAZone);
            }
            else
            {
                cmd.Parameters.AddWithValue("@tpaZone", DBNull.Value);
            }

            if (status.Length > 3)
            {
                cmd.Parameters.AddWithValue("@status", status);
            }
            else
            {
                cmd.Parameters.AddWithValue("@status", DBNull.Value);
            }

            if (UserZoneGroupAffEnable.Length > 0)
            {
                cmd.Parameters.AddWithValue("@zoneGroupAffiliation", UserZoneGroupAffEnable);
            }
            else
            {
                cmd.Parameters.AddWithValue("@zoneGroupAffiliation", DBNull.Value);
            }

            if (userid.Length > 3)
            {
                cmd.Parameters.AddWithValue("@userId", userid);
            }
            else
            {
                cmd.Parameters.AddWithValue("@userId", DBNull.Value);
            }

            if (userrole.Length > 3)
            {
                cmd.Parameters.AddWithValue("@userrole", userrole);
            }
            else
            {
                cmd.Parameters.AddWithValue("@userrole", DBNull.Value);
            }

            if (calender1.Length > 3)
            {
                cmd.Parameters.AddWithValue("@fromDate", calender1);
            }
            else
            {
                cmd.Parameters.AddWithValue("@fromDate", DBNull.Value);
            }

            if (calender2.Length > 3)
            {
                cmd.Parameters.AddWithValue("@toDate", calender2);
            }
            else
            {
                cmd.Parameters.AddWithValue("@toDate", DBNull.Value);
            }

            cmd.CommandTimeout = 1000;
            da = new SqlDataAdapter(cmd);
            dt = new DataTable();
            da.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (da != null) da.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }
    //public DataTable GenerateMIS(string entitycode, string entitytype, string provider, string TPAZone, string status, string district, string calender1, string calender2, string UserZoneGroupAffEnable, string userid, string userrole)
    //{
    //    OleDbCommand cmd = null;
    //    OleDbDataAdapter ada = null;
    //    DataTable gdt = null;
    //    string dateQuery = "";
    //    string query = string.Empty;
    //    string condition = "";
    //    CultureInfo cul;
    //    DateTime todate;
    //    DateTime fromdate;
    //    try
    //    {
    //        gdt = new DataTable();
    //        cul = new CultureInfo("ru-RU");
    //        todate = new DateTime();
    //        fromdate = new DateTime();
    //        if (provider.Length > 0)
    //        {
    //            if (entitytype == "H")
    //            {
    //                condition += " AND tpacode=? ";
    //            }
    //            else
    //            {
    //                condition += " AND hospcode=? ";
    //            }
    //        }
    //        if (TPAZone.Length > 0)
    //        {
    //            condition += " AND TPAZONE=? ";
    //        }
    //        if (status.Length > 0)
    //        {
    //            if (status.Trim() == "UNPAID")
    //            {
    //                condition += " AND STATUS <> 'PAID'  AND STATUS <> 'CANCELLED' ";
    //            }
    //            else
    //            {
    //                condition += " AND STATUS =? ";
    //            }
    //        }
    //        /*if (entitytype == "T")
    //        {
    //            if (district.Length > 0)
    //            {
    //                condition += " AND CITY=? ";
    //            }
    //        }*/
    //        if (calender1.Length > 0 && calender2.Length > 0)
    //        {
    //            if (status.Equals("PAID"))
    //            {
    //                dateQuery = @" and xa.CONFIRMTIME between convert(datetime,?,103) and  convert(datetime,?,103)+1 ";
    //            }
    //            else if (status.Equals("UNPAID") || status.Equals("") || status.Equals("NEFT RETURN"))
    //            {
    //                dateQuery = @" and xa.CLAIMPROTIME between convert(datetime,?,103) and  convert(datetime,?,103)+1 ";
    //            }
    //        }
    //        else
    //        {
    //            if (status.Equals("PAID"))
    //            {
    //                dateQuery = "  and xa.CONFIRMTIME >GETDATE()-15 ";
    //            }
    //            else if (status.Equals("UNPAID") || status.Equals("") || status.Equals("NEFT RETURN"))
    //            {
    //                dateQuery = "  and xa.CLAIMPROTIME >GETDATE()-15 ";
    //            }
    //        }
    //        if (UserZoneGroupAffEnable != "Y")
    //        {

    //            if (entitytype == "H")
    //            {
    //                //query = "SELECT xa.*,CITY FROM(SELECT a.*,a.PAYMENTSTATUS STATUS,(CONVERT(varchar,CLAIMPROTIME,103)+ ' ' + right(CONVERT(varchar,CLAIMPROTIME,100),7))CLAIMPROTIME1,b.CREATIONTIME,(CONVERT(varchar,CREATIONTIME,103)+ ' ' + right(CONVERT(varchar,CREATIONTIME,100),7))CREATIONTIME1,(CONVERT(varchar,a.CONFIRMTIME,103)+ ' ' + right(CONVERT(varchar,a.CONFIRMTIME,100),7))CONFIRMTIME1,  CONVERT(varchar(6), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 60), 2)timediff,''timediff1,b.CREATEDBY,b.EFTREFID FROM (SELECT a.REFNO,PR_NAME,PR_TPA ENTITYNAME,TPAZONE,PR_TPAID,claimtype,BILLTOT,CLAIMAPPAMOUNT,round(ST,0)ST,round(TDS,0) TDS,round(NETPAYBLE,0) NETPAYBLE,banktrnid,CLAIMPROTIME,hospcode,TPACODE,pr_tpacode,prid,b.EFTFILEID,a.CLAIMSTATUS,b.PAYMENTSTATUS,b.CONFIRMTIME,b.CONFIRMBy ,b.CLAIMPROCESSFEE  FROM ( SELECT a.REFNO,a.PR_NAME,a.PR_TPA ,a.TPAZONE,a.PR_TPAID,claimtype,BILLTOT,CLAIMAPPAMOUNT,CLAIMPROTIME,hospcode,TPACODE,b.pr_tpacode,prid,a.CLAIMSTATUS FROM (SELECT a.REFNO REFNO,PR_NAME,PR_TPA,TPAZONE,PR_TPAID,b.BILLTOT BILLTOT,CLAIMAPPAMOUNT,CLAIMPROTIME,CLAIMSTATUS,hospcode,TPACODE FROM opcommonview a,OP_EXTENDED_CLAIMS b WHERE a.refno=b.refno AND a.CLAIM_HIST_TABLE_SZ=b.HID AND a.CLAIMAPPAMOUNT>0 AND HOSPCODE=? )a  LEFT OUTER JOIN( SELECT REFNO,PR_TPAID prid,claimtype,HOSPCODE pr_tpacode FROM OP_CLAIM_REIMBURSE WHERE HOSPCODE=? )b  ON (a.PR_TPAID=b.prid AND a.HOSPCODE=b.pr_tpacode )) a LEFT OUTER JOIN OP_PAYER_EFTDATA b ON(a.refno=b.refno)) a   LEFT OUTER JOIN OP_PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID) ) xa LEFT OUTER JOIN (SELECT MEMBERID,CITY,ENTITYCODE FROM PAYER_MEMBDEMOGRAPHIC )yz ON(xa.tpacode=yz.ENTITYCODE AND xa.PR_TPAID=yz.MEMBERID )WHERE refno IS NOT NULL " + condition + " " + dateQuery + " ORDER BY xa.CLAIMPROTIME DESC";
    //                //query = "SELECT xa.*,CITY FROM(SELECT a.*,a.PAYMENTSTATUS STATUS,(CONVERT(varchar,CLAIMPROTIME,103)+ ' ' + right(CONVERT(varchar,CLAIMPROTIME,100),7))CLAIMPROTIME1,b.CREATIONTIME,(CONVERT(varchar,CREATIONTIME,103)+ ' ' + right(CONVERT(varchar,CREATIONTIME,100),7))CREATIONTIME1,(CONVERT(varchar,a.CONFIRMTIME,103)+ ' ' + right(CONVERT(varchar,a.CONFIRMTIME,100),7))CONFIRMTIME1,  CONVERT(varchar(6), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 60), 2)timediff,''timediff1,b.CREATEDBY,b.EFTREFID FROM (SELECT a.REFNO,PR_NAME,PR_TPA ENTITYNAME,TPAZONE,PR_TPAID,claimtype,BILLTOT,CLAIMAPPAMOUNT,round(ST,0)ST,round(TDS,0) TDS,round(NETPAYBLE,0) NETPAYBLE,banktrnid,CLAIMPROTIME,hospcode,TPACODE,pr_tpacode,prid,b.EFTFILEID,a.CLAIMSTATUS,b.PAYMENTSTATUS,b.CONFIRMTIME,b.CONFIRMBy ,b.CLAIMPROCESSFEE  FROM ( SELECT a.REFNO,a.PR_NAME,a.PR_TPA ,a.TPAZONE,a.PR_TPAID,'OP' claimtype,BILLTOT,CLAIMAPPAMOUNT,CLAIMPROTIME, hospcode,TPACODE,'' pr_tpacode,'' prid,a.CLAIMSTATUS FROM (SELECT a.REFNO REFNO,PR_NAME,PR_TPA,TPAZONE,PR_TPAID,b.BILLTOT BILLTOT,CLAIMAPPAMOUNT,CLAIMPROTIME,CLAIMSTATUS,DCCODE hospcode,TPACODE FROM opcommonview a,OP_EXTENDED_CLAIMS b WHERE a.refno=b.refno AND a.CLAIM_HIST_TABLE_SZ=b.HID AND a.CLAIMAPPAMOUNT>0 AND DCCODE=? )a ) a LEFT OUTER JOIN OP_PAYER_EFTDATA b ON(a.refno=b.refno)) a   LEFT OUTER JOIN OP_PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID) ) xa LEFT OUTER JOIN (SELECT MEMBERID,CITY,ENTITYCODE FROM PAYER_MEMBDEMOGRAPHIC )yz ON(xa.tpacode=yz.ENTITYCODE AND xa.PR_TPAID=yz.MEMBERID )WHERE refno IS NOT NULL " + condition + " " + dateQuery + " ORDER BY xa.CLAIMPROTIME DESC";    // changed on 27.03.2013
    //                //query = "SELECT xa.*,CITY FROM(SELECT a.*,a.PAYMENTSTATUS STATUS,(CONVERT(varchar,CLAIMPROTIME,103)+ ' ' + right(CONVERT(varchar,CLAIMPROTIME,100),7))CLAIMPROTIME1,b.CREATIONTIME,(CONVERT(varchar,CREATIONTIME,103)+ ' ' + right(CONVERT(varchar,CREATIONTIME,100),7))CREATIONTIME1,(CONVERT(varchar,a.CONFIRMTIME,103)+ ' ' + right(CONVERT(varchar,a.CONFIRMTIME,100),7))CONFIRMTIME1,  CONVERT(varchar(6), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 60), 2)timediff,''timediff1,b.CREATEDBY,b.EFTREFID FROM (SELECT a.REFNO,PR_NAME,PR_TPA ENTITYNAME,TPAZONE,PR_TPAID,claimtype,BILLTOT,CLAIMAPPAMOUNT,round(ST,0)ST,round(TDS,0) TDS,round(NETPAYBLE,0) NETPAYBLE,banktrnid,CLAIMPROTIME,hospcode,TPACODE,pr_tpacode,prid,b.EFTFILEID,a.CLAIMSTATUS,b.PAYMENTSTATUS,b.CONFIRMTIME,b.CONFIRMBy ,b.CLAIMPROCESSFEE  FROM ( SELECT a.REFNO,a.PR_NAME,a.PR_TPA ,a.TPAZONE,a.PR_TPAID,'OP' claimtype,BILLTOT,CLAIMAPPAMOUNT,CLAIMPROTIME, hospcode,TPACODE,'' pr_tpacode,'' prid,a.CLAIMSTATUS FROM (SELECT a.REFNO REFNO,PR_NAME,PR_TPA,TPAZONE,PR_TPAID,b.BILLTOT BILLTOT,CLAIMAPPAMOUNT,CLAIMPROTIME,CLAIMSTATUS,DCCODE hospcode,TPACODE FROM opcommonview a,OP_EXTENDED_CLAIMS b WHERE a.refno=b.refno AND a.CLAIM_HIST_TABLE_SZ=b.HID AND a.CLAIMAPPAMOUNT>0 AND DCCODE=? )a ) a LEFT OUTER JOIN OP_PAYER_EFTDATA b ON(a.refno=b.refno)) a   INNER JOIN OP_PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID) ) xa LEFT OUTER JOIN (SELECT MEMBERID,CITY,ENTITYCODE FROM PAYER_MEMBDEMOGRAPHIC )yz ON(xa.tpacode=yz.ENTITYCODE AND xa.PR_TPAID=yz.MEMBERID )WHERE refno IS NOT NULL " + condition + " " + dateQuery + " ORDER BY xa.CLAIMPROTIME DESC";
    //                query = "SELECT distinct xa.*,'' CITY FROM(SELECT a.*,(CASE WHEN a.PAYMENTSTATUS IS NULL THEN 'UNPAID' WHEN a.PAYMENTSTATUS = 'CANCELLED' THEN 'NEFT RETURN' ELSE a.PAYMENTSTATUS END) STATUS,(CONVERT(varchar,CLAIMPROTIME,103)+ ' ' + right(CONVERT(varchar,CLAIMPROTIME,100),7))CLAIMPROTIME1,b.CREATIONTIME,(CONVERT(varchar,CREATIONTIME,103)+ ' ' + right(CONVERT(varchar,CREATIONTIME,100),7))CREATIONTIME1,(CONVERT(varchar,a.CONFIRMTIME,103)+ ' ' + right(CONVERT(varchar,a.CONFIRMTIME,100),7))CONFIRMTIME1,  CONVERT(varchar(6), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 60), 2)timediff,''timediff1,b.CREATEDBY,b.EFTREFID FROM (SELECT a.REFNO,PR_NAME,PR_TPA ENTITYNAME,TPAZONE,PR_TPAID,claimtype,BILLTOT,CLAIMAPPAMOUNT,round(ST,0)ST,round(TDS,0) TDS,round(b.OTHER_DEDUCTION_AMT,0) OTHER_DEDUCTION_AMT,round(NETPAYBLE,0) NETPAYBLE,banktrnid,CLAIMPROTIME,hospcode,TPACODE,pr_tpacode,prid,b.EFTFILEID,a.CLAIMSTATUS,b.PAYMENTSTATUS,b.CONFIRMTIME,b.CONFIRMBy ,b.CLAIMPROCESSFEE  FROM ( SELECT a.REFNO,a.PR_NAME,a.PR_TPA ,a.TPAZONE,a.PR_TPAID,'OP' claimtype,BILLTOT,CLAIMAPPAMOUNT,CLAIMPROTIME, hospcode,TPACODE,'' pr_tpacode,'' prid,a.CLAIMSTATUS FROM (SELECT a.REFNO REFNO,PR_NAME,PR_TPA,TPAZONE,PR_TPAID,b.BILLTOT BILLTOT,CLAIMAPPAMOUNT,CLAIMPROTIME,CLAIMSTATUS,DCCODE hospcode,TPACODE FROM opcommonview a,OP_EXTENDED_CLAIMS b WHERE a.refno=b.refno AND a.CLAIM_HIST_TABLE_SZ=b.HID AND a.CLAIMAPPAMOUNT>0 AND DCCODE=? )a ) a LEFT OUTER JOIN OP_PAYER_EFTDATA b ON(a.refno=b.refno)) a   LEFT OUTER JOIN OP_PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID) ) xa WHERE refno IS NOT NULL " + condition + " " + dateQuery + " ORDER BY xa.CLAIMPROTIME DESC";

    //            }
    //            else
    //            {
    //                //query = "SELECT xa.*,CITY FROM(SELECT a.*, a.PAYMENTSTATUS STATUS,(CONVERT(varchar,CLAIMPROTIME,103)+ ' ' + right(CONVERT(varchar,CLAIMPROTIME,100),7))CLAIMPROTIME1,b.CREATIONTIME,(CONVERT(varchar,CREATIONTIME,103)+ ' ' + right(CONVERT(varchar,CREATIONTIME,100),7))CREATIONTIME1,(CONVERT(varchar,a.CONFIRMTIME,103)+ ' ' + right(CONVERT(varchar,a.CONFIRMTIME,100),7))CONFIRMTIME1,  CONVERT(varchar(6), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 60), 2) timediff,''timediff1,b.CREATEDBY,b.EFTREFID FROM(SELECT a.REFNO,PR_NAME,HOSPNAME ENTITYNAME,TPAZONE,PR_TPAID,claimtype,BILLTOT,CLAIMAPPAMOUNT,round(ST,0)ST,round(TDS,0) TDS,round(NETPAYBLE,0) NETPAYBLE,banktrnid,CLAIMPROTIME,hospcode,TPACODE,pr_tpacode,prid,b.EFTFILEID,a.CLAIMSTATUS,b.PAYMENTSTATUS,b.CONFIRMTIME,b.CONFIRMBy,b.CLAIMPROCESSFEE  FROM ( SELECT a.REFNO,a.PR_NAME,a.HOSPNAME,a.TPAZONE,a.PR_TPAID,claimtype,BILLTOT,CLAIMAPPAMOUNT,CLAIMPROTIME,hospcode,TPACODE,b.pr_tpacode,prid,a.CLAIMSTATUS FROM  (SELECT a.REFNO REFNO,PR_NAME,HOSPNAME,TPAZONE,PR_TPAID,b.BILLTOT BILLTOT,CLAIMAPPAMOUNT,CLAIMPROTIME,CLAIMSTATUS,hospcode,TPACODE FROM opcommonview a,OP_EXTENDED_CLAIMS b WHERE a.refno=b.refno  AND a.CLAIM_HIST_TABLE_SZ=b.HID AND a.CLAIMAPPAMOUNT>0 AND TPACODE=? )a LEFT OUTER JOIN( SELECT REFNO,PR_TPAID prid,claimtype,pr_tpacode FROM OP_CLAIM_REIMBURSE a WHERE pr_tpacode=? )b ON (a.PR_TPAID=b.prid AND a.REFNO=b.REFNO AND a.TPACODE=b.pr_tpacode) ) a LEFT OUTER JOIN OP_PAYER_EFTDATA b ON(a.refno=b.refno)) a LEFT OUTER JOIN OP_PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID))xa  LEFT OUTER JOIN (SELECT MEMBERID,CITY,ENTITYCODE FROM PAYER_MEMBDEMOGRAPHIC  )yz ON(xa.tpacode=yz.ENTITYCODE AND xa.PR_TPAID=yz.MEMBERID )WHERE refno IS NOT NULL  " + condition + " " + dateQuery + " ORDER BY xa.CLAIMPROTIME DESC";   //Changed on 27.03.2013
    //                query = "SELECT distinct xa.*,'' CITY FROM(SELECT a.*, (CASE WHEN a.PAYMENTSTATUS IS NULL THEN 'UNPAID' WHEN a.PAYMENTSTATUS = 'CANCELLED' THEN 'NEFT RETURN' ELSE a.PAYMENTSTATUS END) STATUS,(CONVERT(varchar,CLAIMPROTIME,103)+ ' ' + right(CONVERT(varchar,CLAIMPROTIME,100),7))CLAIMPROTIME1,b.CREATIONTIME,(CONVERT(varchar,CREATIONTIME,103)+ ' ' + right(CONVERT(varchar,CREATIONTIME,100),7))CREATIONTIME1,(CONVERT(varchar,a.CONFIRMTIME,103)+ ' ' + right(CONVERT(varchar,a.CONFIRMTIME,100),7))CONFIRMTIME1,  CONVERT(varchar(6), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 60), 2) timediff,''timediff1,b.CREATEDBY,b.EFTREFID FROM(SELECT a.REFNO,PR_NAME,HOSPNAME ENTITYNAME,TPAZONE,PR_TPAID,claimtype,BILLTOT,CLAIMAPPAMOUNT,round(ST,0)ST,round(TDS,0) TDS,round(b.OTHER_DEDUCTION_AMT,0) OTHER_DEDUCTION_AMT,round(NETPAYBLE,0) NETPAYBLE,banktrnid,CLAIMPROTIME,hospcode,TPACODE,pr_tpacode,prid,b.EFTFILEID,a.CLAIMSTATUS,b.PAYMENTSTATUS,b.CONFIRMTIME,b.CONFIRMBy,b.CLAIMPROCESSFEE  FROM ( SELECT a.REFNO,a.PR_NAME,a.HOSPNAME,a.TPAZONE,a.PR_TPAID,claimtype,BILLTOT,CLAIMAPPAMOUNT,CLAIMPROTIME,hospcode,TPACODE,b.pr_tpacode,prid,a.CLAIMSTATUS FROM  (SELECT a.REFNO REFNO,PR_NAME,HOSPNAME,TPAZONE,PR_TPAID,b.BILLTOT BILLTOT,CLAIMAPPAMOUNT,CLAIMPROTIME,CLAIMSTATUS,hospcode,TPACODE FROM opcommonview a,OP_EXTENDED_CLAIMS b WHERE a.refno=b.refno  AND a.CLAIM_HIST_TABLE_SZ=b.HID AND a.CLAIMAPPAMOUNT>0 AND TPACODE=? )a LEFT OUTER JOIN( SELECT REFNO,PR_TPAID prid,claimtype,pr_tpacode FROM OP_CLAIM_REIMBURSE a WHERE pr_tpacode=? )b ON (a.PR_TPAID=b.prid AND a.REFNO=b.REFNO AND a.TPACODE=b.pr_tpacode) ) a LEFT OUTER JOIN OP_PAYER_EFTDATA b ON(a.refno=b.refno)) a INNER JOIN OP_PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID))xa WHERE refno IS NOT NULL  " + condition + " " + dateQuery + " ORDER BY xa.CLAIMPROTIME DESC";

    //            }
    //        }
    //        else
    //        {
    //            //  query = "SELECT distinct  Z.* FROM(SELECT xa.*,CITY FROM(SELECT a.*,(CASE WHEN b.STATUS IS NULL THEN 'UNPAID' ELSE b.STATUS END) STATUS,(CONVERT(varchar,CLAIMPROTIME,103)+ ' ' + right(CONVERT(varchar,CLAIMPROTIME,100),7))CLAIMPROTIME1,b.CREATIONTIME,(CONVERT(varchar,CREATIONTIME,103)+ ' ' + right(CONVERT(varchar,CREATIONTIME,100),7))CREATIONTIME1,(CONVERT(varchar,CONFIRMTIME,103)+ ' ' + right(CONVERT(varchar,CONFIRMTIME,100),7))CONFIRMTIME1,  CONVERT(varchar(6), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 60), 2) timediff,''timediff1,b.CREATEDBY,b.CONFIRMBY,b.CONFIRMTIME FROM (SELECT a.REFNO,PR_NAME,HOSPNAME ENTITYNAME,TPAZONE,PR_TPAID,claimtype,BILLTOT,CLAIMAPPAMOUNT,round(ST,0)ST,round(TDS,0) TDS,round(NETPAYBLE,0) NETPAYBLE,CLAIMPROTIME,hospcode,TPACODE,pr_tpacode,prid,b.EFTFILEID FROM ( SELECT a.REFNO,a.PR_NAME,a.HOSPNAME,a.TPAZONE,a.PR_TPAID,claimtype,BILLTOT,CLAIMAPPAMOUNT,CLAIMPROTIME,hospcode,TPACODE,b.pr_tpacode,prid FROM (SELECT a.REFNO REFNO,PR_NAME,HOSPNAME,TPAZONE,PR_TPAID,b.BILLTOT BILLTOT,CLAIMAPPAMOUNT,CLAIMPROTIME,hospcode,TPACODE FROM commonview a,EXTENDED_CLAIMS b WHERE a.refno=b.refno  AND a.CLAIM_HIST_TABLE_SZ=b.HID AND a.CLAIMAPPAMOUNT>0 AND TPACODE=? )a LEFT OUTER JOIN( SELECT REFNO,PR_TPAID prid,claimtype,pr_tpacode FROM CLAIM_REIMBURSE a WHERE pr_tpacode=? )b ON (a.PR_TPAID=b.prid AND a.REFNO=b.REFNO AND a.TPACODE=b.pr_tpacode) ) a LEFT OUTER JOIN PAYER_EFTDATA b ON(a.refno=b.refno)) a LEFT OUTER JOIN PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID)  )xa  LEFT OUTER JOIN (SELECT MEMBERID,CITY,ENTITYCODE FROM PAYER_MEMBDEMOGRAPHIC  )yz ON(xa.tpacode=yz.ENTITYCODE AND xa.PR_TPAID=yz.MEMBERID )WHERE refno IS NOT NULL " + condition + " " + dateQuery + " )Z LEFT OUTER JOIN ZONEGROUPZONEAFFILIATION ZZ on z.TPAZONE=ZZ.ZONENAME LEFT OUTER JOIN ZONEGROUPUSERIDAFFILIATION ZU on ZZ.ZONEGROUPID=ZU.ZONEGROUPID where zu.USERID=?  ORDER BY CLAIMPROTIME DESC";
    //            //query = "SELECT Z.* FROM(SELECT xa.*,CITY FROM(SELECT a.*,a.PAYMENTSTATUS status,(CONVERT(varchar,CLAIMPROTIME,103)+ ' ' + right(CONVERT(varchar,CLAIMPROTIME,100),7))CLAIMPROTIME1,b.CREATIONTIME,(CONVERT(varchar,CREATIONTIME,103)+ ' ' + right(CONVERT(varchar,CREATIONTIME,100),7))CREATIONTIME1,(CONVERT(varchar,a.CONFIRMTIME,103)+ ' ' + right(CONVERT(varchar,a.CONFIRMTIME,100),7))CONFIRMTIME1,  CONVERT(varchar(6), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 60), 2) timediff,''timediff1,b.CREATEDBY,b.EFTREFID FROM  ( SELECT a.REFNO,PR_NAME,HOSPNAME ENTITYNAME,TPAZONE,PR_TPAID,claimtype,BILLTOT,CLAIMAPPAMOUNT,round(ST,0)ST,round(TDS,0) TDS,round(NETPAYBLE,0) NETPAYBLE,banktrnid,CLAIMPROTIME,hospcode,TPACODE,pr_tpacode,prid,b.EFTFILEID,a.CLAIMSTATUS,b.PAYMENTSTATUS,b.CONFIRMTIME,b.CONFIRMBy,b.CLAIMPROCESSFEE   FROM ( SELECT a.REFNO,a.PR_NAME,a.HOSPNAME,a.TPAZONE,a.PR_TPAID,claimtype,BILLTOT,CLAIMAPPAMOUNT,CLAIMPROTIME,hospcode,TPACODE,b.pr_tpacode,prid,a.CLAIMSTATUS FROM (SELECT a.REFNO REFNO,PR_NAME,HOSPNAME,TPAZONE,PR_TPAID,b.BILLTOT BILLTOT,CLAIMAPPAMOUNT,CLAIMPROTIME,CLAIMSTATUS,hospcode,TPACODE FROM opcommonview a,OP_EXTENDED_CLAIMS b WHERE a.refno=b.refno  AND a.CLAIM_HIST_TABLE_SZ=b.HID AND a.CLAIMAPPAMOUNT>0 AND TPACODE=? )a LEFT OUTER JOIN( SELECT REFNO,PR_TPAID prid,claimtype,pr_tpacode FROM OP_CLAIM_REIMBURSE a WHERE pr_tpacode=? )b ON (a.PR_TPAID=b.prid AND a.REFNO=b.REFNO AND a.TPACODE=b.pr_tpacode) ) a LEFT OUTER JOIN OP_PAYER_EFTDATA b ON(a.refno=b.refno)) a LEFT OUTER JOIN OP_PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID)  )xa  LEFT OUTER JOIN (SELECT MEMBERID,CITY,ENTITYCODE FROM PAYER_MEMBDEMOGRAPHIC  )yz ON(xa.tpacode=yz.ENTITYCODE AND xa.PR_TPAID=yz.MEMBERID )WHERE refno IS NOT NULL" + condition + " " + dateQuery + " )Z LEFT OUTER JOIN ZONEGROUPZONEAFFILIATION ZZ on z.TPAZONE=ZZ.ZONENAME LEFT OUTER JOIN ZONEGROUPUSERIDAFFILIATION ZU on ZZ.ZONEGROUPID=ZU.ZONEGROUPID where zu.USERID=?  ORDER BY Z.CLAIMPROTIME DESC";
    //            //query = "SELECT Z.* FROM(SELECT xa.*,CITY FROM(SELECT a.*,a.PAYMENTSTATUS status,(CONVERT(varchar,CLAIMPROTIME,103)+ ' ' + right(CONVERT(varchar,CLAIMPROTIME,100),7))CLAIMPROTIME1,b.CREATIONTIME,(CONVERT(varchar,CREATIONTIME,103)+ ' ' + right(CONVERT(varchar,CREATIONTIME,100),7))CREATIONTIME1,(CONVERT(varchar,a.CONFIRMTIME,103)+ ' ' + right(CONVERT(varchar,a.CONFIRMTIME,100),7))CONFIRMTIME1,  CONVERT(varchar(6), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 60), 2) timediff,''timediff1,b.CREATEDBY,b.EFTREFID FROM  ( SELECT a.REFNO,PR_NAME,HOSPNAME ENTITYNAME,TPAZONE,PR_TPAID,claimtype,BILLTOT,CLAIMAPPAMOUNT,round(ST,0)ST,round(TDS,0) TDS,round(NETPAYBLE,0) NETPAYBLE,banktrnid,CLAIMPROTIME,hospcode,TPACODE, pr_tpacode,prid,b.EFTFILEID,a.CLAIMSTATUS,b.PAYMENTSTATUS,b.CONFIRMTIME,b.CONFIRMBy,b.CLAIMPROCESSFEE   FROM ( SELECT a.REFNO,a.PR_NAME,a.HOSPNAME,a.TPAZONE,a.PR_TPAID,'OP' claimtype,BILLTOT,CLAIMAPPAMOUNT,CLAIMPROTIME,hospcode,TPACODE,'' pr_tpacode,'' prid, a.CLAIMSTATUS FROM ( SELECT a.REFNO REFNO,PR_NAME,DCNAME HOSPNAME,TPAZONE,PR_TPAID,b.BILLTOT BILLTOT,CLAIMAPPAMOUNT,CLAIMPROTIME,CLAIMSTATUS,DCCODE hospcode,TPACODE FROM opcommonview a,OP_EXTENDED_CLAIMS b WHERE a.refno=b.refno  AND a.CLAIM_HIST_TABLE_SZ=b.HID AND a.CLAIMAPPAMOUNT>0 AND TPACODE=? )a ) a Left OUTER JOIN OP_PAYER_EFTDATA b ON(a.refno=b.refno) ) a LEFT OUTER JOIN OP_PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID)  )xa  LEFT OUTER JOIN (SELECT MEMBERID,CITY,ENTITYCODE FROM PAYER_MEMBDEMOGRAPHIC  )yz ON(xa.tpacode=yz.ENTITYCODE AND xa.PR_TPAID=yz.MEMBERID )WHERE refno IS NOT NULL   " + condition + " " + dateQuery + " )Z LEFT OUTER JOIN ZONEGROUPZONEAFFILIATION ZZ on z.TPAZONE=ZZ.ZONENAME LEFT OUTER JOIN ZONEGROUPUSERIDAFFILIATION ZU on ZZ.ZONEGROUPID=ZU.ZONEGROUPID where zu.USERID=?   ORDER BY Z.CLAIMPROTIME DESC";    // changed on 27.03.2013
    //            //query = "SELECT Z.* FROM(SELECT xa.*,CITY FROM(SELECT a.*,a.PAYMENTSTATUS status,(CONVERT(varchar,CLAIMPROTIME,103)+ ' ' + right(CONVERT(varchar,CLAIMPROTIME,100),7))CLAIMPROTIME1,b.CREATIONTIME,(CONVERT(varchar,CREATIONTIME,103)+ ' ' + right(CONVERT(varchar,CREATIONTIME,100),7))CREATIONTIME1,(CONVERT(varchar,a.CONFIRMTIME,103)+ ' ' + right(CONVERT(varchar,a.CONFIRMTIME,100),7))CONFIRMTIME1,  CONVERT(varchar(6), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 60), 2) timediff,''timediff1,b.CREATEDBY,b.EFTREFID FROM  ( SELECT a.REFNO,PR_NAME,HOSPNAME ENTITYNAME,TPAZONE,PR_TPAID,claimtype,BILLTOT,CLAIMAPPAMOUNT,round(ST,0)ST,round(TDS,0) TDS,round(NETPAYBLE,0) NETPAYBLE,banktrnid,CLAIMPROTIME,hospcode,TPACODE, pr_tpacode,prid,b.EFTFILEID,a.CLAIMSTATUS,b.PAYMENTSTATUS,b.CONFIRMTIME,b.CONFIRMBy,b.CLAIMPROCESSFEE   FROM ( SELECT a.REFNO,a.PR_NAME,a.HOSPNAME,a.TPAZONE,a.PR_TPAID,'OP' claimtype,BILLTOT,CLAIMAPPAMOUNT,CLAIMPROTIME,hospcode,TPACODE,'' pr_tpacode,'' prid, a.CLAIMSTATUS FROM ( SELECT a.REFNO REFNO,PR_NAME,DCNAME HOSPNAME,TPAZONE,PR_TPAID,b.BILLTOT BILLTOT,CLAIMAPPAMOUNT,CLAIMPROTIME,CLAIMSTATUS,DCCODE hospcode,TPACODE FROM opcommonview a,OP_EXTENDED_CLAIMS b WHERE a.refno=b.refno  AND a.CLAIM_HIST_TABLE_SZ=b.HID AND a.CLAIMAPPAMOUNT>0 AND TPACODE=? )a ) a Left OUTER JOIN OP_PAYER_EFTDATA b ON(a.refno=b.refno) ) a LEFT OUTER JOIN OP_PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID)  )xa  LEFT OUTER JOIN (SELECT MEMBERID,CITY,ENTITYCODE FROM PAYER_MEMBDEMOGRAPHIC  )yz ON(xa.tpacode=yz.ENTITYCODE AND xa.PR_TPAID=yz.MEMBERID )WHERE refno IS NOT NULL   " + condition + " " + dateQuery + " )Z LEFT OUTER JOIN ZONEGROUPZONEAFFILIATION ZZ on z.TPAZONE=ZZ.ZONENAME LEFT OUTER JOIN ZONEGROUPUSERIDAFFILIATION ZU on ZZ.ZONEGROUPID=ZU.ZONEGROUPID where zu.USERID=?   ORDER BY Z.CLAIMPROTIME DESC";
    //            string hospCond = string.Empty;
    //            if (userrole.ToLower().Equals("govt viewer"))
    //            {
    //                hospCond = " and m.OWNERTYPE='Government' ";
    //            }
    //            if (userrole.ToLower().Equals("govt viewer dme"))
    //            {
    //                hospCond = hospCond + @" and m.OWNERTYPE='Government' and m.SERVICETYPE='DME' ";
    //            }
    //            if (userrole.ToLower().Equals("govt viewer dms"))
    //            {
    //                hospCond = hospCond + @" and m.OWNERTYPE='Government' and m.SERVICETYPE='DMS' ";
    //            }
    //            if (userrole.ToLower().Equals("govt viewer dph"))
    //            {
    //                hospCond = hospCond + @" and m.OWNERTYPE='Government' and m.SERVICETYPE='DPH' ";
    //            }
    //            if (userrole.ToLower().Equals("tnmsc viewer"))
    //            {
    //                hospCond = hospCond + @" and m.HOSPNAME like 'TNMSC%' ";
    //            }
    //            query = "SELECT distinct Z.* FROM(SELECT xa.*,'' CITY FROM(SELECT a.*,(CASE WHEN a.PAYMENTSTATUS IS NULL THEN 'UNPAID' WHEN a.PAYMENTSTATUS = 'CANCELLED' THEN 'NEFT RETURN' ELSE a.PAYMENTSTATUS END) status,(CONVERT(varchar,CLAIMPROTIME,103)+ ' ' + right(CONVERT(varchar,CLAIMPROTIME,100),7))CLAIMPROTIME1,b.CREATIONTIME,(CONVERT(varchar,CREATIONTIME,103)+ ' ' + right(CONVERT(varchar,CREATIONTIME,100),7))CREATIONTIME1,(CONVERT(varchar,a.CONFIRMTIME,103)+ ' ' + right(CONVERT(varchar,a.CONFIRMTIME,100),7))CONFIRMTIME1,  CONVERT(varchar(6), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 60), 2) timediff,''timediff1,b.CREATEDBY,b.EFTREFID FROM  ( SELECT a.REFNO,PR_NAME,HOSPNAME ENTITYNAME,TPAZONE,PR_TPAID,claimtype,BILLTOT,CLAIMAPPAMOUNT,round(ST,0)ST,round(TDS,0) TDS,round(b.OTHER_DEDUCTION_AMT,0) OTHER_DEDUCTION_AMT,round(NETPAYBLE,0) NETPAYBLE,banktrnid,CLAIMPROTIME,hospcode,TPACODE, pr_tpacode,prid,b.EFTFILEID,a.CLAIMSTATUS,b.PAYMENTSTATUS,b.CONFIRMTIME,b.CONFIRMBy,b.CLAIMPROCESSFEE ,PACKAGE_PRO,PACKAGE_RATE,PACKAGE_PROC2,PACKAGE_RATE2,PACKAGE_PROC3,PACKAGE_RATE3,PACKAGE_PROC4,PACKAGE_RATE4,PACKAGE_PROC5,PACKAGE_RATE5  FROM ( SELECT a.REFNO,a.PR_NAME,a.HOSPNAME,a.TPAZONE,a.PR_TPAID,'OP' claimtype,BILLTOT,CLAIMAPPAMOUNT,CLAIMPROTIME,hospcode,TPACODE,'' pr_tpacode,'' prid, a.CLAIMSTATUS,PACKAGE_PRO,PACKAGE_RATE,PACKAGE_PROC2,PACKAGE_RATE2,PACKAGE_PROC3,PACKAGE_RATE3,PACKAGE_PROC4,PACKAGE_RATE4,PACKAGE_PROC5,PACKAGE_RATE5 FROM( SELECT a.REFNO REFNO,PR_NAME,DCNAME HOSPNAME,TPAZONE,PR_TPAID,b.BILLTOT BILLTOT,CLAIMAPPAMOUNT,CLAIMPROTIME,CLAIMSTATUS,DCCODE hospcode,TPACODE ,a.PACKAGE_PRO,a.PACKAGE_RATE,p.PACKAGE_PROC2,p.PACKAGE_RATE2,p.PACKAGE_PROC3,p.PACKAGE_RATE3,p.PACKAGE_PROC4,p.PACKAGE_RATE4,p.PACKAGE_PROC5,p.PACKAGE_RATE5 FROM opcommonview a,OP_EXTENDED_CLAIMS b, OP_PPN_PATADDINFO p WHERE a.refno=b.refno AND a.REFNO=p.REFNO AND a.CLAIM_HIST_TABLE_SZ=b.HID AND a.CLAIMAPPAMOUNT>0 AND TPACODE=? )a ) a Left OUTER JOIN OP_PAYER_EFTDATA b ON(a.refno=b.refno) ) a LEFT OUTER JOIN OP_PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID)  )xa WHERE refno IS NOT NULL   " + condition + " " + dateQuery + " )Z LEFT OUTER JOIN ZONEGROUPZONEAFFILIATION ZZ on z.TPAZONE=ZZ.ZONENAME LEFT OUTER JOIN ZONEGROUPUSERIDAFFILIATION ZU on ZZ.ZONEGROUPID=ZU.ZONEGROUPID inner join MASTERHOSPITAL m on m.HOSPCODE=z.hospcode where zu.USERID=? " + hospCond + " ORDER BY Z.CLAIMPROTIME DESC";

    //        }
    //        cmd = new OleDbCommand(query, conn);
    //        cmd.Parameters.AddWithValue("ventitycode", entitycode);
    //        //if (UserZoneGroupAffEnable != "Y")
    //        //{
    //        //    cmd.Parameters.AddWithValue("ventitycode", entitycode);
    //        //}


    //        if (provider.Length > 0)
    //        {
    //            cmd.Parameters.AddWithValue("vhospcode", provider);
    //        }
    //        if (TPAZone.Length > 0)
    //        {
    //            cmd.Parameters.AddWithValue("vtpazone", TPAZone);
    //        }
    //        if (status.Length > 0)
    //        {
    //            if (status.Trim() != "UNPAID")
    //            {
    //                cmd.Parameters.AddWithValue("vstaus", status);

    //            }
    //        }
    //        /*if (entitytype == "T")
    //        {
    //            if (district.Length > 0)
    //            {
    //                cmd.Parameters.AddWithValue("vDdlDistrict", district);
    //            }
    //        }*/
    //        if (calender1.Length > 0 && calender2.Length > 0)
    //        {
    //            if (DateTime.TryParse(calender1, cul, DateTimeStyles.None, out todate) && DateTime.TryParse(calender2, cul, DateTimeStyles.None, out fromdate))
    //            {
    //                cmd.Parameters.AddWithValue("@fromparam", todate);
    //                cmd.Parameters.AddWithValue("@tillparam", fromdate);
    //            }
    //        }

    //        if (UserZoneGroupAffEnable == "Y")
    //        {
    //            cmd.Parameters.AddWithValue("vUSERID", userid);
    //        }

    //        ada = new OleDbDataAdapter(cmd);
    //        ada.Fill(gdt);
    //    }
    //    catch (Exception Ex)
    //    {
    //        throw Ex;
    //    }
    //    finally
    //    {
    //        if (cmd != null) cmd.Dispose();
    //        if (ada != null) ada.Dispose();
    //        if (conn.State != ConnectionState.Closed)
    //        {
    //            conn.Close();
    //        }
    //    }
    //    return gdt;
    //}

    public DataTable ResetGenerateMIS(string entitycode, string entitytype, string provider, string TPAZone, string status, string district, string calender1, string calender2, string UserZoneGroupAffEnable, string userid)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter ada = null;
        DataTable gdt = null;
        string dateQuery = "";
        string query = string.Empty;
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
                    condition += " AND tpacode=? ";
                }
                else
                {
                    condition += " AND hospcode=? ";
                }
            }
            if (TPAZone.Length > 0)
            {
                condition += " AND TPAZONE=? ";
            }
            if (status.Length > 0)
            {
                condition += " AND STATUS=? ";
            }
            if (entitytype == "T")
            {
                if (district.Length > 0)
                {
                    condition += " AND CITY=? ";
                }
            }
            if (calender1.Length > 0 && calender2.Length > 0)
            {
                if (status.Equals("PAID"))
                {
                    dateQuery = @" and xa.CONFIRMTIME between convert(datetime,?,103) and  convert(datetime,?,103)+1 ";
                }
                else if (status.Equals("UNPAID") || status.Equals("") || status.Equals("CANCELLED"))
                {
                    dateQuery = @" and xa.CLAIMPROTIME between convert(datetime,?,103) and  convert(datetime,?,103)+1 ";
                }
            }
            else
            {
                if (status.Equals("PAID"))
                {
                    dateQuery = "  and xa.CONFIRMTIME >GETDATE()-15 ";
                }
                else if (status.Equals("UNPAID") || status.Equals("") || status.Equals("cancelled"))
                {
                    dateQuery = "  and xa.CLAIMPROTIME >GETDATE()-15 ";
                }
            }
            if (UserZoneGroupAffEnable != "Y")
            {
                if (entitytype == "H")
                {
                    query = "SELECT xa.*,CITY FROM(SELECT a.*,a.PAYMENTSTATUS STATUS,(CONVERT(varchar,CLAIMPROTIME,103)+ ' ' + right(CONVERT(varchar,CLAIMPROTIME,100),7))CLAIMPROTIME1,b.CREATIONTIME,(CONVERT(varchar,CREATIONTIME,103)+ ' ' + right(CONVERT(varchar,CREATIONTIME,100),7))CREATIONTIME1,(CONVERT(varchar,a.CONFIRMTIME,103)+ ' ' + right(CONVERT(varchar,a.CONFIRMTIME,100),7))CONFIRMTIME1,  CONVERT(varchar(6), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 60), 2)timediff,''timediff1,b.CREATEDBY FROM (SELECT a.REFNO,PR_NAME,PR_TPA ENTITYNAME,TPAZONE,PR_TPAID,claimtype,BILLTOT,CLAIMAPPAMOUNT,round(ST,0)ST,round(TDS,0) TDS,round(NETPAYBLE,0) NETPAYBLE,banktrnid,CLAIMPROTIME,hospcode,TPACODE,pr_tpacode,prid,b.EFTFILEID,a.CLAIMSTATUS,b.PAYMENTSTATUS,b.CONFIRMTIME,b.CONFIRMBy  FROM ( SELECT a.REFNO,a.PR_NAME,a.PR_TPA ,a.TPAZONE,a.PR_TPAID,claimtype,BILLTOT,CLAIMAPPAMOUNT,CLAIMPROTIME,hospcode,TPACODE,b.pr_tpacode,prid,a.CLAIMSTATUS FROM (SELECT a.REFNO REFNO,PR_NAME,PR_TPA,TPAZONE,PR_TPAID,b.BILLTOT BILLTOT,CLAIMAPPAMOUNT,CLAIMPROTIME,CLAIMSTATUS,hospcode,TPACODE FROM commonview a,EXTENDED_CLAIMS b WHERE a.refno=b.refno AND a.CLAIM_HIST_TABLE_SZ=b.HID AND a.CLAIMAPPAMOUNT>0 AND HOSPCODE=? )a  LEFT OUTER JOIN( SELECT REFNO,PR_TPAID prid,claimtype,HOSPCODE pr_tpacode FROM CLAIM_REIMBURSE WHERE HOSPCODE=? )b  ON (a.PR_TPAID=b.prid AND a.HOSPCODE=b.pr_tpacode )) a LEFT OUTER JOIN PAYER_EFTDATA b ON(a.refno=b.refno)) a   LEFT OUTER JOIN PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID) LEFT OUTER JOIN CLAIMS_RESETTLEMENTS_INFO rs on a.REFNO=rs.RESET_REFNO) xa   LEFT OUTER JOIN (SELECT MEMBERID,CITY,ENTITYCODE FROM PAYER_MEMBDEMOGRAPHIC )yz ON(xa.tpacode=yz.ENTITYCODE AND xa.PR_TPAID=yz.MEMBERID )WHERE xa.refno IS NOT NULL AND XA.REFNO IN(SELECT REFNO FROM CLAIMS_RESETTLEMENTS_INFO)" + condition + " " + dateQuery + " ORDER BY xa.CLAIMPROTIME DESC";
                }
                else
                {
                    query = "SELECT xa.*,CITY FROM(SELECT a.*, a.PAYMENTSTATUS STATUS,(CONVERT(varchar,CLAIMPROTIME,103)+ ' ' + right(CONVERT(varchar,CLAIMPROTIME,100),7))CLAIMPROTIME1,b.CREATIONTIME,(CONVERT(varchar,CREATIONTIME,103)+ ' ' + right(CONVERT(varchar,CREATIONTIME,100),7))CREATIONTIME1,(CONVERT(varchar,a.CONFIRMTIME,103)+ ' ' + right(CONVERT(varchar,a.CONFIRMTIME,100),7))CONFIRMTIME1,  CONVERT(varchar(6), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 60), 2) timediff,''timediff1,b.CREATEDBY FROM(SELECT a.REFNO,PR_NAME,HOSPNAME ENTITYNAME,TPAZONE,PR_TPAID,claimtype,BILLTOT,CLAIMAPPAMOUNT,round(ST,0)ST,round(TDS,0) TDS,round(NETPAYBLE,0) NETPAYBLE,banktrnid,CLAIMPROTIME,hospcode,TPACODE,pr_tpacode,prid,b.EFTFILEID,a.CLAIMSTATUS,b.PAYMENTSTATUS,b.CONFIRMTIME,b.CONFIRMBy FROM ( SELECT a.REFNO,a.PR_NAME,a.HOSPNAME,a.TPAZONE,a.PR_TPAID,claimtype,BILLTOT,CLAIMAPPAMOUNT,CLAIMPROTIME,hospcode,TPACODE,b.pr_tpacode,prid,a.CLAIMSTATUS FROM  (SELECT a.REFNO REFNO,PR_NAME,HOSPNAME,TPAZONE,PR_TPAID,b.BILLTOT BILLTOT,CLAIMAPPAMOUNT,CLAIMPROTIME,CLAIMSTATUS,hospcode,TPACODE FROM commonview a,EXTENDED_CLAIMS b WHERE a.refno=b.refno  AND a.CLAIM_HIST_TABLE_SZ=b.HID AND a.CLAIMAPPAMOUNT>0 AND TPACODE=? )a LEFT OUTER JOIN( SELECT REFNO,PR_TPAID prid,claimtype,pr_tpacode FROM CLAIM_REIMBURSE a WHERE pr_tpacode=? )b ON (a.PR_TPAID=b.prid AND a.REFNO=b.REFNO AND a.TPACODE=b.pr_tpacode) ) a LEFT OUTER JOIN PAYER_EFTDATA b ON(a.refno=b.refno)) a LEFT OUTER JOIN PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID) LEFT OUTER JOIN CLAIMS_RESETTLEMENTS_INFO rs on a.REFNO=rs.RESET_REFNO )xa  LEFT OUTER JOIN (SELECT MEMBERID,CITY,ENTITYCODE FROM PAYER_MEMBDEMOGRAPHIC  )yz ON(xa.tpacode=yz.ENTITYCODE AND xa.PR_TPAID=yz.MEMBERID )WHERE xa.refno IS NOT NULL  AND XA.REFNO IN(SELECT REFNO FROM CLAIMS_RESETTLEMENTS_INFO)" + condition + " " + dateQuery + " ORDER BY xa.CLAIMPROTIME DESC";
                }
            }
            else
            {
                //  query = "SELECT Z.* FROM(SELECT xa.*,CITY FROM(SELECT a.*,(CASE WHEN b.STATUS IS NULL THEN 'UNPAID' ELSE b.STATUS END) STATUS,(CONVERT(varchar,CLAIMPROTIME,103)+ ' ' + right(CONVERT(varchar,CLAIMPROTIME,100),7))CLAIMPROTIME1,b.CREATIONTIME,(CONVERT(varchar,CREATIONTIME,103)+ ' ' + right(CONVERT(varchar,CREATIONTIME,100),7))CREATIONTIME1,(CONVERT(varchar,CONFIRMTIME,103)+ ' ' + right(CONVERT(varchar,CONFIRMTIME,100),7))CONFIRMTIME1,  CONVERT(varchar(6), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 60), 2) timediff,''timediff1,b.CREATEDBY,b.CONFIRMBY,b.CONFIRMTIME FROM (SELECT a.REFNO,PR_NAME,HOSPNAME ENTITYNAME,TPAZONE,PR_TPAID,claimtype,BILLTOT,CLAIMAPPAMOUNT,round(ST,0)ST,round(TDS,0) TDS,round(NETPAYBLE,0) NETPAYBLE,CLAIMPROTIME,hospcode,TPACODE,pr_tpacode,prid,b.EFTFILEID FROM ( SELECT a.REFNO,a.PR_NAME,a.HOSPNAME,a.TPAZONE,a.PR_TPAID,claimtype,BILLTOT,CLAIMAPPAMOUNT,CLAIMPROTIME,hospcode,TPACODE,b.pr_tpacode,prid FROM (SELECT a.REFNO REFNO,PR_NAME,HOSPNAME,TPAZONE,PR_TPAID,b.BILLTOT BILLTOT,CLAIMAPPAMOUNT,CLAIMPROTIME,hospcode,TPACODE FROM commonview a,EXTENDED_CLAIMS b WHERE a.refno=b.refno  AND a.CLAIM_HIST_TABLE_SZ=b.HID AND a.CLAIMAPPAMOUNT>0 AND TPACODE=? )a LEFT OUTER JOIN( SELECT REFNO,PR_TPAID prid,claimtype,pr_tpacode FROM CLAIM_REIMBURSE a WHERE pr_tpacode=? )b ON (a.PR_TPAID=b.prid AND a.REFNO=b.REFNO AND a.TPACODE=b.pr_tpacode) ) a LEFT OUTER JOIN PAYER_EFTDATA b ON(a.refno=b.refno)) a LEFT OUTER JOIN PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID)  )xa  LEFT OUTER JOIN (SELECT MEMBERID,CITY,ENTITYCODE FROM PAYER_MEMBDEMOGRAPHIC  )yz ON(xa.tpacode=yz.ENTITYCODE AND xa.PR_TPAID=yz.MEMBERID )WHERE refno IS NOT NULL " + condition + " " + dateQuery + " )Z LEFT OUTER JOIN ZONEGROUPZONEAFFILIATION ZZ on z.TPAZONE=ZZ.ZONENAME LEFT OUTER JOIN ZONEGROUPUSERIDAFFILIATION ZU on ZZ.ZONEGROUPID=ZU.ZONEGROUPID where zu.USERID=?  ORDER BY CLAIMPROTIME DESC";
                // query = "SELECT Z.* FROM(SELECT xa.*,CITY FROM(SELECT a.*,a.PAYMENTSTATUS status,(CONVERT(varchar,CLAIMPROTIME,103)+ ' ' + right(CONVERT(varchar,CLAIMPROTIME,100),7))CLAIMPROTIME1,b.CREATIONTIME,(CONVERT(varchar,CREATIONTIME,103)+ ' ' + right(CONVERT(varchar,CREATIONTIME,100),7))CREATIONTIME1,(CONVERT(varchar,a.CONFIRMTIME,103)+ ' ' + right(CONVERT(varchar,a.CONFIRMTIME,100),7))CONFIRMTIME1,  CONVERT(varchar(6), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 60), 2) timediff,''timediff1,b.CREATEDBY FROM  ( SELECT a.REFNO,PR_NAME,HOSPNAME ENTITYNAME,TPAZONE,PR_TPAID,claimtype,BILLTOT,CLAIMAPPAMOUNT,round(ST,0)ST,round(TDS,0) TDS,round(NETPAYBLE,0) NETPAYBLE,CLAIMPROTIME,hospcode,TPACODE,pr_tpacode,prid,b.EFTFILEID,a.CLAIMSTATUS,b.PAYMENTSTATUS,b.CONFIRMTIME,b.CONFIRMBy  FROM ( SELECT a.REFNO,a.PR_NAME,a.HOSPNAME,a.TPAZONE,a.PR_TPAID,claimtype,BILLTOT,CLAIMAPPAMOUNT,CLAIMPROTIME,hospcode,TPACODE,b.pr_tpacode,prid,a.CLAIMSTATUS FROM (SELECT a.REFNO       REFNO,                   PR_NAME,HOSPNAME,TPAZONE,      PR_TPAID,b.BILLTOT     BILLTOT,                     CLAIMAPPAMOUNT,             CLAIMPROTIME,CLAIMSTATUS,hospcode,TPACODE FROM commonview a,EXTENDED_CLAIMS b WHERE a.refno=b.refno                                                  AND a.CLAIM_HIST_TABLE_SZ=b.HID AND a.CLAIMAPPAMOUNT>0 AND TPACODE=? )a LEFT OUTER JOIN( SELECT REFNO,PR_TPAID prid,claimtype,pr_tpacode FROM CLAIM_REIMBURSE a WHERE pr_tpacode=? )b ON (a.PR_TPAID=b.prid AND a.REFNO=b.REFNO AND a.TPACODE=b.pr_tpacode) ) a LEFT OUTER JOIN PAYER_EFTDATA b ON(a.refno=b.refno)) a LEFT OUTER JOIN PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID) )xa  LEFT OUTER JOIN (SELECT MEMBERID,CITY,ENTITYCODE FROM PAYER_MEMBDEMOGRAPHIC  )yz ON(xa.tpacode=yz.ENTITYCODE AND xa.PR_TPAID=yz.MEMBERID )WHERE refno IS NOT NULL" + condition + " " + dateQuery + " )Z LEFT OUTER JOIN ZONEGROUPZONEAFFILIATION ZZ on z.TPAZONE=ZZ.ZONENAME LEFT OUTER JOIN ZONEGROUPUSERIDAFFILIATION ZU on ZZ.ZONEGROUPID=ZU.ZONEGROUPID where zu.USERID=?  ORDER BY Z.CLAIMPROTIME DESC";
                query = "SELECT Z.* FROM ( SELECT xa.*,CITY FROM( SELECT a.*,a.PAYMENTSTATUS status,(CONVERT(varchar,CLAIMPROTIME,103)+ ' ' + right(CONVERT(varchar,CLAIMPROTIME,100),7))CLAIMPROTIME1,b.CREATIONTIME,(CONVERT(varchar,CREATIONTIME,103)+ ' ' + right(CONVERT(varchar,CREATIONTIME,100),7))CREATIONTIME1,(CONVERT(varchar,a.CONFIRMTIME,103)+ ' ' + right(CONVERT(varchar,a.CONFIRMTIME,100),7))CONFIRMTIME1,  CONVERT(varchar(6), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 60), 2) timediff,''timediff1,b.CREATEDBY FROM ( SELECT a.prerefno,a.REFNO,PR_NAME,HOSPNAME ENTITYNAME,TPAZONE,PR_TPAID,claimtype,BILLTOT,CLAIMAPPAMOUNT,round(ST,0)ST,round(TDS,0) TDS,round(NETPAYBLE,0) NETPAYBLE,banktrnid,CLAIMPROTIME,hospcode,TPACODE,pr_tpacode,prid,b.EFTFILEID,a.CLAIMSTATUS,b.PAYMENTSTATUS,b.CONFIRMTIME,b.CONFIRMBy FROM   ( SELECT a.REFNO,a.PR_NAME,a.HOSPNAME,a.TPAZONE,a.PR_TPAID,claimtype,BILLTOT,CLAIMAPPAMOUNT,CLAIMPROTIME,hospcode,TPACODE,b.pr_tpacode,prid,a.CLAIMSTATUS,a.prerefno FROM   (SELECT c.RESET_REFNO REFNO,c.REFNO prerefno,a.PR_NAME,a.HOSPNAME,a.TPAZONE,a.PR_TPAID,(c.balanceamt) BILLTOT,(c.RESETTLEMENT_AMT)CLAIMAPPAMOUNT,(c.CREATEDON)CLAIMPROTIME,CLAIMSTATUS,hospcode,TPACODE FROM CLAIMS_RESETTLEMENTS_INFO c,commonview a,EXTENDED_CLAIMS b WHERE c.REFNO=a.REFNO and a.refno=b.refno  AND a.CLAIM_HIST_TABLE_SZ=b.HID AND a.CLAIMAPPAMOUNT>0  AND TPACODE=? )a left outer join(SELECT REFNO,PR_TPAID prid,claimtype,pr_tpacode FROM CLAIM_REIMBURSE a WHERE pr_tpacode=? )b on(a.PR_TPAID=b.prid AND a.prerefno=b.REFNO AND a.TPACODE=b.pr_tpacode)) a LEFT OUTER JOIN PAYER_EFTDATA b ON(a.refno=b.refno)) a LEFT OUTER JOIN PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID) LEFT OUTER JOIN CLAIMS_RESETTLEMENTS_INFO rs on a.REFNO=rs.RESET_REFNO)xa  LEFT OUTER JOIN (SELECT MEMBERID,CITY,ENTITYCODE FROM PAYER_MEMBDEMOGRAPHIC  )yz ON(xa.tpacode=yz.ENTITYCODE AND xa.PR_TPAID=yz.MEMBERID )WHERE xa.refno IS NOT NULL AND XA.REFNO IN(SELECT REFNO FROM CLAIMS_RESETTLEMENTS_INFO)" + condition + " " + dateQuery + ")Z LEFT OUTER JOIN ZONEGROUPZONEAFFILIATION ZZ on z.TPAZONE=ZZ.ZONENAME LEFT OUTER JOIN ZONEGROUPUSERIDAFFILIATION ZU on ZZ.ZONEGROUPID=ZU.ZONEGROUPID where zu.USERID=? ORDER BY Z.CLAIMPROTIME DESC";
            }
            cmd = new OleDbCommand(query, conn);
            cmd.Parameters.AddWithValue("ventitycode", entitycode);
            cmd.Parameters.AddWithValue("ventitycode", entitycode);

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

            if (UserZoneGroupAffEnable == "Y")
            {
                cmd.Parameters.AddWithValue("vUSERID", userid);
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

    public DataTable CashLessResettlementInbox(string entitycode, string userId, string tpaZone, string hospCode)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;
        try
        {
            cmd = new SqlCommand("USP_OP_RESETTLEMENT_CASHLESS_INBOX", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@EntityCode", entitycode);
            cmd.Parameters.AddWithValue("@UserId", userId);

            if (tpaZone.Length > 3)
            {
                cmd.Parameters.AddWithValue("@TpaZone", tpaZone);
            }
            else
            {
                cmd.Parameters.AddWithValue("@TpaZone", DBNull.Value);
            }

            if (hospCode.Length == 0 || hospCode == "0")
            {
                cmd.Parameters.AddWithValue("@HospCode", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("@HospCode", hospCode);
            }


            cmd.CommandTimeout = 1000;
            da = new SqlDataAdapter(cmd);
            dt = new DataTable();
            da.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (da != null) da.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }

    public DataTable ResetFillMemberBankAccountInfo(string entitycode, string refnos)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataTable EftdDt = null;
        try
        {
            //string query_main = "SELECT ROW_NUMBER() OVER (ORDER BY REFNO) AS 'SLNO',IFSCCODE,ACCTYPEID,ACCNO,BENEFICIARY,HNO,STREET,LOC,AREACODE,NETPAYBLE,REFNO +': '+ PR_NAME,STATUS,REFNO,HOSPCODE,HOSPNAME FROM (SELECT ROW_NUMBER() OVER (ORDER BY REFNO) AS 'SLNO',IFSCCODE,ACCTYPEID,ACCNO,BENEFICIARY,HNO,STREET,LOC,AREACODE,NETPAYBLE,PR_NAME,'VALID' STATUS,(CASE WHEN ACCNO IS NULL THEN 1 ELSE 0 END) ORDERDATA,REFNO,HOSPCODE,ENTITYNAME HOSPNAME  FROM (SELECT a.REFNO,PR_NAME,PROVIDERCODE,HOSPCODE,ROUND(NETPAYBLE,0) NETPAYBLE FROM patientinfodetails a,tpadetails b,payer_eftdata c WHERE a.REFNO=b.refno and  a.REFNO=c.refno AND CLAIMAPPAMOUNT>0 AND TPACODE=? AND EFTFILEID IS NULL and a.refno IN(" + refnos + ")) a LEFT OUTER JOIN (SELECT IFSCCODE,ACCTYPEID,ACCNO,BENEFICIARY,PROVIDERCODE,HNO,STREET,LOC,AREACODE,ENTITYNAME  FROM PROVIDER_BANK a,HSENTITY_VIEW b WHERE a.PROVIDERCODE=b.ENTITYCODE AND a.PAYERCODE=?) b ON b.PROVIDERCODE=a.HOSPCODE)AK ORDER BY ORDERDATA ASC ";
            // string query_main = "select a.*,c.hno hno1,c.street street1,c.loc loc1,mh.EMAIL from (SELECT ROW_NUMBER() OVER (ORDER BY REFNO) AS 'SLNO',IFSCCODE,ACCTYPEID,ACCNO,BENEFICIARY,HNO,STREET,LOC,AREACODE,NETPAYBLE,REFNO +': '+ PR_NAME REfName,STATUS,REFNO,HOSPCODE,HOSPNAME,bankcode FROM (SELECT ROW_NUMBER() OVER (ORDER BY REFNO) AS 'SLNO',bankcode,IFSCCODE,ACCTYPEID,ACCNO,BENEFICIARY,HNO,STREET,LOC,AREACODE,NETPAYBLE,PR_NAME,'VALID' STATUS,(CASE WHEN ACCNO IS NULL THEN 1 ELSE 0 END) ORDERDATA,REFNO,HOSPCODE,ENTITYNAME HOSPNAME  FROM (SELECT a.REFNO,PR_NAME,PROVIDERCODE,HOSPCODE,ROUND(NETPAYBLE,0) NETPAYBLE FROM patientinfodetails a,tpadetails b,payer_eftdata c WHERE a.REFNO=b.refno and  a.REFNO=c.refno AND CLAIMAPPAMOUNT>0 AND TPACODE=? AND (EFTFILEID IS NULL or EFTFILEID='')s and a.refno IN(" + refnos + ")) a LEFT OUTER JOIN (SELECT IFSCCODE,ACCTYPEID,ACCNO,BENEFICIARY,PROVIDERCODE,HNO,STREET,LOC,AREACODE,ENTITYNAME,bankcode  FROM PROVIDER_BANK a,HSENTITY_VIEW b WHERE a.PROVIDERCODE=b.ENTITYCODE AND a.PAYERCODE=?) b ON b.PROVIDERCODE=a.HOSPCODE)a)a LEFT OUTER JOIN MASTERBANK c ON (a.BANKCODE=c.entitycode)left outer join MASTERHOSPITAL MH on(a.HOSPCODE=mh.HOSPCODE)";
            //string query_main = "select a.*,c.hno hno1,c.street street1,c.loc loc1,mh.EMAIL from (SELECT ROW_NUMBER() OVER (ORDER BY REFNO) AS 'SLNO',IFSCCODE,ACCTYPEID,ACCNO,BENEFICIARY,HNO,STREET,LOC,AREACODE,NETPAYBLE,REFNO +': '+ PR_NAME REfName,STATUS,REFNO,HOSPCODE,HOSPNAME,bankcode FROM (SELECT ROW_NUMBER() OVER (ORDER BY REFNO) AS 'SLNO',bankcode,IFSCCODE,ACCTYPEID,ACCNO,BENEFICIARY,HNO,STREET,LOC,AREACODE,NETPAYBLE,PR_NAME,'VALID' STATUS,(CASE WHEN ACCNO IS NULL THEN 1 ELSE 0 END) ORDERDATA,REFNO,HOSPCODE,ENTITYNAME HOSPNAME  FROM (SELECT a.REFNO,PR_NAME,PROVIDERCODE,HOSPCODE,ROUND(NETPAYBLE,0) NETPAYBLE        FROM patientinfodetails a,tpadetails b,payer_eftdata c WHERE a.REFNO=b.refno and  a.REFNO=c.refno AND CLAIMAPPAMOUNT>0 AND TPACODE=? AND (EFTFILEID IS NULL or EFTFILEID='') and a.refno IN(" + refnos + ")) a LEFT OUTER JOIN (SELECT IFSCCODE,ACCTYPEID,ACCNO,BENEFICIARY,PROVIDERCODE,HNO,STREET,LOC,AREACODE,ENTITYNAME,bankcode  FROM PROVIDER_BANK a,HSENTITY_VIEW b WHERE a.PROVIDERCODE=b.ENTITYCODE AND a.PAYERCODE=?) b ON b.PROVIDERCODE=a.HOSPCODE)a)a LEFT OUTER JOIN MASTERBANK c ON (a.BANKCODE=c.entitycode)left outer join MASTERHOSPITAL MH on(a.HOSPCODE=mh.HOSPCODE)";
            string query_main = "select a.*,c.hno hno1,c.street street1,c.loc loc1,mh.EMAIL from (SELECT ROW_NUMBER() OVER (ORDER BY REFNO) AS 'SLNO',IFSCCODE,ACCTYPEID,ACCNO,BENEFICIARY,HNO,STREET,LOC,AREACODE,NETPAYBLE,REFNO +': '+ PR_NAME REfName,STATUS,PARENT_REFNO,REFNO,HOSPCODE,HOSPNAME,bankcode FROM (SELECT ROW_NUMBER() OVER (ORDER BY REFNO) AS 'SLNO',bankcode,IFSCCODE,ACCTYPEID,ACCNO,BENEFICIARY,HNO,STREET,LOC,AREACODE,NETPAYBLE,PR_NAME,'VALID' STATUS,(CASE WHEN ACCNO IS NULL THEN 1 ELSE 0 END) ORDERDATA,PARENT_REFNO,REFNO,HOSPCODE,ENTITYNAME HOSPNAME  FROM (select d.REFNO PARENT_REFNO,d.RESET_REFNO REFNO,a.PR_NAME,c.PROVIDERCODE,b.HOSPODE HOSPCODE,ROUND(c.NETPAYBLE,0)NETPAYBLE from OP_CLAIMS_RESETTLEMENTS_INFO d inner join op_patientinfodetails a on(d.REFNO=a.REFNO) inner join op_tpadetails b on(d.REFNO=b.REFNO) left outer join op_payer_eftdata c on (d.RESET_REFNO=c.REFNO) where d.RESETTLEMENT_AMT>0 and d.ENTITYCODE=? and (c.EFTFILEID IS NULL or c.EFTFILEID='') and d.RESET_REFNO IN(" + refnos + "))a LEFT OUTER JOIN  (SELECT IFSCCODE,ACCTYPEID,ACCNO,BENEFICIARY,PROVIDERCODE,HNO,STREET,LOC,AREACODE,ENTITYNAME,bankcode  FROM OP_PROVIDER_BANK a,HSENTITY_VIEW b WHERE a.PROVIDERCODE=b.ENTITYCODE AND a.PAYERCODE=?) b ON b.PROVIDERCODE=a.HOSPCODE)a)a LEFT OUTER JOIN MASTERBANK c ON (a.BANKCODE=c.entitycode)left outer join MASTERHOSPITAL MH on(a.HOSPCODE=mh.HOSPCODE)";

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

    public DataTable CashLessResettlementSearch_EFT(string entitytype, string entitycode, string userId, string eftFileId, string eftFileName, string createdBy, string confirmBy, string paymentStatus)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;
        try
        {
            cmd = new SqlCommand("USP_OP_RESETTLEMENT_CASHLESS_SEARCH_EFT", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@EntityCode", entitycode);
            cmd.Parameters.AddWithValue("@UserId", userId);

            if (eftFileId.Length > 2)
            {
                cmd.Parameters.AddWithValue("@EftFileId", eftFileId);
            }
            else
            {
                cmd.Parameters.AddWithValue("@EftFileId", DBNull.Value);
            }
            if (eftFileName.Length > 2)
            {
                cmd.Parameters.AddWithValue("@EftFileName", eftFileName);
            }
            else
            {
                cmd.Parameters.AddWithValue("@EftFileName", DBNull.Value);
            }

            if (createdBy.Length > 2)
            {
                cmd.Parameters.AddWithValue("@CreatedBy", createdBy);
            }
            else
            {
                cmd.Parameters.AddWithValue("@CreatedBy", DBNull.Value);
            }

            if (confirmBy.Length > 2)
            {
                cmd.Parameters.AddWithValue("@ConfirmBy", confirmBy);
            }
            else
            {
                cmd.Parameters.AddWithValue("@ConfirmBy", DBNull.Value);
            }

            if (paymentStatus.Length > 3)
            {
                cmd.Parameters.AddWithValue("@PaymentStatus", paymentStatus);
            }
            else
            {
                cmd.Parameters.AddWithValue("@PaymentStatus", DBNull.Value);
            }

            cmd.CommandTimeout = 1000;
            da = new SqlDataAdapter(cmd);
            dt = new DataTable();
            da.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (da != null) da.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }

    public DataTable CashLessResettlementSearch(string entitytype, string entitycode, string userId, string refno, string name, string urnNo, string eftFileId, string eftFileName, string createdBy, string confirmBy, string tpaZone, string hospCode, string paymentStatus)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;
        try
        {
            cmd = new SqlCommand("USP_OP_RESETTLEMENT_CASHLESS_SEARCH", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@EntityCode", entitycode);
            cmd.Parameters.AddWithValue("@UserId", userId);


            if (refno.Length > 2)
            {
                cmd.Parameters.AddWithValue("@Refno", refno);
            }
            else
            {
                cmd.Parameters.AddWithValue("@RefNo", DBNull.Value);
            }

            if (name.Length > 2)
            {
                cmd.Parameters.AddWithValue("@Name", name);
            }
            else
            {
                cmd.Parameters.AddWithValue("@Name", DBNull.Value);
            }

            if (urnNo.Length > 2)
            {
                cmd.Parameters.AddWithValue("@UrnNo", urnNo);
            }
            else
            {
                cmd.Parameters.AddWithValue("@UrnNo", DBNull.Value);
            }

            if (eftFileId.Length > 2)
            {
                cmd.Parameters.AddWithValue("@EftFileId", eftFileId);
            }
            else
            {
                cmd.Parameters.AddWithValue("@EftFileId", DBNull.Value);
            }

            if (eftFileName.Length > 2)
            {
                cmd.Parameters.AddWithValue("@EftFileName", eftFileName);
            }
            else
            {
                cmd.Parameters.AddWithValue("@EftFileName", DBNull.Value);
            }

            if (createdBy.Length > 2)
            {
                cmd.Parameters.AddWithValue("@CreatedBy", createdBy);
            }
            else
            {
                cmd.Parameters.AddWithValue("@CreatedBy", DBNull.Value);
            }

            if (confirmBy.Length > 2)
            {
                cmd.Parameters.AddWithValue("@ConfirmBy", confirmBy);
            }
            else
            {
                cmd.Parameters.AddWithValue("@ConfirmBy", DBNull.Value);
            }

            if (tpaZone.Length > 3)
            {
                cmd.Parameters.AddWithValue("@TpaZone", tpaZone);
            }
            else
            {
                cmd.Parameters.AddWithValue("@TpaZone", DBNull.Value);
            }

            if (hospCode.Length == 0 || hospCode == "0")
            {
                cmd.Parameters.AddWithValue("@HospCode", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("@HospCode", hospCode);
            }

            if (paymentStatus.Length > 3)
            {
                cmd.Parameters.AddWithValue("@PaymentStatus", paymentStatus);
            }
            else
            {
                cmd.Parameters.AddWithValue("@PaymentStatus", DBNull.Value);
            }

            cmd.CommandTimeout = 1000;
            da = new SqlDataAdapter(cmd);
            dt = new DataTable();
            da.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (da != null) da.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }

    public DataTable GenerateResettlementMIS(string entitytype, string entitycode, string userid, string TPAZone, string hospCode, string status, string district, string fromDate, string toDate)
    {

        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;

        try
        {
            cmd = new SqlCommand("USP_OP_RESETTLEMENT_MIS", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@TpaCode", entitycode);
            cmd.Parameters.AddWithValue("@UserId", userid.ToLower());

            if (TPAZone.Length > 3)
            {
                cmd.Parameters.AddWithValue("@TpaZone", TPAZone);
            }
            else
            {
                cmd.Parameters.AddWithValue("@TpaZone", DBNull.Value);
            }

            if (hospCode.Length == 0 || hospCode.ToLower() == "all")
            {
                cmd.Parameters.AddWithValue("@HospCode", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("@HospCode", hospCode);
            }

            if (district.Length > 3)
            {
                cmd.Parameters.AddWithValue("@City", district);
            }
            else
            {
                cmd.Parameters.AddWithValue("@City", DBNull.Value);
            }

            if (status.Length > 3)
            {
                cmd.Parameters.AddWithValue("@PaymentStatus", status);
            }
            else
            {
                cmd.Parameters.AddWithValue("@PaymentStatus", DBNull.Value);
            }

            if (fromDate.Length > 3)
            {
                cmd.Parameters.AddWithValue("@StartDate", fromDate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@StartDate", DBNull.Value);
            }

            if (toDate.Length > 3)
            {
                cmd.Parameters.AddWithValue("@EndDate", toDate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@EndDate", DBNull.Value);
            }

            cmd.CommandTimeout = 1000;
            da = new SqlDataAdapter(cmd);
            dt = new DataTable();
            da.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (da != null) da.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }

    public DataTable CashLessInbox(string entitycode, string userId, string tpaZone, string hospCode)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;
        try
        {
            cmd = new SqlCommand("USP_OP_CASHLESS_INBOX_V1", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@EntityCode", entitycode);
            cmd.Parameters.AddWithValue("@UserId", userId);

            if (tpaZone.Length > 3)
            {
                cmd.Parameters.AddWithValue("@TpaZone", tpaZone);
            }
            else
            {
                cmd.Parameters.AddWithValue("@TpaZone", DBNull.Value);
            }

            if (hospCode.Length == 0 || hospCode == "0")
            {
                cmd.Parameters.AddWithValue("@HospCode", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("@HospCode", hospCode);
            }

            cmd.CommandTimeout = 1000;
            da = new SqlDataAdapter(cmd);
            dt = new DataTable();
            da.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (da != null) da.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }

    public DataTable CashLessSearch(string entitytype, string entitycode, string userId, string refno, string name, string urnNo, string eftFileId, string eftFileName, string createdBy, string confirmBy, string tpaZone, string hospCode, string paymentStatus, string frmdate, string todate)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;
        try
        {
            cmd = new SqlCommand("USP_OP_CASHLESS_SEARCH_V1", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@EntityCode", entitycode);
            cmd.Parameters.AddWithValue("@UserId", userId);


            if (refno.Length > 2)
            {
                cmd.Parameters.AddWithValue("@Refno", refno);
            }
            else
            {
                cmd.Parameters.AddWithValue("@RefNo", DBNull.Value);
            }

            if (name.Length > 2)
            {
                cmd.Parameters.AddWithValue("@Name", name);
            }
            else
            {
                cmd.Parameters.AddWithValue("@Name", DBNull.Value);
            }

            if (urnNo.Length > 2)
            {
                cmd.Parameters.AddWithValue("@UrnNo", urnNo);
            }
            else
            {
                cmd.Parameters.AddWithValue("@UrnNo", DBNull.Value);
            }

            if (eftFileId.Length > 2)
            {
                cmd.Parameters.AddWithValue("@EftFileId", eftFileId);
            }
            else
            {
                cmd.Parameters.AddWithValue("@EftFileId", DBNull.Value);
            }

            if (eftFileName.Length > 2)
            {
                cmd.Parameters.AddWithValue("@EftFileName", eftFileName);
            }
            else
            {
                cmd.Parameters.AddWithValue("@EftFileName", DBNull.Value);
            }

            if (createdBy.Length > 2)
            {
                cmd.Parameters.AddWithValue("@CreatedBy", createdBy);
            }
            else
            {
                cmd.Parameters.AddWithValue("@CreatedBy", DBNull.Value);
            }

            if (confirmBy.Length > 2)
            {
                cmd.Parameters.AddWithValue("@ConfirmBy", confirmBy);
            }
            else
            {
                cmd.Parameters.AddWithValue("@ConfirmBy", DBNull.Value);
            }

            if (tpaZone.Length > 3)
            {
                cmd.Parameters.AddWithValue("@TpaZone", tpaZone);
            }
            else
            {
                cmd.Parameters.AddWithValue("@TpaZone", DBNull.Value);
            }

            if (hospCode.Length == 0 || hospCode == "0")
            {
                cmd.Parameters.AddWithValue("@HospCode", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("@HospCode", hospCode);
            }

            if (paymentStatus.Length > 3)
            {
                cmd.Parameters.AddWithValue("@PaymentStatus", paymentStatus);
            }
            else
            {
                cmd.Parameters.AddWithValue("@PaymentStatus", DBNull.Value);
            }
            if (frmdate.Length > 3)
            {
                cmd.Parameters.AddWithValue("@frmdate", frmdate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@frmdate", DBNull.Value);
            }
            if (todate.Length > 3)
            {
                cmd.Parameters.AddWithValue("@todate", todate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@todate", DBNull.Value);
            }

            cmd.CommandTimeout = 1000;
            da = new SqlDataAdapter(cmd);
            dt = new DataTable();
            da.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (da != null) da.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }

    public DataTable CashLessSearch_EFT(string entitytype, string entitycode, string userId, string eftFileId, string eftFileName, string createdBy, string confirmBy, string paymentStatus,string frmdate,string todate)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;
        try
        {
            cmd = new SqlCommand("USP_OP_CASHLESS_SEARCH_EFT_v1", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@EntityCode", entitycode);
            cmd.Parameters.AddWithValue("@UserId", userId);

            if (eftFileId.Length > 2)
            {
                cmd.Parameters.AddWithValue("@EftFileId", eftFileId);
            }
            else
            {
                cmd.Parameters.AddWithValue("@EftFileId", DBNull.Value);
            }
            if (eftFileName.Length > 2)
            {
                cmd.Parameters.AddWithValue("@EftFileName", eftFileName);
            }
            else
            {
                cmd.Parameters.AddWithValue("@EftFileName", DBNull.Value);
            }

            if (createdBy.Length > 2)
            {
                cmd.Parameters.AddWithValue("@CreatedBy", createdBy);
            }
            else
            {
                cmd.Parameters.AddWithValue("@CreatedBy", DBNull.Value);
            }

            if (confirmBy.Length > 2)
            {
                cmd.Parameters.AddWithValue("@ConfirmBy", confirmBy);
            }
            else
            {
                cmd.Parameters.AddWithValue("@ConfirmBy", DBNull.Value);
            }

            if (paymentStatus.Length > 3)
            {
                cmd.Parameters.AddWithValue("@PaymentStatus", paymentStatus);
            }
            else
            {
                cmd.Parameters.AddWithValue("@PaymentStatus", DBNull.Value);
            }
            if (frmdate.Length > 3)
            {
                cmd.Parameters.AddWithValue("@frmdate", frmdate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@frmdate", DBNull.Value);
            }
            if (todate.Length > 3)
            {
                cmd.Parameters.AddWithValue("@todate", todate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@todate", DBNull.Value);
            }

            cmd.CommandTimeout = 1000;
            da = new SqlDataAdapter(cmd);
            dt = new DataTable();
            da.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (da != null) da.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }
    #endregion
    #endregion
}
