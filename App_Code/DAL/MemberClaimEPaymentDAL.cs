using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;
using System.Globalization;
using System.Data.SqlClient;

/// <summary>
/// Summary description for MemberClaimEPaymentDAL
/// </summary>
public class MemberClaimEPaymentDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    SqlConnection conn1 = new SqlConnection(ConfigurationManager.ConnectionStrings["sqlConn2"].ConnectionString);
    #endregion

    #region CONSTRUCTOR
    public MemberClaimEPaymentDAL()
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
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;
        try
        {
            cmd = new SqlCommand("USP_CASHLESS_SEARCH_v1", conn1);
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

    public DataTable CashLessSearch_EFT(string entitytype, string entitycode, string userId, string eftFileId, string eftFileName, string createdBy, string confirmBy, string paymentStatus,string frmdate, string todate)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;
        try
        {
            cmd = new SqlCommand("USP_CASHLESS_SEARCH_EFT_v1", conn1);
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
            
            //Added by Nithya on 14/1/2015 - Zone Filtration
            if (Zone.Length > 1)
            {
                condquery += " AND TPAZONE=? ";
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
                    query_main = "select * from(SELECT a.*,Convert(varchar(10),CLAIMPROTIME,103)+' '+ RIGHT(Convert(varchar,CLAIMPROTIME,100),7) CLAIMPROTIME1,b.EFTREFID,b.CANCELTIME,b.CREATIONTIME,Convert(varchar(10),b.CREATIONTIME,103)+' '+ RIGHT(Convert(varchar,b.CREATIONTIME,100),7)CREATIONTIME1,b.CREATEDBY,b.CONFIRMBY,b.CONFIRMTIME,Convert(varchar(10),b.CONFIRMTIME,103)+' '+ RIGHT(Convert(varchar,b.CONFIRMTIME,100),7)CONFIRMTIME1,'N' CHKBOX, CONVERT(varchar(6), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 60), 2) timediff FROM(SELECT a.*,b.EFTFILEID,FLOOR(ST) ST,FLOOR(CLAIMPROCESSFEE)CLAIMPROCESSFEE,FLOOR(TDS) TDS,FLOOR(NETPAYBLE) NETPAYBLE,(CASE WHEN b.PAYMENTSTATUS IS NULL THEN 'UNPAID' WHEN b.PAYMENTSTATUS = 'CANCELLED' THEN 'NEFT RETURN' ELSE b.PAYMENTSTATUS END) STATUS,FLOOR(ADVANCEAMT) ADVANCEAMT,OTHER_DEDUCTION_AMT  FROM( SELECT a.REFNO,PR_NAME,HOSPNAME ENTITYNAME,PR_TPAID,CLAIMSTATUS,CLAIMPROTIME,FLOOR(CLAIMAPPAMOUNT) CLAIMAPPAMOUNT,FLOOR(b.BILLTOT) BILLTOT,HOSPCODE,TPACODE,TPAZONE FROM patientinfodetails a,tpadetails c,hospdetails d,EXTENDED_CLAIMS b WHERE a.refno=b.refno and a.refno=c.refno and a.refno=d.refno AND CLAIM_HIST_TABLE_SZ=b.HID AND CLAIMAPPAMOUNT>0  AND HOSPCODE=? " + datequery + " ) a  LEFT OUTER JOIN PAYER_EFTDATA b ON(a.refno=b.refno) where ADVPAYMENTSTATUS <>'UNPAID' OR ADVPAYMENTSTATUS is null) a  LEFT OUTER JOIN PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID))r1 where refno is not null " + condquery + searchquery;
                }
                else
                {
                    if (isClaimsHeadEnable)
                    {
                        query_main = "select * from(SELECT a.*, Convert(varchar(10),CLAIMPROTIME,103)+' '+ RIGHT(Convert(varchar,CLAIMPROTIME,100),7)  CLAIMPROTIME1,b.EFTREFID,b.CANCELTIME,b.CREATIONTIME,Convert(varchar(10),CREATIONTIME,103)+' '+ RIGHT(Convert(varchar,CREATIONTIME,100),7) CREATIONTIME1,b.CREATEDBY,b.CONFIRMBY,b.CONFIRMTIME,Convert(varchar(10),CONFIRMTIME,103)+' '+ RIGHT(Convert(varchar,CONFIRMTIME,100),7) CONFIRMTIME1,'N' CHKBOX, CONVERT(varchar(6), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 60), 2) timediff FROM (SELECT a.*,b.EFTFILEID,FLOOR(ST) ST,FLOOR(CLAIMPROCESSFEE)CLAIMPROCESSFEE,FLOOR(TDS) TDS,FLOOR(NETPAYBLE) NETPAYBLE,(CASE WHEN b.PAYMENTSTATUS IS NULL THEN 'UNPAID' WHEN b.PAYMENTSTATUS = 'CANCELLED' THEN 'NEFT RETURN' ELSE b.PAYMENTSTATUS END) STATUS,FLOOR(ADVANCEAMT) ADVANCEAMT,OTHER_DEDUCTION_AMT FROM ( SELECT a.REFNO,PR_NAME,HOSPNAME ENTITYNAME,PR_TPAID,CLAIMSTATUS,CLAIMPROTIME,FLOOR(CLAIMAPPAMOUNT) CLAIMAPPAMOUNT,FLOOR(b.BILLTOT) BILLTOT,HOSPCODE,TPACODE,TPAZONE FROM patientinfodetails a,tpadetails c,hospdetails d,EXTENDED_CLAIMS b WHERE a.refno=b.refno and a.refno=c.refno and a.refno=d.refno AND CLAIM_HIST_TABLE_SZ=b.HID AND CLAIMAPPAMOUNT>0 and CLAIMHEAD_STATUS is not null and  TPACODE=?  " + datequery + ") a  LEFT OUTER JOIN PAYER_EFTDATA b ON(a.refno=b.refno) where ADVPAYMENTSTATUS <>'UNPAID' OR ADVPAYMENTSTATUS is null) a  LEFT OUTER JOIN PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID)) a where refno is not null " + condquery + searchquery;
                    }
                    else
                    {
                        //query_main = "select * from(SELECT a.*,Convert(varchar(10),CLAIMPROTIME,103)+' '+ RIGHT(Convert(varchar,CLAIMPROTIME,100),7) CLAIMPROTIME1,b.EFTREFID,b.CANCELTIME,b.CREATIONTIME,Convert(varchar(10),b.CREATIONTIME,103)+' '+ RIGHT(Convert(varchar,b.CREATIONTIME,100),7) CREATIONTIME1,b.CREATEDBY,b.CONFIRMBY,b.CONFIRMTIME,Convert(varchar(10),b.CONFIRMTIME,103)+' '+ RIGHT(Convert(varchar,b.CONFIRMTIME,100),7) CONFIRMTIME1,'N' CHKBOX FROM(SELECT a.*,b.EFTFILEID,FLOOR(ST) ST,FLOOR(CLAIMPROCESSFEE)CLAIMPROCESSFEE,FLOOR(TDS) TDS,FLOOR(NETPAYBLE) NETPAYBLE,(CASE WHEN b.PAYMENTSTATUS IS NULL THEN 'UNPAID' ELSE b.PAYMENTSTATUS END) STATUS,FLOOR(ADVANCEAMT) ADVANCEAMT FROM( SELECT a.REFNO,PR_NAME,HOSPNAME ENTITYNAME,PR_TPAID,CLAIMSTATUS,CLAIMPROTIME,FLOOR(CLAIMAPPAMOUNT) CLAIMAPPAMOUNT,FLOOR(b.BILLTOT) BILLTOT,HOSPCODE,TPACODE FROM patientinfodetails a,tpadetails c,hospdetails d,EXTENDED_CLAIMS b WHERE a.refno=b.refno and a.refno=c.refno and a.refno=d.refno AND CLAIM_HIST_TABLE_SZ=b.HID AND CLAIMAPPAMOUNT>0  AND TPACODE=? " + datequery + " ) a  LEFT OUTER JOIN PAYER_EFTDATA b ON(a.refno=b.refno) where ADVPAYMENTSTATUS <>'UNPAID' OR ADVPAYMENTSTATUS is null) a  LEFT OUTER JOIN PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID))r1 where refno is not null " + condquery + searchquery;
                        query_main = "select * from(SELECT a.*,Convert(varchar(10),CLAIMPROTIME,103)+' '+ RIGHT(Convert(varchar,CLAIMPROTIME,100),7) CLAIMPROTIME1,b.EFTREFID,b.CANCELTIME,b.CREATIONTIME,Convert(varchar(10),b.CREATIONTIME,103)+' '+ RIGHT(Convert(varchar,b.CREATIONTIME,100),7) CREATIONTIME1,b.CREATEDBY,b.CONFIRMBY,b.CONFIRMTIME,Convert(varchar(10),b.CONFIRMTIME,103)+' '+ RIGHT(Convert(varchar,b.CONFIRMTIME,100),7) CONFIRMTIME1,'N' CHKBOX FROM(SELECT a.*,b.EFTFILEID,FLOOR(ST) ST,FLOOR(CLAIMPROCESSFEE)CLAIMPROCESSFEE,FLOOR(TDS) TDS,FLOOR(NETPAYBLE) NETPAYBLE,(CASE WHEN b.PAYMENTSTATUS IS NULL THEN 'UNPAID' WHEN b.PAYMENTSTATUS = 'CANCELLED' THEN 'NEFT RETURN' ELSE b.PAYMENTSTATUS END) STATUS,FLOOR(ADVANCEAMT) ADVANCEAMT,OTHER_DEDUCTION_AMT FROM( SELECT a.REFNO,PR_NAME,HOSPNAME ENTITYNAME,PR_TPAID,CLAIMSTATUS,CLAIMPROTIME,FLOOR(CLAIMAPPAMOUNT) CLAIMAPPAMOUNT,b.BILLTOT BILLTOT,HOSPCODE,TPACODE,TPAZONE FROM patientinfodetails a,tpadetails c,hospdetails d,EXTENDED_CLAIMS b WHERE a.refno=b.refno and a.refno=c.refno and a.refno=d.refno AND CLAIM_HIST_TABLE_SZ=b.HID AND CLAIMAPPAMOUNT>0  AND TPACODE=? " + datequery + " ) a  LEFT OUTER JOIN PAYER_EFTDATA b ON(a.refno=b.refno) where ADVPAYMENTSTATUS <>'UNPAID' OR ADVPAYMENTSTATUS is null) a  LEFT OUTER JOIN PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID))r1 where refno is not null " + condquery + searchquery;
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
                        query_main = " select *,zu.USERID from (select * from(SELECT a.*, Convert(varchar(10),CLAIMPROTIME,103)+' '+ RIGHT(Convert(varchar,CLAIMPROTIME,100),7)  CLAIMPROTIME1,b.EFTREFID,b.CANCELTIME,b.CREATIONTIME,Convert(varchar(10),CREATIONTIME,103)+' '+ RIGHT(Convert(varchar,CREATIONTIME,100),7) CREATIONTIME1,b.CREATEDBY,b.CONFIRMBY,b.CONFIRMTIME,Convert(varchar(10),CONFIRMTIME,103)+' '+ RIGHT(Convert(varchar,CONFIRMTIME,100),7) CONFIRMTIME1,'N' CHKBOX, CONVERT(varchar(6), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 60), 2) timediff FROM (SELECT a.*,b.EFTFILEID,FLOOR(ST) ST,FLOOR(CLAIMPROCESSFEE)CLAIMPROCESSFEE,FLOOR(TDS) TDS,FLOOR(NETPAYBLE) NETPAYBLE,(CASE WHEN b.PAYMENTSTATUS IS NULL THEN 'UNPAID' WHEN b.PAYMENTSTATUS = 'CANCELLED' THEN 'NEFT RETURN' ELSE b.PAYMENTSTATUS END) STATUS,FLOOR(ADVANCEAMT) ADVANCEAMT,OTHER_DEDUCTION_AMT FROM ( SELECT a.REFNO,PR_NAME,HOSPNAME ENTITYNAME,PR_TPAID,CLAIMSTATUS,CLAIMPROTIME,FLOOR(CLAIMAPPAMOUNT) CLAIMAPPAMOUNT,FLOOR(b.BILLTOT) BILLTOT,HOSPCODE,TPACODE,TPAZONE,b.CLAIMHEAD_BY FROM patientinfodetails a with (nolock),tpadetails c with (nolock),hospdetails d with (nolock),EXTENDED_CLAIMS b with (nolock) WHERE a.refno=b.refno and a.refno=c.refno and a.refno=d.refno AND CLAIM_HIST_TABLE_SZ=b.HID AND CLAIMAPPAMOUNT>0 and CLAIMHEAD_STATUS is not null and  TPACODE=? " + datequery + " ) a  LEFT OUTER JOIN PAYER_EFTDATA b with (nolock) ON(a.refno=b.refno) where ADVPAYMENTSTATUS <>'UNPAID' OR ADVPAYMENTSTATUS is null) a  LEFT OUTER JOIN PAYER_EFTFILE b with (nolock) ON(a.EFTFILEID=b.EFTFILEID)) a where refno is not null " + condquery + searchquery + " ) z LEFT OUTER JOIN ZONEGROUPZONEAFFILIATION ZZ on z.TPAZONE=ZZ.ZONENAME LEFT OUTER JOIN ZONEGROUPUSERIDAFFILIATION ZU on ZZ.ZONEGROUPID=ZU.ZONEGROUPID where  zu.USERID=? and CLAIMHEAD_BY in (select ch.USERID from ZONEGROUPUSERIDAFFILIATION ch inner join LOGINDETAILS u on u.USERID=ch.USERID and ch.ENTITYCODE=u.ENTITYCODE where ch.ZONEGROUPID=zz.ZONEGROUPID and u.USERROLE='Claims Head' and ch.ENTITYCODE=TPACODE) " + condquery1;
                    }
                    else
                    {
                        query_main = " select *,zu.USERID from (select r1.* from(SELECT a.*,Convert(varchar(10),CLAIMPROTIME,103)+' '+ RIGHT(Convert(varchar,CLAIMPROTIME,100),7) CLAIMPROTIME1,b.EFTREFID,b.CANCELTIME,b.CREATIONTIME,Convert(varchar(10),b.CREATIONTIME,103)+' '+ RIGHT(Convert(varchar,b.CREATIONTIME,100),7) CREATIONTIME1,b.CREATEDBY,b.CONFIRMBY,b.CONFIRMTIME,Convert(varchar(10),b.CONFIRMTIME,103)+' '+ RIGHT(Convert(varchar,b.CONFIRMTIME,100),7) CONFIRMTIME1,'N' CHKBOX, CONVERT(varchar(6), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 60), 2) timediff FROM(SELECT a.*,b.EFTFILEID,FLOOR(ST) ST,FLOOR(CLAIMPROCESSFEE)CLAIMPROCESSFEE,FLOOR(TDS) TDS,FLOOR(NETPAYBLE) NETPAYBLE,(CASE WHEN b.PAYMENTSTATUS IS NULL THEN 'UNPAID' WHEN b.PAYMENTSTATUS = 'CANCELLED' THEN 'NEFT RETURN' ELSE b.PAYMENTSTATUS END) STATUS,FLOOR(ADVANCEAMT) ADVANCEAMT,OTHER_DEDUCTION_AMT FROM( SELECT a.REFNO,PR_NAME,HOSPNAME ENTITYNAME,PR_TPAID,CLAIMSTATUS,CLAIMPROTIME,FLOOR(CLAIMAPPAMOUNT) CLAIMAPPAMOUNT,b.BILLTOT BILLTOT,HOSPCODE,TPACODE,TPAZONE,b.CLAIMHEAD_BY FROM patientinfodetails a with (nolock),tpadetails c with (nolock),hospdetails d with (nolock),EXTENDED_CLAIMS b with (nolock) WHERE a.refno=b.refno and a.refno=c.refno and a.refno=d.refno AND CLAIM_HIST_TABLE_SZ=b.HID AND CLAIMAPPAMOUNT>0  AND TPACODE=? " + datequery + " ) a  LEFT OUTER JOIN PAYER_EFTDATA b ON(a.refno=b.refno) where ADVPAYMENTSTATUS <>'UNPAID' OR ADVPAYMENTSTATUS is null) a  LEFT OUTER JOIN PAYER_EFTFILE b with (nolock) ON(a.EFTFILEID=b.EFTFILEID))r1 where refno is not null " + condquery + searchquery + " ) z LEFT OUTER JOIN ZONEGROUPZONEAFFILIATION ZZ with (nolock) on z.TPAZONE=ZZ.ZONENAME LEFT OUTER JOIN ZONEGROUPUSERIDAFFILIATION ZU with (nolock) on ZZ.ZONEGROUPID=ZU.ZONEGROUPID where zu.USERID=?   and CLAIMHEAD_BY in (select ch.USERID from ZONEGROUPUSERIDAFFILIATION ch with (nolock) inner join LOGINDETAILS u with (nolock) on u.USERID=ch.USERID and ch.ENTITYCODE=u.ENTITYCODE where ch.ZONEGROUPID=zz.ZONEGROUPID and u.USERROLE='Claims Head' and ch.ENTITYCODE=TPACODE) " + condquery1;
                    }
                }

            }

            cmd = new OleDbCommand(query_main, conn);
            cmd.Parameters.AddWithValue("ventitycode", entitycode);

            if (Provider.Length > 1)
            {
                cmd.Parameters.AddWithValue("HOSPCODE", Provider);
            }
            //Added by Nithya on 14/1/2015 - Zone Filtration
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
            //string query_main = "select a.*,c.hno hno1,c.street street1,c.loc loc1,mh.EMAIL from (SELECT ROW_NUMBER() OVER (ORDER BY REFNO) AS 'SLNO',IFSCCODE,ACCTYPEID,ACCNO,BENEFICIARY,HNO,STREET,LOC,AREACODE,NETPAYBLE,REFNO +': '+ PR_NAME REfName,STATUS,REFNO,HOSPCODE,HOSPNAME,bankcode FROM (SELECT ROW_NUMBER() OVER (ORDER BY REFNO) AS 'SLNO',bankcode,IFSCCODE,ACCTYPEID,ACCNO,BENEFICIARY,HNO,STREET,LOC,AREACODE,NETPAYBLE,PR_NAME,'VALID' STATUS,(CASE WHEN ACCNO IS NULL THEN 1 ELSE 0 END) ORDERDATA,REFNO,HOSPCODE,ENTITYNAME HOSPNAME  FROM (SELECT a.REFNO,PR_NAME,PROVIDERCODE,HOSPCODE,ROUND(NETPAYBLE,0) NETPAYBLE        FROM patientinfodetails a,tpadetails b,payer_eftdata c WHERE a.REFNO=b.refno and  a.REFNO=c.refno AND CLAIMAPPAMOUNT>0 AND TPACODE=? AND (EFTFILEID IS NULL or EFTFILEID='') and a.refno IN(" + refnos + ")) a LEFT OUTER JOIN (SELECT IFSCCODE,ACCTYPEID,ACCNO,BENEFICIARY,PROVIDERCODE,HNO,STREET,LOC,AREACODE,ENTITYNAME,bankcode  FROM PROVIDER_BANK a,HSENTITY_VIEW b WHERE a.PROVIDERCODE=b.ENTITYCODE AND a.PAYERCODE=?) b ON b.PROVIDERCODE=a.HOSPCODE)a)a LEFT OUTER JOIN MASTERBANK c ON (a.BANKCODE=c.entitycode)left outer join MASTERHOSPITAL MH on(a.HOSPCODE=mh.HOSPCODE)";

            string eftQry = string.Empty;
            if (!String.IsNullOrEmpty(eftFileId))
            {
                eftQry = "EFTFILEID='" + eftFileId + "'";
            }
            else
            {
                eftQry = "(EFTFILEID IS NULL or EFTFILEID='')";
            }
            string query_main = "select a.refno PARENT_REFNO,a.*,c.hno hno1,c.street street1,c.loc loc1,mh.EMAIL from (SELECT ROW_NUMBER() OVER (ORDER BY REFNO) AS 'SLNO',IFSCCODE,ACCTYPEID,ACCNO,BENEFICIARY,HNO,STREET,LOC,AREACODE,NETPAYBLE,REFNO +': '+ PR_NAME REfName,STATUS,REFNO,HOSPCODE,HOSPNAME,bankcode,CreatedBy FROM (SELECT ROW_NUMBER() OVER (ORDER BY REFNO) AS 'SLNO',bankcode,IFSCCODE,ACCTYPEID,ACCNO,BENEFICIARY,HNO,STREET,LOC,AREACODE,NETPAYBLE,PR_NAME,'VALID' STATUS,(CASE WHEN ACCNO IS NULL THEN 1 ELSE 0 END) ORDERDATA,REFNO,HOSPCODE,ENTITYNAME HOSPNAME,CreatedBy  FROM (SELECT a.REFNO,PR_NAME,PROVIDERCODE,HOSPCODE,ROUND(NETPAYBLE,0) NETPAYBLE,d.CreatedBy        FROM patientinfodetails a,tpadetails b,payer_eftdata c,KMBL_Payment_Response d WHERE a.REFNO=b.refno and  a.REFNO=c.refno and c.refno=d.refno AND CLAIMAPPAMOUNT>0 AND TPACODE=? AND a.refno IN(" + refnos + ")) a LEFT OUTER JOIN (SELECT IFSCCODE,ACCTYPEID,ACCNO,BENEFICIARY,PROVIDERCODE,HNO,STREET,LOC,AREACODE,ENTITYNAME,bankcode  FROM PROVIDER_BANK a,HSENTITY_VIEW b WHERE a.PROVIDERCODE=b.ENTITYCODE AND a.PAYERCODE=?) b ON b.PROVIDERCODE=a.HOSPCODE)a)a LEFT OUTER JOIN MASTERBANK c ON (a.BANKCODE=c.entitycode)left outer join MASTERHOSPITAL MH on(a.HOSPCODE=mh.HOSPCODE)";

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

    public DataTable FillMemberBankAccountInfo(string entitycode, DataTable dtrefnos, string eftFileId)
    {

        SqlCommand cmd = null;
        SqlDataAdapter sda = null;
        DataTable EftdDt = null;

        try
        {
            cmd = new SqlCommand("GET_FillMemberBankAccountInfo", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@vPAYERCODE", entitycode);
            //cmd.Parameters.AddWithValue("@vrefnos", refnos);
            SqlParameter param1 = cmd.Parameters.AddWithValue("@ARR_EFT_REFNOS", SqlDbType.Structured);
            param1.Value = dtrefnos;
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

    //public DataTable FillMemberBankAccountInfo(string entitycode, string refnos, string eftFileId)
    //{
    //    OleDbCommand cmd = null;
    //    OleDbDataAdapter adpt = null;
    //    DataTable EftdDt = null;
    //    try
    //    {
    //        //string query_main = "select a.*,c.hno hno1,c.street street1,c.loc loc1,mh.EMAIL from (SELECT ROW_NUMBER() OVER (ORDER BY REFNO) AS 'SLNO',IFSCCODE,ACCTYPEID,ACCNO,BENEFICIARY,HNO,STREET,LOC,AREACODE,NETPAYBLE,REFNO +': '+ PR_NAME REfName,STATUS,REFNO,HOSPCODE,HOSPNAME,bankcode FROM (SELECT ROW_NUMBER() OVER (ORDER BY REFNO) AS 'SLNO',bankcode,IFSCCODE,ACCTYPEID,ACCNO,BENEFICIARY,HNO,STREET,LOC,AREACODE,NETPAYBLE,PR_NAME,'VALID' STATUS,(CASE WHEN ACCNO IS NULL THEN 1 ELSE 0 END) ORDERDATA,REFNO,HOSPCODE,ENTITYNAME HOSPNAME  FROM (SELECT a.REFNO,PR_NAME,PROVIDERCODE,HOSPCODE,ROUND(NETPAYBLE,0) NETPAYBLE        FROM patientinfodetails a,tpadetails b,payer_eftdata c WHERE a.REFNO=b.refno and  a.REFNO=c.refno AND CLAIMAPPAMOUNT>0 AND TPACODE=? AND (EFTFILEID IS NULL or EFTFILEID='') and a.refno IN(" + refnos + ")) a LEFT OUTER JOIN (SELECT IFSCCODE,ACCTYPEID,ACCNO,BENEFICIARY,PROVIDERCODE,HNO,STREET,LOC,AREACODE,ENTITYNAME,bankcode  FROM PROVIDER_BANK a,HSENTITY_VIEW b WHERE a.PROVIDERCODE=b.ENTITYCODE AND a.PAYERCODE=?) b ON b.PROVIDERCODE=a.HOSPCODE)a)a LEFT OUTER JOIN MASTERBANK c ON (a.BANKCODE=c.entitycode)left outer join MASTERHOSPITAL MH on(a.HOSPCODE=mh.HOSPCODE)";

    //        string eftQry = string.Empty;
    //        if (!String.IsNullOrEmpty(eftFileId))
    //        {
    //            eftQry = "EFTFILEID='" + eftFileId + "'";
    //        }
    //        else
    //        {
    //            eftQry = "(EFTFILEID IS NULL or EFTFILEID='')";
    //        }
    //        string query_main = "select a.refno PARENT_REFNO,a.*,c.hno hno1,c.street street1,c.loc loc1,mh.EMAIL from (SELECT ROW_NUMBER() OVER (ORDER BY REFNO) AS 'SLNO',IFSCCODE,ACCTYPEID,ACCNO,BENEFICIARY,HNO,STREET,LOC,AREACODE,NETPAYBLE,REFNO +': '+ PR_NAME REfName,STATUS,REFNO,HOSPCODE,HOSPNAME,bankcode FROM (SELECT ROW_NUMBER() OVER (ORDER BY REFNO) AS 'SLNO',bankcode,IFSCCODE,ACCTYPEID,ACCNO,BENEFICIARY,HNO,STREET,LOC,AREACODE,NETPAYBLE,PR_NAME,'VALID' STATUS,(CASE WHEN ACCNO IS NULL THEN 1 ELSE 0 END) ORDERDATA,REFNO,HOSPCODE,ENTITYNAME HOSPNAME  FROM (SELECT a.REFNO,PR_NAME,PROVIDERCODE,HOSPCODE,ROUND(NETPAYBLE,0) NETPAYBLE        FROM patientinfodetails a,tpadetails b,payer_eftdata c WHERE a.REFNO=b.refno and  a.REFNO=c.refno AND CLAIMAPPAMOUNT>0 AND TPACODE=? AND " + eftQry + " and a.refno IN(" + refnos + ")) a LEFT OUTER JOIN (SELECT IFSCCODE,ACCTYPEID,ACCNO,BENEFICIARY,PROVIDERCODE,HNO,STREET,LOC,AREACODE,ENTITYNAME,bankcode  FROM PROVIDER_BANK a,HSENTITY_VIEW b WHERE a.PROVIDERCODE=b.ENTITYCODE AND a.PAYERCODE=?) b ON b.PROVIDERCODE=a.HOSPCODE)a)a LEFT OUTER JOIN MASTERBANK c ON (a.BANKCODE=c.entitycode)left outer join MASTERHOSPITAL MH on(a.HOSPCODE=mh.HOSPCODE)";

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
            string query_main = "select a.*,c.hno hno1,c.street street1,c.loc loc1,mh.EMAIL from (SELECT ROW_NUMBER() OVER (ORDER BY REFNO) AS 'SLNO',IFSCCODE,ACCTYPEID,ACCNO,BENEFICIARY,HNO,STREET,LOC,AREACODE,NETPAYBLE,REFNO +': '+ PR_NAME REfName,STATUS,PARENT_REFNO,REFNO,HOSPCODE,HOSPNAME,bankcode FROM (SELECT ROW_NUMBER() OVER (ORDER BY REFNO) AS 'SLNO',bankcode,IFSCCODE,ACCTYPEID,ACCNO,BENEFICIARY,HNO,STREET,LOC,AREACODE,NETPAYBLE,PR_NAME,'VALID' STATUS,(CASE WHEN ACCNO IS NULL THEN 1 ELSE 0 END) ORDERDATA,PARENT_REFNO,REFNO,HOSPCODE,ENTITYNAME HOSPNAME  FROM (select d.REFNO PARENT_REFNO,d.RESET_REFNO REFNO,a.PR_NAME,c.PROVIDERCODE,b.HOSPCODE,ROUND(c.NETPAYBLE,0)NETPAYBLE from CLAIMS_RESETTLEMENTS_INFO d left outer join patientinfodetails a on(d.REFNO=a.REFNO) left outer join tpadetails b on(d.REFNO=b.REFNO) left outer join payer_eftdata c on (d.RESET_REFNO=c.REFNO) where d.RESETTLEMENT_AMT>0 and d.ENTITYCODE=? and (c.EFTFILEID IS NULL or c.EFTFILEID='') and d.RESET_REFNO IN(" + refnos + "))a LEFT OUTER JOIN  (SELECT IFSCCODE,ACCTYPEID,ACCNO,BENEFICIARY,PROVIDERCODE,HNO,STREET,LOC,AREACODE,ENTITYNAME,bankcode  FROM PROVIDER_BANK a,HSENTITY_VIEW b WHERE a.PROVIDERCODE=b.ENTITYCODE AND a.PAYERCODE=?) b ON b.PROVIDERCODE=a.HOSPCODE)a)a LEFT OUTER JOIN MASTERBANK c ON (a.BANKCODE=c.entitycode)left outer join MASTERHOSPITAL MH on(a.HOSPCODE=mh.HOSPCODE)";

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
    
    public DataTable ResettleCashLessFillPaymentData(string searchquery, string condquery1, string entitycode, string entitytype, string Provider, string searchstr, bool isShowBtnEFT, string UserZoneGroupAffEnable, string UserId, bool isClaimsHeadEnable, string Zone)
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
                datequery = " AND CREATEDON>GETDATE()-" + inboxsize;
            }

            if (UserZoneGroupAffEnable != "Y")
            {
                condquery += condquery1;
                if (entitytype == "H")
                {
                    // query_main = "select * from(SELECT a.*,Convert(varchar(10),CLAIMPROTIME,103)+' '+ RIGHT(Convert(varchar,CLAIMPROTIME,100),7) CLAIMPROTIME1,b.EFTREFID,b.CANCELTIME,b.CREATIONTIME,Convert(varchar(10),b.CREATIONTIME,103)+' '+ RIGHT(Convert(varchar,b.CREATIONTIME,100),7)CREATIONTIME1,b.CREATEDBY,b.CONFIRMBY,b.CONFIRMTIME,Convert(varchar(10),b.CONFIRMTIME,103)+' '+ RIGHT(Convert(varchar,b.CONFIRMTIME,100),7)CONFIRMTIME1,'N' CHKBOX FROM(  SELECT a.*,b.EFTFILEID,FLOOR(ST) ST,FLOOR(CLAIMPROCESSFEE)CLAIMPROCESSFEE,FLOOR(TDS) TDS,FLOOR(NETPAYBLE) NETPAYBLE,(CASE WHEN b.PAYMENTSTATUS IS NULL THEN 'UNPAID' ELSE b.PAYMENTSTATUS END) STATUS,FLOOR(ADVANCEAMT) ADVANCEAMT  FROM( SELECT a.REFNO,PR_NAME,HOSPNAME ENTITYNAME,PR_TPAID,CLAIMSTATUS,CLAIMPROTIME,FLOOR(CLAIMAPPAMOUNT) CLAIMAPPAMOUNT,FLOOR(b.BILLTOT) BILLTOT,HOSPCODE,TPACODE,TPAZONE FROM patientinfodetails a,tpadetails c,hospdetails d,EXTENDED_CLAIMS b WHERE a.refno=b.refno and a.refno=c.refno and a.refno=d.refno AND CLAIM_HIST_TABLE_SZ=b.HID AND CLAIMAPPAMOUNT>0  AND HOSPCODE=? " + datequery + " ) a  LEFT OUTER JOIN PAYER_EFTDATA b ON(a.refno=b.refno) where ADVPAYMENTSTATUS <>'UNPAID' OR ADVPAYMENTSTATUS is null) a  LEFT OUTER JOIN PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID))r1 where refno is not null " + condquery + searchquery;
                    query_main = "select * from(SELECT a.*,Convert(varchar(10),CLAIMPROTIME,103)+' '+ RIGHT(Convert(varchar,CLAIMPROTIME,100),7) CLAIMPROTIME1,b.EFTREFID,b.CANCELTIME,b.CREATIONTIME,Convert(varchar(10),b.CREATIONTIME,103)+' '+ RIGHT(Convert(varchar,b.CREATIONTIME,100),7)CREATIONTIME1,b.CREATEDBY,b.CONFIRMBY,b.CONFIRMTIME,Convert(varchar(10),b.CONFIRMTIME,103)+' '+ RIGHT(Convert(varchar,b.CONFIRMTIME,100),7)CONFIRMTIME1,'N' CHKBOX,Convert(varchar(10),a.CREATEDON,103)+' '+ RIGHT(Convert(varchar,a.CREATEDON,100),7) Resetclaimtime FROM(SELECT a.*,b.EFTFILEID,FLOOR(b.ST) ST,FLOOR(b.CLAIMPROCESSFEE)CLAIMPROCESSFEE,FLOOR(b.TDS) TDS,FLOOR(b.NETPAYBLE) NETPAYBLE,(CASE WHEN b.PAYMENTSTATUS IS NULL THEN 'UNPAID' WHEN b.PAYMENTSTATUS = 'CANCELLED' THEN 'NEFT RETURN' ELSE b.PAYMENTSTATUS END) STATUS,FLOOR(b.ADVANCEAMT) ADVANCEAMT,OTHER_DEDUCTION_AMT  FROM (select d.REFNO parentrefno,e.HOSPNAME ENTITYNAME,d.RESET_REFNO refno,a.PR_NAME,a.PR_TPAID,c.CLAIMSTATUS,c.CLAIMPROTIME,FLOOR(d.RESETTLEMENT_AMT)CLAIMAPPAMOUNT,FLOOR(b.BILLTOT) BILLTOT,c.HOSPCODE,a.TPACODE,a.TPAZONE,d.CREATEDON from CLAIMS_RESETTLEMENTS_INFO d left outer join patientinfodetails a on(d.REFNO=a.REFNO)left outer join EXTENDED_CLAIMS b on(d.REFNO=b.REFNO) left outer join tpadetails c on(d.REFNO=c.REFNO) Inner join hospdetails e on(d.REFNO=e.refno AND e.CLAIM_HIST_TABLE_SZ=b.HID) where d.RESETTLEMENT_AMT>0 and c.HOSPCODE=? " + datequery + " ) a  LEFT OUTER JOIN PAYER_EFTDATA b ON(a.refno=b.refno) where ADVPAYMENTSTATUS <>'UNPAID' OR ADVPAYMENTSTATUS is null) a  LEFT OUTER JOIN PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID))r1 where refno is not null " + condquery + searchquery;
                }
                else
                {
                    if (isClaimsHeadEnable)
                    {
                        // query_main = "select * from(SELECT a.*, Convert(varchar(10),CLAIMPROTIME,103)+' '+ RIGHT(Convert(varchar,CLAIMPROTIME,100),7)  CLAIMPROTIME1,b.EFTREFID,b.CANCELTIME,b.CREATIONTIME,Convert(varchar(10),CREATIONTIME,103)+' '+ RIGHT(Convert(varchar,CREATIONTIME,100),7) CREATIONTIME1,b.CREATEDBY,b.CONFIRMBY,b.CONFIRMTIME,Convert(varchar(10),CONFIRMTIME,103)+' '+ RIGHT(Convert(varchar,CONFIRMTIME,100),7) CONFIRMTIME1,'N' CHKBOX FROM (SELECT a.*,b.EFTFILEID,FLOOR(ST) ST,FLOOR(CLAIMPROCESSFEE)CLAIMPROCESSFEE,FLOOR(TDS) TDS,FLOOR(NETPAYBLE) NETPAYBLE,(CASE WHEN b.PAYMENTSTATUS IS NULL THEN 'UNPAID' ELSE b.PAYMENTSTATUS END) STATUS,FLOOR(ADVANCEAMT) ADVANCEAMT FROM ( SELECT a.REFNO,PR_NAME,HOSPNAME ENTITYNAME,PR_TPAID,CLAIMSTATUS,CLAIMPROTIME,FLOOR(CLAIMAPPAMOUNT) CLAIMAPPAMOUNT,FLOOR(b.BILLTOT) BILLTOT,HOSPCODE,TPACODE,TPAZONE FROM patientinfodetails a,tpadetails c,hospdetails d,EXTENDED_CLAIMS b WHERE a.refno=b.refno and a.refno=c.refno and a.refno=d.refno AND CLAIM_HIST_TABLE_SZ=b.HID AND CLAIMAPPAMOUNT>0 and CLAIMHEAD_STATUS is not null and  TPACODE=?  " + datequery + ") a  LEFT OUTER JOIN PAYER_EFTDATA b ON(a.refno=b.refno) where ADVPAYMENTSTATUS <>'UNPAID' OR ADVPAYMENTSTATUS is null) a  LEFT OUTER JOIN PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID)) a where refno is not null " + condquery + searchquery;
                        //query_main = "select * from(SELECT a.*, Convert(varchar(10),CLAIMPROTIME,103)+' '+ RIGHT(Convert(varchar,CLAIMPROTIME,100),7)  CLAIMPROTIME1,b.EFTREFID,b.CANCELTIME,b.CREATIONTIME,Convert(varchar(10),CREATIONTIME,103)+' '+ RIGHT(Convert(varchar,CREATIONTIME,100),7) CREATIONTIME1,b.CREATEDBY,b.CONFIRMBY,b.CONFIRMTIME,Convert(varchar(10),CONFIRMTIME,103)+' '+ RIGHT(Convert(varchar,CONFIRMTIME,100),7) CONFIRMTIME1,'N' CHKBOX FROM (SELECT a.*,b.EFTFILEID,FLOOR(ST) ST,FLOOR(CLAIMPROCESSFEE)CLAIMPROCESSFEE,FLOOR(TDS) TDS,FLOOR(NETPAYBLE) NETPAYBLE,(CASE WHEN b.PAYMENTSTATUS IS NULL THEN 'UNPAID' ELSE b.PAYMENTSTATUS END) STATUS,FLOOR(ADVANCEAMT) ADVANCEAMT FROM ( SELECT a.REFNO,PR_NAME,HOSPNAME ENTITYNAME,PR_TPAID,CLAIMSTATUS,CLAIMPROTIME,FLOOR(CLAIMAPPAMOUNT) CLAIMAPPAMOUNT,FLOOR(b.BILLTOT) BILLTOT,HOSPCODE,TPACODE,TPAZONE FROM patientinfodetails a,tpadetails c,hospdetails d,EXTENDED_CLAIMS b WHERE a.refno=b.refno and a.refno=c.refno and a.refno=d.refno AND CLAIM_HIST_TABLE_SZ=b.HID AND CLAIMAPPAMOUNT>0 and CLAIMHEAD_STATUS is not null and  TPACODE=?  " + datequery + ") a  LEFT OUTER JOIN PAYER_EFTDATA b ON(a.refno=b.refno) where ADVPAYMENTSTATUS <>'UNPAID' OR ADVPAYMENTSTATUS is null) a  LEFT OUTER JOIN PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID)) a where refno is not null " + condquery + searchquery;
                        query_main = "select * from(SELECT a.*,Convert(varchar(10),CLAIMPROTIME,103)+' '+ RIGHT(Convert(varchar,CLAIMPROTIME,100),7) CLAIMPROTIME1,b.EFTREFID,b.CANCELTIME,b.CREATIONTIME,Convert(varchar(10),b.CREATIONTIME,103)+' '+ RIGHT(Convert(varchar,b.CREATIONTIME,100),7)CREATIONTIME1,b.CREATEDBY,b.CONFIRMBY,b.CONFIRMTIME,Convert(varchar(10),b.CONFIRMTIME,103)+' '+ RIGHT(Convert(varchar,b.CONFIRMTIME,100),7)CONFIRMTIME1,'N' CHKBOX,Convert(varchar(10),a.CREATEDON,103)+' '+ RIGHT(Convert(varchar,a.CREATEDON,100),7) Resetclaimtime FROM(SELECT a.*,b.EFTFILEID,FLOOR(b.ST) ST,FLOOR(b.CLAIMPROCESSFEE)CLAIMPROCESSFEE,FLOOR(b.TDS) TDS,FLOOR(b.NETPAYBLE) NETPAYBLE,(CASE WHEN b.PAYMENTSTATUS IS NULL THEN 'UNPAID' WHEN b.PAYMENTSTATUS = 'CANCELLED' THEN 'NEFT RETURN' ELSE b.PAYMENTSTATUS END) STATUS,FLOOR(b.ADVANCEAMT) ADVANCEAMT,OTHER_DEDUCTION_AMT  FROM(select d.REFNO parentrefno,e.HOSPNAME ENTITYNAME,d.RESET_REFNO refno,a.PR_NAME,a.PR_TPAID,c.CLAIMSTATUS,c.CLAIMPROTIME,FLOOR(d.RESETTLEMENT_AMT)CLAIMAPPAMOUNT,FLOOR(b.BILLTOT) BILLTOT,c.HOSPCODE,a.TPACODE,a.TPAZONE,d.CREATEDON from CLAIMS_RESETTLEMENTS_INFO d left outer join patientinfodetails a on(d.REFNO=a.REFNO)left outer join EXTENDED_CLAIMS b on(d.REFNO=b.REFNO) left outer join tpadetails c on(d.REFNO=c.REFNO) Inner join hospdetails e on(d.REFNO=e.refno AND e.CLAIM_HIST_TABLE_SZ=b.HID) where d.RESETTLEMENT_AMT>0 and CLAIMHEAD_STATUS is not null and  TPACODE=? " + datequery + " ) a  LEFT OUTER JOIN PAYER_EFTDATA b ON(a.refno=b.refno) where ADVPAYMENTSTATUS <>'UNPAID' OR ADVPAYMENTSTATUS is null) a  LEFT OUTER JOIN PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID))r1 where refno is not null " + condquery + searchquery;

                    }
                    else
                    {
                        //query_main = "select * from(SELECT a.*,Convert(varchar(10),CLAIMPROTIME,103)+' '+ RIGHT(Convert(varchar,CLAIMPROTIME,100),7) CLAIMPROTIME1,b.EFTREFID,b.CANCELTIME,b.CREATIONTIME,Convert(varchar(10),b.CREATIONTIME,103)+' '+ RIGHT(Convert(varchar,b.CREATIONTIME,100),7) CREATIONTIME1,b.CREATEDBY,b.CONFIRMBY,b.CONFIRMTIME,Convert(varchar(10),b.CONFIRMTIME,103)+' '+ RIGHT(Convert(varchar,b.CONFIRMTIME,100),7) CONFIRMTIME1,'N' CHKBOX FROM(SELECT a.*,b.EFTFILEID,FLOOR(ST) ST,FLOOR(CLAIMPROCESSFEE)CLAIMPROCESSFEE,FLOOR(TDS) TDS,FLOOR(NETPAYBLE) NETPAYBLE,(CASE WHEN b.PAYMENTSTATUS IS NULL THEN 'UNPAID' ELSE b.PAYMENTSTATUS END) STATUS,FLOOR(ADVANCEAMT) ADVANCEAMT FROM( SELECT a.REFNO,PR_NAME,HOSPNAME ENTITYNAME,PR_TPAID,CLAIMSTATUS,CLAIMPROTIME,FLOOR(CLAIMAPPAMOUNT) CLAIMAPPAMOUNT,FLOOR(b.BILLTOT) BILLTOT,HOSPCODE,TPACODE FROM patientinfodetails a,tpadetails c,hospdetails d,EXTENDED_CLAIMS b WHERE a.refno=b.refno and a.refno=c.refno and a.refno=d.refno AND CLAIM_HIST_TABLE_SZ=b.HID AND CLAIMAPPAMOUNT>0  AND TPACODE=? " + datequery + " ) a  LEFT OUTER JOIN PAYER_EFTDATA b ON(a.refno=b.refno) where ADVPAYMENTSTATUS <>'UNPAID' OR ADVPAYMENTSTATUS is null) a  LEFT OUTER JOIN PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID))r1 where refno is not null " + condquery + searchquery;
                        query_main = "select * from(SELECT a.*,Convert(varchar(10),CLAIMPROTIME,103)+' '+ RIGHT(Convert(varchar,CLAIMPROTIME,100),7) CLAIMPROTIME1,b.EFTREFID,b.CANCELTIME,b.CREATIONTIME,Convert(varchar(10),b.CREATIONTIME,103)+' '+ RIGHT(Convert(varchar,b.CREATIONTIME,100),7)CREATIONTIME1,b.CREATEDBY,b.CONFIRMBY,b.CONFIRMTIME,Convert(varchar(10),b.CONFIRMTIME,103)+' '+ RIGHT(Convert(varchar,b.CONFIRMTIME,100),7)CONFIRMTIME1,'N' CHKBOX,Convert(varchar(10),a.CREATEDON,103)+' '+ RIGHT(Convert(varchar,a.CREATEDON,100),7) Resetclaimtime FROM(SELECT a.*,b.EFTFILEID,FLOOR(b.ST) ST,FLOOR(b.CLAIMPROCESSFEE)CLAIMPROCESSFEE,FLOOR(b.TDS) TDS,FLOOR(b.NETPAYBLE) NETPAYBLE,(CASE WHEN b.PAYMENTSTATUS IS NULL THEN 'UNPAID' WHEN b.PAYMENTSTATUS = 'CANCELLED' THEN 'NEFT RETURN' ELSE b.PAYMENTSTATUS END) STATUS,FLOOR(b.ADVANCEAMT) ADVANCEAMT,OTHER_DEDUCTION_AMT  FROM(select d.REFNO parentrefno,e.HOSPNAME ENTITYNAME,d.RESET_REFNO refno,a.PR_NAME,a.PR_TPAID,c.CLAIMSTATUS,c.CLAIMPROTIME,FLOOR(d.RESETTLEMENT_AMT)CLAIMAPPAMOUNT,FLOOR(b.BILLTOT) BILLTOT,c.HOSPCODE,a.TPACODE,a.TPAZONE,d.CREATEDON from CLAIMS_RESETTLEMENTS_INFO d left outer join patientinfodetails a on(d.REFNO=a.REFNO)left outer join EXTENDED_CLAIMS b on(d.REFNO=b.REFNO) left outer join tpadetails c on(d.REFNO=c.REFNO) Inner join hospdetails e on(d.REFNO=e.refno AND e.CLAIM_HIST_TABLE_SZ=b.HID) where d.RESETTLEMENT_AMT>0  and  TPACODE=? " + datequery + " ) a  LEFT OUTER JOIN PAYER_EFTDATA b ON(a.refno=b.refno) where ADVPAYMENTSTATUS <>'UNPAID' OR ADVPAYMENTSTATUS is null) a  LEFT OUTER JOIN PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID))r1 where refno is not null " + condquery + searchquery;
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
                        // query_main = " select *,zu.USERID from (select * from(SELECT a.*, Convert(varchar(10),CLAIMPROTIME,103)+' '+ RIGHT(Convert(varchar,CLAIMPROTIME,100),7)  CLAIMPROTIME1,b.EFTREFID,b.CANCELTIME,b.CREATIONTIME,Convert(varchar(10),CREATIONTIME,103)+' '+ RIGHT(Convert(varchar,CREATIONTIME,100),7) CREATIONTIME1,b.CREATEDBY,b.CONFIRMBY,b.CONFIRMTIME,Convert(varchar(10),CONFIRMTIME,103)+' '+ RIGHT(Convert(varchar,CONFIRMTIME,100),7) CONFIRMTIME1,'N' CHKBOX FROM (SELECT a.*,b.EFTFILEID,FLOOR(ST) ST,FLOOR(CLAIMPROCESSFEE)CLAIMPROCESSFEE,FLOOR(TDS) TDS,FLOOR(NETPAYBLE) NETPAYBLE,(CASE WHEN b.PAYMENTSTATUS IS NULL THEN 'UNPAID' ELSE b.PAYMENTSTATUS END) STATUS,FLOOR(ADVANCEAMT) ADVANCEAMT FROM ( SELECT a.REFNO,PR_NAME,HOSPNAME ENTITYNAME,PR_TPAID,CLAIMSTATUS,CLAIMPROTIME,FLOOR(CLAIMAPPAMOUNT) CLAIMAPPAMOUNT,FLOOR(b.BILLTOT) BILLTOT,HOSPCODE,TPACODE,TPAZONE FROM patientinfodetails a,tpadetails c,hospdetails d,EXTENDED_CLAIMS b WHERE a.refno=b.refno and a.refno=c.refno and a.refno=d.refno AND CLAIM_HIST_TABLE_SZ=b.HID AND CLAIMAPPAMOUNT>0 and CLAIMHEAD_STATUS is not null and  TPACODE=? " + datequery + " ) a  LEFT OUTER JOIN PAYER_EFTDATA b ON(a.refno=b.refno) where ADVPAYMENTSTATUS <>'UNPAID' OR ADVPAYMENTSTATUS is null) a  LEFT OUTER JOIN PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID)) a where refno is not null " + condquery + searchquery + " ) z LEFT OUTER JOIN ZONEGROUPZONEAFFILIATION ZZ on z.TPAZONE=ZZ.ZONENAME LEFT OUTER JOIN ZONEGROUPUSERIDAFFILIATION ZU on ZZ.ZONEGROUPID=ZU.ZONEGROUPID where  zu.USERID=? " + condquery1;
                        query_main = "select *,zu.USERID from  (select * from(SELECT a.*,Convert(varchar(10),CLAIMPROTIME,103)+' '+ RIGHT(Convert(varchar,CLAIMPROTIME,100),7) CLAIMPROTIME1,b.EFTREFID,b.CANCELTIME,b.CREATIONTIME,Convert(varchar(10),b.CREATIONTIME,103)+' '+ RIGHT(Convert(varchar,b.CREATIONTIME,100),7)CREATIONTIME1,b.CREATEDBY,b.CONFIRMBY,b.CONFIRMTIME,Convert(varchar(10),b.CONFIRMTIME,103)+' '+ RIGHT(Convert(varchar,b.CONFIRMTIME,100),7)CONFIRMTIME1,'N' CHKBOX,Convert(varchar(10),a.CREATEDON,103)+' '+ RIGHT(Convert(varchar,a.CREATEDON,100),7) Resetclaimtime FROM(SELECT a.*,b.EFTFILEID,FLOOR(b.ST) ST,FLOOR(b.CLAIMPROCESSFEE)CLAIMPROCESSFEE,FLOOR(b.TDS) TDS,FLOOR(b.NETPAYBLE) NETPAYBLE,(CASE WHEN b.PAYMENTSTATUS IS NULL THEN 'UNPAID' WHEN b.PAYMENTSTATUS = 'CANCELLED' THEN 'NEFT RETURN' ELSE b.PAYMENTSTATUS END) STATUS,FLOOR(b.ADVANCEAMT) ADVANCEAMT,OTHER_DEDUCTION_AMT  FROM(select d.REFNO parentrefno,e.HOSPNAME ENTITYNAME,d.RESET_REFNO refno,a.PR_NAME,a.PR_TPAID,c.CLAIMSTATUS,c.CLAIMPROTIME,FLOOR(d.RESETTLEMENT_AMT)CLAIMAPPAMOUNT,FLOOR(b.BILLTOT) BILLTOT,c.HOSPCODE,a.TPACODE,a.TPAZONE,d.CREATEDON,c.CLAIMAPPROVER from CLAIMS_RESETTLEMENTS_INFO d left outer join patientinfodetails a on(d.REFNO=a.REFNO)left outer join EXTENDED_CLAIMS b on(d.REFNO=b.REFNO) left outer join tpadetails c on(d.REFNO=c.REFNO) Inner join hospdetails e on(d.REFNO=e.refno AND e.CLAIM_HIST_TABLE_SZ=b.HID) where d.RESETTLEMENT_AMT>0 and CLAIMHEAD_STATUS is not null and  TPACODE=? " + datequery + " ) a  LEFT OUTER JOIN PAYER_EFTDATA b ON(a.refno=b.refno) where ADVPAYMENTSTATUS <>'UNPAID' OR ADVPAYMENTSTATUS is null) a  LEFT OUTER JOIN PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID))r1 where refno is not null " + condquery + searchquery + ") z LEFT OUTER JOIN ZONEGROUPZONEAFFILIATION ZZ on z.TPAZONE=ZZ.ZONENAME LEFT OUTER JOIN ZONEGROUPUSERIDAFFILIATION ZU on ZZ.ZONEGROUPID=ZU.ZONEGROUPID where  zu.USERID=? and CLAIMAPPROVER in (select ch.USERID from ZONEGROUPUSERIDAFFILIATION ch inner join LOGINDETAILS u on u.USERID=ch.USERID and ch.ENTITYCODE=u.ENTITYCODE where ch.ZONEGROUPID=zz.ZONEGROUPID and u.USERROLE='Claims Head' and ch.ENTITYCODE=TPACODE) " + condquery1;
                    }
                    else
                    {
                        //query_main = " select *,zu.USERID from (select r1.* from(SELECT a.*,Convert(varchar(10),CLAIMPROTIME,103)+' '+ RIGHT(Convert(varchar,CLAIMPROTIME,100),7) CLAIMPROTIME1,b.EFTREFID,b.CANCELTIME,b.CREATIONTIME,Convert(varchar(10),b.CREATIONTIME,103)+' '+ RIGHT(Convert(varchar,b.CREATIONTIME,100),7) CREATIONTIME1,b.CREATEDBY,b.CONFIRMBY,b.CONFIRMTIME,Convert(varchar(10),b.CONFIRMTIME,103)+' '+ RIGHT(Convert(varchar,b.CONFIRMTIME,100),7) CONFIRMTIME1,'N' CHKBOX FROM(SELECT a.*,b.EFTFILEID,FLOOR(ST) ST,FLOOR(CLAIMPROCESSFEE)CLAIMPROCESSFEE,FLOOR(TDS) TDS,FLOOR(NETPAYBLE) NETPAYBLE,(CASE WHEN b.PAYMENTSTATUS IS NULL THEN 'UNPAID' ELSE b.PAYMENTSTATUS END) STATUS,FLOOR(ADVANCEAMT) ADVANCEAMT FROM( SELECT a.REFNO,PR_NAME,HOSPNAME ENTITYNAME,PR_TPAID,CLAIMSTATUS,CLAIMPROTIME,FLOOR(CLAIMAPPAMOUNT) CLAIMAPPAMOUNT,b.BILLTOT BILLTOT,HOSPCODE,TPACODE,TPAZONE FROM patientinfodetails a,tpadetails c,hospdetails d,EXTENDED_CLAIMS b WHERE a.refno=b.refno and a.refno=c.refno and a.refno=d.refno AND CLAIM_HIST_TABLE_SZ=b.HID AND CLAIMAPPAMOUNT>0  AND TPACODE=? " + datequery + " ) a  LEFT OUTER JOIN PAYER_EFTDATA b ON(a.refno=b.refno) where ADVPAYMENTSTATUS <>'UNPAID' OR ADVPAYMENTSTATUS is null) a  LEFT OUTER JOIN PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID))r1 where refno is not null " + condquery + searchquery + " ) z LEFT OUTER JOIN ZONEGROUPZONEAFFILIATION ZZ on z.TPAZONE=ZZ.ZONENAME LEFT OUTER JOIN ZONEGROUPUSERIDAFFILIATION ZU on ZZ.ZONEGROUPID=ZU.ZONEGROUPID where zu.USERID=? " + condquery1;
                        // query_main="select * from      (SELECT a.*,Convert(varchar(10),CLAIMPROTIME,103)+' '+ RIGHT(Convert(varchar,CLAIMPROTIME,100),7) CLAIMPROTIME1,b.EFTREFID,b.CANCELTIME,b.CREATIONTIME,Convert(varchar(10),b.CREATIONTIME,103)+' '+ RIGHT(Convert(varchar,b.CREATIONTIME,100),7)CREATIONTIME1,b.CREATEDBY,b.CONFIRMBY,b.CONFIRMTIME,Convert(varchar(10),b.CONFIRMTIME,103)+' '+ RIGHT(Convert(varchar,b.CONFIRMTIME,100),7)CONFIRMTIME1,'N' CHKBOX FROM (SELECT a.*,b.EFTFILEID,FLOOR(ST) ST,FLOOR(CLAIMPROCESSFEE)CLAIMPROCESSFEE,FLOOR(TDS) TDS,FLOOR(NETPAYBLE) NETPAYBLE,(CASE WHEN b.PAYMENTSTATUS IS NULL THEN 'UNPAID' ELSE b.PAYMENTSTATUS END) STATUS,FLOOR(ADVANCEAMT) ADVANCEAMT  FROM( SELECT a.REFNO,a.PR_NAME,d.HOSPNAME ENTITYNAME,a.PR_TPAID,c.CLAIMSTATUS,c.CLAIMPROTIME,FLOOR(c.CLAIMAPPAMOUNT) CLAIMAPPAMOUNT,FLOOR(b.BILLTOT) BILLTOT,c.HOSPCODE,a.TPACODE,a.TPAZONE FROM patientinfodetails a,tpadetails c,hospdetails d,EXTENDED_CLAIMS b WHERE a.refno=b.refno and a.refno=c.refno and a.refno=d.refno AND d.CLAIM_HIST_TABLE_SZ=b.HID AND CLAIMAPPAMOUNT>0  AND TPACODE=?  " + datequery + " ) a  LEFT OUTER JOIN PAYER_EFTDATA b ON(a.refno=b.refno) where ADVPAYMENTSTATUS <>'UNPAID' OR ADVPAYMENTSTATUS is null) a  LEFT OUTER JOIN PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID))r1 where refno is not null " + condquery + searchquery;";
                        query_main = "select *,zu.USERID from  (select * from(SELECT a.*,Convert(varchar(10),CLAIMPROTIME,103)+' '+ RIGHT(Convert(varchar,CLAIMPROTIME,100),7) CLAIMPROTIME1,b.EFTREFID,b.CANCELTIME,b.CREATIONTIME,Convert(varchar(10),b.CREATIONTIME,103)+' '+ RIGHT(Convert(varchar,b.CREATIONTIME,100),7)CREATIONTIME1,b.CREATEDBY,b.CONFIRMBY,b.CONFIRMTIME,Convert(varchar(10),b.CONFIRMTIME,103)+' '+ RIGHT(Convert(varchar,b.CONFIRMTIME,100),7)CONFIRMTIME1,'N' CHKBOX,Convert(varchar(10),a.CREATEDON,103)+' '+ RIGHT(Convert(varchar,a.CREATEDON,100),7) Resetclaimtime FROM(SELECT a.*,b.EFTFILEID,FLOOR(b.ST) ST,FLOOR(b.CLAIMPROCESSFEE)CLAIMPROCESSFEE,FLOOR(b.TDS) TDS,FLOOR(b.NETPAYBLE) NETPAYBLE,(CASE WHEN b.PAYMENTSTATUS IS NULL THEN 'UNPAID' WHEN b.PAYMENTSTATUS = 'CANCELLED' THEN 'NEFT RETURN' ELSE b.PAYMENTSTATUS END) STATUS,FLOOR(b.ADVANCEAMT) ADVANCEAMT,OTHER_DEDUCTION_AMT  FROM(select d.REFNO parentrefno,e.HOSPNAME ENTITYNAME,d.RESET_REFNO refno,a.PR_NAME,a.PR_TPAID,c.CLAIMSTATUS,c.CLAIMPROTIME,FLOOR(d.RESETTLEMENT_AMT)CLAIMAPPAMOUNT,FLOOR(b.BILLTOT) BILLTOT,c.HOSPCODE,a.TPACODE,a.TPAZONE,d.CREATEDON,c.CLAIMAPPROVER from CLAIMS_RESETTLEMENTS_INFO d left outer join patientinfodetails a on(d.REFNO=a.REFNO)left outer join EXTENDED_CLAIMS b on(d.REFNO=b.REFNO) left outer join tpadetails c on(d.REFNO=c.REFNO) Inner join hospdetails e on(d.REFNO=e.refno AND e.CLAIM_HIST_TABLE_SZ=b.HID) where d.RESETTLEMENT_AMT>0 and  TPACODE=? " + datequery + " ) a  LEFT OUTER JOIN PAYER_EFTDATA b ON(a.refno=b.refno) where ADVPAYMENTSTATUS <>'UNPAID' OR ADVPAYMENTSTATUS is null) a  LEFT OUTER JOIN PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID))r1 where refno is not null " + condquery + searchquery + ") z LEFT OUTER JOIN ZONEGROUPZONEAFFILIATION ZZ on z.TPAZONE=ZZ.ZONENAME LEFT OUTER JOIN ZONEGROUPUSERIDAFFILIATION ZU on ZZ.ZONEGROUPID=ZU.ZONEGROUPID where  zu.USERID=? and CLAIMAPPROVER in (select ch.USERID from ZONEGROUPUSERIDAFFILIATION ch inner join LOGINDETAILS u on u.USERID=ch.USERID and ch.ENTITYCODE=u.ENTITYCODE where ch.ZONEGROUPID=zz.ZONEGROUPID and u.USERROLE='Claims Head' and ch.ENTITYCODE=TPACODE) " + condquery1;
                    }
                }

            }

            cmd = new OleDbCommand(query_main, conn);
            cmd.Parameters.AddWithValue("ventitycode", entitycode);

            if (Provider.Length > 1)
            {
                cmd.Parameters.AddWithValue("HOSPCODE", Provider);
            }

            //Added by Nithya on 22/1/2015 - Zone Filtration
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

    #endregion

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
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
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

            query_main = "select AK.* from (SELECT a.*,(CONVERT(VARCHAR,CLAIMSUBTIME,103)+' '+RIGHT(CONVERT(VARCHAR,CLAIMSUBTIME,100),7)) CLAIMSUBTIME1,b.EFTREFID,b.CANCELTIME,b.CREATIONTIME,(CONVERT(VARCHAR,b.CREATIONTIME,103)+' '+RIGHT(CONVERT(VARCHAR,b.CREATIONTIME,100),7)) CREATIONTIME1,b.CREATEDBY,b.CONFIRMBY,b.CONFIRMTIME,(CONVERT(VARCHAR,b.CONFIRMTIME,103)+' '+RIGHT(CONVERT(VARCHAR,b.CONFIRMTIME,100),7)) CONFIRMTIME1,'N' CHKBOX FROM (SELECT a.REFNO,PR_NAME,HOSPNAME ENTITYNAME,PR_TPAID,CLAIMSTATUS,CLAIMSUBTIME,CLAIMAPPAMOUNT,b.BILLTOT,HOSPCODE,TPACODE,TOTALST ST,TOTALTDS TDS,TOTALNETPAYABLE NETPAYBLE,LASTPAYMENTSTATUS STATUS,LASTEFTFILEID EFTFILEID,f.HISTORYID,ISNULL(f.HISTORYID,0) HID,TOTALPAID FROM patientinfodetails a,tpadetails c,hospdetails d,EXTENDED_CLAIMS b left outer join PAYER_EFTADVANCE f on(b.refno=f.refno)  WHERE a.refno=b.refno and a.refno=d.refno and a.refno=c.refno AND CLAIM_HIST_TABLE_SZ=b.HID and claimstatus<>'UNSUBMITTED' AND TPACODE=? AND a.refno NOT in(select refno from PAYER_EFTDATA where eftfileid is not null))  a  LEFT OUTER JOIN PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID))Ak where refno is not null" + condquery + searchquery;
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
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return Gdt;
    }
    #endregion

    #region MULTIPLE PAYMENT
    public DataTable FillMultiplePaymentData(string entitycode, string condquery, string searchquery, string searchstr, int ProvoiderIndex, string Provoider, string UserZoneGroupAffEnable, string UserId)
    {
        DataTable dt = null;
        OleDbDataAdapter adpt = null;
        string sql = "";
        OleDbCommand cmd = null;
        try
        {
            if (UserZoneGroupAffEnable != "Y")
            {
                sql = "select aa.* from(SELECT ac.*,(CONVERT(varchar,CLAIMPROTIME,103)+ '' + RIGHT(CONVERT(varchar,CLAIMPROTIME,100),7))CLAIMPROTIME1,b.EFTREFID,b.CANCELTIME,b.CREATIONTIME,(CONVERT(varchar,b.CREATIONTIME,103) + '' +RIGHT(CONVERT(varchar,b.CREATIONTIME,100),7)) CREATIONTIME1,b.CREATEDBY,b.CONFIRMBY,b.CONFIRMTIME,(CONVERT(varchar,b.CONFIRMTIME,103)+ '' +RIGHT(CONVERT(varchar,b.CONFIRMTIME,100),7))CONFIRMTIME1,'N' CHKBOX FROM(SELECT a.REFNO,PR_NAME,HOSPNAME ENTITYNAME,PR_TPAID,CLAIMSTATUS,CLAIMPROTIME,CLAIMAPPAMOUNT,ROUND(b.BILLTOT,0) BILLTOT,HOSPCODE,TPACODE,ROUND(ISNULL(TOTALST,ST),0) ST,ROUND(ISNULL(TOTALTDS,TDS),0) TDS,ROUND(ISNULL(TOTALNETPAYABLE,NETPAYBLE),0) NETPAYBLE,LASTPAYMENTSTATUS STATUS,LASTEFTFILEID EFTFILEID,ISNULL(f.HISTORYID,1) HISTORYID,ROUND(ST,0) ST1,ROUND(TDS,0) TDS1,ROUND(NETPAYBLE,0) NETPAYBLE1,ROUND((case when TOTALPAID is null then NETPAYBLE else TOTALPAID end),0) TOTALPAID FROM patientinfodetails a,tpadetails c,hospdetails d,EXTENDED_CLAIMS b,PAYER_EFTDATA e left outer join PAYER_EFTMULTIPLE f on(e.refno=f.refno) WHERE a.refno=b.refno and a.refno=c.refno and a.refno=d.refno and a.refno=e.refno AND CLAIM_HIST_TABLE_SZ=b.HID AND PAYMENTSTATUS='PAID' AND TPACODE=?)ac LEFT OUTER JOIN PAYER_EFTFILE b ON(ac.EFTFILEID=b.EFTFILEID))aa where aa.refno is not null" + condquery + searchquery;
            }
            else
            {
                sql = "select *,zu.USERID from (select aa.* from(SELECT ac.*,(CONVERT(varchar,CLAIMPROTIME,103)+ '' + RIGHT(CONVERT(varchar,CLAIMPROTIME,100),7))CLAIMPROTIME1,b.EFTREFID,b.CANCELTIME,b.CREATIONTIME,(CONVERT(varchar,b.CREATIONTIME,103) + '' +RIGHT(CONVERT(varchar,b.CREATIONTIME,100),7)) CREATIONTIME1,b.CREATEDBY,b.CONFIRMBY,b.CONFIRMTIME,(CONVERT(varchar,b.CONFIRMTIME,103)+ '' +RIGHT(CONVERT(varchar,b.CONFIRMTIME,100),7))CONFIRMTIME1,'N' CHKBOX FROM(SELECT a.REFNO,PR_NAME,HOSPNAME ENTITYNAME,PR_TPAID,CLAIMSTATUS,CLAIMPROTIME,CLAIMAPPAMOUNT,ROUND(b.BILLTOT,0) BILLTOT,HOSPCODE,TPACODE,ROUND(ISNULL(TOTALST,ST),0) ST,ROUND(ISNULL(TOTALTDS,TDS),0) TDS,ROUND(ISNULL(TOTALNETPAYABLE,NETPAYBLE),0) NETPAYBLE,LASTPAYMENTSTATUS STATUS,LASTEFTFILEID EFTFILEID,ISNULL(f.HISTORYID,1) HISTORYID,ROUND(ST,0) ST1,ROUND(TDS,0) TDS1,ROUND(NETPAYBLE,0) NETPAYBLE1,ROUND((case when TOTALPAID is null then NETPAYBLE else TOTALPAID end),0) TOTALPAID,TPAZONE FROM patientinfodetails a,tpadetails c,hospdetails d,EXTENDED_CLAIMS b,PAYER_EFTDATA e left outer join PAYER_EFTMULTIPLE f on(e.refno=f.refno) WHERE a.refno=b.refno and a.refno=c.refno and a.refno=d.refno and a.refno=e.refno AND CLAIM_HIST_TABLE_SZ=b.HID AND PAYMENTSTATUS='PAID' AND TPACODE=?)ac LEFT OUTER JOIN PAYER_EFTFILE b ON(ac.EFTFILEID=b.EFTFILEID))aa where aa.refno is not null" + searchquery + " ) z  LEFT OUTER JOIN ZONEGROUPZONEAFFILIATION ZZ on z.TPAZONE=ZZ.ZONENAME LEFT OUTER JOIN ZONEGROUPUSERIDAFFILIATION ZU on ZZ.ZONEGROUPID=ZU.ZONEGROUPID where zu.USERID=? " + condquery;
            }
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("ventitycode", entitycode);
            if (ProvoiderIndex > 0)
            {
                if (UserZoneGroupAffEnable != "Y")
                {
                    cmd.Parameters.AddWithValue("vHOSPCODE", Provoider);
                }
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
            if (UserZoneGroupAffEnable == "Y")
            {
                cmd.Parameters.AddWithValue("vUSERID", UserId);
            }

            if (ProvoiderIndex > 0)
            {
                if (UserZoneGroupAffEnable == "Y")
                {
                    cmd.Parameters.AddWithValue("vHOSPCODE", Provoider);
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
    #endregion

    //public DataTable GenerateMIS(string entitycode, string entitytype, string provider, string TPAZone, string status, string district, string calender1, string calender2, string UserZoneGroupAffEnable, string userid)
    //{
    //    OleDbCommand cmd = null;
    //    OleDbDataAdapter ada = null;
    //    DataTable gdt = null;
    //    string dateQuery = "";
    //    string query = ""; ;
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
    //            condition += " AND STATUS=? ";
    //        }
    //        if (entitytype == "T")
    //        {
    //            if (district.Length > 0)
    //            {
    //                condition += " AND CITY=? ";
    //            }
    //        }
    //        if (calender1.Length > 0 && calender2.Length > 0)
    //        {
    //            dateQuery = @" and CLAIMPROTIME between convert(datetime,?,103) and  convert(datetime,?,103)+1 ";
    //        }
    //        else
    //        {
    //            dateQuery = "  and CLAIMPROTIME >GETDATE()-15 ";
    //        }
    //        if (UserZoneGroupAffEnable != "Y")
    //        {

    //            if (entitytype == "H")
    //            {
    //                query = "SELECT xa.*,CITY FROM(SELECT a.*,(CASE WHEN b.STATUS IS NULL THEN 'UNPAID' ELSE b.STATUS END) STATUS,(CONVERT(varchar,CLAIMPROTIME,103)+ ' ' + right(CONVERT(varchar,CLAIMPROTIME,100),7))CLAIMPROTIME1,b.CREATIONTIME,(CONVERT(varchar,CREATIONTIME,103)+ ' ' + right(CONVERT(varchar,CREATIONTIME,100),7))CREATIONTIME1,(CONVERT(varchar,CONFIRMTIME,103)+ ' ' + right(CONVERT(varchar,CONFIRMTIME,100),7))CONFIRMTIME1,  CONVERT(varchar(6), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 60), 2)timediff,''timediff1,b.CREATEDBY,b.CONFIRMBY,b.CONFIRMTIME FROM (SELECT a.REFNO,PR_NAME,PR_TPA ENTITYNAME,TPAZONE,PR_TPAID,claimtype,BILLTOT,CLAIMAPPAMOUNT,round(ST,0)ST,round(TDS,0) TDS,round(NETPAYBLE,0) NETPAYBLE,CLAIMPROTIME,hospcode,TPACODE,pr_tpacode,prid,b.EFTFILEID FROM ( SELECT a.REFNO,a.PR_NAME,a.PR_TPA ,a.TPAZONE,a.PR_TPAID,claimtype,BILLTOT,CLAIMAPPAMOUNT,CLAIMPROTIME,hospcode,TPACODE,b.pr_tpacode,prid FROM (SELECT a.REFNO REFNO,PR_NAME,PR_TPA,TPAZONE,PR_TPAID,b.BILLTOT BILLTOT,CLAIMAPPAMOUNT,CLAIMPROTIME,hospcode,TPACODE FROM commonview a,EXTENDED_CLAIMS b WHERE a.refno=b.refno AND a.CLAIM_HIST_TABLE_SZ=b.HID AND a.CLAIMAPPAMOUNT>0 AND HOSPCODE=? )a  LEFT OUTER JOIN( SELECT REFNO,PR_TPAID prid,claimtype,HOSPCODE pr_tpacode FROM CLAIM_REIMBURSE WHERE HOSPCODE=? )b  ON (a.PR_TPAID=b.prid AND a.HOSPCODE=b.pr_tpacode )) a LEFT OUTER JOIN PAYER_EFTDATA b ON(a.refno=b.refno)) a   LEFT OUTER JOIN PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID) ) xa LEFT OUTER JOIN (SELECT MEMBERID,CITY,ENTITYCODE FROM PAYER_MEMBDEMOGRAPHIC )yz ON(xa.tpacode=yz.ENTITYCODE AND xa.PR_TPAID=convert(varchar(30),yz.memberid) )WHERE refno IS NOT NULL " + condition + " " + dateQuery + " ORDER BY CLAIMPROTIME DESC";
    //            }
    //            else
    //            {
    //                query = "SELECT xa.*,CITY FROM(SELECT a.*,(CASE WHEN b.STATUS IS NULL THEN 'UNPAID' ELSE b.STATUS END) STATUS,(CONVERT(varchar,CLAIMPROTIME,103)+ ' ' + right(CONVERT(varchar,CLAIMPROTIME,100),7))CLAIMPROTIME1,b.CREATIONTIME,(CONVERT(varchar,CREATIONTIME,103)+ ' ' + right(CONVERT(varchar,CREATIONTIME,100),7))CREATIONTIME1,(CONVERT(varchar,CONFIRMTIME,103)+ ' ' + right(CONVERT(varchar,CONFIRMTIME,100),7))CONFIRMTIME1,  CONVERT(varchar(6), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 60), 2) timediff,''timediff1,b.CREATEDBY,b.CONFIRMBY,b.CONFIRMTIME FROM (SELECT a.REFNO,PR_NAME,HOSPNAME ENTITYNAME,TPAZONE,PR_TPAID,claimtype,BILLTOT,CLAIMAPPAMOUNT,round(ST,0)ST,round(TDS,0) TDS,round(NETPAYBLE,0) NETPAYBLE,CLAIMPROTIME,hospcode,TPACODE,pr_tpacode,prid,b.EFTFILEID FROM ( SELECT a.REFNO,a.PR_NAME,a.HOSPNAME,a.TPAZONE,a.PR_TPAID,claimtype,BILLTOT,CLAIMAPPAMOUNT,CLAIMPROTIME,hospcode,TPACODE,b.pr_tpacode,prid FROM (SELECT a.REFNO REFNO,PR_NAME,HOSPNAME,TPAZONE,PR_TPAID,b.BILLTOT BILLTOT,CLAIMAPPAMOUNT,CLAIMPROTIME,hospcode,TPACODE FROM commonview a,EXTENDED_CLAIMS b WHERE a.refno=b.refno  AND a.CLAIM_HIST_TABLE_SZ=b.HID AND a.CLAIMAPPAMOUNT>0 AND TPACODE=? )a LEFT OUTER JOIN( SELECT REFNO,PR_TPAID prid,claimtype,pr_tpacode FROM CLAIM_REIMBURSE a WHERE pr_tpacode=? )b ON (a.PR_TPAID=b.prid AND a.REFNO=b.REFNO AND a.TPACODE=b.pr_tpacode) ) a LEFT OUTER JOIN PAYER_EFTDATA b ON(a.refno=b.refno)) a LEFT OUTER JOIN PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID)  )xa  LEFT OUTER JOIN (SELECT MEMBERID,CITY,ENTITYCODE FROM PAYER_MEMBDEMOGRAPHIC  )yz ON(xa.tpacode=yz.ENTITYCODE AND xa.PR_TPAID=convert(varchar(30),yz.memberid) )WHERE refno IS NOT NULL " + condition + " " + dateQuery + " ORDER BY CLAIMPROTIME DESC";
    //            }
    //        }
    //        else
    //        {
    //            query = "SELECT Z.* FROM(SELECT xa.*,CITY FROM(SELECT a.*,(CASE WHEN b.STATUS IS NULL THEN 'UNPAID' ELSE b.STATUS END) STATUS,(CONVERT(varchar,CLAIMPROTIME,103)+ ' ' + right(CONVERT(varchar,CLAIMPROTIME,100),7))CLAIMPROTIME1,b.CREATIONTIME,(CONVERT(varchar,CREATIONTIME,103)+ ' ' + right(CONVERT(varchar,CREATIONTIME,100),7))CREATIONTIME1,(CONVERT(varchar,CONFIRMTIME,103)+ ' ' + right(CONVERT(varchar,CONFIRMTIME,100),7))CONFIRMTIME1,  CONVERT(varchar(6), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 60), 2) timediff,''timediff1,b.CREATEDBY,b.CONFIRMBY,b.CONFIRMTIME FROM (SELECT a.REFNO,PR_NAME,HOSPNAME ENTITYNAME,TPAZONE,PR_TPAID,claimtype,BILLTOT,CLAIMAPPAMOUNT,round(ST,0)ST,round(TDS,0) TDS,round(NETPAYBLE,0) NETPAYBLE,CLAIMPROTIME,hospcode,TPACODE,pr_tpacode,prid,b.EFTFILEID FROM ( SELECT a.REFNO,a.PR_NAME,a.HOSPNAME,a.TPAZONE,a.PR_TPAID,claimtype,BILLTOT,CLAIMAPPAMOUNT,CLAIMPROTIME,hospcode,TPACODE,b.pr_tpacode,prid FROM (SELECT a.REFNO REFNO,PR_NAME,HOSPNAME,TPAZONE,PR_TPAID,b.BILLTOT BILLTOT,CLAIMAPPAMOUNT,CLAIMPROTIME,hospcode,TPACODE FROM commonview a,EXTENDED_CLAIMS b WHERE a.refno=b.refno  AND a.CLAIM_HIST_TABLE_SZ=b.HID AND a.CLAIMAPPAMOUNT>0 AND TPACODE=? )a LEFT OUTER JOIN( SELECT REFNO,PR_TPAID prid,claimtype,pr_tpacode FROM CLAIM_REIMBURSE a WHERE pr_tpacode=? )b ON (a.PR_TPAID=b.prid AND a.REFNO=b.REFNO AND a.TPACODE=b.pr_tpacode) ) a LEFT OUTER JOIN PAYER_EFTDATA b ON(a.refno=b.refno)) a LEFT OUTER JOIN PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID)  )xa  LEFT OUTER JOIN (SELECT MEMBERID,CITY,ENTITYCODE FROM PAYER_MEMBDEMOGRAPHIC  )yz ON(xa.tpacode=yz.ENTITYCODE AND xa.PR_TPAID=convert(varchar(30),yz.memberid) )WHERE refno IS NOT NULL " + condition + " " + dateQuery + " )Z LEFT OUTER JOIN ZONEGROUPZONEAFFILIATION ZZ on z.TPAZONE=ZZ.ZONENAME LEFT OUTER JOIN ZONEGROUPUSERIDAFFILIATION ZU on ZZ.ZONEGROUPID=ZU.ZONEGROUPID where zu.USERID=?  ORDER BY CLAIMPROTIME DESC";
    //        }
    //        cmd = new OleDbCommand(query, conn);
    //        cmd.Parameters.AddWithValue("ventitycode", entitycode);
    //        cmd.Parameters.AddWithValue("ventitycode", entitycode);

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
    //            cmd.Parameters.AddWithValue("vstaus", status);
    //        }
    //        if (entitytype == "T")
    //        {
    //            if (district.Length > 0)
    //            {
    //                cmd.Parameters.AddWithValue("vDdlDistrict", district);
    //            }
    //        }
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
    //    }
    //    return gdt;
    //}

    public DataTable GenerateMIS(string entitycode, string entitytype, string provider, string TPAZone, string status, string district, string calender1, string calender2, string UserZoneGroupAffEnable, string userid, string reportType, string userrole)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter ada = null;
        DataTable gdt = null;
        string dateQuery = "";
        string query = ""; ;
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
                    condition += " AND xa.hospcode=? ";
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
            /*if (entitytype == "T")
            {
                if (district.Length > 0)
                {
                    condition += " AND CITY=? ";
                }
            }*/
            if (calender1.Length > 0 && calender2.Length > 0)
            {
                if (status.Equals("PAID"))
                {
                    dateQuery = @" and xa.CONFIRMTIME between convert(datetime,?,103) and  convert(datetime,?,103)+1 ";
                }
                else if (status.Equals("UNPAID") || status.Equals("") || status.Equals("NEFT RETURN"))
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

            //Added by Nithya on 15/04/2014
            string rptConditon = string.Empty;
            if (reportType.ToLower() == "highend")
            {
                rptConditon = " and PACKAGE_PRO  in (select distinct  pd.PROCEDURE_DESCRIPTION from PACKAGEDESCRIPTION pd inner Join PayerPackageBuffer pb On pd.PROCEDURECODE=pb.ProcedureCode And pd.PAYERCODE=pb.EntityCode And isEnabled=1 And PolicyId=(select top 1 SCHEMEID from PAYER_HEALTHSCHEME where ENTITYCODE=pd.PAYERCODE order by TODATE desc) where isnull(pb.IsCommtAppReq,0) =1 and pd.PAYERCODE=TPACODE) ";
            }
            else if (reportType.ToLower() == "followup")
            {
                rptConditon = " AND ps.PKG_CATEGORY='FOLLOW UP PROCEDURE' ";
            }

            if (UserZoneGroupAffEnable != "Y")
            {

                if (entitytype == "H")
                {
                    query = "SELECT xa.*,'' CITY FROM(SELECT a.*,a.PAYMENTSTATUS STATUS,(CONVERT(varchar,CLAIMPROTIME,103)+ ' ' + right(CONVERT(varchar,CLAIMPROTIME,100),7))CLAIMPROTIME1,b.CREATIONTIME,(CONVERT(varchar,CREATIONTIME,103)+ ' ' + right(CONVERT(varchar,CREATIONTIME,100),7))CREATIONTIME1,(CONVERT(varchar,a.CONFIRMTIME,103)+ ' ' + right(CONVERT(varchar,a.CONFIRMTIME,100),7))CONFIRMTIME1,  CONVERT(varchar(6), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 60), 2)timediff,''timediff1,b.CREATEDBY,b.EFTREFID FROM (SELECT a.REFNO,PR_NAME,PR_TPA ENTITYNAME,TPAZONE,PR_TPAID,claimtype,BILLTOT,CLAIMAPPAMOUNT,round(ST,0)ST,round(TDS,0) TDS,round( b.OTHER_DEDUCTION_AMT ,0)OTHER_DEDUCTION_AMT,round(NETPAYBLE,0) NETPAYBLE,banktrnid,CLAIMPROTIME,hospcode,TPACODE,pr_tpacode,prid,b.EFTFILEID,a.CLAIMSTATUS,CASE WHEN b.PAYMENTSTATUS = 'CANCELLED' THEN 'NEFT RETURN' ELSE b.PAYMENTSTATUS END PAYMENTSTATUS,b.CONFIRMTIME,b.CONFIRMBy ,b.CLAIMPROCESSFEE  FROM ( SELECT a.REFNO,a.PR_NAME,a.PR_TPA ,a.TPAZONE,a.PR_TPAID,claimtype,BILLTOT,CLAIMAPPAMOUNT,CLAIMPROTIME,hospcode,TPACODE,b.pr_tpacode,prid,a.CLAIMSTATUS FROM (SELECT a.REFNO REFNO,PR_NAME,PR_TPA,TPAZONE,PR_TPAID,b.BILLTOT BILLTOT,CLAIMAPPAMOUNT,CLAIMPROTIME,CLAIMSTATUS,hospcode,TPACODE FROM commonview a LEFT OUTER JOIN PACKAGE_SPECIALITY ps ON (a.PACKAGE_PRO=ps.PROCEDURECODE AND ps.ENTITYCODE=a.tpacode),EXTENDED_CLAIMS b WHERE a.refno=b.refno AND a.CLAIM_HIST_TABLE_SZ=b.HID AND a.CLAIMAPPAMOUNT>0 AND HOSPCODE=? " + rptConditon + ")a  LEFT OUTER JOIN( SELECT REFNO,PR_TPAID prid,claimtype,HOSPCODE pr_tpacode FROM CLAIM_REIMBURSE WHERE HOSPCODE=? )b  ON (a.PR_TPAID=b.prid AND a.HOSPCODE=b.pr_tpacode )) a LEFT OUTER JOIN PAYER_EFTDATA b ON(a.refno=b.refno)) a   LEFT OUTER JOIN PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID) ) xa WHERE refno IS NOT NULL " + condition + " " + dateQuery + " ORDER BY xa.CLAIMPROTIME DESC";
                    //query = "SELECT xa.*,CITY FROM(SELECT a.*,a.PAYMENTSTATUS STATUS,(CONVERT(varchar,CLAIMPROTIME,103)+ ' ' + right(CONVERT(varchar,CLAIMPROTIME,100),7))CLAIMPROTIME1,b.CREATIONTIME,(CONVERT(varchar,CREATIONTIME,103)+ ' ' + right(CONVERT(varchar,CREATIONTIME,100),7))CREATIONTIME1,(CONVERT(varchar,a.CONFIRMTIME,103)+ ' ' + right(CONVERT(varchar,a.CONFIRMTIME,100),7))CONFIRMTIME1,  CONVERT(varchar(6), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 60), 2)timediff,''timediff1,b.CREATEDBY,b.EFTREFID FROM (SELECT a.REFNO,PR_NAME,PR_TPA ENTITYNAME,TPAZONE,PR_TPAID,claimtype,BILLTOT,CLAIMAPPAMOUNT,round(ST,0)ST,round(TDS,0) TDS,round( b.OTHER_DEDUCTION_AMT ,0)OTHER_DEDUCTION_AMT,round(NETPAYBLE,0) NETPAYBLE,banktrnid,CLAIMPROTIME,hospcode,TPACODE,pr_tpacode,prid,b.EFTFILEID,a.CLAIMSTATUS,b.PAYMENTSTATUS,b.CONFIRMTIME,b.CONFIRMBy ,b.CLAIMPROCESSFEE  FROM ( SELECT a.REFNO,a.PR_NAME,a.PR_TPA ,a.TPAZONE,a.PR_TPAID,claimtype,BILLTOT,CLAIMAPPAMOUNT,CLAIMPROTIME,hospcode,TPACODE,b.pr_tpacode,prid,a.CLAIMSTATUS FROM (SELECT a.REFNO REFNO,PR_NAME,PR_TPA,TPAZONE,PR_TPAID,b.BILLTOT BILLTOT,CLAIMAPPAMOUNT,CLAIMPROTIME,CLAIMSTATUS,hospcode,TPACODE FROM commonview a,EXTENDED_CLAIMS b WHERE a.refno=b.refno AND a.CLAIM_HIST_TABLE_SZ=b.HID AND a.CLAIMAPPAMOUNT>0 AND HOSPCODE=? )a  LEFT OUTER JOIN( SELECT REFNO,PR_TPAID prid,claimtype,HOSPCODE pr_tpacode FROM CLAIM_REIMBURSE WHERE HOSPCODE=? )b  ON (a.PR_TPAID=b.prid AND a.HOSPCODE=b.pr_tpacode )) a LEFT OUTER JOIN PAYER_EFTDATA b ON(a.refno=b.refno)) a   LEFT OUTER JOIN PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID) ) xa LEFT OUTER JOIN (SELECT MEMBERID,CITY,ENTITYCODE FROM PAYER_MEMBDEMOGRAPHIC )yz ON(xa.tpacode=yz.ENTITYCODE AND xa.PR_TPAID=convert(varchar(30),yz.memberid) )WHERE refno IS NOT NULL " + condition + " " + dateQuery + " ORDER BY xa.CLAIMPROTIME DESC";
                }
                else
                {
                    query = "SELECT xa.*,'' CITY FROM(SELECT a.*, a.PAYMENTSTATUS STATUS,(CONVERT(varchar,CLAIMPROTIME,103)+ ' ' + right(CONVERT(varchar,CLAIMPROTIME,100),7))CLAIMPROTIME1,b.CREATIONTIME,(CONVERT(varchar,CREATIONTIME,103)+ ' ' + right(CONVERT(varchar,CREATIONTIME,100),7))CREATIONTIME1,(CONVERT(varchar,a.CONFIRMTIME,103)+ ' ' + right(CONVERT(varchar,a.CONFIRMTIME,100),7))CONFIRMTIME1,  CONVERT(varchar(6), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 60), 2) timediff,''timediff1,b.CREATEDBY,b.EFTREFID FROM(SELECT a.REFNO,PR_NAME,HOSPNAME ENTITYNAME,TPAZONE,PR_TPAID,claimtype,BILLTOT,CLAIMAPPAMOUNT,round(ST,0)ST,round(TDS,0) TDS,round( b.OTHER_DEDUCTION_AMT ,0)OTHER_DEDUCTION_AMT,round(NETPAYBLE,0) NETPAYBLE,banktrnid,CLAIMPROTIME,hospcode,TPACODE,pr_tpacode,prid,b.EFTFILEID,a.CLAIMSTATUS,CASE WHEN b.PAYMENTSTATUS = 'CANCELLED' THEN 'NEFT RETURN' ELSE b.PAYMENTSTATUS END PAYMENTSTATUS,b.CONFIRMTIME,b.CONFIRMBy,b.CLAIMPROCESSFEE  FROM ( SELECT a.REFNO,a.PR_NAME,a.HOSPNAME,a.TPAZONE,a.PR_TPAID,claimtype,BILLTOT,CLAIMAPPAMOUNT,CLAIMPROTIME,hospcode,TPACODE,b.pr_tpacode,prid,a.CLAIMSTATUS FROM  (SELECT a.REFNO REFNO,PR_NAME,HOSPNAME,TPAZONE,PR_TPAID,b.BILLTOT BILLTOT,CLAIMAPPAMOUNT,CLAIMPROTIME,CLAIMSTATUS,hospcode,TPACODE FROM commonview a LEFT OUTER JOIN PACKAGE_SPECIALITY ps ON (a.PACKAGE_PRO=ps.PROCEDURECODE AND ps.ENTITYCODE=a.tpacode),EXTENDED_CLAIMS b WHERE a.refno=b.refno  AND a.CLAIM_HIST_TABLE_SZ=b.HID AND a.CLAIMAPPAMOUNT>0 AND TPACODE=? " + rptConditon + ")a LEFT OUTER JOIN( SELECT REFNO,PR_TPAID prid,claimtype,pr_tpacode FROM CLAIM_REIMBURSE a WHERE pr_tpacode=? )b ON (a.PR_TPAID=b.prid AND a.REFNO=b.REFNO AND a.TPACODE=b.pr_tpacode) ) a LEFT OUTER JOIN PAYER_EFTDATA b ON(a.refno=b.refno)) a LEFT OUTER JOIN PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID))xa  WHERE refno IS NOT NULL  " + condition + " " + dateQuery + " ORDER BY xa.CLAIMPROTIME DESC";
                    //query = "SELECT xa.*,CITY FROM(SELECT a.*, a.PAYMENTSTATUS STATUS,(CONVERT(varchar,CLAIMPROTIME,103)+ ' ' + right(CONVERT(varchar,CLAIMPROTIME,100),7))CLAIMPROTIME1,b.CREATIONTIME,(CONVERT(varchar,CREATIONTIME,103)+ ' ' + right(CONVERT(varchar,CREATIONTIME,100),7))CREATIONTIME1,(CONVERT(varchar,a.CONFIRMTIME,103)+ ' ' + right(CONVERT(varchar,a.CONFIRMTIME,100),7))CONFIRMTIME1,  CONVERT(varchar(6), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 60), 2) timediff,''timediff1,b.CREATEDBY,b.EFTREFID FROM(SELECT a.REFNO,PR_NAME,HOSPNAME ENTITYNAME,TPAZONE,PR_TPAID,claimtype,BILLTOT,CLAIMAPPAMOUNT,round(ST,0)ST,round(TDS,0) TDS,round( b.OTHER_DEDUCTION_AMT ,0)OTHER_DEDUCTION_AMT,round(NETPAYBLE,0) NETPAYBLE,banktrnid,CLAIMPROTIME,hospcode,TPACODE,pr_tpacode,prid,b.EFTFILEID,a.CLAIMSTATUS,b.PAYMENTSTATUS,b.CONFIRMTIME,b.CONFIRMBy,b.CLAIMPROCESSFEE  FROM ( SELECT a.REFNO,a.PR_NAME,a.HOSPNAME,a.TPAZONE,a.PR_TPAID,claimtype,BILLTOT,CLAIMAPPAMOUNT,CLAIMPROTIME,hospcode,TPACODE,b.pr_tpacode,prid,a.CLAIMSTATUS FROM  (SELECT a.REFNO REFNO,PR_NAME,HOSPNAME,TPAZONE,PR_TPAID,b.BILLTOT BILLTOT,CLAIMAPPAMOUNT,CLAIMPROTIME,CLAIMSTATUS,hospcode,TPACODE FROM commonview a,EXTENDED_CLAIMS b WHERE a.refno=b.refno  AND a.CLAIM_HIST_TABLE_SZ=b.HID AND a.CLAIMAPPAMOUNT>0 AND TPACODE=? )a LEFT OUTER JOIN( SELECT REFNO,PR_TPAID prid,claimtype,pr_tpacode FROM CLAIM_REIMBURSE a WHERE pr_tpacode=? )b ON (a.PR_TPAID=b.prid AND a.REFNO=b.REFNO AND a.TPACODE=b.pr_tpacode) ) a LEFT OUTER JOIN PAYER_EFTDATA b ON(a.refno=b.refno)) a LEFT OUTER JOIN PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID))xa  LEFT OUTER JOIN (SELECT MEMBERID,CITY,ENTITYCODE FROM PAYER_MEMBDEMOGRAPHIC  )yz ON(xa.tpacode=yz.ENTITYCODE AND xa.PR_TPAID=convert(varchar(30),yz.memberid) )WHERE refno IS NOT NULL  " + condition + " " + dateQuery + " ORDER BY xa.CLAIMPROTIME DESC";

                }
            }
            else
            {
                if (userrole == "Govt Viewer")
                {
                    condition += " and h.OWNERTYPE='Government' ";
                }
                if (userrole == "Govt Viewer DME")
                {
                    condition += " and h.OWNERTYPE='Government' and h.SERVICETYPE='DME'";
                }
                if (userrole == "Govt Viewer DMS")
                {
                    condition += " and h.OWNERTYPE='Government' and h.SERVICETYPE='DMS'";
                }
                if (userrole == "Govt Viewer DPH")
                {
                    condition += " and h.OWNERTYPE='Government' and h.SERVICETYPE='DPH'";
                }

                //  query = "SELECT Z.* FROM(SELECT xa.*,CITY FROM(SELECT a.*,(CASE WHEN b.STATUS IS NULL THEN 'UNPAID' ELSE b.STATUS END) STATUS,(CONVERT(varchar,CLAIMPROTIME,103)+ ' ' + right(CONVERT(varchar,CLAIMPROTIME,100),7))CLAIMPROTIME1,b.CREATIONTIME,(CONVERT(varchar,CREATIONTIME,103)+ ' ' + right(CONVERT(varchar,CREATIONTIME,100),7))CREATIONTIME1,(CONVERT(varchar,CONFIRMTIME,103)+ ' ' + right(CONVERT(varchar,CONFIRMTIME,100),7))CONFIRMTIME1,  CONVERT(varchar(6), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 60), 2) timediff,''timediff1,b.CREATEDBY,b.CONFIRMBY,b.CONFIRMTIME FROM (SELECT a.REFNO,PR_NAME,HOSPNAME ENTITYNAME,TPAZONE,PR_TPAID,claimtype,BILLTOT,CLAIMAPPAMOUNT,round(ST,0)ST,round(TDS,0) TDS,round(NETPAYBLE,0) NETPAYBLE,CLAIMPROTIME,hospcode,TPACODE,pr_tpacode,prid,b.EFTFILEID FROM ( SELECT a.REFNO,a.PR_NAME,a.HOSPNAME,a.TPAZONE,a.PR_TPAID,claimtype,BILLTOT,CLAIMAPPAMOUNT,CLAIMPROTIME,hospcode,TPACODE,b.pr_tpacode,prid FROM (SELECT a.REFNO REFNO,PR_NAME,HOSPNAME,TPAZONE,PR_TPAID,b.BILLTOT BILLTOT,CLAIMAPPAMOUNT,CLAIMPROTIME,hospcode,TPACODE FROM commonview a,EXTENDED_CLAIMS b WHERE a.refno=b.refno  AND a.CLAIM_HIST_TABLE_SZ=b.HID AND a.CLAIMAPPAMOUNT>0 AND TPACODE=? )a LEFT OUTER JOIN( SELECT REFNO,PR_TPAID prid,claimtype,pr_tpacode FROM CLAIM_REIMBURSE a WHERE pr_tpacode=? )b ON (a.PR_TPAID=b.prid AND a.REFNO=b.REFNO AND a.TPACODE=b.pr_tpacode) ) a LEFT OUTER JOIN PAYER_EFTDATA b ON(a.refno=b.refno)) a LEFT OUTER JOIN PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID)  )xa  LEFT OUTER JOIN (SELECT MEMBERID,CITY,ENTITYCODE FROM PAYER_MEMBDEMOGRAPHIC  )yz ON(xa.tpacode=yz.ENTITYCODE AND xa.PR_TPAID=convert(varchar(30),yz.memberid) )WHERE refno IS NOT NULL " + condition + " " + dateQuery + " )Z LEFT OUTER JOIN ZONEGROUPZONEAFFILIATION ZZ on z.TPAZONE=ZZ.ZONENAME LEFT OUTER JOIN ZONEGROUPUSERIDAFFILIATION ZU on ZZ.ZONEGROUPID=ZU.ZONEGROUPID where zu.USERID=?  ORDER BY CLAIMPROTIME DESC";
                //query = "SELECT Z.* FROM(SELECT xa.*,CITY FROM(SELECT a.*,a.PAYMENTSTATUS status,(CONVERT(varchar,CLAIMPROTIME,103)+ ' ' + right(CONVERT(varchar,CLAIMPROTIME,100),7))CLAIMPROTIME1,b.CREATIONTIME,(CONVERT(varchar,CREATIONTIME,103)+ ' ' + right(CONVERT(varchar,CREATIONTIME,100),7))CREATIONTIME1,(CONVERT(varchar,a.CONFIRMTIME,103)+ ' ' + right(CONVERT(varchar,a.CONFIRMTIME,100),7))CONFIRMTIME1,  CONVERT(varchar(6), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 60), 2) timediff,''timediff1,b.CREATEDBY,b.EFTREFID FROM  ( SELECT a.REFNO,PR_NAME,HOSPNAME ENTITYNAME,TPAZONE,PR_TPAID,claimtype,BILLTOT,CLAIMAPPAMOUNT,round(ST,0)ST,round(TDS,0) TDS,round( b.OTHER_DEDUCTION_AMT ,0)OTHER_DEDUCTION_AMT,round(NETPAYBLE,0) NETPAYBLE,banktrnid,CLAIMPROTIME,hospcode,TPACODE,pr_tpacode,prid,b.EFTFILEID,a.CLAIMSTATUS,b.PAYMENTSTATUS,b.CONFIRMTIME,b.CONFIRMBy,b.CLAIMPROCESSFEE   FROM ( SELECT a.REFNO,a.PR_NAME,a.HOSPNAME,a.TPAZONE,a.PR_TPAID,claimtype,BILLTOT,CLAIMAPPAMOUNT,CLAIMPROTIME,hospcode,TPACODE,b.pr_tpacode,prid,a.CLAIMSTATUS FROM (SELECT a.REFNO REFNO,PR_NAME,HOSPNAME,TPAZONE,PR_TPAID,b.BILLTOT BILLTOT,CLAIMAPPAMOUNT,CLAIMPROTIME,CLAIMSTATUS,hospcode,TPACODE FROM commonview a LEFT OUTER JOIN PACKAGE_SPECIALITY ps ON (a.PACKAGE_PRO=ps.PROCEDURECODE AND ps.ENTITYCODE=a.tpacode),EXTENDED_CLAIMS b WHERE a.refno=b.refno  AND a.CLAIM_HIST_TABLE_SZ=b.HID AND a.CLAIMAPPAMOUNT>0 AND TPACODE=? " + rptConditon + ")a LEFT OUTER JOIN( SELECT REFNO,PR_TPAID prid,claimtype,pr_tpacode FROM CLAIM_REIMBURSE a WHERE pr_tpacode=? )b ON (a.PR_TPAID=b.prid AND a.REFNO=b.REFNO AND a.TPACODE=b.pr_tpacode) ) a LEFT OUTER JOIN PAYER_EFTDATA b ON(a.refno=b.refno)) a LEFT OUTER JOIN PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID)  )xa  LEFT OUTER JOIN (SELECT MEMBERID,CITY,ENTITYCODE FROM PAYER_MEMBDEMOGRAPHIC  )yz ON(xa.tpacode=yz.ENTITYCODE AND xa.PR_TPAID=convert(varchar(30),yz.memberid) )WHERE refno IS NOT NULL" + condition + " " + dateQuery + " )Z LEFT OUTER JOIN ZONEGROUPZONEAFFILIATION ZZ on z.TPAZONE=ZZ.ZONENAME LEFT OUTER JOIN ZONEGROUPUSERIDAFFILIATION ZU on ZZ.ZONEGROUPID=ZU.ZONEGROUPID where zu.USERID=?  ORDER BY Z.CLAIMPROTIME DESC";
                query = "SELECT Z.* FROM(SELECT xa.*,'' CITY FROM(SELECT a.*,a.PAYMENTSTATUS status,(CONVERT(varchar,CLAIMPROTIME,103)+ ' ' + right(CONVERT(varchar,CLAIMPROTIME,100),7))CLAIMPROTIME1,b.CREATIONTIME,(CONVERT(varchar,CREATIONTIME,103)+ ' ' + right(CONVERT(varchar,CREATIONTIME,100),7))CREATIONTIME1,(CONVERT(varchar,a.CONFIRMTIME,103)+ ' ' + right(CONVERT(varchar,a.CONFIRMTIME,100),7))CONFIRMTIME1,  CONVERT(varchar(6), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 60), 2) timediff,''timediff1,b.CREATEDBY,b.EFTREFID FROM  ( SELECT a.REFNO,PR_NAME,HOSPNAME ENTITYNAME,TPAZONE,PR_TPAID,claimtype,BILLTOT,CLAIMAPPAMOUNT,round(ST,0)ST,round(TDS,0) TDS,round( b.OTHER_DEDUCTION_AMT ,0)OTHER_DEDUCTION_AMT,round(NETPAYBLE,0) NETPAYBLE,banktrnid,CLAIMPROTIME,hospcode,TPACODE,pr_tpacode,prid,b.EFTFILEID,a.CLAIMSTATUS,CASE WHEN b.PAYMENTSTATUS = 'CANCELLED' THEN 'NEFT RETURN' ELSE b.PAYMENTSTATUS END PAYMENTSTATUS,b.CONFIRMTIME,b.CONFIRMBy,b.CLAIMPROCESSFEE   FROM ( SELECT a.REFNO,a.PR_NAME,a.HOSPNAME,a.TPAZONE,a.PR_TPAID,claimtype,BILLTOT,CLAIMAPPAMOUNT,CLAIMPROTIME,hospcode,TPACODE,b.pr_tpacode,prid,a.CLAIMSTATUS FROM (SELECT a.REFNO REFNO,PR_NAME,HOSPNAME,TPAZONE,PR_TPAID,b.BILLTOT BILLTOT,CLAIMAPPAMOUNT,CLAIMPROTIME,CLAIMSTATUS,hospcode,TPACODE FROM commonview a LEFT OUTER JOIN PACKAGE_SPECIALITY ps ON (a.PACKAGE_PRO=ps.PROCEDURECODE AND ps.ENTITYCODE=a.tpacode),EXTENDED_CLAIMS b WHERE a.refno=b.refno  AND a.CLAIM_HIST_TABLE_SZ=b.HID AND a.CLAIMAPPAMOUNT>0 AND TPACODE=? " + rptConditon + ")a LEFT OUTER JOIN( SELECT REFNO,PR_TPAID prid,claimtype,pr_tpacode FROM CLAIM_REIMBURSE a WHERE pr_tpacode=? )b ON (a.PR_TPAID=b.prid AND a.REFNO=b.REFNO AND a.TPACODE=b.pr_tpacode) ) a LEFT OUTER JOIN PAYER_EFTDATA b ON(a.refno=b.refno)) a LEFT OUTER JOIN PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID)  )xa inner join MASTERHOSPITAL h on h.HOSPCODE=xa.HOSPCODE WHERE refno IS NOT NULL" + condition + " " + dateQuery + " )Z LEFT OUTER JOIN ZONEGROUPZONEAFFILIATION ZZ on z.TPAZONE=ZZ.ZONENAME LEFT OUTER JOIN ZONEGROUPUSERIDAFFILIATION ZU on ZZ.ZONEGROUPID=ZU.ZONEGROUPID where zu.USERID=?  ORDER BY Z.CLAIMPROTIME DESC";
                //query = "SELECT Z.* FROM(SELECT xa.*,CITY FROM(SELECT a.*,a.PAYMENTSTATUS status,(CONVERT(varchar,CLAIMPROTIME,103)+ ' ' + right(CONVERT(varchar,CLAIMPROTIME,100),7))CLAIMPROTIME1,b.CREATIONTIME,(CONVERT(varchar,CREATIONTIME,103)+ ' ' + right(CONVERT(varchar,CREATIONTIME,100),7))CREATIONTIME1,(CONVERT(varchar,a.CONFIRMTIME,103)+ ' ' + right(CONVERT(varchar,a.CONFIRMTIME,100),7))CONFIRMTIME1,  CONVERT(varchar(6), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 60), 2) timediff,''timediff1,b.CREATEDBY,b.EFTREFID FROM  ( SELECT a.REFNO,PR_NAME,HOSPNAME ENTITYNAME,TPAZONE,PR_TPAID,claimtype,BILLTOT,CLAIMAPPAMOUNT,round(ST,0)ST,round(TDS,0) TDS,round( b.OTHER_DEDUCTION_AMT ,0)OTHER_DEDUCTION_AMT,round(NETPAYBLE,0) NETPAYBLE,banktrnid,CLAIMPROTIME,hospcode,TPACODE,pr_tpacode,prid,b.EFTFILEID,a.CLAIMSTATUS,b.PAYMENTSTATUS,b.CONFIRMTIME,b.CONFIRMBy,b.CLAIMPROCESSFEE   FROM ( SELECT a.REFNO,a.PR_NAME,a.HOSPNAME,a.TPAZONE,a.PR_TPAID,claimtype,BILLTOT,CLAIMAPPAMOUNT,CLAIMPROTIME,hospcode,TPACODE,b.pr_tpacode,prid,a.CLAIMSTATUS FROM (SELECT a.REFNO REFNO,PR_NAME,HOSPNAME,TPAZONE,PR_TPAID,b.BILLTOT BILLTOT,CLAIMAPPAMOUNT,CLAIMPROTIME,CLAIMSTATUS,hospcode,TPACODE FROM commonview a,EXTENDED_CLAIMS b WHERE a.refno=b.refno  AND a.CLAIM_HIST_TABLE_SZ=b.HID AND a.CLAIMAPPAMOUNT>0 AND TPACODE=? )a LEFT OUTER JOIN( SELECT REFNO,PR_TPAID prid,claimtype,pr_tpacode FROM CLAIM_REIMBURSE a WHERE pr_tpacode=? )b ON (a.PR_TPAID=b.prid AND a.REFNO=b.REFNO AND a.TPACODE=b.pr_tpacode) ) a LEFT OUTER JOIN PAYER_EFTDATA b ON(a.refno=b.refno)) a LEFT OUTER JOIN PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID)  )xa  LEFT OUTER JOIN (SELECT MEMBERID,CITY,ENTITYCODE FROM PAYER_MEMBDEMOGRAPHIC  )yz ON(xa.tpacode=yz.ENTITYCODE AND xa.PR_TPAID=convert(varchar(30),yz.memberid) )WHERE refno IS NOT NULL" + condition + " " + dateQuery + " )Z LEFT OUTER JOIN ZONEGROUPZONEAFFILIATION ZZ on z.TPAZONE=ZZ.ZONENAME LEFT OUTER JOIN ZONEGROUPUSERIDAFFILIATION ZU on ZZ.ZONEGROUPID=ZU.ZONEGROUPID where zu.USERID=?  ORDER BY Z.CLAIMPROTIME DESC";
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
            /*if (entitytype == "T")
            {
                if (district.Length > 0)
                {
                    cmd.Parameters.AddWithValue("vDdlDistrict", district);
                }
            }*/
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
            cmd.CommandTimeout = 1000;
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

    public DataTable GenerateResettlementMIS(string entitytype, string entitycode, string userid, string TPAZone, string hospCode, string status, string district, string fromDate, string toDate)
    {

        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;

        try
        {
            cmd = new SqlCommand("USP_RESETTLEMENT_MIS", conn1);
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

    public DataTable ResetGenerateMIS(string entitycode, string entitytype, string provider, string TPAZone, string status, string district, string calender1, string calender2, string UserZoneGroupAffEnable, string userid)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter ada = null;
        DataTable gdt = null;
        string dateQuery = "";
        string query = ""; ;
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
                    query = "SELECT xa.*,CITY FROM(SELECT a.*,a.PAYMENTSTATUS STATUS,(CONVERT(varchar,CLAIMPROTIME,103)+ ' ' + right(CONVERT(varchar,CLAIMPROTIME,100),7))CLAIMPROTIME1,b.CREATIONTIME,(CONVERT(varchar,CREATIONTIME,103)+ ' ' + right(CONVERT(varchar,CREATIONTIME,100),7))CREATIONTIME1,(CONVERT(varchar,a.CONFIRMTIME,103)+ ' ' + right(CONVERT(varchar,a.CONFIRMTIME,100),7))CONFIRMTIME1,  CONVERT(varchar(6), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 60), 2)timediff,''timediff1,b.CREATEDBY FROM (SELECT a.REFNO,PR_NAME,PR_TPA ENTITYNAME,TPAZONE,PR_TPAID,claimtype,BILLTOT,CLAIMAPPAMOUNT,round(ST,0)ST,round(TDS,0) TDS,round(NETPAYBLE,0) NETPAYBLE,banktrnid,CLAIMPROTIME,hospcode,TPACODE,pr_tpacode,prid,b.EFTFILEID,a.CLAIMSTATUS,b.PAYMENTSTATUS,b.CONFIRMTIME,b.CONFIRMBy  FROM ( SELECT a.REFNO,a.PR_NAME,a.PR_TPA ,a.TPAZONE,a.PR_TPAID,claimtype,BILLTOT,CLAIMAPPAMOUNT,CLAIMPROTIME,hospcode,TPACODE,b.pr_tpacode,prid,a.CLAIMSTATUS FROM (SELECT a.REFNO REFNO,PR_NAME,PR_TPA,TPAZONE,PR_TPAID,b.BILLTOT BILLTOT,CLAIMAPPAMOUNT,CLAIMPROTIME,CLAIMSTATUS,hospcode,TPACODE FROM commonview a,EXTENDED_CLAIMS b WHERE a.refno=b.refno AND a.CLAIM_HIST_TABLE_SZ=b.HID AND a.CLAIMAPPAMOUNT>0 AND HOSPCODE=? )a  LEFT OUTER JOIN( SELECT REFNO,PR_TPAID prid,claimtype,HOSPCODE pr_tpacode FROM CLAIM_REIMBURSE WHERE HOSPCODE=? )b  ON (a.PR_TPAID=b.prid AND a.HOSPCODE=b.pr_tpacode )) a LEFT OUTER JOIN PAYER_EFTDATA b ON(a.refno=b.refno)) a   LEFT OUTER JOIN PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID) LEFT OUTER JOIN CLAIMS_RESETTLEMENTS_INFO rs on a.REFNO=rs.RESET_REFNO) xa   LEFT OUTER JOIN (SELECT MEMBERID,CITY,ENTITYCODE FROM PAYER_MEMBDEMOGRAPHIC )yz ON(xa.tpacode=yz.ENTITYCODE AND xa.PR_TPAID=convert(varchar(30),yz.memberid) )WHERE xa.refno IS NOT NULL AND XA.REFNO IN(SELECT REFNO FROM CLAIMS_RESETTLEMENTS_INFO)" + condition + " " + dateQuery + " ORDER BY xa.CLAIMPROTIME DESC";
                }
                else
                {
                    query = "SELECT xa.*,CITY FROM(SELECT a.*, a.PAYMENTSTATUS STATUS,(CONVERT(varchar,CLAIMPROTIME,103)+ ' ' + right(CONVERT(varchar,CLAIMPROTIME,100),7))CLAIMPROTIME1,b.CREATIONTIME,(CONVERT(varchar,CREATIONTIME,103)+ ' ' + right(CONVERT(varchar,CREATIONTIME,100),7))CREATIONTIME1,(CONVERT(varchar,a.CONFIRMTIME,103)+ ' ' + right(CONVERT(varchar,a.CONFIRMTIME,100),7))CONFIRMTIME1,  CONVERT(varchar(6), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 60), 2) timediff,''timediff1,b.CREATEDBY FROM(SELECT a.REFNO,PR_NAME,HOSPNAME ENTITYNAME,TPAZONE,PR_TPAID,claimtype,BILLTOT,CLAIMAPPAMOUNT,round(ST,0)ST,round(TDS,0) TDS,round(NETPAYBLE,0) NETPAYBLE,banktrnid,CLAIMPROTIME,hospcode,TPACODE,pr_tpacode,prid,b.EFTFILEID,a.CLAIMSTATUS,b.PAYMENTSTATUS,b.CONFIRMTIME,b.CONFIRMBy FROM ( SELECT a.REFNO,a.PR_NAME,a.HOSPNAME,a.TPAZONE,a.PR_TPAID,claimtype,BILLTOT,CLAIMAPPAMOUNT,CLAIMPROTIME,hospcode,TPACODE,b.pr_tpacode,prid,a.CLAIMSTATUS FROM  (SELECT a.REFNO REFNO,PR_NAME,HOSPNAME,TPAZONE,PR_TPAID,b.BILLTOT BILLTOT,CLAIMAPPAMOUNT,CLAIMPROTIME,CLAIMSTATUS,hospcode,TPACODE FROM commonview a,EXTENDED_CLAIMS b WHERE a.refno=b.refno  AND a.CLAIM_HIST_TABLE_SZ=b.HID AND a.CLAIMAPPAMOUNT>0 AND TPACODE=? )a LEFT OUTER JOIN( SELECT REFNO,PR_TPAID prid,claimtype,pr_tpacode FROM CLAIM_REIMBURSE a WHERE pr_tpacode=? )b ON (a.PR_TPAID=b.prid AND a.REFNO=b.REFNO AND a.TPACODE=b.pr_tpacode) ) a LEFT OUTER JOIN PAYER_EFTDATA b ON(a.refno=b.refno)) a LEFT OUTER JOIN PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID) LEFT OUTER JOIN CLAIMS_RESETTLEMENTS_INFO rs on a.REFNO=rs.RESET_REFNO )xa  LEFT OUTER JOIN (SELECT MEMBERID,CITY,ENTITYCODE FROM PAYER_MEMBDEMOGRAPHIC  )yz ON(xa.tpacode=yz.ENTITYCODE AND xa.PR_TPAID=convert(varchar(30),yz.memberid) )WHERE xa.refno IS NOT NULL  AND XA.REFNO IN(SELECT REFNO FROM CLAIMS_RESETTLEMENTS_INFO)" + condition + " " + dateQuery + " ORDER BY xa.CLAIMPROTIME DESC";
                }
            }
            else
            {
                //  query = "SELECT Z.* FROM(SELECT xa.*,CITY FROM(SELECT a.*,(CASE WHEN b.STATUS IS NULL THEN 'UNPAID' ELSE b.STATUS END) STATUS,(CONVERT(varchar,CLAIMPROTIME,103)+ ' ' + right(CONVERT(varchar,CLAIMPROTIME,100),7))CLAIMPROTIME1,b.CREATIONTIME,(CONVERT(varchar,CREATIONTIME,103)+ ' ' + right(CONVERT(varchar,CREATIONTIME,100),7))CREATIONTIME1,(CONVERT(varchar,CONFIRMTIME,103)+ ' ' + right(CONVERT(varchar,CONFIRMTIME,100),7))CONFIRMTIME1,  CONVERT(varchar(6), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 60), 2) timediff,''timediff1,b.CREATEDBY,b.CONFIRMBY,b.CONFIRMTIME FROM (SELECT a.REFNO,PR_NAME,HOSPNAME ENTITYNAME,TPAZONE,PR_TPAID,claimtype,BILLTOT,CLAIMAPPAMOUNT,round(ST,0)ST,round(TDS,0) TDS,round(NETPAYBLE,0) NETPAYBLE,CLAIMPROTIME,hospcode,TPACODE,pr_tpacode,prid,b.EFTFILEID FROM ( SELECT a.REFNO,a.PR_NAME,a.HOSPNAME,a.TPAZONE,a.PR_TPAID,claimtype,BILLTOT,CLAIMAPPAMOUNT,CLAIMPROTIME,hospcode,TPACODE,b.pr_tpacode,prid FROM (SELECT a.REFNO REFNO,PR_NAME,HOSPNAME,TPAZONE,PR_TPAID,b.BILLTOT BILLTOT,CLAIMAPPAMOUNT,CLAIMPROTIME,hospcode,TPACODE FROM commonview a,EXTENDED_CLAIMS b WHERE a.refno=b.refno  AND a.CLAIM_HIST_TABLE_SZ=b.HID AND a.CLAIMAPPAMOUNT>0 AND TPACODE=? )a LEFT OUTER JOIN( SELECT REFNO,PR_TPAID prid,claimtype,pr_tpacode FROM CLAIM_REIMBURSE a WHERE pr_tpacode=? )b ON (a.PR_TPAID=b.prid AND a.REFNO=b.REFNO AND a.TPACODE=b.pr_tpacode) ) a LEFT OUTER JOIN PAYER_EFTDATA b ON(a.refno=b.refno)) a LEFT OUTER JOIN PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID)  )xa  LEFT OUTER JOIN (SELECT MEMBERID,CITY,ENTITYCODE FROM PAYER_MEMBDEMOGRAPHIC  )yz ON(xa.tpacode=yz.ENTITYCODE AND xa.PR_TPAID=convert(varchar(30),yz.memberid) )WHERE refno IS NOT NULL " + condition + " " + dateQuery + " )Z LEFT OUTER JOIN ZONEGROUPZONEAFFILIATION ZZ on z.TPAZONE=ZZ.ZONENAME LEFT OUTER JOIN ZONEGROUPUSERIDAFFILIATION ZU on ZZ.ZONEGROUPID=ZU.ZONEGROUPID where zu.USERID=?  ORDER BY CLAIMPROTIME DESC";
                // query = "SELECT Z.* FROM(SELECT xa.*,CITY FROM(SELECT a.*,a.PAYMENTSTATUS status,(CONVERT(varchar,CLAIMPROTIME,103)+ ' ' + right(CONVERT(varchar,CLAIMPROTIME,100),7))CLAIMPROTIME1,b.CREATIONTIME,(CONVERT(varchar,CREATIONTIME,103)+ ' ' + right(CONVERT(varchar,CREATIONTIME,100),7))CREATIONTIME1,(CONVERT(varchar,a.CONFIRMTIME,103)+ ' ' + right(CONVERT(varchar,a.CONFIRMTIME,100),7))CONFIRMTIME1,  CONVERT(varchar(6), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 60), 2) timediff,''timediff1,b.CREATEDBY FROM  ( SELECT a.REFNO,PR_NAME,HOSPNAME ENTITYNAME,TPAZONE,PR_TPAID,claimtype,BILLTOT,CLAIMAPPAMOUNT,round(ST,0)ST,round(TDS,0) TDS,round(NETPAYBLE,0) NETPAYBLE,CLAIMPROTIME,hospcode,TPACODE,pr_tpacode,prid,b.EFTFILEID,a.CLAIMSTATUS,b.PAYMENTSTATUS,b.CONFIRMTIME,b.CONFIRMBy  FROM ( SELECT a.REFNO,a.PR_NAME,a.HOSPNAME,a.TPAZONE,a.PR_TPAID,claimtype,BILLTOT,CLAIMAPPAMOUNT,CLAIMPROTIME,hospcode,TPACODE,b.pr_tpacode,prid,a.CLAIMSTATUS FROM (SELECT a.REFNO       REFNO,                   PR_NAME,HOSPNAME,TPAZONE,      PR_TPAID,b.BILLTOT     BILLTOT,                     CLAIMAPPAMOUNT,             CLAIMPROTIME,CLAIMSTATUS,hospcode,TPACODE FROM commonview a,EXTENDED_CLAIMS b WHERE a.refno=b.refno                                                  AND a.CLAIM_HIST_TABLE_SZ=b.HID AND a.CLAIMAPPAMOUNT>0 AND TPACODE=? )a LEFT OUTER JOIN( SELECT REFNO,PR_TPAID prid,claimtype,pr_tpacode FROM CLAIM_REIMBURSE a WHERE pr_tpacode=? )b ON (a.PR_TPAID=b.prid AND a.REFNO=b.REFNO AND a.TPACODE=b.pr_tpacode) ) a LEFT OUTER JOIN PAYER_EFTDATA b ON(a.refno=b.refno)) a LEFT OUTER JOIN PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID) )xa  LEFT OUTER JOIN (SELECT MEMBERID,CITY,ENTITYCODE FROM PAYER_MEMBDEMOGRAPHIC  )yz ON(xa.tpacode=yz.ENTITYCODE AND xa.PR_TPAID=convert(varchar(30),yz.memberid) )WHERE refno IS NOT NULL" + condition + " " + dateQuery + " )Z LEFT OUTER JOIN ZONEGROUPZONEAFFILIATION ZZ on z.TPAZONE=ZZ.ZONENAME LEFT OUTER JOIN ZONEGROUPUSERIDAFFILIATION ZU on ZZ.ZONEGROUPID=ZU.ZONEGROUPID where zu.USERID=?  ORDER BY Z.CLAIMPROTIME DESC";
                query = "SELECT Z.* FROM ( SELECT xa.*,CITY FROM( SELECT a.*,a.PAYMENTSTATUS status,(CONVERT(varchar,CLAIMPROTIME,103)+ ' ' + right(CONVERT(varchar,CLAIMPROTIME,100),7))CLAIMPROTIME1,b.CREATIONTIME,(CONVERT(varchar,CREATIONTIME,103)+ ' ' + right(CONVERT(varchar,CREATIONTIME,100),7))CREATIONTIME1,(CONVERT(varchar,a.CONFIRMTIME,103)+ ' ' + right(CONVERT(varchar,a.CONFIRMTIME,100),7))CONFIRMTIME1,  CONVERT(varchar(6), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 60), 2) timediff,''timediff1,b.CREATEDBY FROM ( SELECT a.prerefno,a.REFNO,PR_NAME,HOSPNAME ENTITYNAME,TPAZONE,PR_TPAID,claimtype,BILLTOT,CLAIMAPPAMOUNT,round(ST,0)ST,round(TDS,0) TDS,round(NETPAYBLE,0) NETPAYBLE,banktrnid,CLAIMPROTIME,hospcode,TPACODE,pr_tpacode,prid,b.EFTFILEID,a.CLAIMSTATUS,b.PAYMENTSTATUS,b.CONFIRMTIME,b.CONFIRMBy FROM   ( SELECT a.REFNO,a.PR_NAME,a.HOSPNAME,a.TPAZONE,a.PR_TPAID,claimtype,BILLTOT,CLAIMAPPAMOUNT,CLAIMPROTIME,hospcode,TPACODE,b.pr_tpacode,prid,a.CLAIMSTATUS,a.prerefno FROM   (SELECT c.RESET_REFNO REFNO,c.REFNO prerefno,a.PR_NAME,a.HOSPNAME,a.TPAZONE,a.PR_TPAID,(c.balanceamt) BILLTOT,(c.RESETTLEMENT_AMT)CLAIMAPPAMOUNT,(c.CREATEDON)CLAIMPROTIME,CLAIMSTATUS,hospcode,TPACODE FROM CLAIMS_RESETTLEMENTS_INFO c,commonview a,EXTENDED_CLAIMS b WHERE c.REFNO=a.REFNO and a.refno=b.refno  AND a.CLAIM_HIST_TABLE_SZ=b.HID AND a.CLAIMAPPAMOUNT>0  AND TPACODE=? )a left outer join(SELECT REFNO,PR_TPAID prid,claimtype,pr_tpacode FROM CLAIM_REIMBURSE a WHERE pr_tpacode=? )b on(a.PR_TPAID=b.prid AND a.prerefno=b.REFNO AND a.TPACODE=b.pr_tpacode)) a LEFT OUTER JOIN PAYER_EFTDATA b ON(a.refno=b.refno)) a LEFT OUTER JOIN PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID) LEFT OUTER JOIN CLAIMS_RESETTLEMENTS_INFO rs on a.REFNO=rs.RESET_REFNO)xa  LEFT OUTER JOIN (SELECT MEMBERID,CITY,ENTITYCODE FROM PAYER_MEMBDEMOGRAPHIC  )yz ON(xa.tpacode=yz.ENTITYCODE AND xa.PR_TPAID=convert(varchar(30),yz.memberid) )WHERE xa.refno IS NOT NULL AND XA.REFNO IN(SELECT REFNO FROM CLAIMS_RESETTLEMENTS_INFO)" + condition + " " + dateQuery + ")Z LEFT OUTER JOIN ZONEGROUPZONEAFFILIATION ZZ on z.TPAZONE=ZZ.ZONENAME LEFT OUTER JOIN ZONEGROUPUSERIDAFFILIATION ZU on ZZ.ZONEGROUPID=ZU.ZONEGROUPID where zu.USERID=? ORDER BY Z.CLAIMPROTIME DESC";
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

    public DataTable GenerateDeductionMIS(string entitycode, string entitytype, string provider, string TPAZone, string status, string district, string calender1, string calender2, string UserZoneGroupAffEnable, string userid)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter ada = null;
        DataTable gdt = null;
        string dateQuery = "";
        string query = ""; ;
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
                    query = "SELECT xa.*,CITY FROM(SELECT a.*,a.PAYMENTSTATUS STATUS,(CONVERT(varchar,CLAIMPROTIME,103)+ ' ' + right(CONVERT(varchar,CLAIMPROTIME,100),7))CLAIMPROTIME1,b.CREATIONTIME,(CONVERT(varchar,CREATIONTIME,103)+ ' ' + right(CONVERT(varchar,CREATIONTIME,100),7))CREATIONTIME1,(CONVERT(varchar,a.CONFIRMTIME,103)+ ' ' + right(CONVERT(varchar,a.CONFIRMTIME,100),7))CONFIRMTIME1,  CONVERT(varchar(6), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 60), 2)timediff,''timediff1,b.CREATEDBY,b.EFTREFID   FROM (SELECT b.ALTREFNO, a.REFNO,PR_NAME,PR_TPA ENTITYNAME,TPAZONE,PR_TPAID,claimtype,BILLTOT,CLAIMAPPAMOUNT,'' ST,'' TDS,round(NETPAYBLE,0) NETPAYBLE,banktrnid,CLAIMPROTIME,hospcode,TPACODE,pr_tpacode,prid,b.EFTFILEID,a.CLAIMSTATUS,b.PAYMENTSTATUS,b.CONFIRMTIME,b.CONFIRMBy ,'' CLAIMPROCESSFEE,b.OTHER_DEDUCTION_AMT ,b.DeductionType FROM ( SELECT a.REFNO,a.PR_NAME,a.PR_TPA ,a.TPAZONE,a.PR_TPAID,claimtype,BILLTOT,CLAIMAPPAMOUNT,CLAIMPROTIME,hospcode,TPACODE,b.pr_tpacode,prid,a.CLAIMSTATUS FROM (SELECT a.REFNO REFNO,PR_NAME,PR_TPA,TPAZONE,PR_TPAID,b.BILLTOT BILLTOT,CLAIMAPPAMOUNT,CLAIMPROTIME,CLAIMSTATUS,hospcode,TPACODE FROM commonview a,EXTENDED_CLAIMS b WHERE a.refno=b.refno AND a.CLAIM_HIST_TABLE_SZ=b.HID AND a.CLAIMAPPAMOUNT>0 AND HOSPCODE=? )a  LEFT OUTER JOIN( SELECT REFNO,PR_TPAID prid,claimtype,HOSPCODE pr_tpacode FROM CLAIM_REIMBURSE WHERE HOSPCODE=? )b  ON (a.PR_TPAID=b.prid AND a.HOSPCODE=b.pr_tpacode )) a Inner JOIN  PAYER_EFTDATA_DEDUCTION b ON(a.refno=b.refno)) a   LEFT OUTER JOIN PAYER_EFTFILE_DEDUCTION b ON(a.EFTFILEID=b.EFTFILEID) ) xa LEFT OUTER JOIN (SELECT MEMBERID,CITY,ENTITYCODE FROM PAYER_MEMBDEMOGRAPHIC )yz ON(xa.tpacode=yz.ENTITYCODE AND xa.PR_TPAID=convert(varchar(30),yz.memberid) )WHERE refno IS NOT NULL " + condition + " " + dateQuery + " ORDER BY xa.CLAIMPROTIME DESC";
                }
                else
                {
                    query = "SELECT xa.*,CITY FROM(SELECT a.*, a.PAYMENTSTATUS STATUS,(CONVERT(varchar,CLAIMPROTIME,103)+ ' ' + right(CONVERT(varchar,CLAIMPROTIME,100),7))CLAIMPROTIME1,b.CREATIONTIME,(CONVERT(varchar,CREATIONTIME,103)+ ' ' + right(CONVERT(varchar,CREATIONTIME,100),7))CREATIONTIME1,(CONVERT(varchar,a.CONFIRMTIME,103)+ ' ' + right(CONVERT(varchar,a.CONFIRMTIME,100),7))CONFIRMTIME1,  CONVERT(varchar(6), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 60), 2) timediff,''timediff1,b.CREATEDBY,b.EFTREFID  FROM(SELECT b.ALTREFNO, a.REFNO,PR_NAME,HOSPNAME ENTITYNAME,TPAZONE,PR_TPAID,claimtype,BILLTOT,CLAIMAPPAMOUNT,'' ST,'' TDS,round(NETPAYBLE,0) NETPAYBLE,banktrnid,CLAIMPROTIME,hospcode,TPACODE,pr_tpacode,prid,b.EFTFILEID,a.CLAIMSTATUS,b.PAYMENTSTATUS,b.CONFIRMTIME,b.CONFIRMBy,'' CLAIMPROCESSFEE,b.OTHER_DEDUCTION_AMT,b.DeductionType  FROM ( SELECT a.REFNO,a.PR_NAME,a.HOSPNAME,a.TPAZONE,a.PR_TPAID,claimtype,BILLTOT,CLAIMAPPAMOUNT,CLAIMPROTIME,hospcode,TPACODE,b.pr_tpacode,prid,a.CLAIMSTATUS FROM  (SELECT a.REFNO REFNO,PR_NAME,HOSPNAME,TPAZONE,PR_TPAID,b.BILLTOT BILLTOT,CLAIMAPPAMOUNT,CLAIMPROTIME,CLAIMSTATUS,hospcode,TPACODE FROM commonview a,EXTENDED_CLAIMS b WHERE a.refno=b.refno  AND a.CLAIM_HIST_TABLE_SZ=b.HID AND a.CLAIMAPPAMOUNT>0 AND TPACODE=? )a LEFT OUTER JOIN( SELECT REFNO,PR_TPAID prid,claimtype,pr_tpacode FROM CLAIM_REIMBURSE a WHERE pr_tpacode=? )b ON (a.PR_TPAID=b.prid AND a.REFNO=b.REFNO AND a.TPACODE=b.pr_tpacode) ) a Inner JOIN  PAYER_EFTDATA_DEDUCTION b ON(a.refno=b.refno)) a LEFT OUTER JOIN PAYER_EFTFILE_DEDUCTION b ON(a.EFTFILEID=b.EFTFILEID))xa  LEFT OUTER JOIN (SELECT MEMBERID,CITY,ENTITYCODE FROM PAYER_MEMBDEMOGRAPHIC  )yz ON(xa.tpacode=yz.ENTITYCODE AND xa.PR_TPAID=convert(varchar(30),yz.memberid) )WHERE refno IS NOT NULL  " + condition + " " + dateQuery + " ORDER BY xa.CLAIMPROTIME DESC";
                }
            }
            else
            {
                //  query = "SELECT Z.* FROM(SELECT xa.*,CITY FROM(SELECT a.*,(CASE WHEN b.STATUS IS NULL THEN 'UNPAID' ELSE b.STATUS END) STATUS,(CONVERT(varchar,CLAIMPROTIME,103)+ ' ' + right(CONVERT(varchar,CLAIMPROTIME,100),7))CLAIMPROTIME1,b.CREATIONTIME,(CONVERT(varchar,CREATIONTIME,103)+ ' ' + right(CONVERT(varchar,CREATIONTIME,100),7))CREATIONTIME1,(CONVERT(varchar,CONFIRMTIME,103)+ ' ' + right(CONVERT(varchar,CONFIRMTIME,100),7))CONFIRMTIME1,  CONVERT(varchar(6), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 60), 2) timediff,''timediff1,b.CREATEDBY,b.CONFIRMBY,b.CONFIRMTIME FROM (SELECT a.REFNO,PR_NAME,HOSPNAME ENTITYNAME,TPAZONE,PR_TPAID,claimtype,BILLTOT,CLAIMAPPAMOUNT,round(ST,0)ST,round(TDS,0) TDS,round(NETPAYBLE,0) NETPAYBLE,CLAIMPROTIME,hospcode,TPACODE,pr_tpacode,prid,b.EFTFILEID FROM ( SELECT a.REFNO,a.PR_NAME,a.HOSPNAME,a.TPAZONE,a.PR_TPAID,claimtype,BILLTOT,CLAIMAPPAMOUNT,CLAIMPROTIME,hospcode,TPACODE,b.pr_tpacode,prid FROM (SELECT a.REFNO REFNO,PR_NAME,HOSPNAME,TPAZONE,PR_TPAID,b.BILLTOT BILLTOT,CLAIMAPPAMOUNT,CLAIMPROTIME,hospcode,TPACODE FROM commonview a,EXTENDED_CLAIMS b WHERE a.refno=b.refno  AND a.CLAIM_HIST_TABLE_SZ=b.HID AND a.CLAIMAPPAMOUNT>0 AND TPACODE=? )a LEFT OUTER JOIN( SELECT REFNO,PR_TPAID prid,claimtype,pr_tpacode FROM CLAIM_REIMBURSE a WHERE pr_tpacode=? )b ON (a.PR_TPAID=b.prid AND a.REFNO=b.REFNO AND a.TPACODE=b.pr_tpacode) ) a LEFT OUTER JOIN PAYER_EFTDATA b ON(a.refno=b.refno)) a LEFT OUTER JOIN PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID)  )xa  LEFT OUTER JOIN (SELECT MEMBERID,CITY,ENTITYCODE FROM PAYER_MEMBDEMOGRAPHIC  )yz ON(xa.tpacode=yz.ENTITYCODE AND xa.PR_TPAID=convert(varchar(30),yz.memberid) )WHERE refno IS NOT NULL " + condition + " " + dateQuery + " )Z LEFT OUTER JOIN ZONEGROUPZONEAFFILIATION ZZ on z.TPAZONE=ZZ.ZONENAME LEFT OUTER JOIN ZONEGROUPUSERIDAFFILIATION ZU on ZZ.ZONEGROUPID=ZU.ZONEGROUPID where zu.USERID=?  ORDER BY CLAIMPROTIME DESC";
                query = "SELECT Z.* FROM(SELECT xa.*,CITY FROM(SELECT a.*,a.PAYMENTSTATUS status,(CONVERT(varchar,CLAIMPROTIME,103)+ ' ' + right(CONVERT(varchar,CLAIMPROTIME,100),7))CLAIMPROTIME1,b.CREATIONTIME,(CONVERT(varchar,CREATIONTIME,103)+ ' ' + right(CONVERT(varchar,CREATIONTIME,100),7))CREATIONTIME1,(CONVERT(varchar,a.CONFIRMTIME,103)+ ' ' + right(CONVERT(varchar,a.CONFIRMTIME,100),7))CONFIRMTIME1,  CONVERT(varchar(6), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 60), 2) timediff,''timediff1,b.CREATEDBY,b.EFTREFID  FROM  ( SELECT b.ALTREFNO, a.REFNO,PR_NAME,HOSPNAME ENTITYNAME,TPAZONE,PR_TPAID,claimtype,BILLTOT,CLAIMAPPAMOUNT,'' ST,'' TDS,round(NETPAYBLE,0) NETPAYBLE,banktrnid,CLAIMPROTIME,hospcode,TPACODE,pr_tpacode,prid,b.EFTFILEID,a.CLAIMSTATUS,b.PAYMENTSTATUS,b.CONFIRMTIME,b.CONFIRMBy, '' CLAIMPROCESSFEE,b.OTHER_DEDUCTION_AMT,b.DeductionType   FROM ( SELECT a.REFNO,a.PR_NAME,a.HOSPNAME,a.TPAZONE,a.PR_TPAID,claimtype,BILLTOT,CLAIMAPPAMOUNT,CLAIMPROTIME,hospcode,TPACODE,b.pr_tpacode,prid,a.CLAIMSTATUS FROM (SELECT a.REFNO REFNO,PR_NAME,HOSPNAME,TPAZONE,PR_TPAID,b.BILLTOT BILLTOT,CLAIMAPPAMOUNT,CLAIMPROTIME,CLAIMSTATUS,hospcode,TPACODE FROM commonview a,EXTENDED_CLAIMS b WHERE a.refno=b.refno  AND a.CLAIM_HIST_TABLE_SZ=b.HID AND a.CLAIMAPPAMOUNT>0 AND TPACODE=? )a LEFT OUTER JOIN( SELECT REFNO,PR_TPAID prid,claimtype,pr_tpacode FROM CLAIM_REIMBURSE a WHERE pr_tpacode=? )b ON (a.PR_TPAID=b.prid AND a.REFNO=b.REFNO AND a.TPACODE=b.pr_tpacode) ) a Inner JOIN  PAYER_EFTDATA_DEDUCTION b ON(a.refno=b.refno)) a LEFT OUTER JOIN PAYER_EFTFILE_DEDUCTION b ON(a.EFTFILEID=b.EFTFILEID)  )xa  LEFT OUTER JOIN (SELECT MEMBERID,CITY,ENTITYCODE FROM PAYER_MEMBDEMOGRAPHIC  )yz ON(xa.tpacode=yz.ENTITYCODE AND xa.PR_TPAID=convert(varchar(30),yz.memberid) )WHERE refno IS NOT NULL" + condition + " " + dateQuery + " )Z LEFT OUTER JOIN ZONEGROUPZONEAFFILIATION ZZ on z.TPAZONE=ZZ.ZONENAME LEFT OUTER JOIN ZONEGROUPUSERIDAFFILIATION ZU on ZZ.ZONEGROUPID=ZU.ZONEGROUPID where zu.USERID=?  ORDER BY Z.CLAIMPROTIME DESC";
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
    
    
    #region Highend procedure mis
    public DataTable GenerateHighEndMIS(string entitycode, string entitytype, string provider, string TPAZone, string status, string district, string calender1, string calender2, string UserZoneGroupAffEnable, string userid)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter ada = null;
        DataTable gdt = null;
        string dateQuery = "";
        string query = ""; ;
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
                    //query = "SELECT xa.*,CITY,'' deductiontype,'' ALTREFNO FROM(SELECT a.*,a.PAYMENTSTATUS STATUS,(CONVERT(varchar,CLAIMPROTIME,103)+ ' ' + right(CONVERT(varchar,CLAIMPROTIME,100),7))CLAIMPROTIME1,b.CREATIONTIME,(CONVERT(varchar,CREATIONTIME,103)+ ' ' + right(CONVERT(varchar,CREATIONTIME,100),7))CREATIONTIME1,(CONVERT(varchar,a.CONFIRMTIME,103)+ ' ' + right(CONVERT(varchar,a.CONFIRMTIME,100),7))CONFIRMTIME1,  CONVERT(varchar(6), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 60), 2)timediff,''timediff1,b.CREATEDBY,b.EFTREFID   FROM (SELECT a.REFNO,PR_NAME,PR_TPA ENTITYNAME,TPAZONE,PR_TPAID,claimtype,BILLTOT,CLAIMAPPAMOUNT,round(ST,0)ST,round(TDS,0) TDS,round(NETPAYBLE,0) NETPAYBLE,banktrnid,CLAIMPROTIME,hospcode,TPACODE,pr_tpacode,prid,b.EFTFILEID,a.CLAIMSTATUS,b.PAYMENTSTATUS,b.CONFIRMTIME,b.CONFIRMBy ,b.CLAIMPROCESSFEE,b.OTHER_DEDUCTION_AMT  FROM ( SELECT a.REFNO,a.PR_NAME,a.PR_TPA ,a.TPAZONE,a.PR_TPAID,claimtype,BILLTOT,CLAIMAPPAMOUNT,CLAIMPROTIME,hospcode,TPACODE,b.pr_tpacode,prid,a.CLAIMSTATUS FROM (SELECT a.REFNO REFNO,PR_NAME,PR_TPA,TPAZONE,PR_TPAID,b.BILLTOT BILLTOT,CLAIMAPPAMOUNT,CLAIMPROTIME,CLAIMSTATUS,hospcode,TPACODE FROM commonview a,EXTENDED_CLAIMS b WHERE a.refno=b.refno AND a.CLAIM_HIST_TABLE_SZ=b.HID AND a.CLAIMAPPAMOUNT>0 AND HOSPCODE=? )a  LEFT OUTER JOIN( SELECT REFNO,PR_TPAID prid,claimtype,HOSPCODE pr_tpacode FROM CLAIM_REIMBURSE WHERE HOSPCODE=? )b  ON (a.PR_TPAID=b.prid AND a.HOSPCODE=b.pr_tpacode )) a  JOIN PAYER_EFTDATA b ON(a.refno=b.refno)) a   LEFT OUTER JOIN PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID) ) xa LEFT OUTER JOIN (SELECT MEMBERID,CITY,ENTITYCODE FROM PAYER_MEMBDEMOGRAPHIC )yz ON(xa.tpacode=yz.ENTITYCODE AND xa.PR_TPAID=convert(varchar(30),yz.memberid) )WHERE refno IS NOT NULL " + condition + " " + dateQuery + " ORDER BY xa.CLAIMPROTIME DESC";   //changed on 27.03.2013
                    query = "SELECT xa.*,CITY,'' deductiontype,'' ALTREFNO FROM(SELECT a.*,a.PAYMENTSTATUS STATUS,(CONVERT(varchar,CLAIMPROTIME,103)+ ' ' + right(CONVERT(varchar,CLAIMPROTIME,100),7))CLAIMPROTIME1,b.CREATIONTIME,(CONVERT(varchar,CREATIONTIME,103)+ ' ' + right(CONVERT(varchar,CREATIONTIME,100),7))CREATIONTIME1,(CONVERT(varchar,a.CONFIRMTIME,103)+ ' ' + right(CONVERT(varchar,a.CONFIRMTIME,100),7))CONFIRMTIME1,  CONVERT(varchar(6), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 60), 2)timediff,''timediff1,b.CREATEDBY,b.EFTREFID   FROM (SELECT a.REFNO,PR_NAME,PR_TPA ENTITYNAME,TPAZONE,PR_TPAID,claimtype,BILLTOT,CLAIMAPPAMOUNT,round(ST,0)ST,round(TDS,0) TDS,round(NETPAYBLE,0) NETPAYBLE,banktrnid,CLAIMPROTIME,hospcode,TPACODE,pr_tpacode,prid,b.EFTFILEID,a.CLAIMSTATUS,b.PAYMENTSTATUS,b.CONFIRMTIME,b.CONFIRMBy ,b.CLAIMPROCESSFEE,b.OTHER_DEDUCTION_AMT  FROM ( SELECT a.REFNO,a.PR_NAME,a.PR_TPA ,a.TPAZONE,a.PR_TPAID,claimtype,BILLTOT,CLAIMAPPAMOUNT,CLAIMPROTIME,hospcode,TPACODE,b.pr_tpacode,prid,a.CLAIMSTATUS FROM (SELECT a.REFNO REFNO,PR_NAME,PR_TPA,TPAZONE,PR_TPAID,b.BILLTOT BILLTOT,CLAIMAPPAMOUNT,CLAIMPROTIME,CLAIMSTATUS,hospcode,TPACODE FROM commonview a,EXTENDED_CLAIMS b WHERE a.refno=b.refno AND a.CLAIM_HIST_TABLE_SZ=b.HID AND a.CLAIMAPPAMOUNT>0 AND HOSPCODE=? )a  LEFT OUTER JOIN( SELECT REFNO,PR_TPAID prid,claimtype,HOSPCODE pr_tpacode FROM CLAIM_REIMBURSE WHERE HOSPCODE=? )b  ON (a.PR_TPAID=b.prid AND a.HOSPCODE=b.pr_tpacode )) a LEFT OUTER JOIN PAYER_EFTDATA b ON(a.refno=b.refno)) a   INNER JOIN PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID) ) xa LEFT OUTER JOIN (SELECT MEMBERID,CITY,ENTITYCODE FROM PAYER_MEMBDEMOGRAPHIC )yz ON(xa.tpacode=yz.ENTITYCODE AND xa.PR_TPAID=convert(varchar(30),yz.memberid) )WHERE refno IS NOT NULL " + condition + " " + dateQuery + " ORDER BY xa.CLAIMPROTIME DESC";
                }
                else
                {
                    //query = "SELECT xa.*,CITY,'' deductiontype,'' ALTREFNO FROM(SELECT a.*, a.PAYMENTSTATUS STATUS,(CONVERT(varchar,CLAIMPROTIME,103)+ ' ' + right(CONVERT(varchar,CLAIMPROTIME,100),7))CLAIMPROTIME1,b.CREATIONTIME,(CONVERT(varchar,CREATIONTIME,103)+ ' ' + right(CONVERT(varchar,CREATIONTIME,100),7))CREATIONTIME1,(CONVERT(varchar,a.CONFIRMTIME,103)+ ' ' + right(CONVERT(varchar,a.CONFIRMTIME,100),7))CONFIRMTIME1,  CONVERT(varchar(6), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 60), 2) timediff,''timediff1,b.CREATEDBY,b.EFTREFID  FROM(SELECT a.REFNO,PR_NAME,HOSPNAME ENTITYNAME,TPAZONE,PR_TPAID,claimtype,BILLTOT,CLAIMAPPAMOUNT,round(ST,0)ST,round(TDS,0) TDS,round(NETPAYBLE,0) NETPAYBLE,banktrnid,CLAIMPROTIME,hospcode,TPACODE,pr_tpacode,prid,b.EFTFILEID,a.CLAIMSTATUS,b.PAYMENTSTATUS,b.CONFIRMTIME,b.CONFIRMBy,b.CLAIMPROCESSFEE,b.OTHER_DEDUCTION_AMT  FROM ( SELECT a.REFNO,a.PR_NAME,a.HOSPNAME,a.TPAZONE,a.PR_TPAID,claimtype,BILLTOT,CLAIMAPPAMOUNT,CLAIMPROTIME,hospcode,TPACODE,b.pr_tpacode,prid,a.CLAIMSTATUS FROM  (SELECT a.REFNO REFNO,PR_NAME,HOSPNAME,TPAZONE,PR_TPAID,b.BILLTOT BILLTOT,CLAIMAPPAMOUNT,CLAIMPROTIME,CLAIMSTATUS,hospcode,TPACODE FROM commonview a,EXTENDED_CLAIMS b WHERE a.refno=b.refno  AND a.CLAIM_HIST_TABLE_SZ=b.HID AND a.CLAIMAPPAMOUNT>0 AND TPACODE=? )a LEFT OUTER JOIN( SELECT REFNO,PR_TPAID prid,claimtype,pr_tpacode FROM CLAIM_REIMBURSE a WHERE pr_tpacode=? )b ON (a.PR_TPAID=b.prid AND a.REFNO=b.REFNO AND a.TPACODE=b.pr_tpacode) ) a LEFT OUTER JOIN PAYER_EFTDATA b ON(a.refno=b.refno)) a LEFT OUTER JOIN PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID))xa  LEFT OUTER JOIN (SELECT MEMBERID,CITY,ENTITYCODE FROM PAYER_MEMBDEMOGRAPHIC  )yz ON(xa.tpacode=yz.ENTITYCODE AND xa.PR_TPAID=convert(varchar(30),yz.memberid) )WHERE refno IS NOT NULL  " + condition + " " + dateQuery + " ORDER BY xa.CLAIMPROTIME DESC";  //changde on 27.03.2013
                    query = "SELECT xa.*,CITY,'' deductiontype,'' ALTREFNO FROM(SELECT a.*, a.PAYMENTSTATUS STATUS,(CONVERT(varchar,CLAIMPROTIME,103)+ ' ' + right(CONVERT(varchar,CLAIMPROTIME,100),7))CLAIMPROTIME1,b.CREATIONTIME,(CONVERT(varchar,CREATIONTIME,103)+ ' ' + right(CONVERT(varchar,CREATIONTIME,100),7))CREATIONTIME1,(CONVERT(varchar,a.CONFIRMTIME,103)+ ' ' + right(CONVERT(varchar,a.CONFIRMTIME,100),7))CONFIRMTIME1,  CONVERT(varchar(6), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 60), 2) timediff,''timediff1,b.CREATEDBY,b.EFTREFID  FROM(SELECT a.REFNO,PR_NAME,HOSPNAME ENTITYNAME,TPAZONE,PR_TPAID,claimtype,BILLTOT,CLAIMAPPAMOUNT,round(ST,0)ST,round(TDS,0) TDS,round(NETPAYBLE,0) NETPAYBLE,banktrnid,CLAIMPROTIME,hospcode,TPACODE,pr_tpacode,prid,b.EFTFILEID,a.CLAIMSTATUS,b.PAYMENTSTATUS,b.CONFIRMTIME,b.CONFIRMBy,b.CLAIMPROCESSFEE,b.OTHER_DEDUCTION_AMT  FROM ( SELECT a.REFNO,a.PR_NAME,a.HOSPNAME,a.TPAZONE,a.PR_TPAID,claimtype,BILLTOT,CLAIMAPPAMOUNT,CLAIMPROTIME,hospcode,TPACODE,b.pr_tpacode,prid,a.CLAIMSTATUS FROM  (SELECT a.REFNO REFNO,PR_NAME,HOSPNAME,TPAZONE,PR_TPAID,b.BILLTOT BILLTOT,CLAIMAPPAMOUNT,CLAIMPROTIME,CLAIMSTATUS,hospcode,TPACODE FROM commonview a,EXTENDED_CLAIMS b WHERE a.refno=b.refno  AND a.CLAIM_HIST_TABLE_SZ=b.HID AND a.CLAIMAPPAMOUNT>0 AND TPACODE=? )a LEFT OUTER JOIN( SELECT REFNO,PR_TPAID prid,claimtype,pr_tpacode FROM CLAIM_REIMBURSE a WHERE pr_tpacode=? )b ON (a.PR_TPAID=b.prid AND a.REFNO=b.REFNO AND a.TPACODE=b.pr_tpacode) ) a LEFT OUTER JOIN PAYER_EFTDATA b ON(a.refno=b.refno)) a INNER JOIN PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID))xa  LEFT OUTER JOIN (SELECT MEMBERID,CITY,ENTITYCODE FROM PAYER_MEMBDEMOGRAPHIC  )yz ON(xa.tpacode=yz.ENTITYCODE AND xa.PR_TPAID=convert(varchar(30),yz.memberid) )WHERE refno IS NOT NULL  " + condition + " " + dateQuery + " ORDER BY xa.CLAIMPROTIME DESC";

                }
            }
            else
            {
                //  query = "SELECT Z.* FROM(SELECT xa.*,CITY FROM(SELECT a.*,(CASE WHEN b.STATUS IS NULL THEN 'UNPAID' ELSE b.STATUS END) STATUS,(CONVERT(varchar,CLAIMPROTIME,103)+ ' ' + right(CONVERT(varchar,CLAIMPROTIME,100),7))CLAIMPROTIME1,b.CREATIONTIME,(CONVERT(varchar,CREATIONTIME,103)+ ' ' + right(CONVERT(varchar,CREATIONTIME,100),7))CREATIONTIME1,(CONVERT(varchar,CONFIRMTIME,103)+ ' ' + right(CONVERT(varchar,CONFIRMTIME,100),7))CONFIRMTIME1,  CONVERT(varchar(6), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 60), 2) timediff,''timediff1,b.CREATEDBY,b.CONFIRMBY,b.CONFIRMTIME FROM (SELECT a.REFNO,PR_NAME,HOSPNAME ENTITYNAME,TPAZONE,PR_TPAID,claimtype,BILLTOT,CLAIMAPPAMOUNT,round(ST,0)ST,round(TDS,0) TDS,round(NETPAYBLE,0) NETPAYBLE,CLAIMPROTIME,hospcode,TPACODE,pr_tpacode,prid,b.EFTFILEID FROM ( SELECT a.REFNO,a.PR_NAME,a.HOSPNAME,a.TPAZONE,a.PR_TPAID,claimtype,BILLTOT,CLAIMAPPAMOUNT,CLAIMPROTIME,hospcode,TPACODE,b.pr_tpacode,prid FROM (SELECT a.REFNO REFNO,PR_NAME,HOSPNAME,TPAZONE,PR_TPAID,b.BILLTOT BILLTOT,CLAIMAPPAMOUNT,CLAIMPROTIME,hospcode,TPACODE FROM commonview a,EXTENDED_CLAIMS b WHERE a.refno=b.refno  AND a.CLAIM_HIST_TABLE_SZ=b.HID AND a.CLAIMAPPAMOUNT>0 AND TPACODE=? )a LEFT OUTER JOIN( SELECT REFNO,PR_TPAID prid,claimtype,pr_tpacode FROM CLAIM_REIMBURSE a WHERE pr_tpacode=? )b ON (a.PR_TPAID=b.prid AND a.REFNO=b.REFNO AND a.TPACODE=b.pr_tpacode) ) a LEFT OUTER JOIN PAYER_EFTDATA b ON(a.refno=b.refno)) a LEFT OUTER JOIN PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID)  )xa  LEFT OUTER JOIN (SELECT MEMBERID,CITY,ENTITYCODE FROM PAYER_MEMBDEMOGRAPHIC  )yz ON(xa.tpacode=yz.ENTITYCODE AND xa.PR_TPAID=convert(varchar(30),yz.memberid) )WHERE refno IS NOT NULL " + condition + " " + dateQuery + " )Z LEFT OUTER JOIN ZONEGROUPZONEAFFILIATION ZZ on z.TPAZONE=ZZ.ZONENAME LEFT OUTER JOIN ZONEGROUPUSERIDAFFILIATION ZU on ZZ.ZONEGROUPID=ZU.ZONEGROUPID where zu.USERID=?  ORDER BY CLAIMPROTIME DESC";
                //query = "SELECT Z.*,'' deductiontype,'' ALTREFNO FROM(SELECT xa.*,CITY FROM(SELECT a.*,a.PAYMENTSTATUS status,(CONVERT(varchar,CLAIMPROTIME,103)+ ' ' + right(CONVERT(varchar,CLAIMPROTIME,100),7))CLAIMPROTIME1,b.CREATIONTIME,(CONVERT(varchar,CREATIONTIME,103)+ ' ' + right(CONVERT(varchar,CREATIONTIME,100),7))CREATIONTIME1,(CONVERT(varchar,a.CONFIRMTIME,103)+ ' ' + right(CONVERT(varchar,a.CONFIRMTIME,100),7))CONFIRMTIME1,  CONVERT(varchar(6), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 60), 2) timediff,''timediff1,b.CREATEDBY,b.EFTREFID  FROM  ( SELECT a.REFNO,PR_NAME,HOSPNAME ENTITYNAME,TPAZONE,PR_TPAID,claimtype,BILLTOT,CLAIMAPPAMOUNT,round(ST,0)ST,round(TDS,0) TDS,round(NETPAYBLE,0) NETPAYBLE,banktrnid,CLAIMPROTIME,hospcode,TPACODE,pr_tpacode,prid,b.EFTFILEID,a.CLAIMSTATUS,b.PAYMENTSTATUS,b.CONFIRMTIME,b.CONFIRMBy,b.CLAIMPROCESSFEE,b.OTHER_DEDUCTION_AMT   FROM ( SELECT a.REFNO,a.PR_NAME,a.HOSPNAME,a.TPAZONE,a.PR_TPAID,claimtype,BILLTOT,CLAIMAPPAMOUNT,CLAIMPROTIME,hospcode,TPACODE,b.pr_tpacode,prid,a.CLAIMSTATUS FROM (SELECT a.REFNO REFNO,PR_NAME,HOSPNAME,TPAZONE,PR_TPAID,b.BILLTOT BILLTOT,CLAIMAPPAMOUNT,CLAIMPROTIME,CLAIMSTATUS,hospcode,TPACODE FROM commonview a,EXTENDED_CLAIMS b WHERE a.refno=b.refno  AND a.CLAIM_HIST_TABLE_SZ=b.HID AND a.CLAIMAPPAMOUNT>0 AND TPACODE=? )a LEFT OUTER JOIN( SELECT REFNO,PR_TPAID prid,claimtype,pr_tpacode FROM CLAIM_REIMBURSE a WHERE pr_tpacode=? )b ON (a.PR_TPAID=b.prid AND a.REFNO=b.REFNO AND a.TPACODE=b.pr_tpacode) ) a LEFT OUTER JOIN PAYER_EFTDATA b ON(a.refno=b.refno)) a LEFT OUTER JOIN PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID)  )xa  LEFT OUTER JOIN (SELECT MEMBERID,CITY,ENTITYCODE FROM PAYER_MEMBDEMOGRAPHIC  )yz ON(xa.tpacode=yz.ENTITYCODE AND xa.PR_TPAID=convert(varchar(30),yz.memberid) )WHERE refno IS NOT NULL" + condition + " " + dateQuery + " )Z LEFT OUTER JOIN ZONEGROUPZONEAFFILIATION ZZ on z.TPAZONE=ZZ.ZONENAME LEFT OUTER JOIN ZONEGROUPUSERIDAFFILIATION ZU on ZZ.ZONEGROUPID=ZU.ZONEGROUPID where zu.USERID=?  ORDER BY Z.CLAIMPROTIME DESC";   //changed on 27.03.2013
                query = "SELECT Z.*,'' deductiontype,'' ALTREFNO FROM(SELECT xa.*,CITY FROM(SELECT a.*,a.PAYMENTSTATUS status,(CONVERT(varchar,CLAIMPROTIME,103)+ ' ' + right(CONVERT(varchar,CLAIMPROTIME,100),7))CLAIMPROTIME1,b.CREATIONTIME,(CONVERT(varchar,CREATIONTIME,103)+ ' ' + right(CONVERT(varchar,CREATIONTIME,100),7))CREATIONTIME1,(CONVERT(varchar,a.CONFIRMTIME,103)+ ' ' + right(CONVERT(varchar,a.CONFIRMTIME,100),7))CONFIRMTIME1,  CONVERT(varchar(6), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CLAIMPROTIME,CREATIONTIME) % 60), 2) timediff,''timediff1,b.CREATEDBY,b.EFTREFID  FROM  ( SELECT a.REFNO,PR_NAME,HOSPNAME ENTITYNAME,TPAZONE,PR_TPAID,claimtype,BILLTOT,CLAIMAPPAMOUNT,round(ST,0)ST,round(TDS,0) TDS,round(NETPAYBLE,0) NETPAYBLE,banktrnid,CLAIMPROTIME,hospcode,TPACODE,pr_tpacode,prid,b.EFTFILEID,a.CLAIMSTATUS,b.PAYMENTSTATUS,b.CONFIRMTIME,b.CONFIRMBy,b.CLAIMPROCESSFEE,b.OTHER_DEDUCTION_AMT   FROM ( SELECT a.REFNO,a.PR_NAME,a.HOSPNAME,a.TPAZONE,a.PR_TPAID,claimtype,BILLTOT,CLAIMAPPAMOUNT,CLAIMPROTIME,hospcode,TPACODE,b.pr_tpacode,prid,a.CLAIMSTATUS FROM (SELECT a.REFNO REFNO,PR_NAME,HOSPNAME,TPAZONE,PR_TPAID,b.BILLTOT BILLTOT,CLAIMAPPAMOUNT,CLAIMPROTIME,CLAIMSTATUS,hospcode,TPACODE FROM commonview a,EXTENDED_CLAIMS b WHERE a.refno=b.refno  AND a.CLAIM_HIST_TABLE_SZ=b.HID AND a.CLAIMAPPAMOUNT>0 AND (a.CommiteAppFile is not null and LEN(a.CommiteAppFile)>3) AND TPACODE=? )a LEFT OUTER JOIN( SELECT REFNO,PR_TPAID prid,claimtype,pr_tpacode FROM CLAIM_REIMBURSE a WHERE pr_tpacode=? )b ON (a.PR_TPAID=b.prid AND a.REFNO=b.REFNO AND a.TPACODE=b.pr_tpacode) ) a LEFT OUTER JOIN PAYER_EFTDATA b ON(a.refno=b.refno)) a INNER JOIN PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID)  )xa  LEFT OUTER JOIN (SELECT MEMBERID,CITY,ENTITYCODE FROM PAYER_MEMBDEMOGRAPHIC  )yz ON(xa.tpacode=yz.ENTITYCODE AND xa.PR_TPAID=convert(varchar(30),yz.memberid) )WHERE refno IS NOT NULL" + condition + " " + dateQuery + " )Z LEFT OUTER JOIN ZONEGROUPZONEAFFILIATION ZZ on z.TPAZONE=ZZ.ZONENAME LEFT OUTER JOIN ZONEGROUPUSERIDAFFILIATION ZU on ZZ.ZONEGROUPID=ZU.ZONEGROUPID where zu.USERID=?  ORDER BY Z.CLAIMPROTIME DESC";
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
    #endregion

    #region TAX PAYMENT
    public DataTable FillTaxPayeePaymentData(string tpacode, string userid, string isZoneGroupAff)
    {
        DataTable dt = null;
        OleDbDataAdapter adpt = null;
        OleDbCommand cmd = null;
        try
        {
            dt = new DataTable();
            string strQry = @"SELECT P.REFNO ,PT.ALTREFNO,PR_NAME ,HOSPNAME ENTITYNAME,PR_TPAID ,CLAIMPROTIME ,PDA.DeductionType
                            ,E.BILLTOT BILLTOT ,PT.TDS ,PT.ST ,HOSPCODE ,TPACODE ,TPAZONE,'N' CHKBOX,PT.CLAIMPROCESSFEE,PT.TDS NETPAYBLE,PT.EFTFILEID
                            ,ISNULL(PT.PAYMENTSTATUS,'UNPAID') STATUS FROM PATIENTINFODETAILS P
                            Inner Join TPADETAILS T On P.REFNO=T.REFNO
                            Inner Join HOSPDETAILS H On P.REFNO=H.REFNO
                            Inner Join EXTENDED_CLAIMS E On P.REFNO= E.REFNO And E.HID=H.HIST_TABLE_SIZE
                            Inner Join PAYER_EFTDATA PE On PE.REFNO =P.REFNO
                            Inner Join PAYER_EFTDATA_DEDUCTION PT On P.REFNO =PT.REFNO
                            Left Outer Join PAYER_EFTFILE_DEDUCTION PF On PT.EFTFILEID =PF.EFTFILEID
                            Left Outer Join ZONEGROUPZONEAFFILIATION ZG On P.TPAZONE=ZG.ZONENAME And ZG.ENTITYCODE=?
                            Left Outer Join ZONEGROUPUSERIDAFFILIATION ZU On ZU.ZONEGROUPID=ZG.ZONEGROUPID And ZU.ENTITYCODE=?
                            Left Outer Join ProviderDeductionTypeAff PDA On PDA.ProviderCode=T.HOSPCODE And PDA.entitycode=P.TPACODE
                            WHERE P.TPACODE=? And ISNULL(PT.PAYMENTSTATUS,'UNPAID') = 'UNPAID' And PE.PAYMENTSTATUS='PAID' ";
                            
            if (isZoneGroupAff == "Y")
            {
                strQry = strQry + " And ZU.USERID=? ";
            }
            strQry = strQry + " Order By PT.CONFIRMTIME ";
            cmd = new OleDbCommand(strQry, conn);
            cmd.Parameters.AddWithValue("ventitycode", tpacode);
            cmd.Parameters.AddWithValue("ventitycode", tpacode); 
            cmd.Parameters.AddWithValue("ventitycode", tpacode);
            if (isZoneGroupAff == "Y")
            {
                cmd.Parameters.AddWithValue("userid", userid);
            }

            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(dt);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (adpt != null) adpt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable FillMemberPayeeBankAccountInfo(string entitycode, string refnos)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataTable EftdDt = null;
        try
        {

            string query_main = "select a.*,c.hno hno1,c.street street1,c.loc loc1,mh.EMAIL from (SELECT ROW_NUMBER() OVER (ORDER BY REFNO) AS 'SLNO',IFSCCODE,ACCTYPEID,ACCNO,BENEFICIARY,HNO,STREET,LOC,AREACODE,NETPAYBLE,REFNO +': '+ PR_NAME REfName,STATUS,REFNO,HOSPCODE,HOSPNAME,bankcode FROM (SELECT ROW_NUMBER() OVER (ORDER BY REFNO) AS 'SLNO',bankcode,IFSCCODE,ACCTYPEID,ACCNO,BENEFICIARY,HNO,STREET,LOC,AREACODE,NETPAYBLE,PR_NAME,'VALID' STATUS,(CASE WHEN ACCNO IS NULL THEN 1 ELSE 0 END) ORDERDATA,REFNO,HOSPCODE	,ENTITYNAME HOSPNAME  FROM (SELECT a.REFNO,PR_NAME,PROVIDERCODE,HOSPCODE,ROUND(TDS,0) NETPAYBLE FROM PATIENTINFODETAILS a,TPADETAILS b,PAYER_EFTDATA_DEDUCTION c WHERE a.REFNO=b.refno and  a.REFNO=c.refno AND CLAIMAPPAMOUNT>0 AND  TPACODE=? AND (EFTFILEID IS NULL or EFTFILEID='') and a.refno IN(" + refnos + ")) a LEFT OUTER JOIN (SELECT IFSCCODE,ACCTYPEID,ACCNO,BENEFICIARY,PROVIDERCODE,HNO ,STREET,LOC,AREACODE,ENTITYNAME,bankcode FROM PayeeTaxAccount a Left Outer Join ProviderDeductionTypeAff P On a.entitycode=P.entitycode,HSENTITY_VIEW b WHERE P.PROVIDERCODE=b.ENTITYCODE AND a.entitycode=?) b ON b.PROVIDERCODE=a.HOSPCODE)a)a LEFT OUTER JOIN MASTERBANK c ON (a.BANKCODE=c.entitycode)left outer join MASTERHOSPITAL MH on(a.HOSPCODE=mh.HOSPCODE)";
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

    #region Other Payment
    public DataTable FillPayeeOtherPaymentData(string searchquery, string condquery1, string entitycode, string entitytype, string Provider, string searchstr, bool isShowBtnEFT, string UserZoneGroupAffEnable, string userid, bool isClaimsHeadEnable, string Zone,string type)
    {
//        DataTable dt = null;
//        OleDbDataAdapter adpt = null;
//        OleDbCommand cmd = null;
//        try
//        {
//            dt = new DataTable();
//            string strQry = @"SELECT P.REFNO ,PT.ALTREFNO,PR_NAME ,HOSPNAME ENTITYNAME,PR_TPAID ,CLAIMPROTIME ,PDA.DeductionType
//                            ,E.BILLTOT BILLTOT ,PT.TDS ,PT.ST ,HOSPCODE ,TPACODE ,TPAZONE,'N' CHKBOX,PT.CLAIMPROCESSFEE,PT.OTHER_DEDUCTION_AMT NETPAYBLE,PT.EFTFILEID
//                            ,ISNULL(PT.PAYMENTSTATUS,'UNPAID') STATUS,PE.OTHER_DEDUCTION_AMT FROM PATIENTINFODETAILS P
//                            Inner Join TPADETAILS T On P.REFNO=T.REFNO
//                            Inner Join HOSPDETAILS H On P.REFNO=H.REFNO
//                            Inner Join EXTENDED_CLAIMS E On P.REFNO= E.REFNO And E.HID=H.HIST_TABLE_SIZE
//                            Inner Join PAYER_EFTDATA PE On PE.REFNO =P.REFNO
        //                            Inner Join PAYER_EFTDATA_DEDUCTION PT On P.REFNO =PT.REFNO
        //                            Left Outer Join PAYER_EFTFILE_DEDUCTION PF On PT.EFTFILEID =PF.EFTFILEID
//                            Left Outer Join ProviderDeductionTypeAff PD On PD.entitycode=? AND PD.ProviderCode = T.HOSPCODE
//                            Left Outer Join ZONEGROUPZONEAFFILIATION ZG On P.TPAZONE=ZG.ZONENAME And ZG.ENTITYCODE=?
//                            Left Outer Join ZONEGROUPUSERIDAFFILIATION ZU On ZU.ZONEGROUPID=ZG.ZONEGROUPID And ZU.ENTITYCODE=?
//                            Left Outer Join ProviderDeductionTypeAff PDA On PDA.ProviderCode=T.HOSPCODE And PDA.entitycode=P.TPACODE
//                            WHERE P.TPACODE=? And ISNULL(PT.PAYMENTSTATUS,'UNPAID') = 'UNPAID' And PE.PAYMENTSTATUS='PAID'";

//            if (isZoneGroupAff == "Y")
//            {
//                strQry = strQry + " And ZU.USERID=? ";
//            }
//            strQry = strQry + " Order By PT.CONFIRMTIME ";
//            cmd = new OleDbCommand(strQry, conn);
//            cmd.Parameters.AddWithValue("ventitycode", entitycode);
//            cmd.Parameters.AddWithValue("ventitycode", entitycode);
//            cmd.Parameters.AddWithValue("ventitycode", entitycode);
//            cmd.Parameters.AddWithValue("ventitycode", entitycode);
//            if (isZoneGroupAff == "Y")
//            {
//                cmd.Parameters.AddWithValue("userid", userid);
//            }

//            adpt = new OleDbDataAdapter(cmd);
//            adpt.Fill(dt);
//        }
//        catch (Exception Ex)
//        {
//            throw Ex;
//        }
//        return dt;
        OleDbCommand cmd = null;
        DataTable Gdt = null;
        OleDbDataAdapter adpt = null;
        string condquery = "";
        string datequery = "";
        int inboxsize = 3;
        string query_main = "";
       
        try
        {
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

            //Added by Nithya on 21/1/2015 - Zone Filtration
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
                    query_main = "select * from(SELECT a.*,Convert(varchar(10),CLAIMPROTIME,103)+' '+ RIGHT(Convert(varchar,CLAIMPROTIME,100),7) CLAIMPROTIME1,b.EFTREFID,b.CANCELTIME,b.CREATIONTIME,Convert(varchar(10),b.CREATIONTIME,103)+' '+ RIGHT(Convert(varchar,b.CREATIONTIME,100),7)CREATIONTIME1,b.CREATEDBY,b.CONFIRMBY,b.CONFIRMTIME,Convert(varchar(10),b.CONFIRMTIME,103)+' '+ RIGHT(Convert(varchar,b.CONFIRMTIME,100),7)CONFIRMTIME1,'N' CHKBOX FROM(SELECT a.*,b.ALTREFNO,b.EFTFILEID,FLOOR(NETPAYBLE) NETPAYBLE,(CASE WHEN b.PAYMENTSTATUS IS NULL THEN 'UNPAID' WHEN b.PAYMENTSTATUS = 'CANCELLED' THEN 'NEFT RETURN' ELSE b.PAYMENTSTATUS END) STATUS,OTHER_DEDUCTION_AMT,DeductionType,PAYMENTTYPE  FROM( SELECT a.REFNO,PR_NAME,HOSPNAME ENTITYNAME,PR_TPAID,CLAIMSTATUS,CLAIMPROTIME,FLOOR(CLAIMAPPAMOUNT) CLAIMAPPAMOUNT,FLOOR(b.BILLTOT) BILLTOT,HOSPCODE,TPACODE,TPAZONE FROM patientinfodetails a,tpadetails c,hospdetails d,EXTENDED_CLAIMS b WHERE a.refno=b.refno and a.refno=c.refno and a.refno=d.refno AND CLAIM_HIST_TABLE_SZ=b.HID AND CLAIMAPPAMOUNT>0  AND HOSPCODE=? " + datequery + "  Union SELECT a.REFNO,PR_NAME,DCNAME ENTITYNAME,PR_TPAID,CLAIMSTATUS,CLAIMPROTIME,FLOOR(CLAIMAPPAMOUNT) CLAIMAPPAMOUNT,FLOOR(b.BILLTOT) BILLTOT,DCCODE HOSPCODE,TPACODE,TPAZONE FROM OP_PATIENTINFODETAILS a,OP_TPADETAILS c,OP_HOSPDETAILS d,OP_EXTENDED_CLAIMS b WHERE a.refno=b.refno and a.refno=c.refno and a.refno=d.refno AND CLAIM_HIST_TABLE_SZ=b.HID AND CLAIMAPPAMOUNT>0  AND TPACODE=?" + datequery + " ) a  LEFT OUTER JOIN PAYER_EFTDATA_DEDUCTION b ON(a.refno=b.refno)) a  LEFT OUTER JOIN PAYER_EFTFILE_DEDUCTION b  ON(a.EFTFILEID=b.EFTFILEID) )r1 where refno is not null " + condquery + searchquery;
                }
                else
                {
                    if (isClaimsHeadEnable)
                    {
                        //changed by kundan ip op 
                        //query_main = "select * from(SELECT a.*, Convert(varchar(10),CLAIMPROTIME,103)+' '+ RIGHT(Convert(varchar,CLAIMPROTIME,100),7)  CLAIMPROTIME1,b.EFTREFID,b.CANCELTIME,b.CREATIONTIME,Convert(varchar(10),CREATIONTIME,103)+' '+ RIGHT(Convert(varchar,CREATIONTIME,100),7) CREATIONTIME1,b.CREATEDBY,b.CONFIRMBY,b.CONFIRMTIME,Convert(varchar(10),CONFIRMTIME,103)+' '+ RIGHT(Convert(varchar,CONFIRMTIME,100),7) CONFIRMTIME1,'N' CHKBOX FROM (SELECT a.*,b.ALTREFNO,b.EFTFILEID,FLOOR(NETPAYBLE) NETPAYBLE,(CASE WHEN b.PAYMENTSTATUS IS NULL THEN 'UNPAID' WHEN b.PAYMENTSTATUS = 'CANCELLED' THEN 'NEFT RETURN' ELSE b.PAYMENTSTATUS END) STATUS,OTHER_DEDUCTION_AMT,DeductionType,PAYMENTTYPE FROM ( SELECT a.REFNO,PR_NAME,HOSPNAME ENTITYNAME,PR_TPAID,CLAIMSTATUS,CLAIMPROTIME,FLOOR(CLAIMAPPAMOUNT) CLAIMAPPAMOUNT,FLOOR(b.BILLTOT) BILLTOT,HOSPCODE,TPACODE,TPAZONE FROM patientinfodetails a,tpadetails c,hospdetails d,EXTENDED_CLAIMS b WHERE a.refno=b.refno and a.refno=c.refno and a.refno=d.refno AND CLAIM_HIST_TABLE_SZ=b.HID AND CLAIMAPPAMOUNT>0 and CLAIMHEAD_STATUS is not null and  TPACODE=?  " + datequery + " Union SELECT a.REFNO,PR_NAME,DCNAME ENTITYNAME,PR_TPAID,CLAIMSTATUS,CLAIMPROTIME,FLOOR(CLAIMAPPAMOUNT) CLAIMAPPAMOUNT,FLOOR(b.BILLTOT) BILLTOT,DCCODE HOSPCODE,TPACODE,TPAZONE FROM OP_PATIENTINFODETAILS a,OP_TPADETAILS c,OP_HOSPDETAILS d,OP_EXTENDED_CLAIMS b WHERE a.refno=b.refno and a.refno=c.refno and a.refno=d.refno AND CLAIM_HIST_TABLE_SZ=b.HID AND CLAIMAPPAMOUNT>0  AND TPACODE=?" + datequery + ") a  LEFT OUTER JOIN PAYER_EFTDATA_DEDUCTION b ON(a.refno=b.refno)) a  LEFT OUTER JOIN PAYER_EFTFILE_DEDUCTION b ON(a.EFTFILEID=b.EFTFILEID)) a where refno is not null " + condquery + searchquery + " AND OTHER_DEDUCTION_AMT >0 ";
                        query_main = "select * from(SELECT a.*, Convert(varchar(10),CLAIMPROTIME,103)+' '+ RIGHT(Convert(varchar,CLAIMPROTIME,100),7)  CLAIMPROTIME1,b.EFTREFID,b.CANCELTIME,b.CREATIONTIME,Convert(varchar(10),CREATIONTIME,103)+' '+ RIGHT(Convert(varchar,CREATIONTIME,100),7) CREATIONTIME1,b.CREATEDBY,b.CONFIRMBY,b.CONFIRMTIME,Convert(varchar(10),CONFIRMTIME,103)+' '+ RIGHT(Convert(varchar,CONFIRMTIME,100),7) CONFIRMTIME1,'N' CHKBOX FROM (SELECT a.*,b.ALTREFNO,b.EFTFILEID,FLOOR(NETPAYBLE) NETPAYBLE,(CASE WHEN b.PAYMENTSTATUS IS NULL THEN 'UNPAID' WHEN b.PAYMENTSTATUS = 'CANCELLED' THEN 'NEFT RETURN' ELSE b.PAYMENTSTATUS END) STATUS,OTHER_DEDUCTION_AMT,DeductionType,PAYMENTTYPE FROM ( SELECT a.REFNO,PR_NAME,HOSPNAME ENTITYNAME,PR_TPAID,CLAIMSTATUS,CLAIMPROTIME,FLOOR(CLAIMAPPAMOUNT) CLAIMAPPAMOUNT,FLOOR(b.BILLTOT) BILLTOT,HOSPCODE,TPACODE,TPAZONE FROM patientinfodetails a,tpadetails c,hospdetails d,EXTENDED_CLAIMS b WHERE a.refno=b.refno and a.refno=c.refno and a.refno=d.refno AND CLAIM_HIST_TABLE_SZ=b.HID AND CLAIMAPPAMOUNT>0 and CLAIMHEAD_STATUS is not null and  TPACODE=?  " + datequery + ") a  LEFT OUTER JOIN PAYER_EFTDATA_DEDUCTION b ON(a.refno=b.refno)) a  LEFT OUTER JOIN PAYER_EFTFILE_DEDUCTION b ON(a.EFTFILEID=b.EFTFILEID)) a where refno is not null " + condquery + searchquery + " AND OTHER_DEDUCTION_AMT >0 ";
                    }
                    else
                    {
                        //query_main = "select * from(SELECT a.*,Convert(varchar(10),CLAIMPROTIME,103)+' '+ RIGHT(Convert(varchar,CLAIMPROTIME,100),7) CLAIMPROTIME1,b.EFTREFID,b.CANCELTIME,b.CREATIONTIME,Convert(varchar(10),b.CREATIONTIME,103)+' '+ RIGHT(Convert(varchar,b.CREATIONTIME,100),7) CREATIONTIME1,b.CREATEDBY,b.CONFIRMBY,b.CONFIRMTIME,Convert(varchar(10),b.CONFIRMTIME,103)+' '+ RIGHT(Convert(varchar,b.CONFIRMTIME,100),7) CONFIRMTIME1,'N' CHKBOX FROM(SELECT a.*,b.EFTFILEID,FLOOR(ST) ST,FLOOR(CLAIMPROCESSFEE)CLAIMPROCESSFEE,FLOOR(TDS) TDS,FLOOR(NETPAYBLE) NETPAYBLE,(CASE WHEN b.PAYMENTSTATUS IS NULL THEN 'UNPAID' ELSE b.PAYMENTSTATUS END) STATUS,FLOOR(ADVANCEAMT) ADVANCEAMT FROM( SELECT a.REFNO,PR_NAME,HOSPNAME ENTITYNAME,PR_TPAID,CLAIMSTATUS,CLAIMPROTIME,FLOOR(CLAIMAPPAMOUNT) CLAIMAPPAMOUNT,FLOOR(b.BILLTOT) BILLTOT,HOSPCODE,TPACODE FROM patientinfodetails a,tpadetails c,hospdetails d,EXTENDED_CLAIMS b WHERE a.refno=b.refno and a.refno=c.refno and a.refno=d.refno AND CLAIM_HIST_TABLE_SZ=b.HID AND CLAIMAPPAMOUNT>0  AND TPACODE=? " + datequery + " ) a  LEFT OUTER JOIN PAYER_EFTDATA b ON(a.refno=b.refno) where ADVPAYMENTSTATUS <>'UNPAID' OR ADVPAYMENTSTATUS is null) a  LEFT OUTER JOIN PAYER_EFTFILE b ON(a.EFTFILEID=b.EFTFILEID))r1 where refno is not null " + condquery + searchquery;
                       // query_main = "select * from(SELECT a.*,Convert(varchar(10),CLAIMPROTIME,103)+' '+ RIGHT(Convert(varchar,CLAIMPROTIME,100),7) CLAIMPROTIME1,b.EFTREFID,b.CANCELTIME,b.CREATIONTIME,Convert(varchar(10),b.CREATIONTIME,103)+' '+ RIGHT(Convert(varchar,b.CREATIONTIME,100),7) CREATIONTIME1,b.CREATEDBY,b.CONFIRMBY,b.CONFIRMTIME,Convert(varchar(10),b.CONFIRMTIME,103)+' '+ RIGHT(Convert(varchar,b.CONFIRMTIME,100),7) CONFIRMTIME1,'N' CHKBOX FROM(SELECT a.*,b.ALTREFNO,b.EFTFILEID,FLOOR(NETPAYBLE) NETPAYBLE,(CASE WHEN b.PAYMENTSTATUS IS NULL THEN 'UNPAID' WHEN b.PAYMENTSTATUS = 'CANCELLED' THEN 'NEFT RETURN' ELSE b.PAYMENTSTATUS END) STATUS,OTHER_DEDUCTION_AMT,DeductionType,PAYMENTTYPE FROM( SELECT a.REFNO,PR_NAME,HOSPNAME ENTITYNAME,PR_TPAID,CLAIMSTATUS,CLAIMPROTIME,FLOOR(CLAIMAPPAMOUNT) CLAIMAPPAMOUNT,b.BILLTOT BILLTOT,HOSPCODE,TPACODE,TPAZONE FROM patientinfodetails a,tpadetails c,hospdetails d,EXTENDED_CLAIMS b WHERE a.refno=b.refno and a.refno=c.refno and a.refno=d.refno AND CLAIM_HIST_TABLE_SZ=b.HID AND CLAIMAPPAMOUNT>0  AND TPACODE=? " + datequery + "  Union SELECT a.REFNO,PR_NAME,DCNAME ENTITYNAME,PR_TPAID,CLAIMSTATUS,CLAIMPROTIME,FLOOR(CLAIMAPPAMOUNT) CLAIMAPPAMOUNT,FLOOR(b.BILLTOT) BILLTOT,DCCODE HOSPCODE,TPACODE,TPAZONE FROM OP_PATIENTINFODETAILS a,OP_TPADETAILS c,OP_HOSPDETAILS d,OP_EXTENDED_CLAIMS b WHERE a.refno=b.refno and a.refno=c.refno and a.refno=d.refno AND CLAIM_HIST_TABLE_SZ=b.HID AND CLAIMAPPAMOUNT>0  AND TPACODE=?" + datequery + ") a  LEFT OUTER JOIN PAYER_EFTDATA_DEDUCTION b ON(a.refno=b.refno)) a  LEFT OUTER JOIN PAYER_EFTFILE_DEDUCTION b ON(a.EFTFILEID=b.EFTFILEID))r1 where refno is not null " + condquery + searchquery + " AND OTHER_DEDUCTION_AMT >0 ";
                        query_main = "select * from(SELECT a.*,Convert(varchar(10),CLAIMPROTIME,103)+' '+ RIGHT(Convert(varchar,CLAIMPROTIME,100),7) CLAIMPROTIME1,b.EFTREFID,b.CANCELTIME,b.CREATIONTIME,Convert(varchar(10),b.CREATIONTIME,103)+' '+ RIGHT(Convert(varchar,b.CREATIONTIME,100),7) CREATIONTIME1,b.CREATEDBY,b.CONFIRMBY,b.CONFIRMTIME,Convert(varchar(10),b.CONFIRMTIME,103)+' '+ RIGHT(Convert(varchar,b.CONFIRMTIME,100),7) CONFIRMTIME1,'N' CHKBOX FROM(SELECT a.*,b.ALTREFNO,b.EFTFILEID,FLOOR(NETPAYBLE) NETPAYBLE,(CASE WHEN b.PAYMENTSTATUS IS NULL THEN 'UNPAID' WHEN b.PAYMENTSTATUS = 'CANCELLED' THEN 'NEFT RETURN' ELSE b.PAYMENTSTATUS END) STATUS,OTHER_DEDUCTION_AMT,DeductionType,PAYMENTTYPE FROM( SELECT a.REFNO,PR_NAME,HOSPNAME ENTITYNAME,PR_TPAID,CLAIMSTATUS,CLAIMPROTIME,FLOOR(CLAIMAPPAMOUNT) CLAIMAPPAMOUNT,b.BILLTOT BILLTOT,HOSPCODE,TPACODE,TPAZONE FROM patientinfodetails a,tpadetails c,hospdetails d,EXTENDED_CLAIMS b WHERE a.refno=b.refno and a.refno=c.refno and a.refno=d.refno AND CLAIM_HIST_TABLE_SZ=b.HID AND CLAIMAPPAMOUNT>0  AND TPACODE=? " + datequery + " ) a  LEFT OUTER JOIN PAYER_EFTDATA_DEDUCTION b ON(a.refno=b.refno)) a  LEFT OUTER JOIN PAYER_EFTFILE_DEDUCTION b ON(a.EFTFILEID=b.EFTFILEID))r1 where refno is not null " + condquery + searchquery + " AND OTHER_DEDUCTION_AMT >0 ";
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
                        //query_main = " select *,zu.USERID from (select * from(SELECT a.*, Convert(varchar(10),CLAIMPROTIME,103)+' '+ RIGHT(Convert(varchar,CLAIMPROTIME,100),7)  CLAIMPROTIME1,b.EFTREFID,b.CANCELTIME,b.CREATIONTIME,Convert(varchar(10),CREATIONTIME,103)+' '+ RIGHT(Convert(varchar,CREATIONTIME,100),7) CREATIONTIME1,b.CREATEDBY,b.CONFIRMBY,b.CONFIRMTIME,Convert(varchar(10),CONFIRMTIME,103)+' '+ RIGHT(Convert(varchar,CONFIRMTIME,100),7) CONFIRMTIME1,'N' CHKBOX FROM (SELECT a.*,b.ALTREFNO,b.EFTFILEID,FLOOR(NETPAYBLE) NETPAYBLE,(CASE WHEN b.PAYMENTSTATUS IS NULL THEN 'UNPAID' ELSE b.PAYMENTSTATUS END) STATUS,OTHER_DEDUCTION_AMT,DeductionType,PAYMENTTYPE FROM ( SELECT a.REFNO,PR_NAME,HOSPNAME ENTITYNAME,PR_TPAID,CLAIMSTATUS,CLAIMPROTIME,FLOOR(CLAIMAPPAMOUNT) CLAIMAPPAMOUNT,FLOOR(b.BILLTOT) BILLTOT,HOSPCODE,TPACODE,TPAZONE FROM patientinfodetails a,tpadetails c,hospdetails d,EXTENDED_CLAIMS b WHERE a.refno=b.refno and a.refno=c.refno and a.refno=d.refno AND CLAIM_HIST_TABLE_SZ=b.HID AND CLAIMAPPAMOUNT>0 and CLAIMHEAD_STATUS is not null and  TPACODE=? " + datequery + "  Union SELECT a.REFNO,PR_NAME,DCNAME ENTITYNAME,PR_TPAID,CLAIMSTATUS,CLAIMPROTIME,FLOOR(CLAIMAPPAMOUNT) CLAIMAPPAMOUNT,FLOOR(b.BILLTOT) BILLTOT,DCCODE HOSPCODE,TPACODE,TPAZONE FROM OP_PATIENTINFODETAILS a,OP_TPADETAILS c,OP_HOSPDETAILS d,OP_EXTENDED_CLAIMS b WHERE a.refno=b.refno and a.refno=c.refno and a.refno=d.refno AND CLAIM_HIST_TABLE_SZ=b.HID AND CLAIMAPPAMOUNT>0  AND TPACODE=?" + datequery + ") a  LEFT OUTER JOIN PAYER_EFTDATA_DEDUCTION b ON(a.refno=b.refno)) a  LEFT OUTER JOIN PAYER_EFTFILE_DEDUCTION b ON(a.EFTFILEID=b.EFTFILEID)) a where refno is not null " + condquery + searchquery + " ) z LEFT OUTER JOIN ZONEGROUPZONEAFFILIATION ZZ on z.TPAZONE=ZZ.ZONENAME LEFT OUTER JOIN ZONEGROUPUSERIDAFFILIATION ZU on ZZ.ZONEGROUPID=ZU.ZONEGROUPID where  zu.USERID=?  AND OTHER_DEDUCTION_AMT >0  " + condquery1 + "";
                        //query_main = " select *,zu.USERID from (select * from(SELECT a.*, Convert(varchar(10),CLAIMPROTIME,103)+' '+ RIGHT(Convert(varchar,CLAIMPROTIME,100),7)  CLAIMPROTIME1,b.EFTREFID,b.CANCELTIME,b.CREATIONTIME,Convert(varchar(10),CREATIONTIME,103)+' '+ RIGHT(Convert(varchar,CREATIONTIME,100),7) CREATIONTIME1,b.CREATEDBY,b.CONFIRMBY,b.CONFIRMTIME,Convert(varchar(10),CONFIRMTIME,103)+' '+ RIGHT(Convert(varchar,CONFIRMTIME,100),7) CONFIRMTIME1,'N' CHKBOX FROM (SELECT a.*,b.ALTREFNO,b.EFTFILEID,FLOOR(NETPAYBLE) NETPAYBLE,(CASE WHEN b.PAYMENTSTATUS IS NULL THEN 'UNPAID' WHEN b.PAYMENTSTATUS = 'CANCELLED' THEN 'NEFT RETURN' ELSE b.PAYMENTSTATUS END) STATUS,OTHER_DEDUCTION_AMT,DeductionType,PAYMENTTYPE,b.CSEFTCreated FROM ( SELECT a.REFNO,PR_NAME,HOSPNAME ENTITYNAME,PR_TPAID,CLAIMSTATUS,CLAIMPROTIME,FLOOR(CLAIMAPPAMOUNT) CLAIMAPPAMOUNT,FLOOR(b.BILLTOT) BILLTOT,HOSPCODE,TPACODE,TPAZONE,c.CLAIMAPPROVER FROM patientinfodetails a with (nolock),tpadetails c with (nolock),hospdetails d with (nolock),EXTENDED_CLAIMS b with (nolock) WHERE a.refno=b.refno and a.refno=c.refno and a.refno=d.refno AND CLAIM_HIST_TABLE_SZ=b.HID AND CLAIMAPPAMOUNT>0 and CLAIMHEAD_STATUS is not null and  TPACODE=? " + datequery + "  Union SELECT a.REFNO,PR_NAME,DCNAME ENTITYNAME,PR_TPAID,CLAIMSTATUS,CLAIMPROTIME,FLOOR(CLAIMAPPAMOUNT) CLAIMAPPAMOUNT,FLOOR(b.BILLTOT) BILLTOT,DCCODE HOSPCODE,TPACODE,TPAZONE,c.CLAIMAPPROVER FROM OP_PATIENTINFODETAILS a with (nolock),OP_TPADETAILS c with (nolock),OP_HOSPDETAILS d with (nolock),OP_EXTENDED_CLAIMS b with (nolock) WHERE a.refno=b.refno and a.refno=c.refno and a.refno=d.refno AND CLAIM_HIST_TABLE_SZ=b.HID AND CLAIMAPPAMOUNT>0  AND TPACODE=?" + datequery + ") a  LEFT OUTER JOIN PAYER_EFTDATA_DEDUCTION b with (nolock) ON(a.refno=b.refno)) a  LEFT OUTER JOIN PAYER_EFTFILE_DEDUCTION b with (nolock) ON(a.EFTFILEID=b.EFTFILEID)) a where refno is not null and csEFTCreated=1" + condquery + searchquery + " ) z LEFT OUTER JOIN ZONEGROUPZONEAFFILIATION ZZ with (nolock) on z.TPAZONE=ZZ.ZONENAME LEFT OUTER JOIN ZONEGROUPUSERIDAFFILIATION ZU with (nolock) on ZZ.ZONEGROUPID=ZU.ZONEGROUPID where  zu.USERID=?  and z.CLAIMAPPROVER in (select ch.USERID from ZONEGROUPUSERIDAFFILIATION ch with (nolock) inner join LOGINDETAILS u with (nolock) on u.USERID=ch.USERID and ch.ENTITYCODE=u.ENTITYCODE where ch.ZONEGROUPID=zz.ZONEGROUPID and u.USERROLE='Claims Head' and ch.ENTITYCODE=TPACODE) AND OTHER_DEDUCTION_AMT >0  " + condquery1 + "";
                        query_main = " select *,zu.USERID from (select * from(SELECT a.*, Convert(varchar(10),CLAIMPROTIME,103)+' '+ RIGHT(Convert(varchar,CLAIMPROTIME,100),7)  CLAIMPROTIME1,b.EFTREFID,b.CANCELTIME,b.CREATIONTIME,Convert(varchar(10),CREATIONTIME,103)+' '+ RIGHT(Convert(varchar,CREATIONTIME,100),7) CREATIONTIME1,b.CREATEDBY,b.CONFIRMBY,b.CONFIRMTIME,Convert(varchar(10),CONFIRMTIME,103)+' '+ RIGHT(Convert(varchar,CONFIRMTIME,100),7) CONFIRMTIME1,'N' CHKBOX FROM (SELECT a.*,b.ALTREFNO,b.EFTFILEID,FLOOR(NETPAYBLE) NETPAYBLE,(CASE WHEN b.PAYMENTSTATUS IS NULL THEN 'UNPAID' WHEN b.PAYMENTSTATUS = 'CANCELLED' THEN 'NEFT RETURN' ELSE b.PAYMENTSTATUS END) STATUS,OTHER_DEDUCTION_AMT,DeductionType,PAYMENTTYPE,b.CSEFTCreated FROM ( SELECT a.REFNO,PR_NAME,HOSPNAME ENTITYNAME,PR_TPAID,CLAIMSTATUS,CLAIMPROTIME,FLOOR(CLAIMAPPAMOUNT) CLAIMAPPAMOUNT,FLOOR(b.BILLTOT) BILLTOT,HOSPCODE,TPACODE,TPAZONE,c.CLAIMAPPROVER FROM patientinfodetails a with (nolock),tpadetails c with (nolock),hospdetails d with (nolock),EXTENDED_CLAIMS b with (nolock) WHERE a.refno=b.refno and a.refno=c.refno and a.refno=d.refno AND CLAIM_HIST_TABLE_SZ=b.HID AND CLAIMAPPAMOUNT>0 and CLAIMHEAD_STATUS is not null and  TPACODE=? " + datequery + " ) a  LEFT OUTER JOIN PAYER_EFTDATA_DEDUCTION b with (nolock) ON(a.refno=b.refno)) a  LEFT OUTER JOIN PAYER_EFTFILE_DEDUCTION b with (nolock) ON(a.EFTFILEID=b.EFTFILEID)) a where refno is not null and csEFTCreated=1" + condquery + searchquery + " ) z LEFT OUTER JOIN ZONEGROUPZONEAFFILIATION ZZ with (nolock) on z.TPAZONE=ZZ.ZONENAME LEFT OUTER JOIN ZONEGROUPUSERIDAFFILIATION ZU with (nolock) on ZZ.ZONEGROUPID=ZU.ZONEGROUPID where  zu.USERID=?  and z.CLAIMAPPROVER in (select ch.USERID from ZONEGROUPUSERIDAFFILIATION ch with (nolock) inner join LOGINDETAILS u with (nolock) on u.USERID=ch.USERID and ch.ENTITYCODE=u.ENTITYCODE where ch.ZONEGROUPID=zz.ZONEGROUPID and u.USERROLE='Claims Head' and ch.ENTITYCODE=TPACODE) AND OTHER_DEDUCTION_AMT >0  " + condquery1 + "";
                    }
                    else
                    {
                       // query_main = " select *,zu.USERID from (select r1.* from(SELECT a.*,Convert(varchar(10),CLAIMPROTIME,103)+' '+ RIGHT(Convert(varchar,CLAIMPROTIME,100),7) CLAIMPROTIME1,b.EFTREFID,b.CANCELTIME,b.CREATIONTIME,Convert(varchar(10),b.CREATIONTIME,103)+' '+ RIGHT(Convert(varchar,b.CREATIONTIME,100),7) CREATIONTIME1,b.CREATEDBY,b.CONFIRMBY,b.CONFIRMTIME,Convert(varchar(10),b.CONFIRMTIME,103)+' '+ RIGHT(Convert(varchar,b.CONFIRMTIME,100),7) CONFIRMTIME1,'N' CHKBOX FROM(SELECT a.*,b.ALTREFNO,b.EFTFILEID,FLOOR(NETPAYBLE) NETPAYBLE,(CASE WHEN b.PAYMENTSTATUS IS NULL THEN 'UNPAID' WHEN b.PAYMENTSTATUS = 'CANCELLED' THEN 'NEFT RETURN' ELSE b.PAYMENTSTATUS END) STATUS,OTHER_DEDUCTION_AMT,DeductionType,PAYMENTTYPE FROM( SELECT a.REFNO,PR_NAME,HOSPNAME ENTITYNAME,PR_TPAID,CLAIMSTATUS,CLAIMPROTIME,FLOOR(CLAIMAPPAMOUNT) CLAIMAPPAMOUNT,b.BILLTOT BILLTOT,HOSPCODE,TPACODE,TPAZONE,c.CLAIMAPPROVER FROM patientinfodetails a,tpadetails c,hospdetails d,EXTENDED_CLAIMS b WHERE a.refno=b.refno and a.refno=c.refno and a.refno=d.refno AND CLAIM_HIST_TABLE_SZ=b.HID AND CLAIMAPPAMOUNT>0  AND TPACODE=? " + datequery + "  Union SELECT a.REFNO,PR_NAME,DCNAME ENTITYNAME,PR_TPAID,CLAIMSTATUS,CLAIMPROTIME,FLOOR(CLAIMAPPAMOUNT) CLAIMAPPAMOUNT,FLOOR(b.BILLTOT) BILLTOT,DCCODE HOSPCODE,TPACODE,TPAZONE,c.CLAIMAPPROVER FROM OP_PATIENTINFODETAILS a,OP_TPADETAILS c,OP_HOSPDETAILS d,OP_EXTENDED_CLAIMS b WHERE a.refno=b.refno and a.refno=c.refno and a.refno=d.refno AND CLAIM_HIST_TABLE_SZ=b.HID AND CLAIMAPPAMOUNT>0  AND TPACODE=?" + datequery + ") a  LEFT OUTER JOIN PAYER_EFTDATA_DEDUCTION b ON(a.refno=b.refno)) a  LEFT OUTER JOIN PAYER_EFTFILE_DEDUCTION b ON(a.EFTFILEID=b.EFTFILEID))r1 where refno is not null " + condquery + searchquery + " ) z LEFT OUTER JOIN ZONEGROUPZONEAFFILIATION ZZ on z.TPAZONE=ZZ.ZONENAME LEFT OUTER JOIN ZONEGROUPUSERIDAFFILIATION ZU on ZZ.ZONEGROUPID=ZU.ZONEGROUPID where zu.USERID=?  and z.CLAIMAPPROVER in (select ch.USERID from ZONEGROUPUSERIDAFFILIATION ch inner join LOGINDETAILS u on u.USERID=ch.USERID and ch.ENTITYCODE=u.ENTITYCODE where ch.ZONEGROUPID=zz.ZONEGROUPID and u.USERROLE='Claims Head' and ch.ENTITYCODE=TPACODE) AND OTHER_DEDUCTION_AMT >0 " + condquery1 + "";
                        query_main = " select *,zu.USERID from (select r1.* from(SELECT a.*,Convert(varchar(10),CLAIMPROTIME,103)+' '+ RIGHT(Convert(varchar,CLAIMPROTIME,100),7) CLAIMPROTIME1,b.EFTREFID,b.CANCELTIME,b.CREATIONTIME,Convert(varchar(10),b.CREATIONTIME,103)+' '+ RIGHT(Convert(varchar,b.CREATIONTIME,100),7) CREATIONTIME1,b.CREATEDBY,b.CONFIRMBY,b.CONFIRMTIME,Convert(varchar(10),b.CONFIRMTIME,103)+' '+ RIGHT(Convert(varchar,b.CONFIRMTIME,100),7) CONFIRMTIME1,'N' CHKBOX FROM(SELECT a.*,b.ALTREFNO,b.EFTFILEID,FLOOR(NETPAYBLE) NETPAYBLE,(CASE WHEN b.PAYMENTSTATUS IS NULL THEN 'UNPAID' WHEN b.PAYMENTSTATUS = 'CANCELLED' THEN 'NEFT RETURN' ELSE b.PAYMENTSTATUS END) STATUS,OTHER_DEDUCTION_AMT,DeductionType,PAYMENTTYPE FROM( SELECT a.REFNO,PR_NAME,HOSPNAME ENTITYNAME,PR_TPAID,CLAIMSTATUS,CLAIMPROTIME,FLOOR(CLAIMAPPAMOUNT) CLAIMAPPAMOUNT,b.BILLTOT BILLTOT,HOSPCODE,TPACODE,TPAZONE,c.CLAIMAPPROVER FROM patientinfodetails a,tpadetails c,hospdetails d,EXTENDED_CLAIMS b WHERE a.refno=b.refno and a.refno=c.refno and a.refno=d.refno AND CLAIM_HIST_TABLE_SZ=b.HID AND CLAIMAPPAMOUNT>0  AND TPACODE=? " + datequery + ") a  LEFT OUTER JOIN PAYER_EFTDATA_DEDUCTION b ON(a.refno=b.refno)) a  LEFT OUTER JOIN PAYER_EFTFILE_DEDUCTION b ON(a.EFTFILEID=b.EFTFILEID))r1 where refno is not null " + condquery + searchquery + " ) z LEFT OUTER JOIN ZONEGROUPZONEAFFILIATION ZZ on z.TPAZONE=ZZ.ZONENAME LEFT OUTER JOIN ZONEGROUPUSERIDAFFILIATION ZU on ZZ.ZONEGROUPID=ZU.ZONEGROUPID where zu.USERID=?  and z.CLAIMAPPROVER in (select ch.USERID from ZONEGROUPUSERIDAFFILIATION ch inner join LOGINDETAILS u on u.USERID=ch.USERID and ch.ENTITYCODE=u.ENTITYCODE where ch.ZONEGROUPID=zz.ZONEGROUPID and u.USERROLE='Claims Head' and ch.ENTITYCODE=TPACODE) AND OTHER_DEDUCTION_AMT >0 " + condquery1 + "";
                    }
                }

            }

            cmd = new OleDbCommand(query_main, conn);
            cmd.Parameters.AddWithValue("ventitycode", entitycode);
            if (entitytype == "H")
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
                cmd.Parameters.AddWithValue("vUSERID", userid);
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

public DataTable FillOtherPaymentBankAccountInfo_KMB(string entitycode, string refnos, string userid)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataTable EftdDt = null;
        try
        {

            //string query_main = "select a.*,c.hno hno1,c.street street1,c.loc loc1,mh.EMAIL,ALTREFNO from (SELECT ROW_NUMBER() OVER (ORDER BY REFNO) AS 'SLNO',IFSCCODE,ACCTYPEID,ACCNO,BENEFICIARY,HNO,STREET,LOC,AREACODE,NETPAYBLE,REFNO +': '+ PR_NAME REfName,STATUS,REFNO,HOSPCODE,HOSPNAME,bankcode,ALTREFNO FROM (SELECT ROW_NUMBER() OVER (ORDER BY REFNO) AS 'SLNO',bankcode,IFSCCODE,ACCTYPEID,ACCNO,BENEFICIARY,HNO,STREET,LOC,AREACODE,NETPAYBLE,PR_NAME,'VALID' STATUS,(CASE WHEN ACCNO IS NULL THEN 1 ELSE 0 END) ORDERDATA,REFNO,HOSPCODE	,ENTITYNAME HOSPNAME,ALTREFNO  FROM (SELECT a.REFNO,PR_NAME,PROVIDERCODE,HOSPCODE,ROUND(OTHER_DEDUCTION_AMT,0) NETPAYBLE,ALTREFNO FROM PATIENTINFODETAILS a,TPADETAILS b,PAYER_EFTDATA_DEDUCTION c WHERE a.REFNO=b.refno and  a.REFNO=c.refno AND CLAIMAPPAMOUNT>0 AND  TPACODE=? AND (EFTFILEID IS NULL or EFTFILEID='') and a.refno IN(" + refnos + ")) a LEFT OUTER JOIN (SELECT IFSCCODE,ACCTYPEID,ACCNO,BENEFICIARY,PROVIDERCODE,HNO ,STREET,LOC,AREACODE,ENTITYNAME,bankcode FROM PayeeTaxAccount a Left Outer Join ProviderDeductionTypeAff P On a.entitycode=P.entitycode,HSENTITY_VIEW b WHERE P.PROVIDERCODE=b.ENTITYCODE AND a.entitycode=?) b ON b.PROVIDERCODE=a.HOSPCODE)a)a LEFT OUTER JOIN MASTERBANK c ON (a.BANKCODE=c.entitycode)left outer join MASTERHOSPITAL MH on(a.HOSPCODE=mh.HOSPCODE)";
            string query_main = "select a.*,c.hno hno1,c.street street1,c.loc loc1,mh.EMAIL,ALTREFNO from (SELECT ROW_NUMBER() OVER (ORDER BY REFNO) AS 'SLNO',IFSCCODE,ACCTYPEID,ACCNO,BENEFICIARY,HNO,STREET,LOC,AREACODE,NETPAYBLE,REFNO +': '+ PR_NAME REfName,STATUS,REFNO,HOSPCODE,HOSPNAME,bankcode,ALTREFNO,CreatedBy FROM (SELECT ROW_NUMBER() OVER (ORDER BY REFNO) AS 'SLNO',bankcode,IFSCCODE,ACCTYPEID,ACCNO,BENEFICIARY,HNO,STREET,LOC,AREACODE,NETPAYBLE,PR_NAME,'VALID' STATUS,(CASE WHEN ACCNO IS NULL THEN 1 ELSE 0 END) ORDERDATA,REFNO,HOSPCODE,ENTITYNAME HOSPNAME,ALTREFNO  ,A.DeductionType,CreatedBy	FROM(SELECT a.REFNO,PR_NAME,PROVIDERCODE,HOSPCODE,ROUND(OTHER_DEDUCTION_AMT,0) NETPAYBLE,C.ALTREFNO ,TPAZONE,DeductionType,d.CreatedBy,b.CLAIMAPPROVER FROM PATIENTINFODETAILS a with (nolock),TPADETAILS b with (nolock),PAYER_EFTDATA_DEDUCTION c with (nolock),KMBL_Payment_Response D with(nolock) WHERE a.REFNO=b.refno and  a.REFNO=c.refno AND c.REFNO=d.altrefno AND CLAIMAPPAMOUNT>0 AND  TPACODE=? AND (EFTFILEID IS NOT NULL or EFTFILEID='') and c.ALTREFNO IN(" + refnos + ") Union SELECT a.REFNO,PR_NAME,PROVIDERCODE,HOSPODE HOSPCODE,ROUND(OTHER_DEDUCTION_AMT,0) NETPAYBLE,C.ALTREFNO ,TPAZONE,DeductionType,d.CreatedBy,b.CLAIMAPPROVER FROM OP_PATIENTINFODETAILS a with (nolock),OP_TPADETAILS b with (nolock),PAYER_EFTDATA_DEDUCTION c with (nolock),KMBL_Payment_Response D with(nolock) WHERE a.REFNO=b.refno and  a.REFNO=c.refno AND c.REFNO=d.altrefno AND CLAIMAPPAMOUNT>0 AND  TPACODE=? AND (EFTFILEID IS NOT NULL or EFTFILEID='') and c.ALTREFNO IN(" + refnos + ")) a LEFT OUTER JOIN (Select IFSCCODE,ACCTYPEID,ACCNO,BENEFICIARY,PROVIDERCODE,HNO ,STREET,LOC,AREACODE,ENTITYNAME,pt.BANKCODE,ZONENAME  ,pda.DeductionType,pda.entitycode,zza.ZONEGROUPID From PayeeTaxAccount pt with (nolock) Left Outer Join ProviderDeductionTypeAff pda with (nolock) On pt.entitycode=pda.entitycode Left Outer Join ZoneGroupPayeeAccAff zga with (nolock) On zga.DeductionType=pda.DeductionType And zga.entitycode=pda.entitycode And pt.ACCNO=zga.PayeeAccountNo And pt.BANKCODE = zga.BANKCODE Left Outer Join ZONEGROUPZONEAFFILIATION zza with (nolock) On zza.ZONEGROUPID=zga.ZoneGroup AND zza.ENTITYCODE = pt.entitycode left outer join ZONEGROUPUSERIDAFFILIATION zu with (nolock) on zu.ZONEGROUPID=zza.ZONEGROUPID and zu.ENTITYCODE=zza.ENTITYCODE ,HSENTITY_VIEW b Where pda.entitycode=? And  b.ENTITYCODE=pda.ProviderCode  And pt.BANKCODE=zga.BANKCODE and zu.USERID=?) b ON b.PROVIDERCODE=a.HOSPCODE And b.ZONENAME =a.TPAZONE AND a.DeductionType = b.DeductionType and a.CLAIMAPPROVER in (select ch.USERID from ZONEGROUPUSERIDAFFILIATION ch  WITH (NOLOCK) inner join LOGINDETAILS u  WITH (NOLOCK) on u.USERID=ch.USERID and ch.ENTITYCODE=u.ENTITYCODE where ch.ZONEGROUPID=b.ZONEGROUPID and u.USERROLE='Claims Head'))a)a LEFT OUTER JOIN MASTERBANK c with (nolock) ON (a.BANKCODE=c.entitycode)left outer join MASTERHOSPITAL MH with (nolock) on(a.HOSPCODE=mh.HOSPCODE)";
            cmd = new OleDbCommand(query_main, conn);
            cmd.Parameters.AddWithValue("vTPACODE", entitycode);
            cmd.Parameters.AddWithValue("vTPACODE", entitycode);
            cmd.Parameters.AddWithValue("vPAYERCODE", entitycode);
            cmd.Parameters.AddWithValue("userid", userid);

            cmd.CommandTimeout = 6000;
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


    public DataTable FillOtherPaymentBankAccountInfo(string entitycode, string refnos, string userid)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataTable EftdDt = null;
        try
        {

            //string query_main = "select a.*,c.hno hno1,c.street street1,c.loc loc1,mh.EMAIL,ALTREFNO from (SELECT ROW_NUMBER() OVER (ORDER BY REFNO) AS 'SLNO',IFSCCODE,ACCTYPEID,ACCNO,BENEFICIARY,HNO,STREET,LOC,AREACODE,NETPAYBLE,REFNO +': '+ PR_NAME REfName,STATUS,REFNO,HOSPCODE,HOSPNAME,bankcode,ALTREFNO FROM (SELECT ROW_NUMBER() OVER (ORDER BY REFNO) AS 'SLNO',bankcode,IFSCCODE,ACCTYPEID,ACCNO,BENEFICIARY,HNO,STREET,LOC,AREACODE,NETPAYBLE,PR_NAME,'VALID' STATUS,(CASE WHEN ACCNO IS NULL THEN 1 ELSE 0 END) ORDERDATA,REFNO,HOSPCODE	,ENTITYNAME HOSPNAME,ALTREFNO  FROM (SELECT a.REFNO,PR_NAME,PROVIDERCODE,HOSPCODE,ROUND(OTHER_DEDUCTION_AMT,0) NETPAYBLE,ALTREFNO FROM PATIENTINFODETAILS a,TPADETAILS b,PAYER_EFTDATA_DEDUCTION c WHERE a.REFNO=b.refno and  a.REFNO=c.refno AND CLAIMAPPAMOUNT>0 AND  TPACODE=? AND (EFTFILEID IS NULL or EFTFILEID='') and a.refno IN(" + refnos + ")) a LEFT OUTER JOIN (SELECT IFSCCODE,ACCTYPEID,ACCNO,BENEFICIARY,PROVIDERCODE,HNO ,STREET,LOC,AREACODE,ENTITYNAME,bankcode FROM PayeeTaxAccount a Left Outer Join ProviderDeductionTypeAff P On a.entitycode=P.entitycode,HSENTITY_VIEW b WHERE P.PROVIDERCODE=b.ENTITYCODE AND a.entitycode=?) b ON b.PROVIDERCODE=a.HOSPCODE)a)a LEFT OUTER JOIN MASTERBANK c ON (a.BANKCODE=c.entitycode)left outer join MASTERHOSPITAL MH on(a.HOSPCODE=mh.HOSPCODE)";
            string query_main = "select a.*,c.hno hno1,c.street street1,c.loc loc1,mh.EMAIL,ALTREFNO from (SELECT ROW_NUMBER() OVER (ORDER BY REFNO) AS 'SLNO',IFSCCODE,ACCTYPEID,ACCNO,BENEFICIARY,HNO,STREET,LOC,AREACODE,NETPAYBLE,REFNO +': '+ PR_NAME REfName,STATUS,REFNO,HOSPCODE,HOSPNAME,bankcode,ALTREFNO FROM (SELECT ROW_NUMBER() OVER (ORDER BY REFNO) AS 'SLNO',bankcode,IFSCCODE,ACCTYPEID,ACCNO,BENEFICIARY,HNO,STREET,LOC,AREACODE,NETPAYBLE,PR_NAME,'VALID' STATUS,(CASE WHEN ACCNO IS NULL THEN 1 ELSE 0 END) ORDERDATA,REFNO,HOSPCODE,ENTITYNAME HOSPNAME,ALTREFNO  ,A.DeductionType	FROM(SELECT a.REFNO,PR_NAME,PROVIDERCODE,HOSPCODE,ROUND(OTHER_DEDUCTION_AMT,0) NETPAYBLE,ALTREFNO ,TPAZONE,DeductionType FROM PATIENTINFODETAILS a,TPADETAILS b,PAYER_EFTDATA_DEDUCTION c WHERE a.REFNO=b.refno and  a.REFNO=c.refno AND CLAIMAPPAMOUNT>0 AND  TPACODE=? AND (EFTFILEID IS NULL or EFTFILEID='') and c.ALTREFNO IN(" + refnos + ") Union SELECT a.REFNO,PR_NAME,PROVIDERCODE,HOSPODE HOSPCODE,ROUND(OTHER_DEDUCTION_AMT,0) NETPAYBLE,ALTREFNO ,TPAZONE,DeductionType FROM OP_PATIENTINFODETAILS a,OP_TPADETAILS b,PAYER_EFTDATA_DEDUCTION c WHERE a.REFNO=b.refno and  a.REFNO=c.refno AND CLAIMAPPAMOUNT>0 AND  TPACODE=? AND (EFTFILEID IS NULL or EFTFILEID='') and c.ALTREFNO IN(" + refnos + ")) a LEFT OUTER JOIN (Select IFSCCODE,ACCTYPEID,ACCNO,BENEFICIARY,PROVIDERCODE,HNO ,STREET,LOC,AREACODE,ENTITYNAME,pt.BANKCODE,ZONENAME  ,pda.DeductionType,pda.entitycode From PayeeTaxAccount pt Left Outer Join ProviderDeductionTypeAff pda On pt.entitycode=pda.entitycode Left Outer Join ZoneGroupPayeeAccAff zga On zga.DeductionType=pda.DeductionType And zga.entitycode=pda.entitycode And pt.ACCNO=zga.PayeeAccountNo And pt.BANKCODE = zga.BANKCODE Left Outer Join ZONEGROUPZONEAFFILIATION zza On zza.ZONEGROUPID=zga.ZoneGroup AND zza.ENTITYCODE = pt.entitycode left outer join ZONEGROUPUSERIDAFFILIATION zu on zu.ZONEGROUPID=zza.ZONEGROUPID and zu.ENTITYCODE=zza.ENTITYCODE ,HSENTITY_VIEW b Where pda.entitycode=? And  b.ENTITYCODE=pda.ProviderCode  And pt.BANKCODE=zga.BANKCODE and zu.USERID=?) b ON b.PROVIDERCODE=a.HOSPCODE And b.ZONENAME =a.TPAZONE AND a.DeductionType = b.DeductionType)a)a LEFT OUTER JOIN MASTERBANK c ON (a.BANKCODE=c.entitycode)left outer join MASTERHOSPITAL MH on(a.HOSPCODE=mh.HOSPCODE)";
            cmd = new OleDbCommand(query_main, conn);
            cmd.Parameters.AddWithValue("vTPACODE", entitycode);
            cmd.Parameters.AddWithValue("vTPACODE", entitycode);
            cmd.Parameters.AddWithValue("vPAYERCODE", entitycode);
            cmd.Parameters.AddWithValue("userid", userid);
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

    //Added by Nithya on 5/12/2013
    public DataTable isExistsEftDeduction(DataTable dtRefNos)
    {
        SqlCommand cmd = null;
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        try
        {
            cmd = new SqlCommand("USP_isExists_EFTDEDUCTION", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            SqlParameter param = cmd.Parameters.AddWithValue("@inpAltRefNos", SqlDbType.Structured);
            param.Value = dtRefNos;

            conn1.Open();
            cmd.ExecuteNonQuery();
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);

        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (adpt != null) adpt.Dispose();
            if (cmd != null) cmd.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }


    public DataTable DeductionPaymentSearch(string entitytype, string entitycode, string userId, string refno, string name, string urnNo, string eftFileId, string eftFileName, string createdBy, string confirmBy, string tpaZone, string hospCode, string deductionType, string paymentStatus,string frmdate,string todate,string type)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;
        try
        {
            if (type == "IP")
            {
                cmd = new SqlCommand("USP_DEDUCTION_PAYMENT_SEARCH_v1", conn1);
            }
            else if (type == "OP")
            {
                cmd = new SqlCommand("USP_DEDUCTION_PAYMENT_SEARCH_v1_OP", conn1);
            }
            else if (type == "RIP")
            {
                cmd = new SqlCommand("USP_DEDUCTION_PAYMENT_SEARCH_v1_RIP", conn1);
            }
            else if (type == "ROP")
            {
                cmd = new SqlCommand("USP_DEDUCTION_PAYMENT_SEARCH_v1_ROP", conn1);
            }

            //cmd = new SqlCommand("USP_DEDUCTION_PAYMENT_SEARCH_v1", conn1);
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
          
            if (deductionType.Length > 2)
            {
                cmd.Parameters.AddWithValue("@DeductionType", deductionType);
            }
            else
            {
                cmd.Parameters.AddWithValue("@DeductionType", DBNull.Value);
            }
            
            if (paymentStatus.Length > 2)
            {
                cmd.Parameters.AddWithValue("@PaymentStatus", paymentStatus);
            }
            else
            {
                cmd.Parameters.AddWithValue("@PaymentStatus", DBNull.Value);
            }
            if (frmdate.Length > 2)
            {
                cmd.Parameters.AddWithValue("@frmdate", frmdate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@frmdate", DBNull.Value);
            }
            if (todate.Length > 2)
            {
                cmd.Parameters.AddWithValue("@todate", todate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@todate", DBNull.Value);
            }
            if (type.Length > 1)
            {
                cmd.Parameters.AddWithValue("@type", type);
            }
            else
            {
                cmd.Parameters.AddWithValue("@type", DBNull.Value);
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

    public DataTable DeductionPaymentSearch_EFT(string entitytype, string entitycode, string userId, string eftFileId, string eftFileName, string createdBy, string confirmBy)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;
        try
        {
            cmd = new SqlCommand("USP_DEDUCTION_PAYMENT_SEARCH_EFT", conn1);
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
            cmd = new SqlCommand("USP_CASHLESS_INBOX_v1", conn1);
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

    public DataTable CashLessResettlementInbox(string entitycode, string userId, string tpaZone, string hospCode)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;
        try
        {
            cmd = new SqlCommand("USP_CASHLESS_RESETTLEMENT_INBOX", conn1);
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

    public DataTable CashLessResettlementSearch(string entitytype, string entitycode, string userId, string refno, string name, string urnNo, string eftFileId, string eftFileName, string createdBy, string confirmBy, string tpaZone, string hospCode, string paymentStatus)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;
        try
        {
            cmd = new SqlCommand("USP_CASHLESS_RESETTLEMENT_SEARCH", conn1);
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

    public DataTable CashLessResettlementSearch_EFT(string entitytype, string entitycode, string userId, string eftFileId, string eftFileName, string createdBy, string confirmBy, string paymentStatus)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;
        try
        {
            cmd = new SqlCommand("USP_CASHLESS_RESETTLEMENT_SEARCH_EFT", conn1);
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

    public DataTable GeneratePaymentMis(string reportType, string entityType, string entityCode, string hospCode, string city, string tpaZone, string status, string zoneGroupAffiliation, string userId, string userrole, string fromDate, string toDate)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;
        try
        {
            cmd = new SqlCommand("USP_PAYMENT_MIS", conn1);
            cmd.CommandType = CommandType.StoredProcedure;

            if (reportType.Length > 2)
            {
                cmd.Parameters.AddWithValue("@reportType", reportType);
            }
            else
            {
                cmd.Parameters.AddWithValue("@reportType", DBNull.Value);
            }

            if (entityType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@entityType", entityType);
            }
            else
            {
                cmd.Parameters.AddWithValue("@entityType", DBNull.Value);
            }

            if (entityCode.Length > 2)
            {
                cmd.Parameters.AddWithValue("@entityCode", entityCode);
            }
            else
            {
                cmd.Parameters.AddWithValue("@entityCode", DBNull.Value);
            }

            if (hospCode.Length > 2)
            {
                cmd.Parameters.AddWithValue("@hospCode", hospCode);
            }
            else
            {
                cmd.Parameters.AddWithValue("@hospCode", DBNull.Value);
            }

            if (city.Length > 2)
            {
                cmd.Parameters.AddWithValue("@city", city);
            }
            else
            {
                cmd.Parameters.AddWithValue("@city", DBNull.Value);
            }

            if (tpaZone.Length > 3)
            {
                cmd.Parameters.AddWithValue("@tpaZone", tpaZone);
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

            if (zoneGroupAffiliation.Length > 0)
            {
                cmd.Parameters.AddWithValue("@zoneGroupAffiliation", zoneGroupAffiliation);
            }
            else
            {
                cmd.Parameters.AddWithValue("@zoneGroupAffiliation", DBNull.Value);
            }

            if (userId.Length > 3)
            {
                cmd.Parameters.AddWithValue("@userId", userId);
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

            if (fromDate.Length > 3)
            {
                cmd.Parameters.AddWithValue("@fromDate", fromDate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@fromDate", DBNull.Value);
            }

            if (toDate.Length > 3)
            {
                cmd.Parameters.AddWithValue("@toDate", toDate);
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
    #endregion
    #endregion
}
