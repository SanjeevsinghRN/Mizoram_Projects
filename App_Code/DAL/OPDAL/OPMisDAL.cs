using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Globalization;
using System.Collections;

public class OPMisDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    SqlConnection conn1 = new SqlConnection(ConfigurationManager.ConnectionStrings["sqlConn2"].ConnectionString);
    HelperDateUI objHelperDateUI = null;
    int DateInterval = 60;
    #endregion

    #region CONSTRUCTOR
    public OPMisDAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS
    //public DataTable SearchMISReport(string entitycode, string entitytype, string msssg, string str1, string str2, string tpazone, string Age1, string Age2, string TAT, string FamilyType, string CardType, string GroupID, string BranchZone, string BranchCode, string PolicyType, string Corporate, string MembType, string status, string Village, string District, string Gender, string TpaCode, string hospcode, string InsCode, string AgentCode, string FromDate, string ToDate, string ValidDate, string viewname, string reqtype, string timetype)
    public DataTable SearchMISReport(string entitycode, string entitytype, string msssg, string str1, string str2, string tpazone, string Age1, string Age2, string TAT, string FamilyType, string CardType, string GroupID, string BranchZone, string BranchCode, string PolicyType, string Corporate, string MembType, string status, string Village, string District, string Gender, string TpaCode, string DCCODE, string InsCode, string AgentCode, string FromDate, string ToDate, string ValidDate, string viewname, string reqtype, string timetype, string userrole)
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

                    if (TpaCode.Length > 3)
                    {
                        condition += " AND tpacode =? ";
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
                        condition += " AND tpazone =? ";
                    }
                    if (Gender.Length > 3)
                    {
                        condition += " AND pr_sex =? ";
                    }
                    if (TAT.Length > 3)
                    {
                        if (reqtype.Contains("Claims"))
                        {
                          condition += " and CAST( CAST(e.claimprotime as DATETIME)-CAST(c.claimsubtime AS DATETIME) AS INT)>=? and CAST( CAST(e.claimprotime as DATETIME)-CAST(c.claimsubtime AS DATETIME) AS INT)<? ";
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
                    if (reqtype.Contains("Claims"))
                    {
                        commonquery = "select * from (SELECT  a.refno,pr_name,pr_sex,pr_age,DCNAME,pr_tpa,tpazone,'' PATIENT_IP_NO , convert(varchar(10), claimsubtime,103)+' '+RIGHT(convert(varchar, claimsubtime,100),7) datetime ,convert(varchar(10), claimprotime,103)+' '+RIGHT(convert(varchar, claimprotime,100),7)AUTHORIZEDTIME,CONVERT(varchar(6),DATEDIFF(second,claimsubtime,claimprotime)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,claimsubtime,claimprotime) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,claimsubtime,claimprotime) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,claimsubtime,claimprotime) % 60), 2) timediff,claimstatus status,(ROUND(CAST(( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME)) AS INT )*1440,3)) timediff1,round(CAST(( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME)) AS INT)*24,0) timediff2,DCCODE,tpacode,claimsubtime dateorder,claimprotime dateorder1, ''TATI,FLOOR(CLAIMAPPAMOUNT) TOTALAPPAMOUNT,(CASE WHEN CHARINDEX('Years',pr_age,1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1)='3' THEN '0' + REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1) ='0' THEN '0' END END END)agegroup FROM OP_PATIENTINFODETAILS a,OP_TPADETAILS e,OP_HOSPDETAILS c,OP_TPACLAIMSINFO b WHERE a.refno=b.refno and a.refno=c.refno  and a.refno=e.refno and CLAIMSTATUS<>'UNSUBMITTED' and DCCODE=? " + condition + " " + dateSearchCommand + ") ss where refno is not null " + conditon1 + "  order by dateorder desc";
                    }
                    else
                    {
                        commonquery = @"select * from (select a.refno,pr_name,pr_sex,pr_age,pr_tpa,DCNAME ,tpazone,'' IP_OPNO ,convert(varchar(10), DATETIME_NEW,103)+' '+RIGHT(convert(varchar, DATETIME_NEW,100),7)DATETIME ,convert(varchar(10), CONVERT(DATETIME,authorizedtime,101),103)+' '+RIGHT(convert(varchar, CONVERT(DATETIME,authorizedtime,101),100),7)AUTHORIZEDTIME ,CONVERT(varchar(6),DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 60), 2) timediff,(ROUND(CAST(( CAST(authorizedtime as DATETIME)-CAST(DATETIME_NEW AS DATETIME)) AS INT )*1440,3)) timediff1,'' timediff2,preauthstatus status,CONVERT(DATETIME,DATETIME_NEW,103) dateorder,CONVERT(DATETIME,authorizedtime,101) dateorder1,CONVERT(varchar(6),DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 60), 2) TATI,FLOOR(TOTALAPPAMOUNT)TOTALAPPAMOUNT,(CASE WHEN CHARINDEX('Years',pr_age,1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1)='3' THEN '0' + REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1) ='0' THEN '0' END END END)agegroup from OP_PATIENTINFODETAILS a,OP_TPADETAILS b,OP_HOSPDETAILS c where a.refno=b.refno and a.refno=c.refno and DCCODE=? " + condition + " " + dateSearchCommand + " )q where refno is not null " + conditon1 + " order by dateorder desc ";
                    }
                    break;

                case "T":

                    if (TpaCode.Length > 3)
                    {
                        condition += " AND PR_INSCOMP =? ";
                    }
                    if (DCCODE.Length > 3)
                    {
                        condition += " AND  DCCODE =? ";
                    }
                    if (status.Length > 3)
                    {
                        if (reqtype.Contains("Claims"))
                        {
                            condition += " and  e.CLAIMSTATUS =? ";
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
                             condition += " and CAST( CAST(e.claimprotime as DATETIME)-CAST(c.claimsubtime AS DATETIME) AS INT)>=? and CAST( CAST(e.claimprotime as DATETIME)-CAST(c.claimsubtime AS DATETIME) AS INT)<? ";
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
                    if (userrole.ToLower().Equals("govt viewer"))
                    {
                        condition += " AND m.OWNERTYPE='Government' ";
                    }
                    if (userrole.ToLower().Equals("govt viewer dme"))
                    {
                        condition += " and m.OWNERTYPE='Government' and m.SERVICETYPE='DME' ";
                    }
                    if (userrole.ToLower().Equals("govt viewer dms"))
                    {
                        condition += " and m.OWNERTYPE='Government' and m.SERVICETYPE='DMS' ";
                    }
                    if (userrole.ToLower().Equals("govt viewer dph"))
                    {
                        condition += " and m.OWNERTYPE='Government' and m.SERVICETYPE='DPH' ";
                    }
                    /*if (AgentCode.Length > 3)
                    {
                        conditon1 += " AND z.AGENTCODE  =? ";
                    }*/
                    if (reqtype.Contains("Claims"))
                    {
                       // commonquery = "select q.*,z.AGENTNAME   from (SELECT a.refno,pr_name,pr_sex,pr_age,a.PR_TPAID,DCNAME,pr_tpa,TPAZONE,x.FAMILYCARDTYPE,x.village,x.district,x.familytype,convert(varchar(10), claimsubtime,103)+' '+RIGHT(convert(varchar, claimsubtime,100),7) datetime ,convert(varchar(10), claimprotime,103)+' '+RIGHT(convert(varchar, claimprotime,100),7)AUTHORIZEDTIME,CONVERT(varchar(6),DATEDIFF(second,claimsubtime,claimprotime)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,claimsubtime,claimprotime) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,claimsubtime,claimprotime) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,claimsubtime,claimprotime) % 60), 2) timediff,(ROUND(CAST(( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME)) AS INT )*1440,3)) timediff1,round(CAST(( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME)) AS INT)*24,0) timediff2,claimstatus status, claimsubtime dateorder,claimprotime dateorder1,'' VALID_TIME,'' TAT_V,''TATI,CLAIMAPPAMOUNT TOTALAPPAMOUNT,(CASE WHEN CHARINDEX('Years',pr_age,1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1)='3' THEN '0' + REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1) ='0' THEN '0' END END END)agegroup FROM OP_PATIENTINFODETAILS a,OP_TPADETAILS e,OP_HOSPDETAILS c, OP_TPACLAIMSINFO b left outer join OP_PPN_PATADDINFO x on(b.refno=x.refno) WHERE a.refno=b.refno and a.refno=c.refno  and a.refno=e.refno and CLAIMSTATUS<>'UNSUBMITTED' and tpacode=?  " + condition + " " + dateSearchCommand + " )q LEFT OUTER JOIN PAYER_MEMBDEMOGRAPHIC z ON (z.memberid=q.PR_TPAID) where refno is not null " + conditon1 + " order by dateorder desc";
						commonquery = @"select q.*,'' AGENTNAME   from (SELECT a.refno,pr_name,pr_sex,pr_age,a.PR_TPAID,DCNAME,pr_tpa,TPAZONE,x.FAMILYCARDTYPE,x.village,x.district,x.familytype, "
                                        +" convert(varchar(10), c.claimsubtime,103)+' '+RIGHT(convert(varchar, c.claimsubtime,100),7) datetime ,convert(varchar(10), e.claimprotime,103)+' ' "
                                        +" +RIGHT(convert(varchar, e.claimprotime,100),7)AUTHORIZEDTIME,CONVERT(varchar(6),DATEDIFF(second,c.claimsubtime,e.claimprotime)/86400) + ' ' + RIGHT('0' "
                                        +" + CONVERT(varchar(6),(DATEDIFF(second,c.claimsubtime,e.claimprotime) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), "
                                        +" ((DATEDIFF(second,c.claimsubtime,e.claimprotime) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,c.claimsubtime,e.claimprotime) % 60), 2) "
                                        +" timediff,(ROUND(CAST(( CAST(e.claimprotime as DATETIME)-CAST(c.claimsubtime AS DATETIME)) AS INT )*1440,3)) timediff1,round(CAST(( CAST(e.claimprotime as DATETIME)-CAST "
                                        +" (c.claimsubtime AS DATETIME)) AS INT)*24,0) timediff2,e.claimstatus status, c.claimsubtime dateorder,e.claimprotime dateorder1,'' VALID_TIME,'' TAT_V,''TATI,e.CLAIMAPPAMOUNT "
                                        +" TOTALAPPAMOUNT,(CASE WHEN CHARINDEX('Years',pr_age,1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') " 
                                        +" ELSE CASE WHEN CHARINDEX('Years',pr_age,1)='3' THEN '0' + REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') "
                                        +" ELSE CASE WHEN CHARINDEX('Years',pr_age,1) ='0' THEN '0' END END END)agegroup "
                                        +" ,(select HOSPNAME from MASTERHOSPITAL where HOSPCODE=a.REF_HOSPCODE) Referredhosp , a.REF_DOCTOR ReferredDoctor,"
                                        +" a.DOCTORREGNO DoctorRegistrationNumber ,a.REF_HOSPCODE_ADD,a.REF_HOSPCODE_LOC,a.REF_HOSPCODE_PHNO,a.DATE_OF_REFERAL,"
                                        +" c.TREATMENTCOST,convert(VARCHAR, CAST(  ch.CLAIMSUBTIME AS DATETIME),103)+' '+RIGHT(convert(VARCHAR, CAST(  ch.CLAIMSUBTIME AS DATETIME),100),7) Firstsubtime "	  
                                        +" ,xclm.APVR_REMARKS, xclm.CLAIMHEAD_REMARKS "
                                        +" FROM OP_PATIENTINFODETAILS a left outer join  OP_TPADETAILS e  on (a.refno=e.refno) inner join MASTERHOSPITAL m on m.HOSPCODE=e.HOSPODE left outer join OP_HOSPDETAILS c on a.refno = c.refno " 
                                        +" left outer join OP_TPACLAIMSINFO b on a.refno = b.refno left outer join OP_PPN_PATADDINFO x on(b.refno=x.refno) "
                                        +" left outer join  OP_CLAIMSHISTORYTABLE ch on (c.REFNO = ch.REFNO and ch.HISTORYID='1') "
                                        +" left outer join OP_EXTENDED_CLAIMS xclm on (c.REFNO=xclm.REFNO and xclm.HID=(SELECT MAX(HID)HID FROM OP_EXTENDED_CLAIMS xclm1 where xclm1.REFNO=c.REFNO)) "
                                        +" WHERE a.REFNO  =b.REFNO and a.refno=c.refno  and a.refno=e.refno "
                                        +" and e.CLAIMSTATUS<>'UNSUBMITTED' and tpacode=? "  + condition + " " + dateSearchCommand + " )q "
                                        +" where refno is not null " + conditon1 + " order by dateorder desc";
                    
                    }
                    else
                    {
                        commonquery = "select  q.*,'' AGENTNAME,'' AGENTCODE  from (SELECT a.refno,pr_name,pr_sex,pr_age ,a.PR_TPAID,DCNAME,pr_tpa,TPAZONE,x.FAMILYCARDTYPE,x.village,x.district,x.FAMILYTYPE,CONVERT(VARCHAR,DATETIME_NEW,103) + ' '+ RIGHT(CONVERT(VARCHAR,DATETIME_NEW,100),7) DATETIME ,CONVERT(VARCHAR,CONVERT(DATETIME,authorizedtime,101),103)+ ' '+ RIGHT(CONVERT(VARCHAR,CONVERT(DATETIME,authorizedtime,101),100),7) AUTHORIZEDTIME,CONVERT(varchar(6),DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 60), 2) timediff,(ROUND(CAST(( CAST(authorizedtime as DATETIME)-CAST(DATETIME_NEW AS DATETIME)) AS INT )*1440,3)) timediff1,'' timediff2,preauthstatus status, DATETIME_NEW dateorder,CONVERT(DATETIME,authorizedtime,101) dateorder1,'' VALID_TIME,'' TAT_V,CONVERT(varchar(6),DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 60), 2) TATI,TOTALAPPAMOUNT,(CASE WHEN CHARINDEX('Years',pr_age,1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1)='3' THEN '0' + REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1) ='0' THEN '0' END END END)agegroup from OP_PATIENTINFODETAILS a,OP_TPADETAILS b inner join MASTERHOSPITAL m on m.HOSPCODE=b.HOSPODE,OP_HOSPDETAILS c left outer join OP_PPN_PATADDINFO x  on(c.refno=x.refno) where a.refno=b.refno and a.refno=c.refno and tpacode=?  " + condition + " " + dateSearchCommand + " )q where refno is not null  " + conditon1 + " order by dateorder desc";
                    }
                    break;


                case "HS":
                    break;

                case "I":
                    break;
                //case "H":
                //    break;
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
                    if ((entitycode.Contains("CGHS")) || (entitycode.Contains("ECHS")))
                    {
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@ventitycode", entitycode);
                    }
                    break;
                case "H":
                    cmd.Parameters.AddWithValue("@ventitycode", entitycode);
                    break;
                case "I":
                    cmd.Parameters.AddWithValue("@ventitycode", entitycode);
                    break;
            }
            if (TpaCode.Length > 3)
            {
                cmd.Parameters.AddWithValue("@tpacode", TpaCode);
            }
            if (DCCODE.Length > 3)
            //if (entitycode.Length > 3)
            {
                cmd.Parameters.AddWithValue("@DCCODE", DCCODE);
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
            /*if (AgentCode.Length > 3)
            {
                cmd.Parameters.AddWithValue("@agent", AgentCode);
            }*/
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

    public DataTable HospitalCasevolume(string RequestType, string dateQuery, string ToDate, string FromDate, string timetype)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;
        string sql = "";
        try
        {
            if (RequestType.Equals("Claims"))
            {
                sql = "SELECT ab.Tpa,ab.tpacode,ab.total,bc.processed FROM(SELECT  MAX(pr_tpa)Tpa,tpacode,COUNT(a.REFNO )total  FROM OP_PATIENTINFODETAILS a left outer join OP_HOSPDETAILS b on a.REFNO=b.REFNO left outer join OP_TPADETAILS c on a.REFNO=c.REFNO left outer join OP_PATIENTMEDIDETAIL d on a.REFNO=d.REFNO left outer join OP_PPN_PATADDINFO e on a.REFNO=e.REFNO WHERE claimstatus<>'UNSUBMITTED' and pr_tpa NOT IN ('Select Tpa') " + dateQuery + " GROUP BY tpacode ) ab LEFT OUTER JOIN( SELECT  MAX(pr_tpa)Tpa,tpacode,COUNT(a.REFNO )processed  FROM OP_PATIENTINFODETAILS a left outer join OP_HOSPDETAILS b on a.REFNO=b.REFNO left outer join OP_TPADETAILS c on a.REFNO=c.REFNO left outer join OP_PATIENTMEDIDETAIL d on a.REFNO=d.REFNO left outer join OP_PPN_PATADDINFO e on a.REFNO=e.REFNO WHERE claimstatus<>'UNSUBMITTED' AND claimprotime IS NOT NULL and pr_tpa NOT IN ('Select Tpa') " + dateQuery + "GROUP BY tpacode ) bc ON(ab.tpacode=bc.tpacode) order by Tpa asc";
            }
            else
            {
                sql = "SELECT ab.Tpa,ab.tpacode,ab.total,bc.processed FROM(SELECT  MAX(b.PR_TPA)Tpa,COUNT(b.REFNO) Total,b.TPACODE FROM  OP_TPADETAILS a left outer join OP_PATIENTINFODETAILS b on a.REFNO = b.REFNO left outer join  OP_PATIENTMEDIDETAIL c on a.REFNO = c.REFNO left outer join  OP_PPN_PATADDINFO d on a.REFNO = d.REFNO WHERE b.REFNO IS  NOT NULL and b.PR_TPA NOT IN ('Select Tpa')  " + dateQuery + "  GROUP BY b.TPACODE) ab LEFT OUTER JOIN(SELECT  MAX(pr_tpa)Tpa,COUNT(b.REFNO) processed,tpacode FROM OP_TPADETAILS a left outer join OP_PATIENTINFODETAILS b on a.REFNO = b.REFNO left outer join  OP_PATIENTMEDIDETAIL c on a.REFNO = c.REFNO left outer join  OP_PPN_PATADDINFO d on a.REFNO = d.REFNO WHERE authorizedtime IS NOT NULL and pr_tpa NOT IN ('Select Tpa')  " + dateQuery + " GROUP BY b.tpacode) bc ON(ab.tpacode=bc.tpacode) order by Tpa asc";
            }
            cmd = new OleDbCommand(sql, conn);
            if ((FromDate.Length == 10) && (ToDate.Length == 10))
            {
                if (timetype != "ST" && timetype != "AT")
                {
                    cmd.Parameters.AddWithValue("@fromparam", FromDate);
                    cmd.Parameters.AddWithValue("@tillparam", ToDate);
                    cmd.Parameters.AddWithValue("@fromparam1", FromDate);
                    cmd.Parameters.AddWithValue("@tillparam1", ToDate);
                    cmd.Parameters.AddWithValue("@fromparam2", FromDate);
                    cmd.Parameters.AddWithValue("@tillparam2", ToDate);
                    cmd.Parameters.AddWithValue("@fromparam3", FromDate);
                    cmd.Parameters.AddWithValue("@tillparam3", ToDate);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@fromparam", FromDate);
                    cmd.Parameters.AddWithValue("@tillparam", ToDate);
                    cmd.Parameters.AddWithValue("@fromparam1", FromDate);
                    cmd.Parameters.AddWithValue("@tillparam1", ToDate);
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
            if (cmd != null) cmd.Dispose();
            if (da != null) da.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataSet TPACasevolume(string entitycode, string RequestType, string dateQuery, string ToDate, string FromDate, string timetype)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        OleDbCommand cmd1 = null;
        OleDbDataAdapter da1 = null;
        OleDbCommand cmd2 = null;
        OleDbDataAdapter da2 = null;
        DataTable dt = null;
        DataTable dt1 = null;
        DataTable dt2 = null;
        DataSet ds = null;
        string sql = "";
        string sql1 = "";
        string sql2 = "";
        string sql3 = "";
        try
        {
            if (RequestType.Equals("Claims"))
            {
                sql = "SELECT ab.DCNAME,ab.DCCODE,ab.total,bc.processed FROM(SELECT  MAX(b.DCNAME)DCNAME,b.DCCODE,COUNT(a.REFNO )total  FROM  OP_PATIENTINFODETAILS a left outer join OP_HOSPDETAILS b on a.REFNO=b.REFNO left outer join OP_TPADETAILS c on a.REFNO=c.REFNO  left outer join OP_PATIENTMEDIDETAIL d on a.REFNO = d.REFNO left outer join OP_PPN_PATADDINFO e on a.REFNO=e.REFNO  WHERE claimstatus<>'UNSUBMITTED' " + dateQuery + "  GROUP BY DCCODE) ab LEFT OUTER JOIN(SELECT  MAX(b.DCNAME)DCNAME,b.DCCODE,COUNT(a.REFNO )processed  FROM  OP_PATIENTINFODETAILS a left outer join OP_HOSPDETAILS b on a.REFNO=b.REFNO left outer join OP_TPADETAILS c on a.REFNO=c.REFNO  left outer join OP_PATIENTMEDIDETAIL d on a.REFNO = d.REFNO left outer join OP_PPN_PATADDINFO e on a.REFNO=e.REFNO  WHERE claimstatus<>'UNSUBMITTED' AND claimprotime IS NOT NULL  " + dateQuery + " GROUP BY DCCODE) bc ON(ab.DCCODE=bc.DCCODE)order by DCNAME asc";
                sql1 = "SELECT claimapprover,COUNT(a.REFNO) FROM OP_PATIENTINFODETAILS a left outer join OP_HOSPDETAILS b on a.REFNO=b.REFNO left outer join OP_TPADETAILS c on a.REFNO=c.REFNO  left outer join OP_PATIENTMEDIDETAIL d on a.REFNO = d.REFNO left outer join OP_PPN_PATADDINFO e on a.REFNO=e.REFNO  WHERE claimrespstatus IS NOT NULL and  CLAIMSTATUS<>'UNSUBMITTED' " + dateQuery + "   GROUP BY claimapprover";
                sql2 = "SELECT vid,COUNT(a.refno)COUNT FROM OP_PATIENTINFODETAILS a left outer join OP_HOSPDETAILS b on a.REFNO=b.REFNO left outer join OP_TPADETAILS c on a.REFNO=c.REFNO left outer join OP_PATIENTMEDIDETAIL d on a.REFNO=d.REFNO left outer join OP_PPN_PATADDINFO e on a.REFNO=e.REFNO left outer join OP_CGHS_PREAUTH_VALID f on a.REFNO=f.REFNO  WHERE a.REFNO=b.REFNO and  b.HIST_TABLE_SIZE=f.HID AND VREMARKS IS NOT NULL  " + dateQuery + " GROUP BY vid";
            }
            else
            {
                //dateQuery = "and  CONVERT(VARCHAR,DATETIME_NEW,103)=CONVERT(VARCHAR,GETDATE(),103)";
                sql = "SELECT ab.dcname,ab.DCCODE,ab.total,bc.processed FROM(SELECT  MAX(e.DCNAME)dcname,COUNT(a.REFNO) total,e.DCCODE FROM  OP_TPADETAILS a left outer join OP_PATIENTINFODETAILS b on a.REFNO = b.REFNO left outer join  OP_PATIENTMEDIDETAIL c on a.REFNO = c.REFNO left outer join OP_PPN_PATADDINFO d on a.REFNO = d.REFNO left outer join OP_HOSPDETAILS e on a.REFNO=e.REFNO WHERE a.REFNO IS  NOT NULL   " + dateQuery + "  GROUP BY e.DCCODE) ab LEFT OUTER JOIN(SELECT  MAX(e.DCNAME)dcname,COUNT(a.REFNO) processed,e.DCCODE FROM OP_TPADETAILS a left outer join OP_PATIENTINFODETAILS b on a.REFNO = b.REFNO left outer join  OP_PATIENTMEDIDETAIL c on a.REFNO = c.REFNO left outer join OP_PPN_PATADDINFO d on a.REFNO = d.REFNO left outer join OP_HOSPDETAILS e on a.REFNO=e.REFNO WHERE authorizedtime IS NOT NULL   " + dateQuery + "  GROUP BY e.DCCODE) bc ON(ab.DCCODE=bc.DCCODE) order by dcname asc ";
                sql1 = "SELECT a.APPROVEDBY,COUNT(a.REFNO) FROM  OP_TPADETAILS a left outer join OP_PATIENTINFODETAILS b on a.REFNO = b.REFNO left outer join  OP_PATIENTMEDIDETAIL c on a.REFNO = c.REFNO left outer join OP_PPN_PATADDINFO d on a.REFNO = d.REFNO left outer join OP_HOSPDETAILS e on a.REFNO=e.REFNO  WHERE a.TPARESPONSE IS NOT NULL  " + dateQuery + "  GROUP BY a.APPROVEDBY";
            }
            cmd = new OleDbCommand(sql, conn);
            if (timetype != "ST" && timetype != "AT")
            {
                cmd.Parameters.AddWithValue("@fromparam", FromDate);
                cmd.Parameters.AddWithValue("@tillparam", ToDate);
                cmd.Parameters.AddWithValue("@fromparam1", FromDate);
                cmd.Parameters.AddWithValue("@tillparam1", ToDate);

                cmd.Parameters.AddWithValue("@fromparam2", FromDate);
                cmd.Parameters.AddWithValue("@tillparam2", ToDate);
                cmd.Parameters.AddWithValue("@fromparam3", FromDate);
                cmd.Parameters.AddWithValue("@tillparam3", ToDate);

            }
            else
            {
                cmd.Parameters.AddWithValue("@fromparam", FromDate);
                cmd.Parameters.AddWithValue("@tillparam", ToDate);
                cmd.Parameters.AddWithValue("@fromparam1", FromDate);
                cmd.Parameters.AddWithValue("@tillparam1", ToDate);
            }
            cmd1 = new OleDbCommand(sql1, conn);
            if ((FromDate.Length == 10) && (ToDate.Length == 10))
            {
                if (timetype != "ST" && timetype != "AT")
                {
                    cmd1.Parameters.AddWithValue("@fromparam", FromDate);
                    cmd1.Parameters.AddWithValue("@tillparam", ToDate);
                    cmd1.Parameters.AddWithValue("@fromparam1", FromDate);
                    cmd1.Parameters.AddWithValue("@tillparam1", ToDate);
                }
                else
                {
                    cmd1.Parameters.AddWithValue("@fromparam", FromDate);
                    cmd1.Parameters.AddWithValue("@tillparam", ToDate);
                }
            }
            if (sql2.Length > 3)
            {
                cmd2 = new OleDbCommand(sql2, conn);
                if ((FromDate.Length == 10) && (ToDate.Length == 10))
                {
                    if (timetype != "ST" && timetype != "AT")
                    {
                        cmd2.Parameters.AddWithValue("@fromparam", FromDate);
                        cmd2.Parameters.AddWithValue("@tillparam", ToDate);
                        cmd2.Parameters.AddWithValue("@fromparam1", FromDate);
                        cmd2.Parameters.AddWithValue("@tillparam1", ToDate);
                    }
                    else
                    {
                        cmd2.Parameters.AddWithValue("@fromparam", FromDate);
                        cmd2.Parameters.AddWithValue("@tillparam", ToDate);
                    }
                }
            }
            da = new OleDbDataAdapter(cmd);
            da1 = new OleDbDataAdapter(cmd1);
            da2 = new OleDbDataAdapter(cmd2);
            dt = new DataTable("dt");
            dt1 = new DataTable("dt1");
            dt2 = new DataTable("dt2");
            ds = new DataSet();

            if (sql.Length > 3)
                da.Fill(dt);
            ds.Tables.Add(dt);

            if (sql1.Length > 3)
                da1.Fill(dt1);
            ds.Tables.Add(dt1);

            if (sql2.Length > 3)
                da2.Fill(dt2);
            ds.Tables.Add(dt2);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (da != null) da.Dispose();
            if (cmd1 != null) cmd1.Dispose();
            if (da1 != null) da1.Dispose();
            if (cmd2 != null) cmd2.Dispose();
            if (da2 != null) da2.Dispose();
            if (dt != null) dt.Dispose();
            if (dt1 != null) dt1.Dispose();
            if (dt2 != null) dt2.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return ds;
    }

    public DataTable TPABillMIS(string RequestType, string dateQuery, string ToDate, string FromDate, string hospcode, string tpacode, string timetype)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter dataAdapter = null;
        DataTable dt = null;
        int totalsize = 15;
        string sql = "";

        try
        {
            if (RequestType.Equals("Claims"))
            {
                if (hospcode.Length > 3)
                {
                    sql = "SELECT CONVERT(VARCHAR,claimsubtime,103)DAY,SUM(CAST(ISNULL(BILLTOT ,0)as FLOAT))reqamt,SUM(CAST(ISNULL(CLAIMAPPAMOUNT ,0)as FLOAT))appamt,CONVERT(VARCHAR,claimsubtime,120)orderdata FROM OP_TPADETAILS a left outer join OP_PATIENTINFODETAILS b on a.REFNO = b.REFNO left outer join  OP_PATIENTMEDIDETAIL c on a.REFNO = c.REFNO left outer join OP_PPN_PATADDINFO d on a.REFNO = d.REFNO left outer join OP_HOSPDETAILS e on a.REFNO=e.REFNO left outer join OP_EXTENDED_CLAIMS f on (a.REFNO=f.REFNO) WHERE claimstatus<>'UNSUBMITTED' and DCCODE=? " + dateQuery + " GROUP BY CONVERT(VARCHAR,claimsubtime,103),CONVERT(VARCHAR,claimsubtime,120) order by orderdata desc ";
                }
                else
                {
                    sql = "SELECT MAX(e.DCNAME)DCNAME,SUM(CAST(ISNULL(BILLTOT ,0)as FLOAT))reqamt,SUM(CAST(ISNULL(CLAIMAPPAMOUNT ,0)as FLOAT))appamt,e.DCCODE FROM OP_TPADETAILS a left outer join OP_PATIENTINFODETAILS b on a.REFNO = b.REFNO left outer join  OP_PATIENTMEDIDETAIL c on a.REFNO = c.REFNO left outer join OP_PPN_PATADDINFO d on a.REFNO = d.REFNO left outer join OP_HOSPDETAILS e on a.REFNO=e.REFNO left outer join OP_EXTENDED_CLAIMS f on (a.REFNO=f.REFNO) WHERE claimstatus<>'UNSUBMITTED' " + dateQuery + " GROUP BY DCCODE order by DCNAME asc";
                }
            }
            else
            {
                if (hospcode.Length > 3)
                {
                    //sql = "SELECT CONVERT(VARCHAR,DATETIME_NEW,103)DAY,SUM(CAST(ISNULL(treatmentcost ,0)as FLOAT))reqamt,SUM(CAST(ISNULL(TOTALAPPAMOUNT ,0)as FLOAT))appamt,CONVERT(VARCHAR,DATETIME_NEW,120)orderdata FROM " + viewname + " WHERE refno IS  NOT NULL and hospcode=? " + dateQuery + "  GROUP BY CONVERT(VARCHAR,DATETIME_NEW,103),CONVERT(VARCHAR,DATETIME_NEW,120) order by orderdata desc";
                    sql = "SELECT CONVERT(VARCHAR,DATETIME_NEW,103)DAY,SUM(CAST(ISNULL(treatmentcost ,0)as FLOAT))reqamt,SUM(CAST(ISNULL(TOTALAPPAMOUNT ,0)as FLOAT))appamt,CONVERT(VARCHAR,DATETIME_NEW,120)orderdata FROM OP_TPADETAILS a left outer join OP_PATIENTINFODETAILS b on a.REFNO = b.REFNO left outer join  OP_PATIENTMEDIDETAIL c on a.REFNO = c.REFNO left outer join OP_PPN_PATADDINFO d on a.REFNO = d.REFNO left outer join OP_HOSPDETAILS e on a.REFNO=e.REFNO  WHERE a.REFNO IS  NOT NULL and e.DCCODE=? " + dateQuery + " GROUP BY CONVERT(VARCHAR,DATETIME_NEW,103),CONVERT(VARCHAR,DATETIME_NEW,120) order by orderdata desc";
                }
                else
                {
                    //dateQuery = "and  CONVERT(VARCHAR,DATETIME_NEW,103)=CONVERT(VARCHAR,GETDATE(),103)  ";
                    //sql = "SELECT MAX(hospname)hospname,SUM(CAST(ISNULL(treatmentcost ,0)as FLOAT))reqamt,SUM(CAST(ISNULL(TOTALAPPAMOUNT ,0)as FLOAT))appamt,hospcode FROM " + viewname + " WHERE refno IS  NOT NULL " + dateQuery + "   GROUP BY hospcode order by hospname";
                    sql = "SELECT MAX(e.DCNAME)DCNAME,SUM(CAST(ISNULL(treatmentcost ,0)as FLOAT))reqamt,SUM(CAST(ISNULL(TOTALAPPAMOUNT ,0)as FLOAT))appamt,e.DCCODE FROM OP_TPADETAILS a left outer join OP_PATIENTINFODETAILS b on a.REFNO = b.REFNO left outer join  OP_PATIENTMEDIDETAIL c on a.REFNO = c.REFNO left outer join OP_PPN_PATADDINFO d on a.REFNO = d.REFNO left outer join OP_HOSPDETAILS e on a.REFNO=e.REFNO WHERE a.REFNO IS  NOT NULL " + dateQuery + " GROUP BY DCCODE order by DCNAME";
                }
            }

            cmd = new OleDbCommand(sql, conn);
            if (hospcode.Length > 3)
            {
                cmd.Parameters.AddWithValue("@hospcodeparm", hospcode);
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

    public DataTable HospitalBillMIS(string RequestType, string dateQuery, string ToDate, string FromDate, string hospcode, string tpacode, string timetype)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter dataAdapter = null;
        DataTable dt = null;
        int totalsize = 15;
        string sql = "";

        try
        {
            if (RequestType.Equals("Claims"))
            {
                if (tpacode.Length > 3)
                {
                    sql = "SELECT CONVERT(VARCHAR,claimsubtime,103)DAY,SUM(CAST(ISNULL(BILLTOT ,0)as FLOAT))reqamt,SUM(CAST(ISNULL(CLAIMAPPAMOUNT ,0)as FLOAT))appamt,CONVERT(VARCHAR,claimsubtime,120) orderdata from  OP_TPADETAILS a left outer join OP_PATIENTINFODETAILS b on a.REFNO = b.REFNO left outer join  OP_PATIENTMEDIDETAIL c on a.REFNO = c.REFNO left outer join OP_PPN_PATADDINFO d on a.REFNO = d.REFNO left outer join OP_HOSPDETAILS e on a.REFNO=e.REFNO left outer join OP_EXTENDED_CLAIMS f on (a.REFNO=f.REFNO) WHERE claimstatus<>'UNSUBMITTED' and TPACODE=? " + dateQuery + " GROUP BY CONVERT(VARCHAR,claimsubtime,103),CONVERT(VARCHAR,claimsubtime,120) order by orderdata desc";
                }
                else
                {
                    sql = "SELECT MAX(pr_tpa)Tpa, SUM(CAST(ISNULL(BILLTOT ,0)as FLOAT))reqamt,SUM(CAST(ISNULL(CLAIMAPPAMOUNT ,0)as FLOAT))appamt,tpacode from  OP_TPADETAILS a left outer join OP_PATIENTINFODETAILS b on a.REFNO = b.REFNO left outer join  OP_PATIENTMEDIDETAIL c on a.REFNO = c.REFNO left outer join OP_PPN_PATADDINFO d on a.REFNO = d.REFNO left outer join OP_HOSPDETAILS e on a.REFNO=e.REFNO left outer join OP_EXTENDED_CLAIMS f on (a.REFNO=f.REFNO) WHERE claimstatus<>'UNSUBMITTED' and pr_tpa NOT IN ('Select Tpa') " + dateQuery + " GROUP BY tpacode order by Tpa ASC";
                }
            }
            else
            {
                if (tpacode.Length > 3)
                {
                    //dateQuery = "and CONVERT(VARCHAR,DATETIME_NEW,103)=CONVERT(VARCHAR,GETDATE(),103) ";
                    sql = "SELECT CONVERT(VARCHAR,DATETIME_NEW,103)DAY,SUM(CAST(ISNULL(treatmentcost ,0)as FLOAT))reqamt,SUM(CAST(ISNULL(TOTALAPPAMOUNT ,0)as FLOAT))appamt,CONVERT(VARCHAR,DATETIME_NEW,120) orderdata FROM OP_TPADETAILS a left outer join OP_PATIENTINFODETAILS b on a.REFNO = b.REFNO left outer join  OP_PATIENTMEDIDETAIL c on a.REFNO = c.REFNO left outer join OP_PPN_PATADDINFO d on a.REFNO = d.REFNO left outer join OP_HOSPDETAILS e on a.REFNO=e.REFNO  WHERE a.REFNO IS  NOT NULL and TPACODE=?  " + dateQuery + "  GROUP BY CONVERT(VARCHAR,DATETIME_NEW,103),CONVERT(VARCHAR,DATETIME_NEW,120)  order by orderdata desc ";
                }
                else
                {
                    sql = "select MAX(PR_TPA)Tpa,SUM(CAST(ISNULL(treatmentcost ,0)as FLOAT))reqamt,SUM(CAST(ISNULL(TOTALAPPAMOUNT ,0)as FLOAT))appamt,tpacode from  OP_TPADETAILS a left outer join OP_PATIENTINFODETAILS b on a.REFNO = b.REFNO left outer join  OP_PATIENTMEDIDETAIL c on a.REFNO = c.REFNO left outer join OP_PPN_PATADDINFO d on a.REFNO = d.REFNO left outer join OP_HOSPDETAILS e on a.REFNO=e.REFNO   WHERE a.REFNO IS  NOT NULL and pr_tpa NOT IN ('Select Tpa')  " + dateQuery + "  group by tpacode order by Tpa ASC";
                }
            }
            cmd = new OleDbCommand(sql, conn);
            if ((FromDate.Length == 10) && (ToDate.Length == 10))
            {

                if (tpacode.Length > 3)
                {
                    cmd.Parameters.AddWithValue("@hospcodeparm", tpacode);
                }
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

            else
            {
                if (tpacode.Length > 3)
                {
                    cmd.Parameters.AddWithValue("@hospcodeparm", tpacode);
                }
            }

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

    public DataTable PaqckageMIS(string entitycode, string entitytype, string tpazone, string TpaCode, string hospcode, string InsCode, string FromDate, string ToDate, string ValidDate, string IsDcPreauthEnable)
    {
        DataTable dt = null;
        string condition = "";
        string sql = "";
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;

        try
        {

            string DateCondition = ValidDate;
            switch (entitytype)
            {
                case "T":
                    if (TpaCode.Length > 3)
                    {
                        condition += " AND PR_INSCOMP=?";
                    }
                    if (hospcode.Length > 3)
                    {
                        condition += " AND DCCODE=?";
                    }
                    if (tpazone.Length > 3)
                    {
                        condition += " AND TPAZONE =? ";
                    }
                    if (IsDcPreauthEnable.Equals("NO"))
                    {
                        sql = "SELECT PACKAGE_PRO,COUNT(refno)volume,SUM(CAST(PACKAGE_RATE as float))totpackagerate,SUM(CAST(reqamt AS float)) reqamt,SUM(CAST(appamt as float)) appamt,? as fromdate,? as todate FROM(SELECT PACKAGE_PRO,PACKAGE_RATE,a.refno,DBO.Translate(UPPER(treatmentcost),'1234567890ABCDEFGHIJKLMNOPQRSTUVWXYZ ~!@#$%^&*()_+}{:?><`-=]['''';/.,','1234567890')reqamt,DBO.Translate(UPPER(CAST(ISNULL(CLAIMAPPAMOUNT ,0)as FLOAT)),'1234567890ABCDEFGHIJKLMNOPQRSTUVWXYZ ~!@#$%^&*()_+}{:?><`-=]['''';/.,','1234567890')appamt FROM OP_PATIENTINFODETAILS a,OP_TPADETAILS b,OP_HOSPDETAILS c WHERE a.refno=b.refno AND a.refno=c.refno  AND PACKAGE_PRO IS NOT NULL AND  PACKAGE_PRO NOT IN('Select') AND a.tpacode=? " + condition + " " + DateCondition + " " +
                                "UNION SELECT PACKAGE_PROC2 PACKAGE_PRO,PACKAGE_RATE2 PACKAGE_RATE,a.refno,DBO.TRANSLATE(UPPER(treatmentcost),'1234567890ABCDEFGHIJKLMNOPQRSTUVWXYZ ~!@#$%^&*()_+}{:?><`-=]['''';/.,','1234567890')reqamt,DBO.Translate(UPPER(CAST(ISNULL(CLAIMAPPAMOUNT ,0)as FLOAT)),'1234567890ABCDEFGHIJKLMNOPQRSTUVWXYZ ~!@#$%^&*()_+}{:?><`-=]['''';/.,','1234567890')appamt FROM OP_PATIENTINFODETAILS a,OP_TPADETAILS b,OP_HOSPDETAILS c,OP_PPN_PATADDINFO d WHERE a.refno=b.refno AND a.refno=c.refno AND a.refno=d.refno AND PACKAGE_PROC2 IS NOT NULL AND PACKAGE_RATE2 IS NOT NULL AND  PACKAGE_RATE2 NOT IN('Select') AND a.tpacode=? " + condition + " " + DateCondition + " " +
                                "UNION SELECT  PACKAGE_PROC3 PACKAGE_PRO,PACKAGE_RATE3 PACKAGE_RATE,a.refno,DBO.TRANSLATE(UPPER(treatmentcost),'1234567890ABCDEFGHIJKLMNOPQRSTUVWXYZ ~!@#$%^&*()_+}{:?><`-=]['''';/.,','1234567890')reqamt,DBO.Translate(UPPER(CAST(ISNULL(CLAIMAPPAMOUNT ,0)as FLOAT)),'1234567890ABCDEFGHIJKLMNOPQRSTUVWXYZ ~!@#$%^&*()_+}{:?><`-=]['''';/.,','1234567890')appamt FROM OP_PATIENTINFODETAILS a,OP_TPADETAILS b,OP_HOSPDETAILS c,OP_PPN_PATADDINFO d WHERE a.refno=b.refno AND a.refno=c.refno AND a.refno=d.refno AND PACKAGE_PROC3 IS NOT NULL AND PACKAGE_RATE3 IS NOT NULL AND  PACKAGE_RATE3 NOT IN('Select') AND a.tpacode=?  " + condition + " " + DateCondition + " " +
                                "UNION SELECT PACKAGE_PROC4 PACKAGE_PRO,PACKAGE_RATE4 PACKAGE_RATE,a.refno,DBO.TRANSLATE(UPPER(treatmentcost),'1234567890ABCDEFGHIJKLMNOPQRSTUVWXYZ ~!@#$%^&*()_+}{:?><`-=]['''';/.,','1234567890')reqamt,DBO.Translate(UPPER(CAST(ISNULL(CLAIMAPPAMOUNT ,0)as FLOAT)),'1234567890ABCDEFGHIJKLMNOPQRSTUVWXYZ ~!@#$%^&*()_+}{:?><`-=]['''';/.,','1234567890')appamt FROM OP_PATIENTINFODETAILS a,OP_TPADETAILS b,OP_HOSPDETAILS c,OP_PPN_PATADDINFO d WHERE a.refno=b.refno AND a.refno=c.refno AND a.refno=d.refno AND PACKAGE_PROC4 IS NOT NULL AND PACKAGE_RATE4 IS NOT NULL AND  PACKAGE_RATE4 NOT IN('Select') AND a.tpacode=? " + condition + " " + DateCondition + " " +
                                "UNION SELECT PACKAGE_PROC5 PACKAGE_PRO,PACKAGE_RATE5 PACKAGE_RATE,a.refno,DBO.TRANSLATE(UPPER(treatmentcost),'1234567890ABCDEFGHIJKLMNOPQRSTUVWXYZ ~!@#$%^&*()_+}{:?><`-=]['''';/.,','1234567890')reqamt,DBO.Translate(UPPER(CAST(ISNULL(CLAIMAPPAMOUNT ,0)as FLOAT)),'1234567890ABCDEFGHIJKLMNOPQRSTUVWXYZ ~!@#$%^&*()_+}{:?><`-=]['''';/.,','1234567890')appamt FROM OP_PATIENTINFODETAILS a,OP_TPADETAILS b,OP_HOSPDETAILS c,OP_PPN_PATADDINFO d WHERE a.refno=b.refno AND a.refno=c.refno AND a.refno=d.refno AND PACKAGE_PROC5 IS NOT NULL AND PACKAGE_RATE5 IS NOT NULL AND  PACKAGE_RATE5 NOT IN('Select') AND a.tpacode=? " + condition + " " + DateCondition + ")r GROUP BY PACKAGE_PRO order by volume desc ";
                    }
                    else
                    {
                        sql = "SELECT PACKAGE_PRO,COUNT(refno)volume,SUM(CAST(PACKAGE_RATE as float))totpackagerate,SUM(CAST(reqamt AS float)) reqamt,SUM(CAST(appamt as float)) appamt,? as fromdate,? as todate FROM(SELECT PACKAGE_PRO,PACKAGE_RATE,a.refno,DBO.Translate(UPPER(treatmentcost),'1234567890ABCDEFGHIJKLMNOPQRSTUVWXYZ ~!@#$%^&*()_+}{:?><`-=]['''';/.,','1234567890')reqamt,DBO.Translate(UPPER(CAST(ISNULL(TOTALAPPAMOUNT ,0)as FLOAT)),'1234567890ABCDEFGHIJKLMNOPQRSTUVWXYZ ~!@#$%^&*()_+}{:?><`-=]['''';/.,','1234567890')appamt FROM OP_PATIENTINFODETAILS a,OP_TPADETAILS b,OP_HOSPDETAILS c WHERE a.refno=b.refno AND a.refno=c.refno  AND PACKAGE_PRO IS NOT NULL AND  PACKAGE_PRO NOT IN('Select') AND a.tpacode=? " + condition + " " + DateCondition + " " +
                                "UNION SELECT PACKAGE_PROC2 PACKAGE_PRO,PACKAGE_RATE2 PACKAGE_RATE,a.refno,DBO.TRANSLATE(UPPER(treatmentcost),'1234567890ABCDEFGHIJKLMNOPQRSTUVWXYZ ~!@#$%^&*()_+}{:?><`-=]['''';/.,','1234567890')reqamt,DBO.Translate(UPPER(CAST(ISNULL(TOTALAPPAMOUNT ,0)as FLOAT)),'1234567890ABCDEFGHIJKLMNOPQRSTUVWXYZ ~!@#$%^&*()_+}{:?><`-=]['''';/.,','1234567890')appamt FROM OP_PATIENTINFODETAILS a,OP_TPADETAILS b,OP_HOSPDETAILS c,OP_PPN_PATADDINFO d WHERE a.refno=b.refno AND a.refno=c.refno AND a.refno=d.refno AND PACKAGE_PROC2 IS NOT NULL AND PACKAGE_RATE2 IS NOT NULL AND  PACKAGE_RATE2 NOT IN('Select') AND a.tpacode=? " + condition + " " + DateCondition + " " +
                                "UNION SELECT  PACKAGE_PROC3 PACKAGE_PRO,PACKAGE_RATE3 PACKAGE_RATE,a.refno,DBO.TRANSLATE(UPPER(treatmentcost),'1234567890ABCDEFGHIJKLMNOPQRSTUVWXYZ ~!@#$%^&*()_+}{:?><`-=]['''';/.,','1234567890')reqamt,DBO.Translate(UPPER(CAST(ISNULL(TOTALAPPAMOUNT ,0)as FLOAT)),'1234567890ABCDEFGHIJKLMNOPQRSTUVWXYZ ~!@#$%^&*()_+}{:?><`-=]['''';/.,','1234567890')appamt FROM OP_PATIENTINFODETAILS a,OP_TPADETAILS b,OP_HOSPDETAILS c,OP_PPN_PATADDINFO d WHERE a.refno=b.refno AND a.refno=c.refno AND a.refno=d.refno AND PACKAGE_PROC3 IS NOT NULL AND PACKAGE_RATE3 IS NOT NULL AND  PACKAGE_RATE3 NOT IN('Select') AND a.tpacode=?  " + condition + " " + DateCondition + " " +
                                "UNION SELECT PACKAGE_PROC4 PACKAGE_PRO,PACKAGE_RATE4 PACKAGE_RATE,a.refno,DBO.TRANSLATE(UPPER(treatmentcost),'1234567890ABCDEFGHIJKLMNOPQRSTUVWXYZ ~!@#$%^&*()_+}{:?><`-=]['''';/.,','1234567890')reqamt,DBO.Translate(UPPER(CAST(ISNULL(TOTALAPPAMOUNT ,0)as FLOAT)),'1234567890ABCDEFGHIJKLMNOPQRSTUVWXYZ ~!@#$%^&*()_+}{:?><`-=]['''';/.,','1234567890')appamt FROM OP_PATIENTINFODETAILS a,OP_TPADETAILS b,OP_HOSPDETAILS c,OP_PPN_PATADDINFO d WHERE a.refno=b.refno AND a.refno=c.refno AND a.refno=d.refno AND PACKAGE_PROC4 IS NOT NULL AND PACKAGE_RATE4 IS NOT NULL AND  PACKAGE_RATE4 NOT IN('Select') AND a.tpacode=? " + condition + " " + DateCondition + " " +
                                "UNION SELECT PACKAGE_PROC5 PACKAGE_PRO,PACKAGE_RATE5 PACKAGE_RATE,a.refno,DBO.TRANSLATE(UPPER(treatmentcost),'1234567890ABCDEFGHIJKLMNOPQRSTUVWXYZ ~!@#$%^&*()_+}{:?><`-=]['''';/.,','1234567890')reqamt,DBO.Translate(UPPER(CAST(ISNULL(TOTALAPPAMOUNT ,0)as FLOAT)),'1234567890ABCDEFGHIJKLMNOPQRSTUVWXYZ ~!@#$%^&*()_+}{:?><`-=]['''';/.,','1234567890')appamt FROM OP_PATIENTINFODETAILS a,OP_TPADETAILS b,OP_HOSPDETAILS c,OP_PPN_PATADDINFO d WHERE a.refno=b.refno AND a.refno=c.refno AND a.refno=d.refno AND PACKAGE_PROC5 IS NOT NULL AND PACKAGE_RATE5 IS NOT NULL AND  PACKAGE_RATE5 NOT IN('Select') AND a.tpacode=? " + condition + " " + DateCondition + ")r GROUP BY PACKAGE_PRO order by volume desc ";
                    }
                    break;
                case "HS":
                    break;
                case "I":
                    break;//done
            }
            cmd = new OleDbCommand(sql, conn);

            switch (entitytype)
            {
                case "T":
                    cmd.Parameters.AddWithValue("@fromparam", FromDate);
                    cmd.Parameters.AddWithValue("@tillparam", ToDate);
                    cmd.Parameters.AddWithValue("@ventitycode", entitycode);
                    if (TpaCode.Length > 3)
                    {
                        cmd.Parameters.AddWithValue("@tpacode", TpaCode);
                    }
                    if (hospcode.Length > 3)
                    {
                        cmd.Parameters.AddWithValue("@hospcode", hospcode);
                    }
                    if (tpazone.Length > 3)
                    {
                        cmd.Parameters.AddWithValue("@TPAZONE", tpazone);
                    }
                    if ((FromDate.Length == 10) && (ToDate.Length == 10))
                    {

                        cmd.Parameters.AddWithValue("@fromparam", FromDate);
                        cmd.Parameters.AddWithValue("@tillparam", ToDate);
                    }

                    cmd.Parameters.AddWithValue("@ventitycode1", entitycode);
                    if (TpaCode.Length > 3)
                    {
                        cmd.Parameters.AddWithValue("@tpacode1", TpaCode);
                    }
                    if (hospcode.Length > 3)
                    {
                        cmd.Parameters.AddWithValue("@hospcode1", hospcode);
                    }
                    if (tpazone.Length > 3)
                    {
                        cmd.Parameters.AddWithValue("@TPAZONE1", tpazone);
                    }
                    if ((FromDate.Length == 10) && (ToDate.Length == 10))
                    {
                        cmd.Parameters.AddWithValue("@fromparam1", FromDate);
                        cmd.Parameters.AddWithValue("@tillparam1", ToDate);
                    }

                    cmd.Parameters.AddWithValue("@ventitycode2", entitycode);
                    if (TpaCode.Length > 3)
                    {
                        cmd.Parameters.AddWithValue("@tpacode2", TpaCode);
                    }
                    if (hospcode.Length > 3)
                    {
                        cmd.Parameters.AddWithValue("@hospcode2", hospcode);
                    }
                    if (tpazone.Length > 3)
                    {
                        cmd.Parameters.AddWithValue("@TPAZONE2", tpazone);
                    }
                    if ((FromDate.Length == 10) && (ToDate.Length == 10))
                    {
                        cmd.Parameters.AddWithValue("@fromparam2", FromDate);
                        cmd.Parameters.AddWithValue("@tillparam2", ToDate);
                    }

                    cmd.Parameters.AddWithValue("@ventitycode3", entitycode);
                    if (TpaCode.Length > 3)
                    {
                        cmd.Parameters.AddWithValue("@tpacode3", TpaCode);
                    }
                    if (hospcode.Length > 3)
                    {
                        cmd.Parameters.AddWithValue("@hospcode3", hospcode);
                    }
                    if (tpazone.Length > 3)
                    {
                        cmd.Parameters.AddWithValue("@TPAZONE3", tpazone);
                    }
                    if ((FromDate.Length == 10) && (ToDate.Length == 10))
                    {
                        cmd.Parameters.AddWithValue("@fromparam3", FromDate);
                        cmd.Parameters.AddWithValue("@tillparam3", ToDate);
                    }

                    cmd.Parameters.AddWithValue("@ventitycode4", entitycode);
                    if (TpaCode.Length > 3)
                    {
                        cmd.Parameters.AddWithValue("@tpacode4", TpaCode);
                    }
                    if (hospcode.Length > 3)
                    {
                        cmd.Parameters.AddWithValue("@hospcode4", hospcode);
                    }
                    if (tpazone.Length > 3)
                    {
                        cmd.Parameters.AddWithValue("@TPAZONE4", tpazone);
                    }
                    if ((FromDate.Length == 10) && (ToDate.Length == 10))
                    {
                        cmd.Parameters.AddWithValue("@fromparam4", FromDate);
                        cmd.Parameters.AddWithValue("@tillparam4", ToDate);
                    }
                    break;
                case "HS":
                    break;
                case "I":
                    break;
            }
            da = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            if (sql.Length > 3)
            {
                da.Fill(dt);
            }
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

    public DataTable ExpandMIS(string entitycode, string entitytype, string msssg, string str1, string str2, string tpazone, string Age1, string Age2, string TAT, string FamilyType, string CardType, string GroupID, string BranchZone, string BranchCode, string PolicyType, string Corporate, string MembType, string status, string Village, string District, string Gender, string TpaCode, string hospcode, string InsCode, string AgentCode, string FromDate, string ToDate, string ValidDate, string viewname, string reqtype, string timetype, string userrole)
    {
        DataTable globalDataTable = null;
        string condition = "";
        string condition1 = "";
        OleDbCommand cmd = null;
        OleDbDataAdapter dataAdapter = null;
        String str = "";    
        string strPar = "";
        try
        {
            string commonquery = "";
            string dateSearchCommand = ValidDate;
            switch (entitytype)
            {
                case "H":
                    if (TpaCode.Length > 3)
                    {
                        condition += " AND a.tpacode =? ";
                    }
                    if (status.Length > 3)
                    {
                        if (reqtype.Contains("Claims"))
                        {
                            condition += " AND c.CLAIMSTATUS =?";
                        }
                        else
                        {
                            condition += " AND c.preauthstatus =?";
                        }
                    }
                    if (tpazone.Length > 3)
                    {
                        condition += " AND a.TPAZONE =?";
                    }

                    if (Gender.Length > 3)
                    {
                        condition += " AND a.pr_sex =? ";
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
                        if (dateSearchCommand.Equals(" and ( (claimsubtime >GETDATE() - 15) OR (claimprotime >GETDATE() - 15) ) "))
                        {
                            dateSearchCommand = " and ( (b.claimsubtime >GETDATE() - 15) OR (c.claimprotime >GETDATE() - 15) ) ";
                        }
                        if (dateSearchCommand.Equals("  and claimsubtime >GETDATE() - 15 "))
                        {
                            dateSearchCommand = "   and b.claimsubtime >GETDATE() - 15  ";
                        }
                        if (dateSearchCommand.Equals("  and claimprotime >GETDATE() - 15 "))
                        {
                            dateSearchCommand = "  and c.claimprotime >GETDATE() - 15 ";
                        }
                        //commonquery = "select a.refno, a.PR_NAME, a.PR_SEX, a.PR_AGE, a.PR_TPA, b.DCNAME hospname, a.TPAZONE, convert(VARCHAR, CAST(  b.ADATE AS DATETIME),103)+' '+RIGHT(convert(VARCHAR, CAST(  b.ADATE AS DATETIME),100),7) ADATE, convert(VARCHAR, b.CLAIMSUBTIME,103)+' '+RIGHT(convert(VARCHAR, b.CLAIMSUBTIME,100),7) datetime , convert(VARCHAR, c.CLAIMPROTIME,103)+' '+RIGHT(convert(VARCHAR, c.CLAIMPROTIME,100),7) authorizedtime , CONVERT(varchar(6),DATEDIFF(second,b.CLAIMSUBTIME,c.CLAIMPROTIME)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,b.CLAIMSUBTIME,c.CLAIMPROTIME) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,b.CLAIMSUBTIME,c.CLAIMPROTIME) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,b.CLAIMSUBTIME,c.CLAIMPROTIME) % 60), 2) timediff, (ROUND(CAST(( CAST(c.CLAIMPROTIME as DATETIME)-CAST(b.CLAIMSUBTIME AS DATETIME)) AS INT )*1440,3)) timediff1, round(CAST(( CAST(c.CLAIMPROTIME as DATETIME)-CAST(b.CLAIMSUBTIME AS DATETIME)) AS INT),0) timediff2, c.CLAIMSTATUS status, b.CLAIMSUBTIME dateorder, c.CLAIMPROTIME dateorder1, '' TATI, c.CLAIMAPPAMOUNT TOTALAPPAMOUNT, a.PR_POLNO, a.PR_POLTYPE poltype, c.TOTALAPPAMOUNT PREAUTHAMT, '' billamt , '' fstsubtime, b.DCCODE hospcode, ''hospadd, a.PR_ADD, a.TPACODE, a.PATIENT_IP_NO ip_opno, d.EARHISOFAILMENT PDIAGNOSIS1, (CASE WHEN CHARINDEX('Years',a.PR_AGE,1)='4' THEN REPLACE(REPLACE(REPLACE(a.PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',a.PR_AGE,1)='3' THEN '0' + REPLACE(REPLACE(REPLACE(a.PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',a.PR_AGE,1) ='0' THEN '0' END END END)agegroup, g.VID, g.VREMARKS CLAIM_REMARKS, convert(VARCHAR, CAST(  f.SUBMIT_DATE AS DATETIME),103)+' '+RIGHT(convert(VARCHAR, CAST(  f.SUBMIT_DATE AS DATETIME),100),7) DRAFT_CREATION_TIME, '' dcaddress from OP_PATIENTINFODETAILS a left outer join OP_HOSPDETAILS b on a.REFNO=b.REFNO left outer join OP_TPADETAILS c on a.REFNO=c.REFNO left outer join OP_PATIENTMEDIDETAIL d on a.REFNO=d.REFNO left outer join OP_PPN_PATADDINFO e on a.REFNO=e.REFNO left outer join OP_PREAUTH_DRAFT f on a.REFNO=f.REFNO left outer join OP_CGHS_CLAIM_VALID g on (a.REFNO=g.REFNO and g.HID=(SELECT MAX(HID)HID FROM OP_CGHS_CLAIM_VALID x where x.REFNO=a.REFNO)) left outer join OP_TPACLAIMSINFO i on (a.REFNO=i.REFNO)  where a.refno IS NOT NULL AND CLAIMSTATUS<>'UNSUBMITTED' AND b.DCCODE=? " + condition + " " + dateSearchCommand + " ORDER BY dateorder DESC ";
                        //commonquery = "select a.refno, a.PR_NAME, a.PR_SEX, a.PR_AGE, a.PR_TPA, b.DCNAME hospname, a.TPAZONE, convert(VARCHAR, CAST(  b.ADATE AS DATETIME),103)+' '+RIGHT(convert(VARCHAR, CAST(  b.ADATE AS DATETIME),100),7) ADATE, convert(VARCHAR, b.CLAIMSUBTIME,103)+' '+RIGHT(convert(VARCHAR, b.CLAIMSUBTIME,100),7) datetime , convert(VARCHAR, c.CLAIMPROTIME,103)+' '+RIGHT(convert(VARCHAR, c.CLAIMPROTIME,100),7) authorizedtime , CONVERT(varchar(6),DATEDIFF(second,b.CLAIMSUBTIME,c.CLAIMPROTIME)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,b.CLAIMSUBTIME,c.CLAIMPROTIME) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,b.CLAIMSUBTIME,c.CLAIMPROTIME) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,b.CLAIMSUBTIME,c.CLAIMPROTIME) % 60), 2) timediff, (ROUND(CAST(( CAST(c.CLAIMPROTIME as DATETIME)-CAST(b.CLAIMSUBTIME AS DATETIME)) AS INT )*1440,3)) timediff1, round(CAST(( CAST(c.CLAIMPROTIME as DATETIME)-CAST(b.CLAIMSUBTIME AS DATETIME)) AS INT),0) timediff2, c.CLAIMSTATUS status, b.CLAIMSUBTIME dateorder, c.CLAIMPROTIME dateorder1, '' TATI, c.CLAIMAPPAMOUNT TOTALAPPAMOUNT, a.PR_POLNO, a.PR_POLTYPE poltype, c.TOTALAPPAMOUNT PREAUTHAMT, '' billamt , '' fstsubtime, b.DCCODE hospcode, ''hospadd, a.PR_ADD, a.TPACODE, a.PATIENT_IP_NO ip_opno, d.EARHISOFAILMENT PDIAGNOSIS1, (CASE WHEN CHARINDEX('Years',a.PR_AGE,1)='4' THEN REPLACE(REPLACE(REPLACE(a.PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',a.PR_AGE,1)='3' THEN '0' + REPLACE(REPLACE(REPLACE(a.PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',a.PR_AGE,1) ='0' THEN '0' END END END)agegroup, g.VID, g.VREMARKS CLAIM_REMARKS, convert(VARCHAR, CAST(  f.SUBMIT_DATE AS DATETIME),103)+' '+RIGHT(convert(VARCHAR, CAST(  f.SUBMIT_DATE AS DATETIME),100),7) DRAFT_CREATION_TIME, '' dcaddress from OP_PATIENTINFODETAILS a left outer join OP_HOSPDETAILS b on a.REFNO=b.REFNO left outer join OP_TPADETAILS c on a.REFNO=c.REFNO left outer join OP_PATIENTMEDIDETAIL d on a.REFNO=d.REFNO left outer join OP_PPN_PATADDINFO e on a.REFNO=e.REFNO left outer join OP_PREAUTH_DRAFT f on a.REFNO=f.REFNO left outer join OP_CGHS_CLAIM_VALID g on (a.REFNO=g.REFNO and g.HID=(SELECT MAX(HID)HID FROM OP_CGHS_CLAIM_VALID x where x.REFNO=a.REFNO)) left outer join OP_TPACLAIMSINFO i on (a.REFNO=i.REFNO) left outer join  OP_CLAIMSHISTORYTABLE ch on (i.REFNO = ch.REFNO and ch.HISTORYID='1') where a.refno IS NOT NULL AND c.CLAIMSTATUS<>'UNSUBMITTED' AND b.DCCODE=? " + condition + " " + dateSearchCommand + " ORDER BY dateorder DESC ";
						commonquery = "select a.refno, a.PR_NAME, a.PR_SEX, a.PR_AGE, a.PR_TPA, b.DCNAME hospname, a.TPAZONE, convert(VARCHAR, CAST(  b.ADATE AS DATETIME),103)+' '+RIGHT(convert(VARCHAR, CAST(  b.ADATE AS DATETIME),100),7) ADATE, convert(VARCHAR, b.CLAIMSUBTIME,103)+' '+RIGHT(convert(VARCHAR, b.CLAIMSUBTIME,100),7) datetime , convert(VARCHAR, c.CLAIMPROTIME,103)+' '+RIGHT(convert(VARCHAR, c.CLAIMPROTIME,100),7) authorizedtime , CONVERT(varchar(6),DATEDIFF(second,b.CLAIMSUBTIME,c.CLAIMPROTIME)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,b.CLAIMSUBTIME,c.CLAIMPROTIME) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,b.CLAIMSUBTIME,c.CLAIMPROTIME) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,b.CLAIMSUBTIME,c.CLAIMPROTIME) % 60), 2) timediff, (ROUND(CAST(( CAST(c.CLAIMPROTIME as DATETIME)-CAST(b.CLAIMSUBTIME AS DATETIME)) AS INT )*1440,3)) timediff1, round(CAST(( CAST(c.CLAIMPROTIME as DATETIME)-CAST(b.CLAIMSUBTIME AS DATETIME)) AS INT),0) timediff2, c.CLAIMSTATUS status, b.CLAIMSUBTIME dateorder, c.CLAIMPROTIME dateorder1, '' TATI, c.CLAIMAPPAMOUNT TOTALAPPAMOUNT, a.PR_POLNO, a.PR_POLTYPE poltype, c.TOTALAPPAMOUNT PREAUTHAMT, '' billamt , '' fstsubtime, b.DCCODE hospcode, ''hospadd, a.PR_ADD, a.TPACODE, a.PATIENT_IP_NO ip_opno, d.EARHISOFAILMENT PDIAGNOSIS1, (CASE WHEN CHARINDEX('Years',a.PR_AGE,1)='4' THEN REPLACE(REPLACE(REPLACE(a.PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',a.PR_AGE,1)='3' THEN '0' + REPLACE(REPLACE(REPLACE(a.PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',a.PR_AGE,1) ='0' THEN '0' END END END)agegroup, g.VID, g.VREMARKS CLAIM_REMARKS, convert(VARCHAR, CAST(  f.SUBMIT_DATE AS DATETIME),103)+' '+RIGHT(convert(VARCHAR, CAST(  f.SUBMIT_DATE AS DATETIME),100),7) DRAFT_CREATION_TIME, '' dcaddress , (select HOSPNAME from MASTERHOSPITAL where HOSPCODE=a.REF_HOSPCODE) Referredhosp , a.REF_DOCTOR ReferredDoctor, a.DOCTORREGNO DoctorRegistrationNumber "
                                      + " ,a.REF_HOSPCODE_ADD,a.REF_HOSPCODE_LOC,a.REF_HOSPCODE_PHNO,a.DATE_OF_REFERAL, b.TREATMENTCOST,convert(VARCHAR, CAST(  ch.CLAIMSUBTIME AS DATETIME),103)+' '+RIGHT(convert(VARCHAR, CAST(  ch.CLAIMSUBTIME AS DATETIME),100),7) Firstsubtime ,xclm.APVR_REMARKS, xclm.CLAIMHEAD_REMARKS,isnull(et.EnrolementTypeDescDisp,'None') EnrolementTypeDescDisp,a.AADHAR_CARD_NO "
                                      +" from OP_PATIENTINFODETAILS a left outer join Tbl_EnrolmentType et on et.EnrolmentTypeID=a.EnrolmentType left outer join OP_HOSPDETAILS b on a.REFNO=b.REFNO left outer join OP_TPADETAILS c on a.REFNO=c.REFNO left outer join OP_PATIENTMEDIDETAIL d on a.REFNO=d.REFNO left outer join OP_PPN_PATADDINFO e on a.REFNO=e.REFNO left outer join OP_PREAUTH_DRAFT f on a.REFNO=f.REFNO left outer join OP_CGHS_CLAIM_VALID g on (a.REFNO=g.REFNO and g.HID=(SELECT MAX(HID)HID FROM OP_CGHS_CLAIM_VALID x where x.REFNO=a.REFNO)) left outer join OP_TPACLAIMSINFO i on (a.REFNO=i.REFNO) left outer join  OP_CLAIMSHISTORYTABLE ch on (i.REFNO = ch.REFNO and ch.HISTORYID='1')"
                                      +" left outer join OP_EXTENDED_CLAIMS xclm on (a.REFNO=xclm.REFNO and xclm.HID=(SELECT MAX(HID)HID FROM OP_EXTENDED_CLAIMS xclm1 where xclm1.REFNO=a.REFNO)) where a.refno IS NOT NULL AND c.CLAIMSTATUS<>'UNSUBMITTED' AND b.DCCODE=? " + condition + " " + dateSearchCommand + " ORDER BY dateorder DESC ";
                    }
                    else
                    {
                        commonquery = "select a.refno refno,a.PR_NAME,a.PR_SEX,a.PR_AGE, a.PR_TPA,b.DCNAME ,a.TPAZONE,b.ADATE,convert(VARCHAR, CAST(  a.DATETIME1 AS DATETIME),103)+' '+RIGHT(convert(VARCHAR, CAST(  a.DATETIME1 AS DATETIME),100),7) DATETIME,convert(VARCHAR,CAST( c.AUTHORIZEDTIME AS DATETIME),103)+' '+RIGHT(convert(VARCHAR,CAST(  c.AUTHORIZEDTIME AS DATETIME),100),7) AUTHORIZEDTIME,CONVERT(varchar(6),DATEDIFF(second,CONVERT(DATETIME,a.DATETIME1,101),CONVERT(DATETIME,c.AUTHORIZEDTIME,101))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CONVERT(DATETIME,c.AUTHORIZEDTIME,101),claimsubtime) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CONVERT(DATETIME,a.DATETIME1,101),CONVERT(DATETIME,c.AUTHORIZEDTIME,101)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CONVERT(DATETIME,a.DATETIME1,101),CONVERT(DATETIME,c.AUTHORIZEDTIME,101)) % 60), 2) TIMEDIFF,(ROUND(CAST(( CAST(c.AUTHORIZEDTIME as DATETIME)-CAST(a.DATETIME1 AS DATETIME)) AS INT )*1440,3)) timediff1,'' timediff2,c.PREAUTHSTATUS STATUS,CONVERT(DATETIME,a.DATETIME1,101)dateorder,CONVERT(DATETIME,c.AUTHORIZEDTIME,101) dateorder1,CONVERT(varchar(6),DATEDIFF(second,CONVERT(DATETIME,b.ADATE,103),a.DATETIME_NEW)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CONVERT(DATETIME,b.ADATE,103),a.DATETIME_NEW) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CONVERT(DATETIME,b.ADATE,103),a.DATETIME_NEW) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CONVERT(DATETIME,b.ADATE,103),a.DATETIME_NEW) % 60), 2) TATI,c.TOTALAPPAMOUNT TOTALAPPAMOUNT,a.PR_POLNO pr_polno,a.PR_POLTYPE POLTYPE,b.TREATMENTCOST billamt,a.PR_ADD pr_add,a.TPACODE,a.PATIENT_IP_NO ip_opno,d.EARHISOFAILMENT PDIAGNOSIS1,b.DCCODE hospcode,(CASE WHEN CHARINDEX('Years',a.PR_AGE,1)='4' THEN REPLACE(REPLACE(REPLACE(a.PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',a.PR_AGE,1)='3' THEN '0' + REPLACE(REPLACE(REPLACE(a.PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',a.PR_AGE,1) ='0' THEN '0' END END END)agegroup,g.VID VID,g.VREMARKS CLAIM_REMARKS,convert(VARCHAR, CAST(  f.SUBMIT_DATE AS DATETIME),103)+' '+RIGHT(convert(VARCHAR, CAST(  f.SUBMIT_DATE AS DATETIME),100),7) DRAFT_CREATION_TIME,h.DATETIME1 fstsubtime,'' dcaddress,a.AADHAR_CARD_NO from OP_PATIENTINFODETAILS a left outer join OP_HOSPDETAILS b on a.REFNO=b.REFNO left outer join OP_TPADETAILS c on a.REFNO=c.REFNO left outer join OP_PATIENTMEDIDETAIL d on a.REFNO=d.REFNO left outer join OP_PPN_PATADDINFO e on a.REFNO=e.REFNO left outer join OP_PREAUTH_DRAFT f on a.REFNO=f.REFNO left outer join OP_CGHS_PREAUTH_VALID g on (a.REFNO=g.REFNO and g.HID=(SELECT MAX(HID)HID FROM OP_CGHS_PREAUTH_VALID x where x.REFNO=a.REFNO)) left outer join OP_HISTORYTABLE h on (a.REFNO=h.REFNO and h.HISTORYID='1')  where a.refno IS NOT NULL AND b.DCCODE= ?" + condition + " " + dateSearchCommand + " ORDER BY dateorder DESC ";
                    }
                    break;

                case "T":
                    if (TpaCode.Length > 3)
                    {
                        condition += " AND a.PR_INSCOMP=?";
                    }
                    if (hospcode.Length > 3)
                    {
                        condition += " AND b.DCCODE=?";
                    }
                    if (status.Length > 3)
                    {
                        if (reqtype.Contains("Claims"))
                        {
                            condition += " AND c.CLAIMSTATUS =?";
                        }
                        else
                        {
                            condition += " AND c.PREAUTHSTATUS =?";
                        }
                    }
                    if (tpazone.Length > 3)
                    {
                        condition += " AND a.TPAZONE =? ";
                    }

                    if (Village.Length > 3)
                    {
                        condition += " AND e.VILLAGE =?";
                    }

                    if (District.Length > 3)
                    {
                        condition += " AND e.DISTRICT =? ";
                    }

                    if (CardType.Length > 3)
                    {
                        condition += " AND e.FAMILYCARDTYPE =? ";
                    }

                    if (FamilyType.Length > 3)
                    {
                        condition += " AND e.FAMILYTYPE = ?";
                    }
                    if (Gender.Length > 3)
                    {
                        condition += " AND a.PR_SEX =?";
                    }
                    if (TAT.Length > 3)
                    {
                        if (reqtype.Contains("Claims"))
                        {
                            if (timetype.Equals("FST"))
                            {
                                condition += " and CAST( CAST(c.claimprotime as DATETIME)-CAST(ch.claimsubtime AS DATETIME) AS INT)>=? and CAST( CAST(c.claimprotime as DATETIME)-CAST(ch.claimsubtime AS DATETIME) AS INT)<? ";
                            }
                            else
                            {
                                condition += " and CAST( CAST(c.CLAIMPROTIME as DATETIME)-CAST(b.CLAIMSUBTIME AS DATETIME) AS INT)>=? and CAST( CAST(c.CLAIMPROTIME as DATETIME)-CAST(b.CLAIMSUBTIME AS DATETIME) AS INT)<? ";
                            }
                        }
                        else
                        {
                            condition += " AND (cast(CAST(c.authorizedtime AS datetime)-cast(a.DATETIME_NEW as datetime) as INT)*24)>=? and (cast(CAST(c.authorizedtime AS datetime)-cast(a.DATETIME_NEW as datetime) as INT)*24)<?  ";
                        }
                    }
                    if (Age1.Length > 3 && Age2.Length > 3)
                    {
                        condition += " AND a.PR_AGE between ? and ? ";
                    }
                    /*if (AgentCode.Length > 3)
                    {
                        condition += " AND z.AGENTNAME  = ? ";
                    }*/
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
                    if (userrole.ToLower().Equals("govt viewer"))
                    {
                        condition += " AND m.OWNERTYPE='Government' ";
                    }
                    if (userrole.ToLower().Equals("govt viewer dme"))
                    {
                        condition += " and m.OWNERTYPE='Government' and m.SERVICETYPE='DME' ";
                    }
                    if (userrole.ToLower().Equals("govt viewer dms"))
                    {
                        condition += " and m.OWNERTYPE='Government' and m.SERVICETYPE='DMS' ";
                    }
                    if (userrole.ToLower().Equals("govt viewer dph"))
                    {
                        condition += " and m.OWNERTYPE='Government' and m.SERVICETYPE='DPH' ";
                    }
                    if (reqtype.Contains("Claims"))
                    {
                        if (timetype.Equals("FST"))
                        {
                            //commonquery = " select a.REFNO,a.PR_NAME,a.PR_SEX,a.PR_AGE,a.TPAZONE,b.DCNAME hospname,mdc.HNO hospadd,mdc.LOC city ,b.TREATDOCTOR ,PATIENTID , a.PATIENT_IP_NO ip_opno,e.MEMBCATEGORY,a.PR_INSCOMP,a.PR_POLNO,a.PR_TPAID,a.PR_ADD,e.VILLAGE,e.DISTRICT,e.FAMILYCARDTYPE,e.FAMILYTYPE,z.AGENTNAME, a.FAMILY_HEAD_NAME EMPLOYEENAME ,a.RELATION ,b.ADATE, ''fstsubtime, CONVERT(VARCHAR,b.CLAIMSUBTIME,103)+' '+RIGHT(CONVERT(VARCHAR,b.CLAIMSUBTIME,100),7) DATETIME, (CONVERT(VARCHAR,cast(c.CLAIMPROTIME as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,CAST( c.CLAIMPROTIME as datetime),100),7)) AUTHORIZEDTIME, CONVERT(varchar(6),DATEDIFF(second,b.CLAIMSUBTIME,c.CLAIMPROTIME)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,b.CLAIMSUBTIME,c.CLAIMPROTIME) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,b.CLAIMSUBTIME,c.CLAIMPROTIME) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,b.CLAIMSUBTIME,c.CLAIMPROTIME) % 60), 2) timediff, c.CLAIMSTATUS STATUS,b.CLAIMSUBTIME dateorder,'' TATI,b.DCCODE hospcode, d.ADAILMENT ,d.EARHISOFAILMENT PDIAGNOSIS1,b.PACKAGE_PRO,b.PACKAGE_RATE, c.TOTALAPPAMOUNT Preauthamt,'' billamt, j.BILLTOT, j.APVR_AMT,(CASE j.CMO_AMT when NULL then NULL else (j.CMO_AMT - j.APVR_AMT) end ) CMODIFF_AMT,j.CMO_AMT,(CASE j.CLAIMHEAD_AMT when NULL then NULL else (j.CLAIMHEAD_AMT - j.APVR_AMT) end )CLAIMHEADDIFF_AMT,j.CLAIMHEAD_AMT,c.CLAIMAPPAMOUNT TOTALAPPAMOUNT ,  j.APVR_BY [Approved By],j.CMO_STATUS [CMO Status],j.CMO_BY [CMO ID],j.CLAIMHEAD_STATUS [ClaimsHead Status],j.CLAIMHEAD_BY [Claimhead ID],c.REMARKS from OP_PATIENTINFODETAILS a left outer join OP_HOSPDETAILS b on a.REFNO=b.REFNO left outer join OP_TPADETAILS c on a.REFNO=c.REFNO left outer join OP_PATIENTMEDIDETAIL d on a.REFNO=d.REFNO left outer join OP_PPN_PATADDINFO e on a.REFNO=e.REFNO left outer join OP_PREAUTH_DRAFT f on a.REFNO=f.REFNO left outer join OP_CGHS_CLAIM_VALID g on (a.REFNO=g.REFNO and g.HID=(SELECT MAX(HID)HID FROM OP_CGHS_PREAUTH_VALID x where x.REFNO=a.REFNO)) left outer join OP_TPACLAIMSINFO i on (a.REFNO=i.REFNO) left outer join OP_EXTENDED_CLAIMS j on (a.REFNO=j.REFNO and b.CLAIM_HIST_TABLE_SZ=j.HID) LEFT OUTER JOIN MASTERINSURANCECOMPANY mc ON(a.PR_INSCOMP=mc.INSCOMPNAME)  left outer join OP_CLAIMSHISTORYTABLE k on (a.REFNO = k.REFNO and k.HISTORYID='1') left outer join MASTERDCLAB mdc on mdc.DCLABCODE = b.DCCODE LEFT OUTER JOIN PAYER_MEMBDEMOGRAPHIC z ON (z.memberid=a.PR_TPAID)  where a.REFNO is not null and c.CLAIMSTATUS <>'UNSUBMITTED' And a.TPACODE=? " + condition + " " + dateSearchCommand + " ORDER BY dateorder DESC ";         //changed on 13/02/2013
                            //commonquery = " select a.REFNO,a.PR_NAME,a.PR_SEX,a.PR_AGE,a.TPAZONE,b.DCNAME hospname,mdc.HNO hospadd,mdc.LOC city ,b.TREATDOCTOR ,PATIENTID , a.PATIENT_IP_NO ip_opno,e.MEMBCATEGORY,a.PR_INSCOMP,a.PR_POLNO,a.PR_TPAID,a.PR_ADD,e.VILLAGE,e.DISTRICT,e.FAMILYCARDTYPE,e.FAMILYTYPE,z.AGENTNAME, a.FAMILY_HEAD_NAME EMPLOYEENAME ,a.RELATION ,CONVERT(VARCHAR,i.ADATE,103)+' '+RIGHT(CONVERT(VARCHAR,i.ADATE,100),7) ADATE, ''fstsubtime, CONVERT(VARCHAR,b.CLAIMSUBTIME,103)+' '+RIGHT(CONVERT(VARCHAR,b.CLAIMSUBTIME,100),7) DATETIME, (CONVERT(VARCHAR,cast(c.CLAIMPROTIME as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,CAST( c.CLAIMPROTIME as datetime),100),7)) AUTHORIZEDTIME, CONVERT(varchar(6),DATEDIFF(second,b.CLAIMSUBTIME,c.CLAIMPROTIME)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,b.CLAIMSUBTIME,c.CLAIMPROTIME) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,b.CLAIMSUBTIME,c.CLAIMPROTIME) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,b.CLAIMSUBTIME,c.CLAIMPROTIME) % 60), 2) timediff, c.CLAIMSTATUS STATUS,b.CLAIMSUBTIME dateorder,'' TATI,b.DCCODE hospcode, d.ADAILMENT ,d.EARHISOFAILMENT PDIAGNOSIS1,b.PACKAGE_PRO,b.PACKAGE_RATE, c.TOTALAPPAMOUNT Preauthamt,'' billamt, j.BILLTOT, j.APVR_AMT,(CASE j.CMO_AMT when NULL then NULL else (j.CMO_AMT - j.APVR_AMT) end ) CMODIFF_AMT,j.CMO_AMT,(CASE j.CLAIMHEAD_AMT when NULL then NULL else (j.CLAIMHEAD_AMT - j.APVR_AMT) end )CLAIMHEADDIFF_AMT,j.CLAIMHEAD_AMT,c.CLAIMAPPAMOUNT TOTALAPPAMOUNT ,  j.APVR_BY [Approved By],j.CMO_STATUS [CMO Status],j.CMO_BY [CMO ID],j.CLAIMHEAD_STATUS [ClaimsHead Status],j.CLAIMHEAD_BY [Claimhead ID],c.REMARKS from OP_PATIENTINFODETAILS a left outer join OP_HOSPDETAILS b on a.REFNO=b.REFNO left outer join OP_TPADETAILS c on a.REFNO=c.REFNO left outer join OP_PATIENTMEDIDETAIL d on a.REFNO=d.REFNO left outer join OP_PPN_PATADDINFO e on a.REFNO=e.REFNO left outer join OP_PREAUTH_DRAFT f on a.REFNO=f.REFNO left outer join OP_CGHS_CLAIM_VALID g on (a.REFNO=g.REFNO and g.HID=(SELECT MAX(HID)HID FROM OP_CGHS_PREAUTH_VALID x where x.REFNO=a.REFNO)) left outer join OP_TPACLAIMSINFO i on (a.REFNO=i.REFNO) left outer join OP_EXTENDED_CLAIMS j on (a.REFNO=j.REFNO and b.CLAIM_HIST_TABLE_SZ=j.HID) LEFT OUTER JOIN MASTERINSURANCECOMPANY mc ON(a.PR_INSCOMP=mc.INSCOMPNAME)  left outer join OP_CLAIMSHISTORYTABLE k on (a.REFNO = k.REFNO and k.HISTORYID='1') left outer join MASTERHOSPITAL mdc on mdc.HOSPCODE = b.DCCODE LEFT OUTER JOIN PAYER_MEMBDEMOGRAPHIC z ON (z.memberid=a.PR_TPAID)  where a.REFNO is not null and c.CLAIMSTATUS <>'UNSUBMITTED' And a.TPACODE=? " + condition + " " + dateSearchCommand + " ORDER BY dateorder DESC ";     //changed on 28/02/2013
                            //commonquery = "select a.REFNO,a.PR_NAME,a.PR_SEX,a.PR_AGE,a.TPAZONE,b.DCNAME hospname,mdc.HNO hospadd,mdc.LOC city ,b.TREATDOCTOR ,PATIENTID , a.PATIENT_IP_NO ip_opno,e.MEMBCATEGORY,a.PR_INSCOMP,a.PR_POLNO,a.PR_TPAID,a.PR_ADD,e.VILLAGE,e.DISTRICT,e.FAMILYCARDTYPE,e.FAMILYTYPE,z.AGENTNAME, a.FAMILY_HEAD_NAME EMPLOYEENAME ,a.RELATION ,CONVERT(VARCHAR,i.ADATE,103)+' '+RIGHT(CONVERT(VARCHAR,i.ADATE,100),7) ADATE, ''fstsubtime, CONVERT(VARCHAR,b.CLAIMSUBTIME,103)+' '+RIGHT(CONVERT(VARCHAR,b.CLAIMSUBTIME,100),7) DATETIME, (CONVERT(VARCHAR,cast(c.CLAIMPROTIME as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,CAST( c.CLAIMPROTIME as datetime),100),7)) AUTHORIZEDTIME, CONVERT(varchar(6),DATEDIFF(second,b.CLAIMSUBTIME,c.CLAIMPROTIME)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,b.CLAIMSUBTIME,c.CLAIMPROTIME) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,b.CLAIMSUBTIME,c.CLAIMPROTIME) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,b.CLAIMSUBTIME,c.CLAIMPROTIME) % 60), 2) timediff, c.CLAIMSTATUS STATUS,b.CLAIMSUBTIME dateorder,'' TATI,b.DCCODE hospcode, d.ADAILMENT Ailment,d.EARHISOFAILMENT PDIAGNOSIS1,b.PACKAGE_PRO,b.PACKAGE_RATE, c.TOTALAPPAMOUNT Preauthamt,'' billamt, j.BILLTOT, j.APVR_AMT,(CASE j.CMO_AMT when NULL then NULL else (j.CMO_AMT - j.APVR_AMT) end ) CMODIFF_AMT,j.CMO_AMT,(CASE j.CLAIMHEAD_AMT when NULL then NULL else (j.CLAIMHEAD_AMT - j.APVR_AMT) end )CLAIMHEADDIFF_AMT,j.CLAIMHEAD_AMT,c.CLAIMAPPAMOUNT TOTALAPPAMOUNT ,  j.APVR_BY [Approved By],j.CMO_STATUS [CMO Status],j.CMO_BY [CMO ID],j.CLAIMHEAD_STATUS [ClaimsHead Status],j.CLAIMHEAD_BY [Claimhead ID],c.REMARKS from  OP_PATIENTINFODETAILS a left outer join  OP_HOSPDETAILS b on a.REFNO=b.REFNO left outer join  OP_TPADETAILS c on a.REFNO=c.REFNO left outer join  OP_PATIENTMEDIDETAIL d on a.REFNO=d.REFNO left outer join  OP_PPN_PATADDINFO e on a.REFNO=e.REFNO left outer join  OP_PREAUTH_DRAFT f on a.REFNO=f.REFNO left outer join  OP_CGHS_CLAIM_VALID g on (a.REFNO=g.REFNO and g.HID=(SELECT MAX(HID)HID FROM OP_CGHS_PREAUTH_VALID x where x.REFNO=a.REFNO)) left outer join OP_TPACLAIMSINFO i on (a.REFNO=i.REFNO) left outer join  OP_EXTENDED_CLAIMS j on (a.REFNO=j.REFNO and b.CLAIM_HIST_TABLE_SZ=j.HID) LEFT OUTER JOIN  MASTERINSURANCECOMPANY mc ON(a.PR_INSCOMP=mc.INSCOMPNAME)  left outer join  OP_CLAIMSHISTORYTABLE ch on (a.REFNO = ch.REFNO and ch.HISTORYID='1')  left outer join  MASTERHOSPITAL mdc on mdc.HOSPCODE = b.DCCODE LEFT OUTER JOIN  PAYER_MEMBDEMOGRAPHIC z ON (z.memberid=a.PR_TPAID)  where a.REFNO is not null and c.CLAIMSTATUS <>'UNSUBMITTED' And a.TPACODE=? " + condition + " " + dateSearchCommand + " ORDER BY dateorder DESC ";  
							commonquery= "select a.REFNO,a.PR_NAME,a.PR_SEX,a.PR_AGE,a.TPAZONE,b.DCNAME hospname,mdc.HNO hospadd,mdc.LOC city ,b.TREATDOCTOR ,PATIENTID , a.PATIENT_IP_NO ip_opno,e.MEMBCATEGORY,"
                                        +" a.PR_INSCOMP,a.PR_POLNO,a.PR_TPAID,a.PR_ADD,e.VILLAGE,e.DISTRICT,e.FAMILYCARDTYPE,e.FAMILYTYPE,'' AGENTNAME, a.FAMILY_HEAD_NAME EMPLOYEENAME ,a.RELATION "
                                        +" , CONVERT(VARCHAR,i.ADATE,103)+' ' "
                                        +" +RIGHT(CONVERT(VARCHAR,i.ADATE,100),7) ADATE, ''fstsubtime, CONVERT(VARCHAR,b.CLAIMSUBTIME,103)+' '+RIGHT(CONVERT(VARCHAR,b.CLAIMSUBTIME,100),7) DATETIME, "
                                        +" (CONVERT(VARCHAR,cast(c.CLAIMPROTIME as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,CAST( c.CLAIMPROTIME as datetime),100),7)) AUTHORIZEDTIME, "
                                        +" CONVERT(varchar(6),DATEDIFF(second,b.CLAIMSUBTIME,c.CLAIMPROTIME)/86400) + ' ' + "
                                        +" RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,b.CLAIMSUBTIME,c.CLAIMPROTIME) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), "
                                        +" ((DATEDIFF(second,b.CLAIMSUBTIME,c.CLAIMPROTIME) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,b.CLAIMSUBTIME,c.CLAIMPROTIME) % 60), 2) "
                                        +" timediff, c.CLAIMSTATUS STATUS,b.CLAIMSUBTIME dateorder,'' TATI,b.DCCODE hospcode, d.ADAILMENT Aliment ,d.EARHISOFAILMENT PDIAGNOSIS1,b.PACKAGE_PRO,b.PACKAGE_RATE, " 
                                        +" c.TOTALAPPAMOUNT Preauthamt,'' billamt, j.BILLTOT, j.APVR_AMT,(CASE j.CMO_AMT when NULL then NULL else (j.CMO_AMT - j.APVR_AMT) end ) CMODIFF_AMT,j.CMO_AMT, "
                                        +" (CASE j.CLAIMHEAD_AMT when NULL then NULL else (j.CLAIMHEAD_AMT - j.APVR_AMT) end )CLAIMHEADDIFF_AMT,j.CLAIMHEAD_AMT,c.CLAIMAPPAMOUNT TOTALAPPAMOUNT , " 
                                        +" j.APVR_BY [Approved By],j.CMO_STATUS [CMO Status],j.CMO_BY [CMO ID],j.CLAIMHEAD_STATUS [ClaimsHead Status],j.CLAIMHEAD_BY [Claimhead ID],c.REMARKS "
                                        +" ,(select HOSPNAME from MASTERHOSPITAL where HOSPCODE=a.REF_HOSPCODE) Referredhosp , a.REF_DOCTOR ReferredDoctor, a.DOCTORREGNO DoctorRegistrationNumber "
                                        +" ,a.REF_HOSPCODE_ADD,a.REF_HOSPCODE_LOC,a.REF_HOSPCODE_PHNO,a.DATE_OF_REFERAL, b.TREATMENTCOST,convert(VARCHAR, CAST(  ch.CLAIMSUBTIME AS DATETIME),103)+' '+RIGHT(convert(VARCHAR, CAST(  ch.CLAIMSUBTIME AS DATETIME),100),7) Firstsubtime "
                                        + " ,xclm.APVR_REMARKS, xclm.CLAIMHEAD_REMARKS,isnull(et.EnrolementTypeDescDisp,'None') EnrolementTypeDescDisp,a.AADHAR_CARD_NO from "
                                        +" OP_PATIENTINFODETAILS a left outer join Tbl_EnrolmentType et on et.EnrolmentTypeID=a.EnrolmentType left outer join  OP_HOSPDETAILS b on a.REFNO=b.REFNO left outer join  OP_TPADETAILS c on a.REFNO=c.REFNO left outer join  OP_PATIENTMEDIDETAIL d "
                                        +" on a.REFNO=d.REFNO left outer join  OP_PPN_PATADDINFO e on a.REFNO=e.REFNO left outer join  OP_PREAUTH_DRAFT f on a.REFNO=f.REFNO left outer join  OP_CGHS_CLAIM_VALID g "
                                        +" on (a.REFNO=g.REFNO and g.HID=(SELECT MAX(HID)HID FROM OP_CGHS_PREAUTH_VALID x where x.REFNO=a.REFNO)) left outer join OP_TPACLAIMSINFO i on (a.REFNO=i.REFNO) "
                                        +" left outer join  OP_EXTENDED_CLAIMS j on (a.REFNO=j.REFNO and b.CLAIM_HIST_TABLE_SZ=j.HID) LEFT OUTER JOIN  MASTERINSURANCECOMPANY mc ON(a.PR_INSCOMP=mc.INSCOMPNAME)  "
                                        +" left outer join  OP_CLAIMSHISTORYTABLE ch on (a.REFNO = ch.REFNO and ch.HISTORYID='1') "
                                        +" left outer join OP_EXTENDED_CLAIMS xclm on (c.REFNO=xclm.REFNO and xclm.HID=(SELECT MAX(HID)HID FROM OP_EXTENDED_CLAIMS xclm1 where xclm1.REFNO=c.REFNO)) "
                                        +" left outer join  MASTERHOSPITAL mdc on mdc.HOSPCODE = b.DCCODE "
                                        +" where a.REFNO is not null and c.CLAIMSTATUS <>'UNSUBMITTED' " 
                                        +" And a.TPACODE=? " + condition + " " + dateSearchCommand + " ORDER BY dateorder DESC ";
				
                        }
                        else
                        {
                            //commonquery = "select a.REFNO,a.PR_NAME,a.PR_SEX,a.PR_AGE,a.TPAZONE,b.DCNAME hospname,mdc.HNO hospadd,mdc.LOC city ,b.TREATDOCTOR ,PATIENTID , a.PATIENT_IP_NO ip_opno,e.MEMBCATEGORY,a.PR_INSCOMP,a.PR_POLNO,a.PR_TPAID,a.PR_ADD,e.VILLAGE,e.DISTRICT,e.FAMILYCARDTYPE,e.FAMILYTYPE,z.AGENTNAME, a.FAMILY_HEAD_NAME EMPLOYEENAME ,a.RELATION ,b.ADATE, ''fstsubtime, CONVERT(VARCHAR,b.CLAIMSUBTIME,103)+' '+RIGHT(CONVERT(VARCHAR,b.CLAIMSUBTIME,100),7) DATETIME, (CONVERT(VARCHAR,cast(c.CLAIMPROTIME as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,CAST( c.CLAIMPROTIME as datetime),100),7)) AUTHORIZEDTIME, CONVERT(varchar(6),DATEDIFF(second,b.CLAIMSUBTIME,c.CLAIMPROTIME)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,b.CLAIMSUBTIME,c.CLAIMPROTIME) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,b.CLAIMSUBTIME,c.CLAIMPROTIME) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,b.CLAIMSUBTIME,c.CLAIMPROTIME) % 60), 2) timediff, c.CLAIMSTATUS STATUS,claimsubtime dateorder,'' TATI,b.DCCODE hospcode, d.ADAILMENT ,d.EARHISOFAILMENT PDIAGNOSIS1,b.PACKAGE_PRO,b.PACKAGE_RATE, c.TOTALAPPAMOUNT Preauthamt,'' billamt, j.BILLTOT, j.APVR_AMT,(CASE j.CMO_AMT when NULL then NULL else (j.CMO_AMT - j.APVR_AMT) end ) CMODIFF_AMT,j.CMO_AMT,(CASE j.CLAIMHEAD_AMT when NULL then NULL else (j.CLAIMHEAD_AMT - j.APVR_AMT) end )CLAIMHEADDIFF_AMT,j.CLAIMHEAD_AMT,c.CLAIMAPPAMOUNT TOTALAPPAMOUNT , j.APVR_BY [Approved By],j.CMO_STATUS [CMO Status],j.CMO_BY [CMO ID],j.CLAIMHEAD_STATUS [ClaimsHead Status],j.CLAIMHEAD_BY [Claimhead ID],c.REMARKS from OP_PATIENTINFODETAILS a left outer join OP_HOSPDETAILS b on a.REFNO=b.REFNO left outer join OP_TPADETAILS c on a.REFNO=c.REFNO left outer join OP_PATIENTMEDIDETAIL d on a.REFNO=d.REFNO left outer join OP_PPN_PATADDINFO e on a.REFNO=e.REFNO left outer join OP_PREAUTH_DRAFT f on a.REFNO=f.REFNO left outer join OP_CGHS_CLAIM_VALID g on (a.REFNO=g.REFNO and g.HID=(SELECT MAX(HID)HID FROM OP_CGHS_PREAUTH_VALID x where x.REFNO=a.REFNO)) left outer join OP_TPACLAIMSINFO i on (a.REFNO=i.REFNO) left outer join OP_EXTENDED_CLAIMS j on (a.REFNO=j.REFNO and b.CLAIM_HIST_TABLE_SZ=j.HID) LEFT OUTER JOIN MASTERINSURANCECOMPANY mc ON(a.PR_INSCOMP=mc.INSCOMPNAME)  left outer join MASTERDCLAB mdc on mdc.DCLABCODE = b.DCCODE LEFT OUTER JOIN PAYER_MEMBDEMOGRAPHIC z ON (z.memberid=a.PR_TPAID) where a.REFNO is not null and c.CLAIMSTATUS <>'UNSUBMITTED' And a.TPACODE=? " + condition + " " + dateSearchCommand + " ORDER BY dateorder DESC ";       //changed on 13/02/2013
                            //commonquery = "select a.REFNO,a.PR_NAME,a.PR_SEX,a.PR_AGE,a.TPAZONE,b.DCNAME hospname,mdc.HNO hospadd,mdc.LOC city ,b.TREATDOCTOR ,PATIENTID , a.PATIENT_IP_NO ip_opno,e.MEMBCATEGORY,a.PR_INSCOMP,a.PR_POLNO,a.PR_TPAID,a.PR_ADD,e.VILLAGE,e.DISTRICT,e.FAMILYCARDTYPE,e.FAMILYTYPE,z.AGENTNAME, a.FAMILY_HEAD_NAME EMPLOYEENAME ,a.RELATION ,CONVERT(VARCHAR,i.ADATE,103)+' '+RIGHT(CONVERT(VARCHAR,i.ADATE,100),7) ADATE, ''fstsubtime, CONVERT(VARCHAR,b.CLAIMSUBTIME,103)+' '+RIGHT(CONVERT(VARCHAR,b.CLAIMSUBTIME,100),7) DATETIME, (CONVERT(VARCHAR,cast(c.CLAIMPROTIME as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,CAST( c.CLAIMPROTIME as datetime),100),7)) AUTHORIZEDTIME, CONVERT(varchar(6),DATEDIFF(second,b.CLAIMSUBTIME,c.CLAIMPROTIME)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,b.CLAIMSUBTIME,c.CLAIMPROTIME) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,b.CLAIMSUBTIME,c.CLAIMPROTIME) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,b.CLAIMSUBTIME,c.CLAIMPROTIME) % 60), 2) timediff, c.CLAIMSTATUS STATUS,claimsubtime dateorder,'' TATI,b.DCCODE hospcode, d.ADAILMENT Ailment,d.EARHISOFAILMENT PDIAGNOSIS1,b.PACKAGE_PRO,b.PACKAGE_RATE, c.TOTALAPPAMOUNT Preauthamt,'' billamt, j.BILLTOT, j.APVR_AMT,(CASE j.CMO_AMT when NULL then NULL else (j.CMO_AMT - j.APVR_AMT) end ) CMODIFF_AMT,j.CMO_AMT,(CASE j.CLAIMHEAD_AMT when NULL then NULL else (j.CLAIMHEAD_AMT - j.APVR_AMT) end )CLAIMHEADDIFF_AMT,j.CLAIMHEAD_AMT,c.CLAIMAPPAMOUNT TOTALAPPAMOUNT , j.APVR_BY [Approved By],j.CMO_STATUS [CMO Status],j.CMO_BY [CMO ID],j.CLAIMHEAD_STATUS [ClaimsHead Status],j.CLAIMHEAD_BY [Claimhead ID],c.REMARKS from OP_PATIENTINFODETAILS a left outer join OP_HOSPDETAILS b on a.REFNO=b.REFNO left outer join OP_TPADETAILS c on a.REFNO=c.REFNO left outer join OP_PATIENTMEDIDETAIL d on a.REFNO=d.REFNO left outer join OP_PPN_PATADDINFO e on a.REFNO=e.REFNO left outer join OP_PREAUTH_DRAFT f on a.REFNO=f.REFNO left outer join OP_CGHS_CLAIM_VALID g on (a.REFNO=g.REFNO and g.HID=(SELECT MAX(HID)HID FROM OP_CGHS_PREAUTH_VALID x where x.REFNO=a.REFNO)) left outer join OP_TPACLAIMSINFO i on (a.REFNO=i.REFNO) left outer join OP_EXTENDED_CLAIMS j on (a.REFNO=j.REFNO and b.CLAIM_HIST_TABLE_SZ=j.HID) LEFT OUTER JOIN MASTERINSURANCECOMPANY mc ON(a.PR_INSCOMP=mc.INSCOMPNAME)  left outer join MASTERHOSPITAL mdc on mdc.HOSPCODE = b.DCCODE LEFT OUTER JOIN PAYER_MEMBDEMOGRAPHIC z ON (z.memberid=a.PR_TPAID) where a.REFNO is not null and c.CLAIMSTATUS <>'UNSUBMITTED' And a.TPACODE=? " + condition + " " + dateSearchCommand + " ORDER BY dateorder DESC ";
							commonquery="select a.REFNO,a.PR_NAME,a.PR_SEX,a.PR_AGE,a.TPAZONE,b.DCNAME hospname,mdc.HNO hospadd,mdc.LOC city "
                                        +" ,b.TREATDOCTOR ,PATIENTID , a.PATIENT_IP_NO ip_opno,e.MEMBCATEGORY,a.PR_INSCOMP,a.PR_POLNO,a.PR_TPAID,a.PR_ADD,e.VILLAGE,e.DISTRICT,e.FAMILYCARDTYPE,e.FAMILYTYPE,'' AGENTNAME,"
                                        +" a.FAMILY_HEAD_NAME EMPLOYEENAME ,a.RELATION ,"
                                        +" CONVERT(VARCHAR,i.ADATE,103)+' '+RIGHT(CONVERT(VARCHAR,i.ADATE,100),7) ADATE, ''fstsubtime, CONVERT(VARCHAR,b.CLAIMSUBTIME,103)+' '"
                                        +" +RIGHT(CONVERT(VARCHAR,b.CLAIMSUBTIME,100),7) DATETIME, (CONVERT(VARCHAR,cast(c.CLAIMPROTIME as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,CAST( c.CLAIMPROTIME as datetime),"
                                        +" 100),7)) AUTHORIZEDTIME, CONVERT(varchar(6),DATEDIFF(second,b.CLAIMSUBTIME,c.CLAIMPROTIME)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,b.CLAIMSUBTIME "
                                        +" ,c.CLAIMPROTIME) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,b.CLAIMSUBTIME,c.CLAIMPROTIME) % 86400)%3600) / 60), 2) + ':' "
                                        +" + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,b.CLAIMSUBTIME,c.CLAIMPROTIME) % 60), 2) timediff, c.CLAIMSTATUS STATUS,b.claimsubtime dateorder,'' TATI "
	                                    +" ,b.DCCODE hospcode, d.ADAILMENT Aliment ,d.EARHISOFAILMENT PDIAGNOSIS1,b.PACKAGE_PRO,b.PACKAGE_RATE, c.TOTALAPPAMOUNT Preauthamt,'' billamt, j.BILLTOT,  "
	                                    +" j.APVR_AMT,(CASE j.CMO_AMT when NULL then NULL else (j.CMO_AMT - j.APVR_AMT) end ) CMODIFF_AMT,j.CMO_AMT,(CASE j.CLAIMHEAD_AMT when NULL then NULL else "
	                                    +" (j.CLAIMHEAD_AMT - j.APVR_AMT) end )CLAIMHEADDIFF_AMT,j.CLAIMHEAD_AMT,c.CLAIMAPPAMOUNT TOTALAPPAMOUNT , j.APVR_BY [Approved By],j.CMO_STATUS [CMO Status], "
	                                    +" j.CMO_BY [CMO ID],j.CLAIMHEAD_STATUS [ClaimsHead Status],j.CLAIMHEAD_BY [Claimhead ID],c.REMARKS " 
	                                    +" ,(select HOSPNAME from MASTERHOSPITAL where HOSPCODE=a.REF_HOSPCODE) Referredhosp , a.REF_DOCTOR ReferredDoctor, a.DOCTORREGNO DoctorRegistrationNumber ,a.REF_HOSPCODE_ADD, "
	                                    +" a.REF_HOSPCODE_LOC,a.REF_HOSPCODE_PHNO,a.DATE_OF_REFERAL, b.TREATMENTCOST,convert(VARCHAR, CAST(  ch.CLAIMSUBTIME AS DATETIME),103)+' '+RIGHT(convert(VARCHAR, CAST(  ch.CLAIMSUBTIME AS DATETIME),100),7) Firstsubtime "
                                        + " ,xclm.APVR_REMARKS, xclm.CLAIMHEAD_REMARKS,isnull(et.EnrolementTypeDescDisp,'None') EnrolementTypeDescDisp,a.AADHAR_CARD_NO "
	                                    +" from OP_PATIENTINFODETAILS a left outer join Tbl_EnrolmentType et on et.EnrolmentTypeID=a.EnrolmentType left outer join OP_HOSPDETAILS  "
	                                    +" b on a.REFNO=b.REFNO left outer join OP_TPADETAILS c on a.REFNO=c.REFNO inner join MASTERHOSPITAL m on m.HOSPCODE=c.HOSPODE left outer join OP_PATIENTMEDIDETAIL d on a.REFNO=d.REFNO left outer join OP_PPN_PATADDINFO e "
	                                    +" on a.REFNO=e.REFNO left outer join OP_PREAUTH_DRAFT f on a.REFNO=f.REFNO left outer join OP_CGHS_CLAIM_VALID g on (a.REFNO=g.REFNO and g.HID=(SELECT MAX(HID)HID "
	                                    +" FROM OP_CGHS_PREAUTH_VALID x where x.REFNO=a.REFNO)) "
	                                    +" left outer join  OP_CLAIMSHISTORYTABLE ch on (a.REFNO = ch.REFNO and ch.HISTORYID='1')"
	                                    +" left outer join OP_EXTENDED_CLAIMS xclm on (c.REFNO=xclm.REFNO and xclm.HID=(SELECT MAX(HID)HID FROM OP_EXTENDED_CLAIMS xclm1 where xclm1.REFNO=c.REFNO)) "
	                                    +" left outer join OP_TPACLAIMSINFO i on (a.REFNO=i.REFNO) left outer join OP_EXTENDED_CLAIMS j on (a.REFNO=j.REFNO "
	                                    +" and b.CLAIM_HIST_TABLE_SZ=j.HID) LEFT OUTER JOIN MASTERINSURANCECOMPANY mc ON(a.PR_INSCOMP=mc.INSCOMPNAME)  left outer join MASTERHOSPITAL mdc on mdc.HOSPCODE = "
	                                    +" b.DCCODE where a.REFNO is not null and c.CLAIMSTATUS <>'UNSUBMITTED' And a.TPACODE=? " +
	                                    condition + " " + dateSearchCommand + " ORDER BY dateorder DESC ";
                        
                        }
                    }
                    else
                    {
                        if ((entitycode.Contains("CGHS")) || (entitycode.Contains("ECHS")))
                        {
                            //commonquery = "SELECT a.*,CONVERT(VARCHAR,b.datetime1,103)+' '+ RIGHT(CONVERT(VARCHAR,b.DATETIME1,100),7) FirstDATE,''hospadd FROM ( SELECT a.refno,pr_name,hospname,pr_tpa,TPAZONE,pr_corp,adate,ddate,CONVERT(VARCHAR,DATETIME_NEW,103)+' '+ RIGHT(CONVERT(VARCHAR,DATETIME_NEW,100),7) DATETIME ,CONVERT(VARCHAR,authorizedtime,103)+' '+ RIGHT(CONVERT(VARCHAR,authorizedtime,100),7) AUTHORIZEDTIME, CONVERT(varchar(6),DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 60), 2) timediff,(ROUND(CAST(( CAST(authorizedtime as DATETIME)-CAST(DATETIME_NEW AS DATETIME)) AS INT )*1440,3)) timediff1,round(CAST(( CAST(authorizedtime as DATETIME)-CAST(DATETIME_NEW AS DATETIME)) AS INT)*24,0) timediff2,preauthstatus status, DATETIME_NEW dateorder,CONVERT(DATETIME,authorizedtime,101) dateorder1,CONVERT(VARCHAR,b.VTIME,103)+' '+ RIGHT(CONVERT(VARCHAR,b.VTIME,100),7) VALID_TIME,b.vtime dateorder2,CONVERT(varchar(6),DATEDIFF(second,b.vtime,DATETIME_NEW)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,b.vtime,DATETIME_NEW) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,b.vtime,DATETIME_NEW) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,b.vtime,DATETIME_NEW) % 60), 2) TAT_V,CONVERT(varchar(6),DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 60), 2) TATI,TOTALAPPAMOUNT,b.VREMARKS Validator_remarks,CASE WHEN tparesponse  IS  NULL THEN ''  ELSE REMARKSP END payer_remarks,vid,pr_add,ip_opno,PDIAGNOSIS1,(CASE WHEN CHARINDEX('Years',pr_age,1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1)='3' THEN '0' + REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1) ='0' THEN '0' END END END)agegroup FROM " + viewname + " a LEFT OUTER JOIN CGHS_PREAUTH_VALID b ON (a.REFNO=b.REFNO AND a.HIST_TABLE_SIZE=b.HID) WHERE a.refno IS NOT NULL " + condition + " " + dateSearchCommand + " )a ,HISTORYTABLE b WHERE a.REFNO=b.REFNO AND b.historyid='1' and a.refno is not null  " + condition1 + " ORDER BY dateorder DESC ";
                        }
                        else
                        {
                            if (timetype.Equals("FST"))
                            {
                                commonquery = "select a.DATETIME_NEW dateorder ,a.REFNO ,a.PR_NAME ,a.PR_SEX ,a.PR_AGE ,a.TPAZONE ,b.DCNAME hospname ,mdc.HNO hospadd ,mdc.LOC city ,b.TREATDOCTOR ,a.PATIENT_IP_NO ip_opno,e.MEMBCATEGORY ,a.PR_INSCOMP ,a.PR_POLNO ,a.PR_TPAID ,a.PR_ADD ,e.VILLAGE ,e.DISTRICT ,e.FAMILYCARDTYPE ,e.FAMILYTYPE ,'' AGENTNAME ,a.FAMILY_HEAD_NAME EMPLOYEENAME,a.RELATION ,CONVERT(VARCHAR,cast(b.ADATE as datetime),103)ADATE ,(CONVERT(VARCHAR,cast(h.DATETIME1 as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,CAST( h.DATETIME1 as datetime),100),7)) fstsubtime ,(CONVERT(VARCHAR,cast(a.DATETIME_NEW as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,CAST( a.DATETIME_NEW as datetime),100),7)) DATETIME ,(CONVERT(VARCHAR,cast(c.AUTHORIZEDTIME as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,CAST( c.AUTHORIZEDTIME as datetime),100),7)) AUTHORIZEDTIME ,CONVERT(varchar(6),DATEDIFF(second,a.DATETIME_NEW,CONVERT(DATETIME,c.AUTHORIZEDTIME,101))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,a.DATETIME_NEW,CONVERT(DATETIME,c.AUTHORIZEDTIME,101)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,a.DATETIME_NEW,CONVERT(DATETIME,c.AUTHORIZEDTIME,101)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,a.DATETIME_NEW,CONVERT(DATETIME,c.AUTHORIZEDTIME,101)) % 60), 2)timediff ,c.PREAUTHSTATUS STATUS ,CONVERT(varchar(6),DATEDIFF(second,CONVERT(DATETIME,b.ADATE,103),a.DATETIME_NEW)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CONVERT(DATETIME,b.ADATE,103),a.DATETIME_NEW) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CONVERT(DATETIME,b.ADATE,103),a.DATETIME_NEW) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CONVERT(DATETIME,b.ADATE,103),a.DATETIME_NEW) % 60), 2) TATI ,b.DCCODE hospcode ,d.ADAILMENT ,d.EARHISOFAILMENT PDIAGNOSIS1, b.PACKAGE_PRO ,b.PACKAGE_RATE ,h.TREATMENTCOST billamt,c.TOTALAPPAMOUNT ,c.APPROVEDBY [Approved By] ,CMO_STATUS [CMO Status] ,CMO_BY [CMO ID] ,c.REMARKS [REMARKS],a.REFERAL_TYPE [Referal Type] ,a.REFERRER_ID [Referal ID] ,CONVERT(VARCHAR,cast(a.DATE_OF_REFERAL as datetime),103)[Referal Date] ,convert(VARCHAR, CAST( f.SUBMIT_DATE AS DATETIME),103)+' '+RIGHT(convert(VARCHAR, CAST(  f.SUBMIT_DATE AS DATETIME),100),7) DRAFT_CREATION_TIME,g.VID ,c.CLAIM_REMARKS,c.APPAMOUNT PREAUTHAMT,isnull(et.EnrolementTypeDescDisp,'None') EnrolementTypeDescDisp,a.AADHAR_CARD_NO from OP_PATIENTINFODETAILS a left outer join Tbl_EnrolmentType et on et.EnrolmentTypeID=a.EnrolmentType left outer join OP_HOSPDETAILS b on a.REFNO=b.REFNO left outer join OP_TPADETAILS c on a.REFNO=c.REFNO inner join MASTERHOSPITAL m on m.HOSPCODE=c.HOSPODE left outer join OP_PATIENTMEDIDETAIL d on a.REFNO=d.REFNO left outer join OP_PPN_PATADDINFO e on a.REFNO=e.REFNO left outer join OP_PREAUTH_DRAFT f on a.REFNO=f.REFNO left outer join OP_CGHS_PREAUTH_VALID g on (a.REFNO=g.REFNO and g.HID=(SELECT MAX(HID)HID FROM OP_CGHS_PREAUTH_VALID x where x.REFNO=a.REFNO)) left outer join OP_HISTORYTABLE h on (a.REFNO=h.REFNO and h.HISTORYID='1') LEFT OUTER JOIN MASTERINSURANCECOMPANY mc ON(a.PR_INSCOMP=mc.INSCOMPNAME) left outer join MASTERHOSPITAL mdc on mdc.HOSPCODE = b.DCCODE WHERE a.REFNO IS NOT NULL and a.TPACODE=? " + condition + " " + dateSearchCommand + " ORDER BY dateorder DESC ";
                            }
                            else
                            {
                                commonquery = "select a.DATETIME_NEW dateorder ,a.REFNO ,a.PR_NAME ,a.PR_SEX ,a.PR_AGE ,a.TPAZONE ,b.DCNAME hospname ,mdc.HNO hospadd ,mdc.LOC city ,b.TREATDOCTOR ,a.PATIENT_IP_NO ip_opno,e.MEMBCATEGORY ,a.PR_INSCOMP ,a.PR_POLNO ,a.PR_TPAID ,a.PR_ADD ,e.VILLAGE ,e.DISTRICT ,e.FAMILYCARDTYPE ,e.FAMILYTYPE ,'' AGENTNAME ,a.FAMILY_HEAD_NAME EMPLOYEENAME,a.RELATION ,CONVERT(VARCHAR,cast(b.ADATE as datetime),103)ADATE ,(CONVERT(VARCHAR,cast(h.DATETIME1 as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,CAST( h.DATETIME1 as datetime),100),7)) fstsubtime ,(CONVERT(VARCHAR,cast(a.DATETIME_NEW as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,CAST( a.DATETIME_NEW as datetime),100),7)) DATETIME ,(CONVERT(VARCHAR,cast(c.AUTHORIZEDTIME as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,CAST( c.AUTHORIZEDTIME as datetime),100),7)) AUTHORIZEDTIME ,CONVERT(varchar(6),DATEDIFF(second,a.DATETIME_NEW,CONVERT(DATETIME,c.AUTHORIZEDTIME,101))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,a.DATETIME_NEW,CONVERT(DATETIME,c.AUTHORIZEDTIME,101)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,a.DATETIME_NEW,CONVERT(DATETIME,c.AUTHORIZEDTIME,101)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,a.DATETIME_NEW,CONVERT(DATETIME,c.AUTHORIZEDTIME,101)) % 60), 2)timediff ,c.PREAUTHSTATUS STATUS ,CONVERT(varchar(6),DATEDIFF(second,CONVERT(DATETIME,b.ADATE,103),a.DATETIME_NEW)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CONVERT(DATETIME,b.ADATE,103),a.DATETIME_NEW) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CONVERT(DATETIME,b.ADATE,103),a.DATETIME_NEW) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CONVERT(DATETIME,b.ADATE,103),a.DATETIME_NEW) % 60), 2) TATI ,b.DCCODE hospcode ,d.ADAILMENT ,d.EARHISOFAILMENT PDIAGNOSIS1, b.PACKAGE_PRO ,b.PACKAGE_RATE ,h.TREATMENTCOST billamt,c.TOTALAPPAMOUNT ,c.APPROVEDBY [Approved By] ,CMO_STATUS [CMO Status] ,CMO_BY [CMO ID] ,c.REMARKS [REMARKS],a.REFERAL_TYPE [Referal Type] ,a.REFERRER_ID [Referal ID] ,CONVERT(VARCHAR,cast(a.DATE_OF_REFERAL as datetime),103)[Referal Date] ,convert(VARCHAR, CAST( f.SUBMIT_DATE AS DATETIME),103)+' '+RIGHT(convert(VARCHAR, CAST(  f.SUBMIT_DATE AS DATETIME),100),7) DRAFT_CREATION_TIME,g.VID ,c.CLAIM_REMARKS,c.APPAMOUNT PREAUTHAMT,isnull(et.EnrolementTypeDescDisp,'None') EnrolementTypeDescDisp,a.AADHAR_CARD_NO from OP_PATIENTINFODETAILS a left outer join Tbl_EnrolmentType et on et.EnrolmentTypeID=a.EnrolmentType left outer join OP_HOSPDETAILS b on a.REFNO=b.REFNO left outer join OP_TPADETAILS c on a.REFNO=c.REFNO inner join MASTERHOSPITAL m on m.HOSPCODE=c.HOSPODE left outer join OP_PATIENTMEDIDETAIL d on a.REFNO=d.REFNO left outer join OP_PPN_PATADDINFO e on a.REFNO=e.REFNO left outer join OP_PREAUTH_DRAFT f on a.REFNO=f.REFNO left outer join OP_CGHS_PREAUTH_VALID g on (a.REFNO=g.REFNO and g.HID=(SELECT MAX(HID)HID FROM OP_CGHS_PREAUTH_VALID x where x.REFNO=a.REFNO)) left outer join OP_HISTORYTABLE h on (a.REFNO=h.REFNO and h.HISTORYID='1') LEFT OUTER JOIN MASTERINSURANCECOMPANY mc ON(a.PR_INSCOMP=mc.INSCOMPNAME) left outer join MASTERHOSPITAL mdc on mdc.HOSPCODE = b.DCCODE WHERE a.REFNO IS NOT NULL and a.TPACODE=? " + condition + " " + dateSearchCommand + " ORDER BY dateorder DESC ";
                            }
                        }
                    }
                    break;
                case "HS":
                    break;
                case "I":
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
                    break;
                case "I":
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
            /*if (entitytype == "T")
            {
                if (AgentCode.Length > 3)
                {
                    cmd.Parameters.AddWithValue("@agent", AgentCode);
                }
            }*/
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
            if (Age1.Length > 3 && Age2.Length > 3)
            {
                cmd.Parameters.AddWithValue("@vage1", Age1);
                cmd.Parameters.AddWithValue("@vage2", Age2);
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

    public DataTable GenerateDefaultDiagnosticCenterReport(string entitycode, string requesttype)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter dataAdapter = null;
        DataTable dt = null;
        int totalsize = 15;
        string query = "";
        try
        {
            //query = "select a.refno,pr_name,pr_sex,pr_age, pr_tpa ,hospname ,TPAZONE,'' IP_OPNO ,(CONVERT(VARCHAR,DATETIME_NEW,103)+' '+RIGHT(CONVERT(VARCHAR,DATETIME_NEW,100),7)) DATETIME,(CONVERT(VARCHAR,CONVERT(DATETIME,authorizedtime,101),103))+' '+RIGHT(CONVERT(VARCHAR,CONVERT(DATETIME,authorizedtime,101),100),7)  AUTHORIZEDTIME ,CONVERT(varchar(6),DATEDIFF(second,CONVERT(DATETIME,DATETIME_NEW,103),CONVERT(DATETIME,authorizedtime,101))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CONVERT(DATETIME,DATETIME_NEW,103),CONVERT(DATETIME,authorizedtime,101)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CONVERT(DATETIME,DATETIME_NEW,103),CONVERT(DATETIME,authorizedtime,101)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CONVERT(DATETIME,DATETIME_NEW,103),CONVERT(DATETIME,authorizedtime,101)) % 60), 2) timediff,(ROUND(CAST(( CAST(authorizedtime as DATETIME)-CAST(DATETIME_NEW AS DATETIME)) AS INT )*1440,3)) timediff1,'' timediff2,preauthstatus status,DATETIME_NEW dateorder,CONVERT(DATETIME,authorizedtime,101) dateorder1,CONVERT(varchar(6),DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 60), 2) TATI,FLOOR(TOTALAPPAMOUNT)TOTALAPPAMOUNT  from patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno  and hospcode=? and  CONVERT(datetime,DATETIME_NEW,103)>=CONVERT(DATETIME,GETDATE(),103)- " + totalsize + " ORDER BY dateorder DESC";
            //query = "select a.refno,pr_name,pr_sex,pr_age, pr_tpa ,DCNAME ,TPAZONE,'' IP_OPNO ,(CONVERT(VARCHAR,DATETIME_NEW,103)+' '+RIGHT(CONVERT(VARCHAR,DATETIME_NEW,100),7)) DATETIME,(CONVERT(VARCHAR,CONVERT(DATETIME,authorizedtime,101),103))+' '+RIGHT(CONVERT(VARCHAR,CONVERT(DATETIME,authorizedtime,101),100),7)  AUTHORIZEDTIME ,CONVERT(varchar(6),DATEDIFF(second,CONVERT(DATETIME,DATETIME_NEW,103),CONVERT(DATETIME,authorizedtime,101))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CONVERT(DATETIME,DATETIME_NEW,103),CONVERT(DATETIME,authorizedtime,101)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CONVERT(DATETIME,DATETIME_NEW,103),CONVERT(DATETIME,authorizedtime,101)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CONVERT(DATETIME,DATETIME_NEW,103),CONVERT(DATETIME,authorizedtime,101)) % 60), 2) timediff,(ROUND(CAST(( CAST(authorizedtime as DATETIME)-CAST(DATETIME_NEW AS DATETIME)) AS INT )*1440,3)) timediff1,'' timediff2,preauthstatus status,DATETIME_NEW dateorder,CONVERT(DATETIME,authorizedtime,101) dateorder1,CONVERT(varchar(6),DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 60), 2) TATI,FLOOR(TOTALAPPAMOUNT)TOTALAPPAMOUNT  from OP_PATIENTINFODETAILS a,OP_TPADETAILS b,OP_HOSPDETAILS c where a.refno=b.refno and a.refno=c.refno  and DCCODE=? and  CONVERT(datetime,DATETIME_NEW,103)>=CONVERT(DATETIME,GETDATE(),103)- " + totalsize + " ORDER BY dateorder DESC";
            if (requesttype.Equals("PreAuth"))
            {
                query = "select a.refno,pr_name,pr_sex,pr_age, pr_tpa ,DCNAME ,TPAZONE,'' IP_OPNO ,(CONVERT(VARCHAR,DATETIME_NEW,103)+' '+RIGHT(CONVERT(VARCHAR,DATETIME_NEW,100),7)) DATETIME,(CONVERT(VARCHAR,CONVERT(DATETIME,authorizedtime,101),103))+' '+RIGHT(CONVERT(VARCHAR,CONVERT(DATETIME,authorizedtime,101),100),7)  AUTHORIZEDTIME ,CONVERT(varchar(6),DATEDIFF(second,CONVERT(DATETIME,DATETIME_NEW,103),CONVERT(DATETIME,authorizedtime,101))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CONVERT(DATETIME,DATETIME_NEW,103),CONVERT(DATETIME,authorizedtime,101)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CONVERT(DATETIME,DATETIME_NEW,103),CONVERT(DATETIME,authorizedtime,101)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CONVERT(DATETIME,DATETIME_NEW,103),CONVERT(DATETIME,authorizedtime,101)) % 60), 2) timediff,(ROUND(CAST(( CAST(authorizedtime as DATETIME)-CAST(DATETIME_NEW AS DATETIME)) AS INT )*1440,3)) timediff1,'' timediff2,preauthstatus status,DATETIME_NEW dateorder,CONVERT(DATETIME,authorizedtime,101) dateorder1,CONVERT(varchar(6),DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 60), 2) TATI,FLOOR(TOTALAPPAMOUNT)TOTALAPPAMOUNT  from OP_PATIENTINFODETAILS a,OP_TPADETAILS b,OP_HOSPDETAILS c where a.refno=b.refno and a.refno=c.refno  and DCCODE=? and  CONVERT(datetime,DATETIME_NEW,103)>=CONVERT(DATETIME,GETDATE(),103)- " + totalsize + " ORDER BY dateorder DESC";
            }
            else
            {
                //query = "select a.refno,pr_name,pr_sex,pr_age, pr_tpa ,DCNAME ,TPAZONE,'' IP_OPNO ,(CONVERT(VARCHAR,DATETIME_NEW,103)+' '+RIGHT(CONVERT(VARCHAR,DATETIME_NEW,100),7)) DATETIME,(CONVERT(VARCHAR,CONVERT(DATETIME,authorizedtime,101),103))+' '+RIGHT(CONVERT(VARCHAR,CONVERT(DATETIME,authorizedtime,101),100),7)  AUTHORIZEDTIME ,CONVERT(varchar(6),DATEDIFF(second,CONVERT(DATETIME,DATETIME_NEW,103),CONVERT(DATETIME,authorizedtime,101))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CONVERT(DATETIME,DATETIME_NEW,103),CONVERT(DATETIME,authorizedtime,101)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CONVERT(DATETIME,DATETIME_NEW,103),CONVERT(DATETIME,authorizedtime,101)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CONVERT(DATETIME,DATETIME_NEW,103),CONVERT(DATETIME,authorizedtime,101)) % 60), 2) timediff,(ROUND(CAST(( CAST(authorizedtime as DATETIME)-CAST(DATETIME_NEW AS DATETIME)) AS INT )*1440,3)) timediff1,'' timediff2,CLAIMRESPSTATUS status,DATETIME_NEW dateorder,CONVERT(DATETIME,authorizedtime,101) dateorder1,CONVERT(varchar(6),DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 60), 2) TATI,FLOOR(TOTALAPPAMOUNT)TOTALAPPAMOUNT  from OP_PATIENTINFODETAILS a,OP_TPADETAILS b,OP_HOSPDETAILS c where a.refno=b.refno and a.refno=c.refno  and DCCODE=? and  CONVERT(datetime,DATETIME_NEW,103)>=CONVERT(DATETIME,GETDATE(),103)- " + totalsize + " ORDER BY dateorder DESC";
                query = "select a.refno,pr_name,pr_sex,pr_age, pr_tpa ,DCNAME ,TPAZONE,'' IP_OPNO ,convert(varchar(10), claimsubtime,103)+' '+RIGHT(convert(varchar, claimsubtime,100),7) DATETIME,convert(varchar(10), claimprotime,103)+' '+RIGHT(convert(varchar, claimprotime,100),7)  AUTHORIZEDTIME ,CONVERT(varchar(6),DATEDIFF(second,claimsubtime,claimprotime)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,claimsubtime,claimprotime) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,claimsubtime,claimprotime) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,claimsubtime,claimprotime) % 60), 2) timediff,(ROUND(CAST(( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME)) AS INT )*1440,3)) timediff1,'' timediff2,CLAIMRESPSTATUS status,claimsubtime dateorder,CONVERT(DATETIME,claimprotime,101) dateorder1,'' TATI,FLOOR(TOTALAPPAMOUNT)TOTALAPPAMOUNT  from OP_PATIENTINFODETAILS a,OP_TPADETAILS b,OP_HOSPDETAILS c where a.refno=b.refno and a.refno=c.refno  and DCCODE=? and  CONVERT(datetime,DATETIME_NEW,103)>=CONVERT(DATETIME,GETDATE(),103)- 15 ORDER BY dateorder DESC";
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


    public DataTable GenerateDefaultOPTPAReport(string entitycode, string IsDcPreauthEnable, string userrole)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter dataAdapter = null;
        DataTable dt = null;
        int totalsize = 15;
        string query = "";
        try
        {
            //if ((entitycode.Contains("CGHS")) || (entitycode.Contains("ECHS")))
            //{
            //    query = "SELECT a.refno,pr_name,pr_sex,pr_age,hospname,pr_tpa,TPAZONE,convert(varchar(10), DATETIME_NEW,103)+' '+RIGHT(convert(varchar, DATETIME_NEW,100),7) DATETIME ,convert(varchar(10), CONVERT(DATETIME,authorizedtime,101),103)+' '+RIGHT(convert(varchar, CONVERT(DATETIME,authorizedtime,101),100),7)authorizedtime,CONVERT(varchar(6),DATEDIFF(second,DATETIME_NEW,CAST(authorizedtime as DATETIME))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,DATETIME_NEW,CAST(authorizedtime as DATETIME)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,DATETIME_NEW,CAST(authorizedtime as DATETIME)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,DATETIME_NEW,CAST(authorizedtime as DATETIME)) % 60), 2) timediff,(ROUND(CAST(( CAST(authorizedtime as DATETIME)-CAST(DATETIME_NEW AS DATETIME)) AS INT )*1440,3)) timediff1,ROUND(CAST(( CAST(authorizedtime as DATETIME)-CAST(DATETIME_NEW AS DATETIME)) AS INT)*24,0) timediff2,preauthstatus status, DATETIME_NEW dateorder,convert(varchar, authorizedtime,113)dateorder1,convert(varchar, b.VTIME,113)VALID_TIME,b.vtime dateorder2,CONVERT(varchar(6),DATEDIFF(second,b.vtime,DATETIME_NEW)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,b.vtime,DATETIME_NEW) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,b.vtime,DATETIME_NEW) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,b.vtime,DATETIME_NEW) % 60), 2) TAT_V,CONVERT(varchar(6),DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 60), 2) TATI,TOTALAPPAMOUNT,'' district,'' village,'' FAMILYTYPE,'' FamilyCardType,'' AgentName FROM " + viewname + " a LEFT OUTER JOIN CGHS_PREAUTH_VALID b ON (a.REFNO=b.REFNO AND a.HIST_TABLE_SIZE=b.HID) where  DATETIME_NEW >GETDATE()-" + totalsize + "  order by dateorder desc";
            //}
            //else
            //{
                //query = "select q.*,z.agentname from (SELECT a.refno,PR_TPAID,pr_name,pr_sex,pr_age,hospname,pr_tpa,TPAZONE,x.FAMILYCARDTYPE,x.village,x.district,x.familytype,convert(varchar(10), DATETIME_NEW,103)+' '+RIGHT(convert(varchar, DATETIME_NEW,100),7)DATETIME ,convert(varchar(10), CONVERT(DATETIME,authorizedtime,101),103)+' '+RIGHT(convert(varchar, CONVERT(DATETIME,authorizedtime,101),100),7) AUTHORIZEDTIME,CONVERT(varchar(6),DATEDIFF(second,DATETIME_NEW,CAST(authorizedtime as DATETIME))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,DATETIME_NEW,CAST(authorizedtime as DATETIME)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,DATETIME_NEW,CAST(authorizedtime as DATETIME)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,DATETIME_NEW,CAST(authorizedtime as DATETIME)) % 60), 2) timediff,(ROUND(CAST(( CAST(authorizedtime as DATETIME)-CAST(DATETIME_NEW AS DATETIME)) AS INT )*1440,3)) timediff1,'' timediff2,preauthstatus status, DATETIME_NEW dateorder,convert(varchar, authorizedtime,113)dateorder1,'' VALID_TIME,'' TAT_V,CONVERT(varchar(6),DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 60), 2) TATI,TOTALAPPAMOUNT from patientinfodetails a,tpadetails b,hospdetails c left outer join PPN_PATADDINFO x on(c.refno=x.refno)  where a.refno=b.refno and a.refno=c.refno  and a.tpacode=? and DATETIME_NEW >GETDATE()- " + totalsize + ")q LEFT OUTER JOIN PAYER_MEMBDEMOGRAPHIC z ON (z.memberid=PR_TPAID)   ORDER BY dateorder DESC";
            string condition = string.Empty;
            if (userrole.ToLower().Equals("govt viewer"))
            {
                condition = " and  m.OWNERTYPE='Government' ";
            }
            if (userrole.ToLower().Equals("govt viewer dme"))
            {
                condition = condition + " and m.OWNERTYPE='Government' and m.SERVICETYPE='DME' ";
            }
            if (userrole.ToLower().Equals("govt viewer dms"))
            {
                condition = condition + " and m.OWNERTYPE='Government' and m.SERVICETYPE='DMS' ";
            }
            if (userrole.ToLower().Equals("govt viewer dph"))
            {
                condition = condition + @" and m.OWNERTYPE='Government' and m.SERVICETYPE='DPH' ";
            }
            if (IsDcPreauthEnable.Equals("NO"))
            {
                //query = "select q.*,z.agentname from (SELECT a.refno,PR_TPAID,pr_name,pr_sex,pr_age,DCNAME,pr_tpa,TPAZONE,x.FAMILYCARDTYPE,x.village,x.district,x.familytype,convert(varchar(10), DATETIME_NEW,103)+' '+RIGHT(convert(varchar, DATETIME_NEW,100),7)DATETIME ,convert(varchar(10), CONVERT(DATETIME,authorizedtime,101),103)+' '+RIGHT(convert(varchar, CONVERT(DATETIME,authorizedtime,101),100),7) AUTHORIZEDTIME,CONVERT(varchar(6),DATEDIFF(second,DATETIME_NEW,CAST(authorizedtime as DATETIME))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,DATETIME_NEW,CAST(authorizedtime as DATETIME)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,DATETIME_NEW,CAST(authorizedtime as DATETIME)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,DATETIME_NEW,CAST(authorizedtime as DATETIME)) % 60), 2) timediff,(ROUND(CAST(( CAST(authorizedtime as DATETIME)-CAST(DATETIME_NEW AS DATETIME)) AS INT )*1440,3)) timediff1,'' timediff2,CLAIMSTATUS status, DATETIME_NEW dateorder,convert(varchar, authorizedtime,113)dateorder1,'' VALID_TIME,'' TAT_V,CONVERT(varchar(6),DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 60), 2) TATI,b.CLAIMAPPAMOUNT TOTALAPPAMOUNT from OP_PATIENTINFODETAILS a,OP_TPADETAILS b,OP_HOSPDETAILS c left outer join OP_PPN_PATADDINFO x on(c.refno=x.refno)  where a.refno=b.refno and a.refno=c.refno  and a.tpacode=? and DATETIME_NEW >GETDATE()- " + totalsize + ")q LEFT OUTER JOIN PAYER_MEMBDEMOGRAPHIC z ON (z.memberid=PR_TPAID)   ORDER BY dateorder DESC";
               // query = "select q.*,z.agentname from (SELECT a.refno,PR_TPAID,pr_name,pr_sex,pr_age,DCNAME,pr_tpa,TPAZONE,x.FAMILYCARDTYPE,x.village,x.district,x.familytype ,convert(varchar(10), claimsubtime,103)+' '+RIGHT(convert(varchar, claimsubtime,100),7)DATETIME , convert(varchar(10),claimprotime,103)+' '+RIGHT(convert(varchar, claimprotime,100),7) AUTHORIZEDTIME,CONVERT(varchar(6),DATEDIFF(second,claimsubtime,claimprotime)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,claimsubtime,claimprotime) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,claimsubtime,claimprotime) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,claimsubtime,claimprotime) % 60), 2) timediff,(ROUND(CAST(( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME)) AS INT )*1440,3)) timediff1,'' timediff2,CLAIMSTATUS status, DATETIME_NEW dateorder,convert(varchar, authorizedtime,113)dateorder1,'' VALID_TIME,'' TAT_V, '' TATI,b.CLAIMAPPAMOUNT TOTALAPPAMOUNT from OP_PATIENTINFODETAILS a,OP_TPADETAILS b,OP_HOSPDETAILS c left outer join OP_PPN_PATADDINFO x on(c.refno=x.refno)  where a.refno=b.refno and a.refno=c.refno  and a.tpacode=? and DATETIME_NEW >GETDATE()- 15)q LEFT OUTER JOIN PAYER_MEMBDEMOGRAPHIC z ON (z.memberid=PR_TPAID)   ORDER BY dateorder DESC";
                query = @"select q.*,'' agentname from (SELECT a.refno,PR_TPAID,pr_name,pr_sex,pr_age,DCNAME,pr_tpa,TPAZONE,x.FAMILYCARDTYPE,x.village,x.district,x.familytype ,
                         convert(varchar(10), c.claimsubtime,103)+' '+RIGHT(convert(varchar, c.claimsubtime,100),7)DATETIME , convert(varchar(10),b.claimprotime,103)+' '
                         +RIGHT(convert(varchar, b.claimprotime,100),7) AUTHORIZEDTIME,CONVERT(varchar(6),DATEDIFF(second,c.claimsubtime,b.claimprotime)/86400) + ' ' 
                        + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,c.claimsubtime,b.claimprotime) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2),
                        ((DATEDIFF(second,c.claimsubtime,b.claimprotime) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,c.claimsubtime,b.claimprotime) % 60), 2) timediff,
                        (ROUND(CAST(( CAST(b.claimprotime as DATETIME)-CAST(c.claimsubtime AS DATETIME)) AS INT )*1440,3)) timediff1,'' timediff2,b.CLAIMSTATUS status, DATETIME_NEW dateorder,
                        convert(varchar, authorizedtime,113)dateorder1,'' VALID_TIME,'' TAT_V, '' TATI,b.CLAIMAPPAMOUNT TOTALAPPAMOUNT 
                        ,(select HOSPNAME from MASTERHOSPITAL where HOSPCODE=a.REF_HOSPCODE) Referredhosp , a.REF_DOCTOR ReferredDoctor, a.DOCTORREGNO DoctorRegistrationNumber ,a.REF_HOSPCODE_ADD,
                        a.REF_HOSPCODE_LOC,a.REF_HOSPCODE_PHNO,a.DATE_OF_REFERAL, c.TREATMENTCOST,convert(VARCHAR, CAST(  ch.CLAIMSUBTIME AS DATETIME),103)+' '+RIGHT(convert(VARCHAR, CAST(  ch.CLAIMSUBTIME AS DATETIME),100),7) Firstsubtime	  
                        ,xclm.APVR_REMARKS, xclm.CLAIMHEAD_REMARKS
                        from OP_PATIENTINFODETAILS a left outer Join  OP_TPADETAILS b on (a.REFNO=b.REFNO) inner join MASTERHOSPITAL m WITH (NOLOCK) on m.HOSPCODE=b.HOSPODE left outer join 
                         OP_HOSPDETAILS c on (a.REFNO= c.REFNO) left outer join OP_PPN_PATADDINFO x on(a.refno=x.refno) 
                        left outer join  OP_CLAIMSHISTORYTABLE ch on (c.REFNO = ch.REFNO and ch.HISTORYID='1')
                         left outer join OP_EXTENDED_CLAIMS xclm on (c.REFNO=xclm.REFNO and xclm.HID=(SELECT MAX(HID)HID FROM OP_EXTENDED_CLAIMS xclm1 where xclm1.REFNO=c.REFNO))
                        where a.refno=b.refno and a.refno=c.refno  and a.tpacode=? " + condition +
                        " and DATETIME_NEW >GETDATE()- 15)q ORDER BY dateorder DESC";

            }
            else
            {
                query = "select q.*,'' agentname from (SELECT a.refno,PR_TPAID,pr_name,pr_sex,pr_age,DCNAME,pr_tpa,TPAZONE,x.FAMILYCARDTYPE,x.village,x.district,x.familytype,convert(varchar(10), DATETIME_NEW,103)+' '+RIGHT(convert(varchar, DATETIME_NEW,100),7)DATETIME ,convert(varchar(10), CONVERT(DATETIME,authorizedtime,101),103)+' '+RIGHT(convert(varchar, CONVERT(DATETIME,authorizedtime,101),100),7) AUTHORIZEDTIME,CONVERT(varchar(6),DATEDIFF(second,DATETIME_NEW,CAST(authorizedtime as DATETIME))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,DATETIME_NEW,CAST(authorizedtime as DATETIME)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,DATETIME_NEW,CAST(authorizedtime as DATETIME)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,DATETIME_NEW,CAST(authorizedtime as DATETIME)) % 60), 2) timediff,(ROUND(CAST(( CAST(authorizedtime as DATETIME)-CAST(DATETIME_NEW AS DATETIME)) AS INT )*1440,3)) timediff1,'' timediff2,preauthstatus status, DATETIME_NEW dateorder,convert(varchar, authorizedtime,113)dateorder1,'' VALID_TIME,'' TAT_V,CONVERT(varchar(6),DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 60), 2) TATI,TOTALAPPAMOUNT from OP_PATIENTINFODETAILS a,OP_TPADETAILS b inner join MASTERHOSPITAL m WITH (NOLOCK) on m.HOSPCODE=b.HOSPODE,OP_HOSPDETAILS c left outer join OP_PPN_PATADDINFO x on(c.refno=x.refno)  where a.refno=b.refno and a.refno=c.refno  and a.tpacode=? " + condition + " and DATETIME_NEW >GETDATE()- " + totalsize + ")q ORDER BY dateorder DESC";
            }
            //}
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

    public DataTable GenerateMIS(string module, string entitytype, string entitycode, string hospCode, string userrole, string insurance, string tpaZone, string status, string gender, string village, string district, string familyType, string cardType, string subCategory, string dischargeType, string ageFrom, string ageTo, string dateType, string tatFrom, string tatTo, string fromDate, string toDate)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;

        try
        {
            if (module.ToLower() == "claims")
            {
                cmd = new SqlCommand("USP_OP_GENERATE_MIS_CLAIMS", conn1);
            }
            else
            {
                cmd = new SqlCommand("USP_OP_GENERATE_MIS_PREAUTH", conn1);
            }

            cmd.CommandType = CommandType.StoredProcedure;

            if (entitytype.Length > 0)
            {
                cmd.Parameters.AddWithValue("@entityType", entitytype);
            }
            else
            {
                cmd.Parameters.AddWithValue("@entityType", DBNull.Value);
            }

            if (entitycode.Length > 3)
            {
                cmd.Parameters.AddWithValue("@entitycode", entitycode);
            }
            else
            {
                cmd.Parameters.AddWithValue("@entitycode", DBNull.Value);
            }

            if (hospCode.Length > 3)
            {
                cmd.Parameters.AddWithValue("@hospCode", hospCode);
            }
            else
            {
                cmd.Parameters.AddWithValue("@hospCode", DBNull.Value);
            }

            if (userrole.Length > 3)
            {
                cmd.Parameters.AddWithValue("@userrole", userrole);
            }
            else
            {
                cmd.Parameters.AddWithValue("@userrole", DBNull.Value);
            }

            if (insurance.Length > 3)
            {
                cmd.Parameters.AddWithValue("@insurance", insurance);
            }
            else
            {
                cmd.Parameters.AddWithValue("@insurance", DBNull.Value);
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

            if (gender.Length > 3)
            {
                cmd.Parameters.AddWithValue("@gender", gender);
            }
            else
            {
                cmd.Parameters.AddWithValue("@gender", DBNull.Value);
            }

            if (village.Length > 3)
            {
                cmd.Parameters.AddWithValue("@village", village);
            }
            else
            {
                cmd.Parameters.AddWithValue("@village", DBNull.Value);
            }

            if (district.Length > 3)
            {
                cmd.Parameters.AddWithValue("@district", district);
            }
            else
            {
                cmd.Parameters.AddWithValue("@district", DBNull.Value);
            }

            if (familyType.Length > 3)
            {
                cmd.Parameters.AddWithValue("@familyType", familyType);
            }
            else
            {
                cmd.Parameters.AddWithValue("@familyType", DBNull.Value);
            }

            if (cardType.Length > 3)
            {
                cmd.Parameters.AddWithValue("@cardType", cardType);
            }
            else
            {
                cmd.Parameters.AddWithValue("@cardType", DBNull.Value);
            }

            if (subCategory.Length > 3)
            {
                cmd.Parameters.AddWithValue("@subCategory", subCategory);
            }
            else
            {
                cmd.Parameters.AddWithValue("@subCategory", DBNull.Value);
            }

            if (dischargeType.Length > 3)
            {
                cmd.Parameters.AddWithValue("@dischargeType", dischargeType);
            }
            else
            {
                cmd.Parameters.AddWithValue("@dischargeType", DBNull.Value);
            }

            if (ageFrom.Length > 3)
            {
                cmd.Parameters.AddWithValue("@ageFrom", ageFrom);
            }
            else
            {
                cmd.Parameters.AddWithValue("@ageFrom", DBNull.Value);
            }

            if (ageTo.Length > 3)
            {
                cmd.Parameters.AddWithValue("@ageTo", ageTo);
            }
            else
            {
                cmd.Parameters.AddWithValue("@ageTo", DBNull.Value);
            }

            if (dateType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@dateType", dateType);
            }
            else
            {
                cmd.Parameters.AddWithValue("@dateType", DBNull.Value);
            }

            if (tatFrom.Length > 3)
            {
                cmd.Parameters.AddWithValue("@tatFrom", tatFrom);
            }
            else
            {
                cmd.Parameters.AddWithValue("@tatFrom", DBNull.Value);
            }

            if (tatTo.Length > 3)
            {
                cmd.Parameters.AddWithValue("@tatTo", tatTo);
            }
            else
            {
                cmd.Parameters.AddWithValue("@tatTo", DBNull.Value);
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

    public DataTable ExpandedMIS(string module, string entitytype, string entitycode, string hospCode, string userrole, string insurance, string tpaZone, string status, string gender, string village, string district, string familyType, string cardType, string subCategory, string dischargeType, string ageFrom, string ageTo, string dateType, string tatFrom, string tatTo, string fromDate, string toDate)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;

        try
        {
            if (module.ToLower() == "claims")
            {
                cmd = new SqlCommand("USP_OP_EXPANDED_MIS_CLAIMS", conn1);
            }
            else
            {
                cmd = new SqlCommand("USP_OP_EXPANDED_MIS_PREAUTH", conn1);
            }

            cmd.CommandType = CommandType.StoredProcedure;

            if (entitytype.Length > 0)
            {
                cmd.Parameters.AddWithValue("@entityType", entitytype);
            }
            else
            {
                cmd.Parameters.AddWithValue("@entityType", DBNull.Value);
            }

            if (entitycode.Length > 3)
            {
                cmd.Parameters.AddWithValue("@entitycode", entitycode);
            }
            else
            {
                cmd.Parameters.AddWithValue("@entitycode", DBNull.Value);
            }

            if (hospCode.Length > 3)
            {
                cmd.Parameters.AddWithValue("@hospCode", hospCode);
            }
            else
            {
                cmd.Parameters.AddWithValue("@hospCode", DBNull.Value);
            }

            if (userrole.Length > 3)
            {
                cmd.Parameters.AddWithValue("@userrole", userrole);
            }
            else
            {
                cmd.Parameters.AddWithValue("@userrole", DBNull.Value);
            }

            if (insurance.Length > 3)
            {
                cmd.Parameters.AddWithValue("@insurance", insurance);
            }
            else
            {
                cmd.Parameters.AddWithValue("@insurance", DBNull.Value);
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

            if (gender.Length > 3)
            {
                cmd.Parameters.AddWithValue("@gender", gender);
            }
            else
            {
                cmd.Parameters.AddWithValue("@gender", DBNull.Value);
            }

            if (village.Length > 3)
            {
                cmd.Parameters.AddWithValue("@village", village);
            }
            else
            {
                cmd.Parameters.AddWithValue("@village", DBNull.Value);
            }

            if (district.Length > 3)
            {
                cmd.Parameters.AddWithValue("@district", district);
            }
            else
            {
                cmd.Parameters.AddWithValue("@district", DBNull.Value);
            }

            if (familyType.Length > 3)
            {
                cmd.Parameters.AddWithValue("@familyType", familyType);
            }
            else
            {
                cmd.Parameters.AddWithValue("@familyType", DBNull.Value);
            }

            if (cardType.Length > 3)
            {
                cmd.Parameters.AddWithValue("@cardType", cardType);
            }
            else
            {
                cmd.Parameters.AddWithValue("@cardType", DBNull.Value);
            }

            if (subCategory.Length > 3)
            {
                cmd.Parameters.AddWithValue("@subCategory", subCategory);
            }
            else
            {
                cmd.Parameters.AddWithValue("@subCategory", DBNull.Value);
            }

            if (dischargeType.Length > 3)
            {
                cmd.Parameters.AddWithValue("@dischargeType", dischargeType);
            }
            else
            {
                cmd.Parameters.AddWithValue("@dischargeType", DBNull.Value);
            }

            if (ageFrom.Length > 3)
            {
                cmd.Parameters.AddWithValue("@ageFrom", ageFrom);
            }
            else
            {
                cmd.Parameters.AddWithValue("@ageFrom", DBNull.Value);
            }

            if (ageTo.Length > 3)
            {
                cmd.Parameters.AddWithValue("@ageTo", ageTo);
            }
            else
            {
                cmd.Parameters.AddWithValue("@ageTo", DBNull.Value);
            }

            if (dateType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@dateType", dateType);
            }
            else
            {
                cmd.Parameters.AddWithValue("@dateType", DBNull.Value);
            }

            if (tatFrom.Length > 3)
            {
                cmd.Parameters.AddWithValue("@tatFrom", tatFrom);
            }
            else
            {
                cmd.Parameters.AddWithValue("@tatFrom", DBNull.Value);
            }

            if (tatTo.Length > 3)
            {
                cmd.Parameters.AddWithValue("@tatTo", tatTo);
            }
            else
            {
                cmd.Parameters.AddWithValue("@tatTo", DBNull.Value);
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

    public DataSet CasevolumeMis(string RequestType, string entitytype, string entitycode, string hospCode, string dateType, string fromDate, string toDate)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataSet ds = null;

        try
        {
            cmd = new SqlCommand("USP_OP_CASEVOLUME_MIS", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@RequestType", RequestType);
            cmd.Parameters.AddWithValue("@entityType", entitytype);

            if (entitycode.Length > 3)
            {
                cmd.Parameters.AddWithValue("@entitycode", entitycode);
            }
            else
            {
                cmd.Parameters.AddWithValue("@entitycode", DBNull.Value);
            }

            if (hospCode.Length > 3)
            {
                cmd.Parameters.AddWithValue("@hospCode", hospCode);
            }
            else
            {
                cmd.Parameters.AddWithValue("@hospCode", DBNull.Value);
            }

            if (dateType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@dateType", dateType);
            }
            else
            {
                cmd.Parameters.AddWithValue("@dateType", DBNull.Value);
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
            ds = new DataSet();
            da.Fill(ds);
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
        return ds;
    }
    #endregion
}
