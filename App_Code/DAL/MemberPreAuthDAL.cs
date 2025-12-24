using System;
using System.Data;
using System.Data.OleDb;
using System.Configuration;
using System.Data.SqlClient;

public class MemberPreAuthDAL
{ 
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    SqlConnection conn1 = new SqlConnection(ConfigurationManager.ConnectionStrings["sqlConn2"].ConnectionString);
    double dblVal = 0;    
    #endregion

    #region CONSTRUCTOR
	public MemberPreAuthDAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS
    public DataTable SearchPreAuth(string entitycode, string userName, string tpaZone, string ddlTpaZoneStr, string ddlTpaStr, string searchQuery,string status, string category, string subcategory)
    {
        DataTable globalDataTable = new DataTable();
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        try
        {
            string commonquery = @"SELECT (case  when c.TPARESPONSE  IS  null then CONVERT(varchar(6),DATEDIFF(second,datetime_new,GETDATE())/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,datetime_new,GETDATE()) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,datetime_new,GETDATE()) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,datetime_new,GETDATE()) % 60), 2) else ' ' end)AGING
                                ,a.refno,a.PR_NAME,a.PR_CORP,a.TPAZONE,d.HOSPNAME,d.HIST_TABLE_SIZE,c.PREAUTHSTATUS status, Convert(varchar(23),datetime_new,113)Adate,TOTALAPPAMOUNT,mailstatus,lastpostedby,c.HOSPCODE,datetime_new,(CASE WHEN b.VREMARKS IS NULL THEN NULL ELSE SUBSTRING(b.VREMARKS,0,20)+'...' END) VREMARKS,d.PACKAGE_PRO,p.PKG_CATEGORY,c.TPARESPONSE 
                                ,CONVERT(varchar(6),DATEDIFF(second,d.FirstPreAuthSubmit,GETDATE())/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,d.FirstPreAuthSubmit,GETDATE()) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,d.FirstPreAuthSubmit,GETDATE()) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,d.FirstPreAuthSubmit,GETDATE()) % 60), 2) TOTAGING 
                                ,a.pr_polno pr_polno,c.AUTHORIZEDTIME_NEW,convert(varchar(10),convert(date, c.AUTHORIZEDTIME_NEW,101),103)+' '+RIGHT(convert(varchar, convert(datetime, c.AUTHORIZEDTIME_NEW,101),100),7)processtime, e.INT_MSG_LASTPOSTEDBY,e.INT_MSG_STATUS, isnull((select Total_Count from UrnCountDetails u where u.ENTITYCODE= a.TPACODE and u.URN_No=a.PR_TPAID),0) urnCount  FROM TPADETAILS c inner join MASTERHOSPITAL h on h.HOSPCODE=c.HOSPCODE, PATIENTINFODETAILS a,HOSPDETAILS d LEFT OUTER JOIN CGHS_PREAUTH_VALID b ON (d.REFNO=b.REFNO AND d.HIST_TABLE_SIZE=b.HID) LEFT OUTER JOIN PACKAGE_SPECIALITY p ON (d.PACKAGE_PRO=p.PROCEDURECODE AND p.ENTITYCODE=? ) left outer join PPN_PATADDINFO e on (d.REFNO= e.refno) 
                                WHERE a.refno=c.refno AND a.refno=d.refno AND a.tpacode=? AND a.refno IS NOT NULL ";

            if (tpaZone == ddlTpaZoneStr && tpaZone.Length>0)
            {
                commonquery = commonquery + " AND a.TPAZONE=? ";
            }
            if (userName.Trim().Length > 2)
            {
                commonquery = commonquery + " and(UPPER(a.pr_name) LIKE '%'+?+'%' OR UPPER(a.refno) LIKE '%'+?+'%' OR UPPER(a.pr_polno) LIKE '%'+?+'%' OR UPPER(a.pr_tpaid) LIKE ? + '%' ) ";
            }
            if (ddlTpaStr.Length > 0)
            {
                commonquery = commonquery + " and c.hospcode =? ";
            }
            if (status.Length > 3)
            {
                commonquery = commonquery + " and c.PREAUTHSTATUS =? ";
            }
            if (category.Length > 3)
            {
                commonquery = commonquery + " and p.PKG_CATEGORY =? ";
            }
 			if (subcategory.Length > 3)
            {
                commonquery = commonquery + " and p.SPECIALITY=? ";
            }

            commonquery = commonquery + searchQuery + " Order By datetime_new desc";
            cmd = new OleDbCommand(commonquery, conn);
            cmd.Parameters.AddWithValue("@ventitycode", entitycode);
            cmd.Parameters.AddWithValue("@ventitycode", entitycode);

            if (tpaZone == ddlTpaZoneStr && tpaZone.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vTPAZONE", tpaZone);
            }
            if (userName.Length > 2)
            {
                cmd.Parameters.AddWithValue("@vuserName", userName);
                cmd.Parameters.AddWithValue("@vrefno", userName);
                cmd.Parameters.AddWithValue("@pr_polno", userName);
                cmd.Parameters.AddWithValue("@pr_tpaid", userName);
            }
            if (ddlTpaStr.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vhospcode", ddlTpaStr);
            }
            if (status.Length > 3)
            {
                cmd.Parameters.AddWithValue("@vstatus", status);
            }
            if (category.Length > 3)
            {
                cmd.Parameters.AddWithValue("@vcategory", category);
            }
			if (subcategory.Length > 3)
            {
                cmd.Parameters.AddWithValue("@vsubcategory", subcategory);
            }
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(globalDataTable);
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
        return globalDataTable;
    }

    public DataTable GetTPAHospitalPatientDetails(string entitycode, string tpaZone, string userrole, bool isvalREnable, bool IsSeniorValidatorRoleEnable, string selectQuery, string searchQuery,string status,string category, string subcategory)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;
        
        try
        {
            string query_main = "";
            if (isvalREnable)
            {
                if (IsSeniorValidatorRoleEnable == true)
                {
                    if (userrole.Equals("Senior Validator"))
                    {
                        //changes done by Nithya on 26/5/2014 - aging
                        query_main = @"SELECT (case  when c.TPARESPONSE  IS  null then CONVERT(varchar(6),DATEDIFF(second,datetime_new,GETDATE())/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,datetime_new,GETDATE()) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,datetime_new,GETDATE()) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,datetime_new,GETDATE()) % 60), 2) else (CONVERT(varchar(6),DATEDIFF(second,datetime_new,c.AUTHORIZEDTIME_NEW)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,datetime_new,c.AUTHORIZEDTIME_NEW) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,datetime_new,c.AUTHORIZEDTIME_NEW) % 86400)%3600) / 60), 2) 	+ ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,datetime_new,c.AUTHORIZEDTIME_NEW) % 60), 2) ) end)AGING,
                                    a.tpacode, a.refno,a.PR_NAME,a.PR_CORP,a.TPAZONE,d.HOSPNAME,d.HIST_TABLE_SIZE,c.PREAUTHSTATUS status,convert(varchar(10),convert(date, datetime_new,101),103)+' '+RIGHT(convert(varchar, convert(datetime, datetime_new,101),100),7)Adate,
                                    FLOOR(TOTALAPPAMOUNT)TOTALAPPAMOUNT,mailstatus,lastpostedby,c.HOSPCODE,datetime_new,(CASE WHEN b.VREMARKS IS NULL THEN NULL ELSE SUBSTRING(b.VREMARKS,0,20)+'...' END) VREMARKS ,d.PACKAGE_PRO,p.PKG_CATEGORY ,c.TPARESPONSE
                                    ,CONVERT(varchar(6),DATEDIFF(second,d.FirstPreAuthSubmit,GETDATE())/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,d.FirstPreAuthSubmit,GETDATE()) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,d.FirstPreAuthSubmit,GETDATE()) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,d.FirstPreAuthSubmit,GETDATE()) % 60), 2) TOTAGING 
                                    ,a.pr_polno pr_polno,c.AUTHORIZEDTIME_NEW,convert(varchar(10),convert(date, c.AUTHORIZEDTIME_NEW,101),103)+' '+RIGHT(convert(varchar, convert(datetime, c.AUTHORIZEDTIME_NEW,101),100),7)processtime , e.INT_MSG_LASTPOSTEDBY,e.INT_MSG_STATUS, isnull((select Total_Count from UrnCountDetails u where u.ENTITYCODE= a.TPACODE and u.URN_No=a.PR_TPAID),0) urnCount FROM TPADETAILS c, PATIENTINFODETAILS a,HOSPDETAILS d LEFT OUTER JOIN CGHS_PREAUTH_VALID b ON (d.REFNO=b.REFNO AND d.HIST_TABLE_SIZE=b.HID) 
                                    LEFT OUTER JOIN PACKAGE_SPECIALITY p ON (d.PACKAGE_PRO=p.PROCEDURECODE AND p.ENTITYCODE=? )
                                    left outer join PPN_PATADDINFO e on (d.REFNO= e.refno) WHERE a.refno=c.refno AND a.refno=d.refno AND a.tpacode=? ";
                    }
                    else
                    {
                        //if (!userrole.ToLower().Contains("validator"))
                        //{
                        //    selectQuery = " AND B.SE_VSTATUS='VALIDATED'Order By datetime_new asc ";
                        //}
                        //changes done by Nithya on 26/5/2014 - aging
                        query_main = @"SELECT (case  when c.TPARESPONSE  IS  null then CONVERT(varchar(6),DATEDIFF(second,datetime_new,GETDATE())/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,datetime_new,GETDATE()) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,datetime_new,GETDATE()) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,datetime_new,GETDATE()) % 60), 2) else (CONVERT(varchar(6),DATEDIFF(second,datetime_new,c.AUTHORIZEDTIME_NEW)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,datetime_new,c.AUTHORIZEDTIME_NEW) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,datetime_new,c.AUTHORIZEDTIME_NEW) % 86400)%3600) / 60), 2) 	+ ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,datetime_new,c.AUTHORIZEDTIME_NEW) % 60), 2) ) end)AGING, 
                                a.refno,a.PR_NAME,a.PR_CORP,a.TPAZONE,d.HOSPNAME,d.HIST_TABLE_SIZE,c.PREAUTHSTATUS status, convert(varchar(10),convert(date, datetime_new,101),103)+' '+RIGHT(convert(varchar, convert(datetime, datetime_new,101),100),7)Adate,
                                FLOOR(TOTALAPPAMOUNT)TOTALAPPAMOUNT,mailstatus,lastpostedby,c.HOSPCODE,datetime_new,(CASE WHEN b.VREMARKS IS NULL THEN NULL ELSE SUBSTRING(b.VREMARKS,0,20)+'...' END) VREMARKS,d.PACKAGE_PRO,p.PKG_CATEGORY,c.TPARESPONSE  
                                ,CONVERT(varchar(6),DATEDIFF(second,d.FirstPreAuthSubmit,GETDATE())/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,d.FirstPreAuthSubmit,GETDATE()) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,d.FirstPreAuthSubmit,GETDATE()) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,d.FirstPreAuthSubmit,GETDATE()) % 60), 2) TOTAGING
                                ,a.pr_polno pr_polno ,c.AUTHORIZEDTIME_NEW,convert(varchar(10),convert(date, c.AUTHORIZEDTIME_NEW,101),103)+' '+RIGHT(convert(varchar, convert(datetime, c.AUTHORIZEDTIME_NEW,101),100),7)processtime , e.INT_MSG_LASTPOSTEDBY,e.INT_MSG_STATUS, isnull((select Total_Count from UrnCountDetails u where u.ENTITYCODE= a.TPACODE and u.URN_No=a.PR_TPAID),0) urnCount FROM TPADETAILS c, PATIENTINFODETAILS a,HOSPDETAILS d LEFT OUTER JOIN CGHS_PREAUTH_VALID b ON (d.REFNO=b.REFNO AND d.HIST_TABLE_SIZE=b.HID) 
                                LEFT OUTER JOIN PACKAGE_SPECIALITY p ON (d.PACKAGE_PRO=p.PROCEDURECODE AND p.ENTITYCODE=? ) left outer join PPN_PATADDINFO e on (d.REFNO= e.refno) 
                                 WHERE a.refno=c.refno AND a.refno=d.refno AND a.tpacode=? ";
                    }
                }
                else if (userrole.ToLower().Contains("validator"))
                {
                    //query_main = "SELECT ROUND(convert(float,(GETDATE()-datetime_new),103) *24,1) AGING,a.tpacode, a.refno,pr_name,pr_corp,TPAZONE,hospname,preauthstatus status,convert(varchar(10),convert(date, datetime_new,101),103)+' '+RIGHT(convert(varchar, convert(datetime, datetime_new,101),100),7)Adate,FLOOR(TOTALAPPAMOUNT)TOTALAPPAMOUNT,mailstatus,lastpostedby,hospcode,datetime_new,(CASE WHEN b.VREMARKS IS NULL THEN NULL ELSE SUBSTRING(b.VREMARKS,0,20)+'...' END) VREMARKS ,PACKAGE_PRO,p.PKG_CATEGORY FROM TPADETAILS c, PATIENTINFODETAILS a,HOSPDETAILS d LEFT OUTER JOIN CGHS_PREAUTH_VALID b ON (d.REFNO=b.REFNO AND d.HIST_TABLE_SIZE=b.HID) LEFT OUTER JOIN PACKAGE_SPECIALITY p ON (d.PACKAGE_PRO=p.PROCEDURECODE AND p.ENTITYCODE=? ) WHERE a.refno=c.refno AND a.refno=d.refno AND a.tpacode=?";
                    //                    query_main = @"SELECT (case  when tparesponse  IS  null then CONVERT(varchar(6),DATEDIFF(second,datetime_new,GETDATE())/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,datetime_new,GETDATE()) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,datetime_new,GETDATE()) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,datetime_new,GETDATE()) % 60), 2) else ' ' end)AGING,
                    //                                    a.tpacode, a.refno,pr_name,pr_corp,TPAZONE,hospname,preauthstatus status,convert(varchar(10),convert(date, datetime_new,101),103)+' '+RIGHT(convert(varchar, convert(datetime, datetime_new,101),100),7)Adate,
                    //                                    FLOOR(TOTALAPPAMOUNT)TOTALAPPAMOUNT,mailstatus,lastpostedby,hospcode,datetime_new,(CASE WHEN b.VREMARKS IS NULL THEN NULL ELSE SUBSTRING(b.VREMARKS,0,20)+'...' END) VREMARKS ,PACKAGE_PRO,p.PKG_CATEGORY ,tparesponse
                    //                                    FROM TPADETAILS c, PATIENTINFODETAILS a,HOSPDETAILS d LEFT OUTER JOIN CGHS_PREAUTH_VALID b ON (d.REFNO=b.REFNO AND d.HIST_TABLE_SIZE=b.HID) LEFT OUTER JOIN PACKAGE_SPECIALITY p ON (d.PACKAGE_PRO=p.PROCEDURECODE AND p.ENTITYCODE=? ) WHERE a.refno=c.refno AND a.refno=d.refno AND a.tpacode=? ";//Updates in aging
                    //changes done by Nithya on 26/5/2014 - aging
                    query_main = @"SELECT (case  when c.TPARESPONSE  IS  null then CONVERT(varchar(6),DATEDIFF(second,datetime_new,GETDATE())/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,datetime_new,GETDATE()) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,datetime_new,GETDATE()) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,datetime_new,GETDATE()) % 60), 2) else (CONVERT(varchar(6),DATEDIFF(second,datetime_new,c.AUTHORIZEDTIME_NEW)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,datetime_new,c.AUTHORIZEDTIME_NEW) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,datetime_new,c.AUTHORIZEDTIME_NEW) % 86400)%3600) / 60), 2) 	+ ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,datetime_new,c.AUTHORIZEDTIME_NEW) % 60), 2) ) end)AGING,
                                    a.tpacode, a.refno,a.PR_NAME,a.PR_CORP,a.TPAZONE,d.HOSPNAME,d.HIST_TABLE_SIZE,c.PREAUTHSTATUS status,convert(varchar(10),convert(date, datetime_new,101),103)+' '+RIGHT(convert(varchar, convert(datetime, datetime_new,101),100),7)Adate,
                                    FLOOR(TOTALAPPAMOUNT)TOTALAPPAMOUNT,mailstatus,lastpostedby,c.HOSPCODE,datetime_new,(CASE WHEN b.VREMARKS IS NULL THEN NULL ELSE SUBSTRING(b.VREMARKS,0,20)+'...' END) VREMARKS ,d.PACKAGE_PRO,p.PKG_CATEGORY ,c.TPARESPONSE
                                    , CONVERT(varchar(6),DATEDIFF(second,d.FirstPreAuthSubmit,GETDATE())/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,d.FirstPreAuthSubmit,GETDATE()) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,d.FirstPreAuthSubmit,GETDATE()) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,d.FirstPreAuthSubmit,GETDATE()) % 60), 2) TOTAGING 
                                    ,a.pr_polno pr_polno,c.AUTHORIZEDTIME_NEW, convert(varchar(10),convert(date, c.AUTHORIZEDTIME_NEW,101),103)+' '+RIGHT(convert(varchar, convert(datetime, c.AUTHORIZEDTIME_NEW,101),100),7)processtime
                                    , e.INT_MSG_LASTPOSTEDBY,e.INT_MSG_STATUS, isnull((select Total_Count from UrnCountDetails u where u.ENTITYCODE= a.TPACODE and u.URN_No=a.PR_TPAID),0) urnCount FROM TPADETAILS c, PATIENTINFODETAILS a,HOSPDETAILS d LEFT OUTER JOIN CGHS_PREAUTH_VALID b ON (d.REFNO=b.REFNO AND d.HIST_TABLE_SIZE=b.HID) 
                                    LEFT OUTER JOIN PACKAGE_SPECIALITY p ON (d.PACKAGE_PRO=p.PROCEDURECODE AND p.ENTITYCODE=? )
                                    left outer join PPN_PATADDINFO e on (d.REFNO= e.refno) WHERE a.refno=c.refno AND a.refno=d.refno AND a.tpacode=? ";
                }
                else if (userrole.Equals("Viewer"))
                {
//                    query_main = @"SELECT (case  when c.TPARESPONSE  IS  null then CONVERT(varchar(6),DATEDIFF(second,datetime_new,GETDATE())/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,datetime_new,GETDATE()) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,datetime_new,GETDATE()) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,datetime_new,GETDATE()) % 60), 2) else ' ' end)AGING, 
//                                a.refno,a.PR_NAME,a.PR_CORP,a.TPAZONE,d.HOSPNAME,c.PREAUTHSTATUS status, convert(varchar(10),convert(date, datetime_new,101),103)+' '+RIGHT(convert(varchar, convert(datetime, datetime_new,101),100),7)Adate,
//                                FLOOR(TOTALAPPAMOUNT)TOTALAPPAMOUNT,mailstatus,lastpostedby,c.HOSPCODE,datetime_new,(CASE WHEN b.VREMARKS IS NULL THEN NULL ELSE SUBSTRING(b.VREMARKS,0,20)+'...' END) VREMARKS,d.PACKAGE_PRO,p.PKG_CATEGORY,c.TPARESPONSE  
//                                ,CONVERT(varchar(6),DATEDIFF(second,H.DATETIME1,GETDATE())/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,H.DATETIME1,GETDATE()) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,H.DATETIME1,GETDATE()) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,H.DATETIME1,GETDATE()) % 60), 2) TOTAGING
//                                ,a.pr_polno pr_polno FROM TPADETAILS c, PATIENTINFODETAILS a,HOSPDETAILS d LEFT OUTER JOIN CGHS_PREAUTH_VALID b ON (d.REFNO=b.REFNO AND d.HIST_TABLE_SIZE=b.HID) 
//                                LEFT OUTER JOIN PACKAGE_SPECIALITY p ON (d.PACKAGE_PRO=p.PROCEDURECODE AND p.ENTITYCODE=? ) left outer join HISTORYTABLE H on (d.REFNO= H.REFNO and H.HISTORYID='1')
//                                 WHERE a.refno=c.refno AND a.refno=d.refno and a.tpacode=? AND (LEN(d.CommiteAppFile)<2 or d.CommiteAppFile is null) ";

                    //changes done by Nithya on 26/5/2014 - aging
                    query_main = @"SELECT (case  when c.TPARESPONSE  IS  null then CONVERT(varchar(6),DATEDIFF(second,datetime_new,GETDATE())/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,datetime_new,GETDATE()) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,datetime_new,GETDATE()) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,datetime_new,GETDATE()) % 60), 2) else (CONVERT(varchar(6),DATEDIFF(second,datetime_new,c.AUTHORIZEDTIME_NEW)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,datetime_new,c.AUTHORIZEDTIME_NEW) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,datetime_new,c.AUTHORIZEDTIME_NEW) % 86400)%3600) / 60), 2) 	+ ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,datetime_new,c.AUTHORIZEDTIME_NEW) % 60), 2) ) end)AGING, 
                                a.refno,a.PR_NAME,a.PR_CORP,a.TPAZONE,d.HOSPNAME,d.HIST_TABLE_SIZE,c.PREAUTHSTATUS status, convert(varchar(10),convert(date, datetime_new,101),103)+' '+RIGHT(convert(varchar, convert(datetime, datetime_new,101),100),7)Adate,
                                FLOOR(TOTALAPPAMOUNT)TOTALAPPAMOUNT,mailstatus,lastpostedby,c.HOSPCODE,datetime_new,(CASE WHEN b.VREMARKS IS NULL THEN NULL ELSE SUBSTRING(b.VREMARKS,0,20)+'...' END) VREMARKS,d.PACKAGE_PRO,p.PKG_CATEGORY,c.TPARESPONSE  
                                ,CONVERT(varchar(6),DATEDIFF(second,d.FirstPreAuthSubmit,GETDATE())/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,d.FirstPreAuthSubmit,GETDATE()) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,d.FirstPreAuthSubmit,GETDATE()) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,d.FirstPreAuthSubmit,GETDATE()) % 60), 2) TOTAGING
                                ,a.pr_polno pr_polno,c.AUTHORIZEDTIME_NEW, convert(varchar(10),convert(date, c.AUTHORIZEDTIME_NEW,101),103)+' '+RIGHT(convert(varchar, convert(datetime, c.AUTHORIZEDTIME_NEW,101),100),7)processtime, e.INT_MSG_LASTPOSTEDBY,e.INT_MSG_STATUS, isnull((select Total_Count from UrnCountDetails u where u.ENTITYCODE= a.TPACODE and u.URN_No=a.PR_TPAID),0) urnCount FROM TPADETAILS c, PATIENTINFODETAILS a,HOSPDETAILS d LEFT OUTER JOIN CGHS_PREAUTH_VALID b ON (d.REFNO=b.REFNO AND d.HIST_TABLE_SIZE=b.HID) 
                                LEFT OUTER JOIN PACKAGE_SPECIALITY p ON (d.PACKAGE_PRO=p.PROCEDURECODE AND p.ENTITYCODE=? ) left outer join PPN_PATADDINFO e on (d.REFNO= e.refno) 
                                 WHERE a.refno=c.refno AND a.refno=d.refno and a.tpacode=? AND (LEN(d.CommiteAppFile)<2 or d.CommiteAppFile is null) ";
                }

                else
                {
                    // selectQuery = " AND B.SE_VSTATUS='VALIDATED'Order By datetime_new asc ";
                    //changes done by Nithya on 26/5/2014 - aging
                    query_main = @"SELECT (case  when c.TPARESPONSE  IS  null then CONVERT(varchar(6),DATEDIFF(second,datetime_new,GETDATE())/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,datetime_new,GETDATE()) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,datetime_new,GETDATE()) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,datetime_new,GETDATE()) % 60), 2) else (CONVERT(varchar(6),DATEDIFF(second,datetime_new,c.AUTHORIZEDTIME_NEW)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,datetime_new,c.AUTHORIZEDTIME_NEW) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,datetime_new,c.AUTHORIZEDTIME_NEW) % 86400)%3600) / 60), 2) 	+ ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,datetime_new,c.AUTHORIZEDTIME_NEW) % 60), 2) ) end)AGING, 
                                a.refno,a.PR_NAME,a.PR_CORP,a.TPAZONE,d.HOSPNAME,d.HIST_TABLE_SIZE,c.PREAUTHSTATUS status, convert(varchar(10),convert(date, datetime_new,101),103)+' '+RIGHT(convert(varchar, convert(datetime, datetime_new,101),100),7)Adate,
                                FLOOR(TOTALAPPAMOUNT)TOTALAPPAMOUNT,mailstatus,lastpostedby,c.HOSPCODE,datetime_new,(CASE WHEN b.VREMARKS IS NULL THEN NULL ELSE SUBSTRING(b.VREMARKS,0,20)+'...' END) VREMARKS,d.PACKAGE_PRO,p.PKG_CATEGORY,c.TPARESPONSE  
                                ,CONVERT(varchar(6),DATEDIFF(second,d.FirstPreAuthSubmit,GETDATE())/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,d.FirstPreAuthSubmit,GETDATE()) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,d.FirstPreAuthSubmit,GETDATE()) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,d.FirstPreAuthSubmit,GETDATE()) % 60), 2) TOTAGING
                                ,a.pr_polno pr_polno,c.AUTHORIZEDTIME_NEW,
                                convert(varchar(10),convert(date, c.AUTHORIZEDTIME_NEW,101),103)+' '+RIGHT(convert(varchar, convert(datetime, c.AUTHORIZEDTIME_NEW,101),100),7)processtime , e.INT_MSG_LASTPOSTEDBY,e.INT_MSG_STATUS, isnull((select Total_Count from UrnCountDetails u where u.ENTITYCODE= a.TPACODE and u.URN_No=a.PR_TPAID),0) urnCount FROM TPADETAILS c, PATIENTINFODETAILS a,HOSPDETAILS d LEFT OUTER JOIN CGHS_PREAUTH_VALID b ON (d.REFNO=b.REFNO AND d.HIST_TABLE_SIZE=b.HID) 
                                LEFT OUTER JOIN PACKAGE_SPECIALITY p ON (d.PACKAGE_PRO=p.PROCEDURECODE AND p.ENTITYCODE=? ) left outer join PPN_PATADDINFO e on (d.REFNO= e.REFNO )
                                 WHERE a.refno=c.refno AND a.refno=d.refno AND a.tpacode=? ";
                }

            }
            else if (IsSeniorValidatorRoleEnable == true)
            {
                if (userrole.Equals("Senior Validator"))
                {
                    //changes done by Nithya on 26/5/2014 - aging
                    query_main = @"SELECT (case  when c.TPARESPONSE  IS  null then CONVERT(varchar(6),DATEDIFF(second,datetime_new,GETDATE())/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,datetime_new,GETDATE()) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,datetime_new,GETDATE()) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,datetime_new,GETDATE()) % 60), 2) else (CONVERT(varchar(6),DATEDIFF(second,datetime_new,c.AUTHORIZEDTIME_NEW)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,datetime_new,c.AUTHORIZEDTIME_NEW) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,datetime_new,c.AUTHORIZEDTIME_NEW) % 86400)%3600) / 60), 2) 	+ ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,datetime_new,c.AUTHORIZEDTIME_NEW) % 60), 2) ) end)AGING,
                                    a.tpacode, a.refno,a.PR_NAME,a.PR_CORP,a.TPAZONE,d.HOSPNAME,d.HIST_TABLE_SIZE,c.PREAUTHSTATUS status,convert(varchar(10),convert(date, datetime_new,101),103)+' '+RIGHT(convert(varchar, convert(datetime, datetime_new,101),100),7)Adate,
                                   FLOOR(TOTALAPPAMOUNT)TOTALAPPAMOUNT,mailstatus,lastpostedby,c.HOSPCODE,datetime_new,(CASE WHEN b.VREMARKS IS NULL THEN NULL ELSE SUBSTRING(b.VREMARKS,0,20)+'...' END) VREMARKS ,d.PACKAGE_PRO,p.PKG_CATEGORY ,c.TPARESPONSE
                                   ,CONVERT(varchar(6),DATEDIFF(second,d.FirstPreAuthSubmit,GETDATE())/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,d.FirstPreAuthSubmit,GETDATE()) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,d.FirstPreAuthSubmit,GETDATE()) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,d.FirstPreAuthSubmit,GETDATE()) % 60), 2) TOTAGING 
                                   ,a.pr_polno pr_polno,c.AUTHORIZEDTIME_NEW,convert(varchar(10),convert(date, c.AUTHORIZEDTIME_NEW,101),103)+' '+RIGHT(convert(varchar, convert(datetime, c.AUTHORIZEDTIME_NEW,101),100),7)processtime, e.INT_MSG_LASTPOSTEDBY,e.INT_MSG_STATUS, isnull((select Total_Count from UrnCountDetails u where u.ENTITYCODE= a.TPACODE and u.URN_No=a.PR_TPAID),0) urnCount FROM TPADETAILS c, PATIENTINFODETAILS a,HOSPDETAILS d LEFT OUTER JOIN CGHS_PREAUTH_VALID b ON (d.REFNO=b.REFNO AND d.HIST_TABLE_SIZE=b.HID) 
                                   LEFT OUTER JOIN PACKAGE_SPECIALITY p ON (d.PACKAGE_PRO=p.PROCEDURECODE AND p.ENTITYCODE=? ) left outer join PPN_PATADDINFO e on (d.REFNO= e.refno) 
                                   WHERE a.refno=c.refno AND a.refno=d.refno AND a.tpacode=? ";
                }
                else
                {
                    //changes done by Nithya on 26/5/2014 - aging
                    query_main = @" SELECT (case  when c.tparesponse  IS  null then CONVERT(varchar(6),DATEDIFF(second,datetime_new,GETDATE())/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,datetime_new,GETDATE()) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,datetime_new,GETDATE()) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,datetime_new,GETDATE()) % 60), 2) else (CONVERT(varchar(6),DATEDIFF(second,datetime_new,c.AUTHORIZEDTIME_NEW)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,datetime_new,c.AUTHORIZEDTIME_NEW) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,datetime_new,c.AUTHORIZEDTIME_NEW) % 86400)%3600) / 60), 2) 	+ ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,datetime_new,c.AUTHORIZEDTIME_NEW) % 60), 2) ) end)AGING, 
                                CONVERT(varchar(6),DATEDIFF(second,d.FirstPreAuthSubmit,GETDATE())/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,d.FirstPreAuthSubmit,GETDATE()) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,d.FirstPreAuthSubmit,GETDATE()) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,d.FirstPreAuthSubmit,GETDATE()) % 60), 2) TOTAGING , 
                                a.refno,a.PR_NAME,a.pr_corp,a.TPAZONE,d.hospname,d.HIST_TABLE_SIZE,c.PREAUTHSTATUS status, convert(varchar(10),convert(date, datetime_new,101),103)+' '+RIGHT(convert(varchar, convert(datetime, datetime_new,101),100),7)Adate,FLOOR(TOTALAPPAMOUNT)TOTALAPPAMOUNT,mailstatus,lastpostedby,c.HOSPCODE,datetime_new,
                                (CASE WHEN b.VREMARKS IS NULL THEN NULL ELSE SUBSTRING(b.VREMARKS,0,20)+'...' END) VREMARKS,d.PACKAGE_PRO,p.PKG_CATEGORY,c.tparesponse ,a.pr_polno pr_polno,c.AUTHORIZEDTIME_NEW,
                                convert(varchar(10),convert(date, c.AUTHORIZEDTIME_NEW,101),103)+' '+RIGHT(convert(varchar, convert(datetime, c.AUTHORIZEDTIME_NEW,101),100),7)processtime , e.INT_MSG_LASTPOSTEDBY,e.INT_MSG_STATUS, isnull((select Total_Count from UrnCountDetails u where u.ENTITYCODE= a.TPACODE and u.URN_No=a.PR_TPAID),0) urnCount FROM TPADETAILS c, PATIENTINFODETAILS a,HOSPDETAILS d 
                                LEFT OUTER JOIN CGHS_PREAUTH_VALID b ON (d.REFNO=b.REFNO AND d.HIST_TABLE_SIZE=b.HID) LEFT OUTER JOIN PACKAGE_SPECIALITY p ON (d.PACKAGE_PRO=p.PROCEDURECODE AND p.ENTITYCODE=?) 
                                 left outer join PPN_PATADDINFO e on (d.REFNO= e.refno) WHERE a.refno=c.refno AND a.refno=d.refno AND a.tpacode=? ";
                }

            }
            else
            {

                //query_main = @" SELECT (case  when c.tparesponse  IS  null then CONVERT(varchar(6),DATEDIFF(second,datetime_new,GETDATE())/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,datetime_new,GETDATE()) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,datetime_new,GETDATE()) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,datetime_new,GETDATE()) % 60), 2) else ' ' end)AGING, a.refno,pr_name,pr_corp,a.TPAZONE,hospname,preauthstatus status, convert(varchar(10),convert(date, datetime_new,101),103)+' '+RIGHT(convert(varchar, convert(datetime, datetime_new,101),100),7)Adate,FLOOR(TOTALAPPAMOUNT)TOTALAPPAMOUNT,mailstatus,lastpostedby,hospcode,datetime_new,(CASE WHEN b.VREMARKS IS NULL THEN NULL ELSE SUBSTRING(b.VREMARKS,0,20)+'...' END) VREMARKS,PACKAGE_PRO,p.PKG_CATEGORY,c.tparesponse  FROM TPADETAILS c, PATIENTINFODETAILS a,HOSPDETAILS d LEFT OUTER JOIN CGHS_PREAUTH_VALID b ON (d.REFNO=b.REFNO AND d.HIST_TABLE_SIZE=b.HID) LEFT OUTER JOIN PACKAGE_SPECIALITY p ON (d.PACKAGE_PRO=p.PROCEDURECODE AND p.ENTITYCODE=?) WHERE a.refno=c.refno AND a.refno=d.refno AND a.tpacode=? ";
                //changes done by Nithya on 26/5/2014 - aging
                query_main = @" SELECT (case  when c.tparesponse  IS  null then CONVERT(varchar(6),DATEDIFF(second,datetime_new,GETDATE())/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,datetime_new,GETDATE()) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,datetime_new,GETDATE()) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,datetime_new,GETDATE()) % 60), 2) else (CONVERT(varchar(6),DATEDIFF(second,datetime_new,c.AUTHORIZEDTIME_NEW)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,datetime_new,c.AUTHORIZEDTIME_NEW) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,datetime_new,c.AUTHORIZEDTIME_NEW) % 86400)%3600) / 60), 2) 	+ ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,datetime_new,c.AUTHORIZEDTIME_NEW) % 60), 2) ) end)AGING, 
                                CONVERT(varchar(6),DATEDIFF(second,d.FirstPreAuthSubmit,GETDATE())/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,d.FirstPreAuthSubmit,GETDATE()) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,d.FirstPreAuthSubmit,GETDATE()) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,d.FirstPreAuthSubmit,GETDATE()) % 60), 2) TOTAGING , 
                                a.refno,a.PR_NAME,a.pr_corp,a.TPAZONE,d.hospname,d.HIST_TABLE_SIZE,c.PREAUTHSTATUS status, convert(varchar(10),convert(date, datetime_new,101),103)+' '+RIGHT(convert(varchar, convert(datetime, datetime_new,101),100),7)Adate,FLOOR(TOTALAPPAMOUNT)TOTALAPPAMOUNT,mailstatus,lastpostedby,c.HOSPCODE,datetime_new,
                                (CASE WHEN b.VREMARKS IS NULL THEN NULL ELSE SUBSTRING(b.VREMARKS,0,20)+'...' END) VREMARKS,d.PACKAGE_PRO,p.PKG_CATEGORY,c.tparesponse ,a.pr_polno pr_polno,c.AUTHORIZEDTIME_NEW,
                                convert(varchar(10),convert(date, c.AUTHORIZEDTIME_NEW,101),103)+' '+RIGHT(convert(varchar, convert(datetime, c.AUTHORIZEDTIME_NEW,101),100),7)processtime , e.INT_MSG_LASTPOSTEDBY,e.INT_MSG_STATUS, isnull((select Total_Count from UrnCountDetails u where u.ENTITYCODE= a.TPACODE and u.URN_No=a.PR_TPAID),0) urnCount FROM TPADETAILS c, PATIENTINFODETAILS a,HOSPDETAILS d 
                                LEFT OUTER JOIN CGHS_PREAUTH_VALID b ON (d.REFNO=b.REFNO AND d.HIST_TABLE_SIZE=b.HID) LEFT OUTER JOIN PACKAGE_SPECIALITY p ON (d.PACKAGE_PRO=p.PROCEDURECODE AND p.ENTITYCODE=?) 
                                left outer join PPN_PATADDINFO e on (d.REFNO= e.refno) WHERE a.refno=c.refno AND a.refno=d.refno AND a.tpacode=? ";
            }
            if (tpaZone.Length > 0)
            {
                query_main = query_main + " AND a.tpaZONE=? ";
            }
            if (status.Length > 3)
            {
                query_main = query_main + " and c.PREAUTHSTATUS =? ";
            }
            if (category.Length > 3)
            {
                query_main = query_main + " and p.PKG_CATEGORY =? ";
            }
			if (subcategory.Length > 3)
            {
                query_main = query_main + " And p.SPECIALITY=? ";
            }
            

            query_main = query_main + searchQuery + selectQuery;
            cmd = new OleDbCommand(query_main, conn);
            cmd.Parameters.AddWithValue("@vtpacode", entitycode);
            cmd.Parameters.AddWithValue("@vtpacode1", entitycode);
            if (tpaZone.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vtpazone", tpaZone);
            }
            if (status.Length > 3)
            {
                cmd.Parameters.AddWithValue("@vstatus", status);
            }
            if (category.Length > 3)
            {
                cmd.Parameters.AddWithValue("@vcategory", category);
            }
			if (subcategory.Length > 3)
            {
                cmd.Parameters.AddWithValue("@vsubcategory", subcategory);
            }
			cmd.CommandTimeout = 1000;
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
    #endregion
    
 #region High End Procedure
    public DataTable GetTpaViewerHighEndCases(string entitycode, string tpaZone, string userrole, bool isvalREnable, bool IsSeniorValidatorRoleEnable, string selectQuery, string searchQuery, string status, string category)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;

        try
        {
            string query_main = "";
            query_main = @"SELECT (case  when c.TPARESPONSE  IS  null then CONVERT(varchar(6),DATEDIFF(second,datetime_new,GETDATE())/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,datetime_new,GETDATE()) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,datetime_new,GETDATE()) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,datetime_new,GETDATE()) % 60), 2) else ' ' end)AGING, 
            a.refno,a.PR_NAME,a.PR_CORP,a.TPAZONE,d.HOSPNAME,c.PREAUTHSTATUS status, convert(varchar(10),convert(date, datetime_new,101),103)+' '+RIGHT(convert(varchar, convert(datetime, datetime_new,101),100),7)Adate,
            FLOOR(TOTALAPPAMOUNT)TOTALAPPAMOUNT,mailstatus,lastpostedby,c.HOSPCODE,datetime_new,(CASE WHEN b.VREMARKS IS NULL THEN NULL ELSE SUBSTRING(b.VREMARKS,0,20)+'...' END) VREMARKS,d.PACKAGE_PRO,p.PKG_CATEGORY,c.TPARESPONSE  
            ,CONVERT(varchar(6),DATEDIFF(second,d.FirstPreAuthSubmit,GETDATE())/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,d.FirstPreAuthSubmit,GETDATE()) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,d.FirstPreAuthSubmit,GETDATE()) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,d.FirstPreAuthSubmit,GETDATE()) % 60), 2) TOTAGING
            ,a.pr_polno pr_polno,d.CommiteAppFile,c.AUTHORIZEDTIME_NEW,convert(varchar(10),convert(date, c.AUTHORIZEDTIME_NEW,101),103)+' '+RIGHT(convert(varchar, convert(datetime, c.AUTHORIZEDTIME_NEW,101),100),7)processtime FROM TPADETAILS c, PATIENTINFODETAILS a,HOSPDETAILS d LEFT OUTER JOIN CGHS_PREAUTH_VALID b ON (d.REFNO=b.REFNO AND d.HIST_TABLE_SIZE=b.HID) 
            LEFT OUTER JOIN PACKAGE_SPECIALITY p ON (d.PACKAGE_PRO=p.PROCEDURECODE AND p.ENTITYCODE=? ) 
             WHERE a.refno=c.refno AND a.refno=d.refno and a.tpacode=? and d.PACKAGE_PRO  in (select distinct  pd.PROCEDURE_DESCRIPTION from PACKAGEDESCRIPTION pd inner Join PayerPackageBuffer pb On pd.PROCEDURECODE=pb.ProcedureCode And pd.PAYERCODE=pb.EntityCode And isEnabled=1 And PolicyId=(select top 1 SCHEMEID from PAYER_HEALTHSCHEME where ENTITYCODE=pd.PAYERCODE order by TODATE desc) where isnull(pb.IsCommtAppReq,0) =1 and pd.PAYERCODE=a.TPACODE) ";

            if (tpaZone.Length > 0)
            {
                query_main = query_main + " AND a.tpaZONE=? ";
            }
            if (status.Length > 3)
            {
                query_main = query_main + " and c.PREAUTHSTATUS =? ";
            }
            if (category.Length > 3)
            {
                query_main = query_main + " and p.PKG_CATEGORY =? ";
            }


            query_main = query_main + searchQuery + selectQuery;
            cmd = new OleDbCommand(query_main, conn);
            cmd.Parameters.AddWithValue("@vtpacode", entitycode);
            cmd.Parameters.AddWithValue("@vtpacode1", entitycode);
            if (tpaZone.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vtpazone", tpaZone);
            }
            if (status.Length > 3)
            {
                cmd.Parameters.AddWithValue("@vstatus", status);
            }
            if (category.Length > 3)
            {
                cmd.Parameters.AddWithValue("@vcategory", category);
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

    public DataTable SearchHighEndPreAuth(string entitycode, string userName, string tpaZone, string ddlTpaZoneStr, string ddlTpaStr, string searchQuery, string status, string category)
    {
        DataTable globalDataTable = new DataTable();
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        try
        {
            string commonquery = @"SELECT (case  when c.TPARESPONSE  IS  null then CONVERT(varchar(6),DATEDIFF(second,datetime_new,GETDATE())/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,datetime_new,GETDATE()) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,datetime_new,GETDATE()) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,datetime_new,GETDATE()) % 60), 2) else ' ' end)AGING
                                ,a.refno,a.PR_NAME,a.PR_CORP,a.TPAZONE,d.HOSPNAME,c.PREAUTHSTATUS status, Convert(varchar(23),datetime_new,113)Adate,TOTALAPPAMOUNT,mailstatus,lastpostedby,c.HOSPCODE,datetime_new,(CASE WHEN b.VREMARKS IS NULL THEN NULL ELSE SUBSTRING(b.VREMARKS,0,20)+'...' END) VREMARKS,d.PACKAGE_PRO,p.PKG_CATEGORY,c.TPARESPONSE 
                                ,CONVERT(varchar(6),DATEDIFF(second,d.FirstPreAuthSubmit,GETDATE())/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,d.FirstPreAuthSubmit,GETDATE()) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,d.FirstPreAuthSubmit,GETDATE()) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,d.FirstPreAuthSubmit,GETDATE()) % 60), 2) TOTAGING 
                                ,a.pr_polno pr_polno,d.CommiteAppFile,c.AUTHORIZEDTIME_NEW,convert(varchar(10),convert(date, c.AUTHORIZEDTIME_NEW,101),103)+' '+RIGHT(convert(varchar, convert(datetime, c.AUTHORIZEDTIME_NEW,101),100),7)processtime FROM TPADETAILS c inner join MASTERHOSPITAL h on h.HOSPCODE=c.HOSPCODE, PATIENTINFODETAILS a,HOSPDETAILS d LEFT OUTER JOIN CGHS_PREAUTH_VALID b ON (d.REFNO=b.REFNO AND d.HIST_TABLE_SIZE=b.HID) LEFT OUTER JOIN PACKAGE_SPECIALITY p ON (d.PACKAGE_PRO=p.PROCEDURECODE AND p.ENTITYCODE=? ) 
                                WHERE a.refno=c.refno AND a.refno=d.refno and d.PACKAGE_PRO in (select distinct  pd.PROCEDURE_DESCRIPTION from PACKAGEDESCRIPTION pd inner Join PayerPackageBuffer pb On pd.PROCEDURECODE=pb.ProcedureCode And pd.PAYERCODE=pb.EntityCode And isEnabled=1 And PolicyId=(select top 1 SCHEMEID from PAYER_HEALTHSCHEME where ENTITYCODE=pd.PAYERCODE order by TODATE desc) where isnull(pb.IsCommtAppReq,0) =1 and pd.PAYERCODE=a.TPACODE) AND a.tpacode=? AND a.refno IS NOT NULL ";

            if (tpaZone == ddlTpaZoneStr && tpaZone.Length > 0)
            {
                commonquery = commonquery + " AND a.TPAZONE=? ";
            }
            if (userName.Trim().Length > 2)
            {
                commonquery = commonquery + " and(UPPER(a.pr_name) LIKE '%'+?+'%' OR UPPER(a.refno) LIKE '%'+?+'%' OR UPPER(a.pr_polno) LIKE '%'+?+'%' OR UPPER(a.pr_tpaid) LIKE ? + '%' ) ";
            }
            if (ddlTpaStr.Length > 0)
            {
                commonquery = commonquery + " and c.hospcode =? ";
            }
            if (status.Length > 3)
            {
                commonquery = commonquery + " and c.PREAUTHSTATUS =? ";
            }
            if (category.Length > 3)
            {
                commonquery = commonquery + " and p.PKG_CATEGORY =? ";
            }


            commonquery = commonquery + searchQuery + " Order By datetime_new desc";
            cmd = new OleDbCommand(commonquery, conn);
            cmd.Parameters.AddWithValue("@ventitycode", entitycode);
            cmd.Parameters.AddWithValue("@ventitycode", entitycode);

            if (tpaZone == ddlTpaZoneStr && tpaZone.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vTPAZONE", tpaZone);
            }
            if (userName.Length > 2)
            {
                cmd.Parameters.AddWithValue("@vuserName", userName);
                cmd.Parameters.AddWithValue("@vrefno", userName);
                cmd.Parameters.AddWithValue("@pr_polno", userName);
                cmd.Parameters.AddWithValue("@pr_tpaid", userName);
            }
            if (ddlTpaStr.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vhospcode", ddlTpaStr);
            }
            if (status.Length > 3)
            {
                cmd.Parameters.AddWithValue("@vstatus", status);
            }
            if (category.Length > 3)
            {
                cmd.Parameters.AddWithValue("@vcategory", category);
            }

            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(globalDataTable);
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
        return globalDataTable;
    }
    #endregion    


    public DataTable GetPeratuhInbox(string entitycode, string userrole, string btnType, string caseType, string tpaZone, string hospCode, string status, string category, string subcategory,string noofStay, string TpaName)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;


        try
        {
            int noOfDays = 16;
            string mode = btnType.Length > 3 ? btnType.ToLower() : "unprocessed";

            cmd = new SqlCommand("USP_PREAUTH_INBOX", conn1);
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
                cmd.Parameters.AddWithValue("@PreauthStatus", status);
            }
            else
            {
                cmd.Parameters.AddWithValue("@PreauthStatus", DBNull.Value);                
            }

            if (category.Length > 2)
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

            if (noofStay.Length > 3)
            {
                cmd.Parameters.AddWithValue("@NoOfStay", noofStay);
            }
            else
            {
                cmd.Parameters.AddWithValue("@NoOfStay", DBNull.Value);
            }
            if (TpaName.Length > 2)
            {
                cmd.Parameters.AddWithValue("@TpaName", TpaName);
            }
            else
            {
                cmd.Parameters.AddWithValue("@TpaName", DBNull.Value);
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

    public DataTable GetPeratuhInbox_DayCareProcedure(string entitycode, string userrole, string btnType, string caseType, string tpaZone, string hospCode, string status, string category, string subcategory, string noofStay, string TpaName)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;


        try
        {
            int noOfDays = 16;
            string mode = btnType.Length > 3 ? btnType.ToLower() : "unprocessed";

            cmd = new SqlCommand("USP_PREAUTH_INBOX_DayCareProcedure", conn1);
            //cmd = new SqlCommand("USP_PREAUTH_INBOX", conn1);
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
                cmd.Parameters.AddWithValue("@PreauthStatus", status);
            }
            else
            {
                cmd.Parameters.AddWithValue("@PreauthStatus", DBNull.Value);
            }

            if (category.Length > 2)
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

            if (noofStay.Length > 3)
            {
                cmd.Parameters.AddWithValue("@NoOfStay", noofStay);
            }
            else
            {
                cmd.Parameters.AddWithValue("@NoOfStay", DBNull.Value);
            }

            if (TpaName.Length > 2)
            {
                cmd.Parameters.AddWithValue("@TpaName", TpaName);
            }
            else
            {
                cmd.Parameters.AddWithValue("@TpaName", DBNull.Value);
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

    public DataTable GetPeratuhInbox_RTA(string entitycode, string userrole, string btnType, string caseType, string tpaZone, string hospCode, string status, string category, string subcategory, string noofStay, string tpamodule)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;


        try
        {
            int noOfDays = 16;
            string mode = btnType.Length > 3 ? btnType.ToLower() : "unprocessed";

            cmd = new SqlCommand("USP_PREAUTH_INBOX_RTA", conn1);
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
                cmd.Parameters.AddWithValue("@PreauthStatus", status);
            }
            else
            {
                cmd.Parameters.AddWithValue("@PreauthStatus", DBNull.Value);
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

            if (noofStay.Length > 3)
            {
                cmd.Parameters.AddWithValue("@NoOfStay", noofStay);
            }
            else
            {
                cmd.Parameters.AddWithValue("@NoOfStay", DBNull.Value);
            }

            if (tpamodule.Length > 0)
            {
                cmd.Parameters.AddWithValue("@tpamodule", tpamodule);
            }
            else
            {
                cmd.Parameters.AddWithValue("@tpamodule", DBNull.Value);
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

    public DataTable GetPeratuhInboxSearch(string entitycode, string userrole, string caseType, string refno, string name, string urnno, string cardno, string tpaZone, string hospCode, string status, string category, string subcategory, string noofStay, string tpaname)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;
        try
        {
            cmd = new SqlCommand("USP_PREAUTH_INBOX_SEARCH", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@EntityCode", entitycode);
            cmd.Parameters.AddWithValue("@UserRole", userrole.ToLower());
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
                cmd.Parameters.AddWithValue("@PreauthStatus", status);
            }
            else
            {
                cmd.Parameters.AddWithValue("@PreauthStatus", DBNull.Value);
            }

            if (category.Length > 2)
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

            if (noofStay.Length > 3)
            {
                cmd.Parameters.AddWithValue("@NoOfStay", noofStay);
            }
            else
            {
                cmd.Parameters.AddWithValue("@NoOfStay", DBNull.Value);
            }
            
            if (tpaname.Length > 2)
            {
                cmd.Parameters.AddWithValue("@TpaName", tpaname);
            }
            else
            {
                cmd.Parameters.AddWithValue("@TpaName", DBNull.Value);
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

    public DataTable GetPeratuhInboxSearch_DayCareProcedure(string entitycode, string userrole, string caseType, string refno, string name, string urnno, string cardno, string tpaZone, string hospCode, string status, string category, string subcategory, string noofStay, string tpaname)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;
        try
        {
            //cmd = new SqlCommand("USP_PREAUTH_INBOX_SEARCH", conn1);

            cmd = new SqlCommand("USP_PREAUTH_INBOX_SEARCH_DayCareProcedure", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@EntityCode", entitycode);
            cmd.Parameters.AddWithValue("@UserRole", userrole.ToLower());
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
                cmd.Parameters.AddWithValue("@PreauthStatus", status);
            }
            else
            {
                cmd.Parameters.AddWithValue("@PreauthStatus", DBNull.Value);
            }

            if (category.Length > 2)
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

            if (noofStay.Length > 3)
            {
                cmd.Parameters.AddWithValue("@NoOfStay", noofStay);
            }
            else
            {
                cmd.Parameters.AddWithValue("@NoOfStay", DBNull.Value);
            }

            if (tpaname.Length > 2)
            {
                cmd.Parameters.AddWithValue("@TpaName", tpaname);
            }
            else
            {
                cmd.Parameters.AddWithValue("@TpaName", DBNull.Value);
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

    public DataTable GetPeratuhInboxSearch_RTA(string entitycode, string userrole, string caseType, string refno, string name, string urnno, string cardno, string tpaZone, string hospCode, string status, string category, string subcategory, string noofStay, string tpamodule)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;
        try
        {
            cmd = new SqlCommand("USP_PREAUTH_INBOX_SEARCH_RTA", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@EntityCode", entitycode);
            cmd.Parameters.AddWithValue("@UserRole", userrole.ToLower());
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
                cmd.Parameters.AddWithValue("@PreauthStatus", status);
            }
            else
            {
                cmd.Parameters.AddWithValue("@PreauthStatus", DBNull.Value);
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

            if (noofStay.Length > 3)
            {
                cmd.Parameters.AddWithValue("@NoOfStay", noofStay);
            }
            else
            {
                cmd.Parameters.AddWithValue("@NoOfStay", DBNull.Value);
            }

            if (tpamodule.Length > 0)
            {
                cmd.Parameters.AddWithValue("@tpamodule", tpamodule);
            }
            else
            {
                cmd.Parameters.AddWithValue("@tpamodule", DBNull.Value);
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
}



























































































































































