using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Globalization;

public class EPaymentDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    SqlConnection conn1 = new SqlConnection(ConfigurationManager.ConnectionStrings["sqlConn2"].ConnectionString);
    #endregion

    #region CONSTRUCTOR
    public EPaymentDAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PUBLIC METHODS
    #region CASHLESSEPAYMENT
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

    //public bool CheckSTTDSCalc(string entitycode)
    //{
    //    OleDbCommand cmd = null;
    //    OleDbCommand cmd1 = null;
    //    OleDbDataAdapter adpt = null;
    //    DataTable Gdt = null;
    //    bool flag = false;
    //    try
    //    {
    //        string query_main = "select count(a.REFNO) from claimshistorytable h, patientinfodetails a, tpadetails b left outer join payer_eftdata c on(b.refno=c.refno) where b.refno=h.refno and a.refno=h.refno and HISTORYID=1 and TPACODE=? and b.CLAIMAPPAMOUNT > 0 and c.REFNO is null ";
    //        cmd = new OleDbCommand(query_main, conn);
    //        // string entitycode = Session["entitycode"].ToString();
    //        cmd.Parameters.AddWithValue("ventitycode", entitycode);

    //        adpt = new OleDbDataAdapter(cmd);
    //        Gdt = new DataTable();
    //        adpt.Fill(Gdt);
    //        long unpaidcnt = Convert.ToInt64(Gdt.Rows[0].ItemArray.GetValue(0).ToString());

    //        if (unpaidcnt > 0)
    //        {
    //            cmd1 = conn.CreateCommand();
    //            cmd1.CommandText = "PAYER_CALCEFTTAXTDS";
    //            cmd1.CommandType = CommandType.StoredProcedure;
    //            cmd1.Parameters.AddWithValue("vEntitycode", entitycode);
    //            cmd1.CommandTimeout = 300;
    //            conn.Open();
    //            cmd1.ExecuteNonQuery();
    //            flag = true;
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        throw ex;
    //    }
    //    finally
    //    {
    //        if (adpt != null)
    //        {
    //            adpt.Dispose();
    //        }
    //        if (cmd != null)
    //        {
    //            cmd.Dispose();
    //        }
    //        if (cmd1 != null)
    //        {
    //            cmd1.Dispose();
    //        }
    //        if (conn.State != ConnectionState.Closed)
    //        {
    //            conn.Close();
    //        }
    //    }

    //    return flag;
    //}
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
            query_main = "select count(a.REFNO) from claimshistorytable h, patientinfodetails a, tpadetails b left outer join payer_eftdata c on(b.refno=c.refno) where b.refno=h.refno and a.refno=h.refno and HISTORYID=1 and TPACODE=? and b.CLAIMAPPAMOUNT > 0 and c.EFTFILEID is null ";
            cmd = new OleDbCommand(query_main, conn);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            adpt = new OleDbDataAdapter(cmd);
            Gdt = new DataTable();
            adpt.Fill(Gdt);
            long unpaidcnt = Convert.ToInt64(Gdt.Rows[0].ItemArray.GetValue(0).ToString());

            if (unpaidcnt > 0)
            {
                cmd1 = conn.CreateCommand();
                cmd1.CommandText = "PAYER_CALCEFTTAXTDS";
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

    public bool CheckSTTDSCalcClaimsHeadEnableRefno(string entitycode, string feetype, string feevalue, double feevalue1, string STEnable, string Refno,string userid)
    {
        string query_main = "";
        OleDbCommand cmd = null;
        OleDbCommand cmd1 = null;
        OleDbDataAdapter adpt = null;
        DataTable Gdt = null;
        bool flag = false;
        try
        {
            query_main = @"select count(a.REFNO) from claimshistorytable h, patientinfodetails a, tpadetails b left outer join payer_eftdata c on(b.refno=c.refno) 
                            where b.refno=h.refno and a.refno=h.refno and HISTORYID=1 and TPACODE=? and b.CLAIMAPPAMOUNT >= 0 and b.claimstatus='APPROVED-CLAIMS HEAD' 
                                and c.EFTFILEID is null And a.REFNO=?";
            cmd = new OleDbCommand(query_main, conn);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            cmd.Parameters.AddWithValue("@Refno", Refno);
            adpt = new OleDbDataAdapter(cmd);
            Gdt = new DataTable();
            adpt.Fill(Gdt);
            long unpaidcnt = Convert.ToInt64(Gdt.Rows[0].ItemArray.GetValue(0).ToString());

            if (unpaidcnt > 0)
            {
                cmd1 = conn.CreateCommand();
                cmd1.CommandText = "PAYER_CALCEFTTAXTDS_CH_REFNO";
                cmd1.CommandType = CommandType.StoredProcedure;
                cmd1.Parameters.AddWithValue("@entitycode", entitycode);
                cmd1.Parameters.AddWithValue("@feeetype", feetype);
                cmd1.Parameters.AddWithValue("@feeevalue", feevalue1);
                cmd1.Parameters.AddWithValue("@STEnable", STEnable);
                cmd1.Parameters.AddWithValue("@refno", Refno);
                cmd1.Parameters.AddWithValue("@userid", userid); //added by Nithya on 14/1/2015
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
    


    public void ClaimTDSCalculation(string entitycode, string feetype, string feevalue, double feevalue1, string STEnable, string userid,string fromDate, string toDate)
    {
        SqlCommand cmd1 = null;
        try
        {
            cmd1 = conn1.CreateCommand();
            cmd1.CommandText = "PAYER_RECALC_EFTTAXTDS_NEW"; //Changes done by Nithya on 29/01/2014 //"PAYER_RECALC_EFTTAXTDS"
            cmd1.CommandType = CommandType.StoredProcedure;
            cmd1.Parameters.AddWithValue("@ventityCode", entitycode);
            cmd1.Parameters.AddWithValue("@CLAIMPROCESSTYPE", feetype);
            cmd1.Parameters.AddWithValue("@CLAIMPROCEEFEES", feevalue1);
            cmd1.Parameters.AddWithValue("@STEnable", STEnable);
            cmd1.Parameters.AddWithValue("@userid", userid); //Added by Nithya on 14/1/2015
	    cmd1.Parameters.AddWithValue("@fromDate", fromDate);
            cmd1.Parameters.AddWithValue("@toDate", toDate);
            cmd1.CommandTimeout = 60000;
            conn1.Open();            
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
            string query_main = "UPDATE PAYER_EFTFILE SET STATUS=?,CANCELMBY=?,CANCELTIME=SYSDATETIME(),CANCELREM=? WHERE EFTFILEID=? AND PAYERCODE=?";
            cmd = new OleDbCommand(query_main, conn);
            cmd.Parameters.AddWithValue("vSTATUS", "CANCELLED");
            cmd.Parameters.AddWithValue("vCONFIRMBY", UserId);
            cmd.Parameters.AddWithValue("vCONFIRMREM", confrem);
            cmd.Parameters.AddWithValue("vEftfileid", Eftfileid);
            cmd.Parameters.AddWithValue("vPAYERCODE", entitycode);

            string query_main1 = "update payer_eftdata set PAYMENTSTATUS='CANCELLED',CANCELMBY=?,CANCELTIME=SYSDATETIME(),CANCELREM=? WHERE EFTFILEID=?";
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
            string query_main = "UPDATE PAYER_EFTFILE SET EFTREFID=?,STATUS=?,CONFIRMBY=?,CONFIRMTIME=SYSDATETIME(),CONFIRMREM=? WHERE EFTFILEID=? AND PAYERCODE=?";
            cmd = new OleDbCommand(query_main, conn);
            cmd.Parameters.AddWithValue("vEFTREFID", EFTRefId);
            cmd.Parameters.AddWithValue("vSTATUS", "PAID");
            cmd.Parameters.AddWithValue("vCONFIRMBY", UserId);
            cmd.Parameters.AddWithValue("vCONFIRMREM", confrem);
            cmd.Parameters.AddWithValue("vEftfileid", Eftfileid);
            cmd.Parameters.AddWithValue("vPAYERCODE", entitycode);

            string query_main1 = "update payer_eftdata set BankTrnID=?,PAYMENTSTATUS='PAID',CONFIRMBY=?,CONFIRMTIME=SYSDATETIME() WHERE EFTFILEID=?";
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

    public DataTable EFTFileDataHistory(string eftfileid)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter Da = null;
        DataTable Dt = null;
        string sql = "";
        try
        {
            Dt = new DataTable();
            sql = "SELECT a.REFNO,PR_NAME,TPAZONE,HOSPNAME,PR_TPAID,CLAIMSTATUS,CLAIMPROTIME,FLOOR(CLAIMAPPAMOUNT)CLAIMAPPAMOUNT,b.* FROM commonview a,(SELECT REFNO,a.EFTFILEID,FLOOR(BILLAMT)BILLAMT,STATUS,CONVERT(varchar,CREATIONTIME,103) CREATIONTIME,CONVERT(varchar,b.CONFIRMTIME,103) CONFIRMTIME,FLOOR(TOTALAMT)TOTALAMT,TOTALCOUNT FROM PAYER_EFTDATA a,PAYER_EFTFILE b WHERE a.EFTFILEID=b.EFTFILEID AND b.EFTFILEID=? ) b WHERE a. refno=b.refno UNION SELECT a.REFNO,PR_NAME,TPAZONE,HOSPNAME,PR_TPAID,CLAIMSTATUS,CLAIMPROTIME,FLOOR(CLAIMAPPAMOUNT)CLAIMAPPAMOUNT,b.* FROM commonview a,(SELECT REFNO,a.LASTEFTFILEID,FLOOR(BILLAMT)BILLAMT,STATUS,CONVERT(varchar,CREATIONTIME,103) CREATIONTIME,CONVERT(varchar,CONFIRMTIME,103) CONFIRMTIME,FLOOR(TOTALAMT)TOTALAMT,TOTALCOUNT FROM PAYER_EFTADVANCE a,PAYER_EFTFILE b WHERE a.LASTEFTFILEID=b.EFTFILEID AND b.EFTFILEID=?) b WHERE a. refno=b.refno UNION SELECT a.REFNO,PR_NAME,TPAZONE,HOSPNAME,PR_TPAID,CLAIMSTATUS,CLAIMPROTIME,FLOOR(CLAIMAPPAMOUNT)CLAIMAPPAMOUNT,b.* FROM commonview a,(SELECT REFNO,a.LASTEFTFILEID,FLOOR(BILLAMT)BILLAMT,STATUS,CONVERT(varchar,CREATIONTIME,103) CREATIONTIME,CONVERT(varchar,CONFIRMTIME,103) CONFIRMTIME,FLOOR(TOTALAMT)TOTALAMT,TOTALCOUNT FROM PAYER_EFTMULTIPLE a,PAYER_EFTFILE b WHERE a.LASTEFTFILEID=b.EFTFILEID AND b.EFTFILEID=?) b WHERE a.refno=b.refno";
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

    public DataTable REsetEFTFileDataHistory(string eftfileid)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter Da = null;
        DataTable Dt = null;
        string sql = "";
        try
        {
            Dt = new DataTable();
            sql = "SELECT b.REFNO,'' altrefno,PR_NAME,TPAZONE,HOSPNAME,PR_TPAID,CLAIMSTATUS,CLAIMPROTIME,(b.BILLAMT)CLAIMAPPAMOUNT,b.* FROM commonview a,(SELECT a.REFNO,c.refno prerefno,c.balanceamt,a.EFTFILEID,FLOOR(c.balanceamt)BILLAMT,STATUS,CONVERT(varchar,CREATIONTIME,103) CREATIONTIME,CONVERT(varchar,b.CONFIRMTIME,103) CONFIRMTIME,FLOOR(TOTALAMT)TOTALAMT,TOTALCOUNT FROM PAYER_EFTDATA a left outer join PAYER_EFTFILE b on(a.EFTFILEID=b.EFTFILEID) left outer join CLAIMS_RESETTLEMENTS_INFO c on(a.refno=c.reset_refno) WHERE b.EFTFILEID=? ) b WHERE a. refno=b.prerefno UNION SELECT a.REFNO,'' altrefno,PR_NAME,TPAZONE,HOSPNAME,PR_TPAID,CLAIMSTATUS,CLAIMPROTIME,FLOOR(CLAIMAPPAMOUNT)CLAIMAPPAMOUNT,b.* FROM commonview a,(SELECT a.REFNO,'' prerefno,0 balanceamt,a.LASTEFTFILEID,FLOOR(BILLAMT)BILLAMT,STATUS,CONVERT(varchar,CREATIONTIME,103) CREATIONTIME,CONVERT(varchar,CONFIRMTIME,103) CONFIRMTIME,FLOOR(TOTALAMT)TOTALAMT,TOTALCOUNT FROM PAYER_EFTADVANCE a,PAYER_EFTFILE b WHERE a.LASTEFTFILEID=b.EFTFILEID AND b.EFTFILEID=?) b WHERE a. refno=b.refno UNION SELECT a.REFNO,'' altrefno,PR_NAME,TPAZONE,HOSPNAME,PR_TPAID,CLAIMSTATUS,CLAIMPROTIME,FLOOR(CLAIMAPPAMOUNT)CLAIMAPPAMOUNT,b.* FROM commonview a,(SELECT a.REFNO,'' prerefno,0 balanceamt,a.LASTEFTFILEID,FLOOR(BILLAMT)BILLAMT,STATUS,CONVERT(varchar,CREATIONTIME,103) CREATIONTIME,CONVERT(varchar,CONFIRMTIME,103) CONFIRMTIME,FLOOR(TOTALAMT)TOTALAMT,TOTALCOUNT FROM PAYER_EFTMULTIPLE a,PAYER_EFTFILE b WHERE a.LASTEFTFILEID=b.EFTFILEID AND b.EFTFILEID=?) b WHERE a.refno=b.refno";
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

public void CreateEftPayment_KMB(PayerEFTFileBO ObjEFTFileBo, DataTable dt, string ipAddress, string entryType, string reqType, DataTable dtBank)
    {
        SqlCommand eftcmd = null;
        try
        {
            eftcmd = conn1.CreateCommand();
            //eftcmd.CommandText = "PAYER_CREATE_EFTPAYMENT_PKG$Payer_Create_Eftpayment";
            eftcmd.CommandText = "PAYER_CREATE_EFTPAYMENT_PKG$Payer_Create_Eftpayment_KMB";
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
            //eftcmd.CommandText = "PAYER_CREATE_EFTPAYMENT_PKG$Payer_Create_Eftpayment";
            eftcmd.CommandText = "PAYER_CREATE_EFTPAYMENT_PKG$Payer_Create_Eftpayment_V1";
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
            query_main = "select count(a.REFNO) from claimshistorytable h, patientinfodetails a, tpadetails b left outer join payer_eftdata c on(b.refno=c.refno) where b.refno=h.refno and a.refno=h.refno and HISTORYID=1 and TPACODE=? and b.CLAIMAPPAMOUNT > 0 and b.claimstatus='APPROVED-CLAIMS HEAD' and c.EFTFILEID is null ";
            cmd = new OleDbCommand(query_main, conn);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            adpt = new OleDbDataAdapter(cmd);
            Gdt = new DataTable();
            adpt.Fill(Gdt);
            long unpaidcnt = Convert.ToInt64(Gdt.Rows[0].ItemArray.GetValue(0).ToString());

            if (unpaidcnt > 0)
            {
                cmd1 = conn.CreateCommand();
                cmd1.CommandText = "PAYER_CALCEFTTAXTDS_claimhead";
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
    #endregion

    #region ADVANCE PAYMENT
    public void CreateEFTAdvancePayment(PayerEFTFileBO ObjEFTFileBo, DataTable dt)
    {
        SqlCommand eftcmd = null;
        try
        {
            eftcmd = conn1.CreateCommand();
            eftcmd.CommandText = "Payer_Create_Eftadvance_Pkg$PAYER_CREATE_EFTADVANCEPAYMENT";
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

    public void CancelAdvanceClaimPayment(string entitycode, string UserId, string Eftfileid, string confrem)
    {
        OleDbCommand cmd = null;
        DataTable Gdt = null;
        try
        {
            cmd = conn.CreateCommand();
            cmd.CommandText = "PAYER_CANCEL_EFTADVANCEPAYMENT";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("vEftfileid", Eftfileid);
            cmd.Parameters.AddWithValue("vPAYERCODE", entitycode);
            cmd.Parameters.AddWithValue("vCONFIRMBY", UserId);
            cmd.Parameters.AddWithValue("vCONFIRMREM", confrem);

            conn.Open();
            cmd.ExecuteNonQuery();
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

    public void ConfirmAdvanceClaimPayment(PayerEFTFileBO ObjEFTFileBo)
    {
        OleDbCommand cmd = null;
        DataTable Gdt = null;
        try
        {
            cmd = conn.CreateCommand();
            cmd.CommandText = "Payer_Confirm_Eftadvance";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("vEftfileid", ObjEFTFileBo.EFTFildId);
            cmd.Parameters.AddWithValue("vEFTREFID", ObjEFTFileBo.EFTRefId);
            cmd.Parameters.AddWithValue("vPAYERCODE", ObjEFTFileBo.PayerCode);
            cmd.Parameters.AddWithValue("vCONFIRMBY", ObjEFTFileBo.ConfirmBy);
            cmd.Parameters.AddWithValue("vconftime", ObjEFTFileBo.ConfirmTime);
            cmd.Parameters.AddWithValue("vCONFIRMREM", ObjEFTFileBo.Confirmrem);
            cmd.Parameters.AddWithValue("vSTEnable", ObjEFTFileBo.Status);

            conn.Open();
            cmd.ExecuteNonQuery();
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

    public DataTable FillAgvancePaymentHistryData(string type, string refno)
    {
        DataTable dt = null;
        string query_main = "";
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        try
        {
            if (type == "ADVANCE")
            {
                query_main = "select * from( select 0 HID,pr_name EFTFILEID,round(CLAIMAPPAMOUNT,0) PAYABLEAMT,0 ST,0 TDS,0 NETPAYBLE,CLAIMSTATUS  PAYMENTSTATUS,hospname EFTREFID,a.REFNO CREATIONTIME,'' CREATEDBY, '' CONFIRMBY,'' CONFIRMTIME  from patientinfodetails a,tpadetails b,masterhospital c where a.refno=b.refno and b.hospcode=c.hospcode and  a.refno=?" +
                             " UNION select 1 HID,EFTFILEID1 EFTFILEID,round(ADVAMT1,0) PAYABLEAMT,round(ST1,0) ST,round(TDS1,0) TDS, round(NETPAYABLE1,0) NETPAYABLE,ADVSTATUS1 PAYMENTSTATUS,b.EFTREFID, (CONVERT(VARCHAR,b.CREATIONTIME,103)+' '+CONVERT(VARCHAR,b.CREATIONTIME,108)) CREATIONTIME,b.CREATEDBY,b.CONFIRMBY, (CONVERT(VARCHAR,b.CONFIRMTIME,103)+' '+RIGHT(CONVERT(VARCHAR,b.CONFIRMTIME,100),7))CONFIRMTIME from payer_eftadvance a " +
                             " left outer join payer_eftfile b on(a.EFTFILEID1=b.eftfileid) where refno=? UNION select 2 HID,EFTFILEID2 EFTFILEID, round(ADVAMT2,0) PAYABLEAMT,round(ST2,0) ST,round(TDS2,0) TDS,round(NETPAYABLE2,0) NETPAYABLE,ADVSTATUS2 PAYMENTSTATUS, b.EFTREFID,(CONVERT(VARCHAR,b.CREATIONTIME,103)+' '+RIGHT(CONVERT(VARCHAR,b.CREATIONTIME,100),7)) CREATIONTIME,b.CREATEDBY,b.CONFIRMBY, (CONVERT(VARCHAR,b.CONFIRMTIME,103)+' '+RIGHT(CONVERT(VARCHAR,b.CONFIRMTIME,100),7))CONFIRMTIME from payer_eftadvance a" +
                             " left outer join  payer_eftfile b on(a.EFTFILEID2=b.eftfileid) where refno=? UNION select 3 HID,EFTFILEID3 EFTFILEID, round(ADVAMT3,0) PAYABLEAMT,round(ST3,0) ST,round(TDS3,0) TDS,round(NETPAYABLE3,0) NETPAYABLE,ADVSTATUS3 PAYMENTSTATUS, b.EFTREFID,(CONVERT(VARCHAR,b.CREATIONTIME,103)+' '+RIGHT(CONVERT(VARCHAR,b.CREATIONTIME,100),7)) CREATIONTIME,b.CREATEDBY,b.CONFIRMBY, (CONVERT(VARCHAR,b.CONFIRMTIME,103)+' '+RIGHT(CONVERT(VARCHAR,b.CONFIRMTIME,100),7))CONFIRMTIME from payer_eftadvance a " +
                             " left outer join payer_eftfile b on(a.EFTFILEID3=b.eftfileid) where refno=? UNION select 4 HID,EFTFILEID4 EFTFILEID, round(ADVAMT4,0) PAYABLEAMT,round(ST4,0) ST,round(TDS4,0) TDS,round(NETPAYABLE4,0) NETPAYABLE,ADVSTATUS4 PAYMENTSTATUS, b.EFTREFID,(CONVERT(VARCHAR,b.CREATIONTIME,103)+' '+RIGHT(CONVERT(VARCHAR,b.CREATIONTIME,100),7)) CREATIONTIME,b.CREATEDBY,b.CONFIRMBY, (CONVERT(VARCHAR,b.CONFIRMTIME,103)+' '+RIGHT(CONVERT(VARCHAR,b.CONFIRMTIME,100),7)) CONFIRMTIME from payer_eftadvance a " +
                             " left outer join  payer_eftfile b on(a.EFTFILEID4=b.eftfileid) where refno=? UNION select 5 HID,EFTFILEID5 EFTFILEID, round(ADVAMT5,0) PAYABLEAMT,round(ST5,0) ST,round(TDS5,0) TDS,round(NETPAYABLE5,0) NETPAYABLE,ADVSTATUS5 PAYMENTSTATUS, b.EFTREFID,(CONVERT(VARCHAR,b.CREATIONTIME,103)+' '+RIGHT(CONVERT(VARCHAR,b.CREATIONTIME,100),7)) CREATIONTIME,b.CREATEDBY,b.CONFIRMBY, (CONVERT(VARCHAR,b.CONFIRMTIME,103)+' '+RIGHT(CONVERT(VARCHAR,b.CONFIRMTIME,100),7)) CONFIRMTIME from payer_eftadvance a " +
                             " left outer join  payer_eftfile b on(a.EFTFILEID5=b.eftfileid) where refno=? )aa where NETPAYBLE is not null  order by HID ";
            }
            else
            {
                query_main = "select * from( select 0 HID,pr_name EFTFILEID,round(CLAIMAPPAMOUNT,0) PAYABLEAMT,0 ST,0 TDS,0 NETPAYBLE,CLAIMSTATUS PAYMENTSTATUS,hospname EFTREFID,a.REFNO CREATIONTIME,'' CREATEDBY, '' CONFIRMBY,'' CONFIRMTIME  from patientinfodetails a,tpadetails b,masterhospital c where a.refno=b.refno and b.hospcode=c.hospcode and a.refno=? " +
                             " UNION select 1 HID,a.EFTFILEID,(NETPAYBLE-ST+TDS) PAYABLEAMT,round(ST,0) ST,round(TDS,0) TDS,round(NETPAYBLE,0) NETPAYBLE,PAYMENTSTATUS,b.EFTREFID,(CONVERT(VARCHAR,b.CREATIONTIME,103)+' '+CONVERT(VARCHAR,b.CREATIONTIME,108))CREATIONTIME,b.CREATEDBY,b.CONFIRMBY,(CONVERT(VARCHAR,b.CONFIRMTIME,103)+' '+CONVERT(VARCHAR,b.CONFIRMTIME,108))CONFIRMTIME from payer_eftdata a" +
                             " left outer join payer_eftfile b on(a.eftfileid=b.eftfileid) where refno=? UNION select 2 HID,EFTFILEID1 EFTFILEID,round(PAYABLEAMT1,0) PAYABLEAMT,round(ST1,0) ST,round(TDS1,0) TDS,round(NETPAYABLE1,0) NETPAYABLE,PAYMENTSTATUS1 PAYMENTSTATUS,b.EFTREFID,(CONVERT(VARCHAR,b.CREATIONTIME,103)+' '+RIGHT(CONVERT(VARCHAR,b.CREATIONTIME,100),7)) CREATIONTIME,b.CREATEDBY,b.CONFIRMBY,(CONVERT(VARCHAR,b.CONFIRMTIME,103)+' '+RIGHT(CONVERT(VARCHAR,b.CONFIRMTIME,100),7)) CONFIRMTIME from payer_eftmultiple a" +
                             " left outer join payer_eftfile b on(a.EFTFILEID1=b.eftfileid) where refno=? UNION select 3 HID,EFTFILEID2 EFTFILEID,round(PAYABLEAMT2,0) PAYABLEAMT,round(ST2,0) ST,round(TDS2,0) TDS,round(NETPAYABLE2,0) NETPAYABLE,PAYMENTSTATUS2 PAYMENTSTATUS,b.EFTREFID,(CONVERT(VARCHAR,b.CREATIONTIME,103)+' '+RIGHT(CONVERT(VARCHAR,b.CREATIONTIME,100),7))CREATIONTIME,b.CREATEDBY,b.CONFIRMBY,(CONVERT(VARCHAR,b.CONFIRMTIME,103)+' '+RIGHT(CONVERT(VARCHAR,b.CONFIRMTIME,100),7))CONFIRMTIME from payer_eftmultiple a" +
                             " left outer join payer_eftfile b on(a.EFTFILEID2=b.eftfileid) where refno=? UNION select 4 HID,EFTFILEID3 EFTFILEID,round(PAYABLEAMT3,0) PAYABLEAMT,round(ST3,0) ST,round(TDS3,0) TDS,round(NETPAYABLE3,0) NETPAYABLE,PAYMENTSTATUS3 PAYMENTSTATUS,b.EFTREFID,(CONVERT(VARCHAR,b.CREATIONTIME,103)+' '+RIGHT(CONVERT(VARCHAR,b.CREATIONTIME,100),7))CREATIONTIME,b.CREATEDBY,b.CONFIRMBY,(CONVERT(VARCHAR,b.CONFIRMTIME,103)+' '+RIGHT(CONVERT(VARCHAR,b.CONFIRMTIME,100),7)) CONFIRMTIME from payer_eftmultiple a" +
                             " left outer join payer_eftfile b on(a.EFTFILEID3=b.eftfileid) where refno=? UNION select 5 HID,EFTFILEID4 EFTFILEID,round(PAYABLEAMT4,0) PAYABLEAMT,round(ST4,0) ST,round(TDS4,0) TDS,round(NETPAYABLE4,0) NETPAYABLE,PAYMENTSTATUS4 PAYMENTSTATUS,b.EFTREFID,(CONVERT(VARCHAR,b.CREATIONTIME,103)+' '+RIGHT(CONVERT(VARCHAR,b.CREATIONTIME,100),7))CREATIONTIME,b.CREATEDBY,b.CONFIRMBY,(CONVERT(VARCHAR,b.CONFIRMTIME,103)+' '+RIGHT(CONVERT(VARCHAR,b.CONFIRMTIME,100),7))CONFIRMTIME from payer_eftmultiple a" +
                             " left outer join payer_eftfile b on(a.EFTFILEID4=b.eftfileid) where refno=? UNION select 6 HID,EFTFILEID5 EFTFILEID,round(PAYABLEAMT5,0) PAYABLEAMT,round(ST5,0) ST,round(TDS5,0) TDS,round(NETPAYABLE5,0) NETPAYABLE,PAYMENTSTATUS5 PAYMENTSTATUS,b.EFTREFID,(CONVERT(VARCHAR,b.CREATIONTIME,103)+' '+RIGHT(CONVERT(VARCHAR,b.CREATIONTIME,100),7)) CREATIONTIME,b.CREATEDBY,b.CONFIRMBY,(CONVERT(VARCHAR,b.CONFIRMTIME,103)+' '+RIGHT(CONVERT(VARCHAR,b.CONFIRMTIME,100),7))CONFIRMTIME from payer_eftmultiple a" +
                             " left outer join payer_eftfile b on(a.EFTFILEID5=b.eftfileid) where refno=? )a where NETPAYBLE is not null  order by HID ";
            }

            cmd = new OleDbCommand(query_main, conn);
            cmd.Parameters.AddWithValue("vREFNO1", refno);
            cmd.Parameters.AddWithValue("vREFNO2", refno);
            cmd.Parameters.AddWithValue("vREFNO3", refno);
            cmd.Parameters.AddWithValue("vREFNO4", refno);
            cmd.Parameters.AddWithValue("vREFNO5", refno);
            cmd.Parameters.AddWithValue("vREFNO6", refno);
            if (type != "ADVANCE")
            {
                cmd.Parameters.AddWithValue("vREFNO7", refno);
            }
            adpt = new OleDbDataAdapter(cmd);
            cmd.CommandTimeout = 300;
            dt = new DataTable();
            adpt.Fill(dt);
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
        return dt;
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
                sql = " select ab.REFNO,PR_NAME,ENTITYNAME,HISTORYID,CLAIMPROTIME,CLAIMAPPAMOUNT, round(yz.NETPAYABLE,0)BILLTOT,HOSPCODE,TPACODE,yz.EFTFILEID,INFORMBY, (CONVERT(varchar,INFORMTIME,103)+' '+RIGHT(CONVERT(varchar,INFORMTIME,100),7))INFORMTIME ,FAILURE_REASON,FAILURECANCELREM, FAILURE_ENTRYBY,(CONVERT(varchar,FAILURE_ENTRYBYTIME,103)+' '+RIGHT(CONVERT(varchar,FAILURE_ENTRYBYTIME,100),7))FAILURE_ENTRYBYTIME , FAILURESTATUS,'N' CHKBOX,INFORMTIME as INFORMTIME1,FAILURE_ENTRYBYTIME as FAILURE_ENTRYBYTIME1,ab.TPAZONE   from(SELECT a.REFNO,PR_NAME,HOSPNAME ENTITYNAME,CLAIMPROTIME,ROUND(CLAIMAPPAMOUNT,0) CLAIMAPPAMOUNT, HOSPCODE,TPACODE,TPAZONE FROM patientinfodetails a,tpadetails c,hospdetails d  WHERE  a.refno=c.refno and a.refno=d.refno     AND TPACODE=?) ab  right outer join PAYER_EFTFAILURE yz on(ab.refno=yz.refno) where ab.refno is not null" + condquery;
            }
            else
            {
                sql = " select z.* from (select ab.REFNO,PR_NAME,ENTITYNAME,HISTORYID,CLAIMPROTIME,CLAIMAPPAMOUNT, round(yz.NETPAYABLE,0)BILLTOT,HOSPCODE,TPACODE,yz.EFTFILEID,INFORMBY, (CONVERT(varchar,INFORMTIME,103)+' '+RIGHT(CONVERT(varchar,INFORMTIME,100),7))INFORMTIME ,FAILURE_REASON,FAILURECANCELREM, FAILURE_ENTRYBY,(CONVERT(varchar,FAILURE_ENTRYBYTIME,103)+' '+RIGHT(CONVERT(varchar,FAILURE_ENTRYBYTIME,100),7))FAILURE_ENTRYBYTIME , FAILURESTATUS,'N' CHKBOX,INFORMTIME as INFORMTIME1,FAILURE_ENTRYBYTIME as FAILURE_ENTRYBYTIME1,ab.TPAZONE  from(SELECT a.REFNO,PR_NAME,HOSPNAME ENTITYNAME,CLAIMPROTIME,ROUND(CLAIMAPPAMOUNT,0) CLAIMAPPAMOUNT, HOSPCODE,TPACODE,TPAZONE FROM patientinfodetails a,tpadetails c,hospdetails d  WHERE  a.refno=c.refno and a.refno=d.refno AND TPACODE=?) ab  right outer join PAYER_EFTFAILURE yz on(ab.refno=yz.refno) where ab.refno is not null " + condquery + " )z LEFT OUTER JOIN ZONEGROUPZONEAFFILIATION ZZ on z.TPAZONE=ZZ.ZONENAME LEFT OUTER JOIN ZONEGROUPUSERIDAFFILIATION ZU on ZZ.ZONEGROUPID=ZU.ZONEGROUPID where zu.USERID=? ";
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

            adpt = new OleDbDataAdapter(cmd);
            cmd.CommandTimeout = 3000;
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
        try
        {
            if (UserZoneGroupAffEnable != "Y")
            {
                sql = "select up.refno,PR_NAME,ENTITYNAME,CLAIMPROTIME,CLAIMAPPAMOUNT,HOSPCODE,TPACODE,(case when mp.historyid is null then null else mp.historyid end )historyid,(case when mp.eftfileid is null then up.eftfileid else(CASE when mp.FAILURESTATUS='UNPAID' then up.eftfileid else mp.eftfileid end)end)eftfileid,(case when round(mp.NETPAYABLE,0) is null then round(up.BILLTOT,0) else (CASE when mp.FAILURESTATUS='UNPAID' then round(up.BILLTOT,0) else round(mp.NETPAYABLE,0) end) end)BILLTOT,(case when mp.FAILURESTATUS is null then up.FAILURESTATUS else(case when(mp.FAILURESTATUS='UNPAID') then up.FAILURESTATUS else mp.FAILURESTATUS end)end) FAILURESTATUS,(case when(mp.FAILURESTATUS='UNPAID') then '' else INFORMBY end)INFORMBY, (case when(mp.FAILURESTATUS='UNPAID') then null else CONVERT(DATETIME,INFORMTIME,103) end)INFORMTIME ,(case when(mp.FAILURESTATUS='UNPAID') then null else FAILURE_REASON end)FAILURE_REASON,(case when(mp.FAILURESTATUS='UNPAID') then '' else FAILURECANCELREM end)FAILURECANCELREM,(case when(mp.FAILURESTATUS='UNPAID') then '' else FAILURE_ENTRYBY end)FAILURE_ENTRYBY,(case when(mp.FAILURESTATUS='UNPAID') then null else CONVERT(DATETIME,FAILURE_ENTRYBYTIME,103) end)FAILURE_ENTRYBYTIME,'N' CHKBOX,FAILURE_ENTRYBYTIME as FAILURE_ENTRYBYTIME1,up.TPAZONE from  ( select mv.refno,PR_NAME,ENTITYNAME,CLAIMPROTIME,CLAIMAPPAMOUNT,HOSPCODE,TPACODE,(case when md.historyid is not null then md.historyid else mv.historyid end )historyid,(case when md.LASTEFTFILEID is not null then md.LASTEFTFILEID  else eftfileid end)eftfileid,(case when md.LASTNETPAYABLE is not null then md.LASTNETPAYABLE  else billamnt end)BILLTOT,(case when md.LASTPAYMENTSTATUS is not null then md.LASTPAYMENTSTATUS   else paymentstatus end)FAILURESTATUS,MV.TPAZONE from  (select sv.refno,PR_NAME,ENTITYNAME,historyid,CLAIMPROTIME,CLAIMAPPAMOUNT,HOSPCODE,TPACODE,(case when LASTEFTFILEID is  null then eftfileid  else LASTEFTFILEID end)eftfileid,(case when LASTNETPAYABLE is  null then netpayble  else  LASTNETPAYABLE end)billamnt,(case when LASTPAYMENTSTATUS is  null then paymentstatus  else LASTPAYMENTSTATUS end)paymentstatus,SV.TPAZONE from  ( select xy.refno,PR_NAME, ENTITYNAME,az.historyid,CLAIMPROTIME,CLAIMAPPAMOUNT,HOSPCODE,TPACODE,LASTEFTFILEID,LASTPAYABLEAMT,LASTNETPAYABLE,LASTPAYMENTSTATUS,XY.TPAZONE from  (SELECT a.REFNO,PR_NAME,HOSPNAME ENTITYNAME,CLAIMPROTIME,ROUND(CLAIMAPPAMOUNT,0) CLAIMAPPAMOUNT,HOSPCODE,TPACODE,TPAZONE FROM patientinfodetails a,tpadetails c,hospdetails d  WHERE  a.refno=c.refno and a.refno=d.refno  AND TPACODE=? AND CLAIMAPPAMOUNT IS NOT NULL)xy  left outer join PAYER_EFTADVANCE  az on (xy.refno=az.refno))sv left outer join (select refno,eftfileid,netpayble,paymentstatus from PAYER_EFTDATA where eftfileid is not null)bz on  (sv.refno=bz.refno) )mv left outer join (select refno,historyid,LASTEFTFILEID,LASTNETPAYABLE,LASTPAYMENTSTATUS from payer_eftmultiple) md on(mv.refno=md.refno)  )up left outer join (select refno,EFTFILEID,NETPAYABLE,FAILURESTATUS,HISTORYID,INFORMBY,INFORMTIME,FAILURE_ENTRYBY,FAILURE_ENTRYBYTIME,FAILURE_REASON,FAILURE_CANCELBY,FAILURE_CANCELTIME,FAILURECANCELREM from payer_eftfailure)mp on(up.refno=mp.refno) where up.eftfileid is not null" + condquery + searchquery;
            }
            else
            {
                sql = "SELECT Z.* FROM(select up.refno,PR_NAME,ENTITYNAME,CLAIMPROTIME,CLAIMAPPAMOUNT,HOSPCODE,TPACODE,(case when mp.historyid is null then null else mp.historyid end )historyid,(case when mp.eftfileid is null then up.eftfileid else(CASE when mp.FAILURESTATUS='UNPAID' then up.eftfileid else mp.eftfileid end)end)eftfileid,(case when round(mp.NETPAYABLE,0) is null then round(up.BILLTOT,0) else (CASE when mp.FAILURESTATUS='UNPAID' then round(up.BILLTOT,0) else round(mp.NETPAYABLE,0) end) end)BILLTOT,(case when mp.FAILURESTATUS is null then up.FAILURESTATUS else(case when(mp.FAILURESTATUS='UNPAID') then up.FAILURESTATUS else mp.FAILURESTATUS end)end) FAILURESTATUS,(case when(mp.FAILURESTATUS='UNPAID') then '' else INFORMBY end)INFORMBY, (case when(mp.FAILURESTATUS='UNPAID') then null else CONVERT(DATETIME,INFORMTIME,103) end)INFORMTIME ,(case when(mp.FAILURESTATUS='UNPAID') then null else FAILURE_REASON end)FAILURE_REASON,(case when(mp.FAILURESTATUS='UNPAID') then '' else FAILURECANCELREM end)FAILURECANCELREM,(case when(mp.FAILURESTATUS='UNPAID') then '' else FAILURE_ENTRYBY end)FAILURE_ENTRYBY,(case when(mp.FAILURESTATUS='UNPAID') then null else CONVERT(DATETIME,FAILURE_ENTRYBYTIME,103) end)FAILURE_ENTRYBYTIME,'N' CHKBOX,FAILURE_ENTRYBYTIME as FAILURE_ENTRYBYTIME1,up.TPAZONE from  ( select mv.refno,PR_NAME,ENTITYNAME,CLAIMPROTIME,CLAIMAPPAMOUNT,HOSPCODE,TPACODE,(case when md.historyid is not null then md.historyid else mv.historyid end )historyid,(case when md.LASTEFTFILEID is not null then md.LASTEFTFILEID  else eftfileid end)eftfileid,(case when md.LASTNETPAYABLE is not null then md.LASTNETPAYABLE  else billamnt end)BILLTOT,(case when md.LASTPAYMENTSTATUS is not null then md.LASTPAYMENTSTATUS   else paymentstatus end)FAILURESTATUS,MV.TPAZONE from  (select sv.refno,PR_NAME,ENTITYNAME,historyid,CLAIMPROTIME,CLAIMAPPAMOUNT,HOSPCODE,TPACODE,(case when LASTEFTFILEID is  null then eftfileid  else LASTEFTFILEID end)eftfileid,(case when LASTNETPAYABLE is  null then netpayble  else  LASTNETPAYABLE end)billamnt,(case when LASTPAYMENTSTATUS is  null then paymentstatus  else LASTPAYMENTSTATUS end)paymentstatus,SV.TPAZONE from  ( select xy.refno,PR_NAME, ENTITYNAME,az.historyid,CLAIMPROTIME,CLAIMAPPAMOUNT,HOSPCODE,TPACODE,LASTEFTFILEID,LASTPAYABLEAMT,LASTNETPAYABLE,LASTPAYMENTSTATUS,XY.TPAZONE from  (SELECT a.REFNO,PR_NAME,HOSPNAME ENTITYNAME,CLAIMPROTIME,ROUND(CLAIMAPPAMOUNT,0) CLAIMAPPAMOUNT,HOSPCODE,TPACODE,TPAZONE FROM patientinfodetails a,tpadetails c,hospdetails d  WHERE  a.refno=c.refno and a.refno=d.refno  AND TPACODE=? AND CLAIMAPPAMOUNT IS NOT NULL)xy  left outer join PAYER_EFTADVANCE  az on (xy.refno=az.refno))sv left outer join (select refno,eftfileid,netpayble,paymentstatus from PAYER_EFTDATA where eftfileid is not null)bz on  (sv.refno=bz.refno) )mv left outer join (select refno,historyid,LASTEFTFILEID,LASTNETPAYABLE,LASTPAYMENTSTATUS from payer_eftmultiple) md on(mv.refno=md.refno)  )up left outer join (select refno,EFTFILEID,NETPAYABLE,FAILURESTATUS,HISTORYID,INFORMBY,INFORMTIME,FAILURE_ENTRYBY,FAILURE_ENTRYBYTIME,FAILURE_REASON,FAILURE_CANCELBY,FAILURE_CANCELTIME,FAILURECANCELREM from payer_eftfailure)mp on(up.refno=mp.refno) where up.eftfileid is not null" + condquery + searchquery + " )Z LEFT OUTER JOIN ZONEGROUPZONEAFFILIATION ZZ on z.TPAZONE=ZZ.ZONENAME LEFT OUTER JOIN ZONEGROUPUSERIDAFFILIATION ZU on ZZ.ZONEGROUPID=ZU.ZONEGROUPID where zu.USERID=? order by CLAIMPROTIME desc";
            }
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("ventitycode", entitycode);
            if (ProvoiderIndex > 0)
            {
                cmd.Parameters.AddWithValue("vHOSPCODE", Provoider);
            }
            if (searchquery.Length > 2)
            {
                cmd.Parameters.AddWithValue("vsearchstr1", searchstr);
                cmd.Parameters.AddWithValue("vsearchstr2", searchstr);
                cmd.Parameters.AddWithValue("vsearchstr3", searchstr);
                cmd.Parameters.AddWithValue("vsearchstr4", searchstr);
            }
            if (UserZoneGroupAffEnable == "Y")
            {
                cmd.Parameters.AddWithValue("vUSERID", UserId);
            }
            adpt = new OleDbDataAdapter(cmd);
            cmd.CommandTimeout = 3000;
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

    public DataTable LoadPayerFailureData(string refno)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter Da = null;
        DataTable Dt = null;
        string sql = "";
        try
        {
            Dt = new DataTable();
            sql = "select * from PAYER_EFTFAILURE where refno=?";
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
                sql = "update PAYER_EFTFAILURE set FAILURE_CANCELBY=?,FAILURE_CANCELTIME=SYSDATETIME(),FAILURECANCELREM=?,FAILURESTATUS=?, FAILURE_CANCELBY5=?,FAILURE_CANCELTIME5=SYSDATETIME(),FAILURECANCELREM5=?,FAILURESTATUS5=?  where refno=?";
            }
            else if (EFT == "EFT4")
            {
                sql = " update PAYER_EFTFAILURE set FAILURE_CANCELBY=?,FAILURE_CANCELTIME=SYSDATETIME(),FAILURECANCELREM=?,FAILURESTATUS=?, FAILURE_CANCELBY4=?,FAILURE_CANCELTIME4=SYSDATETIME(),FAILURECANCELREM4=?,FAILURESTATUS4=?  where refno=? ";
            }
            else if (EFT == "EFT3")
            {
                sql = "update PAYER_EFTFAILURE set FAILURE_CANCELBY=?,FAILURE_CANCELTIME=SYSDATETIME(),FAILURECANCELREM=?,FAILURESTATUS=?, FAILURE_CANCELBY3=?,FAILURE_CANCELTIME3=SYSDATETIME(),FAILURECANCELREM3=?,FAILURESTATUS3=?  where refno=? ";
            }
            else if (EFT == "EFT2")
            {
                sql = "update PAYER_EFTFAILURE set FAILURE_CANCELBY=?,FAILURE_CANCELTIME=SYSDATETIME(),FAILURECANCELREM=?,FAILURESTATUS=?, FAILURE_CANCELBY2=?,FAILURE_CANCELTIME2=SYSDATETIME(),FAILURECANCELREM2=?,FAILURESTATUS2=?  where refno=?";
            }
            else if (EFT == "EFT1")
            {
                sql = " update PAYER_EFTFAILURE set FAILURE_CANCELBY=?,FAILURE_CANCELTIME=SYSDATETIME(),FAILURECANCELREM=?,FAILURESTATUS=?, FAILURE_CANCELBY1=?,FAILURE_CANCELTIME1=SYSDATETIME(),FAILURECANCELREM1=?,FAILURESTATUS1=?  where refno=? ";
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
            sql = "select * from PAYER_EFTMULTIPLE where refno=?";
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
            sql = "  select * from payer_eftdata where refno=? ";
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
            sql = " select * from PAYER_EFTADVANCE where refno=?";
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
                    sql = "update PAYER_EFTMULTIPLE set PAYMENTSTATUS5=?,lastpaymentstatus=?,TOTALPAID=(TOTALPAID+PAYABLEAMT5),TOTALST=(TOTALST+ST5),TOTALTDS=(TOTALTDS+TDS5),TOTALNETPAYABLE=(TOTALNETPAYABLE+NETPAYABLE5) where refno=? ";
                }
                else if (NET == "NET4")
                {
                    sql = "update PAYER_EFTMULTIPLE set PAYMENTSTATUS4=?,lastpaymentstatus=?,TOTALPAID=(TOTALPAID+PAYABLEAMT4),TOTALST=(TOTALST+ST4),TOTALTDS=(TOTALTDS+TDS4),TOTALNETPAYABLE=(TOTALNETPAYABLE+NETPAYABLE4) where refno=?";
                }
                else if (NET == "NET3")
                {
                    sql = "update PAYER_EFTMULTIPLE set PAYMENTSTATUS3=?,lastpaymentstatus=?,TOTALPAID=(TOTALPAID+PAYABLEAMT3),TOTALST=(TOTALST+ST3),TOTALTDS=(TOTALTDS+TDS3),TOTALNETPAYABLE=(TOTALNETPAYABLE+NETPAYABLE3) where refno=?";
                }
                else if (NET == "NET2")
                {
                    sql = "update PAYER_EFTMULTIPLE set PAYMENTSTATUS2=?,lastpaymentstatus=?,TOTALPAID=(TOTALPAID+PAYABLEAMT2),TOTALST=(TOTALST+ST2),TOTALTDS=(TOTALTDS+TDS2),TOTALNETPAYABLE=(TOTALNETPAYABLE+NETPAYABLE2) where refno=?";
                }
                else if (NET == "NET1")
                {
                    sql = " update PAYER_EFTMULTIPLE set PAYMENTSTATUS1=?,lastpaymentstatus=?,TOTALPAID=(TOTALPAID+PAYABLEAMT1),TOTALST=(TOTALST+ST1),TOTALTDS=(TOTALTDS+TDS1),TOTALNETPAYABLE=(TOTALNETPAYABLE+NETPAYABLE1) where refno=?";
                }

            }
            else
            {
                if (NET == "NET5")
                {
                    sql = "update PAYER_EFTMULTIPLE set PAYMENTSTATUS5=?,lastpaymentstatus=?,TOTALST=(TOTALST+ST5),TOTALTDS=(TOTALTDS+TDS5),TOTALNETPAYABLE=(TOTALNETPAYABLE+NETPAYABLE5) where refno=?";
                }
                else if (NET == "NET4")
                {
                    sql = " update PAYER_EFTMULTIPLE set PAYMENTSTATUS4=?,lastpaymentstatus=?,TOTALST=(TOTALST+ST4),TOTALTDS=(TOTALTDS+TDS4),TOTALNETPAYABLE=(TOTALNETPAYABLE+NETPAYABLE4) where refno=? ";
                }
                else if (NET == "NET3")
                {
                    sql = "update PAYER_EFTMULTIPLE set PAYMENTSTATUS3=?,lastpaymentstatus=?,TOTALST=(TOTALST+ST3),TOTALTDS=(TOTALTDS+TDS3),TOTALNETPAYABLE=(TOTALNETPAYABLE+NETPAYABLE3) where refno=? ";
                }
                else if (NET == "NET2")
                {
                    sql = "update PAYER_EFTMULTIPLE set PAYMENTSTATUS2=?,lastpaymentstatus=?,TOTALST=(TOTALST+ST2),TOTALTDS=(TOTALTDS+TDS2),TOTALNETPAYABLE=(TOTALNETPAYABLE+NETPAYABLE2) where refno=? ";
                }
                else if (NET == "NET1")
                {
                    sql = " update PAYER_EFTMULTIPLE set PAYMENTSTATUS1=?,lastpaymentstatus=?,TOTALST=(TOTALST+ST1),TOTALTDS=(TOTALTDS+TDS1),TOTALNETPAYABLE=(TOTALNETPAYABLE+NETPAYABLE1) where refno=? ";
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
            sql = "update payer_eftdata set eftfileid=?,PAYMENTSTATUS=? where refno=? ";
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
                    sql = "update PAYER_EFTADVANCE set ADVSTATUS5=?,LASTPAYMENTSTATUS=?,TOTALPAID=(TOTALPAID+NETPAYABLE5),TOTALST=(TOTALST+ST5),TOTALTDS=(TOTALTDS+TDS5),TOTALNETPAYABLE=(TOTALNETPAYABLE+NETPAYABLE5) where refno=? ";
                }
                else if (ADV == "ADV4")
                {
                    sql = "update PAYER_EFTADVANCE set ADVSTATUS4=?,LASTPAYMENTSTATUS=?,TOTALPAID=(TOTALPAID+NETPAYABLE4),TOTALST=(TOTALST+ST4),TOTALTDS=(TOTALTDS+TDS4),TOTALNETPAYABLE=(TOTALNETPAYABLE+NETPAYABLE4) where refno=? ";
                }
                else if (ADV == "ADV3")
                {
                    sql = "update PAYER_EFTADVANCE set ADVSTATUS3=?,LASTPAYMENTSTATUS=?,TOTALPAID=(TOTALPAID+NETPAYABLE3),TOTALST=(TOTALST+ST3),TOTALTDS=(TOTALTDS+TDS3),TOTALNETPAYABLE=(TOTALNETPAYABLE+NETPAYABLE3) where refno=? ";
                }
                else if (ADV == "ADV2")
                {
                    sql = " update PAYER_EFTADVANCE set ADVSTATUS2=?,LASTPAYMENTSTATUS=?,TOTALPAID=(TOTALPAID+NETPAYABLE2),TOTALST=(TOTALST+ST2),TOTALTDS=(TOTALTDS+TDS2),TOTALNETPAYABLE=(TOTALNETPAYABLE+NETPAYABLE2) where refno=?";
                }
                else if (ADV == "ADV1")
                {
                    sql = "update PAYER_EFTADVANCE set ADVSTATUS1=?,LASTPAYMENTSTATUS=?,TOTALPAID=(TOTALPAID+NETPAYABLE1),TOTALST=(TOTALST+ST1),TOTALTDS=(TOTALTDS+TDS1),TOTALNETPAYABLE=(TOTALNETPAYABLE+NETPAYABLE1) where refno=?";
                }
            }
            else
            {
                if (ADV == "ADV5")
                {
                    sql = " update PAYER_EFTADVANCE set ADVSTATUS5=?,LASTPAYMENTSTATUS=?,TOTALST=(TOTALST+ST5),TOTALTDS=(TOTALTDS+TDS5),TOTALNETPAYABLE=(TOTALNETPAYABLE+NETPAYABLE5) where refno=?";
                }
                else if (ADV == "ADV4")
                {
                    sql = "  update PAYER_EFTADVANCE set ADVSTATUS4=?,LASTPAYMENTSTATUS=?,TOTALST=(TOTALST+ST4),TOTALTDS=(TOTALTDS+TDS4),TOTALNETPAYABLE=(TOTALNETPAYABLE+NETPAYABLE4) where refno=?";
                }
                else if (ADV == "ADV3")
                {
                    sql = "update PAYER_EFTADVANCE set ADVSTATUS3=?,LASTPAYMENTSTATUS=?,TOTALST=(TOTALST+ST3),TOTALTDS=(TOTALTDS+TDS3),TOTALNETPAYABLE=(TOTALNETPAYABLE+NETPAYABLE3) where refno=?";
                }
                else if (ADV == "ADV2")
                {
                    sql = " update PAYER_EFTADVANCE set ADVSTATUS2=?,LASTPAYMENTSTATUS=?,TOTALST=(TOTALST+ST2),TOTALTDS=(TOTALTDS+TDS2),TOTALNETPAYABLE=(TOTALNETPAYABLE+NETPAYABLE2) where refno=?";
                }
                else if (ADV == "ADV1")
                {
                    sql = " update PAYER_EFTADVANCE set ADVSTATUS1=?,LASTPAYMENTSTATUS=?,TOTALST=(TOTALST+ST1),TOTALTDS=(TOTALTDS+TDS1),TOTALNETPAYABLE=(TOTALNETPAYABLE+NETPAYABLE1) where refno=?";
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
            conn.Open();
            if (FnStatus == "Update")
            {
                if (EFT == "EFT1")
                {
                    sql = "update PAYER_EFTFAILURE set HISTORYID=HISTORYID+1,EFTFILEID=?,NETPAYABLE=?,INFORMBY=?,INFORMTIME=CONVERT(DATETIME,?,103),FAILURE_ENTRYBY=?,FAILURE_ENTRYBYTIME=SYSDATETIME(),FAILURE_REASON=?,FAILURESTATUS=?, EFTFILEID1=?,NETPAYABLE1=?,INFORMBY1=?,INFORMTIME1=CONVERT(DATETIME,?,103),FAILURE_ENTRYBY1=?,FAILURE_ENTRYBYTIME1=SYSDATETIME(),FAILURE_REASON1=?,FAILURESTATUS1=? where refno=? ";
                }
                else if (EFT == "EFT2")
                {
                    sql = "update PAYER_EFTFAILURE set HISTORYID=HISTORYID+1,EFTFILEID=?,NETPAYABLE=?,INFORMBY=?,INFORMTIME=CONVERT(DATETIME,?,103),FAILURE_ENTRYBY=?,FAILURE_ENTRYBYTIME=SYSDATETIME(),FAILURE_REASON=?,FAILURESTATUS=?, EFTFILEID2=?,NETPAYABLE2=?,INFORMBY2=?,INFORMTIME2=CONVERT(DATETIME,?,103),FAILURE_ENTRYBY2=?,FAILURE_ENTRYBYTIME2=SYSDATETIME(),FAILURE_REASON2=?,FAILURESTATUS2=? where refno=? ";
                }
                else if (EFT == "EFT3")
                {
                    sql = "update PAYER_EFTFAILURE set HISTORYID=HISTORYID+1,EFTFILEID=?,NETPAYABLE=?,INFORMBY=?,INFORMTIME=CONVERT(DATETIME,?,103),FAILURE_ENTRYBY=?,FAILURE_ENTRYBYTIME=SYSDATETIME(),FAILURE_REASON=?,FAILURESTATUS=?, EFTFILEID3=?,NETPAYABLE3=?,INFORMBY3=?,INFORMTIME3=CONVERT(DATETIME,?,103),FAILURE_ENTRYBY3=?,FAILURE_ENTRYBYTIME3=SYSDATETIME(),FAILURE_REASON3=?,FAILURESTATUS3=? where refno=? ";
                }
                else if (EFT == "EFT4")
                {
                    sql = "update PAYER_EFTFAILURE set HISTORYID=HISTORYID+1,EFTFILEID=?,NETPAYABLE=?,INFORMBY=?,INFORMTIME=CONVERT(DATETIME,?,103),FAILURE_ENTRYBY=?,FAILURE_ENTRYBYTIME=SYSDATETIME(),FAILURE_REASON=?,FAILURESTATUS=?, EFTFILEID4=?,NETPAYABLE4=?,INFORMBY4=?,INFORMTIME4=CONVERT(DATETIME,?,103),FAILURE_ENTRYBY4=?,FAILURE_ENTRYBYTIME4=SYSDATETIME(),FAILURE_REASON4=?,FAILURESTATUS4=? where refno=? ";
                }
                else if (EFT == "EFT5")
                {
                    sql = "update PAYER_EFTFAILURE set HISTORYID=HISTORYID+1,EFTFILEID=?,NETPAYABLE=?,INFORMBY=?,INFORMTIME=CONVERT(DATETIME,?,103),FAILURE_ENTRYBY=?,FAILURE_ENTRYBYTIME=SYSDATETIME(),FAILURE_REASON=?,FAILURESTATUS=?, EFTFILEID5=?,NETPAYABLE5=?,INFORMBY5=?,INFORMTIME5=CONVERT(DATETIME,?,103),FAILURE_ENTRYBY5=?,FAILURE_ENTRYBYTIME5=SYSDATETIME(),FAILURE_REASON5=?,FAILURESTATUS5=? where refno=? ";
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
               // conn.Open();
                cmd.ExecuteNonQuery();
                //conn.Close();
            }
            else if (FnStatus == "Insert")
            {
                sql = "insert into PAYER_EFTFAILURE(REFNO,PROVIDERCODE,BILLAMT,HISTORYID,EFTSTATUS,EFTFILEID,NETPAYABLE,INFORMBY,INFORMTIME,FAILURE_ENTRYBY,FAILURE_ENTRYBYTIME,FAILURE_REASON,FAILURESTATUS,EFTFILEID1,NETPAYABLE1,INFORMBY1,INFORMTIME1,FAILURE_ENTRYBY1,FAILURE_ENTRYBYTIME1,FAILURE_REASON1,FAILURESTATUS1) values(?,?,?,?,?,?,?,?,CONVERT(datetime,?,103),?,SYSDATETIME(),?,?,?,?,?,CONVERT(datetime,?,103),?,SYSDATETIME(),?,?)";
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
                //conn.Open();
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
                    sql = "update PAYER_EFTMULTIPLE set PAYMENTSTATUS5=?,lastpaymentstatus=?,TOTALPAID=(TOTALPAID-LASTPAYABLEAMT),TOTALST=(TOTALST-LASTST),TOTALTDS=(TOTALTDS-LASTTDS),TOTALNETPAYABLE=(TOTALNETPAYABLE-LASTNETPAYABLE) where refno=? ";
                }
                else if (NET == "NET4")
                {
                    sql = " update PAYER_EFTMULTIPLE set PAYMENTSTATUS4=?,lastpaymentstatus=?,TOTALPAID=(TOTALPAID-LASTPAYABLEAMT),TOTALST=(TOTALST-LASTST),TOTALTDS=(TOTALTDS-LASTTDS),TOTALNETPAYABLE=(TOTALNETPAYABLE-LASTNETPAYABLE) where refno=? ";
                }
                else if (NET == "NET3")
                {
                    sql = "update PAYER_EFTMULTIPLE set PAYMENTSTATUS3=?,lastpaymentstatus=?,TOTALPAID=(TOTALPAID-LASTPAYABLEAMT),TOTALST=(TOTALST-LASTST),TOTALTDS=(TOTALTDS-LASTTDS),TOTALNETPAYABLE=(TOTALNETPAYABLE-LASTNETPAYABLE) where refno=? ";
                }
                else if (NET == "NET2")
                {
                    sql = " update PAYER_EFTMULTIPLE set PAYMENTSTATUS2=?,lastpaymentstatus=?,TOTALPAID=(TOTALPAID-LASTPAYABLEAMT),TOTALST=(TOTALST-LASTST),TOTALTDS=(TOTALTDS-LASTTDS),TOTALNETPAYABLE=(TOTALNETPAYABLE-LASTNETPAYABLE) where refno=?";
                }
                else if (NET == "NET1")
                {
                    sql = "update PAYER_EFTMULTIPLE set PAYMENTSTATUS1=?,lastpaymentstatus=?,TOTALPAID=(TOTALPAID-LASTPAYABLEAMT),TOTALST=(TOTALST-LASTST),TOTALTDS=(TOTALTDS-LASTTDS),TOTALNETPAYABLE=(TOTALNETPAYABLE-LASTNETPAYABLE) where refno=? ";
                }

            }
            else
            {
                if (NET == "NET5")
                {
                    sql = " update PAYER_EFTMULTIPLE set PAYMENTSTATUS5=?,lastpaymentstatus=?,TOTALNETPAYABLE=(TOTALNETPAYABLE-LASTNETPAYABLE) where refno=?";
                }
                else if (NET == "NET4")
                {
                    sql = " update PAYER_EFTMULTIPLE set PAYMENTSTATUS4=?,lastpaymentstatus=?,TOTALNETPAYABLE=(TOTALNETPAYABLE-LASTNETPAYABLE) where refno=? ";
                }
                else if (NET == "NET3")
                {
                    sql = "update PAYER_EFTMULTIPLE set PAYMENTSTATUS3=?,lastpaymentstatus=?,TOTALNETPAYABLE=(TOTALNETPAYABLE-LASTNETPAYABLE) where refno=?";
                }
                else if (NET == "NET2")
                {
                    sql = "update PAYER_EFTMULTIPLE set PAYMENTSTATUS2=?,lastpaymentstatus=?,TOTALNETPAYABLE=(TOTALNETPAYABLE-LASTNETPAYABLE) where refno=? ";
                }
                else if (NET == "NET1")
                {
                    sql = "update PAYER_EFTMULTIPLE set PAYMENTSTATUS1=?,lastpaymentstatus=?,TOTALNETPAYABLE=(TOTALNETPAYABLE-LASTNETPAYABLE) where refno=? ";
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
                    sql = "update PAYER_EFTADVANCE set ADVSTATUS5=?,LASTPAYMENTSTATUS=?,TOTALPAID=(TOTALPAID-LASTPAYABLEAMT),TOTALST=(TOTALST-LASTST),TOTALTDS=(TOTALTDS-LASTTDS),TOTALNETPAYABLE=(TOTALNETPAYABLE-LASTNETPAYABLE) where refno=? ";
                }
                else if (ADV == "ADV4")
                {
                    sql = "update PAYER_EFTADVANCE set ADVSTATUS4=?,LASTPAYMENTSTATUS=?,TOTALPAID=(TOTALPAID-LASTPAYABLEAMT),TOTALST=(TOTALST-LASTST),TOTALTDS=(TOTALTDS-LASTTDS),TOTALNETPAYABLE=(TOTALNETPAYABLE-LASTNETPAYABLE) where refno=? ";
                }
                else if (ADV == "ADV3")
                {
                    sql = "update PAYER_EFTADVANCE set ADVSTATUS3=?,LASTPAYMENTSTATUS=?,TOTALPAID=(TOTALPAID-LASTPAYABLEAMT),TOTALST=(TOTALST-LASTST),TOTALTDS=(TOTALTDS-LASTTDS),TOTALNETPAYABLE=(TOTALNETPAYABLE-LASTNETPAYABLE) where refno=? ";
                }
                else if (ADV == "ADV2")
                {
                    sql = "update PAYER_EFTADVANCE set ADVSTATUS2=?,LASTPAYMENTSTATUS=?,TOTALPAID=(TOTALPAID-LASTPAYABLEAMT),TOTALST=(TOTALST-LASTST),TOTALTDS=(TOTALTDS-LASTTDS),TOTALNETPAYABLE=(TOTALNETPAYABLE-LASTNETPAYABLE) where refno=? ";
                }
                else if (ADV == "ADV1")
                {
                    sql = "update PAYER_EFTADVANCE set ADVSTATUS1=?,LASTPAYMENTSTATUS=?,TOTALPAID=(TOTALPAID-LASTPAYABLEAMT),TOTALST=(TOTALST-LASTST),TOTALTDS=(TOTALTDS-LASTTDS),TOTALNETPAYABLE=(TOTALNETPAYABLE-LASTNETPAYABLE) where refno=? ";
                }
            }
            else
            {
                if (ADV == "ADV5")
                {
                    sql = " update PAYER_EFTADVANCE set ADVSTATUS5=?,lastpaymentstatus=?,TOTALNETPAYABLE=(TOTALNETPAYABLE-LASTNETPAYABLE),TOTALST=(TOTALST-LASTST),TOTALTDS=(TOTALTDS-LASTTDS) where refno=? ";
                }
                else if (ADV == "ADV4")
                {
                    sql = " update PAYER_EFTADVANCE set ADVSTATUS4=?,lastpaymentstatus=?,TOTALNETPAYABLE=(TOTALNETPAYABLE-LASTNETPAYABLE),TOTALST=(TOTALST-LASTST),TOTALTDS=(TOTALTDS-LASTTDS) where refno=?";
                }
                else if (ADV == "ADV3")
                {
                    sql = " update PAYER_EFTADVANCE set ADVSTATUS3=?,lastpaymentstatus=?,TOTALNETPAYABLE=(TOTALNETPAYABLE-LASTNETPAYABLE),TOTALST=(TOTALST-LASTST),TOTALTDS=(TOTALTDS-LASTTDS) where refno=?";
                }
                else if (ADV == "ADV2")
                {
                    sql = " update PAYER_EFTADVANCE set ADVSTATUS2=?,lastpaymentstatus=?,TOTALNETPAYABLE=(TOTALNETPAYABLE-LASTNETPAYABLE),TOTALST=(TOTALST-LASTST),TOTALTDS=(TOTALTDS-LASTTDS) where refno=?";
                }
                else if (ADV == "ADV1")
                {
                    sql = "update PAYER_EFTADVANCE set ADVSTATUS1=?,lastpaymentstatus=?,TOTALNETPAYABLE=(TOTALNETPAYABLE-LASTNETPAYABLE),TOTALST=(TOTALST-LASTST),TOTALTDS=(TOTALTDS-LASTTDS) where refno=? ";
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

    #region REFUND
    public DataTable FillRefundData(string entitycode, string condquery, string searchquery, int ProvoiderIndex, string Provoider)
    {
        DataTable dt = null;
        OleDbDataAdapter adpt = null;
        OleDbCommand cmd = null;
        try
        {
            string sql = "select a.*,(CONVERT(varchar,a.REQTIME,103)+' '+ right(CONVERT(varchar,a.REQTIME,100),7))REQTIME1,(CONVERT(varchar,a.REFUNDCONFTIME,103)+ '' + right(CONVERT(varchar,a.REFUNDCONFTIME,100),7))REFUNDCONFTIME1,(case when (flag='1' and PAYSTATUSMULTIPLE='PAID') then NETPAYABLEMULTIPLE else (case when (flag='3' and PAYSTATUSADVANCE='PAID') then NETPAYABLEADVANCE else netpayble1 end)end) netpayble,'ST'=(CASE flag WHEN '1' THEN multipleST WHEN '2' THEN eftdataST WHEN '3'THEN advanceST ELSE '' END) ,'TDS'=(CASE flag WHEN '1' THEN multipleTDS WHEN '2' THEN eftdataTDS WHEN '3' THEN advanceTDS ELSE '' END)from(select a.* ,(CASE a.refno WHEN refnomultiple THEN '1'WHEN eftdarefno THEN '2'WHEN refnoadvance THEN '3'ELSE '0' END) as flag,'PAY_STATUS'=(CASE a.refno WHEN refnomultiple THEN PAYSTATUSMULTIPLE WHEN eftdarefno  THEN  paymentstatus WHEN refnoadvance THEN PAYSTATUSADVANCE ELSE'' END)  from (select a.*,b.refno refnoadvance,b.LASTPAYMENTSTATUS PAYSTATUSADVANCE,b.LASTNETPAYABLE NETPAYABLEADVANCE,b.LASTST advanceST,b.LASTTDS advanceTDS from(select a.*,b.refno refnomultiple,b.LASTPAYMENTSTATUS PAYSTATUSMULTIPLE,b.LASTNETPAYABLE NETPAYABLEMULTIPLE,b.LASTST multipleST,b.LASTTDS multipleTDS from(select a.*,b.refno eftdarefno,b.paymentstatus as paymentstatus,round(b.netpayble,0) as netpayble1,round(b.ST,0) as eftdataST,round(b.TDS,0) as eftdataTDS from (select a.*,round(b.refundreqamt,0)refundreqamt,b.reqremarks,reqby,reqtime,round(refundedamt,0)refundedamt,round(refundedst,0)refundedst,refundconfrem,refundconfby,refundconftime,refundtstatus STATUS,'condchkrefno'=(CASE a.refno WHEN  b.refno THEN b.refno ELSE 'N' END) ,b.hid,refundcancelrem from (select a.refno,a.PR_NAME,HOSPNAME ENTITYNAME,a.PR_TPAID,BILLTOT,round(CLAIMAPPAMOUNT,0)CLAIMAPPAMOUNT,HOSPCODE,TPACODE from patientinfodetails a,tpadetails b,HOSPDETAILS c,EXTENDED_CLAIMS d WHERE a.refno=b.refno AND a.refno=c.refno AND a.refno=d.refno  AND CLAIMAPPAMOUNT>0 AND CLAIM_HIST_TABLE_SZ=d.HID AND TPACODE=? )a left outer join payer_eftrefund b on(a.refno=b.refno))a left outer join payer_eftdata b on(a.refno=b.refno)) a left outer join payer_eftmultiple b on(a.refno=b.refno))a left outer join payer_eftadvance b on(a.refno=b.refno))a)a where refno is not null and refundreqamt is not null" + condquery + "  " + searchquery + "";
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

    public DataTable FillRefundSearchDetails(string entitycode, string condquery, string searchquery, string searchstr, int ProvoiderIndex, string Provoider)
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
            cmd.Parameters.AddWithValue("@vREFUNDEDST", RefundBO.Refundedst);
            cmd.Parameters.AddWithValue("@vREFUNDCONFREM", RefundBO.Refundconfrem);
            cmd.Parameters.AddWithValue("@vREFUNDCONFBY", RefundBO.Refundconftime);
            cmd.Parameters.AddWithValue("@vREFUNDCONFTIME", RefundBO.Refundconftime);
            cmd.Parameters.AddWithValue("@vREFUNDTSTATUS", RefundBO.Refundtstatus);
            cmd.Parameters.AddWithValue("@vREFUNDREQAMT5", RefundBO.Refundreqamt2);
            cmd.Parameters.AddWithValue("@vREQREMARKS5", RefundBO.Reqremarks2);
            cmd.Parameters.AddWithValue("@vPAIDAMT5", RefundBO.Paidamt2);
            cmd.Parameters.AddWithValue("@vREQBY5", RefundBO.Reqby2);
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

    public void UpdateEFTMultipleDetails(double netpayble, string paymentstatus, string refno)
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

    public void UpdateEFTDataDetails(double netpayble, string paymentstatus, string refno)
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

    public void UpdateEFTadvance(double netpayble, string paymentstatus, string refno)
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
            sql = "UPDATE payer_eftrefund set BANKCODE=?,EFTCHECKNO=?,EFTCHECKTIME=CONVERT(varchar,?,103),REFUNDEDAMT=?,REFUNDEDST=?,REFUNDCONFREM=?,REFUNDCONFBY=?,REFUNDCONFTIME=CONVERT(varchar,?,103),REFUNDTSTATUS=?,BANKCODE2=?,EFTCHECKNO2=?,EFTCHECKTIME2=CONVERT(varchar,?,103),REFUNDEDAMT2=?,REFUNDEDST2=?,REFUNDCONFREM2=?,REFUNDCONFBY2=?,REFUNDCONFTIME2=CONVERT(varchar,?,103),REFUNDTSTATUS2=? where refno=?";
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
            sql = "UPDATE payer_eftrefund set BANKCODE=?,EFTCHECKNO=?,EFTCHECKTIME=CONVERT(varchar,?,103),REFUNDEDAMT=?,REFUNDEDST=?,REFUNDCONFREM=?,REFUNDCONFBY=?,REFUNDCONFTIME=CONVERT(varchar,?,103),REFUNDTSTATUS=?,BANKCODE4=?,EFTCHECKNO4=?,EFTCHECKTIME4=CONVERT(varchar,?,103),REFUNDEDAMT4=?,REFUNDEDST4=?,REFUNDCONFREM4=?,REFUNDCONFBY4=?,REFUNDCONFTIME4=CONVERT(varchar,?,103),REFUNDTSTATUS4=? where refno=?";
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
            sql = "UPDATE payer_eftrefund set BANKCODE=?,EFTCHECKNO=?,EFTCHECKTIME=CONVERT(varchar,?,103),REFUNDEDAMT=?,REFUNDEDST=?,REFUNDCONFREM=?,REFUNDCONFBY=?,REFUNDCONFTIME=CONVERT(varchar,?,103),REFUNDTSTATUS=?,BANKCODE5=?,EFTCHECKNO5=?,EFTCHECKTIME5=CONVERT(varchar,?,103),REFUNDEDAMT5=?,REFUNDEDST5=?,REFUNDCONFREM5=?,REFUNDCONFBY5=?,REFUNDCONFTIME5=CONVERT(varchar,?,103),REFUNDTSTATUS5=? where refno=?";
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

    #region MUTIPLE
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

    public void cancelEFTMultiple(string Eftfileid, string entitycode, string userid, string confrem)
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

    public DataTable EFTMultiple(string Entitycode, string refnos)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter Da = null;
        DataTable Dt = null;
        string sql = "";
        try
        {
            Dt = new DataTable();
            sql = "select a.*,mh.Email,pb.BANKCODE from (select ROW_NUMBER() OVER (ORDER BY REFNO) AS 'SLNO',IFSCCODE,ACCTYPEID,ACCNO,BENEFICIARY,HNO,STREET,LOC,AREACODE,'' NETPAYBLE,REFNO+': '+PR_NAME Rfname,'VALID' STATUS,REFNO,HOSPCODE,HOSPNAME,ST,TDS,'' HISTORYID, '' BILLAMT,'' PAYAMT,'' TOTALST,'' TOTALTDS,'' TOTALNETPAYABLE from(select a.REFNO,PR_NAME, HOSPCODE,ST+(ST*EDUCESS/100)+(ST*OTHERCESS/100) ST,(case when TAXEXEMPT='Y' then 0 else  (case when PANNO is null then TDSWITHOUTPAN else TDSWITHPAN end) END) TDS from  ( select a.*,PANNO,FROMDATE,TODATE,(case when b.TAXEXEMPT='Y' then   (case when CLAIMPROTIME>=FROMDATE AND CLAIMPROTIME<=TODATE THEN 'Y' else 'N' end)  else 'N' end) TAXEXEMPT  from (select a.REFNO,a.PR_NAME,HOSPCODE, dateadd(dd,0, datediff(dd,0, h.CLAIMSUBTIME))CLAIMSUBTIME, dateadd(dd,0, datediff(dd,0, b.CLAIMPROTIME))CLAIMPROTIME  from claimshistorytable h, patientinfodetails a, tpadetails b,payer_eftdata c  where b.refno=h.refno and a.refno=h.refno and h.refno=c.refno and HISTORYID=1 and TPACODE=? and PAYMENTSTATUS='PAID'  AND c.refno in(" + refnos + ")) a  left outer join  (select a.ENTITYCODE,PANNO,FROMDATE,TODATE,TAXEXEMPT from LABSYNC_ENTITIES a  left outer join PAYER_TAXEXEMPT b on(a.ENTITYCODE=b.PROVIDERCODE and b.PAYERCODE=?)) b  on (a.HOSPCODE=b.ENTITYCODE)) a left outer join payer_tdsmaster b on  (a.CLAIMSUBTIME>=FIN_YEAR_FROM and a.CLAIMSUBTIME<=FIN_YEAR_TO) where b.country='India') ab  LEFT OUTER JOIN (SELECT IFSCCODE,ACCTYPEID,ACCNO,BENEFICIARY,PROVIDERCODE,HNO,STREET,LOC, AREACODE,ENTITYNAME HOSPNAME  FROM PROVIDER_BANK a,HSENTITY_VIEW b  WHERE a.PROVIDERCODE=b.ENTITYCODE AND a.PAYERCODE=?) bc ON (ab.HOSPCODE=bc.PROVIDERCODE))a left outer join MASTERHOSPITAL MH on(a.HOSPCODE=mh.HOSPCODE) left outer join PROVIDER_BANK PB on(pb.PAYERCODE=? and pb.PROVIDERCODE=a.HOSPCODE) ";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("ventitycode1", Entitycode);
            cmd.Parameters.AddWithValue("ventitycode2", Entitycode);
            cmd.Parameters.AddWithValue("ventitycode3", Entitycode);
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

    public void ConfirmationYes(string Eftfileid, string EFTrefField, string entitycode, string userid, string ConfirmTime, string confrem)
    {
        OleDbCommand cmd = null;
        try
        {
            cmd = new OleDbCommand("PAYER_CONFIRM_EFTMULTIPLE", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("vEftfileid", Eftfileid);
            cmd.Parameters.AddWithValue("vEFTREFID", EFTrefField);
            cmd.Parameters.AddWithValue("vPAYERCODE", entitycode);
            cmd.Parameters.AddWithValue("vCONFIRMBY", userid);
            cmd.Parameters.AddWithValue("vCONFIRMTime", ConfirmTime);
            cmd.Parameters.AddWithValue("vCONFIRMREM", confrem);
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

    public DataTable EFTMultipleHisoryData(string status, string refno)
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

    #region Individual Payment Confirmation
    public DataTable IndividualEFTFileDataHistory(string eftfileid, string PAGETYPE)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter Da = null;
        DataTable Dt = null;
        string sql = "";
        string PAGETYPE1 = "";

        try
        {
            PAGETYPE1 = Convert.ToString(PAGETYPE);
            Dt = new DataTable();
            if (PAGETYPE1.Equals("OtherPayment"))
            {
                sql = "select PE.REFNO,PE.EFTFILEID,PE.PAYMENTSTATUS,PE.CONFIRMBy,PE.CONFIRMTIME,(CONVERT(VARCHAR,PE.CONFIRMTIME,103)+' '+RIGHT(CONVERT(VARCHAR,PE.CONFIRMTIME,100),7))CONFIRMTIME1,FLOOR(round(PE.NETPAYBLE,0))NETPAYBLE,PE.BankTrnID,PE.TrnDate,(CONVERT(VARCHAR,PE.TrnDate,103))TrnDate1  ,PE.Remarks,cv.PR_NAME,(CONVERT(VARCHAR,PEF.CREATIONTIME,103)+' '+RIGHT(CONVERT(VARCHAR,PEF.CREATIONTIME,100),7)) CREATIONTIME,PEF.STATUS,mh.HOSPNAME,pe.PAYABLEAMT,pe.TDS from PAYER_EFTDATA_DEDUCTION PE left outer join commonview cv on pe.REFNO=cv.REFNO left outer join PAYER_EFTFILE_DEDUCTION PEF on PE.EFTFILEID=PEF.EFTFILEID left outer join MASTERHOSPITAL MH on pe.PROVIDERCODE=mh.HOSPCODE  where pe.EFTFILEID=?";
            }
            if (PAGETYPE1.Length > 2)
            {
                sql = "select PE.REFNO,PE.EFTFILEID,PE.PAYMENTSTATUS,PE.CONFIRMBy,PE.CONFIRMTIME,(CONVERT(VARCHAR,PE.CONFIRMTIME,103)+' '+RIGHT(CONVERT(VARCHAR,PE.CONFIRMTIME,100),7))CONFIRMTIME1,FLOOR(round(PE.NETPAYBLE,0))NETPAYBLE,PE.BankTrnID,PE.TrnDate,(CONVERT(VARCHAR,PE.TrnDate,103))TrnDate1  ,PE.Remarks,cv.PR_NAME,(CONVERT(VARCHAR,PEF.CREATIONTIME,103)+' '+RIGHT(CONVERT(VARCHAR,PEF.CREATIONTIME,100),7)) CREATIONTIME,PEF.STATUS,mh.HOSPNAME,pe.PAYABLEAMT,pe.TDS from PAYER_EFTDATA PE left outer join CLAIMS_RESETTLEMENTS_INFO cr on (pe.REFNO=cr.RESET_REFNO) left outer join commonview cv on cr.REFNO=cv.REFNO left outer join PAYER_EFTFILE PEF on PE.EFTFILEID=PEF.EFTFILEID left outer join MASTERHOSPITAL MH on pe.PROVIDERCODE=mh.HOSPCODE  where pe.EFTFILEID=?";
            }
            else
            {
                sql = "select PE.REFNO,PE.EFTFILEID,PE.PAYMENTSTATUS,PE.CONFIRMBy,PE.CONFIRMTIME,(CONVERT(VARCHAR,PE.CONFIRMTIME,103)+' '+RIGHT(CONVERT(VARCHAR,PE.CONFIRMTIME,100),7))CONFIRMTIME1,FLOOR(round(PE.NETPAYBLE,0))NETPAYBLE,PE.BankTrnID,PE.TrnDate,(CONVERT(VARCHAR,PE.TrnDate,103))TrnDate1  ,PE.Remarks,cv.PR_NAME,(CONVERT(VARCHAR,PEF.CREATIONTIME,103)+' '+RIGHT(CONVERT(VARCHAR,PEF.CREATIONTIME,100),7)) CREATIONTIME,PEF.STATUS,mh.HOSPNAME,pe.PAYABLEAMT,pe.TDS from PAYER_EFTDATA PE left outer join commonview cv on pe.REFNO=cv.REFNO left outer join PAYER_EFTFILE PEF on PE.EFTFILEID=PEF.EFTFILEID left outer join MASTERHOSPITAL MH on pe.PROVIDERCODE=mh.HOSPCODE  where pe.EFTFILEID=?";
            }
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("veftfileid1", eftfileid);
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

    public void IndConfirmClaimPayment(string refno, string eftid, string UserId, string TrnDate, string EFTRefId, string confrem, string entitycode)
    {
        OleDbCommand cmd = null;
        OleDbCommand cmd1 = null;
        DataTable Gdt = null;
        CultureInfo cul = new CultureInfo("RU-ru");
        DateTime TrnDate1;
        string status = "Paid";
	refno = refno.Replace("_", "");
        try
        {
            DateTime.TryParse(TrnDate, cul, DateTimeStyles.None, out TrnDate1);
            //string query_main = "UPDATE PAYER_EFTDATA SET BankTrnID=?,PAYMENTSTATUS=?,TrnDate=?,CONFIRMBy =?,CONFIRMTIME =SYSDATETIME(),Remarks =? WHERE Replace(REFNO,'_','')=? and (select b.PAYERCODE from PAYER_EFTDATA a inner join payer_eftfile b on a.EFTFILEID=b.EFTFILEID where Replace(a.REFNO,'_','')=?)=?";
            string query_main = "UPDATE a SET BankTrnID=?,PAYMENTSTATUS=?,TrnDate=?,CONFIRMBy =?,CONFIRMTIME =getdate(),Remarks =? from PAYER_EFTDATA a inner join payer_eftfile b on a.EFTFILEID=b.EFTFILEID WHERE bank_refno=? AND b.PAYERCODE = ?";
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
                string STRsql = "UPDATE PAYER_EFTFILE SET STATUS=?,CONFIRMBY=?,CONFIRMTIME=getdate() where EFTFILEID=? ";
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
            string query_main = "UPDATE payer_eftdata SET PAYMENTSTATUS=?,CANCELMBY=?,CANCELTIME=SYSDATETIME(),CANCELREM=? WHERE REFNO=?";
            cmd = new OleDbCommand(query_main, conn);
            cmd.Parameters.AddWithValue("vSTATUS", "CANCELLED");
            cmd.Parameters.AddWithValue("vCONFIRMBY", UserId);
            cmd.Parameters.AddWithValue("vCONFIRMREM", confrem);
            cmd.Parameters.AddWithValue("vPAYERCODE", RefFileid);

            conn.Open();
            cmd.ExecuteNonQuery();
            //conn.Close();
            if (EftFilStatusUpdate(RefFileid, status))
            {
                string STRsql = "UPDATE PAYER_EFTFILE SET STATUS=?,CANCELMBY=?,CANCELTIME=SYSDATETIME(),CANCELREM=? WHERE EFTFILEID=?";
                cmd1 = new OleDbCommand(STRsql, conn);
                cmd1.Parameters.AddWithValue("vSTATUS", "CANCELLED");
                cmd1.Parameters.AddWithValue("vCONFIRMBY", UserId);
                cmd1.Parameters.AddWithValue("vCONFIRMREM", confrem);
                cmd1.Parameters.AddWithValue("vPAYERCODE", RefFileid);
                //conn.Open();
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
        OleDbDataAdapter adpt = null;
        DataTable dt = null;
        string StrSql = "";
        string StrSql1 = "";
        int totalno = 0;
        int totalpaidno = 0;
        bool flag = false;
        try
        {
            StrSql = "select COUNT(refno) refno from PAYER_EFTDATA where EFTFILEID=?";
            cmd = new OleDbCommand(StrSql, conn);
            cmd.Parameters.AddWithValue("vEFTREFID", EftId);
            if (status.Equals("Paid"))
            {
                StrSql1 = "select COUNT(refno) refno from PAYER_EFTDATA where EFTFILEID=? and PAYMENTSTATUS='Paid'";
            }
            else
            {
                StrSql1 = "select COUNT(refno) refno from PAYER_EFTDATA where EFTFILEID=? and PAYMENTSTATUS='CANCELLED'";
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
            //cmd = new OleDbCommand("GetClaimCount", conn);
            //cmd.CommandType = CommandType.StoredProcedure;
            //cmd.Parameters.AddWithValue("vEFTREFID", EftId);
            //cmd.Parameters.AddWithValue("vStatus", status);
            //adpt = new OleDbDataAdapter(cmd);
            //dt = new DataTable();
            //adpt.Fill(dt);
            //if (dt.Rows.Count > 0)
            //{
            //    if (Convert.ToInt32(dt.Rows[0]["DiffClaims"]) == 0)
            //    {
            //        flag = true;
            //    }
            //}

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
            qry = "select EFTFILEID from PAYER_EFTDATA with (nolock) where BANK_REFNO = Replace(?, '_', '') and paymentstatus='UNPAID'";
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
            //qry = "select REFNO,EFTFILEID,BankTrnID,convert(varchar,TrnDate,103)TrnDate,PAYMENTSTATUS,(convert(varchar,CONFIRMTIME,103)+' '+RIGHT(convert(varchar,CONFIRMTIME,100),7))CONFIRMTIME,CONFIRMBy from PAYER_EFTDATA where Replace(REFNO,'_','') in (" + REFNO + ") Union Select ALTREFNO REFNO,EFTFILEID,BankTrnID,Convert(Varchar,TrnDate,103)TrnDate,PAYMENTSTATUS,(Convert(Varchar,CONFIRMTIME,103)+' '+RIGHT(Convert(Varchar,CONFIRMTIME,100),7))CONFIRMTIME,CONFIRMBy from PAYER_EFTDATA_DEDUCTION where Replace(ALTREFNO,'_','') In (" + REFNO + ")";
            qry = "select REFNO,EFTFILEID,BankTrnID,convert(varchar,TrnDate,103)TrnDate,PAYMENTSTATUS,(convert(varchar,CONFIRMTIME,103)+' '+RIGHT(convert(varchar,CONFIRMTIME,100),7))CONFIRMTIME,CONFIRMBy from PAYER_EFTDATA with (nolock) where BANK_REFNO in (" + REFNO + ") Union Select ALTREFNO REFNO,EFTFILEID,BankTrnID,Convert(Varchar,TrnDate,103)TrnDate,PAYMENTSTATUS,(Convert(Varchar,CONFIRMTIME,103)+' '+RIGHT(Convert(Varchar,CONFIRMTIME,100),7))CONFIRMTIME,CONFIRMBy from PAYER_EFTDATA_DEDUCTION with (nolock) where ALTREFNO In (" + REFNO + ")";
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
            query_main = "select count(a.REFNO) from CLAIMS_RESETTLEMENTS_INFO a left outer join payer_eftdata c on a.RESET_REFNO=c.REFNO where a.ENTITYCODE=@entitycode and a.RESETTLEMENT_AMT>0 and a.CREATEDON is not null and c.EFTFILEID is null";
            cmd = new SqlCommand(query_main, conn1);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            adpt = new SqlDataAdapter(cmd);
            Gdt = new DataTable();
            adpt.Fill(Gdt);
            long unpaidcnt = Convert.ToInt64(Gdt.Rows[0].ItemArray.GetValue(0).ToString());

            if (unpaidcnt > 0)
            {
                cmd1 = conn1.CreateCommand();
                //cmd1.CommandText = "Resettle_PAYER_CALCEFTTAXTDS_claimhead";
                cmd1.CommandText = "PAYER_RECALC_EFTTAXTDS_RESET";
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
            query_main = "select count(a.REFNO) from CLAIMS_RESETTLEMENTS_INFO a left outer join payer_eftdata c on a.RESET_REFNO=c.REFNO where a.ENTITYCODE=? and a.RESETTLEMENT_AMT>0 and a.CREATEDON is not null and c.EFTFILEID is null and a.REFNO=?";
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
                cmd1.CommandText = "Resettle_PAYER_CALCEFTTAXTDS_claimhead_REFNO";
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
    
    public bool isEFTIdGenerated(string refno)
    {
        OleDbCommand cmd = null;
        OleDbDataReader odr = null;
        bool isExist = false;
        try
        {
            string sql = "SELECT EFTFILEID FROM PAYER_EFTDATA WHERE REFNO=?";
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

    public void TdsExemptionCalculation(string refno, string entitycode, string paymentstatus)
    {
        OleDbCommand cmd = null;
        try
        {
            cmd = conn.CreateCommand();
            cmd.CommandText = "USP_TDS_EXEMPTION_CALC";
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
            if (cmd != null) cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
    }

    public void ResettleTdsExemptionCalculation(string refno, string entitycode, string paymentstatus)
    {
        OleDbCommand cmd = null;
        try
        {
            cmd = conn.CreateCommand();
            cmd.CommandText = "USP_TDS_EXEMPTION_CALC_RESETTLE";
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
            if (cmd != null) cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
    }

    #region Tax Payment
    public DataTable FillEFTFilesTax(string searchquery, string query_main, string searchstr, string entitycode, string UserZoneGroupAffEnable, string userid)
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

    public void InsertTaxPayeeDataClaimsHeadEnable(string entitycode)
    {
        string query_main = "";
        OleDbCommand cmd1 = null;
        OleDbDataAdapter adpt = null;
        DataTable Gdt = null;
        try
        {
            cmd1 = conn.CreateCommand();
            cmd1.CommandText = "USP_INSERT_TAXPAYEE";
            cmd1.CommandType = CommandType.StoredProcedure;
            cmd1.Parameters.AddWithValue("@entitycode", entitycode);
            conn.Open();
            cmd1.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (Gdt != null) Gdt.Dispose();
            if (cmd1 != null) cmd1.Dispose();
            if (adpt != null) adpt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
    }
    #endregion

    #region Other Payment
public void CreateEftOtherPayment_KMB(PayerEFTFileBO ObjEFTFileBo, DataTable dt)
    {
        SqlCommand eftcmd = null;
        try
        {
            eftcmd = conn1.CreateCommand();
            eftcmd.CommandText = "PAYER_CREATE_EFTPAYMENT_PKG$Payer_Create_EftOherPayment_KMB_Repro";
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
            eftcmd.Parameters.AddWithValue("@vType", ObjEFTFileBo.Type);
            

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

    public void CreateEftOtherPayment(PayerEFTFileBO ObjEFTFileBo, DataTable dt)
    {
        SqlCommand eftcmd = null;
        try
        {
            eftcmd = conn1.CreateCommand();
            //eftcmd.CommandText = "PAYER_CREATE_EFTPAYMENT_PKG$Payer_Create_EftOherPayment";
            eftcmd.CommandText = "PAYER_CREATE_EFTPAYMENT_PKG$Payer_Create_EftOherPayment_KMB";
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
            eftcmd.Parameters.AddWithValue("vType", ObjEFTFileBo.Type);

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

    public DataTable OtherPaymentIndividualEFTFileDataHistory(string eftfileid, string PAGETYPE)
    {
        SqlCommand cmd = null;
        SqlDataAdapter Da = null;
        DataTable Dt = null;
        try
        {
            Dt = new DataTable();
            cmd = conn1.CreateCommand();
            cmd.CommandText = "USP_EFTFILE";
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

    public void IndConfirmClaimOtherPayment(string refno, string eftid, string UserId, string TrnDate, string EFTRefId, string confrem, string entitycode)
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
            //string query_main = "UPDATE PAYER_EFTDATA_DEDUCTION SET BankTrnID=?,PAYMENTSTATUS=?,TrnDate=?,CONFIRMBy =?,CONFIRMTIME =SYSDATETIME(),Remarks =? WHERE Replace(ALTREFNO,'_','')= Replace(?,'_','') and (select b.PAYERCODE from PAYER_EFTDATA_DEDUCTION a inner join PAYER_EFTFILE_DEDUCTION b on a.EFTFILEID=b.EFTFILEID where Replace(a.ALTREFNO,'_','')= Replace(?,'_',''))=?";
            string query_main = "UPDATE PAYER_EFTDATA_DEDUCTION SET BankTrnID=?,PAYMENTSTATUS=?,TrnDate=?,CONFIRMBy =?,CONFIRMTIME =getdate(),Remarks =? from PAYER_EFTDATA_DEDUCTION a inner join PAYER_EFTFILE_DEDUCTION b on a.EFTFILEID=b.EFTFILEID WHERE a.ALTREFNO= Replace(?,'_','') and b.PAYERCODE=?";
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
            if (OtherPaymentEftFilStatusUpdate(eftid, status))
            {
                string STRsql = "UPDATE PAYER_EFTFILE_DEDUCTION SET STATUS=?,CONFIRMBY=?,CONFIRMTIME=getdate() where EFTFILEID=? ";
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

    public bool OtherPaymentEftFilStatusUpdate(string EftId, string status)
    {
        OleDbCommand cmd = null;
        OleDbCommand cmd1 = null;
        OleDbDataAdapter adpt = null;
        DataTable dt = null;
        string StrSql = "";
        string StrSql1 = "";
        int totalno = 0;
        int totalpaidno = 0;
        bool flag = false;
        try
        {
            StrSql = "select COUNT(refno) refno from PAYER_EFTDATA_DEDUCTION where EFTFILEID=?";
            cmd = new OleDbCommand(StrSql, conn);
            cmd.Parameters.AddWithValue("vEFTREFID", EftId);
            if (status.Equals("Paid"))
            {
                StrSql1 = "select COUNT(refno) refno from PAYER_EFTDATA_DEDUCTION where EFTFILEID=? and PAYMENTSTATUS='Paid'";
            }
            else
            {
                StrSql1 = "select COUNT(refno) refno from PAYER_EFTDATA_DEDUCTION where EFTFILEID=? and PAYMENTSTATUS='CANCELLED'";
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

    public void OtherPaymentIndCancelClaimPayment(string RefFileid, string UserId, string confrem)
    {
        OleDbCommand cmd = null;
        OleDbCommand cmd1 = null;
        DataTable Gdt = null;
        string status = "CANCELLED";
        try
        {
            string query_main = "UPDATE PAYER_EFTDATA_DEDUCTION SET PAYMENTSTATUS=?,CANCELMBY=?,CANCELTIME=SYSDATETIME(),CANCELREM=? WHERE ALTREFNO=?";
            cmd = new OleDbCommand(query_main, conn);
            cmd.Parameters.AddWithValue("vSTATUS", "CANCELLED");
            cmd.Parameters.AddWithValue("vCONFIRMBY", UserId);
            cmd.Parameters.AddWithValue("vCONFIRMREM", confrem);
            cmd.Parameters.AddWithValue("vPAYERCODE", RefFileid);

            conn.Open();
            cmd.ExecuteNonQuery();
            //conn.Close();
            if (EftFilStatusUpdate(RefFileid, status))
            {
                string STRsql = "UPDATE PAYER_EFTFILE_DEDUCTION SET STATUS=?,CANCELMBY=?,CANCELTIME=SYSDATETIME(),CANCELREM=? WHERE EFTFILEID=?";
                cmd1 = new OleDbCommand(STRsql, conn);
                cmd1.Parameters.AddWithValue("vSTATUS", "CANCELLED");
                cmd1.Parameters.AddWithValue("vCONFIRMBY", UserId);
                cmd1.Parameters.AddWithValue("vCONFIRMREM", confrem);
                cmd1.Parameters.AddWithValue("vPAYERCODE", RefFileid);
                //conn.Open();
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


    public DataTable FillOtherPaymentFailureData(string entitycode, string condquery, int ProvoiderIndex, string Provoider, string UserZoneGroupAffEnable, string UserId)
    {
        DataTable dt = null;
        OleDbDataAdapter adpt = null;
        string sql = "";
        OleDbCommand cmd = null;
        try
        {
            if (UserZoneGroupAffEnable != "Y")
            {
                //sql = " select ab.REFNO,PR_NAME,ENTITYNAME,HISTORYID,CLAIMPROTIME,CLAIMAPPAMOUNT, round(yz.NETPAYABLE,0)BILLTOT,HOSPCODE,TPACODE,yz.EFTFILEID,INFORMBY, (CONVERT(varchar,INFORMTIME,103)+' '+RIGHT(CONVERT(varchar,INFORMTIME,100),7))INFORMTIME ,FAILURE_REASON,FAILURECANCELREM, FAILURE_ENTRYBY,(CONVERT(varchar,FAILURE_ENTRYBYTIME,103)+' '+RIGHT(CONVERT(varchar,FAILURE_ENTRYBYTIME,100),7))FAILURE_ENTRYBYTIME , FAILURESTATUS,'N' CHKBOX,INFORMTIME as INFORMTIME1,FAILURE_ENTRYBYTIME as FAILURE_ENTRYBYTIME1,ab.TPAZONE   from(SELECT a.REFNO,PR_NAME,HOSPNAME ENTITYNAME,CLAIMPROTIME,ROUND(CLAIMAPPAMOUNT,0) CLAIMAPPAMOUNT, HOSPCODE,TPACODE,TPAZONE FROM patientinfodetails a,tpadetails c,hospdetails d  WHERE  a.refno=c.refno and a.refno=d.refno     AND TPACODE=?) ab  right outer join PAYER_EFTFAILURE_OTHERPAYMENT yz on(ab.refno=yz.refno) where ab.refno is not null" + condquery;
                sql = " select ab.REFNO ,yz.altrefno,PR_NAME,ENTITYNAME ,HISTORYID,CLAIMPROTIME,CLAIMAPPAMOUNT,PE.OTHER_DEDUCTION_AMT, round(yz.NETPAYABLE,0)BILLTOT,HOSPCODE,TPACODE,yz.EFTFILEID,INFORMBY,(CONVERT(varchar,INFORMTIME,103)+' '+RIGHT(CONVERT(varchar,INFORMTIME,100),7))INFORMTIME ,FAILURE_REASON,FAILURECANCELREM, FAILURE_ENTRYBY,(CONVERT(varchar,FAILURE_ENTRYBYTIME,103)+' '+RIGHT(CONVERT(varchar,FAILURE_ENTRYBYTIME,100),7))FAILURE_ENTRYBYTIME , FAILURESTATUS,'N' CHKBOX,INFORMTIME as INFORMTIME1,FAILURE_ENTRYBYTIME as FAILURE_ENTRYBYTIME1,ab.TPAZONE   from(SELECT a.REFNO,PR_NAME,HOSPNAME ENTITYNAME,CLAIMPROTIME,ROUND(CLAIMAPPAMOUNT,0) CLAIMAPPAMOUNT, HOSPCODE,TPACODE,TPAZONE FROM patientinfodetails a,tpadetails c,hospdetails d  WHERE  a.refno=c.refno and a.refno=d.refno     AND TPACODE=?) ab Left Outer Join PAYER_EFTDATA_DEDUCTION PE On PE.REFNO=ab.REFNO  right outer join PAYER_EFTFAILURE_OTHERPAYMENT yz on(ab.refno=yz.refno) where ab.refno is not null" + condquery;
            }
            else
            {
               // sql = " select z.* from (select ab.REFNO,PR_NAME,ENTITYNAME,HISTORYID,CLAIMPROTIME,CLAIMAPPAMOUNT, round(yz.NETPAYABLE,0)BILLTOT,HOSPCODE,TPACODE,yz.EFTFILEID,INFORMBY, (CONVERT(varchar,INFORMTIME,103)+' '+RIGHT(CONVERT(varchar,INFORMTIME,100),7))INFORMTIME ,FAILURE_REASON,FAILURECANCELREM, FAILURE_ENTRYBY,(CONVERT(varchar,FAILURE_ENTRYBYTIME,103)+' '+RIGHT(CONVERT(varchar,FAILURE_ENTRYBYTIME,100),7))FAILURE_ENTRYBYTIME , FAILURESTATUS,'N' CHKBOX,INFORMTIME as INFORMTIME1,FAILURE_ENTRYBYTIME as FAILURE_ENTRYBYTIME1,ab.TPAZONE  from(SELECT a.REFNO,PR_NAME,HOSPNAME ENTITYNAME,CLAIMPROTIME,ROUND(CLAIMAPPAMOUNT,0) CLAIMAPPAMOUNT, HOSPCODE,TPACODE,TPAZONE FROM patientinfodetails a,tpadetails c,hospdetails d  WHERE  a.refno=c.refno and a.refno=d.refno AND TPACODE=?) ab  right outer join PAYER_EFTFAILURE_OTHERPAYMENT yz on(ab.refno=yz.refno) where ab.refno is not null " + condquery + " )z LEFT OUTER JOIN ZONEGROUPZONEAFFILIATION ZZ on z.TPAZONE=ZZ.ZONENAME LEFT OUTER JOIN ZONEGROUPUSERIDAFFILIATION ZU on ZZ.ZONEGROUPID=ZU.ZONEGROUPID where zu.USERID=? ";
                sql = " select z.* from ( select ab.REFNO,yz.altrefno,PR_NAME,ENTITYNAME,HISTORYID,CLAIMPROTIME,CLAIMAPPAMOUNT,PE.OTHER_DEDUCTION_AMT, round(yz.NETPAYABLE,0)BILLTOT,HOSPCODE,TPACODE,yz.EFTFILEID,INFORMBY, (CONVERT(varchar,INFORMTIME,103)+' '+RIGHT(CONVERT(varchar,INFORMTIME,100),7))INFORMTIME ,FAILURE_REASON,FAILURECANCELREM, FAILURE_ENTRYBY,(CONVERT(varchar,FAILURE_ENTRYBYTIME,103)+' '+RIGHT(CONVERT(varchar,FAILURE_ENTRYBYTIME,100),7))FAILURE_ENTRYBYTIME , FAILURESTATUS,'N' CHKBOX,INFORMTIME as INFORMTIME1,FAILURE_ENTRYBYTIME as FAILURE_ENTRYBYTIME1,ab.TPAZONE  from(SELECT a.REFNO,PR_NAME,HOSPNAME ENTITYNAME,CLAIMPROTIME,ROUND(CLAIMAPPAMOUNT,0) CLAIMAPPAMOUNT, HOSPCODE,TPACODE,TPAZONE FROM patientinfodetails a,tpadetails c,hospdetails d  WHERE  a.refno=c.refno and a.refno=d.refno AND TPACODE=?) ab Left Outer Join PAYER_EFTDATA_DEDUCTION PE On PE.REFNO=ab.REFNO  right outer join PAYER_EFTFAILURE_OTHERPAYMENT yz on(ab.refno=yz.refno) where ab.refno is not null " + condquery + " )z LEFT OUTER JOIN ZONEGROUPZONEAFFILIATION ZZ on z.TPAZONE=ZZ.ZONENAME LEFT OUTER JOIN ZONEGROUPUSERIDAFFILIATION ZU on ZZ.ZONEGROUPID=ZU.ZONEGROUPID where zu.USERID=? ";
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

    public DataTable FillSearchOtherPaymentDetails(string entitycode, string condquery, string searchquery, string searchstr, int ProvoiderIndex, string Provoider, string UserZoneGroupAffEnable, string UserId)
    {//change 
        DataTable dt = null;
        OleDbDataAdapter adpt = null;
        OleDbCommand cmd = null;
        string sql = "";
        try
        {
            if (UserZoneGroupAffEnable != "Y")
            {
                sql = "select up.refno,altrefno,PR_NAME,ENTITYNAME,CLAIMPROTIME,CLAIMAPPAMOUNT,HOSPCODE,TPACODE,(case when mp.historyid is null then null else mp.historyid end )historyid,(case when mp.eftfileid is null then up.eftfileid else(CASE when mp.FAILURESTATUS='UNPAID' then up.eftfileid else mp.eftfileid end)end)eftfileid,(case when round(mp.NETPAYABLE,0) is null then round(up.BILLTOT,0) else (CASE when mp.FAILURESTATUS='UNPAID' then round(up.BILLTOT,0) else round(mp.NETPAYABLE,0) end) end)BILLTOT,(case when mp.FAILURESTATUS is null then up.FAILURESTATUS else(case when(mp.FAILURESTATUS='UNPAID') then up.FAILURESTATUS else mp.FAILURESTATUS end)end) FAILURESTATUS,(case when(mp.FAILURESTATUS='UNPAID') then '' else INFORMBY end)INFORMBY, (case when(mp.FAILURESTATUS='UNPAID') then null else CONVERT(DATETIME,INFORMTIME,103) end)INFORMTIME ,(case when(mp.FAILURESTATUS='UNPAID') then null else FAILURE_REASON end)FAILURE_REASON,(case when(mp.FAILURESTATUS='UNPAID') then '' else FAILURECANCELREM end)FAILURECANCELREM,(case when(mp.FAILURESTATUS='UNPAID') then '' else FAILURE_ENTRYBY end)FAILURE_ENTRYBY,(case when(mp.FAILURESTATUS='UNPAID') then null else CONVERT(DATETIME,FAILURE_ENTRYBYTIME,103) end)FAILURE_ENTRYBYTIME,'N' CHKBOX,FAILURE_ENTRYBYTIME as FAILURE_ENTRYBYTIME1,up.TPAZONE from  ( select mv.refno,PR_NAME,ENTITYNAME,CLAIMPROTIME,CLAIMAPPAMOUNT,HOSPCODE,TPACODE,(case when md.historyid is not null then md.historyid else mv.historyid end )historyid,(case when md.LASTEFTFILEID is not null then md.LASTEFTFILEID  else eftfileid end)eftfileid,(case when md.LASTNETPAYABLE is not null then md.LASTNETPAYABLE  else billamnt end)BILLTOT,(case when md.LASTPAYMENTSTATUS is not null then md.LASTPAYMENTSTATUS   else paymentstatus end)FAILURESTATUS,MV.TPAZONE from  (select sv.refno,PR_NAME,ENTITYNAME,historyid,CLAIMPROTIME,CLAIMAPPAMOUNT,HOSPCODE,TPACODE,(case when LASTEFTFILEID is  null then eftfileid  else LASTEFTFILEID end)eftfileid,(case when LASTNETPAYABLE is  null then netpayble  else  LASTNETPAYABLE end)billamnt,(case when LASTPAYMENTSTATUS is  null then paymentstatus  else LASTPAYMENTSTATUS end)paymentstatus,SV.TPAZONE from  ( select xy.refno,PR_NAME, ENTITYNAME,az.historyid,CLAIMPROTIME,CLAIMAPPAMOUNT,HOSPCODE,TPACODE,LASTEFTFILEID,LASTPAYABLEAMT,LASTNETPAYABLE,LASTPAYMENTSTATUS,XY.TPAZONE from  (SELECT a.REFNO,PR_NAME,HOSPNAME ENTITYNAME,CLAIMPROTIME,ROUND(CLAIMAPPAMOUNT,0) CLAIMAPPAMOUNT,HOSPCODE,TPACODE,TPAZONE FROM patientinfodetails a,tpadetails c,hospdetails d  WHERE  a.refno=c.refno and a.refno=d.refno  AND TPACODE=? AND CLAIMAPPAMOUNT IS NOT NULL union all SELECT a.REFNO,PR_NAME, d.dcname ENTITYNAME,CLAIMPROTIME,ROUND(CLAIMAPPAMOUNT,0) CLAIMAPPAMOUNT,d.DCCODE HOSPCODE,TPACODE,TPAZONE FROM op_patientinfodetails a,op_tpadetails c,op_hospdetails d WHERE  a.refno=c.refno and a.refno=d.refno  AND TPACODE=? AND CLAIMAPPAMOUNT IS NOT NULL)xy  left outer join PAYER_EFTADVANCE  az on (xy.refno=az.refno))sv left outer join (select refno,eftfileid,OTHER_DEDUCTION_AMT netpayble,paymentstatus from PAYER_EFTDATA where eftfileid is not null)bz on  (sv.refno=bz.refno) )mv left outer join (select refno,historyid,LASTEFTFILEID,LASTNETPAYABLE,LASTPAYMENTSTATUS from payer_eftmultiple) md on(mv.refno=md.refno)  )up left outer join (select refno,EFTFILEID,NETPAYABLE,FAILURESTATUS,HISTORYID,INFORMBY,INFORMTIME,FAILURE_ENTRYBY,FAILURE_ENTRYBYTIME,FAILURE_REASON,FAILURE_CANCELBY,FAILURE_CANCELTIME,FAILURECANCELREM from payer_eftfailure)mp on(up.refno=mp.refno) where up.eftfileid is not null " + condquery + searchquery;
            }
            else
            {
                //sql = "SELECT Z.* FROM(select up.refno,PR_NAME,ENTITYNAME,CLAIMPROTIME,CLAIMAPPAMOUNT,HOSPCODE,TPACODE,(case when mp.historyid is null then null else mp.historyid end )historyid,(case when mp.eftfileid is null then up.eftfileid else(CASE when mp.FAILURESTATUS='UNPAID' then up.eftfileid else mp.eftfileid end)end)eftfileid,(case when round(mp.NETPAYABLE,0) is null then round(up.BILLTOT,0) else (CASE when mp.FAILURESTATUS='UNPAID' then round(up.BILLTOT,0) else round(mp.NETPAYABLE,0) end) end)BILLTOT,(case when mp.FAILURESTATUS is null then up.FAILURESTATUS else(case when(mp.FAILURESTATUS='UNPAID') then up.FAILURESTATUS else mp.FAILURESTATUS end)end) FAILURESTATUS,(case when(mp.FAILURESTATUS='UNPAID') then '' else INFORMBY end)INFORMBY, (case when(mp.FAILURESTATUS='UNPAID') then null else CONVERT(DATETIME,INFORMTIME,103) end)INFORMTIME ,(case when(mp.FAILURESTATUS='UNPAID') then null else FAILURE_REASON end)FAILURE_REASON,(case when(mp.FAILURESTATUS='UNPAID') then '' else FAILURECANCELREM end)FAILURECANCELREM,(case when(mp.FAILURESTATUS='UNPAID') then '' else FAILURE_ENTRYBY end)FAILURE_ENTRYBY,(case when(mp.FAILURESTATUS='UNPAID') then null else CONVERT(DATETIME,FAILURE_ENTRYBYTIME,103) end)FAILURE_ENTRYBYTIME,'N' CHKBOX,FAILURE_ENTRYBYTIME as FAILURE_ENTRYBYTIME1,up.TPAZONE from  ( select mv.refno,PR_NAME,ENTITYNAME,CLAIMPROTIME,CLAIMAPPAMOUNT,HOSPCODE,TPACODE,(case when md.historyid is not null then md.historyid else mv.historyid end )historyid,(case when md.LASTEFTFILEID is not null then md.LASTEFTFILEID  else eftfileid end)eftfileid,(case when md.LASTNETPAYABLE is not null then md.LASTNETPAYABLE  else billamnt end)BILLTOT,(case when md.LASTPAYMENTSTATUS is not null then md.LASTPAYMENTSTATUS   else paymentstatus end)FAILURESTATUS,MV.TPAZONE from  (select sv.refno,PR_NAME,ENTITYNAME,historyid,CLAIMPROTIME,CLAIMAPPAMOUNT,HOSPCODE,TPACODE,(case when LASTEFTFILEID is  null then eftfileid  else LASTEFTFILEID end)eftfileid,(case when LASTNETPAYABLE is  null then netpayble  else  LASTNETPAYABLE end)billamnt,(case when LASTPAYMENTSTATUS is  null then paymentstatus  else LASTPAYMENTSTATUS end)paymentstatus,SV.TPAZONE from  ( select xy.refno,PR_NAME, ENTITYNAME,az.historyid,CLAIMPROTIME,CLAIMAPPAMOUNT,HOSPCODE,TPACODE,LASTEFTFILEID,LASTPAYABLEAMT,LASTNETPAYABLE,LASTPAYMENTSTATUS,XY.TPAZONE from  (SELECT a.REFNO,PR_NAME,HOSPNAME ENTITYNAME,CLAIMPROTIME,ROUND(CLAIMAPPAMOUNT,0) CLAIMAPPAMOUNT,HOSPCODE,TPACODE,TPAZONE FROM patientinfodetails a,tpadetails c,hospdetails d  WHERE  a.refno=c.refno and a.refno=d.refno  AND TPACODE=? AND CLAIMAPPAMOUNT IS NOT NULL)xy  left outer join PAYER_EFTADVANCE  az on (xy.refno=az.refno))sv left outer join (select refno,eftfileid,netpayble,paymentstatus from PAYER_EFTDATA where eftfileid is not null)bz on  (sv.refno=bz.refno) )mv left outer join (select refno,historyid,LASTEFTFILEID,LASTNETPAYABLE,LASTPAYMENTSTATUS from payer_eftmultiple) md on(mv.refno=md.refno)  )up left outer join (select refno,EFTFILEID,NETPAYABLE,FAILURESTATUS,HISTORYID,INFORMBY,INFORMTIME,FAILURE_ENTRYBY,FAILURE_ENTRYBYTIME,FAILURE_REASON,FAILURE_CANCELBY,FAILURE_CANCELTIME,FAILURECANCELREM from payer_eftfailure)mp on(up.refno=mp.refno) where up.eftfileid is not null" + condquery + searchquery + " )Z LEFT OUTER JOIN ZONEGROUPZONEAFFILIATION ZZ on z.TPAZONE=ZZ.ZONENAME LEFT OUTER JOIN ZONEGROUPUSERIDAFFILIATION ZU on ZZ.ZONEGROUPID=ZU.ZONEGROUPID where zu.USERID=? order by CLAIMPROTIME desc";
                sql = "SELECT Z.* FROM(select up.refno,altrefno, PR_NAME,ENTITYNAME,CLAIMPROTIME,CLAIMAPPAMOUNT,HOSPCODE,TPACODE,(case when mp.historyid is null then null else mp.historyid end )historyid,(case when mp.eftfileid is null then up.eftfileid else(CASE when mp.FAILURESTATUS='UNPAID' then up.eftfileid else mp.eftfileid end)end)eftfileid,(case when round(mp.NETPAYABLE,0) is null then round(up.BILLTOT,0) else (CASE when mp.FAILURESTATUS='UNPAID' then round(up.BILLTOT,0) else round(mp.NETPAYABLE,0) end) end)BILLTOT,(case when mp.FAILURESTATUS is null then up.FAILURESTATUS else(case when(mp.FAILURESTATUS='UNPAID') then up.FAILURESTATUS else mp.FAILURESTATUS end)end) FAILURESTATUS,(case when(mp.FAILURESTATUS='UNPAID') then '' else INFORMBY end)INFORMBY,(case when(mp.FAILURESTATUS='UNPAID') then null else CONVERT(DATETIME,INFORMTIME,103) end)INFORMTIME ,(case when(mp.FAILURESTATUS='UNPAID') then null else FAILURE_REASON end)FAILURE_REASON,(case when(mp.FAILURESTATUS='UNPAID') then '' else FAILURECANCELREM end)FAILURECANCELREM,(case when(mp.FAILURESTATUS='UNPAID') then '' else FAILURE_ENTRYBY end)FAILURE_ENTRYBY,(case when(mp.FAILURESTATUS='UNPAID') then null else CONVERT(DATETIME,FAILURE_ENTRYBYTIME,103) end)FAILURE_ENTRYBYTIME,'N' CHKBOX,FAILURE_ENTRYBYTIME as FAILURE_ENTRYBYTIME1,up.TPAZONE from  ( select mv.refno,ALTREFNO, PR_NAME,ENTITYNAME,CLAIMPROTIME,CLAIMAPPAMOUNT,HOSPCODE,TPACODE,(case when md.historyid is not null then md.historyid else mv.historyid end )historyid,(case when md.LASTEFTFILEID is not null then md.LASTEFTFILEID  else eftfileid end)eftfileid,(case when md.LASTNETPAYABLE is not null then md.LASTNETPAYABLE  else billamnt end)BILLTOT,(case when md.LASTPAYMENTSTATUS is not null then md.LASTPAYMENTSTATUS   else paymentstatus end)FAILURESTATUS,MV.TPAZONE from  (select sv.refno,ALTREFNO,PR_NAME,ENTITYNAME,historyid,CLAIMPROTIME,CLAIMAPPAMOUNT,HOSPCODE,TPACODE,(case when LASTEFTFILEID is  null then eftfileid  else LASTEFTFILEID end)eftfileid,(case when LASTNETPAYABLE is  null then netpayble  else  LASTNETPAYABLE end)billamnt,(case when LASTPAYMENTSTATUS is  null then paymentstatus  else LASTPAYMENTSTATUS end)paymentstatus,SV.TPAZONE from  ( select xy.refno,PR_NAME, ENTITYNAME,az.historyid,CLAIMPROTIME,CLAIMAPPAMOUNT,HOSPCODE,TPACODE,LASTEFTFILEID,LASTPAYABLEAMT,LASTNETPAYABLE,LASTPAYMENTSTATUS,XY.TPAZONE from  (SELECT a.REFNO,PR_NAME,HOSPNAME ENTITYNAME,CLAIMPROTIME,ROUND(CLAIMAPPAMOUNT,0) CLAIMAPPAMOUNT,HOSPCODE,TPACODE,TPAZONE FROM patientinfodetails a,tpadetails c,hospdetails d  WHERE  a.refno=c.refno and a.refno=d.refno  AND TPACODE=? AND CLAIMAPPAMOUNT IS NOT NULL  union all SELECT a.REFNO,PR_NAME, d.dcname ENTITYNAME,CLAIMPROTIME,ROUND(CLAIMAPPAMOUNT,0) CLAIMAPPAMOUNT,d.DCCODE HOSPCODE,TPACODE,TPAZONE FROM op_patientinfodetails a,op_tpadetails c,op_hospdetails d WHERE  a.refno=c.refno and a.refno=d.refno  AND TPACODE=? AND CLAIMAPPAMOUNT IS NOT NULL)xy  left outer join PAYER_EFTADVANCE  az on (xy.refno=az.refno))sv left outer join (select refno,ALTREFNO, eftfileid,OTHER_DEDUCTION_AMT netpayble,paymentstatus from PAYER_EFTDATA_DEDUCTION where eftfileid is not null )bz on  (sv.refno=bz.refno) )mv left outer join (select refno,historyid,LASTEFTFILEID,LASTNETPAYABLE,LASTPAYMENTSTATUS from PAYER_EFTMULTIPLE) md on(mv.refno=md.refno)  )up left outer join (select refno,EFTFILEID,NETPAYABLE,FAILURESTATUS,HISTORYID,INFORMBY,INFORMTIME,FAILURE_ENTRYBY,FAILURE_ENTRYBYTIME,FAILURE_REASON,FAILURE_CANCELBY,FAILURE_CANCELTIME,FAILURECANCELREM from PAYER_EFTFAILURE_OTHERPAYMENT)mp on(up.refno=mp.refno) where up.eftfileid is not null " + condquery + searchquery + "  )Z LEFT OUTER JOIN ZONEGROUPZONEAFFILIATION ZZ on z.TPAZONE=ZZ.ZONENAME LEFT OUTER JOIN ZONEGROUPUSERIDAFFILIATION ZU on ZZ.ZONEGROUPID=ZU.ZONEGROUPID where zu.USERID=? order by CLAIMPROTIME desc ";
            }
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("ventitycode", entitycode);
            cmd.Parameters.AddWithValue("ventitycode1", entitycode);
            if (ProvoiderIndex > 0)
            {
                cmd.Parameters.AddWithValue("vHOSPCODE", Provoider);
            }
            if (searchquery.Length > 2)
            {
                cmd.Parameters.AddWithValue("vsearchstr1", searchstr);
                cmd.Parameters.AddWithValue("vsearchstr2", searchstr);
                cmd.Parameters.AddWithValue("vsearchstr3", searchstr);
                cmd.Parameters.AddWithValue("vsearchstr4", searchstr);
            }
            if (UserZoneGroupAffEnable == "Y")
            {
                cmd.Parameters.AddWithValue("vUSERID", UserId);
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

    public DataTable LoadOtherPaymentFailureData(string refno)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter Da = null;
        DataTable Dt = null;
        string sql = "";
        try
        {
            Dt = new DataTable();
            sql = "select * from PAYER_EFTFAILURE_OTHERPAYMENT where altrefno=?";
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

    public void UpdateOtherPaymentEFTDetails(string EFT, string CanceledBy, string Remarks, string refno)
    {
        OleDbCommand cmd = null;
        string sql = "";
        try
        {
            if (EFT == "EFT5")
            {
                sql = "update PAYER_EFTFAILURE_OTHERPAYMENT set FAILURE_CANCELBY=?,FAILURE_CANCELTIME=SYSDATETIME(),FAILURECANCELREM=?,FAILURESTATUS=?, FAILURE_CANCELBY5=?,FAILURE_CANCELTIME5=SYSDATETIME(),FAILURECANCELREM5=?,FAILURESTATUS5=?  where ALTREFNO=?";
            }
            else if (EFT == "EFT4")
            {
                sql = " update PAYER_EFTFAILURE_OTHERPAYMENT set FAILURE_CANCELBY=?,FAILURE_CANCELTIME=SYSDATETIME(),FAILURECANCELREM=?,FAILURESTATUS=?, FAILURE_CANCELBY4=?,FAILURE_CANCELTIME4=SYSDATETIME(),FAILURECANCELREM4=?,FAILURESTATUS4=?  where ALTREFNO=? ";
            }
            else if (EFT == "EFT3")
            {
                sql = "update PAYER_EFTFAILURE_OTHERPAYMENT set FAILURE_CANCELBY=?,FAILURE_CANCELTIME=SYSDATETIME(),FAILURECANCELREM=?,FAILURESTATUS=?, FAILURE_CANCELBY3=?,FAILURE_CANCELTIME3=SYSDATETIME(),FAILURECANCELREM3=?,FAILURESTATUS3=?  where ALTREFNO=? ";
            }
            else if (EFT == "EFT2")
            {
                sql = "update PAYER_EFTFAILURE_OTHERPAYMENT set FAILURE_CANCELBY=?,FAILURE_CANCELTIME=SYSDATETIME(),FAILURECANCELREM=?,FAILURESTATUS=?, FAILURE_CANCELBY2=?,FAILURE_CANCELTIME2=SYSDATETIME(),FAILURECANCELREM2=?,FAILURESTATUS2=?  where ALTREFNO=?";
            }
            else if (EFT == "EFT1")
            {
                sql = " update PAYER_EFTFAILURE_OTHERPAYMENT set FAILURE_CANCELBY=?,FAILURE_CANCELTIME=SYSDATETIME(),FAILURECANCELREM=?,FAILURESTATUS=?, FAILURE_CANCELBY1=?,FAILURE_CANCELTIME1=SYSDATETIME(),FAILURECANCELREM1=?,FAILURESTATUS1=?  where ALTREFNO=? ";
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

    public DataTable OtherPaymentEFTMultipleCount(string refno)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter Da = null;
        DataTable Dt = null;
        string sql = "";
        try
        {
            Dt = new DataTable();
            sql = "select * from PAYER_EFTMULTIPLE where refno=?";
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

    public void UpdateOtherPaymentConfirmEFTDetails(string EFT, EPaymentFailureBO FailureBO, string FnStatus, string Hospcode)
    {
        OleDbCommand cmd = null;
        string sql = "";
        try
        {
            if (FnStatus == "Update")
            {
                if (EFT == "EFT1")
                {
                    sql = "update PAYER_EFTFAILURE_OTHERPAYMENT set HISTORYID=HISTORYID+1,EFTFILEID=?,NETPAYABLE=?,INFORMBY=?,INFORMTIME=CONVERT(DATETIME,?,103),FAILURE_ENTRYBY=?,FAILURE_ENTRYBYTIME=SYSDATETIME(),FAILURE_REASON=?,FAILURESTATUS=?, EFTFILEID1=?,NETPAYABLE1=?,INFORMBY1=?,INFORMTIME1=CONVERT(DATETIME,?,103),FAILURE_ENTRYBY1=?,FAILURE_ENTRYBYTIME1=SYSDATETIME(),FAILURE_REASON1=?,FAILURESTATUS1=? where AltRefno=? ";
                }
                else if (EFT == "EFT2")
                {
                    sql = "update PAYER_EFTFAILURE_OTHERPAYMENT set HISTORYID=HISTORYID+1,EFTFILEID=?,NETPAYABLE=?,INFORMBY=?,INFORMTIME=CONVERT(DATETIME,?,103),FAILURE_ENTRYBY=?,FAILURE_ENTRYBYTIME=SYSDATETIME(),FAILURE_REASON=?,FAILURESTATUS=?, EFTFILEID2=?,NETPAYABLE2=?,INFORMBY2=?,INFORMTIME2=CONVERT(DATETIME,?,103),FAILURE_ENTRYBY2=?,FAILURE_ENTRYBYTIME2=SYSDATETIME(),FAILURE_REASON2=?,FAILURESTATUS2=? where AltRefno=? ";
                }
                else if (EFT == "EFT3")
                {
                    sql = "update PAYER_EFTFAILURE_OTHERPAYMENT set HISTORYID=HISTORYID+1,EFTFILEID=?,NETPAYABLE=?,INFORMBY=?,INFORMTIME=CONVERT(DATETIME,?,103),FAILURE_ENTRYBY=?,FAILURE_ENTRYBYTIME=SYSDATETIME(),FAILURE_REASON=?,FAILURESTATUS=?, EFTFILEID3=?,NETPAYABLE3=?,INFORMBY3=?,INFORMTIME3=CONVERT(DATETIME,?,103),FAILURE_ENTRYBY3=?,FAILURE_ENTRYBYTIME3=SYSDATETIME(),FAILURE_REASON3=?,FAILURESTATUS3=? where AltRefno=? ";
                }
                else if (EFT == "EFT4")
                {
                    sql = "update PAYER_EFTFAILURE_OTHERPAYMENT set HISTORYID=HISTORYID+1,EFTFILEID=?,NETPAYABLE=?,INFORMBY=?,INFORMTIME=CONVERT(DATETIME,?,103),FAILURE_ENTRYBY=?,FAILURE_ENTRYBYTIME=SYSDATETIME(),FAILURE_REASON=?,FAILURESTATUS=?, EFTFILEID4=?,NETPAYABLE4=?,INFORMBY4=?,INFORMTIME4=CONVERT(DATETIME,?,103),FAILURE_ENTRYBY4=?,FAILURE_ENTRYBYTIME4=SYSDATETIME(),FAILURE_REASON4=?,FAILURESTATUS4=? where AltRefno=? ";
                }
                else if (EFT == "EFT5")
                {
                    sql = "update PAYER_EFTFAILURE_OTHERPAYMENT set HISTORYID=HISTORYID+1,EFTFILEID=?,NETPAYABLE=?,INFORMBY=?,INFORMTIME=CONVERT(DATETIME,?,103),FAILURE_ENTRYBY=?,FAILURE_ENTRYBYTIME=SYSDATETIME(),FAILURE_REASON=?,FAILURESTATUS=?, EFTFILEID5=?,NETPAYABLE5=?,INFORMBY5=?,INFORMTIME5=CONVERT(DATETIME,?,103),FAILURE_ENTRYBY5=?,FAILURE_ENTRYBYTIME5=SYSDATETIME(),FAILURE_REASON5=?,FAILURESTATUS5=? where AltRefno=? ";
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
                cmd.Parameters.AddWithValue("vrefno", FailureBO.AltRefno);
                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
            }
            else if (FnStatus == "Insert")
            {
                sql = "insert into PAYER_EFTFAILURE_OTHERPAYMENT(REFNO,ALTREFNO,PROVIDERCODE,BILLAMT,HISTORYID,EFTSTATUS,EFTFILEID,NETPAYABLE,INFORMBY,INFORMTIME,FAILURE_ENTRYBY,FAILURE_ENTRYBYTIME,FAILURE_REASON,FAILURESTATUS,EFTFILEID1,NETPAYABLE1,INFORMBY1,INFORMTIME1,FAILURE_ENTRYBY1,FAILURE_ENTRYBYTIME1,FAILURE_REASON1,FAILURESTATUS1) values(?,?,?,?,?,?,?,?,?,CONVERT(datetime,?,103),?,SYSDATETIME(),?,?,?,?,?,CONVERT(datetime,?,103),?,SYSDATETIME(),?,?)";
                cmd = new OleDbCommand(sql, conn);
                cmd.Parameters.AddWithValue("vrefno", FailureBO.Refno);
                cmd.Parameters.AddWithValue("AltRefno", FailureBO.AltRefno);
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

    public DataTable OtherPaymentEFTFileDataHistory(string eftfileid)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter Da = null;
        DataTable Dt = null;
        string sql = "";
        try
        {
            Dt = new DataTable();
            sql = "SELECT a.REFNO,PR_NAME,TPAZONE,HOSPNAME,PR_TPAID,CLAIMSTATUS,CLAIMPROTIME,FLOOR(CLAIMAPPAMOUNT)CLAIMAPPAMOUNT,b.* FROM commonview a,(SELECT REFNO,a.EFTFILEID,FLOOR(BILLAMT)BILLAMT,STATUS,CONVERT(varchar,CREATIONTIME,103) CREATIONTIME,CONVERT(varchar,b.CONFIRMTIME,103) CONFIRMTIME,FLOOR(TOTALAMT)TOTALAMT,TOTALCOUNT FROM PAYER_EFTDATA a,PAYER_EFTFILE b WHERE a.EFTFILEID=b.EFTFILEID AND b.EFTFILEID=? ) b WHERE a. refno=b.refno UNION SELECT a.REFNO,PR_NAME,TPAZONE,HOSPNAME,PR_TPAID,CLAIMSTATUS,CLAIMPROTIME,FLOOR(CLAIMAPPAMOUNT)CLAIMAPPAMOUNT,b.* FROM commonview a,(SELECT REFNO,a.LASTEFTFILEID,FLOOR(BILLAMT)BILLAMT,STATUS,CONVERT(varchar,CREATIONTIME,103) CREATIONTIME,CONVERT(varchar,CONFIRMTIME,103) CONFIRMTIME,FLOOR(TOTALAMT)TOTALAMT,TOTALCOUNT FROM PAYER_EFTADVANCE a,PAYER_EFTFILE b WHERE a.LASTEFTFILEID=b.EFTFILEID AND b.EFTFILEID=?) b WHERE a. refno=b.refno UNION SELECT a.REFNO,PR_NAME,TPAZONE,HOSPNAME,PR_TPAID,CLAIMSTATUS,CLAIMPROTIME,FLOOR(CLAIMAPPAMOUNT)CLAIMAPPAMOUNT,b.* FROM commonview a,(SELECT REFNO,a.LASTEFTFILEID,FLOOR(BILLAMT)BILLAMT,STATUS,CONVERT(varchar,CREATIONTIME,103) CREATIONTIME,CONVERT(varchar,CONFIRMTIME,103) CONFIRMTIME,FLOOR(TOTALAMT)TOTALAMT,TOTALCOUNT FROM PAYER_EFTMULTIPLE a,PAYER_EFTFILE b WHERE a.LASTEFTFILEID=b.EFTFILEID AND b.EFTFILEID=?) b WHERE a.refno=b.refno";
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

    public DataTable OtherPaymentEFTDataCount(string refno)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter Da = null;
        DataTable Dt = null;
        string sql = "";
        try
        {
            Dt = new DataTable();
            sql = "  select * from PAYER_EFTDATA_DEDUCTION where ALTREFNO=? ";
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

    public void UpdateOtherPaymentEFTdataCount(string EFTid, string eftstatus, string refno)
    {
        OleDbCommand cmd = null;
        string sql = "";
        try
        {
            sql = "update PAYER_EFTDATA_DEDUCTION set eftfileid=?,PAYMENTSTATUS=? where ALTREFNO=? ";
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

    public void OtherPaymentConfirmClaimPayment(string entitycode, string UserId, string Eftfileid, string EFTRefId, string confrem)
    {
        OleDbCommand cmd1 = null;
        OleDbCommand cmd = null;
        DataTable Gdt = null;
        try
        {
            string query_main = "UPDATE PAYER_EFTFILE_DEDUCTION SET EFTREFID=?,STATUS=?,CONFIRMBY=?,CONFIRMTIME=SYSDATETIME(),CONFIRMREM=? WHERE EFTFILEID=? AND PAYERCODE=?";
            cmd = new OleDbCommand(query_main, conn);
            cmd.Parameters.AddWithValue("vEFTREFID", EFTRefId);
            cmd.Parameters.AddWithValue("vSTATUS", "PAID");
            cmd.Parameters.AddWithValue("vCONFIRMBY", UserId);
            cmd.Parameters.AddWithValue("vCONFIRMREM", confrem);
            cmd.Parameters.AddWithValue("vEftfileid", Eftfileid);
            cmd.Parameters.AddWithValue("vPAYERCODE", entitycode);

            string query_main1 = "update PAYER_EFTDATA_DEDUCTION set BankTrnID=?,PAYMENTSTATUS='PAID',CONFIRMBY=?,CONFIRMTIME=SYSDATETIME() WHERE EFTFILEID=?";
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

    public string GetOtherPaymentEFTFILEID(string REFNO)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter Da = null;
        DataTable dt = null;
        string qry = "";
        string EFTFILEID = "";
        try
        {
            dt = new DataTable();
            //qry = "Select EFTFILEID From PAYER_EFTDATA_DEDUCTION Where Replace(ALTREFNO, '_','') =  Replace(?,'_','') and PAYMENTSTATUS='UNPAID'";
             qry = "Select EFTFILEID From PAYER_EFTDATA_DEDUCTION with (nolock) Where ALTREFNO =  Replace(?,'_','') and PAYMENTSTATUS='UNPAID'";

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

    public DataTable GetAllOtherPaymentRecord(string REFNO)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter Da = null;
        DataTable dt = null;
        string qry = "";
        try
        {
            dt = new DataTable();
            qry = "Select ALTREFNO REFNO,EFTFILEID,BankTrnID,Convert(Varchar,TrnDate,103)TrnDate,PAYMENTSTATUS ,(Convert(Varchar,CONFIRMTIME,103)+' '+RIGHT(Convert(Varchar,CONFIRMTIME,100),7))CONFIRMTIME,CONFIRMBy From PAYER_EFTDATA_DEDUCTION Where ALTREFNO In (" + REFNO + ")";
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

    public void CancelClaimOtherPayment(string entitycode, string UserId, string Eftfileid, string confrem)
    {
        OleDbCommand cmd1 = null;
        OleDbCommand cmd = null;
        DataTable Gdt = null;
        try
        {
            string query_main = "UPDATE PAYER_EFTFILE_DEDUCTION SET STATUS=?,CANCELMBY=?,CANCELTIME=SYSDATETIME(),CANCELREM=? WHERE EFTFILEID=? AND PAYERCODE=?";
            cmd = new OleDbCommand(query_main, conn);
            cmd.Parameters.AddWithValue("vSTATUS", "CANCELLED");
            cmd.Parameters.AddWithValue("vCONFIRMBY", UserId);
            cmd.Parameters.AddWithValue("vCONFIRMREM", confrem);
            cmd.Parameters.AddWithValue("vEftfileid", Eftfileid);
            cmd.Parameters.AddWithValue("vPAYERCODE", entitycode);

            string query_main1 = "update PAYER_EFTDATA_DEDUCTION set PAYMENTSTATUS='CANCELLED',CANCELMBY=?,CANCELTIME=SYSDATETIME(),CANCELREM=? WHERE EFTFILEID=?";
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


#endregion

    #endregion

    public DataTable CashlessEftFailureInbox(string entitycode, string userId, string tpaZone, string hospCode)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;
        try
        {
            cmd = new SqlCommand("USP_CASHLESS_EFTFAILURE_INBOX", conn1);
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

    public DataTable CashlessEftFailureSearch(string entitytype, string entitycode, string userId, string refno, string name, string urnNo, string eftFileId, string eftFileName, string createdBy, string confirmBy, string tpaZone, string hospCode, string paymentStatus, string failureStatus)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;
        try
        {
            cmd = new SqlCommand("USP_CASHLESS_EFTFAILURE_SEARCH", conn1);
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

            if (failureStatus.Length > 3)
            {
                cmd.Parameters.AddWithValue("@FAILURESTATUS", failureStatus);
            }
            else
            {
                cmd.Parameters.AddWithValue("@FAILURESTATUS", DBNull.Value);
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

    public DataTable get_NetPayableBlank(string module, string entitycode, string refnoPrefix, string refno, string userrole, string userid)
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("USP_EPAYMENT_BLANK_NETPAYABLE", conn1);
            cmd.CommandType = CommandType.StoredProcedure;

            if (module.Length > 0)
            {
                cmd.Parameters.AddWithValue("@module", module);
            }
            else
            {
                cmd.Parameters.AddWithValue("@module", DBNull.Value);
            }

            if (entitycode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@entitycode", entitycode);
            }
            else
            {
                cmd.Parameters.AddWithValue("@entitycode", DBNull.Value);
            }

            if (refnoPrefix.Length > 0)
            {
                cmd.Parameters.AddWithValue("@refNoPrefix", refnoPrefix);
            }
            else
            {
                cmd.Parameters.AddWithValue("@refNoPrefix", DBNull.Value);
            }

            if (refno.Length > 0)
            {
                cmd.Parameters.AddWithValue("@refno", refno);
            }
            else
            {
                cmd.Parameters.AddWithValue("@refno", DBNull.Value);
            }

            if (userrole.Length > 0)
            {
                cmd.Parameters.AddWithValue("@userrole", userrole);
            }
            else
            {
                cmd.Parameters.AddWithValue("@userrole", DBNull.Value);
            }

            if (userid.Length > 0)
            {
                cmd.Parameters.AddWithValue("@userid", userid);
            }
            else
            {
                cmd.Parameters.AddWithValue("@userid", DBNull.Value);
            }

            conn1.Open();
            cmd.CommandTimeout = 600;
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
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }

    public DataTable get_DeductionBlank(string module, string entitycode, string refnoPrefix, string refno, string eftFileId, string userrole, string userid)
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("USP_EPAYMENT_BLANK_DEDUCTION", conn1);
            cmd.CommandType = CommandType.StoredProcedure;

            if (module.Length > 0)
            {
                cmd.Parameters.AddWithValue("@module", module);
            }
            else
            {
                cmd.Parameters.AddWithValue("@module", DBNull.Value);
            }

            if (entitycode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@entitycode", entitycode);
            }
            else
            {
                cmd.Parameters.AddWithValue("@entitycode", DBNull.Value);
            }

            if (refnoPrefix.Length > 0)
            {
                cmd.Parameters.AddWithValue("@refNoPrefix", refnoPrefix);
            }
            else
            {
                cmd.Parameters.AddWithValue("@refNoPrefix", DBNull.Value);
            }

            if (refno.Length > 0)
            {
                cmd.Parameters.AddWithValue("@refno", refno);
            }
            else
            {
                cmd.Parameters.AddWithValue("@refno", DBNull.Value);
            }

            if (eftFileId.Length > 0)
            {
                cmd.Parameters.AddWithValue("@eftFileId", eftFileId);
            }
            else
            {
                cmd.Parameters.AddWithValue("@eftFileId", DBNull.Value);
            }

            if (userrole.Length > 0)
            {
                cmd.Parameters.AddWithValue("@userrole", userrole);
            }
            else
            {
                cmd.Parameters.AddWithValue("@userrole", DBNull.Value);
            }

            if (userid.Length > 0)
            {
                cmd.Parameters.AddWithValue("@userid", userid);
            }
            else
            {
                cmd.Parameters.AddWithValue("@userid", DBNull.Value);
            }

            conn1.Open();
            cmd.CommandTimeout = 600;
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
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }

    public bool save_DeductionBlank(string module, string entitycode, string refno, string eftFileId)
    {
        SqlCommand cmd = null;
        bool flag = false;
        try
        {

            cmd = conn1.CreateCommand();
            cmd.CommandText = "USP_INSERT_TAXPAYEE_EFTFILEID";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@module", module);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);

            if (refno.Length > 0)
            {
                cmd.Parameters.AddWithValue("@refno", refno);
            }
            else
            {
                cmd.Parameters.AddWithValue("@refno", DBNull.Value);
            }

            if (eftFileId.Length > 0)
            {
                cmd.Parameters.AddWithValue("@eftFileId", eftFileId);
            }
            else
            {
                cmd.Parameters.AddWithValue("@eftFileId", DBNull.Value);
            }

            cmd.CommandTimeout = 300;
            conn1.Open();
            cmd.ExecuteNonQuery();
            flag = true;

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
            if (cmd != null) cmd.Dispose();
        }
        return flag;
    }

    public bool save_DeductionBlankByEftFileId(string module, string entitycode, string eftFileId)
    {
        SqlCommand cmd = null;
        bool flag = false;
        try
        {

            cmd = conn1.CreateCommand();
            cmd.CommandText = "USP_INSERT_TAXPAYEE_EFTFILEID_ALL";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@module", module);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);

   
            if (eftFileId.Length > 0)
            {
                cmd.Parameters.AddWithValue("@eftFileId", eftFileId);
            }
            else
            {
                cmd.Parameters.AddWithValue("@eftFileId", DBNull.Value);
            }

            cmd.CommandTimeout = 300;
            conn1.Open();
            cmd.ExecuteNonQuery();
            flag = true;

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
            if (cmd != null) cmd.Dispose();
        }
        return flag;
    }

    public bool save_NetPayableBlank(string module, string entitycode,String refnoPrefix)
    {
        SqlCommand cmd = null;
        bool flag = false;
        try
        {

            cmd = conn1.CreateCommand();
            cmd.CommandText = "USP_INSERT_NETPAYBALE_BLANK_ALL";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@module", module);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);

            if (refnoPrefix.Length > 0)
            {
                cmd.Parameters.AddWithValue("@refNoPrefix", refnoPrefix);
            }
            else
            {
                cmd.Parameters.AddWithValue("@refNoPrefix", DBNull.Value);
            }


            cmd.CommandTimeout = 300;
            conn1.Open();
            cmd.ExecuteNonQuery();
            flag = true;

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
            if (cmd != null) cmd.Dispose();
        }
        return flag;
    }
}
