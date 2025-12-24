using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Globalization;

/// <summary>
/// Summary description for OPEPaymentDAL
/// </summary>
public class OPEPaymentDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    SqlConnection conn1 = new SqlConnection(ConfigurationManager.ConnectionStrings["sqlConn2"].ConnectionString);
    #endregion

    #region CONSTRUCTOR
    public OPEPaymentDAL()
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
        string query_main = "";
        OleDbCommand cmd = null;
        OleDbCommand cmd1 = null;
        OleDbDataAdapter adpt = null;
        DataTable Gdt = null;
        bool flag = false;
        try
        {
            query_main = "select count(a.REFNO) from OP_CLAIMSHISTORYTABLE h, OP_PATIENTINFODETAILS a, OP_TPADETAILS b left outer join OP_PAYER_EFTDATA c on(b.refno=c.refno) where b.refno=h.refno and a.refno=h.refno and HISTORYID=1 and TPACODE=? and b.CLAIMAPPAMOUNT > 0 and b.claimstatus='APPROVED-CLAIMS HEAD' and c.EFTFILEID is null ";
            cmd = new OleDbCommand(query_main, conn);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            adpt = new OleDbDataAdapter(cmd);
            Gdt = new DataTable();
            adpt.Fill(Gdt);
            long unpaidcnt = Convert.ToInt64(Gdt.Rows[0].ItemArray.GetValue(0).ToString());

            if (unpaidcnt > 0)
            {
                cmd1 = conn.CreateCommand();
                cmd1.CommandText = "OP_PAYER_CALCEFTTAXTDS_claimhead";
                cmd1.CommandType = CommandType.StoredProcedure;
                cmd1.Parameters.AddWithValue("@entitycode", entitycode);
                cmd1.Parameters.AddWithValue("@feeetype", feetype);
                cmd1.Parameters.AddWithValue("@feeevalue", feevalue1);
                cmd1.Parameters.AddWithValue("@STEnable", STEnable);
                cmd1.CommandTimeout = 300;
                conn.Open();
                cmd1.ExecuteNonQuery();
                flag = true;
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (Gdt != null) Gdt.Dispose();
            if (cmd != null) cmd.Dispose();
            if (cmd1 != null) cmd1.Dispose();
            if (adpt != null) adpt.Dispose();
        }
        return flag;
    }

    public bool CheckSTTDSCalcClaimsHeadEnableRefNo(string entitycode, string feetype, string feevalue, double feevalue1, string STEnable, string refNo, string userid)
    {
        string query_main = "";
        OleDbCommand cmd = null;
        OleDbCommand cmd1 = null;
        OleDbDataAdapter adpt = null;
        DataTable Gdt = null;
        bool flag = false;
        try
        {
            query_main = "select count(a.REFNO) from OP_CLAIMSHISTORYTABLE h, OP_PATIENTINFODETAILS a, OP_TPADETAILS b left outer join OP_PAYER_EFTDATA c on(b.refno=c.refno) where b.refno=h.refno and a.refno=h.refno and HISTORYID=1 and TPACODE=? and b.CLAIMAPPAMOUNT > 0 and b.claimstatus='APPROVED-CLAIMS HEAD' and c.EFTFILEID is null and a.REFNO=?";
            cmd = new OleDbCommand(query_main, conn);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            cmd.Parameters.AddWithValue("@REFNO", refNo);
            adpt = new OleDbDataAdapter(cmd);
            Gdt = new DataTable();
            adpt.Fill(Gdt);
            long unpaidcnt = Convert.ToInt64(Gdt.Rows[0].ItemArray.GetValue(0).ToString());

            if (unpaidcnt > 0)
            {
                cmd1 = conn.CreateCommand();
                cmd1.CommandText = "OP_PAYER_CALCEFTTAXTDS_claimhead_REFNO";
                cmd1.CommandType = CommandType.StoredProcedure;
                cmd1.Parameters.AddWithValue("@entitycode", entitycode);
                cmd1.Parameters.AddWithValue("@feeetype", feetype);
                cmd1.Parameters.AddWithValue("@feeevalue", feevalue1);
                cmd1.Parameters.AddWithValue("@STEnable", STEnable);
                cmd1.Parameters.AddWithValue("@REFNO", refNo);
                cmd1.Parameters.AddWithValue("@userid", userid);
                cmd1.CommandTimeout = 300;
                conn.Open();
                cmd1.ExecuteNonQuery();
                flag = true;
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (Gdt != null) Gdt.Dispose();
            if (cmd != null) cmd.Dispose();
            if (cmd1 != null) cmd1.Dispose();
            if (adpt != null) adpt.Dispose();
        }
        return flag;
    }

    //public void OPClaimTDSCalculation(string entitycode, string feetype, string feevalue, double feevalue1, string STEnable, string userid)
    //{
    //    OleDbCommand cmd1 = null;
    //    try
    //    {
    //        cmd1 = conn.CreateCommand();
    //        cmd1.CommandText = "OP_PAYER_RECALC_EFTTAXTDS_NEW"; //Changes done by Nithya on 29/01/2014 //"OP_PAYER_RECALC_EFTTAXTDS"
    //        cmd1.CommandType = CommandType.StoredProcedure;
    //        cmd1.Parameters.AddWithValue("@Entitycode", entitycode);
    //        cmd1.Parameters.AddWithValue("@feeetype", feetype);
    //        cmd1.Parameters.AddWithValue("@feeevalue", feevalue1);
    //        cmd1.Parameters.AddWithValue("@STEnable", STEnable);
    //        cmd1.Parameters.AddWithValue("@userid", userid);
    //        cmd1.CommandTimeout = 300;
    //        conn.Open();
    //        cmd1.ExecuteNonQuery();
    //    }
    //    catch (Exception ex)
    //    {
    //        throw ex;
    //    }
    //    finally
    //    {
    //        if (cmd1 != null)
    //        {
    //            cmd1.Dispose();
    //        }
    //        if (conn.State != ConnectionState.Closed)
    //        {
    //            conn.Close();
    //        }
    //    }
    //}

    public void OPClaimTDSCalculation(string entitycode, string feetype, string feevalue, double feevalue1, string STEnable, string userid, string fromDate, string toDate)
    {
        OleDbCommand cmd1 = null;
        try
        {
            cmd1 = conn.CreateCommand();
            //cmd1.CommandText = "OP_PAYER_RECALC_EFTTAXTDS_NEW"; //Changes done by Nithya on 29/01/2014 //"OP_PAYER_RECALC_EFTTAXTDS"
            cmd1.CommandText = "OP_PAYER_RECALC_EFTTAXTDS_NEW_V"; // Dyamic query Changes done by vikaassh on 25/04/2022 //"OP_PAYER_RECALC_EFTTAXTDS"
            cmd1.CommandType = CommandType.StoredProcedure;
            cmd1.Parameters.AddWithValue("@Entitycode", entitycode);
            cmd1.Parameters.AddWithValue("@feeetype", feetype);
            cmd1.Parameters.AddWithValue("@feeevalue", feevalue1);
            cmd1.Parameters.AddWithValue("@STEnable", STEnable);
            cmd1.Parameters.AddWithValue("@userid", userid);
            cmd1.Parameters.AddWithValue("@fromDate", fromDate);
            cmd1.Parameters.AddWithValue("@toDate", toDate);

            cmd1.CommandTimeout = 60000;
            conn.Open();
            cmd1.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd1 != null)
            {
                cmd1.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
    }

    public DataTable FillEFTFiles(string searchquery, string query_main, string searchstr, string entitycode, string UserZoneGroupAffEnable, string userid)
    {
        OleDbDataAdapter adpt = null;
        OleDbCommand cmd = null;
        DataTable Gdt = null;
        try
        {
            // string query_main = "SELECT a.*,ROUND(TOTALAMT,0) TOTALAMT1,(CONVERT(varchar,CREATIONTIME,103)+' '+(CONVERT(varchar,CREATIONTIME,108))) CREATIONTIME1,(CONVERT(varchar,CONFIRMTIME,103)+' '+(CONVERT(varchar,CONFIRMTIME,108))) CONFIRMTIME1 FROM PAYER_EFTFILE a WHERE PAYMENTTYPE='EFT' AND PAYERCODE=? " + searchquery + condquery;
            cmd = new OleDbCommand(query_main, conn);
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
            if (UserZoneGroupAffEnable == "Y")
            {
                cmd.Parameters.AddWithValue("vuserid", userid);
            }
            adpt = new OleDbDataAdapter(cmd);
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

public void CreateEftPayment_KMB(PayerEFTFileBO ObjEFTFileBo, DataTable dt, string ipAddress, string entryType, string reqType, DataTable dtBank)
    {
        SqlCommand eftcmd = null;
        try
        {
            eftcmd = conn1.CreateCommand();
            eftcmd.CommandText = "OP_PAYER_CREATE_EFTPAYMENT_V1_KMB";
            eftcmd.CommandType = CommandType.StoredProcedure;
            SqlParameter param = eftcmd.Parameters.AddWithValue("@REFNOARRAY", SqlDbType.Structured);
            param.Value = dt;
            eftcmd.Parameters.AddWithValue("vEFTFILEID", ObjEFTFileBo.EFTRefId);
            eftcmd.Parameters.AddWithValue("vPAYERCODE", ObjEFTFileBo.PayerCode);
            eftcmd.Parameters.AddWithValue("vEFTFILE", ObjEFTFileBo.EFTFile);
            eftcmd.Parameters.AddWithValue("vTOTALAMT", ObjEFTFileBo.TotalAmt);
            eftcmd.Parameters.AddWithValue("vTOTALCOUNT", ObjEFTFileBo.TotalCount);
            eftcmd.Parameters.AddWithValue("vSTATUS", "UNPAID");
            eftcmd.Parameters.AddWithValue("vCREATEDBY", ObjEFTFileBo.CreatedBy);
            eftcmd.Parameters.AddWithValue("vIPADDRESS", ipAddress);
            eftcmd.Parameters.AddWithValue("@vEntryType", entryType);
            eftcmd.Parameters.AddWithValue("vreqType", reqType);
            SqlParameter param1 = eftcmd.Parameters.AddWithValue("@ARR_EFT_ACCOUNT", SqlDbType.Structured);
            param1.Value = dtBank;

            conn1.Open();
            eftcmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (eftcmd != null)
            {
                eftcmd.Dispose();
            }
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
    }

    public int RefnoCount(string refno)
    {
        SqlCommand cmd = null;
        int hid = 0;
        try
        {
            string Qry = "SELECT isnull(COUNT(*),0) HID FROM KMBL_Payment_Request_hist_Reprocess_Bulk with(nolock) WHERE ACTUAL_REFNO='" + refno + "'";
            cmd = new SqlCommand(Qry, conn1);
            cmd.Parameters.AddWithValue("@refno", refno);
            conn1.Open();
            hid = Convert.ToInt16(cmd.ExecuteScalar());
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return hid;
    }

    public void CreateEftPayment(PayerEFTFileBO ObjEFTFileBo, DataTable dt, string ipAddress, string entryType, string reqType, DataTable dtBank)
    {
        SqlCommand eftcmd = null;
        try
        {
            eftcmd = conn1.CreateCommand();
            //eftcmd.CommandText = "OP_PAYER_CREATE_EFTPAYMENT";
            eftcmd.CommandText = "OP_PAYER_CREATE_EFTPAYMENT_V1";
            eftcmd.CommandType = CommandType.StoredProcedure;
            SqlParameter param = eftcmd.Parameters.AddWithValue("@REFNOARRAY", SqlDbType.Structured);
            param.Value = dt;
            eftcmd.Parameters.AddWithValue("vEFTFILEID", ObjEFTFileBo.EFTRefId);
            eftcmd.Parameters.AddWithValue("vPAYERCODE", ObjEFTFileBo.PayerCode);
            eftcmd.Parameters.AddWithValue("vEFTFILE", ObjEFTFileBo.EFTFile);
            eftcmd.Parameters.AddWithValue("vTOTALAMT", ObjEFTFileBo.TotalAmt);
            eftcmd.Parameters.AddWithValue("vTOTALCOUNT", ObjEFTFileBo.TotalCount);
            eftcmd.Parameters.AddWithValue("vSTATUS", "UNPAID");
            eftcmd.Parameters.AddWithValue("vCREATEDBY", ObjEFTFileBo.CreatedBy);
            eftcmd.Parameters.AddWithValue("vIPADDRESS", ipAddress);
            eftcmd.Parameters.AddWithValue("@vEntryType", entryType);
            eftcmd.Parameters.AddWithValue("vreqType", reqType);
            SqlParameter param1 = eftcmd.Parameters.AddWithValue("@ARR_EFT_ACCOUNT", SqlDbType.Structured);
            param1.Value = dtBank;

            conn1.Open();
            eftcmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (eftcmd != null)
            {
                eftcmd.Dispose();
            }
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
    }

    public void CancelClaimPayment(string entitycode, string UserId, string Eftfileid, string confrem)
    {
        OleDbCommand cmd1 = null;
        OleDbCommand cmd = null;
        DataTable Gdt = null;
        try
        {
            string query_main = "UPDATE OP_PAYER_EFTFILE SET STATUS=?,CANCELMBY=?,CANCELTIME=SYSDATETIME(),CANCELREM=? WHERE EFTFILEID=? AND PAYERCODE=?";
            cmd = new OleDbCommand(query_main, conn);
            cmd.Parameters.AddWithValue("vSTATUS", "CANCELLED");
            cmd.Parameters.AddWithValue("vCONFIRMBY", UserId);
            cmd.Parameters.AddWithValue("vCONFIRMREM", confrem);
            cmd.Parameters.AddWithValue("vEftfileid", Eftfileid);
            cmd.Parameters.AddWithValue("vPAYERCODE", entitycode);

            string query_main1 = "update OP_payer_eftdata set PAYMENTSTATUS='CANCELLED',CANCELMBY=?,CANCELTIME=SYSDATETIME(),CANCELREM=? WHERE EFTFILEID=?";
            cmd1 = new OleDbCommand(query_main1, conn);
            cmd1.Parameters.AddWithValue("vCONFIRMBY", UserId);
            cmd1.Parameters.AddWithValue("vCONFIRMREM", confrem);
            cmd1.Parameters.AddWithValue("vEftfileid", Eftfileid);

            conn.Open();
            cmd.ExecuteNonQuery();
            cmd1.ExecuteNonQuery();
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
            if (cmd1 != null)
            {
                cmd1.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
    }

    public void ConfirmClaimPayment(string entitycode, string UserId, string Eftfileid, string EFTRefId, string confrem)
    {
        OleDbCommand cmd1 = null;
        OleDbCommand cmd = null;
        DataTable Gdt = null;
        try
        {
            string query_main = "UPDATE OP_PAYER_EFTFILE SET EFTREFID=?,STATUS=?,CONFIRMBY=?,CONFIRMTIME=SYSDATETIME(),CONFIRMREM=? WHERE EFTFILEID=? AND PAYERCODE=?";
            cmd = new OleDbCommand(query_main, conn);
            cmd.Parameters.AddWithValue("vEFTREFID", EFTRefId);
            cmd.Parameters.AddWithValue("vSTATUS", "PAID");
            cmd.Parameters.AddWithValue("vCONFIRMBY", UserId);
            cmd.Parameters.AddWithValue("vCONFIRMREM", confrem);
            cmd.Parameters.AddWithValue("vEftfileid", Eftfileid);
            cmd.Parameters.AddWithValue("vPAYERCODE", entitycode);

            string query_main1 = "update OP_payer_eftdata set BankTrnID=?,PAYMENTSTATUS='PAID',CONFIRMBY=?,CONFIRMTIME=SYSDATETIME() WHERE EFTFILEID=?";
            cmd1 = new OleDbCommand(query_main1, conn);
            cmd1.Parameters.AddWithValue("vEFTREFID", EFTRefId);
            cmd1.Parameters.AddWithValue("vCONFIRMBY", UserId);
            cmd1.Parameters.AddWithValue("vEftfileid", Eftfileid);


            conn.Open();
            cmd.ExecuteNonQuery();
            cmd1.ExecuteNonQuery();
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
            if (cmd1 != null)
            {
                cmd1.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
    }

    public DataTable EFTFileDataHistory(string eftfileid)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter Da = null;
        DataTable Dt = null;
        string sql = "";
        try
        {
            Dt = new DataTable();
            //sql = "SELECT a.REFNO,PR_NAME,TPAZONE,HOSPNAME,PR_TPAID,CLAIMSTATUS,CLAIMPROTIME,FLOOR(CLAIMAPPAMOUNT)CLAIMAPPAMOUNT,b.* FROM commonview a,(SELECT REFNO,a.EFTFILEID,FLOOR(BILLAMT)BILLAMT,STATUS,CONVERT(varchar,CREATIONTIME,103) CREATIONTIME,CONVERT(varchar,b.CONFIRMTIME,103) CONFIRMTIME,FLOOR(TOTALAMT)TOTALAMT,TOTALCOUNT FROM OP_PAYER_EFTDATA a,OP_PAYER_EFTFILE b WHERE a.EFTFILEID=b.EFTFILEID AND b.EFTFILEID=? ) b WHERE a. refno=b.refno UNION SELECT a.REFNO,PR_NAME,TPAZONE,HOSPNAME,PR_TPAID,CLAIMSTATUS,CLAIMPROTIME,FLOOR(CLAIMAPPAMOUNT)CLAIMAPPAMOUNT,b.* FROM commonview a,(SELECT REFNO,a.LASTEFTFILEID,FLOOR(BILLAMT)BILLAMT,STATUS,CONVERT(varchar,CREATIONTIME,103) CREATIONTIME,CONVERT(varchar,CONFIRMTIME,103) CONFIRMTIME,FLOOR(TOTALAMT)TOTALAMT,TOTALCOUNT FROM OP_PAYER_EFTADVANCE a,OP_PAYER_EFTFILE b WHERE a.LASTEFTFILEID=b.EFTFILEID AND b.EFTFILEID=?) b WHERE a. refno=b.refno UNION SELECT a.REFNO,PR_NAME,TPAZONE,HOSPNAME,PR_TPAID,CLAIMSTATUS,CLAIMPROTIME,FLOOR(CLAIMAPPAMOUNT)CLAIMAPPAMOUNT,b.* FROM commonview a,(SELECT REFNO,a.LASTEFTFILEID,FLOOR(BILLAMT)BILLAMT,STATUS,CONVERT(varchar,CREATIONTIME,103) CREATIONTIME,CONVERT(varchar,CONFIRMTIME,103) CONFIRMTIME,FLOOR(TOTALAMT)TOTALAMT,TOTALCOUNT FROM OP_PAYER_EFTMULTIPLE a,OP_PAYER_EFTFILE b WHERE a.LASTEFTFILEID=b.EFTFILEID AND b.EFTFILEID=?) b WHERE a.refno=b.refno";
            sql = @"SELECT a.REFNO,PR_NAME,TPAZONE,dcname HOSPNAME,PR_TPAID,CLAIMSTATUS,CLAIMPROTIME,FLOOR(CLAIMAPPAMOUNT)CLAIMAPPAMOUNT,b.* 
                    FROM OPCOMMONVIEW a,(SELECT REFNO,a.EFTFILEID,FLOOR(BILLAMT)BILLAMT,STATUS,CONVERT(varchar,CREATIONTIME,103) CREATIONTIME
                    ,CONVERT(varchar,b.CONFIRMTIME,103) CONFIRMTIME,FLOOR(TOTALAMT)TOTALAMT,TOTALCOUNT FROM OP_PAYER_EFTDATA a,OP_PAYER_EFTFILE b 
                    WHERE a.EFTFILEID=b.EFTFILEID AND b.EFTFILEID=? ) b WHERE a. refno=b.refno UNION SELECT a.REFNO,PR_NAME,TPAZONE,dcname HOSPNAME
                    ,PR_TPAID,CLAIMSTATUS,CLAIMPROTIME,FLOOR(CLAIMAPPAMOUNT)CLAIMAPPAMOUNT,b.* FROM OPCOMMONVIEW a,(SELECT REFNO,a.LASTEFTFILEID
                    ,FLOOR(BILLAMT)BILLAMT,STATUS,CONVERT(varchar,CREATIONTIME,103) CREATIONTIME,CONVERT(varchar,CONFIRMTIME,103) CONFIRMTIME
                    ,FLOOR(TOTALAMT)TOTALAMT,TOTALCOUNT FROM OP_PAYER_EFTADVANCE a,OP_PAYER_EFTFILE b WHERE a.LASTEFTFILEID=b.EFTFILEID AND b.EFTFILEID=?) b 
                    WHERE a. refno=b.refno UNION SELECT a.REFNO,PR_NAME,TPAZONE,dcname HOSPNAME,PR_TPAID,CLAIMSTATUS,CLAIMPROTIME
                    ,FLOOR(CLAIMAPPAMOUNT)CLAIMAPPAMOUNT,b.* FROM OPCOMMONVIEW a,(SELECT REFNO,a.LASTEFTFILEID,FLOOR(BILLAMT)BILLAMT,STATUS
                    ,CONVERT(varchar,CREATIONTIME,103) CREATIONTIME,CONVERT(varchar,CONFIRMTIME,103) CONFIRMTIME,FLOOR(TOTALAMT)TOTALAMT
                    ,TOTALCOUNT FROM OP_PAYER_EFTMULTIPLE a,OP_PAYER_EFTFILE b WHERE a.LASTEFTFILEID=b.EFTFILEID AND b.EFTFILEID=?) b WHERE a.refno=b.refno";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("veftfileid1", eftfileid);
            cmd.Parameters.AddWithValue("veftfileid2", eftfileid);
            cmd.Parameters.AddWithValue("veftfileid3", eftfileid);
            Da = new OleDbDataAdapter(cmd);
            Da.Fill(Dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (Da != null) Da.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return Dt;
    }

    #endregion

    #region PAYMENT FAILURE
    public DataTable FillPaymentData(string entitycode, string condquery, int ProvoiderIndex, string Provoider, string UserZoneGroupAffEnable, string UserId)
    {
        DataTable dt = null;
        OleDbDataAdapter adpt = null;
        string sql = "";
        OleDbCommand cmd = null;
        try
        {
            if (UserZoneGroupAffEnable != "Y")
            {
                sql = " select ab.REFNO,PR_NAME,ENTITYNAME,HISTORYID,CLAIMPROTIME,CLAIMAPPAMOUNT, round(yz.NETPAYABLE,0)BILLTOT,HOSPCODE,TPACODE,yz.EFTFILEID,INFORMBY, (CONVERT(varchar,INFORMTIME,103)+' '+RIGHT(CONVERT(varchar,INFORMTIME,100),7))INFORMTIME ,FAILURE_REASON,FAILURECANCELREM, FAILURE_ENTRYBY,(CONVERT(varchar,FAILURE_ENTRYBYTIME,103)+' '+RIGHT(CONVERT(varchar,FAILURE_ENTRYBYTIME,100),7))FAILURE_ENTRYBYTIME , FAILURESTATUS,'N' CHKBOX,INFORMTIME as INFORMTIME1,FAILURE_ENTRYBYTIME as FAILURE_ENTRYBYTIME1,ab.TPAZONE   from(SELECT a.REFNO,PR_NAME,DCNAME ENTITYNAME,CLAIMPROTIME,ROUND(CLAIMAPPAMOUNT,0) CLAIMAPPAMOUNT, DCCODE HOSPCODE,TPACODE,TPAZONE FROM op_patientinfodetails a,op_tpadetails c,op_hospdetails d  WHERE  a.refno=c.refno and a.refno=d.refno     AND TPACODE=?) ab  right outer join OP_PAYER_EFTFAILURE yz on(ab.refno=yz.refno) where ab.refno is not null" + condquery;
            }
            else
            {
                sql = " select z.* from (select ab.REFNO,PR_NAME,ENTITYNAME,HISTORYID,CLAIMPROTIME,CLAIMAPPAMOUNT, round(yz.NETPAYABLE,0)BILLTOT,HOSPCODE,TPACODE,yz.EFTFILEID,INFORMBY, (CONVERT(varchar,INFORMTIME,103)+' '+RIGHT(CONVERT(varchar,INFORMTIME,100),7))INFORMTIME ,FAILURE_REASON,FAILURECANCELREM, FAILURE_ENTRYBY,(CONVERT(varchar,FAILURE_ENTRYBYTIME,103)+' '+RIGHT(CONVERT(varchar,FAILURE_ENTRYBYTIME,100),7))FAILURE_ENTRYBYTIME , FAILURESTATUS,'N' CHKBOX,INFORMTIME as INFORMTIME1,FAILURE_ENTRYBYTIME as FAILURE_ENTRYBYTIME1,ab.TPAZONE  from(SELECT a.REFNO,PR_NAME,DCNAME ENTITYNAME,CLAIMPROTIME,ROUND(CLAIMAPPAMOUNT,0) CLAIMAPPAMOUNT,DCCODE HOSPCODE,TPACODE,TPAZONE FROM op_patientinfodetails a,op_tpadetails c,op_hospdetails d  WHERE  a.refno=c.refno and a.refno=d.refno AND TPACODE=?) ab  right outer join OP_PAYER_EFTFAILURE yz on(ab.refno=yz.refno) where ab.refno is not null " + condquery + " )z LEFT OUTER JOIN ZONEGROUPZONEAFFILIATION ZZ on z.TPAZONE=ZZ.ZONENAME LEFT OUTER JOIN ZONEGROUPUSERIDAFFILIATION ZU on ZZ.ZONEGROUPID=ZU.ZONEGROUPID where zu.USERID=? ";
            }
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@ventitycode", entitycode);
            if (ProvoiderIndex > 0)
            {
                cmd.Parameters.AddWithValue("HOSPCODE", Provoider);
            }
            if (UserZoneGroupAffEnable == "Y")
            {
                cmd.Parameters.AddWithValue("vUSERID", UserId);
            }

            cmd.CommandTimeout = 900;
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

    public DataTable FillSearchDetails(string entitycode, string condquery, string searchquery, string searchstr, int ProvoiderIndex, string Provoider, string UserZoneGroupAffEnable, string UserId)
    {//change 
        DataTable dt = null;
        OleDbDataAdapter adpt = null;
        OleDbCommand cmd = null;
        string sql = "";

        SqlCommand cmd1 = null;
        SqlDataAdapter adpt1 = null;

        try
        {
            //if (UserZoneGroupAffEnable != "Y")
            //{
            //    sql = "select up.refno,PR_NAME,ENTITYNAME,CLAIMPROTIME,CLAIMAPPAMOUNT,HOSPCODE,TPACODE,(case when mp.historyid is null then null else mp.historyid end )historyid,(case when mp.eftfileid is null then up.eftfileid else(CASE when mp.FAILURESTATUS='UNPAID' then up.eftfileid else mp.eftfileid end)end)eftfileid,(case when round(mp.NETPAYABLE,0) is null then round(up.BILLTOT,0) else (CASE when mp.FAILURESTATUS='UNPAID' then round(up.BILLTOT,0) else round(mp.NETPAYABLE,0) end) end)BILLTOT,(case when mp.FAILURESTATUS is null then up.FAILURESTATUS else(case when(mp.FAILURESTATUS='UNPAID') then up.FAILURESTATUS else mp.FAILURESTATUS end)end) FAILURESTATUS,(case when(mp.FAILURESTATUS='UNPAID') then '' else INFORMBY end)INFORMBY, (case when(mp.FAILURESTATUS='UNPAID') then null else CONVERT(DATETIME,INFORMTIME,103) end)INFORMTIME ,(case when(mp.FAILURESTATUS='UNPAID') then null else FAILURE_REASON end)FAILURE_REASON,(case when(mp.FAILURESTATUS='UNPAID') then '' else FAILURECANCELREM end)FAILURECANCELREM,(case when(mp.FAILURESTATUS='UNPAID') then '' else FAILURE_ENTRYBY end)FAILURE_ENTRYBY,(case when(mp.FAILURESTATUS='UNPAID') then null else CONVERT(DATETIME,FAILURE_ENTRYBYTIME,103) end)FAILURE_ENTRYBYTIME,'N' CHKBOX,FAILURE_ENTRYBYTIME as FAILURE_ENTRYBYTIME1,up.TPAZONE from  ( select mv.refno,PR_NAME,ENTITYNAME,CLAIMPROTIME,CLAIMAPPAMOUNT,HOSPCODE,TPACODE,(case when md.historyid is not null then md.historyid else mv.historyid end )historyid,(case when md.LASTEFTFILEID is not null then md.LASTEFTFILEID  else eftfileid end)eftfileid,(case when md.LASTNETPAYABLE is not null then md.LASTNETPAYABLE  else billamnt end)BILLTOT,(case when md.LASTPAYMENTSTATUS is not null then md.LASTPAYMENTSTATUS   else paymentstatus end)FAILURESTATUS,MV.TPAZONE from  (select sv.refno,PR_NAME,ENTITYNAME,historyid,CLAIMPROTIME,CLAIMAPPAMOUNT,HOSPCODE,TPACODE,(case when LASTEFTFILEID is  null then eftfileid  else LASTEFTFILEID end)eftfileid,(case when LASTNETPAYABLE is  null then netpayble  else  LASTNETPAYABLE end)billamnt,(case when LASTPAYMENTSTATUS is  null then paymentstatus  else LASTPAYMENTSTATUS end)paymentstatus,SV.TPAZONE from  ( select xy.refno,PR_NAME, ENTITYNAME,az.historyid,CLAIMPROTIME,CLAIMAPPAMOUNT,HOSPCODE,TPACODE,LASTEFTFILEID,LASTPAYABLEAMT,LASTNETPAYABLE,LASTPAYMENTSTATUS,XY.TPAZONE from  (SELECT a.REFNO,PR_NAME,DCNAME ENTITYNAME,CLAIMPROTIME,ROUND(CLAIMAPPAMOUNT,0) CLAIMAPPAMOUNT,HOSPODE HOSPCODE,TPACODE,TPAZONE FROM OP_patientinfodetails a,OP_tpadetails c,OP_hospdetails d  WHERE  a.refno=c.refno and a.refno=d.refno  AND TPACODE=? AND CLAIMAPPAMOUNT IS NOT NULL)xy  left outer join OP_PAYER_EFTADVANCE  az on (xy.refno=az.refno))sv left outer join (select refno,eftfileid,netpayble,paymentstatus from OP_PAYER_EFTDATA where eftfileid is not null)bz on  (sv.refno=bz.refno) )mv left outer join (select refno,historyid,LASTEFTFILEID,LASTNETPAYABLE,LASTPAYMENTSTATUS from OP_payer_eftmultiple) md on(mv.refno=md.refno)  )up left outer join (select refno,EFTFILEID,NETPAYABLE,FAILURESTATUS,HISTORYID,INFORMBY,INFORMTIME,FAILURE_ENTRYBY,FAILURE_ENTRYBYTIME,FAILURE_REASON,FAILURE_CANCELBY,FAILURE_CANCELTIME,FAILURECANCELREM from OP_payer_eftfailure)mp on(up.refno=mp.refno) where up.eftfileid is not null" + condquery + searchquery;
            //}
            //else
            //{
            //    //sql = "SELECT Z.* FROM(select up.refno,PR_NAME,ENTITYNAME,CLAIMPROTIME,CLAIMAPPAMOUNT,HOSPCODE,TPACODE,(case when mp.historyid is null then null else mp.historyid end )historyid,(case when mp.eftfileid is null then up.eftfileid else(CASE when mp.FAILURESTATUS='UNPAID' then up.eftfileid else mp.eftfileid end)end)eftfileid,(case when round(mp.NETPAYABLE,0) is null then round(up.BILLTOT,0) else (CASE when mp.FAILURESTATUS='UNPAID' then round(up.BILLTOT,0) else round(mp.NETPAYABLE,0) end) end)BILLTOT,(case when mp.FAILURESTATUS is null then up.FAILURESTATUS else(case when(mp.FAILURESTATUS='UNPAID') then up.FAILURESTATUS else mp.FAILURESTATUS end)end) FAILURESTATUS,(case when(mp.FAILURESTATUS='UNPAID') then '' else INFORMBY end)INFORMBY, (case when(mp.FAILURESTATUS='UNPAID') then null else CONVERT(DATETIME,INFORMTIME,103) end)INFORMTIME ,(case when(mp.FAILURESTATUS='UNPAID') then null else FAILURE_REASON end)FAILURE_REASON,(case when(mp.FAILURESTATUS='UNPAID') then '' else FAILURECANCELREM end)FAILURECANCELREM,(case when(mp.FAILURESTATUS='UNPAID') then '' else FAILURE_ENTRYBY end)FAILURE_ENTRYBY,(case when(mp.FAILURESTATUS='UNPAID') then null else CONVERT(DATETIME,FAILURE_ENTRYBYTIME,103) end)FAILURE_ENTRYBYTIME,'N' CHKBOX,FAILURE_ENTRYBYTIME as FAILURE_ENTRYBYTIME1,up.TPAZONE from  ( select mv.refno,PR_NAME,ENTITYNAME,CLAIMPROTIME,CLAIMAPPAMOUNT,HOSPCODE,TPACODE,(case when md.historyid is not null then md.historyid else mv.historyid end )historyid,(case when md.LASTEFTFILEID is not null then md.LASTEFTFILEID  else eftfileid end)eftfileid,(case when md.LASTNETPAYABLE is not null then md.LASTNETPAYABLE  else billamnt end)BILLTOT,(case when md.LASTPAYMENTSTATUS is not null then md.LASTPAYMENTSTATUS   else paymentstatus end)FAILURESTATUS,MV.TPAZONE from  (select sv.refno,PR_NAME,ENTITYNAME,historyid,CLAIMPROTIME,CLAIMAPPAMOUNT,HOSPCODE,TPACODE,(case when LASTEFTFILEID is  null then eftfileid  else LASTEFTFILEID end)eftfileid,(case when LASTNETPAYABLE is  null then netpayble  else  LASTNETPAYABLE end)billamnt,(case when LASTPAYMENTSTATUS is  null then paymentstatus  else LASTPAYMENTSTATUS end)paymentstatus,SV.TPAZONE from  ( select xy.refno,PR_NAME, ENTITYNAME,az.historyid,CLAIMPROTIME,CLAIMAPPAMOUNT,HOSPCODE,TPACODE,LASTEFTFILEID,LASTPAYABLEAMT,LASTNETPAYABLE,LASTPAYMENTSTATUS,XY.TPAZONE from  (SELECT a.REFNO,PR_NAME,HOSPNAME ENTITYNAME,CLAIMPROTIME,ROUND(CLAIMAPPAMOUNT,0) CLAIMAPPAMOUNT,HOSPCODE,TPACODE,TPAZONE FROM OP_patientinfodetails a,OP_tpadetails c,OP_hospdetails d  WHERE  a.refno=c.refno and a.refno=d.refno  AND TPACODE=? AND CLAIMAPPAMOUNT IS NOT NULL)xy  left outer join OP_PAYER_EFTADVANCE  az on (xy.refno=az.refno))sv left outer join (select refno,eftfileid,netpayble,paymentstatus from OP_PAYER_EFTDATA where eftfileid is not null)bz on  (sv.refno=bz.refno) )mv left outer join (select refno,historyid,LASTEFTFILEID,LASTNETPAYABLE,LASTPAYMENTSTATUS from OP_payer_eftmultiple) md on(mv.refno=md.refno)  )up left outer join (select refno,EFTFILEID,NETPAYABLE,FAILURESTATUS,HISTORYID,INFORMBY,INFORMTIME,FAILURE_ENTRYBY,FAILURE_ENTRYBYTIME,FAILURE_REASON,FAILURE_CANCELBY,FAILURE_CANCELTIME,FAILURECANCELREM from OP_payer_eftfailure)mp on(up.refno=mp.refno) where up.eftfileid is not null" + condquery + searchquery + " )Z LEFT OUTER JOIN ZONEGROUPZONEAFFILIATION ZZ on z.TPAZONE=ZZ.ZONENAME LEFT OUTER JOIN ZONEGROUPUSERIDAFFILIATION ZU on ZZ.ZONEGROUPID=ZU.ZONEGROUPID where zu.USERID=? order by CLAIMPROTIME desc";
            //    sql =@"SELECT Z.* FROM(select up.refno,PR_NAME,ENTITYNAME,CLAIMPROTIME,CLAIMAPPAMOUNT,hospcode,TPACODE,(case when mp.historyid is null then null else mp.historyid end )historyid,(case when mp.eftfileid is null then up.eftfileid else(CASE when mp.FAILURESTATUS='UNPAID' then up.eftfileid else mp.eftfileid end)end)eftfileid,(case when round(mp.NETPAYABLE,0) is null then round(up.BILLTOT,0) else (CASE when mp.FAILURESTATUS='UNPAID' then round(up.BILLTOT,0) else round(mp.NETPAYABLE,0) end) end)BILLTOT,(case when mp.FAILURESTATUS is null then up.FAILURESTATUS else(case when(mp.FAILURESTATUS='UNPAID') then up.FAILURESTATUS else mp.FAILURESTATUS end)end) FAILURESTATUS,(case when(mp.FAILURESTATUS='UNPAID') then '' else INFORMBY end)INFORMBY, (case when(mp.FAILURESTATUS='UNPAID') then null else CONVERT(DATETIME,INFORMTIME,103) end)INFORMTIME ,(case when(mp.FAILURESTATUS='UNPAID') then null else FAILURE_REASON end)FAILURE_REASON,(case when(mp.FAILURESTATUS='UNPAID') then '' else FAILURECANCELREM end)FAILURECANCELREM,(case when(mp.FAILURESTATUS='UNPAID') then '' else FAILURE_ENTRYBY end)FAILURE_ENTRYBY,(case when(mp.FAILURESTATUS='UNPAID') then null else CONVERT(DATETIME,FAILURE_ENTRYBYTIME,103) end)FAILURE_ENTRYBYTIME,'N' CHKBOX,FAILURE_ENTRYBYTIME as FAILURE_ENTRYBYTIME1,up.TPAZONE from  ( select mv.refno,PR_NAME,ENTITYNAME,CLAIMPROTIME,CLAIMAPPAMOUNT,HOSPCODE,TPACODE,(case when md.historyid is not null then md.historyid else mv.historyid end )historyid,(case when md.LASTEFTFILEID is not null then md.LASTEFTFILEID  else eftfileid end)eftfileid,(case when md.LASTNETPAYABLE is not null then md.LASTNETPAYABLE  else billamnt end)BILLTOT,(case when md.LASTPAYMENTSTATUS is not null then md.LASTPAYMENTSTATUS   else paymentstatus end)FAILURESTATUS,MV.TPAZONE from  (select sv.refno,PR_NAME,ENTITYNAME,historyid,CLAIMPROTIME,CLAIMAPPAMOUNT,HOSPCODE,TPACODE,(case when LASTEFTFILEID is  null then eftfileid  else LASTEFTFILEID end)eftfileid,(case when LASTNETPAYABLE is  null then netpayble  else  LASTNETPAYABLE end)billamnt,(case when LASTPAYMENTSTATUS is  null then paymentstatus  else LASTPAYMENTSTATUS end)paymentstatus,SV.TPAZONE from  ( select xy.refno,PR_NAME, ENTITYNAME,az.historyid,CLAIMPROTIME,CLAIMAPPAMOUNT,HOSPCODE,TPACODE,LASTEFTFILEID,LASTPAYABLEAMT,LASTNETPAYABLE,LASTPAYMENTSTATUS,XY.TPAZONE from  (SELECT a.REFNO,PR_NAME,DCNAME ENTITYNAME,CLAIMPROTIME,ROUND(CLAIMAPPAMOUNT,0) CLAIMAPPAMOUNT,DCCODE HOSPCODE,TPACODE,TPAZONE FROM OP_PATIENTINFODETAILS a,OP_TPADETAILS c,OP_HOSPDETAILS d  WHERE  a.refno=c.refno and a.refno=d.refno  AND TPACODE=? AND CLAIMAPPAMOUNT IS NOT NULL)xy left outer join OP_PAYER_EFTADVANCE  az on (xy.refno=az.refno))sv left outer join (select refno,eftfileid,netpayble,paymentstatus from OP_PAYER_EFTDATA where eftfileid is not null)bz on  (sv.refno=bz.refno) )mv left outer join (select refno,historyid,LASTEFTFILEID,LASTNETPAYABLE,LASTPAYMENTSTATUS from OP_payer_eftmultiple) md on(mv.refno=md.refno)  )up left outer join (select refno,EFTFILEID,NETPAYABLE,FAILURESTATUS,HISTORYID,INFORMBY,INFORMTIME,FAILURE_ENTRYBY,FAILURE_ENTRYBYTIME,FAILURE_REASON,FAILURE_CANCELBY,FAILURE_CANCELTIME,FAILURECANCELREM from OP_payer_eftfailure)mp on(up.refno=mp.refno) where up.eftfileid is not null "+ condquery + searchquery + "  )Z LEFT OUTER JOIN ZONEGROUPZONEAFFILIATION ZZ on z.TPAZONE=ZZ.ZONENAME LEFT OUTER JOIN ZONEGROUPUSERIDAFFILIATION ZU on ZZ.ZONEGROUPID=ZU.ZONEGROUPID where zu.USERID=? order by CLAIMPROTIME desc";
            //}
            //cmd = new OleDbCommand(sql, conn);
            //cmd.Parameters.AddWithValue("ventitycode", entitycode);
            //if (ProvoiderIndex > 0)
            //{
            //    cmd.Parameters.AddWithValue("vHOSPCODE", Provoider);
            //}
            //if (searchquery.Length > 2)
            //{
            //    cmd.Parameters.AddWithValue("vsearchstr1", searchstr);
            //    cmd.Parameters.AddWithValue("vsearchstr2", searchstr);
            //    cmd.Parameters.AddWithValue("vsearchstr3", searchstr);
            //    cmd.Parameters.AddWithValue("vsearchstr4", searchstr);
            //}
            //if (UserZoneGroupAffEnable == "Y")
            //{
            //    cmd.Parameters.AddWithValue("vUSERID", UserId);
            //}
            //adpt = new OleDbDataAdapter(cmd);
            //dt = new DataTable();
            //adpt.Fill(dt);

            cmd1 = new SqlCommand("USP_CASHLESS_EFTFAILURE_SEARCH_op", conn1);
            cmd1.CommandType = CommandType.StoredProcedure;
            cmd1.Parameters.AddWithValue("@EntityCode", entitycode);
            cmd1.Parameters.AddWithValue("@UserId", UserId);

            if (searchstr.Length > 3)
            {
                cmd1.Parameters.AddWithValue("@RefNo", searchstr);
            }
            else
            {
                cmd1.Parameters.AddWithValue("@RefNo", DBNull.Value);
            }

            if (Provoider.Length == 0 || Provoider == "0")
            {
                cmd1.Parameters.AddWithValue("@Name", DBNull.Value);
            }
            else
            {
                cmd1.Parameters.AddWithValue("@Name", Provoider);
            }
            cmd1.CommandTimeout = 9000;
            adpt1 = new SqlDataAdapter(cmd1);
            dt = new DataTable();
            adpt1.Fill(dt);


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

    public DataTable LoadPayerFailureData(string refno)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter Da = null;
        DataTable Dt = null;
        string sql = "";
        try
        {
            Dt = new DataTable();
            sql = "select * from OP_PAYER_EFTFAILURE where refno=?";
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

    public void UpdateEFTDetails(string EFT, string CanceledBy, string Remarks, string refno)
    {
        OleDbCommand cmd = null;
        string sql = "";
        try
        {
            if (EFT == "EFT5")
            {
                sql = "update OP_PAYER_EFTFAILURE set FAILURE_CANCELBY=?,FAILURE_CANCELTIME=SYSDATETIME(),FAILURECANCELREM=?,FAILURESTATUS=?, FAILURE_CANCELBY5=?,FAILURE_CANCELTIME5=SYSDATETIME(),FAILURECANCELREM5=?,FAILURESTATUS5=?  where refno=?";
            }
            else if (EFT == "EFT4")
            {
                sql = " update OP_PAYER_EFTFAILURE set FAILURE_CANCELBY=?,FAILURE_CANCELTIME=SYSDATETIME(),FAILURECANCELREM=?,FAILURESTATUS=?, FAILURE_CANCELBY4=?,FAILURE_CANCELTIME4=SYSDATETIME(),FAILURECANCELREM4=?,FAILURESTATUS4=?  where refno=? ";
            }
            else if (EFT == "EFT3")
            {
                sql = "update OP_PAYER_EFTFAILURE set FAILURE_CANCELBY=?,FAILURE_CANCELTIME=SYSDATETIME(),FAILURECANCELREM=?,FAILURESTATUS=?, FAILURE_CANCELBY3=?,FAILURE_CANCELTIME3=SYSDATETIME(),FAILURECANCELREM3=?,FAILURESTATUS3=?  where refno=? ";
            }
            else if (EFT == "EFT2")
            {
                sql = "update OP_PAYER_EFTFAILURE set FAILURE_CANCELBY=?,FAILURE_CANCELTIME=SYSDATETIME(),FAILURECANCELREM=?,FAILURESTATUS=?, FAILURE_CANCELBY2=?,FAILURE_CANCELTIME2=SYSDATETIME(),FAILURECANCELREM2=?,FAILURESTATUS2=?  where refno=?";
            }
            else if (EFT == "EFT1")
            {
                sql = " update OP_PAYER_EFTFAILURE set FAILURE_CANCELBY=?,FAILURE_CANCELTIME=SYSDATETIME(),FAILURECANCELREM=?,FAILURESTATUS=?, FAILURE_CANCELBY1=?,FAILURE_CANCELTIME1=SYSDATETIME(),FAILURECANCELREM1=?,FAILURESTATUS1=?  where refno=? ";
            }
            string EftStatus = "CANCELLED";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("vFAILURE_CANCELBY", CanceledBy);
            cmd.Parameters.AddWithValue("vFAILURECANCELREM", Remarks);
            cmd.Parameters.AddWithValue("vFAILURESTATUS", EftStatus);
            cmd.Parameters.AddWithValue("vFAILURE_CANCELBY1", CanceledBy);
            cmd.Parameters.AddWithValue("vFAILURECANCELREM1", Remarks);
            cmd.Parameters.AddWithValue("vFAILURESTATUS1", EftStatus);
            cmd.Parameters.AddWithValue("vrefno", refno);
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

    public DataTable EFTMultipleCount(string refno)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter Da = null;
        DataTable Dt = null;
        string sql = "";
        try
        {
            Dt = new DataTable();
            sql = "select * from OP_PAYER_EFTMULTIPLE where refno=?";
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

    public DataTable EFTDataCount(string refno)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter Da = null;
        DataTable Dt = null;
        string sql = "";
        try
        {
            Dt = new DataTable();
            sql = "  select * from OP_payer_eftdata where refno=? ";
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

    public DataTable EFTAdvanceCount(string refno)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter Da = null;
        DataTable Dt = null;
        string sql = "";
        try
        {
            Dt = new DataTable();
            sql = " select * from OP_PAYER_EFTADVANCE where refno=?";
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

    public void UpdateNETDetails(string NET, string refno, string eftstatus)
    {
        OleDbCommand cmd = null;
        string sql = "";
        try
        {
            if (eftstatus == "PAID")
            {
                if (NET == "NET5")
                {
                    sql = "update OP_PAYER_EFTMULTIPLE set PAYMENTSTATUS5=?,lastpaymentstatus=?,TOTALPAID=(TOTALPAID+PAYABLEAMT5),TOTALST=(TOTALST+ST5),TOTALTDS=(TOTALTDS+TDS5),TOTALNETPAYABLE=(TOTALNETPAYABLE+NETPAYABLE5) where refno=? ";
                }
                else if (NET == "NET4")
                {
                    sql = "update OP_PAYER_EFTMULTIPLE set PAYMENTSTATUS4=?,lastpaymentstatus=?,TOTALPAID=(TOTALPAID+PAYABLEAMT4),TOTALST=(TOTALST+ST4),TOTALTDS=(TOTALTDS+TDS4),TOTALNETPAYABLE=(TOTALNETPAYABLE+NETPAYABLE4) where refno=?";
                }
                else if (NET == "NET3")
                {
                    sql = "update OP_PAYER_EFTMULTIPLE set PAYMENTSTATUS3=?,lastpaymentstatus=?,TOTALPAID=(TOTALPAID+PAYABLEAMT3),TOTALST=(TOTALST+ST3),TOTALTDS=(TOTALTDS+TDS3),TOTALNETPAYABLE=(TOTALNETPAYABLE+NETPAYABLE3) where refno=?";
                }
                else if (NET == "NET2")
                {
                    sql = "update OP_PAYER_EFTMULTIPLE set PAYMENTSTATUS2=?,lastpaymentstatus=?,TOTALPAID=(TOTALPAID+PAYABLEAMT2),TOTALST=(TOTALST+ST2),TOTALTDS=(TOTALTDS+TDS2),TOTALNETPAYABLE=(TOTALNETPAYABLE+NETPAYABLE2) where refno=?";
                }
                else if (NET == "NET1")
                {
                    sql = " update OP_PAYER_EFTMULTIPLE set PAYMENTSTATUS1=?,lastpaymentstatus=?,TOTALPAID=(TOTALPAID+PAYABLEAMT1),TOTALST=(TOTALST+ST1),TOTALTDS=(TOTALTDS+TDS1),TOTALNETPAYABLE=(TOTALNETPAYABLE+NETPAYABLE1) where refno=?";
                }

            }
            else
            {
                if (NET == "NET5")
                {
                    sql = "update OP_PAYER_EFTMULTIPLE set PAYMENTSTATUS5=?,lastpaymentstatus=?,TOTALST=(TOTALST+ST5),TOTALTDS=(TOTALTDS+TDS5),TOTALNETPAYABLE=(TOTALNETPAYABLE+NETPAYABLE5) where refno=?";
                }
                else if (NET == "NET4")
                {
                    sql = " update OP_PAYER_EFTMULTIPLE set PAYMENTSTATUS4=?,lastpaymentstatus=?,TOTALST=(TOTALST+ST4),TOTALTDS=(TOTALTDS+TDS4),TOTALNETPAYABLE=(TOTALNETPAYABLE+NETPAYABLE4) where refno=? ";
                }
                else if (NET == "NET3")
                {
                    sql = "update OP_PAYER_EFTMULTIPLE set PAYMENTSTATUS3=?,lastpaymentstatus=?,TOTALST=(TOTALST+ST3),TOTALTDS=(TOTALTDS+TDS3),TOTALNETPAYABLE=(TOTALNETPAYABLE+NETPAYABLE3) where refno=? ";
                }
                else if (NET == "NET2")
                {
                    sql = "update OP_PAYER_EFTMULTIPLE set PAYMENTSTATUS2=?,lastpaymentstatus=?,TOTALST=(TOTALST+ST2),TOTALTDS=(TOTALTDS+TDS2),TOTALNETPAYABLE=(TOTALNETPAYABLE+NETPAYABLE2) where refno=? ";
                }
                else if (NET == "NET1")
                {
                    sql = " update OP_PAYER_EFTMULTIPLE set PAYMENTSTATUS1=?,lastpaymentstatus=?,TOTALST=(TOTALST+ST1),TOTALTDS=(TOTALTDS+TDS1),TOTALNETPAYABLE=(TOTALNETPAYABLE+NETPAYABLE1) where refno=? ";
                }

            }
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("vPAYMENTSTATUS", eftstatus);
            cmd.Parameters.AddWithValue("vlastpaymentstatus", eftstatus);
            cmd.Parameters.AddWithValue("vrefno", refno);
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

    public void UpdateEFTdataCount(string EFTid, string eftstatus, string refno)
    {
        OleDbCommand cmd = null;
        string sql = "";
        try
        {
            sql = "update OP_payer_eftdata set eftfileid=?,PAYMENTSTATUS=? where refno=? ";
            string EftStatus = "CANCELLED";
            cmd = new OleDbCommand(sql, conn);
            //cmd.Parameters.AddWithValue("veftfileid", EFTid);
            if (EFTid.Trim().Length == 0)
            {
                cmd.Parameters.AddWithValue("veftfileid", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("veftfileid", EFTid);
            }
            cmd.Parameters.AddWithValue("veftfileid", eftstatus);
            cmd.Parameters.AddWithValue("vrefno", refno);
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

    public void UpdateAdvanceDetails(string ADV, string EFTid, string eftstatus, string refno)
    {
        OleDbCommand cmd = null;
        string sql = "";
        try
        {
            if (eftstatus == "PAID")
            {
                if (ADV == "ADV5")
                {
                    sql = "update OP_PAYER_EFTADVANCE set ADVSTATUS5=?,LASTPAYMENTSTATUS=?,TOTALPAID=(TOTALPAID+NETPAYABLE5),TOTALST=(TOTALST+ST5),TOTALTDS=(TOTALTDS+TDS5),TOTALNETPAYABLE=(TOTALNETPAYABLE+NETPAYABLE5) where refno=? ";
                }
                else if (ADV == "ADV4")
                {
                    sql = "update OP_PAYER_EFTADVANCE set ADVSTATUS4=?,LASTPAYMENTSTATUS=?,TOTALPAID=(TOTALPAID+NETPAYABLE4),TOTALST=(TOTALST+ST4),TOTALTDS=(TOTALTDS+TDS4),TOTALNETPAYABLE=(TOTALNETPAYABLE+NETPAYABLE4) where refno=? ";
                }
                else if (ADV == "ADV3")
                {
                    sql = "update OP_PAYER_EFTADVANCE set ADVSTATUS3=?,LASTPAYMENTSTATUS=?,TOTALPAID=(TOTALPAID+NETPAYABLE3),TOTALST=(TOTALST+ST3),TOTALTDS=(TOTALTDS+TDS3),TOTALNETPAYABLE=(TOTALNETPAYABLE+NETPAYABLE3) where refno=? ";
                }
                else if (ADV == "ADV2")
                {
                    sql = " update OP_PAYER_EFTADVANCE set ADVSTATUS2=?,LASTPAYMENTSTATUS=?,TOTALPAID=(TOTALPAID+NETPAYABLE2),TOTALST=(TOTALST+ST2),TOTALTDS=(TOTALTDS+TDS2),TOTALNETPAYABLE=(TOTALNETPAYABLE+NETPAYABLE2) where refno=?";
                }
                else if (ADV == "ADV1")
                {
                    sql = "update OP_PAYER_EFTADVANCE set ADVSTATUS1=?,LASTPAYMENTSTATUS=?,TOTALPAID=(TOTALPAID+NETPAYABLE1),TOTALST=(TOTALST+ST1),TOTALTDS=(TOTALTDS+TDS1),TOTALNETPAYABLE=(TOTALNETPAYABLE+NETPAYABLE1) where refno=?";
                }
            }
            else
            {
                if (ADV == "ADV5")
                {
                    sql = " update OP_PAYER_EFTADVANCE set ADVSTATUS5=?,LASTPAYMENTSTATUS=?,TOTALST=(TOTALST+ST5),TOTALTDS=(TOTALTDS+TDS5),TOTALNETPAYABLE=(TOTALNETPAYABLE+NETPAYABLE5) where refno=?";
                }
                else if (ADV == "ADV4")
                {
                    sql = "  update OP_PAYER_EFTADVANCE set ADVSTATUS4=?,LASTPAYMENTSTATUS=?,TOTALST=(TOTALST+ST4),TOTALTDS=(TOTALTDS+TDS4),TOTALNETPAYABLE=(TOTALNETPAYABLE+NETPAYABLE4) where refno=?";
                }
                else if (ADV == "ADV3")
                {
                    sql = "update OP_PAYER_EFTADVANCE set ADVSTATUS3=?,LASTPAYMENTSTATUS=?,TOTALST=(TOTALST+ST3),TOTALTDS=(TOTALTDS+TDS3),TOTALNETPAYABLE=(TOTALNETPAYABLE+NETPAYABLE3) where refno=?";
                }
                else if (ADV == "ADV2")
                {
                    sql = " update OP_PAYER_EFTADVANCE set ADVSTATUS2=?,LASTPAYMENTSTATUS=?,TOTALST=(TOTALST+ST2),TOTALTDS=(TOTALTDS+TDS2),TOTALNETPAYABLE=(TOTALNETPAYABLE+NETPAYABLE2) where refno=?";
                }
                else if (ADV == "ADV1")
                {
                    sql = " update OP_PAYER_EFTADVANCE set ADVSTATUS1=?,LASTPAYMENTSTATUS=?,TOTALST=(TOTALST+ST1),TOTALTDS=(TOTALTDS+TDS1),TOTALNETPAYABLE=(TOTALNETPAYABLE+NETPAYABLE1) where refno=?";
                }

            }
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("veftfileid", EFTid);
            cmd.Parameters.AddWithValue("veftfileid", eftstatus);
            cmd.Parameters.AddWithValue("vrefno", refno);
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

    public void UpdateConfirmEFTDetails(string EFT, EPaymentFailureBO FailureBO, string FnStatus, string Hospcode)
    {
        OleDbCommand cmd = null;
        string sql = "";
        try
        {
            if (FnStatus == "Update")
            {
                if (EFT == "EFT1")
                {
                    sql = "update OP_PAYER_EFTFAILURE set HISTORYID=HISTORYID+1,EFTFILEID=?,NETPAYABLE=?,INFORMBY=?,INFORMTIME=CONVERT(DATETIME,?,103),FAILURE_ENTRYBY=?,FAILURE_ENTRYBYTIME=SYSDATETIME(),FAILURE_REASON=?,FAILURESTATUS=?, EFTFILEID1=?,NETPAYABLE1=?,INFORMBY1=?,INFORMTIME1=CONVERT(DATETIME,?,103),FAILURE_ENTRYBY1=?,FAILURE_ENTRYBYTIME1=SYSDATETIME(),FAILURE_REASON1=?,FAILURESTATUS1=? where refno=? ";
                }
                else if (EFT == "EFT2")
                {
                    sql = "update OP_PAYER_EFTFAILURE set HISTORYID=HISTORYID+1,EFTFILEID=?,NETPAYABLE=?,INFORMBY=?,INFORMTIME=CONVERT(DATETIME,?,103),FAILURE_ENTRYBY=?,FAILURE_ENTRYBYTIME=SYSDATETIME(),FAILURE_REASON=?,FAILURESTATUS=?, EFTFILEID2=?,NETPAYABLE2=?,INFORMBY2=?,INFORMTIME2=CONVERT(DATETIME,?,103),FAILURE_ENTRYBY2=?,FAILURE_ENTRYBYTIME2=SYSDATETIME(),FAILURE_REASON2=?,FAILURESTATUS2=? where refno=? ";
                }
                else if (EFT == "EFT3")
                {
                    sql = "update OP_PAYER_EFTFAILURE set HISTORYID=HISTORYID+1,EFTFILEID=?,NETPAYABLE=?,INFORMBY=?,INFORMTIME=CONVERT(DATETIME,?,103),FAILURE_ENTRYBY=?,FAILURE_ENTRYBYTIME=SYSDATETIME(),FAILURE_REASON=?,FAILURESTATUS=?, EFTFILEID3=?,NETPAYABLE3=?,INFORMBY3=?,INFORMTIME3=CONVERT(DATETIME,?,103),FAILURE_ENTRYBY3=?,FAILURE_ENTRYBYTIME3=SYSDATETIME(),FAILURE_REASON3=?,FAILURESTATUS3=? where refno=? ";
                }
                else if (EFT == "EFT4")
                {
                    sql = "update OP_PAYER_EFTFAILURE set HISTORYID=HISTORYID+1,EFTFILEID=?,NETPAYABLE=?,INFORMBY=?,INFORMTIME=CONVERT(DATETIME,?,103),FAILURE_ENTRYBY=?,FAILURE_ENTRYBYTIME=SYSDATETIME(),FAILURE_REASON=?,FAILURESTATUS=?, EFTFILEID4=?,NETPAYABLE4=?,INFORMBY4=?,INFORMTIME4=CONVERT(DATETIME,?,103),FAILURE_ENTRYBY4=?,FAILURE_ENTRYBYTIME4=SYSDATETIME(),FAILURE_REASON4=?,FAILURESTATUS4=? where refno=? ";
                }
                else if (EFT == "EFT5")
                {
                    sql = "update OP_PAYER_EFTFAILURE set HISTORYID=HISTORYID+1,EFTFILEID=?,NETPAYABLE=?,INFORMBY=?,INFORMTIME=CONVERT(DATETIME,?,103),FAILURE_ENTRYBY=?,FAILURE_ENTRYBYTIME=SYSDATETIME(),FAILURE_REASON=?,FAILURESTATUS=?, EFTFILEID5=?,NETPAYABLE5=?,INFORMBY5=?,INFORMTIME5=CONVERT(DATETIME,?,103),FAILURE_ENTRYBY5=?,FAILURE_ENTRYBYTIME5=SYSDATETIME(),FAILURE_REASON5=?,FAILURESTATUS5=? where refno=? ";
                }
                cmd = new OleDbCommand(sql, conn);
                cmd.Parameters.AddWithValue("vEFTFILEID", FailureBO.Eftfileid);
                cmd.Parameters.AddWithValue("vNETPAYABLE", FailureBO.Netpayable);
                cmd.Parameters.AddWithValue("vINFORMBY", FailureBO.Informby);
                cmd.Parameters.AddWithValue("vINFORMTIME", FailureBO.Informtime);
                cmd.Parameters.AddWithValue("vFAILURE_ENTRYBY", FailureBO.Failureentryby);
                cmd.Parameters.AddWithValue("vFAILURE_REASON", FailureBO.Failurereason);
                cmd.Parameters.AddWithValue("vFAILURESTATUS", FailureBO.Failurestatus);
                cmd.Parameters.AddWithValue("vEFTFILEID2", FailureBO.Eftfileid2);
                cmd.Parameters.AddWithValue("vNETPAYABLE2", FailureBO.Netpayable2);
                cmd.Parameters.AddWithValue("vINFORMBY2", FailureBO.Informby2);
                cmd.Parameters.AddWithValue("vINFORMTIME2", FailureBO.Informtime2);
                cmd.Parameters.AddWithValue("vFAILURE_ENTRYBY2", FailureBO.Failureentryby2);
                cmd.Parameters.AddWithValue("vFAILURE_REASON2", FailureBO.Failurereason2);
                cmd.Parameters.AddWithValue("vFAILURESTATUS2", FailureBO.Failurestatus2);
                cmd.Parameters.AddWithValue("vrefno", FailureBO.Refno);
                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
            }
            else if (FnStatus == "Insert")
            {
                sql = "insert into OP_PAYER_EFTFAILURE(REFNO,PROVIDERCODE,BILLAMT,HISTORYID,EFTSTATUS,EFTFILEID,NETPAYABLE,INFORMBY,INFORMTIME,FAILURE_ENTRYBY,FAILURE_ENTRYBYTIME,FAILURE_REASON,FAILURESTATUS,EFTFILEID1,NETPAYABLE1,INFORMBY1,INFORMTIME1,FAILURE_ENTRYBY1,FAILURE_ENTRYBYTIME1,FAILURE_REASON1,FAILURESTATUS1) values(?,?,?,?,?,?,?,?,CONVERT(datetime,?,103),?,SYSDATETIME(),?,?,?,?,?,CONVERT(datetime,?,103),?,SYSDATETIME(),?,?)";
                cmd = new OleDbCommand(sql, conn);
                cmd.Parameters.AddWithValue("vrefno", FailureBO.Refno);
                cmd.Parameters.AddWithValue("vhospcode", Hospcode);
                cmd.Parameters.AddWithValue("vBILLAMT", FailureBO.Billamt);
                cmd.Parameters.AddWithValue("vHistoryID", FailureBO.Historyid);
                cmd.Parameters.AddWithValue("vEFTSTATUS", FailureBO.Eftstatus);
                cmd.Parameters.AddWithValue("vEFTFILEID", FailureBO.Eftfileid);
                cmd.Parameters.AddWithValue("vNETPAYABLE", FailureBO.Netpayable);
                cmd.Parameters.AddWithValue("vINFORMBY", FailureBO.Informby);
                cmd.Parameters.AddWithValue("vINFORMTIME", FailureBO.Informtime);
                cmd.Parameters.AddWithValue("vFAILURE_ENTRYBY", FailureBO.Failureentryby);
                cmd.Parameters.AddWithValue("vFAILURE_REASON", FailureBO.Failurereason);
                cmd.Parameters.AddWithValue("vFAILURESTATUS", FailureBO.Failurestatus);
                cmd.Parameters.AddWithValue("vEFTFILEID2", FailureBO.Eftfileid1);
                cmd.Parameters.AddWithValue("vNETPAYABLE2", FailureBO.Netpayable2);
                cmd.Parameters.AddWithValue("vINFORMBY2", FailureBO.Informby2);
                cmd.Parameters.AddWithValue("vINFORMTIME2", FailureBO.Informtime2);
                cmd.Parameters.AddWithValue("vFAILURE_ENTRYBY2", FailureBO.Failureentryby1);
                cmd.Parameters.AddWithValue("vFAILURE_REASON2", FailureBO.Failurereason1);
                cmd.Parameters.AddWithValue("vFAILURESTATUS2", FailureBO.Failurestatus2);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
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

    public void UpdateConfirmNETDetails(string NET, string refno, string eftstatus)
    {
        OleDbCommand cmd = null;
        string sql = "";
        string paymentstatus = "CANCELLED";
        try
        {
            if (eftstatus == "PAID")
            {
                if (NET == "NET5")
                {
                    sql = "update OP_PAYER_EFTMULTIPLE set PAYMENTSTATUS5=?,lastpaymentstatus=?,TOTALPAID=(TOTALPAID-LASTPAYABLEAMT),TOTALST=(TOTALST-LASTST),TOTALTDS=(TOTALTDS-LASTTDS),TOTALNETPAYABLE=(TOTALNETPAYABLE-LASTNETPAYABLE) where refno=? ";
                }
                else if (NET == "NET4")
                {
                    sql = " update OP_PAYER_EFTMULTIPLE set PAYMENTSTATUS4=?,lastpaymentstatus=?,TOTALPAID=(TOTALPAID-LASTPAYABLEAMT),TOTALST=(TOTALST-LASTST),TOTALTDS=(TOTALTDS-LASTTDS),TOTALNETPAYABLE=(TOTALNETPAYABLE-LASTNETPAYABLE) where refno=? ";
                }
                else if (NET == "NET3")
                {
                    sql = "update OP_PAYER_EFTMULTIPLE set PAYMENTSTATUS3=?,lastpaymentstatus=?,TOTALPAID=(TOTALPAID-LASTPAYABLEAMT),TOTALST=(TOTALST-LASTST),TOTALTDS=(TOTALTDS-LASTTDS),TOTALNETPAYABLE=(TOTALNETPAYABLE-LASTNETPAYABLE) where refno=? ";
                }
                else if (NET == "NET2")
                {
                    sql = " update OP_PAYER_EFTMULTIPLE set PAYMENTSTATUS2=?,lastpaymentstatus=?,TOTALPAID=(TOTALPAID-LASTPAYABLEAMT),TOTALST=(TOTALST-LASTST),TOTALTDS=(TOTALTDS-LASTTDS),TOTALNETPAYABLE=(TOTALNETPAYABLE-LASTNETPAYABLE) where refno=?";
                }
                else if (NET == "NET1")
                {
                    sql = "update OP_PAYER_EFTMULTIPLE set PAYMENTSTATUS1=?,lastpaymentstatus=?,TOTALPAID=(TOTALPAID-LASTPAYABLEAMT),TOTALST=(TOTALST-LASTST),TOTALTDS=(TOTALTDS-LASTTDS),TOTALNETPAYABLE=(TOTALNETPAYABLE-LASTNETPAYABLE) where refno=? ";
                }

            }
            else
            {
                if (NET == "NET5")
                {
                    sql = " update OP_PAYER_EFTMULTIPLE set PAYMENTSTATUS5=?,lastpaymentstatus=?,TOTALNETPAYABLE=(TOTALNETPAYABLE-LASTNETPAYABLE) where refno=?";
                }
                else if (NET == "NET4")
                {
                    sql = " update OP_PAYER_EFTMULTIPLE set PAYMENTSTATUS4=?,lastpaymentstatus=?,TOTALNETPAYABLE=(TOTALNETPAYABLE-LASTNETPAYABLE) where refno=? ";
                }
                else if (NET == "NET3")
                {
                    sql = "update OP_PAYER_EFTMULTIPLE set PAYMENTSTATUS3=?,lastpaymentstatus=?,TOTALNETPAYABLE=(TOTALNETPAYABLE-LASTNETPAYABLE) where refno=?";
                }
                else if (NET == "NET2")
                {
                    sql = "update OP_PAYER_EFTMULTIPLE set PAYMENTSTATUS2=?,lastpaymentstatus=?,TOTALNETPAYABLE=(TOTALNETPAYABLE-LASTNETPAYABLE) where refno=? ";
                }
                else if (NET == "NET1")
                {
                    sql = "update OP_PAYER_EFTMULTIPLE set PAYMENTSTATUS1=?,lastpaymentstatus=?,TOTALNETPAYABLE=(TOTALNETPAYABLE-LASTNETPAYABLE) where refno=? ";
                }

            }
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("vPAYMENTSTATUS", paymentstatus);
            cmd.Parameters.AddWithValue("vlastpaymentstatus", paymentstatus);
            cmd.Parameters.AddWithValue("vrefno", refno);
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

    public void UpdateConfirmLastPaymentDetails(string ADV, string eftstatus, string refno)
    {
        string paymentstatus = "CANCELLED";
        OleDbCommand cmd = null;
        string sql = "";
        try
        {
            if (eftstatus == "PAID")
            {
                if (ADV == "ADV5")
                {
                    sql = "update OP_PAYER_EFTADVANCE set ADVSTATUS5=?,LASTPAYMENTSTATUS=?,TOTALPAID=(TOTALPAID-LASTPAYABLEAMT),TOTALST=(TOTALST-LASTST),TOTALTDS=(TOTALTDS-LASTTDS),TOTALNETPAYABLE=(TOTALNETPAYABLE-LASTNETPAYABLE) where refno=? ";
                }
                else if (ADV == "ADV4")
                {
                    sql = "update OP_PAYER_EFTADVANCE set ADVSTATUS4=?,LASTPAYMENTSTATUS=?,TOTALPAID=(TOTALPAID-LASTPAYABLEAMT),TOTALST=(TOTALST-LASTST),TOTALTDS=(TOTALTDS-LASTTDS),TOTALNETPAYABLE=(TOTALNETPAYABLE-LASTNETPAYABLE) where refno=? ";
                }
                else if (ADV == "ADV3")
                {
                    sql = "update OP_PAYER_EFTADVANCE set ADVSTATUS3=?,LASTPAYMENTSTATUS=?,TOTALPAID=(TOTALPAID-LASTPAYABLEAMT),TOTALST=(TOTALST-LASTST),TOTALTDS=(TOTALTDS-LASTTDS),TOTALNETPAYABLE=(TOTALNETPAYABLE-LASTNETPAYABLE) where refno=? ";
                }
                else if (ADV == "ADV2")
                {
                    sql = "update OP_PAYER_EFTADVANCE set ADVSTATUS2=?,LASTPAYMENTSTATUS=?,TOTALPAID=(TOTALPAID-LASTPAYABLEAMT),TOTALST=(TOTALST-LASTST),TOTALTDS=(TOTALTDS-LASTTDS),TOTALNETPAYABLE=(TOTALNETPAYABLE-LASTNETPAYABLE) where refno=? ";
                }
                else if (ADV == "ADV1")
                {
                    sql = "update OP_PAYER_EFTADVANCE set ADVSTATUS1=?,LASTPAYMENTSTATUS=?,TOTALPAID=(TOTALPAID-LASTPAYABLEAMT),TOTALST=(TOTALST-LASTST),TOTALTDS=(TOTALTDS-LASTTDS),TOTALNETPAYABLE=(TOTALNETPAYABLE-LASTNETPAYABLE) where refno=? ";
                }
            }
            else
            {
                if (ADV == "ADV5")
                {
                    sql = " update OP_PAYER_EFTADVANCE set ADVSTATUS5=?,lastpaymentstatus=?,TOTALNETPAYABLE=(TOTALNETPAYABLE-LASTNETPAYABLE),TOTALST=(TOTALST-LASTST),TOTALTDS=(TOTALTDS-LASTTDS) where refno=? ";
                }
                else if (ADV == "ADV4")
                {
                    sql = " update OP_PAYER_EFTADVANCE set ADVSTATUS4=?,lastpaymentstatus=?,TOTALNETPAYABLE=(TOTALNETPAYABLE-LASTNETPAYABLE),TOTALST=(TOTALST-LASTST),TOTALTDS=(TOTALTDS-LASTTDS) where refno=?";
                }
                else if (ADV == "ADV3")
                {
                    sql = " update OP_PAYER_EFTADVANCE set ADVSTATUS3=?,lastpaymentstatus=?,TOTALNETPAYABLE=(TOTALNETPAYABLE-LASTNETPAYABLE),TOTALST=(TOTALST-LASTST),TOTALTDS=(TOTALTDS-LASTTDS) where refno=?";
                }
                else if (ADV == "ADV2")
                {
                    sql = " update OP_PAYER_EFTADVANCE set ADVSTATUS2=?,lastpaymentstatus=?,TOTALNETPAYABLE=(TOTALNETPAYABLE-LASTNETPAYABLE),TOTALST=(TOTALST-LASTST),TOTALTDS=(TOTALTDS-LASTTDS) where refno=?";
                }
                else if (ADV == "ADV1")
                {
                    sql = "update OP_PAYER_EFTADVANCE set ADVSTATUS1=?,lastpaymentstatus=?,TOTALNETPAYABLE=(TOTALNETPAYABLE-LASTNETPAYABLE),TOTALST=(TOTALST-LASTST),TOTALTDS=(TOTALTDS-LASTTDS) where refno=? ";
                }

            }
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("vPAYMENTSTATUS", paymentstatus);
            cmd.Parameters.AddWithValue("vlastpaymentstatus", paymentstatus);
            cmd.Parameters.AddWithValue("vrefno", refno);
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


    #endregion

    #region Individual Payment Confirmation
    public DataTable IndividualEFTFileDataHistory(string eftfileid, string PAGETYPE)
    {
        //            sql = @"select PE.REFNO,PE.EFTFILEID,PE.PAYMENTSTATUS,PE.CONFIRMBy,PE.CONFIRMTIME,(CONVERT(VARCHAR,PE.CONFIRMTIME,103)+' '+RIGHT(CONVERT(VARCHAR,PE.CONFIRMTIME,100),7))CONFIRMTIME1,FLOOR(round(PE.NETPAYBLE,0))NETPAYBLE,PE.BankTrnID,PE.TrnDate,(CONVERT(VARCHAR,PE.TrnDate,103))TrnDate1  ,PE.Remarks,cv.PR_NAME,(CONVERT(VARCHAR,PEF.CREATIONTIME,103)+' '+RIGHT(CONVERT(VARCHAR,PEF.CREATIONTIME,100),7)) CREATIONTIME,PEF.STATUS,MDC.DCLABNAME,pe.PAYABLEAMT,pe.TDS,cv.DCNAME 
        //                    from OP_PAYER_EFTDATA PE left outer join (SELECT DCNAME,A.REFNO, A.PR_NAME, A.PR_SEX, A.PR_TPA, A.PR_TPAID, A.PR_MOBILE, A.TPACODE, A.PR_AGE, A.TPAZONE,	C.ADATE, C.HOSPREQUEST,C.TREATMENTCOST,C.CLAIMSUBTIME, C.HOSPCLAIMREQ, C.HIST_TABLE_SIZE, C.CLAIM_HIST_TABLE_SZ, D.PREAUTHSTATUS, D.TPARESPONSE,D.APPAMOUNT, D.APPROVEDBY,D.AUTHORIZEDTIME, D.CLAIMPROTIME, D.CLAIMAPPAMOUNT, D.CLAIMRESPSTATUS,D.CLAIMSTATUS, D.TOTALAPPAMOUNT, D.CLAIMAPPAMTINWORDS,  D.CLAIMAPPROVER 
        //                    FROM  dbo.OP_PATIENTINFODETAILS AS A INNER JOIN OP_PATIENTMEDIDETAIL AS B ON A.REFNO = B.REFNO INNER JOIN OP_HOSPDETAILS AS C ON B.REFNO = C.REFNO INNER JOIN OP_TPADETAILS AS D ON C.REFNO = D.REFNO AND A.REFNO = D.REFNO INNER JOIN OP_BROWSER AS K ON D.REFNO = K.REFNO) cv on pe.REFNO=cv.REFNO left outer join OP_PAYER_EFTFILE PEF on PE.EFTFILEID=PEF.EFTFILEID left outer join MASTERDCLAB MDC on pe.PROVIDERCODE=MDC.DCLABCODE  where pe.EFTFILEID=?";

        SqlCommand cmd = null;
        SqlDataAdapter Da = null;
        DataTable Dt = null;
        try
        {
            Dt = new DataTable();
            cmd = conn1.CreateCommand();
            cmd.CommandText = "USP_OP_EFTFILE";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@EFTFILEID", eftfileid);
            cmd.Parameters.AddWithValue("@PAGETYPE", PAGETYPE);

            Da = new SqlDataAdapter(cmd);
            Da.Fill(Dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (Da != null) Da.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return Dt;
    }

    public void IndConfirmClaimPayment(string refno, string eftid, string UserId, string TrnDate, string EFTRefId, string confrem, string entitycode)
    {
        OleDbCommand cmd = null;
        OleDbCommand cmd1 = null;
        DataTable Gdt = null;
        CultureInfo cul = new CultureInfo("RU-ru");
        DateTime TrnDate1;
        string status = "Paid";
        try
        {
            DateTime.TryParse(TrnDate, cul, DateTimeStyles.None, out TrnDate1);
            //string query_main = "UPDATE OP_PAYER_EFTDATA SET BankTrnID=?,PAYMENTSTATUS=?,TrnDate=?,CONFIRMBy =?,CONFIRMTIME =SYSDATETIME(),Remarks =? WHERE Replace(REFNO,'_','') = Replace(?,'_','') and (select b.PAYERCODE from OP_PAYER_EFTDATA a inner join OP_payer_eftfile b on a.EFTFILEID=b.EFTFILEID where Replace(a.REFNO,'_','')=Replace(?,'_',''))=?";
            string query_main = "UPDATE a SET BankTrnID=?,PAYMENTSTATUS=?,TrnDate=?,CONFIRMBy =?,CONFIRMTIME =getdate(),Remarks =? from OP_PAYER_EFTDATA a inner join OP_payer_eftfile b on a.EFTFILEID=b.EFTFILEID WHERE BANK_REFNO = Replace(?,'_','')  and b.PAYERCODE=?";
            cmd = new OleDbCommand(query_main, conn);
            cmd.Parameters.AddWithValue("vEFTREFID", EFTRefId);
            cmd.Parameters.AddWithValue("vSTATUS", "PAID");
            cmd.Parameters.AddWithValue("vTrnDate", TrnDate);
            cmd.Parameters.AddWithValue("vCONFIRMBY", UserId);
            cmd.Parameters.AddWithValue("vCONFIRMREM", confrem);
            cmd.Parameters.AddWithValue("vREFNO", refno);
            //cmd.Parameters.AddWithValue("vREFNO", refno);
            cmd.Parameters.AddWithValue("ventitycode", entitycode);

            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
            if (EftFilStatusUpdate(eftid, status))
            {
                string STRsql = "UPDATE OP_PAYER_EFTFILE SET STATUS=?,CONFIRMBY=?,CONFIRMTIME=getdate() where EFTFILEID=? ";
                cmd1 = new OleDbCommand(STRsql, conn);
                cmd1.Parameters.AddWithValue("vSTATUS", "PAID");
                cmd1.Parameters.AddWithValue("vCONFIRMBY", UserId);
                cmd1.Parameters.AddWithValue("vEFTREFID", eftid);
                conn.Open();
                cmd1.ExecuteNonQuery();
                conn.Close();
            }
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
            if (cmd1 != null)
            {
                cmd1.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
    }

    public void IndCancelClaimPayment(string RefFileid, string UserId, string confrem)
    {
        OleDbCommand cmd = null;
        OleDbCommand cmd1 = null;
        DataTable Gdt = null;
        string status = "CANCELLED";
        try
        {
            string query_main = "UPDATE OP_payer_eftdata SET PAYMENTSTATUS=?,CANCELMBY=?,CANCELTIME=SYSDATETIME(),CANCELREM=? WHERE REFNO=?";
            cmd = new OleDbCommand(query_main, conn);
            cmd.Parameters.AddWithValue("vSTATUS", "CANCELLED");
            cmd.Parameters.AddWithValue("vCONFIRMBY", UserId);
            cmd.Parameters.AddWithValue("vCONFIRMREM", confrem);
            cmd.Parameters.AddWithValue("vPAYERCODE", RefFileid);

            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
            if (EftFilStatusUpdate(RefFileid, status))
            {
                string STRsql = "UPDATE OP_PAYER_EFTFILE SET STATUS=?,CANCELMBY=?,CANCELTIME=SYSDATETIME(),CANCELREM=? WHERE EFTFILEID=?";
                cmd1 = new OleDbCommand(STRsql, conn);
                cmd1.Parameters.AddWithValue("vSTATUS", "CANCELLED");
                cmd1.Parameters.AddWithValue("vCONFIRMBY", UserId);
                cmd1.Parameters.AddWithValue("vCONFIRMREM", confrem);
                cmd1.Parameters.AddWithValue("vPAYERCODE", RefFileid);
                conn.Open();
                cmd1.ExecuteNonQuery();
                conn.Close();
            }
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
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
    }

    public bool EftFilStatusUpdate(string EftId, string status)
    {
        OleDbCommand cmd = null;
        OleDbCommand cmd1 = null;
        string StrSql = "";
        string StrSql1 = "";
        int totalno = 0;
        int totalpaidno = 0;
        bool flag = false;
        try
        {
            StrSql = "select COUNT(refno) refno from OP_PAYER_EFTDATA where EFTFILEID=?";
            cmd = new OleDbCommand(StrSql, conn);
            cmd.Parameters.AddWithValue("vEFTREFID", EftId);
            if (status.Equals("Paid"))
            {
                StrSql1 = "select COUNT(refno) refno from OP_PAYER_EFTDATA where EFTFILEID=? and PAYMENTSTATUS='Paid'";
            }
            else
            {
                StrSql1 = "select COUNT(refno) refno from OP_PAYER_EFTDATA where EFTFILEID=? and PAYMENTSTATUS='CANCELLED'";
            }
            cmd1 = new OleDbCommand(StrSql1, conn);
            cmd1.Parameters.AddWithValue("vEFTREFID", EftId);
            conn.Open();
            totalno = Convert.ToInt16(cmd.ExecuteScalar());
            totalpaidno = Convert.ToInt16(cmd1.ExecuteScalar());
            conn.Close();
            if (totalno == totalpaidno)
            {
                flag = true;
            }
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
            if (cmd1 != null)
            {
                cmd1.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return flag;

    }

    #endregion

    #region Epayment Bulk Update
    public string GetEFTFILEID(string REFNO)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter Da = null;
        DataTable dt = null;
        string qry = "";
        string EFTFILEID = "";
        try
        {
            dt = new DataTable();
            //qry = " select EFTFILEID from OP_PAYER_EFTDATA where Replace(REFNO,'_','') = ? and paymentstatus='UNPAID'";
            qry = " select EFTFILEID from OP_PAYER_EFTDATA with (nolock) where BANK_REFNO = ? and paymentstatus='UNPAID'";
            cmd = new OleDbCommand(qry, conn);
            cmd.Parameters.AddWithValue("vREFNO1", REFNO);
            Da = new OleDbDataAdapter(cmd);
            Da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                EFTFILEID = Convert.ToString(dt.Rows[0][0]);
            }
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (Da != null) Da.Dispose();
            if (dt != null)
            {
                dt.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return EFTFILEID;
    }

    public DataTable GetAllRecord(string REFNO)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter Da = null;
        DataTable dt = null;
        string qry = "";
        try
        {
            dt = new DataTable();
            qry = "select REFNO,EFTFILEID,BankTrnID,convert(varchar,TrnDate,103)TrnDate,PAYMENTSTATUS,(convert(varchar,CONFIRMTIME,103)+' '+RIGHT(convert(varchar,CONFIRMTIME,100),7))CONFIRMTIME,CONFIRMBy from OP_PAYER_EFTDATA with (nolock) where BANK_REFNO in (" + REFNO + ")";
            cmd = new OleDbCommand(qry, conn);
            //cmd.Parameters.AddWithValue("vREFNO", REFNO);
            Da = new OleDbDataAdapter(cmd);
            Da.Fill(dt);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (Da != null) Da.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    #endregion

    public string GetSequenceNo()
    {
        string GetSeqNo = "";
        OleDbDataReader odr = null;
        OleDbCommand cmd = null;
        try
        {
            string selectString = "select sysdb.ssma_oracle.db_get_next_sequence_value(N'HSPRINT', N'dbo', N'SEQREF_No') as GetSeq";
            cmd = new OleDbCommand(selectString, conn);
            conn.Open();
            odr = cmd.ExecuteReader();
            if (odr.Read())
            {
                GetSeqNo = odr["GetSeq"].ToString();
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (odr != null)
            {
                odr.Close();
                odr.Dispose();
            }
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return GetSeqNo;
    }
    public void CreateEFTMultiplePayment(PayerEFTFileBO ObjEFTFileBo, DataTable dt)
    {
        SqlCommand eftcmd = null;
        try
        {
            eftcmd = conn1.CreateCommand();
            eftcmd.CommandText = "Payer_Create_EftMULTI_Pkg$Payer_Create_EftMULTIpayment";
            eftcmd.CommandType = CommandType.StoredProcedure;
            SqlParameter param = eftcmd.Parameters.AddWithValue("@REFNOARRAY", SqlDbType.Structured);
            param.Value = dt;

            eftcmd.Parameters.AddWithValue("vEFTFILEID", ObjEFTFileBo.EFTRefId);
            eftcmd.Parameters.AddWithValue("vPAYERCODE", ObjEFTFileBo.PayerCode);
            eftcmd.Parameters.AddWithValue("vEFTFILE", ObjEFTFileBo.EFTFile);
            eftcmd.Parameters.AddWithValue("vTOTALAMT", ObjEFTFileBo.TotalAmt);
            eftcmd.Parameters.AddWithValue("vTOTALCOUNT", ObjEFTFileBo.TotalCount);
            eftcmd.Parameters.AddWithValue("vSTATUS", "UNPAID");
            eftcmd.Parameters.AddWithValue("vCREATEDBY", ObjEFTFileBo.CreatedBy);

            conn1.Open();
            eftcmd.ExecuteNonQuery();

        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (eftcmd != null)
            {
                eftcmd.Dispose();
            }
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
    }

    public void ResettleTdsExemptionCalculation(string refno, string entitycode, string paymentstatus)
    {
        OleDbCommand cmd = null;
        try
        {
            cmd = conn.CreateCommand();
            cmd.CommandText = "USP_OP_TDS_EXEMPTION_CALC_RESETTLE";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@refno", refno);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            cmd.Parameters.AddWithValue("@paymentstatus", paymentstatus);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
    }

    public void TdsExemptionCalculation(string refno, string entitycode, string paymentstatus)
    {
        OleDbCommand cmd = null;
        try
        {
            cmd = conn.CreateCommand();
            cmd.CommandText = "USP_OP_TDS_EXEMPTION_CALC";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@refno", refno);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            cmd.Parameters.AddWithValue("@paymentstatus", paymentstatus);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
    }
#endregion

    public bool ResettleCheckSTTDSCalcClaimsHeadEnableRefNo(string entitycode, string feetype, string feevalue, double feevalue1, string STEnable, string refNo, string userid)
    {
        string query_main = "";
        OleDbCommand cmd = null;
        OleDbCommand cmd1 = null;
        OleDbDataAdapter adpt = null;
        DataTable Gdt = null;
        bool flag = false;
        try
        {
            // query_main = "select count(a.REFNO) from claimshistorytable h, patientinfodetails a, tpadetails b left outer join payer_eftdata c on(b.refno=c.refno) where b.refno=h.refno and a.refno=h.refno and HISTORYID=1 and TPACODE=? and b.CLAIMAPPAMOUNT > 0 and b.claimstatus='APPROVED-CLAIMS HEAD' and c.EFTFILEID is null ";
            query_main = "select count(a.REFNO) from OP_CLAIMS_RESETTLEMENTS_INFO a left outer join op_payer_eftdata c on a.RESET_REFNO=c.REFNO where a.ENTITYCODE=? and a.RESETTLEMENT_AMT>0 and a.CREATEDON is not null and c.EFTFILEID is null and a.REFNO=?";
            cmd = new OleDbCommand(query_main, conn);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            cmd.Parameters.AddWithValue("@refno", refNo);
            adpt = new OleDbDataAdapter(cmd);
            Gdt = new DataTable();
            adpt.Fill(Gdt);
            long unpaidcnt = Convert.ToInt64(Gdt.Rows[0].ItemArray.GetValue(0).ToString());

            if (unpaidcnt > 0)
            {
                cmd1 = conn.CreateCommand();
                cmd1.CommandText = "OP_Resettle_PAYER_CALCEFTTAXTDS_claimhead_REFNO";
                cmd1.CommandType = CommandType.StoredProcedure;
                cmd1.Parameters.AddWithValue("@entitycode", entitycode);
                cmd1.Parameters.AddWithValue("@feeetype", feetype);
                cmd1.Parameters.AddWithValue("@feeevalue", feevalue1);
                cmd1.Parameters.AddWithValue("@STEnable", STEnable);
                cmd1.Parameters.AddWithValue("@REFNO", refNo);
                cmd1.Parameters.AddWithValue("@userid", userid);
                cmd1.CommandTimeout = 300;
                conn.Open();
                cmd1.ExecuteNonQuery();
                flag = true;
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (Gdt != null) Gdt.Dispose();
            if (cmd != null) cmd.Dispose();
            if (cmd1 != null) cmd1.Dispose();
            if (adpt != null) adpt.Dispose();
        }
        return flag;
    }

    public bool ResettleCheckSTTDSCalcClaimsHeadEnable(string entitycode, string feetype, string feevalue, double feevalue1, string STEnable, string userid)
    {
        string query_main = "";
        SqlCommand cmd = null;
        SqlCommand cmd1 = null;
        SqlDataAdapter adpt = null;
        DataTable Gdt = null;
        bool flag = false;
        try
        {
            // query_main = "select count(a.REFNO) from claimshistorytable h, patientinfodetails a, tpadetails b left outer join payer_eftdata c on(b.refno=c.refno) where b.refno=h.refno and a.refno=h.refno and HISTORYID=1 and TPACODE=? and b.CLAIMAPPAMOUNT > 0 and b.claimstatus='APPROVED-CLAIMS HEAD' and c.EFTFILEID is null ";
            query_main = "select count(a.REFNO) from OP_CLAIMS_RESETTLEMENTS_INFO a left outer join op_payer_eftdata c on a.RESET_REFNO=c.REFNO where a.ENTITYCODE=@entitycode and a.RESETTLEMENT_AMT>0 and a.CREATEDON is not null and c.EFTFILEID is null";
            cmd = new SqlCommand(query_main, conn1);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            adpt = new SqlDataAdapter(cmd);
            Gdt = new DataTable();
            adpt.Fill(Gdt);
            long unpaidcnt = Convert.ToInt64(Gdt.Rows[0].ItemArray.GetValue(0).ToString());

            if (unpaidcnt > 0)
            {
                cmd1 = conn1.CreateCommand();
                cmd1.CommandText = "OP_PAYER_RECALC_EFTTAXTDS_RESET";
                cmd1.CommandType = CommandType.StoredProcedure;
                cmd1.Parameters.AddWithValue("@ventityCode", entitycode);
                cmd1.Parameters.AddWithValue("@CLAIMPROCESSTYPE", feetype);
                cmd1.Parameters.AddWithValue("@CLAIMPROCEEFEES", feevalue1);
                cmd1.Parameters.AddWithValue("@STEnable", STEnable);
                cmd1.Parameters.AddWithValue("@userid", userid);
                cmd1.CommandTimeout = 10000;
                conn1.Open();
                cmd1.ExecuteNonQuery();
                flag = true;
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
            if (Gdt != null) Gdt.Dispose();
            if (cmd != null) cmd.Dispose();
            if (cmd1 != null) cmd1.Dispose();
            if (adpt != null) adpt.Dispose();
        }
        return flag;
    }

    public bool CheckSTTDSCalc(string entitycode, string feetype, string feevalue, double feevalue1, string STEnable)
    {
        string query_main = "";
        OleDbCommand cmd = null;
        OleDbCommand cmd1 = null;
        OleDbDataAdapter adpt = null;
        DataTable Gdt = null;
        bool flag = false;
        try
        {
            query_main = "select count(a.REFNO) from OP_claimshistorytable h, OP_patientinfodetails a, OP_tpadetails b left outer join OP_payer_eftdata c on(b.refno=c.refno) where b.refno=h.refno and a.refno=h.refno and HISTORYID=1 and TPACODE=? and b.CLAIMAPPAMOUNT > 0 and c.EFTFILEID is null ";
            cmd = new OleDbCommand(query_main, conn);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            adpt = new OleDbDataAdapter(cmd);
            Gdt = new DataTable();
            adpt.Fill(Gdt);
            long unpaidcnt = Convert.ToInt64(Gdt.Rows[0].ItemArray.GetValue(0).ToString());

            if (unpaidcnt > 0)
            {
                cmd1 = conn.CreateCommand();
                cmd1.CommandText = "OP_PAYER_CALCEFTTAXTDS";
                cmd1.CommandType = CommandType.StoredProcedure;
                cmd1.Parameters.AddWithValue("@entitycode", entitycode);
                cmd1.Parameters.AddWithValue("@feeetype", feetype);
                cmd1.Parameters.AddWithValue("@feeevalue", feevalue1);
                cmd1.Parameters.AddWithValue("@STEnable", STEnable);
                cmd1.CommandTimeout = 300;
                conn.Open();
                cmd1.ExecuteNonQuery();
                flag = true;
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (Gdt != null) Gdt.Dispose();
            if (cmd != null) cmd.Dispose();
            if (cmd1 != null) cmd1.Dispose();
            if (adpt != null) adpt.Dispose();
        }
        return flag;
    }

    public DataTable REsetEFTFileDataHistory(string eftfileid)
    {
        SqlCommand cmd = null;
        SqlDataAdapter Da = null;
        DataTable Dt = null;
        try
        {
            Dt = new DataTable();
            cmd = conn1.CreateCommand();
            cmd.CommandText = "USP_OP_RESETTLEMENT_EFTFILEDATA";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@EFTFILEID", eftfileid);
            Da = new SqlDataAdapter(cmd);
            Da.Fill(Dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (Da != null) Da.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return Dt;
    }

    public DataTable OtherPaymentEFTFileData(string eftfileid)
    {        
        OleDbCommand cmd = null;
        OleDbDataAdapter Da = null;
        DataTable Dt = null;
        string sql = "";
        try
        {
            Dt = new DataTable();
            sql = @"SELECT a.REFNO,altrefno,PR_NAME,TPAZONE,HOSPNAME,PR_TPAID,CLAIMSTATUS,CLAIMPROTIME
                    ,FLOOR(OTHER_DEDUCTION_AMT)CLAIMAPPAMOUNT,b.* FROM commonview a,(
                    SELECT c.REFNO,altrefno ,  a.EFTFILEID,FLOOR(a.BILLAMT)BILLAMT,STATUS,CONVERT(varchar,CREATIONTIME,103) CREATIONTIME
                    ,CONVERT(varchar,b.CONFIRMTIME,103) CONFIRMTIME,FLOOR(TOTALAMT)TOTALAMT,TOTALCOUNT,a.OTHER_DEDUCTION_AMT FROM PAYER_EFTDATA_DEDUCTION a
                    ,PAYER_EFTDATA c,PAYER_EFTFILE_DEDUCTION b WHERE a.EFTFILEID=b.EFTFILEID AND b.EFTFILEID=? 
                    And a.REFNO =c.REFNO) b WHERE a.refno=b.refno 
                    Union
	                SELECT a.REFNO,altrefno,PR_NAME,TPAZONE,DCNAME HOSPNAME,PR_TPAID,CLAIMSTATUS,CLAIMPROTIME
	                ,FLOOR(OTHER_DEDUCTION_AMT)CLAIMAPPAMOUNT,b.* FROM opcommonview a,(
	                SELECT c.REFNO,altrefno ,  a.EFTFILEID,FLOOR(a.BILLAMT)BILLAMT,STATUS,CONVERT(varchar,CREATIONTIME,103) CREATIONTIME
	                ,CONVERT(varchar,b.CONFIRMTIME,103) CONFIRMTIME,FLOOR(TOTALAMT)TOTALAMT,TOTALCOUNT,a.OTHER_DEDUCTION_AMT FROM PAYER_EFTDATA_DEDUCTION a
	                ,OP_PAYER_EFTDATA c,PAYER_EFTFILE_DEDUCTION b WHERE a.EFTFILEID=b.EFTFILEID AND b.EFTFILEID=? 
	                And a.REFNO =c.REFNO) b WHERE a.refno=b.refno";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("veftfileid1", eftfileid);
            cmd.Parameters.AddWithValue("veftfileid2", eftfileid);
            Da = new OleDbDataAdapter(cmd);
            Da.Fill(Dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (Da != null) Da.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return Dt;
    }

    public DataTable FillResettlementEFTFiles(string entitycode, string UserZoneGroupAffEnable, string userid)
    {
        SqlCommand cmd = null;
        SqlDataAdapter Da = null;
        DataTable Dt = null;
        try
        {
            Dt = new DataTable();
            cmd = conn1.CreateCommand();
            cmd.CommandText = "USP_OP_RESETTLEMENT_CASHLESS_INBOX_EFT";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PAYERCODE", entitycode);
            cmd.Parameters.AddWithValue("@UserZoneGroupAffEnable", UserZoneGroupAffEnable);
            cmd.Parameters.AddWithValue("@USERID", userid);

            Da = new SqlDataAdapter(cmd);
            Da.Fill(Dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (Da != null) Da.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return Dt;
    }
    public bool isEFTIdGenerated(string refno)
    {
        OleDbCommand cmd = null;
        OleDbDataReader odr = null;
        bool isExist = false;
        try
        {
            string sql = "SELECT EFTFILEID FROM OP_PAYER_EFTDATA WHERE REFNO=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("vrefno", refno);
            conn.Open();
            odr = cmd.ExecuteReader();
            if (odr.Read())
            {
                isExist = true;
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (odr != null) odr.Dispose();
            if (cmd != null) cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return isExist;
    }
}
