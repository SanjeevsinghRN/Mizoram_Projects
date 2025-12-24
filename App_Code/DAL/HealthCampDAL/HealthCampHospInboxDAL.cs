using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;
/// <summary>
/// Summary description for HealthCampHospInboxDAL
/// </summary>
public class HealthCampHospInboxDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SqlConn"].ConnectionString);
    #endregion

    #region CONSTRUCTOR
    public HealthCampHospInboxDAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS
    public DataTable SearchDetails(HCScheduleBO objHCScheduleBO, string srchStr, string type, string entitycode)
    {
        OleDbDataAdapter adpt = null;
        DataTable Dt = null;
        OleDbCommand cmd = null;
        string sql = "";
        string condition = "";

        try
        {
            if (objHCScheduleBO.Scheme.Length > 1)
            {
                condition += " AND A.PAYER_SCHEME_CODE  =? ";
            }
            if (objHCScheduleBO.HOSPITAL_ZONE.Length > 1)
            {
                condition += " AND  A.HOSPITAL_ZONE =? ";
            }
            if (objHCScheduleBO.SUBMIT_STATUS.Length > 1)
            {
                condition += " AND A.CURRENT_STATUS =? ";
            }
            if (objHCScheduleBO.HCdate != "" && objHCScheduleBO.HCtodate != "")
            {
                condition += " AND A.HC_DATE_FROM1 BETWEEN (CONVERT(datetime,?,103)) AND (CONVERT(datetime,?,103))+1";
            }
            else
            {
                condition += " AND A.HC_DATE_FROM1 >GETDATE() -" + 15;
            }
            if (srchStr.Length > 3)
            {
                condition += " AND A.REFNO =? ";
            }
            //if (CSBO._FROM_DATE.Length > 1 && CSBO._TO_DATE.Length > 1)
            //{
            //    condition1 += " AND  AC.SALE_DATE BETWEEN (TO_DATE(?,'dd/MM/yyyy'))  AND (TO_DATE(?,'dd/MM/yyyy')+1)";
            //}
            //else
            //{
            //    condition1 += " AND AC.SALE_DATE >SYSDATE -" + DateInterval;
            //}
            if (type == "pageload")
            {
                sql = "SELECT A.* FROM(SELECT HS.REFNO,HS.HID,HS.SUBMIT_STATUS,HS.HOSPITAL_CODE,convert(varchar(10), HS.SUBMIT_TIME,103)+' '+RIGHT(convert(varchar, HS.SUBMIT_TIME,100),7) SUBMIT_TIME,convert(varchar(10), HS.APPROVE_TIME,103)+' '+RIGHT(convert(varchar,HS.APPROVE_TIME,100),7) APPROVE_TIME,PP.POLICYNAME,HS.HOSPITAL_ZONE,MH.HOSPNAME,MT.TPANAME,HS.HC_DISTRICT ,HS.HC_TALUK ,HS.HC_VILLAGE,convert(varchar(10), HS.HC_DATE_FROM,103)+' '+RIGHT(convert(varchar,HS.HC_DATE_FROM,100),7) HC_DATE_FROM, HC_DATE_FROM HC_DATE_FROM1,convert(varchar(10), HS.HC_DATE_TO,103)+' '+RIGHT(convert(varchar,HS.HC_DATE_TO,100),7) HC_DATE_TO,HS.CURRENT_STATUS,HS.SUBMIT_BY,HS.PAYER_CODE,HS.PAYER_SCHEME_CODE,(datediff(DD,HC_DATE_FROM,HC_DATE_TO)  + 1 ) as DURATION,(CONVERT(VARCHAR, DATEPART(DAY,APPROVE_TIME-SUBMIT_TIME)-1) +' '+ CONVERT(VARCHAR,DATEPART(HOUR, APPROVE_TIME-SUBMIT_TIME))+ ':'+ CONVERT(VARCHAR,DATEPART(MINUTE, APPROVE_TIME-SUBMIT_TIME))+ ':'+ CONVERT(VARCHAR,DATEPART(SECOND, APPROVE_TIME-SUBMIT_TIME)))TAT ,HS.APPROVE_STATUS FROM HC_SCHEDULE HS LEFT OUTER JOIN MASTERHOSPITAL MH ON  MH.HOSPCODE=HS.HOSPITAL_CODE LEFT OUTER JOIN MASTERTPA MT ON MT.TPACODE=HS.PAYER_CODE LEFT OUTER JOIN PAYER_POLICY PP ON HS.PAYER_SCHEME_CODE=PP.POLICYID ) A inner join (SELECT REFNO, max(HID)HID FROM HC_SCHEDULE  group by REFNO)B on A.REFNO=B.REFNO and A.HID=B.HID WHERE A.APPROVE_TIME IS NULL  AND A.HOSPITAL_CODE=?  AND A.SUBMIT_STATUS IN('APPROVED')" + condition + "  ORDER BY A.REFNO DESC";
            }            
            if (type == "Search")
            {
                sql = "SELECT A.* FROM(SELECT HS.REFNO,HS.HID,HS.SUBMIT_STATUS,HS.HOSPITAL_CODE,convert(varchar(10), HS.SUBMIT_TIME,103)+' '+RIGHT(convert(varchar, HS.SUBMIT_TIME,100),7) SUBMIT_TIME,convert(varchar(10), HS.APPROVE_TIME,103)+' '+RIGHT(convert(varchar,HS.APPROVE_TIME,100),7) APPROVE_TIME,PP.POLICYNAME,HS.HOSPITAL_ZONE,MH.HOSPNAME,MT.TPANAME,HS.HC_DISTRICT ,HS.HC_TALUK ,HS.HC_VILLAGE,convert(varchar(10), HS.HC_DATE_FROM,103)+' '+RIGHT(convert(varchar,HS.HC_DATE_FROM,100),7) HC_DATE_FROM,HC_DATE_FROM HC_DATE_FROM1,convert(varchar(10), HS.HC_DATE_TO,103)+' '+RIGHT(convert(varchar,HS.HC_DATE_TO,100),7) HC_DATE_TO,HS.CURRENT_STATUS,HS.SUBMIT_BY,HS.PAYER_CODE ,HS.PAYER_SCHEME_CODE ,(datediff(DD,HC_DATE_FROM,HC_DATE_TO) + 1 ) as DURATION,datediff(DD,SUBMIT_TIME,APPROVE_TIME) AS TAT,HS.APPROVE_STATUS  FROM HC_SCHEDULE HS LEFT OUTER JOIN MASTERHOSPITAL MH ON  MH.HOSPCODE=HS.HOSPITAL_CODE LEFT OUTER JOIN MASTERTPA MT ON MT.TPACODE=HS.PAYER_CODE LEFT OUTER JOIN PAYER_POLICY PP ON HS.PAYER_SCHEME_CODE=PP.POLICYID ) A inner join (SELECT REFNO, max(HID)HID FROM HC_SCHEDULE  group by REFNO)B on A.REFNO=B.REFNO and A.HID=B.HID   WHERE  A.PAYER_CODE=? AND A.HOSPITAL_CODE=? " + condition + " ORDER BY A.REFNO DESC";
            }
            if (type == "UnProcessed")
            {
                sql = "SELECT A.* FROM(SELECT HS.REFNO,HS.HID,HS.SUBMIT_STATUS,HS.HOSPITAL_CODE,convert(varchar(10), HS.SUBMIT_TIME,103)+' '+RIGHT(convert(varchar, HS.SUBMIT_TIME,100),7) SUBMIT_TIME,convert(varchar(10), HS.APPROVE_TIME,103)+' '+RIGHT(convert(varchar,HS.APPROVE_TIME,100),7) APPROVE_TIME,PP.POLICYNAME,HS.HOSPITAL_ZONE,MH.HOSPNAME,MT.TPANAME,HS.HC_DISTRICT ,HS.HC_TALUK ,HS.HC_VILLAGE,convert(varchar(10), HS.HC_DATE_FROM,103)+' '+RIGHT(convert(varchar,HS.HC_DATE_FROM,100),7) HC_DATE_FROM, HC_DATE_FROM HC_DATE_FROM1,convert(varchar(10), HS.HC_DATE_TO,103)+' '+RIGHT(convert(varchar,HS.HC_DATE_TO,100),7) HC_DATE_TO,HS.CURRENT_STATUS,HS.SUBMIT_BY,HS.PAYER_CODE,HS.PAYER_SCHEME_CODE,(datediff(DD,HC_DATE_FROM,HC_DATE_TO)  + 1 ) as DURATION,(CONVERT(VARCHAR, DATEPART(DAY,APPROVE_TIME-SUBMIT_TIME)-1) +' '+ CONVERT(VARCHAR,DATEPART(HOUR, APPROVE_TIME-SUBMIT_TIME))+ ':'+ CONVERT(VARCHAR,DATEPART(MINUTE, APPROVE_TIME-SUBMIT_TIME))+ ':'+ CONVERT(VARCHAR,DATEPART(SECOND, APPROVE_TIME-SUBMIT_TIME)))TAT ,HS.APPROVE_STATUS FROM HC_SCHEDULE HS LEFT OUTER JOIN MASTERHOSPITAL MH ON  MH.HOSPCODE=HS.HOSPITAL_CODE LEFT OUTER JOIN MASTERTPA MT ON MT.TPACODE=HS.PAYER_CODE LEFT OUTER JOIN PAYER_POLICY PP ON HS.PAYER_SCHEME_CODE=PP.POLICYID ) A inner join (SELECT REFNO, max(HID)HID FROM HC_SCHEDULE  group by REFNO)B on A.REFNO=B.REFNO and A.HID=B.HID WHERE A.APPROVE_TIME IS NULL AND A.PAYER_CODE=? AND A.HOSPITAL_CODE=? AND A.SUBMIT_STATUS IN('SUBMIT','NEED MORE INFO','RECONSIDER','SUBMIT INFO')  " + condition + "  ORDER BY A.REFNO DESC";
            }
            if (type == "Processed")
            {
                sql = "SELECT A.* FROM(SELECT HS.REFNO,HS.HID,HS.SUBMIT_STATUS,HS.HOSPITAL_CODE,convert(varchar(10), HS.SUBMIT_TIME,103)+' '+RIGHT(convert(varchar, HS.SUBMIT_TIME,100),7) SUBMIT_TIME,convert(varchar(10), HS.APPROVE_TIME,103)+' '+RIGHT(convert(varchar,HS.APPROVE_TIME,100),7) APPROVE_TIME,PP.POLICYNAME,HS.HOSPITAL_ZONE,MH.HOSPNAME,MT.TPANAME,HS.HC_DISTRICT ,HS.HC_TALUK ,HS.HC_VILLAGE,convert(varchar(10), HS.HC_DATE_FROM,103)+' '+RIGHT(convert(varchar,HS.HC_DATE_FROM,100),7) HC_DATE_FROM,HC_DATE_FROM HC_DATE_FROM1,convert(varchar(10), HS.HC_DATE_TO,103)+' '+RIGHT(convert(varchar,HS.HC_DATE_TO,100),7) HC_DATE_TO,HS.CURRENT_STATUS,HS.SUBMIT_BY ,HS.PAYER_CODE,HS.PAYER_SCHEME_CODE,(datediff(DD,HC_DATE_FROM,HC_DATE_TO) + 1 ) as DURATION,(CONVERT(VARCHAR, DATEPART(DAY,APPROVE_TIME-SUBMIT_TIME)-1) +' '+ CONVERT(VARCHAR,DATEPART(HOUR, APPROVE_TIME-SUBMIT_TIME))+ ':'+ CONVERT(VARCHAR,DATEPART(MINUTE, APPROVE_TIME-SUBMIT_TIME))+ ':'+ CONVERT(VARCHAR,DATEPART(SECOND, APPROVE_TIME-SUBMIT_TIME)))TAT ,HS.APPROVE_STATUS FROM HC_SCHEDULE HS LEFT OUTER JOIN MASTERHOSPITAL MH ON  MH.HOSPCODE=HS.HOSPITAL_CODE LEFT OUTER JOIN MASTERTPA MT ON MT.TPACODE=HS.PAYER_CODE LEFT OUTER JOIN PAYER_POLICY PP ON HS.PAYER_SCHEME_CODE=PP.POLICYID) A inner join (SELECT REFNO, max(HID)HID FROM HC_SCHEDULE  group by REFNO)B on A.REFNO=B.REFNO and A.HID=B.HID WHERE A.PAYER_CODE=? AND A.HOSPITAL_CODE=? AND (A.SUBMIT_STATUS in('APPROVED','DENIED','CANCEL') OR A.APPROVE_STATUS IN('OBJECT','NEED MORE INFO','ACCEPT','SUBMIT INFO','DENIED','CANCEL')) " + condition + " ORDER BY A.REFNO DESC";
            }
            if (type == "Cancelled")
            {
                sql = "SELECT A.* FROM(SELECT HS.REFNO,HS.HID,HS.SUBMIT_STATUS,HS.HOSPITAL_CODE,convert(varchar(10), HS.SUBMIT_TIME,103)+' '+RIGHT(convert(varchar, HS.SUBMIT_TIME,100),7) SUBMIT_TIME,convert(varchar(10), HS.APPROVE_TIME,103)+' '+RIGHT(convert(varchar,HS.APPROVE_TIME,100),7) APPROVE_TIME,PP.POLICYNAME,HS.HOSPITAL_ZONE,MH.HOSPNAME,MT.TPANAME,HS.HC_DISTRICT ,HS.HC_TALUK ,HS.HC_VILLAGE,convert(varchar(10), HS.HC_DATE_FROM,103)+' '+RIGHT(convert(varchar,HS.HC_DATE_FROM,100),7) HC_DATE_FROM,HC_DATE_FROM HC_DATE_FROM1,convert(varchar(10), HS.HC_DATE_TO,103)+' '+RIGHT(convert(varchar,HS.HC_DATE_TO,100),7) HC_DATE_TO,HS.CURRENT_STATUS,HS.SUBMIT_BY ,HS.PAYER_CODE,HS.PAYER_SCHEME_CODE,(datediff(DD,HC_DATE_FROM,HC_DATE_TO) + 1 ) as DURATION,(CONVERT(VARCHAR, DATEPART(DAY,APPROVE_TIME-SUBMIT_TIME)-1) +' '+ CONVERT(VARCHAR,DATEPART(HOUR, APPROVE_TIME-SUBMIT_TIME))+ ':'+ CONVERT(VARCHAR,DATEPART(MINUTE, APPROVE_TIME-SUBMIT_TIME))+ ':'+ CONVERT(VARCHAR,DATEPART(SECOND, APPROVE_TIME-SUBMIT_TIME)))TAT ,HS.APPROVE_STATUS FROM HC_SCHEDULE HS LEFT OUTER JOIN MASTERHOSPITAL MH ON  MH.HOSPCODE=HS.HOSPITAL_CODE LEFT OUTER JOIN MASTERTPA MT ON MT.TPACODE=HS.PAYER_CODE LEFT OUTER JOIN PAYER_POLICY PP ON HS.PAYER_SCHEME_CODE=PP.POLICYID) A inner join (SELECT REFNO, max(HID)HID FROM HC_SCHEDULE  group by REFNO)B on A.REFNO=B.REFNO and A.HID=B.HID WHERE A.PAYER_CODE=? AND A.HOSPITAL_CODE=? AND (A.SUBMIT_STATUS in('CANCEL')) " + condition + " ORDER BY A.REFNO DESC";
            }


            if (type == "All")
            {
                sql = "SELECT A.* FROM(SELECT HS.REFNO,HS.HID,HS.SUBMIT_STATUS,HS.HOSPITAL_CODE,convert(varchar(10), HS.SUBMIT_TIME,103)+' '+RIGHT(convert(varchar, HS.SUBMIT_TIME,100),7) SUBMIT_TIME,convert(varchar(10), HS.APPROVE_TIME,103)+' '+RIGHT(convert(varchar,HS.APPROVE_TIME,100),7) APPROVE_TIME,PP.POLICYNAME,HS.HOSPITAL_ZONE,MH.HOSPNAME,MT.TPANAME,HS.HC_DISTRICT ,HS.HC_TALUK ,HS.HC_VILLAGE,convert(varchar(10), HS.HC_DATE_FROM,103)+' '+RIGHT(convert(varchar,HS.HC_DATE_FROM,100),7) HC_DATE_FROM,HC_DATE_FROM HC_DATE_FROM1,convert(varchar(10), HS.HC_DATE_TO,103)+' '+RIGHT(convert(varchar,HS.HC_DATE_TO,100),7) HC_DATE_TO,HS.CURRENT_STATUS,HS.SUBMIT_BY,HS.PAYER_CODE,HS.PAYER_SCHEME_CODE ,(datediff(DD,HC_DATE_FROM,HC_DATE_TO)+ 1 ) as DURATION,(CONVERT(VARCHAR, DATEPART(DAY,APPROVE_TIME-SUBMIT_TIME)-1) +' '+ CONVERT(VARCHAR,DATEPART(HOUR, APPROVE_TIME-SUBMIT_TIME))+ ':'+ CONVERT(VARCHAR,DATEPART(MINUTE, APPROVE_TIME-SUBMIT_TIME))+ ':'+ CONVERT(VARCHAR,DATEPART(SECOND, APPROVE_TIME-SUBMIT_TIME)))TAT ,HS.APPROVE_STATUS FROM HC_SCHEDULE HS LEFT OUTER JOIN MASTERHOSPITAL MH ON  MH.HOSPCODE=HS.HOSPITAL_CODE LEFT OUTER JOIN MASTERTPA MT ON MT.TPACODE=HS.PAYER_CODE LEFT OUTER JOIN PAYER_POLICY PP ON HS.PAYER_SCHEME_CODE=PP.POLICYID  ) A inner join (SELECT REFNO, max(HID)HID FROM HC_SCHEDULE  group by REFNO)B on A.REFNO=B.REFNO and A.HID=B.HID WHERE  A.PAYER_CODE=? AND A.HOSPITAL_CODE=? " + condition + " ORDER BY A.REFNO DESC";
            }
            if (type == "Indent")
            {
                sql = "SELECT A.* FROM(SELECT HS.REFNO,HS.HID,HS.SUBMIT_STATUS,HS.HOSPITAL_CODE,convert(varchar(10), HS.SUBMIT_TIME,103)+' '+RIGHT(convert(varchar, HS.SUBMIT_TIME,100),7) SUBMIT_TIME,convert(varchar(10), HS.APPROVE_TIME,103)+' '+RIGHT(convert(varchar,HS.APPROVE_TIME,100),7) APPROVE_TIME,PP.POLICYNAME,HS.HOSPITAL_ZONE,MH.HOSPNAME,MT.TPANAME,HS.HC_DISTRICT ,HS.HC_TALUK ,HS.HC_VILLAGE,convert(varchar(10), HS.HC_DATE_FROM,103)+' '+RIGHT(convert(varchar,HS.HC_DATE_FROM,100),7) HC_DATE_FROM,HC_DATE_FROM HC_DATE_FROM1,convert(varchar(10), HS.HC_DATE_TO,103)+' '+RIGHT(convert(varchar,HS.HC_DATE_TO,100),7) HC_DATE_TO,HS.CURRENT_STATUS,HS.SUBMIT_BY,HS.PAYER_CODE,HS.PAYER_SCHEME_CODE ,(datediff(DD,HC_DATE_FROM,HC_DATE_TO)+ 1 ) as DURATION,(CONVERT(VARCHAR, DATEPART(DAY,APPROVE_TIME-SUBMIT_TIME)-1) +' '+ CONVERT(VARCHAR,DATEPART(HOUR, APPROVE_TIME-SUBMIT_TIME))+ ':'+ CONVERT(VARCHAR,DATEPART(MINUTE, APPROVE_TIME-SUBMIT_TIME))+ ':'+ CONVERT(VARCHAR,DATEPART(SECOND, APPROVE_TIME-SUBMIT_TIME)))TAT,hs.IS_INDENT  FROM HC_SCHEDULE HS LEFT OUTER JOIN MASTERHOSPITAL MH ON  MH.HOSPCODE=HS.HOSPITAL_CODE LEFT OUTER JOIN MASTERTPA MT ON MT.TPACODE=HS.PAYER_CODE LEFT OUTER JOIN PAYER_POLICY PP ON HS.PAYER_SCHEME_CODE=PP.POLICYID INNER JOIN HC_INDENTINFO HI ON HS.REFNO=HI.REFNO ) A inner join (SELECT REFNO, max(HID)HID FROM HC_SCHEDULE  group by REFNO)B on A.REFNO=B.REFNO and A.HID=B.HID WHERE  A.PAYER_CODE=?   and a.IS_INDENT='0' " + condition + " ORDER BY A.REFNO DESC";
            }
            if (type == "ApprovedSchedules")
            {
                sql = "SELECT A.* FROM(SELECT HS.REFNO,HS.HID,HS.SUBMIT_STATUS,HS.HOSPITAL_CODE,convert(varchar(10), HS.SUBMIT_TIME,103)+' '+RIGHT(convert(varchar, HS.SUBMIT_TIME,100),7) SUBMIT_TIME,convert(varchar(10), HS.APPROVE_TIME,103)+' '+RIGHT(convert(varchar,HS.APPROVE_TIME,100),7) APPROVE_TIME,PP.POLICYNAME,HS.HOSPITAL_ZONE,MH.HOSPNAME,MT.TPANAME,HS.HC_DISTRICT ,HS.HC_TALUK ,HS.HC_VILLAGE,convert(varchar(10), HS.HC_DATE_FROM,103)+' '+RIGHT(convert(varchar,HS.HC_DATE_FROM,100),7) HC_DATE_FROM,HC_DATE_FROM HC_DATE_FROM1,convert(varchar(10), HS.HC_DATE_TO,103)+' '+RIGHT(convert(varchar,HS.HC_DATE_TO,100),7) HC_DATE_TO,HS.CURRENT_STATUS,HS.SUBMIT_BY,HS.PAYER_CODE,HS.PAYER_SCHEME_CODE ,(datediff(DD,HC_DATE_FROM,HC_DATE_TO)+ 1 ) as DURATION,(CONVERT(VARCHAR, DATEPART(DAY,APPROVE_TIME-SUBMIT_TIME)-1) +' '+ CONVERT(VARCHAR,DATEPART(HOUR, APPROVE_TIME-SUBMIT_TIME))+ ':'+ CONVERT(VARCHAR,DATEPART(MINUTE, APPROVE_TIME-SUBMIT_TIME))+ ':'+ CONVERT(VARCHAR,DATEPART(SECOND, APPROVE_TIME-SUBMIT_TIME)))TAT ,HS.APPROVE_STATUS FROM HC_SCHEDULE HS LEFT OUTER JOIN MASTERHOSPITAL MH ON  MH.HOSPCODE=HS.HOSPITAL_CODE LEFT OUTER JOIN MASTERTPA MT ON MT.TPACODE=HS.PAYER_CODE LEFT OUTER JOIN PAYER_POLICY PP ON HS.PAYER_SCHEME_CODE=PP.POLICYID  ) A inner join (SELECT REFNO, max(HID)HID FROM HC_SCHEDULE  group by REFNO)B on A.REFNO=B.REFNO and A.HID=B.HID WHERE  A.PAYER_CODE=? AND A.HOSPITAL_CODE=? AND A.SUBMIT_STATUS='APPROVED' " + condition + " ORDER BY A.REFNO DESC";
            }
            if (type == "WeeklySchedules")
            {
                sql = " SELECT A.* FROM(SELECT HS.REFNO,HS.HID,HS.SUBMIT_STATUS,HS.HOSPITAL_CODE,convert(varchar(10), HS.SUBMIT_TIME,103)+' '+RIGHT(convert(varchar, HS.SUBMIT_TIME,100),7) SUBMIT_TIME,convert(varchar(10), HS.APPROVE_TIME,103)+' '+RIGHT(convert(varchar,HS.APPROVE_TIME,100),7) APPROVE_TIME,PP.POLICYNAME,HS.HOSPITAL_ZONE,MH.HOSPNAME,MT.TPANAME,HS.HC_DISTRICT ,HS.HC_TALUK ,HS.HC_VILLAGE,convert(varchar(10), HS.HC_DATE_FROM,103)+' '+RIGHT(convert(varchar,HS.HC_DATE_FROM,100),7) HC_DATE_FROM,HC_DATE_FROM HC_DATE_FROM1,convert(varchar(10), HS.HC_DATE_TO,103)+' '+RIGHT(convert(varchar,HS.HC_DATE_TO,100),7) HC_DATE_TO,HS.CURRENT_STATUS,HS.SUBMIT_BY,HS.PAYER_CODE,HS.PAYER_SCHEME_CODE ,(datediff(DD,HC_DATE_FROM,HC_DATE_TO)+ 1 ) as DURATION,(CONVERT(VARCHAR, DATEPART(DAY,APPROVE_TIME-SUBMIT_TIME)-1) +' '+ CONVERT(VARCHAR,DATEPART(HOUR, APPROVE_TIME-SUBMIT_TIME))+ ':'+ CONVERT(VARCHAR,DATEPART(MINUTE, APPROVE_TIME-SUBMIT_TIME))+ ':'+ CONVERT(VARCHAR,DATEPART(SECOND, APPROVE_TIME-SUBMIT_TIME)))TAT ,HS.APPROVE_STATUS,hs.HC_DATE_FROM HCDATEFROM  FROM HC_SCHEDULE HS LEFT OUTER JOIN MASTERHOSPITAL MH ON  MH.HOSPCODE=HS.HOSPITAL_CODE LEFT OUTER JOIN MASTERTPA MT ON MT.TPACODE=HS.PAYER_CODE LEFT OUTER JOIN PAYER_POLICY PP ON HS.PAYER_SCHEME_CODE=PP.POLICYID  ) A inner join (SELECT REFNO, max(HID)HID FROM HC_SCHEDULE  group by REFNO)B on A.REFNO=B.REFNO and A.HID=B.HID WHERE  A.PAYER_CODE=? AND A.HOSPITAL_CODE=? AND CAST(A.HCDATEFROM AS DATETIME) >GETDATE()-7 AND CAST(A.HCDATEFROM AS DATETIME)<GETDATE()+7  AND A.SUBMIT_STATUS='APPROVED' " + condition + " ORDER BY A.REFNO DESC";
            }
            cmd = new OleDbCommand(sql, conn);
            if (type != "pageload")
            {
                cmd.Parameters.AddWithValue("@PAYER_CODE", objHCScheduleBO.PAYER_CODE);
            }
            cmd.Parameters.AddWithValue("@HOSPITAL_CODE", entitycode);

            if (objHCScheduleBO.Scheme.Length > 1)
            {
                cmd.Parameters.AddWithValue("@PAYER_SCHEME_CODE", objHCScheduleBO.Scheme);
            }
            if (objHCScheduleBO.HOSPITAL_ZONE.Length > 1)
            {
                cmd.Parameters.AddWithValue("@HOSPITAL_ZONE", objHCScheduleBO.HOSPITAL_ZONE);
            }

            if (objHCScheduleBO.SUBMIT_STATUS.Length > 1)
            {
                cmd.Parameters.AddWithValue("@SUBMIT_STATUS", objHCScheduleBO.SUBMIT_STATUS);
            }
            if (objHCScheduleBO.HCdate.Length == 10 && objHCScheduleBO.HCtodate.Length == 10)
            {
                cmd.Parameters.AddWithValue("@HC_DATE_FROM", objHCScheduleBO.HCdate);
                cmd.Parameters.AddWithValue("@HC_DATE_TO", objHCScheduleBO.HCtodate);
            }
            if (type == "Search")
            {
                if (srchStr.Length > 3)
                {
                    cmd.Parameters.AddWithValue("@REFNO", srchStr);
                }
            }

            adpt = new OleDbDataAdapter(cmd);
            Dt = new DataTable();
            adpt.Fill(Dt);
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
            if (cmd != null)
            {
                cmd.Dispose();
            }
            adpt.Dispose();
        }
        return Dt;

    }

    public DataTable UnprocessedIndent(HCScheduleBO objHCScheduleBO, string srchStr, string type, string entitycode)
    {
        OleDbDataAdapter adpt = null;
        DataTable Dt = null;
        OleDbCommand cmd = null;
        string sql = "";
        string condition = "";

        try
        {
            if (objHCScheduleBO.Scheme.Length > 1)
            {
                condition += " AND A.PAYER_SCHEME_CODE  =? ";
            }

            if (objHCScheduleBO.HOSPITAL_ZONE.Length > 1)
            {
                condition += " AND  A.HOSPITAL_ZONE =? ";
            }
            if (objHCScheduleBO.SUBMIT_STATUS.Length > 1)
            {
                condition += " AND A.CURRENT_STATUS =? ";
            }

            if (objHCScheduleBO.HCdate != "" && objHCScheduleBO.HCtodate != "")
            {
                condition += " AND A.HC_DATE_FROM1 BETWEEN (CONVERT(datetime,?,103)) AND (CONVERT(datetime,?,103))+1";
            }
            else
            {
                //  condition += " AND A.HC_DATE_FROM1 >SYSDATETIME() -" + 15;
            }
            if (srchStr.Length > 3)
            {
                condition += " AND A.REFNO =? ";
            }
          
            if (type == "pageload")
            {
                sql = "SELECT A.* FROM(SELECT HS.REFNO,HS.HID,HS.SUBMIT_STATUS,HS.HOSPITAL_CODE,convert(varchar(10), HS.SUBMIT_TIME,103)+' '+RIGHT(convert(varchar, HS.SUBMIT_TIME,100),7) SUBMIT_TIME,convert(varchar(10), HS.APPROVE_TIME,103)+' '+RIGHT(convert(varchar,HS.APPROVE_TIME,100),7) APPROVE_TIME,PP.POLICYNAME,HS.HOSPITAL_ZONE,MH.HOSPNAME,MT.TPANAME,HS.HC_DISTRICT ,HS.HC_TALUK ,HS.HC_VILLAGE,convert(varchar(10), HS.HC_DATE_FROM,103)+' '+RIGHT(convert(varchar,HS.HC_DATE_FROM,100),7) HC_DATE_FROM, HC_DATE_FROM HC_DATE_FROM1,convert(varchar(10), HS.HC_DATE_TO,103)+' '+RIGHT(convert(varchar,HS.HC_DATE_TO,100),7) HC_DATE_TO,HS.CURRENT_STATUS,HS.SUBMIT_BY,HS.PAYER_CODE,HS.PAYER_SCHEME_CODE,(datediff(DD,HC_DATE_FROM,HC_DATE_TO)  + 1 ) as DURATION,(CONVERT(VARCHAR, DATEPART(DAY,APPROVE_TIME-SUBMIT_TIME)-1) +' '+ CONVERT(VARCHAR,DATEPART(HOUR, APPROVE_TIME-SUBMIT_TIME))+ ':'+ CONVERT(VARCHAR,DATEPART(MINUTE, APPROVE_TIME-SUBMIT_TIME))+ ':'+ CONVERT(VARCHAR,DATEPART(SECOND, APPROVE_TIME-SUBMIT_TIME)))TAT  FROM HC_SCHEDULE HS LEFT OUTER JOIN MASTERHOSPITAL MH ON  MH.HOSPCODE=HS.HOSPITAL_CODE LEFT OUTER JOIN MASTERTPA MT ON MT.TPACODE=HS.PAYER_CODE LEFT OUTER JOIN PAYER_POLICY PP ON HS.PAYER_SCHEME_CODE=PP.POLICYID ) A inner join (SELECT REFNO, max(HID)HID FROM HC_SCHEDULE  group by REFNO)B on A.REFNO=B.REFNO and A.HID=B.HID WHERE A.APPROVE_TIME IS NULL  AND A.HOSPITAL_CODE=? " + condition + "  ORDER BY A.REFNO DESC";
            }

            if (type == "Search")
            {
                sql = "SELECT A.* FROM(SELECT HS.REFNO,HS.HID,HS.SUBMIT_STATUS,HS.HOSPITAL_CODE,convert(varchar(10), HS.SUBMIT_TIME,103)+' '+RIGHT(convert(varchar, HS.SUBMIT_TIME,100),7) SUBMIT_TIME,convert(varchar(10), HS.APPROVE_TIME,103)+' '+RIGHT(convert(varchar,HS.APPROVE_TIME,100),7) APPROVE_TIME,PP.POLICYNAME,HS.HOSPITAL_ZONE,MH.HOSPNAME,MT.TPANAME,HS.HC_DISTRICT ,HS.HC_TALUK ,HS.HC_VILLAGE,convert(varchar(10), HS.HC_DATE_FROM,103)+' '+RIGHT(convert(varchar,HS.HC_DATE_FROM,100),7) HC_DATE_FROM,HC_DATE_FROM HC_DATE_FROM1,convert(varchar(10), HS.HC_DATE_TO,103)+' '+RIGHT(convert(varchar,HS.HC_DATE_TO,100),7) HC_DATE_TO,HS.CURRENT_STATUS,HS.SUBMIT_BY,HS.PAYER_CODE ,HS.PAYER_SCHEME_CODE ,(datediff(DD,HC_DATE_FROM,HC_DATE_TO) + 1 ) as DURATION,datediff(DD,SUBMIT_TIME,APPROVE_TIME) AS TAT  FROM HC_SCHEDULE HS LEFT OUTER JOIN MASTERHOSPITAL MH ON  MH.HOSPCODE=HS.HOSPITAL_CODE LEFT OUTER JOIN MASTERTPA MT ON MT.TPACODE=HS.PAYER_CODE LEFT OUTER JOIN PAYER_POLICY PP ON HS.PAYER_SCHEME_CODE=PP.POLICYID ) A inner join (SELECT REFNO, max(HID)HID FROM HC_SCHEDULE  group by REFNO)B on A.REFNO=B.REFNO and A.HID=B.HID   WHERE  A.PAYER_CODE=? AND A.HOSPITAL_CODE=? " + condition + " ORDER BY A.REFNO DESC";
            }
            if (type == "UnProcessed")
            {
                sql = "SELECT A.* FROM(SELECT HS.REFNO,HS.HID,HS.SUBMIT_STATUS,HS.HOSPITAL_CODE,convert(varchar(10), HS.SUBMIT_TIME,103)+' '+RIGHT(convert(varchar, HS.SUBMIT_TIME,100),7) SUBMIT_TIME,convert(varchar(10), HS.APPROVE_TIME,103)+' '+RIGHT(convert(varchar,HS.APPROVE_TIME,100),7) APPROVE_TIME,PP.POLICYNAME,HS.HOSPITAL_ZONE,MH.HOSPNAME,MT.TPANAME,HS.HC_DISTRICT ,HS.HC_TALUK ,HS.HC_VILLAGE,convert(varchar(10), HS.HC_DATE_FROM,103)+' '+RIGHT(convert(varchar,HS.HC_DATE_FROM,100),7) HC_DATE_FROM, HC_DATE_FROM HC_DATE_FROM1,convert(varchar(10), HS.HC_DATE_TO,103)+' '+RIGHT(convert(varchar,HS.HC_DATE_TO,100),7) HC_DATE_TO,HS.CURRENT_STATUS,HS.SUBMIT_BY,HS.PAYER_CODE,HS.PAYER_SCHEME_CODE,(datediff(DD,HC_DATE_FROM,HC_DATE_TO)  + 1 ) as DURATION,(CONVERT(VARCHAR, DATEPART(DAY,APPROVE_TIME-SUBMIT_TIME)-1) +' '+ CONVERT(VARCHAR,DATEPART(HOUR, APPROVE_TIME-SUBMIT_TIME))+ ':'+ CONVERT(VARCHAR,DATEPART(MINUTE, APPROVE_TIME-SUBMIT_TIME))+ ':'+ CONVERT(VARCHAR,DATEPART(SECOND, APPROVE_TIME-SUBMIT_TIME)))TAT  FROM HC_SCHEDULE HS LEFT OUTER JOIN MASTERHOSPITAL MH ON  MH.HOSPCODE=HS.HOSPITAL_CODE LEFT OUTER JOIN MASTERTPA MT ON MT.TPACODE=HS.PAYER_CODE LEFT OUTER JOIN PAYER_POLICY PP ON HS.PAYER_SCHEME_CODE=PP.POLICYID ) A inner join (SELECT REFNO, max(HID)HID FROM HC_SCHEDULE  group by REFNO)B on A.REFNO=B.REFNO and A.HID=B.HID WHERE A.APPROVE_TIME IS NULL AND A.PAYER_CODE=? AND A.HOSPITAL_CODE=? " + condition + "  ORDER BY A.REFNO DESC";
            }
            if (type == "Processed")
            {
                sql = "SELECT A.* FROM(SELECT HS.REFNO,HS.HID,HS.SUBMIT_STATUS,HS.HOSPITAL_CODE,convert(varchar(10), HS.SUBMIT_TIME,103)+' '+RIGHT(convert(varchar, HS.SUBMIT_TIME,100),7) SUBMIT_TIME,convert(varchar(10), HS.APPROVE_TIME,103)+' '+RIGHT(convert(varchar,HS.APPROVE_TIME,100),7) APPROVE_TIME,PP.POLICYNAME,HS.HOSPITAL_ZONE,MH.HOSPNAME,MT.TPANAME,HS.HC_DISTRICT ,HS.HC_TALUK ,HS.HC_VILLAGE,convert(varchar(10), HS.HC_DATE_FROM,103)+' '+RIGHT(convert(varchar,HS.HC_DATE_FROM,100),7) HC_DATE_FROM,HC_DATE_FROM HC_DATE_FROM1,convert(varchar(10), HS.HC_DATE_TO,103)+' '+RIGHT(convert(varchar,HS.HC_DATE_TO,100),7) HC_DATE_TO,HS.CURRENT_STATUS,HS.SUBMIT_BY ,HS.PAYER_CODE,HS.PAYER_SCHEME_CODE,(datediff(DD,HC_DATE_FROM,HC_DATE_TO) + 1 ) as DURATION,(CONVERT(VARCHAR, DATEPART(DAY,APPROVE_TIME-SUBMIT_TIME)-1) +' '+ CONVERT(VARCHAR,DATEPART(HOUR, APPROVE_TIME-SUBMIT_TIME))+ ':'+ CONVERT(VARCHAR,DATEPART(MINUTE, APPROVE_TIME-SUBMIT_TIME))+ ':'+ CONVERT(VARCHAR,DATEPART(SECOND, APPROVE_TIME-SUBMIT_TIME)))TAT  FROM HC_SCHEDULE HS LEFT OUTER JOIN MASTERHOSPITAL MH ON  MH.HOSPCODE=HS.HOSPITAL_CODE LEFT OUTER JOIN MASTERTPA MT ON MT.TPACODE=HS.PAYER_CODE LEFT OUTER JOIN PAYER_POLICY PP ON HS.PAYER_SCHEME_CODE=PP.POLICYID) A inner join (SELECT REFNO, max(HID)HID FROM HC_SCHEDULE  group by REFNO)B on A.REFNO=B.REFNO and A.HID=B.HID WHERE A.APPROVE_TIME IS NOT NULL AND A.PAYER_CODE=? AND A.HOSPITAL_CODE=? " + condition + " ORDER BY A.REFNO DESC";
            }

            if (type == "All")
            {
                sql = "SELECT A.* FROM(SELECT HS.REFNO,HS.HID,HS.SUBMIT_STATUS,HS.HOSPITAL_CODE,convert(varchar(10), HS.SUBMIT_TIME,103)+' '+RIGHT(convert(varchar, HS.SUBMIT_TIME,100),7) SUBMIT_TIME,convert(varchar(10), HS.APPROVE_TIME,103)+' '+RIGHT(convert(varchar,HS.APPROVE_TIME,100),7) APPROVE_TIME,PP.POLICYNAME,HS.HOSPITAL_ZONE,MH.HOSPNAME,MT.TPANAME,HS.HC_DISTRICT ,HS.HC_TALUK ,HS.HC_VILLAGE,convert(varchar(10), HS.HC_DATE_FROM,103)+' '+RIGHT(convert(varchar,HS.HC_DATE_FROM,100),7) HC_DATE_FROM,HC_DATE_FROM HC_DATE_FROM1,convert(varchar(10), HS.HC_DATE_TO,103)+' '+RIGHT(convert(varchar,HS.HC_DATE_TO,100),7) HC_DATE_TO,HS.CURRENT_STATUS,HS.SUBMIT_BY,HS.PAYER_CODE,HS.PAYER_SCHEME_CODE ,(datediff(DD,HC_DATE_FROM,HC_DATE_TO)+ 1 ) as DURATION,(CONVERT(VARCHAR, DATEPART(DAY,APPROVE_TIME-SUBMIT_TIME)-1) +' '+ CONVERT(VARCHAR,DATEPART(HOUR, APPROVE_TIME-SUBMIT_TIME))+ ':'+ CONVERT(VARCHAR,DATEPART(MINUTE, APPROVE_TIME-SUBMIT_TIME))+ ':'+ CONVERT(VARCHAR,DATEPART(SECOND, APPROVE_TIME-SUBMIT_TIME)))TAT  FROM HC_SCHEDULE HS LEFT OUTER JOIN MASTERHOSPITAL MH ON  MH.HOSPCODE=HS.HOSPITAL_CODE LEFT OUTER JOIN MASTERTPA MT ON MT.TPACODE=HS.PAYER_CODE LEFT OUTER JOIN PAYER_POLICY PP ON HS.PAYER_SCHEME_CODE=PP.POLICYID  ) A inner join (SELECT REFNO, max(HID)HID FROM HC_SCHEDULE  group by REFNO)B on A.REFNO=B.REFNO and A.HID=B.HID WHERE  A.PAYER_CODE=? AND A.HOSPITAL_CODE=? " + condition + " ORDER BY A.REFNO DESC";
            }
            cmd = new OleDbCommand(sql, conn);
            if (type != "pageload")
            {
                cmd.Parameters.AddWithValue("@PAYER_CODE", objHCScheduleBO.PAYER_CODE);
            }
            cmd.Parameters.AddWithValue("@HOSPITAL_CODE", entitycode);

            if (objHCScheduleBO.Scheme.Length > 1)
            {
                cmd.Parameters.AddWithValue("@PAYER_SCHEME_CODE", objHCScheduleBO.Scheme);
            }
            if (objHCScheduleBO.HOSPITAL_ZONE.Length > 1)
            {
                cmd.Parameters.AddWithValue("@HOSPITAL_ZONE", objHCScheduleBO.HOSPITAL_ZONE);
            }

            if (objHCScheduleBO.SUBMIT_STATUS.Length > 1)
            {
                cmd.Parameters.AddWithValue("@SUBMIT_STATUS", objHCScheduleBO.SUBMIT_STATUS);
            }
            if (objHCScheduleBO.HCdate.Length == 10 && objHCScheduleBO.HCtodate.Length == 10)
            {
                cmd.Parameters.AddWithValue("@HC_DATE_FROM", objHCScheduleBO.HCdate);
                cmd.Parameters.AddWithValue("@HC_DATE_TO", objHCScheduleBO.HCtodate);
            }
            if (type == "Search")
            {
                if (srchStr.Length > 3)
                {
                    cmd.Parameters.AddWithValue("@REFNO", srchStr);
                }
            }

            adpt = new OleDbDataAdapter(cmd);
            Dt = new DataTable();
            adpt.Fill(Dt);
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
            if (cmd != null)
            {
                cmd.Dispose();
            }
            adpt.Dispose();
        }
        return Dt;

    }
    #endregion
}
