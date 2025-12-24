using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Globalization;

public class OPClaimsDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    SqlConnection conn1 = new SqlConnection(ConfigurationManager.ConnectionStrings["sqlConn2"].ConnectionString);
    double dblVal = 0;
    CultureInfo culture = new CultureInfo("ru-RU");
    #endregion

    #region constructor
    public OPClaimsDAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region Previous Claims
    public DataTable FillPreviousClaim(string entitycode, string membid, string cardno)
    {
        string sql = "";
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        try
        {
           if ((membid.Length > 3) && (cardno.Length > 3))
            {
                //sql = "select a.REFNO,PR_NAME,pr_tpaid,pr_polno,DCNAME,claimstatus status,(convert(varchar(10), CLAIMPROTIME,103)+' '+RIGHT(convert(varchar,CLAIMPROTIME,100),7)) PROCESSTIME,ISNULL(ROUND(claimappamount,0),0) TOTALAPPAMOUNT  from OP_PATIENTINFODETAILS a,OP_TPADETAILS b,OP_HOSPDETAILS c where a.refno=b.refno and a.refno=c.refno and tpacode=?  and (len(pr_tpaid)>=3 OR len(pr_polno)>=3 ) and claimstatus<>'UNSUBMITTED' and (UPPER(REPLACE(REPLACE(REPLACE(REPLACE(pr_tpaid, '/',''),'',''),' ',''),'-',''))=? or UPPER(REPLACE(REPLACE(REPLACE(REPLACE(pr_polno, '/',''),'\',''),' ',''),'-',''))=? or UPPER(REPLACE(REPLACE(REPLACE(REPLACE(pr_tpaid, '/',''),'',''),' ',''),'-',''))=? or UPPER(REPLACE(REPLACE(REPLACE(REPLACE(pr_polno, '/',''),'\',''),' ',''),'-',''))=? ) order by CLAIMPROTIME desc";
                sql = @"Select   a.REFNO
		                        ,PR_NAME
		                        ,pr_tpaid
		                        ,pr_polno
		                        ,DCNAME
		                        ,claimstatus status
		                        ,(convert(varchar(10), CLAIMPROTIME,103)+' '+RIGHT(convert(varchar,CLAIMPROTIME,100),7)) PROCESSTIME
		                        ,ISNULL(ROUND(claimappamount,0),0) TOTALAPPAMOUNT  
                        From OP_PATIENTINFODETAILS a WITH (NOLOCK),OP_TPADETAILS b WITH (NOLOCK),OP_HOSPDETAILS c WITH (NOLOCK) 
                        Where a.REFNO=b.REFNO 
                        And a.REFNO=c.REFNO 
                        And TPACODE=?  
                        And CLAIMSTATUS<>'UNSUBMITTED' 
                        And (PR_TPAID_Clean=? Or PR_POLNO_Clean=? Or PR_TPAID_Clean=? Or PR_POLNO_Clean=? ) 
                        Order By CLAIMPROTIME Desc";

            }
            else if (membid.Length > 3)
            {
                //sql = "select a.REFNO,PR_NAME,pr_tpaid,pr_polno,DCNAME,claimstatus status,(convert(varchar(10),CLAIMPROTIME,103)+' '+RIGHT(convert(varchar,CLAIMPROTIME,100),7)) PROCESSTIME,ISNULL(ROUND(claimappamount,0),0) TOTALAPPAMOUNT  from OP_PATIENTINFODETAILS a,OP_TPADETAILS b,OP_HOSPDETAILS c where a.refno=b.refno and a.refno=c.refno and tpacode=?  and (len(pr_tpaid)>=3 OR len(pr_polno)>=3 ) and claimstatus<>'UNSUBMITTED' and (UPPER(REPLACE(REPLACE(REPLACE(REPLACE(pr_tpaid, '/',''),'',''),' ',''),'-',''))=?  or UPPER(REPLACE(REPLACE(REPLACE(REPLACE(pr_polno, '/',''),'\',''),' ',''),'-',''))=? ) order by CLAIMPROTIME desc";
                sql = @"select   a.REFNO
		                        ,PR_NAME
		                        ,PR_TPAID
		                        ,PR_POLNO
		                        ,DCNAME
		                        ,CLAIMSTATUS status
		                        ,(convert(varchar(10),CLAIMPROTIME,103)+' '+RIGHT(convert(varchar,CLAIMPROTIME,100),7)) PROCESSTIME
		                        ,ISNULL(ROUND(CLAIMAPPAMOUNT,0),0) TOTALAPPAMOUNT  
                        from OP_PATIENTINFODETAILS a WITH (NOLOCK),OP_TPADETAILS b WITH (NOLOCK),OP_HOSPDETAILS c WITH (NOLOCK) 
                        where a.REFNO=b.REFNO 
                        And a.REFNO=c.REFNO 
                        And TPACODE=?  
                        And claimstatus<>'UNSUBMITTED' 
                        And (PR_TPAID_Clean=?  Or PR_POLNO_Clean=? ) 
                        Order By CLAIMPROTIME Desc";
            }
            else if (cardno.Length > 3)
            {
                //sql = "select a.REFNO,PR_NAME,pr_tpaid,pr_polno,DCNAME,claimstatus status,(convert(varchar(10),CLAIMPROTIME,103)+' '+RIGHT(convert(varchar,CLAIMPROTIME,100),7)) PROCESSTIME,ISNULL(ROUND(claimappamount,0),0) TOTALAPPAMOUNT  from OP_PATIENTINFODETAILS a,OP_TPADETAILS b,OP_HOSPDETAILS c where a.refno=b.refno and a.refno=c.refno and tpacode=?  and (len(pr_tpaid)>=3 OR len(pr_polno)>=3 ) and claimstatus<>'UNSUBMITTED' and (UPPER(REPLACE(REPLACE(REPLACE(REPLACE(pr_tpaid, '/',''),'',''),' ',''),'-',''))=? or UPPER(REPLACE(REPLACE(REPLACE(REPLACE(pr_polno, '/',''),'\',''),' ',''),'-',''))=? ) order by CLAIMPROTIME desc";
                sql = @"select   a.REFNO
		                        ,PR_NAME
		                        ,pr_tpaid
		                        ,pr_polno
		                        ,DCNAME
		                        ,CLAIMSTATUS status
		                        ,(convert(varchar(10),CLAIMPROTIME,103)+' '+RIGHT(convert(varchar,CLAIMPROTIME,100),7)) PROCESSTIME
		                        ,ISNULL(ROUND(CLAIMAPPAMOUNT,0),0) TOTALAPPAMOUNT  
                        From OP_PATIENTINFODETAILS a WITH (NOLOCK),OP_TPADETAILS b WITH (NOLOCK),OP_HOSPDETAILS c WITH (NOLOCK) 
                        where a.REFNO=b.REFNO 
                        And a.REFNO=c.REFNO 
                        And TPACODE=?  
                        And CLAIMSTATUS<>'UNSUBMITTED' 
                        And (PR_TPAID_Clean=? or PR_POLNO_Clean=? ) 
                        Order By CLAIMPROTIME Desc";
            }
            cmd = new OleDbCommand(sql, conn);

            cmd.Parameters.AddWithValue("entitycode", entitycode);
            if ((membid.Length > 3) && (cardno.Length > 3))
            {
                cmd.Parameters.AddWithValue("param1", membid);
                cmd.Parameters.AddWithValue("param2", membid);
                cmd.Parameters.AddWithValue("param3", cardno);
                cmd.Parameters.AddWithValue("param4", cardno);
            }
            else if (membid.Length > 3)
            {
                cmd.Parameters.AddWithValue("param1", membid);
                cmd.Parameters.AddWithValue("param2", membid);

            }
            else if (cardno.Length > 3)
            {
                cmd.Parameters.AddWithValue("param1", cardno);
                cmd.Parameters.AddWithValue("param2", cardno);
            }
            dt = new DataTable();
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
    #endregion

    #region Earlier Refno
    public DataTable FillEarlierRelatedClaimData(string refno)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;
        try
        {
            string Qry = @"SELECT PR.RELATED_RFNO REFNO, PD.PR_NAME,PD.PR_TPAID,PD.PR_POLNO,HD.DCNAME,TD.CLAIMSTATUS STATUS,TD.CLAIMPROTIME PROCESSTIME,TD.APPAMOUNT TOTALAPPAMOUNT
                         FROM (SELECT * FROM OP_PREAUTH_RELATED_REFNO WHERE REFNO=@REFNO_1 AND HID=(SELECT MAX(HID) FROM OP_PREAUTH_RELATED_REFNO WHERE REFNO=@REFNO_2 )) PR
                         LEFT OUTER JOIN OP_PATIENTINFODETAILS PD ON PR.RELATED_RFNO =PD.REFNO LEFT OUTER JOIN OP_HOSPDETAILS HD ON PR.RELATED_RFNO=HD.REFNO
                         INNER JOIN OP_TPADETAILS TD ON PR.RELATED_RFNO=TD.REFNO  AND TD.CLAIMSTATUS<>'UNSUBMITTED' ";
            cmd = new SqlCommand(Qry, conn1);
            cmd.Parameters.AddWithValue("@REFNO_1", refno);
            cmd.Parameters.AddWithValue("@REFNO_2", refno);
            da = new SqlDataAdapter(cmd);
            dt = new DataTable();
            da.Fill(dt);
        }
        catch (Exception Ex)
        {
            throw Ex;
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

    # region Transaction Trial

    public DataTable FillTPAClaimsGridView(string entitycode, string tablename, string username, string tpaname, bool issearch, string userrole)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        try
        {
            string searchQuery = "";
            string datequery = "";
            if (username.Length > 2)
            {
                searchQuery = @" and a.pr_name LIKE '%' + ? +'%' ";
            }
            if (tpaname.Length > 3)
            {
                searchQuery = searchQuery + @" and c.HOSPODE = ? ";
            }
            if (userrole.ToLower().Equals("govt viewer"))
            {
                searchQuery = searchQuery + @" and m.OWNERTYPE='Government' ";
            }
            if (userrole.ToLower().Equals("govt viewer dme"))
            {
                searchQuery = searchQuery + @" and m.OWNERTYPE='Government' and m.SERVICETYPE='DME' ";
            }
            if (userrole.ToLower().Equals("govt viewer dms"))
            {
                searchQuery = searchQuery + @" and m.OWNERTYPE='Government' and m.SERVICETYPE='DMS' ";
            }
            if (userrole.ToLower().Equals("govt viewer dph"))
            {
                searchQuery = searchQuery + @" and m.OWNERTYPE='Government' and m.SERVICETYPE='DPH' ";
            }
            dt = new DataTable();
            string query_main = "";
            if (issearch)
            {
                datequery = " ORDER BY CLAIMSUBTIME DESC";
            }
            else
            {
                datequery = " AND CLAIMSUBTIME>GETDATE()-60 ORDER BY CLAIMSUBTIME DESC";
            }
            query_main = "SELECT 'C' TYPE,a.REFNO,pr_name,b.DCNAME , a.USERID,c.CLAIMAPPROVER APPROVEDBY,c.CLAIMSTATUS status from OP_PATIENTINFODETAILS a WITH (NOLOCK) inner join OP_HOSPDETAILS b WITH (NOLOCK) on a.REFNO=b.REFNO inner join OP_TPADETAILS c WITH (NOLOCK) on a.REFNO = c.REFNO inner join OP_PATIENTMEDIDETAIL d WITH (NOLOCK) on a.REFNO=d.REFNO inner join OP_PPN_PATADDINFO e WITH (NOLOCK) on a.REFNO=e.REFNO where CLAIMSTATUS<>'UNSUBMITTED' and a.TPACODE=?";
            query_main = query_main + searchQuery + datequery;
            cmd = new OleDbCommand(query_main, conn);
            cmd.Parameters.AddWithValue("ventitycode", entitycode);
            if (username.Length > 2)
            {
                cmd.Parameters.AddWithValue("vuserName", username);
            }
            if (tpaname.Length > 3)
            {
                cmd.Parameters.AddWithValue("vhospcode", tpaname);
            }
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            if (adpt != null) adpt.Dispose();
            if (cmd != null) cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable FillHsTransactionTrailDetailClaims(string refno)
    {
        OleDbDataAdapter adpt = null;
        OleDbCommand cmd = null;
        DataTable dt = null;
        try
        {
            string query = "SELECT PR_NAME,PR_TPA,h.DCNAME,a.historyid,a.HOSPCLAIMREQ HOSPREQUEST,p.userid,(convert(varchar,a.CLAIMSUBTIME,103)+' '+convert(varchar,a.CLAIMSUBTIME,108)) datetime1,a.CLAIMRESPSTATUS TPARESPONSE,a.CLAIMAPPROVER approvedby,(convert(varchar,a.CLAIMPROTIME,103)+' '+convert(varchar,a.CLAIMPROTIME,108)) authorizedtime,a.CLAIMAPPAMOUNT appamount,b.VID,(convert(varchar,b.VTIME,103)+' '+convert(varchar,b.VTIME,108)) VTIME FROM  OP_PATIENTINFODETAILS p,OP_HOSPDETAILS h,OP_CLAIMSHISTORYTABLE a LEFT OUTER JOIN OP_CGHS_CLAIM_VALID b ON(a.refno=b.refno AND a.HISTORYID=b.HID) WHERE a.REFNO=p.REFNO AND a.REFNO=h.REFNO AND p.REFNO=h.REFNO AND a.REFNO=? ORDER BY a.HISTORYID ASC";
            cmd = new OleDbCommand(query, conn);
            cmd.Parameters.AddWithValue("@refno", refno);

            adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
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

    # endregion

    public DataTable FillTPAClaimsGridView(string btnType, string userrole, string entitycode, string tpazone, string tpavalue, string txtname)
    {
        EnablePayerValidatorRoleDAL objEnablePayerValidatorRole = new EnablePayerValidatorRoleDAL();
        DataTable globalDataTable = null;
        SqlCommand cmd = null;
        SqlDataAdapter adpt = null;       
        try
        {
            globalDataTable = new DataTable();

            string selectQuery = "";
            string searchQuery = "";
            string condquery = "";
            string query_main = "";

            int inboxsize = 30;         
            switch (btnType)
            {

                case "PageLoad":
                    if (userrole.Contains("Validator"))
                    {
                        selectQuery = @" and T.CLAIMRESPSTATUS is Null and T.claimstatus!='UNSUBMITTED' and v.VTIME is null Order By dateorder asc";
                    }
                    else if (userrole.Contains("Claims Head"))
                    {
                        selectQuery = @" AND b.CLAIMHEAD_STATUS IS NULL AND T.CLAIMRESPSTATUS IS NOT NULL ORDER BY ClaimProcesTime ASC ";
                    }
                    else if (userrole.Contains("CMO"))
                    {
                        selectQuery = @" and T.CLAIMRESPSTATUS is not null and b.CMO_STATUS is null and b.CLAIMHEAD_STATUS is null Order By ClaimProcesTime asc";
                    }
                    else if (userrole.Contains("Viewer"))
                    {
                        selectQuery = @" and T.CLAIMRESPSTATUS is Null and T.claimstatus!='UNSUBMITTED' order by dateorder asc";
                    }
                    else if (userrole.Contains("Approver"))
                    {
                        //selectQuery = @" and T.CLAIMRESPSTATUS is not Null and T.claimstatus ='PRE-VALIDATED' order by ClaimProcesTime asc";
                        selectQuery = @" and T.claimstatus ='PRE-VALIDATED' order by ClaimProcesTime asc";
                    }
                    else
                    {

                        bool isvalREnable = false;
                        string valcachekey = "VRoleEnable_" + entitycode;
                        if (HttpRuntime.Cache[valcachekey] == null)
                        {
                            objEnablePayerValidatorRole.isvroleEnable_Entity(entitycode);
                        }
                        if (HttpRuntime.Cache[valcachekey] != null)
                        {
                            isvalREnable = (bool)HttpRuntime.Cache[valcachekey];
                            //isvalREnable = true;
                        }
                        if (isvalREnable)
                        {
                            selectQuery = @" and T.CLAIMRESPSTATUS is Null AND v.VTIME is not null and T.claimstatus!='UNSUBMITTED' order by dateorder asc";

                        }
                        else
                        {
                            selectQuery = @" and T.CLAIMRESPSTATUS is Null and T.claimstatus!='UNSUBMITTED' order by dateorder asc";
                        }

                    }
                    searchQuery = "";
                    break;
                case "btnsubmitted":
                    selectQuery = @" and T.claimstatus='SUBMITTED' order by dateorder asc";
                    break;
                case "UnProcessed":
                        if (userrole.Contains("Validator"))
                        {
                            selectQuery = @" and T.CLAIMRESPSTATUS is Null and T.claimstatus!='UNSUBMITTED' and v.VTIME is null Order By dateorder asc";
                        }
                        else if (userrole.Contains("Claims Head"))
                        {
                            selectQuery = @" AND b.CLAIMHEAD_STATUS IS NULL AND T.CLAIMRESPSTATUS IS NOT NULL ORDER BY ClaimProcesTime ASC ";
                        }
                        else if (userrole.Contains("CMO"))
                        {
                            selectQuery = @" and T.CLAIMRESPSTATUS is not null and b.CMO_STATUS is null and b.CLAIMHEAD_STATUS is null Order By ClaimProcesTime asc";
                        }
                        else if (userrole.Contains("Viewer"))
                        {
                            selectQuery = @" and T.CLAIMRESPSTATUS is Null and T.claimstatus!='UNSUBMITTED' order by dateorder asc";
                        }
                        else
                        {

                            bool isvalREnable = false;
                            string valcachekey = "VRoleEnable_" + entitycode;
                            if (HttpRuntime.Cache[valcachekey] == null)
                            {
                                objEnablePayerValidatorRole.isvroleEnable_Entity(entitycode);
                            }
                            if (HttpRuntime.Cache[valcachekey] != null)
                            {
                                isvalREnable = (bool)HttpRuntime.Cache[valcachekey];
                                //isvalREnable = true;
                            }
                            if (isvalREnable)
                            {
                                selectQuery = @" and T.CLAIMRESPSTATUS is Null AND v.VTIME is not null and T.claimstatus!='UNSUBMITTED' order by dateorder asc";
                            }
                            else
                            {
                                selectQuery = @" and T.CLAIMRESPSTATUS is Null and T.claimstatus!='UNSUBMITTED' order by dateorder asc";
                            }

                        }
                    break;
                case "Processed":                
                    if (userrole.ToLower().Contains("validator"))
                    {
                        selectQuery = @" and  VTIME is not null Order By VTIME desc";
                    }
                    else if (userrole.ToLower().Contains("cmo"))
                    {
                        selectQuery = @" and  b.CMO_STATUS is not null Order By ClaimProcesTime desc";
                    }
                    else if (userrole.ToLower().Contains("head"))
                    {
                        selectQuery = @" AND b.CLAIMHEAD_STATUS is not null Order By ClaimProcesTime desc";
                    }
                    else
                    {
                            selectQuery = @" and T.CLAIMRESPSTATUS is Not Null order by ClaimProcesTime desc ";                     
                    }
                    break;
                case "Search":
                    searchQuery = "";
                    string userName = txtname.Trim().ToUpper();
                    if (userName.Contains("'"))
                    {
                        userName = userName.Replace("'", "''");
                    }
                    if (tpavalue.Trim().Length > 2)
                    {
                        condquery = @" and DCCODE =@ventitycode";
                    }
                    if (userName.Trim().Length > 2)
                    {
                        condquery = condquery + " and (pr_name LIKE '%'+ @vuserName +'%'  OR a.refno LIKE '%' + @vrefno + '%' OR pr_polno LIKE '%' + @pr_polno + '%' OR pr_tpaid LIKE '%' + @pr_tpaid + '%') ";
                    }
                    searchQuery = condquery;
                    break;
            }           

            if (userrole.Contains("Validator"))
            {
//                query_main = @"select ROUND(convert(float,(GETDATE()-a.CLAIMSUBTIME)),1) AGING,ROUND(convert(float,(GETDATE()-H.CLAIMSUBTIME)),1) TOTAGING,a.refno,pr_name,DCNAME ,
//                                (convert(varchar(10), a.CLAIMSUBTIME,103)+' '+RIGHT(convert(varchar,a.CLAIMSUBTIME,100),7)) CLAIMSUBTIME,(convert(varchar(10),t.CLAIMPROTIME,103)+' '+RIGHT(convert(varchar,t.CLAIMPROTIME,100),7)) CLAIMPROTIME
//                                ,t.CLAIMSTATUS, FlOOR(t.CLAIMAPPAMOUNT)CLAIMAPPAMOUNT,a.CLAIMSUBTIME dateorder,t.CLAIMPROTIME ClaimProcesTime,(CASE WHEN v.VREMARKS IS NULL THEN NULL ELSE SUBSTRING(v.VREMARKS,0,20)+'...' END) VREMARKS
//                                ,a.CLAIM_HIST_TABLE_SZ HID,tpazone,PACKAGE_PRO,PKG_CATEGORY ,PACKAGE_PRO,PKG_CATEGORY ,pr_polno,PR_TPA,a.DCNAME HOSPNAME  FROM OP_PATIENTINFODETAILS p,OP_TPADETAILS t,OP_HOSPDETAILS a 
//                                LEFT OUTER JOIN PACKAGE_SPECIALITY ON (a.PACKAGE_PRO=PROCEDURECODE AND ENTITYCODE=? ), OP_EXTENDED_CLAIMS b LEFT OUTER JOIN OP_CGHS_CLAIM_VALID v ON(b.REFNO=v.REFNO AND b.HID=v.HID) 
//                                LEFT OUTER JOIN OP_CLAIMSHISTORYTABLE H ON(H.REFNO =b.REFNO and H.HISTORYID='1')where p.refno=t.refno and p.refno=a.refno and p.REFNO=b.REFNO AND a.CLAIM_HIST_TABLE_SZ=b.HID and tpacode=?";
                query_main = @"select ROUND(convert(float,(GETDATE()-a.CLAIMSUBTIME)),1) AGING,ROUND(convert(float,(GETDATE()-a.FirstClaimSubmit)),1) TOTAGING,a.refno,pr_name,DCNAME ,
                                (convert(varchar(10), a.CLAIMSUBTIME,103)+' '+RIGHT(convert(varchar,a.CLAIMSUBTIME,100),7)) CLAIMSUBTIME,(convert(varchar(10),t.CLAIMPROTIME,103)+' '+RIGHT(convert(varchar,t.CLAIMPROTIME,100),7)) CLAIMPROTIME
                                ,t.CLAIMSTATUS, FlOOR(t.CLAIMAPPAMOUNT)CLAIMAPPAMOUNT,a.CLAIMSUBTIME dateorder,t.CLAIMPROTIME ClaimProcesTime,(CASE WHEN v.VREMARKS IS NULL THEN NULL ELSE SUBSTRING(v.VREMARKS,0,20)+'...' END) VREMARKS
                                ,a.CLAIM_HIST_TABLE_SZ HID,tpazone,PACKAGE_PRO,PACKAGE_PRO ,pr_polno,PR_TPA,a.DCNAME HOSPNAME,a.CLAIM_HIST_TABLE_SZ, e.INT_MSG_LASTPOSTEDBY, e.INT_MSG_STATUS from OP_PATIENTINFODETAILS p WITH (NOLOCK) 
                                inner join OP_TPADETAILS t WITH (NOLOCK) on t.REFNO=p.REFNO 
                                 inner join OP_HOSPDETAILS a WITH (NOLOCK) on a.REFNO=t.REFNO 
                                 inner join OP_EXTENDED_CLAIMS b WITH (NOLOCK) on b.REFNO=a.REFNO 
                                 inner join OP_PPN_PATADDINFO e with (nolock) on e.REFNO= b.REFNO 
                                LEFT OUTER JOIN OP_CGHS_CLAIM_VALID v WITH (NOLOCK) ON(b.REFNO=v.REFNO AND b.HID=v.HID)  
                                where p.refno=t.refno and p.refno=a.refno and p.REFNO=b.REFNO AND a.CLAIM_HIST_TABLE_SZ=b.HID and tpacode=@ventitycode2";
            }
            else if (userrole.Contains("Claims Head"))
            {
//                query_main = @"select ROUND(convert(float,(GETDATE()-a.CLAIMSUBTIME)),1) AGING,ROUND(convert(float,(GETDATE()-H.CLAIMSUBTIME)),1) TOTAGING,a.refno,pr_name,DCNAME ,(CONVERT(VARCHAR(10),a.CLAIMSUBTIME,103) +' '+ RIGHT(CONVERT(VARCHAR,a.CLAIMSUBTIME,100),7)) CLAIMSUBTIME,
//                                (CONVERT(VARCHAR(10),t.CLAIMPROTIME,103) +' '+ RIGHT(CONVERT(VARCHAR,t.CLAIMPROTIME,100),7)) CLAIMPROTIME,t.CLAIMSTATUS, FlOOR(t.CLAIMAPPAMOUNT)CLAIMAPPAMOUNT,a.CLAIMSUBTIME dateorder
//                                ,t.CLAIMPROTIME ClaimProcesTime,(CASE WHEN v.VREMARKS IS NULL THEN NULL ELSE SUBSTRING(v.VREMARKS,0,20)+'...' END) VREMARKS, a.CLAIM_HIST_TABLE_SZ HID,tpazone,PACKAGE_PRO,PKG_CATEGORY  
//                                ,pr_polno,PR_TPA,a.DCNAME HOSPNAME  FROM OP_PATIENTINFODETAILS p,OP_TPADETAILS t,OP_HOSPDETAILS a LEFT OUTER JOIN PACKAGE_SPECIALITY ON (a.PACKAGE_PRO=PROCEDURECODE AND ENTITYCODE=? ), OP_EXTENDED_CLAIMS b 
//                                LEFT OUTER JOIN OP_CGHS_CLAIM_VALID v ON(b.REFNO=v.REFNO AND b.HID=v.HID) LEFT OUTER JOIN OP_CLAIMSHISTORYTABLE H ON (H.REFNO=b.REFNO AND H.HISTORYID='1') 
//                                where p.refno=t.refno and p.refno=a.refno and p.REFNO=b.REFNO AND a.CLAIM_HIST_TABLE_SZ=b.HID and tpacode=?";
                query_main = @"select ROUND(convert(float,(GETDATE()-a.CLAIMSUBTIME)),1) AGING,ROUND(convert(float,(GETDATE()-a.FirstClaimSubmit)),1) TOTAGING,a.refno,pr_name,DCNAME ,(CONVERT(VARCHAR(10),a.CLAIMSUBTIME,103) +' '+ RIGHT(CONVERT(VARCHAR,a.CLAIMSUBTIME,100),7)) CLAIMSUBTIME,
                                (CONVERT(VARCHAR(10),t.CLAIMPROTIME,103) +' '+ RIGHT(CONVERT(VARCHAR,t.CLAIMPROTIME,100),7)) CLAIMPROTIME,t.CLAIMSTATUS, FlOOR(t.CLAIMAPPAMOUNT)CLAIMAPPAMOUNT,a.CLAIMSUBTIME dateorder
                                ,t.CLAIMPROTIME ClaimProcesTime,(CASE WHEN v.VREMARKS IS NULL THEN NULL ELSE SUBSTRING(v.VREMARKS,0,20)+'...' END) VREMARKS, a.CLAIM_HIST_TABLE_SZ HID,tpazone,PACKAGE_PRO  
                                ,pr_polno,PR_TPA,a.DCNAME HOSPNAME,a.CLAIM_HIST_TABLE_SZ, e.INT_MSG_LASTPOSTEDBY, e.INT_MSG_STATUS   from OP_PATIENTINFODETAILS p WITH (NOLOCK) 
                                inner join OP_TPADETAILS t WITH (NOLOCK) on t.REFNO=p.REFNO 
                                 inner join OP_HOSPDETAILS a WITH (NOLOCK) on a.REFNO=t.REFNO 
                                 inner join OP_EXTENDED_CLAIMS b WITH (NOLOCK) on b.REFNO=a.REFNO 
                                 inner join OP_PPN_PATADDINFO e with (nolock) on e.REFNO= b.REFNO 
                                LEFT OUTER JOIN OP_CGHS_CLAIM_VALID v WITH (NOLOCK) ON(b.REFNO=v.REFNO AND b.HID=v.HID)  
                                where p.refno=t.refno and p.refno=a.refno and p.REFNO=b.REFNO AND a.CLAIM_HIST_TABLE_SZ=b.HID and tpacode=@ventitycode2";
            }
            else if (userrole.Contains("CMO"))
            {
//                query_main = @"select ROUND(convert(float,(GETDATE()-a.CLAIMSUBTIME)),1) AGING ,ROUND(convert(float,(GETDATE()-H.CLAIMSUBTIME)),1) TOTAGING,a.refno,pr_name,PR_TPA,DCNAME ,
//                                (CONVERT(VARCHAR(10),a.CLAIMSUBTIME,103) +' '+ RIGHT(CONVERT(VARCHAR,a.CLAIMSUBTIME,100),7)) CLAIMSUBTIME,(CONVERT(VARCHAR(10),t.CLAIMPROTIME,103) +' '+ RIGHT(CONVERT(VARCHAR,t.CLAIMPROTIME,100),7)) CLAIMPROTIME,
//                                t.CLAIMSTATUS, FlOOR(t.CLAIMAPPAMOUNT)CLAIMAPPAMOUNT,a.CLAIMSUBTIME dateorder,t.CLAIMPROTIME ClaimProcesTime,(CASE WHEN v.VREMARKS IS NULL THEN NULL ELSE SUBSTRING(v.VREMARKS,0,20)+'...' END) VREMARKS,
//                                a.CLAIM_HIST_TABLE_SZ HID,tpazone,PACKAGE_PRO,PKG_CATEGORY,pr_polno,a.DCNAME HOSPNAME   FROM OP_PATIENTINFODETAILS p,OP_TPADETAILS t,OP_HOSPDETAILS a LEFT OUTER JOIN PACKAGE_SPECIALITY ON (a.PACKAGE_PRO=PROCEDURECODE AND ENTITYCODE=? ), OP_EXTENDED_CLAIMS b 
//                                LEFT OUTER JOIN OP_CGHS_CLAIM_VALID v ON(b.REFNO=v.REFNO AND b.HID=v.HID) LEFT OUTER JOIN OP_CLAIMSHISTORYTABLE H ON(H.REFNO =b.REFNO AND H.HISTORYID='1')
//                                where p.refno=t.refno and p.refno=a.refno and p.REFNO=b.REFNO AND a.CLAIM_HIST_TABLE_SZ=b.HID and tpacode=?";
                query_main = @"select ROUND(convert(float,(GETDATE()-a.CLAIMSUBTIME)),1) AGING ,ROUND(convert(float,(GETDATE()-a.FirstClaimSubmit)),1) TOTAGING,a.refno,pr_name,PR_TPA,DCNAME ,
                                (CONVERT(VARCHAR(10),a.CLAIMSUBTIME,103) +' '+ RIGHT(CONVERT(VARCHAR,a.CLAIMSUBTIME,100),7)) CLAIMSUBTIME,(CONVERT(VARCHAR(10),t.CLAIMPROTIME,103) +' '+ RIGHT(CONVERT(VARCHAR,t.CLAIMPROTIME,100),7)) CLAIMPROTIME,
                                t.CLAIMSTATUS, FlOOR(t.CLAIMAPPAMOUNT)CLAIMAPPAMOUNT,a.CLAIMSUBTIME dateorder,t.CLAIMPROTIME ClaimProcesTime,(CASE WHEN v.VREMARKS IS NULL THEN NULL ELSE SUBSTRING(v.VREMARKS,0,20)+'...' END) VREMARKS,
                                a.CLAIM_HIST_TABLE_SZ HID,tpazone,PACKAGE_PRO,pr_polno,a.DCNAME HOSPNAME,a.CLAIM_HIST_TABLE_SZ, e.INT_MSG_LASTPOSTEDBY, e.INT_MSG_STATUS   from OP_PATIENTINFODETAILS p WITH (NOLOCK) 
                                inner join OP_TPADETAILS t WITH (NOLOCK) on t.REFNO=p.REFNO 
                                 inner join OP_HOSPDETAILS a WITH (NOLOCK) on a.REFNO=t.REFNO 
                                 inner join OP_EXTENDED_CLAIMS b WITH (NOLOCK) on b.REFNO=a.REFNO 
                                 inner join OP_PPN_PATADDINFO e with (nolock) on e.REFNO= b.REFNO 
                                LEFT OUTER JOIN OP_CGHS_CLAIM_VALID v WITH (NOLOCK) ON(b.REFNO=v.REFNO AND b.HID=v.HID) 
                                where p.refno=t.refno and p.refno=a.refno and p.REFNO=b.REFNO AND a.CLAIM_HIST_TABLE_SZ=b.HID and tpacode=@ventitycode2";
            }
            else if (userrole.Contains("Viewer"))
            {
//                query_main = @"select ROUND(convert(float,(GETDATE()-a.CLAIMSUBTIME)),1) AGING,ROUND(convert(float,(GETDATE()-H.CLAIMSUBTIME)),1) TOTAGING ,a.refno,pr_name,PR_TPA,DCNAME ,
//                                (CONVERT(VARCHAR(10),A.CLAIMSUBTIME,103) +' '+ RIGHT(CONVERT(VARCHAR,A.CLAIMSUBTIME,100),7)) CLAIMSUBTIME,(CONVERT(VARCHAR(10),T.CLAIMPROTIME,103) +' '+ RIGHT(CONVERT(VARCHAR,T.CLAIMPROTIME,100),7)) CLAIMPROTIME
//                                ,T.CLAIMSTATUS, FlOOR(T.CLAIMAPPAMOUNT)CLAIMAPPAMOUNT,A.CLAIMSUBTIME dateorder,T.CLAIMPROTIME ClaimProcesTime,(CASE WHEN v.VREMARKS IS NULL THEN NULL ELSE SUBSTRING(v.VREMARKS,0,20)+'...' END) VREMARKS
//                                ,a.CLAIM_HIST_TABLE_SZ HID,tpazone,PACKAGE_PRO,PKG_CATEGORY,pr_polno,a.DCNAME HOSPNAME   FROM OP_PATIENTINFODETAILS p,OP_TPADETAILS t,OP_HOSPDETAILS a LEFT OUTER JOIN PACKAGE_SPECIALITY ON (a.PACKAGE_PRO=PROCEDURECODE AND ENTITYCODE=? ), OP_EXTENDED_CLAIMS b 
//                                LEFT OUTER JOIN OP_CGHS_CLAIM_VALID v ON(b.REFNO=v.REFNO AND b.HID=v.HID) LEFT OUTER JOIN OP_CLAIMSHISTORYTABLE H ON (H.REFNO=b.REFNO AND H.HISTORYID='1')
//                                where p.refno=t.refno and p.refno=a.refno and p.REFNO=b.REFNO AND a.CLAIM_HIST_TABLE_SZ=b.HID and tpacode=?";
                query_main = @"select ROUND(convert(float,(GETDATE()-a.CLAIMSUBTIME)),1) AGING,ROUND(convert(float,(GETDATE()-a.FirstClaimSubmit)),1) TOTAGING ,a.refno,pr_name,PR_TPA,DCNAME ,
                                (CONVERT(VARCHAR(10),A.CLAIMSUBTIME,103) +' '+ RIGHT(CONVERT(VARCHAR,A.CLAIMSUBTIME,100),7)) CLAIMSUBTIME,(CONVERT(VARCHAR(10),T.CLAIMPROTIME,103) +' '+ RIGHT(CONVERT(VARCHAR,T.CLAIMPROTIME,100),7)) CLAIMPROTIME
                                ,T.CLAIMSTATUS, FlOOR(T.CLAIMAPPAMOUNT)CLAIMAPPAMOUNT,A.CLAIMSUBTIME dateorder,T.CLAIMPROTIME ClaimProcesTime,(CASE WHEN v.VREMARKS IS NULL THEN NULL ELSE SUBSTRING(v.VREMARKS,0,20)+'...' END) VREMARKS
                                ,a.CLAIM_HIST_TABLE_SZ HID,tpazone,PACKAGE_PRO,pr_polno,a.DCNAME HOSPNAME,a.CLAIM_HIST_TABLE_SZ, e.INT_MSG_LASTPOSTEDBY, e.INT_MSG_STATUS  from OP_PATIENTINFODETAILS p WITH (NOLOCK) 
                                inner join OP_TPADETAILS t WITH (NOLOCK) on t.REFNO=p.REFNO 
                                 inner join OP_HOSPDETAILS a WITH (NOLOCK) on a.REFNO=t.REFNO 
                                 inner join OP_EXTENDED_CLAIMS b WITH (NOLOCK) on b.REFNO=a.REFNO 
                                 inner join OP_PPN_PATADDINFO e with (nolock) on e.REFNO= b.REFNO 
                                LEFT OUTER JOIN OP_CGHS_CLAIM_VALID v WITH (NOLOCK) ON(b.REFNO=v.REFNO AND b.HID=v.HID) 
                                where p.refno=t.refno and p.refno=a.refno and p.REFNO=b.REFNO AND a.CLAIM_HIST_TABLE_SZ=b.HID and tpacode=@ventitycode2";
                if (userrole.ToLower().Equals("govt viewer"))
                {
                    query_main = query_main + " and m.OWNERTYPE='Government' ";
                }
                if (userrole.ToLower().Equals("govt viewer dme"))
                {
                    searchQuery = searchQuery + @" and m.OWNERTYPE='Government' and m.SERVICETYPE='DME' ";
                }
                if (userrole.ToLower().Equals("govt viewer dms"))
                {
                    searchQuery = searchQuery + @" and m.OWNERTYPE='Government' and m.SERVICETYPE='DMS' ";
                }
                if (userrole.ToLower().Equals("govt viewer dph"))
                {
                    searchQuery = searchQuery + @" and m.OWNERTYPE='Government' and m.SERVICETYPE='DPH' ";
                }
            }
            else
            {
                bool isvalREnable = false;
                string valcachekey = "VRoleEnable_" + entitycode;
                if (HttpRuntime.Cache[valcachekey] == null)
                {
                    objEnablePayerValidatorRole.isvroleEnable_Entity(entitycode);
                }
                if (HttpRuntime.Cache[valcachekey] != null)
                {
                    isvalREnable = (bool)HttpRuntime.Cache[valcachekey];
                    //isvalREnable = true;
                }
                if (isvalREnable)
                {
//                    query_main = @"select ROUND(convert(float,(GETDATE()-a.CLAIMSUBTIME)),1) AGING,ROUND(convert(float,(GETDATE()-H.CLAIMSUBTIME)),1) TOTAGING,a.refno,pr_name,PR_TPA,DCNAME ,
//                                    (CONVERT(VARCHAR(10),A.CLAIMSUBTIME,103) +' '+ RIGHT(CONVERT(VARCHAR,A.CLAIMSUBTIME,100),7)) CLAIMSUBTIME,(CONVERT(VARCHAR(10),T.CLAIMPROTIME,103) +' '+ RIGHT(CONVERT(VARCHAR,T.CLAIMPROTIME,100),7)) CLAIMPROTIME,
//                                    T.claimstatus,T.CLAIMAPPAMOUNT,A.CLAIMSUBTIME dateorder,T.CLAIMPROTIME ClaimProcesTime,(CASE WHEN v.VREMARKS IS NULL THEN NULL ELSE SUBSTRING(v.VREMARKS,0,20)+'...' END) VREMARKS,
//                                    a.CLAIM_HIST_TABLE_SZ HID,tpazone,PACKAGE_PRO,PKG_CATEGORY,pr_polno,a.DCNAME HOSPNAME   FROM OP_PATIENTINFODETAILS p,OP_TPADETAILS t,OP_HOSPDETAILS a LEFT OUTER JOIN PACKAGE_SPECIALITY ON (a.PACKAGE_PRO=PROCEDURECODE AND ENTITYCODE=? ),OP_EXTENDED_CLAIMS b 
//                                    LEFT OUTER JOIN OP_CGHS_CLAIM_VALID v ON(b.REFNO=v.REFNO AND b.HID=v.HID) LEFT OUTER JOIN OP_CLAIMSHISTORYTABLE H ON(H.REFNO=b.REFNO AND H.HISTORYID='1')
//                                    where p.refno=t.refno and p.refno=a.refno and p.REFNO=b.REFNO AND a.CLAIM_HIST_TABLE_SZ=b.HID and tpacode=?";
                    query_main = @"select ROUND(convert(float,(GETDATE()-a.CLAIMSUBTIME)),1) AGING,ROUND(convert(float,(GETDATE()-a.FirstClaimSubmit)),1) TOTAGING,a.refno,pr_name,PR_TPA,DCNAME ,
                                    (CONVERT(VARCHAR(10),A.CLAIMSUBTIME,103) +' '+ RIGHT(CONVERT(VARCHAR,A.CLAIMSUBTIME,100),7)) CLAIMSUBTIME,(CONVERT(VARCHAR(10),T.CLAIMPROTIME,103) +' '+ RIGHT(CONVERT(VARCHAR,T.CLAIMPROTIME,100),7)) CLAIMPROTIME,
                                    T.claimstatus,T.CLAIMAPPAMOUNT,A.CLAIMSUBTIME dateorder,T.CLAIMPROTIME ClaimProcesTime,(CASE WHEN v.VREMARKS IS NULL THEN NULL ELSE SUBSTRING(v.VREMARKS,0,20)+'...' END) VREMARKS,
                                    a.CLAIM_HIST_TABLE_SZ HID,tpazone,PACKAGE_PRO,pr_polno,a.DCNAME HOSPNAME,a.CLAIM_HIST_TABLE_SZ, e.INT_MSG_LASTPOSTEDBY, e.INT_MSG_STATUS   from OP_PATIENTINFODETAILS p WITH (NOLOCK) 
                                inner join OP_TPADETAILS t WITH (NOLOCK) on t.REFNO=p.REFNO 
                                 inner join OP_HOSPDETAILS a WITH (NOLOCK) on a.REFNO=t.REFNO 
                                 inner join OP_EXTENDED_CLAIMS b WITH (NOLOCK) on b.REFNO=a.REFNO 
                                 inner join OP_PPN_PATADDINFO e with (nolock) on e.REFNO= b.REFNO  
                                    LEFT OUTER JOIN OP_CGHS_CLAIM_VALID v WITH (NOLOCK) ON(b.REFNO=v.REFNO AND b.HID=v.HID) 
                                    where p.refno=t.refno and p.refno=a.refno and p.REFNO=b.REFNO AND a.CLAIM_HIST_TABLE_SZ=b.HID and tpacode=@ventitycode2";
                }
                else
                {
//                    query_main = @"select ROUND(convert(float,(GETDATE()-a.CLAIMSUBTIME)),1) AGING,ROUND(convert(float,(GETDATE()-H.CLAIMSUBTIME)),1) TOTAGING,a.refno,pr_name,PR_TPA,DCNAME ,
//                                    (CONVERT(VARCHAR(10),A.CLAIMSUBTIME,103) +' '+ RIGHT(CONVERT(VARCHAR,A.CLAIMSUBTIME,100),7)) CLAIMSUBTIME,(CONVERT(VARCHAR(10),T.CLAIMPROTIME,103) +' '+ RIGHT(CONVERT(VARCHAR,T.CLAIMPROTIME,100),7)) CLAIMPROTIME,
//                                    T.CLAIMSTATUS,T.CLAIMAPPAMOUNT,A.CLAIMSUBTIME dateorder,T.CLAIMPROTIME ClaimProcesTime,(CASE WHEN v.VREMARKS IS NULL THEN NULL ELSE SUBSTRING(v.VREMARKS,0,20)+'...' END) VREMARKS,
//                                    a.CLAIM_HIST_TABLE_SZ HID,tpazone,PACKAGE_PRO,PKG_CATEGORY,pr_polno,a.DCNAME HOSPNAME   FROM OP_PATIENTINFODETAILS p,OP_TPADETAILS t,OP_HOSPDETAILS a LEFT OUTER JOIN PACKAGE_SPECIALITY ON (a.PACKAGE_PRO=PROCEDURECODE AND ENTITYCODE=? ),OP_EXTENDED_CLAIMS b 
//                                    LEFT OUTER JOIN OP_CGHS_CLAIM_VALID v ON(b.REFNO=v.REFNO AND b.HID=v.HID) LEFT OUTER JOIN OP_CLAIMSHISTORYTABLE H ON(H.REFNO=b.REFNO AND H.HISTORYID='1')
//                                    where p.refno=t.refno and p.refno=a.refno and p.REFNO=b.REFNO AND a.CLAIM_HIST_TABLE_SZ=b.HID and tpacode=?";
                    query_main = @"select ROUND(convert(float,(GETDATE()-a.CLAIMSUBTIME)),1) AGING,ROUND(convert(float,(GETDATE()-a.FirstClaimSubmit)),1) TOTAGING,a.refno,pr_name,PR_TPA,DCNAME ,
                                    (CONVERT(VARCHAR(10),A.CLAIMSUBTIME,103) +' '+ RIGHT(CONVERT(VARCHAR,A.CLAIMSUBTIME,100),7)) CLAIMSUBTIME,(CONVERT(VARCHAR(10),T.CLAIMPROTIME,103) +' '+ RIGHT(CONVERT(VARCHAR,T.CLAIMPROTIME,100),7)) CLAIMPROTIME,
                                    T.CLAIMSTATUS,T.CLAIMAPPAMOUNT,A.CLAIMSUBTIME dateorder,T.CLAIMPROTIME ClaimProcesTime,(CASE WHEN v.VREMARKS IS NULL THEN NULL ELSE SUBSTRING(v.VREMARKS,0,20)+'...' END) VREMARKS,
                                    a.CLAIM_HIST_TABLE_SZ HID,tpazone,PACKAGE_PRO,pr_polno,a.DCNAME HOSPNAME,a.CLAIM_HIST_TABLE_SZ, e.INT_MSG_LASTPOSTEDBY, e.INT_MSG_STATUS   from OP_PATIENTINFODETAILS p WITH (NOLOCK) 
                                inner join OP_TPADETAILS t WITH (NOLOCK) on t.REFNO=p.REFNO 
                                 inner join OP_HOSPDETAILS a WITH (NOLOCK) on a.REFNO=t.REFNO 
                                 inner join OP_EXTENDED_CLAIMS b WITH (NOLOCK) on b.REFNO=a.REFNO 
                                 inner join OP_PPN_PATADDINFO e with (nolock) on e.REFNO= b.REFNO 
                                    LEFT OUTER JOIN OP_CGHS_CLAIM_VALID v WITH (NOLOCK) ON(b.REFNO=v.REFNO AND b.HID=v.HID) 
                                    where p.refno=t.refno and p.refno=a.refno and p.REFNO=b.REFNO AND a.CLAIM_HIST_TABLE_SZ=b.HID and tpacode=@ventitycode2";
                }

            }

            if (tpazone.Trim().Length > 2)
            {
                query_main = query_main + " AND TPAZONE=@vTPAZONE ";
            }
            if ((txtname.Trim().Length > 2) || tpavalue.Trim().Length > 2)
            {
                if (searchQuery.Length > 5)
                {
                    query_main = query_main + searchQuery + selectQuery;
                }
                else
                {
                    query_main = query_main + " AND A.CLAIMSUBTIME>GETDATE()-" + inboxsize + " " + searchQuery + selectQuery;
                }
            }
            else
            {
                query_main = query_main + " AND A.CLAIMSUBTIME>GETDATE()-" + inboxsize + " " + searchQuery + selectQuery;
            }

            cmd = new SqlCommand(query_main, conn1);
            //cmd.Parameters.AddWithValue("ventitycode1", entitycode);
            cmd.Parameters.AddWithValue("@ventitycode2", entitycode);
            if (tpazone.Trim().Length > 2)
            {
                cmd.Parameters.AddWithValue("@vTPAZONE", tpazone.ToString());
            }
            if (searchQuery.Trim().Length > 5)
            {
                if (tpavalue.Trim().Length > 2)
                {
                    cmd.Parameters.AddWithValue("@ventitycode", tpavalue.ToString());
                }
                if (txtname.Trim().Length > 2)
                {
                    string searchkey = txtname.Trim().ToUpper();
                    cmd.Parameters.AddWithValue("@vuserName", searchkey);
                    cmd.Parameters.AddWithValue("@vrefno", searchkey);
                    cmd.Parameters.AddWithValue("@pr_polno", searchkey);
                    cmd.Parameters.AddWithValue("@pr_tpaid", searchkey);
                }
            }
			cmd.CommandTimeout = 1000;
            adpt = new SqlDataAdapter(cmd);
            adpt.Fill(globalDataTable);

        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (adpt != null) adpt.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        
        }
        return globalDataTable;
    }

    public DataTable FillClaimsDCGridView(string btnType, string tpaName, string userName, string entitycode)
    {
        DataTable globalDataTable = null;
        SqlCommand cmd = null;
        SqlDataAdapter adpt = null;
        try
        {
            globalDataTable = new DataTable();
            string selectQuery = "", searchQuery = "", datequery = "";
            string condquery = "";
            int inboxsize = 30;
            int inboxsize1 = 30;
            switch (btnType)
            {
                case "PageLoad":

                    datequery = " AND CLAIMSUBTIME> dateadd(day,-" + inboxsize + ", getdate()) ";
                    selectQuery = " AND CLAIMRESPSTATUS is Not Null  ORDER BY ClaimProcesTime ASC";

                    //selectQuery = "";
                    //searchQuery = "";
                    //datequery = " AND CLAIMSUBTIME > dateadd(day,-" + inboxsize + ", getdate()) ";
                    break;
                case "UnSubmitted":
                    datequery = " AND convert(varchar,datetime1,103)> dateadd(day,-" + inboxsize1 + ", getdate()) ";
                    selectQuery = " AND claimstatus='UNSUBMITTED' AND TOTALAPPAMOUNT>0 ORDER BY convert(varchar,datetime1,103) ASC";
                    break;
                case "Submitted":
                    datequery = " AND CLAIMSUBTIME> dateadd(day,-" + inboxsize + ", getdate()) ";
                    selectQuery = " AND claimstatus='SUBMITTED' ORDER BY dateorder ASC";
                    break;
                case "Processed":
                    datequery = " AND CLAIMSUBTIME> dateadd(day,-" + inboxsize + ", getdate()) ";
                    selectQuery = " AND CLAIMRESPSTATUS is Not Null  ORDER BY ClaimProcesTime DESC";
                    break;
                case "UnProcessed":
                    datequery = " AND CLAIMSUBTIME> dateadd(day,-" + inboxsize + ", getdate()) ";
                    selectQuery = " AND CLAIMRESPSTATUS is Null AND claimstatus <> 'UNSUBMITTED' ORDER BY dateorder ASC";
                    break;
                case "Search":
                    searchQuery = "";
                    if (tpaName.Trim().Length > 2)
                    {
                        condquery = " and TPACODE = @vTPACODE ";
                        datequery = "";
                    }
                    if (userName.Length > 2)
                    {
                        condquery = condquery + " AND (pr_name LIKE '%'+ @vuserName1 +'%' OR T.refno LIKE '%'+ @vuserName2 +'%'  OR pr_polno =  @vuserName3) ";
                        //condquery = condquery + " AND UPPER(pr_name) LIKE '%'+ ? +'%' ";
                        datequery = "";
                    }
                    searchQuery = condquery;
                    break;
            }

            string query_main = "select  T.refno,pr_name,pr_tpa ,DCNAME hospname,'' AGING,'' TOTAGING,'' PACKAGE_PRO,'' PKG_CATEGORY,p.TPAZONE,(convert(varchar(10),CLAIMSUBTIME,103)+' '+RIGHT(convert(varchar, CLAIMSUBTIME,100),7)) CLAIMSUBTIME, (convert(varchar(10), CLAIMPROTIME,103)+' '+RIGHT(convert(varchar,CLAIMPROTIME,100),7)) CLAIMPROTIME,claimstatus, (CASE(claimstatus) WHEN 'VALIDATED' THEN 0 ELSE FLOOR(CLAIMAPPAMOUNT) end) CLAIMAPPAMOUNT,(convert(varchar(10),CLAIMSUBTIME,103)+' '+RIGHT(convert(varchar, CLAIMSUBTIME ,100),7)) dateorder,(convert(varchar(10), CLAIMPROTIME,103)+' '+RIGHT(convert(varchar,CLAIMPROTIME,100),7)) ClaimProcesTime,pr_polno,h.CLAIM_HIST_TABLE_SZ, e.INT_MSG_LASTPOSTEDBY, e.INT_MSG_STATUS from OP_PATIENTINFODETAILS P WITH (NOLOCK) INNER JOIN OP_TPADETAILS T WITH (NOLOCK) ON T.REFNO=P.REFNO INNER JOIN OP_HOSPDETAILS H WITH (NOLOCK) ON T.REFNO=H.REFNO inner join OP_PPN_PATADDINFO e with (nolock) on T.REFNO= e.REFNO where T.REFNO is Not Null and h.DCCODE=@ventitycode";
            query_main = query_main + searchQuery + datequery + selectQuery;
            cmd = new SqlCommand(query_main, conn1);
            cmd.Parameters.AddWithValue("@ventitycode", entitycode);
            if (searchQuery.Length > 3)
            {
                if (tpaName.Trim().Length > 2)
                {
                    cmd.Parameters.AddWithValue("@vTPACODE", tpaName);
                }

                if (userName.Trim().Length > 2)
                {
                    string searchkey = userName.Trim().ToUpper();
                    cmd.Parameters.AddWithValue("@vuserName1", searchkey);
                    cmd.Parameters.AddWithValue("@vuserName2", searchkey);
                    cmd.Parameters.AddWithValue("@vuserName3", searchkey);
                }
            }

            adpt = new SqlDataAdapter(cmd);
            adpt.Fill(globalDataTable);

            searchQuery = "";
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (adpt != null) adpt.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return globalDataTable;
    }

    public string[] SelectClaimStatus(string refno)
    {
        OleDbDataReader claimStatusReader = null;
        OleDbCommand claimCmd = null;
        string[] ClaimStatus = new string[5];
        try
        {
            string query_main = "select claimstatus,tparesponse,isnull(cast(totalappamount as numeric),0) totalappamount,preauthstatus,tpacode from  OP_PATIENTINFODETAILS P INNER JOIN OP_TPADETAILS T ON T.REFNO=P.REFNO INNER JOIN OP_HOSPDETAILS H ON T.REFNO=H.REFNO AND HIST_TABLE_SIZE=(SELECT MAX(HIST_TABLE_SIZE) FROM OP_HOSPDETAILS HS WHERE HS.REFNO=H.REFNO ) where t.REFNO=?";
            claimCmd = new OleDbCommand(query_main, conn);
            claimCmd.Parameters.AddWithValue("@refno", refno);
            conn.Open();
            claimStatusReader = claimCmd.ExecuteReader();
            if (claimStatusReader.Read())
            {
                ClaimStatus[0] = claimStatusReader["claimstatus"].ToString();
                ClaimStatus[1] = claimStatusReader["totalappamount"].ToString();
                ClaimStatus[2] = claimStatusReader["tpacode"].ToString();
                ClaimStatus[3] = claimStatusReader["preauthstatus"].ToString();
                ClaimStatus[4] = claimStatusReader["tparesponse"].ToString();
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {

            if (claimStatusReader != null)
            {
                claimStatusReader.Close();
                claimStatusReader.Dispose();
            }

            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return ClaimStatus;
    }


    /*DC*/
    public int GetHid(string refno)
    {
        SqlDataReader claimStatusReader = null;
        SqlCommand claimCmd = null;
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        int hid = 0;
        try
        {
            string query_main = "select max(HID) from OP_EXTENDED_CLAIMS where REFNO = @refno";
            claimCmd = new SqlCommand(query_main, conn1);
            claimCmd.Parameters.AddWithValue("@refno", refno);
            adpt = new SqlDataAdapter(claimCmd);
            dt = new DataTable();
            adpt.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                hid = Convert.ToInt32(dt.Rows[0][0].ToString());
            }

            //conn.Open();
            //claimStatusReader = claimCmd.ExecuteReader();
            //if (claimStatusReader.Read())
            //{
            //    hid = Convert.ToInt32(claimStatusReader["HID"]);
            //    hid+=1;
            //}
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (claimStatusReader != null)
            {
                claimStatusReader.Close();
                claimStatusReader.Dispose();
            }
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return hid;
    }

    public DataTable GetClaimPatienrtInfo(string refno,int HID)
    {
        SqlCommand oCmd = null;
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        string SQL = "";
        try
        {
            dt = new DataTable();
            //if (HID > 0)
            //{
            //    SQL = "select P.*,T.*,H.*,AP.* ,M.*,H.DCNAME HOSPNAME,EC.PROVIDER_REMRKS PROVIDEREMARKS,EC.*,CONVERT(varchar(10), p.DATE_OF_REFERAL,103)DATE_OF_REFERAL1,CONVERT(varchar(10), p.DATE_OF_BIRTH,103)DATE_OF_BIRTH1,CONVERT(varchar(10), p.CARD_ISSUE_DATE,103)CARD_ISSUE_DATE1,CONVERT(varchar(10), p.DATE_REPORTING_NWH,103)DATE_REPORTING_NWH,CONVERT(VARCHAR(10),H.ADATE,103)ADATE1,ISNULL(CEILING(T.CLAIMAPPAMOUNT),0)CLAIMAPPAMOUNT1, cv.VID claimvalidatorid , cv.VREMARKS claimvalremrks ,(CONVERT(VARCHAR(10),cv.VTIME,103) +' '+ RIGHT(CONVERT(VARCHAR,cv.VTIME,100),7)) CLAIMvaltime from OP_PATIENTINFODETAILS P LEFT OUTER JOIN OP_TPADETAILS T ON P.REFNO=T.REFNO LEFT OUTER JOIN OP_HOSPDETAILS H ON T.REFNO=H.REFNO LEFT OUTER JOIN OP_PPN_PATADDINFO AP ON AP.REFNO=P.REFNO LEFT OUTER JOIN OP_PATIENTMEDIDETAIL M ON M.REFNO=P.REFNO  LEFT OUTER JOIN OP_CLAIMSHISTORYTABLE CH ON CH.REFNO=T.REFNO AND CH.HISTORYID=?  LEFT OUTER JOIN OP_EXTENDED_CLAIMS EC ON EC.REFNO=T.REFNO   AND HID=(SELECT MAX(HID) HID FROM  OP_EXTENDED_CLAIMS WHERE REFNO=EC.REFNO)  LEFT OUTER JOIN OP_CLAIMSBROWSER B ON B.REFNO=T.REFNO left outer join OP_CGHS_CLAIM_VALID cv on (cv.REFNO=t.REFNO and cv.HID=?) WHERE P.REFNO=? AND CH.HISTORYID=? ";
            //}
            //else
            //{
            //    SQL = " select P.*,T.*,H.*,AP.* ,M.*,H.DCNAME HOSPNAME,CONVERT(varchar(10), p.DATE_OF_REFERAL,103)DATE_OF_REFERAL1, CONVERT(varchar(10), p.DATE_OF_BIRTH,103)DATE_OF_BIRTH1,CONVERT(varchar(10), p.CARD_ISSUE_DATE,103)CARD_ISSUE_DATE1,CONVERT(varchar(10), p.DATE_REPORTING_NWH,103)DATE_REPORTING_NWH,CONVERT(VARCHAR(10),H.ADATE,103)ADATE1,ISNULL(CEILING(T.CLAIMAPPAMOUNT),0)CLAIMAPPAMOUNT1  from OP_PATIENTINFODETAILS P LEFT OUTER JOIN OP_TPADETAILS T ON P.REFNO=T.REFNO LEFT OUTER JOIN OP_HOSPDETAILS H ON T.REFNO=H.REFNO LEFT OUTER JOIN OP_PPN_PATADDINFO AP ON AP.REFNO=P.REFNO LEFT OUTER JOIN OP_PATIENTMEDIDETAIL M ON M.REFNO=P.REFNO WHERE P.REFNO=?";
            //}
//            SQL = @"select P.*,T.*,H.*,AP.* ,M.*,H.DCNAME HOSPNAME,EC.PROVIDER_REMRKS PROVIDEREMARKS,EC.*,CONVERT(varchar(10), p.DATE_OF_REFERAL,103)DATE_OF_REFERAL1,CONVERT(varchar(10), p.DATE_OF_BIRTH,103)DATE_OF_BIRTH1,CONVERT(varchar(10), p.CARD_ISSUE_DATE,103)CARD_ISSUE_DATE1,CONVERT(varchar(10), p.DATE_REPORTING_NWH,103)DATE_REPORTING_NWH,CONVERT(VARCHAR(10),H.ADATE,103)ADATE1,ISNULL(CEILING(T.CLAIMAPPAMOUNT),0)CLAIMAPPAMOUNT1, cv.VID claimvalidatorid , cv.VREMARKS claimvalremrks ,(CONVERT(VARCHAR(10),cv.VTIME,103) +' '+ RIGHT(CONVERT(VARCHAR,cv.VTIME,100),7)) CLAIMvaltime ,   // changed on 08/02/2013
//                    EC.CLAIMVAL_REMRKS , EC.APVR_AMT , EC.APVR_AMTWORDS , EC.APVR_STATUS , EC.APVR_REMARKS , EC.APVR_BY , EC.APVR_TIME,
//                    EC.CMO_AMT  , EC.CMO_AMTWORDS , EC.CMO_STATUS , EC.CMO_REMARKS , EC.CMO_BY , EC.CMO_TIME,EC.CLAIMHEAD_AMT , EC.CLAIMHEAD_AMTWORDS , EC.CLAIMHEAD_STATUS , EC.CLAIMHEAD_REMARKS , EC.CLAIMHEAD_BY , EC.CLAIMHEAD_TIME,ch.HOSPCLAIMREQ, ch.CLAIMSUBTIME, ch.CLAIMPROTIME, ch.CLAIMAPPAMOUNT, ch.CLAIMRESPSTATUS, ch.CLAIMSTATUS, ch.CLAIMNUM, ch.CLAIMAPPAMTINWORDS, ch.CLAIMAPPROVER, ch.CLAIM_REMARKS,ch.PATIENTSTATUS from 
//                    OP_PATIENTINFODETAILS P LEFT OUTER JOIN OP_TPADETAILS T ON P.REFNO=T.REFNO LEFT OUTER JOIN OP_HOSPDETAILS H ON T.REFNO=H.REFNO LEFT OUTER JOIN OP_PPN_PATADDINFO AP ON AP.REFNO=P.REFNO LEFT OUTER JOIN OP_PATIENTMEDIDETAIL M ON M.REFNO=P.REFNO  LEFT OUTER JOIN OP_EXTENDED_CLAIMS EC ON (EC.REFNO=T.REFNO   AND ec.HID=?)  left outer join OP_CLAIMSHISTORYTABLE ch on (ec.REFNO=ch.REFNO and ch.HISTORYID=?) left outer join OP_CGHS_CLAIM_VALID cv on (cv.REFNO=t.REFNO and cv.HID=?) WHERE P.REFNO=?";
            SQL = @"select P.*,T.*,H.*,AP.* ,M.*,H.DCNAME HOSPNAME,EC.PROVIDER_REMRKS PROVIDEREMARKS,EC.*,CONVERT(varchar(10), p.DATE_OF_REFERAL,103)DATE_OF_REFERAL1,CONVERT(varchar(10), p.DATE_OF_BIRTH,103)DATE_OF_BIRTH1,CONVERT(varchar(10), p.CARD_ISSUE_DATE,103)CARD_ISSUE_DATE1,CONVERT(varchar(10), p.DATE_REPORTING_NWH,103)DATE_REPORTING_NWH,
                    CONVERT(VARCHAR(10),H.ADATE,103)ADATE1,CONVERT(VARCHAR(10),ch.ADATE,103)claimadmdate, ISNULL(CEILING(T.CLAIMAPPAMOUNT),0)CLAIMAPPAMOUNT1, cv.VID claimvalidatorid , cv.VREMARKS claimvalremrks ,(CONVERT(VARCHAR(10),cv.VTIME,103) +' '+ RIGHT(CONVERT(VARCHAR,cv.VTIME,100),7)) CLAIMvaltime , EC.CLAIMVAL_REMRKS , EC.APVR_AMT , EC.APVR_AMTWORDS , EC.APVR_STATUS , EC.APVR_REMARKS , EC.APVR_BY , EC.APVR_TIME,
                    EC.CMO_AMT  , EC.CMO_AMTWORDS , EC.CMO_STATUS , EC.CMO_REMARKS , EC.CMO_BY , EC.CMO_TIME,EC.CLAIMHEAD_AMT , EC.CLAIMHEAD_AMTWORDS , EC.CLAIMHEAD_STATUS , EC.CLAIMHEAD_REMARKS , EC.CLAIMHEAD_BY , EC.CLAIMHEAD_TIME,ch.HOSPCLAIMREQ, ch.CLAIMSUBTIME, ch.CLAIMPROTIME, ch.CLAIMAPPAMOUNT, ch.CLAIMRESPSTATUS, ch.CLAIMSTATUS, ch.CLAIMNUM, ch.CLAIMAPPAMTINWORDS, ch.CLAIMAPPROVER, ch.CLAIM_REMARKS,ch.PATIENTSTATUS,(CONVERT(VARCHAR(10),ch.CLAIMPROTIME,103) +' '+ RIGHT(CONVERT(VARCHAR,ch.CLAIMPROTIME,100),7)) historyclaimprotime,e.* from 
                    OP_PATIENTINFODETAILS P LEFT OUTER JOIN OP_TPADETAILS T ON P.REFNO=T.REFNO LEFT OUTER JOIN OP_HOSPDETAILS H ON T.REFNO=H.REFNO LEFT OUTER JOIN OP_PPN_PATADDINFO AP ON AP.REFNO=P.REFNO LEFT OUTER JOIN OP_PATIENTMEDIDETAIL M ON M.REFNO=P.REFNO  LEFT OUTER JOIN OP_EXTENDED_CLAIMS EC ON (EC.REFNO=T.REFNO   AND ec.HID=@HISTORYID1)  left outer join OP_CLAIMSHISTORYTABLE ch on (ec.REFNO=ch.REFNO and ch.HISTORYID=@HISTORYID2) left outer join OP_CGHS_CLAIM_VALID cv on (cv.REFNO=t.REFNO and cv.HID=@HISTORYID3) left outer join Tbl_EnrolmentType e on e.EnrolmentTypeID=p.EnrolmentType WHERE P.REFNO=@v_refno";
            oCmd = new SqlCommand(SQL, conn1);
            //if (HID > 0)
            //{
                oCmd.Parameters.AddWithValue("@HISTORYID1", HID);
                oCmd.Parameters.AddWithValue("@HISTORYID2", HID);
                oCmd.Parameters.AddWithValue("@HISTORYID3", HID);
            //}
            oCmd.Parameters.AddWithValue("@v_refno", refno);
            //if (HID > 0)
            //{
            //    oCmd.Parameters.AddWithValue("@HISTORYID", HID);
            //}
            adpt = new SqlDataAdapter(oCmd);
            adpt.Fill(dt);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (oCmd != null) oCmd.Dispose();
            if (adpt != null) adpt.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }

    public DataTable getClaimInfo(string refno)
    {
        SqlCommand oCmd = null;
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        string SQL = "";
        MasterTypeDAL objMasterTypeDAL = new MasterTypeDAL();
        try
        {
            string mastertypecode = "DCPRE";
            string mastertypeentitycode = "HSPRINT";
            string IsDcPreauthEnable = objMasterTypeDAL.GetMasterTypeDataSet(mastertypecode, mastertypeentitycode);

            dt = new DataTable();
            if (IsDcPreauthEnable.Equals("NO"))
            {
                //Before 29-05-2018 karthi modified
                SQL = @"select P.*,T.*,H.*,AP.* ,M.*,MH.*,H.DCNAME HOSPNAME,EC.PROVIDER_REMRKS PROVIDEREMARKS,EC.*,CONVERT(varchar(10), p.DATE_OF_REFERAL,103)DATE_OF_REFERAL1,CONVERT(varchar(10), p.DATE_OF_BIRTH,103)DATE_OF_BIRTH1,CONVERT(varchar(10), p.CARD_ISSUE_DATE,103)CARD_ISSUE_DATE1,CONVERT(varchar(10), p.DATE_REPORTING_NWH,103)DATE_REPORTING_NWH,CONVERT(VARCHAR(10),H.ADATE,103)ADATE1,ISNULL(CEILING(T.CLAIMAPPAMOUNT),0)CLAIMAPPAMOUNT1, cv.VID claimvalidatorid , cv.VREMARKS claimvalremrks ,(CONVERT(VARCHAR(10),cv.VTIME,103) +' '+ RIGHT(CONVERT(VARCHAR,cv.VTIME,100),7)) CLAIMvaltime,CONVERT(VARCHAR(10),TCI.ADATE,103) ClaimAdmissiondate,e.*,convert(varchar(10),FirstPreAuthSubmit,103) + ' ' + RIGHT(convert(varchar,FirstPreAuthSubmit,100),7) FirstPreAuthSubmit1,TCI.* from OP_PATIENTINFODETAILS P LEFT OUTER JOIN OP_TPADETAILS T ON P.REFNO=T.REFNO LEFT OUTER JOIN OP_HOSPDETAILS H ON T.REFNO=H.REFNO LEFT OUTER JOIN OP_PPN_PATADDINFO AP ON AP.REFNO=P.REFNO LEFT OUTER JOIN OP_PATIENTMEDIDETAIL M ON M.REFNO=P.REFNO  
                       LEFT OUTER JOIN OP_EXTENDED_CLAIMS EC ON EC.REFNO=T.REFNO   AND HID=(SELECT MAX(HID) HID FROM  OP_EXTENDED_CLAIMS WHERE REFNO=EC.REFNO)  LEFT OUTER JOIN OP_CLAIMSBROWSER B ON B.REFNO=T.REFNO left outer join OP_CGHS_CLAIM_VALID cv on (cv.REFNO=t.REFNO and cv.HID= (select MAX(hid) from OP_CGHS_CLAIM_VALID where REFNO=@v_refno1)) left outer join OP_TPACLAIMSINFO TCI on p.REFNO=TCI.REFNO left outer join Tbl_EnrolmentType e on e.EnrolmentTypeID=p.EnrolmentType LEFT OUTER JOIN MASTERHOSPITAL MH on MH.HOSPCODE=t.HOSPODE 
                       WHERE P.REFNO=@v_refno2";
            }
            else
            {
                //                SQL = @"select P.*,T.*,H.*,AP.* ,M.*,H.DCNAME HOSPNAME,EC.PROVIDER_REMRKS PROVIDEREMARKS,EC.*,CONVERT(varchar(10), p.DATE_OF_REFERAL,103)DATE_OF_REFERAL1,CONVERT(varchar(10), p.DATE_OF_BIRTH,103)DATE_OF_BIRTH1,CONVERT(varchar(10), p.CARD_ISSUE_DATE,103)CARD_ISSUE_DATE1,CONVERT(varchar(10), p.DATE_REPORTING_NWH,103)DATE_REPORTING_NWH,CONVERT(VARCHAR(10),H.ADATE,103)ADATE1,ISNULL(CEILING(T.CLAIMAPPAMOUNT),0)CLAIMAPPAMOUNT1, cv.VID claimvalidatorid , cv.VREMARKS claimvalremrks ,(CONVERT(VARCHAR(10),cv.VTIME,103) +' '+ RIGHT(CONVERT(VARCHAR,cv.VTIME,100),7)) CLAIMvaltime from OP_PATIENTINFODETAILS P LEFT OUTER JOIN OP_TPADETAILS T ON P.REFNO=T.REFNO LEFT OUTER JOIN OP_HOSPDETAILS H ON T.REFNO=H.REFNO LEFT OUTER JOIN OP_PPN_PATADDINFO AP ON AP.REFNO=P.REFNO LEFT OUTER JOIN OP_PATIENTMEDIDETAIL M ON M.REFNO=P.REFNO  
                //                    LEFT OUTER JOIN OP_EXTENDED_CLAIMS EC ON EC.REFNO=T.REFNO   AND HID=(SELECT MAX(HID) HID FROM  OP_EXTENDED_CLAIMS WHERE REFNO=EC.REFNO)  LEFT OUTER JOIN OP_CLAIMSBROWSER B ON B.REFNO=T.REFNO left outer join OP_CGHS_CLAIM_VALID cv on (cv.REFNO=t.REFNO) 
                //                    WHERE P.REFNO=?";
                SQL = @"select P.*,T.*,H.*,AP.*,M.*,MH.*,H.DCNAME HOSPNAME,EC.PROVIDER_REMRKS PROVIDEREMARKS,EC.*,CONVERT(varchar(10), p.DATE_OF_REFERAL,103)DATE_OF_REFERAL1,CONVERT(varchar(10), p.DATE_OF_BIRTH,103)DATE_OF_BIRTH1,CONVERT(varchar(10), p.CARD_ISSUE_DATE,103)CARD_ISSUE_DATE1,CONVERT(varchar(10), p.DATE_REPORTING_NWH,103)DATE_REPORTING_NWH,CONVERT(VARCHAR(10),H.ADATE,103)ADATE1,ISNULL(CEILING(T.CLAIMAPPAMOUNT),0)CLAIMAPPAMOUNT1, cv.VID claimvalidatorid , cv.VREMARKS claimvalremrks ,(CONVERT(VARCHAR(10),cv.VTIME,103) +' '+ RIGHT(CONVERT(VARCHAR,cv.VTIME,100),7)) CLAIMvaltime ,CONVERT(VARCHAR(10),TCI.ADATE,103) CLAIMADATE,e.*,convert(varchar(10),FirstPreAuthSubmit,103) + ' ' + RIGHT(convert(varchar,FirstPreAuthSubmit,100),7) FirstPreAuthSubmit1,TCI.*  from OP_PATIENTINFODETAILS P LEFT OUTER JOIN OP_TPADETAILS T ON P.REFNO=T.REFNO LEFT OUTER JOIN OP_HOSPDETAILS H ON T.REFNO=H.REFNO LEFT OUTER JOIN OP_PPN_PATADDINFO AP ON AP.REFNO=P.REFNO LEFT OUTER JOIN OP_PATIENTMEDIDETAIL M ON M.REFNO=P.REFNO  
                       left outer join OP_TPACLAIMSINFO TCI on AP.REFNO=TCI.REFNO LEFT OUTER JOIN OP_EXTENDED_CLAIMS EC ON EC.REFNO=T.REFNO   AND HID=(SELECT MAX(HID) HID FROM  OP_EXTENDED_CLAIMS WHERE REFNO=EC.REFNO)  LEFT OUTER JOIN OP_CLAIMSBROWSER B ON B.REFNO=T.REFNO left outer join OP_CGHS_CLAIM_VALID cv on (cv.REFNO=t.REFNO and cv.HID= (select MAX(hid) from OP_CGHS_CLAIM_VALID where REFNO=@v_refno1)) left outer join Tbl_EnrolmentType e on e.EnrolmentTypeID=p.EnrolmentType  LEFT OUTER JOIN MASTERHOSPITAL MH on MH.HOSPCODE=t.HOSPODE  WHERE P.REFNO=@v_refno2";
               
            }
//            SQL = @"select P.*,T.*,H.*,AP.* ,M.*,H.DCNAME HOSPNAME,EC.PROVIDER_REMRKS PROVIDEREMARKS,EC.*,CONVERT(varchar(10), p.DATE_OF_REFERAL,103)DATE_OF_REFERAL1,CONVERT(varchar(10), p.DATE_OF_BIRTH,103)DATE_OF_BIRTH1,CONVERT(varchar(10), p.CARD_ISSUE_DATE,103)CARD_ISSUE_DATE1,CONVERT(varchar(10), p.DATE_REPORTING_NWH,103)DATE_REPORTING_NWH,CONVERT(VARCHAR(10),H.ADATE,103)ADATE1,ISNULL(CEILING(T.CLAIMAPPAMOUNT),0)CLAIMAPPAMOUNT1, cv.VID claimvalidatorid , cv.VREMARKS claimvalremrks ,(CONVERT(VARCHAR(10),cv.VTIME,103) +' '+ RIGHT(CONVERT(VARCHAR,cv.VTIME,100),7)) CLAIMvaltime 
//                    from 
//                    OP_PATIENTINFODETAILS P 
//                    LEFT OUTER JOIN OP_TPADETAILS T ON P.REFNO=T.REFNO 
//                    LEFT OUTER JOIN OP_HOSPDETAILS H ON T.REFNO=H.REFNO 
//                    LEFT OUTER JOIN OP_PPN_PATADDINFO AP ON AP.REFNO=P.REFNO 
//                    LEFT OUTER JOIN OP_PATIENTMEDIDETAIL M ON M.REFNO=P.REFNO  
//                    LEFT OUTER JOIN OP_EXTENDED_CLAIMS EC ON EC.REFNO=T.REFNO   AND HID=(SELECT MAX(HID) HID FROM  OP_EXTENDED_CLAIMS WHERE REFNO=EC.REFNO)  
//                    LEFT OUTER JOIN OP_CLAIMSBROWSER B ON B.REFNO=T.REFNO 
//                    left outer join OP_CGHS_CLAIM_VALID cv on (cv.REFNO=t.REFNO and cv.HID=(select MAX(HID)from OP_CGHS_CLAIM_VALID where REFNO=?)) WHERE P.REFNO=?";
            oCmd = new SqlCommand(SQL, conn1);
            oCmd.Parameters.AddWithValue("@v_refno1", refno);
            oCmd.Parameters.AddWithValue("@v_refno2", refno);
            adpt = new SqlDataAdapter(oCmd);
            adpt.Fill(dt);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (oCmd != null) oCmd.Dispose();
            if (adpt != null) adpt.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }

    public string SaveClaimSubmissionDetails(string refno, OP_ClaimsBrowserBO ClaimsBrowserBO, string Remarks, string status,string  adate,string  CliamBillAmount, string userid, string entitycode, string trnDate, PmJayTransactionBO PmJayTranBO, string jsonPmjay)
    {
        string Status = "SUBMITTED";
        SqlCommand cmd = null;
        SqlCommand histCmd = null;
        SqlTransaction txn = null;
        string referNo = string.Empty;
        try
        {
            conn1.Open();
            cmd = new SqlCommand("OP_CLAIMSUBMISSION", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@v_refid", refno);
            cmd.Parameters.AddWithValue("@vFILE3", ClaimsBrowserBO.FILE3);
            cmd.Parameters.AddWithValue("@vFILE4", ClaimsBrowserBO.FILE4);
            cmd.Parameters.AddWithValue("@vFILE5", ClaimsBrowserBO.FILE5);
            cmd.Parameters.AddWithValue("@vFILE6", ClaimsBrowserBO.FILE6);
            cmd.Parameters.AddWithValue("@REMARKS3", ClaimsBrowserBO.REMARKS3);
            cmd.Parameters.AddWithValue("@REMARKS4", ClaimsBrowserBO.REMARKS4);
            cmd.Parameters.AddWithValue("@REMARKS5", ClaimsBrowserBO.REMARKS5);
            cmd.Parameters.AddWithValue("@REMARKS6", ClaimsBrowserBO.REMARKS6);
            cmd.Parameters.AddWithValue("@v_ProviderRemrks",Remarks);
            cmd.Parameters.AddWithValue("@PROCEDURECODE", ClaimsBrowserBO.PROCEDURECODE);
            cmd.Parameters.AddWithValue("@PROCEDUREDESC", ClaimsBrowserBO.PROCEDUREDESC);
            //cmd.Parameters.AddWithValue("@TreatmentCost", treatmentcost);
            //cmd.Parameters.AddWithValue("@TreatmentCostwords", treatmentcostwords);
            cmd.Parameters.AddWithValue("@ADATE", Convert.ToDateTime(adate, culture));
            cmd.Parameters.AddWithValue("@BILLTOT", CliamBillAmount);

            cmd.Parameters.AddWithValue("@vUSERID", userid);
            cmd.Parameters.AddWithValue("@vENTITYCODE", entitycode);            
            cmd.Parameters.AddWithValue("@JSON", jsonPmjay);
            cmd.Parameters.AddWithValue("@vFirstSubmit", trnDate);
            cmd.Parameters.Add("@PMJAY_NO_OUTPUT", SqlDbType.VarChar, 50).Direction = ParameterDirection.Output;

            histCmd = new SqlCommand("OPCLAIMSHISTORY", conn1);
            histCmd.CommandType = CommandType.StoredProcedure;
            histCmd.Parameters.AddWithValue("@REFNO", refno);
            histCmd.Parameters.AddWithValue("@HOSPCLAIMREQ", Status);
            histCmd.Parameters.AddWithValue("@CLAIMSUBTIME", DateTime.Now); //datetime
            histCmd.Parameters.AddWithValue("@CLAIMPROTIME", DBNull.Value);
            histCmd.Parameters.AddWithValue("@CLAIMAPPAMOUNT", DBNull.Value);
            histCmd.Parameters.AddWithValue("@CLAIMRESPSTATUS", DBNull.Value);
            histCmd.Parameters.AddWithValue("@CLAIMSTATUS", Status);
            histCmd.Parameters.AddWithValue("@CLAIMNUM", DBNull.Value);
            histCmd.Parameters.AddWithValue("@CLAIMAPPAMTINWORDS", DBNull.Value);
            histCmd.Parameters.AddWithValue("@CLAIM_ROOMRENT", DBNull.Value);
            histCmd.Parameters.AddWithValue("@CLAIM_CAPDOCFEE", DBNull.Value);
            histCmd.Parameters.AddWithValue("@CLAIMAPPROVER", DBNull.Value);
            histCmd.Parameters.AddWithValue("@CLAIM_OTHERS", DBNull.Value);
            histCmd.Parameters.AddWithValue("@CLAIM_REMARKS", DBNull.Value);
            histCmd.Parameters.AddWithValue("@PATIENTSTATUS", status);
            histCmd.Parameters.AddWithValue("@ADATE", Convert.ToDateTime(adate, culture));
            histCmd.Parameters.AddWithValue("@vUSERID", userid);
            txn = conn1.BeginTransaction();
            
            cmd.Transaction = txn;
            histCmd.Transaction = txn;

            cmd.ExecuteNonQuery();
            histCmd.ExecuteNonQuery();

            txn.Commit();
        }
        catch (Exception Ex)
        {
            txn.Rollback();
            throw Ex;
        }
        finally
        {
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
            if (cmd != null) cmd.Dispose();
        }
        return referNo;
    }

    public int  GetOPClaimsMaxHID(string refno)
    {
        OleDbCommand oCmd = null;     
        int hid = 0;
        try
        {
            string getPatientInfo = "SELECT isnull(MAX(HISTORYID),0) HID FROM OP_CLAIMSHISTORYTABLE WHERE REFNO=?";
            oCmd = new OleDbCommand(getPatientInfo, conn);
            oCmd.Parameters.AddWithValue("@v_refno", refno);
            conn.Open();
            hid=(int) oCmd.ExecuteScalar();
            conn.Close();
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
            if (oCmd != null) oCmd.Dispose();           
        }
        return hid;
    }
    
    public DataTable GetOPClaimSubmissionUploadFiles(string REFNO)
    {
        DataTable EntityDT = new DataTable();
        SqlCommand cmd = null;
        SqlDataAdapter adpt = null;
        try
        {
            //string selectQuery = "SELECT * FROM OP_CLAIMSBROWSER WHERE REFNO=?";
            //string selectQuery = "select REFNO,FILE1,FILE2,FILE16,FILE17,FILE18,FILE19,FILE20,REMARKS1,REMARKS2,REMARKS16,REMARKS17,REMARKS17,REMARKS18,REMARKS19,REMARKS20 from OP_CLAIMSBROWSER  where REFNO =?"; 
            string selectQuery = "select REFNO,FILE1,FILE2,FILE3,FILE4,FILE5,FILE6,FILE7,FILE8,FILE9,FILE10,REMARKS1,REMARKS2,REMARKS3,REMARKS4,REMARKS5,REMARKS6,REMARKS7,REMARKS8,REMARKS9,REMARKS10 from OP_CLAIMSBROWSER  where REFNO =@v_refno";
            cmd = new SqlCommand(selectQuery, conn1);
            cmd.Parameters.AddWithValue("@v_refno", REFNO);
            adpt = new SqlDataAdapter(cmd);
            adpt.Fill(EntityDT);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }

        return EntityDT;
    }

    public DataTable GetAllClaimsBrowserFile(string REFNO)
    {
        DataTable EntityDT = new DataTable();
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        try
        {
            //string selectQuery = "select FILE1,FILE2,FILE16,FILE17,FILE18,FILE19,FILE20 from OP_CLAIMSBROWSER  where REFNO =?";
            string selectQuery = "select REFNO,FILE1,FILE2,FILE3,FILE4,FILE5,FILE6,FILE7,FILE8,FILE9,FILE10 from OP_CLAIMSBROWSER  where REFNO =?";
            cmd = new OleDbCommand(selectQuery, conn);
            cmd.Parameters.AddWithValue("@v_refno", REFNO);
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(EntityDT);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (cmd != null) cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }

        return EntityDT;
    }

    public DataTable GetOPClaimHistory(string REFNO)
    {
        DataTable EntityDT = new DataTable();
        SqlCommand cmd = null;
        SqlDataAdapter adpt = null;
        try
        {
            //string selectQuery = "SELECT h.*,h.HISTORYID HID FROM OP_CLAIMSHISTORYTABLE h WHERE REFNO=?";
            string selectQuery = "select refno,HISTORYID, HISTORYID HID, HOSPCLAIMREQ, CLAIMRESPSTATUS, CLAIMSTATUS, CLAIMAPPAMOUNT , (CONVERT(VARCHAR(10),CLAIMSUBTIME,103) +' '+ RIGHT(CONVERT(VARCHAR,CLAIMSUBTIME,100),7)) CLAIMSUBTIME,(CONVERT(VARCHAR(10),CLAIMPROTIME,103) +' '+ RIGHT(CONVERT(VARCHAR,CLAIMPROTIME,100),7)) CLAIMPROTIME, CLAIMAPPROVER from OP_CLAIMSHISTORYTABLE where REFNO=@v_refno";
            cmd = new SqlCommand(selectQuery, conn1);
            cmd.Parameters.AddWithValue("@v_refno", REFNO);
            //cmd.Parameters.AddWithValue("@hid", HID);
            adpt = new SqlDataAdapter(cmd);
            adpt.Fill(EntityDT);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }

        return EntityDT;
    }

    public DataTable GetReRequestData(string refno)
    {
        SqlCommand cmd = null;
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        try
        {
            //string query = "SELECT *,T.*,CONVERT(varchar(10), H.ADATE,103)ADATE1 from OP_PATIENTINFODETAILS V LEFT OUTER JOIN OP_EXTENDED_CLAIMS E ON V.REFNO=E.REFNO and E.HID=(select MAX(HID) from OP_EXTENDED_CLAIMS where REFNO=?) INNER JOIN OP_TPADETAILS T ON V.REFNO=T.REFNO INNER JOIN OP_HOSPDETAILS H ON V.REFNO=H.REFNO where V.REFNO=?";
            string query = "SELECT *,T.*,CONVERT(varchar(10), tc.ADATE,103)ADATE1,tc.PROCEDUREDESC,convert(varchar(10),FirstPreAuthSubmit,103) + ' ' + RIGHT(convert(varchar,FirstPreAuthSubmit,100),7) FirstPreAuthSubmit1 from OP_PATIENTINFODETAILS V LEFT OUTER JOIN OP_EXTENDED_CLAIMS E ON V.REFNO=E.REFNO and E.HID=(select MAX(HID) from OP_EXTENDED_CLAIMS where REFNO=@vrefno1) left outer join OP_TPACLAIMSINFO TC on v.REFNO=tc.REFNO INNER JOIN OP_TPADETAILS T ON V.REFNO=T.REFNO INNER JOIN OP_HOSPDETAILS H ON V.REFNO=H.REFNO INNER JOIN OP_PPN_PATADDINFO AP ON AP.REFNO=H.REFNO left outer join Tbl_EnrolmentType et on et.EnrolmentTypeID=v.EnrolmentType where V.REFNO=@vrefno2";               // changed on 15/02/2013
            //string query = "SELECT *,T.*,CONVERT(varchar(10), tc.ADATE,103)ADATE1,tc.PROCEDUREDESC,e.FINALDIAG from OP_PATIENTINFODETAILS V LEFT OUTER JOIN OP_EXTENDED_CLAIMS E ON V.REFNO=E.REFNO and E.HID=(select MAX(HID) from OP_EXTENDED_CLAIMS where REFNO=?) left outer join OP_TPACLAIMSINFO TC on v.REFNO=tc.REFNO INNER JOIN OP_TPADETAILS T ON V.REFNO=T.REFNO INNER JOIN OP_HOSPDETAILS H ON V.REFNO=H.REFNO where V.REFNO=?";
            cmd = new SqlCommand(query, conn1);
            cmd.Parameters.AddWithValue("@vrefno1", refno);
            cmd.Parameters.AddWithValue("@vrefno2", refno);
            dt = new DataTable();
            adpt = new SqlDataAdapter(cmd);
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
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }

    public DataTable GetClaimUplodedFile(string refno)
    {
        SqlCommand cmd = null;
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            string strQry = "select * from OP_CLAIMSBROWSER where refno= @vrefno ";
            cmd = new SqlCommand(strQry, conn1);
            cmd.Parameters.AddWithValue("@vrefno", refno);
            adpt = new SqlDataAdapter(cmd);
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
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }

    /*-------Validator-------------------*/

     public DataTable GetOPClaimTPACGHSCLAIMVALID(string refno, int hid)
    {
        SqlCommand cmd = null;
        SqlDataAdapter oda = null;
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            string sql = "select * from OP_CGHS_CLAIM_VALID where REFNO=@vrefno and HID=@vHID";
            cmd = new SqlCommand(sql, conn1);
            oda = new SqlDataAdapter(cmd);
            cmd.Parameters.AddWithValue("@vrefno", refno);
            cmd.Parameters.AddWithValue("@vHID", hid);
            oda.Fill(dt);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (oda != null) oda.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }

    public void OPClaimUpdateInsertCGHSCLAIMVALID(string isexist, string userid, string valRemarks, string refno, int hid)
    {
        SqlCommand Cmd = null;
        SqlTransaction txn = null;
        try
        {
            Cmd = new SqlCommand("OPCLAIMVALIDATORSUBMISSION", conn1);
            Cmd.CommandType = CommandType.StoredProcedure;
            Cmd.Parameters.AddWithValue("@REFNO", refno);
            Cmd.Parameters.AddWithValue("@HID", hid);
            Cmd.Parameters.AddWithValue("@VID", userid);
            Cmd.Parameters.AddWithValue("@VREMARKS", valRemarks);
            Cmd.Parameters.AddWithValue("@CLAIMSTATUS", "PRE-VALIDATED");
            Cmd.Parameters.AddWithValue("@ISEXISTS", isexist);
            conn1.Open();
            txn = conn1.BeginTransaction();
            Cmd.Transaction = txn;
            Cmd.ExecuteNonQuery();
            txn.Commit();
            conn1.Close();
        }
        catch (Exception Ex)
        {
            txn.Rollback();
            throw Ex;
        }
        finally
        {
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
            if (Cmd != null) Cmd.Dispose();

        }
    }


    public DataTable GetTPADetails(string refno)
    {

        SqlCommand cmd = null;
        DataTable dt = null;
        SqlDataAdapter oda = null;
        try
        {
            dt = new DataTable();
            string strQry = "select CLAIMRESPSTATUS,CLAIMSTATUS from OP_TPADETAILS where refno=@vref";
            cmd = new SqlCommand(strQry, conn1);
            cmd.Parameters.AddWithValue("@vref", refno);
            oda = new SqlDataAdapter(cmd);
            oda.Fill(dt);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {

            if (cmd != null) cmd.Dispose();
            if (oda != null)
            {
                oda.Dispose();
            }
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }

    public string OPClaimTPAInsert(OPTPADetailsBO objTPADetailsBO,string valRemarks, string refno, string pisEnable_flag, string policyno, string entitycode, string Verify_FirstPreAuthSubmit_APVR, string trnDate, PmJayTransactionBO PmJayTranBO, string jsonPmjay)
    {
        string referNo = string.Empty;
        SqlCommand cmd = null;
        //OleDbCommand histCmd = null;
        SqlTransaction txn = null;
        try
        {
            cmd = conn1.CreateCommand();
            cmd.CommandText = "OPCLAIMAPPROVEDETAILS";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@REFNO", refno);
            if (objTPADetailsBO.CLAIMAPPAMOUNT == dblVal.ToString())
            {
                cmd.Parameters.AddWithValue("@vCLAIMAPPAMOUNT", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vCLAIMAPPAMOUNT", Convert.ToDouble(objTPADetailsBO.CLAIMAPPAMOUNT));
            }
            if (objTPADetailsBO.CLAIMRESPSTATUS == null)
            {
                cmd.Parameters.AddWithValue("@vCLAIMRESPSTATUS", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vCLAIMRESPSTATUS", objTPADetailsBO.CLAIMRESPSTATUS);
            }
            cmd.Parameters.AddWithValue("@vCLAIMSTATUS", objTPADetailsBO.CLAIMSTATUS);
            cmd.Parameters.AddWithValue("@vCLAIMNUM", objTPADetailsBO.CLAIMNUM);
            cmd.Parameters.AddWithValue("@vCLAIMAPPAMTINWORDS", objTPADetailsBO.CLAIMAPPAMTINWORDS);
            cmd.Parameters.AddWithValue("@vCLAIMAPPROVER", objTPADetailsBO.CLAIMAPPROVER);
            cmd.Parameters.AddWithValue("@vCLAIM_REMARKS", objTPADetailsBO.CLAIM_REMARKS);


         
            
           //com.Parameters.AddWithValue("@vPACKAGE_APL", objExtendedClaimsBO.PACKAGE_APL);
            cmd.Parameters.AddWithValue("@vCLAIM_VREMARKS", valRemarks);

            cmd.Parameters.AddWithValue("@vpisEnable_flag", pisEnable_flag);
            cmd.Parameters.AddWithValue("@vPOLICYNO", policyno);
            cmd.Parameters.AddWithValue("@vENTITYCODE", entitycode);
            cmd.Parameters.AddWithValue("@vVerify_FirstPreAuthSubmit_APVR", Verify_FirstPreAuthSubmit_APVR);

            cmd.Parameters.AddWithValue("@vFirstSubmit", trnDate);
            cmd.Parameters.AddWithValue("@JSON", jsonPmjay);            
            cmd.Parameters.Add("@PMJAY_NO_OUTPUT", SqlDbType.VarChar, 50).Direction = ParameterDirection.Output;

            //histCmd = new OleDbCommand("OPCLAIMHISTORYTPADETAILS", conn);
            //histCmd.CommandType = CommandType.StoredProcedure;
            //histCmd.Parameters.AddWithValue("@REFNO", refno);

            conn1.Open();
            //txn = conn1.BeginTransaction();

            //cmd.Transaction = txn;
           //histCmd.Transaction = txn;

           cmd.ExecuteNonQuery();
            //histCmd.ExecuteNonQuery();

            //txn.Commit();

            referNo = cmd.Parameters["@PMJAY_NO_OUTPUT"].Value.ToString();
        }
        catch (Exception ex)
        {
            //txn.Rollback();
            throw ex;
        }
        finally
        {
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
            //if (histCmd != null) histCmd.Dispose();
            if (cmd != null) cmd.Dispose();
            if (txn != null) txn.Dispose();
        }

        return referNo;
    }

    /*-------Rerequest-------------------*/
    public string InsertClaimsRerequest(OPPatientInfoDetailsBO objPatientInfoDetailsBO, OP_ClaimsBrowserBO objClaimsBrowserBO, OP_TpaClaimInfoBO objTpaClaimInfoBO, OP_ExtendedClaimsBO objExtendedClaimsBO, OPHospitalDetailsBO objHospitalDetailsBO, string memberId, string status, PmJayTransactionBO PmJayTranBO, string jsonPmjay)
    {
        string referrNo = string.Empty;
        SqlCommand claimCommand = null;
        SqlTransaction txn = null;
        try
        {
            conn1.Open();

            claimCommand = new SqlCommand("OP_CLAIMREREQUEST", conn1);
            claimCommand.CommandType = CommandType.StoredProcedure;

            claimCommand.Parameters.AddWithValue("@vREFNO", objPatientInfoDetailsBO.REFNO);
            claimCommand.Parameters.AddWithValue("@vMEMBERNAME", objPatientInfoDetailsBO.PR_NAME);
            claimCommand.Parameters.AddWithValue("@vADMISSIONDATE", Convert.ToDateTime(objHospitalDetailsBO.ADATE, culture));
            claimCommand.Parameters.AddWithValue("@vFINALDIAG", objExtendedClaimsBO.FINALDIAG);
            claimCommand.Parameters.AddWithValue("@vPOLICYNO", objPatientInfoDetailsBO.PR_POLNO);

            claimCommand.Parameters.AddWithValue("@PROCEDUREDESC", objTpaClaimInfoBO.PROCEDUREDESC);
            //---------------------------------
            //claimCommand.Parameters.AddWithValue("@FILE16", objClaimsBrowserBO.FILE16);
            claimCommand.Parameters.AddWithValue("@vFILE17", objClaimsBrowserBO.FILE7);
            claimCommand.Parameters.AddWithValue("@vFILE18", objClaimsBrowserBO.FILE8);
            claimCommand.Parameters.AddWithValue("@vFILE19", objClaimsBrowserBO.FILE9);
            claimCommand.Parameters.AddWithValue("@vFILE20", objClaimsBrowserBO.FILE10);

            //claimCommand.Parameters.AddWithValue("@REMARKS16", objClaimsBrowserBO.REMARKS16);
            claimCommand.Parameters.AddWithValue("@vREMARKS17", objClaimsBrowserBO.REMARKS7);
            claimCommand.Parameters.AddWithValue("@vREMARKS18", objClaimsBrowserBO.REMARKS8);
            claimCommand.Parameters.AddWithValue("@vREMARKS19", objClaimsBrowserBO.REMARKS9);
            claimCommand.Parameters.AddWithValue("@vREMARKS20", objClaimsBrowserBO.REMARKS10);
            //---------------------------------
            claimCommand.Parameters.AddWithValue("@vSTATUS", status);

            claimCommand.Parameters.AddWithValue("@BILLTOT", objExtendedClaimsBO.BILLTOT);
            claimCommand.Parameters.AddWithValue("@vUSERID", objTpaClaimInfoBO.CLAIMSUBMITBY);

            claimCommand.Parameters.AddWithValue("@vENTITYCODE", objPatientInfoDetailsBO.TPACODE);
            claimCommand.Parameters.AddWithValue("@JSON", jsonPmjay);
            claimCommand.Parameters.AddWithValue("@vFirstSubmit", objPatientInfoDetailsBO.trnEventDate);
            claimCommand.Parameters.Add("@PMJAY_NO_OUTPUT", SqlDbType.VarChar, 50).Direction = ParameterDirection.Output;

            txn = conn1.BeginTransaction();
            claimCommand.Transaction = txn;
            claimCommand.ExecuteNonQuery();
            txn.Commit();
        }
        catch (Exception Ex)
        {
            txn.Rollback();
            throw Ex;
        }
        finally
        {
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
            if (claimCommand != null) claimCommand.Dispose();
            if (txn != null) txn.Dispose();
        }
        return referrNo;
    }


    /*-------CMO/Head-------------------*/
    public string ClaimsCMOHeaderResponse(OP_ExtendedClaimsBO objExtendedClaimsBO,OPTPADetailsBO ObjOPTPADetailsBO, OP_TpaClaimInfoBO objTpaClaimInfoBO, string userrole, string pisEnable_flag, string POLICYNO, string ENTITYCODE, string trnDate, PmJayTransactionBO PmJayTranBO, string jsonPmjay)
    {
        string referNo = string.Empty;
        SqlCommand cmd = null;
        SqlTransaction txn = null;
        try
        {
            cmd = new SqlCommand("OPCLAIMSCMOHEADRESPONSE", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@vrefno", objExtendedClaimsBO.REFNO);
            cmd.Parameters.AddWithValue("@vUserrole", userrole);
            cmd.Parameters.AddWithValue("@vCLAIMAPPAMOUNT", objExtendedClaimsBO.CMO_AMT);
            cmd.Parameters.AddWithValue("@vCLAIMAPPAMTINWORDS", objExtendedClaimsBO.CMO_AMTWORDS);
            cmd.Parameters.AddWithValue("@vCLAIMRESPSTATUS", ObjOPTPADetailsBO.CLAIMRESPSTATUS);
            cmd.Parameters.AddWithValue("@vCLAIMSTATUS", ObjOPTPADetailsBO.CLAIMSTATUS);
            cmd.Parameters.AddWithValue("@vCLAIMAPPROVER", ObjOPTPADetailsBO.CLAIMAPPROVER);
            cmd.Parameters.AddWithValue("@vCLAIM_REMARKS", ObjOPTPADetailsBO.CLAIM_REMARKS);

            cmd.Parameters.AddWithValue("@vpisEnable_flag", pisEnable_flag);
            cmd.Parameters.AddWithValue("@vPOLICYNO", POLICYNO);
            cmd.Parameters.AddWithValue("@vENTITYCODE", ENTITYCODE);

            cmd.Parameters.AddWithValue("@vVerify_FirstPreAuthSubmit_CMO", objTpaClaimInfoBO.Verify_FirstPreAuthSubmit_CMO);
            cmd.Parameters.AddWithValue("@vVerify_FirstPreAuthSubmit_CH", objTpaClaimInfoBO.Verify_FirstPreAuthSubmit_CH);

            cmd.Parameters.AddWithValue("@JSON", jsonPmjay);
            cmd.Parameters.AddWithValue("@vFirstSubmit", trnDate);
            cmd.Parameters.Add("@PMJAY_NO_OUTPUT", SqlDbType.VarChar, 50).Direction = ParameterDirection.Output;

            conn1.Open();
            //txn = conn1.BeginTransaction();
            //cmd.Transaction = txn;
            cmd.ExecuteNonQuery();
            //txn.Commit();

            referNo = cmd.Parameters["@PMJAY_NO_OUTPUT"].Value.ToString();
        }
        catch (Exception Ex)
        {
            //txn.Rollback();
            throw Ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (txn != null) txn.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return referNo;
    }

    #region Advance Search

    /*-------Advance Preauth Search DC -------------------*/
    public DataTable FillAdvancePreAuthSearch(string Dccode, string status, string username, string refno, string calender1, string calender2, string package, string entitytype, string entitycode)
    {
        DataTable dt = null;
        OleDbDataAdapter adpt = null;
        OleDbCommand cmd = null;
        string query_main = "";
        string dateQuery = "";
        string condition = "";
        string subquery = "";      
        string packagequery = "";     
        CultureInfo cul;
        DateTime todate;
        DateTime fromdate;       
        try
        {
            dt = new DataTable();
            cul = new CultureInfo("RU-ru");
            fromdate = new DateTime();
            todate = new DateTime();            
            query_main = "";        
            if (Dccode.Length > 3 )
            {
                if(entitytype.Equals("D"))
                {
                    condition += "AND p.TPACODE=?";
                }
                else if (entitytype.Equals("T"))
                {    
                    condition += "AND H.DCCODE=?";
                }
            }
            if (status.Length > 3 & status != "All status")
            {
                condition += " AND d.PREAUTHSTATUS =?";
            }
            if (username.Length >= 3)
            {
                condition += " and (UPPER(p.pr_name) LIKE '%'+ ? +'%')";
            }
            if (refno.Length >= 3)
            {
                condition += " and (UPPER(d.refno)LIKE '%' + ? + '%')";
            }
            if (calender1.Length > 3 && calender2.Length > 3)
            {
                //dateQuery = @" and h.claimsubtime between convert(datetime,?,103) and convert(datetime,?,103)+1 ORDER BY dateorder DESC";
                dateQuery = @" and p.DATETIME1 between convert(datetime,?,103) and convert(datetime,?,103)+1 ORDER BY dateorder DESC";
            }
            else
            {
                dateQuery = " ORDER BY dateorder DESC";
            }
            if (package.Length > 3)
            {                
                packagequery = " and h.PACKAGE_PRO =?";
            }
            //query_main = "SELECT d.refno,P.pr_name,H.DCNAME ,(CONVERT(VARCHAR(10),d.AUTHORIZEDTIME,103) +' '+ RIGHT(CONVERT(VARCHAR,d.AUTHORIZEDTIME,100),7)) DATETIME,d.PREAUTHSTATUS , d.TOTALAPPAMOUNT,H.claimsubtime dateorder,H.PACKAGE_PRO,p.PR_TPA tpaname,H.CLAIM_HIST_TABLE_SZ HID  FROM OP_TPADETAILS d INNER JOIN OP_HOSPDETAILS H ON D.REFNO=H.REFNO INNER JOIN OP_PATIENTINFODETAILS P ON P.REFNO=D.REFNO where d.refno is not null " + condition + " " + packagequery + " " + dateQuery + " ";                    
            query_main = "SELECT d.refno,P.pr_name,H.DCNAME ,p.PR_TPA tpaname,CONVERT(VARCHAR,p.datetime1,113)DATETIME,(CONVERT(VARCHAR(10),d.AUTHORIZEDTIME,103) +' '+ RIGHT(CONVERT(VARCHAR,d.AUTHORIZEDTIME,100),7)) AUTHORIZEDTIME,d.PREAUTHSTATUS , d.TOTALAPPAMOUNT, d.AUTHORIZEDTIME dateorder,H.PACKAGE_PRO,p.PR_TPA tpaname,H.CLAIM_HIST_TABLE_SZ HID  FROM OP_TPADETAILS d INNER JOIN OP_HOSPDETAILS H ON D.REFNO=H.REFNO INNER JOIN OP_PATIENTINFODETAILS P ON P.REFNO=D.REFNO where d.refno is not null AND h.DCCODE=? " + condition + " " + packagequery + " " + dateQuery + " ";      
            cmd = new OleDbCommand(query_main, conn);
            cmd.Parameters.AddWithValue("VDCCODE", entitycode);
            if (Dccode.Length > 3)
            {              
                cmd.Parameters.AddWithValue("VDccode", Dccode);
            }
            if (status.Length > 3 & status != "All status")
            {
                cmd.Parameters.AddWithValue("vstatus", status);
            }
            if (username.Length >= 3)
            {
                cmd.Parameters.AddWithValue("vuserName", username);
            }
            if (refno.Length >= 3)
            {
                cmd.Parameters.AddWithValue("vrefno", refno);
            }
            if (package.Length > 3)
            {
                cmd.Parameters.AddWithValue("vpackage", package);
            }
            if (calender1.Length > 3 && calender2.Length > 3)
            {
                if (DateTime.TryParse(calender1, cul, DateTimeStyles.None, out todate) && DateTime.TryParse(calender2, cul, DateTimeStyles.None, out fromdate))
                {
                    cmd.Parameters.AddWithValue("@fromparam", todate);
                    cmd.Parameters.AddWithValue("@tillparam", fromdate);
                }
            }
           
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(dt);
        }
        catch (System.Exception ex)
        {
            throw ex;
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

    /*-------Advance Preauth Search TPA -------------------*/
    public DataTable FillOPTPAAdvancePreAuthSearch(string Dccode, string status, string username, string refno, string calender1, string calender2, string package, string entitytype, string entitycode)
    {
        DataTable dt = null;
        OleDbDataAdapter adpt = null;
        OleDbCommand cmd = null;
        string query_main = "";
        string dateQuery = "";
        string condition = "";
        string subquery = "";
        string packagequery = "";
        CultureInfo cul;
        DateTime todate;
        DateTime fromdate;
        try
        {
            dt = new DataTable();
            cul = new CultureInfo("RU-ru");
            fromdate = new DateTime();
            todate = new DateTime();
            query_main = "";
            if (Dccode.Length > 3)
            {
                if (entitytype.Equals("D"))
                {
                    condition += "AND p.TPACODE=?";
                }
                else if (entitytype.Equals("T"))
                {
                    condition += "AND H.DCCODE=?";
                }
            }
            if (status.Length > 3 & status != "All status")
            {
                condition += " AND d.PREAUTHSTATUS =?";
            }
            if (username.Length >= 3)
            {
                condition += " and (UPPER(p.pr_name) LIKE '%'+ ? +'%')";
            }
            if (refno.Length >= 3)
            {
                condition += " and (UPPER(d.refno)LIKE '%' + ? + '%')";
            }
            if (calender1.Length > 3 && calender2.Length > 3)
            {
                dateQuery = @" and p.DATETIME1 between convert(datetime,?,103) and convert(datetime,?,103)+1 ORDER BY dateorder DESC";
            }
            else
            {
                dateQuery = " ORDER BY dateorder DESC";
            }
            if (package.Length > 3)
            {
                packagequery = " and h.PACKAGE_PRO =?";
            }
            query_main = "SELECT d.refno,P.pr_name,H.DCNAME ,p.PR_TPA tpaname, (CONVERT(VARCHAR(10),p.DATETIME1,103) +' '+ RIGHT(CONVERT(VARCHAR,p.DATETIME1,100),7)) DATETIME, (CONVERT(VARCHAR(10),p.DATETIME1,103) +' '+ RIGHT(CONVERT(VARCHAR,p.DATETIME1,100),7)) AUTHORIZEDTIME, d.PREAUTHSTATUS , d.TOTALAPPAMOUNT, p.DATETIME1 dateorder,H.PACKAGE_PRO,p.PR_TPA tpaname,H.CLAIM_HIST_TABLE_SZ HID  FROM OP_TPADETAILS d INNER JOIN OP_HOSPDETAILS H ON D.REFNO=H.REFNO INNER JOIN OP_PATIENTINFODETAILS P ON P.REFNO=D.REFNO where d.refno is not null and p.TPACODE=? " + condition + " " + packagequery + " " + dateQuery + " ";
            cmd = new OleDbCommand(query_main, conn);
            cmd.Parameters.AddWithValue("VTPACODE", entitycode);
            if (Dccode.Length > 3)
            {
                cmd.Parameters.AddWithValue("VDccode", Dccode);
            }
            if (status.Length > 3 & status != "All status")
            {
                cmd.Parameters.AddWithValue("vstatus", status);
            }
            if (username.Length >= 3)
            {
                cmd.Parameters.AddWithValue("vuserName", username);
            }
            if (refno.Length >= 3)
            {
                cmd.Parameters.AddWithValue("vrefno", refno);
            }
            if (package.Length > 3)
            {
                cmd.Parameters.AddWithValue("vpackage", package);
            }
            if (calender1.Length > 3 && calender2.Length > 3)
            {
                if (DateTime.TryParse(calender1, cul, DateTimeStyles.None, out todate) && DateTime.TryParse(calender2, cul, DateTimeStyles.None, out fromdate))
                {
                    cmd.Parameters.AddWithValue("@fromparam", todate);
                    cmd.Parameters.AddWithValue("@tillparam", fromdate);
                }
            }

            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(dt);
        }
        catch (System.Exception ex)
        {
            throw ex;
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

    /*-------Advance Claims Search DC -------------------*/
    public DataTable FillAdvanceClaimSearch(string Dccode, string status, string username, string refno, string calender1, string calender2, string package, string entitytype, string entitycode)
    {
        DataTable dt = null;
        OleDbDataAdapter adpt = null;
        OleDbCommand cmd = null;
        string query_main = "";
        string dateQuery = "";
        string condition = "";
        string subquery = "";
        string packagequery = "";
        CultureInfo cul;
        DateTime todate;
        DateTime fromdate;
        try
        {
            dt = new DataTable();
            cul = new CultureInfo("RU-ru");
            fromdate = new DateTime();
            todate = new DateTime();
            query_main = "";        
            if (Dccode.Length > 3 )
            {
                if (entitytype.Equals("D") || entitytype.Equals("H"))
                {
                    condition += "AND p.TPACODE=?";
                }
                else if (entitytype.Equals("T"))
                {
                    condition += "AND H.DCCODE=?";
                }
            }
            if (status.Length > 3 & status != "All status")
            {
                condition += " AND d.CLAIMSTATUS =?";
            }
            if (username.Length >= 3)
            {
                condition += " and (UPPER(P.pr_name) LIKE '%'+ ? +'%')";
            }
            if (refno.Length >= 3)
            {
                condition += " and (UPPER(d.refno)LIKE '%' + ? + '%')";
            }
            if (calender1.Length > 3 && calender2.Length > 3)
            {
                dateQuery = @" and H.claimsubtime between convert(datetime,?,103) and convert(datetime,?,103) ORDER BY dateorder DESC";
            }
            else
            {
                dateQuery = " ORDER BY dateorder DESC";
            }
            if (package.Length > 3)
            {
               
                packagequery = " and h.PACKAGE_PRO =?";
            }
            //query_main = "SELECT d.refno,P.pr_name,H.DCNAME ,(CONVERT(VARCHAR(10),H.CLAIMSUBTIME,103) +' '+ RIGHT(CONVERT(VARCHAR,H.CLAIMSUBTIME,100),7)) DATETIME,d.CLAIMSTATUS PREAUTHSTATUS, d.TOTALAPPAMOUNT,H.claimsubtime dateorder,p.PR_TPA tpaname,H.CLAIM_HIST_TABLE_SZ HID  FROM OP_TPADETAILS d INNER JOIN OP_HOSPDETAILS H ON D.REFNO=H.REFNO INNER JOIN OP_PATIENTINFODETAILS P ON P.REFNO=D.REFNO where d.refno is not null " + condition + " " + packagequery + " " + dateQuery + " ";            
            query_main = "SELECT d.refno,P.pr_name,p.PR_TPA tpaname,H.DCNAME , (CONVERT(VARCHAR(10),d.CLAIMPROTIME,103) +' '+ RIGHT(CONVERT(VARCHAR,d.CLAIMPROTIME,100),7)) AUTHORIZEDTIME,d.CLAIMSTATUS PREAUTHSTATUS, d.TOTALAPPAMOUNT,d.claimprotime dateorder,H.CLAIM_HIST_TABLE_SZ HID FROM OP_TPADETAILS d INNER JOIN OP_HOSPDETAILS H ON D.REFNO=H.REFNO INNER JOIN OP_PATIENTINFODETAILS P ON P.REFNO=D.REFNO where d.refno is not null and d.CLAIMSTATUS<>'UNSUBMITTED' AND h.DCCODE=? " + condition + " " + packagequery + " " + dateQuery + " ";            
          
            cmd = new OleDbCommand(query_main, conn);
            cmd.Parameters.AddWithValue("VDCCODE", entitycode);
            if (Dccode.Length > 3)
            {
                cmd.Parameters.AddWithValue("vDccode", Dccode);
            }
            if (status.Length > 3)
            {
                cmd.Parameters.AddWithValue("vstatus", status);
            }
            if (username.Length >= 3)
            {
                cmd.Parameters.AddWithValue("vuserName", username);
            }
            if (refno.Length >= 3)
            {
                cmd.Parameters.AddWithValue("vrefno", refno);
            }
            if (package.Length > 3)
            {
                cmd.Parameters.AddWithValue("vpackage", package);
            }
            if (calender1.Length > 3 && calender2.Length > 3)
            {
                if (DateTime.TryParse(calender1, cul, DateTimeStyles.None, out todate) && DateTime.TryParse(calender2, cul, DateTimeStyles.None, out fromdate))
                {
                    cmd.Parameters.AddWithValue("@fromparam", todate);
                    cmd.Parameters.AddWithValue("@tillparam", fromdate);
                }
            }
           
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(dt);
        }
        catch (System.Exception ex)
        {
            throw ex;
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

    /*-------Advance Claims Search TPA -------------------*/
    public DataTable FillOPTPAAdvanceClaimSearch(string Dccode, string status, string username, string refno, string calender1, string calender2, string package, string entitytype, string entitycode)
    {
        DataTable dt = null;
        OleDbDataAdapter adpt = null;
        OleDbCommand cmd = null;
        string query_main = "";
        string dateQuery = "";
        string condition = "";
        string subquery = "";
        string packagequery = "";
        CultureInfo cul;
        DateTime todate;
        DateTime fromdate;
        try
        {
            dt = new DataTable();
            cul = new CultureInfo("RU-ru");
            fromdate = new DateTime();
            todate = new DateTime();
            query_main = "";
            if (Dccode.Length > 3)
            {
                if (entitytype.Equals("D"))
                {
                    condition += "AND p.TPACODE=?";
                }
                else if (entitytype.Equals("T"))
                {
                    condition += "AND H.DCCODE=?";
                }
            }
            if (status.Length > 3 & status != "All status")
            {
                condition += " AND d.CLAIMSTATUS =?";
            }
            if (username.Length >= 3)
            {
                condition += " and (UPPER(P.pr_name) LIKE '%'+ ? +'%')";
            }
            if (refno.Length >= 3)
            {
                condition += " and (UPPER(d.refno)LIKE '%' + ? + '%')";
            }
            if (calender1.Length > 3 && calender2.Length > 3)
            {
                dateQuery = @" and H.claimsubtime between convert(datetime,?,103) and convert(datetime,?,103) ORDER BY dateorder DESC";
            }
            else
            {
                dateQuery = " ORDER BY dateorder DESC";
            }
            if (package.Length > 3)
            {

                packagequery = " and h.PACKAGE_PRO =?";
            }
            query_main = "SELECT d.refno,P.pr_name,p.PR_TPA tpaname,H.DCNAME , (CONVERT(VARCHAR(10),H.CLAIMSUBTIME,103) +' '+ RIGHT(CONVERT(VARCHAR,H.CLAIMSUBTIME,100),7)) AUTHORIZEDTIME, d.CLAIMSTATUS PREAUTHSTATUS, d.CLAIMAPPAMOUNT TOTALAPPAMOUNT,H.claimsubtime dateorder,H.CLAIM_HIST_TABLE_SZ HID FROM OP_TPADETAILS d INNER JOIN OP_HOSPDETAILS H ON D.REFNO=H.REFNO INNER JOIN OP_PATIENTINFODETAILS P ON P.REFNO=D.REFNO where d.refno is not null and d.CLAIMSTATUS<>'UNSUBMITTED' AND p.TPACODE=? " + condition + " " + packagequery + " " + dateQuery + " ";
            cmd = new OleDbCommand(query_main, conn);
            cmd.Parameters.AddWithValue("vTPACODE",entitycode);
            if (Dccode.Length > 3)
            {
                cmd.Parameters.AddWithValue("vDccode", Dccode);
            }
            if (status.Length > 3)
            {
                cmd.Parameters.AddWithValue("vstatus", status);
            }
            if (username.Length >= 3)
            {
                cmd.Parameters.AddWithValue("vuserName", username);
            }
            if (refno.Length >= 3)
            {
                cmd.Parameters.AddWithValue("vrefno", refno);
            }
            if (package.Length > 3)
            {
                cmd.Parameters.AddWithValue("vpackage", package);
            }
            if (calender1.Length > 3 && calender2.Length > 3)
            {
                if (DateTime.TryParse(calender1, cul, DateTimeStyles.None, out todate) && DateTime.TryParse(calender2, cul, DateTimeStyles.None, out fromdate))
                {
                    cmd.Parameters.AddWithValue("@fromparam", todate);
                    cmd.Parameters.AddWithValue("@tillparam", fromdate);
                }
            }

            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(dt);
        }
        catch (System.Exception ex)
        {
            throw ex;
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

    #endregion

    /*-------preauth disable----------*/
    public string UpdatePreAuthClaimdetails(OPPatientInfoDetailsBO objOPPatientInfoDetailsBO, OPPatientMedicalDetailBO objOPPatientMedicalDetailBO, OPHospitalDetailsBO objOPHospitalDetailsBO, OPTPADetailsBO objOPTPADetailsBO, OPPPNPatientAdditionalInfoBO objOPPPNPatientAdditionalInfoBO, DataTable dtRelRefNo, string provoiderRemarks, string status, string adate, string CliamBillAmount, string refno)
    {
        SqlCommand Cmd = null;
        SqlCommand histCmd = null;
        string sql = "";
        string ReferNo = "";
        SqlTransaction txn = null;
        try
        {

            Cmd = new SqlCommand("UPS_OPPPN_PREAUTHCLAIM_REQUEST", conn1);
            Cmd.CommandType = CommandType.StoredProcedure;
            Cmd.Parameters.AddWithValue("@vPR_NAME", objOPPatientInfoDetailsBO.PR_NAME);
            Cmd.Parameters.AddWithValue("@vPR_SEX", objOPPatientInfoDetailsBO.PR_SEX);
            Cmd.Parameters.AddWithValue("@vPR_TPA", objOPPatientInfoDetailsBO.PR_TPA);
            Cmd.Parameters.AddWithValue("@vPR_TPAID", objOPPatientInfoDetailsBO.PR_TPAID);
            Cmd.Parameters.AddWithValue("@vPR_MOBILE", objOPPatientInfoDetailsBO.PR_MOBILE);
            if (objOPPatientInfoDetailsBO.PR_POLTYPE != "")
            {
                Cmd.Parameters.AddWithValue("@vPR_POLTYPE", objOPPatientInfoDetailsBO.PR_POLTYPE);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vPR_POLTYPE", DBNull.Value);
            }
            //Cmd.Parameters.AddWithValue("@vPR_POLTYPE", objOPPatientInfoDetailsBO.PR_POLTYPE);
            if (objOPPatientInfoDetailsBO.PR_POLNO != "")
            {
                Cmd.Parameters.AddWithValue("@vPR_POLNO", objOPPatientInfoDetailsBO.PR_POLNO);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vPR_POLNO", DBNull.Value);
            }
            //Cmd.Parameters.AddWithValue("@vPR_POLNO", objOPPatientInfoDetailsBO.PR_POLNO);
            Cmd.Parameters.AddWithValue("@vPATIENT_IP_NO", objOPPatientInfoDetailsBO.PATIENT_IP_NO);
            Cmd.Parameters.AddWithValue("@vUSERID", objOPPatientInfoDetailsBO.USERID);
            Cmd.Parameters.AddWithValue("@vDATETIME1", objOPPatientInfoDetailsBO.DATETIME1);
            Cmd.Parameters.AddWithValue("@vPR_ADD", objOPPatientInfoDetailsBO.PR_ADD);
            Cmd.Parameters.AddWithValue("@vPR_MAILID", objOPPatientInfoDetailsBO.PR_MAILID);
            Cmd.Parameters.AddWithValue("@vRELATION", objOPPatientInfoDetailsBO.RELATION);
            Cmd.Parameters.AddWithValue("@vTPACODE", objOPPatientInfoDetailsBO.TPACODE);
            Cmd.Parameters.AddWithValue("@vPR_AGE", objOPPatientInfoDetailsBO.PR_AGE);
            Cmd.Parameters.AddWithValue("@vCITY", objOPPatientInfoDetailsBO.CITY);
            Cmd.Parameters.AddWithValue("@vCOUNTRY", objOPPatientInfoDetailsBO.COUNTRY);
            Cmd.Parameters.AddWithValue("@vPOSTCODE", objOPPatientInfoDetailsBO.POSTCODE);
            Cmd.Parameters.AddWithValue("@vTPAZONE", objOPPatientInfoDetailsBO.TPAZONE);
            //Cmd.Parameters.AddWithValue("@vINSCOMP", objOPPatientInfoDetailsBO.PR_INSCOMP);
            if (objOPPatientInfoDetailsBO.PR_INSCOMP != "")
            {
                Cmd.Parameters.AddWithValue("@vPR_INSCOMP", objOPPatientInfoDetailsBO.PR_INSCOMP);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vPR_INSCOMP", DBNull.Value);
            }
            if (objOPPatientInfoDetailsBO.DATE_REPORTING_NWH.Trim().Length > 5)
            {
                Cmd.Parameters.AddWithValue("@vDATE_REPORTING_NWH", objOPPatientInfoDetailsBO.DATE_REPORTING_NWH);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vDATE_REPORTING_NWH", DBNull.Value);
            }
            Cmd.Parameters.AddWithValue("@vMARITAL_STATUS", objOPPatientInfoDetailsBO.MARITAL_STATUS);
            Cmd.Parameters.AddWithValue("@vIS_CHILD", objOPPatientInfoDetailsBO.IS_CHILD);
            if (objOPPatientInfoDetailsBO.DATE_OF_BIRTH.Trim().Length > 5)
            {
                Cmd.Parameters.AddWithValue("@vDATE_OF_BIRTH", objOPPatientInfoDetailsBO.DATE_OF_BIRTH);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vDATE_OF_BIRTH", DBNull.Value);
            }
            Cmd.Parameters.AddWithValue("@vREFERAL_TYPE", objOPPatientInfoDetailsBO.REFERAL_TYPE);
            if (objOPPatientInfoDetailsBO.DATE_OF_REFERAL.Trim().Length > 5)
            {
                Cmd.Parameters.AddWithValue("@vDATE_OF_REFERAL", objOPPatientInfoDetailsBO.DATE_OF_REFERAL);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vDATE_OF_REFERAL", DBNull.Value);
            }
            Cmd.Parameters.AddWithValue("@vREFERRER_REMARKS", objOPPatientInfoDetailsBO.REFERRER_REMARKS);
            Cmd.Parameters.AddWithValue("@vREFERRER_ID", objOPPatientInfoDetailsBO.REFERRER_ID);
            Cmd.Parameters.AddWithValue("@vREF_DOCTOR", objOPPatientInfoDetailsBO.REF_DOCTOR);
            Cmd.Parameters.AddWithValue("@vDOCTORREGNO", objOPPatientInfoDetailsBO.DOCTORREGNO);
            Cmd.Parameters.AddWithValue("@vREF_HOSPCODE", objOPPatientInfoDetailsBO.REF_HOSPCODE);
            Cmd.Parameters.AddWithValue("@vREF_HOSPCODE_LOC", objOPPatientInfoDetailsBO.REF_HOSPCODE_LOC);
            Cmd.Parameters.AddWithValue("@vREF_HOSPCODE_ADD", objOPPatientInfoDetailsBO.REF_HOSPCODE_ADD);
            Cmd.Parameters.AddWithValue("@vREF_HOSPCODE_PHNO", objOPPatientInfoDetailsBO.REF_HOSPCODE_PHNO);
            Cmd.Parameters.AddWithValue("@vFAMILY_HEAD_NAME", objOPPatientInfoDetailsBO.FAMILY_HEADNAME);
            if (objOPPatientInfoDetailsBO.CARD_ISSUDEDATE.Length > 5)
            {
                Cmd.Parameters.AddWithValue("@vCARD_ISSUE_DATE", objOPPatientInfoDetailsBO.CARD_ISSUDEDATE);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vCARD_ISSUE_DATE", DBNull.Value);
            }

            Cmd.Parameters.AddWithValue("@vADAILMENT", objOPPatientMedicalDetailBO.ADAILMENT);
            Cmd.Parameters.AddWithValue("@vDURADALIMENT", objOPPatientMedicalDetailBO.DURADALIMENT);
            Cmd.Parameters.AddWithValue("@vEARHISOFAILMENT", objOPPatientMedicalDetailBO.EARHISOFAILMENT);
            Cmd.Parameters.AddWithValue("@vRELAVENTCLINFIND", objOPPatientMedicalDetailBO.RELAVENTCLINFIND);
            Cmd.Parameters.AddWithValue("@vICD1", objOPPatientMedicalDetailBO.ICD1);
            Cmd.Parameters.AddWithValue("@vICD2", objOPPatientMedicalDetailBO.ICD2);
            Cmd.Parameters.AddWithValue("@vICD3", objOPPatientMedicalDetailBO.ICD3);
            Cmd.Parameters.AddWithValue("@vICD4", objOPPatientMedicalDetailBO.ICD4);

            Cmd.Parameters.AddWithValue("@vADATE", objOPHospitalDetailsBO.ADATE);
            Cmd.Parameters.AddWithValue("@vPATIENTID", objOPHospitalDetailsBO.PATIENTID);
            if (objOPHospitalDetailsBO.TREATDOCTOR.Length > 3)
            {
                Cmd.Parameters.AddWithValue("@vTREATDOCTOR", objOPHospitalDetailsBO.TREATDOCTOR);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vTREATDOCTOR", DBNull.Value);
            }
            Cmd.Parameters.AddWithValue("@vTREATDOCTORREGNO", objOPHospitalDetailsBO.TREATDOCTORREGNO);
            Cmd.Parameters.AddWithValue("@vTREATMENTCOST", objOPHospitalDetailsBO.TREATMENTCOST);
            Cmd.Parameters.AddWithValue("@vTCINWORDS", objOPHospitalDetailsBO.TCINWORDS);
            Cmd.Parameters.AddWithValue("@vREF_HOSPNAME", objOPHospitalDetailsBO.REF_HOSPNAME);
            Cmd.Parameters.AddWithValue("@vDCNAME", objOPHospitalDetailsBO.DCNAME);
            Cmd.Parameters.AddWithValue("@vHOSPCLAIMREQ", objOPHospitalDetailsBO.HOSPCLAIMREQ);
            Cmd.Parameters.AddWithValue("@vHIST_TABLE_SIZE ", objOPHospitalDetailsBO.HIST_TABLE_SIZE);
            Cmd.Parameters.AddWithValue("@vPACKAGE_PRO", objOPHospitalDetailsBO.PACKAGE_PRO);
            Cmd.Parameters.AddWithValue("@vPACKAGE_RATE", objOPHospitalDetailsBO.PACKAGE_RATE);
            Cmd.Parameters.AddWithValue("@vPROVIDER_REMARKS", objOPHospitalDetailsBO.PROVIDER_REMARKS);

            Cmd.Parameters.AddWithValue("@vPREAUTHSTATUS", objOPTPADetailsBO.PREAUTHSTATUS);
            if (IsDouble(objOPTPADetailsBO.APPAMOUNT))
            {
                Cmd.Parameters.AddWithValue("@vAPPAMOUNT", Convert.ToDouble(objOPTPADetailsBO.APPAMOUNT));
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vAPPAMOUNT", DBNull.Value);
            }
            Cmd.Parameters.AddWithValue("@vDCCODE", objOPTPADetailsBO.DCCODE);
            Cmd.Parameters.AddWithValue("@vCLAIMSTATUS", objOPTPADetailsBO.CLAIMSTATUS);

            if (IsDouble(objOPTPADetailsBO.TOTALAPPAMOUNT))
            {
                Cmd.Parameters.AddWithValue("@vTOTALAPPAMOUNT", Convert.ToDouble(objOPTPADetailsBO.TOTALAPPAMOUNT));
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vTOTALAPPAMOUNT", DBNull.Value);
            }

            Cmd.Parameters.AddWithValue("@vDISTRICT", objOPPPNPatientAdditionalInfoBO.DISTRICT);
            Cmd.Parameters.AddWithValue("@vSTATE", objOPPPNPatientAdditionalInfoBO.STATE);

            Cmd.Parameters.AddWithValue("@vPACKAGE_PROC2", objOPPPNPatientAdditionalInfoBO.PACKAGE_PROC2);
            //Cmd.Parameters.AddWithValue("@vPACKAGE_RATE2", objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE2);
            if (objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE2 != "")
            {
                Cmd.Parameters.AddWithValue("@vPACKAGE_RATE2", objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE2);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vPACKAGE_RATE2", DBNull.Value);
            }

            Cmd.Parameters.AddWithValue("@vPACKAGE_PROC3", objOPPPNPatientAdditionalInfoBO.PACKAGE_PROC3);
            //Cmd.Parameters.AddWithValue("@vPACKAGE_RATE3", objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE3);
            if (objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE3 != "")
            {
                Cmd.Parameters.AddWithValue("@vPACKAGE_RATE3", objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE3);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vPACKAGE_RATE3", DBNull.Value);
            }

            Cmd.Parameters.AddWithValue("@vPACKAGE_PROC4", objOPPPNPatientAdditionalInfoBO.PACKAGE_PROC4);
            //Cmd.Parameters.AddWithValue("@vPACKAGE_RATE4", objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE4);
            if (objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE4 != "")
            {
                Cmd.Parameters.AddWithValue("@vPACKAGE_RATE4", objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE4);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vPACKAGE_RATE4", DBNull.Value);
            }

            Cmd.Parameters.AddWithValue("@vPACKAGE_PROC5", objOPPPNPatientAdditionalInfoBO.PACKAGE_PROC5);
            //Cmd.Parameters.AddWithValue("@vPACKAGE_RATE5", objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE5);
            if (objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE5 != "")
            {
                Cmd.Parameters.AddWithValue("@vPACKAGE_RATE5", objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE5);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vPACKAGE_RATE5", DBNull.Value);
            }

            Cmd.Parameters.AddWithValue("@vREFERRER_TYPE", objOPPPNPatientAdditionalInfoBO.REFERRER_TYPE);
            Cmd.Parameters.AddWithValue("@vREFERRER_REM", objOPPPNPatientAdditionalInfoBO.REFERRER_REM);

            Cmd.Parameters.AddWithValue("@vFAMILYTYPE", objOPPPNPatientAdditionalInfoBO.FAMILYTYPE);
            Cmd.Parameters.AddWithValue("@vFAMILYCARDTYPE", objOPPPNPatientAdditionalInfoBO.FAMILYCARDTYPE);

            Cmd.Parameters.AddWithValue("@vVILLAGE", objOPPPNPatientAdditionalInfoBO.VILLAGE);
            Cmd.Parameters.AddWithValue("@vHOSPREQUEST", objOPHospitalDetailsBO.HOSPREQUEST);
            Cmd.Parameters.AddWithValue("@vCASTE", objOPPPNPatientAdditionalInfoBO.CASTE);


            if (objOPPatientMedicalDetailBO.REFNO != null)
            {
                Cmd.Parameters.AddWithValue("@vREFNO", objOPPatientMedicalDetailBO.REFNO);
                Cmd.Parameters.AddWithValue("@PREAUTH_DRAFT_STATUS", "SENT");
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vREFNO", DBNull.Value);
                Cmd.Parameters.AddWithValue("@PREAUTH_DRAFT_STATUS", DBNull.Value);
            }

            Cmd.Parameters.AddWithValue("@v_ProviderRemrks", provoiderRemarks);
            Cmd.Parameters.AddWithValue("@PROCEDURECODE", DBNull.Value);
            Cmd.Parameters.AddWithValue("@PROCEDUREDESC", objOPHospitalDetailsBO.PACKAGE_PRO);
            //cmd.Parameters.AddWithValue("@TreatmentCost", treatmentcost);
            //cmd.Parameters.AddWithValue("@TreatmentCostwords", treatmentcostwords);
            Cmd.Parameters.AddWithValue("@ADATE", Convert.ToDateTime(adate, culture));
            Cmd.Parameters.AddWithValue("@BILLTOT", CliamBillAmount);

            //Added by Nithya on 19/11/2014 - entrolment type
            if (objOPPatientInfoDetailsBO.ENROLMENTTYPE.Equals(0))
            {
                Cmd.Parameters.AddWithValue("@vENROLMENTTYPE", DBNull.Value);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vENROLMENTTYPE", objOPPatientInfoDetailsBO.ENROLMENTTYPE);
            }
            //Added by Karthick Aadhar Card No on 19/01/2015
            Cmd.Parameters.AddWithValue("@vAADHAR_CARD_NO", objOPPatientInfoDetailsBO.AADHARCARDNO);
            Cmd.Parameters.AddWithValue("@vPMJAYFLAG", objOPPatientInfoDetailsBO.PMJAYFLAG);

            Cmd.Parameters.Add("@REFF_NO_OUTPUT", SqlDbType.VarChar, 50).Direction = ParameterDirection.Output;



            //conn.Open();
            //txn = conn.BeginTransaction();
            //Cmd.Transaction = txn;
            //Cmd.ExecuteNonQuery();

            //txn.Commit();
            //conn.Close();

            histCmd = new SqlCommand("OPCLAIMSHISTORY", conn1);
            histCmd.CommandType = CommandType.StoredProcedure;
            histCmd.Parameters.AddWithValue("@REFNO", refno);
            histCmd.Parameters.AddWithValue("@HOSPCLAIMREQ", status);
            histCmd.Parameters.AddWithValue("@CLAIMSUBTIME", DateTime.Now); //datetime
            histCmd.Parameters.AddWithValue("@CLAIMPROTIME", DBNull.Value);
            histCmd.Parameters.AddWithValue("@CLAIMAPPAMOUNT", DBNull.Value);
            histCmd.Parameters.AddWithValue("@CLAIMRESPSTATUS", DBNull.Value);
            histCmd.Parameters.AddWithValue("@CLAIMSTATUS", status);
            histCmd.Parameters.AddWithValue("@CLAIMNUM", DBNull.Value);
            histCmd.Parameters.AddWithValue("@CLAIMAPPAMTINWORDS", DBNull.Value);
            histCmd.Parameters.AddWithValue("@CLAIM_ROOMRENT", DBNull.Value);
            histCmd.Parameters.AddWithValue("@CLAIM_CAPDOCFEE", DBNull.Value);
            histCmd.Parameters.AddWithValue("@CLAIMAPPROVER", DBNull.Value);
            histCmd.Parameters.AddWithValue("@CLAIM_OTHERS", DBNull.Value);
            histCmd.Parameters.AddWithValue("@CLAIM_REMARKS", DBNull.Value);
            histCmd.Parameters.AddWithValue("@PATIENTSTATUS", status);
            histCmd.Parameters.AddWithValue("@ADATE", Convert.ToDateTime(adate, culture));
            histCmd.Parameters.AddWithValue("@vUSERID", objOPPatientInfoDetailsBO.USERID);

            conn1.Open();
            txn = conn1.BeginTransaction();

            Cmd.Transaction = txn;
            histCmd.Transaction = txn;

            Cmd.ExecuteNonQuery();
            histCmd.ExecuteNonQuery();

            txn.Commit();
            if (dtRelRefNo != null)
            {
                if (dtRelRefNo.Rows.Count > 0)
                {
                    InsertEarlierRefno(objOPPatientMedicalDetailBO.REFNO, "1", dtRelRefNo);
                }
            }
            ReferNo = Cmd.Parameters["@REFF_NO_OUTPUT"].Value.ToString();
        }
        catch (Exception ex)
        {
            txn.Rollback();
            throw ex;
        }

        finally
        {
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
            if (Cmd != null) { Cmd.Dispose(); }
        }
        return ReferNo;

    }

    public void UpdateBrowseDetailsClaims(OP_ClaimsBrowserBO objOPClaimsBrowserBO)
    {
        SqlTransaction txn = null;
        SqlCommand Cmd1 = null;
        SqlCommand Cmd2 = null;
        string sql = "";
        try
        {
            sql = "Update OP_CLAIMSBROWSER set FILE1=@vfile1,FILE2=@vfile2,FILE3=@vfile3,FILE4=@vfile4,FILE5=@vfile5,FILE6=@vfile6,REMARKS1=@vremarks1,REMARKS2=@vremarks2,REMARKS3=@vremarks3,REMARKS4=@vremarks4,REMARKS5=@vremarks5,REMARKS6=@vremarks6 where REFNO=@vrefno";
            Cmd1 = new SqlCommand(sql, conn1);
            Cmd1.Parameters.AddWithValue("@vfile1", objOPClaimsBrowserBO.FILE1);
            Cmd1.Parameters.AddWithValue("@vfile2", objOPClaimsBrowserBO.FILE2);
            Cmd1.Parameters.AddWithValue("@vfile3", objOPClaimsBrowserBO.FILE3);
            Cmd1.Parameters.AddWithValue("@vfile4", objOPClaimsBrowserBO.FILE4);
            Cmd1.Parameters.AddWithValue("@vfile5", objOPClaimsBrowserBO.FILE5);
            Cmd1.Parameters.AddWithValue("@vfile6", objOPClaimsBrowserBO.FILE6);
            Cmd1.Parameters.AddWithValue("@vremarks1", objOPClaimsBrowserBO.REMARKS1);
            Cmd1.Parameters.AddWithValue("@vremarks2", objOPClaimsBrowserBO.REMARKS2);
            Cmd1.Parameters.AddWithValue("@vremarks3", objOPClaimsBrowserBO.REMARKS3);
            Cmd1.Parameters.AddWithValue("@vremarks4", objOPClaimsBrowserBO.REMARKS4);
            Cmd1.Parameters.AddWithValue("@vremarks5", objOPClaimsBrowserBO.REMARKS5);
            Cmd1.Parameters.AddWithValue("@vremarks6", objOPClaimsBrowserBO.REMARKS6);
            Cmd1.Parameters.AddWithValue("@vrefno", objOPClaimsBrowserBO.REFNO);
            conn1.Open();
            //Cmd1.ExecuteNonQuery();
            txn = conn1.BeginTransaction();
            Cmd1.Transaction = txn;
            Cmd1.ExecuteNonQuery();
            txn.Commit();
            conn1.Close();
            //sql = "Update OP_HISTORYTABLE set FILE1=?,FILE2=?,FILE3=?,FILE4=?,FILE5=?,FILE6=?,REMARKS1=?,REMARKS2=?,REMARKS3=?,REMARKS4=?,REMARKS5=?,REMARKS6=? where REFNO=? ";
            //Cmd2 = new OleDbCommand(sql, conn);
            //Cmd2.Parameters.AddWithValue("vfile1", objOPBrowserBO.FILE1);
            //Cmd2.Parameters.AddWithValue("vfile2", objOPBrowserBO.FILE2);
            //Cmd2.Parameters.AddWithValue("vfile3", objOPBrowserBO.FILE3);
            //Cmd2.Parameters.AddWithValue("vfile4", objOPBrowserBO.FILE4);
            //Cmd2.Parameters.AddWithValue("vfile5", objOPBrowserBO.FILE5);
            //Cmd2.Parameters.AddWithValue("vfile6", objOPBrowserBO.FILE6);
            //Cmd2.Parameters.AddWithValue("vremarks1", objOPBrowserBO.REMARKS1);
            //Cmd2.Parameters.AddWithValue("vremarks2", objOPBrowserBO.REMARKS2);
            //Cmd2.Parameters.AddWithValue("vremarks3", objOPBrowserBO.REMARKS3);
            //Cmd2.Parameters.AddWithValue("vremarks4", objOPBrowserBO.REMARKS4);
            //Cmd2.Parameters.AddWithValue("vremarks5", objOPBrowserBO.REMARKS5);
            //Cmd2.Parameters.AddWithValue("vremarks6", objOPBrowserBO.REMARKS6);
            //Cmd2.Parameters.AddWithValue("vrefno", objOPBrowserBO.REFNO);
            //conn.Open();
            //Cmd2.ExecuteNonQuery();
            //conn.Close();
        }
        catch (Exception ex)
        {
            txn.Rollback();
            throw ex;
        }

        finally
        {
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
            if (Cmd2 != null) { Cmd2.Dispose(); }
            if (Cmd1 != null) { Cmd1.Dispose(); }
        }

    }

    public bool IsDouble(String text)
    {
        double result;
        return (Double.TryParse(text, out result));
    }

    private void InsertEarlierRefno(string refno, string hid, DataTable dtRelRefNo)
    {
        SqlCommand Cmd = null;
        try
        {

            Cmd = new SqlCommand("USP_OP_PREAUTH_RELATED_REFNO", conn1);
            Cmd.CommandType = CommandType.StoredProcedure;
            Cmd.Parameters.AddWithValue("@hid", hid);
            SqlParameter param = Cmd.Parameters.AddWithValue("@ARR_PREAUTH_RELATED_REFNO", SqlDbType.Structured);
            param.Value = dtRelRefNo;
            conn1.Open();
            Cmd.ExecuteNonQuery();
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (Cmd != null) Cmd.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
}
    }
public DataTable SelectUploadedFiles(string refno)
    {
        OleDbCommand cmd = null;
        DataTable dt = null;
        OleDbDataAdapter adpt = null;

        try
        {
            string sql = @" SELECT t.REFNO,'Claims' FILETYPE, FILE1,FILE2,FILE3,FILE4,FILE5,FILE6,FILE7,FILE8,FILE9,FILE10,
                            REMARKS1,REMARKS2,REMARKS3,REMARKS4,REMARKS5,REMARKS6,REMARKS7,REMARKS8,REMARKS9,REMARKS10, CLAIMSTATUS
                            FROM OP_CLAIMSBROWSER c inner join OP_TPADETAILS t on t.REFNO=c.REFNO WHERE t.REFNO=? 
                            UNION ALL SELECT t.REFNO,'Preauth' FILETYPE,FILE1,FILE2,FILE3,FILE4,FILE5,FILE6,FILE7,FILE8,FILE9,FILE10,
                            REMARKS1,REMARKS2,REMARKS3,REMARKS4,REMARKS5,REMARKS6,REMARKS7,REMARKS8,REMARKS9,REMARKS10,t.PREAUTHSTATUS
                            FROM OP_BROWSER c inner join OP_TPADETAILS t on t.REFNO=c.REFNO WHERE t.REFNO=? ";
            cmd = new OleDbCommand(sql, conn);
            
            cmd.Parameters.AddWithValue("@vREFNO", refno);
            cmd.Parameters.AddWithValue("@vREFNO", refno);

            dt = new DataTable();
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

    public void UpdateBrowser(string refno, string filetype, string filefield, string remfield, string filename, string remarks,string entitycode,string userid)
    {
       
        string sql = "";
        try
        {
            conn.Open();
                
            using (OleDbTransaction tran = conn.BeginTransaction())
            {
                
                using (OleDbCommand cmd1 = new OleDbCommand())
                {
                    sql = @"insert into ResetFileAuditrail (Entitycode,REFNO,ModuleType,FILEFIELD,FILENAME,
                            RemarksField,Remarks,updatedby,updatedon) values (?,?,?,?,?,?,?,?,SYSDATETIME())";
                    cmd1.Transaction = tran;
                    cmd1.Connection = conn;
                    cmd1.CommandText = sql;
                    cmd1.CommandType = CommandType.Text;
                    cmd1.Parameters.AddWithValue("entitycode", entitycode);
                    cmd1.Parameters.AddWithValue("REFNO", refno);
                    cmd1.Parameters.AddWithValue("Modultype", "OP");
                    cmd1.Parameters.AddWithValue("Filefield", filefield);
                    cmd1.Parameters.AddWithValue("Filename", filename);
                    cmd1.Parameters.AddWithValue("RemarksField", remfield);
                    cmd1.Parameters.AddWithValue("Remarks", remarks);
                    cmd1.Parameters.AddWithValue("updatedby", userid);
                    cmd1.ExecuteNonQuery();
                }

                using (OleDbCommand cmd = new OleDbCommand())
                {
                    cmd.Transaction = tran;
                    cmd.Connection = conn;
                    if (filetype.Equals("Claims"))
                    {
                        sql = "UPDATE OP_CLAIMSBROWSER set " + filefield + "=null," + remfield + "=null where refno=?";
                    }
                    else if (filetype.Equals("Preauth"))
                    {
                        sql = "UPDATE OP_BROWSER set " + filefield + "=null," + remfield + "=null where refno=?";
                    }

                    if (sql.Length > 5)
                    {
                        cmd.CommandText = sql;
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.AddWithValue("@vREFNO", refno);
                       // conn.Open();
                        cmd.ExecuteNonQuery();
                        
                    }
                }
                tran.Commit();
                conn.Close();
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
           
        }
    }


    public DataTable GetDCClaims_Documents(string REFNO)
    {
        DataTable dt = null;
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        string strQry = string.Empty;

        try
        {
            dt = new DataTable();
            strQry = "SELECT distinct a.REFNO,   x.Files   "
                   + " from OP_CLAIMSBROWSER a  "
                    + "inner join OP_EXTENDED_CLAIMS b on a.REFNO=b.REFNO and  "
                   + " HID=(select MAX(CAST(HID as integer)) from OP_EXTENDED_CLAIMS x where x.REFNO=b.REFNO)   "
                   + " CROSS APPLY  "
                   + " (    VALUES "
                   + "         ('File1', FILE1),('File2', FILE2),('File3', FILE3),('File4', FILE4),('File5', FILE5),('File6', FILE6), "
                   + "         ('File7', FILE7),('File8', FILE8),('File9', FILE9),('File10', FILE10) "
                  + "  ) x (Col, Files) "
                  + "  where len(x.Files)>0 and a.REFNO=@vRefno "
                 + "   order by x.Files";
            cmd = new SqlCommand(strQry, conn1);
            cmd.Parameters.AddWithValue("@vRefno", REFNO);
            da = new SqlDataAdapter(cmd);
            da.Fill(dt);

        }
        catch (Exception Ex)
        {
            throw Ex;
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

    public DataTable GetRettlementInbox(string entitycode, string userrole, string btnType, string tpaZone, string hospCode, string fromDate, string toDate)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;

        try
        {
            string mode = btnType.Length > 3 ? btnType.ToLower() : "unprocessed";

            cmd = new SqlCommand("USP_OP_RESETTLEMENT_INBOX", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@EntityCode", entitycode);
            cmd.Parameters.AddWithValue("@UserRole", userrole.ToLower());
            cmd.Parameters.AddWithValue("@Mode", mode);

            if (tpaZone.Length > 3)
            {
                cmd.Parameters.AddWithValue("@TpaZone", tpaZone);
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

    public DataTable GetRettlementInboxSearch(string entitycode, string userrole, string refno, string name, string urnno, string cardno, string tpaZone, string hospCode, string fromDate, string toDate)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;
        try
        {
            cmd = new SqlCommand("USP_OP_RESETTLEMENT_INBOX_SEARCH", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@EntityCode", entitycode);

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

            if (urnno.Length > 2)
            {
                cmd.Parameters.AddWithValue("@UrnNo", urnno);
            }
            else
            {
                cmd.Parameters.AddWithValue("@UrnNo", DBNull.Value);
            }

            if (cardno.Length > 2)
            {
                cmd.Parameters.AddWithValue("@CardNo", cardno);
            }
            else
            {
                cmd.Parameters.AddWithValue("@CardNo", DBNull.Value);
            }

            if (tpaZone.Length > 3)
            {
                cmd.Parameters.AddWithValue("@TpaZone", tpaZone);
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

    public DataTable getClaimResettlementInfo(string refno, string entitycode)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;
        try
        {
            string Qry = @"SELECT P.PR_NAME,H.HOSPNAME,P.PR_POLNO,P.TPAZONE,T.TOTALAPPAMOUNT APPAMOUNT,T.CLAIMAPPAMOUNT,E.BILLTOT,P.PR_TPAID,T.Verify_FirstPreAuthSubmit_RESET,convert(varchar(10),FirstPreAuthSubmit,103) + ' ' + RIGHT(convert(varchar,FirstPreAuthSubmit,100),7) FirstPreAuthSubmit1, P.TPACODE,D.DCCODE,P.PR_AGE,P.PR_SEX,PATIENTID, D.TREATDOCTOR, P.AadhaarSeeding,TC.ADATE,T.CLAIMSTATUS,e.HID, d.PACKAGE_PRO,d.PACKAGE_RATE,AP.*
                        FROM OP_PATIENTINFODETAILS P inner JOIN OP_TPADETAILS T ON P.REFNO =T.REFNO inner JOIN OP_HOSPDETAILS D ON D.REFNO =T.REFNO INNER JOIN OP_PPN_PATADDINFO AP ON AP.REFNO=d.REFNO INNER join OP_TPACLAIMSINFO TC on TC.REFNO=t.REFNO inner JOIN OP_EXTENDED_CLAIMS E ON P.REFNO =E.REFNO and e.HID= (select MAX(cast(hid as integer)) from OP_EXTENDED_CLAIMS x where x.REFNO = e.REFNO) 
                        LEFT OUTER JOIN MASTERHOSPITAL H ON T.HOSPODE =H.HOSPCODE WHERE P.REFNO=@refno AND P.TPACODE=@entitycode ";
            cmd = new SqlCommand(Qry, conn1);
            cmd.Parameters.AddWithValue("@refno", refno);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            da = new SqlDataAdapter(cmd);
            dt = new DataTable();
            da.Fill(dt);
        }
        catch (Exception Ex)
        {
            throw Ex;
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

    public DataTable insertClaimResettlement(OPClaimsResettlementsInfoBO objClaimsResettlementsInfoBO, PmJayTransactionBO PmJayTranBO, string jsonPmjay, string tranDate)
    {
        SqlCommand cmd = null;
        DataTable refNo = new DataTable();
        refNo.Columns.Add("REFNO");
        try
        {
            string qry = "USP_OP_RESETTLEMENT_SAVE";
            cmd = new SqlCommand(qry, conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@REFNO", objClaimsResettlementsInfoBO.REFNO);
            if (objClaimsResettlementsInfoBO.RESET_REFNO.Length > 3)
            {
                cmd.Parameters.AddWithValue("@RESET_REFNO", objClaimsResettlementsInfoBO.RESET_REFNO);
            }
            else
            {
                cmd.Parameters.AddWithValue("@RESET_REFNO", DBNull.Value);
            }
            cmd.Parameters.AddWithValue("@ENTITYCODE", objClaimsResettlementsInfoBO.ENTITYCODE);
            cmd.Parameters.AddWithValue("@RESETTLEMENT_AMT", objClaimsResettlementsInfoBO.RESETTLEMENT_AMT);
            cmd.Parameters.AddWithValue("@REMARKS", objClaimsResettlementsInfoBO.REMARKS);
            cmd.Parameters.AddWithValue("@RESETTLEMENT_FILE", objClaimsResettlementsInfoBO.RESETTLEMENT_FILE);
            cmd.Parameters.AddWithValue("@CREATEDBY", objClaimsResettlementsInfoBO.CREATEDBY);
            cmd.Parameters.AddWithValue("@BALANCEAMT", objClaimsResettlementsInfoBO.BALANCEAMT);

            cmd.Parameters.AddWithValue("@vVerify_FirstPreAuthSubmit_RESET", objClaimsResettlementsInfoBO.Verify_FirstPreAuthSubmit_REST);

            cmd.Parameters.AddWithValue("@JSON", jsonPmjay);
            cmd.Parameters.AddWithValue("@vFirstSubmit", tranDate);

            //Added by Nithya on 17/9/2014 - incomplete REFNO
            SqlParameter Reffno = null;
            Reffno = new SqlParameter("@REFF_NO", SqlDbType.VarChar);
            Reffno.Direction = ParameterDirection.Output;
            Reffno.Size = 30;
            cmd.Parameters.Add(Reffno);

            SqlParameter PmjayReffno = null;
            PmjayReffno = new SqlParameter("@PMJAY_NO_OUTPUT", SqlDbType.VarChar);
            PmjayReffno.Direction = ParameterDirection.Output;
            PmjayReffno.Size = 50;
            cmd.Parameters.Add(PmjayReffno);

            conn1.Open();
            cmd.ExecuteNonQuery();

            if (!String.IsNullOrEmpty(cmd.Parameters["@REFF_NO"].Value.ToString()))
            {
                DataRow dr = refNo.NewRow();
                dr["REFNO"] = cmd.Parameters["@REFF_NO"].Value.ToString();
                refNo.Rows.Add(dr);

                dr = refNo.NewRow();
                dr["REFNO"] = cmd.Parameters["@PMJAY_NO_OUTPUT"].Value.ToString();
                refNo.Rows.Add(dr);
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return refNo;
    }

    public DataTable FillResettlementProcessInfo(string refno)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;
        try
        {
            string Qry = @"SELECT R.REFNO REFNO,RESET_REFNO,RESETTLEMENT_AMT,ISNULL(E.PAYMENTSTATUS, 'UNPAID')PAYMENTSTATUS
                        ,R.REMARKS,RESETTLEMENT_FILE,(CONVERT(VARCHAR(10),CREATEDON,103) +' '+ RIGHT( CONVERT(VARCHAR(10),CREATEDON,103),7)) CREATEDON
                        ,CREATEDBY FROM OP_CLAIMS_RESETTLEMENTS_INFO R LEFT OUTER JOIN OP_PAYER_EFTDATA E ON R.RESET_REFNO=E.REFNO WHERE R.REFNO=@refno";
            cmd = new SqlCommand(Qry, conn1);
            cmd.Parameters.AddWithValue("@refno", refno);
            da = new SqlDataAdapter(cmd);
            dt = new DataTable();
            da.Fill(dt);
        }
        catch (Exception Ex)
        {
            throw Ex;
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

    public DataTable GenerateClaimHistoryExpanMISReport(string entitycode, string ddlhospcode, string ddlstatus, string ddlrequesttype, string ddlzone, string tatddl, string querypendddl, string districtddl, string catecogyddl, string timetype, string fromdate, string todate, string dateSearchCommand)
    {
        string condition = "";
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;
        try
        {
            dt = new DataTable();

            string str1 = "";
            string str2 = "";
            string strQP1 = "";
            string strQP2 = "";
            string commonquery = "";
            if (tatddl.Trim().Length > 3)
            {
                char[] splitter = { '-' };
                string[] arInfo1 = tatddl.Split(splitter);
                for (int x = 0; x < arInfo1.Length; x++)
                {
                    strQP1 = arInfo1[0].ToString();
                    strQP2 = arInfo1[1].ToString();
                }
            }
            if (querypendddl.Trim().Length > 3)
            {
                char[] splitter = { '-' };
                string[] arInfo1 = querypendddl.Split(splitter);
                for (int x = 0; x < arInfo1.Length; x++)
                {
                    strQP1 = arInfo1[0].ToString();
                    strQP2 = arInfo1[1].ToString();
                }
            }
            if (ddlhospcode.Trim().Length > 3)
            {
                if (ddlrequesttype.Contains("Claims"))
                {
                    condition += " AND e.hospcode=? ";
                }
                else
                {
                    condition += " AND a.hospcode=? ";
                }
            }
            if (ddlstatus.Trim().Length > 3)
            {
                if (ddlrequesttype.Trim().Contains("Claims"))
                {
                    condition += " and  f.CLAIMSTATUS =? ";
                }
                else
                {
                    condition += " and  preauthstatus =? ";
                }
            }
            if (ddlzone.Trim().Length > 3)
            {
                condition += " AND ltrim(rtrim(TPAZONE)) =? ";
            }
            if (tatddl.Trim().Length > 3)
            {
                if (ddlrequesttype.Trim().Contains("Claims"))
                {
                    condition += " and DATEDIFF(second,claimsubtime,claimprotime)>=? and DATEDIFF(second,claimsubtime,claimprotime)<? ";
                }
                else
                {
                    condition += " and DATEDIFF(SECOND,convert(datetime,cast(AUTHORIZEDTIME as datetime),103),convert(datetime,cast(AUTHORIZEDTIME as datetime),103))>=? DATEDIFF(SECOND,convert(datetime,cast(AUTHORIZEDTIME as datetime),103),convert(datetime,cast(AUTHORIZEDTIME as datetime),103))< ? ";
                }
            }
            if (querypendddl.Trim().Length > 3)
            {
                if (ddlrequesttype.Trim().Contains("Claims"))
                {
                    condition += " and  f.CLAIMSTATUS = 'NEED MORE INFO' and DATEDIFF(SECOND,SYSDATETIME(),claimprotime) >= ? and DATEDIFF(SECOND,SYSDATETIME(),claimprotime) < ?  ";
                }
                else
                {
                    condition += " and  preauthstatus ='NEED MORE INFO' and DATEDIFF(SECOND,SYSDATETIME(),CONVERT(datetime,cast(authorizedtime as datetime),103)) >= ? and DATEDIFF(SECOND,SYSDATETIME(),CONVERT(datetime,cast(authorizedtime as datetime),103)) < ?";
                }
            }
            if (districtddl.Trim().Length > 3)
            {
                condition += " and  district =? ";
            }
            //if (catecogyddl.Trim().Length > 3)
            //{
            //    condition += " and (s.PKG_CATEGORY1=? OR PKG_CATEGORY2=? OR PKG_CATEGORY3=? OR PKG_CATEGORY4=? OR PKG_CATEGORY5=? ) ";
            //}
            if (ddlrequesttype.Trim().Contains("Claims"))
            {

                commonquery = "select xy.refno,historyid,pr_name,pr_sex,PR_AGE,hospname,TPAZONE,adate,timediff,(CONVERT(VARCHAR(10), cast(claimsubtime as datetime), 103) + ' ' + RIGHT(CONVERT(VARCHAR, cast(claimsubtime as datetime), 100), 7)) as datetime, convert(datetime, claimsubtime, 103) DATETIME1,convert(datetime, claimprotime, 103) authorizedtime,(CONVERT(VARCHAR(10), cast(claimsubtime as datetime), 103) + ' ' + RIGHT(CONVERT(VARCHAR, cast(claimsubtime as datetime), 100), 7)) AUTHORIZEDTIME1,VID,validatedTime,APVR_BY,ApprovedTime,CLAIMHEAD_BY,ClaimsHeadTime,timediff,claimstatus status, ClaimRemarks, ROUND(TOTALAPPAMOUNT,0) preauthamt,ROUND(CLAIMAPPAMOUNT, 0) APPAMOUNT ,pr_polno,pr_poltype POLTYPE, district,'' billamt,'' fstsubtime,hospcode,(CAST(hno as varchar) + ' ' + CAST(street as varchar) + ' ' + cast(LOC as varchar) + ' ' + cast(AREACODE as varchar)) hospadd,pr_add,CASE WHEN PACKAGE_PRO = ''  THEN ''ELSE PACKAGE_PRO+' : ' + PACKAGE_RATE  END PACKAGERATE, CASE WHEN PACKAGE_PROC2 = '' THEN '' ELSE PACKAGE_PROC2+' : ' + PACKAGE_RATE2 END PACKAGERATE2, CASE WHEN PACKAGE_PROC3 = '' THEN '' ELSE PACKAGE_PROC3+' : ' + PACKAGE_RATE3 END PACKAGERATE3, CASE WHEN PACKAGE_PROC4 = ''   THEN '' ELSE PACKAGE_PROC4+' : ' + PACKAGE_RATE4 END PACKAGERATE4, CASE WHEN PACKAGE_PROC5 = '' THEN '' ELSE PACKAGE_PROC5+' : ' + PACKAGE_RATE5 END PACKAGERATE5,'' PSPECIALITY,HOSPRESPONSE,TPARESPONSE from(SELECT a.refno, historyid, pr_name, pr_sex, PR_AGE, e.hospname, e.hospcode, TPAZONE, c.adate, f.claimsubtime, f.claimprotime,CONVERT(varchar(6),DATEDIFF(second,f.claimsubtime,CONVERT(DATETIME,f.claimprotime,101))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,f.claimsubtime,CONVERT(DATETIME,f.claimprotime,101)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,f.claimsubtime,CONVERT(DATETIME,f.claimprotime,101)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,f.claimsubtime,CONVERT(DATETIME,f.claimprotime,101)) % 60), 2) timediff,f.claimstatus, f.CLAIM_REMARKS ClaimRemarks, f.CLAIMAPPAMOUNT, TOTALAPPAMOUNT, pr_polno, pr_poltype, treatmentcost, pr_add, c.PACKAGE_PRO, c.PACKAGE_RATE, s.PACKAGE_PROC2, s.PACKAGE_RATE2, s.PACKAGE_PROC3, s.PACKAGE_RATE3, s.PACKAGE_PROC4, s.PACKAGE_RATE4, s.PACKAGE_PROC5, s.PACKAGE_RATE5, TPACODE, district, hno, street, loc, areacode, f.HOSPCLAIMREQ HOSPRESPONSE, f.CLAIMRESPSTATUS TPARESPONSE, v.VID, (CONVERT(VARCHAR(10), v.VTIME, 103) + ' ' + RIGHT(CONVERT(VARCHAR, v.VTIME, 100), 7)) validatedTime, ex.APVR_BY, (CONVERT(VARCHAR(10), ex.APVR_TIME, 103) + ' ' + RIGHT(CONVERT(VARCHAR, ex.APVR_TIME, 100), 7))  ApprovedTime, ex.CLAIMHEAD_BY, (CONVERT(VARCHAR(10), ex.CLAIMHEAD_TIME, 103) + ' ' + RIGHT(CONVERT(VARCHAR, ex.CLAIMHEAD_TIME, 100), 7))  ClaimsHeadTime FROM OP_PATIENTINFODETAILS a with(nolock) inner join OP_TPADETAILS b with(nolock) on a.REFNO = b.REFNO inner join OP_HOSPDETAILS c with(nolock) on c.REFNO = b.REFNO inner join OP_PPN_PATADDINFO s with(nolock) on s.REFNO = c.REFNO inner join MASTERHOSPITAL e with(nolock) on e.HOSPCODE = b.HOSPODE inner join OP_CLAIMSHISTORYTABLE f on f.REFNO = s.REFNO inner join OP_EXTENDED_CLAIMS ex on ex.REFNO = f.REFNO and ex.HID = f.HISTORYID inner join OP_CGHS_CLAIM_VALID v on v.REFNO = ex.REFNO and v.HID = ex.HID WHERE tpacode =? " + condition + " " + dateSearchCommand + "  AND f.CLAIMSTATUS<>'UNSUBMITTED')xy  order by xy.refno desc,historyid asc ";
            }
            else
            {
                commonquery = " select xy.refno,historyid,pr_name,pr_sex,PR_AGE,hospname,TPAZONE,adate, (CONVERT(VARCHAR(10),cast(DATETIME1 as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,cast(DATETIME1 as datetime),100),7)) as datetime,DATETIME1,AUTHORIZEDTIME, (CONVERT(VARCHAR(10),cast(AUTHORIZEDTIME as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,cast(AUTHORIZEDTIME as datetime),100),7)) AUTHORIZEDTIME1,APPROVEDBY,VID,validatedTime, timediff, preauthstatus status,Remarks,ROUND(APPAMOUNT,0) APPAMOUNT ,pr_polno,pr_poltype POLTYPE,district,treatmentcost billamt,hospcode,(CAST(hno as varchar)+' '+CAST(street as varchar)+' '+cast(LOC as varchar)+' '+cast(AREACODE as varchar)) hospadd,pr_add,CASE WHEN PACKAGE_PRO =''  THEN ''ELSE PACKAGE_PRO+ ' : ' +PACKAGE_RATE  END  PACKAGERATE , CASE WHEN PACKAGE_PROC2= '' THEN '' ELSE  PACKAGE_PROC2+' : '+PACKAGE_RATE2 END PACKAGERATE2 , CASE WHEN   PACKAGE_PROC3 = '' THEN '' ELSE  PACKAGE_PROC3+ ' : ' +PACKAGE_RATE3 END PACKAGERATE3, CASE WHEN PACKAGE_PROC4  = ''   THEN '' ELSE  PACKAGE_PROC4+ ' : ' +PACKAGE_RATE4 END PACKAGERATE4, CASE WHEN PACKAGE_PROC5 = '' THEN '' ELSE   PACKAGE_PROC5+ ' : ' +PACKAGE_RATE5 END PACKAGERATE5,'' PSPECIALITY,HOSPRESPONSE,TPARESPONSE from (SELECT a.refno,historyid,pr_name,pr_sex,PR_AGE,c.hospname,c.hospcode ,TPAZONE,adate,DATETIME1,convert(varchar,DATETIME1,103) as DATETIME3,AUTHORIZEDTIME,convert(varchar,authorizedtime,103) as AUTHORIZEDTIME1, DATETIME_NEW,CONVERT(varchar(6),DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 60), 2) timediff, preauthstatus,a.remarks,APPAMOUNT ,pr_polno,pr_poltype,treatmentcost,pr_add,PACKAGE_PRO,PACKAGE_RATE,PACKAGE_PROC2,PACKAGE_RATE2,PACKAGE_PROC3,PACKAGE_RATE3,PACKAGE_PROC4,PACKAGE_RATE4,PACKAGE_PROC5,PACKAGE_RATE5,TPACODE,district,hno,street,loc,areacode,a.HOSPREQUEST HOSPRESPONSE, a.PREAUTHSTATUS TPARESPONSE, v.VID,(CONVERT(VARCHAR(10), v.VTIME, 103) + ' ' + RIGHT(CONVERT(VARCHAR, v.VTIME, 100), 7)) validatedTime,APPROVEDBY FROM OP_HISTORYTABLE a with (nolock) inner join OP_PPN_PATADDINFO s with (nolock) on a.REFNO=s.REFNO inner join MASTERHOSPITAL c  with (nolock) on a.HOSPCODE=c.HOSPCODE inner join OP_CGHS_PREAUTH_VALID v  with (nolock) on v.REFNO=a.REFNO WHERE   v.HID=a.HISTORYID AND tpacode=? " + condition + " " + dateSearchCommand + ") xy where xy.refno is not null  order by xy.refno desc,historyid asc ";
            }
            cmd = new OleDbCommand(commonquery, conn);
            cmd.Parameters.AddWithValue("ventitycode", entitycode);

            if (ddlhospcode.Trim().Length > 2)
            {
                cmd.Parameters.AddWithValue("@hospcode", ddlhospcode.ToString());
            }
            if (ddlstatus.Trim().Length > 3)
            {
                cmd.Parameters.AddWithValue("@status", ddlstatus.ToString());
            }
            if (ddlzone.Trim().Length > 3)
            {
                cmd.Parameters.AddWithValue("@tpazone", ddlzone.ToString());
            }
            if (tatddl.Trim().Length > 3)
            {
                cmd.Parameters.AddWithValue("vstr1", str1);
                cmd.Parameters.AddWithValue("vstr2", str2);
            }
            if (querypendddl.Trim().Length > 3)
            {
                cmd.Parameters.AddWithValue("vstrQP1", strQP1);
                cmd.Parameters.AddWithValue("vstrQP2", strQP2);
            }

            if (districtddl.Trim().Length > 3)
            {
                cmd.Parameters.AddWithValue("@vdistrict", districtddl.ToString());
            }
            if (catecogyddl.Trim().Length > 3)
            {
                cmd.Parameters.AddWithValue("@vcategory1", catecogyddl.ToString());
                cmd.Parameters.AddWithValue("@vcategory2", catecogyddl.ToString());
                cmd.Parameters.AddWithValue("@vcategory3", catecogyddl.ToString());
                cmd.Parameters.AddWithValue("@vcategory4", catecogyddl.ToString());
                cmd.Parameters.AddWithValue("@vcategory6", catecogyddl.ToString());
            }

            if ((fromdate.Trim().Length == 10) && (todate.Trim().Length == 10))
            {
                if (timetype == "BT")
                {
                    cmd.Parameters.AddWithValue("@fromparam", fromdate.ToString());
                    cmd.Parameters.AddWithValue("@tillparam", todate.ToString());
                    cmd.Parameters.AddWithValue("@fromparam", fromdate.ToString());
                    cmd.Parameters.AddWithValue("@tillparam", todate.ToString());
                }
                else
                {
                    cmd.Parameters.AddWithValue("@fromparam", fromdate.ToString());
                    cmd.Parameters.AddWithValue("@tillparam", todate.ToString());
                }
            }
            da = new OleDbDataAdapter(cmd);
            cmd.CommandTimeout = 300;
            da.Fill(dt);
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
            if (da != null)
            {
                da.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable getDefaultHistoryMISReport(string entitycode)
    {
        string sql = "";
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            //sql = "select a.refno,historyid,pr_name,pr_sex,hospname,pr_tpa,' ' tpazone,DATETIME,TO_CHAR(TO_DATE(datetime,'MM/dd/YYYY HH12:MI:SS AM'),'dd/MM/YYYY HH12:MI:SS AM') DATETIME1,AUTHORIZEDTIME ,TO_CHAR(TO_DATE(AUTHORIZEDTIME,'MM/dd/YYYY HH12:MI:SS AM'),'dd/MM/YYYY HH12:MI:SS AM')  AUTHORIZEDTIME1,'' timediff,'' timediff1,preauthstatus STATUS,round(treatmentcost) billamt,round(appamount)appamount,pr_poltype poltype,docspeciality,district,''Preauthamt,PKG_CATEGORY1 FROM HISTORYTABLE a,PPN_PATADDINFO b where a.refno=b.refno and a.tpacode=? and TO_DATE(datetime,'MM/dd/yyyy HH12:MI:SSAM') between trunc(sysdate-1) and trunc(sysdate) order by a.refno desc,historyid asc";
            //sql = "SELECT a.refno,historyid,pr_name,pr_sex,hospname,pr_tpa,' ' TPAZONE,DATETIME1,cast(DATETIME1 as datetime) DATETIME1,AUTHORIZEDTIME,cast(AUTHORIZEDTIME as datetime) AUTHORIZEDTIME1,''timediff,'' timediff1,preauthstatus STATUS,treatmentcost billamt,ROUND(appamount,0)appamount,pr_poltype poltype,docspeciality,district,''Preauthamt,PKG_CATEGORY1 FROM HISTORYTABLE a,PPN_PATADDINFO b WHERE a.refno=b.refno AND a.tpacode=? AND cast(DATETIME1 as datetime) BETWEEN (GETDATE()-1) AND (GETDATE()) ORDER BY a.refno DESC,historyid ASC";
            sql = "SELECT a.refno,historyid,pr_name,pr_sex,DCNAME,pr_tpa,' ' TPAZONE,DATETIME1,(CONVERT(VARCHAR(10),cast(DATETIME1 as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,cast(DATETIME1 as datetime),100),7)) DATETIME,AUTHORIZEDTIME,(CONVERT(VARCHAR(10),cast(AUTHORIZEDTIME as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,cast(AUTHORIZEDTIME as datetime),100),7)) AUTHORIZEDTIME1,''timediff,'' timediff1,preauthstatus STATUS,treatmentcost billamt,ROUND(appamount,0)appamount,pr_poltype poltype,''docspeciality,district,''Preauthamt,''PKG_CATEGORY1 FROM OP_HISTORYTABLE a,OP_PPN_PATADDINFO b WHERE a.refno=b.refno AND a.tpacode=? AND  CONVERT(VARCHAR,cast(DATETIME1 as datetime),103) = CONVERT(VARCHAR,(GETDATE()-1) ,103) ORDER BY a.refno DESC,historyid ASC";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("ventitycode", entitycode);
            da = new OleDbDataAdapter(cmd);
            cmd.CommandTimeout = 300;
            da.Fill(dt);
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
            if (da != null)
            {
                da.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable GenerateClaimHistoryMISReport(string entitycode, string tpaddl, string ddlhospcode, string ddlstatus, string ddlrequesttype, string ddlzone, string tatddl, string querypendddl, string districtddl, string catecogyddl, string timetype, string fromdate, string todate, string dateSearchCommand)
    {
        string condition = "";
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;
        try
        {
            dt = new DataTable();

            string str1 = "";
            string str2 = "";
            string strQP1 = "";
            string strQP2 = "";
            string commonquery = "";
            if (tatddl.Trim().Length > 3)
            {
                char[] splitter = { '-' };
                string[] arInfo1 = tatddl.Split(splitter);
                for (int x = 0; x < arInfo1.Length; x++)
                {
                    strQP1 = arInfo1[0].ToString();
                    strQP2 = arInfo1[1].ToString();
                }
            }
            if (querypendddl.Trim().Length > 3)
            {
                char[] splitter = { '-' };
                string[] arInfo1 = querypendddl.Split(splitter);
                for (int x = 0; x < arInfo1.Length; x++)
                {
                    strQP1 = arInfo1[0].ToString();
                    strQP2 = arInfo1[1].ToString();
                }
            }
            if (ddlhospcode.Trim().Length > 3)
            {
                condition += " AND ltrim(rtrim(hospcode)) =? ";
            }
            if (ddlstatus.Trim().Length > 3)
            {
                if (ddlrequesttype.Trim().Contains("Claims"))
                {
                    condition += " and  f.CLAIMSTATUS =? ";
                }
                else
                {
                    condition += " and  preauthstatus =? ";
                }
            }
            if (ddlzone.Trim().Length > 3)
            {
                condition += " AND ltrim(rtrim(TPAZONE)) =? ";
            }
            if (tatddl.Trim().Length > 3)
            {
                if (ddlrequesttype.Trim().Contains("Claims"))
                {
                    condition += " and DATEDIFF(second,claimsubtime,f.claimprotime)>=? and DATEDIFF(second,claimsubtime,f.claimprotime)<? ";
                }
                else
                {
                    condition += " and DATEDIFF(SECOND,convert(datetime,cast(AUTHORIZEDTIME as datetime),103),convert(datetime,cast(AUTHORIZEDTIME as datetime),103))>=? DATEDIFF(SECOND,convert(datetime,cast(AUTHORIZEDTIME as datetime),103),convert(datetime,cast(AUTHORIZEDTIME as datetime),103))< ? ";
                }
            }
            if (querypendddl.Trim().Length > 3)
            {
                if (ddlrequesttype.Trim().Contains("Claims"))
                {
                    condition += " and  f.CLAIMSTATUS = 'NEED MORE INFO' and DATEDIFF(SECOND,SYSDATETIME(),f.claimprotime) >= ? and DATEDIFF(SECOND,SYSDATETIME(),f.claimprotime) < ?  ";
                }
                else
                {
                    condition += " and  preauthstatus ='NEED MORE INFO' and DATEDIFF(SECOND,SYSDATETIME(),CONVERT(datetime,cast(authorizedtime as datetime),103)) >= ? and DATEDIFF(SECOND,SYSDATETIME(),CONVERT(datetime,cast(authorizedtime as datetime),103)) < ?";
                }
            }
            if (districtddl.Trim().Length > 3)
            {
                condition += " and  district =? ";
            }
            //if (catecogyddl.Trim().Length > 3)
            //{
            //    condition += " and  s.PKG_CATEGORY1 =? ";
            //}
            if (ddlrequesttype.Trim().Contains("Claims"))
            {

                //commonquery = "SELECT a.refno,historyid,pr_name,pr_sex,hospname,pr_tpa,' 'TPAZONE,f.claimsubtime DATETIME,cast(f.claimsubtime as datetime) DATETIME ,f.claimprotime AUTHORIZEDTIME,cast(f.claimprotime as datetime) AUTHORIZEDTIME1 ,' ' timediff,' ' timediff1,f.claimstatus status,ROUND(f.CLAIMAPPAMOUNT,0) appamount,pr_poltype poltype,ROUND(TOTALAPPAMOUNT,0) Preauthamt,'' billamt,docspeciality,district,''appamount,PKG_CATEGORY1 FROM PATIENTINFODETAILS a,TPADETAILS b,HOSPDETAILS c,PPN_PATADDINFO d,CLAIMSHISTORYTABLE f WHERE a.refno=b.refno AND a.refno=c.refno  AND a.refno=d.refno AND a.refno=f.refno AND f.CLAIMSTATUS<>'UNSUBMITTED' AND a.tpacode=? " + condition + " " + dateSearchCommand + " order by a.refno desc,historyid asc ";
                commonquery = "SELECT a.refno,historyid,pr_name,pr_sex,DCNAME,pr_tpa,' 'TPAZONE,f.claimsubtime DATETIME1,(CONVERT(VARCHAR(10),cast(f.CLAIMSUBTIME as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,cast(f.CLAIMSUBTIME as datetime),100),7)) DATETIME ,f.claimprotime AUTHORIZEDTIME,(CONVERT(VARCHAR(10),cast(f.CLAIMPROTIME as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,cast(f.CLAIMPROTIME as datetime),100),7)) AUTHORIZEDTIME1 ,' ' timediff,' ' timediff1,f.claimstatus status,f.CLAIM_REMARKS,ROUND(f.CLAIMAPPAMOUNT,0) appamount,pr_poltype poltype,ROUND(TOTALAPPAMOUNT,0) Preauthamt,'' billamt,district,''appamount FROM OP_PATIENTINFODETAILS a,OP_TPADETAILS b,OP_HOSPDETAILS c,OP_PPN_PATADDINFO s,OP_CLAIMSHISTORYTABLE f  WHERE a.refno=b.refno AND a.refno=c.refno  AND a.refno=s.refno AND a.refno=f.refno AND f.CLAIMSTATUS<>'UNSUBMITTED' AND a.tpacode=? " + condition + " " + dateSearchCommand + " order by a.refno desc,historyid asc ";
            }
            else
            {
                //commonquery = "select a.refno,historyid,pr_name,pr_sex,hospname,pr_tpa,' ' tpazone,DATETIME1 DATETIME,convert(datetime,cast(datetime1 as datetime),103) DATETIME, AUTHORIZEDTIME,convert(datetime,cast(AUTHORIZEDTIME as datetime),103) as AUTHORIZEDTIME1,' ' timediff,' ' timediff1,preauthstatus STATUS,treatmentcost billamt,round(appamount,0)appamount,pr_poltype poltype,docspeciality,district,''Preauthamt,PKG_CATEGORY1 FROM HISTORYTABLE a,PPN_PATADDINFO b where a.refno=b.refno and a.tpacode=? " + condition + " " + dateSearchCommand + " order by a.refno desc,historyid asc ";
                commonquery = "select a.refno,historyid,pr_name,pr_sex,DCNAME,pr_tpa,' ' tpazone,DATETIME1 DATETIME1,(CONVERT(VARCHAR(10),cast(DATETIME1 as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,cast(DATETIME1 as datetime),100),7)) DATETIME, AUTHORIZEDTIME,(CONVERT(VARCHAR(10),cast(AUTHORIZEDTIME as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,cast(AUTHORIZEDTIME as datetime),100),7)) AUTHORIZEDTIME1,' ' timediff,' ' timediff1,preauthstatus STATUS,a.remarks,treatmentcost billamt,round(appamount,0)appamount,pr_poltype poltype,district,''Preauthamt FROM op_HISTORYTABLE a,op_PPN_PATADDINFO s where a.refno=s.refno and a.tpacode=? " + condition + " " + dateSearchCommand + " order by a.refno desc,historyid asc ";

            }
            cmd = new OleDbCommand(commonquery, conn);
            cmd.Parameters.AddWithValue("ventitycode", entitycode);
            if (tpaddl.Trim().Length > 3)
            {
                cmd.Parameters.AddWithValue("@tpacode", tpaddl.ToString());
            }
            if (ddlhospcode.Trim().Length > 2)
            {
                cmd.Parameters.AddWithValue("@hospcode", ddlhospcode.ToString());
            }
            if (ddlstatus.Trim().Length > 3)
            {
                cmd.Parameters.AddWithValue("@status", ddlstatus.ToString());
            }
            if (ddlzone.Trim().Length > 3)
            {
                cmd.Parameters.AddWithValue("@tpazone", ddlzone.ToString());
            }
            if (tatddl.Trim().Length > 3)
            {
                cmd.Parameters.AddWithValue("vstr1", str1);
                cmd.Parameters.Add("vstr2", str2);
            }
            if (querypendddl.Trim().Length > 3)
            {
                cmd.Parameters.AddWithValue("vstrQP1", strQP1);
                cmd.Parameters.AddWithValue("vstrQP2", strQP2);
            }

            if (districtddl.Trim().Length > 3)
            {
                cmd.Parameters.AddWithValue("@vdistrict", districtddl.ToString());
            }
            if (catecogyddl.Trim().Length > 3)
            {
                cmd.Parameters.AddWithValue("@vcategory", catecogyddl.ToString());
            }

            if ((fromdate.Trim().Length == 10) && (todate.Trim().Length == 10))
            {
                if (timetype == "BT")
                {
                    cmd.Parameters.AddWithValue("@fromparam", fromdate.ToString());
                    cmd.Parameters.AddWithValue("@tillparam", todate.ToString());
                    cmd.Parameters.AddWithValue("@fromparam1", fromdate.ToString());
                    cmd.Parameters.AddWithValue("@tillparam1", todate.ToString());
                }
                else
                {
                    cmd.Parameters.AddWithValue("@fromparam", fromdate.ToString());
                    cmd.Parameters.AddWithValue("@tillparam", todate.ToString());
                }
            }
            da = new OleDbDataAdapter(cmd);
            cmd.CommandTimeout = 300;
            da.Fill(dt);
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
            if (da != null)
            {
                da.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }
    public void updateProcessApprover(string refno, string entitycode, string entityname, string userid, string username, string userrole)
    {
        OleDbCommand cmd = null;
        OleDbCommand cmd1 = null;
        OleDbCommand cmd2 = null;
        OleDbCommand cmd3 = null;

        try
        {


            string sql1 = "UPDATE OP_EXTENDED_CLAIMS SET APVR_AMT=NULL,APVR_AMTWORDS=NULL, APVR_STATUS=NULL, APVR_REMARKS=NULL, APVR_BY=NULL, APVR_TIME=NULL WHERE refno=? AND HID=(SELECT MAX(HID) FROM OP_EXTENDED_CLAIMS WHERE refno=?)";
            //string sql2 = "UPDATE TPADETAILS SET CLAIMAPPAMOUNT=NULL,CLAIMAPPAMTINWORDS=NULL,CLAIMRESPSTATUS=NULL,CLAIM_REMARKS=NULL,CLAIMAPPROVER=NULL,CLAIMPROTIME=NULL,CLAIMSTATUS=(SELECT (CASE WHEN b.VTIME IS NULL THEN A.HOSPCLAIMREQ ELSE 'VALIDATED' END) CLAIMSTATUS FROM CLAIMSHISTORYTABLE a LEFT OUTER JOIN CGHS_CLAIM_VALID b ON(a.REFNO=b.REFNO AND a.HISTORYID=b.HID)  WHERE a.refno=? AND a.HISTORYID=(SELECT MAX(HISTORYID) FROM CLAIMSHISTORYTABLE WHERE REFNO=?)) WHERE refno=?";
            string sql2 = "UPDATE OP_TPADETAILS SET CLAIMAPPAMOUNT=NULL,CLAIMAPPAMTINWORDS=NULL,CLAIMRESPSTATUS=NULL,CLAIM_REMARKS=NULL,CLAIMAPPROVER=NULL,CLAIMPROTIME=NULL,CLAIMSTATUS=(SELECT (CASE WHEN b.VTIME IS NULL THEN A.HOSPCLAIMREQ ELSE 'PRE-VALIDATED' END) CLAIMSTATUS FROM OP_CLAIMSHISTORYTABLE a LEFT OUTER JOIN OP_CGHS_CLAIM_VALID b ON(a.REFNO=b.REFNO AND a.HISTORYID=b.HID)  WHERE a.refno=? AND a.HISTORYID=(SELECT MAX(HISTORYID) FROM OP_CLAIMSHISTORYTABLE WHERE REFNO=?)) WHERE refno=?";
            //string sql3 = "UPDATE CLAIMSHISTORYTABLE SET CLAIMAPPAMOUNT=NULL ,CLAIMAPPAMTINWORDS=NULL,CLAIMRESPSTATUS=NULL,CLAIM_REMARKS=NULL,CLAIMAPPROVER=NULL,CLAIMPROTIME=NULL,CLAIMSTATUS =(SELECT CASE WHEN b.VTIME IS NULL THEN A.HOSPCLAIMREQ ELSE 'VALIDATED' END CLAIMSTATUS FROM CLAIMSHISTORYTABLE a LEFT OUTER JOIN CGHS_CLAIM_VALID b ON(a.REFNO=b.REFNO AND a.HISTORYID=b.HID)  WHERE a.refno=? AND a.HISTORYID=(SELECT MAX(HISTORYID) FROM CLAIMSHISTORYTABLE WHERE REFNO=?)) WHERE refno=? AND HISTORYID=(SELECT MAX(HISTORYID) FROM CLAIMSHISTORYTABLE WHERE REFNO=?)";
            string sql3 = "UPDATE OP_CLAIMSHISTORYTABLE SET CLAIMAPPAMOUNT=NULL ,CLAIMAPPAMTINWORDS=NULL,CLAIMRESPSTATUS=NULL,CLAIM_REMARKS=NULL,CLAIMAPPROVER=NULL,CLAIMPROTIME=NULL,CLAIMSTATUS =(SELECT CASE WHEN b.VTIME IS NULL THEN A.HOSPCLAIMREQ ELSE 'PRE-VALIDATED' END CLAIMSTATUS FROM OP_CLAIMSHISTORYTABLE a LEFT OUTER JOIN OP_CGHS_CLAIM_VALID b ON(a.REFNO=b.REFNO AND a.HISTORYID=b.HID)  WHERE a.refno=? AND a.HISTORYID=(SELECT MAX(HISTORYID) FROM OP_CLAIMSHISTORYTABLE WHERE REFNO=?)) WHERE refno=? AND HISTORYID=(SELECT MAX(HISTORYID) FROM OP_CLAIMSHISTORYTABLE WHERE REFNO=?)";
            string sql4 = "INSERT INTO OP_PPN_CLAIMRESETTRAIL(REFNO,ENTITYCODE,ENTITYNAME,USERID,USERNAME,USERROLE,RESETDATE,RESETTYPE) VALUES(?,?,?,?,?,?,getdate(),?)";


            cmd = new OleDbCommand(sql1, conn);
            cmd1 = new OleDbCommand(sql2, conn);
            cmd2 = new OleDbCommand(sql3, conn);
            cmd3 = new OleDbCommand(sql4, conn);

            cmd.Parameters.AddWithValue("@vrefno1", refno);
            cmd.Parameters.AddWithValue("@vrefno2", refno);

            cmd1.Parameters.AddWithValue("@vrefno1", refno);
            cmd1.Parameters.AddWithValue("@vrefno2", refno);
            cmd1.Parameters.AddWithValue("@vrefno3", refno);

            cmd2.Parameters.AddWithValue("@vrefno1", refno);
            cmd2.Parameters.AddWithValue("@vrefno2", refno);
            cmd2.Parameters.AddWithValue("@vrefno3", refno);
            cmd2.Parameters.AddWithValue("@vrefno4", refno);

            cmd3.Parameters.AddWithValue("@vREFNO", refno);
            cmd3.Parameters.AddWithValue("@vENTITYCODE", entitycode);
            cmd3.Parameters.AddWithValue("@vENTITYNAME", entityname);
            cmd3.Parameters.AddWithValue("@vUSERID", userid);
            cmd3.Parameters.AddWithValue("@vUSERNAME", username);
            cmd3.Parameters.AddWithValue("@vUSERROLE", userrole);
            cmd3.Parameters.AddWithValue("@vRESETTYPE", "APPROVER");

            conn.Open();
            cmd.ExecuteNonQuery();
            cmd1.ExecuteNonQuery();
            cmd2.ExecuteNonQuery();
            cmd3.ExecuteNonQuery();
            conn.Close();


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
            if (cmd != null) cmd.Dispose();
            if (cmd1 != null) cmd1.Dispose();
            if (cmd2 != null) cmd2.Dispose();
            if (cmd3 != null) cmd3.Dispose();
        }
    }
    public void updateCMOProcess(string refno, string entitycode, string entityname, string userid, string username, string userrole)
    {
        OleDbCommand cmd = null;
        OleDbCommand cmd1 = null;
        OleDbCommand cmd2 = null;
        OleDbCommand cmd3 = null;
        try
        {
            string sql1 = "UPDATE OP_EXTENDED_CLAIMS SET CMO_AMT=NULL,CMO_AMTWORDS=NULL, CMO_STATUS=NULL, CMO_REMARKS=NULL, CMO_BY=NULL, CMO_TIME=NULL WHERE refno=? AND HID=(SELECT MAX(HID) FROM OP_EXTENDED_CLAIMS WHERE refno=?)";
            string sql2 = "UPDATE OP_TPADETAILS SET CLAIMAPPAMOUNT=EC.APVR_AMT,CLAIMAPPAMTINWORDS=EC.APVR_AMTWORDS,CLAIMSTATUS=EC.APVR_STATUS,CLAIM_REMARKS=EC.APVR_REMARKS,CLAIMAPPROVER=EC.APVR_BY,CLAIMPROTIME=EC.APVR_TIME,CLAIMRESPSTATUS=EC.CLAIMRESPSTATUS FROM( SELECT APVR_AMT,APVR_AMTWORDS,APVR_STATUS,APVR_REMARKS,APVR_BY,APVR_TIME,APVR_STATUS  CLAIMRESPSTATUS FROM OP_EXTENDED_CLAIMS WHERE REFNO=? AND HID=(SELECT MAX(HID) FROM OP_EXTENDED_CLAIMS WHERE REFNO=?)) EC WHERE refno=?";
            string sql3 = "UPDATE OP_CLAIMSHISTORYTABLE SET CLAIMAPPAMOUNT  =EC.APVR_AMT,CLAIMAPPAMTINWORDS=EC.APVR_AMTWORDS,CLAIMSTATUS=EC.APVR_STATUS,CLAIM_REMARKS=APVR_REMARKS,CLAIMAPPROVER=EC.APVR_BY,CLAIMPROTIME=EC.APVR_TIME,CLAIMRESPSTATUS=EC.APVR_STATUS FROM(SELECT APVR_AMT,APVR_AMTWORDS,APVR_STATUS,APVR_REMARKS,APVR_BY,APVR_TIME,APVR_STATUS CLAIMRESPSTATUS FROM OP_EXTENDED_CLAIMS  WHERE REFNO=? AND HID=(SELECT MAX(HID) FROM OP_EXTENDED_CLAIMS WHERE REFNO=?))EC  WHERE refno=?";
            string sql4 = "INSERT INTO OP_PPN_CLAIMRESETTRAIL(REFNO,ENTITYCODE,ENTITYNAME,USERID,USERNAME,USERROLE,RESETDATE,RESETTYPE) VALUES(?,?,?,?,?,?,getdate(),?)";

            cmd = new OleDbCommand(sql1, conn);
            cmd1 = new OleDbCommand(sql2, conn);
            cmd2 = new OleDbCommand(sql3, conn);
            cmd3 = new OleDbCommand(sql4, conn);

            cmd.Parameters.AddWithValue("@vrefno1", refno);
            cmd.Parameters.AddWithValue("@vrefno2", refno);

            cmd1.Parameters.AddWithValue("@vrefno1", refno);
            cmd1.Parameters.AddWithValue("@vrefno2", refno);
            cmd1.Parameters.AddWithValue("@vrefno3", refno);

            cmd2.Parameters.AddWithValue("@vrefno1", refno);
            cmd2.Parameters.AddWithValue("@vrefno2", refno);
            cmd2.Parameters.AddWithValue("@vrefno3", refno);

            cmd3.Parameters.AddWithValue("@vREFNO", refno);
            cmd3.Parameters.AddWithValue("@vENTITYCODE", entitycode);
            cmd3.Parameters.AddWithValue("@vENTITYNAME", entityname);
            cmd3.Parameters.AddWithValue("@vUSERID", userid);
            cmd3.Parameters.AddWithValue("@vUSERNAME", username);
            cmd3.Parameters.AddWithValue("@vUSERROLE", userrole);
            cmd3.Parameters.AddWithValue("@vRESETTYPE", "CMO");

            conn.Open();
            cmd.ExecuteNonQuery();
            cmd1.ExecuteNonQuery();
            cmd2.ExecuteNonQuery();
            cmd3.ExecuteNonQuery();
            conn.Close();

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
            if (cmd != null) cmd.Dispose();
            if (cmd1 != null) cmd1.Dispose();
            if (cmd2 != null) cmd2.Dispose();
            if (cmd3 != null) cmd3.Dispose();
        }
    }
    public void updateClaimHeadProcess(string refno, string entitycode, string entityname, string userid, string username, string userrole)
    {
        OleDbCommand cmd = null;
        OleDbCommand cmd1 = null;
        OleDbCommand cmd2 = null;
        OleDbCommand cmd3 = null;
        try
        {

            string sql1 = "UPDATE OP_EXTENDED_CLAIMS SET CLAIMHEAD_AMT=NULL,CLAIMHEAD_AMTWORDS=NULL, CLAIMHEAD_STATUS=NULL, CLAIMHEAD_REMARKS=NULL, CLAIMHEAD_BY=NULL, CLAIMHEAD_TIME=NULL WHERE refno=? AND HID=(SELECT MAX(HID) FROM OP_EXTENDED_CLAIMS WHERE refno=?)";
            string sql2 = @"  UPDATE OP_TPADETAILS SET CLAIMAPPAMOUNT=EC.APPAMT,CLAIMAPPAMTINWORDS =EC.AMTWORDS ,CLAIMSTATUS =EC.CLAIMSTATUS 
                          ,CLAIM_REMARKS=EC.CLAIMREMARKS,CLAIMAPPROVER =EC.APPROVEDBY ,CLAIMPROTIME =EC.CLAIMPROTIME,CLAIMRESPSTATUS =EC.CLAIMRESPSTATUS
                          FROM ( SELECT APPAMT ,AMTWORDS,CLAIMSTATUS,CLAIMREMARKS,APPROVEDBY,CLAIMPROTIME,ISNULL(SUBSTRING(CLAIMSTATUS,0,(CHARINDEX('-',CLAIMSTATUS))),CLAIMSTATUS) CLAIMRESPSTATUS 
                          FROM (SELECT 
                          (CASE WHEN CMO_STATUS IS NULL THEN APVR_AMT ELSE CMO_AMT END) APPAMT,(CASE WHEN CMO_STATUS IS NULL THEN APVR_AMTWORDS ELSE CMO_AMTWORDS END) AMTWORDS
                          ,(CASE WHEN CMO_STATUS IS NULL THEN APVR_STATUS ELSE CMO_STATUS END) CLAIMSTATUS,(CASE WHEN CMO_STATUS IS NULL THEN APVR_REMARKS ELSE CMO_REMARKS END) CLAIMREMARKS
                          ,(CASE WHEN CMO_STATUS IS NULL THEN APVR_BY ELSE CMO_BY END) APPROVEDBY,(CASE WHEN CMO_STATUS IS NULL THEN APVR_TIME ELSE CMO_TIME END) CLAIMPROTIME 
                          FROM OP_EXTENDED_CLAIMS WHERE REFNO=? AND HID=(SELECT MAX(HID) FROM OP_EXTENDED_CLAIMS WHERE REFNO=?)) A) EC WHERE refno=? ";
            string sql3 = @"UPDATE OP_CLAIMSHISTORYTABLE SET CLAIMAPPAMOUNT = EX.APPAMT,CLAIMAPPAMTINWORDS  = EX.AMTWORDS ,CLAIMSTATUS = EX.CLAIMSTATUS
                            ,CLAIM_REMARKS = EX.CLAIMREMARKS ,CLAIMAPPROVER = EX.APPROVEDBY ,CLAIMPROTIME= EX.CLAIMPROTIME,CLAIMRESPSTATUS= EX.CLAIMRESPSTATUS 
                            FROM ( SELECT APPAMT,AMTWORDS ,CLAIMSTATUS,CLAIMREMARKS,APPROVEDBY,CLAIMPROTIME,ISNULL(SUBSTRING(CLAIMSTATUS,0,(CHARINDEX('-',CLAIMSTATUS))),CLAIMSTATUS) CLAIMRESPSTATUS 
                            FROM(SELECT(CASE WHEN CMO_STATUS IS NULL THEN APVR_AMT ELSE CMO_AMT END) APPAMT,(CASE WHEN CMO_STATUS IS NULL THEN APVR_AMTWORDS ELSE CMO_AMTWORDS END) AMTWORDS,
                            (CASE WHEN CMO_STATUS IS NULL THEN APVR_STATUS ELSE CMO_STATUS END) CLAIMSTATUS,(CASE WHEN CMO_STATUS IS NULL THEN APVR_REMARKS ELSE CMO_REMARKS END) CLAIMREMARKS,
                            (CASE WHEN CMO_STATUS IS NULL THEN APVR_BY ELSE CMO_BY END) APPROVEDBY,(CASE WHEN CMO_STATUS IS NULL THEN APVR_TIME ELSE CMO_TIME END) CLAIMPROTIME 
                            FROM OP_EXTENDED_CLAIMS WHERE REFNO=? AND HID=(SELECT MAX(HID) FROM OP_EXTENDED_CLAIMS WHERE REFNO=?))A) EX WHERE refno=?";
            string sql4 = "INSERT INTO OP_PPN_CLAIMRESETTRAIL(REFNO,ENTITYCODE,ENTITYNAME,USERID,USERNAME,USERROLE,RESETDATE,RESETTYPE) VALUES(?,?,?,?,?,?,getdate(),?)";

            cmd = new OleDbCommand(sql1, conn);
            cmd1 = new OleDbCommand(sql2, conn);
            cmd2 = new OleDbCommand(sql3, conn);
            cmd3 = new OleDbCommand(sql4, conn);

            cmd.Parameters.AddWithValue("@vrefno1", refno);
            cmd.Parameters.AddWithValue("@vrefno2", refno);

            cmd1.Parameters.AddWithValue("@vrefno1", refno);
            cmd1.Parameters.AddWithValue("@vrefno2", refno);
            cmd1.Parameters.AddWithValue("@vrefno3", refno);

            cmd2.Parameters.AddWithValue("@vrefno1", refno);
            cmd2.Parameters.AddWithValue("@vrefno2", refno);
            cmd2.Parameters.AddWithValue("@vrefno3", refno);

            cmd3.Parameters.AddWithValue("@vREFNO", refno);
            cmd3.Parameters.AddWithValue("@vENTITYCODE", entitycode);
            cmd3.Parameters.AddWithValue("@vENTITYNAME", entityname);
            cmd3.Parameters.AddWithValue("@vUSERID", userid);
            cmd3.Parameters.AddWithValue("@vUSERNAME", username);
            cmd3.Parameters.AddWithValue("@vUSERROLE", userrole);
            cmd3.Parameters.AddWithValue("@vRESETTYPE", "CLAIMS HEAD");


            conn.Open();
            cmd.ExecuteNonQuery();
            cmd1.ExecuteNonQuery();
            cmd2.ExecuteNonQuery();
            cmd3.ExecuteNonQuery();
            conn.Close();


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
            if (cmd != null) cmd.Dispose();
            if (cmd1 != null) cmd1.Dispose();
            if (cmd2 != null) cmd2.Dispose();
            if (cmd3 != null) cmd3.Dispose();
        }
    }

    public void updateValidatorProcess(string refno, string entitycode, string entityname, string userid, string username, string userrole)
    {
        OleDbCommand cmd = null;
        OleDbCommand cmd1 = null;
        OleDbCommand cmd2 = null;
        OleDbCommand cmd3 = null;
        try
        {
            string sql1 = "UPDATE OP_CGHS_CLAIM_VALID SET VID=null,VTIME=null,VREMARKS=null,FILE1=null,FILE2=null,FILEREMARKS1=null,FILEREMARKS2=null WHERE refno=? AND HID=(SELECT MAX(HID) FROM OP_CGHS_CLAIM_VALID WHERE refno=?)";
            string sql2 = "UPDATE OP_TPADETAILS SET CLAIMSTATUS=(SELECT HOSPCLAIMREQ FROM OP_CLAIMSHISTORYTABLE WHERE refno=? AND HISTORYID=(SELECT MAX(HISTORYID) FROM OP_CLAIMSHISTORYTABLE WHERE REFNO=?))  WHERE REFNO=?";
            string sql3 = "UPDATE OP_CLAIMSHISTORYTABLE SET CLAIMSTATUS=(SELECT HOSPCLAIMREQ FROM OP_CLAIMSHISTORYTABLE WHERE refno=? AND HISTORYID=(SELECT MAX(HISTORYID) FROM OP_CLAIMSHISTORYTABLE WHERE REFNO=?)) WHERE refno=? AND HISTORYID=(SELECT MAX(HISTORYID) FROM OP_CLAIMSHISTORYTABLE WHERE REFNO=?)";
            string sql4 = "INSERT INTO OP_PPN_CLAIMRESETTRAIL(REFNO,ENTITYCODE,ENTITYNAME,USERID,USERNAME,USERROLE,RESETDATE,RESETTYPE) VALUES(?,?,?,?,?,?,getdate(),?)";

            cmd = new OleDbCommand(sql1, conn);
            cmd1 = new OleDbCommand(sql2, conn);
            cmd2 = new OleDbCommand(sql3, conn);
            cmd3 = new OleDbCommand(sql4, conn);

            cmd.Parameters.AddWithValue("@vrefno1", refno);
            cmd.Parameters.AddWithValue("@vrefno2", refno);

            cmd1.Parameters.AddWithValue("@vrefno1", refno);
            cmd1.Parameters.AddWithValue("@vrefno2", refno);
            cmd1.Parameters.AddWithValue("@vrefno3", refno);

            cmd2.Parameters.AddWithValue("@vrefno1", refno);
            cmd2.Parameters.AddWithValue("@vrefno2", refno);
            cmd2.Parameters.AddWithValue("@vrefno3", refno);
            cmd2.Parameters.AddWithValue("@vrefno4", refno);

            cmd3.Parameters.AddWithValue("@vREFNO", refno);
            cmd3.Parameters.AddWithValue("@vENTITYCODE", entitycode);
            cmd3.Parameters.AddWithValue("@vENTITYNAME", entityname);
            cmd3.Parameters.AddWithValue("@vUSERID", userid);
            cmd3.Parameters.AddWithValue("@vUSERNAME", username);
            cmd3.Parameters.AddWithValue("@vUSERROLE", userrole);
            cmd3.Parameters.AddWithValue("@vRESETTYPE", "VALIDATOR");

            conn.Open();
            cmd.ExecuteNonQuery();
            cmd1.ExecuteNonQuery();
            cmd2.ExecuteNonQuery();
            cmd3.ExecuteNonQuery();
            conn.Close();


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
            if (cmd != null) cmd.Dispose();
            if (cmd1 != null) cmd1.Dispose();
            if (cmd2 != null) cmd2.Dispose();
            if (cmd3 != null) cmd3.Dispose();
        }
    }

    public DataTable validateRefNo(string refno, string payercode, string entitytype)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataTable dt = null;
        try
        {
            string sql = "SELECT a.REFNO,PR_NAME,APVR_STATUS,CMO_STATUS,CLAIMHEAD_STATUS FROM OP_PATIENTINFODETAILS a,OP_EXTENDED_CLAIMS b WHERE a.refno=b.refno AND a.refno=? AND b.HID=(SELECT MAX(HID) FROM OP_EXTENDED_CLAIMS WHERE refno=?) ";
            if (entitytype != "HS")
            {
                sql += " AND a.TPACODE=?";
            }
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vrefno1", refno);
            cmd.Parameters.AddWithValue("@vrefno2", refno);
            if (entitytype != "HS")
            {
                cmd.Parameters.AddWithValue("@vTPACODE", payercode);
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
            if (cmd != null) cmd.Dispose();
            if (adpt != null) adpt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable ClaimBillAmountSearch(string refno, string entitytype, string payercode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataTable dt = null;
        try
        {
            string sql = "SELECT a.REFNO,PR_NAME,DCNAME HOSPNAME,b.BILLTOT,a.CLAIMSTATUS FROM OPCOMMONVIEW a LEFT OUTER JOIN OP_EXTENDED_CLAIMS b ON(a.refno=b.refno AND a.CLAIM_HIST_TABLE_SZ=b.HID) WHERE a.refno=?  ";
            if (entitytype != "HS")
            {
                sql += " AND TPACODE=?";
            }
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vrefno", refno);
            if (entitytype != "HS")
            {
                cmd.Parameters.AddWithValue("@vTPACODE", payercode);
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
            if (cmd != null) cmd.Dispose();
            if (adpt != null) adpt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public void UpdateClaimsBillAmount(string refno, string entitycode, string entityname, string userid, string username, string userrole, double result)
    {
        OleDbCommand cmd = null;
        OleDbCommand cmd1 = null;

        try
        {
            string sql = "UPDATE OP_EXTENDED_CLAIMS SET BILLTOT=? where REFNO=? and HID=(select MAX(cast(hid as integer)) from OP_EXTENDED_CLAIMS where REFNO=?)";
            string sql1 = "INSERT INTO OP_PPN_CLAIMRESETTRAIL(REFNO,ENTITYCODE,ENTITYNAME,USERID,USERNAME,USERROLE,RESETDATE,RESETTYPE) VALUES(?,?,?,?,?,?,getdate(),?)";
            cmd = new OleDbCommand(sql, conn);
            cmd1 = new OleDbCommand(sql1, conn);

            cmd.Parameters.AddWithValue("vBILLTOT", result);
            cmd.Parameters.AddWithValue("vrefno1", refno);
            cmd.Parameters.AddWithValue("vrefno2", refno);

            cmd1.Parameters.AddWithValue("@vREFNO", refno);
            cmd1.Parameters.AddWithValue("@vENTITYCODE", entitycode);
            cmd1.Parameters.AddWithValue("@vENTITYNAME", entityname);
            cmd1.Parameters.AddWithValue("@vUSERID", userid);
            cmd1.Parameters.AddWithValue("@vUSERNAME", username);
            cmd1.Parameters.AddWithValue("@vUSERROLE", userrole);
            cmd1.Parameters.AddWithValue("@vRESETTYPE", "CLAIM BILL AMOUNT");

            conn.Open();
            cmd.ExecuteNonQuery();
            cmd1.ExecuteNonQuery();
            conn.Close();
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
            if (cmd != null) cmd.Dispose();
            if (cmd1 != null) cmd1.Dispose();
        }
    }

    public DataTable FillResetGridView(string entitytype, string dateQuery, string fromdate, string payercode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            string query_main = " SELECT REFNO,ENTITYCODE,ENTITYNAME,USERID,USERNAME,USERROLE,RESETDATE,(convert(varchar(10),RESETDATE,103) +' '+ RIGHT(convert(varchar, RESETDATE,100),7)) RESETDATE1,RESETTYPE  FROM OP_PPN_CLAIMRESETTRAIL  where USERID is not null " + dateQuery + "  ";
            if (entitytype != "HS")
            {
                query_main += " AND ENTITYCODE=? ";
            }
            query_main = query_main + " order by RESETDATE desc ";
            cmd = new OleDbCommand(query_main, conn);
            if ((fromdate.Length == 10) && (fromdate.Contains("/")))
            {
                cmd.Parameters.AddWithValue("@fromdate", fromdate);
            }
            if (entitytype != "HS")
            {
                cmd.Parameters.AddWithValue("@vTPACODE", payercode);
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

    public DataTable ClaimsResetTrail(string userid)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;

        try
        {
            string sql = " SELECT RESETDATE RESETDATE1,(convert(varchar(10),RESETDATE,103) +' '+ RIGHT(convert(varchar, RESETDATE,100),7)) RESETDATE,REFNO,RESETTYPE FROM OP_PPN_CLAIMRESETTRAIL where USERID is not null and USERID=? order by RESETDATE1 DESC ";
            dt = new DataTable();
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@useridparam", userid);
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

    public DataTable GetClaimsInbox(string entitycode, string userrole, string btnType, string caseType, string tpaZone, string hospCode, string status, string category, string subcategory, string inwardType, string rtpcrType, string ddlTpaName)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;

        try
        {
            int noOfDays = 30;
            string mode = btnType.Length > 3 ? btnType.ToLower() : "unprocessed";

            cmd = new SqlCommand("USP_OP_CLAIMS_INBOX", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@EntityCode", entitycode);
            cmd.Parameters.AddWithValue("@UserRole", userrole.ToLower());
            cmd.Parameters.AddWithValue("@Mode", mode);
            cmd.Parameters.AddWithValue("@NoOfDays", noOfDays);
            cmd.Parameters.AddWithValue("@CaseType", caseType.ToLower());

            if (tpaZone.Length > 3)
            {
                cmd.Parameters.AddWithValue("@TpaZone", tpaZone);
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

            if (status.Length > 3)
            {
                cmd.Parameters.AddWithValue("@ClaimStatus", status);
            }
            else
            {
                cmd.Parameters.AddWithValue("@ClaimStatus", DBNull.Value);
            }

            if (category.Length > 3)
            {
                cmd.Parameters.AddWithValue("@Category", category);
            }
            else
            {
                cmd.Parameters.AddWithValue("@Category", DBNull.Value);
            }

            if (subcategory.Length > 3)
            {
                cmd.Parameters.AddWithValue("@SubCategory", subcategory);
            }
            else
            {
                cmd.Parameters.AddWithValue("@SubCategory", DBNull.Value);
            }
            if (ddlTpaName.Length > 2)
            {
                cmd.Parameters.AddWithValue("@TpaName", ddlTpaName);
            }
            else
            {
                cmd.Parameters.AddWithValue("@TpaName", DBNull.Value);
            }
            cmd.Parameters.AddWithValue("@inwardType", inwardType);
            cmd.Parameters.AddWithValue("@rtpcrType", rtpcrType);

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

    public DataTable GetClaimsInboxSearch(string entitycode, string userrole, string caseType, string refno, string name, string urnno, string cardno, string tpaZone, string hospCode, string status, string category, string subcategory, string inwardType, string rtpcrType,string ddlTpaName)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;
        try
        {
            cmd = new SqlCommand("USP_OP_CLAIMS_INBOX_SEARCH", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@EntityCode", entitycode);
            cmd.Parameters.AddWithValue("@UserRole", userrole);
            cmd.Parameters.AddWithValue("@CaseType", caseType.ToLower());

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

            if (urnno.Length > 2)
            {
                cmd.Parameters.AddWithValue("@UrnNo", urnno);
            }
            else
            {
                cmd.Parameters.AddWithValue("@UrnNo", DBNull.Value);
            }

            if (cardno.Length > 2)
            {
                cmd.Parameters.AddWithValue("@CardNo", cardno);
            }
            else
            {
                cmd.Parameters.AddWithValue("@CardNo", DBNull.Value);
            }

            if (tpaZone.Length > 3)
            {
                cmd.Parameters.AddWithValue("@TpaZone", tpaZone);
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

            if (status.Length > 3)
            {
                cmd.Parameters.AddWithValue("@ClaimStatus", status);
            }
            else
            {
                cmd.Parameters.AddWithValue("@ClaimStatus", DBNull.Value);
            }

            if (category.Length > 3)
            {
                cmd.Parameters.AddWithValue("@Category", category);
            }
            else
            {
                cmd.Parameters.AddWithValue("@Category", DBNull.Value);
            }

            if (subcategory.Length > 3)
            {
                cmd.Parameters.AddWithValue("@SubCategory", subcategory);
            }
            else
            {
                cmd.Parameters.AddWithValue("@SubCategory", DBNull.Value);
            }
            if (ddlTpaName.Length > 2)
            {
                cmd.Parameters.AddWithValue("@TpaName", ddlTpaName);
            }
            else
            {
                cmd.Parameters.AddWithValue("@TpaName", DBNull.Value);
            }
            cmd.Parameters.AddWithValue("@inwardType", inwardType);
            cmd.Parameters.AddWithValue("@rtpcrType", rtpcrType);
            cmd.Parameters.AddWithValue("@NoOfDays", "10");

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

     public DataTable GetClaimsInbox_Hospital(string hospCode, string userrole, string btnType, string tpaCode, string refNo, string patientName, string urnno, string cardno, string claimStatus, string inwardType, string rtpcrType,string ddlTpaName)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;

        try
        {
            int noOfDays = 30;
            string mode = btnType.Length > 3 ? btnType.ToLower() : "pageload";

            cmd = new SqlCommand("USP_OP_CLAIMS_INBOX_HOSPITAL", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@HospCode", hospCode);
            cmd.Parameters.AddWithValue("@UserRole", userrole.ToLower());
            cmd.Parameters.AddWithValue("@Mode", mode);
            cmd.Parameters.AddWithValue("@NoOfDays", noOfDays);

            if (tpaCode.Length > 3)
            {
                cmd.Parameters.AddWithValue("@TpaCode", tpaCode);
            }
            else
            {
                cmd.Parameters.AddWithValue("@TpaCode", DBNull.Value);
            }

            if (refNo.Length > 3)
            {
                cmd.Parameters.AddWithValue("@RefNo", refNo);
            }
            else
            {
                cmd.Parameters.AddWithValue("@RefNo", DBNull.Value);
            }

            if (patientName.Length > 2)
            {
                cmd.Parameters.AddWithValue("@PatientName", patientName);
            }
            else
            {
                cmd.Parameters.AddWithValue("@PatientName", DBNull.Value);
            }

            if (urnno.Length > 2)
            {
                cmd.Parameters.AddWithValue("@UrnNo", urnno);
            }
            else
            {
                cmd.Parameters.AddWithValue("@UrnNo", DBNull.Value);
            }

            if (cardno.Length > 2)
            {
                cmd.Parameters.AddWithValue("@CardNo", cardno);
            }
            else
            {
                cmd.Parameters.AddWithValue("@CardNo", DBNull.Value);
            }

            if (claimStatus.Length > 3)
            {
                cmd.Parameters.AddWithValue("@ClaimStatus", claimStatus);
            }
            else
            {
                cmd.Parameters.AddWithValue("@ClaimStatus", DBNull.Value);
            }
            if (ddlTpaName.Length > 2)
            {
                cmd.Parameters.AddWithValue("@TpaName", ddlTpaName);
            }
            else
            {
                cmd.Parameters.AddWithValue("@TpaName", DBNull.Value);
            }
            cmd.Parameters.AddWithValue("@inwardType", inwardType);
            cmd.Parameters.AddWithValue("@rtpcrType", rtpcrType);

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
}
