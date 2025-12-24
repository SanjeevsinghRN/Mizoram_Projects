using System;
using System.Web;
using System.Collections;
using System.Web.Services;
using System.Web.Services.Protocols;
using System.Data.OleDb;
using System.Data;
using System.Configuration;
using System.IO;
using System.Text;
using ICSharpCode.SharpZipLib.Zip;
using System.Threading;
using System.Net.Mail;
using System.Net.Mime;
using System.Net;
using System.Drawing;


using Excel1 = Microsoft.Office.Interop.Excel;

//[WebService(Namespace = "http://tempuri.org/")]
//[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]

using System.Reflection;
using System.Data.SqlClient;

public class Service : System.Web.Services.WebService
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    OleDbConnection connEXPMIS = new OleDbConnection(ConfigurationManager.ConnectionStrings["sqlConnEXPMIS"].ConnectionString);
    SqlConnection connPmjay = new SqlConnection(ConfigurationManager.ConnectionStrings["sqlConnPmJay"].ConnectionString);
    //string FilePat = ConfigurationManager.AppSettings["SpecailMIS"] + @"\";

    #endregion

    #region Functions and Routines

    public Service()
    {

        //Uncomment the following line if using designed components 
        //InitializeComponent(); 
    }

    [WebMethod]
    public DataSet GetHospStatisticDetailsFillMIS(string entitycode, string SchemeCode, string FilePath, string strQuery)
    {
        OleDbCommand cmd = null, cmd1 = null;
        OleDbDataAdapter adpt = null;
        DataSet ds = new DataSet();
        DataTable dt = new DataTable();
        try
        {
            #region Commented Codes

            //if (FilePath.Length > 3 && strQuery == "")
            //{
            //    qry1 = "AND convert(VARCHAR,CASE WHEN ISDATE(DATETIME1) = 0 THEN CONVERT(DATETIME,CONVERT(varchar(10),DATETIME1)) ELSE cast(DATETIME1 as datetime) END,103)=convert(VARCHAR,getdate()-1,103)";
            //    //qry1 = " AND convert(VARCHAR,cast(PD.datetime1 as datetime),103)=convert(VARCHAR,getdate()-1,103) ";
            //    qry2 = " AND convert(VARCHAR,cast(TD.AUTHORIZEDTIME as datetime),103)=convert(VARCHAR,getdate()-1,103) ";
            //    qry3 = "and  convert(VARCHAR,cast(ch.CLAIMSUBTIME as datetime),103)=convert(VARCHAR,getdate()-1,103)";
            //    //qry3 = " AND convert(VARCHAR,cast(HD.CLAIMSUBTIME as datetime),103)=convert(VARCHAR,getdate()-1,103) ";
            //    qry4 = " AND convert(VARCHAR,cast(TD.CLAIMPROTIME as datetime),103)=convert(VARCHAR,getdate()-1,103) ";

            //    qry5 = " AND CASE WHEN ISDATE(DATETIME1) = 0 THEN CONVERT(DATETIME,CONVERT(varchar(10),DATETIME1)) ELSE cast(DATETIME1 as datetime) END < CONVERT(DATE,GETDATE()-1,103)";
            //    qry6 = " AND cast(TD.AUTHORIZEDTIME as datetime) < CONVERT(DATE,GETDATE()-1,103) ";
            //    qry7 = " and  cast(ch.CLAIMSUBTIME as datetime) < CONVERT(DATE,GETDATE()-1,103)";
            //    qry8 = " AND cast(TD.CLAIMPROTIME as datetime) < CONVERT(DATE,GETDATE()-1,103) ";

            //    // sql = "SELECT * FROM ( SELECT a.*,b.USERNAME DMO FROM(SELECT HOSPCODE,HOSPNAME,HNO+','+STREET ADDRESS,LOC,LTRIM(RTRIM(PHONE1+','+PHONE2)) PHONE,b.USERNAME HOSPITALMD FROM MASTERHOSPITAL a,LOGINDETAILS b WHERE a.hospcode=b.entitycode  AND b.userrole='Admin' ) a LEFT OUTER JOIN (SELECT ENTITYCODE,(CASE WHEN MAX(USERNAME)=MIN(USERNAME) THEN MAX(USERNAME) ELSE MAX(USERNAME)+', '+MIN(USERNAME) END) USERNAME   FROM LOGINDETAILS WHERE USERROLE='PreAuthorizer' AND ACTIVE='Y' GROUP BY ENTITYCODE) b ON(a.HOSPCODE=b.entitycode)) ABC inner join (select HOSPCODE,COUNT(refno) PREAUTHCNT,SUM(APPROVED) APPROVERDPREAUTH,SUM(INFOSUBMITTED) INFOSUBMITTEDPREAUTH,SUM(ENHANCED) ENHANCEDPREAUTH,SUM(ENHANCE) ENHANCEPREAUTH,SUM(RECONSIDER) RECONSIDERPREAUTH,SUM(DENIED) DENIEDPREAUTH,SUM(NEEDMOREINFO) NEEDMOREINFOPREAUTH,SUM(CANCELLED) CANCELLEDPREAUTH,SUM(TOTALAPPAMOUNT) TOTALPREAUTHAPPAMOUNT,SUM(CLAIMCOUNT) CLAIMCOUNT,SUM(APPROVED)-SUM(CLAIMCOUNT) UNSUBMITTEDCLAIMS,SUM(APPROVEDCLAIM) APPROVERDCLAIM,SUM(DENIEDCLAIM) DENIEDCLAIM,SUM(NEEDMOREINFOCLAIM) NEEDMOREINFOCLAIM,SUM(CANCELLEDCLAIM) CANCELLEDCLAIM,SUM(RECONSIDERCLAIMS) RECONSIDERCLAIMS ,SUM(INFOSUBMITTEDCLAIMS) INFOSUBMITTEDCLAIMS,SUM(SURGEORYDONE) SURGEORYDONE,SUM(EXPIRED) EXPIRED,SUM(CLAIMAPPAMOUNT) TOTALCLAIMAPPAMOUNT,SUM(PAIDCLAIMS) PAIDCLAIMS,ROUND(SUM(NETPAYBLE),0) PAIDAMOUNT,g.DATETIME1  from (SELECT a.*,(case when b.SURGEORYDATE IS null then 0 else 1 end)SURGEORYDONE,(case when b.EXPIRYDATE IS null then 0 else 1 end)EXPIRED FROM (SELECT a.refno,a.DATETIME1 ,HOSPCODE,(case when TOTALAPPAMOUNT=0 then 0 when TOTALAPPAMOUNT is null then 0 else 1 end)APPROVED,(case when PREAUTHSTATUS='ENHANCED' then 1 when PREAUTHSTATUS ='ENHANCED-CMO' then 1 else 0 end)ENHANCED,(case when PREAUTHSTATUS='RECONSIDER' then 1 else 0 end)RECONSIDER,(case when PREAUTHSTATUS='ENHANCE' then 1 else 0 end)ENHANCE,(case when PREAUTHSTATUS='INFO SUBMITTED' then 1 else 0 end)INFOSUBMITTED,(CASE WHEN (case when PREAUTHSTATUS='DENIED' then 1 when PREAUTHSTATUS='DENIED-CMO' then 1 else 0 end)=1 THEN CASE WHEN TOTALAPPAMOUNT=0 THEN 1 ELSE 0 END ELSE 0 END) DENIED,(case when PREAUTHSTATUS='NEED MORE INFO' then 1 when PREAUTHSTATUS='NEED MORE INFO-CMO' then 1 else 0 end)NEEDMOREINFO,(CASE WHEN PREAUTHSTATUS='CANCELLED' THEN 1 when PREAUTHSTATUS='CANCELLED-CMO' then 1 else 0 end) CANCELLED,TOTALAPPAMOUNT,(CASE WHEN CLAIMSTATUS='UNSUBMITTED' THEN 0 else 1 end) CLAIMCOUNT,(CASE WHEN CLAIMSTATUS='APPROVED' THEN 1 else 0 end) APPROVEDCLAIM,(case when CLAIMSTATUS='DENIED' then 1 when CLAIMSTATUS='DENIED-CMO' then 1 when CLAIMSTATUS='DENIED-CLAIMS HEAD' then 1 else 0 end)DENIEDCLAIM,(case when CLAIMSTATUS='NEED MORE INFO' then 1 when CLAIMSTATUS='NEED MORE INFO-CMO' then 1 when CLAIMSTATUS='NEED MORE INFO-CLAIMS HEAD' then 1 else 0 end)NEEDMOREINFOCLAIM,(CASE WHEN CLAIMSTATUS='RECONSIDER' THEN 1 else 0 end) RECONSIDERCLAIMS,(CASE WHEN CLAIMSTATUS='INFO SUBMITTED' THEN 1 else 0 end) INFOSUBMITTEDCLAIMS,(case when CLAIMSTATUS='CANCELLED' then 1 when CLAIMSTATUS='CANCELLED-CMO' then 1 when CLAIMSTATUS='CANCELLED-CLAIMS HEAD' then 1 else 0 end)CANCELLEDCLAIM,(CASE WHEN CLAIMSTATUS='APPROVED' THEN CLAIMAPPAMOUNT else 0 end) CLAIMAPPAMOUNT,(CASE WHEN PAYMENTSTATUS='PAID' THEN 1 else 0 end)PAIDCLAIMS,(CASE WHEN PAYMENTSTATUS='PAID' THEN NETPAYBLE else 0 end) NETPAYBLE FROM PATIENTINFODETAILS a,TPADETAILS b left outer JOIN PAYER_EFTDATA c ON (b.refno=c.refno AND PAYMENTSTATUS='PAID') WHERE a.refno=b.refno AND tpacode=? )a LEFT OUTER JOIN PPN_PREAUTH_ADDINFO b ON(a.refno=b.refno) )g GROUP BY HOSPCODE,datetime1)xyz on (ABC.HOSPCODE=xyz.HOSPCODE)  WHERE " +ConditionQuery +" order by UPPER(HOSPNAME) ASC ";
            //    // sql = "SELECT * FROM ( SELECT a.*,b.USERNAME DMO FROM(SELECT HOSPCODE,HOSPNAME,LOC FROM MASTERHOSPITAL a,LOGINDETAILS b WHERE a.hospcode=b.entitycode  AND b.userrole='Admin' group by HOSPCODE,HOSPNAME,LOC) a LEFT OUTER JOIN (SELECT ENTITYCODE,(CASE WHEN MAX(USERNAME)=MIN(USERNAME) THEN MAX(USERNAME) ELSE MAX(USERNAME)+', '+MIN(USERNAME) END) USERNAME   FROM LOGINDETAILS WHERE USERROLE='PreAuthorizer' AND ACTIVE='Y' GROUP BY ENTITYCODE) b ON(a.HOSPCODE=b.entitycode)) ABC inner join (select HOSPCODE,COUNT(refno) PREAUTHCNT,SUM(APPROVED) APPROVERDPREAUTH,SUM(INFOSUBMITTED) INFOSUBMITTEDPREAUTH,SUM(ENHANCED) ENHANCEDPREAUTH,SUM(ENHANCE) ENHANCEPREAUTH,SUM(RECONSIDER) RECONSIDERPREAUTH,SUM(DENIED) DENIEDPREAUTH,SUM(NEEDMOREINFO) NEEDMOREINFOPREAUTH,SUM(CANCELLED) CANCELLEDPREAUTH,SUM(TOTALAPPAMOUNT) TOTALPREAUTHAPPAMOUNT,SUM(CLAIMCOUNT) CLAIMCOUNT,SUM(APPROVED)-SUM(CLAIMCOUNT) UNSUBMITTEDCLAIMS,SUM(APPROVEDCLAIM) APPROVERDCLAIM,SUM(DENIEDCLAIM) DENIEDCLAIM,SUM(NEEDMOREINFOCLAIM) NEEDMOREINFOCLAIM,SUM(CANCELLEDCLAIM) CANCELLEDCLAIM,SUM(RECONSIDERCLAIMS) RECONSIDERCLAIMS ,SUM(INFOSUBMITTEDCLAIMS) INFOSUBMITTEDCLAIMS,SUM(SURGEORYDONE) SURGEORYDONE,SUM(EXPIRED) EXPIRED,SUM(CLAIMAPPAMOUNT) TOTALCLAIMAPPAMOUNT,SUM(PAIDCLAIMS) PAIDCLAIMS,ROUND(SUM(NETPAYBLE),0) PAIDAMOUNT  from (SELECT a.*,(case when b.SURGEORYDATE IS null then 0 else 1 end)SURGEORYDONE,(case when b.EXPIRYDATE IS null then 0 else 1 end)EXPIRED FROM (SELECT a.refno,a.DATETIME1 ,HOSPCODE,(case when TOTALAPPAMOUNT=0 then 0 when TOTALAPPAMOUNT is null then 0 else 1 end)APPROVED,(case when PREAUTHSTATUS='ENHANCED' then 1 when PREAUTHSTATUS ='ENHANCED-CMO' then 1 else 0 end)ENHANCED,(case when PREAUTHSTATUS='RECONSIDER' then 1 else 0 end)RECONSIDER,(case when PREAUTHSTATUS='ENHANCE' then 1 else 0 end)ENHANCE,(case when PREAUTHSTATUS='INFO SUBMITTED' then 1 else 0 end)INFOSUBMITTED,(CASE WHEN (case when PREAUTHSTATUS='DENIED' then 1 when PREAUTHSTATUS='DENIED-CMO' then 1 else 0 end)=1 THEN CASE WHEN TOTALAPPAMOUNT=0 THEN 1 ELSE 0 END ELSE 0 END) DENIED,(case when PREAUTHSTATUS='NEED MORE INFO' then 1 when PREAUTHSTATUS='NEED MORE INFO-CMO' then 1 else 0 end)NEEDMOREINFO,(CASE WHEN PREAUTHSTATUS='CANCELLED' THEN 1 when PREAUTHSTATUS='CANCELLED-CMO' then 1 else 0 end) CANCELLED,TOTALAPPAMOUNT,(CASE WHEN CLAIMSTATUS='UNSUBMITTED' THEN 0 else 1 end) CLAIMCOUNT,(CASE WHEN CLAIMSTATUS='APPROVED' THEN 1 else 0 end) APPROVEDCLAIM,(case when CLAIMSTATUS='DENIED' then 1 when CLAIMSTATUS='DENIED-CMO' then 1 when CLAIMSTATUS='DENIED-CLAIMS HEAD' then 1 else 0 end)DENIEDCLAIM,(case when CLAIMSTATUS='NEED MORE INFO' then 1 when CLAIMSTATUS='NEED MORE INFO-CMO' then 1 when CLAIMSTATUS='NEED MORE INFO-CLAIMS HEAD' then 1 else 0 end)NEEDMOREINFOCLAIM,(CASE WHEN CLAIMSTATUS='RECONSIDER' THEN 1 else 0 end) RECONSIDERCLAIMS,(CASE WHEN CLAIMSTATUS='INFO SUBMITTED' THEN 1 else 0 end) INFOSUBMITTEDCLAIMS,(case when CLAIMSTATUS='CANCELLED' then 1 when CLAIMSTATUS='CANCELLED-CMO' then 1 when CLAIMSTATUS='CANCELLED-CLAIMS HEAD' then 1 else 0 end)CANCELLEDCLAIM,(CASE WHEN CLAIMSTATUS='APPROVED' THEN CLAIMAPPAMOUNT else 0 end) CLAIMAPPAMOUNT,(CASE WHEN PAYMENTSTATUS='PAID' THEN 1 else 0 end)PAIDCLAIMS,(CASE WHEN PAYMENTSTATUS='PAID' THEN NETPAYBLE else 0 end) NETPAYBLE FROM PATIENTINFODETAILS a,TPADETAILS b left outer JOIN PAYER_EFTDATA c ON (b.refno=c.refno AND PAYMENTSTATUS='PAID') WHERE a.refno=b.refno AND tpacode=? " + qry + " )a LEFT OUTER JOIN PPN_PREAUTH_ADDINFO b ON(a.refno=b.refno) )g GROUP BY HOSPCODE)xyz on (ABC.HOSPCODE=xyz.HOSPCODE)  order by UPPER(HOSPNAME) ASC ";
            //    // sql = "SELECT HOSPNAME,abc.HOSPCODE,TP.totalpreauth,TA.totalpreauthAPP,TC.totalCLAIM,TCA.totalCLAIMAPP,ABC.LOC FROM  ( select HOSPNAME,LOC,mh.HOSPCODE from MASTERHOSPITAL mh inner join AFFILIATION af  on mh.HOSPCODE=af.HOSPCODE where TPACODE=?) ABC left outer join (SELECT COUNT(TD.REFNO) totalpreauth,TD.HOSPCODE FROM  TPADETAILS TD LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO  WHERE PD.TPACODE=?  " + qry1 + " GROUP BY TD.HOSPCODE)TP     ON ABC.HOSPCODE=TP.HOSPCODE LEFT OUTER JOIN (SELECT COUNT(TD.PREAUTHSTATUS) totalpreauthAPP,TD.HOSPCODE FROM TPADETAILS TD LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO WHERE TD.PREAUTHSTATUS in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') AND PD.TPACODE=? " + qry2 + " GROUP BY TD.HOSPCODE)TA ON ABC.HOSPCODE=TA.HOSPCODE LEFT OUTER JOIN (SELECT COUNT(TD.REFNO) totalCLAIM ,TD.HOSPCODE FROM TPADETAILS TD LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO  LEFT OUTER JOIN HOSPDETAILS HD ON TD.REFNO=HD.REFNO WHERE CLAIMSTATUS<>'UNSUBMITTED' AND PD.TPACODE=? " + qry3 + " GROUP BY TD.HOSPCODE)TC ON ABC.HOSPCODE=TC.HOSPCODE LEFT OUTER JOIN (SELECT COUNT(TD.CLAIMSTATUS) totalCLAIMAPP ,TD.HOSPCODE FROM TPADETAILS TD LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO WHERE claimstatus in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') AND PD.TPACODE=? " + qry4 + " GROUP BY TD.HOSPCODE)TCA ON ABC.HOSPCODE=TCA.HOSPCODE order by UPPER(HOSPNAME) ASC";
            //    sql = "SELECT HOSPNAME ,abc.HOSPCODE,isnull(TP.totalpreauth,0)totalpreauth,ABC.LOC,isnull(ta.totalpreauthAPP,0)totalpreauthAPP,isnull(tc.totalsubmmitclaim,0)totalsubmmitclaim,isnull(tca.totalCLAIMAPP,0)totalCLAIMAPP FROM(select HOSPNAME,LOC,mh.HOSPCODE from MASTERHOSPITAL mh inner join AFFILIATION af  on mh.HOSPCODE=af.HOSPCODE where TPACODE=?)abc left outer join (SELECT COUNT(refno)totalpreauth,MAX(DATETIME1) fstsubtime,HOSPCODE FROM HISTORYTABLE WHERE historyid='1' and TPACODE =? " + qry1 + " GROUP BY HOSPCODE)TP ON ABC.HOSPCODE=TP.HOSPCODE left outer join  (SELECT COUNT(TD.PREAUTHSTATUS) totalpreauthAPP,TD.HOSPCODE FROM TPADETAILS TD LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO WHERE TD.PREAUTHSTATUS in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') AND PD.TPACODE=? " + qry2 + "  GROUP BY TD.HOSPCODE)TA on (ABC.HOSPCODE=TA.HOSPCODE) left outer join (select count(ch.refno)totalsubmmitclaim,td.HOSPCODE from(select refno from CLAIMSHISTORYTABLE ch where ch.HOSPCLAIMREQ='SUBMITTED' and HISTORYID='1' " + qry3 + ")ch left outer join tpadetails td on (ch.REFNO=td.REFNO) left outer join patientinfodetails a on(ch.REFNO=a.REFNO) WHERE a.TPACODE=? GROUP BY TD.HOSPCODE)TC on(abc.HOSPCODE=tc.HOSPCODE) left outer join (SELECT COUNT(TD.CLAIMSTATUS) totalCLAIMAPP ,TD.HOSPCODE FROM TPADETAILS TD LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO WHERE claimstatus in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') AND PD.TPACODE=? " + qry4 + " GROUP BY TD.HOSPCODE)TCA ON (ABC.HOSPCODE=TCA.HOSPCODE) order by upper(HOSPNAME) asc";
            //    sql1 = "SELECT isnull(TP.totalpreauth,0)totalpreauth,ABC.LOC,isnull(ta.totalpreauthAPP,0)totalpreauthAPP,isnull(tc.totalsubmmitclaim,0)totalsubmmitclaim,isnull(tca.totalCLAIMAPP,0)totalCLAIMAPP FROM(select HOSPNAME,LOC,mh.HOSPCODE from MASTERHOSPITAL mh inner join AFFILIATION af  on mh.HOSPCODE=af.HOSPCODE where TPACODE=?)abc left outer join (SELECT COUNT(refno)totalpreauth,MAX(DATETIME1) fstsubtime,HOSPCODE FROM HISTORYTABLE WHERE historyid='1' and TPACODE =? " + qry5 + " GROUP BY HOSPCODE)TP ON ABC.HOSPCODE=TP.HOSPCODE left outer join  (SELECT COUNT(TD.PREAUTHSTATUS) totalpreauthAPP,TD.HOSPCODE FROM TPADETAILS TD LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO WHERE TD.PREAUTHSTATUS in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') AND PD.TPACODE=? " + qry6 + "  GROUP BY TD.HOSPCODE)TA on (ABC.HOSPCODE=TA.HOSPCODE) left outer join (select count(ch.refno)totalsubmmitclaim,td.HOSPCODE from(select refno from CLAIMSHISTORYTABLE ch where ch.HOSPCLAIMREQ='SUBMITTED' and HISTORYID='1' " + qry7 + ")ch left outer join tpadetails td on (ch.REFNO=td.REFNO) left outer join patientinfodetails a on(ch.REFNO=a.REFNO) WHERE a.TPACODE=? GROUP BY TD.HOSPCODE)TC on(abc.HOSPCODE=tc.HOSPCODE) left outer join (SELECT COUNT(TD.CLAIMSTATUS) totalCLAIMAPP ,TD.HOSPCODE FROM TPADETAILS TD LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO WHERE claimstatus in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') AND PD.TPACODE=? " + qry8 + " GROUP BY TD.HOSPCODE)TCA ON (ABC.HOSPCODE=TCA.HOSPCODE) order by upper(HOSPNAME) asc";
            //    cmd = new OleDbCommand(sql, conn);
            //    cmd1 = new OleDbCommand(sql1, conn);
            //}
            //else
            //{
            //    cmd = new OleDbCommand(strQuery, conn);
            //}
            //cmd.Parameters.AddWithValue("ventitycode", entitycode);
            //cmd.Parameters.AddWithValue("ventitycode", entitycode);
            //cmd.Parameters.AddWithValue("ventitycode", entitycode);
            //cmd.Parameters.AddWithValue("ventitycode", entitycode);
            //cmd.Parameters.AddWithValue("ventitycode", entitycode);
            //adpt = new OleDbDataAdapter(cmd);
            //adpt.Fill(ds);

            //cmd1.Parameters.AddWithValue("ventitycode", entitycode);
            //cmd1.Parameters.AddWithValue("ventitycode", entitycode);
            //cmd1.Parameters.AddWithValue("ventitycode", entitycode);
            //cmd1.Parameters.AddWithValue("ventitycode", entitycode);
            //cmd1.Parameters.AddWithValue("ventitycode", entitycode);
            //adpt = new OleDbDataAdapter(cmd1);
            //adpt.Fill(dt);

            #endregion

            cmd = new OleDbCommand("dbo.USP_T_18193_AutoMIS_Curr_HospStatistics", connEXPMIS);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = 10000;
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(ds);

            cmd1 = new OleDbCommand("dbo.USP_T_18193_AutoMIS_Cum_HospStatistics", connEXPMIS);
            cmd1.CommandType = CommandType.StoredProcedure;
            cmd1.CommandTimeout = 10000;
            adpt = new OleDbDataAdapter(cmd1);
            adpt.Fill(dt);

            ds.Tables.Add(dt);
            if (FilePath.Length > 3)
            {
                CreateExcel(ds, "Hospital & Location MIS", entitycode, FilePath, SchemeCode);
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (cmd1 != null) cmd1.Dispose();
            if (adpt != null) adpt.Dispose();
            if (connEXPMIS.State != ConnectionState.Closed)
            {
                connEXPMIS.Close();
            }
        }
        return ds;
    }

    [WebMethod]
    public DataSet GetHospStatisticDetailsFillPaidMIS(string entitycode, string SchemeCode, string FilePath, string strQuery)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataSet ds = new DataSet();
        DataTable dt = new DataTable();
        try
        {
            cmd = new OleDbCommand("dbo.USP_T_18193_AutoPaidMIS_Curr_HospStatistics", connEXPMIS);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = 10000;
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(ds);
            
            ds.Tables.Add(dt);
            if (FilePath.Length > 3)
            {
                CreateExcelPaidMis(ds, "Hospital & Location Paid MIS", entitycode, FilePath, SchemeCode);
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (adpt != null) adpt.Dispose();
            if (connEXPMIS.State != ConnectionState.Closed)
            {
                connEXPMIS.Close();
            }
        }
        return ds;
    }

    [WebMethod]
    public DataSet GetZoneMIS(string entitycode, string SchemeCode, string FilePath, string strQuery)
    {
        OleDbCommand cmd = null, cmd1 = null;
        OleDbDataAdapter adpt = null;
        DataSet ds = new DataSet();
        DataSet ds1 = new DataSet();
        try
        {
            #region Commented Codes

            //if (FilePath.Length > 3 && strQuery == "")
            //{
            //    qry1 = " AND  convert(VARCHAR,CASE WHEN ISDATE(DATETIME1) = 0 THEN CONVERT(DATETIME,CONVERT(varchar(10),DATETIME1)) ELSE cast(DATETIME1 as datetime) END,103)=convert(VARCHAR,getdate()-1,103)";
            //    qry2 = " AND  convert(VARCHAR,cast(AUTHORIZEDTIME as datetime),103)=convert(VARCHAR,getdate()-1,103)";
            //    qry3 = " AND convert(VARCHAR,cast(ch.CLAIMSUBTIME as datetime),103)=convert(VARCHAR,getdate()-1,103)";
            //    qry4 = " AND convert(VARCHAR,cast(CLAIMPROTIME as datetime),103)=convert(VARCHAR,getdate()-1,103)";

            //    qry5 = " AND  CASE WHEN ISDATE(DATETIME1) = 0 THEN CONVERT(DATETIME,CONVERT(varchar(10),DATETIME1)) ELSE cast(DATETIME1 as datetime) END  < convert(DATE,getdate()-1,103)";
            //    qry6 = " AND  cast(AUTHORIZEDTIME as datetime) < convert(DATE,getdate()-1,103)";
            //    qry7 = " AND cast(ch.CLAIMSUBTIME as datetime) < convert(DATE,getdate()-1,103)";
            //    qry8 = " AND cast(CLAIMPROTIME as datetime) < convert(DATE,getdate()-1,103)";

            //    //sql = "SELECT coalesce(TP.TPAZONE,TA.TPAZONE,TC.TPAZONE, TCA.TPAZONE,TCAM.TPAZONE) as TPAZONE1 ,ISNULL(sum(TP.totalpreauth),0)totalpreauth,ISNULL(sum(TA.totalpreauthAPP),0)totalpreauthAPP, ISNULL(sum(TC.totalCLAIM),0)totalCLAIM,ISNULL(sum(TCA.totalCLAIMAPP),0)totalCLAIMAPP, ISNULL(sum(TCAM.totalCLAIMAPPAMT),0)totalCLAIMAPPAMT              FROM(SELECT COUNT(TD.REFNO) totalpreauth,TPAZONE FROM  TPADETAILS TD LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO WHERE TPACODE=? " + qry1 + " group by TPAZONE )TP  full OUTER JOIN (SELECT  COUNT(td.PREAUTHSTATUS) totalpreauthAPP,TPAZONE  FROM  TPADETAILS TD LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO where PREAUTHSTATUS in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') AND TPACODE=? " + qry2 + " group by TPAZONE ) TA  ON TP.TPAZONE=TA.TPAZONE full OUTER JOIN (SELECT  COUNT(TD.REFNO) totalCLAIM,TPAZONE FROM  TPADETAILS TD LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO LEFT OUTER JOIN HOSPDETAILS HD on TD.REFNO=HD.REFNO  where CLAIMSTATUS<>'UNSUBMITTED'  AND TPACODE=? " + qry3 + "  group by TPAZONE)TC     ON TP.TPAZONE=TC.TPAZONE full OUTER JOIN (SELECT  COUNT(TD.CLAIMSTATUS) totalCLAIMAPP,TPAZONE FROM  TPADETAILS TD LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO LEFT OUTER JOIN HOSPDETAILS HD on TD.REFNO=HD.REFNO where  claimstatus in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') AND TPACODE=? " + qry4 + " group by TPAZONE)TCA ON TP.TPAZONE=TCA.TPAZONE full OUTER JOIN (SELECT  SUM(TD.CLAIMAPPAMOUNT) totalCLAIMAPPAMT,TPAZONE FROM  TPADETAILS TD LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO LEFT OUTER JOIN HOSPDETAILS HD on TD.REFNO=HD.REFNO where  claimstatus in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') AND TPACODE=? " + qry4 + "   group by TPAZONE) TCAM ON TP.TPAZONE=TCAM.TPAZONE Group by coalesce(TP.TPAZONE,TA.TPAZONE, TC.TPAZONE, TCA.TPAZONE,TCAM.TPAZONE)ORDER BY 1 ";
            //    sql = " IF OBJECT_ID('tempdb..#AFFZONE') IS NOT NULL DROP TABLE #AFFZONE CREATE TABLE #AFFZONE(ID INT IDENTITY(1,1),ZONE VARCHAR(500),) CREATE CLUSTERED INDEX IDX_TEMP_AFF_ZONE ON #AFFZONE(ZONE) INSERT INTO #AFFZONE SELECT val FROM dbo.[GENERIC_SPLIT]((SELECT ZONENAME FROM AFF_ZONE WHERE PAYERCODE = ?),'|') SELECT ZONE as TPAZONE1 ,ISNULL(TOT.totalpreauth,0)totalpreauth,ISNULL(TOT.totalpreauthAPP,0)totalpreauthAPP,ISNULL(TOT.totalsubmmitclaim,0)totalsubmmitclaim,ISNULL(TOT.totalCLAIMAPP,0)totalCLAIMAPP, ISNULL(TOT.totalCLAIMAPPAMT,0)totalCLAIMAPPAMT FROM #AFFZONE ZGM LEFT OUTER JOIN (SELECT coalesce(TP.TPAZONE,TA.TPAZONE,TC.TPAZONE, TCA.TPAZONE,TCAM.TPAZONE) as TPAZONE1 ,ISNULL(sum(TP.totalpreauth),0)totalpreauth,ISNULL(sum(TA.totalpreauthAPP),0)totalpreauthAPP,ISNULL(sum(TC.totalsubmmitclaim),0)totalsubmmitclaim,ISNULL(sum(TCA.totalCLAIMAPP),0)totalCLAIMAPP, ISNULL(sum(TCAM.totalCLAIMAPPAMT),0)totalCLAIMAPPAMT FROM(SELECT COUNT(refno)totalpreauth,hs.TPAZONE FROM HISTORYTABLE hs WHERE historyid='1' and TPACODE =? " + qry1 + " group by TPAZONE )TP  full outer join (SELECT  COUNT(td.PREAUTHSTATUS) totalpreauthAPP,TPAZONE  FROM  TPADETAILS TD LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO where PREAUTHSTATUS in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') AND TPACODE=? " + qry2 + " group by TPAZONE ) TA on(tp.TPAZONE=ta.TPAZONE) full outer join (select count(ch.refno)totalsubmmitclaim,a.TPAZONE from(select refno from CLAIMSHISTORYTABLE ch where ch.HOSPCLAIMREQ='SUBMITTED' and HISTORYID='1' " + qry3 + ")ch left outer join patientinfodetails a on(ch.REFNO=a.REFNO) WHERE a.TPACODE=? GROUP BY a.TPAZONE)TC ON TP.TPAZONE=TC.TPAZONE full OUTER JOIN (SELECT  COUNT(TD.CLAIMSTATUS) totalCLAIMAPP,TPAZONE FROM  TPADETAILS TD LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO LEFT OUTER JOIN HOSPDETAILS HD on TD.REFNO=HD.REFNO where  claimstatus in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') AND TPACODE=? " + qry4 + " group by TPAZONE)TCA ON TP.TPAZONE=TCA.TPAZONE full OUTER JOIN (SELECT  SUM(TD.CLAIMAPPAMOUNT) totalCLAIMAPPAMT,TPAZONE FROM  TPADETAILS TD LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO LEFT OUTER JOIN HOSPDETAILS HD on TD.REFNO=HD.REFNO where  claimstatus in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') AND TPACODE=? " + qry4 + "  group by TPAZONE) TCAM ON TP.TPAZONE=TCAM.TPAZONE Group by coalesce(TP.TPAZONE,TA.TPAZONE, TC.TPAZONE, TCA.TPAZONE,TCAM.TPAZONE)) TOT ON ZGM.ZONE COLLATE DATABASE_DEFAULT = TOT.TPAZONE1 COLLATE DATABASE_DEFAULT ORDER BY 1";

            //    sql1 = "IF OBJECT_ID('tempdb..#AFFZONE') IS NOT NULL DROP TABLE #AFFZONE CREATE TABLE #AFFZONE(ID INT IDENTITY(1,1),ZONE VARCHAR(500),) CREATE CLUSTERED INDEX IDX_TEMP_AFF_ZONE ON #AFFZONE(ZONE) INSERT INTO #AFFZONE SELECT val FROM dbo.[GENERIC_SPLIT]((SELECT ZONENAME FROM AFF_ZONE WHERE PAYERCODE = ?),'|') SELECT ZONE as TPAZONE1,ISNULL(TOT.totalpreauth,0)totalpreauth,ISNULL(TOT.totalpreauthAPP,0)totalpreauthAPP,ISNULL(TOT.totalsubmmitclaim,0)totalsubmmitclaim,ISNULL(TOT.totalCLAIMAPP,0)totalCLAIMAPP, ISNULL(TOT.totalCLAIMAPPAMT,0)totalCLAIMAPPAMT FROM #AFFZONE ZGM LEFT OUTER JOIN (SELECT coalesce(TP.TPAZONE,TA.TPAZONE,TC.TPAZONE, TCA.TPAZONE,TCAM.TPAZONE) as TPAZONE1 ,ISNULL(sum(TP.totalpreauth),0)totalpreauth,ISNULL(sum(TA.totalpreauthAPP),0)totalpreauthAPP,ISNULL(sum(TC.totalsubmmitclaim),0)totalsubmmitclaim,ISNULL(sum(TCA.totalCLAIMAPP),0)totalCLAIMAPP, ISNULL(sum(TCAM.totalCLAIMAPPAMT),0)totalCLAIMAPPAMT FROM(SELECT COUNT(refno)totalpreauth,hs.TPAZONE FROM HISTORYTABLE hs WHERE historyid='1' and TPACODE =? " + qry5 + " group by TPAZONE )TP  full outer join (SELECT  COUNT(td.PREAUTHSTATUS) totalpreauthAPP,TPAZONE  FROM  TPADETAILS TD LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO where PREAUTHSTATUS in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') AND TPACODE=? " + qry6 + " group by TPAZONE ) TA on(tp.TPAZONE=ta.TPAZONE) full outer join (select count(ch.refno)totalsubmmitclaim,a.TPAZONE from(select refno from CLAIMSHISTORYTABLE ch where ch.HOSPCLAIMREQ='SUBMITTED' and HISTORYID='1' " + qry7 + ")ch left outer join patientinfodetails a on(ch.REFNO=a.REFNO) WHERE a.TPACODE=? GROUP BY a.TPAZONE)TC ON TP.TPAZONE=TC.TPAZONE full OUTER JOIN (SELECT  COUNT(TD.CLAIMSTATUS) totalCLAIMAPP,TPAZONE FROM  TPADETAILS TD LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO LEFT OUTER JOIN HOSPDETAILS HD on TD.REFNO=HD.REFNO where  claimstatus in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') AND TPACODE=? " + qry8 + " group by TPAZONE)TCA ON TP.TPAZONE=TCA.TPAZONE full OUTER JOIN (SELECT  SUM(TD.CLAIMAPPAMOUNT) totalCLAIMAPPAMT,TPAZONE FROM  TPADETAILS TD LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO LEFT OUTER JOIN HOSPDETAILS HD on TD.REFNO=HD.REFNO where  claimstatus in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') AND TPACODE=? " + qry8 + "  group by TPAZONE) TCAM ON TP.TPAZONE=TCAM.TPAZONE Group by coalesce(TP.TPAZONE,TA.TPAZONE, TC.TPAZONE, TCA.TPAZONE,TCAM.TPAZONE)) TOT ON ZGM.ZONE COLLATE DATABASE_DEFAULT = TOT.TPAZONE1 COLLATE DATABASE_DEFAULT ORDER BY 1";
            //    //sql = "SELECT TP.TPAZONE,ISNULL(TP.totalpreauth,0)totalpreauth,ISNULL(TA.totalpreauthAPP,0)totalpreauthAPP, ISNULL(TC.totalCLAIM,0)totalCLAIM, ISNULL(TCA.totalCLAIMAPP,0)totalCLAIMAPP, ISNULL(TCAM.totalCLAIMAPPAMT,0)totalCLAIMAPPAMT FROM (SELECT  COUNT(TD.REFNO) totalpreauth,TPAZONE FROM  TPADETAILS TD LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO WHERE TPACODE=? " + qry1 + " group by TPAZONE )TP LEFT OUTER JOIN (SELECT  COUNT(td.PREAUTHSTATUS) totalpreauthAPP,TPAZONE FROM  TPADETAILS TD LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO where PREAUTHSTATUS in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') AND TPACODE=? " + qry2 + " group by TPAZONE) TA ON TP.TPAZONE=TA.TPAZONE LEFT OUTER JOIN (SELECT  COUNT(TD.REFNO) totalCLAIM,TPAZONE FROM  TPADETAILS TD  LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO LEFT OUTER JOIN HOSPDETAILS HD on TD.REFNO=HD.REFNO where CLAIMSTATUS<>'UNSUBMITTED' AND TPACODE=? " + qry3 + "group by TPAZONE)TC ON TP.TPAZONE=TC.TPAZONE LEFT OUTER JOIN (SELECT  COUNT(TD.CLAIMSTATUS) totalCLAIMAPP,TPAZONE FROM  TPADETAILS TD LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO LEFT OUTER JOIN HOSPDETAILS HD on TD.REFNO=HD.REFNO where  claimstatus in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') AND TPACODE=? " + qry4 + "group by TPAZONE)TCA ON TP.TPAZONE=TCA.TPAZONE LEFT OUTER JOIN (SELECT  SUM(TD.CLAIMAPPAMOUNT) totalCLAIMAPPAMT,TPAZONE FROM  TPADETAILS TD LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO LEFT OUTER JOIN HOSPDETAILS HD on TD.REFNO=HD.REFNO where  claimstatus in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') AND TPACODE=? " + qry4 + "group by TPAZONE)TCAM ON TP.TPAZONE=TCAM.TPAZONE ORDER BY TPAZONE ";
            //    cmd = new OleDbCommand(sql, conn);
            //    cmd.CommandTimeout = 600;
            //    cmd1 = new OleDbCommand(sql1, conn);
            //    cmd1.CommandTimeout = 600;
            //}
            //else if (strQuery != "")
            //{
            //    cmd = new OleDbCommand(strQuery, conn);
            //}

            //cmd.Parameters.AddWithValue("ventitycode", entitycode);
            //cmd.Parameters.AddWithValue("ventitycode", entitycode);
            //cmd.Parameters.AddWithValue("ventitycode", entitycode);
            //cmd.Parameters.AddWithValue("ventitycode", entitycode);
            //cmd.Parameters.AddWithValue("ventitycode", entitycode);
            //cmd.Parameters.AddWithValue("ventitycode", entitycode);
            //adpt = new OleDbDataAdapter(cmd);
            //adpt.Fill(ds);
            //ds.Tables[0].TableName = "TODAYTABLE";

            //DataSet ds1 = new DataSet();
            //cmd1.Parameters.AddWithValue("ventitycode", entitycode);
            //cmd1.Parameters.AddWithValue("ventitycode", entitycode);
            //cmd1.Parameters.AddWithValue("ventitycode", entitycode);
            //cmd1.Parameters.AddWithValue("ventitycode", entitycode);
            //cmd1.Parameters.AddWithValue("ventitycode", entitycode);
            //cmd1.Parameters.AddWithValue("ventitycode", entitycode);
            //adpt = new OleDbDataAdapter(cmd1);
            //adpt.Fill(ds1);

            #endregion

            cmd = new OleDbCommand("USP_T_18193_AutoMIS_Curr_ZoneStatistics", connEXPMIS);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = 10000;
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(ds);
            ds.Tables[0].TableName = "TODAYTABLE";

            cmd1 = new OleDbCommand("USP_T_18193_AutoMIS_Cum_ZoneStatistics", connEXPMIS);
            cmd1.CommandType = CommandType.StoredProcedure;
            cmd1.CommandTimeout = 10000;
            adpt = new OleDbDataAdapter(cmd1);
            adpt.Fill(ds1);

            ds1.Tables[0].TableName = "CUMUTABLE";

            ds.Tables.Add(ds1.Tables[0].Copy());
            if (FilePath.Length > 3)
            {
                CreateExcel(ds, "Zone MIS", entitycode, FilePath, SchemeCode);
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (cmd1 != null) cmd1.Dispose();
            if (adpt != null) adpt.Dispose();
            if (connEXPMIS.State != ConnectionState.Closed)
            {
                connEXPMIS.Close();
            }
        }
        return ds;
    }

    [WebMethod]
    public DataSet GetPackageMIS(string entitycode, string SchemeCode, string FilePath, string strQuery)
    {
        OleDbCommand cmd = null, cmd1 = null;
        OleDbDataAdapter adpt = null;
        DataSet ds = new DataSet();
        DataTable dt = new DataTable();
        StringBuilder lSbr = new StringBuilder();
        StringBuilder lSbr1 = new StringBuilder();
        try
        {
            #region Commented Codes

            //if (FilePath.Length > 3 && strQuery == "")
            //{
            //    qry1 = " AND  convert(VARCHAR,CASE WHEN ISDATE(DATETIME1) = 0 THEN CONVERT(DATETIME,CONVERT(varchar(10),DATETIME1)) ELSE cast(DATETIME1 as datetime) END,103)=convert(VARCHAR,getdate()-1,103)";
            //    qry2 = " AND convert(VARCHAR,cast(TD.AUTHORIZEDTIME as datetime),103)=convert(VARCHAR,getdate()-1,103)";
            //    qry3 = " AND  convert(VARCHAR,cast(ch.CLAIMSUBTIME as datetime),103)=convert(VARCHAR,getdate()-1,103)";
            //    qry4 = " AND convert(VARCHAR,cast(TD.CLAIMPROTIME as datetime),103)=convert(VARCHAR,getdate()-1,103)";

            //    qry5 = " AND  CASE WHEN ISDATE(DATETIME1) = 0 THEN CONVERT(DATETIME,CONVERT(varchar(10),DATETIME1)) ELSE cast(DATETIME1 as datetime) END < convert(DATE,getdate()-1,103)";
            //    qry6 = " AND cast(TD.AUTHORIZEDTIME as datetime) < convert(DATE,getdate()-1,103)";
            //    qry7 = " AND  cast(ch.CLAIMSUBTIME as datetime) < convert(DATE,getdate()-1,103)";
            //    qry8 = " AND cast(TD.CLAIMPROTIME as datetime) < convert(DATE,getdate()-1,103)";

            //    //sql = "SELECT TP.PACKAGE_PRO,ISNULL(TP.totalpreauth,0)totalpreauth,ISNULL(TA.totalpreauthAPP,0)totalpreauthAPP,ISNULL(TC.totalCLAIM,0)totalCLAIM,ISNULL(TCA.totalCLAIMAPP,0)totalCLAIMAPP  FROM (SELECT  PACKAGE_PRO,COUNT(TD.REFNO) totalpreauth  FROM  HOSPDETAILS HD LEFT OUTER JOIN TPADETAILS TD  ON TD.REFNO=HD.REFNO LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO WHERE PD.TPACODE=? " + qry1 + " group by PACKAGE_PRO)TP LEFT OUTER JOIN (SELECT  PACKAGE_PRO, COUNT(td.PREAUTHSTATUS) totalpreauthAPP  FROM  HOSPDETAILS HD LEFT OUTER JOIN TPADETAILS TD  ON TD.REFNO=HD.REFNO LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO WHERE TD.PREAUTHSTATUS in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') AND PD.TPACODE=? " + qry2 + " group by PACKAGE_PRO)TA ON TP.PACKAGE_PRO=TA.PACKAGE_PRO LEFT OUTER JOIN (SELECT  PACKAGE_PRO, COUNT(TD.REFNO) totalCLAIM  FROM  HOSPDETAILS HD LEFT OUTER JOIN TPADETAILS TD  ON HD.REFNO=TD.REFNO LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO  WHERE CLAIMSTATUS<>'UNSUBMITTED' AND PD.TPACODE=? " + qry3 + " group by PACKAGE_PRO)TC ON TP.PACKAGE_PRO=TC.PACKAGE_PRO LEFT OUTER JOIN (SELECT  PACKAGE_PRO, COUNT(TD.CLAIMSTATUS) totalCLAIMAPP  FROM  HOSPDETAILS HD LEFT OUTER JOIN TPADETAILS TD  ON TD.REFNO=HD.REFNO LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO WHERE claimstatus in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') AND PD.TPACODE=? " + qry4 + " group by PACKAGE_PRO)TCA ON TP.PACKAGE_PRO=TCA.PACKAGE_PRO ORDER BY PACKAGE_PRO  ";
            //    //  sql="SELECT mt.PROCEDURE_DESCRIPTION,ISNULL(st.totalpreauth,0)totalpreauth,ISNULL(st.totalpreauthAPP,0)totalpreauthAPP,ISNULL(st.totalCLAIM,0)totalCLAIM,ISNULL(st.totalCLAIMAPP,0)totalCLAIMAPP                FROM (SELECT PACKAGEDESCRIPTION.PROCEDURECODE, PACKAGEDESCRIPTION.PROCEDURE_DESCRIPTION FROM dbo.PACKAGEDESCRIPTION WHERE PACKAGEDESCRIPTION.PAYERCODE = ?)MT left outer join(SELECT TP.PACKAGE_PRO,ISNULL(TP.totalpreauth,0)totalpreauth,ISNULL(TA.totalpreauthAPP,0)totalpreauthAPP,ISNULL(TC.totalCLAIM,0)totalCLAIM,ISNULL(TCA.totalCLAIMAPP,0)totalCLAIMAPP               FROM(SELECT  PACKAGE_PRO,COUNT(TD.REFNO) totalpreauth  FROM  HOSPDETAILS HD LEFT OUTER JOIN TPADETAILS TD  ON TD.REFNO=HD.REFNO LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO WHERE PD.TPACODE=?  " + qry1 + " group by PACKAGE_PRO)TP LEFT OUTER JOIN (SELECT  PACKAGE_PRO, COUNT(td.PREAUTHSTATUS) totalpreauthAPP  FROM  HOSPDETAILS HD LEFT OUTER JOIN TPADETAILS TD  ON TD.REFNO=HD.REFNO LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO WHERE PD.TPACODE=? " + qry2 + " group by PACKAGE_PRO)TA ON TP.PACKAGE_PRO=TA.PACKAGE_PRO                                               LEFT OUTER JOIN (SELECT  PACKAGE_PRO, COUNT(TD.REFNO) totalCLAIM  FROM  HOSPDETAILS HD LEFT OUTER JOIN TPADETAILS TD  ON HD.REFNO=TD.REFNO LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO    WHERE CLAIMSTATUS<>'UNSUBMITTED' AND PD.TPACODE=?  " + qry3 + " group by PACKAGE_PRO)TC ON TP.PACKAGE_PRO=TC.PACKAGE_PRO                                                  LEFT OUTER JOIN (SELECT  PACKAGE_PRO, COUNT(TD.CLAIMSTATUS) totalCLAIMAPP  FROM  HOSPDETAILS HD LEFT OUTER JOIN TPADETAILS TD  ON TD.REFNO=HD.REFNO LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO WHERE claimstatus in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') AND PD.TPACODE=?  " + qry4 + " group by PACKAGE_PRO)TCA ON TP.PACKAGE_PRO=TCA.PACKAGE_PRO )st on mt.PROCEDURE_DESCRIPTION=st.PACKAGE_PRO ORDER BY MT.PROCEDURECODE ASC";
            //    // sql = "SELECT mt.PROCEDURE_DESCRIPTION,ISNULL(st.totalpreauth,0)totalpreauth,ISNULL(st.totalpreauthAPP,0)totalpreauthAPP,ISNULL(st.totalsubmmitclaim,0)totalsubmmitclaim,ISNULL(st.totalCLAIMAPP,0)totalCLAIMAPP  FROM (SELECT PACKAGEDESCRIPTION.PROCEDURECODE, PACKAGEDESCRIPTION.PROCEDURE_DESCRIPTION FROM dbo.PACKAGEDESCRIPTION WHERE PACKAGEDESCRIPTION.PAYERCODE = ?)MT left outer join(SELECT TP.PACKAGE_PRO,ISNULL(TP.totalpreauth,0)totalpreauth,ISNULL(TA.totalpreauthAPP,0)totalpreauthAPP,ISNULL(TC.totalsubmmitclaim,0)totalsubmmitclaim,ISNULL(TCA.totalCLAIMAPP,0)totalCLAIMAPP FROM (select COUNT(refno)totalpreauth,package_pro from HISTORYTABLE where historyid='1' and TPACODE =? " + qry1 + " group by package_pro)TP LEFT OUTER JOIN (SELECT  PACKAGE_PRO, COUNT(td.PREAUTHSTATUS) totalpreauthAPP  FROM  TPADETAILS TD  LEFT OUTER JOIN HOSPDETAILS HD  ON TD.REFNO=HD.REFNO LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO WHERE PD.TPACODE=? " + qry2 + " and PREAUTHSTATUS in ('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') group by PACKAGE_PRO)TA ON TP.PACKAGE_PRO=TA.PACKAGE_PRO LEFT OUTER JOIN (select count(ch.refno)totalsubmmitclaim,h.PACKAGE_PRO from(select refno from CLAIMSHISTORYTABLE ch where ch.HOSPCLAIMREQ='SUBMITTED' and HISTORYID='1' " + qry3 + ")ch left outer join patientinfodetails a on(ch.REFNO=a.REFNO) left outer join HOSPDETAILS h on(ch.refno=h.refno)  WHERE a.TPACODE=? GROUP BY h.PACKAGE_PRO)TC ON TP.PACKAGE_PRO=TC.PACKAGE_PRO LEFT OUTER JOIN(SELECT  PACKAGE_PRO, COUNT(TD.CLAIMSTATUS) totalCLAIMAPP  FROM TPADETAILS TD LEFT OUTER JOIN   HOSPDETAILS HD  ON TD.REFNO=HD.REFNO LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO WHERE claimstatus in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') AND PD.TPACODE=?  " + qry4 + " group by PACKAGE_PRO)TCA ON TP.PACKAGE_PRO=TCA.PACKAGE_PRO )st on mt.PROCEDURE_DESCRIPTION=st.PACKAGE_PRO ORDER BY MT.PROCEDURECODE ASC";
            //    lSbr.Append("SELECT mt.PROCEDURE_DESCRIPTION,isnull(tp.totalpreauth,0)totalpreauth,ISNULL(ta.totalpreauthAPP,0)totalpreauthAPP,ISNULL(tc.totalsubmmitclaim,0)totalsubmmitclaim ,ISNULL(tca.totalCLAIMAPP,0)totalCLAIMAPP FROM (SELECT PACKAGEDESCRIPTION.PROCEDURECODE, PACKAGEDESCRIPTION.PROCEDURE_DESCRIPTION FROM dbo.PACKAGEDESCRIPTION WHERE PACKAGEDESCRIPTION.PAYERCODE = ?)MT left outer join (select COUNT(refno)totalpreauth,package_pro from HISTORYTABLE where historyid='1' and TPACODE =? ");
            //    lSbr.Append(qry1);
            //    lSbr.Append("group by package_pro)TP on (mt.PROCEDURE_DESCRIPTION=tp.PACKAGE_PRO) left outer join (SELECT  PACKAGE_PRO, COUNT(td.PREAUTHSTATUS) totalpreauthAPP  FROM  TPADETAILS TD  LEFT OUTER JOIN HOSPDETAILS HD  ON TD.REFNO=HD.REFNO LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO WHERE PD.TPACODE=?");
            //    lSbr.Append(qry2);
            //    lSbr.Append("and PREAUTHSTATUS in ('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') group by PACKAGE_PRO)TA on (mt.PROCEDURE_DESCRIPTION=ta.PACKAGE_PRO )left outer join(select count(ch.refno)totalsubmmitclaim,h.PACKAGE_PRO from(select refno from CLAIMSHISTORYTABLE ch where ch.HOSPCLAIMREQ='SUBMITTED' and HISTORYID='1'");
            //    lSbr.Append(qry3);
            //    lSbr.Append(")ch left outer join patientinfodetails a on(ch.REFNO=a.REFNO) left outer join HOSPDETAILS h on(ch.refno=h.refno)  WHERE a.TPACODE=? GROUP BY h.PACKAGE_PRO)TC on mt.PROCEDURE_DESCRIPTION=tc.PACKAGE_PRO left outer join (SELECT  PACKAGE_PRO, COUNT(TD.CLAIMSTATUS) totalCLAIMAPP  FROM TPADETAILS TD LEFT OUTER JOIN   HOSPDETAILS HD  ON TD.REFNO=HD.REFNO LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO WHERE claimstatus in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') AND PD.TPACODE=?");
            //    lSbr.Append(qry4);
            //    lSbr.Append("group by PACKAGE_PRO)TCA on (mt.PROCEDURE_DESCRIPTION=tca.PACKAGE_PRO) ORDER BY MT.PROCEDURECODE ASC");
            //    // sql = "SELECT mt.PROCEDURE_DESCRIPTION,isnull(tp.totalpreauth,0)totalpreauth,ISNULL(ta.totalpreauthAPP,0)totalpreauthAPP,ISNULL(tc.totalsubmmitclaim,0)totalsubmmitclaim ,ISNULL(tca.totalCLAIMAPP,0)totalCLAIMAPP FROM (SELECT PACKAGEDESCRIPTION.PROCEDURECODE, PACKAGEDESCRIPTION.PROCEDURE_DESCRIPTION FROM dbo.PACKAGEDESCRIPTION WHERE PACKAGEDESCRIPTION.PAYERCODE = ?)MT left outer join (select COUNT(refno)totalpreauth,package_pro from HISTORYTABLE where historyid='1' and TPACODE =? " + qry1 + " group by package_pro)TP on (mt.PROCEDURE_DESCRIPTION=tp.PACKAGE_PRO) left outer join (SELECT  PACKAGE_PRO, COUNT(td.PREAUTHSTATUS) totalpreauthAPP  FROM  TPADETAILS TD  LEFT OUTER JOIN HOSPDETAILS HD  ON TD.REFNO=HD.REFNO LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO WHERE PD.TPACODE=? " + qry2 + " and PREAUTHSTATUS in ('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') group by PACKAGE_PRO)TA on (mt.PROCEDURE_DESCRIPTION=ta.PACKAGE_PRO )left outer join(select count(ch.refno)totalsubmmitclaim,h.PACKAGE_PRO from(select refno from CLAIMSHISTORYTABLE ch where ch.HOSPCLAIMREQ='SUBMITTED' and HISTORYID='1' " + qry3 + ")ch left outer join patientinfodetails a on(ch.REFNO=a.REFNO) left outer join HOSPDETAILS h on(ch.refno=h.refno)  WHERE a.TPACODE=? GROUP BY h.PACKAGE_PRO)TC on mt.PROCEDURE_DESCRIPTION=tc.PACKAGE_PRO left outer join (SELECT  PACKAGE_PRO, COUNT(TD.CLAIMSTATUS) totalCLAIMAPP  FROM TPADETAILS TD LEFT OUTER JOIN   HOSPDETAILS HD  ON TD.REFNO=HD.REFNO LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO WHERE claimstatus in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') AND PD.TPACODE=? " + qry4 + " group by PACKAGE_PRO)TCA on (mt.PROCEDURE_DESCRIPTION=tca.PACKAGE_PRO) ORDER BY MT.PROCEDURECODE ASC";
            //    sql = lSbr.ToString();
            //    lSbr.Remove(0, lSbr.Length);

            //    lSbr1.Append("SELECT mt.PROCEDURE_DESCRIPTION,isnull(tp.totalpreauth,0)totalpreauth,ISNULL(ta.totalpreauthAPP,0)totalpreauthAPP,ISNULL(tc.totalsubmmitclaim,0)totalsubmmitclaim ,ISNULL(tca.totalCLAIMAPP,0)totalCLAIMAPP FROM (SELECT PACKAGEDESCRIPTION.PROCEDURECODE, PACKAGEDESCRIPTION.PROCEDURE_DESCRIPTION FROM dbo.PACKAGEDESCRIPTION WHERE PACKAGEDESCRIPTION.PAYERCODE = ?)MT left outer join (select COUNT(refno)totalpreauth,package_pro from HISTORYTABLE where historyid='1' and TPACODE =? ");
            //    lSbr1.Append(qry5);
            //    lSbr1.Append("group by package_pro)TP on (mt.PROCEDURE_DESCRIPTION=tp.PACKAGE_PRO) left outer join (SELECT  PACKAGE_PRO, COUNT(td.PREAUTHSTATUS) totalpreauthAPP  FROM  TPADETAILS TD  LEFT OUTER JOIN HOSPDETAILS HD  ON TD.REFNO=HD.REFNO LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO WHERE PD.TPACODE=?");
            //    lSbr1.Append(qry6);
            //    lSbr1.Append("and PREAUTHSTATUS in ('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') group by PACKAGE_PRO)TA on (mt.PROCEDURE_DESCRIPTION=ta.PACKAGE_PRO )left outer join(select count(ch.refno)totalsubmmitclaim,h.PACKAGE_PRO from(select refno from CLAIMSHISTORYTABLE ch where ch.HOSPCLAIMREQ='SUBMITTED' and HISTORYID='1'");
            //    lSbr1.Append(qry7);
            //    lSbr1.Append(")ch left outer join patientinfodetails a on(ch.REFNO=a.REFNO) left outer join HOSPDETAILS h on(ch.refno=h.refno)  WHERE a.TPACODE=? GROUP BY h.PACKAGE_PRO)TC on mt.PROCEDURE_DESCRIPTION=tc.PACKAGE_PRO left outer join (SELECT  PACKAGE_PRO, COUNT(TD.CLAIMSTATUS) totalCLAIMAPP  FROM TPADETAILS TD LEFT OUTER JOIN   HOSPDETAILS HD  ON TD.REFNO=HD.REFNO LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO WHERE claimstatus in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') AND PD.TPACODE=?");
            //    lSbr1.Append(qry8);
            //    lSbr1.Append("group by PACKAGE_PRO)TCA on (mt.PROCEDURE_DESCRIPTION=tca.PACKAGE_PRO) ORDER BY MT.PROCEDURECODE ASC");
            //    // sql = "SELECT mt.PROCEDURE_DESCRIPTION,isnull(tp.totalpreauth,0)totalpreauth,ISNULL(ta.totalpreauthAPP,0)totalpreauthAPP,ISNULL(tc.totalsubmmitclaim,0)totalsubmmitclaim ,ISNULL(tca.totalCLAIMAPP,0)totalCLAIMAPP FROM (SELECT PACKAGEDESCRIPTION.PROCEDURECODE, PACKAGEDESCRIPTION.PROCEDURE_DESCRIPTION FROM dbo.PACKAGEDESCRIPTION WHERE PACKAGEDESCRIPTION.PAYERCODE = ?)MT left outer join (select COUNT(refno)totalpreauth,package_pro from HISTORYTABLE where historyid='1' and TPACODE =? " + qry1 + " group by package_pro)TP on (mt.PROCEDURE_DESCRIPTION=tp.PACKAGE_PRO) left outer join (SELECT  PACKAGE_PRO, COUNT(td.PREAUTHSTATUS) totalpreauthAPP  FROM  TPADETAILS TD  LEFT OUTER JOIN HOSPDETAILS HD  ON TD.REFNO=HD.REFNO LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO WHERE PD.TPACODE=? " + qry2 + " and PREAUTHSTATUS in ('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') group by PACKAGE_PRO)TA on (mt.PROCEDURE_DESCRIPTION=ta.PACKAGE_PRO )left outer join(select count(ch.refno)totalsubmmitclaim,h.PACKAGE_PRO from(select refno from CLAIMSHISTORYTABLE ch where ch.HOSPCLAIMREQ='SUBMITTED' and HISTORYID='1' " + qry3 + ")ch left outer join patientinfodetails a on(ch.REFNO=a.REFNO) left outer join HOSPDETAILS h on(ch.refno=h.refno)  WHERE a.TPACODE=? GROUP BY h.PACKAGE_PRO)TC on mt.PROCEDURE_DESCRIPTION=tc.PACKAGE_PRO left outer join (SELECT  PACKAGE_PRO, COUNT(TD.CLAIMSTATUS) totalCLAIMAPP  FROM TPADETAILS TD LEFT OUTER JOIN   HOSPDETAILS HD  ON TD.REFNO=HD.REFNO LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO WHERE claimstatus in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') AND PD.TPACODE=? " + qry4 + " group by PACKAGE_PRO)TCA on (mt.PROCEDURE_DESCRIPTION=tca.PACKAGE_PRO) ORDER BY MT.PROCEDURECODE ASC";
            //    sql1 = lSbr1.ToString();
            //    lSbr1.Remove(0, lSbr1.Length);

            //    cmd = new OleDbCommand(sql, conn);
            //    cmd1 = new OleDbCommand(sql1, conn);
            //}
            //else if (strQuery != "")
            //{
            //    cmd = new OleDbCommand(strQuery, conn);
            //}
            //cmd.Parameters.AddWithValue("ventitycode", entitycode);
            //cmd.Parameters.AddWithValue("ventitycode", entitycode);
            //cmd.Parameters.AddWithValue("ventitycode", entitycode);
            //cmd.Parameters.AddWithValue("ventitycode", entitycode);
            //cmd.Parameters.AddWithValue("ventitycode", entitycode);

            //adpt = new OleDbDataAdapter(cmd);
            //adpt.Fill(ds);

            //DataTable dt = new DataTable();
            //cmd1.Parameters.AddWithValue("ventitycode", entitycode);
            //cmd1.Parameters.AddWithValue("ventitycode", entitycode);
            //cmd1.Parameters.AddWithValue("ventitycode", entitycode);
            //cmd1.Parameters.AddWithValue("ventitycode", entitycode);
            //cmd1.Parameters.AddWithValue("ventitycode", entitycode);

            //adpt = new OleDbDataAdapter(cmd1);
            //adpt.Fill(dt);

            #endregion

            cmd = new OleDbCommand("USP_T_18193_AutoMIS_Curr_PaPrStatistics", connEXPMIS);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = 10000;
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(ds);

            cmd1 = new OleDbCommand("USP_T_18193_AutoMIS_Cum_PaPrStatistics", connEXPMIS);
            cmd1.CommandType = CommandType.StoredProcedure;
            cmd1.CommandTimeout = 10000;
            adpt = new OleDbDataAdapter(cmd1);
            adpt.Fill(dt);

            ds.Tables.Add(dt);
            if (FilePath.Length > 3)
            {
                CreateExcel(ds, "Package MIS", entitycode, FilePath, SchemeCode);
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (cmd1 != null) cmd1.Dispose();
            if (adpt != null) adpt.Dispose();
            if (connEXPMIS.State != ConnectionState.Closed)
            {
                connEXPMIS.Close();
            }
        }
        return ds;
    }

    [WebMethod]
    public void GetConsolidatedMIS(string entitycode, string SchemeCode, string FilePath, string strQuery, string strQuery1)
    {
        #region Old
        /*
        OleDbCommand cmd = null;
        OleDbCommand cmd1 = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;
        DataTable dt1 = null;
        DataTable dt2 = null;
        DataSet ds = null;
        string qry1 = "";
        string qry2 = "";
        string qry3 = "";
        string qry4 = "";
        string qry5 = "";
        string qry6 = "";
        string qry7 = "";
        string qry8 = "";
        string qry9 = "";
        string qry10 = "";
        string qry11 = "";
        string qry12 = "";
        string qry13 = "";
        string qry14 = "";
        string qry15 = "";
        // string strQuery = "";
        // string strQuery1 = "";
        string ConditionQuery = "";
        try
        {
            if (FilePath.Length > 3 && strQuery == "")
            {
                //qry1 = " AND cast(datetime1 as datetime)< GETDATE()";
                //qry2 = " AND cast(AUTHORIZEDTIME as datetime) < GETDATE() ";
                //qry3 = " AND  cast(CLAIMSUBTIME as datetime)< GETDATE() ";
                //qry4 = " AND  cast(CLAIMPROTIME as datetime) < GETDATE() ";
                //qry5 = " AND  cast((case when CONFIRMTIME IS NULL  then GETDATE()-1 else CONFIRMTIME end) as datetime) < GETDATE() ";

                //qry6 = " AND convert(VARCHAR,cast(datetime1 as datetime),103)=convert(VARCHAR,getdate(),103) ";
                //qry7 = " AND convert(VARCHAR,cast(AUTHORIZEDTIME as datetime),103)=convert(VARCHAR,getdate(),103) ";
                //qry8 = " AND convert(VARCHAR,cast(CLAIMSUBTIME as datetime),103)=convert(VARCHAR,getdate(),103) ";
                //qry9 = " AND convert(VARCHAR,cast(CLAIMPROTIME as datetime),103)=convert(VARCHAR,getdate(),103) ";
                //qry10 = " AND convert(VARCHAR,cast((case when CONFIRMTIME IS NULL  then GETDATE()-1 else CONFIRMTIME end) as datetime),103)=convert(VARCHAR,getdate(),103) ";


                //strQuery = "SELECT 'Total Previous Till'+' '+Convert(varchar,GETDATE()-1,103)DATE,sum(TP.totalpreauth)totalpreauth,sum(TA.totalpreauthAPP)totalpreauthAPP,sum(TC.totalCLAIM)totalCLAIM,sum(TCA.totalCLAIMAPP)totalCLAIMAPP,sum(TOTALPREAUTHAPPAMOUNT)TOTALPREAUTHAPPAMOUNT,sum(totalCLAIMAPPAMT)totalCLAIMAPPAMT,SUM(totalpaymentstatus)totalpaymentstatus,SUM(totalnetpaybleAmt)totalnetpaybleAmt FROM  (SELECT COUNT(TD.REFNO) totalpreauth,datetime1,TD.REFNO FROM  TPADETAILS TD LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO  WHERE PD.TPACODE=? " + qry1 + " GROUP BY datetime1,TD.REFNO)TP LEFT OUTER JOIN (SELECT COUNT(TD.PREAUTHSTATUS) totalpreauthAPP,SUM(TD.TOTALAPPAMOUNT)TOTALPREAUTHAPPAMOUNT,AUTHORIZEDTIME,TD.REFNO FROM TPADETAILS TD LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO WHERE TD.PREAUTHSTATUS in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') AND PD.TPACODE=? " + qry2 + " GROUP BY AUTHORIZEDTIME,TD.REFNO)TA ON (TP.REFNO=TA.REFNO) LEFT OUTER JOIN (SELECT COUNT(TD.REFNO) totalCLAIM ,CLAIMSUBTIME,TD.REFNO FROM TPADETAILS TD LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO LEFT OUTER JOIN HOSPDETAILS HD ON TD.REFNO=HD.REFNO WHERE CLAIMSTATUS<>'UNSUBMITTED' AND PD.TPACODE=? " + qry3 + " GROUP BY CLAIMSUBTIME,TD.REFNO)TC ON (TP.REFNO=TC.REFNO)LEFT OUTER JOIN (SELECT COUNT(TD.CLAIMSTATUS) totalCLAIMAPP ,SUM(TD.CLAIMAPPAMOUNT) totalCLAIMAPPAMT,CLAIMPROTIME,TD.REFNO FROM TPADETAILS TD LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO   LEFT OUTER JOIN HOSPDETAILS HD ON TD.REFNO=HD.REFNO WHERE claimstatus in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') AND PD.TPACODE=? " + qry4 + " GROUP BY CLAIMPROTIME,TD.REFNO)TCA ON TP.REFNO=TCA.REFNO LEFT OUTER JOIN (select COUNT(paymentstatus)totalpaymentstatus,SUM(netpayble)totalnetpaybleAmt,CONFIRMTIME,PE.REFNO from PAYER_EFTDATA PE LEFT OUTER JOIN PATIENTINFODETAILS PD ON PE.REFNO=PD.REFNO   LEFT OUTER JOIN HOSPDETAILS HD ON PE.REFNO=HD.REFNO WHERE  PAYMENTSTATUS='paid' AND PD.TPACODE=? " + qry5 + " GROUP BY CONFIRMTIME,PE.REFNO)EFT ON TP.REFNO=EFT.REFNO order by 1 asc";
                //strQuery1 = "SELECT Convert(varchar,GETDATE(),103)DATE,sum(TP.totalpreauth)totalpreauth,sum(TA.totalpreauthAPP)totalpreauthAPP,sum(TC.totalCLAIM)totalCLAIM,sum(TCA.totalCLAIMAPP)totalCLAIMAPP,sum(TOTALPREAUTHAPPAMOUNT)TOTALPREAUTHAPPAMOUNT,sum(totalCLAIMAPPAMT)totalCLAIMAPPAMT,SUM(totalpaymentstatus)totalpaymentstatus,SUM(totalnetpaybleAmt)totalnetpaybleAmt FROM  (SELECT COUNT(TD.REFNO) totalpreauth,datetime1,TD.REFNO FROM  TPADETAILS TD LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO  WHERE PD.TPACODE=? " + qry6 + " GROUP BY datetime1,TD.REFNO)TP LEFT OUTER JOIN (SELECT COUNT(TD.PREAUTHSTATUS) totalpreauthAPP,SUM(TD.TOTALAPPAMOUNT)TOTALPREAUTHAPPAMOUNT,AUTHORIZEDTIME,TD.REFNO FROM TPADETAILS TD LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO WHERE TD.PREAUTHSTATUS in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') AND PD.TPACODE=? " + qry7 + " GROUP BY AUTHORIZEDTIME,TD.REFNO)TA ON (TP.REFNO=TA.REFNO) LEFT OUTER JOIN (SELECT COUNT(TD.REFNO) totalCLAIM ,CLAIMSUBTIME,TD.REFNO FROM TPADETAILS TD LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO LEFT OUTER JOIN HOSPDETAILS HD ON TD.REFNO=HD.REFNO WHERE CLAIMSTATUS<>'UNSUBMITTED' AND PD.TPACODE=? " + qry8 + " GROUP BY CLAIMSUBTIME,TD.REFNO)TC ON (TP.REFNO=TC.REFNO)LEFT OUTER JOIN (SELECT COUNT(TD.CLAIMSTATUS) totalCLAIMAPP ,SUM(TD.CLAIMAPPAMOUNT) totalCLAIMAPPAMT,CLAIMPROTIME,TD.REFNO FROM TPADETAILS TD LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO   LEFT OUTER JOIN HOSPDETAILS HD ON TD.REFNO=HD.REFNO WHERE claimstatus in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') AND PD.TPACODE=? " + qry9 + " GROUP BY CLAIMPROTIME,TD.REFNO)TCA ON TP.REFNO=TCA.REFNO LEFT OUTER JOIN (select COUNT(paymentstatus)totalpaymentstatus,SUM(netpayble)totalnetpaybleAmt,CONFIRMTIME,PE.REFNO from PAYER_EFTDATA PE LEFT OUTER JOIN PATIENTINFODETAILS PD ON PE.REFNO=PD.REFNO   LEFT OUTER JOIN HOSPDETAILS HD ON PE.REFNO=HD.REFNO WHERE  PAYMENTSTATUS='paid' AND PD.TPACODE=? " + qry10 + " GROUP BY CONFIRMTIME,PE.REFNO)EFT ON TP.REFNO=EFT.REFNO order by 1 asc";

                /*************************************12 May 2012 Shyjith: Starting**************************************************
                qry1 = " AND CASE WHEN ISDATE(fstsubtime) = 0 THEN CONVERT(DATETIME,CONVERT(varchar(10),fstsubtime)) ELSE cast(fstsubtime as datetime) END<CONVERT(DATE,GETDATE()-1,103)";
                qry2 = " AND cast(AUTHORIZEDTIME as datetime) < CONVERT(DATE,GETDATE()-1,103)";
                qry3 = " AND  cast(ch.CLAIMSUBTIME as datetime)< CONVERT(DATE,GETDATE()-1,103) ";
                qry4 = " AND  cast(CLAIMPROTIME as datetime) < CONVERT(DATE,GETDATE()-1,103) ";
                qry5 = " AND  cast((case when CONFIRMTIME IS NULL  then GETDATE()-2 else CONFIRMTIME end) as datetime) < CONVERT(DATE,GETDATE()-1,103) ";

                qry6 = " AND convert(VARCHAR,CASE WHEN ISDATE(fstsubtime) = 0 THEN CONVERT(DATETIME,CONVERT(varchar(10),fstsubtime)) ELSE cast(fstsubtime as datetime) END,103)=convert(VARCHAR,getdate()-1,103) ";
                qry7 = " AND convert(VARCHAR,cast(AUTHORIZEDTIME as datetime),103)=convert(VARCHAR,getdate()-1,103) ";
                qry8 = " AND convert(VARCHAR,cast(ch.CLAIMSUBTIME as datetime),103)=convert(VARCHAR,getdate()-1,103) ";
                qry9 = " AND convert(VARCHAR,cast(CLAIMPROTIME as datetime),103)=convert(VARCHAR,getdate()-1,103) ";
                qry10 = " AND convert(VARCHAR,cast((case when CONFIRMTIME IS NULL  then GETDATE()-2 else CONFIRMTIME end) as datetime),103)=convert(VARCHAR,getdate()-1,103) ";
                *********************************************************12 May 2012 Shyjith: End***********************************************************/
        //strQuery = "select 'Total Previous Till'+' '+Convert(varchar,GETDATE()-2,103)DATE,SUM(a.refno)refno,SUM(a.approvereffno)approvereffno,SUM(a.TOTALAPPAMOUNT)TOTALAPPAMOUNT,SUM(a.claimtotalclaim)claimtotalclaim,SUM(claimapprovreffno)claimapprovreffno,SUM(a.TOTALclaimAPPAMOUNT)TOTALclaimAPPAMOUNT,SUM(a.totalpaymentstatus)totalpaymentstatus,SUM(a.totalnetpaybleAmt)totalnetpaybleAmt from (SELECT count(a.refno) refno, null approvereffno,null TOTALAPPAMOUNT ,null claimtotalclaim ,null claimapprovreffno,null TOTALclaimAPPAMOUNT,null totalpaymentstatus,null totalnetpaybleAmt from patientinfodetails a,tpadetails b,hospdetails c left outer join PPN_PATADDINFO x on(c.refno=x.refno) where a.refno=b.refno and a.refno=c.refno and tpacode=? " + qry1 + " union (SELECT null refno, count(a.refno) approvereffno,sum(TOTALAPPAMOUNT) TOTALAPPAMOUNT,null claimtotalclaim ,null claimapprovreffno,null TOTALclaimAPPAMOUNT,null totalpaymentstatus,null totalnetpaybleAmt from patientinfodetails a,tpadetails b,hospdetails c left outer join PPN_PATADDINFO x on(c.refno=x.refno) where a.refno=b.refno and a.refno=c.refno and tpacode=? " + qry2 + " and PREAUTHSTATUS in ('APPROVED','ENHANCED')union SELECT null refno,null approvereffno,null TOTALAPPAMOUNT,count(a.refno) claimtotalclaim,null claimapprovreffno,null TOTALclaimAPPAMOUNT,null totalpaymentstatus,null totalnetpaybleAmt FROM patientinfodetails a,tpadetails e,hospdetails c, TPACLAIMSINFO b left outer join PPN_PATADDINFO x on(b.refno=x.refno) WHERE a.refno=b.refno and a.refno=c.refno  and a.refno=e.refno and CLAIMSTATUS<>'UNSUBMITTED' and tpacode=? " + qry3 + " union SELECT null refno,null approvereffno,null TOTALAPPAMOUNT,null claimtotalclaim,count(a.refno)claimapprovreffno,sum(CLAIMAPPAMOUNT) TOTALclaimAPPAMOUNT,null totalpaymentstatus,null totalnetpaybleAmt FROM patientinfodetails a,tpadetails e,hospdetails c, TPACLAIMSINFO b left outer join PPN_PATADDINFO x on(b.refno=x.refno) WHERE a.refno=b.refno and a.refno=c.refno  and a.refno=e.refno and claimstatus in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') and tpacode=? " + qry4 + " union select null refno,null approvereffno,null TOTALAPPAMOUNT,null claimtotalclaim ,null claimapprovreffno,null TOTALclaimAPPAMOUNT,COUNT(paymentstatus)totalpaymentstatus,SUM(netpayble)totalnetpaybleAmt from PAYER_EFTDATA PE LEFT OUTER JOIN PATIENTINFODETAILS PD ON PE.REFNO=PD.REFNO   LEFT OUTER JOIN HOSPDETAILS HD ON PE.REFNO=HD.REFNO WHERE  PAYMENTSTATUS='paid' AND PD.TPACODE=? " + qry5 + "))a ";
        //strQuery1 = "select Convert(varchar,GETDATE()-1,103)DATE,SUM(a.refno)refno,SUM(a.approvereffno)approvereffno,SUM(a.TOTALAPPAMOUNT)TOTALAPPAMOUNT,SUM(a.claimtotalclaim)claimtotalclaim,SUM(claimapprovreffno)claimapprovreffno,SUM(a.TOTALclaimAPPAMOUNT)TOTALclaimAPPAMOUNT,SUM(a.totalpaymentstatus)totalpaymentstatus,SUM(a.totalnetpaybleAmt)totalnetpaybleAmt from (SELECT count(a.refno) refno, null approvereffno,null TOTALAPPAMOUNT ,null claimtotalclaim ,null claimapprovreffno,null TOTALclaimAPPAMOUNT,null totalpaymentstatus,null totalnetpaybleAmt from patientinfodetails a,tpadetails b,hospdetails c left outer join PPN_PATADDINFO x on(c.refno=x.refno) where a.refno=b.refno and a.refno=c.refno and tpacode=? " + qry6 + " union (SELECT null refno, count(a.refno) approvereffno,sum(TOTALAPPAMOUNT) TOTALAPPAMOUNT,null claimtotalclaim ,null claimapprovreffno,null TOTALclaimAPPAMOUNT,null totalpaymentstatus,null totalnetpaybleAmt from patientinfodetails a,tpadetails b,hospdetails c left outer join PPN_PATADDINFO x on(c.refno=x.refno) where a.refno=b.refno and a.refno=c.refno and tpacode=? " + qry7 + " and PREAUTHSTATUS in ('APPROVED','ENHANCED')union SELECT null refno,null approvereffno,null TOTALAPPAMOUNT,count(a.refno) claimtotalclaim,null claimapprovreffno,null TOTALclaimAPPAMOUNT,null totalpaymentstatus,null totalnetpaybleAmt FROM patientinfodetails a,tpadetails e,hospdetails c, TPACLAIMSINFO b left outer join PPN_PATADDINFO x on(b.refno=x.refno) WHERE a.refno=b.refno and a.refno=c.refno  and a.refno=e.refno and CLAIMSTATUS<>'UNSUBMITTED' and tpacode=? " + qry8 + " union SELECT null refno,null approvereffno,null TOTALAPPAMOUNT,null claimtotalclaim,count(a.refno)claimapprovreffno,sum(CLAIMAPPAMOUNT) TOTALclaimAPPAMOUNT,null totalpaymentstatus,null totalnetpaybleAmt FROM patientinfodetails a,tpadetails e,hospdetails c, TPACLAIMSINFO b left outer join PPN_PATADDINFO x on(b.refno=x.refno) WHERE a.refno=b.refno and a.refno=c.refno  and a.refno=e.refno and claimstatus in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') and tpacode=? " + qry9 + " union select null refno,null approvereffno,null TOTALAPPAMOUNT,null claimtotalclaim ,null claimapprovreffno,null TOTALclaimAPPAMOUNT,COUNT(paymentstatus)totalpaymentstatus,SUM(netpayble)totalnetpaybleAmt from PAYER_EFTDATA PE LEFT OUTER JOIN PATIENTINFODETAILS PD ON PE.REFNO=PD.REFNO   LEFT OUTER JOIN HOSPDETAILS HD ON PE.REFNO=HD.REFNO WHERE  PAYMENTSTATUS='paid' AND PD.TPACODE=? " + qry10 + "))a ";
        //strQuery = "select 'Total Previous Till'+' '+Convert(varchar,GETDATE()-2,103)DATE,isNULL(SUM(a.refno),0)refno,isNULL(SUM(a.approvereffno),0)approvereffno,isnull(SUM(a.TOTALAPPAMOUNT),0)TOTALAPPAMOUNT,isNULL(SUM(a.claimtotalclaim),0)claimtotalclaim,isNULL(SUM(claimapprovreffno),0)claimapprovreffno,isNULL(SUM(a.TOTALclaimAPPAMOUNT),0)TOTALclaimAPPAMOUNT,isNULL(SUM(a.totalpaymentstatus),0)totalpaymentstatus,isNULL(SUM(a.totalnetpaybleAmt),0)totalnetpaybleAmt from (SELECT count(a.refno) refno, null approvereffno,null TOTALAPPAMOUNT ,null claimtotalclaim ,null claimapprovreffno,null TOTALclaimAPPAMOUNT,null totalpaymentstatus,null totalnetpaybleAmt from  patientinfodetails a left outer join tpadetails b on (a.REFNO=b.REFNO) left outer join hospdetails c on(a.REFNO=c.REFNO) left outer join (SELECT refno, DATETIME1 fstsubtime FROM HISTORYTABLE WHERE historyid='1' and TPACODE =?)d on(a.REFNO=d.REFNO)  where  tpacode=? " + qry1 + "  union  (SELECT null refno, count(a.refno) approvereffno,sum(TOTALAPPAMOUNT) TOTALAPPAMOUNT,null claimtotalclaim ,null claimapprovreffno,null TOTALclaimAPPAMOUNT,null totalpaymentstatus,null totalnetpaybleAmt from patientinfodetails a left outer join tpadetails b on(a.REFNO=b.REFNO)left outer join  hospdetails c on(a.refno=c.REFNO) left outer join PPN_PATADDINFO x on(c.refno=x.refno) where  tpacode=? and PREAUTHSTATUS in('APPROVED','ENHANCED') " + qry2 + ")union ( SELECT null refno,null approvereffno,null TOTALAPPAMOUNT,count(ch.REFNO) claimtotalclaim,null claimapprovreffno,null TOTALclaimAPPAMOUNT,null totalpaymentstatus,null totalnetpaybleAmt FROM CLAIMSHISTORYTABLE ch left outer join patientinfodetails a on(a.REFNO=ch.REFNO and HISTORYID='1') left outer join tpadetails e on (ch.REFNO=e.REFNO) left outer join hospdetails c on(ch.REFNO=c.REFNO) left outer join TPACLAIMSINFO b on(ch.REFNO=b.REFNO) WHERE tpacode=? and ch.HOSPCLAIMREQ='SUBMITTED' " + qry3 + ")  union (SELECT null refno,null approvereffno,null TOTALAPPAMOUNT,null claimtotalclaim,count(a.refno)claimapprovreffno,sum(CLAIMAPPAMOUNT) TOTALclaimAPPAMOUNT,null totalpaymentstatus,null totalnetpaybleAmt FROM patientinfodetails a,tpadetails e,hospdetails c, TPACLAIMSINFO b left outer join PPN_PATADDINFO x on(b.refno=x.refno) WHERE a.refno=b.refno and a.refno=c.refno  and a.refno=e.refno and claimstatus in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') and tpacode=? " + qry4 + ")  union (select null refno,null approvereffno,null TOTALAPPAMOUNT,null claimtotalclaim ,null claimapprovreffno,null TOTALclaimAPPAMOUNT,COUNT(paymentstatus)totalpaymentstatus,SUM(netpayble)totalnetpaybleAmt from PAYER_EFTDATA PE LEFT OUTER JOIN PATIENTINFODETAILS PD ON PE.REFNO=PD.REFNO   LEFT OUTER JOIN HOSPDETAILS HD ON PE.REFNO=HD.REFNO WHERE  PAYMENTSTATUS='paid' AND PD.TPACODE=? " + qry5 + "))a";
        //SHYJITH 25-04-2013 
        //strQuery = "select 'Total Previous Till'+' '+Convert(varchar,GETDATE()-2,103)DATE,isNULL(SUM(a.refno),0)refno,isNULL(SUM(a.approvereffno),0)approvereffno,isnull(SUM(a.TOTALAPPAMOUNT),0)TOTALAPPAMOUNT,isNULL(SUM(a.claimtotalclaim),0)claimtotalclaim,isNULL(SUM(claimapprovreffno),0)claimapprovreffno,isNULL(SUM(a.TOTALclaimAPPAMOUNT),0)TOTALclaimAPPAMOUNT,isNULL(SUM(a.totalpaymentstatus),0)totalpaymentstatus,isNULL(SUM(a.totalnetpaybleAmt),0)totalnetpaybleAmt from (	SELECT count(a.refno) refno, null approvereffno,null TOTALAPPAMOUNT ,null claimtotalclaim ,null claimapprovreffno,null TOTALclaimAPPAMOUNT,null totalpaymentstatus,null totalnetpaybleAmt from  patientinfodetails a left outer join tpadetails b on (a.REFNO=b.REFNO) left outer join hospdetails c on(a.REFNO=c.REFNO) left outer join (SELECT refno, DATETIME1 fstsubtime FROM HISTORYTABLE WHERE historyid='1' and TPACODE =?)d on(a.REFNO=d.REFNO)  where  tpacode=? " + qry1 + "  union  (SELECT null refno, count(a.refno) approvereffno,sum(TOTALAPPAMOUNT) TOTALAPPAMOUNT,null claimtotalclaim ,null claimapprovreffno,null TOTALclaimAPPAMOUNT,null totalpaymentstatus,null totalnetpaybleAmt from patientinfodetails a left outer join tpadetails b on(a.REFNO=b.REFNO)left outer join  hospdetails c on(a.refno=c.REFNO) left outer join PPN_PATADDINFO x on(c.refno=x.refno) where  tpacode=? and PREAUTHSTATUS in('NEED MORE INFO','APPROVED','CANCEL','INFO SUBMITTED','ENHANCED','ENHANCE-DENIED','DENIED','RECONSIDER','VALIDATED','ENHANCE') " + qry2 + " And TOTALAPPAMOUNT>0 )union ( SELECT null refno,null approvereffno,null TOTALAPPAMOUNT,count(ch.REFNO) claimtotalclaim,null claimapprovreffno,null TOTALclaimAPPAMOUNT,null totalpaymentstatus,null totalnetpaybleAmt FROM CLAIMSHISTORYTABLE ch left outer join patientinfodetails a on(a.REFNO=ch.REFNO and HISTORYID='1') left outer join tpadetails e on (ch.REFNO=e.REFNO) left outer join hospdetails c on(ch.REFNO=c.REFNO) left outer join TPACLAIMSINFO b on(ch.REFNO=b.REFNO) WHERE tpacode=? and ch.HOSPCLAIMREQ='SUBMITTED' " + qry3 + ")  union (SELECT null refno,null approvereffno,null TOTALAPPAMOUNT,null claimtotalclaim,count(a.refno)claimapprovreffno,sum(CLAIMAPPAMOUNT) TOTALclaimAPPAMOUNT,null totalpaymentstatus,null totalnetpaybleAmt FROM patientinfodetails a,tpadetails e,hospdetails c, TPACLAIMSINFO b left outer join PPN_PATADDINFO x on(b.refno=x.refno) WHERE a.refno=b.refno and a.refno=c.refno  and a.refno=e.refno and claimstatus in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') and tpacode=? " + qry4 + ")  union (select null refno,null approvereffno,null TOTALAPPAMOUNT,null claimtotalclaim ,null claimapprovreffno,null TOTALclaimAPPAMOUNT,COUNT(paymentstatus)totalpaymentstatus,SUM(netpayble)totalnetpaybleAmt from PAYER_EFTDATA PE LEFT OUTER JOIN PATIENTINFODETAILS PD ON PE.REFNO=PD.REFNO   LEFT OUTER JOIN HOSPDETAILS HD ON PE.REFNO=HD.REFNO WHERE  PAYMENTSTATUS='paid' AND PD.TPACODE=? " + qry5 + "))a";
        /*11 05 2013 strQuery = "select 'Total Previous Till'+' '+Convert(varchar,GETDATE()-2,103)DATE,isNULL(SUM(a.refno),0)refno,isNULL(SUM(a.approvereffno),0)approvereffno,isnull(SUM(a.TOTALAPPAMOUNT),0)TOTALAPPAMOUNT,isNULL(SUM(a.claimtotalclaim),0)claimtotalclaim,isNULL(SUM(claimapprovreffno),0)claimapprovreffno,isNULL(SUM(a.TOTALclaimAPPAMOUNT),0)TOTALclaimAPPAMOUNT,isNULL(SUM(a.totalpaymentstatus),0)totalpaymentstatus,isNULL(SUM(a.totalnetpaybleAmt),0)totalnetpaybleAmt from (	SELECT count(a.refno) refno, null approvereffno,null TOTALAPPAMOUNT ,null claimtotalclaim ,null claimapprovreffno,null TOTALclaimAPPAMOUNT,null totalpaymentstatus,null totalnetpaybleAmt from  patientinfodetails a left outer join tpadetails b on (a.REFNO=b.REFNO) left outer join hospdetails c on(a.REFNO=c.REFNO) left outer join (SELECT refno, DATETIME1 fstsubtime FROM HISTORYTABLE WHERE historyid='1' and TPACODE =?)d on(a.REFNO=d.REFNO)  where  tpacode=? " + qry1 + "  union  (SELECT null refno, count(a.refno) approvereffno,sum(TOTALAPPAMOUNT) TOTALAPPAMOUNT,null claimtotalclaim ,null claimapprovreffno,null TOTALclaimAPPAMOUNT,null totalpaymentstatus,null totalnetpaybleAmt from patientinfodetails a left outer join tpadetails b on(a.REFNO=b.REFNO)left outer join  hospdetails c on(a.refno=c.REFNO) left outer join PPN_PATADDINFO x on(c.refno=x.refno) where  tpacode=?  " + qry2 + " And TOTALAPPAMOUNT>0 )union ( SELECT null refno,null approvereffno,null TOTALAPPAMOUNT,count(ch.REFNO) claimtotalclaim,null claimapprovreffno,null TOTALclaimAPPAMOUNT,null totalpaymentstatus,null totalnetpaybleAmt FROM CLAIMSHISTORYTABLE ch left outer join patientinfodetails a on(a.REFNO=ch.REFNO and HISTORYID='1') left outer join tpadetails e on (ch.REFNO=e.REFNO) left outer join hospdetails c on(ch.REFNO=c.REFNO) left outer join TPACLAIMSINFO b on(ch.REFNO=b.REFNO) WHERE tpacode=? and ch.HOSPCLAIMREQ='SUBMITTED' " + qry3 + ")  union (SELECT null refno,null approvereffno,null TOTALAPPAMOUNT,null claimtotalclaim,count(a.refno)claimapprovreffno,sum(CLAIMAPPAMOUNT) TOTALclaimAPPAMOUNT,null totalpaymentstatus,null totalnetpaybleAmt FROM patientinfodetails a,tpadetails e,hospdetails c, TPACLAIMSINFO b left outer join PPN_PATADDINFO x on(b.refno=x.refno) WHERE a.refno=b.refno and a.refno=c.refno  and a.refno=e.refno and claimstatus in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') and tpacode=? " + qry4 + ")  union (select null refno,null approvereffno,null TOTALAPPAMOUNT,null claimtotalclaim ,null claimapprovreffno,null TOTALclaimAPPAMOUNT,COUNT(paymentstatus)totalpaymentstatus,SUM(netpayble)totalnetpaybleAmt from PAYER_EFTDATA PE LEFT OUTER JOIN PATIENTINFODETAILS PD ON PE.REFNO=PD.REFNO   LEFT OUTER JOIN HOSPDETAILS HD ON PE.REFNO=HD.REFNO WHERE  PAYMENTSTATUS='paid' AND PD.TPACODE=? " + qry5 + "))a";*/

        //SHYJITH 25-04-2013 
        //strQuery1 = "select Convert(varchar,GETDATE()-1,103)DATE,isNULL(SUM(a.refno),0)refno,isNULL(SUM(a.approvereffno),0)approvereffno,isNULL(SUM(a.TOTALAPPAMOUNT),0)TOTALAPPAMOUNT,isNULL(SUM(a.claimtotalclaim),0)claimtotalclaim,isNULL(SUM(claimapprovreffno),0)claimapprovreffno,isNULL(SUM(a.TOTALclaimAPPAMOUNT),0)TOTALclaimAPPAMOUNT,isNULL(SUM(a.totalpaymentstatus),0)totalpaymentstatus,isNULL(SUM(a.totalnetpaybleAmt),0)totalnetpaybleAmt from (SELECT count(a.refno) refno, null approvereffno,null TOTALAPPAMOUNT ,null claimtotalclaim ,null claimapprovreffno,null TOTALclaimAPPAMOUNT,null totalpaymentstatus,null totalnetpaybleAmt from  patientinfodetails a left outer join tpadetails b on (a.REFNO=b.REFNO) left outer join hospdetails c on(a.REFNO=c.REFNO) left outer join (SELECT refno, DATETIME1 fstsubtime FROM HISTORYTABLE WHERE historyid='1' and TPACODE =?)d on(a.REFNO=d.REFNO)  where  tpacode=? " + qry6 + "  union  (SELECT null refno, count(a.refno) approvereffno,sum(TOTALAPPAMOUNT) TOTALAPPAMOUNT,null claimtotalclaim ,null claimapprovreffno,null TOTALclaimAPPAMOUNT,null totalpaymentstatus,null totalnetpaybleAmt from patientinfodetails a left outer join tpadetails b on(a.REFNO=b.REFNO)left outer join  hospdetails c on(a.refno=c.REFNO) left outer join PPN_PATADDINFO x on(c.refno=x.refno) where  tpacode=? and PREAUTHSTATUS in('NEED MORE INFO','APPROVED','CANCEL','INFO SUBMITTED','ENHANCED','ENHANCE-DENIED','DENIED','RECONSIDER','VALIDATED','ENHANCE') " + qry7 + " And TOTALAPPAMOUNT>0 )union ( SELECT null refno,null approvereffno,null TOTALAPPAMOUNT,count(ch.REFNO) claimtotalclaim,null claimapprovreffno,null TOTALclaimAPPAMOUNT,null totalpaymentstatus,null totalnetpaybleAmt FROM CLAIMSHISTORYTABLE ch left outer join patientinfodetails a on(a.REFNO=ch.REFNO and HISTORYID='1') left outer join tpadetails e on (ch.REFNO=e.REFNO) left outer join hospdetails c on(ch.REFNO=c.REFNO) left outer join TPACLAIMSINFO b on(ch.REFNO=b.REFNO) WHERE tpacode=? and ch.HOSPCLAIMREQ='SUBMITTED' " + qry8 + ")  union (SELECT null refno,null approvereffno,null TOTALAPPAMOUNT,null claimtotalclaim,count(a.refno)claimapprovreffno,sum(CLAIMAPPAMOUNT) TOTALclaimAPPAMOUNT,null totalpaymentstatus,null totalnetpaybleAmt FROM patientinfodetails a,tpadetails e,hospdetails c, TPACLAIMSINFO b left outer join PPN_PATADDINFO x on(b.refno=x.refno) WHERE a.refno=b.refno and a.refno=c.refno  and a.refno=e.refno and claimstatus in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') and tpacode=? " + qry9 + ")  union (select null refno,null approvereffno,null TOTALAPPAMOUNT,null claimtotalclaim ,null claimapprovreffno,null TOTALclaimAPPAMOUNT,COUNT(paymentstatus)totalpaymentstatus,SUM(netpayble)totalnetpaybleAmt from PAYER_EFTDATA PE LEFT OUTER JOIN PATIENTINFODETAILS PD ON PE.REFNO=PD.REFNO   LEFT OUTER JOIN HOSPDETAILS HD ON PE.REFNO=HD.REFNO WHERE  PAYMENTSTATUS='paid' AND PD.TPACODE=? " + qry10 + "))a";
        /*11 05 2013 strQuery1 = "select Convert(varchar,GETDATE()-1,103)DATE,isNULL(SUM(a.refno),0)refno,isNULL(SUM(a.approvereffno),0)approvereffno,isNULL(SUM(a.TOTALAPPAMOUNT),0)TOTALAPPAMOUNT,isNULL(SUM(a.claimtotalclaim),0)claimtotalclaim,isNULL(SUM(claimapprovreffno),0)claimapprovreffno,isNULL(SUM(a.TOTALclaimAPPAMOUNT),0)TOTALclaimAPPAMOUNT,isNULL(SUM(a.totalpaymentstatus),0)totalpaymentstatus,isNULL(SUM(a.totalnetpaybleAmt),0)totalnetpaybleAmt from (SELECT count(a.refno) refno, null approvereffno,null TOTALAPPAMOUNT ,null claimtotalclaim ,null claimapprovreffno,null TOTALclaimAPPAMOUNT,null totalpaymentstatus,null totalnetpaybleAmt from  patientinfodetails a left outer join tpadetails b on (a.REFNO=b.REFNO) left outer join hospdetails c on(a.REFNO=c.REFNO) left outer join (SELECT refno, DATETIME1 fstsubtime FROM HISTORYTABLE WHERE historyid='1' and TPACODE =?)d on(a.REFNO=d.REFNO)  where  tpacode=? " + qry6 + "  union  (SELECT null refno, count(a.refno) approvereffno,sum(TOTALAPPAMOUNT) TOTALAPPAMOUNT,null claimtotalclaim ,null claimapprovreffno,null TOTALclaimAPPAMOUNT,null totalpaymentstatus,null totalnetpaybleAmt from patientinfodetails a left outer join tpadetails b on(a.REFNO=b.REFNO)left outer join  hospdetails c on(a.refno=c.REFNO) left outer join PPN_PATADDINFO x on(c.refno=x.refno) where  tpacode=?  " + qry7 + " And TOTALAPPAMOUNT>0 )union ( SELECT null refno,null approvereffno,null TOTALAPPAMOUNT,count(ch.REFNO) claimtotalclaim,null claimapprovreffno,null TOTALclaimAPPAMOUNT,null totalpaymentstatus,null totalnetpaybleAmt FROM CLAIMSHISTORYTABLE ch left outer join patientinfodetails a on(a.REFNO=ch.REFNO and HISTORYID='1') left outer join tpadetails e on (ch.REFNO=e.REFNO) left outer join hospdetails c on(ch.REFNO=c.REFNO) left outer join TPACLAIMSINFO b on(ch.REFNO=b.REFNO) WHERE tpacode=? and ch.HOSPCLAIMREQ='SUBMITTED' " + qry8 + ")  union (SELECT null refno,null approvereffno,null TOTALAPPAMOUNT,null claimtotalclaim,count(a.refno)claimapprovreffno,sum(CLAIMAPPAMOUNT) TOTALclaimAPPAMOUNT,null totalpaymentstatus,null totalnetpaybleAmt FROM patientinfodetails a,tpadetails e,hospdetails c, TPACLAIMSINFO b left outer join PPN_PATADDINFO x on(b.refno=x.refno) WHERE a.refno=b.refno and a.refno=c.refno  and a.refno=e.refno and claimstatus in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') and tpacode=? " + qry9 + ")  union (select null refno,null approvereffno,null TOTALAPPAMOUNT,null claimtotalclaim ,null claimapprovreffno,null TOTALclaimAPPAMOUNT,COUNT(paymentstatus)totalpaymentstatus,SUM(netpayble)totalnetpaybleAmt from PAYER_EFTDATA PE LEFT OUTER JOIN PATIENTINFODETAILS PD ON PE.REFNO=PD.REFNO   LEFT OUTER JOIN HOSPDETAILS HD ON PE.REFNO=HD.REFNO WHERE  PAYMENTSTATUS='paid' AND PD.TPACODE=? " + qry10 + "))a";*/

        /*
                strQuery = @"select 'Total Previous Till'+' '+Convert(varchar,GETDATE()-2,103)DATE
                            ,isNULL(SUM(a.refno),0)refno
                            ,isNULL(SUM(a.approvereffno),0)approvereffno
                            ,isnull(SUM(a.TOTALAPPAMOUNT),0)TOTALAPPAMOUNT
                            ,isNULL(SUM(a.claimtotalclaim),0)claimtotalclaim
                            ,isNULL(SUM(claimapprovreffno),0)claimapprovreffno
                            ,isNULL(SUM(a.TOTALclaimAPPAMOUNT),0)TOTALclaimAPPAMOUNT
                            ,isNULL(SUM(a.totalpaymentstatus),0)totalpaymentstatus
                            ,isNULL(SUM(a.totalnetpaybleAmt),0)totalnetpaybleAmt from 
                            (	
                                    SELECT count(a.refno) refno, null approvereffno,null TOTALAPPAMOUNT ,null claimtotalclaim ,null claimapprovreffno
                                    ,null TOTALclaimAPPAMOUNT,null totalpaymentstatus,null totalnetpaybleAmt from  patientinfodetails a 
                                    left outer join tpadetails b on (a.REFNO=b.REFNO) left outer join hospdetails c on(a.REFNO=c.REFNO) 
                                    left outer join 
                                    (
                                        SELECT refno, DATETIME1 fstsubtime FROM HISTORYTABLE WHERE historyid='1' and TPACODE =?
                                    )d on(a.REFNO=d.REFNO)  
                                    where  tpacode=?  
                                    AND convert(date,a.DATETIME1) < CONVERT(DATE,GETDATE()-1,103)
                                union  
                                (
                                    Select null refno, 
                                    (A.TotApprovedBeforeYesterday + B.TotApprovedBeforeYesterday) approvereffno
                                    ,isnull(A.TOTALAPPAMOUNT,0)+isnull(B.TOTALAPPAMOUNT,0) TOTALAPPAMOUNT
                                    ,null claimtotalclaim ,null claimapprovreffno
                                    ,null TOTALclaimAPPAMOUNT,null totalpaymentstatus,null totalnetpaybleAmt
                                    From
                                    --Approved Before Yesterday
                                    (Select Count(T.RefNo) TotApprovedBeforeYesterday ,sum( isnull(TOTALAPPAMOUNT,0)) TOTALAPPAMOUNT
                                    from TPADETAILS T
                                          , PATIENTINFODETAILS D
                                    Where T.REFNO = d.REFNO
                                          And d.TPACODE = ?
                                          And t.TOTALAPPAMOUNT > 0
                                          And (Convert(datetime, t.AUTHORIZEDTIME) < CONVERT(DAte, getdate()-1, 103))
                                          And PREAUTHSTATUS in ('APPROVED', 'ENHANCED', 'ENHANCE-DENIED', 'DENIED', 'NEED MORE INFO')) A
                            		      

                                    --Approved Before Yesterday
                                    ,(Select Count(T.RefNo) TotApprovedBeforeYesterday,sum(isnull(TOTALAPPAMOUNT,0)) TOTALAPPAMOUNT
                                    from TPADETAILS T
                                          , PATIENTINFODETAILS D
                                    Where T.REFNO = d.REFNO
                                          And d.TPACODE = ?
                                          And t.TOTALAPPAMOUNT > 0
                                          And (Convert(datetime, D.DATETIME1) < CONVERT(DAte, getdate()-1, 103))
                                          And PREAUTHSTATUS in ('VALIDATED', 'RECONSIDER', 'SUBMITTED', 'CANCEL', 'INFO SUBMITTED', 'ENHANCE'))B
                                )
                                union 
                                ( 
                                    SELECT null refno,null approvereffno,null TOTALAPPAMOUNT,count(ch.REFNO) claimtotalclaim,null claimapprovreffno,null TOTALclaimAPPAMOUNT
                                    ,null totalpaymentstatus,null totalnetpaybleAmt FROM CLAIMSHISTORYTABLE ch 
                                    left outer join patientinfodetails a on(a.REFNO=ch.REFNO and HISTORYID='1') left outer join tpadetails e on (ch.REFNO=e.REFNO) 
                                    left outer join hospdetails c on(ch.REFNO=c.REFNO) left outer join TPACLAIMSINFO b on(ch.REFNO=b.REFNO) 
                                    WHERE tpacode=? and ch.HOSPCLAIMREQ='SUBMITTED'  AND  cast(ch.CLAIMSUBTIME as datetime)< CONVERT(DATE,GETDATE()-1,103) 
                                )  
                                union 
                                (
                                    SELECT null refno,null approvereffno,null TOTALAPPAMOUNT,null claimtotalclaim,count(a.refno)claimapprovreffno,sum(CLAIMAPPAMOUNT) TOTALclaimAPPAMOUNT
                                    ,null totalpaymentstatus,null totalnetpaybleAmt FROM patientinfodetails a,tpadetails e,hospdetails c, TPACLAIMSINFO b 
                                    left outer join PPN_PATADDINFO x on(b.refno=x.refno) WHERE a.refno=b.refno and a.refno=c.refno  
                                    and a.refno=e.refno and claimstatus in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') 
                                    and tpacode=?  AND  cast(CLAIMPROTIME as datetime) < CONVERT(DATE,GETDATE()-1,103) )  
                                union 
                                (
                                    select null refno,null approvereffno,null TOTALAPPAMOUNT,null claimtotalclaim ,null claimapprovreffno,null TOTALclaimAPPAMOUNT
                                    ,COUNT(paymentstatus)totalpaymentstatus,SUM(netpayble)totalnetpaybleAmt from PAYER_EFTDATA PE 
                                    LEFT OUTER JOIN PATIENTINFODETAILS PD ON PE.REFNO=PD.REFNO   LEFT OUTER JOIN HOSPDETAILS HD ON PE.REFNO=HD.REFNO 
                                    WHERE  PAYMENTSTATUS='paid' AND PD.TPACODE=?  
                                    AND  cast((case when CONFIRMTIME IS NULL  then GETDATE()-2 else CONFIRMTIME end) as datetime) < CONVERT(DATE,GETDATE()-1,103) 
                                    )
                            )a";

                strQuery1 = @"select Convert(varchar,GETDATE()-1,103)DATE
                            ,isNULL(SUM(a.refno),0)refno,isNULL(SUM(a.approvereffno),0)approvereffno
                            ,isNULL(SUM(a.TOTALAPPAMOUNT),0)TOTALAPPAMOUNT,isNULL(SUM(a.claimtotalclaim),0)claimtotalclaim
                            ,isNULL(SUM(claimapprovreffno),0)claimapprovreffno,isNULL(SUM(a.TOTALclaimAPPAMOUNT),0)TOTALclaimAPPAMOUNT
                            ,isNULL(SUM(a.totalpaymentstatus),0)totalpaymentstatus,isNULL(SUM(a.totalnetpaybleAmt),0)totalnetpaybleAmt from 
                            (
                                SELECT count(a.refno) refno, null approvereffno,null TOTALAPPAMOUNT ,null claimtotalclaim ,null claimapprovreffno,null TOTALclaimAPPAMOUNT
                                ,null totalpaymentstatus,null totalnetpaybleAmt from  patientinfodetails a left outer join tpadetails b on (a.REFNO=b.REFNO) 
                                left outer join hospdetails c on(a.REFNO=c.REFNO) 

                                where  tpacode=?  
                                AND convert(datetime,a.DATETIME1) = CONVERT(DATE,GETDATE()-1,103) 
                                union  
                                (
                                        Select null refno
                                        , (C.TotApprovedYesterday + D.TotApprovedYesterday) approvereffno
                                        ,isnull(C.TOTALAPPAMOUNT,0)+isnull(C.TOTALAPPAMOUNT,0) TOTALAPPAMOUNT, 
                                            null claimtotalclaim ,null claimapprovreffno
                                                ,null TOTALclaimAPPAMOUNT,null totalpaymentstatus,null totalnetpaybleAmt
                            			
                            			
                                        From
                                        (Select Count(T.RefNo) TotApprovedYesterday,sum(isnull(TOTALAPPAMOUNT,0)) TOTALAPPAMOUNT
                                        from TPADETAILS T
                                              , PATIENTINFODETAILS D
                                        Where T.REFNO = d.REFNO
                                              And d.TPACODE = ?
                                              And t.TOTALAPPAMOUNT > 0
                                              And Convert(Varchar, Cast(t.AUTHORIZEDTIME as date), 103) = Convert(Varchar,(GETDATE() -1), 103)
                                              And PREAUTHSTATUS in ('APPROVED', 'ENHANCED', 'ENHANCE-DENIED', 'DENIED', 'NEED MORE INFO'))C

                                        ,(Select Count(T.RefNo) TotApprovedYesterday,sum(isnull(TOTALAPPAMOUNT,0)) TOTALAPPAMOUNT
                                        from TPADETAILS T
                                              , PATIENTINFODETAILS D
                                        Where T.REFNO = d.REFNO
                                              And d.TPACODE = ?
                                              And t.TOTALAPPAMOUNT > 0
                                              And Convert(Varchar, Cast(d.Datetime1 as date), 103) = Convert(Varchar,(GETDATE() -1), 103)
                                              And PREAUTHSTATUS in ('VALIDATED', 'RECONSIDER', 'SUBMITTED', 'CANCEL', 'INFO SUBMITTED', 'ENHANCE'))D    
                                )
                                union 
                                ( 
                                    SELECT null refno,null approvereffno,null TOTALAPPAMOUNT,count(ch.REFNO) claimtotalclaim,null claimapprovreffno
                                    ,null TOTALclaimAPPAMOUNT,null totalpaymentstatus,null totalnetpaybleAmt FROM CLAIMSHISTORYTABLE ch 
                                    left outer join patientinfodetails a on(a.REFNO=ch.REFNO and HISTORYID='1') left outer join tpadetails e on (ch.REFNO=e.REFNO) 
                                    left outer join hospdetails c on(ch.REFNO=c.REFNO) left outer join TPACLAIMSINFO b on(ch.REFNO=b.REFNO)
                                    WHERE tpacode=? and ch.HOSPCLAIMREQ='SUBMITTED'  AND convert(VARCHAR,cast(ch.CLAIMSUBTIME as datetime),103)=convert(VARCHAR,getdate()-1,103) 
                                )  
                                union 
                                (
                                    SELECT null refno,null approvereffno,null TOTALAPPAMOUNT,null claimtotalclaim,count(a.refno)claimapprovreffno,sum(CLAIMAPPAMOUNT) TOTALclaimAPPAMOUNT
                                    ,null totalpaymentstatus,null totalnetpaybleAmt FROM patientinfodetails a,tpadetails e,hospdetails c, TPACLAIMSINFO b 
                                    left outer join PPN_PATADDINFO x on(b.refno=x.refno) WHERE a.refno=b.refno and a.refno=c.refno  and a.refno=e.refno and 
                                    claimstatus in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') and tpacode=?  
                                    AND convert(VARCHAR,cast(CLAIMPROTIME as datetime),103)=convert(VARCHAR,getdate()-1,103) 
                                )  union 
                                (
                                    select null refno,null approvereffno,null TOTALAPPAMOUNT,null claimtotalclaim ,null claimapprovreffno,null TOTALclaimAPPAMOUNT
                                    ,COUNT(paymentstatus)totalpaymentstatus,SUM(netpayble)totalnetpaybleAmt from PAYER_EFTDATA PE 
                                    LEFT OUTER JOIN PATIENTINFODETAILS PD ON PE.REFNO=PD.REFNO   LEFT OUTER JOIN HOSPDETAILS HD ON PE.REFNO=HD.REFNO WHERE  PAYMENTSTATUS='paid' 
                                    AND PD.TPACODE=?  
                                    AND convert(VARCHAR,cast((case when CONFIRMTIME IS NULL  then GETDATE()-2 else CONFIRMTIME end) as datetime),103)=convert(VARCHAR,getdate()-1,103) 
                                    )
                            )a";
            }
            cmd = new OleDbCommand(strQuery, conn);
            cmd.Parameters.AddWithValue("ventitycode", entitycode);
            cmd.Parameters.AddWithValue("ventitycode1", entitycode);
            cmd.Parameters.AddWithValue("ventitycode2", entitycode);
            cmd.Parameters.AddWithValue("ventitycode3", entitycode);
            cmd.Parameters.AddWithValue("ventitycode4", entitycode);
            cmd.Parameters.AddWithValue("ventitycode5", entitycode);
            cmd.Parameters.AddWithValue("ventitycode6", entitycode);
            da = new OleDbDataAdapter(cmd);
            dt = new DataTable();

            da.Fill(dt);
            dt.TableName = "dt";

            cmd1 = new OleDbCommand(strQuery1, conn);
            cmd1.Parameters.AddWithValue("ventitycode", entitycode);
            cmd1.Parameters.AddWithValue("ventitycode1", entitycode);
            cmd1.Parameters.AddWithValue("ventitycode2", entitycode);
            cmd1.Parameters.AddWithValue("ventitycode3", entitycode);
            cmd1.Parameters.AddWithValue("ventitycode4", entitycode);
            cmd1.Parameters.AddWithValue("ventitycode5", entitycode);
            //cmd1.Parameters.AddWithValue("ventitycode6", entitycode);
            da = new OleDbDataAdapter(cmd1);
            dt1 = new DataTable();
            da.Fill(dt1);
            dt1.TableName = "dt1";

            dt.Merge(dt1);
            dt2 = new DataTable();
            dt2.Columns.Add("DATE");
            dt2.Columns.Add("refno");
            dt2.Columns.Add("approvereffno");
            dt2.Columns.Add("TOTALAPPAMOUNT");
            dt2.Columns.Add("claimtotalclaim");
            dt2.Columns.Add("claimapprovreffno");
            dt2.Columns.Add("TOTALclaimAPPAMOUNT");
            dt2.Columns.Add("totalpaymentstatus");
            dt2.Columns.Add("totalnetpaybleAmt");

            dt2.Rows.Add(dt2.NewRow());
            dt2.Rows[0]["DATE"] = "Cumilative Total";
            dt2.Rows[0]["refno"] = dt.Compute("Sum(refno)", "").ToString();
            dt2.Rows[0]["approvereffno"] = dt.Compute("Sum(approvereffno)", "").ToString();
            dt2.Rows[0]["TOTALAPPAMOUNT"] = dt.Compute("Sum(TOTALAPPAMOUNT)", "").ToString();
            dt2.Rows[0]["claimtotalclaim"] = dt.Compute("Sum(claimtotalclaim)", "").ToString();
            dt2.Rows[0]["claimapprovreffno"] = dt.Compute("Sum(claimapprovreffno)", "").ToString();
            dt2.Rows[0]["TOTALclaimAPPAMOUNT"] = dt.Compute("Sum(TOTALclaimAPPAMOUNT)", "").ToString();
            dt2.Rows[0]["totalpaymentstatus"] = dt.Compute("Sum(totalpaymentstatus)", "").ToString();
            dt2.Rows[0]["totalnetpaybleAmt"] = dt.Compute("Sum(totalnetpaybleAmt)", "").ToString();

            DataRow drnew = null;
            foreach (DataRow dr in dt2.Rows)
            {
                drnew = dt.NewRow();
                drnew["DATE"] = dr["DATE"].ToString();
                drnew["refno"] = dr["refno"].ToString();
                drnew["approvereffno"] = dr["approvereffno"].ToString();
                drnew["TOTALAPPAMOUNT"] = dr["TOTALAPPAMOUNT"].ToString();
                drnew["claimtotalclaim"] = dr["claimtotalclaim"].ToString();
                drnew["claimapprovreffno"] = dr["claimapprovreffno"].ToString();
                drnew["TOTALclaimAPPAMOUNT"] = dr["TOTALclaimAPPAMOUNT"].ToString();
                drnew["totalpaymentstatus"] = dr["totalpaymentstatus"].ToString();
                drnew["totalnetpaybleAmt"] = dr["totalnetpaybleAmt"].ToString();
                dt.Rows.Add(drnew);

            }

            string strSQL = @" SELECT SUM(CLAIMRECEIVETOTALAMTPREV) CLAIMRECEIVETOTALAMTPREV, SUM(CLAIMRECEIVETOTALAMTTODAY) CLAIMRECEIVETOTALAMTTODAY,  SUM(preauthcancelledprev) preauthcancelledprev ,SUM(preauthcancelledtoday) as preauthcancelledtoday, SUM(claimdeniedreffnoprev) claimdeniedreffnoprev , SUM(claimdeniedreffnotoday) claimdeniedreffnotoday,SUM(claimtpaprev) as claimtpaprev 
                             ,SUM(claimtpatoday) as claimtpatoday,SUM(preauthtpaprev) as preauthtpaprev,SUM(preauthtpatoday) as preauthtpatoday , SUM(preauthnmireffnoprev) preauthnmireffnoprev, SUM(preauthnmireffnotoday) preauthnmireffnotoday, SUM(claimnmireffnoprev) as claimnmireffnoprev , SUM(claimnmireffnotoday) as claimnmireffnotoday FROM
                            (
                                SELECT sum(TOTALAPPAMOUNT) CLAIMRECEIVETOTALAMTPREV,0 as CLAIMRECEIVETOTALAMTTODAY,0 preauthcancelledprev,0 as preauthcancelledtoday, 0 claimdeniedreffnoprev, 0 claimdeniedreffnotoday,0 as claimtpaprev,0 as claimtpatoday,0 as preauthtpaprev,0 as preauthtpatoday, 0 preauthnmireffnoprev, 0 preauthnmireffnotoday, 0 as claimnmireffnoprev, 0 as claimnmireffnotoday
                                FROM CLAIMSHISTORYTABLE ch 
                                left outer join patientinfodetails a on(a.REFNO=ch.REFNO and HISTORYID='1') 
                                left outer join tpadetails e on (ch.REFNO=e.REFNO) 
                                left outer join hospdetails c on(ch.REFNO=c.REFNO) 
                                left outer join TPACLAIMSINFO b on(ch.REFNO=b.REFNO) 
                                WHERE tpacode=? and ch.HOSPCLAIMREQ='SUBMITTED'  
                                AND  cast(ch.CLAIMSUBTIME as datetime)< CONVERT(DATE,GETDATE()-1,103) 
                                UNION ALL
                                SELECT 0 CLAIMRECEIVETOTALAMTPREV,sum(TOTALAPPAMOUNT) as CLAIMRECEIVETOTALAMTTODAY,0 preauthcancelledprev,0 as preauthcancelledtoday, 0 claimdeniedreffnoprev, 0 claimdeniedreffnotoday,0 as claimtpaprev,0 as claimtpatoday,0 as preauthtpaprev,0 as preauthtpatoday, 0 preauthnmireffnoprev, 0 preauthnmireffnotoday, 0 as claimnmireffnoprev, 0 as claimnmireffnotoday
                                FROM CLAIMSHISTORYTABLE ch 
                                left outer join patientinfodetails a on(a.REFNO=ch.REFNO and HISTORYID='1') 
                                left outer join tpadetails e on (ch.REFNO=e.REFNO) 
                                left outer join hospdetails c on(ch.REFNO=c.REFNO) 
                                left outer join TPACLAIMSINFO b on(ch.REFNO=b.REFNO) 
                                WHERE tpacode=? and ch.HOSPCLAIMREQ='SUBMITTED'  
                                AND convert(VARCHAR,cast(ch.CLAIMSUBTIME as datetime),103)=convert(VARCHAR,getdate()-1,103)
                                UNION ALL
                                --Cancelled(Previous)
                                SELECT 0 as CLAIMRECEIVETOTALAMTPREV,0 as CLAIMRECEIVETOTALAMTTODAY,count(a.refno) preauthcancelledprev,0 as preauthcancelledtoday, 0 claimdeniedreffnoprev, 0 claimdeniedreffnotoday,0 as claimtpaprev,0 as claimtpatoday,0 as preauthtpaprev,0 as preauthtpatoday, 0 preauthnmireffnoprev, 0 preauthnmireffnotoday, 0 as claimnmireffnoprev, 0 as claimnmireffnotoday
                                from patientinfodetails a 
                                left outer join tpadetails b on(a.REFNO=b.REFNO)
                                left outer join  hospdetails c on(a.refno=c.REFNO) 
                                where  tpacode=?
                                and PREAUTHSTATUS in('CANCELLED','CANCELLED-CLAIMS HEAD','CANCELLED-CMO')  AND cast(AUTHORIZEDTIME as datetime) < CONVERT(DATE,GETDATE()-1,103)
                                UNION ALL
                                --Cancelled(Today)
                                SELECT 0 as CLAIMRECEIVETOTALAMTPREV,0 as CLAIMRECEIVETOTALAMTTODAY,0 preauthcancelledprev,count(a.refno) as preauthcancelledtoday, 0 claimdeniedreffnoprev, 0 claimdeniedreffnotoday,0 as claimtpaprev,0 as claimtpatoday,0 as preauthtpaprev,0 as preauthtpatoday,0, count(a.refno) , 0 as claimnmireffnoprev, 0 as claimnmireffnotoday
                                from patientinfodetails a 
                                left outer join tpadetails b on(a.REFNO=b.REFNO)
                                left outer join  hospdetails c on(a.refno=c.REFNO) 
                                where  tpacode=?
                                and PREAUTHSTATUS in('CANCELLED','CANCELLED-CLAIMS HEAD','CANCELLED-CMO') AND  convert(VARCHAR,cast(AUTHORIZEDTIME as datetime),103)=convert(VARCHAR,getdate()-1,103)
                                UNION ALL
                                SELECT 0 as CLAIMRECEIVETOTALAMTPREV,0 as CLAIMRECEIVETOTALAMTTODAY,0 preauthcancelledprev,0 as preauthcancelledtoday,count(a.refno)claimdeniedreffnoprev, 0 claimdeniedreffnotoday, 0 as claimtpaprev,0 as claimtpatoday, 0 as preauthtpaprev,0 as preauthtpatoday,0 preauthnmireffnoprev, 0 preauthnmireffnotoday, 0 claimnmireffnoprev, 0 as claimnmireffnotoday
                                FROM patientinfodetails a,tpadetails e,hospdetails c, TPACLAIMSINFO b 
                                WHERE a.refno=b.refno and a.refno=c.refno  and a.refno=e.refno 
                                and (claimstatus in('DENIED','DENIED-CLAIMS HEAD','DENIED-CMO') AND  cast(CLAIMPROTIME as datetime) < CONVERT(DATE,GETDATE()-1,103)
                                   )
                                 and tpacode=?
                                UNION ALL
                                SELECT 0 as CLAIMRECEIVETOTALAMTPREV,0 as CLAIMRECEIVETOTALAMTTODAY,0 preauthcancelledprev,0 as preauthcancelledtoday,0 claimdeniedreffnoprev, count(a.refno) claimdeniedreffnotoday, 0 as claimtpaprev,0 as claimtpatoday, 0 as preauthtpaprev,0 as preauthtpatoday,0 preauthnmireffnoprev, 0 preauthnmireffnotoday, 0 claimnmireffnoprev, 0 as claimnmireffnotoday
                                FROM patientinfodetails a,tpadetails e,hospdetails c, TPACLAIMSINFO b 
                                WHERE a.refno=b.refno and a.refno=c.refno  and a.refno=e.refno 
                                and (claimstatus in('DENIED','DENIED-CLAIMS HEAD','DENIED-CMO') 
                                    AND  convert(VARCHAR,cast(CLAIMPROTIME as datetime),103)=convert(VARCHAR,getdate()-1,103)
                                   )
                                 and tpacode=?
                                UNION ALL
                                SELECT 0 as CLAIMRECEIVETOTALAMTPREV,0 as CLAIMRECEIVETOTALAMTTODAY,0 preauthcancelledprev,0 as preauthcancelledtoday,0 claimdeniedreffnoprev, 0 claimdeniedreffnotoday,count(a.refno) as claimtpaprev,0 as claimtpatoday, 0 as preauthtpaprev,0 as preauthtpatoday,0 preauthnmireffnoprev, 0 preauthnmireffnotoday, 0 claimnmireffnoprev, 0 as claimnmireffnotoday
                                FROM patientinfodetails a
                                 LEFT OUTER JOIN tpadetails e ON a.refno=e.refno
                                 LEFT OUTER JOIN HOSPDETAILS h ON a.refno=h.refno
                                 --LEFT OUTER JOIN CLAIMSHISTORYTABLE ch on (a.REFNO=ch.REFNO and HISTORYID='1' AND TPACODE = ?)
                                 --left outer join CGHS_CLAIM_VALID CPV on a.REFNO = CPV.REFNO  
                                WHERE  
                                 (
                                    (e.claimstatus in ('SUBMITTED','INFO SUBMITTED','RECONSIDER','PRE-VALIDATED','VALIDATED') AND  h.CLAIMSUBTIME < CONVERT(DATE,GETDATE()-1,103))
                                  --OR
                                  --  (e.claimstatus in('PRE-VALIDATED') AND  cast(VTIME as datetime) < CONVERT(DATE,GETDATE()-1,103)) 
                                 )
                                 and tpacode=?
                                 UNION ALL
                                SELECT 0 as CLAIMRECEIVETOTALAMTPREV,0 as CLAIMRECEIVETOTALAMTTODAY,0 preauthcancelledprev,0 as preauthcancelledtoday,0 claimdeniedreffnoprev, 0 claimdeniedreffnotoday,0 as claimtpaprev, count(a.refno) as claimtpatoday, 0 as preauthtpaprev,0 as preauthtpatoday,0,0, 0 claimnmireffnoprev, 0 as claimnmireffnotoday
                                FROM patientinfodetails a
                                 LEFT OUTER JOIN tpadetails e ON a.refno=e.refno
                                 LEFT OUTER JOIN HOSPDETAILS h ON a.refno=h.refno
                                 --LEFT OUTER JOIN CLAIMSHISTORYTABLE ch on (a.REFNO=ch.REFNO and HISTORYID='1' AND TPACODE = ?)
                                 --left outer join CGHS_CLAIM_VALID CPV on a.REFNO = CPV.REFNO  
                                WHERE  
                                 (
                                    (e.claimstatus in ('SUBMITTED','INFO SUBMITTED','RECONSIDER','PRE-VALIDATED','VALIDATED') AND  convert(VARCHAR,h.CLAIMSUBTIME ,103)=convert(VARCHAR,getdate()-1,103))
                                  --OR
                                  --  (e.claimstatus in('PRE-VALIDATED') AND  convert(VARCHAR,cast(VTIME as datetime) ,103)=convert(VARCHAR,getdate()-1,103)) 
                                 )
                                 and tpacode=?
                                 UNION ALL
                                 --InProcess WithOut Amount(Previous)
                                SELECT 0 as CLAIMRECEIVETOTALAMTPREV,0 as CLAIMRECEIVETOTALAMTTODAY,0 preauthcancelledprev,0 as preauthcancelledtoday,0 claimdeniedreffnoprev, 0 claimdeniedreffnotoday,0 as claimtpaprev,0 as claimtpatoday
                                ,count(T.refno) as preauthtpaprev,0 as preauthtpatoday, 0 preauthnmireffnoprev, 0 preauthnmireffnotoday, 0 as claimnmireffnoprev, 0 as claimnmireffnotoday
                                from TPADETAILS T
                                      , PATIENTINFODETAILS D
                                Where T.REFNO = d.REFNO
                                      And d.TPACODE = ?
                                      And t.TOTALAPPAMOUNT = 0
                                      And Convert(datetime, D.DATETIME1) < CONVERT(DAte, getdate()-1, 103)
                                      And t.PREAUTHSTATUS in ('SUBMITTED', 'INFO SUBMITTED', 'VALIDATED', 'RECONSIDER', 'CANCEL', 'EMERGENCY', 'EMERGENCY SUBMITTED')

                                UNION ALL
                                --InProcess With Amount(Today)
                                SELECT 0 as CLAIMRECEIVETOTALAMTPREV,0 as CLAIMRECEIVETOTALAMTTODAY,0 preauthcancelledprev,0 as preauthcancelledtoday,0 claimdeniedreffnoprev
                                , 0 claimdeniedreffnotoday,0 as claimtpaprev,0 as claimtpatoday,0 preauthtpaprev
                                , count(T.refno) preauthtpatoday, 0 preauthnmireffnoprev, 0 preauthnmireffnotoday, 0 as claimnmireffnoprev, 0 as claimnmireffnotoday
                                from TPADETAILS T
                                      , PATIENTINFODETAILS D
                                Where T.REFNO = d.REFNO
                                      And d.TPACODE = ?
                                      And t.TOTALAPPAMOUNT = 0
                                      And Convert(Varchar, Cast(d.Datetime1 as date), 103) = Convert(Varchar,(GETDATE() -1), 103)
                                      And t.PREAUTHSTATUS in ('SUBMITTED', 'INFO SUBMITTED', 'VALIDATED', 'RECONSIDER', 'CANCEL', 'EMERGENCY', 'EMERGENCY SUBMITTED')

                                UNION ALL
                                --Hosp. Rel. Queries(Previous)
                                SELECT 0 as CLAIMRECEIVETOTALAMTPREV,0 as CLAIMRECEIVETOTALAMTTODAY,0 preauthcancelledprev,0 as preauthcancelledtoday,0 claimdeniedreffnoprev, 0 claimdeniedreffnotoday,0 as claimtpaprev,0 as claimtpatoday,0 as preauthtpaprev,0 as preauthtpatoday, count(a.refno) preauthnmireffnoprev, 0 preauthnmireffnotoday, 0 as claimnmireffnoprev, 0 as claimnmireffnotoday
                                from patientinfodetails a 
                                left outer join tpadetails b on(a.REFNO=b.REFNO)
                                left outer join  hospdetails c on(a.refno=c.REFNO) 
                                where  tpacode=?
                                and PREAUTHSTATUS in('NEED MORE INFO','DENIED')  AND CONVERT(DATE,cast(AUTHORIZEDTIME as datetime),103) < CONVERT(DATE,GETDATE()-1,103)
                                And TOTALAPPAMOUNT=0
                                UNION ALL
                                --Hosp. Rel. Queries(Today)
                                SELECT 0 as CLAIMRECEIVETOTALAMTPREV,0 as CLAIMRECEIVETOTALAMTTODAY,0 preauthcancelledprev,0 as preauthcancelledtoday,0 claimdeniedreffnoprev, 0 claimdeniedreffnotoday,0 as claimtpaprev,0 as claimtpatoday,0 as preauthtpaprev,0 as preauthtpatoday,0
                                , count(a.refno) , 0 as claimnmireffnoprev, 0 as claimnmireffnotoday
                                from patientinfodetails a 
                                left outer join tpadetails b on(a.REFNO=b.REFNO)
                                left outer join  hospdetails c on(a.refno=c.REFNO) 
                                where  tpacode=?
                                and PREAUTHSTATUS in('NEED MORE INFO','DENIED')  
                                AND  convert(VARCHAR,cast(AUTHORIZEDTIME as datetime),103)=convert(VARCHAR,getdate()-1,103)
                                And TOTALAPPAMOUNT=0
                                UNION ALL
                                SELECT 0 as CLAIMRECEIVETOTALAMTPREV,0 as CLAIMRECEIVETOTALAMTTODAY,0 preauthcancelledprev,0 as preauthcancelledtoday,0 claimdeniedreffnoprev, 0 claimdeniedreffnotoday,0 as claimtpaprev,0 as claimtpatoday,0 as preauthtpaprev,0 as preauthtpatoday,0,0, count(a.refno)claimnmireffnoprev, 0 as claimnmireffnotoday
                                FROM patientinfodetails a,tpadetails e,hospdetails c, TPACLAIMSINFO b 
                                WHERE a.refno=b.refno and a.refno=c.refno  and a.refno=e.refno 
                                and (claimstatus in('NEED MORE INFO','NEED MORE INFO-CLAIMS HEAD','NEED MORE INFO-CMO') AND  cast(CLAIMPROTIME as datetime) < CONVERT(DATE,GETDATE()-1,103)
                                   )
                                 and tpacode=?
                                UNION ALL
                                SELECT 0 as CLAIMRECEIVETOTALAMTPREV,0 as CLAIMRECEIVETOTALAMTTODAY,0 preauthcancelledprev,0 as preauthcancelledtoday,0 claimdeniedreffnoprev, 0 claimdeniedreffnotoday,0 as claimtpaprev,0 as claimtpatoday,0 as preauthtpaprev,0 as preauthtpatoday,0,0, 0 , count(a.refno)
                                FROM patientinfodetails a,tpadetails e,hospdetails c, TPACLAIMSINFO b 
                                WHERE a.refno=b.refno and a.refno=c.refno  and a.refno=e.refno 
                                and (claimstatus in('NEED MORE INFO','NEED MORE INFO-CLAIMS HEAD','NEED MORE INFO-CMO') 
                                    AND  convert(VARCHAR,cast(CLAIMPROTIME as datetime),103)=convert(VARCHAR,getdate()-1,103)
                                   )
                                 and tpacode=?
                             ) TOT ";
            /********************************** END ADARSH ******************************************************************/
        /*
            cmd1 = new OleDbCommand(strSQL, conn);
            cmd1.CommandTimeout = 600;
            cmd1.Parameters.AddWithValue("ventitycode", entitycode);
            cmd1.Parameters.AddWithValue("ventitycode1", entitycode);
            cmd1.Parameters.AddWithValue("ventitycode2", entitycode);
            cmd1.Parameters.AddWithValue("ventitycode3", entitycode);
            cmd1.Parameters.AddWithValue("ventitycode4", entitycode);
            cmd1.Parameters.AddWithValue("ventitycode5", entitycode);
            cmd1.Parameters.AddWithValue("ventitycode6", entitycode);
            cmd1.Parameters.AddWithValue("ventitycode7", entitycode);
            cmd1.Parameters.AddWithValue("ventitycode8", entitycode);
            cmd1.Parameters.AddWithValue("ventitycode9", entitycode);
            cmd1.Parameters.AddWithValue("ventitycode10", entitycode);
            cmd1.Parameters.AddWithValue("ventitycode11", entitycode);
            cmd1.Parameters.AddWithValue("ventitycode12", entitycode);
            cmd1.Parameters.AddWithValue("ventitycode13", entitycode);
            //cmd1.Parameters.AddWithValue("ventitycode14", entitycode);
            //cmd1.Parameters.AddWithValue("ventitycode15", entitycode);
            //cmd1.Parameters.AddWithValue("ventitycode16", entitycode);

            da = new OleDbDataAdapter(cmd1);
            DataTable dtA = new DataTable();
            da.Fill(dtA);
            dtA.TableName = "dtA";
        */
        #endregion

        OleDbCommand cmd1 = null;
        OleDbCommand cmd2 = null;
        OleDbCommand cmd3 = null;
        OleDbDataAdapter da = null;
        OleDbDataAdapter da2 = null;
        OleDbDataAdapter da3 = null;
        DataSet ds = null;
        try
        {


            DataTable dtP = new DataTable();
            DataTable dtC = new DataTable();


            string strSQL = @"SELECT FROMDATE,ISNULL((SELECT TOP 1 MTD.MASTER_DATA FROM MASTERTYPEDATA MTD WHERE MTD.ENTITYCODE = PH.ENTITYCODE AND MTD.MASTER_TYPE_CODE = 'POLYN' ORDER BY MTD.UPDATE_TIME DESC),'') AS PREFIX FROM PAYER_HEALTHSCHEME PH WHERE PH.SCHEMEID = (select distinct SHEMECODE from AUTO_MIS_EMAIL_AFFILIATION where autoemail='1' AND payercode = ?) AND getdate() between FROMDATE AND TODATE";
            cmd1 = new OleDbCommand(strSQL, conn);
            cmd1.Parameters.AddWithValue("ventitycode", entitycode);
            cmd1.CommandTimeout = 10000;
            da = new OleDbDataAdapter(cmd1);
            DataTable dtS = new DataTable();
            da.Fill(dtS);
            dtS.TableName = "dtS";

            //cmd2 = new OleDbCommand("Usp_ConsolidateMIS_Preauth", conn);
            //cmd3 = new OleDbCommand("Usp_ConsolidateMIS_Claims", conn);
            cmd2 = new OleDbCommand("Usp_ConsolidateMIS_Preauth", connEXPMIS);
            cmd3 = new OleDbCommand("Usp_ConsolidateMIS_Claims", connEXPMIS);

            cmd2.CommandType = CommandType.StoredProcedure;
            cmd3.CommandType = CommandType.StoredProcedure;
            cmd2.Parameters.AddWithValue("@entitycode", entitycode);
            cmd3.Parameters.AddWithValue("@entitycode", entitycode);
            //conn.Open();

            cmd2.CommandTimeout = 10000;
            cmd3.CommandTimeout = 10000;

            connEXPMIS.Open();
            da2 = new OleDbDataAdapter(cmd2);
            da2.Fill(dtP);

            da3 = new OleDbDataAdapter(cmd3);
            da3.Fill(dtC);




            ds = new DataSet();
            ds.Tables.Add(dtP);
            ds.Tables.Add(dtC);
            ds.Tables.Add(dtS);
            if (FilePath.Length > 3)
            {
                //CreateExcel(ds, "Consolidated MIS", entitycode, FilePath, SchemeCode);
                CreateExcel(ds, "CLAIMS MIS", entitycode, FilePath, SchemeCode);
                CreateExcel(ds, "PREAUTH MIS", entitycode, FilePath, SchemeCode);
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd1 != null) cmd1.Dispose();
            if (cmd2 != null) cmd2.Dispose();
            if (cmd3 != null) cmd3.Dispose();
            if (da != null) da.Dispose();
            if (ds != null) ds.Dispose();
            if (connEXPMIS.State != ConnectionState.Closed)
            {
                connEXPMIS.Close();
            }
        }
        // return dt;
    }

    [WebMethod]
    public DataSet GovtHospStatisticDetailsFillMIS(string entitycode, string SchemeCode, string FilePath, string strQuery)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        string sql = "";
        DataSet ds = new DataSet();
        string qry1 = "";
        string qry2 = "";
        string qry3 = "";
        string qry4 = "";
        string ConditionQuery = "";
        try
        {
            if (FilePath.Length > 3 && strQuery == "")
            {
                qry1 = "AND convert(VARCHAR,cast(DATETIME1 as datetime),103)=convert(VARCHAR,getdate()-1,103)";
                //qry1 = " AND convert(VARCHAR,cast(PD.datetime1 as datetime),103)=convert(VARCHAR,getdate()-1,103) ";
                qry2 = " AND convert(VARCHAR,cast(TD.AUTHORIZEDTIME as datetime),103)=convert(VARCHAR,getdate()-1,103) ";
                qry3 = "and  convert(VARCHAR,cast(ch.CLAIMSUBTIME as datetime),103)=convert(VARCHAR,getdate()-1,103)";
                //qry3 = " AND convert(VARCHAR,cast(HD.CLAIMSUBTIME as datetime),103)=convert(VARCHAR,getdate()-1,103) ";
                qry4 = " AND convert(VARCHAR,cast(TD.CLAIMPROTIME as datetime),103)=convert(VARCHAR,getdate()-1,103) ";

                //  sql = "SELECT HOSPNAME ,abc.HOSPCODE,isnull(TP.totalpreauth,0)totalpreauth,ABC.LOC,isnull(ta.totalpreauthAPP,0)totalpreauthAPP,isnull(tc.totalsubmmitclaim,0)totalsubmmitclaim,isnull(tca.totalCLAIMAPP,0)totalCLAIMAPP FROM(select HOSPNAME,LOC,mh.HOSPCODE from MASTERHOSPITAL mh inner join AFFILIATION af  on mh.HOSPCODE=af.HOSPCODE where TPACODE=?)abc left outer join (SELECT COUNT(refno)totalpreauth,MAX(DATETIME1) fstsubtime,HOSPCODE FROM HISTORYTABLE WHERE historyid='1' and TPACODE =? " + qry1 + " GROUP BY HOSPCODE)TP ON ABC.HOSPCODE=TP.HOSPCODE left outer join  (SELECT COUNT(TD.PREAUTHSTATUS) totalpreauthAPP,TD.HOSPCODE FROM TPADETAILS TD LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO WHERE TD.PREAUTHSTATUS in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') AND PD.TPACODE=? " + qry2 + "  GROUP BY TD.HOSPCODE)TA on (ABC.HOSPCODE=TA.HOSPCODE) left outer join (select count(ch.refno)totalsubmmitclaim,td.HOSPCODE from(select refno from CLAIMSHISTORYTABLE ch where ch.HOSPCLAIMREQ='SUBMITTED' and HISTORYID='1' " + qry3 + ")ch left outer join tpadetails td on (ch.REFNO=td.REFNO) left outer join patientinfodetails a on(ch.REFNO=a.REFNO) WHERE a.TPACODE=? GROUP BY TD.HOSPCODE)TC on(abc.HOSPCODE=tc.HOSPCODE) left outer join (SELECT COUNT(TD.CLAIMSTATUS) totalCLAIMAPP ,TD.HOSPCODE FROM TPADETAILS TD LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO WHERE claimstatus in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') AND PD.TPACODE=? " + qry4 + " GROUP BY TD.HOSPCODE)TCA ON (ABC.HOSPCODE=TCA.HOSPCODE) order by upper(HOSPNAME) asc";

                sql = "SELECT HOSPNAME ,abc.HOSPCODE,isnull(TP.totalpreauth,0)totalpreauth,ABC.LOC,isnull(ta.totalpreauthAPP,0)totalpreauthAPP,isnull (tc.totalsubmmitclaim,0)totalsubmmitclaim,isnull(tca.totalCLAIMAPP,0)totalCLAIMAPP FROM (select HOSPNAME,LOC,mh.HOSPCODE from MASTERHOSPITAL mh inner join AFFILIATION af  on mh.HOSPCODE=af.HOSPCODE where TPACODE=? and mh.OWNERTYPE='Government')abc left outer join (SELECT COUNT(refno)totalpreauth,MAX(DATETIME1) fstsubtime,HOSPCODE FROM HISTORYTABLE WHERE historyid='1' and TPACODE=? " + qry1 + " GROUP BY HOSPCODE)TP ON ABC.HOSPCODE=TP.HOSPCODE left outer join (SELECT COUNT(TD.PREAUTHSTATUS) totalpreauthAPP,TD.HOSPCODE FROM TPADETAILS TD LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO WHERE TD.PREAUTHSTATUS in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') AND PD.TPACODE=? " + qry2 + "   GROUP BY TD.HOSPCODE)TA on (ABC.HOSPCODE=TA.HOSPCODE) left outer join (select count(ch.refno)totalsubmmitclaim,td.HOSPCODE from (select refno from CLAIMSHISTORYTABLE ch where ch.HOSPCLAIMREQ='SUBMITTED' and HISTORYID='1' " + qry3 + ")ch left outer join tpadetails td on (ch.REFNO=td.REFNO) left outer join patientinfodetails a on(ch.REFNO=a.REFNO) WHERE a.TPACODE=? GROUP BY TD.HOSPCODE)TC on(abc.HOSPCODE=tc.HOSPCODE) left outer join (SELECT COUNT(TD.CLAIMSTATUS) totalCLAIMAPP ,TD.HOSPCODE FROM TPADETAILS TD LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO WHERE claimstatus in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') AND PD.TPACODE=? " + qry4 + " GROUP BY TD.HOSPCODE)TCA ON (ABC.HOSPCODE=TCA.HOSPCODE)  order by upper(HOSPNAME) asc ";
                cmd = new OleDbCommand(sql, conn);
            }
            else
            {
                cmd = new OleDbCommand(strQuery, conn);
            }
            cmd.Parameters.AddWithValue("ventitycode", entitycode);
            cmd.Parameters.AddWithValue("ventitycode", entitycode);
            cmd.Parameters.AddWithValue("ventitycode", entitycode);
            cmd.Parameters.AddWithValue("ventitycode", entitycode);
            cmd.Parameters.AddWithValue("ventitycode", entitycode);
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(ds);
            if (FilePath.Length > 3)
            {
                GovtCreateExcel(ds, "Govt Hospital & Location MIS", entitycode, FilePath, SchemeCode);
            }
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
        return ds;
    }

    [WebMethod]
    public DataSet GovtZoneMIS(string entitycode, string SchemeCode, string FilePath, string strQuery)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        string sql = "";
        DataSet ds = new DataSet();
        string qry1 = "";
        string qry2 = "";
        string qry3 = "";
        string qry4 = "";
        string ConditionQuery = "";
        try
        {
            if (FilePath.Length > 3 && strQuery == "")
            {
                qry1 = " AND  convert(VARCHAR,cast(datetime1 as datetime),103)=convert(VARCHAR,getdate()-1,103)";
                qry2 = " AND  convert(VARCHAR,cast(AUTHORIZEDTIME as datetime),103)=convert(VARCHAR,getdate()-1,103)";
                qry3 = " AND convert(VARCHAR,cast(ch.CLAIMSUBTIME as datetime),103)=convert(VARCHAR,getdate()-1,103)";
                qry4 = " AND convert(VARCHAR,cast(CLAIMPROTIME as datetime),103)=convert(VARCHAR,getdate()-1,103)";

                //sql = "SELECT coalesce(TP.TPAZONE,TA.TPAZONE,TC.TPAZONE, TCA.TPAZONE,TCAM.TPAZONE) as TPAZONE1 ,ISNULL(sum(TP.totalpreauth),0)totalpreauth,ISNULL(sum(TA.totalpreauthAPP),0)totalpreauthAPP, ISNULL(sum(TC.totalCLAIM),0)totalCLAIM,ISNULL(sum(TCA.totalCLAIMAPP),0)totalCLAIMAPP, ISNULL(sum(TCAM.totalCLAIMAPPAMT),0)totalCLAIMAPPAMT              FROM(SELECT COUNT(TD.REFNO) totalpreauth,TPAZONE FROM  TPADETAILS TD LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO WHERE TPACODE=? " + qry1 + " group by TPAZONE )TP  full OUTER JOIN (SELECT  COUNT(td.PREAUTHSTATUS) totalpreauthAPP,TPAZONE  FROM  TPADETAILS TD LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO where PREAUTHSTATUS in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') AND TPACODE=? " + qry2 + " group by TPAZONE ) TA  ON TP.TPAZONE=TA.TPAZONE full OUTER JOIN (SELECT  COUNT(TD.REFNO) totalCLAIM,TPAZONE FROM  TPADETAILS TD LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO LEFT OUTER JOIN HOSPDETAILS HD on TD.REFNO=HD.REFNO  where CLAIMSTATUS<>'UNSUBMITTED'  AND TPACODE=? " + qry3 + "  group by TPAZONE)TC     ON TP.TPAZONE=TC.TPAZONE full OUTER JOIN (SELECT  COUNT(TD.CLAIMSTATUS) totalCLAIMAPP,TPAZONE FROM  TPADETAILS TD LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO LEFT OUTER JOIN HOSPDETAILS HD on TD.REFNO=HD.REFNO where  claimstatus in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') AND TPACODE=? " + qry4 + " group by TPAZONE)TCA ON TP.TPAZONE=TCA.TPAZONE full OUTER JOIN (SELECT  SUM(TD.CLAIMAPPAMOUNT) totalCLAIMAPPAMT,TPAZONE FROM  TPADETAILS TD LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO LEFT OUTER JOIN HOSPDETAILS HD on TD.REFNO=HD.REFNO where  claimstatus in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') AND TPACODE=? " + qry4 + "   group by TPAZONE) TCAM ON TP.TPAZONE=TCAM.TPAZONE Group by coalesce(TP.TPAZONE,TA.TPAZONE, TC.TPAZONE, TCA.TPAZONE,TCAM.TPAZONE)ORDER BY 1 ";
                // sql = "SELECT coalesce(TP.TPAZONE,TA.TPAZONE,TC.TPAZONE, TCA.TPAZONE,TCAM.TPAZONE) as TPAZONE1 ,ISNULL(sum(TP.totalpreauth),0)totalpreauth,ISNULL(sum(TA.totalpreauthAPP),0)totalpreauthAPP,ISNULL(sum(TC.totalsubmmitclaim),0)totalsubmmitclaim,ISNULL(sum(TCA.totalCLAIMAPP),0)totalCLAIMAPP, ISNULL(sum(TCAM.totalCLAIMAPPAMT),0)totalCLAIMAPPAMT FROM(SELECT COUNT(refno)totalpreauth,hs.TPAZONE FROM HISTORYTABLE hs WHERE historyid='1' and TPACODE =? " + qry1 + " group by TPAZONE )TP  full outer join (SELECT  COUNT(td.PREAUTHSTATUS) totalpreauthAPP,TPAZONE  FROM  TPADETAILS TD LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO where PREAUTHSTATUS in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') AND TPACODE=? " + qry2 + " group by TPAZONE ) TA on(tp.TPAZONE=ta.TPAZONE) full outer join (select count(ch.refno)totalsubmmitclaim,a.TPAZONE from(select refno from CLAIMSHISTORYTABLE ch where ch.HOSPCLAIMREQ='SUBMITTED' and HISTORYID='1' " + qry3 + ")ch left outer join patientinfodetails a on(ch.REFNO=a.REFNO) WHERE a.TPACODE=? GROUP BY a.TPAZONE)TC ON TP.TPAZONE=TC.TPAZONE full OUTER JOIN (SELECT  COUNT(TD.CLAIMSTATUS) totalCLAIMAPP,TPAZONE FROM  TPADETAILS TD LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO LEFT OUTER JOIN HOSPDETAILS HD on TD.REFNO=HD.REFNO where  claimstatus in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') AND TPACODE=? " + qry4 + " group by TPAZONE)TCA ON TP.TPAZONE=TCA.TPAZONE full OUTER JOIN (SELECT  SUM(TD.CLAIMAPPAMOUNT) totalCLAIMAPPAMT,TPAZONE FROM  TPADETAILS TD LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO LEFT OUTER JOIN HOSPDETAILS HD on TD.REFNO=HD.REFNO where  claimstatus in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') AND TPACODE=? " + qry4 + "  group by TPAZONE) TCAM ON TP.TPAZONE=TCAM.TPAZONE Group by coalesce(TP.TPAZONE,TA.TPAZONE, TC.TPAZONE, TCA.TPAZONE,TCAM.TPAZONE)ORDER BY 1";

                sql = "SELECT coalesce(TP.TPAZONE,TA.TPAZONE,TC.TPAZONE, TCA.TPAZONE,TCAM.TPAZONE) as TPAZONE1 ,ISNULL(sum(TP.totalpreauth),0)totalpreauth,ISNULL(sum(TA.totalpreauthAPP),0)totalpreauthAPP,ISNULL(sum(TC.totalsubmmitclaim),0)totalsubmmitclaim,ISNULL(sum(TCA.totalCLAIMAPP),0)totalCLAIMAPP, ISNULL(sum(TCAM.totalCLAIMAPPAMT),0)totalCLAIMAPPAMT FROM (SELECT COUNT(hs.REFNO)totalpreauth,hs.TPAZONE,mh.HOSPNAME FROM HISTORYTABLE hs left outer join TPADETAILS td  on hs.REFNO=td.REFNO  LEFT OUTER JOIN MASTERHOSPITAL mh on td.HOSPCODE=mh.HOSPCODE  WHERE historyid='1' and TPACODE =? " + qry1 + " AND MH.OWNERTYPE='Government'  group by TPAZONE,mh.HOSPNAME )TP  full outer join  (SELECT  COUNT(td.PREAUTHSTATUS) totalpreauthAPP,TPAZONE  FROM  TPADETAILS TD LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO  LEFT OUTER JOIN MASTERHOSPITAL mh on td.HOSPCODE=mh.HOSPCODE  where PREAUTHSTATUS in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') AND TPACODE=? " + qry2 + "  AND MH.OWNERTYPE='Government'  group by TPAZONE,HOSPNAME ) TA on(tp.TPAZONE=ta.TPAZONE) full outer join (select count(ch.refno)totalsubmmitclaim,a.TPAZONE from ( select refno from CLAIMSHISTORYTABLE ch where ch.HOSPCLAIMREQ='SUBMITTED' and HISTORYID='1' " + qry3 + ")ch left outer join       patientinfodetails a on(ch.REFNO=a.REFNO) left outer join TPADETAILS TD on ch.REFNO=td.REFNO left outer join ( select HOSPNAME,af.HOSPCODE from MASTERHOSPITAL mh inner join AFFILIATION af  on mh.HOSPCODE=af.HOSPCODE   where TPACODE=?) mh on td.HOSPCODE=mh.HOSPCODE  WHERE a.TPACODE=? GROUP BY a.TPAZONE)TC ON TP.TPAZONE=TC.TPAZONE full OUTER JOIN (SELECT  COUNT(TD.CLAIMSTATUS) totalCLAIMAPP,TPAZONE FROM  TPADETAILS TD LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO LEFT OUTER JOIN HOSPDETAILS HD on TD.REFNO=HD.REFNO LEFT OUTER JOIN MASTERHOSPITAL mh on td.HOSPCODE=mh.HOSPCODE where  claimstatus in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') AND TPACODE= ? " + qry4 + "  AND MH.OWNERTYPE='Government'group by TPAZONE)TCA ON TP.TPAZONE=TCA.TPAZONE full OUTER JOIN (SELECT  SUM(TD.CLAIMAPPAMOUNT) totalCLAIMAPPAMT,TPAZONE FROM  TPADETAILS TD LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO LEFT OUTER JOIN HOSPDETAILS HD on TD.REFNO=HD.REFNO  LEFT OUTER JOIN MASTERHOSPITAL mh on td.HOSPCODE=mh.HOSPCODE where  claimstatus in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') AND TPACODE=?  " + qry4 + " AND MH.OWNERTYPE='Government'    group by TPAZONE) TCAM ON TP.TPAZONE=TCAM.TPAZONE Group by coalesce(TP.TPAZONE,TA.TPAZONE, TC.TPAZONE, TCA.TPAZONE,TCAM.TPAZONE)ORDER BY 1";
                cmd = new OleDbCommand(sql, conn);
            }
            else if (strQuery != "")
            {
                cmd = new OleDbCommand(strQuery, conn);
            }
            cmd.Parameters.AddWithValue("ventitycode", entitycode);
            cmd.Parameters.AddWithValue("ventitycode", entitycode);
            cmd.Parameters.AddWithValue("ventitycode", entitycode);
            cmd.Parameters.AddWithValue("ventitycode", entitycode);
            cmd.Parameters.AddWithValue("ventitycode", entitycode);
            cmd.Parameters.AddWithValue("ventitycode", entitycode);
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(ds);
            if (FilePath.Length > 3)
            {
                GovtCreateExcel(ds, "Govt Zone MIS", entitycode, FilePath, SchemeCode);
            }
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
        return ds;
    }

    // [WebMethod]
    //public DataSet GovtPackageMIS(string entitycode, string SchemeCode, string FilePath, string strQuery)
    //{
    //    OleDbCommand cmd = null;
    //    OleDbDataAdapter adpt = null;
    //    string sql = "";
    //    DataSet ds = new DataSet();
    //    string qry1 = "";
    //    string qry2 = "";
    //    string qry3 = "";
    //    string qry4 = "";
    //    try
    //    {
    //        if (FilePath.Length > 3 && strQuery == "")
    //        {
    //            qry1 = " AND  convert(VARCHAR,cast(DATETIME1 as datetime),103)=convert(VARCHAR,getdate()-1,103)";
    //            qry2 = " AND convert(VARCHAR,cast(TD.AUTHORIZEDTIME as datetime),103)=convert(VARCHAR,getdate()-1,103)";
    //            qry3 = " AND  convert(VARCHAR,cast(ch.CLAIMSUBTIME as datetime),103)=convert(VARCHAR,getdate()-1,103)";
    //            qry4 = " AND convert(VARCHAR,cast(TD.CLAIMPROTIME as datetime),103)=convert(VARCHAR,getdate()-1,103)";


    //            //sql = "SELECT mt.PROCEDURE_DESCRIPTION,ISNULL(st.totalpreauth,0)totalpreauth,ISNULL(st.totalpreauthAPP,0)totalpreauthAPP,ISNULL(st.totalsubmmitclaim,0)totalsubmmitclaim,ISNULL(st.totalCLAIMAPP,0)totalCLAIMAPP  FROM (SELECT PACKAGEDESCRIPTION.PROCEDURECODE, PACKAGEDESCRIPTION.PROCEDURE_DESCRIPTION FROM dbo.PACKAGEDESCRIPTION WHERE PACKAGEDESCRIPTION.PAYERCODE = ?)MT left outer join(SELECT TP.PACKAGE_PRO,ISNULL(TP.totalpreauth,0)totalpreauth,ISNULL(TA.totalpreauthAPP,0)totalpreauthAPP,ISNULL(TC.totalsubmmitclaim,0)totalsubmmitclaim,ISNULL(TCA.totalCLAIMAPP,0)totalCLAIMAPP FROM (select COUNT(refno)totalpreauth,package_pro from HISTORYTABLE where historyid='1' and TPACODE =? " + qry1 + " group by package_pro)TP LEFT OUTER JOIN (SELECT  PACKAGE_PRO, COUNT(td.PREAUTHSTATUS) totalpreauthAPP  FROM  TPADETAILS TD  LEFT OUTER JOIN HOSPDETAILS HD  ON TD.REFNO=HD.REFNO LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO WHERE PD.TPACODE=? " + qry2 + " and PREAUTHSTATUS in ('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') group by PACKAGE_PRO)TA ON TP.PACKAGE_PRO=TA.PACKAGE_PRO LEFT OUTER JOIN (select count(ch.refno)totalsubmmitclaim,h.PACKAGE_PRO from(select refno from CLAIMSHISTORYTABLE ch where ch.HOSPCLAIMREQ='SUBMITTED' and HISTORYID='1' " + qry3 + ")ch left outer join patientinfodetails a on(ch.REFNO=a.REFNO) left outer join HOSPDETAILS h on(ch.refno=h.refno)  WHERE a.TPACODE=? GROUP BY h.PACKAGE_PRO)TC ON TP.PACKAGE_PRO=TC.PACKAGE_PRO LEFT OUTER JOIN(SELECT  PACKAGE_PRO, COUNT(TD.CLAIMSTATUS) totalCLAIMAPP  FROM TPADETAILS TD LEFT OUTER JOIN   HOSPDETAILS HD  ON TD.REFNO=HD.REFNO LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO WHERE claimstatus in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') AND PD.TPACODE=?  " + qry4 + " group by PACKAGE_PRO)TCA ON TP.PACKAGE_PRO=TCA.PACKAGE_PRO )st on mt.PROCEDURE_DESCRIPTION=st.PACKAGE_PRO ORDER BY MT.PROCEDURECODE ASC";

    //            sql = "SELECT mt.PROCEDURE_DESCRIPTION,ISNULL(st.totalpreauth,0)totalpreauth,ISNULL(st.totalpreauthAPP,0)totalpreauthAPP,ISNULL(st.totalsubmmitclaim,0)totalsubmmitclaim,ISNULL(st.totalCLAIMAPP,0)totalCLAIMAPP  FROM (SELECT PACKAGEDESCRIPTION.PROCEDURECODE, PACKAGEDESCRIPTION.PROCEDURE_DESCRIPTION FROM dbo.PACKAGEDESCRIPTION WHERE PACKAGEDESCRIPTION.PAYERCODE = ?)MT left outer join(SELECT TP.PACKAGE_PRO,ISNULL(TP.totalpreauth,0)totalpreauth,ISNULL(TA.totalpreauthAPP,0)totalpreauthAPP,ISNULL(TC.totalsubmmitclaim,0)totalsubmmitclaim,ISNULL(TCA.totalCLAIMAPP,0)totalCLAIMAPP FROM (select COUNT(hs.REFNO)totalpreauth,package_pro from HISTORYTABLE hs left outer join TPADETAILS TD on hs.REFNO=td.REFNO left outer join ( select HOSPNAME,af.HOSPCODE,mh.OWNERTYPE from MASTERHOSPITAL mh inner join AFFILIATION af  on mh.HOSPCODE=af.HOSPCODE   where TPACODE=?) hm on td.HOSPCODE=hm.HOSPCODE  where historyid='1' and TPACODE =? " + qry1 + "  AND hm.OWNERTYPE='Government'  group by package_pro)TP LEFT OUTER JOIN  (SELECT  PACKAGE_PRO, COUNT(td.PREAUTHSTATUS) totalpreauthAPP  FROM  TPADETAILS TD  LEFT OUTER JOIN HOSPDETAILS HD  ON TD.REFNO=HD.REFNO LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO   LEFT OUTER JOIN MASTERHOSPITAL mh on td.HOSPCODE=mh.HOSPCODE WHERE PD.TPACODE=? " + qry2 + "  and PREAUTHSTATUS in ('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO')  AND MH.OWNERTYPE='Government'  group by PACKAGE_PRO )TA ON TP.PACKAGE_PRO=TA.PACKAGE_PRO LEFT OUTER JOIN  (select count(ch.refno)totalsubmmitclaim,h.PACKAGE_PRO from  (select refno from CLAIMSHISTORYTABLE ch where ch.HOSPCLAIMREQ='SUBMITTED' and HISTORYID='1' " + qry3 + ")ch left outer join patientinfodetails a on(ch.REFNO=a.REFNO) left outer join HOSPDETAILS h on(ch.refno=h.refno)left outer join TPADETAILS TD ON CH.REFNO=TD.REFNO  LEFT OUTER JOIN MASTERHOSPITAL mh on td.HOSPCODE=mh.HOSPCODE WHERE a.TPACODE=? AND MH.OWNERTYPE='Government'  GROUP BY h.PACKAGE_PRO)TC ON TP.PACKAGE_PRO=TC.PACKAGE_PRO LEFT OUTER JOIN (SELECT  PACKAGE_PRO, COUNT(TD.CLAIMSTATUS) totalCLAIMAPP  FROM TPADETAILS TD LEFT OUTER JOIN   HOSPDETAILS HD  ON TD.REFNO=HD.REFNO LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO LEFT OUTER JOIN MASTERHOSPITAL mh on td.HOSPCODE=mh.HOSPCODE  WHERE claimstatus in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') AND MH.OWNERTYPE='Government' AND PD.TPACODE=?  " + qry4 + "   group by PACKAGE_PRO)TCA ON TP.PACKAGE_PRO=TCA.PACKAGE_PRO )st on mt.PROCEDURE_DESCRIPTION=st.PACKAGE_PRO ORDER BY MT.PROCEDURECODE ASC";
    //            cmd = new OleDbCommand(sql, conn);
    //        }
    //        else if (strQuery != "")
    //        {
    //            cmd = new OleDbCommand(strQuery, conn);
    //        }
    //       cmd.Parameters.AddWithValue("ventitycode", entitycode);
    //        cmd.Parameters.AddWithValue("ventitycode", entitycode);
    //        cmd.Parameters.AddWithValue("ventitycode", entitycode);
    //        cmd.Parameters.AddWithValue("ventitycode", entitycode);
    //        cmd.Parameters.AddWithValue("ventitycode", entitycode);
    //        cmd.Parameters.AddWithValue("ventitycode", entitycode);
    //        adpt = new OleDbDataAdapter(cmd);
    //        adpt.Fill(ds);
    //        if (FilePath.Length > 3)
    //        {
    //            GovtCreateExcel(ds, "Govt Package MIS", entitycode, FilePath, SchemeCode);
    //        }
    //    }
    //    catch (Exception Ex)
    //    {
    //        throw Ex;
    //    }
    //    finally
    //    {
    //        if (cmd != null) cmd.Dispose();
    //        if (adpt != null) adpt.Dispose();
    //    }
    //    return ds;
    //}
    [WebMethod]
    public DataSet GovtPackageMIS(string entitycode, string SchemeCode, string FilePath, string strQuery)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        string sql = "";
        DataSet ds = new DataSet();
        string qry1 = "";
        string qry2 = "";
        string qry3 = "";
        string qry4 = "";
        StringBuilder lSbr = new StringBuilder();
        try
        {
            if (FilePath.Length > 3 && strQuery == "")
            {
                qry1 = " AND  convert(VARCHAR,cast(DATETIME1 as datetime),103)=convert(VARCHAR,getdate()-1,103)";
                qry2 = " AND convert(VARCHAR,cast(TD.AUTHORIZEDTIME as datetime),103)=convert(VARCHAR,getdate()-1,103)";
                qry3 = " AND  convert(VARCHAR,cast(ch.CLAIMSUBTIME as datetime),103)=convert(VARCHAR,getdate()-1,103)";
                qry4 = " AND convert(VARCHAR,cast(TD.CLAIMPROTIME as datetime),103)=convert(VARCHAR,getdate()-1,103)";

                //sql = "SELECT TP.PACKAGE_PRO,ISNULL(TP.totalpreauth,0)totalpreauth,ISNULL(TA.totalpreauthAPP,0)totalpreauthAPP,ISNULL(TC.totalCLAIM,0)totalCLAIM,ISNULL(TCA.totalCLAIMAPP,0)totalCLAIMAPP  FROM (SELECT  PACKAGE_PRO,COUNT(TD.REFNO) totalpreauth  FROM  HOSPDETAILS HD LEFT OUTER JOIN TPADETAILS TD  ON TD.REFNO=HD.REFNO LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO WHERE PD.TPACODE=? " + qry1 + " group by PACKAGE_PRO)TP LEFT OUTER JOIN (SELECT  PACKAGE_PRO, COUNT(td.PREAUTHSTATUS) totalpreauthAPP  FROM  HOSPDETAILS HD LEFT OUTER JOIN TPADETAILS TD  ON TD.REFNO=HD.REFNO LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO WHERE TD.PREAUTHSTATUS in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') AND PD.TPACODE=? " + qry2 + " group by PACKAGE_PRO)TA ON TP.PACKAGE_PRO=TA.PACKAGE_PRO LEFT OUTER JOIN (SELECT  PACKAGE_PRO, COUNT(TD.REFNO) totalCLAIM  FROM  HOSPDETAILS HD LEFT OUTER JOIN TPADETAILS TD  ON HD.REFNO=TD.REFNO LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO  WHERE CLAIMSTATUS<>'UNSUBMITTED' AND PD.TPACODE=? " + qry3 + " group by PACKAGE_PRO)TC ON TP.PACKAGE_PRO=TC.PACKAGE_PRO LEFT OUTER JOIN (SELECT  PACKAGE_PRO, COUNT(TD.CLAIMSTATUS) totalCLAIMAPP  FROM  HOSPDETAILS HD LEFT OUTER JOIN TPADETAILS TD  ON TD.REFNO=HD.REFNO LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO WHERE claimstatus in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') AND PD.TPACODE=? " + qry4 + " group by PACKAGE_PRO)TCA ON TP.PACKAGE_PRO=TCA.PACKAGE_PRO ORDER BY PACKAGE_PRO  ";
                //  sql="SELECT mt.PROCEDURE_DESCRIPTION,ISNULL(st.totalpreauth,0)totalpreauth,ISNULL(st.totalpreauthAPP,0)totalpreauthAPP,ISNULL(st.totalCLAIM,0)totalCLAIM,ISNULL(st.totalCLAIMAPP,0)totalCLAIMAPP                FROM (SELECT PACKAGEDESCRIPTION.PROCEDURECODE, PACKAGEDESCRIPTION.PROCEDURE_DESCRIPTION FROM dbo.PACKAGEDESCRIPTION WHERE PACKAGEDESCRIPTION.PAYERCODE = ?)MT left outer join(SELECT TP.PACKAGE_PRO,ISNULL(TP.totalpreauth,0)totalpreauth,ISNULL(TA.totalpreauthAPP,0)totalpreauthAPP,ISNULL(TC.totalCLAIM,0)totalCLAIM,ISNULL(TCA.totalCLAIMAPP,0)totalCLAIMAPP               FROM(SELECT  PACKAGE_PRO,COUNT(TD.REFNO) totalpreauth  FROM  HOSPDETAILS HD LEFT OUTER JOIN TPADETAILS TD  ON TD.REFNO=HD.REFNO LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO WHERE PD.TPACODE=?  " + qry1 + " group by PACKAGE_PRO)TP LEFT OUTER JOIN (SELECT  PACKAGE_PRO, COUNT(td.PREAUTHSTATUS) totalpreauthAPP  FROM  HOSPDETAILS HD LEFT OUTER JOIN TPADETAILS TD  ON TD.REFNO=HD.REFNO LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO WHERE PD.TPACODE=? " + qry2 + " group by PACKAGE_PRO)TA ON TP.PACKAGE_PRO=TA.PACKAGE_PRO                                               LEFT OUTER JOIN (SELECT  PACKAGE_PRO, COUNT(TD.REFNO) totalCLAIM  FROM  HOSPDETAILS HD LEFT OUTER JOIN TPADETAILS TD  ON HD.REFNO=TD.REFNO LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO    WHERE CLAIMSTATUS<>'UNSUBMITTED' AND PD.TPACODE=?  " + qry3 + " group by PACKAGE_PRO)TC ON TP.PACKAGE_PRO=TC.PACKAGE_PRO                                                  LEFT OUTER JOIN (SELECT  PACKAGE_PRO, COUNT(TD.CLAIMSTATUS) totalCLAIMAPP  FROM  HOSPDETAILS HD LEFT OUTER JOIN TPADETAILS TD  ON TD.REFNO=HD.REFNO LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO WHERE claimstatus in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') AND PD.TPACODE=?  " + qry4 + " group by PACKAGE_PRO)TCA ON TP.PACKAGE_PRO=TCA.PACKAGE_PRO )st on mt.PROCEDURE_DESCRIPTION=st.PACKAGE_PRO ORDER BY MT.PROCEDURECODE ASC";
                // sql = "SELECT mt.PROCEDURE_DESCRIPTION,ISNULL(st.totalpreauth,0)totalpreauth,ISNULL(st.totalpreauthAPP,0)totalpreauthAPP,ISNULL(st.totalsubmmitclaim,0)totalsubmmitclaim,ISNULL(st.totalCLAIMAPP,0)totalCLAIMAPP  FROM (SELECT PACKAGEDESCRIPTION.PROCEDURECODE, PACKAGEDESCRIPTION.PROCEDURE_DESCRIPTION FROM dbo.PACKAGEDESCRIPTION WHERE PACKAGEDESCRIPTION.PAYERCODE = ?)MT left outer join(SELECT TP.PACKAGE_PRO,ISNULL(TP.totalpreauth,0)totalpreauth,ISNULL(TA.totalpreauthAPP,0)totalpreauthAPP,ISNULL(TC.totalsubmmitclaim,0)totalsubmmitclaim,ISNULL(TCA.totalCLAIMAPP,0)totalCLAIMAPP FROM (select COUNT(refno)totalpreauth,package_pro from HISTORYTABLE where historyid='1' and TPACODE =? " + qry1 + " group by package_pro)TP LEFT OUTER JOIN (SELECT  PACKAGE_PRO, COUNT(td.PREAUTHSTATUS) totalpreauthAPP  FROM  TPADETAILS TD  LEFT OUTER JOIN HOSPDETAILS HD  ON TD.REFNO=HD.REFNO LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO WHERE PD.TPACODE=? " + qry2 + " and PREAUTHSTATUS in ('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') group by PACKAGE_PRO)TA ON TP.PACKAGE_PRO=TA.PACKAGE_PRO LEFT OUTER JOIN (select count(ch.refno)totalsubmmitclaim,h.PACKAGE_PRO from(select refno from CLAIMSHISTORYTABLE ch where ch.HOSPCLAIMREQ='SUBMITTED' and HISTORYID='1' " + qry3 + ")ch left outer join patientinfodetails a on(ch.REFNO=a.REFNO) left outer join HOSPDETAILS h on(ch.refno=h.refno)  WHERE a.TPACODE=? GROUP BY h.PACKAGE_PRO)TC ON TP.PACKAGE_PRO=TC.PACKAGE_PRO LEFT OUTER JOIN(SELECT  PACKAGE_PRO, COUNT(TD.CLAIMSTATUS) totalCLAIMAPP  FROM TPADETAILS TD LEFT OUTER JOIN   HOSPDETAILS HD  ON TD.REFNO=HD.REFNO LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO WHERE claimstatus in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') AND PD.TPACODE=?  " + qry4 + " group by PACKAGE_PRO)TCA ON TP.PACKAGE_PRO=TCA.PACKAGE_PRO )st on mt.PROCEDURE_DESCRIPTION=st.PACKAGE_PRO ORDER BY MT.PROCEDURECODE ASC";
                lSbr.Append("SELECT mt.PROCEDURE_DESCRIPTION,isnull(tp.totalpreauth,0)totalpreauth,ISNULL(ta.totalpreauthAPP,0)totalpreauthAPP,ISNULL(tc.totalsubmmitclaim,0)totalsubmmitclaim ,ISNULL(tca.totalCLAIMAPP,0)totalCLAIMAPP FROM (SELECT PACKAGEDESCRIPTION.PROCEDURECODE, PACKAGEDESCRIPTION.PROCEDURE_DESCRIPTION FROM dbo.PACKAGEDESCRIPTION WHERE PACKAGEDESCRIPTION.PAYERCODE = ?)MT left outer join (select COUNT(hs.refno)totalpreauth,package_pro from HISTORYTABLE hs left outer join TPADETAILS TD on hs.REFNO=td.REFNO left outer join ( select HOSPNAME,af.HOSPCODE,mh.OWNERTYPE from MASTERHOSPITAL mh inner join AFFILIATION af  on mh.HOSPCODE=af.HOSPCODE   where TPACODE=?) hm on td.HOSPCODE=hm.HOSPCODE where historyid='1' and TPACODE =?");
                lSbr.Append(qry1);
                lSbr.Append("group by package_pro)TP on (mt.PROCEDURE_DESCRIPTION=tp.PACKAGE_PRO) left outer join (SELECT  PACKAGE_PRO, COUNT(td.PREAUTHSTATUS) totalpreauthAPP  FROM  TPADETAILS TD  LEFT OUTER JOIN HOSPDETAILS HD  ON TD.REFNO=HD.REFNO LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO  LEFT OUTER JOIN MASTERHOSPITAL mh on td.HOSPCODE=mh.HOSPCODE WHERE PD.TPACODE=? AND MH.OWNERTYPE='Government' ");
                lSbr.Append(qry2);
                lSbr.Append("and PREAUTHSTATUS in ('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') group by PACKAGE_PRO)TA on (mt.PROCEDURE_DESCRIPTION=ta.PACKAGE_PRO )left outer join(select count(ch.refno)totalsubmmitclaim,h.PACKAGE_PRO from(select refno from CLAIMSHISTORYTABLE ch where ch.HOSPCLAIMREQ='SUBMITTED' and HISTORYID='1'");
                lSbr.Append(qry3);
                lSbr.Append(")ch left outer join patientinfodetails a on(ch.REFNO=a.REFNO) left outer join HOSPDETAILS h on(ch.refno=h.refno)left outer join TPADETAILS TD ON CH.REFNO=TD.REFNO  LEFT OUTER JOIN MASTERHOSPITAL mh on td.HOSPCODE=mh.HOSPCODE  WHERE a.TPACODE=? AND MH.OWNERTYPE='Government' GROUP BY h.PACKAGE_PRO)TC on mt.PROCEDURE_DESCRIPTION=tc.PACKAGE_PRO left outer join (SELECT  PACKAGE_PRO, COUNT(TD.CLAIMSTATUS) totalCLAIMAPP  FROM TPADETAILS TD LEFT OUTER JOIN   HOSPDETAILS HD  ON TD.REFNO=HD.REFNO LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO LEFT OUTER JOIN MASTERHOSPITAL mh on td.HOSPCODE=mh.HOSPCODE WHERE claimstatus in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') AND MH.OWNERTYPE='Government' AND PD.TPACODE=?");
                lSbr.Append(qry4);
                lSbr.Append("group by PACKAGE_PRO)TCA on (mt.PROCEDURE_DESCRIPTION=tca.PACKAGE_PRO) ORDER BY MT.PROCEDURECODE ASC");
                // sql = "SELECT mt.PROCEDURE_DESCRIPTION,isnull(tp.totalpreauth,0)totalpreauth,ISNULL(ta.totalpreauthAPP,0)totalpreauthAPP,ISNULL(tc.totalsubmmitclaim,0)totalsubmmitclaim ,ISNULL(tca.totalCLAIMAPP,0)totalCLAIMAPP FROM (SELECT PACKAGEDESCRIPTION.PROCEDURECODE, PACKAGEDESCRIPTION.PROCEDURE_DESCRIPTION FROM dbo.PACKAGEDESCRIPTION WHERE PACKAGEDESCRIPTION.PAYERCODE = ?)MT left outer join (select COUNT(refno)totalpreauth,package_pro from HISTORYTABLE where historyid='1' and TPACODE =? " + qry1 + " group by package_pro)TP on (mt.PROCEDURE_DESCRIPTION=tp.PACKAGE_PRO) left outer join (SELECT  PACKAGE_PRO, COUNT(td.PREAUTHSTATUS) totalpreauthAPP  FROM  TPADETAILS TD  LEFT OUTER JOIN HOSPDETAILS HD  ON TD.REFNO=HD.REFNO LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO WHERE PD.TPACODE=? " + qry2 + " and PREAUTHSTATUS in ('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') group by PACKAGE_PRO)TA on (mt.PROCEDURE_DESCRIPTION=ta.PACKAGE_PRO )left outer join(select count(ch.refno)totalsubmmitclaim,h.PACKAGE_PRO from(select refno from CLAIMSHISTORYTABLE ch where ch.HOSPCLAIMREQ='SUBMITTED' and HISTORYID='1' " + qry3 + ")ch left outer join patientinfodetails a on(ch.REFNO=a.REFNO) left outer join HOSPDETAILS h on(ch.refno=h.refno)  WHERE a.TPACODE=? GROUP BY h.PACKAGE_PRO)TC on mt.PROCEDURE_DESCRIPTION=tc.PACKAGE_PRO left outer join (SELECT  PACKAGE_PRO, COUNT(TD.CLAIMSTATUS) totalCLAIMAPP  FROM TPADETAILS TD LEFT OUTER JOIN   HOSPDETAILS HD  ON TD.REFNO=HD.REFNO LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO WHERE claimstatus in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') AND PD.TPACODE=? " + qry4 + " group by PACKAGE_PRO)TCA on (mt.PROCEDURE_DESCRIPTION=tca.PACKAGE_PRO) ORDER BY MT.PROCEDURECODE ASC";
                sql = lSbr.ToString();
                lSbr.Remove(0, lSbr.Length);

                cmd = new OleDbCommand(sql, conn);
            }
            else if (strQuery != "")
            {
                cmd = new OleDbCommand(strQuery, conn);
            }
            cmd.Parameters.AddWithValue("ventitycode", entitycode);
            cmd.Parameters.AddWithValue("ventitycode", entitycode);
            cmd.Parameters.AddWithValue("ventitycode", entitycode);
            cmd.Parameters.AddWithValue("ventitycode", entitycode);
            cmd.Parameters.AddWithValue("ventitycode", entitycode);
            cmd.Parameters.AddWithValue("ventitycode", entitycode);
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(ds);
            if (FilePath.Length > 3)
            {
                GovtCreateExcel(ds, "Govt Package MIS", entitycode, FilePath, SchemeCode);
            }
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
        return ds;
    }

    [WebMethod]
    public DataTable GovtConsolidatedMIS(string entitycode, string SchemeCode, string FilePath, string strQuery, string strQuery1)
    {
        OleDbCommand cmd = null;
        OleDbCommand cmd1 = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;
        DataTable dt1 = null;
        DataTable dt2 = null;
        DataSet ds = null;
        string qry1 = "";
        string qry2 = "";
        string qry3 = "";
        string qry4 = "";
        string qry5 = "";
        string qry6 = "";
        string qry7 = "";
        string qry8 = "";
        string qry9 = "";
        string qry10 = "";
        string qry11 = "";
        string qry12 = "";
        string qry13 = "";
        string qry14 = "";
        string qry15 = "";
        // string strQuery = "";
        // string strQuery1 = "";
        string ConditionQuery = "";
        try
        {
            if (FilePath.Length > 3 && strQuery == "")
            {
                qry1 = " AND cast(fstsubtime as datetime)<CONVERT(DATE,GETDATE()-29,103)";
                qry2 = " AND cast(AUTHORIZEDTIME as datetime) < CONVERT(DATE,GETDATE()-29,103)";
                qry3 = " AND  cast(ch.CLAIMSUBTIME as datetime)< CONVERT(DATE,GETDATE()-29,103) ";
                qry4 = " AND  cast(CLAIMPROTIME as datetime) < CONVERT(DATE,GETDATE()-29,103) ";
                qry5 = " AND  cast((case when CONFIRMTIME IS NULL  then GETDATE()-28 else CONFIRMTIME end) as datetime) < CONVERT(DATE,GETDATE()-29,103) ";

                qry6 = " AND convert(VARCHAR,cast(fstsubtime as datetime),103)=convert(VARCHAR,getdate()-29,103) ";
                qry7 = " AND convert(VARCHAR,cast(AUTHORIZEDTIME as datetime),103)=convert(VARCHAR,getdate()-29,103) ";
                qry8 = " AND convert(VARCHAR,cast(ch.CLAIMSUBTIME as datetime),103)=convert(VARCHAR,getdate()-29,103) ";
                qry9 = " AND convert(VARCHAR,cast(CLAIMPROTIME as datetime),103)=convert(VARCHAR,getdate()-29,103) ";
                qry10 = " AND convert(VARCHAR,cast((case when CONFIRMTIME IS NULL  then GETDATE()-28 else CONFIRMTIME end) as datetime),103)=convert(VARCHAR,getdate()-29,103) ";

                //  strQuery = "select 'Total Previous Till'+' '+Convert(varchar,GETDATE()-2,103)DATE,SUM(a.refno)refno,SUM(a.approvereffno)approvereffno,isnull(SUM(a.TOTALAPPAMOUNT),0)TOTALAPPAMOUNT,SUM(a.claimtotalclaim)claimtotalclaim,SUM(claimapprovreffno)claimapprovreffno,SUM(a.TOTALclaimAPPAMOUNT)TOTALclaimAPPAMOUNT,SUM(a.totalpaymentstatus)totalpaymentstatus,SUM(a.totalnetpaybleAmt)totalnetpaybleAmt from (SELECT count(a.refno) refno, null approvereffno,null TOTALAPPAMOUNT ,null claimtotalclaim ,null claimapprovreffno,null TOTALclaimAPPAMOUNT,null totalpaymentstatus,null totalnetpaybleAmt from  patientinfodetails a left outer join tpadetails b on (a.REFNO=b.REFNO) left outer join hospdetails c on(a.REFNO=c.REFNO) left outer join (SELECT refno, DATETIME1 fstsubtime FROM HISTORYTABLE WHERE historyid='1' and TPACODE =?)d on(a.REFNO=d.REFNO)  where  tpacode=? " + qry1 + "  union  (SELECT null refno, count(a.refno) approvereffno,sum(TOTALAPPAMOUNT) TOTALAPPAMOUNT,null claimtotalclaim ,null claimapprovreffno,null TOTALclaimAPPAMOUNT,null totalpaymentstatus,null totalnetpaybleAmt from patientinfodetails a left outer join tpadetails b on(a.REFNO=b.REFNO)left outer join  hospdetails c on(a.refno=c.REFNO) left outer join PPN_PATADDINFO x on(c.refno=x.refno) where  tpacode=? and PREAUTHSTATUS in('APPROVED','ENHANCED') " + qry2 + ")union ( SELECT null refno,null approvereffno,null TOTALAPPAMOUNT,count(ch.REFNO) claimtotalclaim,null claimapprovreffno,null TOTALclaimAPPAMOUNT,null totalpaymentstatus,null totalnetpaybleAmt FROM CLAIMSHISTORYTABLE ch left outer join patientinfodetails a on(a.REFNO=ch.REFNO and HISTORYID='1') left outer join tpadetails e on (ch.REFNO=e.REFNO) left outer join hospdetails c on(ch.REFNO=c.REFNO) left outer join TPACLAIMSINFO b on(ch.REFNO=b.REFNO) WHERE tpacode=? and ch.HOSPCLAIMREQ='SUBMITTED' " + qry3 + ")  union (SELECT null refno,null approvereffno,null TOTALAPPAMOUNT,null claimtotalclaim,count(a.refno)claimapprovreffno,sum(CLAIMAPPAMOUNT) TOTALclaimAPPAMOUNT,null totalpaymentstatus,null totalnetpaybleAmt FROM patientinfodetails a,tpadetails e,hospdetails c, TPACLAIMSINFO b left outer join PPN_PATADDINFO x on(b.refno=x.refno) WHERE a.refno=b.refno and a.refno=c.refno  and a.refno=e.refno and claimstatus in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') and tpacode=? " + qry4 + ")  union (select null refno,null approvereffno,null TOTALAPPAMOUNT,null claimtotalclaim ,null claimapprovreffno,null TOTALclaimAPPAMOUNT,COUNT(paymentstatus)totalpaymentstatus,SUM(netpayble)totalnetpaybleAmt from PAYER_EFTDATA PE LEFT OUTER JOIN PATIENTINFODETAILS PD ON PE.REFNO=PD.REFNO   LEFT OUTER JOIN HOSPDETAILS HD ON PE.REFNO=HD.REFNO WHERE  PAYMENTSTATUS='paid' AND PD.TPACODE=? " + qry5 + "))a";
                strQuery = "select 'Total Previous Till'+' '+Convert(varchar,GETDATE()-28,103)DATE,SUM(a.refno)refno,SUM(a.approvereffno)approvereffno,isnull(SUM(a.TOTALAPPAMOUNT),0)TOTALAPPAMOUNT,SUM(a.claimtotalclaim)claimtotalclaim,SUM(claimapprovreffno)claimapprovreffno,SUM(a.TOTALclaimAPPAMOUNT)TOTALclaimAPPAMOUNT,SUM(a.totalpaymentstatus)totalpaymentstatus,SUM(a.totalnetpaybleAmt)totalnetpaybleAmt from (SELECT count(a.refno) refno, null approvereffno,null TOTALAPPAMOUNT ,null claimtotalclaim ,null claimapprovreffno,null TOTALclaimAPPAMOUNT,null totalpaymentstatus,null totalnetpaybleAmt from  patientinfodetails a left outer join tpadetails b on (a.REFNO=b.REFNO) left outer join hospdetails c on(a.REFNO=c.REFNO) LEFT OUTER JOIN MASTERHOSPITAL mh on b.HOSPCODE=mh.HOSPCODE left outer join (SELECT refno, DATETIME1 fstsubtime FROM HISTORYTABLE WHERE historyid='1' and TPACODE =?)d on(a.REFNO=d.REFNO)  where  tpacode=? " + qry1 + " and mh.OWNERTYPE='Government'  union  (SELECT null refno, count(a.refno) approvereffno,sum(TOTALAPPAMOUNT) TOTALAPPAMOUNT,null claimtotalclaim ,null claimapprovreffno,null TOTALclaimAPPAMOUNT,null totalpaymentstatus,null totalnetpaybleAmt from patientinfodetails a left outer join tpadetails b on(a.REFNO=b.REFNO)left outer join  hospdetails c on(a.refno=c.REFNO) LEFT OUTER JOIN MASTERHOSPITAL mh on b.HOSPCODE=mh.HOSPCODE left outer join PPN_PATADDINFO x on(c.refno=x.refno) where  tpacode=? and mh.OWNERTYPE='Government' and PREAUTHSTATUS in('APPROVED','ENHANCED')" + qry2 + ")union ( SELECT null refno,null approvereffno,null TOTALAPPAMOUNT,count(ch.REFNO) claimtotalclaim,null claimapprovreffno,null TOTALclaimAPPAMOUNT,null totalpaymentstatus,null totalnetpaybleAmt FROM CLAIMSHISTORYTABLE ch left outer join patientinfodetails a on(a.REFNO=ch.REFNO and HISTORYID='1') left outer join tpadetails e on (ch.REFNO=e.REFNO) left outer join hospdetails c on(ch.REFNO=c.REFNO) LEFT OUTER JOIN MASTERHOSPITAL mh on e.HOSPCODE=mh.HOSPCODE left outer join TPACLAIMSINFO b on(ch.REFNO=b.REFNO) WHERE tpacode=? and mh.OWNERTYPE='Government' and ch.HOSPCLAIMREQ='SUBMITTED'  " + qry3 + ")  union (SELECT null refno,null approvereffno,null TOTALAPPAMOUNT,null claimtotalclaim,count(a.refno)claimapprovreffno,sum(CLAIMAPPAMOUNT) TOTALclaimAPPAMOUNT,null totalpaymentstatus,null totalnetpaybleAmt FROM patientinfodetails a,tpadetails e LEFT OUTER JOIN MASTERHOSPITAL mh on (e.HOSPCODE=mh.HOSPCODE),hospdetails c, TPACLAIMSINFO b left outer join PPN_PATADDINFO x on(b.refno=x.refno) WHERE a.refno=b.refno and a.refno=c.refno  and a.refno=e.refno and claimstatus in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') and mh.OWNERTYPE='Government' and tpacode=? " + qry4 + " ) union (select null refno,null approvereffno,null TOTALAPPAMOUNT,null claimtotalclaim ,null claimapprovreffno,null TOTALclaimAPPAMOUNT,COUNT(paymentstatus)totalpaymentstatus,SUM(netpayble)totalnetpaybleAmt from PAYER_EFTDATA PE LEFT OUTER JOIN PATIENTINFODETAILS PD ON PE.REFNO=PD.REFNO  LEFT OUTER JOIN HOSPDETAILS HD ON PE.REFNO=HD.REFNO  left outer join TPADETAILS TD ON PE.REFNO=TD.REFNO  LEFT OUTER JOIN MASTERHOSPITAL mh on TD.HOSPCODE=mh.HOSPCODE WHERE  PAYMENTSTATUS='paid' AND PD.TPACODE=? and mh.OWNERTYPE='Government' " + qry5 + "))a ";
                // strQuery1 = "select Convert(varchar,GETDATE()-1,103)DATE,SUM(a.refno)refno,SUM(a.approvereffno)approvereffno,SUM(a.TOTALAPPAMOUNT)TOTALAPPAMOUNT,SUM(a.claimtotalclaim)claimtotalclaim,SUM(claimapprovreffno)claimapprovreffno,SUM(a.TOTALclaimAPPAMOUNT)TOTALclaimAPPAMOUNT,SUM(a.totalpaymentstatus)totalpaymentstatus,SUM(a.totalnetpaybleAmt)totalnetpaybleAmt from (SELECT count(a.refno) refno, null approvereffno,null TOTALAPPAMOUNT ,null claimtotalclaim ,null claimapprovreffno,null TOTALclaimAPPAMOUNT,null totalpaymentstatus,null totalnetpaybleAmt from  patientinfodetails a left outer join tpadetails b on (a.REFNO=b.REFNO) left outer join hospdetails c on(a.REFNO=c.REFNO) left outer join (SELECT refno, DATETIME1 fstsubtime FROM HISTORYTABLE WHERE historyid='1' and TPACODE =?)d on(a.REFNO=d.REFNO)  where  tpacode=? " + qry6 + "  union  (SELECT null refno, count(a.refno) approvereffno,sum(TOTALAPPAMOUNT) TOTALAPPAMOUNT,null claimtotalclaim ,null claimapprovreffno,null TOTALclaimAPPAMOUNT,null totalpaymentstatus,null totalnetpaybleAmt from patientinfodetails a left outer join tpadetails b on(a.REFNO=b.REFNO)left outer join  hospdetails c on(a.refno=c.REFNO) left outer join PPN_PATADDINFO x on(c.refno=x.refno) where  tpacode=? and PREAUTHSTATUS in('APPROVED','ENHANCED') " + qry7 + ")union ( SELECT null refno,null approvereffno,null TOTALAPPAMOUNT,count(ch.REFNO) claimtotalclaim,null claimapprovreffno,null TOTALclaimAPPAMOUNT,null totalpaymentstatus,null totalnetpaybleAmt FROM CLAIMSHISTORYTABLE ch left outer join patientinfodetails a on(a.REFNO=ch.REFNO and HISTORYID='1') left outer join tpadetails e on (ch.REFNO=e.REFNO) left outer join hospdetails c on(ch.REFNO=c.REFNO) left outer join TPACLAIMSINFO b on(ch.REFNO=b.REFNO) WHERE tpacode=? and ch.HOSPCLAIMREQ='SUBMITTED' " + qry8 + ")  union (SELECT null refno,null approvereffno,null TOTALAPPAMOUNT,null claimtotalclaim,count(a.refno)claimapprovreffno,sum(CLAIMAPPAMOUNT) TOTALclaimAPPAMOUNT,null totalpaymentstatus,null totalnetpaybleAmt FROM patientinfodetails a,tpadetails e,hospdetails c, TPACLAIMSINFO b left outer join PPN_PATADDINFO x on(b.refno=x.refno) WHERE a.refno=b.refno and a.refno=c.refno  and a.refno=e.refno and claimstatus in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') and tpacode=? " + qry9 + ")  union (select null refno,null approvereffno,null TOTALAPPAMOUNT,null claimtotalclaim ,null claimapprovreffno,null TOTALclaimAPPAMOUNT,COUNT(paymentstatus)totalpaymentstatus,SUM(netpayble)totalnetpaybleAmt from PAYER_EFTDATA PE LEFT OUTER JOIN PATIENTINFODETAILS PD ON PE.REFNO=PD.REFNO   LEFT OUTER JOIN HOSPDETAILS HD ON PE.REFNO=HD.REFNO WHERE  PAYMENTSTATUS='paid' AND PD.TPACODE=? " + qry10 + "))a";
                strQuery1 = "select Convert(varchar,GETDATE()-29,103)DATE,SUM(a.refno)refno,SUM(a.approvereffno)approvereffno,SUM(a.TOTALAPPAMOUNT)TOTALAPPAMOUNT,SUM(a.claimtotalclaim)claimtotalclaim,SUM(claimapprovreffno)claimapprovreffno,SUM(a.TOTALclaimAPPAMOUNT)TOTALclaimAPPAMOUNT,SUM(a.totalpaymentstatus)totalpaymentstatus,SUM(a.totalnetpaybleAmt)totalnetpaybleAmt from (SELECT count(a.refno) refno, null approvereffno,null TOTALAPPAMOUNT ,null claimtotalclaim ,null claimapprovreffno,null TOTALclaimAPPAMOUNT,null totalpaymentstatus,null totalnetpaybleAmt from  patientinfodetails a left outer join tpadetails b on (a.REFNO=b.REFNO) left outer join hospdetails c on(a.REFNO=c.REFNO)  LEFT OUTER JOIN MASTERHOSPITAL mh on b.HOSPCODE=mh.HOSPCODE left outer join (SELECT refno, DATETIME1 fstsubtime FROM HISTORYTABLE WHERE historyid='1' and TPACODE =?)d on(a.REFNO=d.REFNO)  where  tpacode=? " + qry6 + " and mh.OWNERTYPE='Government' union  (SELECT null refno, count(a.refno) approvereffno,sum(TOTALAPPAMOUNT) TOTALAPPAMOUNT,null claimtotalclaim ,null claimapprovreffno,null TOTALclaimAPPAMOUNT,null totalpaymentstatus,null totalnetpaybleAmt from patientinfodetails a left outer join tpadetails b on(a.REFNO=b.REFNO)left outer join  hospdetails c on(a.refno=c.REFNO) LEFT OUTER JOIN MASTERHOSPITAL mh on b.HOSPCODE=mh.HOSPCODE left outer join PPN_PATADDINFO x on(c.refno=x.refno) where  tpacode=? and mh.OWNERTYPE='Government'  and PREAUTHSTATUS in('APPROVED','ENHANCED') " + qry7 + ") union ( SELECT null refno,null approvereffno,null TOTALAPPAMOUNT,count(ch.REFNO) claimtotalclaim,null claimapprovreffno,null TOTALclaimAPPAMOUNT,null totalpaymentstatus,null totalnetpaybleAmt FROM CLAIMSHISTORYTABLE ch left outer join patientinfodetails a on(a.REFNO=ch.REFNO and HISTORYID='1') left outer join tpadetails e on (ch.REFNO=e.REFNO) left outer join hospdetails c on(ch.REFNO=c.REFNO) LEFT OUTER JOIN MASTERHOSPITAL mh on e.HOSPCODE=mh.HOSPCODE left outer join TPACLAIMSINFO b on(ch.REFNO=b.REFNO) WHERE tpacode=? and ch.HOSPCLAIMREQ='SUBMITTED' " + qry8 + ")  union (SELECT null refno,null approvereffno,null TOTALAPPAMOUNT,null claimtotalclaim,count(a.refno)claimapprovreffno,sum(CLAIMAPPAMOUNT) TOTALclaimAPPAMOUNT,null totalpaymentstatus,null totalnetpaybleAmt FROM patientinfodetails a,tpadetails e LEFT OUTER JOIN MASTERHOSPITAL mh on (e.HOSPCODE=mh.HOSPCODE),hospdetails c, TPACLAIMSINFO b left outer join PPN_PATADDINFO x on(b.refno=x.refno) WHERE a.refno=b.refno and a.refno=c.refno  and a.refno=e.refno and claimstatus in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') and mh.OWNERTYPE='Government' and tpacode=? " + qry9 + ")  union (select null refno,null approvereffno,null TOTALAPPAMOUNT,null claimtotalclaim ,null claimapprovreffno,null TOTALclaimAPPAMOUNT,COUNT(paymentstatus)totalpaymentstatus,SUM(netpayble)totalnetpaybleAmt from PAYER_EFTDATA PE LEFT OUTER JOIN PATIENTINFODETAILS PD ON PE.REFNO=PD.REFNO   LEFT OUTER JOIN HOSPDETAILS HD ON PE.REFNO=HD.REFNO left outer join TPADETAILS TD ON PE.REFNO=TD.REFNO  LEFT OUTER JOIN MASTERHOSPITAL mh on TD.HOSPCODE=mh.HOSPCODE WHERE  PAYMENTSTATUS='paid' AND PD.TPACODE=? and mh.OWNERTYPE='Government' " + qry10 + "))a";
            }
            cmd = new OleDbCommand(strQuery, conn);
            cmd.Parameters.AddWithValue("ventitycode", entitycode);
            cmd.Parameters.AddWithValue("ventitycode5", entitycode);
            cmd.Parameters.AddWithValue("ventitycode1", entitycode);
            cmd.Parameters.AddWithValue("ventitycode2", entitycode);
            cmd.Parameters.AddWithValue("ventitycode3", entitycode);
            cmd.Parameters.AddWithValue("ventitycode4", entitycode);
            da = new OleDbDataAdapter(cmd);
            dt = new DataTable();

            da.Fill(dt);
            dt.TableName = "dt";

            cmd1 = new OleDbCommand(strQuery1, conn);
            cmd1.Parameters.AddWithValue("ventitycode", entitycode);
            cmd1.Parameters.AddWithValue("ventitycode1", entitycode);
            cmd1.Parameters.AddWithValue("ventitycode2", entitycode);
            cmd1.Parameters.AddWithValue("ventitycode3", entitycode);
            cmd1.Parameters.AddWithValue("ventitycode4", entitycode);
            cmd1.Parameters.AddWithValue("ventitycode5", entitycode);
            da = new OleDbDataAdapter(cmd1);
            dt1 = new DataTable();
            da.Fill(dt1);
            dt1.TableName = "dt1";

            dt.Merge(dt1);
            dt2 = new DataTable();
            dt2.Columns.Add("DATE");
            dt2.Columns.Add("refno");
            dt2.Columns.Add("approvereffno");
            dt2.Columns.Add("TOTALAPPAMOUNT");
            dt2.Columns.Add("claimtotalclaim");
            dt2.Columns.Add("claimapprovreffno");
            dt2.Columns.Add("TOTALclaimAPPAMOUNT");
            dt2.Columns.Add("totalpaymentstatus");
            dt2.Columns.Add("totalnetpaybleAmt");

            dt2.Rows.Add(dt2.NewRow());
            dt2.Rows[0]["DATE"] = "Cumilative Total";
            dt2.Rows[0]["refno"] = dt.Compute("Sum(refno)", "").ToString();
            dt2.Rows[0]["approvereffno"] = dt.Compute("Sum(approvereffno)", "").ToString();
            dt2.Rows[0]["TOTALAPPAMOUNT"] = dt.Compute("Sum(TOTALAPPAMOUNT)", "").ToString();
            dt2.Rows[0]["claimtotalclaim"] = dt.Compute("Sum(claimtotalclaim)", "").ToString();
            dt2.Rows[0]["claimapprovreffno"] = dt.Compute("Sum(claimapprovreffno)", "").ToString();
            dt2.Rows[0]["TOTALclaimAPPAMOUNT"] = dt.Compute("Sum(TOTALclaimAPPAMOUNT)", "").ToString();
            dt2.Rows[0]["totalpaymentstatus"] = dt.Compute("Sum(totalpaymentstatus)", "").ToString();
            dt2.Rows[0]["totalnetpaybleAmt"] = dt.Compute("Sum(totalnetpaybleAmt)", "").ToString();

            decimal tca = 0;
            DataRow drnew = null;
            foreach (DataRow dr in dt2.Rows)
            {
                drnew = dt.NewRow();
                drnew["DATE"] = dr["DATE"].ToString();
                drnew["refno"] = dr["refno"].ToString();
                drnew["approvereffno"] = dr["approvereffno"].ToString();
                drnew["TOTALAPPAMOUNT"] = dr["TOTALAPPAMOUNT"].ToString();
                drnew["claimtotalclaim"] = dr["claimtotalclaim"].ToString();
                drnew["claimapprovreffno"] = dr["claimapprovreffno"].ToString();
                if (dr["TOTALclaimAPPAMOUNT"].ToString() != "")
                {
                    drnew["TOTALclaimAPPAMOUNT"] = dr["TOTALclaimAPPAMOUNT"].ToString();
                }
                else
                {
                    drnew["TOTALclaimAPPAMOUNT"] = tca;
                }

                drnew["totalpaymentstatus"] = dr["totalpaymentstatus"].ToString();
                if (dr["totalnetpaybleAmt"].ToString() != "")
                {
                    drnew["totalnetpaybleAmt"] = dr["totalnetpaybleAmt"].ToString();
                }
                else
                {
                    drnew["totalnetpaybleAmt"] = tca;
                }
                dt.Rows.Add(drnew);
            }

            ds = new DataSet();
            ds.Tables.Add(dt);
            if (FilePath.Length > 3)
            {
                GovtCreateExcel(ds, "Govt Consolidated MIS", entitycode, FilePath, SchemeCode);
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (cmd1 != null) cmd1.Dispose();
            if (da != null) da.Dispose();
            if (ds != null) ds.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    [WebMethod]
    public void StartZip(string StrFilePath, string StrZipFiles)  // the directory you need to zip
    {

        //string StrNewFolder = ConfigurationManager.AppSettings["UploadFiles"] + "\\";
        //string StrZipFiles = ConfigurationManager.AppSettings["ZipFiles"] + "\\";

        string[] filenames = Directory.GetFiles(StrFilePath);
        int TrimLength = (Directory.GetParent(StrFilePath)).ToString().Length;

        // string imgPath = Server.MapPath("ConsolidationFiles.zip");
        // string foldername =DateTime.Now.ToString("dd-MM-yyyy")+ "_File.zip";
        //StrZipFiles += foldername;

        if (File.Exists(StrZipFiles))
        {
            File.Delete(StrZipFiles);
        }

        // path which the zip file built in

        ZipOutputStream s = new ZipOutputStream(File.Create(StrZipFiles));
        foreach (string filename in filenames)
        {
            FileStream fs = File.OpenRead(filename);
            byte[] buffer = new byte[fs.Length];
            fs.Read(buffer, 0, buffer.Length);

            ZipEntry entry = new ZipEntry(filename.Remove(0, TrimLength));
            s.PutNextEntry(entry);
            s.Write(buffer, 0, buffer.Length);
            fs.Close();
        }
        s.SetLevel(5);
        s.Finish();
        s.Close();
    }

    [WebMethod]
    public void EmailAttachGenerator(string to, string cc, string BCC, string frm, string subject, string message, string attachfile)
    {
        string SMTPAdd = ConfigurationManager.AppSettings["SMTP"];
        int SMTPPort = Convert.ToInt16(ConfigurationManager.AppSettings["SMTPPort"]);
        string fromID = ConfigurationManager.AppSettings["fromMailID"];
        string CredentialReq = ConfigurationManager.AppSettings["Credential-req"];
        string loginID = ConfigurationManager.AppSettings["Credential-ID"];
        string loginPwd = ConfigurationManager.AppSettings["Credential-PWD"];
        string enableSSL = ConfigurationManager.AppSettings["SSL"];

        MailMessage mail = new MailMessage();
        mail.From = new MailAddress(fromID);
        mail.To.Add(to);
        if (cc.Length > 3)
        {
            mail.CC.Add(cc);

        }
        if (BCC.Length > 3)
        {
            mail.Bcc.Add(BCC);
        }
        mail.IsBodyHtml = true;
        mail.Subject = subject;
        mail.Body = message;

        Attachment data = null;
        ContentDisposition disposition = null;

        data = new Attachment(attachfile, MediaTypeNames.Application.Octet);
        disposition = data.ContentDisposition;
        disposition.CreationDate = System.IO.File.GetCreationTime(attachfile);
        disposition.ModificationDate = System.IO.File.GetLastWriteTime(attachfile);
        disposition.ReadDate = System.IO.File.GetLastAccessTime(attachfile);
        mail.Attachments.Add(data);

        SmtpClient smtp = new SmtpClient(SMTPAdd, SMTPPort);
        if (CredentialReq.ToUpper() == "YES")
        {
            smtp.Credentials = new NetworkCredential(loginID, loginPwd);
        }
        if (enableSSL.ToUpper() == "YES")
        {
            smtp.EnableSsl = true;
        }
        try
        {
            smtp.Send(mail);
            data.Dispose();
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    private void CreateExcelPaidMis(DataSet ds, string MISType, string entitycode, string FilePath, string SchemeCode)
    {
        AutoEmailMisAffBAL objAutoEmailMisAffBAL = new AutoEmailMisAffBAL();

        string schemename = objAutoEmailMisAffBAL.GetSchemeName(entitycode, SchemeCode);
        DataTable dt = ds.Tables[0];
        string xlssheetname = "";
        if (FilePath.Length > 3)
        {
            //**********************created and save excell file************//
            Excel.Application oXL;
            Excel._Workbook oWB;
            Excel._Worksheet oSheet;
            Excel.Range oRng;
           
            xlssheetname = MISType;

            string strFile = "";
            oXL = new Excel.Application();
            oXL.DisplayAlerts = false;
            if (!File.Exists(FilePath))
            {
                string sheetname = DateTime.Now.ToString("MMM yy");
                oWB = (Excel._Workbook)(oXL.Workbooks.Add(Excel.XlWBATemplate.xlWBATWorksheet));
                oSheet = (Excel._Worksheet)oWB.ActiveSheet;
                oSheet.Name = xlssheetname;
            }
            else
            {
                oWB = oXL.Workbooks.Open(FilePath, 0, false, 5, "", "", false, Microsoft.Office.Interop.Excel.XlPlatform.xlWindows, "", true, false, 0, true, false, false);
                oWB.Sheets.Add(Type.Missing, Type.Missing, 1, Type.Missing);
                oSheet = (Excel._Worksheet)oWB.ActiveSheet;
                oSheet.Name = xlssheetname;
            }

            {
                oSheet.Cells[1, 1] = "Chief Minister's Comprehensive Health Insurance Scheme";
                

 
                oRng = oSheet.get_Range("A1", "F4");
                oRng.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;
                
                oSheet.Cells[2, 1] = "";
                oSheet.Cells[3, 1] = "Claims Amount Received by Government Institution as on " + DateTime.Now.AddDays(-1).ToString("dd-MM-yyyy") + " Reported on " + DateTime.Now.ToString("dd-MM-yyyy");

                oSheet.Cells[4, 1] = "S.No.";
                oSheet.Cells[4, 2] = "Entity Code";
                oSheet.Cells[4, 3] = "Institution";
                oSheet.Cells[4, 4] = "District";
                oSheet.Cells[4, 5] = "Total No of Claims paid";
                oSheet.Cells[4, 6] = "Claims Amount Received by the Institution";

                //oSheet.Cells[2, 1] = MISType + " SUMMARY AS ON " + DateTime.Now.ToString("dd-MMM-yyyy");

                //if (MISType == "Hospital & Location MIS")
                //{
                //    for (int h = 0; h < Sheet3Header.Length; h++)
                //    {
                //        oSheet.Cells[4, h + 1] = Sheet3Header[h];
                //    }
                //}               

               
                //oSheet.get_Range("D5", "E5000").NumberFormat = "@";
            
               
                int rowcount = 5;              
                int totalcount = dt.Rows.Count;  

                foreach (DataRow dr in dt.Rows)
                {
                     
                        oSheet.Cells[rowcount, 1] = rowcount-4;
                        oSheet.Cells[rowcount, 2] = dr["HospCode"].ToString();
                        oSheet.Cells[rowcount, 3] = dr["Hospital"].ToString();
                        oSheet.Cells[rowcount, 4] = dr["City"].ToString();
                        oSheet.Cells[rowcount, 5] = dr["claimsPaid"].ToString();
                        oSheet.Cells[rowcount, 6] = dr["AmountReceived"].ToString();                     
                   
                    rowcount++;
                }

                
                oSheet.get_Range("A1", "Z1").Font.Bold = true;
                oSheet.get_Range("A2", "Z2").Font.Bold = true;
                oSheet.get_Range("A4", "Z4").Font.Bold = true;
                oSheet.get_Range("A1", "Z1").Font.Size = 15;
                oSheet.get_Range("A2", "Z2").Font.Size = 15;
                oSheet.get_Range("A4", "Z4").Font.Size = 11;
                oSheet.get_Range("A1", "f1").Merge(oSheet.Cells[1, 6]);
                oSheet.get_Range("A2", "f2").Merge(oSheet.Cells[1, 6]);
                oSheet.get_Range("A3", "f3").Merge(oSheet.Cells[1, 6]);

        
                    oRng = oSheet.get_Range("A4", "F4");
                    oRng.EntireColumn.AutoFit();
    
              
                    //oRng = oSheet.get_Range("A2", "Z2");
                    //oRng.EntireColumn.AutoFit();
                
            }

            strFile = MISType + "-" + DateTime.Now.ToString("dd-MMM-yyyy") + "-" + entitycode + ".xls";
            //FilePath = FilePath + strFile;

            string strBody = DataTable2ExcelString(MISType, schemename);

            oWB.SaveAs(FilePath, Excel.XlFileFormat.xlWorkbookNormal, null, null, false, false, Excel.XlSaveAsAccessMode.xlExclusive, false, false, null, null, null);

            System.Runtime.InteropServices.Marshal.ReleaseComObject(oRng);
            System.Runtime.InteropServices.Marshal.ReleaseComObject(oSheet);
            oSheet = null;
            oWB.Close(null, null, null);
            System.Runtime.InteropServices.Marshal.ReleaseComObject(oWB);
            oWB = null;
            oXL.Workbooks.Close();
            oXL.Application.Quit();
            System.Runtime.InteropServices.Marshal.ReleaseComObject(oXL);
            oXL = null;
        }
    }

    private void CreateExcel(DataSet ds, string MISType, string entitycode, string FilePath, string SchemeCode)
    {
        AutoEmailMisAffBAL objAutoEmailMisAffBAL = new AutoEmailMisAffBAL();

        string schemename = objAutoEmailMisAffBAL.GetSchemeName(entitycode, SchemeCode);
        string[] Sheet3Header = null;
        string[] Sheet4Header = null;
        string[] Sheet5Header = null;
        string[] Sheet6Header = null;
        string[] Sheet7Header = null;
        string[] Sheet8Header = null;
        string[] Sheet9Header = null;

        DataTable dt = ds.Tables[0];
        string xlssheetname = "";
        if (FilePath.Length > 3)
        {
            //**********************created and save excell file************//
            Excel.Application oXL;
            Excel._Workbook oWB;
            Excel._Worksheet oSheet;
            Excel.Range oRng;
            //try
            //{
            // oXL = new Excel.Application();
            // oWB = (Excel._Workbook)(oXL.Workbooks.Add(Excel.XlWBATemplate.xlWBATWorksheet));
            if (MISType == "Hospital & Location MIS")
            {
                xlssheetname = "Hospital&LocationMIS";
                Sheet3Header = new string[] { "HOSPITAL NAME", "LOCATION", DateTime.Now.AddDays(-1).ToString("dd-MM-yyyy"), "Cumulative", DateTime.Now.AddDays(-1).ToString("dd-MM-yyyy"), "Cumulative", DateTime.Now.AddDays(-1).ToString("dd-MM-yyyy"), "Cumulative", DateTime.Now.AddDays(-1).ToString("dd-MM-yyyy"), "Cumulative" };
            }
            else if (MISType == "Zone MIS")
            {
                xlssheetname = "ZoneMIS";
                Sheet4Header = new string[] { "ZONE", DateTime.Now.AddDays(-1).ToString("dd-MM-yyyy"), "Cumulative", DateTime.Now.AddDays(-1).ToString("dd-MM-yyyy"), "Cumulative", DateTime.Now.AddDays(-1).ToString("dd-MM-yyyy"), "Cumulative", DateTime.Now.AddDays(-1).ToString("dd-MM-yyyy"), "Cumulative", DateTime.Now.AddDays(-1).ToString("dd-MM-yyyy"), "Cumulative" };
            }

            else if (MISType == "Package MIS")
            {
                xlssheetname = "PackageMIS";
                Sheet5Header = new string[] { "PACKAGE", DateTime.Now.AddDays(-1).ToString("dd-MM-yyyy"), "Cumulative", DateTime.Now.AddDays(-1).ToString("dd-MM-yyyy"), "Cumulative", DateTime.Now.AddDays(-1).ToString("dd-MM-yyyy"), "Cumulative", DateTime.Now.AddDays(-1).ToString("dd-MM-yyyy"), "Cumulative" };
            }
            else if (MISType == "Consolidated MIS")
            {
                xlssheetname = "ConsolidatedMIS";
                Sheet6Header = new string[] { "DATE", "Total No of Pre auth", "Total No of Pre auth approved", "Total No of Pre auth approved Amt", "Total No of Claims", "Total No of Claims approved", "Total Claims approved Amt", "Total No Of Paid Claims", "Total No Of Paid Amt" };
            }
            else if (MISType == "Mapped Package MIS")
            {
                xlssheetname = "MappedPackageMIS";
                Sheet7Header = new string[] { "Mapped Package", "H Count", "H Amount", "2H Count", "2H Amount", "3H Count", "3H Amount", "4H Count", "4H Amount", "5H Count", "5H Amount", "6H Count", "6H Amount", "7H Count", "7H Amount"};
            }
            else if (MISType == "Preauth Status MIS")
            {
                xlssheetname = "PreauthStatusMIS";
                Sheet8Header = new string[] { "Refno", "Urn", "Card No", "Payer Zone", "Patient Name", "Patient Age", "Hospital", "Package Name", "Package Rate", "Admission Date", "Discharge Date", "First Submission Time", "Submission Time", "Authorized Time", "Status" };
            }
            else if (MISType == "Claims Status MIS")
            {
                xlssheetname = "ClaimsStatusMIS";
                Sheet9Header = new string[] { "Refno", "Urn", "Card No", "Payer Zone", "Patient Name", "Patient Age", "Hospital", "Package Name", "Package Rate", "Admission Date", "Discharge Date", "First Submission Time", "Submission Time", "Authorized Time", "Status" };
            }
            else
                xlssheetname = MISType;


            string strFile = "";
            oXL = new Excel.Application();
            oXL.DisplayAlerts = false;
            if (!File.Exists(FilePath))
            {
                string sheetname = DateTime.Now.ToString("MMM yy");
                oWB = (Excel._Workbook)(oXL.Workbooks.Add(Excel.XlWBATemplate.xlWBATWorksheet));
                oSheet = (Excel._Worksheet)oWB.ActiveSheet;
                oSheet.Name = xlssheetname;
            }
            else
            {
                oWB = oXL.Workbooks.Open(FilePath, 0, false, 5, "", "", false, Microsoft.Office.Interop.Excel.XlPlatform.xlWindows, "", true, false, 0, true, false, false);
                oWB.Sheets.Add(Type.Missing, Type.Missing, 1, Type.Missing);
                oSheet = (Excel._Worksheet)oWB.ActiveSheet;
                oSheet.Name = xlssheetname;
            }

            if (MISType == "PREAUTH MIS" || MISType == "CLAIMS MIS")
            {
                if (MISType == "CLAIMS MIS")
                {
                    Excel.Style HeaderStyle = oWB.Styles.Add("CMCHISTNHeader", Missing.Value);
                    HeaderStyle.Font.Name = "Times New Roman";
                    HeaderStyle.Font.Bold = true;
                    HeaderStyle.Font.Size = 16;
                    HeaderStyle.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;
                    HeaderStyle.VerticalAlignment = Excel.XlVAlign.xlVAlignCenter;

                    Excel.Style PolicyStyle = oWB.Styles.Add("PolicyHeader", Missing.Value);
                    PolicyStyle.Font.Name = "Times New Roman";
                    PolicyStyle.Font.Bold = true;
                    PolicyStyle.Font.Size = 18;
                    PolicyStyle.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;
                    PolicyStyle.VerticalAlignment = Excel.XlVAlign.xlVAlignCenter;

                    Excel.Style SubPolicyStyle = oWB.Styles.Add("SubPolicyHeader", Missing.Value);
                    SubPolicyStyle.Font.Name = "Times New Roman";
                    SubPolicyStyle.Font.Bold = true;
                    SubPolicyStyle.Font.Size = 12;
                    SubPolicyStyle.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;
                    SubPolicyStyle.VerticalAlignment = Excel.XlVAlign.xlVAlignCenter;

                    Excel.Style CellHeaderStyle = oWB.Styles.Add("CellHeaderStyle", Missing.Value);
                    CellHeaderStyle.Font.Name = "Times New Roman";
                    CellHeaderStyle.Font.Bold = true;
                    CellHeaderStyle.Font.Size = 14;
                    CellHeaderStyle.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;
                    CellHeaderStyle.VerticalAlignment = Excel.XlVAlign.xlVAlignCenter;

                    Excel.Style SpecialCellHeaderStyle = oWB.Styles.Add("SpecialCellHeaderStyle", Missing.Value);
                    SpecialCellHeaderStyle.Font.Name = "Times New Roman";
                    SpecialCellHeaderStyle.Font.Bold = true;
                    SpecialCellHeaderStyle.Font.Size = 16;
                    SpecialCellHeaderStyle.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;
                    SpecialCellHeaderStyle.VerticalAlignment = Excel.XlVAlign.xlVAlignCenter;

                    Excel.Style RotationStyle = oWB.Styles.Add("RotationStyle", Missing.Value);
                    RotationStyle.Font.Name = "Times New Roman";
                    RotationStyle.Font.Bold = true;
                    RotationStyle.Font.Size = 16;
                    RotationStyle.Orientation = Excel.XlOrientation.xlVertical;
                    RotationStyle.Interior.Color = System.Drawing.ColorTranslator.ToOle(Color.DarkBlue);
                    RotationStyle.Font.Color = System.Drawing.ColorTranslator.ToOle(Color.White);
                    RotationStyle.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;
                    RotationStyle.VerticalAlignment = Excel.XlVAlign.xlVAlignCenter;
                    RotationStyle.WrapText = true;

                    Excel.Style RotationStyleP = oWB.Styles.Add("RotationStyleP", Missing.Value);
                    RotationStyleP.Font.Name = "Times New Roman";
                    RotationStyleP.Font.Bold = true;
                    RotationStyleP.Font.Size = 11;
                    RotationStyleP.Orientation = Excel.XlOrientation.xlVertical;
                    RotationStyleP.Interior.Color = System.Drawing.ColorTranslator.ToOle(Color.DarkBlue);
                    RotationStyleP.Font.Color = System.Drawing.ColorTranslator.ToOle(Color.White);
                    RotationStyleP.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;
                    RotationStyleP.VerticalAlignment = Excel.XlVAlign.xlVAlignCenter;
                    RotationStyleP.WrapText = true;
                }

                oSheet.Cells[1, 1] = "Chief Minister's Comprehensive Health Insurance Scheme";

                //oSheet.Cells[2, 1] = "Policy Period From " + (ds.Tables[2].Rows.Count > 0 ? Convert.ToDateTime(ds.Tables[2].Rows[0]["FROMDATE"]).ToString("dd-MM-yyyy") : "");
                oSheet.Cells[2, 1] = "Policy Period From 11-01-2012";

                //oSheet.Cells[3, 1] = (ds.Tables[2].Rows.Count > 0 ? Convert.ToString(ds.Tables[2].Rows[0]["PREFIX"]) : "") + "H_Daily Report on Status of " + MISType.Replace("MIS", "").Trim() + " as on " + DateTime.Now.AddDays(-1).ToString("dd-MM-yyyy") + " Reported on " + DateTime.Now.ToString("dd-MM-yyyy");
                oSheet.Cells[3, 1] = "Cumulative Reports on Status of " + MISType.Replace("MIS", "").Trim() + " as on " + DateTime.Now.AddDays(-1).ToString("dd-MM-yyyy") + " Reported on " + DateTime.Now.ToString("dd-MM-yyyy");

                oSheet.Cells[4, 1] = "S.No.";
                oSheet.Cells[4, 2] = "Activity";
                oSheet.Cells[4, 5] = "Cumulative Total";
                oSheet.Cells[4, 5] = "Previous";
                oSheet.Cells[4, 6] = DateTime.Now.AddDays(-1).ToString("dd.MM.yyyy");
                oSheet.Cells[4, 7] = "Cumulative Total";

                if (MISType == "CLAIMS MIS")
                {

                    oSheet.Cells[5, 1] = "1";
                    oSheet.Cells[5, 2] = "Pre-Auth / Approved";
                    oSheet.Cells[5, 4] = "Nos.";
                    oSheet.Cells[6, 4] = "Amt.";

                    oSheet.Cells[5, 5] = ds.Tables[0].Rows[0]["Approved_Previous_No"].ToString();  //Previouse PRE APP No
                    oSheet.Cells[5, 6] = ds.Tables[0].Rows[0]["Approved_Today_No"].ToString(); //Today PRE APP No
                    oSheet.Cells[5, 7] = ds.Tables[0].Rows[0]["Approved_Cumulative_No"].ToString();
                    //oSheet.Cells[5, 7] = Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[0]["Approved_Previous_No"]) + Convert.ToDouble(ds.Tables[0].Rows[0]["Approved_Today_No"])); //Total PRE APP No
                    //oSheet.Cells[5, 5] = ds.Tables[0].Rows[0]["Approved_Today_No"].ToString();


                    oSheet.Cells[6, 5] = ds.Tables[0].Rows[0]["Approved_Previous_Amt"].ToString();  //Previouse PRE APP Amt
                    oSheet.Cells[6, 6] = ds.Tables[0].Rows[0]["Approved_Today_Amt"].ToString(); //Today PRE APP Amt
                    oSheet.Cells[6, 7] = ds.Tables[0].Rows[0]["Approved_Cumulative_Amt"].ToString();
                    //oSheet.Cells[6, 7] = Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[0]["Approved_Previous_Amt"]) + Convert.ToDouble(ds.Tables[0].Rows[0]["Approved_Today_Amt"])); //Total PRE APP Amt
                    //oSheet.Cells[6, 5] = ds.Tables[0].Rows[0]["Approved_Today_Amt"].ToString();


                    oSheet.Cells[7, 1] = "2";
                    oSheet.Cells[7, 3] = "Received";
                    oSheet.Cells[7, 4] = "Nos.";
                    oSheet.Cells[8, 4] = "Preauth Amt.";

                    oSheet.Cells[7, 5] = ds.Tables[1].Rows[0]["Received_Previous_No"].ToString(); //Previouse CLAIM RECEIV No
                    oSheet.Cells[7, 6] = ds.Tables[1].Rows[0]["Received_Today_No"].ToString(); //Today CLAIM RECEIV No
                    oSheet.Cells[7, 7] = ds.Tables[1].Rows[0]["Received_Cumulative_No"].ToString();
                    //oSheet.Cells[7, 7] = Convert.ToString(Convert.ToDouble(ds.Tables[1].Rows[0]["Received_Previous_No"]) + Convert.ToDouble(ds.Tables[1].Rows[0]["Received_Today_No"])); //Total CLAIM RECEIV No
                    //oSheet.Cells[7, 5] = ds.Tables[1].Rows[0]["Received_Today_No"].ToString();


                    oSheet.Cells[8, 5] = ds.Tables[1].Rows[0]["Received_Previous_Amt"].ToString(); //Previouse CLAIM RECEIV Amt
                    oSheet.Cells[8, 6] = ds.Tables[1].Rows[0]["Received_Today_Amt"].ToString(); //Today CLAIM RECEIV Amt
                    oSheet.Cells[8, 7] = ds.Tables[1].Rows[0]["Received_Cumulative_Amt"].ToString();
                    //oSheet.Cells[8, 7] = Convert.ToString(Convert.ToDouble(ds.Tables[1].Rows[0]["Received_Previous_Amt"]) + Convert.ToDouble(ds.Tables[1].Rows[0]["Received_Today_Amt"])); //Total CLAIM RECEIV Amt
                    //oSheet.Cells[8, 5] = ds.Tables[1].Rows[0]["Received_Today_Amt"].ToString();


                    oSheet.Cells[9, 1] = "3";
                    oSheet.Cells[9, 3] = "Approved";
                    oSheet.Cells[9, 4] = "Nos.";
                    oSheet.Cells[10, 4] = "Amt.";

                    oSheet.Cells[9, 5] = ds.Tables[1].Rows[0]["Approved_Previous_No"].ToString(); //Previouse CLAIM App No
                    oSheet.Cells[9, 6] = ds.Tables[1].Rows[0]["Approved_Today_No"].ToString(); //Today CLAIM App No
                    oSheet.Cells[9, 7] = ds.Tables[1].Rows[0]["Approved_Cumulative_No"].ToString();
                    //oSheet.Cells[9, 7] = Convert.ToString(Convert.ToDouble(ds.Tables[1].Rows[0]["Approved_Previous_No"]) + Convert.ToDouble(ds.Tables[1].Rows[0]["Approved_Today_No"])); //Total CLAIM App No
                    //oSheet.Cells[9, 5] = ds.Tables[1].Rows[0]["Approved_Today_No"].ToString();


                    oSheet.Cells[10, 5] = ds.Tables[1].Rows[0]["Approved_Previous_Amt"].ToString(); //Previouse CLAIM App Amt
                    oSheet.Cells[10, 6] = ds.Tables[1].Rows[0]["Approved_Today_Amt"].ToString(); //Today CLAIM App Amt
                    oSheet.Cells[10, 7] = ds.Tables[1].Rows[0]["Approved_Cumulative_Amt"].ToString();
                    //oSheet.Cells[10, 7] = Convert.ToString(Convert.ToDouble(ds.Tables[1].Rows[0]["Approved_Previous_Amt"]) + Convert.ToDouble(ds.Tables[1].Rows[0]["Approved_Today_Amt"])); //Total CLAIM App Amt
                    //oSheet.Cells[10, 5] = ds.Tables[1].Rows[0]["Approved_Today_Amt"].ToString();


                    oSheet.Cells[11, 1] = "4";
                    oSheet.Cells[11, 3] = "Need More Info";
                    oSheet.Cells[11, 4] = "Nos.";

                    oSheet.Cells[11, 5] = ds.Tables[1].Rows[0]["NMI_Previous_No"].ToString();
                    oSheet.Cells[11, 6] = ds.Tables[1].Rows[0]["NMI_Today_No"].ToString();
                    oSheet.Cells[11, 7] = ds.Tables[1].Rows[0]["NMI_Cumulative_No"].ToString();
                    //oSheet.Cells[11, 7] = Convert.ToString(Convert.ToDouble(ds.Tables[1].Rows[0]["NMI_Previous_No"]) + Convert.ToDouble(ds.Tables[1].Rows[0]["NMI_Today_No"]));
                    //oSheet.Cells[11, 5] = ds.Tables[1].Rows[0]["NMI_Today_No"].ToString();


                    oSheet.Cells[12, 1] = "5";
                    oSheet.Cells[12, 3] = "In Process";
                    oSheet.Cells[12, 4] = "Nos.";

                    oSheet.Cells[12, 5] = ds.Tables[1].Rows[0]["InProcess_Previous_No"].ToString();
                    oSheet.Cells[12, 6] = ds.Tables[1].Rows[0]["InProcess_Today_No"].ToString();
                    oSheet.Cells[12, 7] = ds.Tables[1].Rows[0]["InProcess_CumulativeNo"].ToString();
                    //oSheet.Cells[12, 7] = Convert.ToString(Convert.ToDouble(ds.Tables[1].Rows[0]["InProcess_Previous_No"]) + Convert.ToDouble(ds.Tables[1].Rows[0]["InProcess_Today_No"]));
                    //oSheet.Cells[12, 5] = ds.Tables[1].Rows[0]["InProcess_Today_No"].ToString();


                    oSheet.Cells[13, 1] = "6";
                    oSheet.Cells[13, 3] = "Denied";
                    oSheet.Cells[13, 4] = "Nos.";

                    oSheet.Cells[13, 5] = ds.Tables[1].Rows[0]["Denied_Previous_No"].ToString();
                    oSheet.Cells[13, 6] = ds.Tables[1].Rows[0]["Denied_Today_No"].ToString();
                    oSheet.Cells[13, 7] = ds.Tables[1].Rows[0]["Denied_CumulativeNo"].ToString();
                    //oSheet.Cells[13, 7] = Convert.ToString(Convert.ToDouble(ds.Tables[1].Rows[0]["Denied_Previous_No"]) + Convert.ToDouble(ds.Tables[1].Rows[0]["Denied_Today_No"]));
                    //oSheet.Cells[13, 5] = ds.Tables[1].Rows[0]["Denied_Today_No"].ToString();


                    oSheet.Cells[14, 1] = "7";
                    oSheet.Cells[14, 3] = "Paid Out\r\n(Bank Confirmed)";
                    oSheet.Cells[14, 4] = "Nos.";
                    oSheet.Cells[15, 4] = "Amount";

                    oSheet.Cells[14, 5] = ds.Tables[1].Rows[0]["PaidOut_Previous_No"].ToString();
                    oSheet.Cells[14, 6] = ds.Tables[1].Rows[0]["PaidOut_Today_No"].ToString();
                    oSheet.Cells[14, 7] = ds.Tables[1].Rows[0]["PaidOut_Cumulative_No"].ToString();
                    //oSheet.Cells[14, 7] = Convert.ToString(Convert.ToDouble(ds.Tables[1].Rows[0]["PaidOut_Previous_No"]) + Convert.ToDouble(ds.Tables[1].Rows[0]["PaidOut_Today_No"]));
                    //oSheet.Cells[14, 5] = ds.Tables[1].Rows[0]["PaidOut_Today_No"].ToString();


                    oSheet.Cells[15, 5] = ds.Tables[1].Rows[0]["PaidOut_Previous_Amt"].ToString();
                    oSheet.Cells[15, 6] = ds.Tables[1].Rows[0]["PaidOut_Today_Amt"].ToString();
                    oSheet.Cells[15, 7] = ds.Tables[1].Rows[0]["PaidOut_Cumulative_Amt"].ToString();
                    //oSheet.Cells[15, 7] = Convert.ToString(Convert.ToDouble(ds.Tables[1].Rows[0]["PaidOut_Previous_Amt"]) + Convert.ToDouble(ds.Tables[1].Rows[0]["PaidOut_Today_Amt"]));
                    //oSheet.Cells[15, 5] = ds.Tables[1].Rows[0]["PaidOut_Today_Amt"].ToString();


                    oSheet.Cells[7, 2] = " C L A I M S";

                }

                if (MISType == "PREAUTH MIS")
                {
                    oSheet.Cells[5, 1] = "1";
                    oSheet.Cells[5, 3] = "Received";
                    oSheet.Cells[5, 4] = "Nos.";

                    oSheet.Cells[5, 5] = ds.Tables[0].Rows[0]["Received_Previous_No"].ToString(); //Previouse PRE  No
                    oSheet.Cells[5, 6] = ds.Tables[0].Rows[0]["Received_Today_No"].ToString(); //Today PRE  No
                    oSheet.Cells[5, 7] = ds.Tables[0].Rows[0]["Received_Cumulative_No"].ToString();
                    //oSheet.Cells[5, 7] = Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[0]["Received_Previous_No"]) + Convert.ToDouble(ds.Tables[0].Rows[0]["Received_Today_No"])); //Total PRE No
                    //oSheet.Cells[5, 5] = Convert.ToDouble(ds.Tables[0].Rows[0]["Received_Today_No"]);


                    oSheet.Cells[6, 1] = "2";
                    oSheet.Cells[6, 3] = "Approved";
                    oSheet.Cells[6, 4] = "Nos.";
                    oSheet.Cells[7, 4] = "Amt.";

                    oSheet.Cells[6, 5] = ds.Tables[0].Rows[0]["Approved_Previous_No"].ToString(); //Previouse PRE APP No
                    oSheet.Cells[6, 6] = ds.Tables[0].Rows[0]["Approved_Today_No"].ToString(); //Today PRE APP No
                    oSheet.Cells[6, 7] = ds.Tables[0].Rows[0]["Approved_Cumulative_No"].ToString();
                    //oSheet.Cells[6, 7] = Convert.ToDouble(ds.Tables[0].Rows[0]["Approved_Previous_No"]) + Convert.ToDouble(ds.Tables[0].Rows[0]["Approved_Today_No"]); //Total PRE APP No
                    //oSheet.Cells[6, 5] = ds.Tables[0].Rows[0]["Approved_Today_No"].ToString();


                    oSheet.Cells[7, 5] = ds.Tables[0].Rows[0]["Approved_Previous_Amt"].ToString(); //Previouse PRE APP Amt
                    oSheet.Cells[7, 6] = ds.Tables[0].Rows[0]["Approved_Today_Amt"].ToString(); //Today PRE APP Amt
                    oSheet.Cells[7, 7] = ds.Tables[0].Rows[0]["Approved_Cumulative_Amt"].ToString();
                    //oSheet.Cells[7, 7] = Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[0]["Approved_Previous_Amt"]) + Convert.ToDouble(ds.Tables[0].Rows[0]["Approved_Today_Amt"])); //Total PRE APP Amt
                    //oSheet.Cells[7, 5] = ds.Tables[0].Rows[0]["Approved_Today_Amt"].ToString();


                    oSheet.Cells[8, 1] = "3";
                    oSheet.Cells[8, 3] = "Hosp. Rel. Queries";
                    oSheet.Cells[8, 4] = "Nos.";

                    oSheet.Cells[8, 5] = ds.Tables[0].Rows[0]["HospRelQry_Previous_No"].ToString();
                    oSheet.Cells[8, 6] = ds.Tables[0].Rows[0]["HospRelQry_Today_No"].ToString();
                    oSheet.Cells[8, 7] = ds.Tables[0].Rows[0]["HospRelQry_Cumulative_No"].ToString();
                    //oSheet.Cells[8, 7] = Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[0]["HospRelQry_Previous_No"]) + Convert.ToDouble(ds.Tables[0].Rows[0]["HospRelQry_Today_No"]));
                    //oSheet.Cells[8, 5] = ds.Tables[0].Rows[0]["HospRelQry_Today_No"].ToString();


                    oSheet.Cells[9, 1] = "4";
                    oSheet.Cells[9, 3] = "In Process";
                    oSheet.Cells[9, 4] = "Nos.";

                    oSheet.Cells[9, 5] = ds.Tables[0].Rows[0]["InProcess_Previous_No"].ToString();
                    oSheet.Cells[9, 6] = ds.Tables[0].Rows[0]["InProcess_Today_No"].ToString();
                    oSheet.Cells[9, 7] = ds.Tables[0].Rows[0]["InProcess_Cumulative_No"].ToString();
                    //oSheet.Cells[9, 7] = Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[0]["InProcess_Today_No"]) + Convert.ToDouble(ds.Tables[0].Rows[0]["InProcess_Previous_No"]));
                    //oSheet.Cells[9, 5] = ds.Tables[0].Rows[0]["InProcess_Today_No"].ToString();

                    oSheet.Cells[10, 1] = "5";
                    oSheet.Cells[10, 3] = "Cancelled";
                    oSheet.Cells[10, 4] = "Nos.";

                    oSheet.Cells[10, 5] = ds.Tables[0].Rows[0]["Cancelled_Previous_No"].ToString();
                    oSheet.Cells[10, 6] = ds.Tables[0].Rows[0]["Cancelled_Today_No"].ToString();
                    oSheet.Cells[10, 7] = ds.Tables[0].Rows[0]["Cancelled_Cumulative_No"].ToString();
                    //oSheet.Cells[10, 7] = Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[0]["Cancelled_Previous_No"]) + Convert.ToDouble(ds.Tables[0].Rows[0]["Cancelled_Today_No"]));
                    //oSheet.Cells[10, 5] = ds.Tables[0].Rows[0]["Cancelled_Today_No"].ToString();


                    oSheet.Cells[5, 2] = "P R E A U T H";
                }

                oRng = oSheet.get_Range("A1", "A1");
                oRng.ColumnWidth = 10;
                oRng = oSheet.get_Range("B1", "B1");
                oRng.ColumnWidth = 7;
                oRng = oSheet.get_Range("C1", "C1");
                oRng.ColumnWidth = 25;
                oRng = oSheet.get_Range("D1", "D1");
                oRng.ColumnWidth = 15;
                oRng = oSheet.get_Range("E1", "E1");
                oRng.ColumnWidth = 25;
                oRng = oSheet.get_Range("F1", "F1");
                oRng.ColumnWidth = 25;
                oRng = oSheet.get_Range("G1", "G1");
                oRng.ColumnWidth = 25;

                if (MISType == "PREAUTH MIS")
                {
                    oRng = oSheet.get_Range("A1", "G10");
                    //oRng = oSheet.get_Range("A1", "E10");
                    oRng.RowHeight = 35;
                }
                else
                {
                    oRng = oSheet.get_Range("A1", "G15");
                    oRng.RowHeight = 35;
                }

                oRng = oSheet.get_Range("A1", "G1");
                //oRng = oSheet.get_Range("A1", "E1");
                oRng.Merge(Missing.Value);
                oRng.Style = "CMCHISTNHeader";

                oRng = oSheet.get_Range("A2", "G2");
                //oRng = oSheet.get_Range("A2", "E2");
                oRng.Merge(Missing.Value);
                oRng.Style = "PolicyHeader";

                oRng = oSheet.get_Range("A3", "G3");
                //oRng = oSheet.get_Range("A3", "E3");
                oRng.Merge(Missing.Value);
                oRng.Style = "SubPolicyHeader";

                oRng = oSheet.get_Range("A4", "G15");
                oRng.Style = "CellHeaderStyle";

                oRng = oSheet.get_Range("B4", "C4");
                oRng.Merge(Missing.Value);

                if (MISType == "PREAUTH MIS")
                {
                    oRng = oSheet.get_Range("A1", "G10");
                    //oRng = oSheet.get_Range("A1", "E10");
                    oRng.Cells.Borders.LineStyle = Excel.XlLineStyle.xlContinuous;
                    oRng.Cells.Borders.Color = System.Drawing.ColorTranslator.ToOle(Color.Black);
                }
                else
                {
                    oRng = oSheet.get_Range("A1", "G15");
                    //oRng = oSheet.get_Range("A1", "E15");
                    oRng.Cells.Borders.LineStyle = Excel.XlLineStyle.xlContinuous;
                    oRng.Cells.Borders.Color = System.Drawing.ColorTranslator.ToOle(Color.Black);
                }

                if (MISType == "CLAIMS MIS")
                {
                    oRng = oSheet.get_Range("A5", "A6");
                    oRng.Merge(Missing.Value);

                    oRng = oSheet.get_Range("B5", "C6");
                    oRng.Merge(Missing.Value);

                    oRng = oSheet.get_Range("A7", "A8");
                    oRng.Merge(Missing.Value);

                    oRng = oSheet.get_Range("E6", "G6");
                    oRng.Style = "SpecialCellHeaderStyle";

                    oRng = oSheet.get_Range("A9", "A10");
                    oRng.Merge(Missing.Value);

                    oRng = oSheet.get_Range("C7", "C8");
                    oRng.Merge(Missing.Value);

                    oRng = oSheet.get_Range("E8", "G8");
                    oRng.Style = "SpecialCellHeaderStyle";

                    oRng = oSheet.get_Range("C9", "C10");
                    oRng.Merge(Missing.Value);

                    oRng = oSheet.get_Range("E10", "G10");
                    oRng.Style = "SpecialCellHeaderStyle";

                    oRng = oSheet.get_Range("A14", "A15");
                    oRng.Merge(Missing.Value);

                    oRng = oSheet.get_Range("C14", "C15");
                    oRng.Merge(Missing.Value);
                    oRng.WrapText = true;

                    oRng = oSheet.get_Range("E15", "G15");
                    oRng.Style = "SpecialCellHeaderStyle";

                    oRng = oSheet.get_Range("B7", "B15");
                    oRng.Merge(Missing.Value);
                    oRng.Style = "RotationStyle";
                }

                if (MISType == "PREAUTH MIS")
                {
                    oRng = oSheet.get_Range("A6", "A7");
                    oRng.Merge(Missing.Value);

                    oRng = oSheet.get_Range("C6", "C7");
                    oRng.Merge(Missing.Value);

                    oRng = oSheet.get_Range("E7", "G7");
                    oRng.Style = "SpecialCellHeaderStyle";

                    oRng = oSheet.get_Range("B5", "B10");
                    oRng.Merge(Missing.Value);
                    oRng.Style = "RotationStyleP";
                }
            }
            else
            {
                oSheet.Cells[1, 1] = "Chief Minister's Comprehensive Health Insurance Scheme";//schemename;

                oRng = oSheet.get_Range("A1", "F4");
                oRng.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;

                oSheet.Cells[2, 1] = MISType + " SUMMARY AS ON " + DateTime.Now.ToString("dd-MMM-yyyy");
                // oSheet.Cells.MergeArea
                if (MISType == "Hospital & Location MIS")
                {
                    for (int h = 0; h < Sheet3Header.Length; h++)
                    {
                        oSheet.Cells[4, h + 1] = Sheet3Header[h];
                    }
                }

                else if (MISType == "Zone MIS")
                {
                    for (int h = 0; h < Sheet4Header.Length; h++)
                    {
                        oSheet.Cells[4, h + 1] = Sheet4Header[h];
                    }
                }

                else if (MISType == "Package MIS")
                {
                    for (int h = 0; h < Sheet5Header.Length; h++)
                    {
                        oSheet.Cells[4, h + 1] = Sheet5Header[h];
                    }
                }
                else if (MISType == "Consolidated MIS")
                {
                    for (int h = 0; h < Sheet6Header.Length; h++)
                    {
                        oSheet.Cells[4, h + 1] = Sheet6Header[h];
                    }
                }
                else if (MISType == "Mapped Package MIS")
                {
                    for (int h = 0; h < Sheet7Header.Length; h++)
                    {
                        oSheet.Cells[4, h + 1] = Sheet7Header[h];
                    }
                }
                else if (MISType == "Preauth Status MIS")
                {
                    for (int h = 0; h < Sheet8Header.Length; h++)
                    {
                        oSheet.Cells[4, h + 1] = Sheet8Header[h];
                    }
                }
                else if (MISType == "Claims Status MIS")
                {
                    for (int h = 0; h < Sheet9Header.Length; h++)
                    {
                        oSheet.Cells[4, h + 1] = Sheet9Header[h];
                    }
                }
                //details 

                if (MISType == "Hospital & Location MIS")
                {
                    oSheet.get_Range("C5", "J5000").NumberFormat = "@";
                }
                else if (MISType == "Zone MIS")
                {
                    oSheet.get_Range("B5", "K1000").NumberFormat = "@";
                }
                else if (MISType == "Package MIS")
                {
                    oSheet.get_Range("B5", "I5000").NumberFormat = "@";
                }
                else if (MISType == "Mapped Package MIS")
                {
                    oSheet.get_Range("B5", "O5000").NumberFormat = "@";
                }
                else if (MISType == "Preauth Status MIS")
                {
                    oSheet.get_Range("B5", "O5000").NumberFormat = "@";
                }
                else if (MISType == "Claims Status MIS")
                {
                    oSheet.get_Range("B5", "O5000").NumberFormat = "@";
                }
                else
                {
                    oSheet.get_Range("C2", "C1000").NumberFormat = "@";
                    oSheet.get_Range("D2", "D1000").NumberFormat = "@";
                }
                int rowcount = 5;
                DataRow grow;
                int totalcount = dt.Rows.Count;
                int TotalCreateCount = 0;

                int i = 0;
                int irow = 0;


                if (MISType == "Hospital & Location MIS")
                {
                    oSheet.Cells[3, 3] = "Total No. Of PreAuth";
                    oRng = oSheet.get_Range("C3", "D3");
                    oRng.Merge(Missing.Value);
                    oRng.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;
                    oRng.Font.Bold = true;
                    oRng.Interior.Color = System.Drawing.ColorTranslator.ToOle(Color.DarkBlue);
                    oRng.Font.Color = System.Drawing.ColorTranslator.ToOle(Color.White);
                    oRng.ColumnWidth = 15;
                    oRng = oSheet.get_Range("C3", "D5000");
                    oRng.Borders.LineStyle = Excel.XlLineStyle.xlContinuous;
                    oRng.Borders.Color = System.Drawing.ColorTranslator.ToOle(Color.Black);

                    oSheet.Cells[3, 5] = "Total No of PreAuth Approved";
                    oRng = oSheet.get_Range("E3", "F3");
                    oRng.Merge(Missing.Value);
                    oRng.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;
                    oRng.Font.Bold = true;
                    oRng.Interior.Color = System.Drawing.ColorTranslator.ToOle(Color.DarkBlue);
                    oRng.Font.Color = System.Drawing.ColorTranslator.ToOle(Color.White);
                    oRng.ColumnWidth = 15;
                    oRng = oSheet.get_Range("E3", "F5000");
                    oRng.Borders.LineStyle = Excel.XlLineStyle.xlContinuous;
                    oRng.Borders.Color = System.Drawing.ColorTranslator.ToOle(Color.Black);

                    oSheet.Cells[3, 7] = "Total No of Claims";
                    oRng = oSheet.get_Range("G3", "H3");
                    oRng.Merge(Missing.Value);
                    oRng.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;
                    oRng.Font.Bold = true;
                    oRng.Interior.Color = System.Drawing.ColorTranslator.ToOle(Color.DarkBlue);
                    oRng.Font.Color = System.Drawing.ColorTranslator.ToOle(Color.White);
                    oRng.ColumnWidth = 15;
                    oRng = oSheet.get_Range("G3", "H5000");
                    oRng.Borders.LineStyle = Excel.XlLineStyle.xlContinuous;
                    oRng.Borders.Color = System.Drawing.ColorTranslator.ToOle(Color.Black);

                    oSheet.Cells[3, 9] = "Total No of Claims Approved";
                    oRng = oSheet.get_Range("I3", "J3");
                    oRng.Merge(Missing.Value);
                    oRng.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;
                    oRng.Font.Bold = true;
                    oRng.Interior.Color = System.Drawing.ColorTranslator.ToOle(Color.DarkBlue);
                    oRng.Font.Color = System.Drawing.ColorTranslator.ToOle(Color.White);
                    oRng.ColumnWidth = 15;
                    oRng = oSheet.get_Range("I3", "J5000");
                    oRng.Borders.LineStyle = Excel.XlLineStyle.xlContinuous;
                    oRng.Borders.Color = System.Drawing.ColorTranslator.ToOle(Color.Black);

                    oRng = oSheet.get_Range("C4", "J4");
                    oRng.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;
                }

                if (MISType == "Zone MIS")
                {
                    oSheet.Cells[3, 2] = "Total No. Of PreAuth";
                    oRng = oSheet.get_Range("B3", "C3");
                    oRng.Merge(Missing.Value);
                    oRng.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;
                    oRng.Font.Bold = true;
                    oRng.Interior.Color = System.Drawing.ColorTranslator.ToOle(Color.DarkBlue);
                    oRng.Font.Color = System.Drawing.ColorTranslator.ToOle(Color.White);
                    oRng.ColumnWidth = 15;
                    oRng = oSheet.get_Range("B3", "C1000");
                    oRng.Borders.LineStyle = Excel.XlLineStyle.xlContinuous;
                    oRng.Borders.Color = System.Drawing.ColorTranslator.ToOle(Color.Black);

                    oSheet.Cells[3, 4] = "Total No of PreAuth Approved";
                    oRng = oSheet.get_Range("D3", "E3");
                    oRng.Merge(Missing.Value);
                    oRng.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;
                    oRng.Font.Bold = true;
                    oRng.Interior.Color = System.Drawing.ColorTranslator.ToOle(Color.DarkBlue);
                    oRng.Font.Color = System.Drawing.ColorTranslator.ToOle(Color.White);
                    oRng.ColumnWidth = 15;
                    oRng = oSheet.get_Range("D3", "E1000");
                    oRng.Borders.LineStyle = Excel.XlLineStyle.xlContinuous;
                    oRng.Borders.Color = System.Drawing.ColorTranslator.ToOle(Color.Black);

                    oSheet.Cells[3, 6] = "Total No of Claims";
                    oRng = oSheet.get_Range("F3", "G3");
                    oRng.Merge(Missing.Value);
                    oRng.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;
                    oRng.Font.Bold = true;
                    oRng.Interior.Color = System.Drawing.ColorTranslator.ToOle(Color.DarkBlue);
                    oRng.Font.Color = System.Drawing.ColorTranslator.ToOle(Color.White);
                    oRng.ColumnWidth = 15;
                    oRng = oSheet.get_Range("F3", "G1000");
                    oRng.Borders.LineStyle = Excel.XlLineStyle.xlContinuous;
                    oRng.Borders.Color = System.Drawing.ColorTranslator.ToOle(Color.Black);

                    oSheet.Cells[3, 8] = "Total No of Claims Approved";
                    oRng = oSheet.get_Range("H3", "I3");
                    oRng.Merge(Missing.Value);
                    oRng.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;
                    oRng.Font.Bold = true;
                    oRng.Interior.Color = System.Drawing.ColorTranslator.ToOle(Color.DarkBlue);
                    oRng.Font.Color = System.Drawing.ColorTranslator.ToOle(Color.White);
                    oRng.ColumnWidth = 15;
                    oRng = oSheet.get_Range("H3", "I1000");
                    oRng.Borders.LineStyle = Excel.XlLineStyle.xlContinuous;
                    oRng.Borders.Color = System.Drawing.ColorTranslator.ToOle(Color.Black);

                    oSheet.Cells[3, 10] = "Total Claims Approved Amt";
                    oRng = oSheet.get_Range("J3", "K3");
                    oRng.Merge(Missing.Value);
                    oRng.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;
                    oRng.Font.Bold = true;
                    oRng.Interior.Color = System.Drawing.ColorTranslator.ToOle(Color.DarkBlue);
                    oRng.Font.Color = System.Drawing.ColorTranslator.ToOle(Color.White);
                    oRng.ColumnWidth = 15;
                    oRng = oSheet.get_Range("J3", "K1000");
                    oRng.Borders.LineStyle = Excel.XlLineStyle.xlContinuous;
                    oRng.Borders.Color = System.Drawing.ColorTranslator.ToOle(Color.Black);

                    oRng = oSheet.get_Range("B4", "K4");
                    oRng.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;

                }

                if (MISType == "Package MIS")
                {
                    oSheet.Cells[3, 2] = "Total No. Of PreAuth";
                    oRng = oSheet.get_Range("B3", "C3");
                    oRng.Merge(Missing.Value);
                    oRng.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;
                    oRng.Font.Bold = true;
                    oRng.Interior.Color = System.Drawing.ColorTranslator.ToOle(Color.DarkBlue);
                    oRng.Font.Color = System.Drawing.ColorTranslator.ToOle(Color.White);
                    oRng.ColumnWidth = 15;
                    oRng = oSheet.get_Range("B3", "C5000");
                    oRng.Borders.LineStyle = Excel.XlLineStyle.xlContinuous;
                    oRng.Borders.Color = System.Drawing.ColorTranslator.ToOle(Color.Black);

                    oSheet.Cells[3, 4] = "Total No of PreAuth Approved";
                    oRng = oSheet.get_Range("D3", "E3");
                    oRng.Merge(Missing.Value);
                    oRng.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;
                    oRng.Font.Bold = true;
                    oRng.Interior.Color = System.Drawing.ColorTranslator.ToOle(Color.DarkBlue);
                    oRng.Font.Color = System.Drawing.ColorTranslator.ToOle(Color.White);
                    oRng.ColumnWidth = 15;
                    oRng = oSheet.get_Range("D3", "E5000");
                    oRng.Borders.LineStyle = Excel.XlLineStyle.xlContinuous;
                    oRng.Borders.Color = System.Drawing.ColorTranslator.ToOle(Color.Black);

                    oSheet.Cells[3, 6] = "Total No of Claims";
                    oRng = oSheet.get_Range("F3", "G3");
                    oRng.Merge(Missing.Value);
                    oRng.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;
                    oRng.Font.Bold = true;
                    oRng.Interior.Color = System.Drawing.ColorTranslator.ToOle(Color.DarkBlue);
                    oRng.Font.Color = System.Drawing.ColorTranslator.ToOle(Color.White);
                    oRng.ColumnWidth = 15;
                    oRng = oSheet.get_Range("F3", "G5000");
                    oRng.Borders.LineStyle = Excel.XlLineStyle.xlContinuous;
                    oRng.Borders.Color = System.Drawing.ColorTranslator.ToOle(Color.Black);

                    oSheet.Cells[3, 8] = "Total No of Claims Approved";
                    oRng = oSheet.get_Range("H3", "I3");
                    oRng.Merge(Missing.Value);
                    oRng.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;
                    oRng.Font.Bold = true;
                    oRng.Interior.Color = System.Drawing.ColorTranslator.ToOle(Color.DarkBlue);
                    oRng.Font.Color = System.Drawing.ColorTranslator.ToOle(Color.White);
                    oRng.ColumnWidth = 15;
                    oRng = oSheet.get_Range("H3", "I5000");
                    oRng.Borders.LineStyle = Excel.XlLineStyle.xlContinuous;
                    oRng.Borders.Color = System.Drawing.ColorTranslator.ToOle(Color.Black);

                    oRng = oSheet.get_Range("B4", "I4");
                    oRng.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;
                }
                if (MISType == "Mapped Package MIS")
                {
                    oRng = oSheet.get_Range("B4", "O4");
                    oRng.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;
                    oRng.Font.Bold = true;
                    oRng.Interior.Color = System.Drawing.ColorTranslator.ToOle(Color.DarkBlue);
                    oRng.Font.Color = System.Drawing.ColorTranslator.ToOle(Color.White);
                    oRng.ColumnWidth = 10;
                    oRng = oSheet.get_Range("B4", "O5000");
                    oRng.Borders.LineStyle = Excel.XlLineStyle.xlContinuous;
                    oRng.Borders.Color = System.Drawing.ColorTranslator.ToOle(Color.Black);
                }

                if (MISType == "Preauth Status MIS")
                {
                    oRng = oSheet.get_Range("A4", "O4");
                    oRng.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;
                    oRng.Font.Bold = true;
                    oRng.Interior.Color = System.Drawing.ColorTranslator.ToOle(Color.DarkBlue);
                    oRng.Font.Color = System.Drawing.ColorTranslator.ToOle(Color.White);
                    oRng.ColumnWidth = 30;                    

                    oRng = oSheet.get_Range("A4", "O5000");
                    oRng.Borders.LineStyle = Excel.XlLineStyle.xlContinuous;
                    oRng.Borders.Color = System.Drawing.ColorTranslator.ToOle(Color.Black);
                }

                if (MISType == "Claims Status MIS")
                {
                    oRng = oSheet.get_Range("A4", "O4");
                    oRng.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;
                    oRng.Font.Bold = true;
                    oRng.Interior.Color = System.Drawing.ColorTranslator.ToOle(Color.DarkBlue);
                    oRng.Font.Color = System.Drawing.ColorTranslator.ToOle(Color.White);
                    oRng.ColumnWidth = 30;
                    oRng = oSheet.get_Range("A4", "O5000");
                    oRng.Borders.LineStyle = Excel.XlLineStyle.xlContinuous;
                    oRng.Borders.Color = System.Drawing.ColorTranslator.ToOle(Color.Black);
                }

                foreach (DataRow dr in dt.Rows)
                {
                    if (MISType == "Hospital & Location MIS")
                    {
                        oSheet.Cells[rowcount, 1] = dr["HOSPNAME"].ToString();
                        oSheet.Cells[rowcount, 2] = dr["LOC"].ToString();

                        oSheet.Cells[rowcount, 3] = dr["totalpreauth"].ToString();
                        oSheet.Cells[rowcount, 4] = ds.Tables[1].Rows[irow]["totalpreauth"].ToString();

                        oSheet.Cells[rowcount, 5] = dr["totalpreauthAPP"].ToString();
                        oSheet.Cells[rowcount, 6] = ds.Tables[1].Rows[irow]["totalpreauthAPP"].ToString();

                        oSheet.Cells[rowcount, 7] = dr["totalsubmmitclaim"].ToString();
                        oSheet.Cells[rowcount, 8] = ds.Tables[1].Rows[irow]["totalsubmmitclaim"].ToString();

                        oSheet.Cells[rowcount, 9] = dr["totalCLAIMAPP"].ToString();
                        oSheet.Cells[rowcount, 10] = ds.Tables[1].Rows[irow]["totalCLAIMAPP"].ToString();
                    }
                    else if (MISType == "Zone MIS")
                    {
                        oSheet.Cells[rowcount, 1] = dr["TPAZONE1"].ToString();

                        oSheet.Cells[rowcount, 2] = dr["totalpreauth"].ToString();
                        oSheet.Cells[rowcount, 3] = ds.Tables[1].Rows[irow]["totalpreauth"].ToString();

                        oSheet.Cells[rowcount, 4] = dr["totalpreauthAPP"].ToString();
                        oSheet.Cells[rowcount, 5] = ds.Tables[1].Rows[irow]["totalpreauthAPP"].ToString();

                        oSheet.Cells[rowcount, 6] = dr["totalsubmmitclaim"].ToString();
                        oSheet.Cells[rowcount, 7] = ds.Tables[1].Rows[irow]["totalsubmmitclaim"].ToString();

                        oSheet.Cells[rowcount, 8] = dr["totalCLAIMAPP"].ToString();
                        oSheet.Cells[rowcount, 9] = ds.Tables[1].Rows[irow]["totalCLAIMAPP"].ToString();

                        oSheet.Cells[rowcount, 10] = dr["totalCLAIMAPPAMT"].ToString();
                        oSheet.Cells[rowcount, 11] = ds.Tables[1].Rows[irow]["totalCLAIMAPPAMT"].ToString();
                    }

                    else if (MISType == "Package MIS")
                    {
                        oSheet.Cells[rowcount, 1] = dr["PROCEDURE_DESCRIPTION"].ToString();

                        oSheet.Cells[rowcount, 2] = dr["totalpreauth"].ToString();
                        oSheet.Cells[rowcount, 3] = ds.Tables[1].Rows[irow]["totalpreauth"].ToString();

                        oSheet.Cells[rowcount, 4] = dr["totalpreauthAPP"].ToString();
                        oSheet.Cells[rowcount, 5] = ds.Tables[1].Rows[irow]["totalpreauthAPP"].ToString();

                        oSheet.Cells[rowcount, 6] = dr["totalsubmmitclaim"].ToString();
                        oSheet.Cells[rowcount, 7] = ds.Tables[1].Rows[irow]["totalsubmmitclaim"].ToString();

                        oSheet.Cells[rowcount, 8] = dr["totalCLAIMAPP"].ToString();
                        oSheet.Cells[rowcount, 9] = ds.Tables[1].Rows[irow]["totalCLAIMAPP"].ToString();
                    }
                    else if (MISType == "Consolidated MIS")
                    {
                        oSheet.Cells[rowcount, i + 1] = dr["DATE"].ToString();
                        oSheet.Cells[rowcount, i + 2] = dr["refno"].ToString();
                        oSheet.Cells[rowcount, i + 3] = dr["approvereffno"].ToString();
                        oSheet.Cells[rowcount, i + 4] = dr["TOTALAPPAMOUNT"].ToString();
                        oSheet.Cells[rowcount, i + 5] = dr["claimtotalclaim"].ToString();
                        oSheet.Cells[rowcount, i + 6] = dr["claimapprovreffno"].ToString();
                        oSheet.Cells[rowcount, i + 7] = dr["TOTALclaimAPPAMOUNT"].ToString();
                        oSheet.Cells[rowcount, i + 8] = dr["totalpaymentstatus"].ToString();
                        oSheet.Cells[rowcount, i + 9] = dr["totalnetpaybleAmt"].ToString();
                    }
                    else if (MISType == "Mapped Package MIS")
                    {
                        oSheet.Cells[rowcount, 1] = dr["PACKAGE_PRO"].ToString();

                        oSheet.Cells[rowcount, 2] = dr["H_CNT"].ToString();
                        oSheet.Cells[rowcount, 3] = dr["H_AMT"].ToString();

                        oSheet.Cells[rowcount, 4] = dr["2H_CNT"].ToString();
                        oSheet.Cells[rowcount, 5] = dr["2H_AMT"].ToString();

                        oSheet.Cells[rowcount, 6] = dr["3H_CNT"].ToString();
                        oSheet.Cells[rowcount, 7] = dr["3H_AMT"].ToString();

                        oSheet.Cells[rowcount, 8] = dr["4H_CNT"].ToString();
                        oSheet.Cells[rowcount, 9] = dr["4H_AMT"].ToString();

                        oSheet.Cells[rowcount, 10] = dr["5H_CNT"].ToString();
                        oSheet.Cells[rowcount, 11] = dr["5H_AMT"].ToString();

                        oSheet.Cells[rowcount, 12] = dr["6H_CNT"].ToString();
                        oSheet.Cells[rowcount, 13] = dr["6H_AMT"].ToString();

                        oSheet.Cells[rowcount, 14] = dr["7H_CNT"].ToString();
                        oSheet.Cells[rowcount, 15] = dr["7H_AMT"].ToString();
                    }
                    else if (MISType == "Preauth Status MIS")
                    {
                        oSheet.Cells[rowcount, 1] = dr["Ref No"].ToString();
                        oSheet.Cells[rowcount, 2] = dr["Patient TPA ID"].ToString();
                        oSheet.Cells[rowcount, 3] = dr["Card No"].ToString();
                        oSheet.Cells[rowcount, 4] = dr["Payer Zone"].ToString();
                        oSheet.Cells[rowcount, 5] = dr["Patient Name"].ToString();
                        oSheet.Cells[rowcount, 6] = dr["Patient Age"].ToString();
                        oSheet.Cells[rowcount, 7] = dr["Hospital"].ToString();
                        oSheet.Cells[rowcount, 8] = dr["Package/Procedure Name"].ToString();
                        oSheet.Cells[rowcount, 9] = dr["Package/Procedure Rate"].ToString();
                        oSheet.Cells[rowcount, 10] = dr["Admission Date"].ToString();
                        oSheet.Cells[rowcount, 11] = dr["Discharged Date"].ToString();
                        oSheet.Cells[rowcount, 12] = dr["First Submission Time"].ToString();
                        oSheet.Cells[rowcount, 13] = dr["Submission Time"].ToString();
                        oSheet.Cells[rowcount, 14] = dr["Authorized Time"].ToString();
                        oSheet.Cells[rowcount, 15] = dr["Status"].ToString();
                    }
                    else if (MISType == "Claims Status MIS")
                    {
                        oSheet.Cells[rowcount, 1] = dr["Ref No"].ToString();
                        oSheet.Cells[rowcount, 2] = dr["Patient TPA ID"].ToString();
                        oSheet.Cells[rowcount, 3] = dr["Card No"].ToString();
                        oSheet.Cells[rowcount, 4] = dr["Payer Zone"].ToString();
                        oSheet.Cells[rowcount, 5] = dr["Patient Name"].ToString();
                        oSheet.Cells[rowcount, 6] = dr["Patient Age"].ToString();
                        oSheet.Cells[rowcount, 7] = dr["Hospital"].ToString();
                        oSheet.Cells[rowcount, 8] = dr["Package/Procedure Name"].ToString();
                        oSheet.Cells[rowcount, 9] = dr["Package/Procedure Rate"].ToString();
                        oSheet.Cells[rowcount, 10] = dr["Admission Date"].ToString();
                        oSheet.Cells[rowcount, 11] = dr["Discharged Date"].ToString();
                        oSheet.Cells[rowcount, 12] = dr["FIRST_SUBMISSION_TIME"].ToString();
                        oSheet.Cells[rowcount, 13] = dr["Submission Time"].ToString();
                        oSheet.Cells[rowcount, 14] = dr["Authorized Time"].ToString();
                        oSheet.Cells[rowcount, 15] = dr["Status"].ToString();
                    }

                    rowcount++;
                    irow++;
                }



                oSheet.get_Range("A1", "Z1").Font.Bold = true;
                oSheet.get_Range("A2", "Z2").Font.Bold = true;
                oSheet.get_Range("A4", "Z4").Font.Bold = true;
                oSheet.get_Range("A1", "Z1").Font.Size = 15;
                oSheet.get_Range("A2", "Z2").Font.Size = 15;
                oSheet.get_Range("A4", "Z4").Font.Size = 11;
                oSheet.get_Range("A1", "f1").Merge(oSheet.Cells[1, 6]);
                oSheet.get_Range("A2", "f2").Merge(oSheet.Cells[1, 6]);

                if (MISType == "Hospital & Location MIS")
                {
                    oRng = oSheet.get_Range("A2", "B2");
                    oRng.EntireColumn.AutoFit();
                }
                else if (MISType == "Zone MIS")
                {
                    oRng = oSheet.get_Range("A2", "A2");
                    oRng.EntireColumn.AutoFit();
                }
                else if (MISType == "Package MIS")
                {
                    oRng = oSheet.get_Range("A2", "A2");
                    oRng.ColumnWidth = "60";
                }
                else if (MISType == "Mapped Package MIS")
                {
                    oRng = oSheet.get_Range("A2", "A2");
                    oRng.ColumnWidth = "60";
                }
                else if (MISType == "Preauth Status MIS")
                {
                    oRng = oSheet.get_Range("A2", "A2");
                    oRng.EntireColumn.AutoFit();

                    oRng = oSheet.get_Range("A4", "F5000");
                    oRng.EntireColumn.AutoFit();

                    oRng = oSheet.get_Range("G4", "H5000");
                    oRng.ColumnWidth = 60;

                    oRng = oSheet.get_Range("I4", "O5000");
                    oRng.EntireColumn.AutoFit();
                }
                else if (MISType == "Claims Status MIS")
                {
                    oRng = oSheet.get_Range("A2", "A2");
                    oRng.EntireColumn.AutoFit();

                    oRng = oSheet.get_Range("A4", "F5000");
                    oRng.EntireColumn.AutoFit();

                    oRng = oSheet.get_Range("G4", "H5000");
                    oRng.ColumnWidth = 60;

                    oRng = oSheet.get_Range("I4", "O5000");
                    oRng.EntireColumn.AutoFit();
                }
                else
                {
                    oRng = oSheet.get_Range("A2", "Z2");
                    oRng.EntireColumn.AutoFit();
                }
            }

            strFile = MISType + "-" + DateTime.Now.ToString("dd-MMM-yyyy") + "-" + entitycode + ".xls";
            //FilePath = FilePath + strFile;

            string strBody = DataTable2ExcelString(MISType, schemename);

            // Response.AppendHeader("Content-Type", "application/vnd.ms-excel");
            //Response.AppendHeader("Content-disposition", "attachment; filename=SpecialMISReport.xls");
            // Response.Write(strBody);

            oWB.SaveAs(FilePath, Excel.XlFileFormat.xlWorkbookNormal, null, null, false, false, Excel.XlSaveAsAccessMode.xlExclusive, false, false, null, null, null);
            //oWB.SaveCopyAs(EFTFileLoc + strFile);

            System.Runtime.InteropServices.Marshal.ReleaseComObject(oRng);
            System.Runtime.InteropServices.Marshal.ReleaseComObject(oSheet);
            oSheet = null;
            oWB.Close(null, null, null);
            System.Runtime.InteropServices.Marshal.ReleaseComObject(oWB);
            oWB = null;
            oXL.Workbooks.Close();
            oXL.Application.Quit();
            System.Runtime.InteropServices.Marshal.ReleaseComObject(oXL);
            oXL = null;
        }
    }

    private void GovtCreateExcel(DataSet ds, string MISType, string entitycode, string FilePath, string SchemeCode)
    {
        AutoEmailMisAffBAL objAutoEmailMisAffBAL = new AutoEmailMisAffBAL();

        string schemename = objAutoEmailMisAffBAL.GetSchemeName(entitycode, SchemeCode);
        string[] Sheet3Header = null;
        string[] Sheet4Header = null;
        string[] Sheet5Header = null;
        string[] Sheet6Header = null;
        DataTable dt = ds.Tables[0];
        string xlssheetname = "";
        if (FilePath.Length > 3)
        {
            //**********************created and save excell file************//
            Excel.Application oXL;
            Excel._Workbook oWB;
            Excel._Worksheet oSheet;
            Excel.Range oRng;
            //try
            //{
            // oXL = new Excel.Application();
            // oWB = (Excel._Workbook)(oXL.Workbooks.Add(Excel.XlWBATemplate.xlWBATWorksheet));
            if (MISType == "Govt Hospital & Location MIS")
            {

                xlssheetname = "Govt Hospital&LocationMIS";
                Sheet3Header = new string[] { "HOSPITAL NAME", "LOCATION", "Total No of Pre auth", "Total No of Pre auth approved", "Total No of Claims", "Total No of Claims approved" };

            }
            else if (MISType == "Govt Zone MIS")
            {
                xlssheetname = "Govt ZoneMIS";
                Sheet4Header = new string[] { "ZONE", "Total No of Pre auth", "Total No of Pre auth approved", "Total No of Claims", "Total No of Claims approved", "Total Claims approved Amt" };
            }

            else if (MISType == "Govt Package MIS")
            {
                xlssheetname = "Govt PackageMIS";
                Sheet5Header = new string[] { "PACKAGE", "Total No of Pre auth", "Total No of Pre auth approved", "Total No of Claims", "Total No of Claims approved" };
            }
            else if (MISType == "Govt Consolidated MIS")
            {
                xlssheetname = "Govt ConsolidatedMIS";
                Sheet6Header = new string[] { "DATE", "Total No of Pre auth", "Total No of Pre auth approved", "Total No of Pre auth approved Amt", "Total No of Claims", "Total No of Claims approved", "Total Claims approved Amt", "Total No Of Paid Claims", "Total No Of Paid Amt" };
            }

            string strFile = "";
            oXL = new Excel.Application();
            oXL.DisplayAlerts = false;
            if (!File.Exists(FilePath))
            {
                string sheetname = DateTime.Now.ToString("MMM yy");
                oWB = (Excel._Workbook)(oXL.Workbooks.Add(Excel.XlWBATemplate.xlWBATWorksheet));
                oSheet = (Excel._Worksheet)oWB.ActiveSheet;
                oSheet.Name = xlssheetname;
            }
            else
            {
                oWB = oXL.Workbooks.Open(FilePath, 0, false, 5, "", "", false, Microsoft.Office.Interop.Excel.XlPlatform.xlWindows, "", true, false, 0, true, false, false);
                oWB.Sheets.Add(Type.Missing, Type.Missing, 1, Type.Missing);
                oSheet = (Excel._Worksheet)oWB.ActiveSheet;
                oSheet.Name = xlssheetname;
            }
            oSheet.Cells[1, 1] = schemename;
            oSheet.Cells[2, 1] = MISType + " SUMMARY AS ON " + DateTime.Now.ToString("dd-MMM-yyyy");
            // oSheet.Cells.MergeArea
            if (MISType == "Govt Hospital & Location MIS")
            {
                for (int h = 0; h < Sheet3Header.Length; h++)
                {
                    oSheet.Cells[4, h + 1] = Sheet3Header[h];
                }
            }

            else if (MISType == "Govt Zone MIS")
            {
                for (int h = 0; h < Sheet4Header.Length; h++)
                {
                    oSheet.Cells[4, h + 1] = Sheet4Header[h];
                }
            }

            else if (MISType == "Govt Package MIS")
            {
                for (int h = 0; h < Sheet5Header.Length; h++)
                {
                    oSheet.Cells[4, h + 1] = Sheet5Header[h];
                }
            }
            else if (MISType == "Govt Consolidated MIS")
            {
                for (int h = 0; h < Sheet6Header.Length; h++)
                {
                    oSheet.Cells[4, h + 1] = Sheet6Header[h];
                }
            }
            //details 

            oSheet.get_Range("C2", "C1000").NumberFormat = "@";
            oSheet.get_Range("D2", "D1000").NumberFormat = "@";
            int rowcount = 5;
            DataRow grow;
            int totalcount = dt.Rows.Count;
            int TotalCreateCount = 0;

            int i = 0;



            //i = i + 1;

            foreach (DataRow dr in dt.Rows)
            {
                if (MISType == "Govt Hospital & Location MIS")
                {
                    oSheet.Cells[rowcount, i + 1] = dr["HOSPNAME"].ToString();
                    oSheet.Cells[rowcount, i + 2] = dr["LOC"].ToString();
                    oSheet.Cells[rowcount, i + 3] = dr["totalpreauth"].ToString();
                    oSheet.Cells[rowcount, i + 4] = dr["totalpreauthAPP"].ToString();
                    oSheet.Cells[rowcount, i + 5] = dr["totalsubmmitclaim"].ToString();
                    oSheet.Cells[rowcount, i + 6] = dr["totalCLAIMAPP"].ToString();
                }
                else if (MISType == "Govt Zone MIS")
                {
                    oSheet.Cells[rowcount, i + 1] = dr["TPAZONE1"].ToString();
                    oSheet.Cells[rowcount, i + 2] = dr["totalpreauth"].ToString();
                    oSheet.Cells[rowcount, i + 3] = dr["totalpreauthAPP"].ToString();
                    oSheet.Cells[rowcount, i + 4] = dr["totalsubmmitclaim"].ToString();
                    oSheet.Cells[rowcount, i + 5] = dr["totalCLAIMAPP"].ToString();
                    oSheet.Cells[rowcount, i + 6] = dr["totalCLAIMAPPAMT"].ToString();
                }

                else if (MISType == "Govt Package MIS")
                {
                    oSheet.Cells[rowcount, i + 1] = dr["PROCEDURE_DESCRIPTION"].ToString();
                    oSheet.Cells[rowcount, i + 2] = dr["totalpreauth"].ToString();
                    oSheet.Cells[rowcount, i + 3] = dr["totalpreauthAPP"].ToString();
                    oSheet.Cells[rowcount, i + 4] = dr["totalsubmmitclaim"].ToString();
                    oSheet.Cells[rowcount, i + 5] = dr["totalCLAIMAPP"].ToString();
                }
                else if (MISType == " Govt Consolidated MIS")
                {
                    oSheet.Cells[rowcount, i + 1] = dr["DATE"].ToString();
                    oSheet.Cells[rowcount, i + 2] = dr["refno"].ToString();
                    oSheet.Cells[rowcount, i + 3] = dr["approvereffno"].ToString();
                    oSheet.Cells[rowcount, i + 4] = dr["TOTALAPPAMOUNT"].ToString();
                    oSheet.Cells[rowcount, i + 5] = dr["claimtotalclaim"].ToString();
                    oSheet.Cells[rowcount, i + 6] = dr["claimapprovreffno"].ToString();
                    oSheet.Cells[rowcount, i + 7] = dr["TOTALclaimAPPAMOUNT"].ToString();
                    oSheet.Cells[rowcount, i + 8] = dr["totalpaymentstatus"].ToString();
                    oSheet.Cells[rowcount, i + 9] = dr["totalnetpaybleAmt"].ToString();
                }
                rowcount++;
            }

            oSheet.get_Range("A1", "Z1").Font.Bold = true;
            oSheet.get_Range("A2", "Z2").Font.Bold = true;
            oSheet.get_Range("A4", "Z4").Font.Bold = true;
            oSheet.get_Range("A1", "Z1").Font.Size = 15;
            oSheet.get_Range("A2", "Z2").Font.Size = 15;
            oSheet.get_Range("A4", "Z4").Font.Size = 11;
            oSheet.get_Range("A1", "f1").Merge(oSheet.Cells[1, 6]);
            oSheet.get_Range("A2", "f2").Merge(oSheet.Cells[1, 6]);

            oRng = oSheet.get_Range("A2", "Z2");
            oRng.EntireColumn.AutoFit();

            strFile = MISType + "-" + DateTime.Now.ToString("dd-MMM-yyyy") + "-" + entitycode + ".xls";
            //FilePath = FilePath + strFile;

            string strBody = DataTable2ExcelString(MISType, schemename);

            // Response.AppendHeader("Content-Type", "application/vnd.ms-excel");
            //Response.AppendHeader("Content-disposition", "attachment; filename=SpecialMISReport.xls");
            // Response.Write(strBody);

            oWB.SaveAs(FilePath, Excel.XlFileFormat.xlWorkbookNormal, null, null, false, false, Excel.XlSaveAsAccessMode.xlExclusive, false, false, null, null, null);
            //  oWB.SaveCopyAs(EFTFileLoc + strFile);
            System.Runtime.InteropServices.Marshal.ReleaseComObject(oRng);
            System.Runtime.InteropServices.Marshal.ReleaseComObject(oSheet);
            oSheet = null;
            oWB.Close(null, null, null);
            System.Runtime.InteropServices.Marshal.ReleaseComObject(oWB);
            oWB = null;
            oXL.Workbooks.Close();
            oXL.Application.Quit();
            System.Runtime.InteropServices.Marshal.ReleaseComObject(oXL);
            oXL = null;
        }
    }

    public string DataTable2ExcelString(string MISType, string schemename)
    {
        StringBuilder sbTop = new StringBuilder();
        sbTop.Append("<html xmlns:o=\"urn:schemas-microsoft-com:office:office\" xmlns:x=\"urn:schemas-microsoft-com:office:excel\" ");//excel sheet line
        sbTop.Append("<xml><x:ExcelWorkbook><x:ExcelWorksheets><x:ExcelWorksheet><x:Name></x:Name><x:WorksheetOptions>");
        sbTop.Append("<x:ProtectStructure>False</x:ProtectStructure><x:ProtectWindows>False</x:ProtectWindows></x:ExcelWorkbook></xml>");
        sbTop.Append("<![endif]--></head><body><table>");
        string bottom = "</table></body></html>";
        StringBuilder sb = new StringBuilder();
        //Header
        sb.Append("<tr>");

        sb.Append("<td><b>" + schemename + "</b></td>");

        sb.Append("</tr><br/>");
        sb.Append("<tr>");

        sb.Append("<td><b>" + MISType + " SUMMARY AS ON " + DateTime.Now.ToString("dd-MMM-yyyy") + "</b></td>");

        sb.Append("</tr>");

        string SSxml = sbTop.ToString() + sb.ToString() + bottom;
        return SSxml;
    }

    public void ExecDailySummary()
    {
        OleDbCommand cmd = null;
        try
        {
            cmd = new OleDbCommand("USP_UpdateDailySummary", conn);
            cmd.CommandType = CommandType.StoredProcedure;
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
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
        }
    }

    public string PolicyYearExpandedMIS(DateTime PolicyStartDate, DateTime PolicyCloseDate, string MISType, string entitycode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataTable dt = null;
        try
        {
            string strFile = MISType + "-" + PolicyStartDate.ToString("dd-MMM-yyyy") + " To " + PolicyCloseDate.ToString("dd-MMM-yyyy") + "-" + entitycode + ".xls";
            string FilePath = ConfigurationManager.AppSettings["EXPMISFILE"] + "\\" + strFile;
            if (MISType.Equals("PREAUTH"))
            {
                cmd = new OleDbCommand("Usp_PolicyYearExpandedMIS_Preauth", connEXPMIS);
            }
            else if (MISType.Equals("CLAIMS"))
            {
                //cmd = new OleDbCommand("Usp_PolicyYearExpandedMIS_Claims", conn);
                cmd = new OleDbCommand("Usp_PolicyYearExpandedMIS_Claims", connEXPMIS);
            }
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PolicyStartDate", PolicyStartDate);
            cmd.Parameters.AddWithValue("@PolicyCloseDate", PolicyCloseDate);
            //conn.Open();

            //Commented by Raj
            //connEXPMIS.Open();
            adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);

            // ExportToExcel(dt, FilePath);

            HelperBAL o = new HelperBAL();
            string s = o.DataTable2ExcelString(dt);
            //string path = @"E:\AppServ\Example.txt";
            //if (!File.Exists(FilePath))
            //{
            //File.Create(FilePath);

            //Added by Raj on 9-Oct-2013
            if (dt != null)
            {
                dt.Dispose();
            }
            //End

            System.IO.StreamWriter file = new System.IO.StreamWriter(FilePath);
            file.WriteLine(s);
            file.Close();
            //}
            return strFile;

        }
        catch (Exception Ex)
        {
            throw;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (adpt != null) adpt.Dispose();

            //Commented by Raj
            if (connEXPMIS.State != ConnectionState.Closed)
            {
                connEXPMIS.Close();
            }
            if (dt != null) dt.Dispose();
        }
    }

    public static void ExportToExcel(DataTable Tbl, string ExcelFilePath)
    {
        try
        {
            if (Tbl == null || Tbl.Columns.Count == 0)
                throw new Exception("ExportToExcel: Null or empty input table!\n");


            //Excel.Application oXL;
            //Excel._Workbook oWB;
            //Excel._Worksheet oSheet;
            //Excel.Range oRng;

            //oXL = new Excel.Application();
            //oXL.DisplayAlerts = false;
            ////if (!File.Exists(FilePath))
            ////{
            //string sheetname = DateTime.Now.ToString("dd MMM yy");
            //oWB = (Excel._Workbook)(oXL.Workbooks.Add(Excel.XlWBATemplate.xlWBATWorksheet));
            //oSheet = (Excel._Worksheet)oWB.ActiveSheet;
            // load excel, and create a new workbook
            //Excel1.Application excelApp = new Excel1.Application();
            //excelApp.Workbooks.Add(Type.Missing);

            //// single worksheet
            //Excel1._Worksheet workSheet = (Excel1._Worksheet)excelApp.ActiveSheet;

            //// column headings
            //for (int i = 0; i < Tbl.Columns.Count; i++)
            //{
            //    workSheet.Cells[1, (i + 1)] = Tbl.Columns[i].ColumnName;
            //}

            //// rows
            //for (int i = 0; i < Tbl.Rows.Count; i++)
            //{
            //    // to do: format datetime values before printing
            //    for (int j = 0; j < Tbl.Columns.Count; j++)
            //    {
            //        workSheet.Cells[(i + 2), (j + 1)] = Tbl.Rows[i][j];
            //    }
            //}

            //// check fielpath
            //if (ExcelFilePath != null && ExcelFilePath != "")
            //{
            //    try
            //    {
            //        //workSheet.SaveAs(ExcelFilePath);
            //        workSheet.SaveAs(ExcelFilePath, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Microsoft.Office.Interop.Excel.XlSaveAsAccessMode.xlExclusive, Type.Missing, Type.Missing, Type.Missing);
            //        excelApp.Quit();
            //       // MessageBox.Show("Excel file saved!");
            //    }
            //    catch (Exception ex)
            //    {
            //        throw new Exception("ExportToExcel: Excel file could not be saved! Check filepath.\n"
            //            + ex.Message);
            //    }
            //}
            //else    // no filepath is given
            //{
            //    excelApp.Visible = true;
            //}
        }
        catch (Exception ex)
        {
            throw new Exception("ExportToExcel: \n" + ex.Message);
        }
    }


    [WebMethod]
    public DataSet GetNotifiableDiseaseMIS(string entitycode, string SchemeCode, string FilePath, string reportType)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataSet ds = new DataSet();
        DataTable dt = new DataTable();
        try
        {
            cmd = new OleDbCommand("USP_NotifiableDisease_Report", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@entityCode", entitycode);
            cmd.Parameters.AddWithValue("@reportType", reportType);
            cmd.Parameters.AddWithValue("@fromDate", "11/01/2017");
            cmd.Parameters.AddWithValue("@toDate", DateTime.Now.AddDays(-1).ToString("dd/MM/yyyy"));
            cmd.CommandTimeout = 10000;
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(ds);
            //ds.Tables.Add(dt);
            if (FilePath.Length > 3)
            {
                CreateExcelNotifiableDisease(ds, reportType, entitycode, FilePath, SchemeCode);
            }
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
        return ds;
    }

    private void CreateExcelNotifiableDisease(DataSet ds, string MISType, string entitycode, string FilePath, string SchemeCode)
    {
        AutoEmailMisAffBAL objAutoEmailMisAffBAL = new AutoEmailMisAffBAL();

        string schemename = objAutoEmailMisAffBAL.GetSchemeName(entitycode, SchemeCode);
        string[] Sheet3Header = null;
        string[] Sheet4Header = null;
        string[] Sheet5Header = null;
        string[] Sheet6Header = null;
        DataTable dt = ds.Tables[0];
        string xlssheetname = "";
        if (FilePath.Length > 3)
        {
            //**********************created and save excell file************//
            Excel.Application oXL;
            Excel._Workbook oWB;
            Excel._Worksheet oSheet;
            Excel.Range oRng;

            if (MISType.ToUpper() == "PATIENT")
            {
                xlssheetname = "PATIENT";
                Sheet5Header = new string[] { "PATIENT", DateTime.Now.AddDays(-1).ToString("dd-MM-yyyy"), "Cumulative", DateTime.Now.AddDays(-1).ToString("dd-MM-yyyy"), "Cumulative", DateTime.Now.AddDays(-1).ToString("dd-MM-yyyy"), "Cumulative", DateTime.Now.AddDays(-1).ToString("dd-MM-yyyy"), "Cumulative" };
            }
            else if (MISType.ToUpper() == "HOSPITAL")
            {
                xlssheetname = "HOSPITAL";
                Sheet3Header = new string[] { "HOSPITAL NAME", "LOCATION", DateTime.Now.AddDays(-1).ToString("dd-MM-yyyy"), "Cumulative", DateTime.Now.AddDays(-1).ToString("dd-MM-yyyy"), "Cumulative", DateTime.Now.AddDays(-1).ToString("dd-MM-yyyy"), "Cumulative", DateTime.Now.AddDays(-1).ToString("dd-MM-yyyy"), "Cumulative" };
            }
            else if (MISType.ToUpper() == "DISEASE")
            {
                xlssheetname = "DISEASE";
                Sheet4Header = new string[] { "DISEASE", DateTime.Now.AddDays(-1).ToString("dd-MM-yyyy"), "Cumulative", DateTime.Now.AddDays(-1).ToString("dd-MM-yyyy"), "Cumulative", DateTime.Now.AddDays(-1).ToString("dd-MM-yyyy"), "Cumulative", DateTime.Now.AddDays(-1).ToString("dd-MM-yyyy"), "Cumulative", DateTime.Now.AddDays(-1).ToString("dd-MM-yyyy"), "Cumulative" };
            }            
            else
                xlssheetname = MISType;

            string strFile = "";
            oXL = new Excel.Application();
            oXL.DisplayAlerts = false;
            if (!File.Exists(FilePath))
            {
                string sheetname = DateTime.Now.ToString("MMM yy");
                oWB = (Excel._Workbook)(oXL.Workbooks.Add(Excel.XlWBATemplate.xlWBATWorksheet));
                oSheet = (Excel._Worksheet)oWB.ActiveSheet;
                oSheet.Name = xlssheetname;
            }
            else
            {
                oWB = oXL.Workbooks.Open(FilePath, 0, false, 5, "", "", false, Microsoft.Office.Interop.Excel.XlPlatform.xlWindows, "", true, false, 0, true, false, false);
                oWB.Sheets.Add(Type.Missing, Type.Missing, 1, Type.Missing);
                oSheet = (Excel._Worksheet)oWB.ActiveSheet;
                oSheet.Name = xlssheetname;
            }

            oSheet.Cells[1, 1] = "Chief Minister's Comprehensive Health Insurance Scheme";
            oSheet.Cells[2, 1] = "Notifiable Disease Report";
            oSheet.Cells[3, 1] =  MISType.Replace("MIS", "").Trim() +  " wise Cumulative Report as on " + DateTime.Now.AddDays(-1).ToString("dd-MM-yyyy");

            if (MISType.ToUpper() == "PATIENT")
            {
                oSheet.Cells[4, 1] = "S.No.";
                oSheet.Cells[4, 2] = "SUBMIT_DATETIME";
                oSheet.Cells[4, 3] = "NOTIFIABLE_DISEASE";
                oSheet.Cells[4, 4] = "REPORTING_BY";
                oSheet.Cells[4, 5] = "PATIENT_NAME";
                oSheet.Cells[4, 6] = "FATHER_NAME";
                oSheet.Cells[4, 7] = "AGE";
                oSheet.Cells[4, 8] = "DATE_OF_BIRTH";
                oSheet.Cells[4, 9] = "GENDER";
                oSheet.Cells[4, 10] = "PATIENT_VILLAGE";
                oSheet.Cells[4, 11] = "PATIENT_TALUK";
                oSheet.Cells[4, 12] = "PATIENT_DISTRICT";
                oSheet.Cells[4, 13] = "PATIENT_STATE";
                oSheet.Cells[4, 14] = "PATIENT_COUNTRY";
                oSheet.Cells[4, 15] = "PINCODE";
                oSheet.Cells[4, 16] = "ADDRESS";
                oSheet.Cells[4, 17] = "MOBILE";
                oSheet.Cells[4, 18] = "EMAIL";
                oSheet.Cells[4, 19] = "CLINICALDIAGNOSIS";
                oSheet.Cells[4, 20] = "LABINVESTIGATIONS";
                oSheet.Cells[4, 21] = "FINALDIAGNOSIS";
                oSheet.Cells[4, 22] = "DOA_DATE";
                oSheet.Cells[4, 23] = "DOD_DATE";
                oSheet.Cells[4, 24] = "CONDITIONATDISCHARGE";
                oSheet.Cells[4, 25] = "SUBMITTED_BY";
                oSheet.Cells[4, 26] = "REPORT_DATETIME";

                int rowcount = 5;
                int totalcount = dt.Rows.Count;

                foreach (DataRow dr in dt.Rows)
                {
                    oSheet.Cells[rowcount, 1] = rowcount - 4;
                    oSheet.Cells[rowcount, 2] = dr["SUBMIT_DATETIME"].ToString();
                    oSheet.Cells[rowcount, 3] = dr["NOTIFIABLE_DISEASE"].ToString();
                    oSheet.Cells[rowcount, 4] = dr["REPORTING_BY"].ToString();

                    oSheet.Cells[rowcount, 5] = dr["PATIENT_NAME"].ToString();
                    oSheet.Cells[rowcount, 6] = dr["FATHER_NAME"].ToString();
                    oSheet.Cells[rowcount, 7] = dr["AGE"].ToString();
                    oSheet.Cells[rowcount, 8] = dr["DATE_OF_BIRTH"].ToString();
                    oSheet.Cells[rowcount, 9] = dr["GENDER"].ToString();
                    oSheet.Cells[rowcount, 10] = dr["PATIENT_VILLAGE"].ToString();
                    oSheet.Cells[rowcount, 11] = dr["PATIENT_TALUK"].ToString();
                    oSheet.Cells[rowcount, 12] = dr["PATIENT_DISTRICT"].ToString();
                    oSheet.Cells[rowcount, 13] = dr["PATIENT_STATE"].ToString();
                    oSheet.Cells[rowcount, 14] = dr["PATIENT_COUNTRY"].ToString();
                    oSheet.Cells[rowcount, 15] = dr["PINCODE"].ToString();
                    oSheet.Cells[rowcount, 16] = dr["ADDRESS"].ToString();
                    oSheet.Cells[rowcount, 17] = dr["MOBILE"].ToString();
                    oSheet.Cells[rowcount, 18] = dr["EMAIL"].ToString();
                    oSheet.Cells[rowcount, 19] = dr["CLINICALDIAGNOSIS"].ToString();
                    oSheet.Cells[rowcount, 20] = dr["LABINVESTIGATIONS"].ToString();
                    oSheet.Cells[rowcount, 21] = dr["FINALDIAGNOSIS"].ToString();
                    oSheet.Cells[rowcount, 22] = dr["DOA_DATE"].ToString();
                    oSheet.Cells[rowcount, 23] = dr["DOD_DATE"].ToString();
                    oSheet.Cells[rowcount, 24] = dr["CONDITIONATDISCHARGE"].ToString();
                    oSheet.Cells[rowcount, 25] = dr["SUBMITTED_BY"].ToString();
                    oSheet.Cells[rowcount, 26] = dr["REPORT_DATETIME"].ToString();

                    rowcount++;
                }
            }
            else if (MISType.ToUpper() == "HOSPITAL")
            {
                oSheet.Cells[4, 1] = "S.No.";
                oSheet.Cells[4, 2] = "Hospital Code";
                oSheet.Cells[4, 3] = "Hospital Name";
                oSheet.Cells[4, 4] = "Hospital Count from 11-01-2017 " + " to " + DateTime.Now.AddDays(-1).ToString("dd-MM-yyyy");
                oSheet.Cells[4, 5] = "Count on " + DateTime.Now.AddDays(-1).ToString("dd-MM-yyyy"); ;

                int rowcount = 5;
                int totalcount = dt.Rows.Count;

                foreach (DataRow dr in dt.Rows)
                {
                    oSheet.Cells[rowcount, 1] = rowcount - 4;
                    oSheet.Cells[rowcount, 2] = dr["HOSPCODE"].ToString();
                    oSheet.Cells[rowcount, 3] = dr["HOSPNAME"].ToString();
                    oSheet.Cells[rowcount, 4] = dr["Cumulative_PatientEntryCnt"].ToString();
                    oSheet.Cells[rowcount, 5] = dr["YesterDay_PatientEntryCnt"].ToString();

                    rowcount++;
                } 
            }
            else if (MISType.ToUpper() == "DISEASE")
            {
                oSheet.Cells[4, 1] = "S.No.";
                oSheet.Cells[4, 2] = "Disease Name";
                oSheet.Cells[4, 3] = "Disease Count from 11-01-2017 " + " to " + DateTime.Now.AddDays(-1).ToString("dd-MM-yyyy");
                oSheet.Cells[4, 4] = "Count on " + DateTime.Now.AddDays(-1).ToString("dd-MM-yyyy"); ;

                int rowcount = 5;
                int totalcount = dt.Rows.Count;

                foreach (DataRow dr in dt.Rows)
                {
                    oSheet.Cells[rowcount, 1] = rowcount - 4;
                    oSheet.Cells[rowcount, 2] = dr["DiseaseName"].ToString();
                    oSheet.Cells[rowcount, 3] = dr["Cumulative_PatientEntryCnt"].ToString();
                    oSheet.Cells[rowcount, 4] = dr["YesterDay_PatientEntryCnt"].ToString();

                    rowcount++;
                } 
            }            

            oSheet.get_Range("A1", "Z1").Font.Bold = true;
            oSheet.get_Range("A2", "Z2").Font.Bold = true;
            oSheet.get_Range("A4", "Z4").Font.Bold = true;
            oSheet.get_Range("A1", "Z1").Font.Size = 15;
            oSheet.get_Range("A2", "Z2").Font.Size = 15;
            oSheet.get_Range("A4", "Z4").Font.Size = 11;
            oSheet.get_Range("A1", "f1").Merge(oSheet.Cells[1, 6]);
            oSheet.get_Range("A2", "f2").Merge(oSheet.Cells[1, 6]);
            oSheet.get_Range("A3", "f3").Merge(oSheet.Cells[1, 6]);            

            oRng = oSheet.get_Range("A4", "Z4");
            oRng.EntireColumn.AutoFit();

            strFile = MISType + "-" + DateTime.Now.ToString("dd-MMM-yyyy") + "-" + entitycode + ".xls";

            string strBody = DataTable2ExcelString(MISType, schemename);

            oWB.SaveAs(FilePath, Excel.XlFileFormat.xlWorkbookNormal, null, null, false, false, Excel.XlSaveAsAccessMode.xlExclusive, false, false, null, null, null);
            System.Runtime.InteropServices.Marshal.ReleaseComObject(oRng);
            System.Runtime.InteropServices.Marshal.ReleaseComObject(oSheet);
            oSheet = null;
            oWB.Close(null, null, null);
            System.Runtime.InteropServices.Marshal.ReleaseComObject(oWB);
            oWB = null;
            oXL.Workbooks.Close();
            oXL.Application.Quit();
            System.Runtime.InteropServices.Marshal.ReleaseComObject(oXL);
            oXL = null;
        }
    }

    [WebMethod]
    public DataSet GetAutoMIS(string entitycode, string SchemeCode, string FilePath)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataSet ds = new DataSet();
        DataTable dt = new DataTable();
        DataSet ds1 = new DataSet();
        try
        {
            cmd = new OleDbCommand("dbo.USP_T_18193_AutoAatMIS", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = 10000;
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(ds1);

            //ds.Tables.Add(dt);
            if (FilePath.Length > 3 && ds1.Tables[0].Rows.Count > 0)
            {
                ds.Tables.Add(ds1.Tables[0].Copy());
                CreateExcelAatMis(ds, "AAT Hospital MIS", entitycode, FilePath, SchemeCode);

                ds = new DataSet();
                ds.Tables.Add(ds1.Tables[1].Copy());
                CreateExcelAatMis(ds, "AAT District MIS", entitycode, FilePath, SchemeCode);
            }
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
        return ds;
    }

    private void CreateExcelAatMis(DataSet ds, string MISType, string entitycode, string FilePath, string SchemeCode)
    {
        AutoEmailMisAffBAL objAutoEmailMisAffBAL = new AutoEmailMisAffBAL();

        string schemename = objAutoEmailMisAffBAL.GetSchemeName(entitycode, SchemeCode);
        DataTable dt = ds.Tables[0];
        string xlssheetname = "";
        if (FilePath.Length > 3)
        {
            //**********************created and save excell file************//
            Excel.Application oXL;
            Excel._Workbook oWB;
            Excel._Worksheet oSheet;
            Excel.Range oRng;
           

            xlssheetname = MISType;

            string strFile = "";
            oXL = new Excel.Application();
            oXL.DisplayAlerts = false;
            if (!File.Exists(FilePath))
            {
                string sheetname = DateTime.Now.ToString("MMM yy");
                oWB = (Excel._Workbook)(oXL.Workbooks.Add(Excel.XlWBATemplate.xlWBATWorksheet));
                oSheet = (Excel._Worksheet)oWB.ActiveSheet;
                oSheet.Name = xlssheetname;
            }
            else
            {
                oWB = oXL.Workbooks.Open(FilePath, 0, false, 5, "", "", false, Microsoft.Office.Interop.Excel.XlPlatform.xlWindows, "", true, false, 0, true, false, false);
                oWB.Sheets.Add(Type.Missing, Type.Missing, 1, Type.Missing);
                oSheet = (Excel._Worksheet)oWB.ActiveSheet;
                oSheet.Name = xlssheetname;
            }
            oRng = oSheet.get_Range("A1", "F4");

            if(MISType  == "AAT Hospital MIS")
            {
                oSheet.Cells[1, 1] = "Chief Minister's Comprehensive Health Insurance Scheme";

                oRng = oSheet.get_Range("A1", "F4");
                oRng.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;

                oSheet.Cells[2, 1] = "";
                oSheet.Cells[3, 1] = "AAT GH Report from 06-05-2017 to " + DateTime.Now.ToString("dd-MM-yyyy");

                oSheet.Cells[4, 1] = "S.No.";
                oSheet.Cells[4, 2] = "Hospital Name";
                oSheet.Cells[4, 3] = "District";
                oSheet.Cells[4, 4] = "Male";
                oSheet.Cells[4, 5] = "Female";
                oSheet.Cells[4, 6] = "Total";

                int rowcount = 5;
                int totalcount = dt.Rows.Count;

                foreach (DataRow dr in dt.Rows)
                {
                    oSheet.Cells[rowcount, 1] = rowcount - 4;
                    oSheet.Cells[rowcount, 2] = dr["HospitalName"].ToString();
                    oSheet.Cells[rowcount, 3] = dr["District"].ToString();
                    oSheet.Cells[rowcount, 4] = dr["Male"].ToString();
                    oSheet.Cells[rowcount, 5] = dr["Female"].ToString();
                    oSheet.Cells[rowcount, 6] = dr["Total"].ToString();

                    rowcount++;
                }

                oSheet.get_Range("A" + rowcount, "C" + rowcount).Merge(oSheet.Cells[1, 3]);
                oSheet.get_Range("A" + rowcount, "C" + rowcount).Font.Bold = true;
                oSheet.get_Range("A" + rowcount, "C" + rowcount).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;
                oSheet.Cells[rowcount, 1] = "Total";

                oSheet.Cells[rowcount, 4] = "=SUM(D5:D" + (rowcount-1) + ")";
                oSheet.Cells[rowcount, 5] = "=SUM(E5:E" + (rowcount - 1) + ")";
                oSheet.Cells[rowcount, 6] = "=SUM(F5:F" + (rowcount - 1) + ")";  

                oSheet.get_Range("A1", "Z1").Font.Bold = true;
                oSheet.get_Range("A2", "Z2").Font.Bold = true;
                oSheet.get_Range("A4", "Z4").Font.Bold = true;
                oSheet.get_Range("A1", "Z1").Font.Size = 11;
                oSheet.get_Range("A2", "Z2").Font.Size = 11;
                oSheet.get_Range("A4", "Z4").Font.Size = 11;
                oSheet.get_Range("A1", "f1").Merge(oSheet.Cells[1, 6]);
                oSheet.get_Range("A2", "f2").Merge(oSheet.Cells[1, 6]);
                oSheet.get_Range("A3", "f3").Merge(oSheet.Cells[1, 6]);


                oRng = oSheet.get_Range("A4", "F4");
                oRng.EntireColumn.AutoFit();

            }
            else if (MISType == "AAT District MIS")
            {
                oSheet.Cells[1, 1] = "Chief Minister's Comprehensive Health Insurance Scheme";

                oRng = oSheet.get_Range("A1", "G4");
                oRng.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;

                oSheet.Cells[2, 1] = "";
                oSheet.Cells[3, 1] = "AAT GH Report from 06-05-2017 to " + DateTime.Now.ToString("dd-MM-yyyy");

                oSheet.Cells[4, 1] = "S.No.";
                oSheet.Cells[4, 2] = "District";
                oSheet.Cells[4, 3] = "No of AAT Center";
                oSheet.Cells[4, 4] = "Male";
                oSheet.Cells[4, 5] = "Female";
                oSheet.Cells[4, 6] = "Total";
                oSheet.Cells[4, 7] = "Per AAT Center";

                int rowcount = 5;
                int totalcount = dt.Rows.Count;

                foreach (DataRow dr in dt.Rows)
                {
                    oSheet.Cells[rowcount, 1] = rowcount - 4;

                    oSheet.Cells[rowcount, 2] = dr["District"].ToString();
                    oSheet.Cells[rowcount, 3] = dr["HospitalCount"].ToString();
                    oSheet.Cells[rowcount, 4] = dr["Male"].ToString();
                    oSheet.Cells[rowcount, 5] = dr["Female"].ToString();
                    oSheet.Cells[rowcount, 6] = dr["Total"].ToString();
                    oSheet.Cells[rowcount, 7] = dr["AATCount"].ToString();

                    rowcount++;
                }

                oSheet.get_Range("A" + rowcount, "B" + rowcount).Merge(oSheet.Cells[1, 2]);
                oSheet.get_Range("A" + rowcount, "B" + rowcount).Font.Bold = true;
                oSheet.get_Range("A" + rowcount, "B" + rowcount).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;
                oSheet.Cells[rowcount, 1] = "Total";

                oSheet.Cells[rowcount, 3] = "=SUM(C5:C" + (rowcount - 1) + ")";
                oSheet.Cells[rowcount, 4] = "=SUM(D5:D" + (rowcount - 1) + ")";
                oSheet.Cells[rowcount, 5] = "=SUM(E5:E" + (rowcount - 1) + ")";
                oSheet.Cells[rowcount, 6] = "=SUM(F5:F" + (rowcount - 1) + ")";
                oSheet.Cells[rowcount, 7] = "=SUM(G6:G" + (rowcount - 1) + ")";

                oSheet.get_Range("A1", "Z1").Font.Bold = true;
                oSheet.get_Range("A2", "Z2").Font.Bold = true;
                oSheet.get_Range("A4", "Z4").Font.Bold = true;
                oSheet.get_Range("A1", "Z1").Font.Size = 11;
                oSheet.get_Range("A2", "Z2").Font.Size = 11;
                oSheet.get_Range("A4", "Z4").Font.Size = 11;
                oSheet.get_Range("A1", "G1").Merge(oSheet.Cells[1, 7]);
                oSheet.get_Range("A2", "G2").Merge(oSheet.Cells[1, 7]);
                oSheet.get_Range("A3", "G3").Merge(oSheet.Cells[1, 7]);


                oRng = oSheet.get_Range("A4", "G4");
                oRng.EntireColumn.AutoFit();
            }

            strFile = MISType + "-" + DateTime.Now.ToString("dd-MMM-yyyy") + "-" + entitycode + ".xls";
            string strBody = DataTable2ExcelString(MISType, schemename);
            oWB.SaveAs(FilePath, Excel.XlFileFormat.xlWorkbookNormal, null, null, false, false, Excel.XlSaveAsAccessMode.xlExclusive, false, false, null, null, null);

            System.Runtime.InteropServices.Marshal.ReleaseComObject(oRng);
            System.Runtime.InteropServices.Marshal.ReleaseComObject(oSheet);
            oSheet = null;
            oWB.Close(null, null, null);
            System.Runtime.InteropServices.Marshal.ReleaseComObject(oWB);
            oWB = null;
            oXL.Workbooks.Close();
            oXL.Application.Quit();
            System.Runtime.InteropServices.Marshal.ReleaseComObject(oXL);
            oXL = null;
        }
    }


    [WebMethod]
    public DataSet GetMappedPackageMIS(string entitycode, string SchemeCode, string FilePath, string strQuery)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataSet ds = new DataSet();
        DataTable dt = new DataTable();
        try
        {
            cmd = new OleDbCommand("USP_T_18193_AutoMIS_MAPPED_PROCEDURE", connEXPMIS);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = 10000;
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(ds);
                       

            ds.Tables.Add(dt);
            if (FilePath.Length > 3)
            {
                CreateExcel(ds, "Mapped Package MIS", entitycode, FilePath, SchemeCode);
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (adpt != null) adpt.Dispose();
            if (connEXPMIS.State != ConnectionState.Closed)
            {
                connEXPMIS.Close();
            }
        }
        return ds;
    }

    [WebMethod]
    public DataSet GetNeedMoreInfo_Denided_cases(string entitycode, string SchemeCode, string FilePath, string strQuery)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataSet ds = new DataSet();
        DataTable dt = new DataTable();
        DataSet ds1 = new DataSet();
        try
        {
            cmd = new OleDbCommand("USP_T_18193_AutoMIS_NMI_DENIED_CASES", connEXPMIS);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = 10000;
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(ds1);
            
            if (FilePath.Length > 3)
            {
                ds.Tables.Add(ds1.Tables[0].Copy());
                CreateExcel(ds, "Preauth Status MIS", entitycode, FilePath, SchemeCode);

                ds = new DataSet();
                ds.Tables.Add(ds1.Tables[1].Copy());
                CreateExcel(ds, "Claims Status MIS", entitycode, FilePath, SchemeCode);    
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (adpt != null) adpt.Dispose();
            if (connEXPMIS.State != ConnectionState.Closed)
            {
                connEXPMIS.Close();
            }
        }
        return ds;
    }
    #endregion

    #region "PMJAY"
    [WebMethod]
    public DataSet GetPmjayReponseMIS(string entitycode, string SchemeCode, string FilePath)
    {
        SqlCommand cmd = null;
        SqlDataAdapter adpt = null;
        DataSet ds = new DataSet();
        DataTable dt = new DataTable();
        DataSet ds1 = new DataSet();
        try
        {
            cmd = new SqlCommand("USP_PMJAYSERVICE_RESPONSE", connPmjay);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ENTITYCODE", entitycode);
            cmd.CommandTimeout = 10000;
            adpt = new SqlDataAdapter(cmd);
            adpt.Fill(ds1);

            if (FilePath.Length > 3 && ds1.Tables[0].Rows.Count > 0)
            {
                ds.Tables.Add(ds1.Tables[0].Copy());
                CreateExcelPmjayReponseMis(ds, "PMJAY Reponse", entitycode, FilePath, SchemeCode);
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (adpt != null) adpt.Dispose();
            if (connPmjay.State != ConnectionState.Closed)
            {
                connPmjay.Close();
            }
        }
        return ds;
    }

    private void CreateExcelPmjayReponseMis(DataSet ds, string MISType, string entitycode, string FilePath, string SchemeCode)
    {
        AutoEmailMisAffBAL objAutoEmailMisAffBAL = new AutoEmailMisAffBAL();

        string schemename = objAutoEmailMisAffBAL.GetSchemeName(entitycode, SchemeCode);
        DataTable dt = ds.Tables[0];
        string xlssheetname = "";
        if (FilePath.Length > 3)
        {
            //**********************created and save excell file************//
            Excel.Application oXL;
            Excel._Workbook oWB;
            Excel._Worksheet oSheet;
            Excel.Range oRng;


            xlssheetname = MISType;

            string strFile = "";
            oXL = new Excel.Application();
            oXL.DisplayAlerts = false;
            if (!File.Exists(FilePath))
            {
                string sheetname = DateTime.Now.ToString("MMM yy");
                oWB = (Excel._Workbook)(oXL.Workbooks.Add(Excel.XlWBATemplate.xlWBATWorksheet));
                oSheet = (Excel._Worksheet)oWB.ActiveSheet;
                oSheet.Name = xlssheetname;
            }
            else
            {
                oWB = oXL.Workbooks.Open(FilePath, 0, false, 5, "", "", false, Microsoft.Office.Interop.Excel.XlPlatform.xlWindows, "", true, false, 0, true, false, false);
                oWB.Sheets.Add(Type.Missing, Type.Missing, 1, Type.Missing);
                oSheet = (Excel._Worksheet)oWB.ActiveSheet;
                oSheet.Name = xlssheetname;
            }
            oRng = oSheet.get_Range("A1", "F4");

            if (MISType == "PMJAY Reponse")
            {
                oSheet.Cells[1, 1] = "Chief Minister's Comprehensive Health Insurance Scheme";

                oRng = oSheet.get_Range("A1", "F4");
                oRng.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;

                oSheet.Cells[2, 1] = "";
                oSheet.Cells[3, 1] = "PMJAY Reponse Report as on " + DateTime.Now.ToString("dd-MM-yyyy");

                oSheet.Cells[4, 1] = "S.No.";
                oSheet.Cells[4, 2] = "RESPONSE";
                oSheet.Cells[4, 3] = "PREAUTH";
                oSheet.Cells[4, 4] = "CLAIMS";
                oSheet.Cells[4, 5] = "EPAYMENT";

                int rowcount = 5;
                int totalcount = dt.Rows.Count;

                foreach (DataRow dr in dt.Rows)
                {
                    oSheet.Cells[rowcount, 1] = rowcount - 4;
                    oSheet.Cells[rowcount, 2] = dr["RESPONSE"].ToString();
                    oSheet.Cells[rowcount, 3] = dr["PREAUTH"].ToString();
                    oSheet.Cells[rowcount, 4] = dr["CLAIMS"].ToString();
                    oSheet.Cells[rowcount, 5] = dr["EPAYMENT"].ToString();

                    rowcount++;
                }

                oSheet.get_Range("A" + rowcount, "B" + rowcount).Merge(oSheet.Cells[1, 2]);
                oSheet.get_Range("A" + rowcount, "B" + rowcount).Font.Bold = true;
                oSheet.get_Range("A" + rowcount, "B" + rowcount).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;
                oSheet.Cells[rowcount, 1] = "Total";

                oSheet.Cells[rowcount, 3] = "=SUM(C5:C" + (rowcount - 1) + ")";
                oSheet.Cells[rowcount, 4] = "=SUM(D5:D" + (rowcount - 1) + ")";
                oSheet.Cells[rowcount, 5] = "=SUM(E5:E" + (rowcount - 1) + ")";

                oSheet.get_Range("A1", "Z1").Font.Bold = true;
                oSheet.get_Range("A2", "Z2").Font.Bold = true;
                oSheet.get_Range("A4", "Z4").Font.Bold = true;
                oSheet.get_Range("A1", "Z1").Font.Size = 11;
                oSheet.get_Range("A2", "Z2").Font.Size = 11;
                oSheet.get_Range("A4", "Z4").Font.Size = 11;
                oSheet.get_Range("A1", "f1").Merge(oSheet.Cells[1, 5]);
                oSheet.get_Range("A2", "f2").Merge(oSheet.Cells[1, 5]);
                oSheet.get_Range("A3", "f3").Merge(oSheet.Cells[1, 5]);


                oRng = oSheet.get_Range("A4", "F4");
                oRng.EntireColumn.AutoFit();

            }           

            strFile = MISType + "-" + DateTime.Now.ToString("dd-MMM-yyyy") + "-" + entitycode + ".xls";
            string strBody = DataTable2ExcelString(MISType, schemename);
            oWB.SaveAs(FilePath, Excel.XlFileFormat.xlWorkbookNormal, null, null, false, false, Excel.XlSaveAsAccessMode.xlExclusive, false, false, null, null, null);

            System.Runtime.InteropServices.Marshal.ReleaseComObject(oRng);
            System.Runtime.InteropServices.Marshal.ReleaseComObject(oSheet);
            oSheet = null;
            oWB.Close(null, null, null);
            System.Runtime.InteropServices.Marshal.ReleaseComObject(oWB);
            oWB = null;
            oXL.Workbooks.Close();
            oXL.Application.Quit();
            System.Runtime.InteropServices.Marshal.ReleaseComObject(oXL);
            oXL = null;
        }
    }
    #endregion
}
