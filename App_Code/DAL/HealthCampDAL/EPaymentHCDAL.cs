using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;
using System.Data.SqlClient;

public class EPaymentHCDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    SqlConnection conn1 = new SqlConnection(ConfigurationManager.ConnectionStrings["sqlConn2"].ConnectionString);   
    #endregion

    #region CONSTRUCTOR
    public EPaymentHCDAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PUBLIC METHODS
    #region CASHLESSEPAYMENT
    public DataTable FillEFTFiles(string searchquery, string query_main, string searchstr, string entitycode)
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
            query_main = "SELECT COUNT(a.REFNO) FROM((SELECT REFNO,APPROVED_AMOUNT,PAYER_CODE FROM HC_BILL WHERE (REFNO + CONVERT(VARCHAR,HID)) IN (SELECT REFNO + CONVERT(VARCHAR,MAX(HID)) FROM HC_BILL GROUP BY REFNO)) a LEFT OUTER JOIN HC_PAYER_EFTDATA c ON(a.REFNO=c.REFNO)) WHERE PAYER_CODE=? AND a.APPROVED_AMOUNT > 0 AND c.REFNO IS NULL ";
            cmd = new OleDbCommand(query_main, conn);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            adpt = new OleDbDataAdapter(cmd);
            Gdt = new DataTable();
            adpt.Fill(Gdt);
            long unpaidcnt = Convert.ToInt64(Gdt.Rows[0].ItemArray.GetValue(0).ToString());

            if (unpaidcnt > 0)
            {
                cmd1 = conn.CreateCommand();
                cmd1.CommandText = "HC_PAYER_CALCEFTTAXTDS";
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

    public void ClaimTDSCalculation(string entitycode, string feetype, string feevalue, double feevalue1, string STEnable)
    {
        OleDbCommand cmd1 = null;
        try
        {
            cmd1 = conn.CreateCommand();
            cmd1.CommandText = "HC_PAYER_RECALC_EFTTAXTDS";
            cmd1.CommandType = CommandType.StoredProcedure;
            cmd1.Parameters.AddWithValue("@Entitycode", entitycode);
            cmd1.Parameters.AddWithValue("@feeetype", feetype);
            cmd1.Parameters.AddWithValue("@feeevalue", feevalue1);
            cmd1.Parameters.AddWithValue("@STEnable", STEnable);
            cmd1.CommandTimeout = 300;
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

    public void CancelClaimPayment(string entitycode, string UserId, string Eftfileid, string confrem)
    {
        OleDbCommand cmd1 = null;
        OleDbCommand cmd = null;
        DataTable Gdt = null;
        try
        {
            string query_main = "UPDATE HC_PAYER_EFTFILE SET STATUS=?,CANCELMBY=?,CANCELTIME=SYSDATETIME(),CANCELREM=? WHERE EFTFILEID=? AND PAYERCODE=?";
            cmd = new OleDbCommand(query_main, conn);
            cmd.Parameters.AddWithValue("vSTATUS", "CANCELLED");
            cmd.Parameters.AddWithValue("vCONFIRMBY", UserId);
            cmd.Parameters.AddWithValue("vCONFIRMREM", confrem);
            cmd.Parameters.AddWithValue("vEftfileid", Eftfileid);
            cmd.Parameters.AddWithValue("vPAYERCODE", entitycode);

            string query_main1 = "update HC_PAYER_EFTDATA set PAYMENTSTATUS='CANCELLED' WHERE EFTFILEID=?";
            cmd1 = new OleDbCommand(query_main1, conn);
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
            string query_main = "UPDATE HC_PAYER_EFTFILE SET EFTREFID=?,STATUS=?,CONFIRMBY=?,CONFIRMTIME=SYSDATETIME(),CONFIRMREM=? WHERE EFTFILEID=? AND PAYERCODE=?";
            cmd = new OleDbCommand(query_main, conn);
            cmd.Parameters.AddWithValue("vEFTREFID", EFTRefId);
            cmd.Parameters.AddWithValue("vSTATUS", "PAID");
            cmd.Parameters.AddWithValue("vCONFIRMBY", UserId);
            cmd.Parameters.AddWithValue("vCONFIRMREM", confrem);
            cmd.Parameters.AddWithValue("vEftfileid", Eftfileid);
            cmd.Parameters.AddWithValue("vPAYERCODE", entitycode);

            string query_main1 = "update HC_PAYER_EFTDATA set PAYMENTSTATUS='PAID' WHERE EFTFILEID=?";
            cmd1 = new OleDbCommand(query_main1, conn);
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
            sql = "select a.*, b.*,mh.HOSPNAME from (SELECT a.REFNO,a.HOSPITAL_CODE,CURRENT_STATUS,APPROVE_TIME,APPROVED_AMOUNT FROM HC_BILL a WHERE (REFNO + CONVERT(VARCHAR,HID)) IN (SELECT REFNO + CONVERT(VARCHAR,MAX(HID))" +
                  " FROM HC_BILL GROUP BY REFNO))a left outer join MASTERHOSPITAL mh on a.HOSPITAL_CODE=mh.HOSPCODE  INNER JOIN (SELECT REFNO,a.EFTFILEID,BILLAMT,STATUS,CONVERT(varchar,CREATIONTIME,103) CREATIONTIME,CONVERT(varchar,CONFIRMTIME,103) CONFIRMTIME," +
                  "TOTALAMT,TOTALCOUNT FROM HC_PAYER_EFTDATA a,HC_PAYER_EFTFILE b WHERE a.EFTFILEID=b.EFTFILEID AND b.EFTFILEID=?)b ON a.REFNO=b.REFNO UNION select a.*, b.*,''HOSPNAME from (SELECT a.REFNO,a.HOSPITAL_CODE,CURRENT_STATUS,APPROVE_TIME," +
                  "APPROVED_AMOUNT FROM HC_BILL a WHERE (REFNO + CONVERT(VARCHAR,HID)) IN (SELECT REFNO + CONVERT(VARCHAR,MAX(HID)) FROM HC_BILL GROUP BY REFNO))a  INNER JOIN (SELECT REFNO,a.LASTEFTFILEID,BILLAMT,STATUS,CONVERT(varchar,CREATIONTIME,103) CREATIONTIME,CONVERT(varchar,CONFIRMTIME,103) CONFIRMTIME,TOTALAMT," +
                  "TOTALCOUNT FROM HC_PAYER_EFTADVANCE a,HC_PAYER_EFTFILE b WHERE a.LASTEFTFILEID=b.EFTFILEID AND b.EFTFILEID=?) b ON a.REFNO=b.REFNO UNION select a.*, b.*,''HOSPNAME from (SELECT a.REFNO,a.HOSPITAL_CODE,CURRENT_STATUS,APPROVE_TIME,APPROVED_AMOUNT FROM HC_BILL a WHERE (REFNO + CONVERT(VARCHAR,HID))" +
                  "IN(SELECT REFNO + CONVERT(VARCHAR,MAX(HID)) FROM HC_BILL GROUP BY REFNO))a INNER JOIN(SELECT REFNO,a.LASTEFTFILEID,BILLAMT,STATUS,CONVERT(varchar,CREATIONTIME,103) CREATIONTIME,CONVERT(varchar,CONFIRMTIME,103) CONFIRMTIME,TOTALAMT,TOTALCOUNT FROM HC_PAYER_EFTMULTIPLE a,HC_PAYER_EFTFILE b WHERE a.LASTEFTFILEID=b.EFTFILEID AND b.EFTFILEID=?) b ON a.REFNO=b.REFNO"; 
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

    public void CreateEftPayment(PayerEFTFileBO ObjEFTFileBo, DataTable dt)
    {
        SqlCommand eftcmd = null;
        try
        {
            eftcmd = conn1.CreateCommand();
            eftcmd.CommandText = "HC_Payer_Create_Eftpayment_PKG$PAYER_CREATE_EFTPAYMENT";
            eftcmd.CommandType = CommandType.StoredProcedure;
            SqlParameter param = eftcmd.Parameters.AddWithValue("@RefNosTable", SqlDbType.Structured);
            param.Value = dt;
            eftcmd.Parameters.AddWithValue("vEFTFILEID",ObjEFTFileBo.EFTRefId);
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
    #endregion

    #region PAYMENT FAILURE
    public DataTable FillPaymentData(string entitycode, string condquery, int ProvoiderIndex, string Provoider)
    {
        DataTable dt = null;
        OleDbDataAdapter adpt = null;
        OleDbCommand cmd = null;
        try
        {
            string sql = "select ab.REFNO,HISTORYID,APPROVE_TIME,APPROVED_AMOUNT, round(yz.NETPAYABLE,0)BILLTOT,HOSPITAL_CODE,PAYER_CODE,yz.EFTFILEID,INFORMBY, (CONVERT(varchar,INFORMTIME,103)+' '+RIGHT(CONVERT(varchar,INFORMTIME,100),7))INFORMTIME ,FAILURE_REASON,FAILURECANCELREM, FAILURE_ENTRYBY,(CONVERT(varchar,FAILURE_ENTRYBYTIME,103)+' '+RIGHT(CONVERT(varchar,FAILURE_ENTRYBYTIME,100),7))FAILURE_ENTRYBYTIME , FAILURESTATUS,'N' CHKBOX,INFORMTIME as INFORMTIME1,FAILURE_ENTRYBYTIME as FAILURE_ENTRYBYTIME1,mh.HOSPNAME  from(SELECT a.REFNO,APPROVE_TIME,ROUND(APPROVED_AMOUNT,0) APPROVED_AMOUNT, HOSPITAL_CODE,PAYER_CODE FROM HC_BILL a  WHERE (a.REFNO + CONVERT(VARCHAR,a.HID)) IN (SELECT REFNO + CONVERT(VARCHAR,MAX(HID)) FROM HC_BILL GROUP BY REFNO) AND PAYER_CODE=?) ab  right outer join HC_PAYER_EFTFAILURE yz on(ab.refno=yz.refno) left outer join MASTERHOSPITAL MH on (ab.HOSPITAL_CODE=mh.HOSPCODE) where ab.refno is not null" + condquery;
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

    public DataTable FillSearchDetails(string entitycode, string condquery, string searchquery, string searchstr, int ProvoiderIndex, string Provoider)
    {
        DataTable dt = null;
        OleDbDataAdapter adpt = null;
        OleDbCommand cmd = null;
        try
        {
            string sql = "select up.refno,APPROVE_TIME,APPROVED_AMOUNT,HOSPITAL_CODE,PAYER_CODE,(case when mp.historyid is null then null else mp.historyid end )historyid,(case when mp.eftfileid is null then up.eftfileid else mp.eftfileid end)eftfileid,(case when round(mp.NETPAYABLE,0) is null then round(up.BILLTOT,0) else round(mp.NETPAYABLE,0) end)BILLTOT,(case when mp.FAILURESTATUS is null then up.FAILURESTATUS else mp.FAILURESTATUS end) FAILURESTATUS,INFORMBY,CONVERT(DATETIME,INFORMTIME,103)INFORMTIME ,FAILURE_REASON,FAILURECANCELREM,FAILURE_ENTRYBY,CONVERT(DATETIME,FAILURE_ENTRYBYTIME,103)FAILURE_ENTRYBYTIME ,'N' CHKBOX,FAILURE_ENTRYBYTIME as FAILURE_ENTRYBYTIME1 from ( select mv.refno,APPROVE_TIME,APPROVED_AMOUNT,HOSPITAL_CODE,PAYER_CODE,(case when md.historyid is not null then md.historyid else mv.historyid end )historyid,(case when md.LASTEFTFILEID is not null then md.LASTEFTFILEID  else eftfileid end)eftfileid,(case when md.LASTNETPAYABLE is not null then md.LASTNETPAYABLE  else billamnt end)BILLTOT,(case when md.LASTPAYMENTSTATUS is not null then md.LASTPAYMENTSTATUS   else paymentstatus end)FAILURESTATUS from (select sv.refno,historyid,APPROVE_TIME,APPROVED_AMOUNT,HOSPITAL_CODE,PAYER_CODE,(case when LASTEFTFILEID is  null then eftfileid  else LASTEFTFILEID end)eftfileid,(case when LASTNETPAYABLE is  null then netpayble  else  LASTNETPAYABLE end)billamnt,(case when LASTPAYMENTSTATUS is  null then paymentstatus  else LASTPAYMENTSTATUS end)paymentstatus from ( select xy.refno,az.historyid,APPROVE_TIME,APPROVED_AMOUNT,HOSPITAL_CODE,PAYER_CODE,LASTEFTFILEID,LASTPAYABLEAMT,LASTNETPAYABLE,LASTPAYMENTSTATUS from (SELECT a.REFNO,APPROVE_TIME,ROUND(APPROVED_AMOUNT,0) APPROVED_AMOUNT,HOSPITAL_CODE,PAYER_CODE FROM HC_BILL a  WHERE  (a.REFNO + CONVERT(VARCHAR,a.HID)) IN (SELECT REFNO + CONVERT(VARCHAR,MAX(HID)) FROM HC_BILL GROUP BY REFNO) AND PAYER_CODE=? AND APPROVED_AMOUNT IS NOT NULL)xy  left outer join HC_PAYER_EFTADVANCE  az on (xy.refno=az.refno))sv left outer join (select refno,eftfileid,netpayble,paymentstatus from HC_PAYER_EFTDATA where eftfileid is not null)bz on  (sv.refno=bz.refno) )mv left outer join (select refno,historyid,LASTEFTFILEID,LASTNETPAYABLE,LASTPAYMENTSTATUS from HC_payer_eftmultiple) md on(mv.refno=md.refno)  )up left outer join (select refno,EFTFILEID,NETPAYABLE,FAILURESTATUS,HISTORYID,INFORMBY,INFORMTIME,FAILURE_ENTRYBY,FAILURE_ENTRYBYTIME,FAILURE_REASON,FAILURE_CANCELBY,FAILURE_CANCELTIME,FAILURECANCELREM from HC_payer_eftfailure)mp on(up.refno=mp.refno) where up.eftfileid is not null" + condquery + searchquery;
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
                //cmd.Parameters.AddWithValue("vsearchstr3", searchstr);
                //cmd.Parameters.AddWithValue("vsearchstr4", searchstr);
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

    public DataTable LoadPayerFailureData(string refno)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter Da = null;
        DataTable Dt = null;
        string sql = "";
        try
        {
            Dt = new DataTable();
            sql = "select * from HC_PAYER_EFTFAILURE where refno=?";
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
                sql = "update HC_PAYER_EFTFAILURE set FAILURE_CANCELBY=?,FAILURE_CANCELTIME=SYSDATETIME(),FAILURECANCELREM=?,FAILURESTATUS=?, FAILURE_CANCELBY5=?,FAILURE_CANCELTIME5=SYSDATETIME(),FAILURECANCELREM5=?,FAILURESTATUS5=?  where refno=?";
            }
            else if (EFT == "EFT4")
            {
                sql = " update HC_PAYER_EFTFAILURE set FAILURE_CANCELBY=?,FAILURE_CANCELTIME=SYSDATETIME(),FAILURECANCELREM=?,FAILURESTATUS=?, FAILURE_CANCELBY4=?,FAILURE_CANCELTIME4=SYSDATETIME(),FAILURECANCELREM4=?,FAILURESTATUS4=?  where refno=? ";
            }
            else if (EFT == "EFT3")
            {
                sql = "update HC_PAYER_EFTFAILURE set FAILURE_CANCELBY=?,FAILURE_CANCELTIME=SYSDATETIME(),FAILURECANCELREM=?,FAILURESTATUS=?, FAILURE_CANCELBY3=?,FAILURE_CANCELTIME3=SYSDATETIME(),FAILURECANCELREM3=?,FAILURESTATUS3=?  where refno=? ";
            }
            else if (EFT == "EFT2")
            {
                sql = "update HC_PAYER_EFTFAILURE set FAILURE_CANCELBY=?,FAILURE_CANCELTIME=SYSDATETIME(),FAILURECANCELREM=?,FAILURESTATUS=?, FAILURE_CANCELBY2=?,FAILURE_CANCELTIME2=SYSDATETIME(),FAILURECANCELREM2=?,FAILURESTATUS2=?  where refno=?";
            }
            else if (EFT == "EFT1")
            {
                sql = " update HC_PAYER_EFTFAILURE set FAILURE_CANCELBY=?,FAILURE_CANCELTIME=SYSDATETIME(),FAILURECANCELREM=?,FAILURESTATUS=?, FAILURE_CANCELBY1=?,FAILURE_CANCELTIME1=SYSDATETIME(),FAILURECANCELREM1=?,FAILURESTATUS1=?  where refno=? ";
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
            sql = "select * from HC_PAYER_EFTMULTIPLE where refno=?";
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
            sql = "  select * from HC_payer_eftdata where refno=? ";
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
            sql = " select * from HC_PAYER_EFTADVANCE where refno=?";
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
                    sql = "update HC_PAYER_EFTMULTIPLE set PAYMENTSTATUS5=?,lastpaymentstatus=?,TOTALPAID=(TOTALPAID+PAYABLEAMT5),TOTALST=(TOTALST+ST5),TOTALTDS=(TOTALTDS+TDS5),TOTALNETPAYABLE=(TOTALNETPAYABLE+NETPAYABLE5) where refno=? ";
                }
                else if (NET == "NET4")
                {
                    sql = "update HC_PAYER_EFTMULTIPLE set PAYMENTSTATUS4=?,lastpaymentstatus=?,TOTALPAID=(TOTALPAID+PAYABLEAMT4),TOTALST=(TOTALST+ST4),TOTALTDS=(TOTALTDS+TDS4),TOTALNETPAYABLE=(TOTALNETPAYABLE+NETPAYABLE4) where refno=?";
                }
                else if (NET == "NET3")
                {
                    sql = "update HC_PAYER_EFTMULTIPLE set PAYMENTSTATUS3=?,lastpaymentstatus=?,TOTALPAID=(TOTALPAID+PAYABLEAMT3),TOTALST=(TOTALST+ST3),TOTALTDS=(TOTALTDS+TDS3),TOTALNETPAYABLE=(TOTALNETPAYABLE+NETPAYABLE3) where refno=?";
                }
                else if (NET == "NET2")
                {
                    sql = "update HC_PAYER_EFTMULTIPLE set PAYMENTSTATUS2=?,lastpaymentstatus=?,TOTALPAID=(TOTALPAID+PAYABLEAMT2),TOTALST=(TOTALST+ST2),TOTALTDS=(TOTALTDS+TDS2),TOTALNETPAYABLE=(TOTALNETPAYABLE+NETPAYABLE2) where refno=?";
                }
                else if (NET == "NET1")
                {
                    sql = " update HC_PAYER_EFTMULTIPLE set PAYMENTSTATUS1=?,lastpaymentstatus=?,TOTALPAID=(TOTALPAID+PAYABLEAMT1),TOTALST=(TOTALST+ST1),TOTALTDS=(TOTALTDS+TDS1),TOTALNETPAYABLE=(TOTALNETPAYABLE+NETPAYABLE1) where refno=?";
                }
            }
            else
            {
                if (NET == "NET5")
                {
                    sql = "update HC_PAYER_EFTMULTIPLE set PAYMENTSTATUS5=?,lastpaymentstatus=?,TOTALST=(TOTALST+ST5),TOTALTDS=(TOTALTDS+TDS5),TOTALNETPAYABLE=(TOTALNETPAYABLE+NETPAYABLE5) where refno=?";
                }
                else if (NET == "NET4")
                {
                    sql = " update HC_PAYER_EFTMULTIPLE set PAYMENTSTATUS4=?,lastpaymentstatus=?,TOTALST=(TOTALST+ST4),TOTALTDS=(TOTALTDS+TDS4),TOTALNETPAYABLE=(TOTALNETPAYABLE+NETPAYABLE4) where refno=? ";
                }
                else if (NET == "NET3")
                {
                    sql = "update HC_PAYER_EFTMULTIPLE set PAYMENTSTATUS3=?,lastpaymentstatus=?,TOTALST=(TOTALST+ST3),TOTALTDS=(TOTALTDS+TDS3),TOTALNETPAYABLE=(TOTALNETPAYABLE+NETPAYABLE3) where refno=? ";
                }
                else if (NET == "NET2")
                {
                    sql = "update HC_PAYER_EFTMULTIPLE set PAYMENTSTATUS2=?,lastpaymentstatus=?,TOTALST=(TOTALST+ST2),TOTALTDS=(TOTALTDS+TDS2),TOTALNETPAYABLE=(TOTALNETPAYABLE+NETPAYABLE2) where refno=? ";
                }
                else if (NET == "NET1")
                {
                    sql = " update HC_PAYER_EFTMULTIPLE set PAYMENTSTATUS1=?,lastpaymentstatus=?,TOTALST=(TOTALST+ST1),TOTALTDS=(TOTALTDS+TDS1),TOTALNETPAYABLE=(TOTALNETPAYABLE+NETPAYABLE1) where refno=? ";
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
            sql = "update HC_payer_eftdata set eftfileid=?,PAYMENTSTATUS=? where refno=? ";
            string EftStatus = "CANCELLED";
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
                    sql = "update HC_PAYER_EFTADVANCE set ADVSTATUS5=?,LASTPAYMENTSTATUS=?,TOTALPAID=(TOTALPAID+NETPAYABLE5),TOTALST=(TOTALST+ST5),TOTALTDS=(TOTALTDS+TDS5),TOTALNETPAYABLE=(TOTALNETPAYABLE+NETPAYABLE5) where refno=? ";
                }
                else if (ADV == "ADV4")
                {
                    sql = "update HC_PAYER_EFTADVANCE set ADVSTATUS4=?,LASTPAYMENTSTATUS=?,TOTALPAID=(TOTALPAID+NETPAYABLE4),TOTALST=(TOTALST+ST4),TOTALTDS=(TOTALTDS+TDS4),TOTALNETPAYABLE=(TOTALNETPAYABLE+NETPAYABLE4) where refno=? ";
                }
                else if (ADV == "ADV3")
                {
                    sql = "update HC_PAYER_EFTADVANCE set ADVSTATUS3=?,LASTPAYMENTSTATUS=?,TOTALPAID=(TOTALPAID+NETPAYABLE3),TOTALST=(TOTALST+ST3),TOTALTDS=(TOTALTDS+TDS3),TOTALNETPAYABLE=(TOTALNETPAYABLE+NETPAYABLE3) where refno=? ";
                }
                else if (ADV == "ADV2")
                {
                    sql = " update HC_PAYER_EFTADVANCE set ADVSTATUS2=?,LASTPAYMENTSTATUS=?,TOTALPAID=(TOTALPAID+NETPAYABLE2),TOTALST=(TOTALST+ST2),TOTALTDS=(TOTALTDS+TDS2),TOTALNETPAYABLE=(TOTALNETPAYABLE+NETPAYABLE2) where refno=?";
                }
                else if (ADV == "ADV1")
                {
                    sql = "update HC_PAYER_EFTADVANCE set ADVSTATUS1=?,LASTPAYMENTSTATUS=?,TOTALPAID=(TOTALPAID+NETPAYABLE1),TOTALST=(TOTALST+ST1),TOTALTDS=(TOTALTDS+TDS1),TOTALNETPAYABLE=(TOTALNETPAYABLE+NETPAYABLE1) where refno=?";
                }
            }
            else
            {
                if (ADV == "ADV5")
                {
                    sql = " update HC_PAYER_EFTADVANCE set ADVSTATUS5=?,LASTPAYMENTSTATUS=?,TOTALST=(TOTALST+ST5),TOTALTDS=(TOTALTDS+TDS5),TOTALNETPAYABLE=(TOTALNETPAYABLE+NETPAYABLE5) where refno=?";
                }
                else if (ADV == "ADV4")
                {
                    sql = "  update HC_PAYER_EFTADVANCE set ADVSTATUS4=?,LASTPAYMENTSTATUS=?,TOTALST=(TOTALST+ST4),TOTALTDS=(TOTALTDS+TDS4),TOTALNETPAYABLE=(TOTALNETPAYABLE+NETPAYABLE4) where refno=?";
                }
                else if (ADV == "ADV3")
                {
                    sql = "update HC_PAYER_EFTADVANCE set ADVSTATUS3=?,LASTPAYMENTSTATUS=?,TOTALST=(TOTALST+ST3),TOTALTDS=(TOTALTDS+TDS3),TOTALNETPAYABLE=(TOTALNETPAYABLE+NETPAYABLE3) where refno=?";
                }
                else if (ADV == "ADV2")
                {
                    sql = " update HC_PAYER_EFTADVANCE set ADVSTATUS2=?,LASTPAYMENTSTATUS=?,TOTALST=(TOTALST+ST2),TOTALTDS=(TOTALTDS+TDS2),TOTALNETPAYABLE=(TOTALNETPAYABLE+NETPAYABLE2) where refno=?";
                }
                else if (ADV == "ADV1")
                {
                    sql = " update HC_PAYER_EFTADVANCE set ADVSTATUS1=?,LASTPAYMENTSTATUS=?,TOTALST=(TOTALST+ST1),TOTALTDS=(TOTALTDS+TDS1),TOTALNETPAYABLE=(TOTALNETPAYABLE+NETPAYABLE1) where refno=?";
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
                    sql = "update HC_PAYER_EFTFAILURE set HISTORYID=HISTORYID+1,EFTFILEID=?,NETPAYABLE=?,INFORMBY=?,INFORMTIME=CONVERT(DATETIME,?,103),FAILURE_ENTRYBY=?,FAILURE_ENTRYBYTIME=SYSDATETIME(),FAILURE_REASON=?,FAILURESTATUS=?, EFTFILEID1=?,NETPAYABLE1=?,INFORMBY1=?,INFORMTIME1=CONVERT(DATETIME,?,103),FAILURE_ENTRYBY1=?,FAILURE_ENTRYBYTIME1=SYSDATETIME(),FAILURE_REASON1=?,FAILURESTATUS1=? where refno=? ";
                }
                else if (EFT == "EFT2")
                {
                    sql = "update HC_PAYER_EFTFAILURE set HISTORYID=HISTORYID+1,EFTFILEID=?,NETPAYABLE=?,INFORMBY=?,INFORMTIME=CONVERT(DATETIME,?,103),FAILURE_ENTRYBY=?,FAILURE_ENTRYBYTIME=SYSDATETIME(),FAILURE_REASON=?,FAILURESTATUS=?, EFTFILEID2=?,NETPAYABLE2=?,INFORMBY2=?,INFORMTIME2=CONVERT(DATETIME,?,103),FAILURE_ENTRYBY2=?,FAILURE_ENTRYBYTIME2=SYSDATETIME(),FAILURE_REASON2=?,FAILURESTATUS2=? where refno=? ";
                }
                else if (EFT == "EFT3")
                {
                    sql = "update HC_PAYER_EFTFAILURE set HISTORYID=HISTORYID+1,EFTFILEID=?,NETPAYABLE=?,INFORMBY=?,INFORMTIME=CONVERT(DATETIME,?,103),FAILURE_ENTRYBY=?,FAILURE_ENTRYBYTIME=SYSDATETIME(),FAILURE_REASON=?,FAILURESTATUS=?, EFTFILEID3=?,NETPAYABLE3=?,INFORMBY3=?,INFORMTIME3=CONVERT(DATETIME,?,103),FAILURE_ENTRYBY3=?,FAILURE_ENTRYBYTIME3=SYSDATETIME(),FAILURE_REASON3=?,FAILURESTATUS3=? where refno=? ";
                }
                else if (EFT == "EFT4")
                {
                    sql = "update HC_PAYER_EFTFAILURE set HISTORYID=HISTORYID+1,EFTFILEID=?,NETPAYABLE=?,INFORMBY=?,INFORMTIME=CONVERT(DATETIME,?,103),FAILURE_ENTRYBY=?,FAILURE_ENTRYBYTIME=SYSDATETIME(),FAILURE_REASON=?,FAILURESTATUS=?, EFTFILEID4=?,NETPAYABLE4=?,INFORMBY4=?,INFORMTIME4=CONVERT(DATETIME,?,103),FAILURE_ENTRYBY4=?,FAILURE_ENTRYBYTIME4=SYSDATETIME(),FAILURE_REASON4=?,FAILURESTATUS4=? where refno=? ";
                }
                else if (EFT == "EFT5")
                {
                    sql = "update HC_PAYER_EFTFAILURE set HISTORYID=HISTORYID+1,EFTFILEID=?,NETPAYABLE=?,INFORMBY=?,INFORMTIME=CONVERT(DATETIME,?,103),FAILURE_ENTRYBY=?,FAILURE_ENTRYBYTIME=SYSDATETIME(),FAILURE_REASON=?,FAILURESTATUS=?, EFTFILEID5=?,NETPAYABLE5=?,INFORMBY5=?,INFORMTIME5=CONVERT(DATETIME,?,103),FAILURE_ENTRYBY5=?,FAILURE_ENTRYBYTIME5=SYSDATETIME(),FAILURE_REASON5=?,FAILURESTATUS5=? where refno=? ";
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
                sql = "insert into HC_PAYER_EFTFAILURE(REFNO,PROVIDERCODE,BILLAMT,HISTORYID,EFTSTATUS,EFTFILEID,NETPAYABLE,INFORMBY,INFORMTIME,FAILURE_ENTRYBY,FAILURE_ENTRYBYTIME,FAILURE_REASON,FAILURESTATUS,EFTFILEID1,NETPAYABLE1,INFORMBY1,INFORMTIME1,FAILURE_ENTRYBY1,FAILURE_ENTRYBYTIME1,FAILURE_REASON1,FAILURESTATUS1) values(?,?,?,?,?,?,?,?,CONVERT(datetime,?,103),?,SYSDATETIME(),?,?,?,?,?,CONVERT(datetime,?,103),?,SYSDATETIME(),?,?)";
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
                    sql = "update HC_PAYER_EFTMULTIPLE set PAYMENTSTATUS5=?,lastpaymentstatus=?,TOTALPAID=(TOTALPAID-LASTPAYABLEAMT),TOTALST=(TOTALST-LASTST),TOTALTDS=(TOTALTDS-LASTTDS),TOTALNETPAYABLE=(TOTALNETPAYABLE-LASTNETPAYABLE) where refno=? ";
                }
                else if (NET == "NET4")
                {
                    sql = " update HC_PAYER_EFTMULTIPLE set PAYMENTSTATUS4=?,lastpaymentstatus=?,TOTALPAID=(TOTALPAID-LASTPAYABLEAMT),TOTALST=(TOTALST-LASTST),TOTALTDS=(TOTALTDS-LASTTDS),TOTALNETPAYABLE=(TOTALNETPAYABLE-LASTNETPAYABLE) where refno=? ";
                }
                else if (NET == "NET3")
                {
                    sql = "update HC_PAYER_EFTMULTIPLE set PAYMENTSTATUS3=?,lastpaymentstatus=?,TOTALPAID=(TOTALPAID-LASTPAYABLEAMT),TOTALST=(TOTALST-LASTST),TOTALTDS=(TOTALTDS-LASTTDS),TOTALNETPAYABLE=(TOTALNETPAYABLE-LASTNETPAYABLE) where refno=? ";
                }
                else if (NET == "NET2")
                {
                    sql = " update HC_PAYER_EFTMULTIPLE set PAYMENTSTATUS2=?,lastpaymentstatus=?,TOTALPAID=(TOTALPAID-LASTPAYABLEAMT),TOTALST=(TOTALST-LASTST),TOTALTDS=(TOTALTDS-LASTTDS),TOTALNETPAYABLE=(TOTALNETPAYABLE-LASTNETPAYABLE) where refno=?";
                }
                else if (NET == "NET1")
                {
                    sql = "update HC_PAYER_EFTMULTIPLE set PAYMENTSTATUS1=?,lastpaymentstatus=?,TOTALPAID=(TOTALPAID-LASTPAYABLEAMT),TOTALST=(TOTALST-LASTST),TOTALTDS=(TOTALTDS-LASTTDS),TOTALNETPAYABLE=(TOTALNETPAYABLE-LASTNETPAYABLE) where refno=? ";
                }

            }
            else
            {
                if (NET == "NET5")
                {
                    sql = " update HC_PAYER_EFTMULTIPLE set PAYMENTSTATUS5=?,lastpaymentstatus=?,TOTALNETPAYABLE=(TOTALNETPAYABLE-LASTNETPAYABLE) where refno=?";
                }
                else if (NET == "NET4")
                {
                    sql = " update HC_PAYER_EFTMULTIPLE set PAYMENTSTATUS4=?,lastpaymentstatus=?,TOTALNETPAYABLE=(TOTALNETPAYABLE-LASTNETPAYABLE) where refno=? ";
                }
                else if (NET == "NET3")
                {
                    sql = "update HC_PAYER_EFTMULTIPLE set PAYMENTSTATUS3=?,lastpaymentstatus=?,TOTALNETPAYABLE=(TOTALNETPAYABLE-LASTNETPAYABLE) where refno=?";
                }
                else if (NET == "NET2")
                {
                    sql = "update HC_PAYER_EFTMULTIPLE set PAYMENTSTATUS2=?,lastpaymentstatus=?,TOTALNETPAYABLE=(TOTALNETPAYABLE-LASTNETPAYABLE) where refno=? ";
                }
                else if (NET == "NET1")
                {
                    sql = "update HC_PAYER_EFTMULTIPLE set PAYMENTSTATUS1=?,lastpaymentstatus=?,TOTALNETPAYABLE=(TOTALNETPAYABLE-LASTNETPAYABLE) where refno=? ";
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
                    sql = "update HC_PAYER_EFTADVANCE set ADVSTATUS5=?,LASTPAYMENTSTATUS=?,TOTALPAID=(TOTALPAID-LASTPAYABLEAMT),TOTALST=(TOTALST-LASTST),TOTALTDS=(TOTALTDS-LASTTDS),TOTALNETPAYABLE=(TOTALNETPAYABLE-LASTNETPAYABLE) where refno=? ";
                }
                else if (ADV == "ADV4")
                {
                    sql = "update HC_PAYER_EFTADVANCE set ADVSTATUS4=?,LASTPAYMENTSTATUS=?,TOTALPAID=(TOTALPAID-LASTPAYABLEAMT),TOTALST=(TOTALST-LASTST),TOTALTDS=(TOTALTDS-LASTTDS),TOTALNETPAYABLE=(TOTALNETPAYABLE-LASTNETPAYABLE) where refno=? ";
                }
                else if (ADV == "ADV3")
                {
                    sql = "update HC_PAYER_EFTADVANCE set ADVSTATUS3=?,LASTPAYMENTSTATUS=?,TOTALPAID=(TOTALPAID-LASTPAYABLEAMT),TOTALST=(TOTALST-LASTST),TOTALTDS=(TOTALTDS-LASTTDS),TOTALNETPAYABLE=(TOTALNETPAYABLE-LASTNETPAYABLE) where refno=? ";
                }
                else if (ADV == "ADV2")
                {
                    sql = "update HC_PAYER_EFTADVANCE set ADVSTATUS2=?,LASTPAYMENTSTATUS=?,TOTALPAID=(TOTALPAID-LASTPAYABLEAMT),TOTALST=(TOTALST-LASTST),TOTALTDS=(TOTALTDS-LASTTDS),TOTALNETPAYABLE=(TOTALNETPAYABLE-LASTNETPAYABLE) where refno=? ";
                }
                else if (ADV == "ADV1")
                {
                    sql = "update HC_PAYER_EFTADVANCE set ADVSTATUS1=?,LASTPAYMENTSTATUS=?,TOTALPAID=(TOTALPAID-LASTPAYABLEAMT),TOTALST=(TOTALST-LASTST),TOTALTDS=(TOTALTDS-LASTTDS),TOTALNETPAYABLE=(TOTALNETPAYABLE-LASTNETPAYABLE) where refno=? ";
                }
            }
            else
            {
                if (ADV == "ADV5")
                {
                    sql = " update HC_PAYER_EFTADVANCE set ADVSTATUS5=?,lastpaymentstatus=?,TOTALNETPAYABLE=(TOTALNETPAYABLE-LASTNETPAYABLE),TOTALST=(TOTALST-LASTST),TOTALTDS=(TOTALTDS-LASTTDS) where refno=? ";
                }
                else if (ADV == "ADV4")
                {
                    sql = " update HC_PAYER_EFTADVANCE set ADVSTATUS4=?,lastpaymentstatus=?,TOTALNETPAYABLE=(TOTALNETPAYABLE-LASTNETPAYABLE),TOTALST=(TOTALST-LASTST),TOTALTDS=(TOTALTDS-LASTTDS) where refno=?";
                }
                else if (ADV == "ADV3")
                {
                    sql = " update HC_PAYER_EFTADVANCE set ADVSTATUS3=?,lastpaymentstatus=?,TOTALNETPAYABLE=(TOTALNETPAYABLE-LASTNETPAYABLE),TOTALST=(TOTALST-LASTST),TOTALTDS=(TOTALTDS-LASTTDS) where refno=?";
                }
                else if (ADV == "ADV2")
                {
                    sql = " update HC_PAYER_EFTADVANCE set ADVSTATUS2=?,lastpaymentstatus=?,TOTALNETPAYABLE=(TOTALNETPAYABLE-LASTNETPAYABLE),TOTALST=(TOTALST-LASTST),TOTALTDS=(TOTALTDS-LASTTDS) where refno=?";
                }
                else if (ADV == "ADV1")
                {
                    sql = "update HC_PAYER_EFTADVANCE set ADVSTATUS1=?,lastpaymentstatus=?,TOTALNETPAYABLE=(TOTALNETPAYABLE-LASTNETPAYABLE),TOTALST=(TOTALST-LASTST),TOTALTDS=(TOTALTDS-LASTTDS) where refno=? ";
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

    #region COMMENTS
    /*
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

            eftcmd.Parameters.Add("vEFTFILEID", ObjEFTFileBo.EFTRefId);
            eftcmd.Parameters.Add("vPAYERCODE", ObjEFTFileBo.PayerCode);
            eftcmd.Parameters.Add("vEFTFILE", ObjEFTFileBo.EFTFile);
            eftcmd.Parameters.Add("vTOTALAMT", ObjEFTFileBo.TotalAmt);
            eftcmd.Parameters.Add("vTOTALCOUNT", ObjEFTFileBo.TotalCount);
            eftcmd.Parameters.Add("vSTATUS", "UNPAID");
            eftcmd.Parameters.Add("vCREATEDBY", ObjEFTFileBo.CreatedBy);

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
                conn.Close();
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
        }
        return dt;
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

            eftcmd.Parameters.Add("vEFTFILEID", ObjEFTFileBo.EFTRefId);
            eftcmd.Parameters.Add("vPAYERCODE", ObjEFTFileBo.PayerCode);
            eftcmd.Parameters.Add("vEFTFILE", ObjEFTFileBo.EFTFile);
            eftcmd.Parameters.Add("vTOTALAMT", ObjEFTFileBo.TotalAmt);
            eftcmd.Parameters.Add("vTOTALCOUNT", ObjEFTFileBo.TotalCount);
            eftcmd.Parameters.Add("vSTATUS", "UNPAID");
            eftcmd.Parameters.Add("vCREATEDBY", ObjEFTFileBo.CreatedBy);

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
                conn.Close();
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
        }
        return Dt;
    }

    public void ConfirmationYes(string Eftfileid,string EFTrefField, string entitycode, string userid, string ConfirmTime, string confrem)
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
        }
        return Dt;
    }
     #endregion
    */
    #endregion
    #endregion
}
