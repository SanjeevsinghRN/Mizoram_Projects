using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.OleDb;


public class EmailSMSConfigDAL
{
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    int CacheExp = 100;
    OfflinePreAuth objOfflinePreAuth = null;
    public EmailSMSConfigDAL()
    {

    }

    public void Save(ENTITY_EMAILSMSCONFIG entity)
    {
        string sql = "";
        if (entity.BtnType == "Save")
        {
            sql = "INSERT INTO ENTITY_EMAILSMSCONFIG(ESENTAS,SMTPHOST,SMTPPORT,SMTPUSER,SMTPPASS,TESTMAIL,ITEMAIL,SMSSENDERID,SMSHOST,SMSPORT,SMSADMINEMAIL,SMSUSER,SMSPASS,TESTMOBILE,UPDATEDBY,UPDATETIME,ENTITYCODE,PLATFORMCODE) VALUES (?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,SYSDATETIME(),?,?)";
        }
        else if (entity.BtnType == "Update")
        {
            sql = "UPDATE ENTITY_EMAILSMSCONFIG SET ESENTAS=?,SMTPHOST=?,SMTPPORT=?,SMTPUSER=?,SMTPPASS=?,TESTMAIL=?,ITEMAIL=?,SMSSENDERID=?,SMSHOST=?,SMSPORT=?,SMSADMINEMAIL=?,SMSUSER=?,SMSPASS=?,TESTMOBILE=?,UPDATEDBY=?,UPDATETIME=SYSDATETIME() WHERE ENTITYCODE=? AND PLATFORMCODE=?";
        }

        OleDbCommand cmd = new OleDbCommand(sql, conn);

        cmd.Parameters.AddWithValue("@vESENTAS", entity.Sentas);
        cmd.Parameters.AddWithValue("@vSMTPHOST", entity.SMTPHost);
        cmd.Parameters.AddWithValue("@vSMTPPORT", entity.SMTPPort);
        cmd.Parameters.AddWithValue("@vSMTPUSER", entity.SMTPUser);
        cmd.Parameters.AddWithValue("@vSMTPPASS", entity.SMTPPass);
        cmd.Parameters.AddWithValue("@vTESTMAIL", entity.TestMail);
        cmd.Parameters.AddWithValue("@vITEMAIL", entity.ITEmail);
        cmd.Parameters.AddWithValue("@vSMSSENDERID", entity.SMSID);
        cmd.Parameters.AddWithValue("@vSMSHOST", entity.SMSHost);
        cmd.Parameters.AddWithValue("@vSMSPORT", entity.SMSPort);
        cmd.Parameters.AddWithValue("@vSMSADMINEMAIL", entity.SMSAdEmail);
        cmd.Parameters.AddWithValue("@vSMSUSER", entity.SMSUserid);
        cmd.Parameters.AddWithValue("@vSMSPASS", entity.SMSPass);
        cmd.Parameters.AddWithValue("@vTESTMOBILE", entity.SMSMobile);
        cmd.Parameters.AddWithValue("@vUPDATEDBY", entity.UpdatedBy);
        cmd.Parameters.AddWithValue("@vENTITYCODE", entity.EntityCode);
        cmd.Parameters.AddWithValue("@vPLATFORMCODE", entity.Platform);

        try
        {
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
            cmd.Dispose();

            DataTable dt1 = new DataTable();
            dt1.Columns.Add("ESENTAS", typeof(string));
            dt1.Columns.Add("SMTPHOST", typeof(string));
            dt1.Columns.Add("SMTPPORT", typeof(string));
            dt1.Columns.Add("SMTPUSER", typeof(string));
            dt1.Columns.Add("SMTPPASS", typeof(string));
            dt1.Columns.Add("ITEMAIL", typeof(string));
            dt1.Columns.Add("SMSSENDERID", typeof(string));
            dt1.Columns.Add("SMSHOST", typeof(string));
            dt1.Columns.Add("SMSPORT", typeof(string));
            dt1.Columns.Add("SMSADMINEMAIL", typeof(string));
            dt1.Columns.Add("SMSUSER", typeof(string));
            dt1.Columns.Add("SMSPASS", typeof(string));

            dt1.Rows.Add(entity.Sentas, entity.SMTPHost, entity.SMTPPort, entity.SMTPUser, entity.SMTPPass, entity.ITEmail, entity.SMSID, entity.SMSHost, entity.SMSPort, entity.SMSAdEmail, entity.SMSUserid, entity.SMSPass);
            string cachkey = entity.EntityCode + "_" + entity.Platform + "_EmailSMS";
            HttpContext.Current.Cache.Insert(cachkey, dt1, null, DateTime.MaxValue, TimeSpan.FromMinutes(60));
           
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (cmd != null) { cmd.Dispose(); }
        }
    }

    public void SaveEmail(ENTITY_EMAILSMSCONFIG entity)
    {
        string sql = "";
        objOfflinePreAuth = new OfflinePreAuth();
        if (entity.BtnType == "Update Email")
        {
            sql = "UPDATE ENTITY_EMAILSMSCONFIG SET ESENTAS=?,SMTPHOST=?,SMTPPORT=?,SMTPUSER=?,SMTPPASS=?,TESTMAIL=?,ITEMAIL=?,UPDATEDBY=?,UPDATETIME=SYSDATETIME() WHERE ENTITYCODE=? AND PLATFORMCODE=?";
        }
        OleDbCommand cmd = new OleDbCommand(sql, conn);

        cmd.Parameters.AddWithValue("@vESENTAS", entity.Sentas);
        cmd.Parameters.AddWithValue("@vSMTPHOST", entity.SMTPHost);
        cmd.Parameters.AddWithValue("@vSMTPPORT", entity.SMTPPort);
        cmd.Parameters.AddWithValue("@vSMTPUSER", entity.SMTPUser);
        cmd.Parameters.AddWithValue("@vSMTPPASS", entity.SMTPPass);
        cmd.Parameters.AddWithValue("@vTESTMAIL", entity.TestMail);
        cmd.Parameters.AddWithValue("@vITEMAIL", entity.ITEmail);
        cmd.Parameters.AddWithValue("@vUPDATEDBY", entity.UpdatedBy);
        cmd.Parameters.AddWithValue("@vENTITYCODE", entity.EntityCode);
        cmd.Parameters.AddWithValue("@vPLATFORMCODE", entity.Platform);
        try
        {
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
            cmd.Dispose();

            objOfflinePreAuth.CreateEntityEmailSms_Cache(entity.EntityCode, entity.Platform);
            
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (cmd != null) { cmd.Dispose(); }
            if (objOfflinePreAuth != null) { objOfflinePreAuth=null; }
        }
    }

    public void SaveSMS(ENTITY_EMAILSMSCONFIG entity)
    {
        string sql = "";
        objOfflinePreAuth = new OfflinePreAuth();
        if (entity.BtnType == "Update SMS")
        {
            sql = "UPDATE ENTITY_EMAILSMSCONFIG SET SMSSENDERID=?,SMSHOST=?,SMSPORT=?,SMSADMINEMAIL=?,SMSUSER=?,SMSPASS=?,TESTMOBILE=?,UPDATEDBY=?,UPDATETIME=SYSDATETIME() WHERE ENTITYCODE=? AND PLATFORMCODE=?";
        }
        OleDbCommand cmd = new OleDbCommand(sql, conn);
        cmd.Parameters.AddWithValue("@vSMSSENDERID", entity.SMSID);
        cmd.Parameters.AddWithValue("@vSMSHOST", entity.SMSHost);
        cmd.Parameters.AddWithValue("@vSMSPORT", entity.SMSPort);
        cmd.Parameters.AddWithValue("@vSMSADMINEMAIL", entity.SMSAdEmail);
        cmd.Parameters.AddWithValue("@vSMSUSER", entity.SMSUserid);
        cmd.Parameters.AddWithValue("@vSMSPASS", entity.SMSPass);
        cmd.Parameters.AddWithValue("@vTESTMOBILE", entity.SMSMobile);
        cmd.Parameters.AddWithValue("@vUPDATEDBY", entity.UpdatedBy);
        cmd.Parameters.AddWithValue("@vENTITYCODE", entity.EntityCode);
        cmd.Parameters.AddWithValue("@vPLATFORMCODE", entity.Platform);

        try
        {
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
            cmd.Dispose();
            objOfflinePreAuth.CreateEntityEmailSms_Cache(entity.EntityCode, entity.Platform);

        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (cmd != null) { cmd.Dispose(); }
            if (objOfflinePreAuth != null) { objOfflinePreAuth = null; }
        }
    }

    public void FillGrid()
    {
        string sql = "";
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = new DataTable();
        string entitycode=HttpContext.Current.Session["entitycode"].ToString();
        try
        {
            sql = "SELECT ESENTAS,SMTPHOST,SMTPPORT,SMTPUSER,SMTPPASS,TESTMAIL,ITEMAIL,SMSSENDERID,SMSHOST,SMSPORT,SMSADMINEMAIL,SMSUSER,SMSPASS,TESTMOBILE,(CASE WHEN PLATFORMCODE='0' THEN 'All' ELSE PLATFORMCODE END) PLATFORMCODE,ENTITYCODE,UPDATEDBY,UPDATETIME FROM ENTITY_EMAILSMSCONFIG WHERE ENTITYCODE=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vENTITYCODE", entitycode);
            da = new OleDbDataAdapter(cmd);
            da.Fill(dt);
            string Cachekey = entitycode + "_EmailSMSConfig";
            HttpContext.Current.Cache.Insert(Cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(CacheExp));
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (cmd != null) { cmd.Dispose(); }
            if (da != null) { da.Dispose(); }
        }
    }
}
