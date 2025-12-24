using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Text;
using System.IO;
using ICSharpCode.SharpZipLib.Zip;
using System.Data.OleDb;

public partial class LabSync_AutoExpandMIS : System.Web.UI.Page
{
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
   
    protected void Page_Load(object sender, EventArgs e)
    {
        string Entitycode = "";
        Service ObjConsolidateMIS = new Service();
        DataTable Schemedt = new DataTable();
        DataSet ExpandMISDt = new DataSet();     
        DataTable ReportDT = new DataTable();
        DateTime SchemeStartDate = new DateTime();
        DateTime ToDate = new DateTime();
        string schemeid = "116935";
        string Reportpath = "";
        string ReportZippath = "";
        string ReportType = "";
        string ReportpathType = "";
        try
        {
            Schemedt = GetSchemeDetails(schemeid);
            if (Schemedt.Rows.Count > 0)
            {
                SchemeStartDate = Convert.ToDateTime(Schemedt.Rows[0]["FROMDATE"].ToString());
                Entitycode = Schemedt.Rows[0]["ENTITYCODE"].ToString();
            }
            ReportDT = GetReportTypeDetails(Entitycode, schemeid);
            if (ReportDT.Rows.Count > 0)
            {
                foreach (DataRow dr in ReportDT.Rows)
                {
                    SchemeStartDate = Convert.ToDateTime(Schemedt.Rows[0]["FROMDATE"].ToString());
                    ToDate = Convert.ToDateTime(Schemedt.Rows[0]["FROMDATE"].ToString());
                    ReportType = dr["REPORTTYPE"].ToString();
                    Reportpath = dr["REPORTFILEPATH"].ToString();
                    ReportZippath = dr["REPORTFILEZIPPATH"].ToString();
                    int period = Convert.ToInt16(dr["REPORTPERIOD"].ToString());
                    int monthsApart = (DateTime.Now.Month - ToDate.Month);
                    Math.Abs(monthsApart);
                    int period1 = monthsApart / period;
                    for (int i = 0; i < period1; i++)
                    {
                        if (SchemeStartDate == ToDate)
                        {
                        }
                        else
                        {
                            SchemeStartDate = ToDate.AddDays(1);
                        }
                        ToDate = ToDate.AddMonths(period);
                        if (ToDate > DateTime.Now)
                        {
                            ToDate.AddDays(-1);
                        }
                        ExpandMISDt = GetPreAuthFSTMIS(Entitycode, ReportType, SchemeStartDate, ToDate);
                        ReportpathType = ReportType + "_" + i;
                        ExpandMIS(ExpandMISDt, ReportpathType, Reportpath);
                        InsertAutoExpandMISGenrateTrail(ReportType, Entitycode, SchemeStartDate, ToDate);
                    }
                }
            }
            StartZip(Reportpath, ReportZippath);

        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be network problem !!" + ex.ToString();
        }
        finally
        {
            Response.Write("<script>window.open('','_self');window.close()</script>");
        }
    }



    private void ExpandMIS(DataSet ds, string ReportType,string Reportpath)
    {
        string foldername = DateTime.Now.ToString("dd-MMM-yyyy");
        if (!Directory.Exists(Reportpath + "\\" + foldername))
        {
            Directory.CreateDirectory(Reportpath + "\\" + foldername);
        }
        string XlsFilename = ReportType + "_" + DateTime.Now.AddDays(-1).ToString("dd-MMM-yyyy") + ".xls";
        string path = Reportpath + "\\" + foldername + "\\" + XlsFilename; 
        DataTable oDt = new DataTable();
        oDt = ds.Tables[0].Copy();

        string[] filePaths = Directory.GetFiles(Reportpath + "\\" + foldername + "\\");
            if (filePaths.Length > 0)
            {
                foreach (string filePath in filePaths)
                {
                    if (filePath.Contains(path))
                    {
                        File.Delete(filePath);
                    }
                }
            }
            StreamWriter excelWriter = new StreamWriter(path, false);            
            string tab = "";
            string tab1 = "";
            foreach (DataTable table in ds.Tables)
            {
                foreach (DataColumn column in table.Columns)
                {
                    excelWriter.Write(tab1 + column.ColumnName);
                    tab1 = "\t";
                }
            }
            tab = "\n";
            foreach (DataRow dr in ds.Tables[0].Rows)
            {
                for (int i = 0; i < ds.Tables[0].Columns.Count; i++)
                {
                    excelWriter.Write(tab + dr[i].ToString());
                    tab = "\t";
                }
                tab = "\n";
            }
            excelWriter.Close();
    }

    private void StartZip(string Reportpath, string ReportZippath)
    {
       string foldername = DateTime.Now.ToString("dd-MMM-yyyy");
       string FilesPath = Reportpath + "\\" + foldername + "\\";
       string[] filenames = Directory.GetFiles(FilesPath);       
       int TrimLength = (Directory.GetParent(FilesPath)).ToString().Length;

       if (!Directory.Exists(ReportZippath + "\\" + foldername))
        {
            Directory.CreateDirectory(ReportZippath + "\\" + foldername);
        }
        if (File.Exists(ReportZippath + "\\" + foldername))
        {
            File.Delete(ReportZippath + "\\" + foldername);
        }
        // path which the zip file built in
       
        ZipOutputStream s = null;
        foreach (string filename in filenames)
        {
            string[] strFile = filename.Split('\\');
            string[] strfilename = strFile[4].ToString().Split('.');
            string ZipName = strfilename[0].ToString().Replace('_', '-');
            s = new ZipOutputStream(File.Create(ReportZippath + "\\" + foldername + "\\" + ZipName + ".zip"));
            FileStream fs = File.OpenRead(filename);
            byte[] buffer = new byte[fs.Length];
            fs.Read(buffer, 0, buffer.Length);

            ZipEntry entry = new ZipEntry(strFile[4].ToString());
            s.PutNextEntry(entry);
            s.Write(buffer, 0, buffer.Length);
            fs.Close();
            s.SetLevel(5);
            s.Finish();
            s.Close();
        }
       
    }

    public DataSet GetPreAuthFSTMIS(string entitycode, string ReportType, DateTime SchemeStartDate, DateTime ToDate)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        string sql = "";  
        DataSet ds = new DataSet();
        try
        {
            if (ReportType.Equals("PreAuth_FST"))
            {
                sql = "SELECT dateorder,refno,pr_name,pr_sex,PR_AGE,TPAZONE,hospname,hospadd,city,TREATDOCTOR ,PATIENTID,ip_opno,MEMBCATEGORY,PR_INSCOMP,pr_corp,EMPLOYER_VILLAGE ,EMPLOYER_TALUK ,EMPLOYER_DISTRICT,pr_polno,PR_TPAID,POLTYPE,PREM_RECIEPTNO,pr_add,village,district,FAMILYCARDTYPE,familytype,agentname,EMPLOYEENAME ,RELATION ,EMP_OCCUPATION ,adate,ddate,ROOMTYPE,(CONVERT(VARCHAR,cast(fstsubtime as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,CAST( fstsubtime as datetime),100),7)) fstsubtime,datetime,(CONVERT(VARCHAR,cast(AUTHORIZEDTIME as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,CAST( AUTHORIZEDTIME as datetime),100),7)) AUTHORIZEDTIME,TIMEDIFF,STATUS,TATI,hospcode,ADAILMENT,PDIAGNOSIS1,ProposedLineTreatment,PACKAGE_PRO,PACKAGE_RATE,billamt,TOTALAPPAMOUNT,APPROVEDBY [Approved By],CMO_STATUS [CMO Status],CMO_BY [CMO ID],REMARKS,REFERAL_TYPE [Referal Type] ,REFERRER_ID [Referal ID],DATE_OF_REFERAL [Referal Date],REMARKS,DRAFT_CREATION_TIME,VID,CLAIM_REMARKS FROM(SELECT g.*,h.hospadd,h.city ,z.agentcode,z.agentname FROM( SELECT c.*,d.fstsubtime fstsubtime FROM (SELECT x.district,x.FAMILYCARDTYPE,x.village,x.familytype,a.refno,a.PR_TPAID,pr_name,pr_sex,mc.INSCOMPNAME PR_INSCOMP,PR_AGE,hospname,hospcode ,TPAZONE,pr_corp,adate,DDATE,CONVERT(VARCHAR,DATETIME_NEW,103)+' '+ RIGHT(CONVERT(VARCHAR,DATETIME_NEW,100),7) DATETIME ,AUTHORIZEDTIME, CONVERT(varchar(6),DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 60), 2)timediff,(ROUND(CAST(( CAST(authorizedtime as DATETIME)-CAST(DATETIME_NEW AS DATETIME)) AS INT )*1440,3)) timediff1,'' timediff2,preauthstatus status, DATETIME_NEW dateorder ,CONVERT(DATETIME,authorizedtime,101) dateorder1,'' VALID_TIME,'' TAT_V,CONVERT(varchar(6),DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 60), 2) TATI,TOTALAPPAMOUNT,pr_polno,pr_poltype poltype,treatmentcost billamt,pr_add,TPACODE,ip_opno,PDIAGNOSIS1,(CASE WHEN CHARINDEX('Years',pr_age,1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1)='3' THEN '0' + REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1) ='0' THEN '0' END END END)agegroup,SUBSTRING(A.RELATION,CAST(CHARINDEX(A.RELATION,'|')AS int)+1,30) RELATION ,C.ROOMTYPE ,C.ROOMRENT ,x.MEMBCATEGORY ,x.PREM_RECIEPTNO ,x.EMP_OCCUPATION ,x.EMPLOYER_VILLAGE ,x.EMPLOYER_TALUK ,x.EMPLOYER_DISTRICT , ((CASE d.INVESTIGATION when NULL then '' else 'Investigations: ' + d.INVESTIGATION + '; ' end)  +  (CASE d.INTENSIVECARE when NULL then '' else 'Intensive Care: ' + d.INTENSIVECARE + '; ' end)   +   (CASE d.MEDICALMANGEMENT when NULL then '' else 'Medical Management: ' + d.MEDICALMANGEMENT + '; ' end) + (CASE d.SURGICALMANAGEMENT when NULL then '' ELSE 'Surgical Management: ' + d.SURGICALMANAGEMENT + '; ' end )   +  (CASE d.PROPOSEDOTHERS when NULL then '' else 'Other Treatments: ' + d.PROPOSEDOTHERS + ';' end) ) ProposedLineTreatment, b.REMARKS,c.PACKAGE_PRO,c.PACKAGE_RATE ,a.EMPLOYEENAME ,d.ADAILMENT ,c.TREATDOCTOR ,c.PATIENTID,b.APPROVEDBY  ,x.CMO_STATUS,x.CMO_BY ,a.REFERAL_TYPE ,a.REFERRER_ID  ,CONVERT(VARCHAR ,a.DATE_OF_REFERAL ,103)DATE_OF_REFERAL,b.CLAIM_REMARKS,convert(VARCHAR, CAST(  PD.SUBMIT_DATE AS DATETIME),103)+' '+RIGHT(convert(VARCHAR, CAST(  PD.SUBMIT_DATE AS DATETIME),100),7) DRAFT_CREATION_TIME,CG.VID  FROM PATIENTINFODETAILS a LEFT OUTER JOIN MASTERINSURANCECOMPANY mc ON(mc.INSCOMPCODE=a.PR_INSCOMP) ,TPADETAILS b LEFT OUTER JOIN PREAUTH_DRAFT PD ON b.REFNO=PD.REFNO LEFT OUTER JOIN (SELECT X.REFNO,x.VID FROM CGHS_PREAUTH_VALID X WHERE HID=(SELECT MAX(HID)HID FROM CGHS_PREAUTH_VALID where REFNO=x.REFNO)) CG ON b.REFNO=CG.REFNO,HOSPDETAILS c,PATIENTMEDIDETAIL d LEFT OUTER JOIN PPN_PATADDINFO x ON(d.refno=x.refno) WHERE  a.refno=b.refno AND a.refno=c.refno  AND a.refno=d.refno AND a.tpacode=? AND a.refno IS NOT NULL )c LEFT OUTER JOIN(SELECT refno,DATETIME1  fstsubtime FROM HISTORYTABLE WHERE historyid='1')d ON(c.refno=d.refno))g LEFT OUTER JOIN(SELECT hospcode,(CAST(hno as varchar) + ' ' + CAST(street as varchar) + ' ' + CAST(loc as varchar) + ' ' + CAST(areacode as varchar))hospadd,LOC city FROM MASTERHOSPITAL)h ON (g.hospcode=h.hospcode) LEFT OUTER JOIN PAYER_MEMBDEMOGRAPHIC z ON (z.memberid=g.PR_TPAID)  WHERE refno IS NOT NULL  and CAST(fstsubtime AS DATETIME) between CONVERT(DATE,?,103) and CONVERT(DATE,?,103)   )r1  ORDER BY dateorder DESC";
            }
            if (ReportType.Equals("Claims_FST"))
            {
                sql = "SELECT  dateorder,refno,pr_name,pr_sex,PR_AGE,TPAZONE,hospname,hospadd,city,TREATDOCTOR ,PATIENTID , ip_opno,MEMBCATEGORY,PR_INSCOMP,pr_corp,EMPLOYER_VILLAGE ,EMPLOYER_TALUK ,EMPLOYER_DISTRICT,pr_polno,PR_TPAID,POLTYPE,PREM_RECIEPTNO,pr_add,village,district,FAMILYCARDTYPE,familytype,agentname,EMPLOYEENAME ,RELATION ,EMP_OCCUPATION ,adate,ddate,ROOMTYPE,(CONVERT(VARCHAR,cast(fstsubtime as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,CAST( fstsubtime as datetime),100),7)) fstsubtime,datetime,(CONVERT(VARCHAR,cast(AUTHORIZEDTIME as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,CAST( AUTHORIZEDTIME as datetime),100),7)) AUTHORIZEDTIME,TIMEDIFF,STATUS,TATI,hospcode,ADAILMENT ,PDIAGNOSIS1,ProposedLineTreatment,PACKAGE_PRO,PACKAGE_RATE,PREAUTHAMT,billamt,BILLTOT,APVR_AMT,(CASE CMO_AMT when NULL then NULL else (CMO_AMT - APVR_AMT) end ) CMODIFF_AMT,CMO_AMT,(CASE CLAIMHEAD_AMT when NULL then NULL else (CLAIMHEAD_AMT - APVR_AMT) end )CLAIMHEADDIFF_AMT,CLAIMHEAD_AMT,TOTALAPPAMOUNT ,  DELAYSTARTRANGE ,PENALTY ,(TOTALAPPAMOUNT * (PENALTY / 100)) PENALTYAMT  ,(TOTALAPPAMOUNT - (TOTALAPPAMOUNT * (PENALTY / 100))) NETPAYAMT,APVR_BY [Approved By],CMO_STATUS [CMO Status],CMO_BY [CMO ID],CLAIMHEAD_STATUS [ClaimsHead Status],CLAIMHEAD_BY [ClaimsHead ID],REMARKS,DRAFT_CREATION_TIME,VID,CLAIM_REMARKS FROM (SELECT k.*, g.*,h.hospadd,h.city,''fstsubtime,z.agentcode,z.agentname FROM  (SELECT ex.APVR_AMT,ex.CMO_AMT,ex.CLAIMHEAD_AMT,x.district,x.FAMILYCARDTYPE,x.village,x.familytype,a.refno,a.PR_TPAID,pr_name,mc.INSCOMPNAME PR_INSCOMP,pr_sex,PR_AGE,hospname,hospcode,TPAZONE,pr_corp,adate,DDATE,CONVERT(VARCHAR,ch.CLAIMSUBTIME,103)+' '+RIGHT(CONVERT(VARCHAR,ch.CLAIMSUBTIME,100),7) DATETIME ,e.CLAIMPROTIME AUTHORIZEDTIME,CONVERT(varchar(6),DATEDIFF(second,ch.CLAIMSUBTIME,e.CLAIMPROTIME)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,ch.CLAIMSUBTIME,e.CLAIMPROTIME) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,ch.CLAIMSUBTIME,e.CLAIMPROTIME) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,ch.CLAIMSUBTIME,e.CLAIMPROTIME) % 60), 2) timediff,(ROUND(CAST(( CAST(e.CLAIMPROTIME as DATETIME)-CAST(ch.CLAIMSUBTIME AS DATETIME)) AS INT )*1440,3)) timediff1,round(CAST(( CAST(e.CLAIMPROTIME as DATETIME)-CAST(ch.CLAIMSUBTIME AS DATETIME)) AS INT),0) timediff2,e.CLAIMSTATUS status, ch.CLAIMSUBTIME dateorder,e.CLAIMPROTIME dateorder1,'' VALID_TIME,'' TAT_V,CONVERT(varchar(6),DATEDIFF(second,ch.CLAIMSUBTIME,CONVERT(DATETIME,b.DISCHARGEDATE,103))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,ch.CLAIMSUBTIME,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,ch.CLAIMSUBTIME,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,ch.CLAIMSUBTIME,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 60), 2) TATI,e.CLAIMAPPAMOUNT TOTALAPPAMOUNT,pr_polno,pr_poltype poltype,TOTALAPPAMOUNT Preauthamt,'' billamt,pr_add,TPACODE,ip_opno,PDIAGNOSIS1,(CASE WHEN CHARINDEX('Years',pr_age,1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1)='3' THEN '0' + REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1) ='0' THEN '0' END END END)agegroup ,SUBSTRING(A.RELATION,CHARINDEX('|',A.RELATION)+1,30) RELATION ,C.ROOMTYPE ,C.ROOMRENT ,x.MEMBCATEGORY ,x.PREM_RECIEPTNO ,x.EMP_OCCUPATION ,x.EMPLOYER_VILLAGE ,x.EMPLOYER_TALUK ,x.EMPLOYER_DISTRICT, ((CASE d.INVESTIGATION when NULL then '' else 'Investigations: ' + d.INVESTIGATION + '; ' end)  +  (CASE d.INTENSIVECARE when NULL then '' else 'Intensive Care: ' + d.INTENSIVECARE + '; ' end)   +   (CASE d.MEDICALMANGEMENT when NULL then '' else 'Medical Management: ' + d.MEDICALMANGEMENT + '; ' end) + (CASE d.SURGICALMANAGEMENT when NULL then '' ELSE 'Surgical Management: ' + d.SURGICALMANAGEMENT + '; ' end )   +  (CASE d.PROPOSEDOTHERS when NULL then '' else 'Other Treatments: ' + d.PROPOSEDOTHERS + ';' end) ) ProposedLineTreatment,e.REMARKS,c.PACKAGE_PRO,c.PACKAGE_RATE ,a.EMPLOYEENAME ,d.ADAILMENT ,c.TREATDOCTOR ,c.PATIENTID,ex.BILLTOT,ex.APVR_BY,ex.CMO_STATUS ,ex.CMO_BY,ex.CLAIMHEAD_BY,ex.CLAIMHEAD_STATUS,e.CLAIM_REMARKS,convert(VARCHAR, CAST(  PD.SUBMIT_DATE AS DATETIME),103)+' '+RIGHT(convert(VARCHAR, CAST(  PD.SUBMIT_DATE AS DATETIME),100),7) DRAFT_CREATION_TIME,CG.VID FROM PATIENTINFODETAILS a LEFT OUTER JOIN MASTERINSURANCECOMPANY mc ON(mc.INSCOMPCODE=a.PR_INSCOMP) left outer join CLAIMSHISTORYTABLE ch on(a.REFNO=ch.REFNO and HISTORYID='1') ,TPADETAILS e LEFT OUTER JOIN PREAUTH_DRAFT PD ON e.REFNO=PD.REFNO LEFT OUTER JOIN (SELECT X.REFNO,x.VID FROM CGHS_CLAIM_VALID X WHERE HID=(SELECT MAX(HID)HID FROM CGHS_CLAIM_VALID where REFNO=x.REFNO)) CG ON e.REFNO=CG.REFNO,HOSPDETAILS c,EXTENDED_CLAIMS ex,TPACLAIMSINFO b,PATIENTMEDIDETAIL d LEFT OUTER JOIN PPN_PATADDINFO x ON(d.refno=x.refno)  WHERE  a.refno=b.refno AND a.refno=c.refno  AND a.refno=e.refno AND a.refno=d.refno AND a.refno=ex.refno AND c.CLAIM_HIST_TABLE_SZ=ex.HID AND TPACODE=?    and CAST(ch.CLAIMSUBTIME AS DATETIME) between CONVERT(DATE,?,103) and CONVERT(DATE,?,103) )g  LEFT OUTER JOIN(SELECT hospcode,(CAST(hno as varchar) + ' ' + CAST(street as varchar) + ' ' + CAST(loc as varchar) + ' ' + CAST(areacode as varchar))hospadd,LOC city FROM MASTERHOSPITAL)h ON (g.hospcode=h.hospcode) LEFT OUTER JOIN PAYER_MEMBDEMOGRAPHIC z ON (z.memberid=g.PR_TPAID)  LEFT OUTER JOIN( SELECT * FROM(  select   p.DELAYSTARTRANGE DELAYSTARTRANGE,CAST(p.PENALTY as int)PENALTY,q.DEL NEXT_TS_START from(select  b.DELAYSTARTRANGE,b.ENTITYCODE,b.POLICYID,b.PENALTY,b.rank,ROW_NUMBER()over(order by b.rank) row from(SELECT  DELAYSTARTRANGE ,ENTITYCODE,POLICYID,PENALTY,RANK() OVER (ORDER BY DELAYSTARTRANGE) rank  FROM MASTERPENALTY)b)p,(select  a.DEL,a.ENTITYCODE,a.POLICYID,a.PENALTY,a.rank ,ROW_NUMBER()over(order by a.rank) row from(SELECT  DELAYSTARTRANGE DEL,ENTITYCODE,POLICYID,PENALTY,RANK() OVER (ORDER BY DELAYSTARTRANGE) rank,row_number() OVER (ORDER BY DELAYSTARTRANGE)row1   FROM MASTERPENALTY)a where a.row1>1 )q where p.row =q.row and p.ENTITYCODE=? AND p.POLICYID='0' )r)k ON  (k.DELAYSTARTRANGE < CAST( 0 as int)+ 1)  WHERE refno IS NOT NULL  )ss ORDER BY dateorder DESC";
            }
            if (ReportType.Equals("PreAuth_AT"))
            {
                sql = "SELECT dateorder,refno,pr_name,pr_sex,PR_AGE,TPAZONE,hospname,hospadd,city,TREATDOCTOR ,PATIENTID,ip_opno,MEMBCATEGORY,PR_INSCOMP,pr_corp,EMPLOYER_VILLAGE ,EMPLOYER_TALUK ,EMPLOYER_DISTRICT,pr_polno,PR_TPAID,POLTYPE,PREM_RECIEPTNO,pr_add,village,district,FAMILYCARDTYPE,familytype,agentname,EMPLOYEENAME ,RELATION ,EMP_OCCUPATION ,adate,ddate,ROOMTYPE,(CONVERT(VARCHAR,cast(fstsubtime as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,CAST( fstsubtime as datetime),100),7)) fstsubtime,datetime,(CONVERT(VARCHAR,cast(AUTHORIZEDTIME as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,CAST( AUTHORIZEDTIME as datetime),100),7)) AUTHORIZEDTIME,TIMEDIFF,STATUS,TATI,hospcode,ADAILMENT,PDIAGNOSIS1,ProposedLineTreatment,PACKAGE_PRO,PACKAGE_RATE,billamt,TOTALAPPAMOUNT,APPROVEDBY [Approved By],CMO_STATUS [CMO Status],CMO_BY [CMO ID],REMARKS,REFERAL_TYPE [Referal Type] ,REFERRER_ID [Referal ID],DATE_OF_REFERAL [Referal Date],DRAFT_CREATION_TIME,VID,CLAIM_REMARKS FROM (SELECT g.*,h.hospadd,h.city ,z.agentcode,z.agentname FROM ( SELECT c.*,d.fstsubtime fstsubtime FROM  (SELECT x.district,x.FAMILYCARDTYPE,x.village,x.familytype,a.refno,a.PR_TPAID,pr_name,pr_sex,mc.INSCOMPNAME PR_INSCOMP,PR_AGE,hospname,hospcode ,TPAZONE,pr_corp,adate,DDATE,CONVERT(VARCHAR,DATETIME_NEW,103)+' '+ RIGHT(CONVERT(VARCHAR,DATETIME_NEW,100),7) DATETIME ,AUTHORIZEDTIME, CONVERT(varchar(6),DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 60), 2)timediff,(ROUND(CAST(( CAST(authorizedtime as DATETIME)-CAST(DATETIME_NEW AS DATETIME)) AS INT )*1440,3)) timediff1,'' timediff2,preauthstatus status, DATETIME_NEW dateorder ,CONVERT(DATETIME,authorizedtime,101) dateorder1,'' VALID_TIME,'' TAT_V,CONVERT(varchar(6),DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 60), 2) TATI,TOTALAPPAMOUNT,pr_polno,pr_poltype poltype,treatmentcost billamt,pr_add,TPACODE,ip_opno,PDIAGNOSIS1,(CASE WHEN CHARINDEX('Years',pr_age,1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1)='3' THEN '0' + REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1) ='0' THEN '0' END END END)agegroup,SUBSTRING(A.RELATION,CAST(CHARINDEX(A.RELATION,'|')AS int)+1,30) RELATION ,C.ROOMTYPE ,C.ROOMRENT ,x.MEMBCATEGORY ,x.PREM_RECIEPTNO ,x.EMP_OCCUPATION ,x.EMPLOYER_VILLAGE ,x.EMPLOYER_TALUK ,x.EMPLOYER_DISTRICT , ((CASE d.INVESTIGATION when NULL then '' else 'Investigations: ' + d.INVESTIGATION + '; ' end)  +  (CASE d.INTENSIVECARE when NULL then '' else 'Intensive Care: ' + d.INTENSIVECARE + '; ' end)   +   (CASE d.MEDICALMANGEMENT when NULL then '' else 'Medical Management: ' + d.MEDICALMANGEMENT + '; ' end) + (CASE d.SURGICALMANAGEMENT when NULL then '' ELSE 'Surgical Management: ' + d.SURGICALMANAGEMENT + '; ' end )   +  (CASE d.PROPOSEDOTHERS when NULL then '' else 'Other Treatments: ' + d.PROPOSEDOTHERS + ';' end) ) ProposedLineTreatment, b.REMARKS,c.PACKAGE_PRO,c.PACKAGE_RATE ,a.EMPLOYEENAME ,d.ADAILMENT ,c.TREATDOCTOR ,c.PATIENTID,b.APPROVEDBY  ,x.CMO_STATUS,x.CMO_BY ,a.REFERAL_TYPE ,a.REFERRER_ID  ,CONVERT(VARCHAR ,a.DATE_OF_REFERAL ,103)DATE_OF_REFERAL ,B.CLAIM_REMARKS,convert(VARCHAR, CAST(  PD.SUBMIT_DATE AS DATETIME),103)+' '+RIGHT(convert(VARCHAR, CAST(  PD.SUBMIT_DATE AS DATETIME),100),7) DRAFT_CREATION_TIME,CG.VID FROM PATIENTINFODETAILS a LEFT OUTER JOIN MASTERINSURANCECOMPANY mc ON(mc.INSCOMPCODE=a.PR_INSCOMP) ,TPADETAILS b LEFT OUTER JOIN PREAUTH_DRAFT PD ON b.REFNO=PD.REFNO LEFT OUTER JOIN (SELECT X.REFNO,x.VID FROM CGHS_PREAUTH_VALID X WHERE HID=(SELECT MAX(HID)HID FROM CGHS_PREAUTH_VALID where REFNO=x.REFNO)) CG ON b.REFNO=CG.REFNO,HOSPDETAILS c,PATIENTMEDIDETAIL d LEFT OUTER JOIN PPN_PATADDINFO x ON(d.refno=x.refno) WHERE  a.refno=b.refno AND a.refno=c.refno  AND a.refno=d.refno AND a.tpacode=?  and CAST(authorizedtime AS DATETIME) between CONVERT(DATE,?,103) and CONVERT(DATE,?,103)   AND a.refno IS NOT NULL )c LEFT OUTER JOIN(SELECT refno,DATETIME1  fstsubtime FROM HISTORYTABLE WHERE historyid='1')d ON(c.refno=d.refno))g LEFT OUTER JOIN(SELECT hospcode,(CAST(hno as varchar) + ' ' + CAST(street as varchar) + ' ' + CAST(loc as varchar) + ' ' + CAST(areacode as varchar))hospadd,LOC city FROM MASTERHOSPITAL)h ON (g.hospcode=h.hospcode) LEFT OUTER JOIN PAYER_MEMBDEMOGRAPHIC z ON (z.memberid=g.PR_TPAID)  WHERE refno IS NOT NULL   )r1  ORDER BY dateorder DESC";
            }
            if (ReportType.Equals("Claims_AT"))
            {
                sql = "SELECT  dateorder,refno,pr_name,pr_sex,PR_AGE,TPAZONE,hospname,hospadd,city,TREATDOCTOR ,PATIENTID , ip_opno,MEMBCATEGORY,PR_INSCOMP,pr_corp,EMPLOYER_VILLAGE ,EMPLOYER_TALUK ,EMPLOYER_DISTRICT,pr_polno,PR_TPAID,POLTYPE,PREM_RECIEPTNO,pr_add,village,district,FAMILYCARDTYPE,familytype,agentname,EMPLOYEENAME ,RELATION ,EMP_OCCUPATION ,adate,ddate,ROOMTYPE,(CONVERT(VARCHAR,cast(fstsubtime as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,CAST( fstsubtime as datetime),100),7)) fstsubtime,datetime,(CONVERT(VARCHAR,cast(AUTHORIZEDTIME as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,CAST( AUTHORIZEDTIME as datetime),100),7)) AUTHORIZEDTIME,TIMEDIFF,STATUS,TATI,hospcode,ADAILMENT ,PDIAGNOSIS1,ProposedLineTreatment,PACKAGE_PRO,PACKAGE_RATE,PREAUTHAMT,billamt,BILLTOT,APVR_AMT,(CASE CMO_AMT when NULL then NULL else (CMO_AMT - APVR_AMT) end ) CMODIFF_AMT,CMO_AMT,(CASE CLAIMHEAD_AMT when NULL then NULL else (CLAIMHEAD_AMT - APVR_AMT) end )CLAIMHEADDIFF_AMT,CLAIMHEAD_AMT,TOTALAPPAMOUNT ,  DELAYSTARTRANGE ,PENALTY ,(TOTALAPPAMOUNT * (PENALTY / 100)) PENALTYAMT  ,(TOTALAPPAMOUNT - (TOTALAPPAMOUNT * (PENALTY / 100))) NETPAYAMT,APVR_BY [Approved By],CMO_STATUS [CMO Status],CMO_BY [CMO ID],CLAIMHEAD_STATUS [ClaimsHead Status],CLAIMHEAD_BY [Claimhead ID],REMARKS,DRAFT_CREATION_TIME,VID,CLAIM_REMARKS FROM (SELECT k.*, g.*,h.hospadd,h.city,''fstsubtime,z.agentcode,z.agentname FROM ( SELECT ex.APVR_AMT,ex.CMO_AMT,ex.CLAIMHEAD_AMT,x.district,x.FAMILYCARDTYPE,x.village,x.familytype,a.refno,a.PR_TPAID,pr_name,mc.INSCOMPNAME PR_INSCOMP,pr_sex,PR_AGE,hospname,hospcode,TPAZONE,pr_corp,adate,DDATE,CONVERT(VARCHAR,CLAIMSUBTIME,103)+' '+RIGHT(CONVERT(VARCHAR,CLAIMSUBTIME,100),7) DATETIME ,claimprotime AUTHORIZEDTIME,CONVERT(varchar(6),DATEDIFF(second,claimsubtime,claimprotime)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,claimsubtime,claimprotime) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,claimsubtime,claimprotime) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,claimsubtime,claimprotime) % 60), 2) timediff,(ROUND(CAST(( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME)) AS INT )*1440,3)) timediff1,round(CAST(( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME)) AS INT),0)                                       timediff2,claimstatus status, claimsubtime dateorder,claimprotime dateorder1,'' VALID_TIME,'' TAT_V,CONVERT(varchar(6),DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 60), 2)                    TATI,CLAIMAPPAMOUNT TOTALAPPAMOUNT,pr_polno,pr_poltype poltype,TOTALAPPAMOUNT Preauthamt,'' billamt,pr_add,TPACODE,ip_opno,PDIAGNOSIS1,(CASE WHEN CHARINDEX('Years',pr_age,1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1)='3' THEN '0' + REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1) ='0' THEN '0' END END END)agegroup ,SUBSTRING(A.RELATION,CHARINDEX('|',A.RELATION)+1,30) RELATION ,C.ROOMTYPE ,C.ROOMRENT ,x.MEMBCATEGORY ,x.PREM_RECIEPTNO ,x.EMP_OCCUPATION ,x.EMPLOYER_VILLAGE ,x.EMPLOYER_TALUK ,x.EMPLOYER_DISTRICT, ((CASE d.INVESTIGATION when NULL then '' else 'Investigations: ' + d.INVESTIGATION + '; ' end)  +  (CASE d.INTENSIVECARE when NULL then '' else 'Intensive Care: ' + d.INTENSIVECARE + '; ' end)   +   (CASE d.MEDICALMANGEMENT when NULL then '' else 'Medical Management: ' + d.MEDICALMANGEMENT + '; ' end) + (CASE d.SURGICALMANAGEMENT when NULL then '' ELSE 'Surgical Management: ' + d.SURGICALMANAGEMENT + '; ' end )   +  (CASE d.PROPOSEDOTHERS when NULL then '' else 'Other Treatments: ' + d.PROPOSEDOTHERS + ';' end) ) ProposedLineTreatment,e.REMARKS,c.PACKAGE_PRO,c.PACKAGE_RATE ,a.EMPLOYEENAME ,d.ADAILMENT ,c.TREATDOCTOR ,c.PATIENTID,ex.BILLTOT,ex.APVR_BY,a.REFERAL_TYPE,a.REFERRER_ID,a.DATE_OF_REFERAL,ex.CMO_STATUS,ex.CMO_BY,ex.CLAIMHEAD_STATUS,ex.CLAIMHEAD_BY,e.CLAIM_REMARKS,convert(VARCHAR, CAST(  PD.SUBMIT_DATE AS DATETIME),103)+' '+RIGHT(convert(VARCHAR, CAST(  PD.SUBMIT_DATE AS DATETIME),100),7) DRAFT_CREATION_TIME,CG.VID FROM PATIENTINFODETAILS a LEFT OUTER JOIN MASTERINSURANCECOMPANY mc ON(mc.INSCOMPCODE=a.PR_INSCOMP),TPADETAILS e LEFT OUTER JOIN PREAUTH_DRAFT PD ON e.REFNO=PD.REFNO LEFT OUTER JOIN (SELECT X.REFNO,x.VID FROM CGHS_CLAIM_VALID X WHERE HID=(SELECT MAX(HID)HID FROM CGHS_CLAIM_VALID where REFNO=x.REFNO)) CG ON e.REFNO=CG.REFNO,HOSPDETAILS c,EXTENDED_CLAIMS ex,TPACLAIMSINFO b,PATIENTMEDIDETAIL d LEFT OUTER JOIN PPN_PATADDINFO x ON(d.refno=x.refno) WHERE  a.refno=b.refno AND a.refno=c.refno  AND a.refno=e.refno AND a.refno=d.refno AND a.refno=ex.refno AND c.CLAIM_HIST_TABLE_SZ=ex.HID AND CLAIMSTATUS<>'UNSUBMITTED' AND tpacode=?   and CAST(claimprotime AS DATETIME) between CONVERT(DATE,?,103) and CONVERT(DATE,?,103)  )g  LEFT OUTER JOIN(SELECT hospcode,(CAST(hno as varchar) + ' ' + CAST(street as varchar) + ' ' + CAST(loc as varchar) + ' ' + CAST(areacode as varchar))hospadd,LOC city FROM MASTERHOSPITAL)h ON (g.hospcode=h.hospcode) LEFT OUTER JOIN PAYER_MEMBDEMOGRAPHIC z ON (z.memberid=g.PR_TPAID)  LEFT OUTER JOIN( SELECT * FROM(  select   p.DELAYSTARTRANGE DELAYSTARTRANGE,CAST(p.PENALTY as int)PENALTY,q.DEL NEXT_TS_START from(select  b.DELAYSTARTRANGE,b.ENTITYCODE,b.POLICYID,b.PENALTY,b.rank,ROW_NUMBER()over(order by b.rank) row from(SELECT  DELAYSTARTRANGE ,ENTITYCODE,POLICYID,PENALTY,RANK() OVER (ORDER BY DELAYSTARTRANGE) rank  FROM MASTERPENALTY)b)p,(select  a.DEL,a.ENTITYCODE,a.POLICYID,a.PENALTY,a.rank ,ROW_NUMBER()over(order by a.rank) row from(SELECT  DELAYSTARTRANGE DEL,ENTITYCODE,POLICYID,PENALTY,RANK() OVER (ORDER BY DELAYSTARTRANGE) rank,row_number() OVER (ORDER BY DELAYSTARTRANGE)row1   FROM MASTERPENALTY)a where a.row1>1 )q where p.row =q.row and p.ENTITYCODE=? AND p.POLICYID='0' )r)k ON  (k.DELAYSTARTRANGE < CAST( 0 as int)+ 1)  WHERE refno IS NOT NULL  )ss ORDER BY dateorder DESC";
            }
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("ventitycode", entitycode);
            cmd.Parameters.AddWithValue("vFromdate", SchemeStartDate);
            cmd.Parameters.AddWithValue("vTodate", ToDate);

            if (ReportType.Equals("Claims_FST") || ReportType.Equals("Claims_AT"))
            {
                cmd.Parameters.AddWithValue("ventitycode", entitycode);
            }
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(ds);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (adpt != null) adpt.Dispose();
        }
        return ds;
    }

    private DataTable GetSchemeDetails(string entitycode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter Adpt = null;
        DataTable dt = new DataTable();
        string Sql = "";
        try
        {
            Sql = "SELECT * from PAYER_HEALTHSCHEME where SCHEMEID=?";
            cmd = new OleDbCommand(Sql, conn);
            cmd.Parameters.AddWithValue("@ENTITYCODE", entitycode);
            Adpt = new OleDbDataAdapter(cmd);
            Adpt.Fill(dt);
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
            if (Adpt != null)
            {
                Adpt.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    private DataTable GetReportTypeDetails(string entitycode, string schemeid)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter Adpt = null;
        DataTable dt = new DataTable();
        string Sql = "";
        try
        {
            Sql = "select * from AUTOEXPANDMIS where SCHEMEID =? AND ENTITYCODE=?";
            cmd = new OleDbCommand(Sql, conn);
            cmd.Parameters.AddWithValue("@schemeid", schemeid);
            cmd.Parameters.AddWithValue("@ENTITYCODE", entitycode);
            Adpt = new OleDbDataAdapter(cmd);
            Adpt.Fill(dt);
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
            if (Adpt != null)
            {
                Adpt.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    private void InsertAutoExpandMISGenrateTrail(string REPORTTYPE, string ENTITYCODE, DateTime STARTDATE,DateTime ENDDATE)
    {
        string userid = Convert.ToString(Session["userid"]);
        OleDbCommand cmd = null;
        string sql = "";
        try
        {
            sql = "INSERT INTO AUTOEXPANDMIS_TRAIL (REPORTTYPE,ENTITYCODE,STARTDATE,ENDDATE,GENERATEDATETIME) VALUES(?,?,?,?,SYSDATETIME())";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@REPORTTYPE", REPORTTYPE);
            cmd.Parameters.AddWithValue("@ENTITYCODE", ENTITYCODE);
            cmd.Parameters.AddWithValue("@ENTITYCODE",Convert.ToString(STARTDATE));
            cmd.Parameters.AddWithValue("@ENTITYCODE", Convert.ToString(ENDDATE));
            if (conn.State == ConnectionState.Closed)
            {
                conn.Open();
            }
            cmd.ExecuteNonQuery();
            conn.Close();
        }
        catch (Exception ex)
        {
            throw ex;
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
}
