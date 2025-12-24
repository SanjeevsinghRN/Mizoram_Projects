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
                    cmd.Parameters.Add("ventitycode", entitycode);
                    break;
                case "T":
                    cmd.Parameters.Add("ventitycode", entitycode);
                    break;
                case "I":
                    cmd.Parameters.Add("ventitycode", entitycode);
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
                    cmd.Parameters.Add("ventitycode", entitycode);
                    break;
                case "T":
                    cmd.Parameters.Add("ventitycode", entitycode);
                    break;
                case "I":
                    cmd.Parameters.Add("ventitycode", entitycode);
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
                        cmd.Parameters.Add("ventitycode", entitycode);
                        break;
                    case "T":
                        cmd.Parameters.Add("ventitycode", entitycode);
                        break;
                    case "I":
                        cmd.Parameters.Add("ventitycode", entitycode);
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
                    cmd.Parameters.Add("ventitycode", entitycode);
                    cmd.Parameters.Add("ventitycode1", entitycode);
                    cmd.Parameters.Add("ventitycode2", entitycode);
                    cmd.Parameters.Add("ventitycode3", entitycode);
                    cmd.Parameters.Add("ventitycode4", entitycode);
                    break;
                case "T":
                    cmd.Parameters.Add("ventitycode", entitycode);
                    cmd.Parameters.Add("ventitycode1", entitycode);
                    cmd.Parameters.Add("ventitycode2", entitycode);
                    cmd.Parameters.Add("ventitycode3", entitycode);
                    cmd.Parameters.Add("ventitycode4", entitycode);
                    break;
                case "I":
                    cmd.Parameters.Add("ventitycode", entitycode);
                    cmd.Parameters.Add("ventitycode1", entitycode);
                    cmd.Parameters.Add("ventitycode2", entitycode);
                    cmd.Parameters.Add("ventitycode3", entitycode);
                    cmd.Parameters.Add("ventitycode4", entitycode);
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
                cmd.Parameters.Add("ventitycode", entitycode);
            }
                       
            for (int i = 0; i < 2; i++)
            {
                switch (entitytype)
                {
                    case "H":
                        cmd.Parameters.Add("ventitycode1", entitycode);
                        break;
                    case "T":
                        cmd.Parameters.Add("ventitycode1", entitycode);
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
                    cmd.Parameters.Add("ventitycode1", entitycode);
                   
                    break;
                case "T":
                    cmd.Parameters.Add("ventitycode1", entitycode);
                    
                    break;
                case "I":
                    cmd.Parameters.Add("ventitycode1", entitycode);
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
                    cmd.Parameters.Add("ventitycode1", entitycode);

                    break;
                case "T":
                    cmd.Parameters.Add("ventitycode1", entitycode);

                    break;
                case "I":
                    cmd.Parameters.Add("ventitycode1", entitycode);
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
                    cmd.Parameters.Add("ventitycode", entitycode);
                    break;
                case "T":
                    cmd.Parameters.Add("ventitycode", entitycode);
                    break;
                case "I":
                    cmd.Parameters.Add("ventitycode", entitycode);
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

        }
        return dt;
    }
    #endregion

    #endregion

    #endregion


}
