using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;
using System.Globalization;
using System.Data.SqlClient;

public class HelperDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    SqlConnection conn1 = new SqlConnection(ConfigurationManager.ConnectionStrings["sqlConn2"].ConnectionString);
    #endregion

    #region CONSTRUCTOR
    public HelperDAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS
    public DataTable GetCGHSECHSData()
    {
        DataTable DT=null;
        SqlDataAdapter EntityAdpt = null;
        try
        {
            string sql = "SELECT CGHSCODE,ADDRESS,ZONE FROM  CGHS_ADDRESS";
            DT = new DataTable();
            EntityAdpt = new SqlDataAdapter(sql, conn1);
            EntityAdpt.Fill(DT);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (EntityAdpt!=null)
            {
                EntityAdpt.Dispose();
            }
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return DT;
    }
    public void InsertEmailAuditTrail(string entitycode, string refno, string hospCode, string emailmessage, string emailstatus, string UserId, string tpa_status, string tran_type, string response, string enableStatus)
    {
        SqlDataAdapter seqAdpt = null;
        string seqID = string.Empty;
        DataTable seqDT = null;
        try
        {
            conn1.Open();
            int count = 0;
            while (count < 5)
            {
                seqAdpt = new SqlDataAdapter("select sysdb.ssma_oracle.db_get_next_sequence_value(N'HSPRINT', N'dbo',N'SEQREF_No')", conn1);
                seqDT = new DataTable();
                seqAdpt.Fill(seqDT);
                seqID = Convert.ToString(seqDT.Rows[0].ItemArray.GetValue(0));
                count++;
                if (Convert.ToInt32(seqID.Length) > 0) break;
            }

            if (seqID.ToString().Length == 0) //sequence no is not generated
            {
                string SeqQry = "select count(*) from EmailAuditTrail";
                using (SqlCommand cmd = new SqlCommand(SeqQry, conn1))
                {
                    //conn1.Open();
                    int numrows = (int)cmd.ExecuteScalar();
                    if (numrows > 0)
                    {
                        seqID = "S_" + numrows.ToString();
                    }
                    else
                    {
                        seqID = "S_0000";
                    }
                }
            }

            string Qry = "INSERT INTO EmailAuditTrail(sequenceNo,Entitycode,REFNO,HOSPCODE,EmailMESSAGE,EmailStatus,createdby,Tran_status,TranType,Email_Response,Enable_Status,createdon) VALUES (@sequenceNo,@entitycode,@refno,@hospcode,@emailmessage,@emailstatus,@UserId,@tpastatus,@trantype,@response,@enable, sysdatetime())";
            using (SqlCommand cmd = new SqlCommand(Qry, conn1))
            {
                cmd.Parameters.AddWithValue("@sequenceNo", seqID);
                cmd.Parameters.AddWithValue("@entitycode", entitycode);
                cmd.Parameters.AddWithValue("@refno", refno);
                cmd.Parameters.AddWithValue("@hospcode", hospCode);
                cmd.Parameters.AddWithValue("@emailmessage", emailmessage);
                cmd.Parameters.AddWithValue("@emailstatus", emailstatus);
                cmd.Parameters.AddWithValue("@UserId", UserId);
                cmd.Parameters.AddWithValue("@tpastatus", tpa_status);
                cmd.Parameters.AddWithValue("@trantype", tran_type);
                cmd.Parameters.AddWithValue("@response", response);
                cmd.Parameters.AddWithValue("@enable", enableStatus);
                //conn1.Open();
                cmd.ExecuteNonQuery();
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (conn1.State == ConnectionState.Open)
            {
                conn1.Close();
            }
            if (seqDT != null)
            {
                seqDT.Dispose();
            }
            if (seqAdpt != null)
            {
                seqAdpt.Dispose();
            }
        }
    }
    public DataTable getMailMIS(string entitycode, string provider, string zone, string calender1, string calender2)
    {
        string selectQry = string.Empty;
        string strcondition = string.Empty;
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = new DataTable();
        CultureInfo cul;
        DateTime todate;
        DateTime fromdate;
        try
        {

            cul = new CultureInfo("ru-RU");
            todate = new DateTime();
            fromdate = new DateTime();

            if (calender1.Length > 0 && calender2.Length > 0)
            {

                strcondition += @" and createdon between convert(datetime,?,103) and  convert(datetime,?,103)+1 ";

            }
            else
            {

                strcondition += "  and createdon >GETDATE()-15 ";

            }

            if (zone.Length > 0)
            {
                strcondition += " and PD.PAYER_ZONE=? ";

            }

            if (provider.Length > 0)
            {
                strcondition += " and PD.HOSP_CODE=? ";

            }

            selectQry = @"Select ST.REFNO,PD.PAYER_ZONE,HS.HOSPNAME, EmailMESSAGE,EmailStatus,createdby,createdon
                                from EmailAuditTrail ST inner join PREAUTH_DRAFT PD on ST.REFNO= PD.REFNO inner join HOSPDETAILS HS on HS.REFNO= ST.REFNO 
                                where ST.Entitycode=? " + strcondition + " order by createdon desc";

            cmd = new OleDbCommand(selectQry, conn);

            cmd.Parameters.AddWithValue("@ENTITYCODE", entitycode);

            if (calender1.Length > 0 && calender2.Length > 0)
            {
                if (DateTime.TryParse(calender1, cul, DateTimeStyles.None, out todate) && DateTime.TryParse(calender2, cul, DateTimeStyles.None, out fromdate))
                {
                    cmd.Parameters.AddWithValue("@fromparam", todate);
                    cmd.Parameters.AddWithValue("@tillparam", fromdate);
                }
            }


            if (zone.Length > 0)
            {
                cmd.Parameters.AddWithValue("vtpazone", zone);
            }
            if (provider.Length > 0)
            {
                cmd.Parameters.AddWithValue("vhospcode", provider);
            }



            da = new OleDbDataAdapter(cmd);
            da.Fill(dt);

        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (da != null)
            {
                da.Dispose();
            }
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable GetDataTableGiveSql(string selectQuery)
    {
        DataTable DT = null;
        OleDbDataAdapter EntityAdpt = null;

        try
        {
            DT = new DataTable();
            EntityAdpt = new OleDbDataAdapter(selectQuery, conn);
            EntityAdpt.Fill(DT);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (EntityAdpt != null) EntityAdpt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return DT;
    }

    #region TPAPREAUTH
    public DataTable GetRefNOValidatorID(string refno, string hid)
    {
        DataTable DT = null;
        SqlDataAdapter adpt = null;
        SqlCommand selcmd = null;
        DataTable dt = null;
        try
        {
            string updatequery = "select REFNO,VID from CGHS_PREAUTH_VALID where REFNO=@refno and HID=@HID";
            selcmd = new SqlCommand(updatequery, conn1);
            selcmd.Parameters.AddWithValue("@refno", refno);
            selcmd.Parameters.AddWithValue("@HID", hid);
            adpt = new SqlDataAdapter(selcmd);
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
            {
                if (adpt != null) adpt.Dispose();
                if (selcmd != null) selcmd.Dispose();
                if (conn1.State != ConnectionState.Closed)
                {
                    conn1.Close();
                }
            }
        }
        return dt;
    }
    #endregion
    public DataTable GetStatus(string UserRole)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        try
        {
            string Strquries = "Select * from HOSP_EMPANEL_Role_status where USER_ROLE=?";
            cmd = new OleDbCommand(Strquries, conn);
            cmd.Parameters.AddWithValue("@USER_ROLE", UserRole);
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
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable GetMedicalSpecialities()
    {
        DataTable dt = null;
        OleDbDataAdapter adpt = null;
        try
        {
            dt = new DataTable();
            string sql = "SELECT SPECIALITYID,SPECIALITYNAME FROM MEDICALSPECIALITY";
            adpt = new OleDbDataAdapter(sql, conn);
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (adpt != null) { adpt = null; }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable CreateHSPRINTEmailSms_Cache(string Platform)
    {
        OleDbCommand EmailCmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;
        try
        {
            string sql = @"SELECT (CASE WHEN a.ENTITYCODE IS NULL THEN b.ESENTAS ELSE a.ESENTAS END) ESENTAS,
                            (CASE WHEN a.ENTITYCODE IS NULL THEN b.SMTPHOST ELSE a.SMTPHOST END)SMTPHOST,
                            (CASE WHEN a.ENTITYCODE IS NULL THEN b.SMTPPORT ELSE a.SMTPPORT END)SMTPPORT,
                            (CASE WHEN a.ENTITYCODE IS NULL THEN b.SMTPUSER ELSE a.SMTPUSER END)SMTPUSER,
                            (CASE WHEN a.ENTITYCODE IS NULL THEN b.SMTPPASS ELSE a.SMTPPASS END)SMTPPASS,
                            (CASE WHEN a.ENTITYCODE IS NULL THEN b.ITEMAIL ELSE a.ITEMAIL END)ITEMAIL,
                            (CASE WHEN a.ENTITYCODE IS NULL THEN b.SMSSENDERID ELSE a.SMSSENDERID END)SMSSENDERID,
                            (CASE WHEN a.ENTITYCODE IS NULL THEN b.SMSHOST ELSE a.SMSHOST END)SMSHOST,
                            (CASE WHEN a.ENTITYCODE IS NULL THEN b.SMSPORT ELSE a.SMSPORT END)SMSPORT,
                            (CASE WHEN a.ENTITYCODE IS NULL THEN b.SMSADMINEMAIL ELSE a.SMSADMINEMAIL END)SMSADMINEMAIL,
                            (CASE WHEN a.ENTITYCODE IS NULL THEN b.SMSUSER ELSE a.SMSUSER END)SMSUSER,
                            (CASE WHEN a.ENTITYCODE IS NULL THEN b.SMSPASS ELSE a.SMSPASS END)SMSPASS FROM
                            (SELECT ENTITYCODE,ESENTAS,SMTPHOST,SMTPPORT,SMTPUSER,SMTPPASS,ITEMAIL,SMSSENDERID,SMSHOST,SMSPORT,SMSADMINEMAIL,SMSUSER,SMSPASS FROM ENTITY_EMAILSMSCONFIG WHERE ENTITYCODE = 'HSPRINT' AND PLATFORMCODE = ?) a FULL JOIN
                            (SELECT ENTITYCODE,ESENTAS,SMTPHOST,SMTPPORT,SMTPUSER,SMTPPASS,ITEMAIL,SMSSENDERID,SMSHOST,SMSPORT,SMSADMINEMAIL,SMSUSER,SMSPASS FROM ENTITY_EMAILSMSCONFIG WHERE ENTITYCODE = 'HSPRINT' AND PLATFORMCODE = 'All') b ON a.ENTITYCODE=b.ENTITYCODE";
            EmailCmd = new OleDbCommand(sql, conn);
            EmailCmd.Parameters.AddWithValue("@vPLATFORMCODE", Platform);
            da = new OleDbDataAdapter(EmailCmd);
            dt = new DataTable();
            da.Fill(dt);
        }
        finally
        {
            if (da != null)
                da.Dispose();
            if (EmailCmd != null)
                EmailCmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable CreatePayerEmailID_Cache(string EntityCode, string Platform)
    {
        OleDbCommand EmailCmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;
        try
        {
            string sql = @"SELECT (CASE WHEN a.ENTITYCODE IS NULL THEN b.ESENTAS ELSE a.ESENTAS END)ESENTAS ,(CASE WHEN a.ENTITYCODE IS NULL THEN b.SMTPHOST ELSE a.SMTPHOST END)SMTPHOST,
                        (CASE WHEN a.ENTITYCODE IS NULL THEN b.SMTPPORT ELSE a.SMTPPORT END)SMTPPORT,(CASE WHEN a.ENTITYCODE IS NULL THEN b.SMTPUSER ELSE a.SMTPUSER END)SMTPUSER,
                        (CASE WHEN a.ENTITYCODE IS NULL THEN b.SMTPPASS ELSE a.SMTPPASS END)SMTPPASS FROM
                        (SELECT ENTITYCODE,ESENTAS,SMTPHOST,SMTPPORT,SMTPUSER,SMTPPASS,ITEMAIL,SMSSENDERID,SMSHOST,SMSPORT,SMSADMINEMAIL,SMSUSER,SMSPASS 
                        FROM ENTITY_EMAILSMSCONFIG WHERE ENTITYCODE = ? AND PLATFORMCODE = ?) a FULL JOIN
                        (SELECT ENTITYCODE,ESENTAS,SMTPHOST,SMTPPORT,SMTPUSER,SMTPPASS,ITEMAIL,SMSSENDERID,SMSHOST,SMSPORT,SMSADMINEMAIL,SMSUSER,SMSPASS 
                        FROM ENTITY_EMAILSMSCONFIG WHERE ENTITYCODE = ? AND PLATFORMCODE = 'All') b ON a.ENTITYCODE=b.ENTITYCODE";
            EmailCmd = new OleDbCommand(sql, conn);
            EmailCmd.Parameters.AddWithValue("@vENTITYCODE", EntityCode);
            EmailCmd.Parameters.AddWithValue("@vPLATFORMCODE", Platform);
            EmailCmd.Parameters.AddWithValue("@vENTITYCODE", EntityCode);
            da = new OleDbDataAdapter(EmailCmd);
            dt = new DataTable();
            da.Fill(dt);
        }
        finally
        {
            if (da != null)
                da.Dispose();
            if (EmailCmd != null)
                EmailCmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable EmpanelmentProviders()
    {
        DataTable dt = null;
        OleDbDataAdapter adpt = null;
        try
        {
            //string Strquries = "SELECT ENTITYTYPE,ENTITYTYPE_DISPLAY FROM ENTITYTYPEINFORMATION where entitytype not in ('HS','T','I','C') order by ENTITYTYPE_DISPLAY asc";
            //Added by Nithya on 28-10-2013
            string Strquries = "SELECT ENTITYTYPE,ENTITYTYPE_DISPLAY FROM ENTITYTYPEINFORMATION where entitytype not in ('HS','T','I','C','B','P','AT','CC') order by ENTITYTYPE_DISPLAY asc";
            adpt = new OleDbDataAdapter(Strquries,conn);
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
            {
                adpt.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable CreateHospAffPayerCache(string entitycode)
    {
        DataTable dt = null;
        OleDbDataAdapter adpt = null;
        OleDbCommand cmd = null;
        try
        {
            string sql = "SELECT TPACODE,TPANAME FROM MASTERTPA WHERE TPACODE IN (SELECT TPACODE FROM AFFILIATION WHERE HOSPCODE=?)";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vHOSPCODE", entitycode);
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
            {
                adpt.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable GetTriggerPackage(string entitycode, string packageType, string procedureName)
    {
        DataTable dt = null;
        OleDbDataAdapter adpt = null;
        OleDbCommand cmd = null;
        try
        {
            string sql = "SELECT * from TRIGGER_PACKAGE where ENTITYCODE=? and PACKAGETYPE=? ";
            if (!String.IsNullOrEmpty(procedureName))
            {
                sql +=" and PACKAGENAME=?";
            }
            cmd = new OleDbCommand(sql, conn);

            cmd.Parameters.AddWithValue("@vENTITY_CODE", entitycode);
            cmd.Parameters.AddWithValue("@vPACKAGETYPE", packageType);
            if (!String.IsNullOrEmpty(procedureName))
            {
                cmd.Parameters.AddWithValue("@vPACKAGENAME", procedureName);
            }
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
            {
                adpt.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable getMasterTypeDate(string entitycode, string entityType, string MasterType)
    {
        DataTable dt = null;
        OleDbDataAdapter adpt = null;
        OleDbCommand cmd = null;
        try
        {
            string sql = "SELECT * from MASTER_TYPE_DATABASE where ENTITY_CODE=? and ENTITY_TYPE=? and MASTER_TYPE_ID=?";
            cmd = new OleDbCommand(sql, conn);

            cmd.Parameters.AddWithValue("@vENTITY_CODE", entitycode);
            cmd.Parameters.AddWithValue("@vENTITY_TYPE", entityType);
            cmd.Parameters.AddWithValue("@vMASTER_TYPE_ID", MasterType);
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
            {
                adpt.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }
    #endregion
}
