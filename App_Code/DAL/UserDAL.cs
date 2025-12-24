using System;
using System.Data;
using System.Data.OleDb;
using System.Configuration;
using Encrypt;
using System.Data.SqlClient;

public class UserDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    SqlConnection conn1 = new SqlConnection(ConfigurationManager.ConnectionStrings["sqlConn2"].ConnectionString);
    #endregion

    #region CONSTRUCTOR
    public UserDAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PUBLIC METHODS

    public void UpdateUserLoginDetails(logindetails objlogindetailsBO)
    {
        OleDbCommand cmdLogin = null;
        OleDbCommand cmdLogintrail = null;
        DateTime currentDT = DateTime.Now;
        DateTime addDt = currentDT.AddMinutes(30);
        try
        {
            string updateQuery = "Update logindetails set lastlogindate = ? where userid =?";
            cmdLogin = new OleDbCommand(updateQuery, conn);
            cmdLogin.Parameters.AddWithValue("@lastlogintime", currentDT);
            cmdLogin.Parameters.AddWithValue("@userid", objlogindetailsBO.USERID);

            cmdLogintrail = new OleDbCommand("LOGINTRAIL_PROC", conn);
            cmdLogintrail.CommandType = CommandType.StoredProcedure;
            cmdLogintrail.Parameters.AddWithValue("@LOGINTIME_PM", currentDT);
            cmdLogintrail.Parameters.AddWithValue("@LOGOUTTIME_PM", addDt);
            cmdLogintrail.Parameters.AddWithValue("@user_id", objlogindetailsBO.USERID);
            conn.Open();
            cmdLogin.ExecuteNonQuery();
            cmdLogintrail.ExecuteNonQuery();

        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmdLogin != null) cmdLogin.Dispose();
            if (cmdLogintrail != null) cmdLogintrail.Dispose();
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
        }
    }

	public void UpdateUserLoginDetails(logindetails objlogindetailsBO, string ipAddress)
    {
        SqlCommand cmdLogin = null;
        SqlCommand cmdLogintrail = null;
        DateTime currentDT = DateTime.Now;
        DateTime addDt = currentDT.AddMinutes(30);
        try
        {
            string updateQuery = "Update logindetails set lastlogindate =@lastlogintime where userid =@userid";
            cmdLogin = new SqlCommand(updateQuery, conn1);
            cmdLogin.Parameters.AddWithValue("@lastlogintime", currentDT);
            cmdLogin.Parameters.AddWithValue("@userid", objlogindetailsBO.USERID);

            cmdLogintrail = new SqlCommand("LOGINTRAILAndIP_PROC", conn1);
            cmdLogintrail.CommandType = CommandType.StoredProcedure;
            cmdLogintrail.Parameters.AddWithValue("@LOGINTIME_PM", currentDT);
            cmdLogintrail.Parameters.AddWithValue("@LOGOUTTIME_PM", addDt);
            cmdLogintrail.Parameters.AddWithValue("@user_id", objlogindetailsBO.USERID);
            cmdLogintrail.Parameters.AddWithValue("@id_address", Convert.ToString(ipAddress));
            conn1.Open();
            cmdLogin.ExecuteNonQuery();
            cmdLogintrail.ExecuteNonQuery();

        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmdLogin != null) cmdLogin.Dispose();
            if (cmdLogintrail != null) cmdLogintrail.Dispose();
            if (conn1.State == ConnectionState.Open)
            {
                conn1.Close();
            }
        }
    }

    public void SetFailedAttempt(string userid)
    {
        SqlCommand resetNoAttemptsCmd = null;
        try
        {
            string resetNoAttempts = "POWER_MANAGEUSER_FAILEDATTEMPT"; //"Update LoginDetails set FAILEDATTEMPT = 0 where userid = @userid";           
            resetNoAttemptsCmd = new SqlCommand(resetNoAttempts, conn1);
            resetNoAttemptsCmd.CommandType = CommandType.StoredProcedure;
            resetNoAttemptsCmd.Parameters.AddWithValue("@FAILEDATTEMPT", "0");
            resetNoAttemptsCmd.Parameters.AddWithValue("@userid", userid);
            conn1.Open();
            resetNoAttemptsCmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (resetNoAttemptsCmd != null) resetNoAttemptsCmd.Dispose();
            if (conn1.State == ConnectionState.Open)
            {
                conn1.Close();
            }
        }
    }

    public string GetUrl(string entitytype, string userRole)
    {
        OleDbCommand entityURLCmd = null;
        OleDbDataReader entityURLDR = null;
        string URL = "";
        try
        {
            string cmdString = "Select URL from Entity_URL with (nolock) where Entitytype = ? and Role =?";
            entityURLCmd = new OleDbCommand(cmdString, conn);
            entityURLCmd.Parameters.AddWithValue("@Entitytype", entitytype);
            entityURLCmd.Parameters.AddWithValue("@Role", userRole);
            conn.Open();
            entityURLDR = entityURLCmd.ExecuteReader();
            if (entityURLDR.Read())
            {
                URL = entityURLDR["URL"].ToString();
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (entityURLDR != null)
            {
                entityURLDR.Close();
                entityURLDR.Dispose();
            }
            if (entityURLCmd != null) entityURLCmd.Dispose();
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
        }
        return URL;
    }

    public logindetails GetUserInfo(string userid)
    {
        SqlDataReader dr = null;
        SqlCommand selectCmd = null;
        logindetails Objlogindetails = null;
        try
        {
            string selectString = "select * from logindetails with (nolock) where userid =@userid ";
            selectCmd = new SqlCommand(selectString, conn1);
            selectCmd.Parameters.AddWithValue("@userid", userid);
            conn1.Open();
            dr = selectCmd.ExecuteReader();
            if (dr.Read())
            {
                Objlogindetails = new logindetails();
                Objlogindetails.USERNAME = dr["username"].ToString();
                Objlogindetails.USERID = dr["userid"].ToString();
                Objlogindetails.PASSWORD = dr["password"].ToString();
                Objlogindetails.ENTITYTYPE = dr["entitytype"].ToString();
                Objlogindetails.ENTITYCODE = dr["entitycode"].ToString();
                Objlogindetails.LASTLOGINDATE = dr["LASTLOGINDATE"].ToString();
                Objlogindetails.ACTIVE = dr["active"].ToString();
                Objlogindetails.USERROLE = dr["userrole"].ToString();
                Objlogindetails.FAILDATTEMPT = dr["FAILEDATTEMPT"].ToString();
                Objlogindetails.SECURITYQUESTION = dr["SECURITYQUESTION"].ToString();
                Objlogindetails.SECURITYANSWER = dr["SECURITYANSWER"].ToString();
                Objlogindetails.MOBILE = dr["MOBILE"].ToString();
                Objlogindetails.DISTRICT = dr["District"].ToString();
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (dr != null)
            {
                dr.Close();
                dr.Dispose();
            }
            if (selectCmd != null) selectCmd.Dispose();
            if (conn1.State == ConnectionState.Open)
            {
                conn1.Close();
            }
        }
        return Objlogindetails;
    }

    public void UpdateUserActivation(string userid)
    {
        SqlCommand deActivateUserCmd = null;
        try
        {
            string deActivateUser = "POWER_MANAGEUSER_STATUS_N"; //"Update LoginDetails set Active = 'N' where userid = @userid";
            deActivateUserCmd = new SqlCommand(deActivateUser, conn1);            
            deActivateUserCmd.CommandType = CommandType.StoredProcedure;
            deActivateUserCmd.Parameters.AddWithValue("@userid", userid);
            conn1.Open();
            deActivateUserCmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (deActivateUserCmd != null) deActivateUserCmd.Dispose();
            if (conn1.State == ConnectionState.Open)
            {
                conn1.Close();
            }
        }
    }

    public void UpdateFailedAttempt(string noOfAttempts, string userid)
    {
        SqlCommand incrementAttemptCmd = null;
        try
        {
            string incrementAttemptCmdString = "POWER_MANAGEUSER_FAILEDATTEMPT"; //"Update Logindetails set FAILEDATTEMPt =@FAILEDATTEMPt where userid =@userid";
            incrementAttemptCmd = new SqlCommand(incrementAttemptCmdString, conn1);
            incrementAttemptCmd.CommandType = CommandType.StoredProcedure;
            incrementAttemptCmd.Parameters.AddWithValue("@FAILEDATTEMPT", Convert.ToInt16(noOfAttempts) + 1);
            incrementAttemptCmd.Parameters.AddWithValue("@userid", userid);
            conn1.Open();
            incrementAttemptCmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (incrementAttemptCmd != null) incrementAttemptCmd.Dispose();
            if (conn1.State == ConnectionState.Open)
            {
                conn1.Close();
            }
        }
    }

    public void UpdateLogintrail(string userid)
    {
        OleDbCommand cmdLogintrail = null;
        DateTime currentDT;
        try
        {
            currentDT = DateTime.Now;
            cmdLogintrail = new OleDbCommand("UPDATELOGINTRAIL", conn);
            cmdLogintrail.CommandType = CommandType.StoredProcedure;
            cmdLogintrail.Parameters.AddWithValue("logouttime_prm", currentDT);
            cmdLogintrail.Parameters.AddWithValue("user_id", userid);
            conn.Open();
            cmdLogintrail.ExecuteNonQuery();
        }
        catch (System.Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmdLogintrail != null) cmdLogintrail.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
    }

    public string EncryptPassword(string password)
    {
        FE_Symmetric encryptedPasswordObject = null;
        string encryptedPassword = "";
        try
        {
            encryptedPasswordObject = new FE_Symmetric();
            string key = password;
            string inputPassword = password;
            encryptedPassword = encryptedPasswordObject.EncryptData(key, inputPassword);
        }
        catch (System.Exception ex)
        {
            throw ex;
        }
        return encryptedPassword;
    }

    public void SavePassword(string userid, string EncriptedPassword, int failedattempt, string secQue, string secAns, string email)
    {
        SqlCommand cmd = null;
        try
        {
            string UpdateQuery = "POWER_MANAGEUSER_FORGET_PASSWORD"; //"UPDATE LOGINDETAILS SET PASSWORD=?,FAILEDATTEMPT=? WHERE USERID=? and SECURITYQUESTION=? and SECURITYANSWER=? and EMAIL=? ";
            cmd = new SqlCommand(UpdateQuery, conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PASSWORD_VAR", EncriptedPassword);
            cmd.Parameters.AddWithValue("@FAILEDATTEMPT_VAR", failedattempt);
            cmd.Parameters.AddWithValue("@USERID_VAR", userid);
            cmd.Parameters.AddWithValue("@SECURITYQUESTION", secQue);
            cmd.Parameters.AddWithValue("@SECURITYANSWER", secAns);
            cmd.Parameters.AddWithValue("@EMAIL", email);
            conn1.Open();
            cmd.ExecuteNonQuery();
        }
        catch (System.Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
    }

    public logindetails CheckID(string userid)
    {
        OleDbCommand cmd = null;
        OleDbDataReader odr = null;
        //bool isAvalable = false;
        logindetails BO = null;
        try
        {
            BO = new logindetails();
            string selectString = "select a.*,CONVERT(VARCHAR,a.DOB,103) DOB1 from logindetails a with (nolock) where userid=?";
            cmd = new OleDbCommand(selectString, conn);
            cmd.Parameters.AddWithValue("userid", userid);
            conn.Open();
            odr = cmd.ExecuteReader();
            odr.Read();
            if (odr.HasRows)
            {
                BO.USERID = odr["USERID"].ToString();
                BO.SECURITYANSWER = odr["SECURITYANSWER"].ToString().ToLower();
                BO.DOB = odr["DOB1"].ToString();
                BO.EMAIL = odr["EMAIL"].ToString();
                BO.SECURITYQUESTION = odr["SECURITYQUESTION"].ToString();
            }
        }
        catch (System.Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (odr != null) odr.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return BO;
    }

    #region USER_ATTENDANCE

    public void UserAttendaceAffiliation(string entitycode,string userid,string createdby)
    {
        OleDbCommand cmd = null;
        try
        {
            string Strsql = "INSERT INTO ENTITY_USER_AFF(ENTITYCODE,USERID,UPDATED_BY,UPDATE_ON)Values(?,?,?,GETDATE())";
            cmd = new OleDbCommand(Strsql, conn);
            cmd.Parameters.AddWithValue("@ENTITYCODE", entitycode);
            cmd.Parameters.AddWithValue("@userid", userid);
            cmd.Parameters.AddWithValue("@createdby", createdby);
            conn.Open();
            cmd.ExecuteNonQuery();
            
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }

        }
        
    }

    public DataTable fillGrid(string entitycode)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter Adpt = null;
        try
        {
            string Strsql = "select E.ENTITYCODE,(select distinct ENTITYNAME from HSUSER_VIEW where  ENTITYCODE=E.ENTITYCODE)ENTITYNAME,E.USERID,(select L.USERROLE from LOGINDETAILS L with (nolock) where L.USERID=E.USERID)USERROLE,(select ENTITYNAME from HSUSER_VIEW where USERID= (select L.USERID from LOGINDETAILS L with (nolock) where L.USERID=E.USERID))USERIDENTITYNAME from ENTITY_USER_AFF E with (nolock) where e.ENTITYCODE=?";
            //string Strsql = "select L.ENTITYCODE,p.ENTITYNAME,L.USERID,L.USERROLE,USERIDENTITYNAME=(select ENTITYNAME from POWER_ENTITYVIEW where ENTITYCODE=(select L.ENTITYCODE from LOGINDETAILS L where USERID=e.USERID)) from LOGINDETAILS L,ENTITY_USER_AFF E,POWER_ENTITYVIEW p where L.ENTITYCODE=E.entitycode AND E.entitycode=P.ENTITYCODE AND E.USERID=L.USERID AND E.ENTITYCODE=?";
            cmd = new OleDbCommand(Strsql, conn);
            cmd.Parameters.AddWithValue("@ENTITYCODE", entitycode);
            Adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            Adpt.Fill(dt);
           
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (Adpt != null) Adpt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public void DeleteUserAff(string entitycode, string userid)
    {
        OleDbCommand cmd = null;
        try
        {
            string Strsql = "Delete from ENTITY_USER_AFF where entitycode=? AND userid=?";
            cmd = new OleDbCommand(Strsql, conn);
            cmd.Parameters.AddWithValue("@ENTITYCODE", entitycode);
            cmd.Parameters.AddWithValue("@userid", userid);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
        }
    }

    public DataTable CreateAllUserID_Cache()
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataTable dt = null;
        try
        {
            string sql = "SELECT USERID,USERNAME FROM LOGINDETAILS with (nolock) WHERE ACTIVE=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vACTIVE", "Y");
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
            if (adpt != null)
                adpt.Dispose();
            if (cmd != null)
                cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    //public DataTable AffiliatedUserAttendanceMIS(string entitycode, string conqry, string transqry, string transqry1) //Duplicate function.... Remove....
    //{
    //    OleDbCommand cmd = null;
    //    OleDbDataAdapter adpt = null;
    //    DataTable dt = null;
    //    try
    //    {
       
    //        cmd = new OleDbCommand("USP_USERATTANDANCE_MIS", conn);
    //        cmd.CommandType = CommandType.StoredProcedure;
    //        cmd.Parameters.AddWithValue("@entitycode", entitycode);
    //        cmd.Parameters.AddWithValue("@conqry", conqry);
    //        cmd.Parameters.AddWithValue("@transqry", transqry);
    //        cmd.Parameters.AddWithValue("@transqry", transqry1);
    //        cmd.Parameters.AddWithValue("@entitytype", "");
    //        conn.Open();
    //        cmd.ExecuteNonQuery();
    //        adpt = new OleDbDataAdapter(cmd);
    //        dt = new DataTable();
    //        adpt.Fill(dt);
    //    }
    //    catch (Exception ex)
    //    {
    //        throw ex;
    //    }
    //    finally
    //    {
    //        if (adpt != null)
    //            adpt.Dispose();
    //        if (cmd != null)
    //            cmd.Dispose();
    //    }
    //    return dt;
    //}

    public DataTable UserProductivityInfo(string userid, int duration)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataTable dt = null;
        try
        {
            //string sql = "select R1.LOGINTIME DATE,R1.USERIDENTITYNAME ENTITYNAME,R2.TRANSACTION1 from (SELECT E.ENTITYCODE,E.USERID,LT.LOGINTIME,p.ENTITYNAME USERIDENTITYNAME from ENTITY_USER_AFF E left outer join LOGINDETAILS LG ON( E.USERID=LG.USERID )left outer join POWER_ENTITYVIEW P ON( P.ENTITYCODE =LG.ENTITYCODE AND E.USERID=LG.USERID) left outer join (SELECT userid,CONVERT(VARCHAR,LOGINTIME,103)LOGINTIME from LOGINTRAIL )LT on (LT.USERID=E.USERID))R1,(select userid,COUNT(USERID)TRANSACTION1,CONVERT(VARCHAR,L.LOGINTIME,103)LOGINTIME1 from LOGINTRAIL L  where L.USERID=? group by CONVERT(VARCHAR,L.LOGINTIME,103),USERID)R2 where   R1.ENTITYCODE=?  and R1.userID=? and R1.LOGINTIME=R2.LOGINTIME1 And R1.USERID=R2.USERID  " + conqry + " group by R1.LOGINTIME,R1.USERIDENTITYNAME,R2.TRANSACTION1 order by CAST(LOGINTIME AS DATETIME) desc";
            //string sql = "SELECT ? USERID,PRODUCTIVITY,DATETIME1 DAYS,ENTITYNAME FROM (SELECT ? USERID,COUNT(userid) PRODUCTIVITY ,CONVERT(VARCHAR,DATETIME1,103)DATETIME1 FROM (SELECT USERID, datetime1 FROM HISTORYTABLE UNION ALL SELECT APPROVEDBY USERID, datetime1 FROM HISTORYTABLE where AUTHORIZEDTIME is not null UNION ALL SELECT  b.userid,CLAIMSUBTIME DATETIME1 FROM CLAIMSHISTORYTABLE a, PATIENTINFODETAILS b WHERE a.refno=b.refno UNION ALL SELECT CLAIMAPPROVER USERID,CLAIMPROTIME DATETIME1  FROM CLAIMSHISTORYTABLE WHERE CLAIMPROTIME IS NOT NULL  UNION ALL SELECT CREATORID USERID,CREATEDATE DATETIME1 FROM LOGINDETAILS UNION ALL SELECT SCHEDULEDBY USERID,SUBMISSIONDATE DATETIME1 FROM APPOINTMENT_DETAILS UNION ALL SELECT USERID, DATETIME1 FROM HCOMMPATIENTINFODETAILS where ISDATE(DATETIME1)=1 UNION ALL SELECT SCHED_BY USERID,REQ_TIME DATETIME1 FROM PHARMA_ORDERDETAILS union ALL select VID USERID,VTIME DATETIME1 from CGHS_PREAUTH_VALID where VTIME is not null union ALL select VID USERID,VTIME DATETIME1 from CGHS_CLAIM_VALID where VTIME is not null union all  (select pef.CREATEDBY USERID,pef.CREATIONTIME DATETIME1 from PAYER_EFTDATA PED  inner join PAYER_EFTFILE PEF on pef.EFTFILEID=ped.EFTFILEID where  PED.EFTFILEID is not null))R1 WHERE USERID=? AND CONVERT(DATETIME,DATETIME1,103) between GETDATE()-" + duration + "  AND GETDATE()+1 GROUP BY CONVERT(VARCHAR,DATETIME1,103)) b LEFT OUTER JOIN  HSUSER_VIEW c ON(c.userid=b.USERID)  ORDER BY CONVERT(DATETIME,DATETIME1,103) DESC";
            
            //Changes done by Nithya on 10-10-2013
            string sql = "SELECT ? USERID,PRODUCTIVITY,DATETIME1 DAYS,ENTITYNAME FROM (SELECT ? USERID,COUNT(userid) PRODUCTIVITY ,CONVERT(VARCHAR,DATETIME1,103)DATETIME1 FROM (SELECT USERID, datetime1 FROM HISTORYTABLE UNION ALL SELECT APPROVEDBY USERID, AUTHORIZEDTIME FROM HISTORYTABLE where AUTHORIZEDTIME is not null UNION ALL SELECT  b.userid,CLAIMSUBTIME DATETIME1 FROM CLAIMSHISTORYTABLE a, PATIENTINFODETAILS b WHERE a.refno=b.refno UNION ALL select APVR_BY, APVR_TIME from EXTENDED_CLAIMS where APVR_TIME is not null UNION ALL select CLAIMHEAD_BY, CLAIMHEAD_TIME from EXTENDED_CLAIMS where CLAIMHEAD_TIME is not null  UNION ALL SELECT CREATORID USERID,CREATEDATE DATETIME1 FROM LOGINDETAILS UNION ALL SELECT SCHEDULEDBY USERID,SUBMISSIONDATE DATETIME1 FROM APPOINTMENT_DETAILS UNION ALL SELECT USERID, DATETIME1 FROM HCOMMPATIENTINFODETAILS where ISDATE(DATETIME1)=1 UNION ALL SELECT SCHED_BY USERID,REQ_TIME DATETIME1 FROM PHARMA_ORDERDETAILS union ALL select VID USERID,VTIME DATETIME1 from CGHS_PREAUTH_VALID where VTIME is not null union ALL select VID USERID,VTIME DATETIME1 from CGHS_CLAIM_VALID where VTIME is not null union all  (select pef.CREATEDBY USERID,pef.CREATIONTIME DATETIME1 from PAYER_EFTDATA PED  inner join PAYER_EFTFILE PEF on pef.EFTFILEID=ped.EFTFILEID where  PED.EFTFILEID is not null) UNION ALL SELECT  b.userid,CLAIMSUBTIME DATETIME1 FROM OP_CLAIMSHISTORYTABLE a, OP_PATIENTINFODETAILS b WHERE a.refno=b.refno 	UNION ALL select APVR_BY, APVR_TIME from OP_EXTENDED_CLAIMS where APVR_TIME is not null UNION ALL select CLAIMHEAD_BY, CLAIMHEAD_TIME from OP_EXTENDED_CLAIMS where CLAIMHEAD_TIME is not null UNION ALL select CMO_BY, CMO_TIME from OP_EXTENDED_CLAIMS where CMO_TIME is not null	union ALL select VID USERID,VTIME DATETIME1 from OP_CGHS_CLAIM_VALID where VTIME is not null UNION ALL SELECT USERID, datetime1 FROM OP_HISTORYTABLE UNION ALL SELECT APPROVEDBY, AUTHORIZEDTIME FROM OP_HISTORYTABLE where AUTHORIZEDTIME is not null UNION ALL select VID USERID,VTIME DATETIME1 from OP_CGHS_PREAUTH_VALID where VTIME is not null )R1 WHERE USERID=? AND CONVERT(DATETIME,DATETIME1,103) between GETDATE()-" + duration + "  AND GETDATE()+1 GROUP BY CONVERT(VARCHAR,DATETIME1,103)) b LEFT OUTER JOIN  HSUSER_VIEW c ON(c.userid=b.USERID)  ORDER BY CONVERT(DATETIME,DATETIME1,103) DESC";
            
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@userid", userid);
            cmd.Parameters.AddWithValue("@userid1", userid);
            cmd.Parameters.AddWithValue("@userid2", userid);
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
            if (adpt != null)
                adpt.Dispose();
            if (cmd != null)
                cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable UserAttendanceInfo(string userid,int duration)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataTable dt = null;
        try
        {
            string sql = "select * from (SELECT a.userid,a.DAY ,a.LOGINTIME,b.LOGOUTTIME,CONVERT(varchar(6),((DATEDIFF(SECOND,a.LOGINTIME1,b.LOGOUTTIME1) % 86400)/3600)) + ':' + RIGHT('0' + CONVERT(varchar(2),(((DATEDIFF(SECOND,a.LOGINTIME1,b.LOGOUTTIME1)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2),(DATEDIFF(SECOND,a.LOGINTIME1,b.LOGOUTTIME1))%60), 2)timediff ,a.LOGINTIME1,b.LOGOUTTIME1 FROM(	SELECT userid,CONVERT(VARCHAR,logintime,103)DAY,MIN(LOGINTIME)LOGINTIME1,Convert(Varchar,MIN(logintime),103)+' '+RIGHT(Convert(Varchar,MIN(logintime),100),7) LOGINTIME FROM LOGINTRAIL WHERE userid=? GROUP BY userid,CONVERT(VARCHAR,logintime,103)) a LEFT OUTER JOIN (   SELECT userid,CONVERT(VARCHAR,LOGOUTTIME,103) DAY,MAX(LOGOUTTIME)LOGOUTTIME1,Convert(Varchar,MAX(LOGOUTTIME),103)+' '+RIGHT(Convert(Varchar,MAX(LOGOUTTIME),100),7) LOGOUTTIME FROM LOGINTRAIL WHERE userid=? GROUP BY userid,CONVERT(VARCHAR,LOGOUTTIME,103)) b ON(a.DAY=b.DAY))R1 where  LOGINTIME1 between GETDATE()-"+duration+"  AND GETDATE()+1  ORDER BY LOGINTIME1 DESC";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@userid", userid);
            cmd.Parameters.AddWithValue("@userid1", userid);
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
            if (adpt != null)
                adpt.Dispose();
            if (cmd != null)
                cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable UserAttendanceMIS(string Isaff, string entitycode, string conqry, string transqry, string transqry1, string totaldays)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataTable dt = null;
        try
        {
            
            cmd = new OleDbCommand("USP_USERATTANDANCE_MIS", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@entitycode1", entitycode);
            cmd.Parameters.AddWithValue("@conqry", conqry);
            cmd.Parameters.AddWithValue("@transqry", transqry);
            cmd.Parameters.AddWithValue("@transqry1", transqry1);
            cmd.Parameters.AddWithValue("@Isaff", Isaff);
            cmd.Parameters.AddWithValue("@totaldays", totaldays);
            cmd.CommandTimeout = 10000;
            conn.Open();
            cmd.ExecuteNonQuery();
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
            if (adpt != null)
                adpt.Dispose();
            if (cmd != null)
                cmd.Dispose();
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable AffiliatedUserAttendance(string entitycode, string fromDate, string toDate, string searchKey)
    {

        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;

        try
        {
            cmd = new SqlCommand("USP_USERATTENDANCE_AFFILIATE", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@EntityCode", entitycode);
                      
            if (fromDate.Length > 3)
            {
                cmd.Parameters.AddWithValue("@StartDate", fromDate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@StartDate", DBNull.Value);
            }

            if (toDate.Length > 3)
            {
                cmd.Parameters.AddWithValue("@EndDate", toDate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@EndDate", DBNull.Value);
            }

            if (searchKey.Length > 3)
            {
                cmd.Parameters.AddWithValue("@searchKey", searchKey);
            }
            else
            {
                cmd.Parameters.AddWithValue("@searchKey", DBNull.Value);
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

    public DataTable AllUserAttendance(string entitycode, string fromDate, string toDate, string searchKey)
    {

        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;

        try
        {
            cmd = new SqlCommand("USP_USERATTENDANCE_ALL", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@EntityCode", entitycode);

            if (fromDate.Length > 3)
            {
                cmd.Parameters.AddWithValue("@StartDate", fromDate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@StartDate", DBNull.Value);
            }

            if (toDate.Length > 3)
            {
                cmd.Parameters.AddWithValue("@EndDate", toDate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@EndDate", DBNull.Value);
            }

            if (searchKey.Length > 3)
            {
                cmd.Parameters.AddWithValue("@searchKey", searchKey);
            }
            else
            {
                cmd.Parameters.AddWithValue("@searchKey", DBNull.Value);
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
    #endregion

    public string GetUserZoneGroupAff(string entitycode)
    {
        SqlCommand entityURLCmd = null;
        SqlDataReader entityURLDR = null;
        string URL = "";
        try
        {
            string cmdString = "select USERZONEAFF from ENTITY_VROLE with (nolock) where USERZONEAFF='Y' and ENTITYCODE=@Entitytype";
            entityURLCmd = new SqlCommand(cmdString, conn1);
            entityURLCmd.Parameters.AddWithValue("@Entitytype", entitycode);        
            conn1.Open();
            URL=(string) entityURLCmd.ExecuteScalar();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (entityURLDR != null)
            {
                entityURLDR.Close();
                entityURLDR.Dispose();
            }
            if (entityURLCmd != null) entityURLCmd.Dispose();
            if (conn1.State == ConnectionState.Open)
            {
                conn1.Close();
            }
        }
        return URL;
    }

    public int GetUserZoneGroupCount(string entitycode, string USERID)
    {
        SqlCommand entityURLCmd = null;
        SqlDataReader entityURLDR = null;
        int URL = 0;
        try
        {
            string cmdString = "select count(ZONEGROUPID) from ZONEGROUPUSERIDAFFILIATION with (nolock) where USERID=@USERID AND ENTITYCODE=@ENTITYCODE";
            entityURLCmd = new SqlCommand(cmdString, conn1);
            entityURLCmd.Parameters.AddWithValue("@USERID", USERID);
            entityURLCmd.Parameters.AddWithValue("@ENTITYCODE", entitycode);
            conn1.Open();
            URL = (int)entityURLCmd.ExecuteScalar();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (entityURLDR != null)
            {
                entityURLDR.Close();
                entityURLDR.Dispose();
            }
            if (entityURLCmd != null) entityURLCmd.Dispose();
            if (conn1.State == ConnectionState.Open)
            {
                conn1.Close();
            }
        }
        return URL;
    }

    public bool isPageExits(string entitytype, string userRole, string url)
    {
        OleDbCommand entityURLCmd = null;
        OleDbDataReader entityURLDR = null;
        bool result = false;
        DataTable dtP = new DataTable();
        int pageCnt = 0;
        try
        {
            if (System.Web.HttpContext.Current.Application["AllUrlPath"] == null)
            {
                System.Web.HttpContext.Current.Application["AllUrlPath"] = getAllUrlPath();
            }
            if (System.Web.HttpContext.Current.Application["AllUrlPath"] != null)
            {
                dtP = (DataTable)System.Web.HttpContext.Current.Application["AllUrlPath"];
            }            
            DataView dv = new DataView(dtP);
            DataView dvUrl = new DataView(dtP);
            dvUrl.RowFilter = "Entitytype='" + entitytype + "' and Role='" + userRole + "' and url='" + url + "'";
            if (dvUrl.ToTable().Rows.Count > 0)
            {
                pageCnt = dvUrl.ToTable().Rows.Count;
            }

            //string cmdString = "Select count(*) from Entity_URL_PAGE where Entitytype=? and Role=? and url=?";
            //entityURLCmd = new OleDbCommand(cmdString, conn);
            //entityURLCmd.Parameters.AddWithValue("@Entitytype", entitytype);
            //entityURLCmd.Parameters.AddWithValue("@Role", userRole);
            //entityURLCmd.Parameters.AddWithValue("@url", url);
            //conn.Open();
            //int pageCnt = (int)entityURLCmd.ExecuteScalar();

            result = pageCnt > 0 ? true : false;
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (entityURLDR != null)
            {
                entityURLDR.Close();
                entityURLDR.Dispose();
            }
            if (entityURLCmd != null) entityURLCmd.Dispose();
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
        }
        return result;
    }

    public DataTable getAllUrlPath()
    {
        OleDbDataAdapter da = null;
        OleDbCommand cmd = null;
        DataTable dt = new DataTable();
        try
        {
            string strQry = "Select * from Entity_URL_PAGE with (nolock)";
            cmd = new OleDbCommand(strQry, conn);
            da = new OleDbDataAdapter(cmd);
            da.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (da != null) { da.Dispose(); }
            if (cmd != null) { cmd.Dispose(); }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable UserAttendance_Productivity(string searchKey, string fromDate, string toDate)
    {

        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;

        try
        {
            cmd = new SqlCommand("USP_USERATTENDANCE_PRODUCTIVITY", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@searchKey", searchKey);

            if (fromDate.Length > 3)
            {
                cmd.Parameters.AddWithValue("@StartDate", fromDate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@StartDate", DBNull.Value);
            }

            if (toDate.Length > 3)
            {
                cmd.Parameters.AddWithValue("@EndDate", toDate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@EndDate", DBNull.Value);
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

    public DataTable UserAttendance_Productivity_Cases(string searchKey, string fromDate, string toDate)
    {

        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;

        try
        {
            cmd = new SqlCommand("USP_USERATTENDANCE_PRODUCTIVITY_CASES_TEST", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@searchKey", searchKey);

            if (fromDate.Length > 3)
            {
                cmd.Parameters.AddWithValue("@StartDate", fromDate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@StartDate", DBNull.Value);
            }

            if (toDate.Length > 3)
            {
                cmd.Parameters.AddWithValue("@EndDate", toDate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@EndDate", DBNull.Value);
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
 #endregion
               

