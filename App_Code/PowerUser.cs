using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using Oracle.ManagedDataAccess.Client;
using System.Net;
using System.Net.Mail;
using System.Web.Services;
using System.Globalization;
using System.Collections;
using Encrypt;
using System.Net.Mime;
using System.Data.OleDb;

public class PowerUser
{
    public PowerUser()
    {

    }
    public static ListItem[] LabEntitySubType()
    {
        ListItem[] Type = new ListItem[3];
        Type[0] = new ListItem("Select Type", "0");
        Type[1] = new ListItem("Lab", "L");
        Type[2] = new ListItem("Vendor", "V");
        return Type;
    }

    public static string EncryptPassword(string password)
    {
        FE_Symmetric encryptedPasswordObject = new FE_Symmetric();
        string key = password;
        string inputPassword = password;
        string encryptedPassword = encryptedPasswordObject.EncryptData(key, inputPassword);
        return encryptedPassword;
    }

    public static ListItem[] PlatformPayer()
    {
        ListItem[] Type = new ListItem[9];
        Type[0] = new ListItem("Select Platform", "0");
        Type[1] = new ListItem("hComm", "1");
        Type[2] = new ListItem("hConnect", "2");
        Type[3] = new ListItem("Pharmacy", "3");
        Type[4] = new ListItem("PPN", "4");
        Type[5] = new ListItem("PrePolicy", "5");
        Type[6] = new ListItem("Online HR Management", "6");
        Type[7] = new ListItem("Online Pharma Analytics", "7");
        Type[8] = new ListItem("Payer Information System", "8");
        return Type;
    }

    public static ListItem[] PlatformLabSync()
    {
        ListItem[] Type = new ListItem[2];
        Type[0] = new ListItem("Select Platform", "0");
        Type[1] = new ListItem("MainSync", "8");
        return Type;
    }

    public static ListItem[] GetBusinessModel()
    {
        ListItem[] Type = new ListItem[7];
        Type[0] = new ListItem("Select Business Model", "0");
        Type[1] = new ListItem("Monthly Subscription", "1");
        Type[2] = new ListItem("Quarterly Subscription", "2");
        Type[3] = new ListItem("Half Yearly Subscription", "3");
        Type[4] = new ListItem("Yearly Subscription", "4");
        Type[5] = new ListItem("Pay Per Transaction", "5");
        Type[6] = new ListItem("License Model", "6");
        return Type;
    }

    public static void GetALLLabsyncLabs()
    {
        string entitycode = Convert.ToString(HttpContext.Current.Session["entitycode"]);
        DataTable EntityDT = new DataTable();
        string connString = ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString;
        OracleConnection conn = new OracleConnection(connString);
        string selectQuery = "SELECT ENTITYCODE,ENTITYNAME,ISSMS,HNO,LOC,STREET FROM power_entityview WHERE ENTITYTYPE='C' AND createdby=:ventitycode AND SUBSTR(entitycode,0,2)='L_'   ORDER BY ENTITYNAME ASC";
        OracleCommand cmd = new OracleCommand(selectQuery, conn);
        cmd.Parameters.Add("@ventitycode", entitycode);
        OracleDataAdapter EntityAdpt = new OracleDataAdapter(cmd);
        EntityAdpt.Fill(EntityDT);
        string cachekey = "LabsyncAllLabs" + entitycode;
        if (EntityDT.Rows.Count > 0)
        {
            HttpRuntime.Cache.Insert(cachekey, EntityDT, null, DateTime.Now.AddMinutes(30), TimeSpan.Zero);
        }
    }

    public static void GetALLLabsyncVendor()
    {
        string entitycode = Convert.ToString(HttpContext.Current.Session["entitycode"]);
        DataTable EntityDT = new DataTable();
        string connString = ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString;
        OracleConnection conn = new OracleConnection(connString);
        string selectQuery = "SELECT  ENTITYCODE,ENTITYNAME,ISSMS,HNO,LOC,STREET FROM power_entityview WHERE ENTITYTYPE='C' AND createdby=:ventitycode AND SUBSTR(entitycode,0,2)='V_'  ORDER BY ENTITYNAME ASC";
        OracleCommand cmd = new OracleCommand(selectQuery, conn);
        cmd.Parameters.Add("@ventitycode", entitycode);
        OracleDataAdapter EntityAdpt = new OracleDataAdapter(cmd);
        EntityAdpt.Fill(EntityDT);
        string cachekey = "LabsyncAllVendor" + entitycode;
        if (EntityDT.Rows.Count > 0)
        {
            HttpRuntime.Cache.Insert(cachekey, EntityDT, null, DateTime.Now.AddMinutes(30), TimeSpan.Zero);
        }
    }

    public static void EmailAttachGenerator(string to, string cc, string subject, string message, string file)
    {
        string SMTPAdd = ConfigurationManager.AppSettings["SMTP"];
        int SMTPPort = Convert.ToInt16(ConfigurationManager.AppSettings["SMTPPort"]);
        string fromID = ConfigurationManager.AppSettings["fromMailID"];
        string CredentialReq = ConfigurationManager.AppSettings["Credential-req"];
        string loginID = ConfigurationManager.AppSettings["Credential-ID"];
        string loginPwd = ConfigurationManager.AppSettings["Credential-PWD"];
        string enableSSL = ConfigurationManager.AppSettings["SSL"];

        MailMessage mail = new MailMessage();
        mail.From = new MailAddress(fromID);
        mail.To.Add(to);
        if (cc.Length > 3)
        {
            mail.CC.Add(cc);
        }
        mail.Subject = subject;
        mail.Body = message;

        Attachment data = new Attachment(file, MediaTypeNames.Application.Octet);
        ContentDisposition disposition = data.ContentDisposition;
        disposition.CreationDate = System.IO.File.GetCreationTime(file);
        disposition.ModificationDate = System.IO.File.GetLastWriteTime(file);
        disposition.ReadDate = System.IO.File.GetLastAccessTime(file);
        mail.Attachments.Add(data);
        
        SmtpClient smtp = new SmtpClient(SMTPAdd, SMTPPort);
        if (CredentialReq.ToUpper() == "YES")
        {
            smtp.Credentials = new NetworkCredential(loginID, loginPwd);
        }
        if (enableSSL.ToUpper() == "YES")
        {
            smtp.EnableSsl = true;
        }

        try
        {
            smtp.Send(mail);
            data.Dispose();
        }
        catch (Exception ex)
        {

        }
    }
    public static void EmailAttachFilesGenerator(string to, string cc, string subject, string message, string file)
    {
        string SMTPAdd = ConfigurationManager.AppSettings["SMTP"];
        int SMTPPort = Convert.ToInt16(ConfigurationManager.AppSettings["SMTPPort"]);
        string fromID = ConfigurationManager.AppSettings["fromMailID"];
        string CredentialReq = ConfigurationManager.AppSettings["Credential-req"];
        string loginID = ConfigurationManager.AppSettings["Credential-ID"];
        string loginPwd = ConfigurationManager.AppSettings["Credential-PWD"];
        string enableSSL = ConfigurationManager.AppSettings["SSL"];
            
        MailMessage mail = new MailMessage();
        mail.IsBodyHtml = true;
        mail.From = new MailAddress(fromID);
        mail.To.Add(to);
        if (cc.Length > 3)
        {
            mail.CC.Add(cc);
        }
        mail.Subject = subject;
        mail.Body = message;

        try
        {
            Attachment data = null;
            ContentDisposition disposition = null;

            if (file.Contains("|"))
            {
                string[] fileArr = file.Split('|');
                int fileCnt = fileArr.Length;
                for (int i = 0; i < fileCnt; i++)
                {
                    data = new Attachment(fileArr[i], MediaTypeNames.Application.Octet);
                    disposition = data.ContentDisposition;
                    disposition.CreationDate = System.IO.File.GetCreationTime(fileArr[i]);
                    disposition.ModificationDate = System.IO.File.GetLastWriteTime(fileArr[i]);
                    disposition.ReadDate = System.IO.File.GetLastAccessTime(fileArr[i]);
                    mail.Attachments.Add(data);
                }
            }
            else
            {
                data = new Attachment(file, MediaTypeNames.Application.Octet);
                disposition = data.ContentDisposition;
                disposition.CreationDate = System.IO.File.GetCreationTime(file);
                disposition.ModificationDate = System.IO.File.GetLastWriteTime(file);
                disposition.ReadDate = System.IO.File.GetLastAccessTime(file);
                mail.Attachments.Add(data);
            }

            SmtpClient smtp = new SmtpClient(SMTPAdd, SMTPPort);
            if (CredentialReq.ToUpper() == "YES")
            {
                smtp.Credentials = new NetworkCredential(loginID, loginPwd);
            }
            if (enableSSL.ToUpper() == "YES")
            {
                smtp.EnableSsl = true;
            }

            try
            {
                smtp.Send(mail);
                data.Dispose();
            }
            catch (Exception ex)
            {
            }
        }
        catch (Exception ex)
        {
        }
    }

    public static void isvroleEnable_Entity(string entitycode)
    {

        bool emailsend = false;
        bool isenable = false;
        OracleDataAdapter da = null;
        OracleCommand cmd = null;
        OracleDataReader odr = null;
        DataTable dt = new DataTable();
        double cachexp = 1;
        string connString = ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString;
        OracleConnection conn = new OracleConnection(connString);
        string sql = "SELECT entitycode, entityname, vstatus FROM ENTITY_VROLE  where entitycode=:ventitycode and vstatus=:vstatus";
        cmd = new OracleCommand(sql, conn);
        cmd.Parameters.Add("@ventitycode", entitycode.Trim());
        cmd.Parameters.Add("@vstatus", "Y");
        try
        {
            conn.Open();
            odr = cmd.ExecuteReader();
            emailsend = true;
            if (odr.Read())
                isenable = true;
            conn.Close();
        }
        finally
        {
            cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (emailsend)
            {
                string cachekey = "VRoleEnable_" + entitycode;
                HttpRuntime.Cache.Insert(cachekey, isenable, null, DateTime.Now.AddDays(cachexp), TimeSpan.Zero);
            }
        }

    }

    public static void isPayerPlatformEnable(string entitycode)
    {
        bool isenable = false;
        OracleCommand cmd = null;
        OracleDataReader odr = null;
        OracleConnection conn = new OracleConnection(ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString);
        string sql = "SELECT ENTITYCODE,PLATFORM FROM ENTITY_INVOICE WHERE  ENTITYCODE=:vENTITYCODE AND LOWER(PLATFORM)=LOWER(:vPLATFORM)";
        cmd = new OracleCommand(sql, conn);
        cmd.Parameters.Add("@vENTITYCODE", entitycode.Trim());
        cmd.Parameters.Add("@vPLATFORM", "Payer Information System");
        try
        {
            conn.Open();
            odr = cmd.ExecuteReader();
            if (odr.Read())
            {
                isenable = true;
            }
            conn.Close();

        }
        catch (Exception ex)
        {

        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            cmd.Dispose();
            odr.Dispose();
            string cachekey = "PISEnable_" + entitycode;
            HttpRuntime.Cache.Insert(cachekey, isenable, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
        }

    }

    public static void ishCommPlatformEnable(string entitycode)
    {
        bool isenable = false;
        OracleCommand cmd = null;
        OracleDataReader odr = null;
        OracleConnection conn = new OracleConnection(ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString);
        string sql = "SELECT ENTITYCODE,PLATFORM FROM ENTITY_INVOICE WHERE  ENTITYCODE=:vENTITYCODE AND LOWER(PLATFORM)=LOWER(:vPLATFORM)";
        cmd = new OracleCommand(sql, conn);
        cmd.Parameters.Add("@vENTITYCODE", entitycode.Trim());
        cmd.Parameters.Add("@vPLATFORM", "hComm");
        try
        {
            conn.Open();
            odr = cmd.ExecuteReader();
            if (odr.Read())
            {
                isenable = true;
            }
            conn.Close();

        }
        catch (Exception ex)
        {

        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            cmd.Dispose();
            odr.Dispose();
            string cachekey = "hCommEnable_" + entitycode;
            HttpRuntime.Cache.Insert(cachekey, isenable, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
        }

    }

    public static void GetHealthschemeSumAssured(string entitycode)
    {
        double sumassured = 0;
        OracleCommand cmd = null;
        OracleDataReader odr = null;
        OracleConnection conn = new OracleConnection(ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString);
        string sql = "SELECT SUM_ASSURED FROM PAYER_HEALTHSCHEME WHERE entitycode=:ventitycode";
        cmd = new OracleCommand(sql, conn);
        cmd.Parameters.Add("@ventitycode", entitycode.Trim());
        try
        {
            conn.Open();
            odr = cmd.ExecuteReader();
            if (odr.Read())
            {
                if (Double.TryParse(Convert.ToString(odr["SUM_ASSURED"]), out sumassured))
                {
                    sumassured = Convert.ToDouble(Convert.ToString(odr["SUM_ASSURED"]));
                }
            }
            conn.Close();
        }
        catch (Exception ex)
        {

        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            cmd.Dispose();
            odr.Dispose();
            string cachekey = "PolicySumAssured_" + entitycode;
            HttpRuntime.Cache.Insert(cachekey, sumassured, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
        }

    }

    public static void GetEntityDistrict(string entitycode)
    {
        DataTable Gdt = new DataTable();
        string query_main = " SELECT DISTRICT FROM ENTITY_DISTRICT WHERE entitycode=?";
        OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["IBMConn"].ConnectionString);
        OleDbCommand cmd = new OleDbCommand(query_main, conn);
        cmd.Parameters.AddWithValue("ventitycode", entitycode);
        OleDbDataAdapter adpt = new OleDbDataAdapter(cmd);
        adpt.Fill(Gdt);
        DataTable DistDt = Gdt.Clone();
        string[] Districts = null;
        if (Gdt.Rows.Count > 0)
        {
            DataRow Grow = Gdt.Rows[0];
            Districts = Grow["DISTRICT"].ToString().Split('|');
            Array.Sort((Array)Districts);

            for (int i = 0; i < Districts.Length; i++)
            {
                Grow = DistDt.NewRow();
                Grow["DISTRICT"] = Districts[i];
                DistDt.Rows.Add(Grow);
            }
            string Cachekey = "EntityDistrict_" + entitycode;
            HttpRuntime.Cache.Insert(Cachekey, DistDt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
        }
    }

    public static void GetPayerWelfareBoard(string entitycode)
    {
        DataTable Gdt = new DataTable();
        string query_main = " SELECT BOARDNAME FROM PAYER_WELFAREBOARD WHERE entitycode=?";
        OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["IBMConn"].ConnectionString);
        OleDbCommand cmd = new OleDbCommand(query_main, conn);
        cmd.Parameters.AddWithValue("ventitycode", entitycode);
        OleDbDataAdapter adpt = new OleDbDataAdapter(cmd);
        adpt.Fill(Gdt);
        DataTable DistDt = Gdt.Clone();
        string[] Districts = null;
        if (Gdt.Rows.Count > 0)
        {
            DataRow Grow = Gdt.Rows[0];
            Districts = Grow["BOARDNAME"].ToString().Split('|');
            Array.Sort((Array)Districts);
            for (int i = 0; i < Districts.Length; i++)
            {
                Grow = DistDt.NewRow();
                Grow["BOARDNAME"] = Districts[i];
                DistDt.Rows.Add(Grow);
            }
            string Cachekey = "PayerWelfareBoard_" + entitycode;
            HttpRuntime.Cache.Insert(Cachekey, DistDt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
        }
    }
    public static ListItem[] GetTaxType()
    {
        ListItem[] Tax = new ListItem[11];
        Tax[0] = new ListItem("Select Tax Type", "0");
        Tax[1] = new ListItem("Value Added Tax(VAT)", "V");
        Tax[2] = new ListItem("Central Sales Tax(CST)", "C");
        Tax[3] = new ListItem("Service Tax(SET)", "S");
        Tax[4] = new ListItem("Basic Excise Duty(BED)", "B");
        Tax[5] = new ListItem("Additional Excise Duty(AED)", "A");
        Tax[6] = new ListItem("Education Cess(ECS)", "E");
        Tax[7] = new ListItem("Import Duty(IMD)", "I");
        Tax[8] = new ListItem("Special Import Duty(SID)", "D");
        Tax[9] = new ListItem("Goods and Services Tax(GST)", "G");
        Tax[10] = new ListItem("Other Duty(OTH)", "O");
        return Tax;
    }

    public static ListItem[] GetTDSType()
    {
        ListItem[] TDS = new ListItem[9];
        TDS[0] = new ListItem("Select TDS Type", "0");
        TDS[1] = new ListItem("TDS On Salaries", "TS");
        TDS[2] = new ListItem("TDS On Rent", "TR");
        TDS[3] = new ListItem("TDS On Profession", "TP");
        TDS[4] = new ListItem("TDS On Commission", "TC");
        TDS[5] = new ListItem("TDS On Contractors", "TT");
        TDS[6] = new ListItem("TDS On Interest", "TI");
        TDS[7] = new ListItem("Surcharge", "SC");
        TDS[8] = new ListItem("Education Cess", "EC");
        return TDS;
    }

    public static void GetTaxRates(string entityCode)
    {
        string cacheKey = entityCode + "_TAX";
        OracleConnection conn = new OracleConnection(ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString);
        string selectQry = "SELECT ENTITYCODE,TAXTYPE,TAXDESC,RATE1,RATE2,RATE3,RATE4,'' ENTITYNAME FROM MASTERTAX WHERE ENTITYCODE=:vENTITYCODE ORDER BY TAXDESC";

        OracleCommand cmd = new OracleCommand(selectQry, conn);
        cmd.Parameters.Add("@vENTITYCODE", entityCode);
        OracleDataAdapter da = new OracleDataAdapter(cmd);
        DataTable dt = new DataTable();
        da.Fill(dt);

        if (dt.Rows.Count < 3)
        {
            DataRow taxRow = dt.NewRow();
            taxRow["ENTITYCODE"] = entityCode;
            dt.Rows.Add(taxRow);
        }

        HttpRuntime.Cache.Insert(cacheKey, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
    }


    public static void ClaimsValidationEngineEnable_Entity(string entitycode)
    {
        bool emailsend = false;
        bool isenable = false;
        OleDbDataAdapter da = null;
        OleDbCommand cmd = null;
        OleDbDataReader odr = null;
        DataTable dt = new DataTable();
        double cachexp = 1;
        string connString = ConfigurationManager.ConnectionStrings["IBMConn"].ConnectionString;
        OleDbConnection conn = new OleDbConnection(connString);
        string sql = "SELECT entitycode, entityname, vstatus FROM PPN_VALIDATIONENGINE_ENABLE  where entitycode=? and vstatus=? ";
        cmd = new OleDbCommand(sql, conn);
        cmd.Parameters.AddWithValue("@ventitycode", entitycode.Trim());
        cmd.Parameters.AddWithValue("@vstatus", "Y");
        try
        {
            conn.Open();
            odr = cmd.ExecuteReader();
            emailsend = true;
            if (odr.Read())
                isenable = true;
            cmd.Dispose();
            conn.Close();
        }
        finally
        {

            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (emailsend)
            {
                string cachekey = "VEngineEnable_" + entitycode;
                HttpRuntime.Cache.Insert(cachekey, isenable, null, DateTime.Now.AddDays(cachexp), TimeSpan.Zero);
            }
        }
    }

    public static void GetCPTorPackagecode(string payercode)
    {
        string connString = ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString;
        OracleConnection conn = new OracleConnection(connString);
        // string sql = "SELECT cptcodes,GROUPS,PAYERCODE FROM (SELECT ICDCODE cptcodes, DESCRIPTION GROUPS,''PAYERCODE FROM ICD10PCS UNION ALL SELECT PROCEDURECODE cptcodes,PROCEDURE_DESCRIPTION GROUPS,PAYERCODE FROM PACKAGEDESCRIPTION WHERE payercode=:vpayercode)  ORDER BY GROUPS";
        string sql = "SELECT PROCEDURECODE cptcodes,PROCEDURE_DESCRIPTION as GROUPS FROM PACKAGEDESCRIPTION WHERE payercode=:vpayercode ORDER BY PROCEDURE_DESCRIPTION";
        OracleCommand cmd = new OracleCommand(sql, conn);
        cmd.Parameters.Add("vPAYERCODE", payercode);
        OracleDataAdapter oda = new OracleDataAdapter(cmd);
        DataTable dt = new DataTable();
        oda.Fill(dt);
        string cachekey = payercode + "_PackageCodes";
        HttpRuntime.Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));
    }

    public static void GetPayerPolicySection(string payercode)
    {
        string connString = ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString;
        OracleConnection conn = new OracleConnection(connString);

        string sql = "SELECT SECTIONID,(SECTIONCODE||':'||SECTIONDESC) SECTIONCODE FROM PPN_POLICYSECTION WHERE entitycode=:ventitycode order by sectioncode asc";
        OracleCommand cmd = new OracleCommand(sql, conn);
        cmd.Parameters.Add("ventitycode", payercode);
        OracleDataAdapter oda = new OracleDataAdapter(cmd);
        DataTable dt = new DataTable();
        oda.Fill(dt);
        string cachekey = payercode + "_PayerPolicySection";
        HttpRuntime.Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));
    }

    public static void GetPayerValidationRules()
    {
        string connString = ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString;
        OracleConnection conn = new OracleConnection(connString);

        string sql = "SELECT RULEID,RULENAME,TABLENAME,FIELDNAME,RULEDESC,REPLACE(FIELDNAME,'|',',') FIELDNAME1 FROM PPN_CLAIMVALIDATION_RULES order by Rulename asc";
        OracleCommand cmd = new OracleCommand(sql, conn);
        OracleDataAdapter oda = new OracleDataAdapter(cmd);
        DataTable dt = new DataTable();
        oda.Fill(dt);
        string cachekey = "MasterPayerVRules";
        HttpRuntime.Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));
    }


    public static void GetPayerAffRuleSection(string payercode)
    {
        string connString = ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString;
        OracleConnection conn = new OracleConnection(connString);

        string sql = "SELECT a.RULEID,RULENAME,SECTIONCODE,a.SECTIONID FROM PAYER_SECTIONRULE_AFF a,PPN_CLAIMVALIDATION_RULES b,PPN_POLICYSECTION c WHERE a.ruleid=b.ruleid and a.sectionid=c.SECTIONID AND a.ENTITYCODE=:vENTITYCODE";
        OracleCommand cmd = new OracleCommand(sql, conn);
        cmd.Parameters.Add("vENTITYCODE", payercode);
        OracleDataAdapter oda = new OracleDataAdapter(cmd);
        DataTable dt = new DataTable();
        oda.Fill(dt);
        string cachekey = payercode + "_PayerAffRuleSection";
        HttpRuntime.Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));
    }
    
    public static void ClaimsheadroleEnable_Entity(string entitycode)
    {

        bool emailsend = false;
        bool isenable = false;
        OleDbDataAdapter da = null;
        OleDbCommand cmd = null;
        OleDbDataReader odr = null;
        DataTable dt = new DataTable();
        double cachexp = 1;
        string connString = ConfigurationManager.ConnectionStrings["IBMConn"].ConnectionString;
        OleDbConnection conn = new OleDbConnection(connString);
        string sql = "SELECT ENTITYCODE,ENTITYNAME,VSTATUS FROM ENTITY_CLAIMHEADROLE  where entitycode=? and vstatus=? ";
        cmd = new OleDbCommand(sql, conn);
        cmd.Parameters.AddWithValue("@ventitycode", entitycode.Trim());
        cmd.Parameters.AddWithValue("@vstatus", "Y");
        try
        {
            conn.Open();
            odr = cmd.ExecuteReader();
            emailsend = true;
            if (odr.Read())
                isenable = true;

        }
        finally
        {
            cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (emailsend)
            {
                string cachekey = "CLAIMSHEADEnable_" + entitycode;
                HttpRuntime.Cache.Insert(cachekey, isenable, null, DateTime.Now.AddDays(cachexp), TimeSpan.Zero);
            }
        }

    }

    public static void GetPayerSpecialClaimType(string entitycode)
    {
        string connString = ConfigurationManager.ConnectionStrings["IBMConn"].ConnectionString;
        OleDbConnection conn = new OleDbConnection(connString);
        string sql = "SELECT CLAIMTYPEID,CLAIMTYPE,NOPERPOLICY,VALUEPERPOLICY,NOPERMEMBER,VALUEPERMEMBER from PAYER_SPECIALCLAIMTYPE where ENTITYCODE=? ";
        OleDbCommand cmd = new OleDbCommand(sql, conn);
        cmd.Parameters.AddWithValue("ventitycode", entitycode);
        OleDbDataAdapter oda = new OleDbDataAdapter(cmd);
        DataTable dt = new DataTable();
        try
        {
            oda.Fill(dt);
            string cachekey = entitycode + "_EnablePayerSpecialClaimType";
            if (dt.Rows.Count > 0)
            {
                HttpRuntime.Cache.Insert(cachekey, "Y", null, DateTime.Now.AddDays(1), TimeSpan.Zero);
                string cachekey1 = entitycode + "_PayerSpecialClaimType";
                HttpRuntime.Cache.Insert(cachekey1, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
            }
            else
            {
                HttpRuntime.Cache.Insert(cachekey, "N", null, DateTime.Now.AddDays(1), TimeSpan.Zero);
            }
        }
        catch (Exception ex)
        { }
        finally
        {
            cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            dt.Dispose();
            oda.Dispose();
        }
    }


    public static ListItem[] GetTypeofAnesthesia()
    {
        ListItem[] Anesthesia = new ListItem[4];
        Anesthesia[0] = new ListItem("GA", "0");
        Anesthesia[1] = new ListItem("LA", "1");
        Anesthesia[2] = new ListItem("SA", "2");
        Anesthesia[3] = new ListItem("EA", "3");
        return Anesthesia;
    }

    public static ListItem[] GetPresentIllnessCause()
    {
        ListItem[] IllnessCause = new ListItem[8];
        IllnessCause[0] = new ListItem("Alcohol", "0");
        IllnessCause[1] = new ListItem("H.I.V", "1");
        IllnessCause[2] = new ListItem("Congenital external disease", "2");
        IllnessCause[3] = new ListItem("Infertility", "3");
        IllnessCause[4] = new ListItem("Intentional self poisoning or injury", "4");
        IllnessCause[5] = new ListItem("Pregnancy related", "5");
        IllnessCause[6] = new ListItem("Cosmetic Surgery", "6");
        IllnessCause[7] = new ListItem("None of These", "7");
        return IllnessCause;
    }

    public static void GetPEDMASTER()
    {
        string cachekey;
        string connString = ConfigurationManager.ConnectionStrings["IBMConn"].ConnectionString;
        OleDbConnection conn = new OleDbConnection(connString);
        OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM PEDMASTER ORDER BY PED ", conn);
        DataTable dt = new DataTable();
        try
        {
            oda.Fill(dt);
            cachekey = "ENABLEPEDMASTER_";
            if (dt.Rows.Count > 0)
            {
                HttpRuntime.Cache.Insert(cachekey, "Y", null, DateTime.Now.AddDays(1), TimeSpan.Zero);
                string cachekey1 = "PEDMASTER_";
                HttpRuntime.Cache.Insert(cachekey1, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
            }
            else
            {
                HttpRuntime.Cache.Insert(cachekey, "N", null, DateTime.Now.AddDays(1), TimeSpan.Zero);
            }
        }
        catch (Exception ex)
        { }
        finally
        {

            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            dt.Dispose();
            oda.Dispose();
        }
    }

    public static ListItem[] GetCategory()
    {
        ListItem[] MedicalSpeciality = new ListItem[15];
        MedicalSpeciality[0] = new ListItem("Select Category", "0");
        MedicalSpeciality[1] = new ListItem("CARDIOLOGY AND CARDIO THORACIC SURGERY", "1");
        MedicalSpeciality[2] = new ListItem("E.N.T", "2");
        MedicalSpeciality[3] = new ListItem("GASTRO ENTEROLOGY", "3");
        MedicalSpeciality[4] = new ListItem("HAEMATOLOGY", "4");
        MedicalSpeciality[5] = new ListItem("NEPHROLOGY / UROLOGY", "5");
        MedicalSpeciality[6] = new ListItem("NEUROLOGY", "6");
        MedicalSpeciality[7] = new ListItem("ONCOLOGY", "7");
        MedicalSpeciality[8] = new ListItem("OPTHALMOLOGY", "8");
        MedicalSpeciality[9] = new ListItem("ORTHOPAEDIC SURGERY", "9");
        MedicalSpeciality[10] = new ListItem("PLASTIC AND FACIO MAXILLIARY", "10");
        MedicalSpeciality[11] = new ListItem("THORACIC", "11");
        MedicalSpeciality[12] = new ListItem("VASCULAR SURGERY", "12");
        MedicalSpeciality[13] = new ListItem("GYANECOLOGY", "13");
        MedicalSpeciality[14] = new ListItem("OTHERS", "14");

        return MedicalSpeciality;
    }

}