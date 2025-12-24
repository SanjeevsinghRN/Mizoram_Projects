using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Data.OleDb;
using System.Data.SqlClient;

/// <summary>
/// Summary description for HealthCampsDAL
/// </summary>
public class HealthCampsDAL
{
    #region PRIVATE FIELD
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    SqlConnection conn1 = new SqlConnection(ConfigurationManager.ConnectionStrings["SQLConn2"].ConnectionString);
    #endregion

    #region CONSTRUCTORS
    public HealthCampsDAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PUBLIC METHODS
    public DataTable FillHealthCamps(string btntype, string HospCode, string zone, string district, string speciality, string status, string searchstr, string fromdate, string todate, string entitycode, string userrole)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        string condquery = "";
        string type = "string";
        string StrCondition = "";
        string condition1 = "";
        string dateQuery = "";
        //need to remove the hardcode entitycode once query 
        //entitycode = "hccordinator";
        try
        {
            switch (btntype)
            {
                case "pageload":
                    dateQuery += " AND A.SUBMIT_TIME > GETDATE()-15 ";
                 //   condition1 += " AND  (A.APPROVE_STATUS in ('NEED MORE INFO','SUBMIT INFO','OBJECT','ACCEPT')) ";
                    condition1 += " AND  (A.SUBMIT_STATUS in ('APPROVED')) ";
                    break;
                case "unprocessed":
                    dateQuery += " AND A.SUBMIT_TIME > GETDATE()-15 ";
                    condition1 += " AND  (A.APPROVE_STATUS in ('NEED MORE INFO','SUBMIT INFO','OBJECT','ACCEPT'))";
                    break;
                case "processed":
                    dateQuery += " AND a.SUBMIT_TIME > GETDATE()-15 ";
                    condition1 += " AND (A.SUBMIT_STATUS in ('SUBMIT','SUBMIT INFO','RECONSIDER','NEED MORE INFO','APPROVED','DENIED','CANCEL')) AND A.APPROVE_STATUS IS NULL ";
                    break;
                case "unsubmitted":
                    dateQuery += " AND a.SUBMIT_TIME > GETDATE()-15 ";
                    condition1 += " AND (A.SUBMIT_STATUS is NULL AND A.APPROVE_STATUS IS NULL) ";
                    break;
                case "alltransactions":
                    dateQuery += " AND a.SUBMIT_TIME > GETDATE()-15 ";
                    // condition1 += " AND (A.SUBMIT_STATUS is NULL OR A.SUBMIT_STATUS in ('SUBMIT','SUBMIT INFO','RECONSIDER') OR a.APPROVE_STATUS in ('NEED MORE INFO','ACCEPT','OBJECT','CANCEL')) ";                                      
                    break;
                case "ApprovedSchedules":
                    dateQuery += " AND A.SUBMIT_STATUS='APPROVED' ";
                    break;
                case "Cancelled":
                    dateQuery += " AND A.SUBMIT_STATUS='CANCEL' ";
                    break;
                case "WeeklySchedules":
                    dateQuery += " AND CAST(A.HC_DATE_FROM AS DATETIME) >GETDATE()-7 AND CAST(A.HC_DATE_FROM AS DATETIME)<GETDATE()+7  AND A.SUBMIT_STATUS='APPROVED'";
                    break;
                case "search":
                    if (searchstr.Length > 2)
                    {
                        long mob;
                        if (Int64.TryParse(searchstr, out mob))
                        {
                            condquery += " AND A.CONTACT_NO=? ";
                            type = "number";
                        }
                        else
                        {
                            condquery += " AND UPPER(A.REFNO)=? ";
                        }
                    }
                    break;
            }
            if (HospCode.Length > 0)
            {
                StrCondition += " AND A.HOSPITAL_CODE=? ";
            }
            if (zone.Length > 0)
            {
                StrCondition += " AND A.HOSPITAL_ZONE=? ";
            }
            if (district.Length > 0)
            {
                StrCondition += " AND A.HC_DISTRICT=? ";
            }
            if (status.Length > 0)
            {
                StrCondition += " AND A.CURRENT_STATUS=? ";
            }
            if (fromdate.Length == 10 && todate.Length == 10 && fromdate.Contains("/") && todate.Contains("/"))
            {
                StrCondition += " AND A.HC_DATE_FROM >= CONVERT(DATETIME,?,103) AND A.HC_DATE_TO <= CONVERT(DATETIME,?,103) ";
                dateQuery = "";
            }
            string sql = "";
            if (speciality.Length > 0)
            {
                sql = @"select I.REFNO REFNO,I.HID,I.ENTITYNAME ENTITYNAME,I.HC_TALUK TALUK,I.HC_DISTRICT DISTRICT,
                        I.HC_VILLAGE VILLAGE,I.DOCNAME CAMPDOCTOR,I.CONTACT_NO PHONE1,I.HEALTH_CAMP_TYPE CAMPTYPE,
                        CONVERT(VARCHAR(10),I.HC_DATE_FROM,103) FROMDATE,CONVERT(VARCHAR(10),I.HC_DATE_TO,103) TODATE,
                        I.CURRENT_STATUS CURRENTSTATUS,I.HOSPITAL_ZONE ZONE,I.REMINDED_BY REMINDEDBY,
                        (CONVERT(VARCHAR(10),I.REMINDED_TIME,103)+' '+RIGHT(CONVERT(VARCHAR,I.REMINDED_TIME,100),7)) REMINDEDTIME,I.SUBMIT_BY PAYERUSER,I.SUBMIT_STATUS,I.APPROVE_BY PROVIDERUSER,I.BILLREFNO,i.HOSPNAME from (select G.*,H.DOCNAME from 
                        ((select E.*,F.HOSPNAME from((select Y.*,D.ENTITYNAME from ((SELECT C.*,NW.BILLREFNO FROM ((select A.REFNO,A.HID,A.PAYER_CODE,A.HOSPITAL_ZONE,A.HC_TALUK,A.HC_DISTRICT,A.HC_VILLAGE,A.CAMP_DR_ID,A.CONTACT_NO,
                        A.HC_DATE_FROM,A.HC_DATE_TO,A.HOSPITAL_CODE,A.HEALTH_CAMP_TYPE,A.CURRENT_STATUS,A.REMINDED_BY,A.REMINDED_TIME,A.SUBMIT_BY,A.SUBMIT_STATUS,A.APPROVE_BY from HC_SCHEDULE A inner join (select A.REFNO,MAX(A.HId)HID from HC_SCHEDULE A group by A.REFNO)B
                        on A.REFNO=b.REFNO and a.HID=B.HID where PAYER_CODE=?" + condquery + " " + condition1 + " " + dateQuery + " " + " " + StrCondition +
                        @")C LEFT OUTER JOIN (SELECT REFNO BILLREFNO FROM HC_BILL) NW ON C.REFNO=NW.BILLREFNO ))Y left outer join (select ENTITYNAME,ENTITYCODE from POWER_ENTITYVIEW ) D 
                        on Y.PAYER_CODE=D.ENTITYCODE ))E left outer join (select HOSPCODE,HOSPNAME from MASTERHOSPITAL)F
                        on E.HOSPITAL_CODE=F.Hospcode))G left outer join (select FIELDDOCID,DOCNAME from MASTER_FIELDDOCTOR)H
                        on G.CAMP_DR_ID = H.FIELDDOCID))I inner join (select REFNO,HID from HC_SCHEDULE_SPECIALITY_AFF where SPECIALITY_ID=(SELECT CategoryId SPECIALITYID FROM PaclageCategoryMaster WHERE EntityCode=? AND CategoryName=?))J
                        on I.REFNO=j.REFNO and I.HID=J.HID ORDER BY I.REFNO DESC";
            }
            else
            {
                sql = @"select G.REFNO REFNO,G.HID,G.ENTITYNAME ENTITYNAME,G.HC_TALUK TALUK,G.HC_DISTRICT DISTRICT,
                        G.HC_VILLAGE VILLAGE,H.DOCNAME CAMPDOCTOR,G.CONTACT_NO PHONE1,G.HEALTH_CAMP_TYPE CAMPTYPE,
                        CONVERT(VARCHAR(10),G.HC_DATE_FROM,103) FROMDATE,CONVERT(VARCHAR(10),G.HC_DATE_TO,103) TODATE,
                        G.CURRENT_STATUS CURRENTSTATUS,G.HOSPITAL_ZONE ZONE,G.REMINDED_BY REMINDEDBY,
                        (CONVERT(VARCHAR(10),G.REMINDED_TIME,103)+' '+RIGHT(CONVERT(VARCHAR,G.REMINDED_TIME,100),7)) REMINDEDTIME,G.SUBMIT_BY PAYERUSER,G.SUBMIT_STATUS,
                        G.APPROVE_BY PROVIDERUSER,G.BILLREFNO,G.HOSPNAME from ((select E.*,F.HOSPNAME from
                        ((select Y.*,D.ENTITYNAME from ((SELECT C.*,NW.BILLREFNO FROM ((select A.REFNO,A.HID,A.PAYER_CODE,A.HOSPITAL_ZONE,A.HC_TALUK,A.HC_DISTRICT,A.HC_VILLAGE,A.CAMP_DR_ID,A.CONTACT_NO,
                        A.HC_DATE_FROM,A.HC_DATE_TO,A.HOSPITAL_CODE,A.HEALTH_CAMP_TYPE,A.CURRENT_STATUS,A.REMINDED_BY,A.REMINDED_TIME,A.SUBMIT_BY,A.SUBMIT_STATUS,
                        A.APPROVE_BY from HC_SCHEDULE A inner join (select A.REFNO,MAX(A.HId)HID from HC_SCHEDULE A group by A.REFNO)B
                        on A.REFNO=b.REFNO and a.HID=B.HID where PAYER_CODE=?" + condquery + " " + StrCondition + " " + condition1 + " " + dateQuery + " " +
                        @")C LEFT OUTER JOIN (SELECT REFNO BILLREFNO FROM HC_BILL) NW ON C.REFNO=NW.BILLREFNO
                        ))Y left outer join (select ENTITYNAME,ENTITYCODE from POWER_ENTITYVIEW ) D on Y.PAYER_CODE=D.ENTITYCODE))E left outer join (select HOSPCODE,HOSPNAME from MASTERHOSPITAL)F
                        on E.HOSPITAL_CODE=F.Hospcode))G left outer join (select FIELDDOCID,DOCNAME from MASTER_FIELDDOCTOR)H on G.CAMP_DR_ID = H.FIELDDOCID) ORDER BY G.REFNO DESC
                        ";
            }
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            if (btntype == "search")
            {
                if (searchstr.Length > 2)
                {
                    if (type == "number")
                    {
                        cmd.Parameters.AddWithValue("@searchkey", searchstr);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@searchkey", searchstr);
                    }
                }
            }
            if (HospCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@HOSPCODE", HospCode);
            }
            if (zone.Length > 0)
            {
                cmd.Parameters.AddWithValue("@zone", zone);
            }
            if (district.Length > 0)
            {
                cmd.Parameters.AddWithValue("@district", district);
            }
            if (status.Length > 0)
            {
                cmd.Parameters.AddWithValue("@status", status);
            }
            if (fromdate.Length == 10 && todate.Length == 10)
            {
                cmd.Parameters.AddWithValue("@fromdate", fromdate);
                cmd.Parameters.AddWithValue("@todate", todate);
            }
            if (speciality.Length > 0)
            {
                cmd.Parameters.AddWithValue("@entitycode", entitycode);
                cmd.Parameters.AddWithValue("@speciality", speciality);
            }
            dt = new DataTable();
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (adpt != null) { adpt.Dispose(); }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable GetStatus(string userrole, string workflow)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        try
        {
            string sql = "SELECT STATUS_CODE,STATUS_DETAIL from HC_STATUS_BY_ROLE WHERE USER_ROLE=? AND WORKFLOW=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@userrole", userrole);
            cmd.Parameters.AddWithValue("@workflow", workflow);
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
            if (cmd != null) { cmd.Dispose(); }
            if (adpt != null) { adpt.Dispose(); }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable GetStatusInbox(string workflow, string userid)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        try
        {
            //string sql = "SELECT STATUS_CODE,STATUS_DETAIL from HC_STATUS_BY_ROLE WHERE WORKFLOW=?";
            string sql = "select STATUS_CODE,STATUS_DETAIL from HC_STATUS_BY_ROLE where USER_ROLE =? and WORKFLOW in('SCHEDULE','INDENT')";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@USER_ROLE", userid);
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
            if (cmd != null) { cmd.Dispose(); }
            if (adpt != null) { adpt.Dispose(); }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable GetScheduleSubmitTime(string entitycode)
    {
        DataTable dt;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        try
        {
            //string sql = "select REF_NO,HID,SUBMIT_TIME,(SELECT EMAIL FROM MASTERHOSPITAL WHERE HOSPCODE=(SELECT HOSPITAL_CODE FROM HC_SCHEDULE WHERE PAYER_CODE=?)) EMAIL from HC_SCHEDULE where PAYER_CODE=?";
            string sql = @"SELECT  a.REFNO,a.HC_DATE_FROM ,a.HC_DATE_TO,a.HC_TIME,b.EMAIL  FROM HC_SCHEDULE a left outer join MASTERHOSPITAL b on
                            a.HOSPITAL_CODE = b.HOSPCODE where PAYER_CODE=? AND a.APPROVE_STATUS='ACCEPT' group by a.REFNO,a.HC_DATE_FROM ,a.HC_DATE_TO,a.HC_TIME,b.EMAIL";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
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
            if (cmd != null) { cmd.Dispose(); }
            if (adpt != null) { adpt.Dispose(); }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable GetReminderTimeGap(string entitycode)
    {
        DataTable dt;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        try
        {
            string sql = "select REMINDER_MIN_GAP,REMINDER_MAX_GAP from HC_SCHEDULE_REMINDER_TIME_GAP_MASTER where ENTITY_CODE=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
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
            if (cmd != null) { cmd.Dispose(); }
            if (adpt != null) { adpt.Dispose(); }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public void UpdateRemindedByandTime(string user, DataTable table)
    {
        SqlCommand cmd = null;
        try
        {
            //string sql = "UPDATE HC_SCHEDULE SET REMINDED_BY=?,REMINDED_TIME=GETDATE() where REF_NO=? AND HID=?";            
            cmd = new SqlCommand("HEALTHCAMPS$UPDATE_REMINDERS", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            SqlParameter param = cmd.Parameters.AddWithValue("@refnoArr", SqlDbType.Structured);
            param.Value = table;
            cmd.Parameters.AddWithValue("@username", user);
            conn1.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (conn1.State == ConnectionState.Open)
            {
                conn1.Close();
            }
        }
    }

    public DataTable GetSpecialityList(string refno, string hid)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        try
        {
            //string sql = @"SELECT A.SPECIALITYNAME SPECIALITY FROM MEDICALSPECIALITY A INNER JOIN HC_SCHEDULE_SPECIALITY_AFF B ON  A.SPECIALITYID = B.SPECIALITY_ID WHERE REFNO=? AND HID=?";
            string sql = "SELECT A.CategoryName  SPECIALITY FROM PaclageCategoryMaster A INNER JOIN HC_SCHEDULE_SPECIALITY_AFF B ON A.CategoryId = B.SPECIALITY_ID WHERE REFNO=? AND HID=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vREFNO", refno);
            cmd.Parameters.AddWithValue("@vHID", hid);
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
            if (cmd != null) { cmd.Dispose(); }
            if (adpt != null) { adpt.Dispose(); }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable GetRefNoAuto()
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        string sql = "";
        string entitytype = Convert.ToString(HttpContext.Current.Session["entitytype"]);
        string entitycode = Convert.ToString(HttpContext.Current.Session["entitycode"]);
        try
        {
            if (entitytype.Contains("T"))
            {
                sql = "SELECT DISTINCT(REFNO) FROM HC_SCHEDULE WHERE PAYER_CODE=?";
            }
            else if (entitytype.Contains("H"))
            {
                sql = "SELECT DISTINCT(REFNO) FROM HC_SCHEDULE WHERE HOSPITAL_CODE=?";
            }
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vEntityCode", entitycode);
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
            if (cmd != null) { cmd.Dispose(); }
            if (adpt != null) { adpt.Dispose(); }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }


    public DataTable GetUnprocessedIndent(string btntype, string HospCode, string zone, string district, string speciality, string status, string searchstr, string fromdate, string todate, string entitycode, string userrole)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        string condquery = "";
        string type = "string";
        string StrCondition = "";
        string condition1 = "";
        string dateQuery = "";
        try
        {
            switch (btntype)
            {
                case "search":
                    if (searchstr.Length > 2)
                    {
                        long mob;
                        if (Int64.TryParse(searchstr, out mob))
                        {
                            condquery += " AND A.CONTACT_NO=? ";
                            type = "number";
                        }
                        else
                        {
                            condquery += " AND UPPER(A.REFNO)=? ";
                        }
                    }
                    break;
            }
            if (HospCode.Length > 0)
            {
                StrCondition += " AND A.HOSPITAL_CODE=? ";
            }
            if (zone.Length > 0)
            {
                StrCondition += " AND A.HOSPITAL_ZONE=? ";
            }
            if (district.Length > 0)
            {
                StrCondition += " AND A.HC_DISTRICT=? ";
            }
            if (status.Length > 0)
            {
                StrCondition += " AND A.CURRENT_STATUS=? ";
            }
            if (fromdate.Length == 10 && todate.Length == 10 && fromdate.Contains("/") && todate.Contains("/"))
            {
                StrCondition += " AND A.HC_DATE_FROM >= CONVERT(DATETIME,?,103) AND A.HC_DATE_TO <= CONVERT(DATETIME,?,103) ";
                dateQuery = "";
            }
            string sql = "";
            if (speciality.Length > 0)
            {
                sql = @"Select z.* from (select I.REFNO REFNO,I.HID,I.ENTITYNAME ENTITYNAME,I.HC_TALUK TALUK,I.HC_DISTRICT DISTRICT,
                        I.HC_VILLAGE VILLAGE,I.DOCNAME CAMPDOCTOR,I.CONTACT_NO PHONE1,I.HEALTH_CAMP_TYPE CAMPTYPE,
                        CONVERT(VARCHAR(10),I.HC_DATE_FROM,103) FROMDATE,CONVERT(VARCHAR(10),I.HC_DATE_TO,103) TODATE,
                        I.CURRENT_STATUS CURRENTSTATUS,I.HOSPITAL_ZONE ZONE,I.REMINDED_BY REMINDEDBY,
                        (CONVERT(VARCHAR(10),I.REMINDED_TIME,103)+' '+RIGHT(CONVERT(VARCHAR,I.REMINDED_TIME,100),7)) REMINDEDTIME,I.SUBMIT_BY PAYERUSER,I.APPROVE_BY PROVIDERUSER,I.BILLREFNO,i.HOSPNAME,i.IS_INDENT from (select G.*,H.DOCNAME from 
                        ((select E.*,F.HOSPNAME from((select Y.*,D.ENTITYNAME from ((SELECT C.*,NW.BILLREFNO FROM ((select A.REFNO,A.HID,A.PAYER_CODE,A.HOSPITAL_ZONE,A.HC_TALUK,A.HC_DISTRICT,A.HC_VILLAGE,A.CAMP_DR_ID,A.CONTACT_NO,
                        A.HC_DATE_FROM,A.HC_DATE_TO,A.HOSPITAL_CODE,A.HEALTH_CAMP_TYPE,A.CURRENT_STATUS,A.REMINDED_BY,A.REMINDED_TIME,A.SUBMIT_BY,A.APPROVE_BY,a.IS_INDENT from HC_SCHEDULE A inner join (select A.REFNO,MAX(A.HId)HID from HC_SCHEDULE A group by A.REFNO)B
                        on A.REFNO=b.REFNO and a.HID=B.HID where PAYER_CODE=?" + condquery + " " + condition1 + " " + dateQuery + " " + " " + StrCondition +
                        @")C LEFT OUTER JOIN (SELECT REFNO BILLREFNO FROM HC_BILL) NW ON C.REFNO=NW.BILLREFNO ))Y left outer join (select ENTITYNAME,ENTITYCODE from POWER_ENTITYVIEW ) D 
                        on Y.PAYER_CODE=D.ENTITYCODE ))E left outer join (select HOSPCODE,HOSPNAME from MASTERHOSPITAL)F
                        on E.HOSPITAL_CODE=F.Hospcode))G left outer join (select FIELDDOCID,DOCNAME from MASTER_FIELDDOCTOR)H
                        on G.CAMP_DR_ID = H.FIELDDOCID))I inner join (select REFNO,HID from HC_SCHEDULE_SPECIALITY_AFF where SPECIALITY_ID=(SELECT CategoryId SPECIALITYID FROM PaclageCategoryMaster WHERE CategoryName=?))J on I.REFNO=j.REFNO and I.HID=J.HID )Z
                        INNER JOIN HC_INDENTINFO HI ON Z.REFNO=HI.REFNO where z.IS_INDENT='0'  ORDER BY Z.REFNO DESC";
            }
            else
            {
                sql = @"Select z.* from (select G.REFNO REFNO,G.HID,G.ENTITYNAME ENTITYNAME,G.HC_TALUK TALUK,G.HC_DISTRICT DISTRICT,
                        G.HC_VILLAGE VILLAGE,H.DOCNAME CAMPDOCTOR,G.CONTACT_NO PHONE1,G.HEALTH_CAMP_TYPE CAMPTYPE,
                        CONVERT(VARCHAR(10),G.HC_DATE_FROM,103) FROMDATE,CONVERT(VARCHAR(10),G.HC_DATE_TO,103) TODATE,
                        G.CURRENT_STATUS CURRENTSTATUS,G.HOSPITAL_ZONE ZONE,G.REMINDED_BY REMINDEDBY,
                        (CONVERT(VARCHAR(10),G.REMINDED_TIME,103)+' '+RIGHT(CONVERT(VARCHAR,G.REMINDED_TIME,100),7)) REMINDEDTIME,G.SUBMIT_BY PAYERUSER,IS_INDENT,
                        G.APPROVE_BY PROVIDERUSER,G.BILLREFNO,G.HOSPNAME from ((select E.*,F.HOSPNAME from
                        ((select Y.*,D.ENTITYNAME from ((SELECT C.*,NW.BILLREFNO FROM ((select A.REFNO,A.HID,A.PAYER_CODE,A.HOSPITAL_ZONE,A.HC_TALUK,A.HC_DISTRICT,A.HC_VILLAGE,A.CAMP_DR_ID,A.CONTACT_NO,
                        A.HC_DATE_FROM,A.HC_DATE_TO,A.HOSPITAL_CODE,A.HEALTH_CAMP_TYPE,A.CURRENT_STATUS,A.REMINDED_BY,A.REMINDED_TIME,A.SUBMIT_BY,
                        A.APPROVE_BY,a.IS_INDENT from HC_SCHEDULE A inner join (select A.REFNO,MAX(A.HId)HID from HC_SCHEDULE A group by A.REFNO)B
                        on A.REFNO=b.REFNO and a.HID=B.HID where PAYER_CODE=?" + condquery + " " + StrCondition + " " + condition1 + " " + dateQuery + " " +
                        @")C LEFT OUTER JOIN (SELECT REFNO BILLREFNO FROM HC_BILL) NW ON C.REFNO=NW.BILLREFNO))Y left outer join (select ENTITYNAME,ENTITYCODE from POWER_ENTITYVIEW ) D on Y.PAYER_CODE=D.ENTITYCODE))E left outer join (select HOSPCODE,HOSPNAME from MASTERHOSPITAL)F
                        on E.HOSPITAL_CODE=F.Hospcode))G left outer join (select FIELDDOCID,DOCNAME from MASTER_FIELDDOCTOR)H on G.CAMP_DR_ID = H.FIELDDOCID) 
                        )Z INNER JOIN HC_INDENTINFO HI ON Z.REFNO=HI.REFNO where Z.IS_INDENT='0' ORDER BY Z.REFNO DESC";
            }
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            if (btntype == "search")
            {
                if (searchstr.Length > 2)
                {
                    if (type == "number")
                    {
                        cmd.Parameters.AddWithValue("@searchkey", searchstr);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@searchkey", searchstr);
                    }
                }
            }
            if (HospCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@HOSPCODE", HospCode);
            }
            if (zone.Length > 0)
            {
                cmd.Parameters.AddWithValue("@zone", zone);
            }
            if (district.Length > 0)
            {
                cmd.Parameters.AddWithValue("@district", district);
            }
            if (status.Length > 0)
            {
                cmd.Parameters.AddWithValue("@status", status);
            }
            if (fromdate.Length == 10 && todate.Length == 10)
            {
                cmd.Parameters.AddWithValue("@fromdate", fromdate);
                cmd.Parameters.AddWithValue("@todate", todate);
            }
            if (speciality.Length > 0)
            {
                cmd.Parameters.AddWithValue("@speciality", speciality);
            }
            dt = new DataTable();
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (adpt != null) { adpt.Dispose(); }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable GetNCDCamp(string btntype, string HospCode, string zone, string district, string speciality, string status, string searchstr, string fromdate, string todate, string entitycode, string userrole)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        string condquery = "";
        string type = "string";
        string StrCondition = "";
        string condition1 = "";
        string dateQuery = "";
        try
        {
            switch (btntype)
            {
                case "search":
                    if (searchstr.Length > 2)
                    {
                        condquery += " AND UPPER(A.REFNO)=? ";
                    }
                    break;
            }
            if (HospCode.Length > 0)
            {
                StrCondition += " AND A.HOSPITAL_CODE=? ";
            }
            if (zone.Length > 0)
            {
                StrCondition += " AND A.HOSPITAL_ZONE=? ";
            }
            if (district.Length > 0)
            {
                StrCondition += " AND A.HC_DISTRICT=? ";
            }
            if (status.Length > 0)
            {
                StrCondition += " AND A.CURRENT_STATUS=? ";
            }
            if (fromdate.Length == 10 && todate.Length == 10 && fromdate.Contains("/") && todate.Contains("/"))
            {
                StrCondition += " AND A.HC_DATE_FROM >= CONVERT(DATETIME,?,103) AND A.HC_DATE_TO <= CONVERT(DATETIME,?,103) ";
                dateQuery = "";
            }

            string sql = @"select H.HOSPNAME,A.*,convert(varchar(10), A.HC_DATE_FROM,103) HC_FROM_DATE,convert(varchar(10), A.HC_DATE_TO,103) HC_TO_DATE from NCD_SCHEDULE A
                            inner join (select A.REFNO,MAX(A.HId)HID from NCD_SCHEDULE A group by A.REFNO) B on B.REFNO=A.REFNO and B.HID=A.HID
                            inner join POWER_ENTITYVIEW e on e.ENTITYCODE=A.PAYER_CODE
                            left outer join MASTERHOSPITAL h on h.HOSPCODE=a.HOSPITAL_CODE 
                            where A.PAYER_CODE=? " + condquery + StrCondition;
            
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            if (btntype == "search")
            {
                if (searchstr.Length > 2)
                {
                    cmd.Parameters.AddWithValue("@searchkey", searchstr);
                }
            }
            if (HospCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@HOSPCODE", HospCode);
            }
            if (zone.Length > 0)
            {
                cmd.Parameters.AddWithValue("@zone", zone);
            }
            if (district.Length > 0)
            {
                cmd.Parameters.AddWithValue("@district", district);
            }
            if (status.Length > 0)
            {
                cmd.Parameters.AddWithValue("@status", status);
            }
            if (fromdate.Length == 10 && todate.Length == 10)
            {
                cmd.Parameters.AddWithValue("@fromdate", fromdate);
                cmd.Parameters.AddWithValue("@todate", todate);
            }
            dt = new DataTable();
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (adpt != null) { adpt.Dispose(); }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }
    #endregion
}
