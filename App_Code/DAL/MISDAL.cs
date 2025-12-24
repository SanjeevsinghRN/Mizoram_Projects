using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;
using System.Collections;

public class MISDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    MISDownloadTrailBO MISBO = new MISDownloadTrailBO();
    #endregion

    #region CONSTRUCTOR
    public MISDAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PUBLIC METHODS
    public void InsertMISDownloadTrail(MISDownloadTrailBO BO)
    {
        OleDbCommand cmd = null;
        try
        {
            string sql = " INSERT INTO MISDOWNLOAD_TRAIL(ENTITYCODE,USERID,DOWNLOADTIME,USERNAME,USERROLE,ENTITYNAME,TIMEFROM ,TIMETO,REQTYPE,PAYER,PROVIDER,STATUS) VALUES(?,?,getdate(),?,?,?,?,?,?,?,?,?)";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vENTITYCODE", BO.ENTITYCODE);
            cmd.Parameters.AddWithValue("@vUSERID", BO.USERID);
            cmd.Parameters.AddWithValue("@vUSERNAME", BO.USERNAME);
            cmd.Parameters.AddWithValue("@vUSERROLE", BO.USERROLE);
            cmd.Parameters.AddWithValue("@vENTITYNAME", BO.ENTITYNAME);
            //cmd.Parameters.AddWithValue("@vENTITYTYPE", entitytype);
            cmd.Parameters.AddWithValue("@vTIMEFROM", BO.TIMEFROM);
            cmd.Parameters.AddWithValue("@vTIMETO", BO.TIMETO);
            cmd.Parameters.AddWithValue("@vREQTYPE",BO.ReqType);
            cmd.Parameters.AddWithValue("@vPAYER", BO.PAYER);
            cmd.Parameters.AddWithValue("@vPROVIDER", BO.PROVIDER);
            cmd.Parameters.AddWithValue("@vSTATUS", BO.STATUS);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw (ex);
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

    #region CLAIMGRAPHMIS
    public DataTable CreatepayerGraphs(string entitycode, string BranchZone, string BranchCode, string PolicyType, string Corporate, string MembType, string STATUS, string FromDate, string ToDate, string viewname, string condition, string dateQuery)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter dataAdapter = null;
        DataTable globalDataTable = null;
        try
        {
            //string sql = " SELECT vr.*,mv.inscompname,mv.INSCOMPCODE FROM (SELECT ab.*,bc.claimamount FROM (SELECT a.MEMBERID,b.MEMBTYPE,TO_CHAR(b.APPDATE,'MON YYYY') MONTHYEAR,b.corporate,a.BRANCHZONE,a.BRANCHNAME,a.branchcode,a.AGENTNAME,c.policyname,c.policyid,b.POLICYPREMIUM,a.STATUS,a.entitycode,TO_CHAR(b.POLICY_CLOSEDATE,'DD/MM/YYYY') POLICY_CLOSEDATE,(CASE(b.PREM_FREQUENCY) WHEN 'Monthly' THEN TO_CHAR(FIRST_PREMDATE+30,'DD/MM/YYYY') WHEN 'Quarterly' THEN TO_CHAR(FIRST_PREMDATE+90,'DD/MM/YYYY') WHEN 'Half Yearly' THEN TO_CHAR(FIRST_PREMDATE+180,'DD/MM/YYYY') WHEN 'Yearly' THEN TO_CHAR(FIRST_PREMDATE+365,'DD/MM/YYYY') ELSE '' END) NEXTPREMDATE FROM PAYER_MEMBDEMOGRAPHIC a,PAYER_MEMBPOLICY b,PAYER_POLICY c WHERE a.MEMBERID=b.MEMBERID AND b.POLICYTYPE=c.POLICYID AND  a.ENTITYCODE=? " + condition + " " + dateQuery + "  )ab LEFT OUTER JOIN(SELECT PR_TPAID,SUM(claimamount)claimamount,MAX(tpacode) tpacode FROM( SELECT MAX(pr_tpacode) tpacode ,PR_TPAID,SUM(totalappamount) claimamount FROM CLAIM_REIMBURSE WHERE pr_tpacode=? GROUP BY PR_TPAID UNION SELECT MAX(tpacode) tpacode,PR_TPAID,SUM(claimappamount) claimamount FROM " + Session["getview"].ToString() + " GROUP BY PR_TPAID)GROUP BY PR_TPAID) bc ON(ab.entitycode=bc.tpacode AND ab.MEMBERID=bc.PR_TPAID))vr LEFT OUTER JOIN(SELECT INSCOMPCODE,inscompname FROM MASTERINSURANCECOMPANY)mv ON(vr.corporate=mv.INSCOMPCODE)";
            string sql = "SELECT vr.*,mv.inscompname,mv.INSCOMPCODE FROM (SELECT ab.*,bc.claimamount FROM (SELECT a.MEMBERID,b.MEMBTYPE,Right(convert(varchar,b.APPDATE,106),8)  MONTHYEAR,b.corporate,a.BRANCHZONE,a.BRANCHNAME,a.branchcode,a.AGENTNAME,c.policyname,c.policyid,b.POLICYPREMIUM,a.STATUS,a.entitycode,CONVERT(varchar(10), b.POLICY_CLOSEDATE,103) POLICY_CLOSEDATE,(CASE(b.PREM_FREQUENCY) WHEN 'Monthly' THEN convert(varchar(10),CONVERT(datetime, FIRST_PREMDATE,103)+30,103) WHEN 'Quarterly' THEN convert(varchar(10),CONVERT(datetime, FIRST_PREMDATE,103)+90,103) WHEN 'Half Yearly' THEN convert(varchar(10),CONVERT(datetime, FIRST_PREMDATE,103)+180,103) WHEN 'Yearly' THEN convert(varchar(10),CONVERT(datetime, FIRST_PREMDATE,103)+365,103) ELSE '' END) NEXTPREMDATE FROM PAYER_MEMBDEMOGRAPHIC a,PAYER_MEMBPOLICY b,PAYER_POLICY c WHERE a.MEMBERID=b.MEMBERID AND b.POLICYTYPE=c.POLICYID AND  a.ENTITYCODE=? " + condition + " " + dateQuery + "  )ab LEFT OUTER JOIN (SELECT PR_TPAID,SUM(claimamount)claimamount,MAX(tpacode) tpacode FROM( SELECT MAX(pr_tpacode) tpacode ,PR_TPAID,SUM(totalappamount) claimamount FROM CLAIM_REIMBURSE WHERE pr_tpacode=? GROUP BY PR_TPAID UNION SELECT MAX(tpacode) tpacode,PR_TPAID,SUM(claimappamount) claimamount FROM " + viewname + " GROUP BY PR_TPAID)r1 GROUP BY PR_TPAID) bc ON(ab.entitycode=bc.tpacode AND ab.MEMBERID=bc.PR_TPAID))vr LEFT OUTER JOIN(SELECT INSCOMPCODE,inscompname FROM  MASTERINSURANCECOMPANY)mv ON(vr.corporate=mv.INSCOMPCODE)";
            globalDataTable = new DataTable();
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            
            if (BranchZone.Length > 0)
            {
                cmd.Parameters.AddWithValue("@BRANCHZONE", BranchZone);
            }
            if (BranchCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vBRANCHCODE", BranchCode);
            }
            if (PolicyType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@POLICYTYPE", PolicyType);
            }
            if (Corporate.Length > 0)
            {
                cmd.Parameters.AddWithValue("@corporate", Corporate);
            }
            if (MembType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@MEMBTYPE", MembType);
            }
            if (STATUS.Length > 0)
            {
                cmd.Parameters.AddWithValue("@STATUS", STATUS);
            }
            if ((FromDate.Length == 10) && (ToDate.Length == 10))
            {
                cmd.Parameters.AddWithValue("@fromparam",FromDate);
                cmd.Parameters.AddWithValue("@tillparam",ToDate);
            }
            cmd.Parameters.AddWithValue("@entitycode1", entitycode);
         dataAdapter = new OleDbDataAdapter(cmd);
         dataAdapter.Fill(globalDataTable);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally 
        {
            if (cmd != null) cmd.Dispose();
            if (dataAdapter != null) dataAdapter.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return globalDataTable;
    }

    public DataTable CaseVolumePieChart(string entitycode, string entitytype, string RequestType, string TPACode, string status, string hospcode, string FromDate, string ToDate, string condition, string dateQuery)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        string sql = "";
        DataTable dt1 = null;
        try
        {
            switch (entitytype)
            {
                case "H":
                    if (RequestType.Contains("Claims"))
                    {
                        if (TPACode.Length > 0)
                        {
                            if ((TPACode.Length > 0) && (status.Length > 0))
                            {
                                sql = "SELECT datename(MONTH,CLAIMSUBTIME) as MONTH,COUNT(a.refno) COUNT,MAX(DATEPART(Month,claimsubtime)) orderdata,datename(MONTH,CLAIMSUBTIME) code,'MONTH' as clicktype  FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno  and hospcode=? and CLAIMSTATUS<>'UNSUBMITTED' " + condition + " " + dateQuery + " GROUP BY  datename(MONTH,CLAIMSUBTIME) ,DATEPART(Month,claimsubtime) ORDER BY orderdata ASC";
                            }
                            else
                            {
                                sql = "SELECT CLAIMSTATUS,COUNT(a.refno) COUNT,CLAIMSTATUS code,'STATUS' as clicktype FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno  and hospcode=? and CLAIMSTATUS<>'UNSUBMITTED' " + condition + " " + dateQuery + " GROUP BY CLAIMSTATUS";
                            }
                        }
                        else
                        {   
                            sql = "SELECT MAX(pr_tpa) tpaname,COUNT(a.refno) COUNT,tpacode code,'TPA' as clicktype FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno and hospcode=? and CLAIMSTATUS<>'UNSUBMITTED' " + condition + " " + dateQuery + " GROUP BY tpacode";
                        }
                    }
                    else
                    {
                        if (TPACode.Length > 0)
                        {
                            if ((TPACode.Length > 0) && (status.Length > 0))
                            {
                                sql = "SELECT DATENAME(MONTH,DATETIME_NEW) as MONTH,COUNT(a.refno) COUNT,MAX(DATEPART(MONTH,DATETIME_NEW)) orderdata,DATENAME(MONTH,DATETIME_NEW) code,'MONTH' as clicktype  FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno  and hospcode=? " + condition + " " + dateQuery + " GROUP BY DATENAME(MONTH,DATETIME_NEW),DATEPART(MONTH,DATETIME_NEW) ORDER BY orderdata ASC";
                            }
                            else
                            {
                                 sql = "SELECT preauthstatus,COUNT(a.refno)COUNT,preauthstatus code,'STATUS' as clicktype FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno  and hospcode=?  " + condition + " " + dateQuery + " group by preauthstatus";
                            }
                        }
                        else
                        {
                            sql = "SELECT MAX(pr_tpa) tpaname,COUNT(a.refno) COUNT,tpacode code,'TPA' as clicktype FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno  and hospcode=? " + condition + " " + dateQuery + "  GROUP BY tpacode";
                        }
                    }
                    break;
                case "T":
                    if (RequestType.Contains("Claims"))
                    {
                        if (hospcode.Length > 0)
                        {
                            if ((hospcode.Length > 0) && (status.Length> 0))
                            {
                                sql = "SELECT datename(MONTH,CLAIMSUBTIME) as MONTH,COUNT(a.refno) COUNT,MAX(DATEPART(Month,claimsubtime)) orderdata,DATENAME(Month,claimsubtime) code,'MONTH' as clicktype  FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno  and tpacode=? and CLAIMSTATUS<>'UNSUBMITTED' " + condition + " " + dateQuery + " GROUP BY datename(MONTH,CLAIMSUBTIME),DATEPART(MONTH,CLAIMSUBTIME) ORDER BY orderdata ASC";
                            }
                            else
                            {
                                 sql = "SELECT claimstatus,COUNT(a.refno) COUNT,CLAIMSTATUS code,'STATUS' as clicktype FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno  and tpacode=? and CLAIMSTATUS<>'UNSUBMITTED' " + condition + " " + dateQuery + "  GROUP BY claimstatus";
                            }
                        }
                        else
                        {
                            sql = "SELECT  MAX(hospname)hospname,COUNT(a.refno)COUNT,hospcode code,'HOSPNAME' as clicktype FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno and tpacode=? and CLAIMSTATUS<>'UNSUBMITTED' " + condition + " " + dateQuery + " GROUP BY hospcode";
                        }
                    }
                    else
                    {
                        if (hospcode.Length > 0)
                        {
                            if ((hospcode.Length > 0) && (status.Length > 0))
                            {
                                sql = "SELECT DATENAME(MONTH,DATETIME_NEW) as MONTH,COUNT(a.refno) COUNT,MAX(MONTH(DATETIME_NEW)) orderdata,DATENAME(MONTH,DATETIME_NEW) code,'MONTH' as clicktype  FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno  and tpacode=? " + condition + " " + dateQuery + " GROUP BY DATENAME(MONTH,DATETIME_NEW),MONTH(DATETIME_NEW) ORDER BY orderdata ASC";
                            }
                            else
                            {
                                sql = "SELECT preauthstatus,COUNT(a.refno) COUNT,preauthstatus code,'STATUS' as clicktype FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno  and tpacode=? " + condition + " " + dateQuery + " group by preauthstatus";
                            }
                        }
                        else
                        {
                             sql = "SELECT  MAX(hospname) hospname,COUNT(a.refno) COUNT,hospcode code,'HOSPNAME' as clicktype  FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno  and tpacode=? " + condition + " " + dateQuery + " GROUP BY hospcode";
                        }
                    }
                    break;
                case "HS":
                    if (RequestType.Contains("Claims"))
                    {
                        if (hospcode.Length > 0)
                        {
                            if ((TPACode.Length> 0) && (status.Length > 0))
                            {
                                 sql = "SELECT DATENAME(MONTH,claimsubtime) as MONTH,COUNT(a.refno) COUNT,MONTH(claimsubtime) code,'MONTH' as clicktype FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno and CLAIMSTATUS<>'UNSUBMITTED' " + condition + " " + dateQuery + " GROUP BY DATENAME(MONTH,claimsubtime),MONTH(claimsubtime)";
                            }
                            else if (TPACode.Length > 0)
                            {
                                sql = "SELECT CLAIMSTATUS,COUNT(a.refno) COUNT,CLAIMSTATUS code,'STATUS' as clicktype FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno and CLAIMSTATUS<>'UNSUBMITTED' " + condition + " " + dateQuery + " GROUP BY CLAIMSTATUS";
                            }
                            else
                            {
                             sql="SELECT MAX(pr_tpa) tpaname,COUNT(a.refno) COUNT,tpacode code,'TPA' as clicktype  FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno and CLAIMSTATUS<>'UNSUBMITTED' " + condition + " " + dateQuery + " GROUP BY tpacode";
                            }
                        }
                        else
                        {
                             sql = "SELECT MAX(hospname) hospname,COUNT(a.refno) COUNT,hospcode code,'HOSPNAME' as clicktype  FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno and CLAIMSTATUS<>'UNSUBMITTED' " + condition + " " + dateQuery + " GROUP BY hospcode";
                        }
                    }
                    else
                    {
                        if (hospcode.Length > 0)
                        {
                            if ((TPACode.Length > 0) && (status.Length > 0))
                            {
                                 sql = "SELECT DATENAME(MONTH,DATETIME_NEW) as MONTH,COUNT(a.refno) COUNT,MAX(MONTH(DATETIME_NEW)) orderdata,DATENAME(MONTH,DATETIME_NEW) code,'MONTH' as clicktype  FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno " + condition + " " + dateQuery + " GROUP BY DATENAME(MONTH,DATETIME_NEW),MONTH(DATETIME_NEW) ORDER BY orderdata ASC";

                            }
                            else if (TPACode.Length > 0)
                            {
                                 sql = "SELECT preauthstatus,COUNT(a.refno) COUNT,preauthstatus code,'STATUS' as clicktype FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno " + condition + " " + dateQuery + " GROUP BY preauthstatus";
                            }
                            else
                            {
                                sql = "SELECT max(pr_tpa) tpaname,COUNT(a.refno) COUNT,tpacode code,'TPA' as clicktype  FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno " + condition + " " + dateQuery + " GROUP BY tpacode";
                            }
                        }
                        else
                        {
                             sql = " SELECT MAX(hospname) hospname,COUNT(a.refno) COUNT,hospcode code,'HOSPNAME' as clicktype  FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno " + condition + " " + dateQuery + "   GROUP BY hospcode";
                        }
                    }
                    break;
                case "I":
                    if (RequestType.Contains("Claims"))
                    {
                        if (hospcode.Length > 0)
                        {
                            if ((TPACode.Length > 0) && (status.Length > 0))
                            {
                                 sql = "SELECT DATENAME(MONTH,claimsubtime) as MONTH,COUNT(a.refno) COUNT,DATENAME(MONTH,claimsubtime) code,'MONTH' as clicktype FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno and CLAIMSTATUS<>'UNSUBMITTED' and PR_INSCOMP =? " + condition + " " + dateQuery + "  GROUP BY DATENAME(MONTH,claimsubtime),MONTH(claimsubtime) order by MONTH(claimsubtime)";
                            }
                            else if (TPACode.Length> 0)
                            {
                                   sql = "SELECT CLAIMSTATUS,COUNT(a.refno) COUNT,CLAIMSTATUS code,'STATUS' as clicktype FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno and CLAIMSTATUS<>'UNSUBMITTED' and PR_INSCOMP =? " + condition + " " + dateQuery + " GROUP BY CLAIMSTATUS";
                            }
                            else
                            {
                                  sql = "SELECT MAX(pr_tpa) tpaname,COUNT(a.refno) COUNT,tpacode code,'TPA' as clicktype  FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno and CLAIMSTATUS<>'UNSUBMITTED' and PR_INSCOMP =? " + condition + " " + dateQuery + " GROUP BY tpacode";
                            }
                        }
                        else
                        {
                             sql = "SELECT MAX(hospname) hospname,COUNT(a.refno) COUNT,hospcode code,'HOSPNAME' as clicktype  FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno and CLAIMSTATUS<>'UNSUBMITTED' and PR_INSCOMP =? " + condition + " " + dateQuery + " GROUP BY hospcode";
                        }
                    }
                    else
                    {
                        if (hospcode.Length > 0)
                        {
                            if ((TPACode.Length > 0) && (status.Length > 0))
                            {
                                  sql = "SELECT DATENAME(MONTH,DATETIME_NEW) as MONTH,COUNT(a.refno) COUNT,MAX(MONTH(DATETIME_NEW)) orderdata,DATENAME(MONTH,DATETIME_NEW) code,'MONTH' as clicktype  FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno and PR_INSCOMP =? " + condition + " " + dateQuery + " GROUP BY DATENAME(MONTH,DATETIME_NEW),MONTH(DATETIME_NEW) ORDER BY orderdata ASC";
                            }
                            else if (TPACode.Length > 0)
                            {
                                 sql = "SELECT preauthstatus,COUNT(a.refno) COUNT,preauthstatus code,'STATUS' as clicktype FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno and PR_INSCOMP =? " + condition + " " + dateQuery + " GROUP BY preauthstatus";
                            }
                            else
                            {
                                  sql = "SELECT max(pr_tpa) tpaname,COUNT(a.refno) COUNT,tpacode code,'TPA' as clicktype  FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno and PR_INSCOMP =? " + condition + " " + dateQuery + " GROUP BY tpacode";
                            }
                        }
                        else
                        {
                             sql = "SELECT MAX(hospname) hospname,COUNT(a.refno) COUNT,hospcode code,'HOSPNAME' as clicktype  FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno and PR_INSCOMP =? " + condition + " " + dateQuery + "  GROUP BY hospcode";
                        }
                    }
                    break;
            }

            dt1 = new DataTable();
            cmd = new OleDbCommand(sql, conn);
            da = new OleDbDataAdapter(cmd);
            switch (entitytype)
            {
                case "H":
                    cmd.Parameters.AddWithValue("ventitycode", entitycode);
                    break;
                case "T":
                    cmd.Parameters.AddWithValue("ventitycode", entitycode);
                    break;
                case "I":
                    cmd.Parameters.AddWithValue("ventitycode", entitycode);
                    break;
            }
            if (hospcode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospcode", hospcode);
            }
            if (TPACode.Length> 0)
            {
                cmd.Parameters.AddWithValue("@tpacode", TPACode);
            }
            if (status.Length > 0)
            {
                cmd.Parameters.AddWithValue("@status", status);
            }
            if ((FromDate.Length == 10) && (ToDate.Length == 10))
            {
            //    if (Payer.IsDate(txtFromDate.Value.Trim(), txtToDate.Value.Trim()))
            //    {
                cmd.Parameters.AddWithValue("@fromparam", FromDate);
                cmd.Parameters.AddWithValue("@tillparam",ToDate);
                //}
            }
            cmd.CommandTimeout = 300;
            da.Fill(dt1);
           
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (da != null) da.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt1;
    }

    public DataTable CaseVolumeBarGraph(string entitycode, string entitytype, string RequestType, string TPACode, string status, string hospcode, string FromDate, string ToDate, string dateQuery)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        string sql = "";
        DataTable dt1 = null;
        string condition = "";
        try
        {

            if (hospcode.Length > 0)
            {
                condition += " AND hospcode=?";
            }
            if (TPACode.Length > 0)
            {
                if (entitytype.Contains("T"))
                {
                    condition += " AND PR_INSCOMP =? ";
                }
                else
                {
                    condition += " AND tpacode=?";
                }
            }
            if (status.Length> 0)
            {
                if (RequestType.Contains("Claims"))
                {
                    condition += " AND CLAIMSTATUS =?";
                }
                else
                {
                    condition += " AND preauthstatus =?";
                }
            }
            switch (entitytype)
            {
                case "H":

                    if (RequestType.Contains("Claims"))
                    {
                        sql = "SELECT DATENAME(M,claimsubtime) as MONTH,MAX(year(claimsubtime)) as YEAR,COUNT(a.refno)COUNT,MAX(left(convert(varchar,claimsubtime,111),7)) orderdata  FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno  and hospcode=? and CLAIMSTATUS<>'UNSUBMITTED'  " + condition + "  " + dateQuery + "  GROUP BY DATENAME(M,claimsubtime),left(convert(varchar,claimsubtime,111),7) ORDER BY orderdata ASC";
                    }
                    else
                    {
                        sql = "SELECT DATENAME(MM,DATETIME_NEW) as MONTH,MAX(YEAR(DATETIME_NEW)) as year,COUNT(a.refno)COUNT,MAX(left(convert(varchar,DATETIME_NEW,111),7)) orderdata  FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno  and hospcode=? " + condition + "  " + dateQuery + "  GROUP BY DATENAME(MM,DATETIME_NEW),left(convert(varchar,DATETIME_NEW,111),7) ORDER BY orderdata ASC";
                    }
                    break;
                case "T":

                    if (RequestType.Contains("Claims"))
                    {
                        sql = "SELECT DATENAME(M,claimsubtime) as MONTH,MAX(year(claimsubtime)) as YEAR,COUNT(a.refno) COUNT,MAX(left(convert(varchar,claimsubtime,111),7)) orderdata  FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno  and tpacode=? and  CLAIMSTATUS<>'UNSUBMITTED' " + condition + "  " + dateQuery + " GROUP BY DATENAME(M,claimsubtime),left(convert(varchar,claimsubtime,111),7) ORDER BY orderdata ASC";
                    }
                    else
                    {
                        sql = "SELECT DATENAME(MM,DATETIME_NEW) as MONTH,MAX(YEAR(DATETIME_NEW)) as year,COUNT(a.refno) COUNT,MAX(left(convert(varchar,DATETIME_NEW,111),7)) orderdata  FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno  and tpacode=? " + condition + "  " + dateQuery + "  GROUP BY DATENAME(MM,DATETIME_NEW),left(convert(varchar,DATETIME_NEW,111),7) ORDER BY orderdata ASC";
                    }

                    break;
                case "HS":
                    if (RequestType.Contains("Claims"))
                    {
                        sql = "SELECT DATENAME(M,claimsubtime) as MONTH,MAX(year(claimsubtime)) as YEAR,COUNT(a.refno) COUNT,MAX(left(convert(varchar,claimsubtime,111),7))orderdata  FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno   and CLAIMSTATUS<>'UNSUBMITTED' " + condition + " " + dateQuery + " GROUP BY DATENAME(MM,claimsubtime),left(convert(varchar,claimsubtime,111),7) ORDER BY orderdata ASC";
                    }
                    else
                    {
                        sql = "SELECT DATENAME(MM,DATETIME_NEW)  as MONTH,MAX(YEAR(DATETIME_NEW)) as year,COUNT(a.refno) COUNT,MAX(left(convert(varchar,DATETIME_NEW,111),7)) orderdata  FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno  " + condition + " " + dateQuery + "  GROUP BY DATENAME(MM,DATETIME_NEW) ,left(convert(varchar,DATETIME_NEW,111),7) ORDER BY orderdata ASC";
                    }
                    break;
                case "I":
                    if (RequestType.Contains("Claims"))
                    {
                        sql = "SELECT DATENAME(M,claimsubtime) as MONTH,MAX(year(claimsubtime)) as YEAR,COUNT(a.refno) COUNT,MAX(left(convert(varchar,DATETIME_NEW,111),7)) orderdata  FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno   and CLAIMSTATUS<>'UNSUBMITTED' and PR_INSCOMP =? " + condition + " " + dateQuery + " GROUP BY DATENAME(M,claimsubtime),left(convert(varchar,DATETIME_NEW,111),7) ORDER BY orderdata ASC";
                    }
                    else
                    {
                        sql = "SELECT DATENAME(MM,DATETIME_NEW) as MONTH,MAX(YEAR(DATETIME_NEW)) as year,COUNT(a.refno) COUNT,MAX(left(convert(varchar,DATETIME_NEW,111),7)) orderdata  FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno and PR_INSCOMP =? " + condition + " " + dateQuery + "  GROUP BY DATENAME(MM,DATETIME_NEW),left(convert(varchar,DATETIME_NEW,111),7) ORDER BY orderdata ASC";
                    }
                    break;

            }
            dt1 = new DataTable();
            cmd = new OleDbCommand(sql, conn);
            da = new OleDbDataAdapter(cmd);
            switch (entitytype)
            {
                case "H":
                    cmd.Parameters.AddWithValue("ventitycode", entitycode);
                    break;
                case "T":
                    cmd.Parameters.AddWithValue("ventitycode", entitycode);
                    break;
                case "I":
                    cmd.Parameters.AddWithValue("ventitycode", entitycode);
                    break;
            }
            if (hospcode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospcode", hospcode);
            }
            if (TPACode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@tpacode", TPACode);
            }
            if (status.Length > 0)
            {
                cmd.Parameters.AddWithValue("@status", status);
            }
            if ((FromDate.Length == 10) && (ToDate.Length == 10))
            {
                //if (Payer.IsDate(txtFromDate.Value.Trim(), txtToDate.Value.Trim()))
                //{
                cmd.Parameters.AddWithValue("@fromparam", FromDate);
                cmd.Parameters.AddWithValue("@tillparam", ToDate);
                //}
            }
            cmd.CommandTimeout = 300;
            da.Fill(dt1);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (da != null) da.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt1;
    }

    public DataTable TATLineGraph(string entitycode, string entitytype, string RequestType, string TPACode, string status, string hospcode, string FromDate, string ToDate, string dateQuery)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        string sql = "";
        DataTable dt1 = null;
        string condition = "";
        try
        {
            switch (entitytype)
            {
                case "H":
                    condition += " AND hospcode=? ";
                    break;
                case "T":
                    condition += " AND tpacode=?";
                    break;
                case "I":
                    condition += " AND PR_INSCOMP=? ";
                    break;
            }
            if (hospcode.Length > 0)
            {
                condition += " AND hospcode=?";
            }
            if (TPACode.Length > 0)
            {
                if (entitytype.Contains("T"))
                {
                    condition += " AND PR_INSCOMP =? ";
                }
                else
                {
                    condition += " AND tpacode=?";
                }
            }
            if (status.Length > 0)
            {
                if (RequestType.Contains("Claims"))
                {
                    condition += " AND CLAIMSTATUS =?";
                }
                else
                {
                    condition += " AND preauthstatus =?";
                }
            }
            
            if (RequestType.Contains("Claims"))
            {
                sql = "SELECT MAX(DATENAME(M,claimsubtime)) as MONTH,MAX(YEAR(claimsubtime)) as YEAR,COUNT(a.refno) COUNT, MAX(left(convert(varchar,claimsubtime,111),7)) orderdata,MAX(datediff(MINUTE,claimsubtime,claimprotime)) timediff,('TAT < 1 Days') TAT FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno  and   CLAIMSTATUS<>'UNSUBMITTED' " + condition + " AND datediff(MINUTE,claimsubtime,claimprotime) < 1440 " + dateQuery + " GROUP BY left(convert(varchar,claimsubtime,111),7)"+
                        "UNION SELECT MAX(DATENAME(M,claimsubtime)) as MONTH,MAX(YEAR(claimsubtime)) as YEAR,COUNT(a.refno) COUNT, MAX(left(convert(varchar,claimsubtime,111),7)) orderdata,MAX(datediff(MINUTE,claimsubtime,claimprotime)) timediff,('TAT 1 to 7 Days') TAT FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno  and  CLAIMSTATUS<>'UNSUBMITTED' " + condition + " AND datediff(MINUTE,claimsubtime,claimprotime) BETWEEN 1440 AND 10080 " + dateQuery + " GROUP BY left(convert(varchar,claimsubtime,111),7)"+
                        "UNION SELECT MAX(DATENAME(M,claimsubtime)) as MONTH,MAX(YEAR(claimsubtime)) as YEAR,COUNT(a.refno) COUNT, MAX(left(convert(varchar,claimsubtime,111),7)) orderdata,MAX(datediff(MINUTE,claimsubtime,claimprotime)) timediff,('TAT 7 to 14 Days') TAT FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno  and CLAIMSTATUS<>'UNSUBMITTED' " + condition + " AND datediff(MINUTE,claimsubtime,claimprotime) BETWEEN 10080 AND 20160 " + dateQuery + " GROUP BY left(convert(varchar,claimsubtime,111),7)"+
                        "UNION SELECT MAX(DATENAME(M,claimsubtime))as MONTH,MAX(YEAR(claimsubtime)) as YEAR,COUNT(a.refno) COUNT, MAX(left(convert(varchar,claimsubtime,111),7)) orderdata,MAX(datediff(MINUTE,claimsubtime,claimprotime)) timediff,('TAT 14 to 30 Days') TAT FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno  and  CLAIMSTATUS<>'UNSUBMITTED' " + condition + " AND datediff(MINUTE,claimsubtime,claimprotime) BETWEEN 20160 AND 43200 " + dateQuery + " GROUP BY left(convert(varchar,claimsubtime,111),7)"+
                        "UNION SELECT MAX(DATENAME(M,claimsubtime)) as MONTH,MAX(YEAR(claimsubtime)) as YEAR,COUNT(a.refno) COUNT, MAX(left(convert(varchar,claimsubtime,111),7)) orderdata,MAX(datediff(MINUTE,claimsubtime,claimprotime)) timediff,('TAT > 30 Days') TAT FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno  and  CLAIMSTATUS<>'UNSUBMITTED' " + condition + " AND datediff(MINUTE,claimsubtime,claimprotime)>43200  " + dateQuery + " GROUP BY left(convert(varchar,claimsubtime,111),7)"+
                        "ORDER BY orderdata ASC ";
            }
            else
            {
                sql = "SELECT MAX(DATENAME(M,DATETIME_NEW)) as MONTH,MAX(YEAR(DATETIME_NEW)) as YEAR,COUNT(a.refno)COUNT,  MAX(left(convert(varchar,DATETIME_NEW,111),7))orderdata,MAX(datediff(MINUTE,DATETIME_NEW,AUTHORIZEDTIME_NEW)) timediff,('TAT 0 to 2 hour')TAT FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno  " + condition + " AND datediff(MINUTE,DATETIME_NEW,authorizedtime) BETWEEN 0 AND 120 " + dateQuery + " GROUP BY left(convert(varchar,DATETIME_NEW,111),7)" +
                        " UNION SELECT MAX(DATENAME(M,DATETIME_NEW)) as MONTH,MAX(YEAR(DATETIME_NEW)) as YEAR,COUNT(a.refno) COUNT, MAX(left(convert(varchar,DATETIME_NEW,111),7)) orderdata,MAX(datediff(MINUTE,DATETIME_NEW,AUTHORIZEDTIME_NEW)) timediff,('TAT 2 to 4 hour')TAT FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno  " + condition + " AND datediff(MINUTE,DATETIME_NEW,authorizedtime) BETWEEN 120 AND 240 " + dateQuery + " GROUP BY left(convert(varchar,DATETIME_NEW,111),7)" +
                        " UNION SELECT MAX(DATENAME(M,DATETIME_NEW)) as MONTH,MAX(YEAR(DATETIME_NEW)) as YEAR,COUNT(a.refno) COUNT, MAX(left(convert(varchar,DATETIME_NEW,111),7)) orderdata,MAX(datediff(MINUTE,DATETIME_NEW,AUTHORIZEDTIME_NEW)) timediff,('TAT 4 to 6 hour')TAT FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno  " + condition + " AND datediff(MINUTE,DATETIME_NEW,authorizedtime) BETWEEN 240 AND 360 " + dateQuery + " GROUP BY left(convert(varchar,DATETIME_NEW,111),7)" +
                        " UNION SELECT MAX(DATENAME(M,DATETIME_NEW)) as MONTH,MAX(YEAR(DATETIME_NEW)) as YEAR,COUNT(a.refno) COUNT, MAX(left(convert(varchar,DATETIME_NEW,111),7)) orderdata,MAX(datediff(MINUTE,DATETIME_NEW,AUTHORIZEDTIME_NEW)) timediff,('TAT 6 to 10 hour')TAT FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno  " + condition + " AND datediff(MINUTE,DATETIME_NEW,authorizedtime) BETWEEN 360 AND 600 " + dateQuery + " GROUP BY left(convert(varchar,DATETIME_NEW,111),7)" +
                        " UNION SELECT MAX(DATENAME(M,DATETIME_NEW)) as MONTH,MAX(YEAR(DATETIME_NEW)) as YEAR,COUNT(a.refno) COUNT, MAX(left(convert(varchar,DATETIME_NEW,111),7)) orderdata,MAX(datediff(MINUTE,DATETIME_NEW,AUTHORIZEDTIME_NEW)) timediff,('TAT > 10 hour')TAT FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno  " + condition + " AND datediff(MINUTE,DATETIME_NEW,authorizedtime)>600 " + dateQuery + " GROUP BY left(convert(varchar,DATETIME_NEW,111),7) ORDER BY orderdata ASC";
            } 
            dt1 = new DataTable();
            cmd = new OleDbCommand(sql, conn);
            
            for (int i = 0; i < 5; i++)
            {
                switch (entitytype)
                {
                    case "H":
                        cmd.Parameters.AddWithValue("ventitycode", entitycode);
                        break;
                    case "T":
                        cmd.Parameters.AddWithValue("ventitycode", entitycode);
                        break;
                    case "I":
                        cmd.Parameters.AddWithValue("ventitycode", entitycode);
                        break;
                }
                if (hospcode.Length > 0)
                {
                    cmd.Parameters.AddWithValue("@hospcode", hospcode);
                }
                if (TPACode.Length > 0)
                {
                    cmd.Parameters.AddWithValue("@tpacode", TPACode);

                }
                if (status.Length > 0)
                {
                    cmd.Parameters.AddWithValue("@status", status);
                }
                if ((FromDate.Length == 10) && (ToDate.Length == 10))
                {
                    cmd.Parameters.AddWithValue("@fromparam", FromDate);
                    cmd.Parameters.AddWithValue("@tillparam", ToDate);
                }
            }
            da = new OleDbDataAdapter(cmd);
            cmd.CommandTimeout = 300;
            da.Fill(dt1);

        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (da != null) da.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt1;
    }

    public DataTable TATVLineGraph(string entitycode, string entitytype, string RequestType, string TPACode, string status, string hospcode, string FromDate, string ToDate, string dateQuery,string getview)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        string sql = "";
        DataTable dt1 = null;
        string condition = "";
        try
        {
            switch (entitytype)
            {
                case "H":
                    condition += " AND hospcode=? ";
                    break;
                case "T":
                    condition += " AND tpacode=?";
                    break;
                case "I":
                    condition += " AND PR_INSCOMP=? ";
                    break;
            }
            if (hospcode.Length > 0)
            {
                condition += " AND hospcode=?";
            }
            if (TPACode.Length > 0)
            {
                if (entitytype.Contains("T"))
                {
                    condition += " AND PR_INSCOMP =? ";
                }
                else
                {
                    condition += " AND tpacode=?";
                }
            }
            if (status.Length > 0)
            {
                if (RequestType.Contains("Claims"))
                {
                    condition += " AND CLAIMSTATUS =?";
                }
                else
                {
                    condition += " AND preauthstatus =?";
                }
            }

            if (RequestType.Contains("Claims"))
            {
                //sql = "SELECT MAX(TO_CHAR(claimsubtime,'MON')) as MONTH,MAX(TO_CHAR(claimsubtime,'yyyy')) as YEAR,ROUND(COUNT(a.refno)+ COUNT(a.refno)*.2) COUNT, MAX(TO_CHAR(claimsubtime,'yyyy/mm')) orderdata,MAX(ROUND(TO_NUMBER(claimprotime-claimsubtime)*1440)) timediff,('TAT < 1 Days') TAT FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno  and   CLAIMSTATUS<>'UNSUBMITTED' " + condition + " AND ROUND(TO_NUMBER(claimprotime-claimsubtime)*1440) < 1440 " + dateQuery + " GROUP BY TO_CHAR(claimsubtime,'yyyy/mm')" +
                //      "UNION SELECT MAX(TO_CHAR(claimsubtime,'MON')) as MONTH,MAX(TO_CHAR(claimsubtime,'yyyy')) as YEAR,ROUND(COUNT(a.refno)+ COUNT(a.refno)*.2) COUNT, MAX(TO_CHAR(claimsubtime,'yyyy/mm')) orderdata,MAX(ROUND(TO_NUMBER(claimprotime-claimsubtime)*1440)) timediff,('TAT 1 to 7 Days') TAT FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno  and  CLAIMSTATUS<>'UNSUBMITTED' " + condition + " AND ROUND(TO_NUMBER(claimprotime-claimsubtime)*1440) BETWEEN 1440 AND 10080 " + dateQuery + " GROUP BY TO_CHAR(claimsubtime,'yyyy/mm')" +
                //      "UNION SELECT MAX(TO_CHAR(claimsubtime,'MON')) as MONTH,MAX(TO_CHAR(claimsubtime,'yyyy')) as YEAR,ROUND(COUNT(a.refno)+ COUNT(a.refno)*.2) COUNT, MAX(TO_CHAR(claimsubtime,'yyyy/mm')) orderdata,MAX(ROUND(TO_NUMBER(claimprotime-claimsubtime)*1440)) timediff,('TAT 7 to 14 Days') TAT FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno  and CLAIMSTATUS<>'UNSUBMITTED' " + condition + " AND ROUND(TO_NUMBER(claimprotime-claimsubtime)*1440) BETWEEN 10080 AND 20160 " + dateQuery + " GROUP BY TO_CHAR(claimsubtime,'yyyy/mm')" +
                //      "UNION SELECT MAX(TO_CHAR(claimsubtime,'MON'))as MONTH,MAX(TO_CHAR(claimsubtime,'yyyy')) as YEAR,ROUND(COUNT(a.refno)+ COUNT(a.refno)*.2) COUNT, MAX(TO_CHAR(claimsubtime,'yyyy/mm')) orderdata,MAX(ROUND(TO_NUMBER(claimprotime-claimsubtime)*1440)) timediff,('TAT 14 to 30 Days') TAT FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno  and  CLAIMSTATUS<>'UNSUBMITTED' " + condition + " AND ROUND(TO_NUMBER(claimprotime-claimsubtime)*1440) BETWEEN 20160 AND 43200 " + dateQuery + " GROUP BY TO_CHAR(claimsubtime,'yyyy/mm')" +
                //      "UNION SELECT MAX(TO_CHAR(claimsubtime,'MON')) as MONTH,MAX(TO_CHAR(claimsubtime,'yyyy')) as YEAR,ROUND(COUNT(a.refno)+ COUNT(a.refno)*.2) COUNT, MAX(TO_CHAR(claimsubtime,'yyyy/mm')) orderdata,MAX(ROUND(TO_NUMBER(claimprotime-claimsubtime)*1440)) timediff,('TAT > 30 Days') TAT FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno  and  CLAIMSTATUS<>'UNSUBMITTED' " + condition + " AND ROUND(TO_NUMBER(claimprotime-claimsubtime)*1440)>43200  " + dateQuery + " GROUP BY TO_CHAR(claimsubtime,'yyyy/mm')ORDER BY orderdata ASC ";
                sql = "SELECT MAX(DATENAME(M,claimsubtime))MONTH,MAX(YEAR(claimsubtime)) YEAR,COUNT(a.refno) COUNT,MAX(left(convert(varchar,claimsubtime,111),7)) orderdata,MAX(datediff(MINUTE,claimsubtime,b.vtime))timediff,('TAT < 1 Days')TAT FROM " + getview + " a LEFT OUTER JOIN CGHS_CLAIM_VALID b ON (a.REFNO=b.REFNO AND a.CLAIM_HIST_TABLE_SZ=b.HID) WHERE datediff(MINUTE,claimsubtime,b.vtime)< 1440   AND CLAIMSTATUS<>'UNSUBMITTED' " + condition + " " + dateQuery + "  GROUP BY left(convert(varchar,claimsubtime,111),7)" +
                        "UNION SELECT MAX(DATENAME(M,claimsubtime))MONTH,MAX(YEAR(claimsubtime)) YEAR,COUNT(a.refno) COUNT,MAX(left(convert(varchar,claimsubtime,111),7)) orderdata,MAX(datediff(MINUTE,claimsubtime,b.vtime))timediff,('TAT 1 to 7 Days')TAT FROM " + getview + " a LEFT OUTER JOIN CGHS_CLAIM_VALID b ON (a.REFNO=b.REFNO AND a.CLAIM_HIST_TABLE_SZ=b.HID) WHERE datediff(MINUTE,claimsubtime,b.vtime) BETWEEN 1440 AND 10080  AND CLAIMSTATUS<>'UNSUBMITTED' " + condition + " " + dateQuery + " GROUP BY left(convert(varchar,claimsubtime,111),7)" +
                        "UNION SELECT MAX(DATENAME(M,claimsubtime))MONTH,MAX(YEAR(claimsubtime)) YEAR,COUNT(a.refno) COUNT,MAX(left(convert(varchar,claimsubtime,111),7)) orderdata,MAX(datediff(MINUTE,claimsubtime,b.vtime))timediff,('TAT 7 to 14 Days')TAT FROM " + getview + " a LEFT OUTER JOIN CGHS_CLAIM_VALID b ON (a.REFNO=b.REFNO AND a.CLAIM_HIST_TABLE_SZ=b.HID) WHERE datediff(MINUTE,claimsubtime,b.vtime) BETWEEN 10080 AND 20160  AND CLAIMSTATUS<>'UNSUBMITTED' " + condition + " " + dateQuery + "  GROUP BY left(convert(varchar,claimsubtime,111),7)" +
                        "UNION SELECT MAX(DATENAME(M,claimsubtime))MONTH,MAX(YEAR(claimsubtime)) YEAR,COUNT(a.refno) COUNT,MAX(left(convert(varchar,claimsubtime,111),7)) orderdata,MAX(datediff(MINUTE,claimsubtime,b.vtime))timediff,('TAT 14 to 30 Days')TAT FROM " + getview + " a LEFT OUTER JOIN CGHS_CLAIM_VALID b ON (a.REFNO=b.REFNO AND a.CLAIM_HIST_TABLE_SZ=b.HID) WHERE datediff(MINUTE,claimsubtime,b.vtime) BETWEEN 20160 AND 43200 AND CLAIMSTATUS<>'UNSUBMITTED' " + condition + " " + dateQuery + "  GROUP BY left(convert(varchar,claimsubtime,111),7)" +
                        "UNION SELECT MAX(DATENAME(M,claimsubtime))MONTH,MAX(YEAR(claimsubtime)) YEAR,COUNT(a.refno) COUNT,MAX(left(convert(varchar,claimsubtime,111),7)) orderdata,MAX(datediff(MINUTE,claimsubtime,b.vtime))timediff,('TAT > 30 Days')TAT FROM " + getview + " a LEFT OUTER JOIN CGHS_CLAIM_VALID b ON (a.REFNO=b.REFNO AND a.CLAIM_HIST_TABLE_SZ=b.HID) WHERE datediff(MINUTE,claimsubtime,b.vtime)>43200  AND CLAIMSTATUS<>'UNSUBMITTED' " + condition + " " + dateQuery + "  GROUP BY left(convert(varchar,claimsubtime,111),7)  ORDER BY orderdata ASC";

            }
            else
            {
                sql = "SELECT MAX(DATENAME(M,datetime))MONTH,MAX(YEAR(datetime)) YEAR,COUNT(a.refno) COUNT,MAX(left(convert(varchar,datetime,111),7)) orderdata,MAX(datediff(MINUTE,datetime,b.vtime))timediff,('TAT < 1 Days')TAT FROM " + getview + " a LEFT OUTER JOIN CGHS_PREAUTH_VALID b ON (a.REFNO=b.REFNO AND a.HIST_TABLE_SIZE_SZ=b.HID) WHERE datediff(MINUTE,datetime,b.vtime)BETWEEN 0 AND 120   " + condition + " " + dateQuery + "  GROUP BY left(convert(varchar,datetime,111),7)" +
                "UNION SELECT MAX(DATENAME(M,datetime))MONTH,MAX(YEAR(datetime)) YEAR,COUNT(a.refno) COUNT,MAX(left(convert(varchar,datetime,111),7)) orderdata,MAX(datediff(MINUTE,datetime,b.vtime))timediff,('TAT 1 to 7 Days')TAT FROM " + getview + " a LEFT OUTER JOIN CGHS_PREAUTH_VALID b ON (a.REFNO=b.REFNO AND a.HIST_TABLE_SIZE_SZ=b.HID) WHERE datediff(MINUTE,datetime,b.vtime) BETWEEN 120 AND 240   " + condition + " " + dateQuery + " GROUP BY left(convert(varchar,datetime,111),7)" +
                "UNION SELECT MAX(DATENAME(M,datetime))MONTH,MAX(YEAR(datetime)) YEAR,COUNT(a.refno) COUNT,MAX(left(convert(varchar,datetime,111),7)) orderdata,MAX(datediff(MINUTE,datetime,b.vtime))timediff,('TAT 7 to 14 Days')TAT FROM " + getview + " a LEFT OUTER JOIN CGHS_PREAUTH_VALID b ON (a.REFNO=b.REFNO AND a.HIST_TABLE_SIZE_SZ=b.HID) WHERE datediff(MINUTE,datetime,b.vtime) BETWEEN 240 AND 360   " + condition + " " + dateQuery + "  GROUP BY left(convert(varchar,datetime,111),7)" +
                "UNION SELECT MAX(DATENAME(M,datetime))MONTH,MAX(YEAR(datetime)) YEAR,COUNT(a.refno) COUNT,MAX(left(convert(varchar,datetime,111),7)) orderdata,MAX(datediff(MINUTE,datetime,b.vtime))timediff,('TAT 14 to 30 Days')TAT FROM " + getview + " a LEFT OUTER JOIN CGHS_PREAUTH_VALID b ON (a.REFNO=b.REFNO AND a.HIST_TABLE_SIZE_SZ=b.HID) WHERE datediff(MINUTE,datetime,b.vtime) BETWEEN 360 AND 600  " + condition + " " + dateQuery + "  GROUP BY left(convert(varchar,datetime,111),7)" +
                "UNION SELECT MAX(DATENAME(M,datetime))MONTH,MAX(YEAR(datetime)) YEAR,COUNT(a.refno) COUNT,MAX(left(convert(varchar,datetime,111),7)) orderdata,MAX(datediff(MINUTE,datetime,b.vtime))timediff,('TAT > 30 Days')TAT FROM " + getview + " a LEFT OUTER JOIN CGHS_PREAUTH_VALID b ON (a.REFNO=b.REFNO AND a.HIST_TABLE_SIZE_SZ=b.HID) WHERE datediff(MINUTE,datetime,b.vtime)>600   " + condition + " " + dateQuery + "  GROUP BY left(convert(varchar,datetime,111),7)  ORDER BY orderdata ASC";
                
            }


            dt1 = new DataTable();
            cmd = new OleDbCommand(sql, conn);
            da = new OleDbDataAdapter(cmd);
            switch (entitytype)
            {
                case "H":
                    cmd.Parameters.AddWithValue("ventitycode", entitycode);
                    cmd.Parameters.AddWithValue("ventitycode1", entitycode);
                    cmd.Parameters.AddWithValue("ventitycode2", entitycode);
                    cmd.Parameters.AddWithValue("ventitycode3", entitycode);
                    cmd.Parameters.AddWithValue("ventitycode4", entitycode);
                    break;
                case "T":
                    cmd.Parameters.AddWithValue("ventitycode", entitycode);
                    cmd.Parameters.AddWithValue("ventitycode1", entitycode);
                    cmd.Parameters.AddWithValue("ventitycode2", entitycode);
                    cmd.Parameters.AddWithValue("ventitycode3", entitycode);
                    cmd.Parameters.AddWithValue("ventitycode4", entitycode);
                    break;
                case "I":
                    cmd.Parameters.AddWithValue("ventitycode", entitycode);
                    cmd.Parameters.AddWithValue("ventitycode1", entitycode);
                    cmd.Parameters.AddWithValue("ventitycode2", entitycode);
                    cmd.Parameters.AddWithValue("ventitycode3", entitycode);
                    cmd.Parameters.AddWithValue("ventitycode4", entitycode);
                    break;
            }
            if (hospcode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospcode", hospcode);
                cmd.Parameters.AddWithValue("@hospcode1", hospcode);
                cmd.Parameters.AddWithValue("@hospcode2", hospcode);
                cmd.Parameters.AddWithValue("@hospcode3", hospcode);
                cmd.Parameters.AddWithValue("@hospcode4", hospcode);
            }
            if (TPACode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@tpacode", TPACode);
                cmd.Parameters.AddWithValue("@tpacode1", TPACode);
                cmd.Parameters.AddWithValue("@tpacode2", TPACode);
                cmd.Parameters.AddWithValue("@tpacode3", TPACode);
                cmd.Parameters.AddWithValue("@tpacode4", TPACode);
            }
            if (status.Length > 0)
            {
                cmd.Parameters.AddWithValue("@status", status);
                cmd.Parameters.AddWithValue("@status1", status);
                cmd.Parameters.AddWithValue("@status2", status);
                cmd.Parameters.AddWithValue("@status3", status);
                cmd.Parameters.AddWithValue("@status4", status);
            }
            if ((FromDate.Length == 10) && (ToDate.Length == 10))
            {
                //if (Payer.IsDate(txtFromDate.Value.Trim(), txtToDate.Value.Trim()))
                //{
                cmd.Parameters.AddWithValue("@fromparam", FromDate);
                cmd.Parameters.AddWithValue("@tillparam", ToDate);
                cmd.Parameters.AddWithValue("@fromparam1", FromDate);
                cmd.Parameters.AddWithValue("@tillparam1", ToDate);
                cmd.Parameters.AddWithValue("@fromparam2", FromDate);
                cmd.Parameters.AddWithValue("@tillparam2", ToDate);
                cmd.Parameters.AddWithValue("@fromparam3", FromDate);
                cmd.Parameters.AddWithValue("@tillparam3", ToDate);
                cmd.Parameters.AddWithValue("@fromparam4", FromDate);
                cmd.Parameters.AddWithValue("@tillparam4", ToDate);
                //}
            }
            cmd.CommandTimeout = 300;
            da.Fill(dt1);

            
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (da != null) da.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt1;
    }

    public DataTable CreateBillTandAChart(string entitycode, string entitytype, string RequestType, string TPACode, string status, string hospcode, string FromDate, string ToDate, string datequery)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        string query = "";
        DataTable dt1 = null;
        string condition = "";
        try
        {

            if (hospcode.Length > 0)
            {
                condition += " AND hospcode=?";
            }
            if (TPACode.Length > 0)
            {
                if (entitytype.Contains("T"))
                {
                    condition += " AND PR_INSCOMP =? ";
                }
                else
                {
                    condition += " AND tpacode=?";
                }
            }
            if (status.Length> 0)
            {
                if (RequestType.Contains("Claims"))
                {
                    condition += " AND CLAIMSTATUS =?";
                }
                else
                {
                    condition += " AND preauthstatus =?";
                }
            }
           switch (entitytype)
            {
                case "H":
                    if (RequestType.Equals("Claims"))
                    {
                        //query = "SELECT * FROM ( SELECT 'BillAmount' AMOUNTSTATUS,MAX(TO_CHAR(CLAIMSUBTIME,'MM')) as MONTH,MAX(TO_CHAR(CLAIMSUBTIME,'MON YY')) as YEAR,SUM(TRANSLATE(UPPER(trim(treatmentcost)),'1234567890ABCDEFGHIJKLMNOPQRSTUVWXYZ ~!@#$%^&*()_+}{:?><`-=]['''';/.,','1234567890')) COUNT, MAX(TO_CHAR(CLAIMSUBTIME,'yyyy/mm')) orderdata FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno  and hospcode=? and claimstatus<>'UNSUBMITTED' AND trim(pr_tpa) NOT IN ('Select TPA') " + condition + datequery + " GROUP BY 'BillAmount',TO_CHAR(CLAIMSUBTIME,'yyyy/mm') UNION SELECT 'ApprovedAmount' AMOUNTSTATUS,MAX(TO_CHAR(CLAIMSUBTIME,'MM')) as MONTH,MAX(TO_CHAR(CLAIMSUBTIME,'MON YY')) as YEAR,SUM(TRANSLATE(UPPER(trim(CLAIMAPPAMOUNT)),'1234567890ABCDEFGHIJKLMNOPQRSTUVWXYZ ~!@#$%^&*()_+}{:?><`-=]['''';/.,','1234567890')) COUNT, MAX(TO_CHAR(CLAIMSUBTIME,'yyyy/mm')) orderdata FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno  and hospcode=? and claimstatus<>'UNSUBMITTED' AND trim(pr_tpa) NOT IN ('Select TPA') " + condition + datequery + " GROUP BY 'ApprovedAmount',TO_CHAR(CLAIMSUBTIME,'yyyy/mm') ORDER BY orderdata ) WHERE COUNT IS  NOT NULL AND COUNT>0";
                        query = "SELECT * FROM ( SELECT 'BillAmount' AMOUNTSTATUS,month(CLAIMSUBTIME) as MONTH,RIGHT(convert(varchar,CLAIMSUBTIME,6),6) as YEAR,SUM(CAST(treatmentcost as float)) COUNT, left(convert(varchar,CLAIMSUBTIME,111),7) orderdata FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno  and hospcode=? and claimstatus<>'UNSUBMITTED' AND pr_tpa NOT IN ('Select TPA') " + condition + datequery + " GROUP BY LEFT(convert(varchar,CLAIMSUBTIME,111),7),RIGHT(convert(varchar,CLAIMSUBTIME,6),6),MONTH(CLAIMSUBTIME) UNION SELECT 'ApprovedAmount' AMOUNTSTATUS,MONTH(CLAIMSUBTIME) as MONTH,RIGHT(convert(varchar,CLAIMSUBTIME,6),6) as YEAR,SUM(CLAIMAPPAMOUNT) COUNT, LEFT(convert(varchar,CLAIMSUBTIME,111),7) orderdata FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno  and hospcode=? and claimstatus<>'UNSUBMITTED' AND pr_tpa NOT IN ('Select TPA') " + condition + datequery + " GROUP BY LEFT(convert(varchar,CLAIMSUBTIME,111),7),RIGHT(convert(varchar,CLAIMSUBTIME,6),6),MONTH(CLAIMSUBTIME))r WHERE COUNT IS  NOT NULL AND COUNT>0 ORDER BY orderdata";
                    }
                    else
                    {
                        query = "SELECT * FROM ( SELECT 'BillAmount' AMOUNTSTATUS,month(DATETIME_NEW) as MONTH,RIGHT(convert(varchar,DATETIME_NEW,6),6) as YEAR,SUM(CAST(treatmentcost as float)) COUNT, left(convert(varchar,DATETIME_NEW,111),7) orderdata FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno  and hospcode=? AND pr_tpa NOT IN ('Select TPA') " + condition + datequery + " GROUP BY LEFT(convert(varchar,DATETIME_NEW,111),7),RIGHT(convert(varchar,DATETIME_NEW,6),6),MONTH(DATETIME_NEW) UNION SELECT 'ApprovedAmount' AMOUNTSTATUS,MONTH(DATETIME_NEW) as MONTH,RIGHT(convert(varchar,DATETIME_NEW,6),6) YEAR,SUM(TOTALAPPAMOUNT) COUNT, left(convert(varchar,DATETIME_NEW,111),7) orderdata FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno  and hospcode=? AND pr_tpa NOT IN ('Select TPA') " + condition + datequery + " GROUP BY left(convert(varchar,DATETIME_NEW,111),7),RIGHT(convert(varchar,DATETIME_NEW,6),6),MONTH(DATETIME_NEW) )r WHERE COUNT IS  NOT NULL AND COUNT>0 ORDER BY orderdata";
                    }
                    break;
                case "T":

                    if (RequestType.Equals("Claims"))
                    {
                        query = "SELECT * FROM ( SELECT 'BillAmount' AMOUNTSTATUS,month(CLAIMSUBTIME) as MONTH,RIGHT(convert(varchar,CLAIMSUBTIME,6),6) as YEAR,SUM(CAST(treatmentcost as float)) COUNT, left(convert(varchar,CLAIMSUBTIME,111),7) orderdata FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno  and tpacode=? and claimstatus<>'UNSUBMITTED'  " + condition + datequery + " GROUP BY LEFT(convert(varchar,CLAIMSUBTIME,111),7),RIGHT(convert(varchar,CLAIMSUBTIME,6),6),MONTH(CLAIMSUBTIME) UNION SELECT 'ApprovedAmount' AMOUNTSTATUS,MONTH(CLAIMSUBTIME) as MONTH,RIGHT(convert(varchar,CLAIMSUBTIME,6),6) as YEAR,SUM(CLAIMAPPAMOUNT) COUNT,LEFT(convert(varchar,CLAIMSUBTIME,111),7) orderdata FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno  and tpacode=? and claimstatus<>'UNSUBMITTED'  " + condition + datequery + " GROUP BY LEFT(convert(varchar,CLAIMSUBTIME,111),7),RIGHT(convert(varchar,CLAIMSUBTIME,6),6),MONTH(CLAIMSUBTIME))r WHERE COUNT IS  NOT NULL AND COUNT>0 ORDER BY orderdata";
                    }
                    else
                    {
                        query = "SELECT * FROM ( SELECT 'BillAmount' AMOUNTSTATUS,month(DATETIME_NEW) as MONTH,RIGHT(convert(varchar,DATETIME_NEW,6),6)  as YEAR,SUM(CAST(treatmentcost as float)) COUNT, left(convert(varchar,DATETIME_NEW,111),7) orderdata FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno  and tpacode=?   " + condition + datequery + " GROUP BY LEFT(convert(varchar,DATETIME_NEW,111),7),RIGHT(convert(varchar,DATETIME_NEW,6),6),MONTH(DATETIME_NEW) UNION SELECT 'ApprovedAmount' AMOUNTSTATUS,MONTH(DATETIME_NEW)as MONTH,RIGHT(convert(varchar,DATETIME_NEW,6),6) as YEAR,SUM(TOTALAPPAMOUNT)COUNT,left(convert(varchar,DATETIME_NEW,111),7) orderdata FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno  and tpacode=?   " + condition + datequery + " GROUP BY left(convert(varchar,DATETIME_NEW,111),7),RIGHT(convert(varchar,DATETIME_NEW,6),6),MONTH(DATETIME_NEW) )r WHERE COUNT IS  NOT NULL AND COUNT>0 ORDER BY orderdata";
                    }
                    break;
                case "HS":

                    if (RequestType.Equals("Claims"))
                    {
                        query = "SELECT * FROM ( SELECT 'BillAmount' AMOUNTSTATUS,month(CLAIMSUBTIME) as MONTH,RIGHT(convert(varchar,CLAIMSUBTIME,6),6)  as YEAR,SUM(CAST(treatmentcost as float)) COUNT, left(convert(varchar,CLAIMSUBTIME,111),7) orderdata FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno  and claimstatus<>'UNSUBMITTED' AND pr_tpa NOT IN ('Select TPA') " + condition + datequery + " GROUP BY left(convert(varchar,CLAIMSUBTIME,111),7),RIGHT(convert(varchar,CLAIMSUBTIME,6),6),MONTH(CLAIMSUBTIME) UNION SELECT 'ApprovedAmount' AMOUNTSTATUS,MONTH(CLAIMSUBTIME) as MONTH, RIGHT(convert(varchar,CLAIMSUBTIME,6),6) as YEAR,SUM(CLAIMAPPAMOUNT) COUNT, left(convert(varchar,CLAIMSUBTIME,111),7) orderdata FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno  and claimstatus<>'UNSUBMITTED' AND pr_tpa NOT IN ('Select TPA') " + condition + datequery + " GROUP BY left(convert(varchar,CLAIMSUBTIME,111),7),RIGHT(convert(varchar,CLAIMSUBTIME,6),6),MONTH(CLAIMSUBTIME))r WHERE COUNT IS  NOT NULL AND COUNT>0 ORDER BY orderdata";
                    }
                    else
                    {
                        query = "SELECT * FROM ( SELECT 'BillAmount' AMOUNTSTATUS,month(DATETIME_NEW) as MONTH,RIGHT(convert(varchar,DATETIME_NEW,6),6) as YEAR,SUM(CAST(treatmentcost as float)) COUNT,left(convert(varchar,DATETIME_NEW,111),7) orderdata FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno   AND pr_tpa NOT IN ('Select TPA') " + condition + datequery + " GROUP BY left(convert(varchar,DATETIME_NEW,111),7),RIGHT(convert(varchar,DATETIME_NEW,6),6),MONTH(DATETIME_NEW) UNION SELECT 'ApprovedAmount' AMOUNTSTATUS,MONTH(DATETIME_NEW) as MONTH,RIGHT(convert(varchar,DATETIME_NEW,6),6) as YEAR,SUM(TOTALAPPAMOUNT) COUNT, left(convert(varchar,DATETIME_NEW,111),7) orderdata FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno  AND pr_tpa NOT IN ('Select TPA') " + condition + datequery + " GROUP BY left(convert(varchar,DATETIME_NEW,111),7),RIGHT(convert(varchar,DATETIME_NEW,6),6),MONTH(DATETIME_NEW))r WHERE COUNT IS  NOT NULL AND COUNT>0 ORDER BY orderdata";
                    }
                    break;
                case "I":

                    if (RequestType.Equals("Claims"))
                    {
                        query = "SELECT * FROM ( SELECT 'BillAmount' AMOUNTSTATUS,month(CLAIMSUBTIME) as MONTH,RIGHT(convert(varchar,CLAIMSUBTIME,6),6)  as YEAR,SUM(CAST(treatmentcost as float)) COUNT, left(convert(varchar,CLAIMSUBTIME,111),7)  orderdata FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno  and claimstatus<>'UNSUBMITTED' AND pr_tpa NOT IN ('Select TPA') AND PR_INSCOMP=?  " + condition + datequery + " GROUP BY left(convert(varchar,CLAIMSUBTIME,111),7),RIGHT(convert(varchar,CLAIMSUBTIME,6),6),MONTH(CLAIMSUBTIME)  UNION SELECT 'ApprovedAmount' AMOUNTSTATUS,MONTH(CLAIMSUBTIME)) as MONTH,RIGHT(convert(varchar,CLAIMSUBTIME,6),6)  as YEAR,SUM(CLAIMAPPAMOUNT) COUNT, left(convert(varchar,CLAIMSUBTIME,111),7) orderdata FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno  and claimstatus<>'UNSUBMITTED' AND pr_tpa NOT IN ('Select TPA') " + condition + datequery + " GROUP BY left(convert(varchar,CLAIMSUBTIME,111),7),RIGHT(convert(varchar,CLAIMSUBTIME,6),6),MONTH(CLAIMSUBTIME) ) WHERE COUNT IS  NOT NULL AND COUNT>0 ORDER BY orderdata";
                    }
                    else
                    {
                        query = "SELECT * FROM ( SELECT 'BillAmount' AMOUNTSTATUS,month(DATETIME_NEW) as MONTH,RIGHT(convert(varchar,DATETIME_NEW,6),6) as YEAR,SUM(CAST(treatmentcost as float)) COUNT,left(convert(varchar,DATETIME_NEW,111),7) orderdata FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno   AND pr_tpa NOT IN ('Select TPA') AND PR_INSCOMP=?  " + condition + datequery + " GROUP BY left(convert(varchar,DATETIME_NEW,111),7),RIGHT(convert(varchar,DATETIME_NEW,6),6),MONTH(DATETIME_NEW) UNION SELECT 'ApprovedAmount' AMOUNTSTATUS,MONTH(DATETIME_NEW) as MONTH,RIGHT(convert(varchar,DATETIME_NEW,6),6) as YEAR,SUM(TOTALAPPAMOUNT) COUNT, left(convert(varchar,DATETIME_NEW,111),7) orderdata FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno  AND pr_tpa NOT IN ('Select TPA') " + condition + datequery + " GROUP BY left(convert(varchar,DATETIME_NEW,111),7),RIGHT(convert(varchar,DATETIME_NEW,6),6),MONTH(DATETIME_NEW) )r WHERE COUNT IS  NOT NULL AND COUNT>0 ORDER BY orderdata";
                    }
                    break;
            
            }
            cmd = new OleDbCommand(query, conn);
            da = new OleDbDataAdapter(cmd);

            if (entitytype == "I")
            {
                cmd.Parameters.AddWithValue("ventitycode", entitycode);
            }
                       
            for (int i = 0; i < 2; i++)
            {
                switch (entitytype)
                {
                    case "H":
                        cmd.Parameters.AddWithValue("ventitycode1", entitycode);
                        break;
                    case "T":
                        cmd.Parameters.AddWithValue("ventitycode1", entitycode);
                        break;
                }
                if (hospcode.Length > 0)
                {
                    cmd.Parameters.AddWithValue("@hospcode", hospcode);
                }
                if (TPACode.Length > 0)
                {
                    cmd.Parameters.AddWithValue("@tpacode", TPACode);
                }
                if (status.Length > 0)
                {
                    cmd.Parameters.AddWithValue("@status", status);
                }
                if ((FromDate.Length == 10) && (ToDate.Length == 10))
                {
                    cmd.Parameters.AddWithValue("@fromparam", FromDate);
                    cmd.Parameters.AddWithValue("@tillparam", ToDate);
                }
            }
            cmd.CommandTimeout = 300;
            dt1 = new DataTable();
            da.Fill(dt1);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (da != null) da.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt1;
    }
    
    public DataTable CreateAgeGroupWiseChart(string entitycode, string entitytype, string RequestType, string TPACode, string status, string hospcode, string FromDate, string ToDate, string datequery)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        string query = "";
        DataTable dt1 = null;
        string condition = "";
        try
        {
            if (hospcode.Length > 0)
            {
                condition += " AND hospcode=?";
            }
            if (TPACode.Length > 0)
            {
                if (entitytype.Contains("T"))
                {
                    condition += " AND PR_INSCOMP =? ";
                }
                else
                {
                    condition += " AND tpacode=?";
                }
            }
            if (status.Length> 0)
            {
                if (RequestType.Contains("Claims"))
                {
                    condition += " AND CLAIMSTATUS =?";
                }
                else
                {
                    condition += " AND preauthstatus =?";
                }
            }
           switch (entitytype)
            {
                case "H":
                    if (RequestType.Equals("Claims"))
                    {

                        query = "SELECT PR_SEX,TPAZONE,SUBSTRING(PR_AGE,0,2) AGE,HOSPCODE,TPACODE,DATENAME(MM,CLAIMSUBTIME) as MONTH,RIGHT(convert(varchar,CLAIMSUBTIME,6),6) as YEAR,CLAIMSUBTIME orderdata FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno and hospcode=? and CLAIMSTATUS<>'UNSUBMITTED' " + condition + datequery + " ORDER BY orderdata desc";
                    }
                    else
                    {
                        query = "SELECT PR_SEX,TPAZONE,SUBSTRING(PR_AGE,0,2) AGE,HOSPCODE,TPACODE,DATENAME(MM,DATETIME_NEW) as MONTH,RIGHT(convert(varchar,DATETIME_NEW,6),6) as YEAR,DATETIME_NEW orderdata FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno  and hospcode=? " + condition + datequery + " ORDER BY orderdata desc";
                    }
                    break;
                case "T":

                    if (RequestType.Equals("Claims"))
                    {
                        query = "SELECT PR_SEX,TPAZONE,SUBSTRING(PR_AGE,0,2) AGE,HOSPCODE,TPACODE,DATENAME(MM,CLAIMSUBTIME) as MONTH,RIGHT(convert(varchar,CLAIMSUBTIME,6),6) as YEAR,CLAIMSUBTIME orderdata FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno  and tpacode=? and CLAIMSTATUS<>'UNSUBMITTED' " + condition + datequery + " ORDER BY orderdata desc";
                    }
                    else
                    {
                        query = "SELECT PR_SEX,TPAZONE,SUBSTRING(PR_AGE,0,2) AGE,HOSPCODE,TPACODE,DATENAME(MM,DATETIME_NEW) as MONTH,RIGHT(convert(varchar,DATETIME_NEW,6),6) as YEAR,DATETIME_NEW orderdata FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno  and tpacode=? " + condition + datequery + " ORDER BY orderdata desc";  
                    }
                    break;
                case "HS":

                    if (RequestType.Equals("Claims"))
                    {
                        query = "SELECT PR_SEX,TPAZONE,SUBSTRING(PR_AGE,0,2) AGE,HOSPCODE,TPACODE,DATENAME(MM,CLAIMSUBTIME) as MONTH,RIGHT(convert(varchar,CLAIMSUBTIME,6),6) as YEAR,CLAIMSUBTIME orderdata FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno  and CLAIMSTATUS<>'UNSUBMITTED' " + condition + datequery + " ORDER BY orderdata desc";
                    }
                    else
                    {
                        query = "SELECT PR_SEX,TPAZONE,SUBSTRING(PR_AGE,0,2) AGE,HOSPCODE,TPACODE,DATENAME(MM,DATETIME_NEW) as MONTH,RIGHT(convert(varchar,DATETIME_NEW,6),6) as YEAR,DATETIME_NEW orderdata FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno   " + condition + datequery + " ORDER BY orderdata desc";
                    }
                    break;
                case "I":

                    if (RequestType.Equals("Claims"))
                    {
                        query = "SELECT PR_SEX,TPAZONE,SUBSTRING(PR_AGE,0,2) AGE,HOSPCODE,TPACODE,DATENAME(MM,CLAIMSUBTIME) as MONTH,RIGHT(convert(varchar,CLAIMSUBTIME,6),6) as YEAR,CLAIMSUBTIME orderdata FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno  and CLAIMSTATUS<>'UNSUBMITTED' and PR_INSCOMP =? " + condition + datequery + " ORDER BY orderdata desc";
                    }
                    else
                    {
                        query = "SELECT PR_SEX,TPAZONE,SUBSTRING(PR_AGE,0,2) AGE,HOSPCODE,TPACODE,DATENAME(MM,DATETIME_NEW) as MONTH,RIGHT(convert(varchar,DATETIME_NEW,6),6)  as YEAR,DATETIME_NEW orderdata FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno and PR_INSCOMP =?  " + condition + datequery + " ORDER BY orderdata desc";
                    }
                    break;
            
            }
            cmd = new OleDbCommand(query, conn);
            da = new OleDbDataAdapter(cmd);
            switch (entitytype)
            {
                case "H":
                    cmd.Parameters.AddWithValue("ventitycode1", entitycode);
                   
                    break;
                case "T":
                    cmd.Parameters.AddWithValue("ventitycode1", entitycode);
                    
                    break;
                case "I":
                    cmd.Parameters.AddWithValue("ventitycode1", entitycode);
                    break;
            }
            if (hospcode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospcode", hospcode);
               
            }
            if (TPACode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@tpacode", TPACode);
               
            }
            if (status.Length > 0)
            {
                cmd.Parameters.AddWithValue("@status", status);
               
            }
            if ((FromDate.Length == 10) && (ToDate.Length == 10))
            {
                cmd.Parameters.AddWithValue("@fromparam", FromDate);
                cmd.Parameters.AddWithValue("@tillparam", ToDate);
            }
            cmd.CommandTimeout = 300;
            dt1 = new DataTable();
            da.Fill(dt1);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (da != null) da.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt1;
    }

    public DataTable CreateGenderwiseChart(string entitycode, string entitytype, string RequestType, string TPACode, string status, string hospcode, string FromDate, string ToDate, string datequery)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        string query = "";
        DataTable dt1 = null;
        string condquery = "";
        try
        {
            if (hospcode.Length > 0)
            {
                condquery += " AND hospcode=?";
            }
            if (TPACode.Length > 0)
            {
                if (entitytype.Contains("T"))
                {
                    condquery += " AND PR_INSCOMP =? ";
                }
                else
                {
                    condquery += " AND tpacode=?";
                }
            }
            if (status.Length > 0)
            {
                if (RequestType.Contains("Claims"))
                {
                    condquery += " AND CLAIMSTATUS =?";
                }
                else
                {
                    condquery += " AND preauthstatus =?";
                }
            }
            
            switch (entitytype)
            {
                case "H":
                    if (RequestType.Equals("Claims"))
                    {
                        query = "SELECT PR_SEX,MONTH(CLAIMSUBTIME) AS MONTH,RIGHT(CONVERT(VARCHAR,CLAIMSUBTIME,6),6) AS YEAR,COUNT(a.refno)COUNT, LEFT(CONVERT(VARCHAR,CLAIMSUBTIME,111),7) orderdata FROM PATIENTINFODETAILS a,TPADETAILS b,HOSPDETAILS c WHERE a.refno=b.refno AND a.refno=c.refno  AND hospcode=? AND CLAIMSTATUS<>'UNSUBMITTED' " + condquery + datequery + " GROUP BY PR_SEX,LEFT(CONVERT(VARCHAR,CLAIMSUBTIME,111),7),RIGHT(CONVERT(VARCHAR,CLAIMSUBTIME,6),6),MONTH(CLAIMSUBTIME)  ORDER BY orderdata,PR_SEX";
                    }
                    else
                    {
                        query = "SELECT PR_SEX,MONTH(DATETIME_NEW) as MONTH,RIGHT(CONVERT(VARCHAR,DATETIME_NEW,6),6) as YEAR,COUNT(a.refno)COUNT, LEFT(CONVERT(VARCHAR,DATETIME_NEW,111),7) orderdata FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno  and hospcode=? " + condquery + datequery + " GROUP BY PR_SEX,LEFT(CONVERT(VARCHAR,DATETIME_NEW,111),7),RIGHT(CONVERT(VARCHAR,DATETIME_NEW,6),6),MONTH(DATETIME_NEW)   ORDER BY orderdata,PR_SEX";
                    }
                    break;
                case "T":

                    if (RequestType.Equals("Claims"))
                    {
                        query = "SELECT PR_SEX,MONTH(CLAIMSUBTIME) as MONTH,RIGHT(CONVERT(VARCHAR,CLAIMSUBTIME,6),6) as YEAR,COUNT(a.refno) COUNT, LEFT(CONVERT(VARCHAR,CLAIMSUBTIME,111),7) orderdata FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno  and tpacode=? and CLAIMSTATUS<>'UNSUBMITTED'  " + condquery + datequery + " GROUP BY PR_SEX,LEFT(CONVERT(VARCHAR,CLAIMSUBTIME,111),7),RIGHT(CONVERT(VARCHAR,CLAIMSUBTIME,6),6),MONTH(CLAIMSUBTIME)  ORDER BY orderdata,PR_SEX";
                    }
                    else
                    {
                        query = "SELECT PR_SEX,MONTH(DATETIME_NEW) as MONTH,RIGHT(CONVERT(VARCHAR,DATETIME_NEW,6),6) as YEAR,COUNT(a.refno)COUNT,LEFT(CONVERT(VARCHAR,DATETIME_NEW,111),7) orderdata FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno  and tpacode=? " + condquery + datequery + " GROUP BY PR_SEX,LEFT(CONVERT(VARCHAR,DATETIME_NEW,111),7),RIGHT(CONVERT(VARCHAR,DATETIME_NEW,6),6),MONTH(DATETIME_NEW) ORDER BY orderdata,PR_SEX";
                    }
                    break;
                case "HS":
                    if (RequestType.Equals("Claims"))
                    {
                        query = "SELECT PR_SEX,MONTH(CLAIMSUBTIME) AS MONTH,RIGHT(CONVERT(VARCHAR,CLAIMSUBTIME,6),6) AS YEAR,COUNT(a.refno)COUNT, LEFT(CONVERT(VARCHAR,CLAIMSUBTIME,111),7) orderdata FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno   and CLAIMSTATUS<>'UNSUBMITTED' " + condquery + datequery + " GROUP BY PR_SEX,LEFT(CONVERT(VARCHAR,CLAIMSUBTIME,111),7),RIGHT(CONVERT(VARCHAR,CLAIMSUBTIME,6),6),MONTH(CLAIMSUBTIME)  ORDER BY orderdata,PR_SEX";
                    }
                    else
                    {
                        query = "SELECT PR_SEX,MONTH(DATETIME_NEW) as MONTH,RIGHT(CONVERT(VARCHAR,DATETIME_NEW,6),6) as YEAR,COUNT(a.refno)COUNT, LEFT(CONVERT(VARCHAR,DATETIME_NEW,111),7) orderdata FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno   " + condquery + datequery + " GROUP BY PR_SEX,LEFT(CONVERT(VARCHAR,DATETIME_NEW,111),7),RIGHT(CONVERT(VARCHAR,DATETIME_NEW,6),6),MONTH(DATETIME_NEW)  ORDER BY orderdata,PR_SEX";
                    }
                    break;
                case "I":
                    if (RequestType.Equals("Claims"))
                    {
                        query = "SELECT PR_SEX,PR_SEX,MONTH(CLAIMSUBTIME) AS MONTH,RIGHT(CONVERT(VARCHAR,CLAIMSUBTIME,6),6) AS YEAR,COUNT(a.refno)COUNT, LEFT(CONVERT(VARCHAR,CLAIMSUBTIME,111),7) orderdata FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno   and CLAIMSTATUS<>'UNSUBMITTED'  and PR_INSCOMP =? " + condquery + datequery + " GROUP BY PR_SEX,LEFT(CONVERT(VARCHAR,CLAIMSUBTIME,111),7),RIGHT(CONVERT(VARCHAR,CLAIMSUBTIME,6),6),MONTH(CLAIMSUBTIME)  ORDER BY orderdata,PR_SEX";
                    }
                    else
                    {
                        query = "SELECT PR_SEX,MONTH(DATETIME_NEW) as MONTH,RIGHT(CONVERT(VARCHAR,DATETIME_NEW,6),6) as YEAR,COUNT(a.refno)COUNT, LEFT(CONVERT(VARCHAR,DATETIME_NEW,111),7) orderdata FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno  and PR_INSCOMP =? " + condquery + datequery + " GROUP BY PR_SEX,LEFT(CONVERT(VARCHAR,DATETIME_NEW,111),7),RIGHT(CONVERT(VARCHAR,DATETIME_NEW,6),6),MONTH(DATETIME_NEW)  ORDER BY orderdata,PR_SEX";
                    }
                    break;

            }

            

            dt1 = new DataTable();
            cmd = new OleDbCommand(query, conn);
            da = new OleDbDataAdapter(cmd);
            switch (entitytype)
            {
                case "H":
                    cmd.Parameters.AddWithValue("ventitycode1", entitycode);

                    break;
                case "T":
                    cmd.Parameters.AddWithValue("ventitycode1", entitycode);

                    break;
                case "I":
                    cmd.Parameters.AddWithValue("ventitycode1", entitycode);
                    break;
            }
            if (hospcode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospcode", hospcode);

            }
            if (TPACode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@tpacode", TPACode);

            }
            if (status.Length > 0)
            {
                cmd.Parameters.AddWithValue("@status", status);

            }
            if ((FromDate.Length == 10) && (ToDate.Length == 10))
            {
                //if (Payer.IsDate(txtFromDate.Value.Trim(), txtToDate.Value.Trim()))
                //{
                cmd.Parameters.AddWithValue("@fromparam", FromDate);
                cmd.Parameters.AddWithValue("@tillparam", ToDate);

                //}
            }
            cmd.CommandTimeout = 300;
            da.Fill(dt1);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (da != null) da.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt1;
    }

    public DataTable CaseVolumeVP(string RequestType, string status, string hospcode, string FromDate, string ToDate, string dateQuery, String getview)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        string query = "";
        DataTable dt1 = null;
        string condition = "";
        try
        {
            if (hospcode.Length > 0)
            {
                condition += " AND hospcode=?";
            }
            
            if (status.Length > 0)
            {
                if (RequestType.Contains("Claims"))
                {
                    condition += " AND CLAIMSTATUS =?";
                }
                else
                {
                    condition += " AND preauthstatus =?";
                }
            }
            if (RequestType.Equals("Claims"))
            {
                query = "SELECT 'Processed' status,claimapprover approvedby,COUNT(refno) COUNT FROM " + getview + " WHERE claimrespstatus IS NOT NULL and CLAIMSTATUS<>'UNSUBMITTED' " + condition + " " + dateQuery + " GROUP BY claimapprover UNION SELECT 'Validated' status,vid,COUNT(a.refno)COUNT FROM " + getview + " a,CGHS_CLAIM_VALID b WHERE a.REFNO=b.REFNO AND  a.CLAIM_HIST_TABLE_SZ=b.HID AND VREMARKS IS NOT NULL  AND CLAIMSTATUS<>'UNSUBMITTED' " + condition + " " + dateQuery + " GROUP BY vid";
            }
            else
            {
                query = "SELECT 'Processed' status,approvedby,COUNT(refno) COUNT FROM " + getview + " WHERE tparesponse IS NOT NULL " + condition + " " + dateQuery + " GROUP BY approvedby UNION SELECT 'Validated' status,vid,COUNT(a.refno)COUNT FROM " + getview +" a ,CGHS_PREAUTH_VALID b WHERE a.REFNO=b.REFNO AND  a.HIST_TABLE_SIZE=b.HID  AND VREMARKS IS NOT NULL " + condition + " " + dateQuery + " GROUP BY vid";
            }
            dt1 = new DataTable();
            cmd = new OleDbCommand(query, conn);
            da = new OleDbDataAdapter(cmd);

            if (hospcode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospcode", hospcode);
            }
            if (status.Length > 0)
            {
                cmd.Parameters.AddWithValue("@status", status);
            }
            if ((FromDate.Length == 10) && (ToDate.Length == 10))
            {
                
                    cmd.Parameters.AddWithValue("@fromparam",FromDate);
                    cmd.Parameters.AddWithValue("@tillparam", ToDate);
                
            }
            
            cmd.CommandTimeout = 300;
            da.Fill(dt1);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (da != null) da.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt1;
    }
    
    #region PPNPIECHARTZOOMIN MIS
    public DataTable GenerateGraph(string entitytype, string entitycode, string tpacode, string clicktype, string clickvalue, string RequestType, string status, string hospcode, string fromdate, string todate, string datequery)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        string sql = "";
        DataTable dt = null;
        string condition = ""; 
        string condition1 = "";
        try
        {
            if (clicktype.Equals("TPA"))
            {
                condition += " and tpacode=? ";
            }
            if (clicktype.Equals("HOSPNAME"))
            {
                condition += " and hospcode=? ";
            }
            if (clicktype.Equals("STATUS"))
            {
                if (RequestType.Equals("Claims"))
                {
                    condition += " and CLAIMSTATUS=? ";
                }
                else
                {
                    condition += " and preauthstatus=? ";
                }
            }
            if (clicktype.Equals("MONTH"))
            {
                if (RequestType.Equals("Claims"))
                {
                    condition += " and DATENAME(M,claimsubtime))=? ";
                }
                else
                {
                    condition += " and DATENAME(M,DATETIME_NEW) =? ";
                }
            }
            switch (entitytype)
            {
                case "H":
                    condition1 += " AND hospcode=? ";
                    break;
                case "T":
                    condition1 += " AND tpacode=? ";
                    break;
                case "I":
                    condition1 += " AND PR_INSCOMP=? ";
                    break;
            }
            if (hospcode.Length > 3)
            {
                condition1 += " AND hospcode=? ";
            }
            if (tpacode.Length > 3)
            {
                if (entitytype.Contains("T"))
                {
                    condition1 += " AND PR_INSCOMP =? ";
                }
                else
                {
                    condition1 += " AND tpacode=? ";
                }
            }
            if (status != "All status")
            {
                if (RequestType == "Claims")
                {
                    condition1 += " AND CLAIMSTATUS =? ";
                }
                else
                {
                    condition1 += " AND preauthstatus =? ";
                }
            }

            if (RequestType.Equals("Claims"))
            {
                sql = "SELECT * FROM ( SELECT 'BillAmount' AMOUNTSTATUS,MONTH(CLAIMSUBTIME) AS MONTH,RIGHT(CONVERT(VARCHAR,CLAIMSUBTIME,6),6) AS monthname,SUM(CAST(treatmentcost as float)) COUNT, LEFT(CONVERT(VARCHAR,CLAIMSUBTIME,111),7) orderdata FROM PATIENTINFODETAILS a,TPADETAILS b,HOSPDETAILS c WHERE a.refno=b.refno AND a.refno=c.refno   AND claimstatus<>'UNSUBMITTED' AND pr_tpa NOT IN ('Select TPA')  " + condition + " " + condition1 + " " + datequery + " GROUP BY LEFT(CONVERT(VARCHAR,CLAIMSUBTIME,111),7),RIGHT(CONVERT(VARCHAR,CLAIMSUBTIME,6),6),MONTH(CLAIMSUBTIME) " +
                      "UNION SELECT 'ApprovedAmount' AMOUNTSTATUS,MONTH(CLAIMSUBTIME) AS MONTH,RIGHT(CONVERT(VARCHAR,CLAIMSUBTIME,6),6) AS monthname,SUM(CLAIMAPPAMOUNT) COUNT, LEFT(CONVERT(VARCHAR,CLAIMSUBTIME,111),7) orderdata FROM PATIENTINFODETAILS a,TPADETAILS b,HOSPDETAILS c WHERE a.refno=b.refno AND a.refno=c.refno   AND claimstatus<>'UNSUBMITTED' AND pr_tpa NOT IN ('Select TPA') " + condition + " " + condition1 + " " + datequery + " GROUP BY LEFT(CONVERT(VARCHAR,CLAIMSUBTIME,111),7),RIGHT(CONVERT(VARCHAR,CLAIMSUBTIME,6),6),MONTH(CLAIMSUBTIME)  )r WHERE COUNT IS  NOT NULL AND COUNT>0 ORDER BY orderdata ";
            }
            else
            {
                sql = "SELECT * FROM ( SELECT 'BillAmount' AMOUNTSTATUS,MONTH(DATETIME_NEW) AS MONTH,RIGHT(CONVERT(VARCHAR,DATETIME_NEW,6),6) AS monthname,SUM(CAST(treatmentcost as Float)) COUNT, LEFT(CONVERT(VARCHAR,DATETIME_NEW,111),7)orderdata FROM PATIENTINFODETAILS a,TPADETAILS b,HOSPDETAILS c WHERE a.refno=b.refno AND a.refno=c.refno AND pr_tpa NOT IN ('Select TPA') " + condition + " " + condition1 + " " + datequery + " GROUP BY LEFT(CONVERT(VARCHAR,DATETIME_NEW,111),7),RIGHT(CONVERT(VARCHAR,DATETIME_NEW,6),6),MONTH(DATETIME_NEW) " +
                      "UNION SELECT 'ApprovedAmount' AMOUNTSTATUS,MONTH(DATETIME_NEW) AS MONTH,RIGHT(CONVERT(VARCHAR,DATETIME_NEW,6),6) AS monthname,SUM(TOTALAPPAMOUNT) COUNT, LEFT(CONVERT(VARCHAR,DATETIME_NEW,111),7) orderdata FROM PATIENTINFODETAILS a,TPADETAILS b,HOSPDETAILS c WHERE a.refno=b.refno AND a.refno=c.refno AND pr_tpa NOT IN ('Select TPA') " + condition + " " + condition1 + " " + datequery + " GROUP BY LEFT(CONVERT(VARCHAR,DATETIME_NEW,111),7),RIGHT(CONVERT(VARCHAR,DATETIME_NEW,6),6),MONTH(DATETIME_NEW)  )r WHERE COUNT IS  NOT NULL AND COUNT>0 ORDER BY orderdata";
            }
            cmd = new OleDbCommand(sql, conn);

            for (int i = 0; i < 2; i++)
            {
               // cmd.Parameters.AddWithValue("@vclickvalue", clickvalue);
                
                if (clicktype.Equals("HOSPNAME"))
                {
                    cmd.Parameters.AddWithValue("@vhospcode", clickvalue);
                   
                }
                if (clicktype.Equals("TPA"))
                {
                    cmd.Parameters.AddWithValue("@vtpacode", clickvalue);
                    
                }
                if (clicktype.Equals("STATUS"))
                {
                    cmd.Parameters.AddWithValue("@vstatus", clickvalue);
                   
                }
                if (clicktype.Equals("MONTH"))
                {
                    cmd.Parameters.AddWithValue("@DATETIMENEW",clickvalue);
                }
                switch (entitytype)
                {
                    case "H":
                        cmd.Parameters.AddWithValue("@ventitycode", entitycode);

                        break;
                    case "T":
                        cmd.Parameters.AddWithValue("@ventitycode", entitycode);

                        break;
                    case "I":
                        cmd.Parameters.AddWithValue("@ventitycode", entitycode);

                        break;
                }
                if (hospcode.Length > 3)
                {
                   
                    cmd.Parameters.AddWithValue("@vhospcode1", hospcode);
                }
                if (tpacode.Length > 3)
                {
                    
                    cmd.Parameters.AddWithValue("@vtpacode1", tpacode);
                }
                if (status != "All status")
                {
                    cmd.Parameters.AddWithValue("@vstatus1", status);
                }
                if ((fromdate.Length == 10) && (todate.Length == 10))
                {
                    cmd.Parameters.AddWithValue("@vfromparam", fromdate.Trim());
                    cmd.Parameters.AddWithValue("@vtillparam", todate.Trim());
                }
            }
            da = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            da.Fill(dt);

        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
                cmd.Dispose();
            if (da != null)
                da.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;

    }
    #endregion

    #region MISBarHistogram
    public DataTable GenerateGraphBarHist(string entitycode, string entitytype, string requesttype, string tpacode, string status, string hospcode, string fromdate, string todate)
    {

        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        string sql = "";
        DataTable dt = null;
        string condition = ""; 
        try
        {
            if (hospcode.Length > 3)
            {
                condition += " AND hospcode=? ";
            }
            if (tpacode.Length > 3)
            {
                if (entitytype.Contains("T"))
                {
                    condition += " AND PR_INSCOMP =? ";
                }
                else
                {
                    condition += " AND tpacode=? ";
                }
            }
            if (status != "All status")
            {
                if (requesttype == "Claims")
                {
                    condition += " AND CLAIMSTATUS =? ";
                }
                else
                {
                    condition += " AND preauthstatus =? ";
                }
            }

            switch (entitytype)
            {
                case "HS":
                    # region HS
                    if (requesttype == "Claims")
                    {
                        if (hospcode.Length > 3)
                        {
                            if ((tpacode.Length > 3) && (status != "All status"))
                            {
                                sql = "SELECT MAX(CONVERT(varchar,claimsubtime,103)) as DAY,MAX(DATENAME(M,claimsubtime)) monthname,COUNT(a.refno)COUNT  FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno and CLAIMSTATUS<>'UNSUBMITTED'  " + condition + " AND claimsubtime BETWEEN CONVERT(DATETIME,?,103) AND CONVERT(DATETIME,?,103)+1 GROUP BY CONVERT(VARCHAR,claimsubtime,103) ORDER BY DAY";
                               
                            }
                            else if (tpacode.Length > 3)
                            {
                                sql = "SELECT MONTH(claimsubtime) as MON,MAX(DATENAME(M,claimsubtime)) monthname,CLAIMSTATUS,COUNT(a.refno)COUNT FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno and CLAIMSTATUS<>'UNSUBMITTED' " + condition + " AND claimsubtime BETWEEN CONVERT(DATETIME,?,103) AND CONVERT(DATETIME,?,103)+1  GROUP BY MONTH(claimsubtime),CLAIMSTATUS order by COUNT desc";
                                
                            }
                            else
                            {
                                sql = "SELECT MAX(MONTH(claimsubtime)) as MON,MAX(DATENAME(M,claimsubtime)) monthname,MAX(pr_tpa) tpaname,tpacode,COUNT(a.refno)COUNT FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno and CLAIMSTATUS<>'UNSUBMITTED' " + condition + "  AND claimsubtime BETWEEN CONVERT(DATETIME,?,103)  AND CONVERT(DATETIME,?,103) +1 GROUP BY tpacode order by COUNT desc";
                               
                            }
                        }
                        else
                        {
                            sql = "SELECT MAX(MONTH(claimsubtime)) as MON,MAX(DATENAME(M,claimsubtime)) monthname,MAX(hospname) hospname,hospcode,COUNT(a.refno)COUNT FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno and CLAIMSTATUS<>'UNSUBMITTED' " + condition + " AND claimsubtime BETWEEN CONVERT(DATETIME,?,103) AND CONVERT(DATETIME,?,103)+1 GROUP BY hospcode order by COUNT desc";
                            
                        }
                    }
                    else
                    {
                        if (hospcode.Length > 3)
                        {
                            if ((tpacode.Length > 3) && (status != "All status"))
                            {
                                sql = "SELECT MAX(CONVERT(VARCHAR,DATETIME_NEW,103)) as DAY,MAX(DATENAME(M,DATETIME_NEW)) monthname,COUNT(a.refno)COUNT  FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno " + condition + "  AND DATETIME_NEW BETWEEN CONVERT(DATETIME,?,103) AND CONVERT(DATETIME,?,103)+1 GROUP BY CONVERT(VARCHAR,DATETIME_NEW,103) ORDER BY DAY";
                               
                            }
                            else if (tpacode.Length > 3)
                            {
                                sql = "SELECT MONTH(DATETIME_NEW) as MON,MAX(DATENAME(M,DATETIME_NEW)) monthname,preauthstatus,COUNT(a.refno)COUNT FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno  " + condition + "  AND DATETIME_NEW BETWEEN CONVERT(DATETIME,?,103) AND CONVERT(DATETIME,?,103)+1 GROUP BY MONTH(DATETIME_NEW),preauthstatus order by COUNT desc";
                               
                            }
                            else
                            {
                                sql = "SELECT MAX(MONTH(DATETIME_NEW)) as MON,MAX(DATENAME(M,DATETIME_NEW)) monthname,MAX(pr_tpa) tpaname,tpacode,COUNT(a.refno)COUNT FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno " + condition + "  AND DATETIME_NEW BETWEEN CONVERT(DATETIME,?,103) AND CONVERT(DATETIME,?,103)+1 GROUP BY tpacode order by COUNT desc";
                               
                            }
                        }
                        else
                        {
                            sql = "SELECT max(MONTH(DATETIME_NEW)) as MON,MAX(DATENAME(M,DATETIME_NEW)) monthname,MAX(hospname) hospname,hospcode,COUNT(a.refno)COUNT FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno " + condition + "  AND DATETIME_NEW BETWEEN CONVERT(DATETIME,?,103) AND CONVERT(DATETIME,?,103)+1 GROUP BY hospcode order by COUNT desc";
                            
                        }
                    }
                    # endregion
                    break;
                case "I":
                    # region I
                    if (requesttype == "Claims")
                    {
                        if (hospcode.Length > 3)
                        {
                            if ((tpacode.Length > 3) && (status != "All status"))
                            {
                                sql = "SELECT MAX(CONVERT(varchar,claimsubtime,103)) as DAY,MAX(DATENANE(claimsubtime,'MON')) monthname,COUNT(a.refno)COUNT  FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno and CLAIMSTATUS<>'UNSUBMITTED' and PR_INSCOMP =? " + condition + " AND claimsubtime BETWEEN CONVERT(DATETIME,?,103) AND CONVERT(DATETIME,?,103)+1 GROUP BY CONVERT(VARCHAR,claimsubtime,103) ORDER BY DAY";
                                
                            }
                            else if (tpacode.Length > 3)
                            {
                                sql = "SELECT MONTH(claimsubtime) as MON,MAX(DATENAME(M,claimsubtime)) monthname,CLAIMSTATUS,COUNT(a.refno)COUNT FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno and CLAIMSTATUS<>'UNSUBMITTED' and PR_INSCOMP =? " + condition + " AND claimsubtime BETWEEN CONVERT(DATETIME,?,103) AND CONVERT(DATETIME,?,103)+1  GROUP BY MONTH(claimsubtime),CLAIMSTATUS order by COUNT desc";
                                
                            }
                            else
                            {
                                sql = "SELECT MAX(MONTH(claimsubtime)) as MON,MAX(DATENAME(M,claimsubtime)) monthname,MAX(pr_tpa) tpaname,tpacode,COUNT(a.refno)COUNT FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno and CLAIMSTATUS<>'UNSUBMITTED' and PR_INSCOMP =? " + condition + "  AND claimsubtime BETWEEN CONVERT(DATETIME,?,103) AND CONVERT(DATETIME,?,103)+1 GROUP BY tpacode order by COUNT desc";
                                
                            }
                        }
                        else
                        {
                            sql = "SELECT MAX(MONTH(claimsubtime)) as MON,MAX(DATENAME(M,claimsubtime)) monthname,MAX(hospname) hospname,hospcode,COUNT(a.refno)COUNT FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno and CLAIMSTATUS<>'UNSUBMITTED' and PR_INSCOMP =? " + condition + " AND claimsubtime BETWEEN CONVERT(DATETIME,?,103) AND CONVERT(DATETIME,?,103)+1 GROUP BY hospcode order by COUNT desc";
                            
                        }
                    }
                    else
                    {
                        if (hospcode.Length > 3)
                        {
                            if ((tpacode.Length > 3) && (status != "All status"))
                            {
                                sql = "SELECT MAX(CONVERT(VARCHAR,DATETIME_NEW,103)) as DAY,MAX(DATENAME(M,DATETIME_NEW)) monthname,COUNT(a.refno)COUNT  FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno and PR_INSCOMP =? " + condition + "  AND DATETIME_NEW BETWEEN CONVERT(DATETIME,?,103) AND CONVERT(DATETIME,?,103)+1 GROUP BY CONVERT(VARCHAR,DATETIME_NEW,103) ORDER BY DAY";
                                
                            }
                            else if (tpacode.Length > 3)
                            {
                                sql = "SELECT MONTH(DATETIME_NEW) as MON,MAX(DATENAME(M,DATETIME_NEW)) monthname,preauthstatus, COUNT(a.refno)COUNT FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno  and PR_INSCOMP =? " + condition + "  AND DATETIME_NEW BETWEEN CONVERT(DATETIME,?,103) AND CONVERT(DATETIME,?,103)+1 GROUP BY MONTH(DATETIME_NEW),preauthstatus order by COUNT desc";
                                
                            }
                            else
                            {
                                sql = "SELECT MAX(MONTH(DATETIME_NEW)) as MON,MAX(DATENAME(M,DATETIME_NEW)) monthname,MAX(pr_tpa) tpaname,tpacode,COUNT(a.refno)COUNT FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno and PR_INSCOMP =? " + condition + "  AND DATETIME_NEW BETWEEN CONVERT(DATETIME,?,103) AND CONVERT(DATETIME,?,103)+1 GROUP BY tpacode order by COUNT desc";
                                
                            }
                        }
                        else
                        {
                            sql = "SELECT max(MONTH(DATETIME_NEW)) as MON,MAX(DATENAME(M,DATETIME_NEW)) monthname,MAX(hospname) hospname,hospcode,COUNT(a.refno)COUNT FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno and PR_INSCOMP =? " + condition + "  AND DATETIME_NEW BETWEEN CONVERT(DATETIME,?,103) AND CONVERT(DATETIME,?,103)+1 GROUP BY hospcode order by COUNT desc";
                            
                        }
                    }
                    # endregion
                    break;
                case "T":
                    # region T
                    if (requesttype == "Claims")
                    {
                        if ((hospcode.Trim().Length > 3) && (status != "All status"))
                        {
                            sql = "SELECT MAX(CONVERT(VARCHAR,claimsubtime,103))DAY,MAX(DATENAME(M,claimsubtime)) monthname,COUNT(a.refno)COUNT  FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno  and tpacode=? and CLAIMSTATUS<>'UNSUBMITTED' " + condition + " AND claimsubtime BETWEEN CONVERT(DATETIME,?,103) AND CONVERT(DATETIME,?,103)+1 GROUP BY CONVERT(VARCHAR,claimsubtime,103) ORDER BY DAY";
                            
                        }
                        else if (hospcode.Trim().Length > 3)
                        {
                            sql = "SELECT MAX(CONVERT(VARCHAR,claimsubtime,103))DAY,MAX(DATENAME(M,claimsubtime)) monthname,COUNT(a.refno)COUNT  FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno  and tpacode=? and CLAIMSTATUS<>'UNSUBMITTED' " + condition + " AND claimsubtime BETWEEN CONVERT(DATETIME,?,103) AND CONVERT(DATETIME,?,103)+1 GROUP BY CONVERT(VARCHAR,claimsubtime,103) ORDER BY DAY";
                            
                        }
                        else if (status != "All status")
                        {
                            sql = "SELECT MAX(MONTH(claimsubtime))MONTH,MAX(DATENAME(M,claimsubtime)) monthname,MAX(hospname) hospname,hospcode,COUNT(a.refno)COUNT FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno  and tpacode=? and CLAIMSTATUS<>'UNSUBMITTED' " + condition + " AND claimsubtime BETWEEN CONVERT(DATETIME,?,103) AND CONVERT(DATETIME,?,103)+1 GROUP BY hospcode order by COUNT desc";
                            
                        }
                        else
                        {
                            sql = "SELECT MAX(MONTH(claimsubtime))MONTH,MAX(DATENAME(M,claimsubtime)) monthname,MAX(hospname) hospname,hospcode,COUNT(a.refno)COUNT FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno  and tpacode=? and CLAIMSTATUS<>'UNSUBMITTED' " + condition + " AND claimsubtime BETWEEN CONVERT(DATETIME,?,103) AND CONVERT(DATETIME,?,103)+1 GROUP BY hospcode order by COUNT desc";
                            
                        }
                    }
                    else
                    {
                        if ((hospcode.Trim().Length > 3) && (status != "All status"))
                        {
                            sql = "SELECT MAX(CONVERT(VARCHAR,DATETIME_NEW,103))DAY,MAX(DATENAME(M,DATETIME_NEW)) monthname,COUNT(a.refno)COUNT  FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno  and tpacode=? " + condition + "  AND DATETIME_NEW BETWEEN CONVERT(DATETIME,?,103) AND CONVERT(DATETIME,?,103)+1 GROUP BY CONVERT(VARCHAR,DATETIME_NEW,103) ORDER BY DAY";
                            
                        }
                        else if (hospcode.Trim().Length > 3)
                        {
                            sql = "SELECT MAX(CONVERT(VARCHAR,DATETIME_NEW,103))DAY,MAX(DATENAME(M,DATETIME_NEW)) monthname,COUNT(a.refno)COUNT  FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno  and tpacode=? " + condition + "   AND datetime1 BETWEEN CONVERT(DATETIME,?,103) AND CONVERT(DATETIME,?,103)+1 GROUP BY CONVERT(VARCHAR,DATETIME_NEW,103) ORDER BY DAY";
                            
                        }
                        else if (status != "All status")
                        {
                            sql = "SELECT max(MONTH(DATETIME_NEW))MONTH,MAX(DATENAME(M,DATETIME_NEW)) monthname,MAX(hospname) hospname,hospcode,COUNT(a.refno)COUNT FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno  and tpacode=? " + condition + " AND datetime1 BETWEEN CONVERT(DATETIME,?,103) AND CONVERT(DATETIME,?,103)+1 GROUP BY hospcode order by COUNT desc";
                            
                        }
                        else
                        {
                            sql = "SELECT MAX(MONTH(DATETIME_NEW))MONTH,DATENAME(M,DATETIME_NEW) monthname,MAX(hospname) hospname,hospcode,COUNT(a.refno)COUNT FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno  and tpacode=? " + condition + " AND datetime1 BETWEEN CONVERT(DATETIME,?,103) AND CONVERT(DATETIME,?,103)+1 GROUP BY hospcode,DATENAME(M,DATETIME_NEW) order by COUNT desc";
                            
                        }
                    }
                    # endregion
                    break;
                case "H":
                    # region H
                    if (requesttype == "Claims")
                    {
                        if ((tpacode.Length > 3) && (status != "All status"))
                        {
                            sql = "SELECT MAX(CONVERT(VARCHAR,claimsubtime,103))DAY,MAX(DATENAME(M,claimsubtime)) monthname,COUNT(a.refno)COUNT  FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno  and hospcode=?and CLAIMSTATUS<>'UNSUBMITTED' " + condition + " AND claimsubtime BETWEEN CONVERT(DATETIME,?,103) AND CONVERT(DATETIME,?,103)+1 GROUP BY CONVERT(VARCHAR,claimsubtime,103) ORDER BY DAY";
                           
                        }
                        else if (tpacode.Length > 3)
                        {
                            sql = "SELECT MAX(CONVERT(VARCHAR,claimsubtime,103))DAY,MAX(DATENAME(M,claimsubtime)) monthname,COUNT(a.refno)COUNT  FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno  and hospcode=? and CLAIMSTATUS<>'UNSUBMITTED' " + condition + " AND claimsubtime BETWEEN CONVERT(DATETIME,?,103) AND CONVERT(DATETIME,?,103)+1 GROUP BY CONVERT(VARCHAR,claimsubtime,103) ORDER BY DAY";
                           
                        }
                        else if (status != "All status")
                        {
                            sql = "SELECT MAX(MONTH(claimsubtime))MONTH,MAX(DATENAME(M,claimsubtime)) monthname,MAX(pr_tpa) tpaname,tpacode tpacode,COUNT(a.refno)COUNT FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno  and hospcode=? and CLAIMSTATUS<>'UNSUBMITTED' " + condition + " AND claimsubtime BETWEEN CONVERT(DATETIME,?,103) AND CONVERT(DATETIME,?,103)+1 GROUP BY tpacode order by COUNT desc";
                            
                        }
                        else
                        {
                            sql = "SELECT MAX(MONTH(claimsubtime))MONTH,MAX(DATENAME(M,claimsubtime)) monthname,MAX(pr_tpa)tpaname,tpacode tpacode,COUNT(a.refno)COUNT FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno  and hospcode=? and CLAIMSTATUS<>'UNSUBMITTED' " + condition + " AND claimsubtime BETWEEN CONVERT(DATETIME,?,103) AND CONVERT(DATETIME,?,103)+1 GROUP BY tpacode order by COUNT desc";
                            
                        }
                    }
                    else
                    {
                        if ((tpacode.Length > 3) && (status != "All status"))
                        {
                            sql = "SELECT MAX(CONVERT(VARCHAR,claimsubtime,103))DAY,MAX(DATENAME(M,DATETIME_NEW)) monthname,COUNT(a.refno)COUNT  FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno  and hospcode=? " + condition + " AND  datetime BETWEEN CONVERT(DATETIME,?,103) AND CONVERT(DATETIME,?,103)+1 GROUP BY CONVERT(VARCHAR,DATETIME_NEW,103) ORDER BY DAY";
                            
                        }
                        else if (tpacode.Length > 3)
                        {
                            sql = "SELECT MAX(CONVERT(VARCHAR,claimsubtime,103))DAY,MAX(DATENAME(M,DATETIME_NEW)) monthname,COUNT(a.refno)COUNT  FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno  and hospcode=? " + condition + "   AND datetime BETWEEN CONVERT(DATETIME,?,103) AND CONVERT(DATETIME,?,103)+1 GROUP BY CONVERT(VARCHAR,DATETIME_NEW,103) ORDER BY DAY";
                            
                        }
                        else if (status != "All status")
                        {
                            sql = "SELECT max(MONTH(DATETIME_NEW))MONTH,MAX(DATENAME(M,DATETIME_NEW)) monthname,MAX(pr_tpa)tpaname,tpacode tpacode,COUNT(a.refno)COUNT FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno  and hospcode=? " + condition + " AND datetime BETWEEN CONVERT(DATETIME,?,103) AND CONVERT(DATETIME,?,103)+1 GROUP BY tpacode order by COUNT desc";
                            
                        }
                        else
                        {
                            sql = "SELECT MAX(MONTH(DATETIME_NEW))MONTH,DATENAME(MONTH,DATETIME_NEW) monthname,MAX(pr_tpa)tpaname,tpacode tpacode,COUNT(a.refno)COUNT FROM patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno  and hospcode=? " + condition + " AND datetime BETWEEN CONVERT(DATETIME,?,103) AND CONVERT(DATETIME,?,103)+1 GROUP BY tpacode,DATENAME(M,DATETIME_NEW) order by COUNT desc";
                            
                        }
                    }
                    # endregion
                    break;
            }

            cmd = new OleDbCommand(sql, conn);
            da = new OleDbDataAdapter(cmd);
            switch (entitytype)
            {
                case "H":
                    cmd.Parameters.AddWithValue("ventitycode", entitycode);
                    break;
                case "T":
                    cmd.Parameters.AddWithValue("ventitycode", entitycode);
                    break;
                case "I":
                    cmd.Parameters.AddWithValue("ventitycode", entitycode);
                    break;
            }
            if (hospcode.Length > 3)
            {
                cmd.Parameters.AddWithValue("@hospcode", hospcode);
            }
            if (tpacode.Length > 3)
            {
                cmd.Parameters.AddWithValue("@tpacode", tpacode);
            }
            if (status != "All status")
            {
                cmd.Parameters.AddWithValue("@status", status);
            }
            cmd.Parameters.AddWithValue("@todate", todate);
            cmd.Parameters.AddWithValue("@fromdate", fromdate);
            dt = new DataTable();
            da.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
                cmd.Dispose();
            if (da != null)
                da.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }

        }
        return dt;

    }

    #endregion

    #region Zonewisegraph
    public DataTable GenerateGraphZonewise(string entitycode, string BranchCode, string PolicyType, string Membertype, string Corporate, string MemberStatus, string fromdate, string todate, string clickvalue, string viewname)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        string sql = "";
        DataTable dt = null;
        string condition = "";
        string dateQuery = "";

        try
        {
            if (BranchCode != "Select Branch")
            {
                condition += " AND branchcode=?";

            }
            if (PolicyType != "")
            {
                condition += " AND POLICYTYPE=?";

            }
            if (Membertype != "Select Member type")
            {
                condition += " AND MEMBTYPE=?";

            }
            if (Corporate != "0")
            {
                condition += " AND corporate=?";

            }
            if (MemberStatus != "Select Member Status")
            {
                condition += " AND STATUS=?";

            }
            if (todate.Length == 10 && fromdate.Length == 10)
            {
                dateQuery = " and APPDATE between CONVERT(DATETIME,?,103) and CONVERT(DATETIME,?,103)";
            }
            else
            {
                dateQuery = " and APPDATE >= GETDATE()-15 ";
            }
            sql = "SELECT ab.*,bc.claimamount FROM (SELECT a.MEMBERID,b.MEMBTYPE,b.POLICYPREMIUM,entitycode FROM PAYER_MEMBDEMOGRAPHIC a,PAYER_MEMBPOLICY b WHERE a.MEMBERID=b.MEMBERID AND BRANCHZONE=? and a.ENTITYCODE=? " + condition + dateQuery + " )ab LEFT OUTER JOIN (SELECT PR_TPAID,SUM(claimamount)claimamount,MAX(tpacode) tpacode FROM( SELECT MAX(pr_tpacode) tpacode ,PR_TPAID,SUM(totalappamount) claimamount FROM CLAIM_REIMBURSE where pr_tpacode=? GROUP BY PR_TPAID UNION SELECT MAX(tpacode) tpacode,PR_TPAID,SUM(claimappamount) claimamount FROM " + viewname + " GROUP BY PR_TPAID )r1 GROUP BY PR_TPAID) bc ON(ab.entitycode=bc.tpacode AND ab.MEMBERID=bc.PR_TPAID)";

            cmd = new OleDbCommand(sql, conn);
            da = new OleDbDataAdapter(cmd);
            cmd.Parameters.AddWithValue("@clickvalue", clickvalue);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            if (BranchCode != "Select Branch")
            {
                cmd.Parameters.AddWithValue("@BRANCHNAME", BranchCode);
            }
            if (PolicyType != "")
            {
                cmd.Parameters.AddWithValue("@POLICYTYPE", PolicyType);
            }
            if (Membertype != "Select Member type")
            {
                cmd.Parameters.AddWithValue("@MEMBTYPE", Membertype);
            }
            if (Corporate != "0")
            {
                cmd.Parameters.AddWithValue("@corporate", Corporate);
            }
            if (MemberStatus != "Select Member Status")
            {
                cmd.Parameters.AddWithValue("@STATUS", MemberStatus);
            }
            if (todate.Length == 10 && fromdate.Length == 10)
            {
                cmd.Parameters.AddWithValue("@fromdate", fromdate);
                cmd.Parameters.AddWithValue("@todate", todate);
            }
            cmd.Parameters.AddWithValue("@entitycode1", entitycode);
            dt = new DataTable();
            da.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
                cmd.Dispose();
            if (da != null)
                da.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }

        }
        return dt;

    }  
    
    #endregion

    #region Corporategraph
    public DataTable GenerateCorporategraph(string entitycode,string PayerZone, string BranchCode, string PolicyType, string Membertype, string Corporate, string MemberStatus, string fromdate, string todate, string clickvalue, string viewname)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        string sql = "";
        DataTable dt = null;
        string condition = "";
        string dateQuery = "";

        try
        {
            if (PayerZone != "Select Branch Zone")
            {
                condition += " AND BRANCHZONE=?";

            }
            if (PolicyType != "0")
            {
                condition += " AND POLICYTYPE=?";

            }
            if (Membertype != "Select Member type")
            {
                condition += " AND MEMBTYPE=?";

            }
            if (BranchCode != "0")
            {
                condition += " AND branchcode=?";

            }
            if (MemberStatus != "Select Member Status")
            {
                condition += " AND STATUS=?";

            }
            if (todate.Length == 10 && fromdate.Length == 10)
            {
                dateQuery = @" and APPDATE between CONVERT(DATETIME,?,103) and CONVERT(DATETIME,?,103)";
            }
            else
            {
                dateQuery = @" and APPDATE >= GETDATE()-15 ";
            }
            sql = "SELECT ab.*,bc.claimamount FROM (SELECT a.MEMBERID,a.BRANCHZONE,a.BRANCHNAME,a.branchcode,a.AGENTNAME,MEMBTYPE,b.POLICYPREMIUM,entitycode FROM PAYER_MEMBDEMOGRAPHIC a,PAYER_MEMBPOLICY b WHERE a.MEMBERID=b.MEMBERID AND membtype='Corporate' AND corporate=? and a.ENTITYCODE=? " + condition + dateQuery + " )ab LEFT OUTER JOIN(SELECT PR_TPAID,SUM(claimamount)claimamount,MAX(tpacode) tpacode FROM( SELECT MAX(pr_tpacode) tpacode ,PR_TPAID,SUM(totalappamount) claimamount FROM CLAIM_REIMBURSE where pr_tpacode=? GROUP BY PR_TPAID UNION SELECT MAX(tpacode) tpacode,PR_TPAID,SUM(claimappamount) claimamount FROM " + viewname + " GROUP BY PR_TPAID)r1 GROUP BY PR_TPAID) bc ON(ab.entitycode=bc.tpacode AND ab.MEMBERID=bc.PR_TPAID)";
            cmd = new OleDbCommand(sql, conn);
            da = new OleDbDataAdapter(cmd);
            cmd.Parameters.AddWithValue("@clickvalue", clickvalue);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            if (PayerZone != "Select Branch Zone")
            {
                cmd.Parameters.AddWithValue("@BRANCHZONE", PayerZone);
            }
            if (PolicyType != "0")
            {
                cmd.Parameters.AddWithValue("@POLICYTYPE", PolicyType);
            }
            if (Membertype != "Select Member type")
            {
                cmd.Parameters.AddWithValue("@MEMBTYPE", Membertype);
            }
            if (BranchCode != "0")
            {
                cmd.Parameters.AddWithValue("@BRANCHNAME", BranchCode);
            }
            if (MemberStatus != "Select Member Status")
            {
                cmd.Parameters.AddWithValue("@STATUS", MemberStatus);
            }
            if (todate.Length == 10 && fromdate.Length == 10)
            {
                cmd.Parameters.AddWithValue("@fromdate", fromdate);
                cmd.Parameters.AddWithValue("@todate", todate);
            }
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            dt = new DataTable();
            da.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
                cmd.Dispose();
            if (da != null)
                da.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }

        }
        return dt;
    }

    public string corporatename(string clickvalue)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        string sql = "";
        DataTable dt = null;
        string corporatename = "";

        try
        {
            cmd = new OleDbCommand("select inscompname from MASTERINSURANCECOMPANY where INSCOMPCODE=?", conn);
            da = new OleDbDataAdapter(cmd);
            cmd.Parameters.AddWithValue("@vcorpid", clickvalue);
            dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            corporatename = dt.Rows[0].ItemArray.GetValue(0).ToString();
        }

        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
                cmd.Dispose();
            if (da != null)
                da.Dispose();
            if (dt != null)
                dt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }

        }
        return corporatename;
    }
    #endregion

    #region PolicyTypeGraph
    public DataTable GeneratePolicyTypeGraph(string entitycode, string PayerZone, string BranchCode, string PolicyType, string Membertype, string Corporate, string MemberStatus, string fromdate, string todate, string clickvalue)
    {
        OleDbCommand cmd = null;
        OleDbCommand cmd1 = null;
        OleDbDataAdapter da = null;
        string sql = "";
        DataTable dt = null;
        string condition = "";
        string dateQuery = "";

        try
        {
           
            if (PayerZone != "Select Branch Zone")
            {
                condition += " AND BRANCHZONE=?";
               
            }
            if (BranchCode != "Select Branch")
            {
                condition += " AND Branchcode=?";
               
            }
            if (Membertype != "Select Member type")
            {
                condition += " AND MEMBTYPE=?";
               
            }
            if (Corporate != "0")
            {
                condition += " AND corporate=?";
                
            }
            if (!MemberStatus.Contains( "Select"))
            {
                condition += " AND STATUS=?";
                
            }
            if (todate.Length == 10 &&  fromdate.Length == 10)
            {
                dateQuery = @" and APPDATE between CONVERT(DATETIME,?,103) and CONVERT(DATETIME,?,103)";
            }
            else
            {
                dateQuery = @" and APPDATE >= GETDATE()-15";
            }
            sql = "SELECT a.MEMBERID,a.MEMBERNAME,b.MEMBTYPE,a.MEMB_MOB,RIGHT(left(convert(varchar,b.APPDATE,13),11),8) MONTHYEAR,b.corporate,a.BRANCHZONE,a.BRANCHNAME,a.branchcode,a.AGENTNAME,b.POLICYTYPE,b.POLICYPREMIUM,a.STATUS FROM PAYER_MEMBDEMOGRAPHIC a,PAYER_MEMBPOLICY b WHERE a.MEMBERID=b.MEMBERID and policytype=? and a.ENTITYCODE=? " + condition + dateQuery;
            cmd = new OleDbCommand(sql, conn);
            da = new OleDbDataAdapter(cmd);
            cmd.Parameters.AddWithValue("@clickvalue", clickvalue);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            if (PayerZone != "Select Branch Zone")
            {
                cmd.Parameters.AddWithValue("@BRANCHZONE", PayerZone);
            }
            if (BranchCode != "Select Branch")
            {
                cmd.Parameters.AddWithValue("@BRANCHNAME", BranchCode);
            }
            if (Membertype != "Select Member type")
            {
                cmd.Parameters.AddWithValue("@MEMBTYPE", Membertype);
            }
            if (Corporate != "0")
            {
                cmd.Parameters.AddWithValue("@corporate", Corporate);
            }
            if (!MemberStatus.Contains("Select"))
            {
                cmd.Parameters.AddWithValue("@STATUS", MemberStatus);
            }
            if (todate.Length == 10 && fromdate.Length == 10)
            {
                cmd.Parameters.AddWithValue("@fromdate", fromdate);
                cmd.Parameters.AddWithValue("@todate", todate);
            }
            dt = new DataTable();
            da.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
                cmd.Dispose();
            if (da != null)
                da.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }

        }
        return dt;
    }

    public string policyname(string clickvalue)
    {   OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        string sql = "";
        DataTable dt = null;
        string policyname = "";
       
        try
        {
            cmd = new OleDbCommand("SELECT policyname FROM PAYER_POLICY WHERE policyid=?", conn);
            da = new OleDbDataAdapter(cmd);
            cmd.Parameters.AddWithValue("@vpolicyid", clickvalue);
            dt = new DataTable();
            da.Fill(dt);
            if(dt.Rows.Count>0)
            policyname = dt.Rows[0].ItemArray.GetValue(0).ToString();
        }
         
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
                cmd.Dispose();
            if (da != null)
                da.Dispose();
            if (dt != null)
                dt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }

        }
        return policyname;
    }
    #endregion

    #region BranchwiseGraph
    public DataTable GenerateBranchwiseGraph(string entitycode, string PayerZone, string BranchCode, string PolicyType, string Membertype, string Corporate, string MemberStatus, string fromdate, string todate, string clickvalue, string viewname)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        string sql = "";
        DataTable dt = null;
        string condition = "";
        string dateQuery = "";

        try
        {
            if (PayerZone != "Select Branch Zone")
            {
                condition += " AND BRANCHZONE=?";
               
            }
            if (PolicyType != "")
            {
                condition += " AND POLICYTYPE=?";
               
            }
            if (Membertype != "Select Member type")
            {
                condition += " AND MEMBTYPE=?";
               
            }
            if (Corporate != "0")
            {
                condition += " AND corporate=?";
               
            }
            if (MemberStatus != "Select Member Status")
            {
                condition += " AND STATUS=?";
               
            }
            if (todate.Length == 10 && fromdate.Length == 10)
            {
                dateQuery = @" and APPDATE between CONVERT(DATETIME,?,103) and CONVERT(DATETIME,?,103)";
            }
            else
            {
                dateQuery = @" and APPDATE >= Getdate()-15";
            }
            sql = "SELECT ab.*,bc.claimamount FROM (SELECT a.MEMBERID,a.BRANCHZONE,a.BRANCHNAME,a.AGENTNAME,a.agentcode,b.POLICYPREMIUM,entitycode FROM PAYER_MEMBDEMOGRAPHIC a,PAYER_MEMBPOLICY b WHERE a.MEMBERID=b.MEMBERID and branchcode=? and a.ENTITYCODE=? " + condition + dateQuery + " )ab LEFT OUTER JOIN(SELECT PR_TPAID,SUM(claimamount)claimamount,MAX(tpacode) tpacode FROM( SELECT MAX(pr_tpacode) tpacode ,PR_TPAID,SUM(totalappamount) claimamount FROM CLAIM_REIMBURSE where pr_tpacode=? GROUP BY PR_TPAID UNION SELECT MAX(tpacode) tpacode,PR_TPAID,SUM(claimappamount) claimamount FROM " + viewname + " GROUP BY PR_TPAID)r1 GROUP BY PR_TPAID) bc ON(ab.entitycode=bc.tpacode AND ab.MEMBERID=bc.PR_TPAID)";
            cmd = new OleDbCommand(sql, conn);
            da = new OleDbDataAdapter(cmd);
            cmd.Parameters.AddWithValue("@clickvalue", clickvalue);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            if (PayerZone != "Select Branch Zone")
            {
                cmd.Parameters.AddWithValue("@BRANCHZONE", PayerZone);
            }
            if (PolicyType != "")
            {
                cmd.Parameters.AddWithValue("@POLICYTYPE", PolicyType);
            }
            if (Membertype != "Select Member type")
            {
                cmd.Parameters.AddWithValue("@MEMBTYPE", Membertype);
            }
            if (Corporate != "0")
            {
                cmd.Parameters.AddWithValue("@corporate", Corporate);
            }
            if (MemberStatus != "Select Member Status")
            {
                cmd.Parameters.AddWithValue("@STATUS", MemberStatus);
            }
            if (todate.Length == 10 && fromdate.Length == 10)
            {
                cmd.Parameters.AddWithValue("@fromdate", fromdate);
                cmd.Parameters.AddWithValue("@todate", todate);
            }

            cmd.Parameters.AddWithValue("@entitycode1", entitycode);
            dt = new DataTable();
            da.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
                cmd.Dispose();
            if (da != null)
                da.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }

        }
        return dt;
    }

    public string Branchname(string clickvalue)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        string sql = "";
        DataTable dt = null;
        string Branchname = "";

        try
        {
            cmd = new OleDbCommand("select branchname from PAYER_MEMBDEMOGRAPHIC where branchcode=?", conn);
            da = new OleDbDataAdapter(cmd);
            cmd.Parameters.AddWithValue("@vbranchid", clickvalue);
            dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            Branchname = dt.Rows[0].ItemArray.GetValue(0).ToString();
        }

        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
                cmd.Dispose();
            if (da != null)
                da.Dispose();
            if (dt != null)
                dt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }

        }
        return Branchname;
    }
    #endregion

    #region MemberHistogram
    public DataTable GenerateMemberHistogram(string entitycode, string PayerZone, string BranchCode, string PolicyType, string apptype, string Corporate, string MemberStatus, string fromdate, string todate, string Membertype)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        string sql = "";
        DataTable dt = null;
        string policyname = "";
        string condition = "";
        try
        {
            if (PayerZone != "Select Branch Zone")
            {
                condition += " AND BRANCHZONE=? ";
               
            }
            if (BranchCode != "0")
            {
                condition += " AND branchcode=?";
               
            }
            if (PolicyType != "0")
            {
                condition += " AND POLICYTYPE=?";
               
            }
            if (Corporate != "0")
            {
                condition += " AND corporate=?";
                
            }
            if (MemberStatus != "Select Member Status")
            {
                condition += " AND STATUS=?";
                
            }
            #region....payercode

            switch (apptype)
            {
                case "0":
                    sql = "SELECT status,MAX(MONTH(appdate)) MONTH,RIGHT(left(convert(varchar,appdate,13),11),8) monthname,COUNT(a.MEMBERID)COUNT,MAX(CONVERT(varchar,appdate,111))orderdate FROM PAYER_MEMBDEMOGRAPHIC a,PAYER_MEMBPOLICY b WHERE a.MEMBERID=b.MEMBERID and MEMBTYPE='Retail' and a.ENTITYCODE= ? " + condition + " and APPDATE between CONVERT(DATETIME,?,103) and CONVERT(DATETIME,?,103) GROUP BY status,RIGHT(left(convert(varchar,appdate,13),11),8) ORDER BY orderdate,status";
                    break;
                case "1":
                    sql = "SELECT status,MAX(MONTH(appdate)) MONTH,RIGHT(left(convert(varchar,appdate,13),11),8) monthname,COUNT(a.MEMBERID)COUNT,MAX(CONVERT(varchar,appdate,111))orderdate FROM PAYER_MEMBDEMOGRAPHIC a,PAYER_MEMBPOLICY b WHERE a.MEMBERID=b.MEMBERID and MEMBTYPE='Corporate' and a.ENTITYCODE= ? " + condition + " and APPDATE between CONVERT(DATETIME,?,103) and CONVERT(DATETIME,?,103) GROUP BY status,RIGHT(left(convert(varchar,appdate,13),11),8) ORDER BY orderdate,status";
                    break;
                case "2":
                    sql = "SELECT status,MAX(MONTH(appdate)) MONTH,RIGHT(left(convert(varchar,appdate,13),11),8) monthname,COUNT(a.MEMBERID)COUNT,MAX(CONVERT(varchar,appdate,111))orderdate FROM PAYER_MEMBDEMOGRAPHIC a,PAYER_MEMBPOLICY b WHERE a.MEMBERID=b.MEMBERID and MEMBTYPE='Government' and a.ENTITYCODE= ? " + condition + " and APPDATE between CONVERT(DATETIME,?,103) and CONVERT(DATETIME,?,103) GROUP BY status,RIGHT(left(convert(varchar,appdate,13),11),8) ORDER BY orderdate,status";
                    break;
                case "3":
                    if (Membertype == "Retail")
                    {
                        sql = "SELECT status,MAX(MONTH(appdate)) MONTH,RIGHT(left(convert(varchar,appdate,13),11),8) monthname,COUNT(a.MEMBERID)COUNT,MAX(CONVERT(varchar,appdate,111))orderdate FROM PAYER_MEMBDEMOGRAPHIC a,PAYER_MEMBPOLICY b WHERE a.MEMBERID=b.MEMBERID and MEMBTYPE='Retail' and a.ENTITYCODE= ? " + condition + " and APPDATE between CONVERT(DATETIME,?,103) and CONVERT(DATETIME,?,103) GROUP BY status,RIGHT(left(convert(varchar,appdate,13),11),8) ORDER BY orderdate,status";
                    }
                    if (Membertype == "Corporate")
                    {
                        sql = "SELECT status,MAX(MONTH(appdate)) MONTH,RIGHT(left(convert(varchar,appdate,13),11),8) monthname,COUNT(a.MEMBERID)COUNT,MAX(CONVERT(varchar,appdate,111))orderdate FROM PAYER_MEMBDEMOGRAPHIC a,PAYER_MEMBPOLICY b WHERE a.MEMBERID=b.MEMBERID and MEMBTYPE='Corporate' and a.ENTITYCODE= ? " + condition + " and APPDATE between CONVERT(DATETIME,?,103) and CONVERT(DATETIME,?,103) GROUP BY status,RIGHT(left(convert(varchar,appdate,13),11),8) ORDER BY orderdate,status";
                    }
                    if (Membertype == "Government")
                    {
                        sql = "SELECT status,MAX(MONTH(appdate)) MONTH,RIGHT(left(convert(varchar,appdate,13),11),8) monthname,COUNT(a.MEMBERID)COUNT,MAX(CONVERT(varchar,appdate,111))orderdate FROM PAYER_MEMBDEMOGRAPHIC a,PAYER_MEMBPOLICY b WHERE a.MEMBERID=b.MEMBERID and MEMBTYPE='Government' and a.ENTITYCODE= ? " + condition + " and APPDATE between CONVERT(DATETIME,?,103) and CONVERT(DATETIME,?,103) GROUP BY status,RIGHT(left(convert(varchar,appdate,13),11),8) ORDER BY orderdate,status";
                    }
                    if (Membertype == "Select Member type")
                    {
                        sql = "SELECT status,MAX(MONTH(appdate)) MONTH,RIGHT(left(convert(varchar,appdate,13),11),8) monthname,COUNT(a.MEMBERID)COUNT,MAX(CONVERT(varchar,appdate,111))orderdate FROM PAYER_MEMBDEMOGRAPHIC a,PAYER_MEMBPOLICY b WHERE a.MEMBERID=b.MEMBERID and a.ENTITYCODE= ? " + condition + " and APPDATE between CONVERT(DATETIME,?,103) and CONVERT(DATETIME,?,103) GROUP BY status,RIGHT(left(convert(varchar,appdate,13),11),8) ORDER BY orderdate,status";
                    }
                    break;
            }
           

            #endregion
            cmd = new OleDbCommand(sql, conn);
            da = new OleDbDataAdapter(cmd);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            if (PayerZone != "Select Branch Zone")
            {
                cmd.Parameters.AddWithValue("@BRANCHZONE", PayerZone);
            }
            if (BranchCode != "0")
            {
                cmd.Parameters.AddWithValue("@BRANCHNAME", BranchCode);
            }
            if (PolicyType != "0")
            {
                cmd.Parameters.AddWithValue("@POLICYTYPE", PolicyType);
            }
            if (Corporate != "0")
            {
                cmd.Parameters.AddWithValue("@corporate", Corporate);
            }
            if (MemberStatus != "Select Member Status")
            {
                cmd.Parameters.AddWithValue("@STATUS", MemberStatus);
            }
            if (todate.Length == 10 && fromdate.Length == 10)
            {
                cmd.Parameters.AddWithValue("@fromdate", fromdate);
                cmd.Parameters.AddWithValue("@todate", todate);
            }
            dt = new DataTable();
            da.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
                cmd.Dispose();
            if (da != null)
                da.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }

        }
        return dt;
    }
    #endregion

    #endregion

    #region HighEnd MIS

    public DataTable GenerateDefaultTPAReport(string entitycode, string viewname)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter dataAdapter = null;
        DataTable dt = null;
        int totalsize = 15;
        string query = "";
        try
        {
            if ((entitycode.Contains("CGHS")) || (entitycode.Contains("ECHS")))
            {
                query = "SELECT a.refno,pr_name,pr_sex,pr_age,hospname,pr_tpa,TPAZONE,convert(varchar(10), DATETIME_NEW,103)+' '+RIGHT(convert(varchar, DATETIME_NEW,100),7) DATETIME ,convert(varchar(10), CONVERT(DATETIME,authorizedtime,101),103)+' '+RIGHT(convert(varchar, CONVERT(DATETIME,authorizedtime,101),100),7)authorizedtime,CONVERT(varchar(6),DATEDIFF(second,DATETIME_NEW,CAST(authorizedtime as DATETIME))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,DATETIME_NEW,CAST(authorizedtime as DATETIME)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,DATETIME_NEW,CAST(authorizedtime as DATETIME)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,DATETIME_NEW,CAST(authorizedtime as DATETIME)) % 60), 2) timediff,(ROUND(CAST(( CAST(authorizedtime as DATETIME)-CAST(DATETIME_NEW AS DATETIME)) AS INT )*1440,3)) timediff1,ROUND(CAST(( CAST(authorizedtime as DATETIME)-CAST(DATETIME_NEW AS DATETIME)) AS INT)*24,0) timediff2,preauthstatus status, DATETIME_NEW dateorder,convert(varchar, authorizedtime,113)dateorder1,convert(varchar, b.VTIME,113)VALID_TIME,b.vtime dateorder2,CONVERT(varchar(6),DATEDIFF(second,b.vtime,DATETIME_NEW)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,b.vtime,DATETIME_NEW) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,b.vtime,DATETIME_NEW) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,b.vtime,DATETIME_NEW) % 60), 2) TAT_V,CONVERT(varchar(6),DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 60), 2) TATI,TOTALAPPAMOUNT,'' district,'' village,'' FAMILYTYPE,'' FamilyCardType,'' AgentName FROM " + viewname + " a LEFT OUTER JOIN CGHS_PREAUTH_VALID b ON (a.REFNO=b.REFNO AND a.HIST_TABLE_SIZE=b.HID) where  DATETIME_NEW >GETDATE()-" + totalsize + "  order by dateorder desc";
            }
            else
            {
                query = "select q.*,'' agentname from (SELECT a.refno,PR_TPAID,pr_name,pr_sex,pr_age,hospname,pr_tpa,TPAZONE,x.FAMILYCARDTYPE,x.village,x.district,x.familytype,convert(varchar(10), DATETIME_NEW,103)+' '+RIGHT(convert(varchar, DATETIME_NEW,100),7)DATETIME ,convert(varchar(10), CONVERT(DATETIME,authorizedtime,101),103)+' '+RIGHT(convert(varchar, CONVERT(DATETIME,authorizedtime,101),100),7) AUTHORIZEDTIME,CONVERT(varchar(6),DATEDIFF(second,DATETIME_NEW,CAST(authorizedtime as DATETIME))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,DATETIME_NEW,CAST(authorizedtime as DATETIME)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,DATETIME_NEW,CAST(authorizedtime as DATETIME)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,DATETIME_NEW,CAST(authorizedtime as DATETIME)) % 60), 2) timediff,(ROUND(CAST(( CAST(authorizedtime as DATETIME)-CAST(DATETIME_NEW AS DATETIME)) AS INT )*1440,3)) timediff1,'' timediff2,preauthstatus status, DATETIME_NEW dateorder,convert(varchar, authorizedtime,113)dateorder1,'' VALID_TIME,'' TAT_V,CONVERT(varchar(6),DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 60), 2) TATI,TOTALAPPAMOUNT from patientinfodetails a,tpadetails b,hospdetails c left outer join PPN_PATADDINFO x on(c.refno=x.refno)  where a.refno=b.refno and a.refno=c.refno  and a.tpacode=?  and (LEN(c.CommiteAppFile)>2 and c.CommiteAppFile is not null) and PACKAGE_PRO  in (select distinct  pd.PROCEDURE_DESCRIPTION from PACKAGEDESCRIPTION pd inner Join PayerPackageBuffer pb On pd.PROCEDURECODE=pb.ProcedureCode And pd.PAYERCODE=pb.EntityCode And isEnabled=1 And PolicyId=(select top 1 SCHEMEID from PAYER_HEALTHSCHEME where ENTITYCODE=pd.PAYERCODE order by TODATE desc) where isnull(pb.IsCommtAppReq,0) =1 and pd.PAYERCODE=TPACODE) and DATETIME_NEW >GETDATE()- " + totalsize + ")q ORDER BY dateorder DESC";
                //query = "select q.*,z.agentname from (SELECT a.refno,PR_TPAID,pr_name,pr_sex,pr_age,hospname,pr_tpa,TPAZONE,x.FAMILYCARDTYPE,x.village,x.district,x.familytype,convert(varchar(10), DATETIME_NEW,103)+' '+RIGHT(convert(varchar, DATETIME_NEW,100),7)DATETIME ,convert(varchar(10), CONVERT(DATETIME,authorizedtime,101),103)+' '+RIGHT(convert(varchar, CONVERT(DATETIME,authorizedtime,101),100),7) AUTHORIZEDTIME,CONVERT(varchar(6),DATEDIFF(second,DATETIME_NEW,CAST(authorizedtime as DATETIME))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,DATETIME_NEW,CAST(authorizedtime as DATETIME)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,DATETIME_NEW,CAST(authorizedtime as DATETIME)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,DATETIME_NEW,CAST(authorizedtime as DATETIME)) % 60), 2) timediff,(ROUND(CAST(( CAST(authorizedtime as DATETIME)-CAST(DATETIME_NEW AS DATETIME)) AS INT )*1440,3)) timediff1,'' timediff2,preauthstatus status, DATETIME_NEW dateorder,convert(varchar, authorizedtime,113)dateorder1,'' VALID_TIME,'' TAT_V,CONVERT(varchar(6),DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 60), 2) TATI,TOTALAPPAMOUNT from patientinfodetails a,tpadetails b,hospdetails c left outer join PPN_PATADDINFO x on(c.refno=x.refno)  where a.refno=b.refno and a.refno=c.refno  and a.tpacode=?  and (LEN(c.CommiteAppFile)>2 and c.CommiteAppFile is not null) and DATETIME_NEW >GETDATE()- " + totalsize + ")q LEFT OUTER JOIN PAYER_MEMBDEMOGRAPHIC z ON (z.memberid=PR_TPAID)   ORDER BY dateorder DESC";
            }
            cmd = new OleDbCommand(query, conn);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            dataAdapter = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            dataAdapter.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
                cmd.Dispose();
            if (dataAdapter != null)
                dataAdapter.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }
    public DataTable GenerateDefaultTPAReportNew(string entitycode, string viewname)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter dataAdapter = null;
        DataTable dt = null;
        int totalsize = 15;
        string query = "";
        try
        {

            if ((entitycode.Contains("CGHS")) || (entitycode.Contains("ECHS")))
            {
                //query = "SELECT a.refno,pr_name,pr_sex,pr_age,hospname,pr_tpa,TPAZONE,convert(varchar(10), DATETIME_NEW,103)+' '+RIGHT(convert(varchar, DATETIME_NEW,100),7) DATETIME ,convert(varchar(10), CONVERT(DATETIME,authorizedtime,101),103)+' '+RIGHT(convert(varchar, CONVERT(DATETIME,authorizedtime,101),100),7)authorizedtime,CONVERT(varchar(6),DATEDIFF(second,DATETIME_NEW,CAST(authorizedtime as DATETIME))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,DATETIME_NEW,CAST(authorizedtime as DATETIME)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,DATETIME_NEW,CAST(authorizedtime as DATETIME)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,DATETIME_NEW,CAST(authorizedtime as DATETIME)) % 60), 2) timediff,(ROUND(CAST(( CAST(authorizedtime as DATETIME)-CAST(DATETIME_NEW AS DATETIME)) AS INT )*1440,3)) timediff1,ROUND(CAST(( CAST(authorizedtime as DATETIME)-CAST(DATETIME_NEW AS DATETIME)) AS INT)*24,0) timediff2,preauthstatus status, DATETIME_NEW dateorder,convert(varchar, authorizedtime,113)dateorder1,convert(varchar, b.VTIME,113)VALID_TIME,b.vtime dateorder2,CONVERT(varchar(6),DATEDIFF(second,b.vtime,DATETIME_NEW)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,b.vtime,DATETIME_NEW) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,b.vtime,DATETIME_NEW) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,b.vtime,DATETIME_NEW) % 60), 2) TAT_V,CONVERT(varchar(6),DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 60), 2) TATI,TOTALAPPAMOUNT,'' district,'' village,'' FAMILYTYPE,'' FamilyCardType,'' AgentName  FROM " + viewname + " a LEFT OUTER JOIN CGHS_PREAUTH_VALID b ON (a.REFNO=b.REFNO AND a.HIST_TABLE_SIZE=b.HID) where  DATETIME_NEW >GETDATE()-" + totalsize + "  order by dateorder desc ";

                //  It is commented by Raju at 9th May 2024
                /*   query = " select q.*,s.Total_Package,s.Total_Package-q.Final_App_Amt TNHSP_SHARE from( SELECT pr_name Patient_Name, TPAZONE Payer_Zone, m.hospname Hospital, AppAmount App_Amt, c.PACKAGE_PRO Package, FAMILY_CARD_NO Card_NO, a.PR_TPAID Patient_TPA_ID, a.refno Ref_No,  PreauthStatus[Status], " +
                    " convert(varchar(10), AUTHORIZEDTIME_NEW,103)+' '+RIGHT(convert(varchar, AUTHORIZEDTIME_NEW,100),7) AuthoRizedTime, TotalAppAmount Final_App_Amt, claimstatus Claim_Status, h.REFNO Highend_Ref_No, " +
                    " convert(varchar(10), h.PD_DATE,103)+' '+RIGHT(convert(varchar, h.PD_DATE,100),7)  PD_Approved_Date " +

                    " from patientinfodetails a with(nolock) " +
                    " inner join tpadetails b with(nolock) on a.refno = b.refno " +
                    " inner join hospdetails c with(nolock) on a.refno = c.refno " +
                    " left outer join PPN_PATADDINFO x with(nolock) on(c.refno = x.refno)  " +
                    " inner join CMCHISTN.dbo.HIGHEND_DRAFT h with(nolock) on  h.PR_TPAID = a.PR_TPAID  " +
                    " inner join CMCHISTN.dbo.HIGHEND_COMMITTEE_MEETING c1 with(nolock) on c1.MEETING_HELDAT_NO = h.MEETING_HELDAT_NO and  " +
                    " c1.COMMITTEE_MEETING_DATE = h.COMMITTEE_MEETING_DATE     and c1.PROCEDURENAME = h.PACKAGE_PRO   " +
                    " inner join CMCHISTN.dbo.MASTERHOSPITAL m with(nolock)  on m.HOSPCODE = h.HOSP_CODE   and m.hospname not like 'demo%' " +
                    " left outer join CMCHISTN.dbo.tbl_enrolmentType e1 with(nolock) on e1.EnrolmentTypeID = h.EnrolmentType  " +

                    " where  h.PD_DATE is not null and a.refno = b.refno and a.refno = c.refno  and a.tpacode =?  and(LEN(c.CommiteAppFile) > 2 and c.CommiteAppFile is not null) " +
                    " and c.PACKAGE_PRO  in (select distinct  pd.PROCEDURE_DESCRIPTION from PACKAGEDESCRIPTION pd with(nolock) inner Join PayerPackageBuffer pb with(nolock) On pd.PROCEDURECODE = pb.ProcedureCode And pd.PAYERCODE = pb.EntityCode  " +
                    " And isEnabled = 1 And PolicyId = (select top 1 SCHEMEID from PAYER_HEALTHSCHEME with(nolock) where ENTITYCODE = pd.PAYERCODE order by TODATE desc) where isnull(pb.IsCommtAppReq,0) = 1 " +
                    " and pd.PAYERCODE = a.TPACODE) and DATETIME_NEW > GETDATE() - " + totalsize + ")  q inner join HighEnd15Packages s on q.Package=s.PROCEDURE_NAME ORDER BY PD_Approved_Date DESC  ";
                   */
                query = " select q.*,p.PaymentStatus,p.Confirmtime Paid_Date,p.Netpayble Paid_Amt,s.Total_Package,s.Total_Package-q.Final_App_Amt TNHSP_SHARE from( SELECT pr_name Patient_Name, TPAZONE Payer_Zone, m.hospname Hospital, AppAmount App_Amt, c.PACKAGE_PRO Package, FAMILY_CARD_NO Card_NO, a.PR_TPAID Patient_TPA_ID, a.refno Ref_No,  PreauthStatus[Status], " +
              " convert(varchar(10), AUTHORIZEDTIME_NEW,103)+' '+RIGHT(convert(varchar, AUTHORIZEDTIME_NEW,100),7) AuthoRizedTime, TotalAppAmount Final_App_Amt, claimstatus Claim_Status, h.REFNO Highend_Ref_No, " +
              " convert(varchar(10), h.PD_DATE,103)+' '+RIGHT(convert(varchar, h.PD_DATE,100),7)  PD_Approved_Date " +

              " from patientinfodetails a with(nolock) " +
              " inner join tpadetails b with(nolock) on a.refno = b.refno " +
              " inner join hospdetails c with(nolock) on a.refno = c.refno " +
              " left outer join PPN_PATADDINFO x with(nolock) on(c.refno = x.refno)  " +
              " inner join CMCHISTN.dbo.HIGHEND_DRAFT h with(nolock) on  h.PR_TPAID = a.PR_TPAID  " +
              " inner join CMCHISTN.dbo.HIGHEND_COMMITTEE_MEETING c1 with(nolock) on c1.MEETING_HELDAT_NO = h.MEETING_HELDAT_NO and  " +
              " c1.COMMITTEE_MEETING_DATE = h.COMMITTEE_MEETING_DATE     and c1.PROCEDURENAME = h.PACKAGE_PRO   " +
              " inner join CMCHISTN.dbo.MASTERHOSPITAL m with(nolock)  on m.HOSPCODE = h.HOSP_CODE   and m.hospname not like 'demo%' " +
              " left outer join CMCHISTN.dbo.tbl_enrolmentType e1 with(nolock) on e1.EnrolmentTypeID = h.EnrolmentType  " +

              " where  h.PD_DATE is not null and a.refno = b.refno and a.refno = c.refno  and a.tpacode =?  and(LEN(c.CommiteAppFile) > 2 and c.CommiteAppFile is not null) " +
              " and c.PACKAGE_PRO  in (select distinct  pd.PROCEDURE_DESCRIPTION from PACKAGEDESCRIPTION pd with(nolock) inner Join PayerPackageBuffer pb with(nolock) On pd.PROCEDURECODE = pb.ProcedureCode And pd.PAYERCODE = pb.EntityCode  " +
              " And isEnabled = 1 And PolicyId = (select top 1 SCHEMEID from PAYER_HEALTHSCHEME with(nolock) where ENTITYCODE = pd.PAYERCODE order by TODATE desc) where isnull(pb.IsCommtAppReq,0) = 1 " +
              " and pd.PAYERCODE = a.TPACODE) and DATETIME_NEW > GETDATE() - " + totalsize + ")  q inner join HighEnd15Packages s on q.Package=s.PROCEDURE_NAME " +
              " left outer join PAYER_EFTDATA p with(nolock)  on p.RefNo = q.Ref_No " +
              " where p.PAYMENTSTATUS = 'PAID' ORDER BY PD_Approved_Date DESC  ";

            }
            else
            {
                //query = "select q.*,'' agentname  from (SELECT a.refno,PR_TPAID,pr_name,pr_sex,pr_age,hospname,pr_tpa,TPAZONE,x.FAMILYCARDTYPE,x.village,x.district,x.familytype,convert(varchar(10), DATETIME_NEW,103)+' '+RIGHT(convert(varchar, DATETIME_NEW,100),7)DATETIME ,convert(varchar(10), CONVERT(DATETIME,authorizedtime,101),103)+' '+RIGHT(convert(varchar, CONVERT(DATETIME,authorizedtime,101),100),7) AUTHORIZEDTIME,CONVERT(varchar(6),DATEDIFF(second,DATETIME_NEW,CAST(authorizedtime as DATETIME))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,DATETIME_NEW,CAST(authorizedtime as DATETIME)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,DATETIME_NEW,CAST(authorizedtime as DATETIME)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,DATETIME_NEW,CAST(authorizedtime as DATETIME)) % 60), 2) timediff,(ROUND(CAST(( CAST(authorizedtime as DATETIME)-CAST(DATETIME_NEW AS DATETIME)) AS INT )*1440,3)) timediff1,'' timediff2,preauthstatus status, DATETIME_NEW dateorder,convert(varchar, authorizedtime,113)dateorder1,'' VALID_TIME,'' TAT_V,CONVERT(varchar(6),DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 60), 2) TATI,TOTALAPPAMOUNT from patientinfodetails a,tpadetails b,hospdetails c left outer join PPN_PATADDINFO x on(c.refno=x.refno)  where a.refno=b.refno and a.refno=c.refno  and a.tpacode='" + entitycode + "'  and (LEN(c.CommiteAppFile)>2 and c.CommiteAppFile is not null) and PACKAGE_PRO  in (select distinct  pd.PROCEDURE_DESCRIPTION from PACKAGEDESCRIPTION pd inner Join PayerPackageBuffer pb On pd.PROCEDURECODE=pb.ProcedureCode And pd.PAYERCODE=pb.EntityCode And isEnabled=1 And PolicyId=(select top 1 SCHEMEID from PAYER_HEALTHSCHEME where ENTITYCODE=pd.PAYERCODE order by TODATE desc) where isnull(pb.IsCommtAppReq,0) =1 and pd.PAYERCODE=TPACODE) and DATETIME_NEW >GETDATE()- " + totalsize + ") q  ORDER BY dateorder DESC ";
                //query = "select q.*,z.agentname from (SELECT a.refno,PR_TPAID,pr_name,pr_sex,pr_age,hospname,pr_tpa,TPAZONE,x.FAMILYCARDTYPE,x.village,x.district,x.familytype,convert(varchar(10), DATETIME_NEW,103)+' '+RIGHT(convert(varchar, DATETIME_NEW,100),7)DATETIME ,convert(varchar(10), CONVERT(DATETIME,authorizedtime,101),103)+' '+RIGHT(convert(varchar, CONVERT(DATETIME,authorizedtime,101),100),7) AUTHORIZEDTIME,CONVERT(varchar(6),DATEDIFF(second,DATETIME_NEW,CAST(authorizedtime as DATETIME))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,DATETIME_NEW,CAST(authorizedtime as DATETIME)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,DATETIME_NEW,CAST(authorizedtime as DATETIME)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,DATETIME_NEW,CAST(authorizedtime as DATETIME)) % 60), 2) timediff,(ROUND(CAST(( CAST(authorizedtime as DATETIME)-CAST(DATETIME_NEW AS DATETIME)) AS INT )*1440,3)) timediff1,'' timediff2,preauthstatus status, DATETIME_NEW dateorder,convert(varchar, authorizedtime,113)dateorder1,'' VALID_TIME,'' TAT_V,CONVERT(varchar(6),DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 60), 2) TATI,TOTALAPPAMOUNT from patientinfodetails a,tpadetails b,hospdetails c left outer join PPN_PATADDINFO x on(c.refno=x.refno)  where a.refno=b.refno and a.refno=c.refno  and a.tpacode=?  and (LEN(c.CommiteAppFile)>2 and c.CommiteAppFile is not null) and DATETIME_NEW >GETDATE()- " + totalsize + ")q LEFT OUTER JOIN PAYER_MEMBDEMOGRAPHIC z ON (z.memberid=PR_TPAID)   ORDER BY dateorder DESC";

                //  It is commented by Raju at 9th May 2024
                /*
                query = " select q.*,s.Total_Package,s.Total_Package-q.Final_App_Amt TNHSP_SHARE from( SELECT pr_name Patient_Name, TPAZONE Payer_Zone, m.hospname Hospital, AppAmount App_Amt, c.PACKAGE_PRO Package, FAMILY_CARD_NO Card_NO, a.PR_TPAID Patient_TPA_ID, a.refno Ref_No,  PreauthStatus[Status], " +
               " convert(varchar(10), AUTHORIZEDTIME_NEW,103)+' '+RIGHT(convert(varchar, AUTHORIZEDTIME_NEW,100),7) AuthoRizedTime, TotalAppAmount Final_App_Amt, claimstatus Claim_Status, h.REFNO Highend_Ref_No, " +
               " convert(varchar(10), h.PD_DATE,103)+' '+RIGHT(convert(varchar, h.PD_DATE,100),7)  PD_Approved_Date " +

               " from patientinfodetails a with(nolock) " +
               " inner join tpadetails b with(nolock) on a.refno = b.refno " +
               " inner join hospdetails c with(nolock) on a.refno = c.refno " +
               " left outer join PPN_PATADDINFO x with(nolock) on(c.refno = x.refno)  " +
               " inner join CMCHISTN.dbo.HIGHEND_DRAFT h with(nolock)  on  h.PR_TPAID = a.PR_TPAID  " +
               " inner join CMCHISTN.dbo.HIGHEND_COMMITTEE_MEETING c1 with(nolock) on c1.MEETING_HELDAT_NO = h.MEETING_HELDAT_NO and  " +
               " c1.COMMITTEE_MEETING_DATE = h.COMMITTEE_MEETING_DATE     and c1.PROCEDURENAME = h.PACKAGE_PRO   " +
               " inner join CMCHISTN.dbo.MASTERHOSPITAL m with(nolock) on m.HOSPCODE = h.HOSP_CODE   and m.hospname not like 'demo%' " +
               " left outer join CMCHISTN.dbo.tbl_enrolmentType e1 with(nolock) on e1.EnrolmentTypeID = h.EnrolmentType  " +

               " where  h.PD_DATE is not null and a.refno = b.refno and a.refno = c.refno  and a.tpacode = ?  and(LEN(c.CommiteAppFile) > 2 and c.CommiteAppFile is not null) " +
               " and c.PACKAGE_PRO  in (select distinct  pd.PROCEDURE_DESCRIPTION from PACKAGEDESCRIPTION pd with(nolock) inner Join PayerPackageBuffer pb with(nolock) On pd.PROCEDURECODE = pb.ProcedureCode And pd.PAYERCODE = pb.EntityCode  " +
               " And isEnabled = 1 And PolicyId = (select top 1 SCHEMEID from PAYER_HEALTHSCHEME with(nolock) where ENTITYCODE = pd.PAYERCODE order by TODATE desc) where isnull(pb.IsCommtAppReq,0) = 1 " +
               " and pd.PAYERCODE = a.TPACODE) and DATETIME_NEW > GETDATE() - " + totalsize + ")  q inner join HighEnd15Packages s on q.Package=s.PROCEDURE_NAME ORDER BY PD_Approved_Date DESC  ";
               */
                query = " select q.*,p.PaymentStatus,p.Confirmtime Paid_Date,p.Netpayble Paid_Amt,s.Total_Package,s.Total_Package-q.Final_App_Amt TNHSP_SHARE from( SELECT pr_name Patient_Name, TPAZONE Payer_Zone, m.hospname Hospital, AppAmount App_Amt, c.PACKAGE_PRO Package, FAMILY_CARD_NO Card_NO, a.PR_TPAID Patient_TPA_ID, a.refno Ref_No,  PreauthStatus[Status], " +
              " convert(varchar(10), AUTHORIZEDTIME_NEW,103)+' '+RIGHT(convert(varchar, AUTHORIZEDTIME_NEW,100),7) AuthoRizedTime, TotalAppAmount Final_App_Amt, claimstatus Claim_Status, h.REFNO Highend_Ref_No, " +
              " convert(varchar(10), h.PD_DATE,103)+' '+RIGHT(convert(varchar, h.PD_DATE,100),7)  PD_Approved_Date " +

              " from patientinfodetails a with(nolock) " +
              " inner join tpadetails b with(nolock) on a.refno = b.refno " +
              " inner join hospdetails c with(nolock) on a.refno = c.refno " +
              " left outer join PPN_PATADDINFO x with(nolock) on(c.refno = x.refno)  " +
              " inner join CMCHISTN.dbo.HIGHEND_DRAFT h with(nolock)  on  h.PR_TPAID = a.PR_TPAID  " +
              " inner join CMCHISTN.dbo.HIGHEND_COMMITTEE_MEETING c1 with(nolock) on c1.MEETING_HELDAT_NO = h.MEETING_HELDAT_NO and  " +
              " c1.COMMITTEE_MEETING_DATE = h.COMMITTEE_MEETING_DATE     and c1.PROCEDURENAME = h.PACKAGE_PRO   " +
              " inner join CMCHISTN.dbo.MASTERHOSPITAL m with(nolock) on m.HOSPCODE = h.HOSP_CODE   and m.hospname not like 'demo%' " +
              " left outer join CMCHISTN.dbo.tbl_enrolmentType e1 with(nolock) on e1.EnrolmentTypeID = h.EnrolmentType  " +

              " where  h.PD_DATE is not null and a.refno = b.refno and a.refno = c.refno  and a.tpacode = ?  and(LEN(c.CommiteAppFile) > 2 and c.CommiteAppFile is not null) " +
              " and c.PACKAGE_PRO  in (select distinct  pd.PROCEDURE_DESCRIPTION from PACKAGEDESCRIPTION pd with(nolock) inner Join PayerPackageBuffer pb with(nolock) On pd.PROCEDURECODE = pb.ProcedureCode And pd.PAYERCODE = pb.EntityCode  " +
              " And isEnabled = 1 And PolicyId = (select top 1 SCHEMEID from PAYER_HEALTHSCHEME with(nolock) where ENTITYCODE = pd.PAYERCODE order by TODATE desc) where isnull(pb.IsCommtAppReq,0) = 1 " +
              " and pd.PAYERCODE = a.TPACODE) and DATETIME_NEW > GETDATE() - " + totalsize + ")  q inner join HighEnd15Packages s on q.Package=s.PROCEDURE_NAME " +
              " left outer join PAYER_EFTDATA p  with(nolock)  on p.RefNo=q.Ref_No " +
              " where p.PAYMENTSTATUS='PAID' ORDER BY PD_Approved_Date DESC  ";

            }



            cmd = new OleDbCommand(query, conn);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            cmd.CommandTimeout = 1000;
            dataAdapter = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            dataAdapter.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
                cmd.Dispose();
            if (dataAdapter != null)
                dataAdapter.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }


    public DataTable SearchMISReport(string entitycode, string entitytype, string msssg, string str1, string str2, string tpazone, string Age1, string Age2, string TAT, string FamilyType, string CardType, string GroupID, string BranchZone, string BranchCode, string PolicyType, string Corporate, string MembType, string status, string Village, string District, string Gender, string TpaCode, string hospcode, string InsCode, string AgentCode, string FromDate, string ToDate, string ValidDate, string viewname, string reqtype, string timetype, string DischargeType, string category, string reportType)
    {

        DataTable globalDataTable = null;
        string condition = "";
        string conditon1 = "";

        OleDbCommand cmd = null;
        OleDbDataAdapter dataAdapter = null;

        try
        {
            string commonquery = "";
            string dateSearchCommand = ValidDate;

            switch (entitytype)
            {
                case "H":
                    break;

                case "T":

                    if (TpaCode.Length > 3)
                    {
                        condition += " AND PR_INSCOMP =? ";
                    }
                    if (hospcode.Length > 3)
                    {
                        condition += " AND  hospcode =? ";
                    }
                    if (status.Length > 3)
                    {
                        if (reqtype.Contains("Claims"))
                        {
                            condition += " and  CLAIMSTATUS =? ";
                        }
                        else
                        {
                            condition += " and  preauthstatus =? ";
                        }
                    }
                    if (tpazone.Length > 3)
                    {
                        condition += " AND TPAZONE =? ";
                    }
                    if (Village.Length > 3)
                    {
                        condition += " AND x.village =? ";
                    }

                    if (District.Length > 3)
                    {
                        condition += " AND x.district =?";
                    }

                    if (CardType.Length > 3)
                    {
                        condition += " AND x.FAMILYCARDTYPE =? ";
                    }

                    if (FamilyType.Length > 3)
                    {
                        condition += " AND x.FAMILYTYPE  =? ";
                    }
                    if (Gender.Length > 3)
                    {
                        condition += " AND pr_sex =? ";
                    }
                    if (TAT.Length > 3)
                    {
                        if (reqtype.Contains("Claims"))
                        {
                            condition += " and CAST( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME) AS INT)>=? and CAST( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME) AS INT)<? ";
                        }
                        else
                        {
                            condition += " and (cast(CAST(authorizedtime AS datetime)-cast(DATETIME_NEW as datetime) as INT)*24)>=? and (cast(CAST(authorizedtime AS datetime)-cast(DATETIME_NEW as datetime) as INT)*24)<? ";
                        }
                    }
                    if (Age1.Length > 0 && Age2.Length > 0)
                    {
                        conditon1 += " AND agegroup between ? and ? ";
                    }
                    if (AgentCode.Length > 3)
                    {
                        conditon1 += " AND z.AGENTCODE  =? ";
                    }
                    if (DischargeType.Length > 3)
                    {
                        conditon1 += " AND q.DISCHARGE_TYPE  =? ";
                    }

                    //Added by Nithya on 15/04/2014
                    if (category.Length > 3)
                    {
                        conditon1 += " and PKG_CATEGORY=? ";
                    }

                    string rptCondition = string.Empty;
                    if (reportType.ToLower() == "highend")
                    {
                        rptCondition = " and PACKAGE_PRO  in (select distinct  pd.PROCEDURE_DESCRIPTION from PACKAGEDESCRIPTION pd inner Join PayerPackageBuffer pb On pd.PROCEDURECODE=pb.ProcedureCode And pd.PAYERCODE=pb.EntityCode And isEnabled=1 And PolicyId=(select top 1 SCHEMEID from PAYER_HEALTHSCHEME where ENTITYCODE=pd.PAYERCODE order by TODATE desc) where isnull(pb.IsCommtAppReq,0) =1 and pd.PAYERCODE=TPACODE) ";
                    }

                    if (reqtype.Contains("Claims"))
                    {
                        commonquery = "select q.*,'' AGENTNAME   from (SELECT a.refno,pr_name,pr_sex,pr_age,a.PR_TPAID,hospname,pr_tpa,TPAZONE,x.FAMILYCARDTYPE,x.village,x.district,x.familytype,convert(varchar(10), claimsubtime,103)+' '+RIGHT(convert(varchar, claimsubtime,100),7) datetime ,convert(varchar(10), claimprotime,103)+' '+RIGHT(convert(varchar, claimprotime,100),7)AUTHORIZEDTIME,CONVERT(varchar(6),DATEDIFF(second,claimsubtime,claimprotime)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,claimsubtime,claimprotime) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,claimsubtime,claimprotime) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,claimsubtime,claimprotime) % 60), 2) timediff,(ROUND(CAST(( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME)) AS INT )*1440,3)) timediff1,round(CAST(( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME)) AS INT)*24,0) timediff2,claimstatus status, claimsubtime dateorder,claimprotime dateorder1,'' VALID_TIME,'' TAT_V,CONVERT(varchar(6),DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 60), 2) TATI,CLAIMAPPAMOUNT TOTALAPPAMOUNT,(CASE WHEN CHARINDEX('Years',pr_age,1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1)='3' THEN '0' + REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1) ='0' THEN '0' END END END)agegroup,ec.DISCHARGE_TYPE,ps.PKG_CATEGORY FROM patientinfodetails a,tpadetails e LEFT OUTER JOIN  EXTENDED_CLAIMS EC ON e.REFNO=EC.REFNO AND HID=(SELECT MAX(HID) FROM EXTENDED_CLAIMS WHERE REFNO=EC.REFNO), TPACLAIMSINFO b left outer join PPN_PATADDINFO x on(b.refno=x.refno) ,hospdetails c LEFT OUTER JOIN PACKAGE_SPECIALITY ps ON (c.PACKAGE_PRO=ps.PROCEDURECODE AND ps.ENTITYCODE=?) WHERE a.refno=b.refno and a.refno=c.refno  and a.refno=e.refno and CLAIMSTATUS<>'UNSUBMITTED' and tpacode=? " + rptCondition + condition + " " + dateSearchCommand + " )q where refno is not null " + conditon1 + " order by dateorder desc";
                        //commonquery = "select q.*,z.AGENTNAME   from (SELECT a.refno,pr_name,pr_sex,pr_age,a.PR_TPAID,hospname,pr_tpa,TPAZONE,x.FAMILYCARDTYPE,x.village,x.district,x.familytype,convert(varchar(10), claimsubtime,103)+' '+RIGHT(convert(varchar, claimsubtime,100),7) datetime ,convert(varchar(10), claimprotime,103)+' '+RIGHT(convert(varchar, claimprotime,100),7)AUTHORIZEDTIME,CONVERT(varchar(6),DATEDIFF(second,claimsubtime,claimprotime)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,claimsubtime,claimprotime) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,claimsubtime,claimprotime) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,claimsubtime,claimprotime) % 60), 2) timediff,(ROUND(CAST(( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME)) AS INT )*1440,3)) timediff1,round(CAST(( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME)) AS INT)*24,0) timediff2,claimstatus status, claimsubtime dateorder,claimprotime dateorder1,'' VALID_TIME,'' TAT_V,CONVERT(varchar(6),DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 60), 2) TATI,CLAIMAPPAMOUNT TOTALAPPAMOUNT,(CASE WHEN CHARINDEX('Years',pr_age,1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1)='3' THEN '0' + REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1) ='0' THEN '0' END END END)agegroup,ec.DISCHARGE_TYPE,ps.PKG_CATEGORY FROM patientinfodetails a,tpadetails e LEFT OUTER JOIN  EXTENDED_CLAIMS EC ON e.REFNO=EC.REFNO AND HID=(SELECT MAX(HID) FROM EXTENDED_CLAIMS WHERE REFNO=EC.REFNO), TPACLAIMSINFO b left outer join PPN_PATADDINFO x on(b.refno=x.refno) ,hospdetails c LEFT OUTER JOIN PACKAGE_SPECIALITY ps ON (c.PACKAGE_PRO=ps.PROCEDURECODE AND ps.ENTITYCODE=?) WHERE a.refno=b.refno and a.refno=c.refno  and a.refno=e.refno and CLAIMSTATUS<>'UNSUBMITTED' and tpacode=? " + rptCondition + condition + " " + dateSearchCommand + " )q LEFT OUTER JOIN PAYER_MEMBDEMOGRAPHIC z ON (z.memberid=q.PR_TPAID) where refno is not null " + conditon1 + " order by dateorder desc";
                        //commonquery = "select q.*,z.AGENTNAME   from (SELECT a.refno,pr_name,pr_sex,pr_age,a.PR_TPAID,hospname,pr_tpa,TPAZONE,x.FAMILYCARDTYPE,x.village,x.district,x.familytype,convert(varchar(10), claimsubtime,103)+' '+RIGHT(convert(varchar, claimsubtime,100),7) datetime ,convert(varchar(10), claimprotime,103)+' '+RIGHT(convert(varchar, claimprotime,100),7)AUTHORIZEDTIME,CONVERT(varchar(6),DATEDIFF(second,claimsubtime,claimprotime)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,claimsubtime,claimprotime) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,claimsubtime,claimprotime) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,claimsubtime,claimprotime) % 60), 2) timediff,(ROUND(CAST(( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME)) AS INT )*1440,3)) timediff1,round(CAST(( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME)) AS INT)*24,0) timediff2,claimstatus status, claimsubtime dateorder,claimprotime dateorder1,'' VALID_TIME,'' TAT_V,CONVERT(varchar(6),DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 60), 2) TATI,CLAIMAPPAMOUNT TOTALAPPAMOUNT,(CASE WHEN CHARINDEX('Years',pr_age,1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1)='3' THEN '0' + REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1) ='0' THEN '0' END END END)agegroup,ec.DISCHARGE_TYPE FROM patientinfodetails a,tpadetails e LEFT OUTER JOIN  EXTENDED_CLAIMS EC ON e.REFNO=EC.REFNO AND HID=(SELECT MAX(HID) FROM EXTENDED_CLAIMS WHERE REFNO=EC.REFNO) ,hospdetails c, TPACLAIMSINFO b left outer join PPN_PATADDINFO x on(b.refno=x.refno) WHERE a.refno=b.refno and a.refno=c.refno  and a.refno=e.refno and CLAIMSTATUS<>'UNSUBMITTED' and tpacode=? and (LEN(c.CommiteAppFile)>2 and c.CommiteAppFile is not null) " + condition + " " + dateSearchCommand + " )q LEFT OUTER JOIN PAYER_MEMBDEMOGRAPHIC z ON (z.memberid=q.PR_TPAID) where refno is not null " + conditon1 + " order by dateorder desc";
                    }
                    else
                    {
                        commonquery = "select  q.*,'' AGENTNAME,'' AGENTCODE  from (SELECT a.refno,pr_name,pr_sex,pr_age ,a.PR_TPAID,hospname,pr_tpa,TPAZONE,x.FAMILYCARDTYPE,x.village,x.district,x.FAMILYTYPE,CONVERT(VARCHAR,DATETIME_NEW,103) + ' '+ RIGHT(CONVERT(VARCHAR,DATETIME_NEW,100),7) DATETIME ,CONVERT(VARCHAR,CONVERT(DATETIME,authorizedtime,101),103)+ ' '+ RIGHT(CONVERT(VARCHAR,CONVERT(DATETIME,authorizedtime,101),100),7) AUTHORIZEDTIME,CONVERT(varchar(6),DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 60), 2) timediff,(ROUND(CAST(( CAST(authorizedtime as DATETIME)-CAST(DATETIME_NEW AS DATETIME)) AS INT )*1440,3)) timediff1,'' timediff2,preauthstatus status, DATETIME_NEW dateorder,CONVERT(DATETIME,authorizedtime,101) dateorder1,'' VALID_TIME,'' TAT_V,CONVERT(varchar(6),DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 60), 2) TATI,TOTALAPPAMOUNT,(CASE WHEN CHARINDEX('Years',pr_age,1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1)='3' THEN '0' + REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1) ='0' THEN '0' END END END)agegroup,ps.PKG_CATEGORY from patientinfodetails a,tpadetails b left outer join PPN_PATADDINFO x on(b.refno=x.refno) ,hospdetails c  LEFT OUTER JOIN PACKAGE_SPECIALITY ps ON (c.PACKAGE_PRO=ps.PROCEDURECODE AND ps.ENTITYCODE=?) where a.refno=b.refno and a.refno=c.refno and tpacode=? " + rptCondition + condition + " " + dateSearchCommand + " )q where refno is not null  " + conditon1 + " order by dateorder desc";
                        //commonquery = "select  q.*,z.AGENTNAME,z.AGENTCODE  from (SELECT a.refno,pr_name,pr_sex,pr_age ,a.PR_TPAID,hospname,pr_tpa,TPAZONE,x.FAMILYCARDTYPE,x.village,x.district,x.FAMILYTYPE,CONVERT(VARCHAR,DATETIME_NEW,103) + ' '+ RIGHT(CONVERT(VARCHAR,DATETIME_NEW,100),7) DATETIME ,CONVERT(VARCHAR,CONVERT(DATETIME,authorizedtime,101),103)+ ' '+ RIGHT(CONVERT(VARCHAR,CONVERT(DATETIME,authorizedtime,101),100),7) AUTHORIZEDTIME,CONVERT(varchar(6),DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 60), 2) timediff,(ROUND(CAST(( CAST(authorizedtime as DATETIME)-CAST(DATETIME_NEW AS DATETIME)) AS INT )*1440,3)) timediff1,'' timediff2,preauthstatus status, DATETIME_NEW dateorder,CONVERT(DATETIME,authorizedtime,101) dateorder1,'' VALID_TIME,'' TAT_V,CONVERT(varchar(6),DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 60), 2) TATI,TOTALAPPAMOUNT,(CASE WHEN CHARINDEX('Years',pr_age,1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1)='3' THEN '0' + REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1) ='0' THEN '0' END END END)agegroup,ps.PKG_CATEGORY from patientinfodetails a,tpadetails b left outer join PPN_PATADDINFO x on(b.refno=x.refno) ,hospdetails c  LEFT OUTER JOIN PACKAGE_SPECIALITY ps ON (c.PACKAGE_PRO=ps.PROCEDURECODE AND ps.ENTITYCODE=?) where a.refno=b.refno and a.refno=c.refno and tpacode=? " + rptCondition + condition + " " + dateSearchCommand + " )q LEFT OUTER JOIN PAYER_MEMBDEMOGRAPHIC z ON (z.memberid=q.PR_TPAID)  where refno is not null  " + conditon1 + " order by dateorder desc";
                        //commonquery = "select  q.*,z.AGENTNAME,z.AGENTCODE  from (SELECT a.refno,pr_name,pr_sex,pr_age ,a.PR_TPAID,hospname,pr_tpa,TPAZONE,x.FAMILYCARDTYPE,x.village,x.district,x.FAMILYTYPE,CONVERT(VARCHAR,DATETIME_NEW,103) + ' '+ RIGHT(CONVERT(VARCHAR,DATETIME_NEW,100),7) DATETIME ,CONVERT(VARCHAR,CONVERT(DATETIME,authorizedtime,101),103)+ ' '+ RIGHT(CONVERT(VARCHAR,CONVERT(DATETIME,authorizedtime,101),100),7) AUTHORIZEDTIME,CONVERT(varchar(6),DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 60), 2) timediff,(ROUND(CAST(( CAST(authorizedtime as DATETIME)-CAST(DATETIME_NEW AS DATETIME)) AS INT )*1440,3)) timediff1,'' timediff2,preauthstatus status, DATETIME_NEW dateorder,CONVERT(DATETIME,authorizedtime,101) dateorder1,'' VALID_TIME,'' TAT_V,CONVERT(varchar(6),DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 60), 2) TATI,TOTALAPPAMOUNT,(CASE WHEN CHARINDEX('Years',pr_age,1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1)='3' THEN '0' + REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1) ='0' THEN '0' END END END)agegroup from patientinfodetails a,tpadetails b,hospdetails c left outer join PPN_PATADDINFO x on(c.refno=x.refno) where a.refno=b.refno and a.refno=c.refno and tpacode=? and (LEN(c.CommiteAppFile)>2 and c.CommiteAppFile is not null) " + condition + " " + dateSearchCommand + " )q LEFT OUTER JOIN PAYER_MEMBDEMOGRAPHIC z ON (z.memberid=q.PR_TPAID)  where refno is not null  " + conditon1 + " order by dateorder desc";
                    }
                    break;

                case "HS":
                    break;
                case "I":
                    break;
                case "D":
                    break;
                case "C":
                    break;
                case "P":
                    break;
                case "B":
                    break;
            }
            cmd = new OleDbCommand(commonquery, conn);
            switch (entitytype)
            {
                case "T":
                    cmd.Parameters.AddWithValue("@psentitycode", entitycode); //added by Nithya on 15/04/2014 - followup tab
                    cmd.Parameters.AddWithValue("@ventitycode", entitycode);
                    break;
                case "H":
                    break;
                case "I":
                    break;
            }
            if (TpaCode.Length > 3)
            {
                cmd.Parameters.AddWithValue("@tpacode", TpaCode);
            }
            if (hospcode.Length > 3)
            {
                cmd.Parameters.AddWithValue("@hospcode", hospcode);
            }
            if (status.Length > 3)
            {
                cmd.Parameters.AddWithValue("@status", status);
            }
            if (tpazone.Length > 3)
            {
                cmd.Parameters.AddWithValue("@tpazone", tpazone);
            }
            if (Village.Length > 3)
            {
                cmd.Parameters.AddWithValue("@village", Village);
            }
            if (District.Length > 3)
            {
                cmd.Parameters.AddWithValue("@district", District);
            }

            if (CardType.Length > 3)
            {
                cmd.Parameters.AddWithValue("@cardtype", CardType);
            }

            if (FamilyType.Length > 3)
            {
                cmd.Parameters.AddWithValue("@Familytype", FamilyType);
            }

            if (Gender.Length > 3)
            {
                cmd.Parameters.AddWithValue("@vprsex", Gender);
            }
            if (TAT.Length > 3)
            {
                cmd.Parameters.AddWithValue("@str1", str1);
                cmd.Parameters.AddWithValue("@str2", str2);
            }
            if ((FromDate.Length == 10) && (ToDate.Length == 10))
            {
                if (timetype != "ST" && timetype != "AT")
                {
                    cmd.Parameters.AddWithValue("@fromparam", FromDate);
                    cmd.Parameters.AddWithValue("@tillparam", ToDate);

                    cmd.Parameters.AddWithValue("@fromparam1", FromDate);
                    cmd.Parameters.AddWithValue("@tillparam1", ToDate);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@fromparam", FromDate);
                    cmd.Parameters.AddWithValue("@tillparam", ToDate);
                }
            }
            if (Age1.Length > 0 && Age2.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vage1", Age1);
                cmd.Parameters.AddWithValue("@vage2", Age2);
            }
            if (AgentCode.Length > 3)
            {
                cmd.Parameters.AddWithValue("@agent", AgentCode);
            }
            if (DischargeType.Length > 3)
            {
                cmd.Parameters.AddWithValue("@DISCHARGE_TYPE", DischargeType);
            }
            //Added by Nithya on 15/04/2014
            if (category.Length > 3)
            {
                cmd.Parameters.AddWithValue("@category", category);
            }
            dataAdapter = new OleDbDataAdapter(cmd);
            globalDataTable = new DataTable();
            dataAdapter.Fill(globalDataTable);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
                cmd.Dispose();
            if (dataAdapter != null)
                dataAdapter.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return globalDataTable;
    }

    public DataTable SearchMISReportNew(string entitycode, string entitytype, string msssg, string str1, string str2, string tpazone, string Age1, string Age2, string TAT, string FamilyType, string CardType, string GroupID, string BranchZone, string BranchCode, string PolicyType, string Corporate, string MembType, string status, string Village, string District, string Gender, string TpaCode, string hospcode, string InsCode, string AgentCode, string FromDate, string ToDate, string ValidDate, string viewname, string reqtype, string timetype, string DischargeType, string category, string reportType)
    {

        DataTable globalDataTable = null;
        string condition = "";
        string conditon1 = "";

        OleDbCommand cmd = null;
        OleDbDataAdapter dataAdapter = null;

        try
        {
            string commonquery = "";
            string dateSearchCommand = "and CAST(DATETIME_NEW AS DATETIME) between CONVERT(DATE,'" + FromDate + "',103) and dateadd(day,1,CONVERT(DATE,'" + ToDate + "', 103))";   // ValidDate;



            switch (entitytype)
            {
                case "H":
                    break;

                case "T":

                    if (TpaCode.Length > 3)
                    {
                        condition += " AND PR_INSCOMP =? ";
                    }
                    if (hospcode.Length > 3)
                    {
                        condition += " AND  e.hospcode =? ";
                    }
                    if (status.Length > 3)
                    {
                        if (reqtype.Contains("Claims"))
                        {
                            condition += " and  CLAIMSTATUS =? ";
                        }
                        else
                        {
                            condition += " and  preauthstatus =? ";
                        }
                    }
                    if (tpazone.Length > 3)
                    {
                        condition += " AND TPAZONE =? ";
                    }
                    if (Village.Length > 3)
                    {
                        condition += " AND x.village =? ";
                    }

                    if (District.Length > 3)
                    {
                        condition += " AND x.district =?";
                    }

                    if (CardType.Length > 3)
                    {
                        condition += " AND x.FAMILYCARDTYPE =? ";
                    }

                    if (FamilyType.Length > 3)
                    {
                        condition += " AND x.FAMILYTYPE  =? ";
                    }
                    if (Gender.Length > 3)
                    {
                        condition += " AND pr_sex =? ";
                    }
                    if (TAT.Length > 3)
                    {
                        if (reqtype.Contains("Claims"))
                        {
                            condition += " and CAST( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME) AS INT)>=? and CAST( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME) AS INT)<? ";
                        }
                        else
                        {
                            condition += " and (cast(CAST(authorizedtime AS datetime)-cast(DATETIME_NEW as datetime) as INT)*24)>=? and (cast(CAST(authorizedtime AS datetime)-cast(DATETIME_NEW as datetime) as INT)*24)<? ";
                        }
                    }
                    if (Age1.Length > 0 && Age2.Length > 0)
                    {
                        conditon1 += " AND agegroup between ? and ? ";
                    }
                    if (AgentCode.Length > 3)
                    {
                        conditon1 += " AND z.AGENTCODE  =? ";
                    }
                    if (DischargeType.Length > 3)
                    {
                        conditon1 += " AND q.DISCHARGE_TYPE  =? ";
                    }

                    //Added by Nithya on 15/04/2014
                    if (category.Length > 3)
                    {
                        conditon1 += " and PKG_CATEGORY=? ";
                    }

                    string rptCondition = string.Empty;
                    if (reportType.ToLower() == "highend")
                    {
                        rptCondition = " and c.PACKAGE_PRO  in (select distinct  pd.PROCEDURE_DESCRIPTION from PACKAGEDESCRIPTION pd with(nolock) inner Join PayerPackageBuffer pb with(nolock) On pd.PROCEDURECODE=pb.ProcedureCode And pd.PAYERCODE=pb.EntityCode And isEnabled=1 And PolicyId=(select top 1 SCHEMEID from PAYER_HEALTHSCHEME with(nolock) where ENTITYCODE=pd.PAYERCODE order by TODATE desc) where isnull(pb.IsCommtAppReq,0) =1 and pd.PAYERCODE=a.TPACODE) ";
                    }

                    if (reqtype.Contains("Claims"))
                    {
                        //   commonquery = "select q.*,'' AGENTNAME   from (SELECT a.refno,pr_name,pr_sex,pr_age,a.PR_TPAID,hospname,pr_tpa,TPAZONE,x.FAMILYCARDTYPE,x.village,x.district,x.familytype,convert(varchar(10), claimsubtime,103)+' '+RIGHT(convert(varchar, claimsubtime,100),7) datetime ,convert(varchar(10), claimprotime,103)+' '+RIGHT(convert(varchar, claimprotime,100),7)AUTHORIZEDTIME,CONVERT(varchar(6),DATEDIFF(second,claimsubtime,claimprotime)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,claimsubtime,claimprotime) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,claimsubtime,claimprotime) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,claimsubtime,claimprotime) % 60), 2) timediff,(ROUND(CAST(( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME)) AS INT )*1440,3)) timediff1,round(CAST(( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME)) AS INT)*24,0) timediff2,claimstatus status, claimsubtime dateorder,claimprotime dateorder1,'' VALID_TIME,'' TAT_V,CONVERT(varchar(6),DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 60), 2) TATI,CLAIMAPPAMOUNT TOTALAPPAMOUNT,(CASE WHEN CHARINDEX('Years',pr_age,1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1)='3' THEN '0' + REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1) ='0' THEN '0' END END END)agegroup,ec.DISCHARGE_TYPE,ps.PKG_CATEGORY FROM patientinfodetails a with(nolock),tpadetails e with(nolock) LEFT OUTER JOIN  EXTENDED_CLAIMS EC with(nolock) ON e.REFNO=EC.REFNO AND HID=(SELECT MAX(HID) FROM EXTENDED_CLAIMS with(nolock) WHERE REFNO=EC.REFNO), TPACLAIMSINFO b left outer join PPN_PATADDINFO x with(nolock) on(b.refno=x.refno) ,hospdetails c with(nolock) LEFT OUTER JOIN PACKAGE_SPECIALITY ps with(nolock) ON (c.PACKAGE_PRO=ps.PROCEDURECODE AND ps.ENTITYCODE=?) WHERE a.refno=b.refno and a.refno=c.refno  and a.refno=e.refno and CLAIMSTATUS<>'UNSUBMITTED' and tpacode=? " + rptCondition + condition + " " + dateSearchCommand + " )q where refno is not null " + conditon1 + " order by dateorder desc";
                        //commonquery = "select q.*,z.AGENTNAME   from (SELECT a.refno,pr_name,pr_sex,pr_age,a.PR_TPAID,hospname,pr_tpa,TPAZONE,x.FAMILYCARDTYPE,x.village,x.district,x.familytype,convert(varchar(10), claimsubtime,103)+' '+RIGHT(convert(varchar, claimsubtime,100),7) datetime ,convert(varchar(10), claimprotime,103)+' '+RIGHT(convert(varchar, claimprotime,100),7)AUTHORIZEDTIME,CONVERT(varchar(6),DATEDIFF(second,claimsubtime,claimprotime)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,claimsubtime,claimprotime) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,claimsubtime,claimprotime) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,claimsubtime,claimprotime) % 60), 2) timediff,(ROUND(CAST(( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME)) AS INT )*1440,3)) timediff1,round(CAST(( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME)) AS INT)*24,0) timediff2,claimstatus status, claimsubtime dateorder,claimprotime dateorder1,'' VALID_TIME,'' TAT_V,CONVERT(varchar(6),DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 60), 2) TATI,CLAIMAPPAMOUNT TOTALAPPAMOUNT,(CASE WHEN CHARINDEX('Years',pr_age,1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1)='3' THEN '0' + REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1) ='0' THEN '0' END END END)agegroup,ec.DISCHARGE_TYPE,ps.PKG_CATEGORY FROM patientinfodetails a,tpadetails e LEFT OUTER JOIN  EXTENDED_CLAIMS EC ON e.REFNO=EC.REFNO AND HID=(SELECT MAX(HID) FROM EXTENDED_CLAIMS WHERE REFNO=EC.REFNO), TPACLAIMSINFO b left outer join PPN_PATADDINFO x on(b.refno=x.refno) ,hospdetails c LEFT OUTER JOIN PACKAGE_SPECIALITY ps ON (c.PACKAGE_PRO=ps.PROCEDURECODE AND ps.ENTITYCODE=?) WHERE a.refno=b.refno and a.refno=c.refno  and a.refno=e.refno and CLAIMSTATUS<>'UNSUBMITTED' and tpacode=? " + rptCondition + condition + " " + dateSearchCommand + " )q LEFT OUTER JOIN PAYER_MEMBDEMOGRAPHIC z ON (z.memberid=q.PR_TPAID) where refno is not null " + conditon1 + " order by dateorder desc";
                        //commonquery = "select q.*,z.AGENTNAME   from (SELECT a.refno,pr_name,pr_sex,pr_age,a.PR_TPAID,hospname,pr_tpa,TPAZONE,x.FAMILYCARDTYPE,x.village,x.district,x.familytype,convert(varchar(10), claimsubtime,103)+' '+RIGHT(convert(varchar, claimsubtime,100),7) datetime ,convert(varchar(10), claimprotime,103)+' '+RIGHT(convert(varchar, claimprotime,100),7)AUTHORIZEDTIME,CONVERT(varchar(6),DATEDIFF(second,claimsubtime,claimprotime)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,claimsubtime,claimprotime) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,claimsubtime,claimprotime) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,claimsubtime,claimprotime) % 60), 2) timediff,(ROUND(CAST(( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME)) AS INT )*1440,3)) timediff1,round(CAST(( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME)) AS INT)*24,0) timediff2,claimstatus status, claimsubtime dateorder,claimprotime dateorder1,'' VALID_TIME,'' TAT_V,CONVERT(varchar(6),DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 60), 2) TATI,CLAIMAPPAMOUNT TOTALAPPAMOUNT,(CASE WHEN CHARINDEX('Years',pr_age,1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1)='3' THEN '0' + REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1) ='0' THEN '0' END END END)agegroup,ec.DISCHARGE_TYPE FROM patientinfodetails a,tpadetails e LEFT OUTER JOIN  EXTENDED_CLAIMS EC ON e.REFNO=EC.REFNO AND HID=(SELECT MAX(HID) FROM EXTENDED_CLAIMS WHERE REFNO=EC.REFNO) ,hospdetails c, TPACLAIMSINFO b left outer join PPN_PATADDINFO x on(b.refno=x.refno) WHERE a.refno=b.refno and a.refno=c.refno  and a.refno=e.refno and CLAIMSTATUS<>'UNSUBMITTED' and tpacode=? and (LEN(c.CommiteAppFile)>2 and c.CommiteAppFile is not null) " + condition + " " + dateSearchCommand + " )q LEFT OUTER JOIN PAYER_MEMBDEMOGRAPHIC z ON (z.memberid=q.PR_TPAID) where refno is not null " + conditon1 + " order by dateorder desc";

                        rptCondition = rptCondition + " " + condition + " " + dateSearchCommand;
                        // It is commented by Raju at 9May2024
                        /*
                        commonquery = " select q.*,s.Total_Package,s.Total_Package-q.Final_App_Amt TNHSP_SHARE from( SELECT pr_name Patient_Name, TPAZONE Payer_Zone, m.hospname Hospital, AppAmount App_Amt, c.PACKAGE_PRO Package, FAMILY_CARD_NO Card_NO, a.PR_TPAID Patient_TPA_ID, a.refno Ref_No, PreauthStatus[Status], " +
                       " convert(varchar(10), claimprotime,103)+' '+RIGHT(convert(varchar, claimprotime,100),7) AuthoRizedTime,  CLAIMAPPAMOUNT Final_App_Amt, claimstatus Claim_Status, h.REFNO Highend_Ref_No, " +
                       " convert(varchar(10), h.PD_DATE,103)+' '+RIGHT(convert(varchar, h.PD_DATE,100),7)  PD_Approved_Date " +
                       " FROM patientinfodetails a with(nolock) " +
                       " inner join tpadetails e with(nolock) on e.REFNO = a.REFNO " +
                       " LEFT OUTER JOIN  EXTENDED_CLAIMS EC with(nolock) ON e.REFNO = EC.REFNO AND HID = (SELECT MAX(HID) FROM EXTENDED_CLAIMS with(nolock) WHERE REFNO = EC.REFNO) " +
                       " inner join TPACLAIMSINFO b with(nolock)   on b.REFNO = e.REFNO " +
                       " left outer join PPN_PATADDINFO x with(nolock) on(e.refno = x.refno) " +
                       " inner join hospdetails c with(nolock) on c.REFNO = a.REFNO " +
                       " LEFT OUTER JOIN PACKAGE_SPECIALITY ps with(nolock) ON(c.PACKAGE_PRO = ps.PROCEDURECODE AND ps.ENTITYCODE ='" + entitycode + "') " +
                       " inner join CMCHISTN.dbo.HIGHEND_DRAFT h with(nolock) on h.PR_TPAID = a.PR_TPAID " +
                       " inner join CMCHISTN.dbo.HIGHEND_COMMITTEE_MEETING c1 with(nolock) on c1.MEETING_HELDAT_NO = h.MEETING_HELDAT_NO and " +
                       " c1.COMMITTEE_MEETING_DATE = h.COMMITTEE_MEETING_DATE     and c1.PROCEDURENAME = h.PACKAGE_PRO " +
                       " inner join CMCHISTN.dbo.MASTERHOSPITAL m with(nolock) on m.HOSPCODE = h.HOSP_CODE " +
                       " left outer join CMCHISTN.dbo.tbl_enrolmentType e1 with(nolock) on e1.EnrolmentTypeID = h.EnrolmentType " +

                       " WHERE h.PD_DATE is not null and " +
                       " a.refno = c.refno  and a.refno = e.refno and CLAIMSTATUS<>'UNSUBMITTED' " +
                       " and c.PACKAGE_PRO  in (select distinct pd.PROCEDURE_DESCRIPTION from PACKAGEDESCRIPTION pd with(nolock) inner Join PayerPackageBuffer pb with(nolock) " +
                       " On pd.PROCEDURECODE = pb.ProcedureCode And pd.PAYERCODE = pb.EntityCode And isEnabled = 1 " +
                       " And PolicyId = (select top 1 SCHEMEID from PAYER_HEALTHSCHEME with(nolock) where ENTITYCODE = pd.PAYERCODE order by TODATE desc) where isnull(pb.IsCommtAppReq,0) = 1 and pd.PAYERCODE = a.TPACODE) " +
                       " " + rptCondition + " )q inner join HighEnd15Packages s on q.Package = s.PROCEDURE_NAME  where Hospital not like 'demo%' and  Ref_No is not null " + conditon1 + "  order by Ref_No desc";
                        */

                        commonquery = " select q.*,p.PaymentStatus,p.Confirmtime Paid_Date,p.Netpayble Paid_Amt,s.Total_Package,s.Total_Package-q.Final_App_Amt TNHSP_SHARE from( SELECT pr_name Patient_Name, TPAZONE Payer_Zone, m.hospname Hospital, AppAmount App_Amt, c.PACKAGE_PRO Package, FAMILY_CARD_NO Card_NO, a.PR_TPAID Patient_TPA_ID, a.refno Ref_No, PreauthStatus[Status], " +
                           " convert(varchar(10), claimprotime,103)+' '+RIGHT(convert(varchar, claimprotime,100),7) AuthoRizedTime,  CLAIMAPPAMOUNT Final_App_Amt, claimstatus Claim_Status, h.REFNO Highend_Ref_No, " +
                           " convert(varchar(10), h.PD_DATE,103)+' '+RIGHT(convert(varchar, h.PD_DATE,100),7)  PD_Approved_Date " +
                           " FROM patientinfodetails a with(nolock) " +
                           " inner join tpadetails e with(nolock) on e.REFNO = a.REFNO " +
                           " LEFT OUTER JOIN  EXTENDED_CLAIMS EC with(nolock) ON e.REFNO = EC.REFNO AND HID = (SELECT MAX(HID) FROM EXTENDED_CLAIMS with(nolock) WHERE REFNO = EC.REFNO) " +
                           " inner join TPACLAIMSINFO b with(nolock)   on b.REFNO = e.REFNO " +
                           " left outer join PPN_PATADDINFO x with(nolock) on(e.refno = x.refno) " +
                           " inner join hospdetails c with(nolock) on c.REFNO = a.REFNO " +
                           " LEFT OUTER JOIN PACKAGE_SPECIALITY ps with(nolock) ON(c.PACKAGE_PRO = ps.PROCEDURECODE AND ps.ENTITYCODE ='" + entitycode + "') " +
                           " inner join CMCHISTN.dbo.HIGHEND_DRAFT h with(nolock) on h.PR_TPAID = a.PR_TPAID " +
                           " inner join CMCHISTN.dbo.HIGHEND_COMMITTEE_MEETING c1 with(nolock) on c1.MEETING_HELDAT_NO = h.MEETING_HELDAT_NO and " +
                           " c1.COMMITTEE_MEETING_DATE = h.COMMITTEE_MEETING_DATE     and c1.PROCEDURENAME = h.PACKAGE_PRO " +
                           " inner join CMCHISTN.dbo.MASTERHOSPITAL m with(nolock) on m.HOSPCODE = h.HOSP_CODE " +
                           " left outer join CMCHISTN.dbo.tbl_enrolmentType e1 with(nolock) on e1.EnrolmentTypeID = h.EnrolmentType " +

                           " WHERE h.PD_DATE is not null and " +
                           " a.refno = c.refno  and a.refno = e.refno and CLAIMSTATUS<>'UNSUBMITTED' " +
                           " and c.PACKAGE_PRO  in (select distinct pd.PROCEDURE_DESCRIPTION from PACKAGEDESCRIPTION pd with(nolock) inner Join PayerPackageBuffer pb with(nolock) " +
                           " On pd.PROCEDURECODE = pb.ProcedureCode And pd.PAYERCODE = pb.EntityCode And isEnabled = 1 " +
                           " And PolicyId = (select top 1 SCHEMEID from PAYER_HEALTHSCHEME with(nolock) where ENTITYCODE = pd.PAYERCODE order by TODATE desc) where isnull(pb.IsCommtAppReq,0) = 1 and pd.PAYERCODE = a.TPACODE) " +
                           " " + rptCondition + " )q inner join HighEnd15Packages s on q.Package = s.PROCEDURE_NAME  " +
                           " left outer join PAYER_EFTDATA p  with(nolock)  on p.RefNo=q.Ref_No " +
                           " where  p.PAYMENTSTATUS='PAID' and   Hospital not like 'demo%' and  Ref_No is not null " + conditon1 + "  order by Ref_No desc";

                    }
                    else
                    {
                        //   commonquery = "select  q.*,'' AGENTNAME,'' AGENTCODE   from (SELECT a.refno,pr_name,pr_sex,pr_age ,a.PR_TPAID,hospname,pr_tpa,TPAZONE,x.FAMILYCARDTYPE,x.village,x.district,x.FAMILYTYPE,CONVERT(VARCHAR,DATETIME_NEW,103) + ' '+ RIGHT(CONVERT(VARCHAR,DATETIME_NEW,100),7) DATETIME ,CONVERT(VARCHAR,CONVERT(DATETIME,authorizedtime,101),103)+ ' '+ RIGHT(CONVERT(VARCHAR,CONVERT(DATETIME,authorizedtime,101),100),7) AUTHORIZEDTIME,CONVERT(varchar(6),DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 60), 2) timediff,(ROUND(CAST(( CAST(authorizedtime as DATETIME)-CAST(DATETIME_NEW AS DATETIME)) AS INT )*1440,3)) timediff1,'' timediff2,preauthstatus status, DATETIME_NEW dateorder,CONVERT(DATETIME,authorizedtime,101) dateorder1,'' VALID_TIME,'' TAT_V,CONVERT(varchar(6),DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 60), 2) TATI,TOTALAPPAMOUNT,(CASE WHEN CHARINDEX('Years',pr_age,1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1)='3' THEN '0' + REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1) ='0' THEN '0' END END END)agegroup,ps.PKG_CATEGORY from patientinfodetails a with(nolock),tpadetails b with(nolock) left outer join PPN_PATADDINFO x with(nolock) on(b.refno=x.refno) ,hospdetails c with(nolock)  LEFT OUTER JOIN PACKAGE_SPECIALITY ps with(nolock) ON (c.PACKAGE_PRO=ps.PROCEDURECODE AND ps.ENTITYCODE=?) where a.refno=b.refno and a.refno=c.refno and tpacode=? " + rptCondition + condition + " " + dateSearchCommand + " )q where refno is not null  " + conditon1 + " order by dateorder desc";
                        //commonquery = "select  q.*,z.AGENTNAME,z.AGENTCODE  from (SELECT a.refno,pr_name,pr_sex,pr_age ,a.PR_TPAID,hospname,pr_tpa,TPAZONE,x.FAMILYCARDTYPE,x.village,x.district,x.FAMILYTYPE,CONVERT(VARCHAR,DATETIME_NEW,103) + ' '+ RIGHT(CONVERT(VARCHAR,DATETIME_NEW,100),7) DATETIME ,CONVERT(VARCHAR,CONVERT(DATETIME,authorizedtime,101),103)+ ' '+ RIGHT(CONVERT(VARCHAR,CONVERT(DATETIME,authorizedtime,101),100),7) AUTHORIZEDTIME,CONVERT(varchar(6),DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 60), 2) timediff,(ROUND(CAST(( CAST(authorizedtime as DATETIME)-CAST(DATETIME_NEW AS DATETIME)) AS INT )*1440,3)) timediff1,'' timediff2,preauthstatus status, DATETIME_NEW dateorder,CONVERT(DATETIME,authorizedtime,101) dateorder1,'' VALID_TIME,'' TAT_V,CONVERT(varchar(6),DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 60), 2) TATI,TOTALAPPAMOUNT,(CASE WHEN CHARINDEX('Years',pr_age,1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1)='3' THEN '0' + REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1) ='0' THEN '0' END END END)agegroup,ps.PKG_CATEGORY from patientinfodetails a,tpadetails b left outer join PPN_PATADDINFO x on(b.refno=x.refno) ,hospdetails c  LEFT OUTER JOIN PACKAGE_SPECIALITY ps ON (c.PACKAGE_PRO=ps.PROCEDURECODE AND ps.ENTITYCODE=?) where a.refno=b.refno and a.refno=c.refno and tpacode=? " + rptCondition + condition + " " + dateSearchCommand + " )q LEFT OUTER JOIN PAYER_MEMBDEMOGRAPHIC z ON (z.memberid=q.PR_TPAID)  where refno is not null  " + conditon1 + " order by dateorder desc";
                        //commonquery = "select  q.*,z.AGENTNAME,z.AGENTCODE  from (SELECT a.refno,pr_name,pr_sex,pr_age ,a.PR_TPAID,hospname,pr_tpa,TPAZONE,x.FAMILYCARDTYPE,x.village,x.district,x.FAMILYTYPE,CONVERT(VARCHAR,DATETIME_NEW,103) + ' '+ RIGHT(CONVERT(VARCHAR,DATETIME_NEW,100),7) DATETIME ,CONVERT(VARCHAR,CONVERT(DATETIME,authorizedtime,101),103)+ ' '+ RIGHT(CONVERT(VARCHAR,CONVERT(DATETIME,authorizedtime,101),100),7) AUTHORIZEDTIME,CONVERT(varchar(6),DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 60), 2) timediff,(ROUND(CAST(( CAST(authorizedtime as DATETIME)-CAST(DATETIME_NEW AS DATETIME)) AS INT )*1440,3)) timediff1,'' timediff2,preauthstatus status, DATETIME_NEW dateorder,CONVERT(DATETIME,authorizedtime,101) dateorder1,'' VALID_TIME,'' TAT_V,CONVERT(varchar(6),DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 60), 2) TATI,TOTALAPPAMOUNT,(CASE WHEN CHARINDEX('Years',pr_age,1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1)='3' THEN '0' + REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1) ='0' THEN '0' END END END)agegroup from patientinfodetails a,tpadetails b,hospdetails c left outer join PPN_PATADDINFO x on(c.refno=x.refno) where a.refno=b.refno and a.refno=c.refno and tpacode=? and (LEN(c.CommiteAppFile)>2 and c.CommiteAppFile is not null) " + condition + " " + dateSearchCommand + " )q LEFT OUTER JOIN PAYER_MEMBDEMOGRAPHIC z ON (z.memberid=q.PR_TPAID)  where refno is not null  " + conditon1 + " order by dateorder desc";

                        rptCondition = rptCondition + " " + condition + " " + dateSearchCommand;

                        // It is commented by Raju at 9May2024
                        /*
                        commonquery = " select q.*, s.Total_Package,s.Total_Package-q.Final_App_Amt TNHSP_SHARE from( SELECT pr_name Patient_Name, TPAZONE Payer_Zone, m.hospname Hospital, AppAmount App_Amt, c.PACKAGE_PRO Package, FAMILY_CARD_NO Card_NO, a.PR_TPAID Patient_TPA_ID, a.refno Ref_No, PreauthStatus[Status], " +
                       " convert(varchar(10), AUTHORIZEDTIME_NEW,103)+' '+RIGHT(convert(varchar, AUTHORIZEDTIME_NEW,100),7) AuthoRizedTime,  TotalAppAmount Final_App_Amt, claimstatus Claim_Status, h.REFNO Highend_Ref_No, " +
                       " convert(varchar(10), h.PD_DATE,103)+' '+RIGHT(convert(varchar, h.PD_DATE,100),7)  PD_Approved_Date " +
                       " FROM patientinfodetails a with(nolock) " +
                       " inner join tpadetails e with(nolock) on e.REFNO = a.REFNO " +
                       " left outer join PPN_PATADDINFO x with(nolock) on(a.refno = x.refno) " +
                       " inner join hospdetails c with(nolock) on c.REFNO = a.REFNO " +
                       " LEFT OUTER JOIN PACKAGE_SPECIALITY ps with(nolock) ON(c.PACKAGE_PRO = ps.PROCEDURECODE AND ps.ENTITYCODE ='" + entitycode + "') " +
                       " inner join CMCHISTN.dbo.HIGHEND_DRAFT h with(nolock) on h.PR_TPAID = a.PR_TPAID " +
                       " inner join CMCHISTN.dbo.HIGHEND_COMMITTEE_MEETING c1 with(nolock) on c1.MEETING_HELDAT_NO = h.MEETING_HELDAT_NO and " +
                       " c1.COMMITTEE_MEETING_DATE = h.COMMITTEE_MEETING_DATE     and c1.PROCEDURENAME = h.PACKAGE_PRO " +
                       " inner join CMCHISTN.dbo.MASTERHOSPITAL m with(nolock) on m.HOSPCODE = h.HOSP_CODE " +
                       " left outer join CMCHISTN.dbo.tbl_enrolmentType e1 with(nolock) on e1.EnrolmentTypeID = h.EnrolmentType " +

                       " WHERE h.PD_DATE is not null and " +
                       " a.refno = c.refno  and a.refno = e.refno  " +
                       " and c.PACKAGE_PRO  in (select distinct pd.PROCEDURE_DESCRIPTION from PACKAGEDESCRIPTION pd with(nolock) inner Join PayerPackageBuffer pb with(nolock) " +
                       " On pd.PROCEDURECODE = pb.ProcedureCode And pd.PAYERCODE = pb.EntityCode And isEnabled = 1 " +
                       " And PolicyId = (select top 1 SCHEMEID from PAYER_HEALTHSCHEME with(nolock) where ENTITYCODE = pd.PAYERCODE order by TODATE desc) where isnull(pb.IsCommtAppReq,0) = 1 and pd.PAYERCODE = a.TPACODE) " +
                       " " + rptCondition + " )q inner join HighEnd15Packages s on q.Package = s.PROCEDURE_NAME  where Hospital not like 'demo%' and  Ref_No is not null " + conditon1 + "  order by Ref_No desc";
                      */
                        commonquery = " select q.*,p.PaymentStatus,p.Confirmtime Paid_Date,p.Netpayble Paid_Amt, s.Total_Package,s.Total_Package-q.Final_App_Amt TNHSP_SHARE from( SELECT pr_name Patient_Name, TPAZONE Payer_Zone, m.hospname Hospital, AppAmount App_Amt, c.PACKAGE_PRO Package, FAMILY_CARD_NO Card_NO, a.PR_TPAID Patient_TPA_ID, a.refno Ref_No, PreauthStatus[Status], " +
                         " convert(varchar(10), AUTHORIZEDTIME_NEW,103)+' '+RIGHT(convert(varchar, AUTHORIZEDTIME_NEW,100),7) AuthoRizedTime,  TotalAppAmount Final_App_Amt, claimstatus Claim_Status, h.REFNO Highend_Ref_No, " +
                         " convert(varchar(10), h.PD_DATE,103)+' '+RIGHT(convert(varchar, h.PD_DATE,100),7)  PD_Approved_Date " +
                         " FROM patientinfodetails a with(nolock) " +
                         " inner join tpadetails e with(nolock) on e.REFNO = a.REFNO " +
                         " left outer join PPN_PATADDINFO x with(nolock) on(a.refno = x.refno) " +
                         " inner join hospdetails c with(nolock) on c.REFNO = a.REFNO " +
                         " LEFT OUTER JOIN PACKAGE_SPECIALITY ps with(nolock) ON(c.PACKAGE_PRO = ps.PROCEDURECODE AND ps.ENTITYCODE ='" + entitycode + "') " +
                         " inner join CMCHISTN.dbo.HIGHEND_DRAFT h with(nolock) on h.PR_TPAID = a.PR_TPAID " +
                         " inner join CMCHISTN.dbo.HIGHEND_COMMITTEE_MEETING c1 with(nolock) on c1.MEETING_HELDAT_NO = h.MEETING_HELDAT_NO and " +
                         " c1.COMMITTEE_MEETING_DATE = h.COMMITTEE_MEETING_DATE     and c1.PROCEDURENAME = h.PACKAGE_PRO " +
                         " inner join CMCHISTN.dbo.MASTERHOSPITAL m with(nolock) on m.HOSPCODE = h.HOSP_CODE " +
                         " left outer join CMCHISTN.dbo.tbl_enrolmentType e1 with(nolock) on e1.EnrolmentTypeID = h.EnrolmentType " +

                         " WHERE h.PD_DATE is not null and " +
                         " a.refno = c.refno  and a.refno = e.refno  " +
                         " and c.PACKAGE_PRO  in (select distinct pd.PROCEDURE_DESCRIPTION from PACKAGEDESCRIPTION pd with(nolock) inner Join PayerPackageBuffer pb with(nolock) " +
                         " On pd.PROCEDURECODE = pb.ProcedureCode And pd.PAYERCODE = pb.EntityCode And isEnabled = 1 " +
                         " And PolicyId = (select top 1 SCHEMEID from PAYER_HEALTHSCHEME with(nolock) where ENTITYCODE = pd.PAYERCODE order by TODATE desc) where isnull(pb.IsCommtAppReq,0) = 1 and pd.PAYERCODE = a.TPACODE) " +
                         " " + rptCondition + " )q inner join HighEnd15Packages s on q.Package = s.PROCEDURE_NAME  " +
                         " left outer join PAYER_EFTDATA p  with(nolock)  on p.RefNo=q.Ref_No " +
                         " where  p.PAYMENTSTATUS='PAID' and   Hospital not like 'demo%' and  Ref_No is not null " + conditon1 + "  order by Ref_No desc";


                    }

                    break;

                case "HS":
                    break;
                case "I":
                    break;
                case "D":
                    break;
                case "C":
                    break;
                case "P":
                    break;
                case "B":
                    break;
            }

            cmd = new OleDbCommand(commonquery, conn);
            cmd.CommandTimeout = 1000;
            /*
            switch (entitytype)
            {
                case "T":
                    cmd.Parameters.AddWithValue("@psentitycode", entitycode); //added by Nithya on 15/04/2014 - followup tab
                    cmd.Parameters.AddWithValue("@ventitycode", entitycode);
                    break;
                case "H":
                    break;
                case "I":
                    break;
            } 
            if (TpaCode.Length > 3)
            {
                cmd.Parameters.AddWithValue("@tpacode", TpaCode);
            }*/
            if (hospcode.Length > 3)
            {
                cmd.Parameters.AddWithValue("@hospcode", hospcode);
            }
            if (status.Length > 3)
            {
                cmd.Parameters.AddWithValue("@status", status);
            }
            if (tpazone.Length > 3)
            {
                cmd.Parameters.AddWithValue("@tpazone", tpazone);
            }
            if (Village.Length > 3)
            {
                cmd.Parameters.AddWithValue("@village", Village);
            }
            if (District.Length > 3)
            {
                cmd.Parameters.AddWithValue("@district", District);
            }

            if (CardType.Length > 3)
            {
                cmd.Parameters.AddWithValue("@cardtype", CardType);
            }

            if (FamilyType.Length > 3)
            {
                cmd.Parameters.AddWithValue("@Familytype", FamilyType);
            }

            if (Gender.Length > 3)
            {
                cmd.Parameters.AddWithValue("@vprsex", Gender);
            }
            if (TAT.Length > 3)
            {
                cmd.Parameters.AddWithValue("@str1", str1);
                cmd.Parameters.AddWithValue("@str2", str2);
            }
            /*
            if ((FromDate.Length == 10) && (ToDate.Length == 10))
            {
                if (timetype != "ST" && timetype != "AT")
                {
                    cmd.Parameters.AddWithValue("@fromparam", FromDate);
                    cmd.Parameters.AddWithValue("@tillparam", ToDate);

                    cmd.Parameters.AddWithValue("@fromparam1", FromDate);
                    cmd.Parameters.AddWithValue("@tillparam1", ToDate);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@fromparam", FromDate);
                    cmd.Parameters.AddWithValue("@tillparam", ToDate);
                }
            }*/
            if (Age1.Length > 0 && Age2.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vage1", Age1);
                cmd.Parameters.AddWithValue("@vage2", Age2);
            }
            if (AgentCode.Length > 3)
            {
                cmd.Parameters.AddWithValue("@agent", AgentCode);
            }
            if (DischargeType.Length > 3)
            {
                cmd.Parameters.AddWithValue("@DISCHARGE_TYPE", DischargeType);
            }
            //Added by Nithya on 15/04/2014
            if (category.Length > 3)
            {
                cmd.Parameters.AddWithValue("@category", category);
            }
            dataAdapter = new OleDbDataAdapter(cmd);
            globalDataTable = new DataTable();
            dataAdapter.Fill(globalDataTable);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
                cmd.Dispose();
            if (dataAdapter != null)
                dataAdapter.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return globalDataTable;
    }

    public DataTable ExpandMIS(string entitycode, string entitytype, string msssg, string str1, string str2, string tpazone, string Age1, string Age2, string TAT, string FamilyType, string CardType, string GroupID, string BranchZone, string BranchCode, string PolicyType, string Corporate, string MembType, string status, string Village, string District, string Gender, string TpaCode, string hospcode, string InsCode, string AgentCode, string FromDate, string ToDate, string ValidDate, string viewname, string reqtype, string timetype, string category, string reportType)
    {
        DataTable globalDataTable = null;
        string condition = "";
        string condition1 = "";
        OleDbCommand cmd = null;
        OleDbDataAdapter dataAdapter = null;
        String str = "";    //shyjith
        string strPar = "";
        //string str1 = "";
        //string str2 = "";
        try
        {
            //string tatbetween = msssg;
            //char[] splitter = { '-' };
            //string[] arInfo = tatbetween.Split(splitter);
            //for (int x = 0; x < arInfo.Length; x++)
            //{
            //    str1 = arInfo[0].ToString();
            //    str2 = arInfo[1].ToString();
            //}
            string commonquery = "";
            string dateSearchCommand = ValidDate;
            switch (entitytype)
            {
                case "H":
                    if (TpaCode.Length > 3)
                    {
                        condition += " AND tpacode =? ";
                    }
                    if (status.Length > 3)
                    {
                        if (reqtype.Contains("Claims"))
                        {
                            condition += " AND e.CLAIMSTATUS =?";
                        }
                        else
                        {
                            condition += " AND preauthstatus =?";
                        }
                    }
                    if (tpazone.Length > 3)
                    {
                        condition += " AND TPAZONE =?";
                    }

                    if (Gender.Length > 3)
                    {
                        condition += " AND pr_sex =? ";
                    }
                    if (TAT.Length > 3)
                    {
                        if (reqtype.Contains("Claims"))
                        {
                            condition += " and CAST( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME) AS INT)>=? and CAST( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME) AS INT)<? ";
                        }
                        else
                        {
                            condition += " and (cast(CAST(authorizedtime AS datetime)-cast(DATETIME_NEW as datetime) as INT)*24)>=? and (cast(CAST(authorizedtime AS datetime)-cast(DATETIME_NEW as datetime) as INT)*24)<? ";
                        }
                    }
                    if (Age1.Length > 3 && Age2.Length > 3)
                    {
                        condition1 += " AND agegroup between ? and ? ";
                    }
                    if (reqtype.Contains("Claims"))//need to check
                    {
                        commonquery = "SELECT dateorder,refno,pr_name,pr_sex,PR_AGE,pr_tpa,TPAZONE,pr_corp,adate,ddate,datetime,AUTHORIZEDTIME,TIMEDIFF,STATUS,TATI,TOTALAPPAMOUNT,pr_polno,POLTYPE,PREAUTHAMT,billamt,'' fstsubtime,hospcode,''hospadd,pr_add,ip_opno,PDIAGNOSIS1,agegroup,DRAFT_CREATION_TIME,VID,CLAIM_REMARKS  FROM( SELECT a.refno,pr_name,pr_sex,PR_AGE, pr_tpa,hospname,TPAZONE,adate,ddate,convert(VARCHAR, claimsubtime,103)+' '+RIGHT(convert(VARCHAR, claimsubtime,100),7) datetime ,convert(VARCHAR, claimprotime,103)+' '+RIGHT(convert(VARCHAR, claimprotime,100),7) authorizedtime ,CONVERT(varchar(6),DATEDIFF(second,claimsubtime,claimprotime)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,claimsubtime,claimprotime) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,claimsubtime,claimprotime) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,claimsubtime,claimprotime) % 60), 2) timediff,(ROUND(CAST(( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME)) AS INT )*1440,3)) timediff1,round(CAST(( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME)) AS INT),0) timediff2,claimstatus status,claimsubtime dateorder,claimprotime dateorder1,CONVERT(varchar(6),DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 60), 2) TATI,CLAIMAPPAMOUNT TOTALAPPAMOUNT,pr_polno,pr_poltype poltype,TOTALAPPAMOUNT Preauthamt,'' billamt,pr_add,TPACODE,ip_opno,PDIAGNOSIS1,hospcode,pr_corp,(CASE WHEN CHARINDEX('Years',pr_age,1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1)='3' THEN '0' + REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1) ='0' THEN '0' END END END)agegroup,CG.VID,e.CLAIM_REMARKS,convert(VARCHAR, CAST(  PD.SUBMIT_DATE AS DATETIME),103)+' '+RIGHT(convert(VARCHAR, CAST(  PD.SUBMIT_DATE AS DATETIME),100),7) DRAFT_CREATION_TIME  FROM PATIENTINFODETAILS a,TPADETAILS e LEFT OUTER JOIN (SELECT X.REFNO,x.VID FROM CGHS_CLAIM_VALID X WHERE HID=(SELECT MAX(HID)HID FROM CGHS_CLAIM_VALID where REFNO=x.REFNO)) CG ON CG.REFNO=e.REFNO LEFT OUTER JOIN PREAUTH_DRAFT PD ON PD.REFNO=e.REFNO,HOSPDETAILS c,TPACLAIMSINFO b,PATIENTMEDIDETAIL d WHERE a.refno=b.refno AND a.refno=c.refno  AND a.refno=e.refno AND a.refno=d.refno AND CLAIMSTATUS<>'UNSUBMITTED' AND hospcode=? " + condition + " " + dateSearchCommand + "  )r1 where refno is not null  " + condition1 + " ";
                    }
                    else
                    {
                        commonquery = "SELECT dateorder,refno,pr_name,pr_sex,PR_AGE,pr_tpa,TPAZONE,pr_corp,adate,ddate,convert(VARCHAR, CAST(  DATETIME AS DATETIME),103)+' '+RIGHT(convert(VARCHAR, CAST(  DATETIME AS DATETIME),100),7) DATETIME,convert(VARCHAR,CAST( authorizedtime AS DATETIME),103)+' '+RIGHT(convert(VARCHAR,CAST(  authorizedtime AS DATETIME),100),7) AUTHORIZEDTIME,TIMEDIFF,STATUS,TATI,TOTALAPPAMOUNT,pr_polno,POLTYPE,billamt,fstsubtime,hospcode,''hospadd,pr_add,ip_opno,PDIAGNOSIS1,DRAFT_CREATION_TIME,VID,CLAIM_REMARKS  FROM( SELECT c.*,d.fstsubtime fstsubtime FROM (SELECT a.refno,pr_name,pr_sex,PR_AGE, pr_tpa,hospname ,TPAZONE,pr_corp,adate,ddate,DATETIME1 DATETIME ,authorizedtime AUTHORIZEDTIME ,CONVERT(varchar(6),DATEDIFF(second,CONVERT(DATETIME,DATETIME1,101),CONVERT(DATETIME,authorizedtime,101))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CONVERT(DATETIME,authorizedtime,101),claimsubtime) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CONVERT(DATETIME,DATETIME1,101),CONVERT(DATETIME,authorizedtime,101)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CONVERT(DATETIME,DATETIME1,101),CONVERT(DATETIME,authorizedtime,101)) % 60), 2) timediff,(ROUND(CAST(( CAST(authorizedtime as DATETIME)-CAST(DATETIME1 AS DATETIME)) AS INT )*1440,3)) timediff1,'' timediff2,preauthstatus status,CONVERT(DATETIME,DATETIME1,101)dateorder,CONVERT(DATETIME,authorizedtime,101) dateorder1,CONVERT(varchar(6),DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 60), 2) TATI,TOTALAPPAMOUNT,pr_polno,pr_poltype poltype,treatmentcost billamt,pr_add,TPACODE,ip_opno,PDIAGNOSIS1,hospcode,(CASE WHEN CHARINDEX('Years',pr_age,1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1)='3' THEN '0' + REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1) ='0' THEN '0' END END END)agegroup,VALIDATED_BY VID,b.CLAIM_REMARKS,convert(VARCHAR, CAST(  PD.SUBMIT_DATE AS DATETIME),103)+' '+RIGHT(convert(VARCHAR, CAST(  PD.SUBMIT_DATE AS DATETIME),100),7) DRAFT_CREATION_TIME FROM PATIENTINFODETAILS a,TPADETAILS b LEFT OUTER JOIN PREAUTH_DRAFT PD ON PD.REFNO=b.REFNO,HOSPDETAILS c,PATIENTMEDIDETAIL d WHERE a.refno=b.refno AND a.refno=c.refno AND a.refno=d.refno  AND a.refno IS NOT NULL AND hospcode=? " + condition + " " + dateSearchCommand + ")c LEFT OUTER JOIN(SELECT refno, DATETIME1 fstsubtime FROM HISTORYTABLE WHERE historyid='1')d ON(c.refno=d.refno) where c.refno is not null  " + condition1 + "   )r1 ORDER BY dateorder DESC ";
                    }
                    break;

                case "T":
                    if (TpaCode.Length > 3)
                    {
                        condition += " AND PR_INSCOMP=?";
                    }
                    if (hospcode.Length > 3)
                    {
                        condition += " AND hospcode=?";
                    }
                    if (status.Length > 3)
                    {
                        if (reqtype.Contains("Claims"))
                        {
                            condition += " AND e.CLAIMSTATUS =?";
                        }
                        else
                        {
                            condition += " AND preauthstatus =?";
                        }
                    }
                    if (tpazone.Length > 3)
                    {
                        condition += " AND TPAZONE =? ";
                    }

                    if (Village.Length > 3)
                    {
                        condition += " AND village =?";
                    }

                    if (District.Length > 3)
                    {
                        condition += " AND district =? ";
                    }

                    if (CardType.Length > 3)
                    {
                        condition += " AND FAMILYCARDTYPE =? ";
                    }

                    if (FamilyType.Length > 3)
                    {
                        condition += " AND FAMILYTYPE = ?";
                    }
                    if (Gender.Length > 3)
                    {
                        condition += " AND pr_sex =?";
                    }
                    if (TAT.Length > 3)
                    {
                        if (reqtype.Contains("Claims"))
                        {
                            if (timetype.Equals("FST"))
                            {
                                condition += " and CAST( CAST(e.claimprotime as DATETIME)-CAST(ch.claimsubtime AS DATETIME) AS INT)>=? and CAST( CAST(e.claimprotime as DATETIME)-CAST(ch.claimsubtime AS DATETIME) AS INT)<? ";
                                str = " AND ( ISNULL(CAST(SUBSTRING(TATI ,0,2)as int)+1,0) BETWEEN ISNULL(cast(DELAYSTARTRANGE AS INT),0) AND ISNULL(cast(NEXT_TS_START AS INT),1000) "; //sj

                            }
                            else
                            {
                                condition += " and CAST( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME) AS INT)>=? and CAST( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME) AS INT)<? ";
                                str = " AND ( ISNULL(CAST(SUBSTRING(TATI ,0,2)as int)+1,0) BETWEEN ISNULL(cast(DELAYSTARTRANGE AS INT),0) AND ISNULL(cast(NEXT_TS_START AS INT),1000) "; //sj
                            }
                        }
                        else
                        {
                            condition += " and (cast(CAST(authorizedtime AS datetime)-cast(DATETIME_NEW as datetime) as INT)*24)>=? and (cast(CAST(authorizedtime AS datetime)-cast(DATETIME_NEW as datetime) as INT)*24)<? ";
                        }
                    }
                    if (Age1.Length > 3 && Age2.Length > 3)
                    {
                        condition1 += " AND agegroup between ? and ? ";
                    }
                    if (AgentCode.Length > 3)
                    {
                        condition1 += " AND z.AGENTCODE  = ? ";
                    }
                    if (msssg.Equals("Select Claims TAT") || msssg.Equals("0-7"))
                    {
                        msssg = "0";
                        strPar = "";
                    }
                    else
                    {
                        strPar = ")";
                        msssg = " SUBSTRING(TATI ,0,2) ";
                    }

                    //Added by Nithya on 15/04/2014
                    if (category.Length > 3)
                    {
                        condition1 += " and PKG_CATEGORY=? ";
                    }
                    string rptCondition = string.Empty;
                    if (reportType.ToLower() == "highend")
                    {
                        rptCondition = " and (LEN(c.CommiteAppFile)>2 and c.CommiteAppFile is not null) and PACKAGE_PRO  in (select distinct  pd.PROCEDURE_DESCRIPTION from PACKAGEDESCRIPTION pd inner Join PayerPackageBuffer pb On pd.PROCEDURECODE=pb.ProcedureCode And pd.PAYERCODE=pb.EntityCode And isEnabled=1 And PolicyId=(select top 1 SCHEMEID from PAYER_HEALTHSCHEME where ENTITYCODE=pd.PAYERCODE order by TODATE desc) where isnull(pb.IsCommtAppReq,0) =1 and pd.PAYERCODE=TPACODE) ";
                    }

                    if (reqtype.Contains("Claims"))
                    {
                        if ((entitycode.Contains("CGHS")) || (entitycode.Contains("ECHS")))
                        {
                            commonquery = "SELECT a.*,CONVERT(VARCHAR,b.CLAIMSUBTIME,103)+' '+RIGHT(CONVERT(VARCHAR,b.CLAIMSUBTIME,100),7)FirstDATE,''hospadd FROM ( SELECT a.refno,pr_name,hospname,pr_tpa,TPAZONE,pr_corp,adate,ddate,CONVERT(VARCHAR,CLAIMSUBTIME,103)+' '+RIGHT(CONVERT(VARCHAR,CLAIMSUBTIME,100),7) DATETIME ,CONVERT(VARCHAR,claimprotime,103)+' '+RIGHT(CONVERT(VARCHAR,claimprotime,100),7) AUTHORIZEDTIME,CONVERT(varchar(6),DATEDIFF(second,claimsubtime,claimprotime)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,claimsubtime,claimprotime) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,claimsubtime,claimprotime) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,claimsubtime,claimprotime) % 60), 2) timediff,(ROUND(CAST(( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME)) AS INT )*1440,3)) timediff1,round(CAST(( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME)) AS INT),0) timediff2,claimstatus status, claimsubtime dateorder,claimprotime dateorder1,CONVERT(VARCHAR,b.VTIME,103)+' '+RIGHT(CONVERT(VARCHAR,b.VTIME,100),7) VALID_TIME,b.vtime dateorder2 ,CONVERT(varchar(6),DATEDIFF(second,b.vtime,claimsubtime)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,b.vtime,claimsubtime) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,b.vtime,claimsubtime) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,b.vtime,claimsubtime) % 60), 2) TAT_V,CONVERT(varchar(6),DATEDIFF(second,claimsubtime,CONVERT(DATETIME,c.DISCHARGEDATE,103))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,claimsubtime,CONVERT(DATETIME,c.DISCHARGEDATE,103)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,claimsubtime,CONVERT(DATETIME,c.DISCHARGEDATE,103)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,claimsubtime,CONVERT(DATETIME,c.DISCHARGEDATE,103)) % 60), 2) TATI,CLAIMAPPAMOUNT TOTALAPPAMOUNT,b.VREMARKS Validator_remarks,(CASE WHEN claimrespstatus  IS  NULL THEN ''  ELSE claim_remarks END)payer_remarks,vid,pr_add,ip_opno,PDIAGNOSIS1,(CASE WHEN CHARINDEX('Years',pr_age,1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1)='3' THEN '0' + REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1) ='0' THEN '0' END END END)agegroup FROM " + viewname + " a LEFT OUTER JOIN CGHS_CLAIM_VALID b ON (a.REFNO=b.REFNO AND a.CLAIM_HIST_TABLE_SZ=b.HID) LEFT OUTER JOIN  TPACLAIMSINFO c ON(c.REFNO=a.refno)WHERE CLAIMSTATUS<>'UNSUBMITTED' " + condition + " " + dateSearchCommand + ")a ,CLAIMSHISTORYTABLE b WHERE a.REFNO=b.REFNO AND b.historyid='1' and  a.refno is not null " + condition1 + " ORDER BY dateorder DESC ";
                        }
                        else
                        {
                            if (timetype.Equals("FST"))
                            {
                                // commonquery = "SELECT  dateorder,refno,pr_name,pr_sex,PR_AGE,TPAZONE,hospname,hospadd,city,TREATDOCTOR ,PATIENTID , ip_opno,MEMBCATEGORY,PR_INSCOMP,pr_corp,EMPLOYER_VILLAGE ,EMPLOYER_TALUK ,EMPLOYER_DISTRICT,pr_polno,PR_TPAID,POLTYPE,PREM_RECIEPTNO,pr_add,village,district,FAMILYCARDTYPE,familytype,agentname,EMPLOYEENAME ,RELATION ,EMP_OCCUPATION ,adate,ddate,ROOMTYPE,(CONVERT(VARCHAR,cast(fstsubtime as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,CAST( fstsubtime as datetime),100),7)) fstsubtime,datetime,(CONVERT(VARCHAR,cast(AUTHORIZEDTIME as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,CAST( AUTHORIZEDTIME as datetime),100),7)) AUTHORIZEDTIME,TIMEDIFF,STATUS,TATI,hospcode,ADAILMENT ,PDIAGNOSIS1,ProposedLineTreatment,PACKAGE_PRO,PACKAGE_RATE,PREAUTHAMT,billamt,BILLTOT,APVR_AMT,(CASE CMO_AMT when NULL then NULL else (CMO_AMT - APVR_AMT) end ) CMODIFF_AMT,CMO_AMT,(CASE CLAIMHEAD_AMT when NULL then NULL else (CLAIMHEAD_AMT - APVR_AMT) end )CLAIMHEADDIFF_AMT,CLAIMHEAD_AMT,TOTALAPPAMOUNT ,  DELAYSTARTRANGE ,PENALTY ,(TOTALAPPAMOUNT * (PENALTY / 100)) PENALTYAMT  ,(TOTALAPPAMOUNT - (TOTALAPPAMOUNT * (PENALTY / 100))) NETPAYAMT  ,REMARKS FROM(SELECT k.*, g.*,h.hospadd,h.city,''fstsubtime,z.agentcode,z.agentname FROM (SELECT ex.APVR_AMT,ex.CMO_AMT,ex.CLAIMHEAD_AMT,x.district,x.FAMILYCARDTYPE,x.village,x.familytype,a.refno,PR_TPAID,pr_name,mc.INSCOMPNAME PR_INSCOMP,pr_sex,PR_AGE,hospname,hospcode,TPAZONE,pr_corp,adate,DDATE,CONVERT(VARCHAR,ch.CLAIMSUBTIME,103)+' '+RIGHT(CONVERT(VARCHAR,ch.CLAIMSUBTIME,100),7) DATETIME ,e.CLAIMPROTIME AUTHORIZEDTIME,CONVERT(varchar(6),DATEDIFF(second,ch.CLAIMSUBTIME,e.CLAIMPROTIME)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,ch.CLAIMSUBTIME,e.CLAIMPROTIME) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,ch.CLAIMSUBTIME,e.CLAIMPROTIME) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,ch.CLAIMSUBTIME,e.CLAIMPROTIME) % 60), 2) timediff,(ROUND(CAST(( CAST(e.CLAIMPROTIME as DATETIME)-CAST(ch.CLAIMSUBTIME AS DATETIME)) AS INT )*1440,3)) timediff1,round(CAST(( CAST(e.CLAIMPROTIME as DATETIME)-CAST(ch.CLAIMSUBTIME AS DATETIME)) AS INT),0) timediff2,e.CLAIMSTATUS status, ch.CLAIMSUBTIME dateorder,e.CLAIMPROTIME dateorder1,'' VALID_TIME,'' TAT_V,CONVERT(varchar(6),DATEDIFF(second,ch.CLAIMSUBTIME,CONVERT(DATETIME,b.DISCHARGEDATE,103))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,ch.CLAIMSUBTIME,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,ch.CLAIMSUBTIME,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,ch.CLAIMSUBTIME,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 60), 2) TATI,e.CLAIMAPPAMOUNT TOTALAPPAMOUNT,pr_polno,pr_poltype poltype,TOTALAPPAMOUNT Preauthamt,'' billamt,pr_add,TPACODE,ip_opno,PDIAGNOSIS1,(CASE WHEN CHARINDEX('Years',pr_age,1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1)='3' THEN '0' + REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1) ='0' THEN '0' END END END)agegroup ,SUBSTRING(A.RELATION,CHARINDEX('|',A.RELATION)+1,30) RELATION ,C.ROOMTYPE ,C.ROOMRENT ,x.MEMBCATEGORY ,x.PREM_RECIEPTNO ,x.EMP_OCCUPATION ,x.EMPLOYER_VILLAGE ,x.EMPLOYER_TALUK ,x.EMPLOYER_DISTRICT, ((CASE d.INVESTIGATION when NULL then '' else 'Investigations: ' + d.INVESTIGATION + '; ' end)  +  (CASE d.INTENSIVECARE when NULL then '' else 'Intensive Care: ' + d.INTENSIVECARE + '; ' end)   +   (CASE d.MEDICALMANGEMENT when NULL then '' else 'Medical Management: ' + d.MEDICALMANGEMENT + '; ' end) + (CASE d.SURGICALMANAGEMENT when NULL then '' ELSE 'Surgical Management: ' + d.SURGICALMANAGEMENT + '; ' end )   +  (CASE d.PROPOSEDOTHERS when NULL then '' else 'Other Treatments: ' + d.PROPOSEDOTHERS + ';' end) ) ProposedLineTreatment,e.REMARKS,c.PACKAGE_PRO,c.PACKAGE_RATE ,a.EMPLOYEENAME ,d.ADAILMENT ,c.TREATDOCTOR ,c.PATIENTID,ex.BILLTOT FROM PATIENTINFODETAILS a LEFT OUTER JOIN MASTERINSURANCECOMPANY mc ON(mc.INSCOMPCODE=a.PR_INSCOMP) left outer join CLAIMSHISTORYTABLE ch on(a.REFNO=ch.REFNO and HISTORYID='1') ,TPADETAILS e,HOSPDETAILS c,EXTENDED_CLAIMS ex,TPACLAIMSINFO b,PATIENTMEDIDETAIL d LEFT OUTER JOIN PPN_PATADDINFO x ON(d.refno=x.refno)  WHERE  a.refno=b.refno AND a.refno=c.refno  AND a.refno=e.refno AND a.refno=d.refno AND a.refno=ex.refno AND c.CLAIM_HIST_TABLE_SZ=ex.HID AND TPACODE=?                            " + condition + " " + dateSearchCommand + ")g  LEFT OUTER JOIN(SELECT hospcode,(CAST(hno as varchar) + ' ' + CAST(street as varchar) + ' ' + CAST(loc as varchar) + ' ' + CAST(areacode as varchar))hospadd,LOC city FROM MASTERHOSPITAL)h ON (g.hospcode=h.hospcode) LEFT OUTER JOIN PAYER_MEMBDEMOGRAPHIC z ON (z.memberid=g.PR_TPAID)  LEFT OUTER JOIN( SELECT * FROM(  select   p.DELAYSTARTRANGE DELAYSTARTRANGE,CAST(p.PENALTY as int)PENALTY,q.DEL NEXT_TS_START from(select  b.DELAYSTARTRANGE,b.ENTITYCODE,b.POLICYID,b.PENALTY,b.rank,ROW_NUMBER()over(order by b.rank) row from(SELECT  DELAYSTARTRANGE ,ENTITYCODE,POLICYID,PENALTY,RANK() OVER (ORDER BY DELAYSTARTRANGE) rank  FROM MASTERPENALTY)b)p,(select  a.DEL,a.ENTITYCODE,a.POLICYID,a.PENALTY,a.rank ,ROW_NUMBER()over(order by a.rank) row from(SELECT  DELAYSTARTRANGE DEL,ENTITYCODE,POLICYID,PENALTY,RANK() OVER (ORDER BY DELAYSTARTRANGE) rank,row_number() OVER (ORDER BY DELAYSTARTRANGE)row1   FROM MASTERPENALTY)a where a.row1>1 )q where p.row =q.row and p.ENTITYCODE=? AND p.POLICYID='0' )r)k ON  (k.DELAYSTARTRANGE < CAST( " + msssg + " as int)+ 1)  WHERE refno IS NOT NULL " + str + condition1 + strPar + " )ss ORDER BY dateorder DESC";
                                //commonquery = "SELECT  dateorder,refno,pr_name,pr_sex,PR_AGE,TPAZONE,hospname,hospadd,city,TREATDOCTOR ,PATIENTID , ip_opno,MEMBCATEGORY,PR_INSCOMP,pr_corp,EMPLOYER_VILLAGE ,EMPLOYER_TALUK ,EMPLOYER_DISTRICT,pr_polno,PR_TPAID,POLTYPE,PREM_RECIEPTNO,pr_add,village,district,FAMILYCARDTYPE,familytype,agentname,EMPLOYEENAME ,RELATION ,EMP_OCCUPATION ,adate,ddate,ROOMTYPE,(CONVERT(VARCHAR,cast(fstsubtime as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,CAST( fstsubtime as datetime),100),7)) fstsubtime,datetime,(CONVERT(VARCHAR,cast(AUTHORIZEDTIME as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,CAST( AUTHORIZEDTIME as datetime),100),7)) AUTHORIZEDTIME,TIMEDIFF,STATUS,TATI,hospcode,ADAILMENT ,PDIAGNOSIS1,ProposedLineTreatment,PACKAGE_PRO,PACKAGE_RATE,PREAUTHAMT,billamt,BILLTOT,APVR_AMT,(CASE CMO_AMT when NULL then NULL else (CMO_AMT - APVR_AMT) end ) CMODIFF_AMT,CMO_AMT,(CASE CLAIMHEAD_AMT when NULL then NULL else (CLAIMHEAD_AMT - APVR_AMT) end )CLAIMHEADDIFF_AMT,CLAIMHEAD_AMT,TOTALAPPAMOUNT ,  DELAYSTARTRANGE ,PENALTY ,(TOTALAPPAMOUNT * (PENALTY / 100)) PENALTYAMT  ,(TOTALAPPAMOUNT - (TOTALAPPAMOUNT * (PENALTY / 100))) NETPAYAMT,APVR_BY [Approved By],CMO_STATUS [CMO Status],CMO_BY [CMO ID],CLAIMHEAD_STATUS [ClaimsHead Status],CLAIMHEAD_BY [ClaimsHead ID],REMARKS,DRAFT_CREATION_TIME,VID,CLAIM_REMARKS FROM (SELECT k.*, g.*,h.hospadd,h.city,''fstsubtime,z.agentcode,z.agentname FROM  (SELECT ex.APVR_AMT,ex.CMO_AMT,ex.CLAIMHEAD_AMT,x.district,x.FAMILYCARDTYPE,x.village,x.familytype,a.refno,a.PR_TPAID,pr_name,mc.INSCOMPNAME PR_INSCOMP,pr_sex,PR_AGE,hospname,hospcode,TPAZONE,pr_corp,adate,DDATE,CONVERT(VARCHAR,ch.CLAIMSUBTIME,103)+' '+RIGHT(CONVERT(VARCHAR,ch.CLAIMSUBTIME,100),7) DATETIME ,e.CLAIMPROTIME AUTHORIZEDTIME,CONVERT(varchar(6),DATEDIFF(second,ch.CLAIMSUBTIME,e.CLAIMPROTIME)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,ch.CLAIMSUBTIME,e.CLAIMPROTIME) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,ch.CLAIMSUBTIME,e.CLAIMPROTIME) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,ch.CLAIMSUBTIME,e.CLAIMPROTIME) % 60), 2) timediff,(ROUND(CAST(( CAST(e.CLAIMPROTIME as DATETIME)-CAST(ch.CLAIMSUBTIME AS DATETIME)) AS INT )*1440,3)) timediff1,round(CAST(( CAST(e.CLAIMPROTIME as DATETIME)-CAST(ch.CLAIMSUBTIME AS DATETIME)) AS INT),0) timediff2,e.CLAIMSTATUS status, ch.CLAIMSUBTIME dateorder,e.CLAIMPROTIME dateorder1,'' VALID_TIME,'' TAT_V,CONVERT(varchar(6),DATEDIFF(second,ch.CLAIMSUBTIME,CONVERT(DATETIME,b.DISCHARGEDATE,103))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,ch.CLAIMSUBTIME,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,ch.CLAIMSUBTIME,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,ch.CLAIMSUBTIME,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 60), 2) TATI,e.CLAIMAPPAMOUNT TOTALAPPAMOUNT,pr_polno,pr_poltype poltype,TOTALAPPAMOUNT Preauthamt,'' billamt,pr_add,TPACODE,ip_opno,PDIAGNOSIS1,(CASE WHEN CHARINDEX('Years',pr_age,1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1)='3' THEN '0' + REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1) ='0' THEN '0' END END END)agegroup ,SUBSTRING(A.RELATION,CHARINDEX('|',A.RELATION)+1,30) RELATION ,C.ROOMTYPE ,C.ROOMRENT ,x.MEMBCATEGORY ,x.PREM_RECIEPTNO ,x.EMP_OCCUPATION ,x.EMPLOYER_VILLAGE ,x.EMPLOYER_TALUK ,x.EMPLOYER_DISTRICT, ((CASE d.INVESTIGATION when NULL then '' else 'Investigations: ' + d.INVESTIGATION + '; ' end)  +  (CASE d.INTENSIVECARE when NULL then '' else 'Intensive Care: ' + d.INTENSIVECARE + '; ' end)   +   (CASE d.MEDICALMANGEMENT when NULL then '' else 'Medical Management: ' + d.MEDICALMANGEMENT + '; ' end) + (CASE d.SURGICALMANAGEMENT when NULL then '' ELSE 'Surgical Management: ' + d.SURGICALMANAGEMENT + '; ' end )   +  (CASE d.PROPOSEDOTHERS when NULL then '' else 'Other Treatments: ' + d.PROPOSEDOTHERS + ';' end) ) ProposedLineTreatment,e.REMARKS,c.PACKAGE_PRO,c.PACKAGE_RATE ,a.EMPLOYEENAME ,d.ADAILMENT ,c.TREATDOCTOR ,c.PATIENTID,ex.BILLTOT,ex.APVR_BY,ex.CMO_STATUS ,ex.CMO_BY,ex.CLAIMHEAD_BY,ex.CLAIMHEAD_STATUS,e.CLAIM_REMARKS,convert(VARCHAR, CAST(  PD.SUBMIT_DATE AS DATETIME),103)+' '+RIGHT(convert(VARCHAR, CAST(  PD.SUBMIT_DATE AS DATETIME),100),7) DRAFT_CREATION_TIME,CG.VID FROM PATIENTINFODETAILS a LEFT OUTER JOIN MASTERINSURANCECOMPANY mc ON(mc.INSCOMPCODE=a.PR_INSCOMP) left outer join CLAIMSHISTORYTABLE ch on(a.REFNO=ch.REFNO and HISTORYID='1') ,TPADETAILS e LEFT OUTER JOIN PREAUTH_DRAFT PD ON e.REFNO=PD.REFNO LEFT OUTER JOIN (SELECT X.REFNO,x.VID FROM CGHS_CLAIM_VALID X WHERE HID=(SELECT MAX(HID)HID FROM CGHS_CLAIM_VALID where REFNO=x.REFNO)) CG ON e.REFNO=CG.REFNO,HOSPDETAILS c,EXTENDED_CLAIMS ex,TPACLAIMSINFO b,PATIENTMEDIDETAIL d LEFT OUTER JOIN PPN_PATADDINFO x ON(d.refno=x.refno)  WHERE  a.refno=b.refno AND a.refno=c.refno  AND a.refno=e.refno AND a.refno=d.refno AND a.refno=ex.refno AND c.CLAIM_HIST_TABLE_SZ=ex.HID AND TPACODE=?  and (LEN(c.CommiteAppFile)>2 and c.CommiteAppFile is not null) " + condition + " " + dateSearchCommand + ")g  LEFT OUTER JOIN(SELECT hospcode,(CAST(hno as varchar) + ' ' + CAST(street as varchar) + ' ' + CAST(loc as varchar) + ' ' + CAST(areacode as varchar))hospadd,LOC city FROM MASTERHOSPITAL)h ON (g.hospcode=h.hospcode) LEFT OUTER JOIN PAYER_MEMBDEMOGRAPHIC z ON (z.memberid=g.PR_TPAID)  LEFT OUTER JOIN( SELECT * FROM(  select   p.DELAYSTARTRANGE DELAYSTARTRANGE,CAST(p.PENALTY as int)PENALTY,q.DEL NEXT_TS_START from(select  b.DELAYSTARTRANGE,b.ENTITYCODE,b.POLICYID,b.PENALTY,b.rank,ROW_NUMBER()over(order by b.rank) row from(SELECT  DELAYSTARTRANGE ,ENTITYCODE,POLICYID,PENALTY,RANK() OVER (ORDER BY DELAYSTARTRANGE) rank  FROM MASTERPENALTY)b)p,(select  a.DEL,a.ENTITYCODE,a.POLICYID,a.PENALTY,a.rank ,ROW_NUMBER()over(order by a.rank) row from(SELECT  DELAYSTARTRANGE DEL,ENTITYCODE,POLICYID,PENALTY,RANK() OVER (ORDER BY DELAYSTARTRANGE) rank,row_number() OVER (ORDER BY DELAYSTARTRANGE)row1   FROM MASTERPENALTY)a where a.row1>1 )q where p.row =q.row and p.ENTITYCODE=? AND p.POLICYID='0' )r)k ON  (k.DELAYSTARTRANGE < CAST( " + msssg + " as int)+ 1)  WHERE refno IS NOT NULL " + str + condition1 + strPar + " )ss ORDER BY dateorder DESC";
								//Added by Raj Sharma on 9-Aug-13: Committee Approved Amount
                                commonquery = "SELECT  dateorder,refno,pr_name,pr_sex,PR_AGE,TPAZONE,hospname,hospadd,city,TREATDOCTOR ,PATIENTID , ip_opno,MEMBCATEGORY,PR_INSCOMP,pr_corp,EMPLOYER_VILLAGE ,EMPLOYER_TALUK ,EMPLOYER_DISTRICT,pr_polno,PR_TPAID,POLTYPE,PREM_RECIEPTNO,pr_add,village,district,FAMILYCARDTYPE,familytype,agentname,EMPLOYEENAME ,RELATION ,EMP_OCCUPATION ,adate,ddate,ROOMTYPE,(CONVERT(VARCHAR,cast(fstsubtime as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,CAST( fstsubtime as datetime),100),7)) fstsubtime,datetime,(CONVERT(VARCHAR,cast(AUTHORIZEDTIME as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,CAST( AUTHORIZEDTIME as datetime),100),7)) AUTHORIZEDTIME,TIMEDIFF,STATUS,TATI,hospcode,ADAILMENT ,PDIAGNOSIS1,ProposedLineTreatment,PACKAGE_PRO,PACKAGE_RATE,PREAUTHAMT,billamt,BILLTOT,APVR_AMT,(CASE CMO_AMT when NULL then NULL else (CMO_AMT - APVR_AMT) end ) CMODIFF_AMT,CMO_AMT,(CASE CLAIMHEAD_AMT when NULL then NULL else (CLAIMHEAD_AMT - APVR_AMT) end )CLAIMHEADDIFF_AMT,CLAIMHEAD_AMT,TOTALAPPAMOUNT ,  DELAYSTARTRANGE ,PENALTY ,(TOTALAPPAMOUNT * (PENALTY / 100)) PENALTYAMT  ,(TOTALAPPAMOUNT - (TOTALAPPAMOUNT * (PENALTY / 100))) NETPAYAMT,APVR_BY [Approved By],CMO_STATUS [CMO Status],CMO_BY [CMO ID],CLAIMHEAD_STATUS [ClaimsHead Status],CLAIMHEAD_BY [ClaimsHead ID],REMARKS,DRAFT_CREATION_TIME,VID,CLAIM_REMARKS,COMMTAPPAMOUNT[Committee Approved Amount] FROM (SELECT k.*, g.*,h.hospadd,h.city,''fstsubtime,'' agentcode,'' agentname FROM  (SELECT ex.APVR_AMT,ex.CMO_AMT,ex.CLAIMHEAD_AMT,x.district,x.FAMILYCARDTYPE,x.village,x.familytype,a.refno,a.PR_TPAID,pr_name,mc.INSCOMPNAME PR_INSCOMP,pr_sex,PR_AGE,hospname,hospcode,TPAZONE,pr_corp,adate,DDATE,CONVERT(VARCHAR,ch.CLAIMSUBTIME,103)+' '+RIGHT(CONVERT(VARCHAR,ch.CLAIMSUBTIME,100),7) DATETIME ,e.CLAIMPROTIME AUTHORIZEDTIME,CONVERT(varchar(6),DATEDIFF(second,ch.CLAIMSUBTIME,e.CLAIMPROTIME)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,ch.CLAIMSUBTIME,e.CLAIMPROTIME) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,ch.CLAIMSUBTIME,e.CLAIMPROTIME) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,ch.CLAIMSUBTIME,e.CLAIMPROTIME) % 60), 2) timediff,(ROUND(CAST(( CAST(e.CLAIMPROTIME as DATETIME)-CAST(ch.CLAIMSUBTIME AS DATETIME)) AS INT )*1440,3)) timediff1,round(CAST(( CAST(e.CLAIMPROTIME as DATETIME)-CAST(ch.CLAIMSUBTIME AS DATETIME)) AS INT),0) timediff2,e.CLAIMSTATUS status, ch.CLAIMSUBTIME dateorder,e.CLAIMPROTIME dateorder1,'' VALID_TIME,'' TAT_V,CONVERT(varchar(6),DATEDIFF(second,ch.CLAIMSUBTIME,CONVERT(DATETIME,b.DISCHARGEDATE,103))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,ch.CLAIMSUBTIME,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,ch.CLAIMSUBTIME,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,ch.CLAIMSUBTIME,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 60), 2) TATI,e.CLAIMAPPAMOUNT TOTALAPPAMOUNT,pr_polno,pr_poltype poltype,TOTALAPPAMOUNT Preauthamt,'' billamt,pr_add,TPACODE,ip_opno,PDIAGNOSIS1,(CASE WHEN CHARINDEX('Years',pr_age,1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1)='3' THEN '0' + REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1) ='0' THEN '0' END END END)agegroup ,SUBSTRING(A.RELATION,CHARINDEX('|',A.RELATION)+1,30) RELATION ,C.ROOMTYPE ,C.ROOMRENT ,x.MEMBCATEGORY ,x.PREM_RECIEPTNO ,x.EMP_OCCUPATION ,x.EMPLOYER_VILLAGE ,x.EMPLOYER_TALUK ,x.EMPLOYER_DISTRICT, ((CASE d.INVESTIGATION when NULL then '' else 'Investigations: ' + d.INVESTIGATION + '; ' end)  +  (CASE d.INTENSIVECARE when NULL then '' else 'Intensive Care: ' + d.INTENSIVECARE + '; ' end)   +   (CASE d.MEDICALMANGEMENT when NULL then '' else 'Medical Management: ' + d.MEDICALMANGEMENT + '; ' end) + (CASE d.SURGICALMANAGEMENT when NULL then '' ELSE 'Surgical Management: ' + d.SURGICALMANAGEMENT + '; ' end )   +  (CASE d.PROPOSEDOTHERS when NULL then '' else 'Other Treatments: ' + d.PROPOSEDOTHERS + ';' end) ) ProposedLineTreatment,e.REMARKS,c.PACKAGE_PRO,c.PACKAGE_RATE ,a.EMPLOYEENAME ,d.ADAILMENT ,c.TREATDOCTOR ,c.PATIENTID,ex.BILLTOT,ex.APVR_BY,ex.CMO_STATUS ,ex.CMO_BY,ex.CLAIMHEAD_BY,ex.CLAIMHEAD_STATUS,e.CLAIM_REMARKS,convert(VARCHAR, CAST(  PD.SUBMIT_DATE AS DATETIME),103)+' '+RIGHT(convert(VARCHAR, CAST(  PD.SUBMIT_DATE AS DATETIME),100),7) DRAFT_CREATION_TIME,CG.VID ,ex.COMMTAPPAMOUNT, ps.PKG_CATEGORY FROM PATIENTINFODETAILS a LEFT OUTER JOIN MASTERINSURANCECOMPANY mc ON(mc.INSCOMPCODE=a.PR_INSCOMP) left outer join CLAIMSHISTORYTABLE ch on(a.REFNO=ch.REFNO and HISTORYID='1') ,TPADETAILS e LEFT OUTER JOIN PREAUTH_DRAFT PD ON e.REFNO=PD.REFNO LEFT OUTER JOIN (SELECT X.REFNO,x.VID FROM CGHS_CLAIM_VALID X WHERE HID=(SELECT MAX(HID)HID FROM CGHS_CLAIM_VALID where REFNO=x.REFNO)) CG ON e.REFNO=CG.REFNO,EXTENDED_CLAIMS ex,TPACLAIMSINFO b,PATIENTMEDIDETAIL d LEFT OUTER JOIN PPN_PATADDINFO x ON(d.refno=x.refno)  ,HOSPDETAILS c  LEFT OUTER JOIN PACKAGE_SPECIALITY ps ON (c.PACKAGE_PRO=ps.PROCEDURECODE AND ps.ENTITYCODE=? ) WHERE  a.refno=b.refno AND a.refno=c.refno  AND a.refno=e.refno AND a.refno=d.refno AND a.refno=ex.refno AND c.CLAIM_HIST_TABLE_SZ=ex.HID AND TPACODE=? " + rptCondition + condition + " " + dateSearchCommand + ")g  LEFT OUTER JOIN(SELECT hospcode,(CAST(hno as varchar) + ' ' + CAST(street as varchar) + ' ' + CAST(loc as varchar) + ' ' + CAST(areacode as varchar))hospadd,LOC city FROM MASTERHOSPITAL)h ON (g.hospcode=h.hospcode) LEFT OUTER JOIN( SELECT * FROM(  select   p.DELAYSTARTRANGE DELAYSTARTRANGE,CAST(p.PENALTY as int)PENALTY,q.DEL NEXT_TS_START from(select  b.DELAYSTARTRANGE,b.ENTITYCODE,b.POLICYID,b.PENALTY,b.rank,ROW_NUMBER()over(order by b.rank) row from(SELECT  DELAYSTARTRANGE ,ENTITYCODE,POLICYID,PENALTY,RANK() OVER (ORDER BY DELAYSTARTRANGE) rank  FROM MASTERPENALTY)b)p,(select  a.DEL,a.ENTITYCODE,a.POLICYID,a.PENALTY,a.rank ,ROW_NUMBER()over(order by a.rank) row from(SELECT  DELAYSTARTRANGE DEL,ENTITYCODE,POLICYID,PENALTY,RANK() OVER (ORDER BY DELAYSTARTRANGE) rank,row_number() OVER (ORDER BY DELAYSTARTRANGE)row1   FROM MASTERPENALTY)a where a.row1>1 )q where p.row =q.row and p.ENTITYCODE=? AND p.POLICYID='0' )r)k ON  (k.DELAYSTARTRANGE < CAST( " + msssg + " as int)+ 1)  WHERE refno IS NOT NULL " + str + condition1 + strPar + " )ss ORDER BY dateorder DESC";
                                //commonquery = "SELECT  dateorder,refno,pr_name,pr_sex,PR_AGE,TPAZONE,hospname,hospadd,city,TREATDOCTOR ,PATIENTID , ip_opno,MEMBCATEGORY,PR_INSCOMP,pr_corp,EMPLOYER_VILLAGE ,EMPLOYER_TALUK ,EMPLOYER_DISTRICT,pr_polno,PR_TPAID,POLTYPE,PREM_RECIEPTNO,pr_add,village,district,FAMILYCARDTYPE,familytype,agentname,EMPLOYEENAME ,RELATION ,EMP_OCCUPATION ,adate,ddate,ROOMTYPE,(CONVERT(VARCHAR,cast(fstsubtime as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,CAST( fstsubtime as datetime),100),7)) fstsubtime,datetime,(CONVERT(VARCHAR,cast(AUTHORIZEDTIME as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,CAST( AUTHORIZEDTIME as datetime),100),7)) AUTHORIZEDTIME,TIMEDIFF,STATUS,TATI,hospcode,ADAILMENT ,PDIAGNOSIS1,ProposedLineTreatment,PACKAGE_PRO,PACKAGE_RATE,PREAUTHAMT,billamt,BILLTOT,APVR_AMT,(CASE CMO_AMT when NULL then NULL else (CMO_AMT - APVR_AMT) end ) CMODIFF_AMT,CMO_AMT,(CASE CLAIMHEAD_AMT when NULL then NULL else (CLAIMHEAD_AMT - APVR_AMT) end )CLAIMHEADDIFF_AMT,CLAIMHEAD_AMT,TOTALAPPAMOUNT ,  DELAYSTARTRANGE ,PENALTY ,(TOTALAPPAMOUNT * (PENALTY / 100)) PENALTYAMT  ,(TOTALAPPAMOUNT - (TOTALAPPAMOUNT * (PENALTY / 100))) NETPAYAMT,APVR_BY [Approved By],CMO_STATUS [CMO Status],CMO_BY [CMO ID],CLAIMHEAD_STATUS [ClaimsHead Status],CLAIMHEAD_BY [ClaimsHead ID],REMARKS,DRAFT_CREATION_TIME,VID,CLAIM_REMARKS,COMMTAPPAMOUNT[Committee Approved Amount] FROM (SELECT k.*, g.*,h.hospadd,h.city,''fstsubtime,z.agentcode,z.agentname FROM  (SELECT ex.APVR_AMT,ex.CMO_AMT,ex.CLAIMHEAD_AMT,x.district,x.FAMILYCARDTYPE,x.village,x.familytype,a.refno,a.PR_TPAID,pr_name,mc.INSCOMPNAME PR_INSCOMP,pr_sex,PR_AGE,hospname,hospcode,TPAZONE,pr_corp,adate,DDATE,CONVERT(VARCHAR,ch.CLAIMSUBTIME,103)+' '+RIGHT(CONVERT(VARCHAR,ch.CLAIMSUBTIME,100),7) DATETIME ,e.CLAIMPROTIME AUTHORIZEDTIME,CONVERT(varchar(6),DATEDIFF(second,ch.CLAIMSUBTIME,e.CLAIMPROTIME)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,ch.CLAIMSUBTIME,e.CLAIMPROTIME) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,ch.CLAIMSUBTIME,e.CLAIMPROTIME) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,ch.CLAIMSUBTIME,e.CLAIMPROTIME) % 60), 2) timediff,(ROUND(CAST(( CAST(e.CLAIMPROTIME as DATETIME)-CAST(ch.CLAIMSUBTIME AS DATETIME)) AS INT )*1440,3)) timediff1,round(CAST(( CAST(e.CLAIMPROTIME as DATETIME)-CAST(ch.CLAIMSUBTIME AS DATETIME)) AS INT),0) timediff2,e.CLAIMSTATUS status, ch.CLAIMSUBTIME dateorder,e.CLAIMPROTIME dateorder1,'' VALID_TIME,'' TAT_V,CONVERT(varchar(6),DATEDIFF(second,ch.CLAIMSUBTIME,CONVERT(DATETIME,b.DISCHARGEDATE,103))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,ch.CLAIMSUBTIME,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,ch.CLAIMSUBTIME,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,ch.CLAIMSUBTIME,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 60), 2) TATI,e.CLAIMAPPAMOUNT TOTALAPPAMOUNT,pr_polno,pr_poltype poltype,TOTALAPPAMOUNT Preauthamt,'' billamt,pr_add,TPACODE,ip_opno,PDIAGNOSIS1,(CASE WHEN CHARINDEX('Years',pr_age,1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1)='3' THEN '0' + REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1) ='0' THEN '0' END END END)agegroup ,SUBSTRING(A.RELATION,CHARINDEX('|',A.RELATION)+1,30) RELATION ,C.ROOMTYPE ,C.ROOMRENT ,x.MEMBCATEGORY ,x.PREM_RECIEPTNO ,x.EMP_OCCUPATION ,x.EMPLOYER_VILLAGE ,x.EMPLOYER_TALUK ,x.EMPLOYER_DISTRICT, ((CASE d.INVESTIGATION when NULL then '' else 'Investigations: ' + d.INVESTIGATION + '; ' end)  +  (CASE d.INTENSIVECARE when NULL then '' else 'Intensive Care: ' + d.INTENSIVECARE + '; ' end)   +   (CASE d.MEDICALMANGEMENT when NULL then '' else 'Medical Management: ' + d.MEDICALMANGEMENT + '; ' end) + (CASE d.SURGICALMANAGEMENT when NULL then '' ELSE 'Surgical Management: ' + d.SURGICALMANAGEMENT + '; ' end )   +  (CASE d.PROPOSEDOTHERS when NULL then '' else 'Other Treatments: ' + d.PROPOSEDOTHERS + ';' end) ) ProposedLineTreatment,e.REMARKS,c.PACKAGE_PRO,c.PACKAGE_RATE ,a.EMPLOYEENAME ,d.ADAILMENT ,c.TREATDOCTOR ,c.PATIENTID,ex.BILLTOT,ex.APVR_BY,ex.CMO_STATUS ,ex.CMO_BY,ex.CLAIMHEAD_BY,ex.CLAIMHEAD_STATUS,e.CLAIM_REMARKS,convert(VARCHAR, CAST(  PD.SUBMIT_DATE AS DATETIME),103)+' '+RIGHT(convert(VARCHAR, CAST(  PD.SUBMIT_DATE AS DATETIME),100),7) DRAFT_CREATION_TIME,CG.VID ,ex.COMMTAPPAMOUNT, ps.PKG_CATEGORY FROM PATIENTINFODETAILS a LEFT OUTER JOIN MASTERINSURANCECOMPANY mc ON(mc.INSCOMPCODE=a.PR_INSCOMP) left outer join CLAIMSHISTORYTABLE ch on(a.REFNO=ch.REFNO and HISTORYID='1') ,TPADETAILS e LEFT OUTER JOIN PREAUTH_DRAFT PD ON e.REFNO=PD.REFNO LEFT OUTER JOIN (SELECT X.REFNO,x.VID FROM CGHS_CLAIM_VALID X WHERE HID=(SELECT MAX(HID)HID FROM CGHS_CLAIM_VALID where REFNO=x.REFNO)) CG ON e.REFNO=CG.REFNO,EXTENDED_CLAIMS ex,TPACLAIMSINFO b,PATIENTMEDIDETAIL d LEFT OUTER JOIN PPN_PATADDINFO x ON(d.refno=x.refno)  ,HOSPDETAILS c  LEFT OUTER JOIN PACKAGE_SPECIALITY ps ON (c.PACKAGE_PRO=ps.PROCEDURECODE AND ps.ENTITYCODE=? ) WHERE  a.refno=b.refno AND a.refno=c.refno  AND a.refno=e.refno AND a.refno=d.refno AND a.refno=ex.refno AND c.CLAIM_HIST_TABLE_SZ=ex.HID AND TPACODE=? " + rptCondition + condition + " " + dateSearchCommand + ")g  LEFT OUTER JOIN(SELECT hospcode,(CAST(hno as varchar) + ' ' + CAST(street as varchar) + ' ' + CAST(loc as varchar) + ' ' + CAST(areacode as varchar))hospadd,LOC city FROM MASTERHOSPITAL)h ON (g.hospcode=h.hospcode) LEFT OUTER JOIN PAYER_MEMBDEMOGRAPHIC z ON (z.memberid=g.PR_TPAID)  LEFT OUTER JOIN( SELECT * FROM(  select   p.DELAYSTARTRANGE DELAYSTARTRANGE,CAST(p.PENALTY as int)PENALTY,q.DEL NEXT_TS_START from(select  b.DELAYSTARTRANGE,b.ENTITYCODE,b.POLICYID,b.PENALTY,b.rank,ROW_NUMBER()over(order by b.rank) row from(SELECT  DELAYSTARTRANGE ,ENTITYCODE,POLICYID,PENALTY,RANK() OVER (ORDER BY DELAYSTARTRANGE) rank  FROM MASTERPENALTY)b)p,(select  a.DEL,a.ENTITYCODE,a.POLICYID,a.PENALTY,a.rank ,ROW_NUMBER()over(order by a.rank) row from(SELECT  DELAYSTARTRANGE DEL,ENTITYCODE,POLICYID,PENALTY,RANK() OVER (ORDER BY DELAYSTARTRANGE) rank,row_number() OVER (ORDER BY DELAYSTARTRANGE)row1   FROM MASTERPENALTY)a where a.row1>1 )q where p.row =q.row and p.ENTITYCODE=? AND p.POLICYID='0' )r)k ON  (k.DELAYSTARTRANGE < CAST( " + msssg + " as int)+ 1)  WHERE refno IS NOT NULL " + str + condition1 + strPar + " )ss ORDER BY dateorder DESC";
                                //commonquery = "SELECT  dateorder,refno,pr_name,pr_sex,PR_AGE,TPAZONE,hospname,hospadd,city,TREATDOCTOR ,PATIENTID , ip_opno,MEMBCATEGORY,PR_INSCOMP,pr_corp,EMPLOYER_VILLAGE ,EMPLOYER_TALUK ,EMPLOYER_DISTRICT,pr_polno,PR_TPAID,POLTYPE,PREM_RECIEPTNO,pr_add,village,district,FAMILYCARDTYPE,familytype,agentname,EMPLOYEENAME ,RELATION ,EMP_OCCUPATION ,adate,ddate,ROOMTYPE,(CONVERT(VARCHAR,cast(fstsubtime as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,CAST( fstsubtime as datetime),100),7)) fstsubtime,datetime,(CONVERT(VARCHAR,cast(AUTHORIZEDTIME as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,CAST( AUTHORIZEDTIME as datetime),100),7)) AUTHORIZEDTIME,TIMEDIFF,STATUS,TATI,hospcode,ADAILMENT ,PDIAGNOSIS1,ProposedLineTreatment,PACKAGE_PRO,PACKAGE_RATE,PREAUTHAMT,billamt,BILLTOT,APVR_AMT,(CASE CMO_AMT when NULL then NULL else (CMO_AMT - APVR_AMT) end ) CMODIFF_AMT,CMO_AMT,(CASE CLAIMHEAD_AMT when NULL then NULL else (CLAIMHEAD_AMT - APVR_AMT) end )CLAIMHEADDIFF_AMT,CLAIMHEAD_AMT,TOTALAPPAMOUNT ,  DELAYSTARTRANGE ,PENALTY ,(TOTALAPPAMOUNT * (PENALTY / 100)) PENALTYAMT  ,(TOTALAPPAMOUNT - (TOTALAPPAMOUNT * (PENALTY / 100))) NETPAYAMT,APVR_BY [Approved By],CMO_STATUS [CMO Status],CMO_BY [CMO ID],CLAIMHEAD_STATUS [ClaimsHead Status],CLAIMHEAD_BY [ClaimsHead ID],REMARKS,DRAFT_CREATION_TIME,VID,CLAIM_REMARKS,COMMTAPPAMOUNT[Committee Approved Amount] FROM (SELECT k.*, g.*,h.hospadd,h.city,''fstsubtime,z.agentcode,z.agentname FROM  (SELECT ex.APVR_AMT,ex.CMO_AMT,ex.CLAIMHEAD_AMT,x.district,x.FAMILYCARDTYPE,x.village,x.familytype,a.refno,a.PR_TPAID,pr_name,mc.INSCOMPNAME PR_INSCOMP,pr_sex,PR_AGE,hospname,hospcode,TPAZONE,pr_corp,adate,DDATE,CONVERT(VARCHAR,ch.CLAIMSUBTIME,103)+' '+RIGHT(CONVERT(VARCHAR,ch.CLAIMSUBTIME,100),7) DATETIME ,e.CLAIMPROTIME AUTHORIZEDTIME,CONVERT(varchar(6),DATEDIFF(second,ch.CLAIMSUBTIME,e.CLAIMPROTIME)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,ch.CLAIMSUBTIME,e.CLAIMPROTIME) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,ch.CLAIMSUBTIME,e.CLAIMPROTIME) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,ch.CLAIMSUBTIME,e.CLAIMPROTIME) % 60), 2) timediff,(ROUND(CAST(( CAST(e.CLAIMPROTIME as DATETIME)-CAST(ch.CLAIMSUBTIME AS DATETIME)) AS INT )*1440,3)) timediff1,round(CAST(( CAST(e.CLAIMPROTIME as DATETIME)-CAST(ch.CLAIMSUBTIME AS DATETIME)) AS INT),0) timediff2,e.CLAIMSTATUS status, ch.CLAIMSUBTIME dateorder,e.CLAIMPROTIME dateorder1,'' VALID_TIME,'' TAT_V,CONVERT(varchar(6),DATEDIFF(second,ch.CLAIMSUBTIME,CONVERT(DATETIME,b.DISCHARGEDATE,103))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,ch.CLAIMSUBTIME,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,ch.CLAIMSUBTIME,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,ch.CLAIMSUBTIME,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 60), 2) TATI,e.CLAIMAPPAMOUNT TOTALAPPAMOUNT,pr_polno,pr_poltype poltype,TOTALAPPAMOUNT Preauthamt,'' billamt,pr_add,TPACODE,ip_opno,PDIAGNOSIS1,(CASE WHEN CHARINDEX('Years',pr_age,1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1)='3' THEN '0' + REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1) ='0' THEN '0' END END END)agegroup ,SUBSTRING(A.RELATION,CHARINDEX('|',A.RELATION)+1,30) RELATION ,C.ROOMTYPE ,C.ROOMRENT ,x.MEMBCATEGORY ,x.PREM_RECIEPTNO ,x.EMP_OCCUPATION ,x.EMPLOYER_VILLAGE ,x.EMPLOYER_TALUK ,x.EMPLOYER_DISTRICT, ((CASE d.INVESTIGATION when NULL then '' else 'Investigations: ' + d.INVESTIGATION + '; ' end)  +  (CASE d.INTENSIVECARE when NULL then '' else 'Intensive Care: ' + d.INTENSIVECARE + '; ' end)   +   (CASE d.MEDICALMANGEMENT when NULL then '' else 'Medical Management: ' + d.MEDICALMANGEMENT + '; ' end) + (CASE d.SURGICALMANAGEMENT when NULL then '' ELSE 'Surgical Management: ' + d.SURGICALMANAGEMENT + '; ' end )   +  (CASE d.PROPOSEDOTHERS when NULL then '' else 'Other Treatments: ' + d.PROPOSEDOTHERS + ';' end) ) ProposedLineTreatment,e.REMARKS,c.PACKAGE_PRO,c.PACKAGE_RATE ,a.EMPLOYEENAME ,d.ADAILMENT ,c.TREATDOCTOR ,c.PATIENTID,ex.BILLTOT,ex.APVR_BY,ex.CMO_STATUS ,ex.CMO_BY,ex.CLAIMHEAD_BY,ex.CLAIMHEAD_STATUS,e.CLAIM_REMARKS,convert(VARCHAR, CAST(  PD.SUBMIT_DATE AS DATETIME),103)+' '+RIGHT(convert(VARCHAR, CAST(  PD.SUBMIT_DATE AS DATETIME),100),7) DRAFT_CREATION_TIME,CG.VID ,ex.COMMTAPPAMOUNT FROM PATIENTINFODETAILS a LEFT OUTER JOIN MASTERINSURANCECOMPANY mc ON(mc.INSCOMPCODE=a.PR_INSCOMP) left outer join CLAIMSHISTORYTABLE ch on(a.REFNO=ch.REFNO and HISTORYID='1') ,TPADETAILS e LEFT OUTER JOIN PREAUTH_DRAFT PD ON e.REFNO=PD.REFNO LEFT OUTER JOIN (SELECT X.REFNO,x.VID FROM CGHS_CLAIM_VALID X WHERE HID=(SELECT MAX(HID)HID FROM CGHS_CLAIM_VALID where REFNO=x.REFNO)) CG ON e.REFNO=CG.REFNO,HOSPDETAILS c,EXTENDED_CLAIMS ex,TPACLAIMSINFO b,PATIENTMEDIDETAIL d LEFT OUTER JOIN PPN_PATADDINFO x ON(d.refno=x.refno)  WHERE  a.refno=b.refno AND a.refno=c.refno  AND a.refno=e.refno AND a.refno=d.refno AND a.refno=ex.refno AND c.CLAIM_HIST_TABLE_SZ=ex.HID AND TPACODE=?  and (LEN(c.CommiteAppFile)>2 and c.CommiteAppFile is not null) " + condition + " " + dateSearchCommand + ")g  LEFT OUTER JOIN(SELECT hospcode,(CAST(hno as varchar) + ' ' + CAST(street as varchar) + ' ' + CAST(loc as varchar) + ' ' + CAST(areacode as varchar))hospadd,LOC city FROM MASTERHOSPITAL)h ON (g.hospcode=h.hospcode) LEFT OUTER JOIN PAYER_MEMBDEMOGRAPHIC z ON (z.memberid=g.PR_TPAID)  LEFT OUTER JOIN( SELECT * FROM(  select   p.DELAYSTARTRANGE DELAYSTARTRANGE,CAST(p.PENALTY as int)PENALTY,q.DEL NEXT_TS_START from(select  b.DELAYSTARTRANGE,b.ENTITYCODE,b.POLICYID,b.PENALTY,b.rank,ROW_NUMBER()over(order by b.rank) row from(SELECT  DELAYSTARTRANGE ,ENTITYCODE,POLICYID,PENALTY,RANK() OVER (ORDER BY DELAYSTARTRANGE) rank  FROM MASTERPENALTY)b)p,(select  a.DEL,a.ENTITYCODE,a.POLICYID,a.PENALTY,a.rank ,ROW_NUMBER()over(order by a.rank) row from(SELECT  DELAYSTARTRANGE DEL,ENTITYCODE,POLICYID,PENALTY,RANK() OVER (ORDER BY DELAYSTARTRANGE) rank,row_number() OVER (ORDER BY DELAYSTARTRANGE)row1   FROM MASTERPENALTY)a where a.row1>1 )q where p.row =q.row and p.ENTITYCODE=? AND p.POLICYID='0' )r)k ON  (k.DELAYSTARTRANGE < CAST( " + msssg + " as int)+ 1)  WHERE refno IS NOT NULL " + str + condition1 + strPar + " )ss ORDER BY dateorder DESC";
                            }
                            else
                            {
                                //commonquery = "SELECT  dateorder,refno,pr_name,pr_sex,PR_AGE,TPAZONE,hospname,hospadd,city,TREATDOCTOR ,PATIENTID , ip_opno,MEMBCATEGORY,PR_INSCOMP,pr_corp,EMPLOYER_VILLAGE ,EMPLOYER_TALUK ,EMPLOYER_DISTRICT,pr_polno,PR_TPAID,POLTYPE,PREM_RECIEPTNO,pr_add,village,district,FAMILYCARDTYPE,familytype,agentname,EMPLOYEENAME ,RELATION ,EMP_OCCUPATION ,adate,ddate,ROOMTYPE,fstsubtime,datetime,AUTHORIZEDTIME,TIMEDIFF,STATUS,TATI,hospcode,ADAILMENT ,PDIAGNOSIS1,ProposedLineTreatment,PACKAGE_PRO,PACKAGE_RATE,PREAUTHAMT,billamt,BILLTOT,APVR_AMT,(CASE CMO_AMT when NULL then NULL else (CMO_AMT - APVR_AMT) end ) CMODIFF_AMT,CMO_AMT,(CASE CLAIMHEAD_AMT when NULL then NULL else (CLAIMHEAD_AMT - APVR_AMT) end )CLAIMHEADDIFF_AMT,CLAIMHEAD_AMT,TOTALAPPAMOUNT ,  DELAYSTARTRANGE ,PENALTY ,(TOTALAPPAMOUNT * (PENALTY / 100)) PENALTYAMT  ,(TOTALAPPAMOUNT - (TOTALAPPAMOUNT * (PENALTY / 100))) NETPAYAMT  ,REMARKS FROM(SELECT k.*, g.*,h.hospadd,h.city,''fstsubtime,z.agentcode,z.agentname FROM( SELECT ex.APVR_AMT,ex.CMO_AMT,ex.CLAIMHEAD_AMT,x.district,x.FAMILYCARDTYPE,x.village,x.familytype,a.refno,PR_TPAID,pr_name,mc.INSCOMPNAME PR_INSCOMP,pr_sex,PR_AGE,hospname,hospcode,TPAZONE,pr_corp,adate,DDATE,CONVERT(VARCHAR,CLAIMSUBTIME,103)+' '+RIGHT(CONVERT(VARCHAR,CLAIMSUBTIME,100),7) DATETIME ,CONVERT(VARCHAR,claimprotime,103)+' '+RIGHT(CONVERT(VARCHAR,claimprotime,100),7) AUTHORIZEDTIME,CONVERT(varchar(6),DATEDIFF(second,claimsubtime,claimprotime)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,claimsubtime,claimprotime) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,claimsubtime,claimprotime) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,claimsubtime,claimprotime) % 60), 2) timediff,(ROUND(CAST(( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME)) AS INT )*1440,3)) timediff1,round(CAST(( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME)) AS INT),0) timediff2,claimstatus status, claimsubtime dateorder,claimprotime dateorder1,'' VALID_TIME,'' TAT_V,CONVERT(varchar(6),DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 60), 2) TATI,CLAIMAPPAMOUNT TOTALAPPAMOUNT,pr_polno,pr_poltype poltype,TOTALAPPAMOUNT Preauthamt,'' billamt,pr_add,TPACODE,ip_opno,PDIAGNOSIS1,(CASE WHEN CHARINDEX('Years',pr_age,1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1)='3' THEN '0' + REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1) ='0' THEN '0' END END END)agegroup ,SUBSTRING(A.RELATION,CHARINDEX('|',A.RELATION)+1,30) RELATION ,C.ROOMTYPE ,C.ROOMRENT ,x.MEMBCATEGORY ,x.PREM_RECIEPTNO ,x.EMP_OCCUPATION ,x.EMPLOYER_VILLAGE ,x.EMPLOYER_TALUK ,x.EMPLOYER_DISTRICT, ((CASE d.INVESTIGATION when NULL then '' else 'Investigations: ' + d.INVESTIGATION + '; ' end)  +  (CASE d.INTENSIVECARE when NULL then '' else 'Intensive Care: ' + d.INTENSIVECARE + '; ' end)   +   (CASE d.MEDICALMANGEMENT when NULL then '' else 'Medical Management: ' + d.MEDICALMANGEMENT + '; ' end) + (CASE d.SURGICALMANAGEMENT when NULL then '' ELSE 'Surgical Management: ' + d.SURGICALMANAGEMENT + '; ' end )   +  (CASE d.PROPOSEDOTHERS when NULL then '' else 'Other Treatments: ' + d.PROPOSEDOTHERS + ';' end) ) ProposedLineTreatment,e.REMARKS,c.PACKAGE_PRO,c.PACKAGE_RATE ,a.EMPLOYEENAME ,d.ADAILMENT ,c.TREATDOCTOR ,c.PATIENTID,ex.BILLTOT FROM PATIENTINFODETAILS a LEFT OUTER JOIN MASTERINSURANCECOMPANY mc ON(mc.INSCOMPCODE=a.PR_INSCOMP) ,TPADETAILS e,HOSPDETAILS c,EXTENDED_CLAIMS ex,TPACLAIMSINFO b,PATIENTMEDIDETAIL d LEFT OUTER JOIN PPN_PATADDINFO x ON(d.refno=x.refno) WHERE  a.refno=b.refno AND a.refno=c.refno  AND a.refno=e.refno AND a.refno=d.refno AND a.refno=ex.refno AND c.CLAIM_HIST_TABLE_SZ=ex.HID AND CLAIMSTATUS<>'UNSUBMITTED' AND tpacode=? " + condition + " " + dateSearchCommand + " )g  LEFT OUTER JOIN(SELECT hospcode,(CAST(hno as varchar) + ' ' + CAST(street as varchar) + ' ' + CAST(loc as varchar) + ' ' + CAST(areacode as varchar))hospadd,LOC city FROM MASTERHOSPITAL)h ON (g.hospcode=h.hospcode) LEFT OUTER JOIN PAYER_MEMBDEMOGRAPHIC z ON (z.memberid=g.PR_TPAID)  LEFT OUTER JOIN( SELECT * FROM(  select   p.DELAYSTARTRANGE DELAYSTARTRANGE,CAST(p.PENALTY as int)PENALTY,q.DEL NEXT_TS_START from(select  b.DELAYSTARTRANGE,b.ENTITYCODE,b.POLICYID,b.PENALTY,b.rank,ROW_NUMBER()over(order by b.rank) row from(SELECT  DELAYSTARTRANGE ,ENTITYCODE,POLICYID,PENALTY,RANK() OVER (ORDER BY DELAYSTARTRANGE) rank  FROM MASTERPENALTY)b)p,(select  a.DEL,a.ENTITYCODE,a.POLICYID,a.PENALTY,a.rank ,ROW_NUMBER()over(order by a.rank) row from(SELECT  DELAYSTARTRANGE DEL,ENTITYCODE,POLICYID,PENALTY,RANK() OVER (ORDER BY DELAYSTARTRANGE) rank,row_number() OVER (ORDER BY DELAYSTARTRANGE)row1   FROM MASTERPENALTY)a where a.row1>1 )q where p.row =q.row and p.ENTITYCODE=? AND p.POLICYID='0' )r)k ON  (k.DELAYSTARTRANGE < CAST(SUBSTRING(TATI ,0,2)as int)+ 1)  WHERE refno IS NOT NULL AND ( ISNULL(CAST(SUBSTRING(TATI ,0,2)as int)+1,0) BETWEEN ISNULL(cast(DELAYSTARTRANGE AS INT),0) AND ISNULL(cast(NEXT_TS_START AS INT),1000) " + condition1 + " ))ss ORDER BY dateorder DESC";
                                //commonquery = "SELECT  dateorder,refno,pr_name,pr_sex,PR_AGE,TPAZONE,hospname,hospadd,city,TREATDOCTOR ,PATIENTID , ip_opno,MEMBCATEGORY,PR_INSCOMP,pr_corp,EMPLOYER_VILLAGE ,EMPLOYER_TALUK ,EMPLOYER_DISTRICT,pr_polno,PR_TPAID,POLTYPE,PREM_RECIEPTNO,pr_add,village,district,FAMILYCARDTYPE,familytype,agentname,EMPLOYEENAME ,RELATION ,EMP_OCCUPATION ,adate,ddate,ROOMTYPE,(CONVERT(VARCHAR,cast(fstsubtime as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,CAST( fstsubtime as datetime),100),7)) fstsubtime,datetime,(CONVERT(VARCHAR,cast(AUTHORIZEDTIME as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,CAST( AUTHORIZEDTIME as datetime),100),7)) AUTHORIZEDTIME,TIMEDIFF,STATUS,TATI,hospcode,ADAILMENT ,PDIAGNOSIS1,ProposedLineTreatment,PACKAGE_PRO,PACKAGE_RATE,PREAUTHAMT,billamt,BILLTOT,APVR_AMT,(CASE CMO_AMT when NULL then NULL else (CMO_AMT - APVR_AMT) end ) CMODIFF_AMT,CMO_AMT,(CASE CLAIMHEAD_AMT when NULL then NULL else (CLAIMHEAD_AMT - APVR_AMT) end )CLAIMHEADDIFF_AMT,CLAIMHEAD_AMT,TOTALAPPAMOUNT ,  DELAYSTARTRANGE ,PENALTY ,(TOTALAPPAMOUNT * (PENALTY / 100)) PENALTYAMT  ,(TOTALAPPAMOUNT - (TOTALAPPAMOUNT * (PENALTY / 100))) NETPAYAMT  ,REMARKS FROM(SELECT k.*, g.*,h.hospadd,h.city,''fstsubtime,z.agentcode,z.agentname FROM( SELECT ex.APVR_AMT,ex.CMO_AMT,ex.CLAIMHEAD_AMT,x.district,x.FAMILYCARDTYPE,x.village,x.familytype,a.refno,PR_TPAID,pr_name,mc.INSCOMPNAME PR_INSCOMP,pr_sex,PR_AGE,hospname,hospcode,TPAZONE,pr_corp,adate,DDATE,CONVERT(VARCHAR,CLAIMSUBTIME,103)+' '+RIGHT(CONVERT(VARCHAR,CLAIMSUBTIME,100),7) DATETIME ,claimprotime AUTHORIZEDTIME,CONVERT(varchar(6),DATEDIFF(second,claimsubtime,claimprotime)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,claimsubtime,claimprotime) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,claimsubtime,claimprotime) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,claimsubtime,claimprotime) % 60), 2) timediff,(ROUND(CAST(( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME)) AS INT )*1440,3)) timediff1,round(CAST(( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME)) AS INT),0)                                       timediff2,claimstatus status, claimsubtime dateorder,claimprotime dateorder1,'' VALID_TIME,'' TAT_V,CONVERT(varchar(6),DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 60), 2)                    TATI,CLAIMAPPAMOUNT TOTALAPPAMOUNT,pr_polno,pr_poltype poltype,TOTALAPPAMOUNT Preauthamt,'' billamt,pr_add,TPACODE,ip_opno,PDIAGNOSIS1,(CASE WHEN CHARINDEX('Years',pr_age,1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1)='3' THEN '0' + REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1) ='0' THEN '0' END END END)agegroup ,SUBSTRING(A.RELATION,CHARINDEX('|',A.RELATION)+1,30) RELATION ,C.ROOMTYPE ,C.ROOMRENT ,x.MEMBCATEGORY ,x.PREM_RECIEPTNO ,x.EMP_OCCUPATION ,x.EMPLOYER_VILLAGE ,x.EMPLOYER_TALUK ,x.EMPLOYER_DISTRICT, ((CASE d.INVESTIGATION when NULL then '' else 'Investigations: ' + d.INVESTIGATION + '; ' end)  +  (CASE d.INTENSIVECARE when NULL then '' else 'Intensive Care: ' + d.INTENSIVECARE + '; ' end)   +   (CASE d.MEDICALMANGEMENT when NULL then '' else 'Medical Management: ' + d.MEDICALMANGEMENT + '; ' end) + (CASE d.SURGICALMANAGEMENT when NULL then '' ELSE 'Surgical Management: ' + d.SURGICALMANAGEMENT + '; ' end )   +  (CASE d.PROPOSEDOTHERS when NULL then '' else 'Other Treatments: ' + d.PROPOSEDOTHERS + ';' end) ) ProposedLineTreatment,e.REMARKS,c.PACKAGE_PRO,c.PACKAGE_RATE ,a.EMPLOYEENAME ,d.ADAILMENT ,c.TREATDOCTOR ,c.PATIENTID,ex.BILLTOT FROM PATIENTINFODETAILS a LEFT OUTER JOIN MASTERINSURANCECOMPANY mc ON(mc.INSCOMPCODE=a.PR_INSCOMP)                                                                               ,TPADETAILS e,HOSPDETAILS c,EXTENDED_CLAIMS ex,TPACLAIMSINFO b,PATIENTMEDIDETAIL d LEFT OUTER JOIN PPN_PATADDINFO x ON(d.refno=x.refno) WHERE  a.refno=b.refno AND a.refno=c.refno  AND a.refno=e.refno AND a.refno=d.refno AND a.refno=ex.refno AND c.CLAIM_HIST_TABLE_SZ=ex.HID AND CLAIMSTATUS<>'UNSUBMITTED' AND tpacode=? " + condition + " " + dateSearchCommand + " )g  LEFT OUTER JOIN(SELECT hospcode,(CAST(hno as varchar) + ' ' + CAST(street as varchar) + ' ' + CAST(loc as varchar) + ' ' + CAST(areacode as varchar))hospadd,LOC city FROM MASTERHOSPITAL)h ON (g.hospcode=h.hospcode) LEFT OUTER JOIN PAYER_MEMBDEMOGRAPHIC z ON (z.memberid=g.PR_TPAID)  LEFT OUTER JOIN( SELECT * FROM(  select   p.DELAYSTARTRANGE DELAYSTARTRANGE,CAST(p.PENALTY as int)PENALTY,q.DEL NEXT_TS_START from(select  b.DELAYSTARTRANGE,b.ENTITYCODE,b.POLICYID,b.PENALTY,b.rank,ROW_NUMBER()over(order by b.rank) row from(SELECT  DELAYSTARTRANGE ,ENTITYCODE,POLICYID,PENALTY,RANK() OVER (ORDER BY DELAYSTARTRANGE) rank  FROM MASTERPENALTY)b)p,(select  a.DEL,a.ENTITYCODE,a.POLICYID,a.PENALTY,a.rank ,ROW_NUMBER()over(order by a.rank) row from(SELECT  DELAYSTARTRANGE DEL,ENTITYCODE,POLICYID,PENALTY,RANK() OVER (ORDER BY DELAYSTARTRANGE) rank,row_number() OVER (ORDER BY DELAYSTARTRANGE)row1   FROM MASTERPENALTY)a where a.row1>1 )q where p.row =q.row and p.ENTITYCODE=? AND p.POLICYID='0' )r)k ON  (k.DELAYSTARTRANGE < CAST( " + msssg + " as int)+ 1)  WHERE refno IS NOT NULL " + str + condition1 + strPar + " )ss ORDER BY dateorder DESC";  //sj
                                //commonquery = "SELECT  dateorder,refno,pr_name,pr_sex,PR_AGE,TPAZONE,hospname,hospadd,city,TREATDOCTOR ,PATIENTID , ip_opno,MEMBCATEGORY,PR_INSCOMP,pr_corp,EMPLOYER_VILLAGE ,EMPLOYER_TALUK ,EMPLOYER_DISTRICT,pr_polno,PR_TPAID,POLTYPE,PREM_RECIEPTNO,pr_add,village,district,FAMILYCARDTYPE,familytype,agentname,EMPLOYEENAME ,RELATION ,EMP_OCCUPATION ,adate,ddate,ROOMTYPE,(CONVERT(VARCHAR,cast(fstsubtime as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,CAST( fstsubtime as datetime),100),7)) fstsubtime,datetime,(CONVERT(VARCHAR,cast(AUTHORIZEDTIME as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,CAST( AUTHORIZEDTIME as datetime),100),7)) AUTHORIZEDTIME,TIMEDIFF,STATUS,TATI,hospcode,ADAILMENT ,PDIAGNOSIS1,ProposedLineTreatment,PACKAGE_PRO,PACKAGE_RATE,PREAUTHAMT,billamt,BILLTOT,APVR_AMT,(CASE CMO_AMT when NULL then NULL else (CMO_AMT - APVR_AMT) end ) CMODIFF_AMT,CMO_AMT,(CASE CLAIMHEAD_AMT when NULL then NULL else (CLAIMHEAD_AMT - APVR_AMT) end )CLAIMHEADDIFF_AMT,CLAIMHEAD_AMT,TOTALAPPAMOUNT ,  DELAYSTARTRANGE ,PENALTY ,(TOTALAPPAMOUNT * (PENALTY / 100)) PENALTYAMT  ,(TOTALAPPAMOUNT - (TOTALAPPAMOUNT * (PENALTY / 100))) NETPAYAMT,APVR_BY [Approved By],CMO_STATUS [CMO Status],CMO_BY [CMO ID],CLAIMHEAD_STATUS [ClaimsHead Status],CLAIMHEAD_BY [Claimhead ID],REMARKS,DRAFT_CREATION_TIME,VID,CLAIM_REMARKS FROM (SELECT k.*, g.*,h.hospadd,h.city,''fstsubtime,z.agentcode,z.agentname FROM ( SELECT ex.APVR_AMT,ex.CMO_AMT,ex.CLAIMHEAD_AMT,x.district,x.FAMILYCARDTYPE,x.village,x.familytype,a.refno,a.PR_TPAID,pr_name,mc.INSCOMPNAME PR_INSCOMP,pr_sex,PR_AGE,hospname,hospcode,TPAZONE,pr_corp,adate,DDATE,CONVERT(VARCHAR,CLAIMSUBTIME,103)+' '+RIGHT(CONVERT(VARCHAR,CLAIMSUBTIME,100),7) DATETIME ,claimprotime AUTHORIZEDTIME,CONVERT(varchar(6),DATEDIFF(second,claimsubtime,claimprotime)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,claimsubtime,claimprotime) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,claimsubtime,claimprotime) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,claimsubtime,claimprotime) % 60), 2) timediff,(ROUND(CAST(( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME)) AS INT )*1440,3)) timediff1,round(CAST(( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME)) AS INT),0)                                       timediff2,claimstatus status, claimsubtime dateorder,claimprotime dateorder1,'' VALID_TIME,'' TAT_V,CONVERT(varchar(6),DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 60), 2)                    TATI,CLAIMAPPAMOUNT TOTALAPPAMOUNT,pr_polno,pr_poltype poltype,TOTALAPPAMOUNT Preauthamt,'' billamt,pr_add,TPACODE,ip_opno,PDIAGNOSIS1,(CASE WHEN CHARINDEX('Years',pr_age,1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1)='3' THEN '0' + REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1) ='0' THEN '0' END END END)agegroup ,SUBSTRING(A.RELATION,CHARINDEX('|',A.RELATION)+1,30) RELATION ,C.ROOMTYPE ,C.ROOMRENT ,x.MEMBCATEGORY ,x.PREM_RECIEPTNO ,x.EMP_OCCUPATION ,x.EMPLOYER_VILLAGE ,x.EMPLOYER_TALUK ,x.EMPLOYER_DISTRICT, ((CASE d.INVESTIGATION when NULL then '' else 'Investigations: ' + d.INVESTIGATION + '; ' end)  +  (CASE d.INTENSIVECARE when NULL then '' else 'Intensive Care: ' + d.INTENSIVECARE + '; ' end)   +   (CASE d.MEDICALMANGEMENT when NULL then '' else 'Medical Management: ' + d.MEDICALMANGEMENT + '; ' end) + (CASE d.SURGICALMANAGEMENT when NULL then '' ELSE 'Surgical Management: ' + d.SURGICALMANAGEMENT + '; ' end )   +  (CASE d.PROPOSEDOTHERS when NULL then '' else 'Other Treatments: ' + d.PROPOSEDOTHERS + ';' end) ) ProposedLineTreatment,e.REMARKS,c.PACKAGE_PRO,c.PACKAGE_RATE ,a.EMPLOYEENAME ,d.ADAILMENT ,c.TREATDOCTOR ,c.PATIENTID,ex.BILLTOT,ex.APVR_BY,a.REFERAL_TYPE,a.REFERRER_ID,a.DATE_OF_REFERAL,ex.CMO_STATUS,ex.CMO_BY,ex.CLAIMHEAD_STATUS,ex.CLAIMHEAD_BY,e.CLAIM_REMARKS,convert(VARCHAR, CAST(  PD.SUBMIT_DATE AS DATETIME),103)+' '+RIGHT(convert(VARCHAR, CAST(  PD.SUBMIT_DATE AS DATETIME),100),7) DRAFT_CREATION_TIME,CG.VID FROM PATIENTINFODETAILS a LEFT OUTER JOIN MASTERINSURANCECOMPANY mc ON(mc.INSCOMPCODE=a.PR_INSCOMP),TPADETAILS e LEFT OUTER JOIN PREAUTH_DRAFT PD ON e.REFNO=PD.REFNO LEFT OUTER JOIN (SELECT X.REFNO,x.VID FROM CGHS_CLAIM_VALID X WHERE HID=(SELECT MAX(HID)HID FROM CGHS_CLAIM_VALID where REFNO=x.REFNO)) CG ON e.REFNO=CG.REFNO,HOSPDETAILS c,EXTENDED_CLAIMS ex,TPACLAIMSINFO b,PATIENTMEDIDETAIL d LEFT OUTER JOIN PPN_PATADDINFO x ON(d.refno=x.refno) WHERE  a.refno=b.refno AND a.refno=c.refno  AND a.refno=e.refno AND a.refno=d.refno AND a.refno=ex.refno AND c.CLAIM_HIST_TABLE_SZ=ex.HID AND CLAIMSTATUS<>'UNSUBMITTED' AND tpacode=? and (LEN(c.CommiteAppFile)>2 and c.CommiteAppFile is not null) " + condition + " " + dateSearchCommand + " )g  LEFT OUTER JOIN(SELECT hospcode,(CAST(hno as varchar) + ' ' + CAST(street as varchar) + ' ' + CAST(loc as varchar) + ' ' + CAST(areacode as varchar))hospadd,LOC city FROM MASTERHOSPITAL)h ON (g.hospcode=h.hospcode) LEFT OUTER JOIN PAYER_MEMBDEMOGRAPHIC z ON (z.memberid=g.PR_TPAID)  LEFT OUTER JOIN( SELECT * FROM(  select   p.DELAYSTARTRANGE DELAYSTARTRANGE,CAST(p.PENALTY as int)PENALTY,q.DEL NEXT_TS_START from(select  b.DELAYSTARTRANGE,b.ENTITYCODE,b.POLICYID,b.PENALTY,b.rank,ROW_NUMBER()over(order by b.rank) row from(SELECT  DELAYSTARTRANGE ,ENTITYCODE,POLICYID,PENALTY,RANK() OVER (ORDER BY DELAYSTARTRANGE) rank  FROM MASTERPENALTY)b)p,(select  a.DEL,a.ENTITYCODE,a.POLICYID,a.PENALTY,a.rank ,ROW_NUMBER()over(order by a.rank) row from(SELECT  DELAYSTARTRANGE DEL,ENTITYCODE,POLICYID,PENALTY,RANK() OVER (ORDER BY DELAYSTARTRANGE) rank,row_number() OVER (ORDER BY DELAYSTARTRANGE)row1   FROM MASTERPENALTY)a where a.row1>1 )q where p.row =q.row and p.ENTITYCODE=? AND p.POLICYID='0' )r)k ON  (k.DELAYSTARTRANGE < CAST( " + msssg + " as int)+ 1)  WHERE refno IS NOT NULL " + str + condition1 + strPar + " )ss ORDER BY dateorder DESC";  //amit
                            	//Added by Raj Sharma on 9-Aug-13: Committee Approved Amount
                                commonquery = "SELECT  dateorder,refno,pr_name,pr_sex,PR_AGE,TPAZONE,hospname,hospadd,city,TREATDOCTOR ,PATIENTID , ip_opno,MEMBCATEGORY,PR_INSCOMP,pr_corp,EMPLOYER_VILLAGE ,EMPLOYER_TALUK ,EMPLOYER_DISTRICT,pr_polno,PR_TPAID,POLTYPE,PREM_RECIEPTNO,pr_add,village,district,FAMILYCARDTYPE,familytype,agentname,EMPLOYEENAME ,RELATION ,EMP_OCCUPATION ,adate,ddate,ROOMTYPE,(CONVERT(VARCHAR,cast(fstsubtime as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,CAST( fstsubtime as datetime),100),7)) fstsubtime,datetime,(CONVERT(VARCHAR,cast(AUTHORIZEDTIME as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,CAST( AUTHORIZEDTIME as datetime),100),7)) AUTHORIZEDTIME,TIMEDIFF,STATUS,TATI,hospcode,ADAILMENT ,PDIAGNOSIS1,ProposedLineTreatment,PACKAGE_PRO,PACKAGE_RATE,PREAUTHAMT,billamt,BILLTOT,APVR_AMT,(CASE CMO_AMT when NULL then NULL else (CMO_AMT - APVR_AMT) end ) CMODIFF_AMT,CMO_AMT,(CASE CLAIMHEAD_AMT when NULL then NULL else (CLAIMHEAD_AMT - APVR_AMT) end )CLAIMHEADDIFF_AMT,CLAIMHEAD_AMT,TOTALAPPAMOUNT ,  DELAYSTARTRANGE ,PENALTY ,(TOTALAPPAMOUNT * (PENALTY / 100)) PENALTYAMT  ,(TOTALAPPAMOUNT - (TOTALAPPAMOUNT * (PENALTY / 100))) NETPAYAMT,APVR_BY [Approved By],CMO_STATUS [CMO Status],CMO_BY [CMO ID],CLAIMHEAD_STATUS [ClaimsHead Status],CLAIMHEAD_BY [Claimhead ID],REMARKS,DRAFT_CREATION_TIME,VID,CLAIM_REMARKS,COMMTAPPAMOUNT[Committee Approved Amount] FROM (SELECT k.*, g.*,h.hospadd,h.city,''fstsubtime,'' agentcode,'' agentname FROM ( SELECT ex.APVR_AMT,ex.CMO_AMT,ex.CLAIMHEAD_AMT,x.district,x.FAMILYCARDTYPE,x.village,x.familytype,a.refno,a.PR_TPAID,pr_name,mc.INSCOMPNAME PR_INSCOMP,pr_sex,PR_AGE,hospname,hospcode,TPAZONE,pr_corp,adate,DDATE,CONVERT(VARCHAR,CLAIMSUBTIME,103)+' '+RIGHT(CONVERT(VARCHAR,CLAIMSUBTIME,100),7) DATETIME ,claimprotime AUTHORIZEDTIME,CONVERT(varchar(6),DATEDIFF(second,claimsubtime,claimprotime)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,claimsubtime,claimprotime) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,claimsubtime,claimprotime) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,claimsubtime,claimprotime) % 60), 2) timediff,(ROUND(CAST(( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME)) AS INT )*1440,3)) timediff1,round(CAST(( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME)) AS INT),0)                                       timediff2,claimstatus status, claimsubtime dateorder,claimprotime dateorder1,'' VALID_TIME,'' TAT_V,CONVERT(varchar(6),DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 60), 2)                    TATI,CLAIMAPPAMOUNT TOTALAPPAMOUNT,pr_polno,pr_poltype poltype,TOTALAPPAMOUNT Preauthamt,'' billamt,pr_add,TPACODE,ip_opno,PDIAGNOSIS1,(CASE WHEN CHARINDEX('Years',pr_age,1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1)='3' THEN '0' + REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1) ='0' THEN '0' END END END)agegroup ,SUBSTRING(A.RELATION,CHARINDEX('|',A.RELATION)+1,30) RELATION ,C.ROOMTYPE ,C.ROOMRENT ,x.MEMBCATEGORY ,x.PREM_RECIEPTNO ,x.EMP_OCCUPATION ,x.EMPLOYER_VILLAGE ,x.EMPLOYER_TALUK ,x.EMPLOYER_DISTRICT, ((CASE d.INVESTIGATION when NULL then '' else 'Investigations: ' + d.INVESTIGATION + '; ' end)  +  (CASE d.INTENSIVECARE when NULL then '' else 'Intensive Care: ' + d.INTENSIVECARE + '; ' end)   +   (CASE d.MEDICALMANGEMENT when NULL then '' else 'Medical Management: ' + d.MEDICALMANGEMENT + '; ' end) + (CASE d.SURGICALMANAGEMENT when NULL then '' ELSE 'Surgical Management: ' + d.SURGICALMANAGEMENT + '; ' end )   +  (CASE d.PROPOSEDOTHERS when NULL then '' else 'Other Treatments: ' + d.PROPOSEDOTHERS + ';' end) ) ProposedLineTreatment,e.REMARKS,c.PACKAGE_PRO,c.PACKAGE_RATE ,a.EMPLOYEENAME ,d.ADAILMENT ,c.TREATDOCTOR ,c.PATIENTID,ex.BILLTOT,ex.APVR_BY,a.REFERAL_TYPE,a.REFERRER_ID,a.DATE_OF_REFERAL,ex.CMO_STATUS,ex.CMO_BY,ex.CLAIMHEAD_STATUS,ex.CLAIMHEAD_BY,e.CLAIM_REMARKS,convert(VARCHAR, CAST(  PD.SUBMIT_DATE AS DATETIME),103)+' '+RIGHT(convert(VARCHAR, CAST(  PD.SUBMIT_DATE AS DATETIME),100),7) DRAFT_CREATION_TIME,CG.VID,ex.COMMTAPPAMOUNT, ps.PKG_CATEGORY FROM PATIENTINFODETAILS a LEFT OUTER JOIN MASTERINSURANCECOMPANY mc ON(mc.INSCOMPCODE=a.PR_INSCOMP),TPADETAILS e LEFT OUTER JOIN PREAUTH_DRAFT PD ON e.REFNO=PD.REFNO LEFT OUTER JOIN (SELECT X.REFNO,x.VID FROM CGHS_CLAIM_VALID X WHERE HID=(SELECT MAX(HID)HID FROM CGHS_CLAIM_VALID where REFNO=x.REFNO)) CG ON e.REFNO=CG.REFNO,EXTENDED_CLAIMS ex,TPACLAIMSINFO b,PATIENTMEDIDETAIL d LEFT OUTER JOIN PPN_PATADDINFO x ON(d.refno=x.refno) , HOSPDETAILS c LEFT OUTER JOIN PACKAGE_SPECIALITY ps ON (c.PACKAGE_PRO=ps.PROCEDURECODE AND ps.ENTITYCODE=? ) WHERE  a.refno=b.refno AND a.refno=c.refno  AND a.refno=e.refno AND a.refno=d.refno AND a.refno=ex.refno AND c.CLAIM_HIST_TABLE_SZ=ex.HID AND CLAIMSTATUS<>'UNSUBMITTED' AND tpacode=? " + rptCondition + condition + " " + dateSearchCommand + " )g  LEFT OUTER JOIN(SELECT hospcode,(CAST(hno as varchar) + ' ' + CAST(street as varchar) + ' ' + CAST(loc as varchar) + ' ' + CAST(areacode as varchar))hospadd,LOC city FROM MASTERHOSPITAL)h ON (g.hospcode=h.hospcode) LEFT OUTER JOIN( SELECT * FROM(  select   p.DELAYSTARTRANGE DELAYSTARTRANGE,CAST(p.PENALTY as int)PENALTY,q.DEL NEXT_TS_START from(select  b.DELAYSTARTRANGE,b.ENTITYCODE,b.POLICYID,b.PENALTY,b.rank,ROW_NUMBER()over(order by b.rank) row from(SELECT  DELAYSTARTRANGE ,ENTITYCODE,POLICYID,PENALTY,RANK() OVER (ORDER BY DELAYSTARTRANGE) rank  FROM MASTERPENALTY)b)p,(select  a.DEL,a.ENTITYCODE,a.POLICYID,a.PENALTY,a.rank ,ROW_NUMBER()over(order by a.rank) row from(SELECT  DELAYSTARTRANGE DEL,ENTITYCODE,POLICYID,PENALTY,RANK() OVER (ORDER BY DELAYSTARTRANGE) rank,row_number() OVER (ORDER BY DELAYSTARTRANGE)row1   FROM MASTERPENALTY)a where a.row1>1 )q where p.row =q.row and p.ENTITYCODE=? AND p.POLICYID='0' )r)k ON  (k.DELAYSTARTRANGE < CAST( " + msssg + " as int)+ 1)  WHERE refno IS NOT NULL " + str + condition1 + strPar + " )ss ORDER BY dateorder DESC";  //amit
                                //commonquery = "SELECT  dateorder,refno,pr_name,pr_sex,PR_AGE,TPAZONE,hospname,hospadd,city,TREATDOCTOR ,PATIENTID , ip_opno,MEMBCATEGORY,PR_INSCOMP,pr_corp,EMPLOYER_VILLAGE ,EMPLOYER_TALUK ,EMPLOYER_DISTRICT,pr_polno,PR_TPAID,POLTYPE,PREM_RECIEPTNO,pr_add,village,district,FAMILYCARDTYPE,familytype,agentname,EMPLOYEENAME ,RELATION ,EMP_OCCUPATION ,adate,ddate,ROOMTYPE,(CONVERT(VARCHAR,cast(fstsubtime as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,CAST( fstsubtime as datetime),100),7)) fstsubtime,datetime,(CONVERT(VARCHAR,cast(AUTHORIZEDTIME as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,CAST( AUTHORIZEDTIME as datetime),100),7)) AUTHORIZEDTIME,TIMEDIFF,STATUS,TATI,hospcode,ADAILMENT ,PDIAGNOSIS1,ProposedLineTreatment,PACKAGE_PRO,PACKAGE_RATE,PREAUTHAMT,billamt,BILLTOT,APVR_AMT,(CASE CMO_AMT when NULL then NULL else (CMO_AMT - APVR_AMT) end ) CMODIFF_AMT,CMO_AMT,(CASE CLAIMHEAD_AMT when NULL then NULL else (CLAIMHEAD_AMT - APVR_AMT) end )CLAIMHEADDIFF_AMT,CLAIMHEAD_AMT,TOTALAPPAMOUNT ,  DELAYSTARTRANGE ,PENALTY ,(TOTALAPPAMOUNT * (PENALTY / 100)) PENALTYAMT  ,(TOTALAPPAMOUNT - (TOTALAPPAMOUNT * (PENALTY / 100))) NETPAYAMT,APVR_BY [Approved By],CMO_STATUS [CMO Status],CMO_BY [CMO ID],CLAIMHEAD_STATUS [ClaimsHead Status],CLAIMHEAD_BY [Claimhead ID],REMARKS,DRAFT_CREATION_TIME,VID,CLAIM_REMARKS,COMMTAPPAMOUNT[Committee Approved Amount] FROM (SELECT k.*, g.*,h.hospadd,h.city,''fstsubtime,z.agentcode,z.agentname FROM ( SELECT ex.APVR_AMT,ex.CMO_AMT,ex.CLAIMHEAD_AMT,x.district,x.FAMILYCARDTYPE,x.village,x.familytype,a.refno,a.PR_TPAID,pr_name,mc.INSCOMPNAME PR_INSCOMP,pr_sex,PR_AGE,hospname,hospcode,TPAZONE,pr_corp,adate,DDATE,CONVERT(VARCHAR,CLAIMSUBTIME,103)+' '+RIGHT(CONVERT(VARCHAR,CLAIMSUBTIME,100),7) DATETIME ,claimprotime AUTHORIZEDTIME,CONVERT(varchar(6),DATEDIFF(second,claimsubtime,claimprotime)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,claimsubtime,claimprotime) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,claimsubtime,claimprotime) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,claimsubtime,claimprotime) % 60), 2) timediff,(ROUND(CAST(( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME)) AS INT )*1440,3)) timediff1,round(CAST(( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME)) AS INT),0)                                       timediff2,claimstatus status, claimsubtime dateorder,claimprotime dateorder1,'' VALID_TIME,'' TAT_V,CONVERT(varchar(6),DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 60), 2)                    TATI,CLAIMAPPAMOUNT TOTALAPPAMOUNT,pr_polno,pr_poltype poltype,TOTALAPPAMOUNT Preauthamt,'' billamt,pr_add,TPACODE,ip_opno,PDIAGNOSIS1,(CASE WHEN CHARINDEX('Years',pr_age,1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1)='3' THEN '0' + REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1) ='0' THEN '0' END END END)agegroup ,SUBSTRING(A.RELATION,CHARINDEX('|',A.RELATION)+1,30) RELATION ,C.ROOMTYPE ,C.ROOMRENT ,x.MEMBCATEGORY ,x.PREM_RECIEPTNO ,x.EMP_OCCUPATION ,x.EMPLOYER_VILLAGE ,x.EMPLOYER_TALUK ,x.EMPLOYER_DISTRICT, ((CASE d.INVESTIGATION when NULL then '' else 'Investigations: ' + d.INVESTIGATION + '; ' end)  +  (CASE d.INTENSIVECARE when NULL then '' else 'Intensive Care: ' + d.INTENSIVECARE + '; ' end)   +   (CASE d.MEDICALMANGEMENT when NULL then '' else 'Medical Management: ' + d.MEDICALMANGEMENT + '; ' end) + (CASE d.SURGICALMANAGEMENT when NULL then '' ELSE 'Surgical Management: ' + d.SURGICALMANAGEMENT + '; ' end )   +  (CASE d.PROPOSEDOTHERS when NULL then '' else 'Other Treatments: ' + d.PROPOSEDOTHERS + ';' end) ) ProposedLineTreatment,e.REMARKS,c.PACKAGE_PRO,c.PACKAGE_RATE ,a.EMPLOYEENAME ,d.ADAILMENT ,c.TREATDOCTOR ,c.PATIENTID,ex.BILLTOT,ex.APVR_BY,a.REFERAL_TYPE,a.REFERRER_ID,a.DATE_OF_REFERAL,ex.CMO_STATUS,ex.CMO_BY,ex.CLAIMHEAD_STATUS,ex.CLAIMHEAD_BY,e.CLAIM_REMARKS,convert(VARCHAR, CAST(  PD.SUBMIT_DATE AS DATETIME),103)+' '+RIGHT(convert(VARCHAR, CAST(  PD.SUBMIT_DATE AS DATETIME),100),7) DRAFT_CREATION_TIME,CG.VID,ex.COMMTAPPAMOUNT, ps.PKG_CATEGORY FROM PATIENTINFODETAILS a LEFT OUTER JOIN MASTERINSURANCECOMPANY mc ON(mc.INSCOMPCODE=a.PR_INSCOMP),TPADETAILS e LEFT OUTER JOIN PREAUTH_DRAFT PD ON e.REFNO=PD.REFNO LEFT OUTER JOIN (SELECT X.REFNO,x.VID FROM CGHS_CLAIM_VALID X WHERE HID=(SELECT MAX(HID)HID FROM CGHS_CLAIM_VALID where REFNO=x.REFNO)) CG ON e.REFNO=CG.REFNO,EXTENDED_CLAIMS ex,TPACLAIMSINFO b,PATIENTMEDIDETAIL d LEFT OUTER JOIN PPN_PATADDINFO x ON(d.refno=x.refno) , HOSPDETAILS c LEFT OUTER JOIN PACKAGE_SPECIALITY ps ON (c.PACKAGE_PRO=ps.PROCEDURECODE AND ps.ENTITYCODE=? ) WHERE  a.refno=b.refno AND a.refno=c.refno  AND a.refno=e.refno AND a.refno=d.refno AND a.refno=ex.refno AND c.CLAIM_HIST_TABLE_SZ=ex.HID AND CLAIMSTATUS<>'UNSUBMITTED' AND tpacode=? " + rptCondition + condition + " " + dateSearchCommand + " )g  LEFT OUTER JOIN(SELECT hospcode,(CAST(hno as varchar) + ' ' + CAST(street as varchar) + ' ' + CAST(loc as varchar) + ' ' + CAST(areacode as varchar))hospadd,LOC city FROM MASTERHOSPITAL)h ON (g.hospcode=h.hospcode) LEFT OUTER JOIN PAYER_MEMBDEMOGRAPHIC z ON (z.memberid=g.PR_TPAID)  LEFT OUTER JOIN( SELECT * FROM(  select   p.DELAYSTARTRANGE DELAYSTARTRANGE,CAST(p.PENALTY as int)PENALTY,q.DEL NEXT_TS_START from(select  b.DELAYSTARTRANGE,b.ENTITYCODE,b.POLICYID,b.PENALTY,b.rank,ROW_NUMBER()over(order by b.rank) row from(SELECT  DELAYSTARTRANGE ,ENTITYCODE,POLICYID,PENALTY,RANK() OVER (ORDER BY DELAYSTARTRANGE) rank  FROM MASTERPENALTY)b)p,(select  a.DEL,a.ENTITYCODE,a.POLICYID,a.PENALTY,a.rank ,ROW_NUMBER()over(order by a.rank) row from(SELECT  DELAYSTARTRANGE DEL,ENTITYCODE,POLICYID,PENALTY,RANK() OVER (ORDER BY DELAYSTARTRANGE) rank,row_number() OVER (ORDER BY DELAYSTARTRANGE)row1   FROM MASTERPENALTY)a where a.row1>1 )q where p.row =q.row and p.ENTITYCODE=? AND p.POLICYID='0' )r)k ON  (k.DELAYSTARTRANGE < CAST( " + msssg + " as int)+ 1)  WHERE refno IS NOT NULL " + str + condition1 + strPar + " )ss ORDER BY dateorder DESC";  //amit
                                //commonquery = "SELECT  dateorder,refno,pr_name,pr_sex,PR_AGE,TPAZONE,hospname,hospadd,city,TREATDOCTOR ,PATIENTID , ip_opno,MEMBCATEGORY,PR_INSCOMP,pr_corp,EMPLOYER_VILLAGE ,EMPLOYER_TALUK ,EMPLOYER_DISTRICT,pr_polno,PR_TPAID,POLTYPE,PREM_RECIEPTNO,pr_add,village,district,FAMILYCARDTYPE,familytype,agentname,EMPLOYEENAME ,RELATION ,EMP_OCCUPATION ,adate,ddate,ROOMTYPE,(CONVERT(VARCHAR,cast(fstsubtime as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,CAST( fstsubtime as datetime),100),7)) fstsubtime,datetime,(CONVERT(VARCHAR,cast(AUTHORIZEDTIME as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,CAST( AUTHORIZEDTIME as datetime),100),7)) AUTHORIZEDTIME,TIMEDIFF,STATUS,TATI,hospcode,ADAILMENT ,PDIAGNOSIS1,ProposedLineTreatment,PACKAGE_PRO,PACKAGE_RATE,PREAUTHAMT,billamt,BILLTOT,APVR_AMT,(CASE CMO_AMT when NULL then NULL else (CMO_AMT - APVR_AMT) end ) CMODIFF_AMT,CMO_AMT,(CASE CLAIMHEAD_AMT when NULL then NULL else (CLAIMHEAD_AMT - APVR_AMT) end )CLAIMHEADDIFF_AMT,CLAIMHEAD_AMT,TOTALAPPAMOUNT ,  DELAYSTARTRANGE ,PENALTY ,(TOTALAPPAMOUNT * (PENALTY / 100)) PENALTYAMT  ,(TOTALAPPAMOUNT - (TOTALAPPAMOUNT * (PENALTY / 100))) NETPAYAMT,APVR_BY [Approved By],CMO_STATUS [CMO Status],CMO_BY [CMO ID],CLAIMHEAD_STATUS [ClaimsHead Status],CLAIMHEAD_BY [Claimhead ID],REMARKS,DRAFT_CREATION_TIME,VID,CLAIM_REMARKS,COMMTAPPAMOUNT[Committee Approved Amount] FROM (SELECT k.*, g.*,h.hospadd,h.city,''fstsubtime,z.agentcode,z.agentname FROM ( SELECT ex.APVR_AMT,ex.CMO_AMT,ex.CLAIMHEAD_AMT,x.district,x.FAMILYCARDTYPE,x.village,x.familytype,a.refno,a.PR_TPAID,pr_name,mc.INSCOMPNAME PR_INSCOMP,pr_sex,PR_AGE,hospname,hospcode,TPAZONE,pr_corp,adate,DDATE,CONVERT(VARCHAR,CLAIMSUBTIME,103)+' '+RIGHT(CONVERT(VARCHAR,CLAIMSUBTIME,100),7) DATETIME ,claimprotime AUTHORIZEDTIME,CONVERT(varchar(6),DATEDIFF(second,claimsubtime,claimprotime)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,claimsubtime,claimprotime) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,claimsubtime,claimprotime) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,claimsubtime,claimprotime) % 60), 2) timediff,(ROUND(CAST(( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME)) AS INT )*1440,3)) timediff1,round(CAST(( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME)) AS INT),0)                                       timediff2,claimstatus status, claimsubtime dateorder,claimprotime dateorder1,'' VALID_TIME,'' TAT_V,CONVERT(varchar(6),DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 60), 2)                    TATI,CLAIMAPPAMOUNT TOTALAPPAMOUNT,pr_polno,pr_poltype poltype,TOTALAPPAMOUNT Preauthamt,'' billamt,pr_add,TPACODE,ip_opno,PDIAGNOSIS1,(CASE WHEN CHARINDEX('Years',pr_age,1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1)='3' THEN '0' + REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1) ='0' THEN '0' END END END)agegroup ,SUBSTRING(A.RELATION,CHARINDEX('|',A.RELATION)+1,30) RELATION ,C.ROOMTYPE ,C.ROOMRENT ,x.MEMBCATEGORY ,x.PREM_RECIEPTNO ,x.EMP_OCCUPATION ,x.EMPLOYER_VILLAGE ,x.EMPLOYER_TALUK ,x.EMPLOYER_DISTRICT, ((CASE d.INVESTIGATION when NULL then '' else 'Investigations: ' + d.INVESTIGATION + '; ' end)  +  (CASE d.INTENSIVECARE when NULL then '' else 'Intensive Care: ' + d.INTENSIVECARE + '; ' end)   +   (CASE d.MEDICALMANGEMENT when NULL then '' else 'Medical Management: ' + d.MEDICALMANGEMENT + '; ' end) + (CASE d.SURGICALMANAGEMENT when NULL then '' ELSE 'Surgical Management: ' + d.SURGICALMANAGEMENT + '; ' end )   +  (CASE d.PROPOSEDOTHERS when NULL then '' else 'Other Treatments: ' + d.PROPOSEDOTHERS + ';' end) ) ProposedLineTreatment,e.REMARKS,c.PACKAGE_PRO,c.PACKAGE_RATE ,a.EMPLOYEENAME ,d.ADAILMENT ,c.TREATDOCTOR ,c.PATIENTID,ex.BILLTOT,ex.APVR_BY,a.REFERAL_TYPE,a.REFERRER_ID,a.DATE_OF_REFERAL,ex.CMO_STATUS,ex.CMO_BY,ex.CLAIMHEAD_STATUS,ex.CLAIMHEAD_BY,e.CLAIM_REMARKS,convert(VARCHAR, CAST(  PD.SUBMIT_DATE AS DATETIME),103)+' '+RIGHT(convert(VARCHAR, CAST(  PD.SUBMIT_DATE AS DATETIME),100),7) DRAFT_CREATION_TIME,CG.VID,ex.COMMTAPPAMOUNT FROM PATIENTINFODETAILS a LEFT OUTER JOIN MASTERINSURANCECOMPANY mc ON(mc.INSCOMPCODE=a.PR_INSCOMP),TPADETAILS e LEFT OUTER JOIN PREAUTH_DRAFT PD ON e.REFNO=PD.REFNO LEFT OUTER JOIN (SELECT X.REFNO,x.VID FROM CGHS_CLAIM_VALID X WHERE HID=(SELECT MAX(HID)HID FROM CGHS_CLAIM_VALID where REFNO=x.REFNO)) CG ON e.REFNO=CG.REFNO,HOSPDETAILS c,EXTENDED_CLAIMS ex,TPACLAIMSINFO b,PATIENTMEDIDETAIL d LEFT OUTER JOIN PPN_PATADDINFO x ON(d.refno=x.refno) WHERE  a.refno=b.refno AND a.refno=c.refno  AND a.refno=e.refno AND a.refno=d.refno AND a.refno=ex.refno AND c.CLAIM_HIST_TABLE_SZ=ex.HID AND CLAIMSTATUS<>'UNSUBMITTED' AND tpacode=? and (LEN(c.CommiteAppFile)>2 and c.CommiteAppFile is not null) " + condition + " " + dateSearchCommand + " )g  LEFT OUTER JOIN(SELECT hospcode,(CAST(hno as varchar) + ' ' + CAST(street as varchar) + ' ' + CAST(loc as varchar) + ' ' + CAST(areacode as varchar))hospadd,LOC city FROM MASTERHOSPITAL)h ON (g.hospcode=h.hospcode) LEFT OUTER JOIN PAYER_MEMBDEMOGRAPHIC z ON (z.memberid=g.PR_TPAID)  LEFT OUTER JOIN( SELECT * FROM(  select   p.DELAYSTARTRANGE DELAYSTARTRANGE,CAST(p.PENALTY as int)PENALTY,q.DEL NEXT_TS_START from(select  b.DELAYSTARTRANGE,b.ENTITYCODE,b.POLICYID,b.PENALTY,b.rank,ROW_NUMBER()over(order by b.rank) row from(SELECT  DELAYSTARTRANGE ,ENTITYCODE,POLICYID,PENALTY,RANK() OVER (ORDER BY DELAYSTARTRANGE) rank  FROM MASTERPENALTY)b)p,(select  a.DEL,a.ENTITYCODE,a.POLICYID,a.PENALTY,a.rank ,ROW_NUMBER()over(order by a.rank) row from(SELECT  DELAYSTARTRANGE DEL,ENTITYCODE,POLICYID,PENALTY,RANK() OVER (ORDER BY DELAYSTARTRANGE) rank,row_number() OVER (ORDER BY DELAYSTARTRANGE)row1   FROM MASTERPENALTY)a where a.row1>1 )q where p.row =q.row and p.ENTITYCODE=? AND p.POLICYID='0' )r)k ON  (k.DELAYSTARTRANGE < CAST( " + msssg + " as int)+ 1)  WHERE refno IS NOT NULL " + str + condition1 + strPar + " )ss ORDER BY dateorder DESC";  //amit
                                //End
							}
                        }
                    }
                    else
                    {
                        if ((entitycode.Contains("CGHS")) || (entitycode.Contains("ECHS")))
                        {
                            commonquery = "SELECT a.*,CONVERT(VARCHAR,b.datetime1,103)+' '+ RIGHT(CONVERT(VARCHAR,b.DATETIME1,100),7) FirstDATE,''hospadd FROM ( SELECT a.refno,pr_name,hospname,pr_tpa,TPAZONE,pr_corp,adate,ddate,CONVERT(VARCHAR,DATETIME_NEW,103)+' '+ RIGHT(CONVERT(VARCHAR,DATETIME_NEW,100),7) DATETIME ,CONVERT(VARCHAR,authorizedtime,103)+' '+ RIGHT(CONVERT(VARCHAR,authorizedtime,100),7) AUTHORIZEDTIME, CONVERT(varchar(6),DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 60), 2) timediff,(ROUND(CAST(( CAST(authorizedtime as DATETIME)-CAST(DATETIME_NEW AS DATETIME)) AS INT )*1440,3)) timediff1,round(CAST(( CAST(authorizedtime as DATETIME)-CAST(DATETIME_NEW AS DATETIME)) AS INT)*24,0) timediff2,preauthstatus status, DATETIME_NEW dateorder,CONVERT(DATETIME,authorizedtime,101) dateorder1,CONVERT(VARCHAR,b.VTIME,103)+' '+ RIGHT(CONVERT(VARCHAR,b.VTIME,100),7) VALID_TIME,b.vtime dateorder2,CONVERT(varchar(6),DATEDIFF(second,b.vtime,DATETIME_NEW)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,b.vtime,DATETIME_NEW) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,b.vtime,DATETIME_NEW) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,b.vtime,DATETIME_NEW) % 60), 2) TAT_V,CONVERT(varchar(6),DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 60), 2) TATI,TOTALAPPAMOUNT,b.VREMARKS Validator_remarks,CASE WHEN tparesponse  IS  NULL THEN ''  ELSE REMARKSP END payer_remarks,vid,pr_add,ip_opno,PDIAGNOSIS1,(CASE WHEN CHARINDEX('Years',pr_age,1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1)='3' THEN '0' + REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1) ='0' THEN '0' END END END)agegroup FROM " + viewname + " a LEFT OUTER JOIN CGHS_PREAUTH_VALID b ON (a.REFNO=b.REFNO AND a.HIST_TABLE_SIZE=b.HID) WHERE a.refno IS NOT NULL " + condition + " " + dateSearchCommand + " )a ,HISTORYTABLE b WHERE a.REFNO=b.REFNO AND b.historyid='1' and a.refno is not null  " + condition1 + " ORDER BY dateorder DESC ";
                        }
                        else
                        {
                            if (timetype.Equals("FST"))
                            {
                                // commonquery = "SELECT dateorder,refno,pr_name,pr_sex,PR_AGE,TPAZONE,hospname,hospadd,city,TREATDOCTOR ,PATIENTID,ip_opno,MEMBCATEGORY,PR_INSCOMP,pr_corp,EMPLOYER_VILLAGE ,EMPLOYER_TALUK ,EMPLOYER_DISTRICT,pr_polno,PR_TPAID,POLTYPE,PREM_RECIEPTNO,pr_add,village,district,FAMILYCARDTYPE,familytype,agentname,EMPLOYEENAME ,RELATION ,EMP_OCCUPATION ,adate,ddate,ROOMTYPE,(CONVERT(VARCHAR,cast(fstsubtime as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,CAST( fstsubtime as datetime),100),7)) fstsubtime,datetime,(CONVERT(VARCHAR,cast(AUTHORIZEDTIME as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,CAST( AUTHORIZEDTIME as datetime),100),7)) AUTHORIZEDTIME,TIMEDIFF,STATUS,TATI,hospcode,ADAILMENT,PDIAGNOSIS1,ProposedLineTreatment,PACKAGE_PRO,PACKAGE_RATE,billamt,TOTALAPPAMOUNT,REMARKS FROM(SELECT g.*,h.hospadd,h.city ,z.agentcode,z.agentname FROM( SELECT c.*,d.fstsubtime fstsubtime FROM (SELECT x.district,x.FAMILYCARDTYPE,x.village,x.familytype,a.refno,PR_TPAID,pr_name,pr_sex,mc.INSCOMPNAME PR_INSCOMP,PR_AGE,hospname,hospcode ,TPAZONE,pr_corp,adate,DDATE,CONVERT(VARCHAR,DATETIME_NEW,103)+' '+ RIGHT(CONVERT(VARCHAR,DATETIME_NEW,100),7) DATETIME ,AUTHORIZEDTIME, CONVERT(varchar(6),DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 60), 2)timediff,(ROUND(CAST(( CAST(authorizedtime as DATETIME)-CAST(DATETIME_NEW AS DATETIME)) AS INT )*1440,3)) timediff1,'' timediff2,preauthstatus status, DATETIME_NEW dateorder ,CONVERT(DATETIME,authorizedtime,101) dateorder1,'' VALID_TIME,'' TAT_V,CONVERT(varchar(6),DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 60), 2) TATI,TOTALAPPAMOUNT,pr_polno,pr_poltype poltype,treatmentcost billamt,pr_add,TPACODE,ip_opno,PDIAGNOSIS1,(CASE WHEN CHARINDEX('Years',pr_age,1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1)='3' THEN '0' + REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1) ='0' THEN '0' END END END)agegroup,SUBSTRING(A.RELATION,CAST(CHARINDEX(A.RELATION,'|')AS int)+1,30) RELATION ,C.ROOMTYPE ,C.ROOMRENT ,x.MEMBCATEGORY ,x.PREM_RECIEPTNO ,x.EMP_OCCUPATION ,x.EMPLOYER_VILLAGE ,x.EMPLOYER_TALUK ,x.EMPLOYER_DISTRICT , ((CASE d.INVESTIGATION when NULL then '' else 'Investigations: ' + d.INVESTIGATION + '; ' end)  +  (CASE d.INTENSIVECARE when NULL then '' else 'Intensive Care: ' + d.INTENSIVECARE + '; ' end)   +   (CASE d.MEDICALMANGEMENT when NULL then '' else 'Medical Management: ' + d.MEDICALMANGEMENT + '; ' end) + (CASE d.SURGICALMANAGEMENT when NULL then '' ELSE 'Surgical Management: ' + d.SURGICALMANAGEMENT + '; ' end )   +  (CASE d.PROPOSEDOTHERS when NULL then '' else 'Other Treatments: ' + d.PROPOSEDOTHERS + ';' end) ) ProposedLineTreatment, b.REMARKS,c.PACKAGE_PRO,c.PACKAGE_RATE ,a.EMPLOYEENAME ,d.ADAILMENT ,c.TREATDOCTOR ,c.PATIENTID FROM PATIENTINFODETAILS a LEFT OUTER JOIN MASTERINSURANCECOMPANY mc ON(mc.INSCOMPCODE=a.PR_INSCOMP) ,TPADETAILS b,HOSPDETAILS c,PATIENTMEDIDETAIL d LEFT OUTER JOIN PPN_PATADDINFO x ON(d.refno=x.refno) WHERE  a.refno=b.refno AND a.refno=c.refno  AND a.refno=d.refno AND a.tpacode=?" + condition + " AND a.refno IS NOT NULL )c LEFT OUTER JOIN(SELECT refno,DATETIME1  fstsubtime FROM HISTORYTABLE WHERE historyid='1')d ON(c.refno=d.refno))g LEFT OUTER JOIN(SELECT hospcode,(CAST(hno as varchar) + ' ' + CAST(street as varchar) + ' ' + CAST(loc as varchar) + ' ' + CAST(areacode as varchar))hospadd,LOC city FROM MASTERHOSPITAL)h ON (g.hospcode=h.hospcode) LEFT OUTER JOIN PAYER_MEMBDEMOGRAPHIC z ON (z.memberid=g.PR_TPAID)  WHERE refno IS NOT NULL " + dateSearchCommand + " " + condition1 + " )r1  ORDER BY dateorder DESC";
                                //commonquery = "SELECT dateorder,refno,pr_name,pr_sex,PR_AGE,TPAZONE,hospname,hospadd,city,TREATDOCTOR ,PATIENTID,ip_opno,MEMBCATEGORY,PR_INSCOMP,pr_corp,EMPLOYER_VILLAGE ,EMPLOYER_TALUK ,EMPLOYER_DISTRICT,pr_polno,PR_TPAID,POLTYPE,PREM_RECIEPTNO,pr_add,village,district,FAMILYCARDTYPE,familytype,agentname,EMPLOYEENAME ,RELATION ,EMP_OCCUPATION ,adate,ddate,ROOMTYPE,(CONVERT(VARCHAR,cast(fstsubtime as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,CAST( fstsubtime as datetime),100),7)) fstsubtime,datetime,(CONVERT(VARCHAR,cast(AUTHORIZEDTIME as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,CAST( AUTHORIZEDTIME as datetime),100),7)) AUTHORIZEDTIME,TIMEDIFF,STATUS,TATI,hospcode,ADAILMENT,PDIAGNOSIS1,ProposedLineTreatment,PACKAGE_PRO,PACKAGE_RATE,billamt,TOTALAPPAMOUNT,APPROVEDBY [Approved By],CMO_STATUS [CMO Status],CMO_BY [CMO ID],REMARKS,REFERAL_TYPE [Referal Type] ,REFERRER_ID [Referal ID],DATE_OF_REFERAL [Referal Date],REMARKS,DRAFT_CREATION_TIME,VID,CLAIM_REMARKS FROM(SELECT g.*,h.hospadd,h.city ,z.agentcode,z.agentname FROM( SELECT c.*,d.fstsubtime fstsubtime FROM (SELECT x.district,x.FAMILYCARDTYPE,x.village,x.familytype,a.refno,a.PR_TPAID,pr_name,pr_sex,mc.INSCOMPNAME PR_INSCOMP,PR_AGE,hospname,hospcode ,TPAZONE,pr_corp,adate,DDATE,CONVERT(VARCHAR,DATETIME_NEW,103)+' '+ RIGHT(CONVERT(VARCHAR,DATETIME_NEW,100),7) DATETIME ,AUTHORIZEDTIME, CONVERT(varchar(6),DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 60), 2)timediff,(ROUND(CAST(( CAST(authorizedtime as DATETIME)-CAST(DATETIME_NEW AS DATETIME)) AS INT )*1440,3)) timediff1,'' timediff2,preauthstatus status, DATETIME_NEW dateorder ,CONVERT(DATETIME,authorizedtime,101) dateorder1,'' VALID_TIME,'' TAT_V,CONVERT(varchar(6),DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 60), 2) TATI,TOTALAPPAMOUNT,pr_polno,pr_poltype poltype,treatmentcost billamt,pr_add,TPACODE,ip_opno,PDIAGNOSIS1,(CASE WHEN CHARINDEX('Years',pr_age,1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1)='3' THEN '0' + REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1) ='0' THEN '0' END END END)agegroup,SUBSTRING(A.RELATION,CAST(CHARINDEX(A.RELATION,'|')AS int)+1,30) RELATION ,C.ROOMTYPE ,C.ROOMRENT ,x.MEMBCATEGORY ,x.PREM_RECIEPTNO ,x.EMP_OCCUPATION ,x.EMPLOYER_VILLAGE ,x.EMPLOYER_TALUK ,x.EMPLOYER_DISTRICT , ((CASE d.INVESTIGATION when NULL then '' else 'Investigations: ' + d.INVESTIGATION + '; ' end)  +  (CASE d.INTENSIVECARE when NULL then '' else 'Intensive Care: ' + d.INTENSIVECARE + '; ' end)   +   (CASE d.MEDICALMANGEMENT when NULL then '' else 'Medical Management: ' + d.MEDICALMANGEMENT + '; ' end) + (CASE d.SURGICALMANAGEMENT when NULL then '' ELSE 'Surgical Management: ' + d.SURGICALMANAGEMENT + '; ' end )   +  (CASE d.PROPOSEDOTHERS when NULL then '' else 'Other Treatments: ' + d.PROPOSEDOTHERS + ';' end) ) ProposedLineTreatment, b.REMARKS,c.PACKAGE_PRO,c.PACKAGE_RATE ,a.EMPLOYEENAME ,d.ADAILMENT ,c.TREATDOCTOR ,c.PATIENTID,b.APPROVEDBY  ,x.CMO_STATUS,x.CMO_BY ,a.REFERAL_TYPE ,a.REFERRER_ID  ,CONVERT(VARCHAR ,a.DATE_OF_REFERAL ,103)DATE_OF_REFERAL,b.CLAIM_REMARKS,convert(VARCHAR, CAST(  PD.SUBMIT_DATE AS DATETIME),103)+' '+RIGHT(convert(VARCHAR, CAST(  PD.SUBMIT_DATE AS DATETIME),100),7) DRAFT_CREATION_TIME,CG.VID  FROM PATIENTINFODETAILS a LEFT OUTER JOIN MASTERINSURANCECOMPANY mc ON(mc.INSCOMPCODE=a.PR_INSCOMP) ,TPADETAILS b LEFT OUTER JOIN PREAUTH_DRAFT PD ON b.REFNO=PD.REFNO LEFT OUTER JOIN (SELECT X.REFNO,x.VID FROM CGHS_PREAUTH_VALID X WHERE HID=(SELECT MAX(HID)HID FROM CGHS_PREAUTH_VALID where REFNO=x.REFNO)) CG ON b.REFNO=CG.REFNO,HOSPDETAILS c,PATIENTMEDIDETAIL d LEFT OUTER JOIN PPN_PATADDINFO x ON(d.refno=x.refno) WHERE  a.refno=b.refno AND a.refno=c.refno  AND a.refno=d.refno AND a.tpacode=?  and (LEN(c.CommiteAppFile)>2 and c.CommiteAppFile is not null) " + condition + " AND a.refno IS NOT NULL )c LEFT OUTER JOIN(SELECT refno,DATETIME1  fstsubtime FROM HISTORYTABLE WHERE historyid='1')d ON(c.refno=d.refno))g LEFT OUTER JOIN(SELECT hospcode,(CAST(hno as varchar) + ' ' + CAST(street as varchar) + ' ' + CAST(loc as varchar) + ' ' + CAST(areacode as varchar))hospadd,LOC city FROM MASTERHOSPITAL)h ON (g.hospcode=h.hospcode) LEFT OUTER JOIN PAYER_MEMBDEMOGRAPHIC z ON (z.memberid=g.PR_TPAID)  WHERE refno IS NOT NULL " + dateSearchCommand + " " + condition1 + " )r1  ORDER BY dateorder DESC";
								//commonquery = "SELECT dateorder,refno,pr_name,pr_sex,PR_AGE,TPAZONE,hospname,hospadd,city,TREATDOCTOR ,PATIENTID,ip_opno,MEMBCATEGORY,PR_INSCOMP,pr_corp,EMPLOYER_VILLAGE ,EMPLOYER_TALUK ,EMPLOYER_DISTRICT,pr_polno,PR_TPAID,POLTYPE,PREM_RECIEPTNO,pr_add,village,district,FAMILYCARDTYPE,familytype,agentname,EMPLOYEENAME ,RELATION ,EMP_OCCUPATION ,adate,ddate,ROOMTYPE,(CONVERT(VARCHAR,cast(fstsubtime as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,CAST( fstsubtime as datetime),100),7)) fstsubtime,datetime,(CONVERT(VARCHAR,cast(AUTHORIZEDTIME as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,CAST( AUTHORIZEDTIME as datetime),100),7)) AUTHORIZEDTIME,TIMEDIFF,STATUS,TATI,hospcode,ADAILMENT,PDIAGNOSIS1,ProposedLineTreatment,PACKAGE_PRO,PACKAGE_RATE,billamt,TOTALAPPAMOUNT,APPROVEDBY [Approved By],CMO_STATUS [CMO Status],CMO_BY [CMO ID],REMARKS,REFERAL_TYPE [Referal Type] ,REFERRER_ID [Referal ID],DATE_OF_REFERAL [Referal Date],REMARKS,DRAFT_CREATION_TIME,VID,CLAIM_REMARKS ,COMMTAPPAMOUNT[Committee Approved Amount] FROM(SELECT g.*,h.hospadd,h.city ,z.agentcode,z.agentname FROM( SELECT c.*,d.fstsubtime fstsubtime FROM (SELECT x.district,x.FAMILYCARDTYPE,x.village,x.familytype,a.refno,a.PR_TPAID,pr_name,pr_sex,mc.INSCOMPNAME PR_INSCOMP,PR_AGE,hospname,hospcode ,TPAZONE,pr_corp,adate,DDATE,CONVERT(VARCHAR,DATETIME_NEW,103)+' '+ RIGHT(CONVERT(VARCHAR,DATETIME_NEW,100),7) DATETIME ,AUTHORIZEDTIME, CONVERT(varchar(6),DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 60), 2)timediff,(ROUND(CAST(( CAST(authorizedtime as DATETIME)-CAST(DATETIME_NEW AS DATETIME)) AS INT )*1440,3)) timediff1,'' timediff2,preauthstatus status, DATETIME_NEW dateorder ,CONVERT(DATETIME,authorizedtime,101) dateorder1,'' VALID_TIME,'' TAT_V,CONVERT(varchar(6),DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 60), 2) TATI,TOTALAPPAMOUNT,pr_polno,pr_poltype poltype,treatmentcost billamt,pr_add,TPACODE,ip_opno,PDIAGNOSIS1,(CASE WHEN CHARINDEX('Years',pr_age,1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1)='3' THEN '0' + REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1) ='0' THEN '0' END END END)agegroup,SUBSTRING(A.RELATION,CAST(CHARINDEX(A.RELATION,'|')AS int)+1,30) RELATION ,C.ROOMTYPE ,C.ROOMRENT ,x.MEMBCATEGORY ,x.PREM_RECIEPTNO ,x.EMP_OCCUPATION ,x.EMPLOYER_VILLAGE ,x.EMPLOYER_TALUK ,x.EMPLOYER_DISTRICT , ((CASE d.INVESTIGATION when NULL then '' else 'Investigations: ' + d.INVESTIGATION + '; ' end)  +  (CASE d.INTENSIVECARE when NULL then '' else 'Intensive Care: ' + d.INTENSIVECARE + '; ' end)   +   (CASE d.MEDICALMANGEMENT when NULL then '' else 'Medical Management: ' + d.MEDICALMANGEMENT + '; ' end) + (CASE d.SURGICALMANAGEMENT when NULL then '' ELSE 'Surgical Management: ' + d.SURGICALMANAGEMENT + '; ' end )   +  (CASE d.PROPOSEDOTHERS when NULL then '' else 'Other Treatments: ' + d.PROPOSEDOTHERS + ';' end) ) ProposedLineTreatment, b.REMARKS,c.PACKAGE_PRO,c.PACKAGE_RATE ,a.EMPLOYEENAME ,d.ADAILMENT ,c.TREATDOCTOR ,c.PATIENTID,b.APPROVEDBY  ,x.CMO_STATUS,x.CMO_BY ,a.REFERAL_TYPE ,a.REFERRER_ID  ,CONVERT(VARCHAR ,a.DATE_OF_REFERAL ,103)DATE_OF_REFERAL,b.CLAIM_REMARKS,convert(VARCHAR, CAST(  PD.SUBMIT_DATE AS DATETIME),103)+' '+RIGHT(convert(VARCHAR, CAST(  PD.SUBMIT_DATE AS DATETIME),100),7) DRAFT_CREATION_TIME,CG.VID ,b.COMMTAPPAMOUNT FROM PATIENTINFODETAILS a LEFT OUTER JOIN MASTERINSURANCECOMPANY mc ON(mc.INSCOMPCODE=a.PR_INSCOMP) ,TPADETAILS b LEFT OUTER JOIN PREAUTH_DRAFT PD ON b.REFNO=PD.REFNO LEFT OUTER JOIN (SELECT X.REFNO,x.VID FROM CGHS_PREAUTH_VALID X WHERE HID=(SELECT MAX(HID)HID FROM CGHS_PREAUTH_VALID where REFNO=x.REFNO)) CG ON b.REFNO=CG.REFNO,HOSPDETAILS c,PATIENTMEDIDETAIL d LEFT OUTER JOIN PPN_PATADDINFO x ON(d.refno=x.refno) WHERE  a.refno=b.refno AND a.refno=c.refno  AND a.refno=d.refno AND a.tpacode=?  and (LEN(c.CommiteAppFile)>2 and c.CommiteAppFile is not null) " + condition + " AND a.refno IS NOT NULL )c LEFT OUTER JOIN(SELECT refno,DATETIME1  fstsubtime FROM HISTORYTABLE WHERE historyid='1')d ON(c.refno=d.refno))g LEFT OUTER JOIN(SELECT hospcode,(CAST(hno as varchar) + ' ' + CAST(street as varchar) + ' ' + CAST(loc as varchar) + ' ' + CAST(areacode as varchar))hospadd,LOC city FROM MASTERHOSPITAL)h ON (g.hospcode=h.hospcode) LEFT OUTER JOIN PAYER_MEMBDEMOGRAPHIC z ON (z.memberid=g.PR_TPAID)  WHERE refno IS NOT NULL " + dateSearchCommand + " " + condition1 + " )r1  ORDER BY dateorder DESC";
                                commonquery = "SELECT dateorder,refno,pr_name,pr_sex,PR_AGE,TPAZONE,hospname,hospadd,city,TREATDOCTOR ,PATIENTID,ip_opno,MEMBCATEGORY,PR_INSCOMP,pr_corp,EMPLOYER_VILLAGE ,EMPLOYER_TALUK ,EMPLOYER_DISTRICT,pr_polno,PR_TPAID,POLTYPE,PREM_RECIEPTNO,pr_add,village,district,FAMILYCARDTYPE,familytype,agentname,EMPLOYEENAME ,RELATION ,EMP_OCCUPATION ,adate,ddate,ROOMTYPE,(CONVERT(VARCHAR,cast(fstsubtime as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,CAST( fstsubtime as datetime),100),7)) fstsubtime,datetime,(CONVERT(VARCHAR,cast(AUTHORIZEDTIME as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,CAST( AUTHORIZEDTIME as datetime),100),7)) AUTHORIZEDTIME,TIMEDIFF,STATUS,TATI,hospcode,ADAILMENT,PDIAGNOSIS1,ProposedLineTreatment,PACKAGE_PRO,PACKAGE_RATE,billamt,TOTALAPPAMOUNT,APPROVEDBY [Approved By],CMO_STATUS [CMO Status],CMO_BY [CMO ID],REMARKS,REFERAL_TYPE [Referal Type] ,REFERRER_ID [Referal ID],DATE_OF_REFERAL [Referal Date],REMARKS,DRAFT_CREATION_TIME,VID,CLAIM_REMARKS ,COMMTAPPAMOUNT[Committee Approved Amount] FROM(SELECT g.*,h.hospadd,h.city ,'' agentcode,'' agentname FROM( SELECT c.*,d.fstsubtime fstsubtime FROM (SELECT x.district,x.FAMILYCARDTYPE,x.village,x.familytype,a.refno,a.PR_TPAID,pr_name,pr_sex,mc.INSCOMPNAME PR_INSCOMP,PR_AGE,hospname,hospcode ,TPAZONE,pr_corp,adate,DDATE,CONVERT(VARCHAR,DATETIME_NEW,103)+' '+ RIGHT(CONVERT(VARCHAR,DATETIME_NEW,100),7) DATETIME ,AUTHORIZEDTIME, CONVERT(varchar(6),DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 60), 2)timediff,(ROUND(CAST(( CAST(authorizedtime as DATETIME)-CAST(DATETIME_NEW AS DATETIME)) AS INT )*1440,3)) timediff1,'' timediff2,preauthstatus status, DATETIME_NEW dateorder ,CONVERT(DATETIME,authorizedtime,101) dateorder1,'' VALID_TIME,'' TAT_V,CONVERT(varchar(6),DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 60), 2) TATI,TOTALAPPAMOUNT,pr_polno,pr_poltype poltype,treatmentcost billamt,pr_add,TPACODE,ip_opno,PDIAGNOSIS1,(CASE WHEN CHARINDEX('Years',pr_age,1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1)='3' THEN '0' + REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1) ='0' THEN '0' END END END)agegroup,SUBSTRING(A.RELATION,CAST(CHARINDEX(A.RELATION,'|')AS int)+1,30) RELATION ,C.ROOMTYPE ,C.ROOMRENT ,x.MEMBCATEGORY ,x.PREM_RECIEPTNO ,x.EMP_OCCUPATION ,x.EMPLOYER_VILLAGE ,x.EMPLOYER_TALUK ,x.EMPLOYER_DISTRICT , ((CASE d.INVESTIGATION when NULL then '' else 'Investigations: ' + d.INVESTIGATION + '; ' end)  +  (CASE d.INTENSIVECARE when NULL then '' else 'Intensive Care: ' + d.INTENSIVECARE + '; ' end)   +   (CASE d.MEDICALMANGEMENT when NULL then '' else 'Medical Management: ' + d.MEDICALMANGEMENT + '; ' end) + (CASE d.SURGICALMANAGEMENT when NULL then '' ELSE 'Surgical Management: ' + d.SURGICALMANAGEMENT + '; ' end )   +  (CASE d.PROPOSEDOTHERS when NULL then '' else 'Other Treatments: ' + d.PROPOSEDOTHERS + ';' end) ) ProposedLineTreatment, b.REMARKS,c.PACKAGE_PRO,c.PACKAGE_RATE ,a.EMPLOYEENAME ,d.ADAILMENT ,c.TREATDOCTOR ,c.PATIENTID,b.APPROVEDBY  ,x.CMO_STATUS,x.CMO_BY ,a.REFERAL_TYPE ,a.REFERRER_ID  ,CONVERT(VARCHAR ,a.DATE_OF_REFERAL ,103)DATE_OF_REFERAL,b.CLAIM_REMARKS,convert(VARCHAR, CAST(  PD.SUBMIT_DATE AS DATETIME),103)+' '+RIGHT(convert(VARCHAR, CAST(  PD.SUBMIT_DATE AS DATETIME),100),7) DRAFT_CREATION_TIME,VALIDATED_BY VID ,b.COMMTAPPAMOUNT, ps.PKG_CATEGORY FROM PATIENTINFODETAILS a LEFT OUTER JOIN MASTERINSURANCECOMPANY mc ON(mc.INSCOMPCODE=a.PR_INSCOMP) ,TPADETAILS b LEFT OUTER JOIN PREAUTH_DRAFT PD ON b.REFNO=PD.REFNO,PATIENTMEDIDETAIL d LEFT OUTER JOIN PPN_PATADDINFO x ON(d.refno=x.refno),HOSPDETAILS c LEFT OUTER JOIN PACKAGE_SPECIALITY ps ON (c.PACKAGE_PRO=ps.PROCEDURECODE AND ps.ENTITYCODE=?) WHERE  a.refno=b.refno AND a.refno=c.refno  AND a.refno=d.refno AND a.tpacode=?  " + rptCondition + condition + " AND a.refno IS NOT NULL )c LEFT OUTER JOIN(SELECT refno,DATETIME1  fstsubtime FROM HISTORYTABLE WHERE historyid='1')d ON(c.refno=d.refno))g LEFT OUTER JOIN(SELECT hospcode,(CAST(hno as varchar) + ' ' + CAST(street as varchar) + ' ' + CAST(loc as varchar) + ' ' + CAST(areacode as varchar))hospadd,LOC city FROM MASTERHOSPITAL)h ON (g.hospcode=h.hospcode) WHERE refno IS NOT NULL " + dateSearchCommand + " " + condition1 + " )r1  ORDER BY dateorder DESC";
                                //commonquery = "SELECT dateorder,refno,pr_name,pr_sex,PR_AGE,TPAZONE,hospname,hospadd,city,TREATDOCTOR ,PATIENTID,ip_opno,MEMBCATEGORY,PR_INSCOMP,pr_corp,EMPLOYER_VILLAGE ,EMPLOYER_TALUK ,EMPLOYER_DISTRICT,pr_polno,PR_TPAID,POLTYPE,PREM_RECIEPTNO,pr_add,village,district,FAMILYCARDTYPE,familytype,agentname,EMPLOYEENAME ,RELATION ,EMP_OCCUPATION ,adate,ddate,ROOMTYPE,(CONVERT(VARCHAR,cast(fstsubtime as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,CAST( fstsubtime as datetime),100),7)) fstsubtime,datetime,(CONVERT(VARCHAR,cast(AUTHORIZEDTIME as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,CAST( AUTHORIZEDTIME as datetime),100),7)) AUTHORIZEDTIME,TIMEDIFF,STATUS,TATI,hospcode,ADAILMENT,PDIAGNOSIS1,ProposedLineTreatment,PACKAGE_PRO,PACKAGE_RATE,billamt,TOTALAPPAMOUNT,APPROVEDBY [Approved By],CMO_STATUS [CMO Status],CMO_BY [CMO ID],REMARKS,REFERAL_TYPE [Referal Type] ,REFERRER_ID [Referal ID],DATE_OF_REFERAL [Referal Date],REMARKS,DRAFT_CREATION_TIME,VID,CLAIM_REMARKS ,COMMTAPPAMOUNT[Committee Approved Amount] FROM(SELECT g.*,h.hospadd,h.city ,z.agentcode,z.agentname FROM( SELECT c.*,d.fstsubtime fstsubtime FROM (SELECT x.district,x.FAMILYCARDTYPE,x.village,x.familytype,a.refno,a.PR_TPAID,pr_name,pr_sex,mc.INSCOMPNAME PR_INSCOMP,PR_AGE,hospname,hospcode ,TPAZONE,pr_corp,adate,DDATE,CONVERT(VARCHAR,DATETIME_NEW,103)+' '+ RIGHT(CONVERT(VARCHAR,DATETIME_NEW,100),7) DATETIME ,AUTHORIZEDTIME, CONVERT(varchar(6),DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 60), 2)timediff,(ROUND(CAST(( CAST(authorizedtime as DATETIME)-CAST(DATETIME_NEW AS DATETIME)) AS INT )*1440,3)) timediff1,'' timediff2,preauthstatus status, DATETIME_NEW dateorder ,CONVERT(DATETIME,authorizedtime,101) dateorder1,'' VALID_TIME,'' TAT_V,CONVERT(varchar(6),DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 60), 2) TATI,TOTALAPPAMOUNT,pr_polno,pr_poltype poltype,treatmentcost billamt,pr_add,TPACODE,ip_opno,PDIAGNOSIS1,(CASE WHEN CHARINDEX('Years',pr_age,1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1)='3' THEN '0' + REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1) ='0' THEN '0' END END END)agegroup,SUBSTRING(A.RELATION,CAST(CHARINDEX(A.RELATION,'|')AS int)+1,30) RELATION ,C.ROOMTYPE ,C.ROOMRENT ,x.MEMBCATEGORY ,x.PREM_RECIEPTNO ,x.EMP_OCCUPATION ,x.EMPLOYER_VILLAGE ,x.EMPLOYER_TALUK ,x.EMPLOYER_DISTRICT , ((CASE d.INVESTIGATION when NULL then '' else 'Investigations: ' + d.INVESTIGATION + '; ' end)  +  (CASE d.INTENSIVECARE when NULL then '' else 'Intensive Care: ' + d.INTENSIVECARE + '; ' end)   +   (CASE d.MEDICALMANGEMENT when NULL then '' else 'Medical Management: ' + d.MEDICALMANGEMENT + '; ' end) + (CASE d.SURGICALMANAGEMENT when NULL then '' ELSE 'Surgical Management: ' + d.SURGICALMANAGEMENT + '; ' end )   +  (CASE d.PROPOSEDOTHERS when NULL then '' else 'Other Treatments: ' + d.PROPOSEDOTHERS + ';' end) ) ProposedLineTreatment, b.REMARKS,c.PACKAGE_PRO,c.PACKAGE_RATE ,a.EMPLOYEENAME ,d.ADAILMENT ,c.TREATDOCTOR ,c.PATIENTID,b.APPROVEDBY  ,x.CMO_STATUS,x.CMO_BY ,a.REFERAL_TYPE ,a.REFERRER_ID  ,CONVERT(VARCHAR ,a.DATE_OF_REFERAL ,103)DATE_OF_REFERAL,b.CLAIM_REMARKS,convert(VARCHAR, CAST(  PD.SUBMIT_DATE AS DATETIME),103)+' '+RIGHT(convert(VARCHAR, CAST(  PD.SUBMIT_DATE AS DATETIME),100),7) DRAFT_CREATION_TIME,CG.VID ,b.COMMTAPPAMOUNT, ps.PKG_CATEGORY FROM PATIENTINFODETAILS a LEFT OUTER JOIN MASTERINSURANCECOMPANY mc ON(mc.INSCOMPCODE=a.PR_INSCOMP) ,TPADETAILS b LEFT OUTER JOIN PREAUTH_DRAFT PD ON b.REFNO=PD.REFNO LEFT OUTER JOIN (SELECT X.REFNO,x.VID FROM CGHS_PREAUTH_VALID X WHERE HID=(SELECT MAX(HID)HID FROM CGHS_PREAUTH_VALID where REFNO=x.REFNO)) CG ON b.REFNO=CG.REFNO,PATIENTMEDIDETAIL d LEFT OUTER JOIN PPN_PATADDINFO x ON(d.refno=x.refno),HOSPDETAILS c LEFT OUTER JOIN PACKAGE_SPECIALITY ps ON (c.PACKAGE_PRO=ps.PROCEDURECODE AND ps.ENTITYCODE=?) WHERE  a.refno=b.refno AND a.refno=c.refno  AND a.refno=d.refno AND a.tpacode=?  " + rptCondition + condition + " AND a.refno IS NOT NULL )c LEFT OUTER JOIN(SELECT refno,DATETIME1  fstsubtime FROM HISTORYTABLE WHERE historyid='1')d ON(c.refno=d.refno))g LEFT OUTER JOIN(SELECT hospcode,(CAST(hno as varchar) + ' ' + CAST(street as varchar) + ' ' + CAST(loc as varchar) + ' ' + CAST(areacode as varchar))hospadd,LOC city FROM MASTERHOSPITAL)h ON (g.hospcode=h.hospcode) LEFT OUTER JOIN PAYER_MEMBDEMOGRAPHIC z ON (z.memberid=g.PR_TPAID)  WHERE refno IS NOT NULL " + dateSearchCommand + " " + condition1 + " )r1  ORDER BY dateorder DESC";
                                //commonquery = "SELECT dateorder,refno,pr_name,pr_sex,PR_AGE,TPAZONE,hospname,hospadd,city,TREATDOCTOR ,PATIENTID,ip_opno,MEMBCATEGORY,PR_INSCOMP,pr_corp,EMPLOYER_VILLAGE ,EMPLOYER_TALUK ,EMPLOYER_DISTRICT,pr_polno,PR_TPAID,POLTYPE,PREM_RECIEPTNO,pr_add,village,district,FAMILYCARDTYPE,familytype,agentname,EMPLOYEENAME ,RELATION ,EMP_OCCUPATION ,adate,ddate,ROOMTYPE,(CONVERT(VARCHAR,cast(fstsubtime as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,CAST( fstsubtime as datetime),100),7)) fstsubtime,datetime,(CONVERT(VARCHAR,cast(AUTHORIZEDTIME as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,CAST( AUTHORIZEDTIME as datetime),100),7)) AUTHORIZEDTIME,TIMEDIFF,STATUS,TATI,hospcode,ADAILMENT,PDIAGNOSIS1,ProposedLineTreatment,PACKAGE_PRO,PACKAGE_RATE,billamt,TOTALAPPAMOUNT,APPROVEDBY [Approved By],CMO_STATUS [CMO Status],CMO_BY [CMO ID],REMARKS,REFERAL_TYPE [Referal Type] ,REFERRER_ID [Referal ID],DATE_OF_REFERAL [Referal Date],REMARKS,DRAFT_CREATION_TIME,VID,CLAIM_REMARKS ,COMMTAPPAMOUNT[Committee Approved Amount] FROM(SELECT g.*,h.hospadd,h.city ,z.agentcode,z.agentname FROM( SELECT c.*,d.fstsubtime fstsubtime FROM (SELECT x.district,x.FAMILYCARDTYPE,x.village,x.familytype,a.refno,a.PR_TPAID,pr_name,pr_sex,mc.INSCOMPNAME PR_INSCOMP,PR_AGE,hospname,hospcode ,TPAZONE,pr_corp,adate,DDATE,CONVERT(VARCHAR,DATETIME_NEW,103)+' '+ RIGHT(CONVERT(VARCHAR,DATETIME_NEW,100),7) DATETIME ,AUTHORIZEDTIME, CONVERT(varchar(6),DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 60), 2)timediff,(ROUND(CAST(( CAST(authorizedtime as DATETIME)-CAST(DATETIME_NEW AS DATETIME)) AS INT )*1440,3)) timediff1,'' timediff2,preauthstatus status, DATETIME_NEW dateorder ,CONVERT(DATETIME,authorizedtime,101) dateorder1,'' VALID_TIME,'' TAT_V,CONVERT(varchar(6),DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 60), 2) TATI,TOTALAPPAMOUNT,pr_polno,pr_poltype poltype,treatmentcost billamt,pr_add,TPACODE,ip_opno,PDIAGNOSIS1,(CASE WHEN CHARINDEX('Years',pr_age,1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1)='3' THEN '0' + REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1) ='0' THEN '0' END END END)agegroup,SUBSTRING(A.RELATION,CAST(CHARINDEX(A.RELATION,'|')AS int)+1,30) RELATION ,C.ROOMTYPE ,C.ROOMRENT ,x.MEMBCATEGORY ,x.PREM_RECIEPTNO ,x.EMP_OCCUPATION ,x.EMPLOYER_VILLAGE ,x.EMPLOYER_TALUK ,x.EMPLOYER_DISTRICT , ((CASE d.INVESTIGATION when NULL then '' else 'Investigations: ' + d.INVESTIGATION + '; ' end)  +  (CASE d.INTENSIVECARE when NULL then '' else 'Intensive Care: ' + d.INTENSIVECARE + '; ' end)   +   (CASE d.MEDICALMANGEMENT when NULL then '' else 'Medical Management: ' + d.MEDICALMANGEMENT + '; ' end) + (CASE d.SURGICALMANAGEMENT when NULL then '' ELSE 'Surgical Management: ' + d.SURGICALMANAGEMENT + '; ' end )   +  (CASE d.PROPOSEDOTHERS when NULL then '' else 'Other Treatments: ' + d.PROPOSEDOTHERS + ';' end) ) ProposedLineTreatment, b.REMARKS,c.PACKAGE_PRO,c.PACKAGE_RATE ,a.EMPLOYEENAME ,d.ADAILMENT ,c.TREATDOCTOR ,c.PATIENTID,b.APPROVEDBY  ,x.CMO_STATUS,x.CMO_BY ,a.REFERAL_TYPE ,a.REFERRER_ID  ,CONVERT(VARCHAR ,a.DATE_OF_REFERAL ,103)DATE_OF_REFERAL,b.CLAIM_REMARKS,convert(VARCHAR, CAST(  PD.SUBMIT_DATE AS DATETIME),103)+' '+RIGHT(convert(VARCHAR, CAST(  PD.SUBMIT_DATE AS DATETIME),100),7) DRAFT_CREATION_TIME,CG.VID ,b.COMMTAPPAMOUNT FROM PATIENTINFODETAILS a LEFT OUTER JOIN MASTERINSURANCECOMPANY mc ON(mc.INSCOMPCODE=a.PR_INSCOMP) ,TPADETAILS b LEFT OUTER JOIN PREAUTH_DRAFT PD ON b.REFNO=PD.REFNO LEFT OUTER JOIN (SELECT X.REFNO,x.VID FROM CGHS_PREAUTH_VALID X WHERE HID=(SELECT MAX(HID)HID FROM CGHS_PREAUTH_VALID where REFNO=x.REFNO)) CG ON b.REFNO=CG.REFNO,HOSPDETAILS c,PATIENTMEDIDETAIL d LEFT OUTER JOIN PPN_PATADDINFO x ON(d.refno=x.refno) WHERE  a.refno=b.refno AND a.refno=c.refno  AND a.refno=d.refno AND a.tpacode=?  and (LEN(c.CommiteAppFile)>2 and c.CommiteAppFile is not null) " + condition + " AND a.refno IS NOT NULL )c LEFT OUTER JOIN(SELECT refno,DATETIME1  fstsubtime FROM HISTORYTABLE WHERE historyid='1')d ON(c.refno=d.refno))g LEFT OUTER JOIN(SELECT hospcode,(CAST(hno as varchar) + ' ' + CAST(street as varchar) + ' ' + CAST(loc as varchar) + ' ' + CAST(areacode as varchar))hospadd,LOC city FROM MASTERHOSPITAL)h ON (g.hospcode=h.hospcode) LEFT OUTER JOIN PAYER_MEMBDEMOGRAPHIC z ON (z.memberid=g.PR_TPAID)  WHERE refno IS NOT NULL " + dateSearchCommand + " " + condition1 + " )r1  ORDER BY dateorder DESC";
                            
                            }
                            else
                            {
                                //changed  commonquery = "SELECT dateorder,refno,pr_name,pr_sex,PR_AGE,TPAZONE,hospname,hospadd,city,TREATDOCTOR ,PATIENTID,ip_opno,MEMBCATEGORY,PR_INSCOMP,pr_corp,EMPLOYER_VILLAGE ,EMPLOYER_TALUK ,EMPLOYER_DISTRICT,pr_polno,PR_TPAID,POLTYPE,PREM_RECIEPTNO,pr_add,village,district,FAMILYCARDTYPE,familytype,agentname,EMPLOYEENAME ,RELATION ,EMP_OCCUPATION ,adate,ddate,ROOMTYPE,(CONVERT(VARCHAR,cast(fstsubtime as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,CAST( fstsubtime as datetime),100),7)) fstsubtime,datetime,(CONVERT(VARCHAR,cast(AUTHORIZEDTIME as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,CAST( AUTHORIZEDTIME as datetime),100),7)) AUTHORIZEDTIME,TIMEDIFF,STATUS,TATI,hospcode,ADAILMENT,PDIAGNOSIS1,ProposedLineTreatment,PACKAGE_PRO,PACKAGE_RATE,billamt,TOTALAPPAMOUNT,REMARKS FROM(SELECT g.*,h.hospadd,h.city ,z.agentcode,z.agentname FROM( SELECT c.*,d.fstsubtime fstsubtime FROM (SELECT x.district,x.FAMILYCARDTYPE,x.village,x.familytype,a.refno,PR_TPAID,pr_name,pr_sex,mc.INSCOMPNAME PR_INSCOMP,PR_AGE,hospname,hospcode ,TPAZONE,pr_corp,adate,DDATE,CONVERT(VARCHAR,DATETIME_NEW,103)+' '+ RIGHT(CONVERT(VARCHAR,DATETIME_NEW,100),7) DATETIME ,AUTHORIZEDTIME, CONVERT(varchar(6),DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 60), 2)timediff,(ROUND(CAST(( CAST(authorizedtime as DATETIME)-CAST(DATETIME_NEW AS DATETIME)) AS INT )*1440,3)) timediff1,'' timediff2,preauthstatus status, DATETIME_NEW dateorder ,CONVERT(DATETIME,authorizedtime,101) dateorder1,'' VALID_TIME,'' TAT_V,CONVERT(varchar(6),DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 60), 2) TATI,TOTALAPPAMOUNT,pr_polno,pr_poltype poltype,treatmentcost billamt,pr_add,TPACODE,ip_opno,PDIAGNOSIS1,(CASE WHEN CHARINDEX('Years',pr_age,1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1)='3' THEN '0' + REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1) ='0' THEN '0' END END END)agegroup,SUBSTRING(A.RELATION,CAST(CHARINDEX(A.RELATION,'|')AS int)+1,30) RELATION ,C.ROOMTYPE ,C.ROOMRENT ,x.MEMBCATEGORY ,x.PREM_RECIEPTNO ,x.EMP_OCCUPATION ,x.EMPLOYER_VILLAGE ,x.EMPLOYER_TALUK ,x.EMPLOYER_DISTRICT , ((CASE d.INVESTIGATION when NULL then '' else 'Investigations: ' + d.INVESTIGATION + '; ' end)  +  (CASE d.INTENSIVECARE when NULL then '' else 'Intensive Care: ' + d.INTENSIVECARE + '; ' end)   +   (CASE d.MEDICALMANGEMENT when NULL then '' else 'Medical Management: ' + d.MEDICALMANGEMENT + '; ' end) + (CASE d.SURGICALMANAGEMENT when NULL then '' ELSE 'Surgical Management: ' + d.SURGICALMANAGEMENT + '; ' end )   +  (CASE d.PROPOSEDOTHERS when NULL then '' else 'Other Treatments: ' + d.PROPOSEDOTHERS + ';' end) ) ProposedLineTreatment, b.REMARKS,c.PACKAGE_PRO,c.PACKAGE_RATE ,a.EMPLOYEENAME ,d.ADAILMENT ,c.TREATDOCTOR ,c.PATIENTID FROM PATIENTINFODETAILS a LEFT OUTER JOIN MASTERINSURANCECOMPANY mc ON(mc.INSCOMPCODE=a.PR_INSCOMP) ,TPADETAILS b,HOSPDETAILS c,PATIENTMEDIDETAIL d LEFT OUTER JOIN PPN_PATADDINFO x ON(d.refno=x.refno) WHERE  a.refno=b.refno AND a.refno=c.refno  AND a.refno=d.refno AND a.tpacode=?" + condition + " " + dateSearchCommand + "  AND a.refno IS NOT NULL )c LEFT OUTER JOIN(SELECT refno,DATETIME1  fstsubtime FROM HISTORYTABLE WHERE historyid='1')d ON(c.refno=d.refno))g LEFT OUTER JOIN(SELECT hospcode,(CAST(hno as varchar) + ' ' + CAST(street as varchar) + ' ' + CAST(loc as varchar) + ' ' + CAST(areacode as varchar))hospadd,LOC city FROM MASTERHOSPITAL)h ON (g.hospcode=h.hospcode) LEFT OUTER JOIN PAYER_MEMBDEMOGRAPHIC z ON (z.memberid=g.PR_TPAID)  WHERE refno IS NOT NULL  " + condition1 + " )r1  ORDER BY dateorder DESC";
                                //commonquery = "SELECT dateorder,refno,pr_name,pr_sex,PR_AGE,TPAZONE,hospname,hospadd,city,TREATDOCTOR ,PATIENTID,ip_opno,MEMBCATEGORY,PR_INSCOMP,pr_corp,EMPLOYER_VILLAGE ,EMPLOYER_TALUK ,EMPLOYER_DISTRICT,pr_polno,PR_TPAID,POLTYPE,PREM_RECIEPTNO,pr_add,village,district,FAMILYCARDTYPE,familytype,agentname,EMPLOYEENAME ,RELATION ,EMP_OCCUPATION ,adate,ddate,ROOMTYPE,(CONVERT(VARCHAR,cast(fstsubtime as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,CAST( fstsubtime as datetime),100),7)) fstsubtime,datetime,(CONVERT(VARCHAR,cast(AUTHORIZEDTIME as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,CAST( AUTHORIZEDTIME as datetime),100),7)) AUTHORIZEDTIME,TIMEDIFF,STATUS,TATI,hospcode,ADAILMENT,PDIAGNOSIS1,ProposedLineTreatment,PACKAGE_PRO,PACKAGE_RATE,billamt,TOTALAPPAMOUNT,APPROVEDBY [Approved By],CMO_STATUS [CMO Status],CMO_BY [CMO ID],REMARKS,REFERAL_TYPE [Referal Type] ,REFERRER_ID [Referal ID],DATE_OF_REFERAL [Referal Date],DRAFT_CREATION_TIME,VID,CLAIM_REMARKS FROM (SELECT g.*,h.hospadd,h.city ,z.agentcode,z.agentname FROM ( SELECT c.*,d.fstsubtime fstsubtime FROM  (SELECT x.district,x.FAMILYCARDTYPE,x.village,x.familytype,a.refno,a.PR_TPAID,pr_name,pr_sex,mc.INSCOMPNAME PR_INSCOMP,PR_AGE,hospname,hospcode ,TPAZONE,pr_corp,adate,DDATE,CONVERT(VARCHAR,DATETIME_NEW,103)+' '+ RIGHT(CONVERT(VARCHAR,DATETIME_NEW,100),7) DATETIME ,AUTHORIZEDTIME, CONVERT(varchar(6),DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 60), 2)timediff,(ROUND(CAST(( CAST(authorizedtime as DATETIME)-CAST(DATETIME_NEW AS DATETIME)) AS INT )*1440,3)) timediff1,'' timediff2,preauthstatus status, DATETIME_NEW dateorder ,CONVERT(DATETIME,authorizedtime,101) dateorder1,'' VALID_TIME,'' TAT_V,CONVERT(varchar(6),DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 60), 2) TATI,TOTALAPPAMOUNT,pr_polno,pr_poltype poltype,treatmentcost billamt,pr_add,TPACODE,ip_opno,PDIAGNOSIS1,(CASE WHEN CHARINDEX('Years',pr_age,1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1)='3' THEN '0' + REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1) ='0' THEN '0' END END END)agegroup,SUBSTRING(A.RELATION,CAST(CHARINDEX(A.RELATION,'|')AS int)+1,30) RELATION ,C.ROOMTYPE ,C.ROOMRENT ,x.MEMBCATEGORY ,x.PREM_RECIEPTNO ,x.EMP_OCCUPATION ,x.EMPLOYER_VILLAGE ,x.EMPLOYER_TALUK ,x.EMPLOYER_DISTRICT , ((CASE d.INVESTIGATION when NULL then '' else 'Investigations: ' + d.INVESTIGATION + '; ' end)  +  (CASE d.INTENSIVECARE when NULL then '' else 'Intensive Care: ' + d.INTENSIVECARE + '; ' end)   +   (CASE d.MEDICALMANGEMENT when NULL then '' else 'Medical Management: ' + d.MEDICALMANGEMENT + '; ' end) + (CASE d.SURGICALMANAGEMENT when NULL then '' ELSE 'Surgical Management: ' + d.SURGICALMANAGEMENT + '; ' end )   +  (CASE d.PROPOSEDOTHERS when NULL then '' else 'Other Treatments: ' + d.PROPOSEDOTHERS + ';' end) ) ProposedLineTreatment, b.REMARKS,c.PACKAGE_PRO,c.PACKAGE_RATE ,a.EMPLOYEENAME ,d.ADAILMENT ,c.TREATDOCTOR ,c.PATIENTID,b.APPROVEDBY  ,x.CMO_STATUS,x.CMO_BY ,a.REFERAL_TYPE ,a.REFERRER_ID  ,CONVERT(VARCHAR ,a.DATE_OF_REFERAL ,103)DATE_OF_REFERAL ,B.CLAIM_REMARKS,convert(VARCHAR, CAST(  PD.SUBMIT_DATE AS DATETIME),103)+' '+RIGHT(convert(VARCHAR, CAST(  PD.SUBMIT_DATE AS DATETIME),100),7) DRAFT_CREATION_TIME,CG.VID FROM PATIENTINFODETAILS a LEFT OUTER JOIN MASTERINSURANCECOMPANY mc ON(mc.INSCOMPCODE=a.PR_INSCOMP) ,TPADETAILS b LEFT OUTER JOIN PREAUTH_DRAFT PD ON b.REFNO=PD.REFNO LEFT OUTER JOIN (SELECT X.REFNO,x.VID FROM CGHS_PREAUTH_VALID X WHERE HID=(SELECT MAX(HID)HID FROM CGHS_PREAUTH_VALID where REFNO=x.REFNO)) CG ON b.REFNO=CG.REFNO,HOSPDETAILS c,PATIENTMEDIDETAIL d LEFT OUTER JOIN PPN_PATADDINFO x ON(d.refno=x.refno) WHERE  a.refno=b.refno AND a.refno=c.refno  AND a.refno=d.refno AND a.tpacode=? and (LEN(c.CommiteAppFile)>2 and c.CommiteAppFile is not null) " + condition + " " + dateSearchCommand + "  AND a.refno IS NOT NULL )c LEFT OUTER JOIN(SELECT refno,DATETIME1  fstsubtime FROM HISTORYTABLE WHERE historyid='1')d ON(c.refno=d.refno))g LEFT OUTER JOIN(SELECT hospcode,(CAST(hno as varchar) + ' ' + CAST(street as varchar) + ' ' + CAST(loc as varchar) + ' ' + CAST(areacode as varchar))hospadd,LOC city FROM MASTERHOSPITAL)h ON (g.hospcode=h.hospcode) LEFT OUTER JOIN PAYER_MEMBDEMOGRAPHIC z ON (z.memberid=g.PR_TPAID)  WHERE refno IS NOT NULL  " + condition1 + " )r1  ORDER BY dateorder DESC";
                                commonquery = "SELECT dateorder,refno,pr_name,pr_sex,PR_AGE,TPAZONE,hospname,hospadd,city,TREATDOCTOR ,PATIENTID,ip_opno,MEMBCATEGORY,PR_INSCOMP,pr_corp,EMPLOYER_VILLAGE ,EMPLOYER_TALUK ,EMPLOYER_DISTRICT,pr_polno,PR_TPAID,POLTYPE,PREM_RECIEPTNO,pr_add,village,district,FAMILYCARDTYPE,familytype,agentname,EMPLOYEENAME ,RELATION ,EMP_OCCUPATION ,adate,ddate,ROOMTYPE,(CONVERT(VARCHAR,cast(fstsubtime as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,CAST( fstsubtime as datetime),100),7)) fstsubtime,datetime,(CONVERT(VARCHAR,cast(AUTHORIZEDTIME as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,CAST( AUTHORIZEDTIME as datetime),100),7)) AUTHORIZEDTIME,TIMEDIFF,STATUS,TATI,hospcode,ADAILMENT,PDIAGNOSIS1,ProposedLineTreatment,PACKAGE_PRO,PACKAGE_RATE,billamt,TOTALAPPAMOUNT,APPROVEDBY [Approved By],CMO_STATUS [CMO Status],CMO_BY [CMO ID],REMARKS,REFERAL_TYPE [Referal Type] ,REFERRER_ID [Referal ID],DATE_OF_REFERAL [Referal Date],DRAFT_CREATION_TIME,VID,CLAIM_REMARKS ,COMMTAPPAMOUNT[Committee Approved Amount] FROM (SELECT g.*,h.hospadd,h.city ,'' agentcode,'' agentname FROM ( SELECT c.*,d.fstsubtime fstsubtime FROM  (SELECT x.district,x.FAMILYCARDTYPE,x.village,x.familytype,a.refno,a.PR_TPAID,pr_name,pr_sex,mc.INSCOMPNAME PR_INSCOMP,PR_AGE,hospname,hospcode ,TPAZONE,pr_corp,adate,DDATE,CONVERT(VARCHAR,DATETIME_NEW,103)+' '+ RIGHT(CONVERT(VARCHAR,DATETIME_NEW,100),7) DATETIME ,AUTHORIZEDTIME, CONVERT(varchar(6),DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 60), 2)timediff,(ROUND(CAST(( CAST(authorizedtime as DATETIME)-CAST(DATETIME_NEW AS DATETIME)) AS INT )*1440,3)) timediff1,'' timediff2,preauthstatus status, DATETIME_NEW dateorder ,CONVERT(DATETIME,authorizedtime,101) dateorder1,'' VALID_TIME,'' TAT_V,CONVERT(varchar(6),DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 60), 2) TATI,TOTALAPPAMOUNT,pr_polno,pr_poltype poltype,treatmentcost billamt,pr_add,TPACODE,ip_opno,PDIAGNOSIS1,(CASE WHEN CHARINDEX('Years',pr_age,1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1)='3' THEN '0' + REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1) ='0' THEN '0' END END END)agegroup,SUBSTRING(A.RELATION,CAST(CHARINDEX(A.RELATION,'|')AS int)+1,30) RELATION ,C.ROOMTYPE ,C.ROOMRENT ,x.MEMBCATEGORY ,x.PREM_RECIEPTNO ,x.EMP_OCCUPATION ,x.EMPLOYER_VILLAGE ,x.EMPLOYER_TALUK ,x.EMPLOYER_DISTRICT , ((CASE d.INVESTIGATION when NULL then '' else 'Investigations: ' + d.INVESTIGATION + '; ' end)  +  (CASE d.INTENSIVECARE when NULL then '' else 'Intensive Care: ' + d.INTENSIVECARE + '; ' end)   +   (CASE d.MEDICALMANGEMENT when NULL then '' else 'Medical Management: ' + d.MEDICALMANGEMENT + '; ' end) + (CASE d.SURGICALMANAGEMENT when NULL then '' ELSE 'Surgical Management: ' + d.SURGICALMANAGEMENT + '; ' end )   +  (CASE d.PROPOSEDOTHERS when NULL then '' else 'Other Treatments: ' + d.PROPOSEDOTHERS + ';' end) ) ProposedLineTreatment, b.REMARKS,c.PACKAGE_PRO,c.PACKAGE_RATE ,a.EMPLOYEENAME ,d.ADAILMENT ,c.TREATDOCTOR ,c.PATIENTID,b.APPROVEDBY  ,x.CMO_STATUS,x.CMO_BY ,a.REFERAL_TYPE ,a.REFERRER_ID  ,CONVERT(VARCHAR ,a.DATE_OF_REFERAL ,103)DATE_OF_REFERAL ,B.CLAIM_REMARKS,convert(VARCHAR, CAST(  PD.SUBMIT_DATE AS DATETIME),103)+' '+RIGHT(convert(VARCHAR, CAST(  PD.SUBMIT_DATE AS DATETIME),100),7) DRAFT_CREATION_TIME,VALIDATED_BY VID, b.COMMTAPPAMOUNT, ps.PKG_CATEGORY FROM PATIENTINFODETAILS a LEFT OUTER JOIN MASTERINSURANCECOMPANY mc ON(mc.INSCOMPCODE=a.PR_INSCOMP) ,TPADETAILS b LEFT OUTER JOIN PREAUTH_DRAFT PD ON b.REFNO=PD.REFNO, PATIENTMEDIDETAIL d LEFT OUTER JOIN PPN_PATADDINFO x ON(d.refno=x.refno),HOSPDETAILS c LEFT OUTER JOIN PACKAGE_SPECIALITY ps ON (c.PACKAGE_PRO=ps.PROCEDURECODE AND ps.ENTITYCODE=?) WHERE  a.refno=b.refno AND a.refno=c.refno  AND a.refno=d.refno AND a.tpacode=? " + rptCondition + condition + " " + dateSearchCommand + "  AND a.refno IS NOT NULL )c LEFT OUTER JOIN(SELECT refno,DATETIME1  fstsubtime FROM HISTORYTABLE WHERE historyid='1')d ON(c.refno=d.refno))g LEFT OUTER JOIN(SELECT hospcode,(CAST(hno as varchar) + ' ' + CAST(street as varchar) + ' ' + CAST(loc as varchar) + ' ' + CAST(areacode as varchar))hospadd,LOC city FROM MASTERHOSPITAL)h ON (g.hospcode=h.hospcode) WHERE refno IS NOT NULL  " + condition1 + " )r1  ORDER BY dateorder DESC";
                                //commonquery = "SELECT dateorder,refno,pr_name,pr_sex,PR_AGE,TPAZONE,hospname,hospadd,city,TREATDOCTOR ,PATIENTID,ip_opno,MEMBCATEGORY,PR_INSCOMP,pr_corp,EMPLOYER_VILLAGE ,EMPLOYER_TALUK ,EMPLOYER_DISTRICT,pr_polno,PR_TPAID,POLTYPE,PREM_RECIEPTNO,pr_add,village,district,FAMILYCARDTYPE,familytype,agentname,EMPLOYEENAME ,RELATION ,EMP_OCCUPATION ,adate,ddate,ROOMTYPE,(CONVERT(VARCHAR,cast(fstsubtime as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,CAST( fstsubtime as datetime),100),7)) fstsubtime,datetime,(CONVERT(VARCHAR,cast(AUTHORIZEDTIME as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,CAST( AUTHORIZEDTIME as datetime),100),7)) AUTHORIZEDTIME,TIMEDIFF,STATUS,TATI,hospcode,ADAILMENT,PDIAGNOSIS1,ProposedLineTreatment,PACKAGE_PRO,PACKAGE_RATE,billamt,TOTALAPPAMOUNT,APPROVEDBY [Approved By],CMO_STATUS [CMO Status],CMO_BY [CMO ID],REMARKS,REFERAL_TYPE [Referal Type] ,REFERRER_ID [Referal ID],DATE_OF_REFERAL [Referal Date],DRAFT_CREATION_TIME,VID,CLAIM_REMARKS ,COMMTAPPAMOUNT[Committee Approved Amount] FROM (SELECT g.*,h.hospadd,h.city ,z.agentcode,z.agentname FROM ( SELECT c.*,d.fstsubtime fstsubtime FROM  (SELECT x.district,x.FAMILYCARDTYPE,x.village,x.familytype,a.refno,a.PR_TPAID,pr_name,pr_sex,mc.INSCOMPNAME PR_INSCOMP,PR_AGE,hospname,hospcode ,TPAZONE,pr_corp,adate,DDATE,CONVERT(VARCHAR,DATETIME_NEW,103)+' '+ RIGHT(CONVERT(VARCHAR,DATETIME_NEW,100),7) DATETIME ,AUTHORIZEDTIME, CONVERT(varchar(6),DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 60), 2)timediff,(ROUND(CAST(( CAST(authorizedtime as DATETIME)-CAST(DATETIME_NEW AS DATETIME)) AS INT )*1440,3)) timediff1,'' timediff2,preauthstatus status, DATETIME_NEW dateorder ,CONVERT(DATETIME,authorizedtime,101) dateorder1,'' VALID_TIME,'' TAT_V,CONVERT(varchar(6),DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 60), 2) TATI,TOTALAPPAMOUNT,pr_polno,pr_poltype poltype,treatmentcost billamt,pr_add,TPACODE,ip_opno,PDIAGNOSIS1,(CASE WHEN CHARINDEX('Years',pr_age,1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1)='3' THEN '0' + REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1) ='0' THEN '0' END END END)agegroup,SUBSTRING(A.RELATION,CAST(CHARINDEX(A.RELATION,'|')AS int)+1,30) RELATION ,C.ROOMTYPE ,C.ROOMRENT ,x.MEMBCATEGORY ,x.PREM_RECIEPTNO ,x.EMP_OCCUPATION ,x.EMPLOYER_VILLAGE ,x.EMPLOYER_TALUK ,x.EMPLOYER_DISTRICT , ((CASE d.INVESTIGATION when NULL then '' else 'Investigations: ' + d.INVESTIGATION + '; ' end)  +  (CASE d.INTENSIVECARE when NULL then '' else 'Intensive Care: ' + d.INTENSIVECARE + '; ' end)   +   (CASE d.MEDICALMANGEMENT when NULL then '' else 'Medical Management: ' + d.MEDICALMANGEMENT + '; ' end) + (CASE d.SURGICALMANAGEMENT when NULL then '' ELSE 'Surgical Management: ' + d.SURGICALMANAGEMENT + '; ' end )   +  (CASE d.PROPOSEDOTHERS when NULL then '' else 'Other Treatments: ' + d.PROPOSEDOTHERS + ';' end) ) ProposedLineTreatment, b.REMARKS,c.PACKAGE_PRO,c.PACKAGE_RATE ,a.EMPLOYEENAME ,d.ADAILMENT ,c.TREATDOCTOR ,c.PATIENTID,b.APPROVEDBY  ,x.CMO_STATUS,x.CMO_BY ,a.REFERAL_TYPE ,a.REFERRER_ID  ,CONVERT(VARCHAR ,a.DATE_OF_REFERAL ,103)DATE_OF_REFERAL ,B.CLAIM_REMARKS,convert(VARCHAR, CAST(  PD.SUBMIT_DATE AS DATETIME),103)+' '+RIGHT(convert(VARCHAR, CAST(  PD.SUBMIT_DATE AS DATETIME),100),7) DRAFT_CREATION_TIME,CG.VID, b.COMMTAPPAMOUNT, ps.PKG_CATEGORY FROM PATIENTINFODETAILS a LEFT OUTER JOIN MASTERINSURANCECOMPANY mc ON(mc.INSCOMPCODE=a.PR_INSCOMP) ,TPADETAILS b LEFT OUTER JOIN PREAUTH_DRAFT PD ON b.REFNO=PD.REFNO LEFT OUTER JOIN (SELECT X.REFNO,x.VID FROM CGHS_PREAUTH_VALID X WHERE HID=(SELECT MAX(HID)HID FROM CGHS_PREAUTH_VALID where REFNO=x.REFNO)) CG ON b.REFNO=CG.REFNO, PATIENTMEDIDETAIL d LEFT OUTER JOIN PPN_PATADDINFO x ON(d.refno=x.refno),HOSPDETAILS c LEFT OUTER JOIN PACKAGE_SPECIALITY ps ON (c.PACKAGE_PRO=ps.PROCEDURECODE AND ps.ENTITYCODE=?) WHERE  a.refno=b.refno AND a.refno=c.refno  AND a.refno=d.refno AND a.tpacode=? " + rptCondition + condition + " " + dateSearchCommand + "  AND a.refno IS NOT NULL )c LEFT OUTER JOIN(SELECT refno,DATETIME1  fstsubtime FROM HISTORYTABLE WHERE historyid='1')d ON(c.refno=d.refno))g LEFT OUTER JOIN(SELECT hospcode,(CAST(hno as varchar) + ' ' + CAST(street as varchar) + ' ' + CAST(loc as varchar) + ' ' + CAST(areacode as varchar))hospadd,LOC city FROM MASTERHOSPITAL)h ON (g.hospcode=h.hospcode) LEFT OUTER JOIN PAYER_MEMBDEMOGRAPHIC z ON (z.memberid=g.PR_TPAID)  WHERE refno IS NOT NULL  " + condition1 + " )r1  ORDER BY dateorder DESC";
                                //commonquery = "SELECT dateorder,refno,pr_name,pr_sex,PR_AGE,TPAZONE,hospname,hospadd,city,TREATDOCTOR ,PATIENTID,ip_opno,MEMBCATEGORY,PR_INSCOMP,pr_corp,EMPLOYER_VILLAGE ,EMPLOYER_TALUK ,EMPLOYER_DISTRICT,pr_polno,PR_TPAID,POLTYPE,PREM_RECIEPTNO,pr_add,village,district,FAMILYCARDTYPE,familytype,agentname,EMPLOYEENAME ,RELATION ,EMP_OCCUPATION ,adate,ddate,ROOMTYPE,(CONVERT(VARCHAR,cast(fstsubtime as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,CAST( fstsubtime as datetime),100),7)) fstsubtime,datetime,(CONVERT(VARCHAR,cast(AUTHORIZEDTIME as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,CAST( AUTHORIZEDTIME as datetime),100),7)) AUTHORIZEDTIME,TIMEDIFF,STATUS,TATI,hospcode,ADAILMENT,PDIAGNOSIS1,ProposedLineTreatment,PACKAGE_PRO,PACKAGE_RATE,billamt,TOTALAPPAMOUNT,APPROVEDBY [Approved By],CMO_STATUS [CMO Status],CMO_BY [CMO ID],REMARKS,REFERAL_TYPE [Referal Type] ,REFERRER_ID [Referal ID],DATE_OF_REFERAL [Referal Date],DRAFT_CREATION_TIME,VID,CLAIM_REMARKS ,COMMTAPPAMOUNT[Committee Approved Amount] FROM (SELECT g.*,h.hospadd,h.city ,z.agentcode,z.agentname FROM ( SELECT c.*,d.fstsubtime fstsubtime FROM  (SELECT x.district,x.FAMILYCARDTYPE,x.village,x.familytype,a.refno,a.PR_TPAID,pr_name,pr_sex,mc.INSCOMPNAME PR_INSCOMP,PR_AGE,hospname,hospcode ,TPAZONE,pr_corp,adate,DDATE,CONVERT(VARCHAR,DATETIME_NEW,103)+' '+ RIGHT(CONVERT(VARCHAR,DATETIME_NEW,100),7) DATETIME ,AUTHORIZEDTIME, CONVERT(varchar(6),DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 60), 2)timediff,(ROUND(CAST(( CAST(authorizedtime as DATETIME)-CAST(DATETIME_NEW AS DATETIME)) AS INT )*1440,3)) timediff1,'' timediff2,preauthstatus status, DATETIME_NEW dateorder ,CONVERT(DATETIME,authorizedtime,101) dateorder1,'' VALID_TIME,'' TAT_V,CONVERT(varchar(6),DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 60), 2) TATI,TOTALAPPAMOUNT,pr_polno,pr_poltype poltype,treatmentcost billamt,pr_add,TPACODE,ip_opno,PDIAGNOSIS1,(CASE WHEN CHARINDEX('Years',pr_age,1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1)='3' THEN '0' + REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1) ='0' THEN '0' END END END)agegroup,SUBSTRING(A.RELATION,CAST(CHARINDEX(A.RELATION,'|')AS int)+1,30) RELATION ,C.ROOMTYPE ,C.ROOMRENT ,x.MEMBCATEGORY ,x.PREM_RECIEPTNO ,x.EMP_OCCUPATION ,x.EMPLOYER_VILLAGE ,x.EMPLOYER_TALUK ,x.EMPLOYER_DISTRICT , ((CASE d.INVESTIGATION when NULL then '' else 'Investigations: ' + d.INVESTIGATION + '; ' end)  +  (CASE d.INTENSIVECARE when NULL then '' else 'Intensive Care: ' + d.INTENSIVECARE + '; ' end)   +   (CASE d.MEDICALMANGEMENT when NULL then '' else 'Medical Management: ' + d.MEDICALMANGEMENT + '; ' end) + (CASE d.SURGICALMANAGEMENT when NULL then '' ELSE 'Surgical Management: ' + d.SURGICALMANAGEMENT + '; ' end )   +  (CASE d.PROPOSEDOTHERS when NULL then '' else 'Other Treatments: ' + d.PROPOSEDOTHERS + ';' end) ) ProposedLineTreatment, b.REMARKS,c.PACKAGE_PRO,c.PACKAGE_RATE ,a.EMPLOYEENAME ,d.ADAILMENT ,c.TREATDOCTOR ,c.PATIENTID,b.APPROVEDBY  ,x.CMO_STATUS,x.CMO_BY ,a.REFERAL_TYPE ,a.REFERRER_ID  ,CONVERT(VARCHAR ,a.DATE_OF_REFERAL ,103)DATE_OF_REFERAL ,B.CLAIM_REMARKS,convert(VARCHAR, CAST(  PD.SUBMIT_DATE AS DATETIME),103)+' '+RIGHT(convert(VARCHAR, CAST(  PD.SUBMIT_DATE AS DATETIME),100),7) DRAFT_CREATION_TIME,CG.VID, b.COMMTAPPAMOUNT FROM PATIENTINFODETAILS a LEFT OUTER JOIN MASTERINSURANCECOMPANY mc ON(mc.INSCOMPCODE=a.PR_INSCOMP) ,TPADETAILS b LEFT OUTER JOIN PREAUTH_DRAFT PD ON b.REFNO=PD.REFNO LEFT OUTER JOIN (SELECT X.REFNO,x.VID FROM CGHS_PREAUTH_VALID X WHERE HID=(SELECT MAX(HID)HID FROM CGHS_PREAUTH_VALID where REFNO=x.REFNO)) CG ON b.REFNO=CG.REFNO,HOSPDETAILS c,PATIENTMEDIDETAIL d LEFT OUTER JOIN PPN_PATADDINFO x ON(d.refno=x.refno) WHERE  a.refno=b.refno AND a.refno=c.refno  AND a.refno=d.refno AND a.tpacode=? and (LEN(c.CommiteAppFile)>2 and c.CommiteAppFile is not null) " + condition + " " + dateSearchCommand + "  AND a.refno IS NOT NULL )c LEFT OUTER JOIN(SELECT refno,DATETIME1  fstsubtime FROM HISTORYTABLE WHERE historyid='1')d ON(c.refno=d.refno))g LEFT OUTER JOIN(SELECT hospcode,(CAST(hno as varchar) + ' ' + CAST(street as varchar) + ' ' + CAST(loc as varchar) + ' ' + CAST(areacode as varchar))hospadd,LOC city FROM MASTERHOSPITAL)h ON (g.hospcode=h.hospcode) LEFT OUTER JOIN PAYER_MEMBDEMOGRAPHIC z ON (z.memberid=g.PR_TPAID)  WHERE refno IS NOT NULL  " + condition1 + " )r1  ORDER BY dateorder DESC";
                            }
                        }
                    }
                    break;
                case "HS":
                    if (TpaCode.Length > 3)
                    {
                        condition += " AND PR_INSCOMP=?";
                    }
                    if (hospcode.Length > 3)
                    {
                        condition += " AND hospcode=?";
                    }
                    if (status.Length > 3)
                    {
                        if (reqtype.Contains("Claims"))
                        {
                            condition += " AND e.CLAIMSTATUS =?";
                        }
                        else
                        {
                            condition += " AND preauthstatus =?";
                        }
                    }
                    if (tpazone.Length > 3)
                    {
                        condition += " AND TPAZONE =? ";
                    }

                    if (Village.Length > 3)
                    {
                        condition += " AND village =?";
                    }

                    if (District.Length > 3)
                    {
                        condition += " AND district =? ";
                    }

                    if (CardType.Length > 3)
                    {
                        condition += " AND FAMILYCARDTYPE =? ";
                    }

                    if (FamilyType.Length > 3)
                    {
                        condition += " AND FAMILYTYPE = ?";
                    }
                    if (Gender.Length > 3)
                    {
                        condition += " AND pr_sex =?";
                    }
                    if (TAT.Length > 3)
                    {
                        if (reqtype.Contains("Claims"))
                        {
                            condition += " and CAST( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME) AS INT)>=? and CAST( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME) AS INT)<? ";
                        }
                        else
                        {
                            condition += " and (cast(CAST(authorizedtime AS datetime)-cast(DATETIME_NEW as datetime) as INT)*24)>=? and (cast(CAST(authorizedtime AS datetime)-cast(DATETIME_NEW as datetime) as INT)*24)<? ";
                        }
                    }
                    if (Age1.Length > 3 && Age2.Length > 3)
                    {
                        condition1 += " AND agegroup between ? and ? ";
                    }
                    if (AgentCode.Length > 3)
                    {
                        condition1 += " AND z.AGENTCODE  = ? ";
                    }
                    if (reqtype.Contains("Claims"))
                    {
                        if (timetype.Equals("FST"))
                        {
                            // commonquery="SELECT  dateorder,refno,pr_name,pr_sex,PR_AGE,TPAZONE,hospname,hospadd,city,TREATDOCTOR ,PATIENTID , ip_opno,MEMBCATEGORY,PR_INSCOMP,pr_corp,EMPLOYER_VILLAGE ,EMPLOYER_TALUK ,EMPLOYER_DISTRICT,pr_polno,PR_TPAID,POLTYPE,PREM_RECIEPTNO,pr_add,village,district,FAMILYCARDTYPE,familytype,agentname,EMPLOYEENAME ,RELATION ,EMP_OCCUPATION ,adate,ddate,ROOMTYPE,(CONVERT(VARCHAR,cast(fstsubtime as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,CAST( fstsubtime as datetime),100),7)) fstsubtime,datetime,(CONVERT(VARCHAR,cast(AUTHORIZEDTIME as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,CAST( AUTHORIZEDTIME as datetime),100),7)) AUTHORIZEDTIME,TIMEDIFF,STATUS,TATI,hospcode,ADAILMENT ,PDIAGNOSIS1,ProposedLineTreatment,PACKAGE_PRO,PACKAGE_RATE,PREAUTHAMT,billamt,BILLTOT,APVR_AMT,(CASE CMO_AMT when NULL then NULL else (CMO_AMT - APVR_AMT) end ) CMODIFF_AMT,CMO_AMT,(CASE CLAIMHEAD_AMT when NULL then NULL else (CLAIMHEAD_AMT - APVR_AMT) end )CLAIMHEADDIFF_AMT,CLAIMHEAD_AMT,TOTALAPPAMOUNT ,  DELAYSTARTRANGE ,PENALTY ,(TOTALAPPAMOUNT * (PENALTY / 100)) PENALTYAMT  ,(TOTALAPPAMOUNT - (TOTALAPPAMOUNT * (PENALTY / 100))) NETPAYAMT  ,REMARKS FROM(SELECT k.*, g.*,h.hospadd,h.city,''fstsubtime,z.agentcode,z.agentname FROM (SELECT ex.APVR_AMT,ex.CMO_AMT,ex.CLAIMHEAD_AMT,x.district,x.FAMILYCARDTYPE,x.village,x.familytype,a.refno,PR_TPAID,pr_name,mc.INSCOMPNAME PR_INSCOMP,pr_sex,PR_AGE,hospname,hospcode,TPAZONE,pr_corp,adate,DDATE,CONVERT(VARCHAR,ch.CLAIMSUBTIME,103)+' '+RIGHT(CONVERT(VARCHAR,ch.CLAIMSUBTIME,100),7) DATETIME ,e.CLAIMPROTIME AUTHORIZEDTIME,CONVERT(varchar(6),DATEDIFF(second,ch.CLAIMSUBTIME,e.CLAIMPROTIME)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,ch.CLAIMSUBTIME,e.CLAIMPROTIME) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,ch.CLAIMSUBTIME,e.CLAIMPROTIME) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,ch.CLAIMSUBTIME,e.CLAIMPROTIME) % 60), 2) timediff,(ROUND(CAST(( CAST(e.CLAIMPROTIME as DATETIME)-CAST(ch.CLAIMSUBTIME AS DATETIME)) AS INT )*1440,3)) timediff1,round(CAST(( CAST(e.CLAIMPROTIME as DATETIME)-CAST(ch.CLAIMSUBTIME AS DATETIME)) AS INT),0) timediff2,e.CLAIMSTATUS status, ch.CLAIMSUBTIME dateorder,e.CLAIMPROTIME dateorder1,'' VALID_TIME,'' TAT_V,CONVERT(varchar(6),DATEDIFF(second,ch.CLAIMSUBTIME,CONVERT(DATETIME,b.DISCHARGEDATE,103))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,ch.CLAIMSUBTIME,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,ch.CLAIMSUBTIME,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,ch.CLAIMSUBTIME,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 60), 2) TATI,e.CLAIMAPPAMOUNT TOTALAPPAMOUNT,pr_polno,pr_poltype poltype,TOTALAPPAMOUNT Preauthamt,'' billamt,pr_add,TPACODE,ip_opno,PDIAGNOSIS1,(CASE WHEN CHARINDEX('Years',pr_age,1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1)='3' THEN '0' + REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1) ='0' THEN '0' END END END)agegroup ,SUBSTRING(A.RELATION,CHARINDEX('|',A.RELATION)+1,30) RELATION ,C.ROOMTYPE ,C.ROOMRENT ,x.MEMBCATEGORY ,x.PREM_RECIEPTNO ,x.EMP_OCCUPATION ,x.EMPLOYER_VILLAGE ,x.EMPLOYER_TALUK ,x.EMPLOYER_DISTRICT, ((CASE d.INVESTIGATION when NULL then '' else 'Investigations: ' + d.INVESTIGATION + '; ' end)  +  (CASE d.INTENSIVECARE when NULL then '' else 'Intensive Care: ' + d.INTENSIVECARE + '; ' end)   +   (CASE d.MEDICALMANGEMENT when NULL then '' else 'Medical Management: ' + d.MEDICALMANGEMENT + '; ' end) + (CASE d.SURGICALMANAGEMENT when NULL then '' ELSE 'Surgical Management: ' + d.SURGICALMANAGEMENT + '; ' end )   +  (CASE d.PROPOSEDOTHERS when NULL then '' else 'Other Treatments: ' + d.PROPOSEDOTHERS + ';' end) ) ProposedLineTreatment,e.REMARKS,c.PACKAGE_PRO,c.PACKAGE_RATE ,a.EMPLOYEENAME ,d.ADAILMENT ,c.TREATDOCTOR ,c.PATIENTID,ex.BILLTOT FROM PATIENTINFODETAILS a LEFT OUTER JOIN MASTERINSURANCECOMPANY mc ON(mc.INSCOMPCODE=a.PR_INSCOMP) left outer join CLAIMSHISTORYTABLE ch on(a.REFNO=ch.REFNO and HISTORYID='1') ,TPADETAILS e,HOSPDETAILS c,EXTENDED_CLAIMS ex,TPACLAIMSINFO b,PATIENTMEDIDETAIL d LEFT OUTER JOIN PPN_PATADDINFO x ON(d.refno=x.refno)  WHERE  a.refno=b.refno AND a.refno=c.refno  AND a.refno=e.refno AND a.refno=d.refno AND a.refno=ex.refno AND c.CLAIM_HIST_TABLE_SZ=ex.HID AND TPACODE='T_18193'   and CAST(ch.CLAIMSUBTIME AS DATETIME) between CONVERT(DATE,getdate()-3,103) and dateadd(day,1,CONVERT(DATE,getdate()-3,103))  )g  LEFT OUTER JOIN(SELECT hospcode,(CAST(hno as varchar) + ' ' + CAST(street as varchar) + ' ' + CAST(loc as varchar) + ' ' + CAST(areacode as varchar))hospadd,LOC city FROM MASTERHOSPITAL)h ON (g.hospcode=h.hospcode) LEFT OUTER JOIN PAYER_MEMBDEMOGRAPHIC z ON (z.memberid=g.PR_TPAID)  LEFT OUTER JOIN( SELECT * FROM(  select   p.DELAYSTARTRANGE DELAYSTARTRANGE,CAST(p.PENALTY as int)PENALTY,q.DEL NEXT_TS_START from(select  b.DELAYSTARTRANGE,b.ENTITYCODE,b.POLICYID,b.PENALTY,b.rank,ROW_NUMBER()over(order by b.rank) row from(SELECT  DELAYSTARTRANGE ,ENTITYCODE,POLICYID,PENALTY,RANK() OVER (ORDER BY DELAYSTARTRANGE) rank  FROM MASTERPENALTY)b)p,(select  a.DEL,a.ENTITYCODE,a.POLICYID,a.PENALTY,a.rank ,ROW_NUMBER()over(order by a.rank) row from(SELECT  DELAYSTARTRANGE DEL,ENTITYCODE,POLICYID,PENALTY,RANK() OVER (ORDER BY DELAYSTARTRANGE) rank,row_number() OVER (ORDER BY DELAYSTARTRANGE)row1   FROM MASTERPENALTY)a where a.row1>1 )q where p.row =q.row and p.ENTITYCODE='T_18193' AND p.POLICYID='0' )r)k ON  (k.DELAYSTARTRANGE < CAST( 0 as int)+ 1)  WHERE refno IS NOT NULL  )ss ORDER BY dateorder DESC";
                        }
                        else
                        {
                            commonquery = "SELECT dateorder,refno,pr_name,pr_sex,PR_AGE,hospname,pr_tpa,TPAZONE,pr_corp,adate,ddate,datetime,AUTHORIZEDTIME,TIMEDIFF,STATUS,TATI,pr_polno,POLTYPE,PREAUTHAMT,billamt,APVR_AMT,CMO_AMT,CLAIMHEAD_AMT,TOTALAPPAMOUNT,fstsubtime,hospcode,hospadd,pr_add,ip_opno,PDIAGNOSIS1 FROM(SELECT g.*,h.hospadd,''fstsubtime FROM(SELECT ex.APVR_AMT,ex.CMO_AMT,ex.CLAIMHEAD_AMT,a.refno,pr_name,pr_sex,PR_AGE,hospname,pr_tpa,hospcode,TPAZONE,pr_corp,adate,DDATE,CONVERT(VARCHAR,CLAIMSUBTIME,103)+' '+RIGHT(CONVERT(VARCHAR,CLAIMSUBTIME,100),7) DATETIME ,CONVERT(VARCHAR,claimprotime,103)+' '+RIGHT(CONVERT(VARCHAR,claimprotime,100),7) AUTHORIZEDTIME,CONVERT(varchar(6),DATEDIFF(second,claimsubtime,claimprotime)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,claimsubtime,claimprotime) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,claimsubtime,claimprotime) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,claimsubtime,claimprotime) % 60), 2) timediff,(ROUND(CAST(( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME)) AS INT )*1440,3)) timediff1,round(CAST(( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME)) AS INT),0) timediff2,claimstatus status, claimsubtime dateorder,claimprotime dateorder1,'' VALID_TIME,'' TAT_V,CONVERT(varchar(6),DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 60), 2) TATI,CLAIMAPPAMOUNT TOTALAPPAMOUNT,pr_polno,pr_poltype poltype,TOTALAPPAMOUNT Preauthamt,'' billamt,pr_add,TPACODE,ip_opno,PDIAGNOSIS1,(CASE WHEN CHARINDEX('Years',pr_age,1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1)='3' THEN '0' + REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1) ='0' THEN '0' END END END)agegroup FROM PATIENTINFODETAILS a,TPADETAILS e,HOSPDETAILS c,TPACLAIMSINFO b,PATIENTMEDIDETAIL d,EXTENDED_CLAIMS ex WHERE a.refno=b.refno AND a.refno=c.refno  AND a.refno=e.refno AND a.refno=d.refno AND a.refno=ex.refno AND c.CLAIM_HIST_TABLE_SZ=ex.HID AND CLAIMSTATUS<>'UNSUBMITTED'  " + condition + " " + dateSearchCommand + " )g LEFT OUTER JOIN(SELECT hospcode,(CAST(hno as varchar) + ' ' + CAST(street as varchar) + ' ' + CAST(loc as varchar) + ' ' + CAST(areacode as varchar))hospadd FROM MASTERHOSPITAL)h ON (g.hospcode=h.hospcode) where refno is not null " + condition1 + " )qq ORDER BY dateorder DESC ";
                        }
                    }
                    else
                    {
                        if (timetype.Equals("FST"))
                        {
                            commonquery = "SELECT dateorder,refno,pr_name,pr_sex,PR_AGE,hospname,pr_tpa,TPAZONE,pr_corp,adate,ddate,datetime,AUTHORIZEDTIME,TIMEDIFF,STATUS,TATI,TOTALAPPAMOUNT,pr_polno,POLTYPE,billamt,fstsubtime,hospcode,hospadd,pr_add,ip_opno,PDIAGNOSIS1 FROM(SELECT g.*,h.hospadd FROM(SELECT c.*,d.fstsubtime fstsubtime FROM (SELECT a.refno,pr_name,pr_sex,PR_AGE,hospname,pr_tpa,hospcode ,TPAZONE,pr_corp,adate,DDATE,CONVERT(VARCHAR,DATETIME_NEW,103)+' '+ RIGHT(CONVERT(VARCHAR,DATETIME_NEW,100),7) DATETIME ,CONVERT(VARCHAR,authorizedtime,103)+' '+ RIGHT(CONVERT(VARCHAR,authorizedtime,100),7) AUTHORIZEDTIME, CONVERT(varchar(6),DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 60), 2)timediff,(ROUND(CAST(( CAST(authorizedtime as DATETIME)-CAST(DATETIME_NEW AS DATETIME)) AS INT )*1440,3)) timediff1,'' timediff2,preauthstatus status, DATETIME_NEW dateorder ,CONVERT(DATETIME,authorizedtime,101) dateorder1, '' VALID_TIME,'' TAT_V,CONVERT(varchar(6),DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 60), 2) TATI,TOTALAPPAMOUNT,pr_polno,pr_poltype poltype,treatmentcost billamt,pr_add,TPACODE,ip_opno,PDIAGNOSIS1,(CASE WHEN CHARINDEX('Years',pr_age,1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1)='3' THEN '0' + REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1) ='0' THEN '0' END END END)agegroup FROM PATIENTINFODETAILS a,TPADETAILS b,HOSPDETAILS c,PATIENTMEDIDETAIL d WHERE a.refno=b.refno AND a.refno=c.refno AND a.refno=d.refno " + condition + " AND a.refno IS NOT NULL )c LEFT OUTER JOIN(SELECT refno,CONVERT(VARCHAR,DATETIME1,103)+' '+ RIGHT(CONVERT(VARCHAR,DATETIME1,100),7) fstsubtime FROM HISTORYTABLE WHERE historyid='1')d ON(c.refno=d.refno))g LEFT OUTER JOIN(SELECT hospcode,(CAST(hno as varchar) + ' ' + CAST(street as varchar) + ' ' + CAST(loc as varchar) + ' ' + CAST(areacode as varchar))hospadd FROM MASTERHOSPITAL)h ON (g.hospcode=h.hospcode) where refno is not null  " + dateSearchCommand + "  " + condition1 + ")r1 ORDER BY dateorder DESC";
                        }
                        else
                        {
                            commonquery = "SELECT dateorder,refno,pr_name,pr_sex,PR_AGE,hospname,pr_tpa,TPAZONE,pr_corp,adate,ddate,datetime,AUTHORIZEDTIME,TIMEDIFF,STATUS,TATI,TOTALAPPAMOUNT,pr_polno,POLTYPE,billamt,fstsubtime,hospcode,hospadd,pr_add,ip_opno,PDIAGNOSIS1 FROM(SELECT g.*,h.hospadd FROM(SELECT c.*,d.fstsubtime fstsubtime FROM (SELECT a.refno,pr_name,pr_sex,PR_AGE,hospname,pr_tpa,hospcode ,TPAZONE,pr_corp,adate,DDATE,CONVERT(VARCHAR,DATETIME_NEW,103)+' '+ RIGHT(CONVERT(VARCHAR,DATETIME_NEW,100),7) DATETIME ,CONVERT(VARCHAR,authorizedtime,103)+' '+ RIGHT(CONVERT(VARCHAR,authorizedtime,100),7) AUTHORIZEDTIME, CONVERT(varchar(6),DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 60), 2)timediff,(ROUND(CAST(( CAST(authorizedtime as DATETIME)-CAST(DATETIME_NEW AS DATETIME)) AS INT )*1440,3)) timediff1,'' timediff2,preauthstatus status, DATETIME_NEW dateorder ,CONVERT(DATETIME,authorizedtime,101) dateorder1, '' VALID_TIME,'' TAT_V,CONVERT(varchar(6),DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 60), 2) TATI,TOTALAPPAMOUNT,pr_polno,pr_poltype poltype,treatmentcost billamt,pr_add,TPACODE,ip_opno,PDIAGNOSIS1,(CASE WHEN CHARINDEX('Years',pr_age,1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1)='3' THEN '0' + REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1) ='0' THEN '0' END END END)agegroup FROM PATIENTINFODETAILS a,TPADETAILS b,HOSPDETAILS c,PATIENTMEDIDETAIL d WHERE a.refno=b.refno AND a.refno=c.refno AND a.refno=d.refno " + condition + " " + dateSearchCommand + " AND a.refno IS NOT NULL )c LEFT OUTER JOIN(SELECT refno,CONVERT(VARCHAR,DATETIME1,103)+' '+ RIGHT(CONVERT(VARCHAR,DATETIME1,100),7) fstsubtime FROM HISTORYTABLE WHERE historyid='1')d ON(c.refno=d.refno))g LEFT OUTER JOIN(SELECT hospcode,(CAST(hno as varchar) + ' ' + CAST(street as varchar) + ' ' + CAST(loc as varchar) + ' ' + CAST(areacode as varchar))hospadd FROM MASTERHOSPITAL)h ON (g.hospcode=h.hospcode) where refno is not null " + condition1 + ")r1 ORDER BY dateorder DESC";
                        }
                    }
                    break;
                case "I":

                    if (TpaCode.Length > 3)
                    {
                        condition += " AND PR_INSCOMP=?";
                    }
                    if (hospcode.Length > 3)
                    {
                        condition += " AND hospcode=?";
                    }
                    if (status.Length > 3)
                    {
                        if (reqtype.Contains("Claims"))
                        {
                            condition += " AND e.CLAIMSTATUS =?";
                        }
                        else
                        {
                            condition += " AND preauthstatus =?";
                        }
                    }
                    if (tpazone.Length > 3)
                    {
                        condition += " AND TPAZONE =? ";
                    }

                    if (Village.Length > 3)
                    {
                        condition += " AND village =?";
                    }

                    if (District.Length > 3)
                    {
                        condition += " AND district =? ";
                    }

                    if (CardType.Length > 3)
                    {
                        condition += " AND FAMILYCARDTYPE =? ";
                    }

                    if (FamilyType.Length > 3)
                    {
                        condition += " AND FAMILYTYPE = ?";
                    }
                    if (Gender.Length > 3)
                    {
                        condition += " AND pr_sex =?";
                    }
                    if (TAT.Length > 3)
                    {
                        if (reqtype.Contains("Claims"))
                        {
                            condition += " and CAST( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME) AS INT)>=? and CAST( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME) AS INT)<? ";
                        }
                        else
                        {
                            condition += " and (cast(CAST(authorizedtime AS datetime)-cast(DATETIME_NEW as datetime) as INT)*24)>=? and (cast(CAST(authorizedtime AS datetime)-cast(DATETIME_NEW as datetime) as INT)*24)<? ";
                        }
                    }
                    if (Age1.Length > 3 && Age2.Length > 3)
                    {
                        condition1 += " AND agegroup between ? and ? ";
                    }
                    if (reqtype.Contains("Claims"))
                    {
                        commonquery = "SELECT dateorder,refno,pr_name,pr_sex,PR_AGE,hospname,pr_tpa,TPAZONE,pr_corp,adate,ddate,datetime,AUTHORIZEDTIME,TIMEDIFF,STATUS,TATI,pr_polno,POLTYPE,PREAUTHAMT,billamt,APVR_AMT,CMO_AMT,CLAIMHEAD_AMT,TOTALAPPAMOUNT,fstsubtime,hospcode,hospadd,pr_add,ip_opno,PDIAGNOSIS1 FROM(SELECT g.*,h.hospadd,''fstsubtime FROM(SELECT ex.APVR_AMT,ex.CMO_AMT,ex.CLAIMHEAD_AMT,a.refno,pr_name,pr_sex,PR_AGE,hospname,pr_tpa,hospcode,TPAZONE,pr_corp,adate,DDATE,CONVERT(VARCHAR,CLAIMSUBTIME,103)+' '+RIGHT(CONVERT(VARCHAR,CLAIMSUBTIME,100),7) DATETIME ,CONVERT(VARCHAR,claimprotime,103)+' '+RIGHT(CONVERT(VARCHAR,claimprotime,100),7) AUTHORIZEDTIME,CONVERT(varchar(6),DATEDIFF(second,claimsubtime,claimprotime)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,claimsubtime,claimprotime) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,claimsubtime,claimprotime) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,claimsubtime,claimprotime) % 60), 2) timediff,(ROUND(CAST(( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME)) AS INT )*1440,3)) timediff1,round(CAST(( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME)) AS INT)*24,0) timediff2,claimstatus status, claimsubtime dateorder,claimprotime dateorder1,'' VALID_TIME,'' TAT_V,CONVERT(varchar(6),DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 60), 2) TATI,CLAIMAPPAMOUNT TOTALAPPAMOUNT,pr_polno,pr_poltype poltype,TOTALAPPAMOUNT Preauthamt,'' billamt,pr_add,TPACODE,ip_opno,PDIAGNOSIS1 ,(CASE WHEN CHARINDEX('Years',pr_age,1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1)='3' THEN '0' + REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1) ='0' THEN '0' END END END)agegroup FROM PATIENTINFODETAILS a,TPADETAILS e,HOSPDETAILS c,TPACLAIMSINFO b,PATIENTMEDIDETAIL d,EXTENDED_CLAIMS ex  WHERE a.refno=b.refno AND a.refno=c.refno  AND a.refno=e.refno AND a.refno=d.refno AND a.refno=ex.refno AND c.CLAIM_HIST_TABLE_SZ=ex.HID AND CLAIMSTATUS<>'UNSUBMITTED' AND PR_INSCOMP =? " + condition + " " + dateSearchCommand + " )g LEFT OUTER JOIN(SELECT hospcode,(CAST(hno as varchar) + ' ' + CAST(street as varchar) + ' ' + CAST(loc as varchar) + ' ' + CAST(areacode as varchar))hospadd FROM MASTERHOSPITAL)h ON (g.hospcode=h.hospcode)  where refno is not null " + condition1 + " )r1 ORDER BY dateorder DESC ";
                    }
                    else
                    {
                        commonquery = "SELECT dateorder,refno,pr_name,pr_sex,PR_AGE,hospname,pr_tpa,TPAZONE,pr_corp,adate,ddate,datetime,AUTHORIZEDTIME,TIMEDIFF,STATUS,TATI,TOTALAPPAMOUNT,pr_polno,POLTYPE,billamt,fstsubtime,hospcode,hospadd,pr_add,ip_opno,PDIAGNOSIS1 FROM(SELECT g.*,h.hospadd FROM( SELECT c.*,d.fstsubtime fstsubtime FROM (SELECT a.refno,pr_name,pr_sex,PR_AGE,hospname,pr_tpa,hospcode ,TPAZONE,pr_corp,adate,DDATE,CONVERT(VARCHAR,DATETIME_NEW,103)+' '+ RIGHT(CONVERT(VARCHAR,DATETIME_NEW,100),7) DATETIME ,CONVERT(VARCHAR,authorizedtime,103)+' '+ RIGHT(CONVERT(VARCHAR,authorizedtime,100),7) AUTHORIZEDTIME, CONVERT(varchar(6),DATEDIFF(second,CAST(authorizedtime as datetime),CAST(DATETIME_NEW as datetime))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CAST(authorizedtime as datetime),CAST(DATETIME_NEW as datetime)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CAST(authorizedtime as datetime),CAST(DATETIME_NEW as datetime)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CAST(authorizedtime as datetime),CAST(DATETIME_NEW as datetime)) % 60), 2)timediff,(ROUND(CAST(( CAST(authorizedtime as DATETIME)-CAST(DATETIME_NEW AS DATETIME)) AS INT )*1440,3)) timediff1,'' timediff2,preauthstatus status, DATETIME_NEW dateorder ,CONVERT(DATETIME,authorizedtime,101) dateorder1,'' VALID_TIME,'' TAT_V,CONVERT(varchar(6),DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 60), 2) TATI,TOTALAPPAMOUNT,pr_polno,pr_poltype poltype,treatmentcost billamt,pr_add,TPACODE,ip_opno,PDIAGNOSIS1, (CASE WHEN CHARINDEX('Years',pr_age,1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1)='3' THEN '0' + REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1) ='0' THEN '0' END END END)agegroup FROM PATIENTINFODETAILS a,TPADETAILS b,HOSPDETAILS c,PATIENTMEDIDETAIL d WHERE a.refno=b.refno AND a.refno=c.refno AND a.refno=d.refno AND PR_INSCOMP =? " + condition + " " + dateSearchCommand + " AND a.refno IS NOT NULL )c LEFT OUTER JOIN(SELECT refno,DATETIME1  fstsubtime FROM HISTORYTABLE WHERE historyid='1')d ON(c.refno=d.refno))g LEFT OUTER JOIN(SELECT hospcode,(CAST(hno as varchar) + ' ' + CAST(street as varchar) + ' ' + CAST(loc as varchar) + ' ' + CAST(areacode as varchar))hospadd FROM MASTERHOSPITAL)h ON  (g.hospcode=h.hospcode) where refno is not null " + condition1 + " )r1 ORDER BY dateorder DESC";
                    }
                    break;
            }
            cmd = new OleDbCommand(commonquery, conn);
            switch (entitytype)
            {
                case "H":
                    cmd.Parameters.AddWithValue("@ventitycode", entitycode);
                    if (TpaCode.Length > 3)
                    {
                        cmd.Parameters.AddWithValue("@tpacode", TpaCode);
                    }
                    break;

                case "T":
                    if ((entitycode.Contains("CGHS")) || (entitycode.Contains("ECHS")))
                    {
                        if (hospcode.Length > 3)
                        {
                            cmd.Parameters.AddWithValue("@hospcode", hospcode);
                        }
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@psentitycode", entitycode); //Added by Nithya on 15/04/2014
                        cmd.Parameters.AddWithValue("@ventitycode", entitycode);
                        if (TpaCode.Length > 3)
                        {
                            cmd.Parameters.AddWithValue("@tpacode", TpaCode);
                        }
                        if (hospcode.Length > 3)
                        {
                            cmd.Parameters.AddWithValue("@hospcode", hospcode);
                        }
                    }
                    break;
                case "HS":
                    if (TpaCode.Length > 3)
                    {
                        cmd.Parameters.AddWithValue("@tpacode", TpaCode);
                    }
                    if (hospcode.Length > 3)
                    {
                        cmd.Parameters.AddWithValue("@hospcode", hospcode);
                    }
                    break;
                case "I":
                    cmd.Parameters.AddWithValue("@ventitycode", entitycode);
                    if (TpaCode.Length > 3)
                    {
                        cmd.Parameters.AddWithValue("@tpacode", TpaCode);
                    }
                    if (hospcode.Length > 3)
                    {
                        cmd.Parameters.AddWithValue("@hospcode", hospcode);
                    }
                    break;
            }
            if (status.Length > 3)
            {
                cmd.Parameters.AddWithValue("@status", status);
            }
            if (tpazone.Length > 3)
            {
                cmd.Parameters.AddWithValue("@TPAZONE", tpazone);
            }

            if (entitytype == "T")
            {
                if (Village.Length > 3)
                {
                    cmd.Parameters.AddWithValue("@village", Village);
                }
                if (District.Length > 3)
                {
                    cmd.Parameters.AddWithValue("@district", District);
                }
                if (CardType.Length > 3)
                {
                    cmd.Parameters.AddWithValue("@cardtype", CardType);
                }

                if (FamilyType.Length > 3)
                {
                    cmd.Parameters.AddWithValue("@familytype", FamilyType);
                }
            }

            if (Gender.Length > 3)
            {
                cmd.Parameters.AddWithValue("@vprsex", Gender);
            }
            if (TAT.Length > 3)
            {
                cmd.Parameters.AddWithValue("@str1", str1);
                cmd.Parameters.AddWithValue("@str2", str2);
            }
            if ((FromDate.Length == 10) && (ToDate.Length == 10))
            {
                if (timetype != "ST" && timetype != "AT" && timetype != "FST")
                {
                    cmd.Parameters.AddWithValue("@fromparam", FromDate);
                    cmd.Parameters.AddWithValue("@tillparam", ToDate);

                    cmd.Parameters.AddWithValue("@fromparam1", FromDate);
                    cmd.Parameters.AddWithValue("@tillparam1", ToDate);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@fromparam", FromDate);
                    cmd.Parameters.AddWithValue("@tillparam", ToDate);
                }
            }
            if (reqtype == "Claims")
            {
                if (entitytype.Contains("T"))
                {
                    if (!(entitycode.Contains("CGHS")) && !(entitycode.Contains("ECHS")))
                    {
                        cmd.Parameters.AddWithValue("@ventitycode1", entitycode);
                    }
                }
            }
            if (Age1.Length > 3 && Age2.Length > 3)
            {
                cmd.Parameters.AddWithValue("@vage1", Age1);
                cmd.Parameters.AddWithValue("@vage2", Age2);
            }

            if (entitytype == "T")
            {
                if (AgentCode.Length > 3)
                {
                    cmd.Parameters.AddWithValue("@agent", AgentCode);
                }
            }
            //Added by Nithya on 15/04/2014
            if (category.Length > 3)
            {
                cmd.Parameters.AddWithValue("@category", category);
            }
            dataAdapter = new OleDbDataAdapter(cmd);
            globalDataTable = new DataTable();
            dataAdapter.Fill(globalDataTable);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
                cmd.Dispose();
            if (dataAdapter != null)
                dataAdapter.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return globalDataTable;
    }

    #endregion

    #endregion


}
