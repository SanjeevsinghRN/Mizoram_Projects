using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Collections;
using System.Data.OleDb;
using System.Net.Mail;
using System.Net;


public class OfflinePreAuth
{
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);

    public OfflinePreAuth()
    {

    }

    public static ListItem[] DocumentSentMode()
    {
        ListItem[] DocumentSentMode = new ListItem[3];
        DocumentSentMode[0] = new ListItem("Select ", "0");
        DocumentSentMode[1] = new ListItem("Fax");
        DocumentSentMode[2] = new ListItem("Email");
        return DocumentSentMode;
    }

    public static ListItem[] PlatformCode()
    {
        ListItem[] PlatformCode = new ListItem[11];
        PlatformCode[0] = new ListItem("All", "0");
        PlatformCode[1] = new ListItem("PreAuth");
        PlatformCode[2] = new ListItem("Claims");
        PlatformCode[3] = new ListItem("ReImbursement");
        PlatformCode[4] = new ListItem("PrePolicy");
        PlatformCode[5] = new ListItem("HRM");
        PlatformCode[6] = new ListItem("hComm EMR");
        PlatformCode[7] = new ListItem("Payer Member");
        PlatformCode[8] = new ListItem("Payer EFT");
        PlatformCode[9] = new ListItem("Payer Agent");
        PlatformCode[10] = new ListItem("HealthCamp");
        return PlatformCode;
    }

    public static void EmailGenerator1(string sentas, string smtphost, int smtpport, string smtpuser, string smtppasswd, string to, string cc, string subject, string message)
    {
        MailMessage mail = new MailMessage();
        mail.From = new MailAddress(sentas);
        mail.To.Add(to);
        if (cc.Length > 3)
        {
            mail.CC.Add(cc);
        }
        mail.Subject = subject;
        mail.Body = message;

        SmtpClient smtp = new SmtpClient(smtphost, smtpport);
        smtp.Credentials = new NetworkCredential(smtpuser, smtppasswd);
        smtp.EnableSsl = true;
        try
        {
            smtp.Send(mail);
        }
        finally
        {

        }

    }

    public static void SMSGenerator(string smsid, string smshost, int smsport, string smsuserid, string smspass, string smsmobile, string subj1)
    {
        int mobileno_length = smsmobile.Length;
        string tomobile = "91" + smsmobile.Substring(mobileno_length - 10, 10);

        UriBuilder urlBuilder = new UriBuilder();


        string cdmacode = tomobile.Substring(0, 4);
        urlBuilder.Host = smshost;
        urlBuilder.Port = smsport;
        string user = smsuserid;
        string password = smspass;
        string PhoneNumber = tomobile;
        string Text = subj1;
        string Sender = smsid;

        urlBuilder.Query = string.Format("user=" + user + "&password=" + password + "&PhoneNumber=" + PhoneNumber + "&Text=" + Text + "&Sender=" + Sender);
        try
        {
            HttpWebRequest httpReq = (HttpWebRequest)WebRequest.Create(new Uri(urlBuilder.ToString(), false));
            HttpWebResponse httpResponse = (HttpWebResponse)(httpReq.GetResponse());

        }
        catch (Exception ex)
        {

        }

    }

    public  void GetConsultantDetail(string entitycode)
    {
        //OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["IBMConn"].ConnectionString);
        OleDbDataAdapter da = null;
        OleDbCommand cmd = null;
        DataTable dt = null;
        try
        {
            string sql = "SELECT * from ( SELECT a.consultantid,( a.firstname || ' ' || a.secondname) AS CONSULTANTNAME,a.SPECIALITY AS MEDICALSPECIALITY,a.SUBSPECIALITY,a.MOBILE,CASE WHEN a.CON_STATUS='N' THEN 'N' ELSE 'Y' END CON_STATUS,a.regno FROM MASTERCONSULTANT a,AFF_CONSULTANT_HOSP b WHERE b.HOSPCODE=? AND a.CONSULTANTID=b.CONSULTANTID  ORDER BY LOWER(a.firstname) ASC ) where  UPPER(CON_STATUS)='Y'";

            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vENTITYCODE", entitycode);
            da = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                string cachekey = entitycode + "_CONSULTANTDETAILS";
                HttpRuntime.Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));
            }
        }

        finally
        {
            if (da != null)
                da.Dispose();
            if (cmd != null)
                cmd.Dispose();
            if (dt != null)
                dt.Dispose();
        }
    }

    public int EmailGenerator_Platform(string to, string[] cc, string subject, string message, string[] filename, string Platform)
    {
        string emailsentas = "";
        string smtphost = "";
        int smtpport = 0;
        string smtpuser = "";
        string smtppass = "";
        string enableSSL = "YES";
        string CredentialReq = "YES";

        DataTable dt = null;
        string entitycode = HttpContext.Current.Session["entitycode"].ToString();

        string cachkey = entitycode + "_" + Platform + "_EmailSMS";
        if (HttpContext.Current.Cache[cachkey] == null)
        {
            CreatePayerEmailID_Cache(entitycode, Platform);
        }
        dt = (DataTable)HttpContext.Current.Cache[cachkey];
        if (dt != null)
        {
            emailsentas = Convert.ToString(dt.Rows[0]["ESENTAS"]);
            smtphost = Convert.ToString(dt.Rows[0]["SMTPHOST"]);
            smtpport = Convert.ToInt16(dt.Rows[0]["SMTPPORT"]);
            smtpuser = Convert.ToString(dt.Rows[0]["SMTPUSER"]);
            smtppass = Convert.ToString(dt.Rows[0]["SMTPPASS"]);
        }
        else
        {
            string cachkey1 = "HSPRINT_" + Platform + "_EmailSMS";
            if (HttpContext.Current.Cache[cachkey1] == null)
            {
                CreateHSPRINTEmailSms_Cache(Platform);
            }
            dt = (DataTable)HttpContext.Current.Cache[cachkey1];
            if (dt != null)
            {
                emailsentas = Convert.ToString(dt.Rows[0]["ESENTAS"]);
                smtphost = Convert.ToString(dt.Rows[0]["SMTPHOST"]);
                smtpport = Convert.ToInt16(dt.Rows[0]["SMTPPORT"]);
                smtpuser = Convert.ToString(dt.Rows[0]["SMTPUSER"]);
                smtppass = Convert.ToString(dt.Rows[0]["SMTPPASS"]);
            }
            else
            {
                emailsentas = ConfigurationManager.AppSettings["fromMailID"];
                smtphost =  ConfigurationManager.AppSettings["SMTP"];
                smtpport = Convert.ToInt16(ConfigurationManager.AppSettings["SMTPPort"]);
                smtpuser = ConfigurationManager.AppSettings["Credential-ID"];
                smtppass = ConfigurationManager.AppSettings["Credential-PWD"];
                enableSSL = ConfigurationManager.AppSettings["SSL"];
                CredentialReq = ConfigurationManager.AppSettings["Credential-req"];
            }

        }


        int result = 0;
        MailMessage mail = new MailMessage();
        mail.From = new MailAddress(emailsentas);
        mail.To.Add(to);
        for (int i = 0; i < cc.Length; i++)
        {
            if (cc[i].Length > 3)
            {
                mail.CC.Add(cc[i]);
            }
        }
        mail.Subject = subject;
        mail.Body = message;
        mail.IsBodyHtml = true;
        Attachment attachment;
        for (int i = 0; i < filename.Length; i++)
        {
            if (filename[i] != null)
            {
                attachment = new Attachment(filename[i]);
                mail.Attachments.Add(attachment);
            }
        }

        SmtpClient smtp = new SmtpClient(smtphost, smtpport);
        if (CredentialReq.ToUpper() == "YES")
        {
            smtp.Credentials = new NetworkCredential(smtpuser, smtppass);
        }
        if (enableSSL.ToUpper() == "YES")
        {
            smtp.EnableSsl = true;
        }

        // For Yahoo Mail
        // SmtpClient smtp = new SmtpClient("smtp.mail.yahoo.com", 587);
        // smtp.Credentials = new NetworkCredential("epreauth@yahoo.com", "i_sprint");

        try
        {
            smtp.Send(mail);
            result = 1;
        }
        catch (Exception ex)
        {
            result = 0;
        }
        finally
        {
        }
        return result;
    }

    public  void CreateAllUserID_Cache()
    {
        //OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["IBMConn"].ConnectionString);
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataTable dt = null;
        try
        {
            string sql = "SELECT USERID,USERNAME FROM LOGINDETAILS WHERE ACTIVE=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vACTIVE", "Y");
            adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                string cachekey = "ALL_USERID";
                HttpRuntime.Cache.Insert(cachekey, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
            }
        }
        finally
        {
            if (adpt != null)
                adpt.Dispose();
            if (cmd != null)
                cmd.Dispose();
            if (dt != null)
                dt.Dispose();
        }
    }

    public  void CreatePayerEmailID_Cache(string TPACode, string TpaZone)
    {
        //OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["IBMConn"].ConnectionString);
        OleDbCommand EmailCmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;

        try
        {
            string sql = "SELECT DECODE(a.PAYERCODE,NULL,b.TOLLFREEFAXNO, a.TOLLFREEFAXNO ) TOLLFREEFAXNO,DECODE(a.PAYERCODE,NULL,b.TELNO, a.TELNO ) TELNO ,DECODE(a.PAYERCODE,NULL,b.PREAUTHEMAILID, a.PREAUTHEMAILID ) PREAUTHEMAILID FROM " +
                                 " (SELECT PAYERCODE,TOLLFREEFAXNO,TELNO,PREAUTHEMAILID FROM PAYER_TOLLFREEFAX_INFO WHERE PAYERCODE = ? AND ZONE1 = ?) a FULL JOIN " +
                                 " (SELECT PAYERCODE,TOLLFREEFAXNO,TELNO,PREAUTHEMAILID FROM PAYER_TOLLFREEFAX_INFO WHERE PAYERCODE = ? AND ZONE1 = 'All') b ON a.PAYERCODE=b.PAYERCODE ";
            EmailCmd = new OleDbCommand(sql, conn);
            EmailCmd.Parameters.AddWithValue("@vPAYERCODE", TPACode);
            EmailCmd.Parameters.AddWithValue("@vZONE1", TpaZone);
            EmailCmd.Parameters.AddWithValue("@vPAYERCODE", TPACode);
            da = new OleDbDataAdapter(EmailCmd);
            dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                string cachkey = TPACode + "_" + TpaZone + "_I_EmailFax";
                HttpRuntime.Cache.Insert(cachkey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(100));
            }
        }
        finally
        {
            if (da != null)
                da.Dispose();
            if (EmailCmd != null)
                EmailCmd.Dispose();
            if (dt != null)
                dt.Dispose();
        }

    }

    public  void CreateHospEmailID_Cache(string HospCode)
    {
        string emailid = "";
        //OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["IBMConn"].ConnectionString);
        OleDbCommand EmailCmd = null;

        try
        {
            string sql = "SELECT EMAIL  FROM  MASTERHOSPITAL WHERE HOSPCODE=?  ";
            EmailCmd = new OleDbCommand(sql, conn);
            EmailCmd.CommandType = CommandType.Text;
            EmailCmd.Parameters.AddWithValue("vHOSPCODE", HospCode);
            conn.Open();
            OleDbDataReader dr = EmailCmd.ExecuteReader();
            while (dr.Read())
            {
                emailid = Convert.ToString(dr["EMAIL"]);
            }
            conn.Close();

            string cachkey = HospCode + "_H_Email";
            HttpRuntime.Cache.Insert(cachkey, emailid, null, DateTime.MaxValue, TimeSpan.FromMinutes(100));
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
                conn.Close();

        }
    }

    public  void CreateUserEmailID_Cache(string Userid)
    {
        string emailid = "";
        //OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["IBMConn"].ConnectionString);
        OleDbCommand EmailCmd = null;
        try
        {
            string sql = "SELECT EMAIL  FROM  LOGINDETAILS WHERE USERID=? ";
            EmailCmd = new OleDbCommand(sql, conn);
            EmailCmd.CommandType = CommandType.Text;
            EmailCmd.Parameters.AddWithValue("vUSERID", Userid);
            conn.Open();
            OleDbDataReader dr = EmailCmd.ExecuteReader();
            while (dr.Read())
            {
                emailid = Convert.ToString(dr["EMAIL"]);
            }
            conn.Close();
            string cachkey = Userid + "_U_Email";
            HttpRuntime.Cache.Insert(cachkey, emailid, null, DateTime.MaxValue, TimeSpan.FromMinutes(100));
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
                conn.Close();

        }
    }

    public  void CreateEntityEmailSms_Cache(string Entity, string Platform)
    {
        //OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["IBMConn"].ConnectionString);
        OleDbCommand EmailCmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;
        try
        {
            //string sql = "SELECT DECODE(a.ENTITYCODE,NULL,b.ESENTAS, a.ESENTAS ) ESENTAS,DECODE(a.ENTITYCODE,NULL,b.SMTPHOST, a.SMTPHOST ) SMTPHOST ,DECODE(a.ENTITYCODE,NULL,b.SMTPPORT, a.SMTPPORT ) SMTPPORT,DECODE(a.ENTITYCODE,NULL,b.SMTPUSER, a.SMTPUSER ) SMTPUSER,DECODE(a.ENTITYCODE,NULL,b.SMTPPASS, a.SMTPPASS ) SMTPPASS, DECODE(a.ENTITYCODE,NULL,b.ITEMAIL, a.ITEMAIL ) ITEMAIL, " +
            //             " DECODE(a.ENTITYCODE,NULL,b.SMSSENDERID, a.SMSSENDERID ) SMSSENDERID,DECODE(a.ENTITYCODE,NULL,b.SMSHOST, a.SMSHOST ) SMSHOST,DECODE(a.ENTITYCODE,NULL,b.SMSPORT, a.SMSPORT ) SMSPORT,DECODE(a.ENTITYCODE,NULL,b.SMSADMINEMAIL, a.SMSADMINEMAIL ) SMSADMINEMAIL, DECODE(a.ENTITYCODE,NULL,b.SMSUSER, a.SMSUSER ) SMSUSER,DECODE(a.ENTITYCODE,NULL,b.SMSPASS, a.SMSPASS ) SMSPASS FROM " +
            //             " (SELECT ENTITYCODE,ESENTAS,SMTPHOST,SMTPPORT,SMTPUSER,SMTPPASS,ITEMAIL,SMSSENDERID,SMSHOST,SMSPORT,SMSADMINEMAIL,SMSUSER,SMSPASS FROM ENTITY_EMAILSMSCONFIG WHERE ENTITYCODE = ? AND PLATFORMCODE = ?) a FULL JOIN " +
            //             " (SELECT ENTITYCODE,ESENTAS,SMTPHOST,SMTPPORT,SMTPUSER,SMTPPASS,ITEMAIL,SMSSENDERID,SMSHOST,SMSPORT,SMSADMINEMAIL,SMSUSER,SMSPASS FROM ENTITY_EMAILSMSCONFIG WHERE ENTITYCODE = ? AND PLATFORMCODE = 'All') b ON a.ENTITYCODE=b.ENTITYCODE  ";
            string sql = @"SELECT (CASE WHEN a.ENTITYCODE IS NULL THEN b.ESENTAS ELSE a.ESENTAS END)ESENTAS ,(CASE WHEN a.ENTITYCODE IS NULL THEN b.SMTPHOST ELSE a.SMTPHOST END)SMTPHOST,
                        (CASE WHEN a.ENTITYCODE IS NULL THEN b.SMTPPORT ELSE a.SMTPPORT END)SMTPPORT,(CASE WHEN a.ENTITYCODE IS NULL THEN b.SMTPUSER ELSE a.SMTPUSER END)SMTPUSER,
                        (CASE WHEN a.ENTITYCODE IS NULL THEN b.SMTPPASS ELSE a.SMTPPASS END)SMTPPASS FROM
                        (SELECT ENTITYCODE,ESENTAS,SMTPHOST,SMTPPORT,SMTPUSER,SMTPPASS,ITEMAIL,SMSSENDERID,SMSHOST,SMSPORT,SMSADMINEMAIL,SMSUSER,SMSPASS 
                        FROM ENTITY_EMAILSMSCONFIG WHERE ENTITYCODE = ? AND PLATFORMCODE = ?) a FULL JOIN
                        (SELECT ENTITYCODE,ESENTAS,SMTPHOST,SMTPPORT,SMTPUSER,SMTPPASS,ITEMAIL,SMSSENDERID,SMSHOST,SMSPORT,SMSADMINEMAIL,SMSUSER,SMSPASS 
                        FROM ENTITY_EMAILSMSCONFIG WHERE ENTITYCODE = ? AND PLATFORMCODE = 'All') b ON a.ENTITYCODE=b.ENTITYCODE";
            EmailCmd = new OleDbCommand(sql, conn);
            EmailCmd.Parameters.AddWithValue("@vENTITYCODE", Entity);
            EmailCmd.Parameters.AddWithValue("@vPLATFORMCODE", Platform);
            EmailCmd.Parameters.AddWithValue("@vENTITYCODE", Entity);
            da = new OleDbDataAdapter(EmailCmd);
            dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                string cachkey = Entity + "_" + Platform + "_EmailSMS";
                HttpRuntime.Cache.Insert(cachkey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(100));
            }
        }
        finally
        {
            if (da != null)
                da.Dispose();
            if (EmailCmd != null)
                EmailCmd.Dispose();
            if (dt != null)
                dt.Dispose();
        }

    }

    public  void CreateHSPRINTEmailSms_Cache(string Platform)
    {
        //OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["IBMConn"].ConnectionString);
        OleDbCommand EmailCmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;
        try
        {
            string sql = "SELECT DECODE(a.ENTITYCODE,NULL,b.ESENTAS, a.ESENTAS ) ESENTAS,DECODE(a.ENTITYCODE,NULL,b.SMTPHOST, a.SMTPHOST ) SMTPHOST ,DECODE(a.ENTITYCODE,NULL,b.SMTPPORT, a.SMTPPORT ) SMTPPORT,DECODE(a.ENTITYCODE,NULL,b.SMTPUSER, a.SMTPUSER ) SMTPUSER,DECODE(a.ENTITYCODE,NULL,b.SMTPPASS, a.SMTPPASS ) SMTPPASS, DECODE(a.ENTITYCODE,NULL,b.ITEMAIL, a.ITEMAIL ) ITEMAIL, " +
                         " DECODE(a.ENTITYCODE,NULL,b.SMSSENDERID, a.SMSSENDERID ) SMSSENDERID,DECODE(a.ENTITYCODE,NULL,b.SMSHOST, a.SMSHOST ) SMSHOST,DECODE(a.ENTITYCODE,NULL,b.SMSPORT, a.SMSPORT ) SMSPORT,DECODE(a.ENTITYCODE,NULL,b.SMSADMINEMAIL, a.SMSADMINEMAIL ) SMSADMINEMAIL, DECODE(a.ENTITYCODE,NULL,b.SMSUSER, a.SMSUSER ) SMSUSER,DECODE(a.ENTITYCODE,NULL,b.SMSPASS, a.SMSPASS ) SMSPASS FROM " +
                         " (SELECT ENTITYCODE,ESENTAS,SMTPHOST,SMTPPORT,SMTPUSER,SMTPPASS,ITEMAIL,SMSSENDERID,SMSHOST,SMSPORT,SMSADMINEMAIL,SMSUSER,SMSPASS FROM ENTITY_EMAILSMSCONFIG WHERE ENTITYCODE = 'HSPRINT' AND PLATFORMCODE = ?) a FULL JOIN " +
                         " (SELECT ENTITYCODE,ESENTAS,SMTPHOST,SMTPPORT,SMTPUSER,SMTPPASS,ITEMAIL,SMSSENDERID,SMSHOST,SMSPORT,SMSADMINEMAIL,SMSUSER,SMSPASS FROM ENTITY_EMAILSMSCONFIG WHERE ENTITYCODE = 'HSPRINT' AND PLATFORMCODE = 'All') b ON a.ENTITYCODE=b.ENTITYCODE  ";
            EmailCmd = new OleDbCommand(sql, conn);
            EmailCmd.Parameters.AddWithValue("@vPLATFORMCODE", Platform);
            da = new OleDbDataAdapter(EmailCmd);
            dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                string cachkey = "HSPRINT_" + Platform + "_EmailSMS";
                HttpRuntime.Cache.Insert(cachkey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(100));
            }
        }
        finally
        {
            if (da != null)
                da.Dispose();
            if (EmailCmd != null)
                EmailCmd.Dispose();
            if (dt != null)
                dt.Dispose();
        }
    }

    public  DataTable CreateUserId_AffHospCache(string userid)
    {
        //OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["IBMConn"].ConnectionString);
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataTable columnDt = null;
        try
        {
            string sql = "SELECT A.USERID,A.HOSPCODE,B.HOSPNAME,UPDATEDBY,UPDATETIME FROM AFF_USER_PROVIDER A,MASTERHOSPITAL B WHERE A.HOSPCODE=B.HOSPCODE AND A.USERID=? ";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("vUSERID", userid);
            adpt = new OleDbDataAdapter(cmd);
            columnDt = new DataTable();
            adpt.Fill(columnDt);
            if (columnDt.Rows.Count > 0)
            {
                string cachkey = userid + "_AffHosps";
                HttpRuntime.Cache.Insert(cachkey, columnDt, null, DateTime.MaxValue, TimeSpan.FromMinutes(100));
            }

        }
        finally
        {
            if (columnDt != null)
                columnDt.Dispose();
            if (cmd != null)
                cmd.Dispose();
            if (adpt != null)
                adpt.Dispose();
        }
        return columnDt;

    }

    public static ListItem[] GetAgeGroup()
    {
        ListItem[] GetAgeGroup = new ListItem[9];
        GetAgeGroup[0] = new ListItem("Select");
        GetAgeGroup[1] = new ListItem("< 1 Years", "0-01");
        GetAgeGroup[2] = new ListItem("1 to 10 Years", "01-10");
        GetAgeGroup[3] = new ListItem("10 to 20 Years", "10-20");
        GetAgeGroup[4] = new ListItem("20 to 30 Years", "20-30");
        GetAgeGroup[5] = new ListItem("30 to 40 Years", "30-40");
        GetAgeGroup[6] = new ListItem("40 to 50 Years", "40-50");
        GetAgeGroup[7] = new ListItem("50 to 60 Years", "50-60");
        GetAgeGroup[8] = new ListItem("> 60 Years", "60-999");
        return GetAgeGroup;
    }

    public DataTable GetAllCourierCmpy()
    {
        
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataTable dt = new DataTable();
        try
        {
            string sql = "SELECT COURIERID,COURIERNAME FROM COURIER_COMPANY WHERE STATUS=? ORDER BY LOWER(COURIERNAME)";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vSTATUS", "Active");
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(dt);

            string cachekey = "ALL_ActiveCourierCompany";
            HttpRuntime.Cache.Insert(cachekey, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
        }
        finally
        {
            if (dt != null)
                dt.Dispose();
            if (cmd != null)
                cmd.Dispose();
            if (adpt != null)
                adpt.Dispose();
        }
        return dt;
    }
}
