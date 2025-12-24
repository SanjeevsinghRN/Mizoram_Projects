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
using System.Net;
using System.Net.Mail;
using System.Web.Services;
using System.Globalization;
using System.Collections;

public class Helper
{
    public static OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);  
      
    public Helper()
    {

    }

    public static string Display()
    {
        string buff = "In Helper Class Display Method";
        return buff;
    }
    public static string GetView(string userID)
    {
        string entityCode = HttpContext.Current.Session["entitycode"].ToString();
        string view = entityCode + "_VIEW";
        return view;
    }
    //public static string GetView(string userID)
    //{
    //    string view = "";

    //    string entityCode = "";
    //    //string hospCode = "";
    //    string connString = ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString;
    //     OracleConnection conn = new OracleConnection(connString);
    //    string selectQuery = "Select entityCode from logindetails where userid = '" + userID + "'";
    //    OracleCommand cmd = new OracleCommand(selectQuery, conn);
    //    OracleDataReader dataReader = null;

    //    try
    //    {
    //        conn.Open();
    //        dataReader = cmd.ExecuteReader();
    //        dataReader.Read();
    //        if (dataReader.HasRows)
    //        {

    //            entityCode = dataReader["entitycode"].ToString();

    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        Console.WriteLine(ex.Message);
    //        //Response.Write(ex.Message);
    //    }
    //    finally
    //    {
    //        if (conn != null)
    //            conn.Close();

    //        if (dataReader != null)
    //            dataReader.Close();
    //    }



    //    string getviewQuery = "Select viewname from entity_view where entitycode = '" + entityCode + "'";
    //    OracleCommand getViewCmd = new OracleCommand(getviewQuery, conn);


    //    OracleDataReader dr = null;
    //    try
    //    {
    //        conn.Open();

    //        dr = getViewCmd.ExecuteReader();
    //        dr.Read();
    //        if (dr.HasRows)
    //        {
    //            view = dr["viewname"].ToString();

    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        Console.WriteLine(ex.Message);
    //        //Response.Write(ex.Message);
    //    }
    //    finally
    //    {
    //        if (conn != null)
    //            conn.Close();

    //        if (dr != null)
    //            dr.Close();
    //    }


    //    return view;
    //}

    public static DataTable GetEntityNames()
    {
        DataTable EntityDT = null;
        OleDbDataAdapter EntityAdpt = null;
        try
        {
            EntityDT = new DataTable();
            string selectQuery = "SELECT ENTITYTYPE,ENTITYTYPE_DISPLAY FROM ENTITYTYPEINFORMATION where entitytype not in ('HS') order by ENTITYTYPE_DISPLAY asc";
            EntityAdpt = new OleDbDataAdapter(selectQuery, conn);
            EntityAdpt.Fill(EntityDT);            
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
        return EntityDT;
    }

    public static DataTable GetEntityTypeInfo()
    {
        DataTable EntityDT = null;
        OleDbDataAdapter EntityAdpt = null;
        try
        {
            EntityDT = new DataTable();
            string selectQuery = "SELECT * FROM ENTITYTYPEINFORMATION";
            EntityAdpt = new OleDbDataAdapter(selectQuery, conn);
            EntityAdpt.Fill(EntityDT);           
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
        return EntityDT;
    }

    public static DataTable GetALLHospitals()
    {
        DataTable EntityDT = null;
        OleDbDataAdapter EntityAdpt = null;
        try
        {
            EntityDT = new DataTable();
            string selectQuery = "SELECT HOSPCODE ENTITYCODE,HOSPNAME ENTITYNAME,ISSMS,HNO,LOC,STREET FROM MASTERHOSPITAL ORDER BY HOSPNAME ASC";
            EntityAdpt = new OleDbDataAdapter(selectQuery, conn);
            EntityAdpt.Fill(EntityDT);           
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
        return EntityDT;
    }

    public static DataTable GetALLTPA()
    {
        DataTable EntityDT = null;
        OleDbDataAdapter EntityAdpt = null;
        try
        {
            EntityDT = new DataTable();
            string selectQuery = "SELECT TPACODE ENTITYCODE,TPANAME ENTITYNAME,ISSMS,HNO,LOC,STREET FROM MASTERTPA ORDER BY TPANAME ASC";
            EntityAdpt = new OleDbDataAdapter(selectQuery, conn);
            EntityAdpt.Fill(EntityDT);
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
        return EntityDT;

    }

    public static DataTable GetALLInsuranceCompany()
    {
        DataTable EntityDT = null;
        OleDbDataAdapter EntityAdpt = null;
        try
        {
            EntityDT = new DataTable();
            string selectQuery = "SELECT  ENTITYCODE,ENTITYNAME,ISSMS,HNO,LOC,STREET FROM HSENTITY_VIEW WHERE ENTITYTYPE='I' ORDER BY ENTITYNAME asc";
            EntityAdpt = new OleDbDataAdapter(selectQuery, conn);
            EntityAdpt.Fill(EntityDT);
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
        return EntityDT;
    }

    public static DataTable GetALLDCLabs()
    {
        DataTable EntityDT = null;
        OleDbDataAdapter EntityAdpt = null;
        try
        {
            EntityDT = new DataTable();
            string selectQuery = "SELECT DCLABCODE ENTITYCODE,DCLABNAME ENTITYNAME,ISSMS,HNO,LOC,STREET FROM MASTERDCLAB ORDER BY DCLABNAME asc";
            EntityAdpt = new OleDbDataAdapter(selectQuery, conn);
            EntityAdpt.Fill(EntityDT);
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
        return EntityDT;

    }

    public static DataTable GetALLCorporate()
    {
        DataTable EntityDT = null;
        OleDbDataAdapter EntityAdpt = null;
        try
        {
            EntityDT = new DataTable();
            string selectQuery = "SELECT  ENTITYCODE,ENTITYNAME,ISSMS,HNO,LOC,STREET FROM HSENTITY_VIEW WHERE ENTITYTYPE='C' ORDER BY ENTITYNAME asc";
            EntityAdpt = new OleDbDataAdapter(selectQuery, conn);
            EntityAdpt.Fill(EntityDT);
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
        return EntityDT;

    }
    public static DataTable GetALLPharmacy()
    {
        DataTable EntityDT = null;
        OleDbDataAdapter EntityAdpt = null;
        try
        {
            EntityDT = new DataTable();
            string selectQuery = "SELECT  ENTITYCODE,ENTITYNAME,ISSMS,HNO,LOC,STREET,AREACODE,PHONE1,PHONE2,EMAIL,WEBADDRESS FROM HSENTITY_VIEW WHERE ENTITYTYPE='P' ORDER BY ENTITYNAME asc";
            EntityAdpt = new OleDbDataAdapter(selectQuery, conn);
            EntityAdpt.Fill(EntityDT);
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
        return EntityDT;
    }
    public static DataTable GetALLBloodBank()
    {
        DataTable EntityDT = null;
        OleDbDataAdapter EntityAdpt = null;
        try
        {
            EntityDT = new DataTable();
            string selectQuery = "SELECT  ENTITYCODE,ENTITYNAME,ISSMS,HNO,LOC,STREET FROM HSENTITY_VIEW WHERE ENTITYTYPE='B' ORDER BY ENTITYNAME asc";
            EntityAdpt = new OleDbDataAdapter(selectQuery, conn);
            EntityAdpt.Fill(EntityDT);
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
        return EntityDT;

    }
    public static DataTable GetALLBank()
    {
        DataTable EntityDT = null;
        OleDbDataAdapter EntityAdpt = null;
        try
        {
            EntityDT = new DataTable();
            string selectQuery = "SELECT  ENTITYCODE,ENTITYNAME,ISSMS,HNO,LOC,STREET FROM MASTERBANK ORDER BY ENTITYNAME asc";
            EntityAdpt = new OleDbDataAdapter(selectQuery, conn);
            EntityAdpt.Fill(EntityDT);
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
        return EntityDT;
    }

    public static DataTable GetRoleActivie()
    {
        DataTable RoleDT = new DataTable();
        OleDbDataAdapter roleAdpt = null;
        try
        {
            RoleDT = new DataTable();
            string role_query = "SELECT * FROM ENTITY_URL";
            roleAdpt = new OleDbDataAdapter(role_query, conn);
            roleAdpt.Fill(RoleDT);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (roleAdpt != null) roleAdpt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }

        return RoleDT;

    }

    public static DataTable GetINSCompName()
    {
        DataTable EntityDT = null;
        OleDbDataAdapter EntityAdpt = null;
        try
        {
            EntityDT = new DataTable();
            string selectQuery = "select inscompcode,inscompname,ISSMS,HNO,LOC,STREET from MASTERINSURANCECOMPANY ORDER BY inscompname asc";
            EntityAdpt = new OleDbDataAdapter(selectQuery, conn);
            EntityAdpt.Fill(EntityDT);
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
        return EntityDT;

    }

    public static ListItem[] GetPrepolicyStatus()
    {
        ListItem[] PrePolicyStatus = new ListItem[8];

        PrePolicyStatus[0] = new ListItem("All Status");
        PrePolicyStatus[1] = new ListItem("CANCEL");
        PrePolicyStatus[2] = new ListItem("MORE TESTS");
        PrePolicyStatus[3] = new ListItem("RESCHEDULE");
        PrePolicyStatus[4] = new ListItem("SUBMITTED");
        PrePolicyStatus[5] = new ListItem("COMPLETE");
        PrePolicyStatus[6] = new ListItem("INCOMPLETE");
        PrePolicyStatus[7] = new ListItem("PARTIALLY COMPLETE");

        return PrePolicyStatus;

    }

    public static ListItem[] GetPaymentStatus()
    {
        ListItem[] PaymentStatus = new ListItem[3];
        PaymentStatus[0] = new ListItem("All Status");
        PaymentStatus[1] = new ListItem("Paid");
        PaymentStatus[2] = new ListItem("Unpaid");
        return PaymentStatus;
    }

    public static void SMSGenerator(string mobileno, string smsmessage)
    {
        int mobileno_length = mobileno.Length;
        string tomobile = "91" + mobileno.Substring(mobileno_length - 10, 10);

        UriBuilder urlBuilder = new UriBuilder();

        // urlBuilder.Host = "66.36.229.70";        
        // urlBuilder.Host = "http://www.smsoutbox.net";

        string entitycode = Convert.ToString(HttpContext.Current.Session["entitycode"]);
        string cacheKey = "EntitySMSMsg_" + entitycode;
        if (HttpRuntime.Cache[cacheKey] == null)
        {
            CreateEntitySMSMessageCache(entitycode);
        }
        DataTable dt = (DataTable)HttpRuntime.Cache[cacheKey];
        if (Convert.ToString(dt.Rows[0].ItemArray.GetValue(0)).Length > 2)
        {
            int index = smsmessage.IndexOf("\nPOWERED BY ");
            if (index > 0)
            {
                string hspower = smsmessage.Substring(index);
                smsmessage = smsmessage.Substring(0, index) + "\n" + Convert.ToString(dt.Rows[0].ItemArray.GetValue(0)) + hspower;
            }
        }

        //urlBuilder.Host = "66.235.184.9";
        //urlBuilder.Port = 8800;
        urlBuilder.Host = "209.160.65.73";
        urlBuilder.Port = 80;
        string user = "hsprint";
        string password = "hsp567";
        string PhoneNumber = tomobile;
        string Text = smsmessage;
        string Sender = "hSprint";

        string cdmacode = tomobile.Substring(0, 4);
        //if (cdmacode.Trim().Equals("9193"))
        //{
        //    Sender = "9800000000";
        //}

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

    public static void SMSGen(string mobileno, string smsmessage, string smssender)
    {
        int mobileno_length = mobileno.Length;
        string tomobile = "91" + mobileno.Substring(mobileno_length - 10, 10);

        UriBuilder urlBuilder = new UriBuilder();

        // urlBuilder.Host = "66.36.229.70";   
        // urlBuilder.Host = "http://www.smsoutbox.net";

        string entitycode = Convert.ToString(HttpContext.Current.Session["entitycode"]);
        string cacheKey = "EntitySMSMsg_" + entitycode;
        if (HttpRuntime.Cache[cacheKey] == null)
        {
            CreateEntitySMSMessageCache(entitycode);
        }
        DataTable dt = (DataTable)HttpRuntime.Cache[cacheKey];
        if (Convert.ToString(dt.Rows[0].ItemArray.GetValue(0)).Length > 2)
        {
            int index = smsmessage.IndexOf("\nPOWERED BY ");
            if (index > 0)
            {
                string hspower = smsmessage.Substring(index);
                smsmessage = smsmessage.Substring(0, index) + "\n" + Convert.ToString(dt.Rows[0].ItemArray.GetValue(0)) + hspower;
            }
        }

        //urlBuilder.Host = "66.235.184.9";
        //urlBuilder.Port = 8800;
        urlBuilder.Host = "209.160.65.73";
        urlBuilder.Port = 80;
        string user = "hsprint";
        string password = "hsp567";
        string PhoneNumber = tomobile;
        string Text = smsmessage;
        string Sender = "";

        string cdmacode = tomobile.Substring(0, 4);
        //if (cdmacode.Trim().Equals("9193"))
        //{
        //    Sender = "9800000000";
        //}
        //else 
        if (smssender.Trim().Length < 3)
        {
            Sender = "HSprint";
        }
        else
        {
            Sender = smssender.Trim();
        }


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

    public static void EmailGenerator(string to, string cc, string subject, string message)
    {
        string SMTPAdd = ConfigurationManager.AppSettings["SMTP"];
        int SMTPPort = Convert.ToInt16(ConfigurationManager.AppSettings["SMTPPort"]);
        string fromID = ConfigurationManager.AppSettings["fromMailID"];
        string CredentialReq = ConfigurationManager.AppSettings["Credential-req"];
        string loginID = ConfigurationManager.AppSettings["Credential-ID"];
        string loginPwd = ConfigurationManager.AppSettings["Credential-PWD"];
        string enableSSL = ConfigurationManager.AppSettings["SSL"];

        string entitycode = Convert.ToString(HttpContext.Current.Session["entitycode"]);
        string cacheKey = "EntitySMSMsg_" + entitycode;
        if (HttpRuntime.Cache[cacheKey] == null)
        {
            CreateEntitySMSMessageCache(entitycode);
        }
        DataTable dt = (DataTable)HttpRuntime.Cache[cacheKey];
        if (Convert.ToString(dt.Rows[0].ItemArray.GetValue(1)).Length > 2)
        {
            int index = message.IndexOf("\nPOWERED BY ");
            if (index > 0)
            {
                string hspower = message.Substring(index);
                message = message.Substring(0, index) + "\n" + Convert.ToString(dt.Rows[0].ItemArray.GetValue(1)) + hspower;
            }
        }

        MailMessage mail = new MailMessage();
        mail.From = new MailAddress(fromID);
        mail.To.Add(to);
        if (cc.Length > 3)
        {
            mail.CC.Add(cc);
        }
        mail.Subject = subject;
        mail.Body = message;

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
        }
        catch (Exception ex)
        {

        }
        finally
        {
        }
    }

    public static DataTable GetDataTableGiveSql(string selectQuery)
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

    public static DataTable GetNewsForHospital()
    {
        DataTable NewsDT = new DataTable();
        OleDbDataAdapter NewsAdpt = null;
        try
        {
           
            string selectQuery = "SELECT news_id ,subject,news  FROM ( SELECT news_id, subject,news,RANK() OVER (ORDER BY postedon DESC) rank  FROM NEWSTICKER WHERE entitytype='H') WHERE rank <= 10";//"SELECT news_id ,subject,news FROM newsticker where entitytype='H' ";
            NewsAdpt = new OleDbDataAdapter(selectQuery, conn);
            NewsAdpt.Fill(NewsDT);
            
        }
        catch(Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (NewsAdpt != null) NewsAdpt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return NewsDT;

    }

    public static DataTable GetNewsForTPA()
    {
        DataTable NewsDT = new DataTable();
        OleDbDataAdapter NewsAdpt = null;
        try
        {
            string selectQuery = "SELECT news_id ,subject,news  FROM ( SELECT news_id, subject,news,RANK() OVER (ORDER BY postedon DESC) rank  FROM NEWSTICKER WHERE entitytype='T') WHERE rank <= 10";//"SELECT news_id ,subject,news FROM newsticker where entitytype='H' ";
            NewsAdpt = new OleDbDataAdapter(selectQuery, conn);
            NewsAdpt.Fill(NewsDT);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (NewsAdpt != null) NewsAdpt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return NewsDT;

    }

    public static DataTable GetNewsForINS()
    {
        DataTable NewsDT = new DataTable();
        OleDbDataAdapter NewsAdpt = null;
        try
        {
            NewsDT = new DataTable();
            string selectQuery = "SELECT news_id ,subject,news  FROM ( SELECT news_id, subject,news,RANK() OVER (ORDER BY postedon DESC) rank1  FROM NEWSTICKER WHERE entitytype='I') A WHERE rank1 <= 10";//"SELECT news_id ,subject,news FROM newsticker where entitytype='H' ";
            NewsAdpt = new OleDbDataAdapter(selectQuery, conn);
            NewsAdpt.Fill(NewsDT);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (NewsAdpt != null) NewsAdpt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return NewsDT;

    }

    public static DataTable GetNewsForDC()
    {
        DataTable NewsDT = new DataTable();
        OleDbDataAdapter NewsAdpt = null;
        try
        {
            NewsDT = new DataTable();
            string selectQuery = "SELECT news_id ,subject,news  FROM ( SELECT news_id, subject,news,RANK() OVER (ORDER BY postedon DESC) rank1  FROM NEWSTICKER WHERE entitytype='D') A WHERE rank1 <= 10";//"SELECT news_id ,subject,news FROM newsticker where entitytype='H' ";
            NewsAdpt = new OleDbDataAdapter(selectQuery, conn);
            NewsAdpt.Fill(NewsDT);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (NewsAdpt != null) NewsAdpt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return NewsDT;

    }

    public static DataTable GetNewsForCORP()
    {
        DataTable NewsDT = new DataTable();
        OleDbDataAdapter NewsAdpt = null;
        try
        {
            NewsDT = new DataTable();
            string selectQuery = "SELECT news_id ,subject,news  FROM ( SELECT news_id, subject,news,RANK() OVER (ORDER BY postedon DESC) rank1  FROM NEWSTICKER WHERE entitytype='C') A WHERE rank1 <= 10";//"SELECT news_id ,subject,news FROM newsticker where entitytype='H' ";
            NewsAdpt = new OleDbDataAdapter(selectQuery, conn);
            NewsAdpt.Fill(NewsDT);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (NewsAdpt != null) NewsAdpt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return NewsDT;

    }

    public static DataTable GetHospitalStatusForPreAuth()
    {
        DataTable NewsDT = new DataTable();
        OleDbDataAdapter NewsAdpt = null;
        try
        {
            NewsDT = new DataTable();
            string selectQuery = "select status,value from hospitalstatus";
            NewsAdpt = new OleDbDataAdapter(selectQuery, conn);
            NewsAdpt.Fill(NewsDT);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (NewsAdpt != null) NewsAdpt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return NewsDT;

    }

    public static DataTable GetTPAStatusForPreAuth()
    {
        DataTable NewsDT = new DataTable();
        OleDbDataAdapter NewsAdpt = null;
        try
        {
            NewsDT = new DataTable();
            string selectQuery = "select status,value from tpastatus";// union (select status,value from hospitalstatus ) ";
            NewsAdpt = new OleDbDataAdapter(selectQuery, conn);
            NewsAdpt.Fill(NewsDT);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (NewsAdpt != null) NewsAdpt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return NewsDT;

    }

    public static DataTable GetPPNStatusForPreAuth()
    {
        DataTable NewsDT = new DataTable();
        OleDbDataAdapter NewsAdpt = null;
        try
        {
            NewsDT = new DataTable();
            string selectQuery = "(select status,value from tpastatus) union (select status,value from hospitalstatus ) ";
            NewsAdpt = new OleDbDataAdapter(selectQuery, conn);
            NewsAdpt.Fill(NewsDT);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (NewsAdpt != null) NewsAdpt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return NewsDT;

    }

    public static DataTable GetTPAZone()
    {
        DataTable NewsDT = new DataTable();
        OleDbDataAdapter NewsAdpt = null;
        try
        {
            NewsDT = new DataTable();
            string selectQuery = "select tpazone from tpazone";
            NewsAdpt = new OleDbDataAdapter(selectQuery, conn);
            NewsAdpt.Fill(NewsDT);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (NewsAdpt != null) NewsAdpt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return NewsDT;

    }

    public static ListItem[] GetSecurityQuestion()
    {
        ListItem[] SecurityQuestion = new ListItem[8];
        SecurityQuestion[0] = new ListItem("Select One", "0");
        SecurityQuestion[1] = new ListItem("What was the name of your first school?", "1");
        SecurityQuestion[2] = new ListItem("What was your phone number?", "2");
        SecurityQuestion[3] = new ListItem("What is your library card number?", "3");
        SecurityQuestion[4] = new ListItem("Who was your childhood hero?", "4");
        SecurityQuestion[5] = new ListItem("What is your favourite sports team?", "5");
        SecurityQuestion[6] = new ListItem("What is your pet's name?", "6");
        SecurityQuestion[7] = new ListItem("Whats your favorite color ?", "7");
        return SecurityQuestion;
    }

    public static ListItem[] GetCountryName()
    {
        ListItem[] CountryName = new ListItem[235];

        CountryName[0] = new ListItem("Select");
        CountryName[1] = new ListItem("Afghanistan");
        CountryName[2] = new ListItem("Algeria");
        CountryName[3] = new ListItem("American Samoa");
        CountryName[4] = new ListItem("Andorra");
        CountryName[5] = new ListItem("Angola");
        CountryName[6] = new ListItem("Anguilla");
        CountryName[7] = new ListItem("Antarctica");
        CountryName[8] = new ListItem("Antigua And Barbuda");
        CountryName[9] = new ListItem("Argentina");
        CountryName[10] = new ListItem("Armenia");
        CountryName[11] = new ListItem("Aruba");
        CountryName[12] = new ListItem("Australia");
        CountryName[13] = new ListItem("Austria");
        CountryName[14] = new ListItem("Azerbaijan");
        CountryName[15] = new ListItem("Bahamas");
        CountryName[16] = new ListItem("Bahrain");
        CountryName[17] = new ListItem("Bangladesh");
        CountryName[18] = new ListItem("Barbados");
        CountryName[19] = new ListItem("Belarus");
        CountryName[20] = new ListItem("Belgium");
        CountryName[21] = new ListItem("Belize");
        CountryName[22] = new ListItem("Benin");
        CountryName[23] = new ListItem("Bermuda");
        CountryName[24] = new ListItem("Bhutan");
        CountryName[25] = new ListItem("Bolivia");
        CountryName[26] = new ListItem("Bosnia");
        CountryName[27] = new ListItem("Botswana");
        CountryName[28] = new ListItem("Brazil");
        CountryName[29] = new ListItem("British Indian Ocean");
        CountryName[30] = new ListItem("Brunei Darussalam");
        CountryName[31] = new ListItem("Bulgaria");
        CountryName[32] = new ListItem("Burkina");
        CountryName[33] = new ListItem("Burundi");
        CountryName[34] = new ListItem("Cambodia");
        CountryName[35] = new ListItem("Cameroon");
        CountryName[36] = new ListItem("Canada");
        CountryName[37] = new ListItem("Cape");
        CountryName[38] = new ListItem("Cayman Islands");
        CountryName[39] = new ListItem("Central African Republic");
        CountryName[40] = new ListItem("Chad");
        CountryName[41] = new ListItem("Chile");
        CountryName[42] = new ListItem("China");
        CountryName[43] = new ListItem("Christmas Island");
        CountryName[44] = new ListItem("Cocos");
        CountryName[45] = new ListItem("Colombia");
        CountryName[46] = new ListItem("Comoros");
        CountryName[47] = new ListItem("Congo");
        CountryName[48] = new ListItem("Cook Islands");
        CountryName[49] = new ListItem("Costa Rica");
        CountryName[50] = new ListItem("Cote D'Ivoire");
        CountryName[51] = new ListItem("Croatia (Local Name: Hrvatska)");
        CountryName[52] = new ListItem("Cuba");
        CountryName[53] = new ListItem("Cyprus");
        CountryName[54] = new ListItem("Czech Republic");
        CountryName[55] = new ListItem("Denmark");
        CountryName[56] = new ListItem("Djibouti");
        CountryName[57] = new ListItem("Dominica");
        CountryName[58] = new ListItem("Dominican Republic");
        CountryName[59] = new ListItem("East Timor");
        CountryName[60] = new ListItem("Ecuador");
        CountryName[61] = new ListItem("Egypt");
        CountryName[62] = new ListItem("El Salvador");
        CountryName[63] = new ListItem("Equatorial Guinea");
        CountryName[64] = new ListItem("Eritrea");
        CountryName[65] = new ListItem("Estonia");
        CountryName[66] = new ListItem("Ethiopia");
        CountryName[67] = new ListItem("Falkland Islands (Malvinas)");
        CountryName[68] = new ListItem("Fiji");
        CountryName[69] = new ListItem("Finland");
        CountryName[70] = new ListItem("France");
        CountryName[71] = new ListItem("French Guiana");
        CountryName[72] = new ListItem("French Polynesia");
        CountryName[73] = new ListItem("French Southern Territories");
        CountryName[74] = new ListItem("Gabon");
        CountryName[75] = new ListItem("Gambia");
        CountryName[76] = new ListItem("Georgia");
        CountryName[77] = new ListItem("Germany");
        CountryName[78] = new ListItem("Ghana");
        CountryName[79] = new ListItem("Gibraltar");
        CountryName[80] = new ListItem("Greece");
        CountryName[81] = new ListItem("Greenland");
        CountryName[82] = new ListItem("Grenada");
        CountryName[83] = new ListItem("Guadeloupe");
        CountryName[84] = new ListItem("Guam");
        CountryName[85] = new ListItem("Guatemala");
        CountryName[86] = new ListItem("Guinea");
        CountryName[87] = new ListItem("Guinea-Bissau");
        CountryName[88] = new ListItem("Guyana");
        CountryName[89] = new ListItem("Haiti");
        CountryName[90] = new ListItem("Heard And Mc Donald Islands");
        CountryName[91] = new ListItem("Holy See (Vatican City State");
        CountryName[91] = new ListItem("Honduras");
        CountryName[92] = new ListItem("Hong Kong");
        CountryName[93] = new ListItem("Hungary");
        CountryName[94] = new ListItem("IceLand");
        CountryName[95] = new ListItem("India");
        CountryName[96] = new ListItem("Indonesia");
        CountryName[97] = new ListItem("Iran");
        CountryName[98] = new ListItem("Iraq");
        CountryName[99] = new ListItem("Ireland");
        CountryName[100] = new ListItem("Israel");
        CountryName[101] = new ListItem("Italy");
        CountryName[102] = new ListItem("Jamaica");
        CountryName[103] = new ListItem("Japan");
        CountryName[104] = new ListItem("Jordan");
        CountryName[105] = new ListItem("Kazakhstan");
        CountryName[106] = new ListItem("Kenya");
        CountryName[107] = new ListItem("Kiribati");
        CountryName[108] = new ListItem("Korea, Dem People'S Republic");
        CountryName[109] = new ListItem("Korea, Republic Of");
        CountryName[110] = new ListItem("Kuwait");
        CountryName[111] = new ListItem("Kyrgyzstan");
        CountryName[112] = new ListItem("Lao People'S Dem Republic");
        CountryName[113] = new ListItem("Latvia");
        CountryName[114] = new ListItem("Lebanon");
        CountryName[115] = new ListItem("Lesotho");
        CountryName[116] = new ListItem("Liberia");
        CountryName[117] = new ListItem("Libyan Arab Jamahiriya");
        CountryName[118] = new ListItem("Liechtenstein");
        CountryName[119] = new ListItem("Lithuania");
        CountryName[120] = new ListItem("Luxembourg");
        CountryName[121] = new ListItem("Macau");
        CountryName[122] = new ListItem("Macedonia");
        CountryName[123] = new ListItem("Madagascar");
        CountryName[124] = new ListItem("Malawi");
        CountryName[125] = new ListItem("Malaysia");
        CountryName[126] = new ListItem("Maldives");
        CountryName[127] = new ListItem("Mali");
        CountryName[128] = new ListItem("Malta");
        CountryName[129] = new ListItem("Marshall Islands");
        CountryName[130] = new ListItem("Martinique");
        CountryName[131] = new ListItem("Mauritania");
        CountryName[132] = new ListItem("Mauritius");
        CountryName[133] = new ListItem("Mayotte");
        CountryName[134] = new ListItem("Mexico");
        CountryName[135] = new ListItem("Micronesia, Federated Statesy");
        CountryName[136] = new ListItem("Moldova, Republic Of");
        CountryName[137] = new ListItem("Monaco");
        CountryName[138] = new ListItem("Mongolia");
        CountryName[139] = new ListItem("Montserrat");
        CountryName[140] = new ListItem("Morocco");
        CountryName[141] = new ListItem("Mozambique");
        CountryName[142] = new ListItem("Myanmar");
        CountryName[143] = new ListItem("Namibia");
        CountryName[144] = new ListItem("Nauru");
        CountryName[145] = new ListItem("Nepal");
        CountryName[146] = new ListItem("Netherlands");
        CountryName[147] = new ListItem("Netherlands Ant Illes");
        CountryName[148] = new ListItem("New Caledonia");
        CountryName[149] = new ListItem("New Zealand");
        CountryName[150] = new ListItem("Nicaragua");
        CountryName[151] = new ListItem("Niger");
        CountryName[152] = new ListItem("Nigeria");
        CountryName[153] = new ListItem("Niue");
        CountryName[154] = new ListItem("Norfolk Island");
        CountryName[155] = new ListItem("Northern Mariana Islands");
        CountryName[156] = new ListItem("Norway");
        CountryName[157] = new ListItem("Oman");
        CountryName[158] = new ListItem("Pakistan");
        CountryName[159] = new ListItem("Palau");
        CountryName[160] = new ListItem("Panama");
        CountryName[161] = new ListItem("Papua New Guinea");
        CountryName[162] = new ListItem("Paraguay");
        CountryName[163] = new ListItem("Peru");
        CountryName[164] = new ListItem("Philippines");
        CountryName[165] = new ListItem("Pitcairn");
        CountryName[166] = new ListItem("Poland");
        CountryName[167] = new ListItem("Portugal");
        CountryName[168] = new ListItem("Puerto Rico");
        CountryName[169] = new ListItem("Qatar");
        CountryName[170] = new ListItem("Reunion");
        CountryName[171] = new ListItem("Romania");
        CountryName[172] = new ListItem("Russian Federation");
        CountryName[173] = new ListItem("Rwanda");
        CountryName[174] = new ListItem("Saint K Itts And Nevis");
        CountryName[175] = new ListItem("Saint Lucia");
        CountryName[176] = new ListItem("Saint Vincent, The Grenadines");
        CountryName[177] = new ListItem("Samoa");
        CountryName[178] = new ListItem("San Marino");
        CountryName[179] = new ListItem("Sao Tome And Principe");
        CountryName[180] = new ListItem("Saudi Arabia");
        CountryName[181] = new ListItem("Senegal");
        CountryName[182] = new ListItem("Seychelles");
        CountryName[183] = new ListItem("Sierra Leone");
        CountryName[184] = new ListItem("Singapore");
        CountryName[185] = new ListItem("Slovakia (Slovak Republic");
        CountryName[186] = new ListItem("Slovenia");
        CountryName[187] = new ListItem("Solomon Islands");
        CountryName[188] = new ListItem("Somalia");
        CountryName[189] = new ListItem("South Africa");
        CountryName[190] = new ListItem("South Georgia , S Sandwich Is");
        CountryName[191] = new ListItem("Spain");
        CountryName[192] = new ListItem("SriLanka");
        CountryName[193] = new ListItem("St.Helena");
        CountryName[194] = new ListItem("St.Pierre And Miquelon");
        CountryName[195] = new ListItem("Sudan");
        CountryName[196] = new ListItem("Suriname");
        CountryName[197] = new ListItem("Svalbard, Jan Mayen Islands");
        CountryName[198] = new ListItem("Sw Aziland");
        CountryName[199] = new ListItem("Sweden");
        CountryName[200] = new ListItem("Switzerland");
        CountryName[201] = new ListItem("Syrian Arab Republic");
        CountryName[202] = new ListItem("Taiwan");
        CountryName[203] = new ListItem("ajikistan");
        CountryName[204] = new ListItem("Tanzania, United Republic Of");
        CountryName[205] = new ListItem("Thailand");
        CountryName[206] = new ListItem("Togo");
        CountryName[207] = new ListItem("Tokelau");
        CountryName[208] = new ListItem("Tonga");
        CountryName[209] = new ListItem("Trinidad And Tobago");
        CountryName[210] = new ListItem("Tunisia");
        CountryName[211] = new ListItem("Turkey");
        CountryName[212] = new ListItem("Turkmenistan");
        CountryName[213] = new ListItem("Turks And Caicos Islands");
        CountryName[214] = new ListItem("Tuvalu");
        CountryName[215] = new ListItem("Uganda");
        CountryName[216] = new ListItem("Ukraine");
        CountryName[217] = new ListItem("United Arab Emirates");
        CountryName[218] = new ListItem("United Kingdom");
        CountryName[219] = new ListItem("United States");
        CountryName[220] = new ListItem("United States Minor Is");
        CountryName[221] = new ListItem("Uruguay");
        CountryName[222] = new ListItem("Uzbekistan");
        CountryName[223] = new ListItem("Vanuatu");
        CountryName[224] = new ListItem("Venezuela");
        CountryName[225] = new ListItem("Viet Nam");
        CountryName[226] = new ListItem("Virgin Islands (British)");
        CountryName[227] = new ListItem("Virgin Islands (U.S.)");
        CountryName[228] = new ListItem("Wallis And Futuna Islands");
        CountryName[229] = new ListItem("Western Sahara");
        CountryName[230] = new ListItem("Yemen");
        CountryName[231] = new ListItem("Yugoslavia");
        CountryName[232] = new ListItem("Zaire");
        CountryName[233] = new ListItem("Zambia");
        CountryName[234] = new ListItem("Zimbabwe");

        return CountryName;
    }

    public static ListItem[] GetMedicalSpeciality()
    {
        ListItem[] MedicalSpeciality = new ListItem[32];
        MedicalSpeciality[0] = new ListItem("Select Speciality");
        MedicalSpeciality[1] = new ListItem("ANAESTHESIOLOGY", "1");
        MedicalSpeciality[2] = new ListItem("CARDIOLOGY", "2");
        MedicalSpeciality[3] = new ListItem("DENTISTRY", "3");
        MedicalSpeciality[4] = new ListItem("DERMATOLOGY", "4");
        MedicalSpeciality[5] = new ListItem("GYANECOLOGY & OBSTETRICS", "5");
        MedicalSpeciality[6] = new ListItem("GASTROENTEROLOGY", "6");
        MedicalSpeciality[7] = new ListItem("GENERAL SURGERY", "7");
        MedicalSpeciality[8] = new ListItem("NEUROLOGY", "8");
        MedicalSpeciality[9] = new ListItem("ONCOLOGY", "9");
        MedicalSpeciality[10] = new ListItem("OPTHALMOLOGY", "10");
        MedicalSpeciality[11] = new ListItem("ORTHOPEDICS", "11");
        MedicalSpeciality[12] = new ListItem("OTORHINOLARYNGOLOGY", "12");
        MedicalSpeciality[13] = new ListItem("PATHOLOGY", "13");
        MedicalSpeciality[14] = new ListItem("PLASTIC SURGERY", "14");
        MedicalSpeciality[15] = new ListItem("PSYCHIATRY", "15");
        MedicalSpeciality[16] = new ListItem("PEDIATRICS", "16");
        MedicalSpeciality[17] = new ListItem("PHYSICAL MEDICINE & REHABILITATION", "17");
        MedicalSpeciality[18] = new ListItem("RADIOLOGY", "18");
        MedicalSpeciality[19] = new ListItem("UROLOGY", "19");
        MedicalSpeciality[20] = new ListItem("INTERNAL MEDICINE", "20");
        MedicalSpeciality[21] = new ListItem("AYURVEDA", "21");
        MedicalSpeciality[22] = new ListItem("HOMEOPATHY", "22");
        MedicalSpeciality[23] = new ListItem("NATUROPATHY", "23");
        MedicalSpeciality[24] = new ListItem("NUTRITION AND DIETICS", "24");

        MedicalSpeciality[25] = new ListItem("DIRECT", "25");
        MedicalSpeciality[26] = new ListItem("CARDIO THORACIC", "26");
        MedicalSpeciality[27] = new ListItem("ENT", "27");
        MedicalSpeciality[28] = new ListItem("NEPHROLOGY", "28");
        MedicalSpeciality[29] = new ListItem("PULMONOLOGY", "29");
        MedicalSpeciality[30] = new ListItem("PHYSIOTHERAPY", "30");
        MedicalSpeciality[31] = new ListItem("DIABETOLOGY", "31");

        
        
        return MedicalSpeciality;
    }

    public static ListItem[] GetMedicalSpeciality1()
    {
        ListItem[] MedicalSpeciality = new ListItem[29];
        MedicalSpeciality[0] = new ListItem("Select Speciality", "0");
        MedicalSpeciality[1] = new ListItem("ANAESTHESIOLOGY", "1");
        MedicalSpeciality[2] = new ListItem("CARDIOLOGY", "2");
        MedicalSpeciality[3] = new ListItem("DENTISTRY", "3");
        MedicalSpeciality[4] = new ListItem("DERMATOLOGY", "4");
        MedicalSpeciality[5] = new ListItem("GYANECOLOGY & OBSTETRICS", "5");
        MedicalSpeciality[6] = new ListItem("GASTROENTEROLOGY", "6");
        MedicalSpeciality[7] = new ListItem("GENERAL SURGERY", "7");
        MedicalSpeciality[8] = new ListItem("NEUROLOGY", "8");
        MedicalSpeciality[9] = new ListItem("ONCOLOGY", "9");
        MedicalSpeciality[10] = new ListItem("OPTHALMOLOGY", "10");
        MedicalSpeciality[11] = new ListItem("ORTHOPEDICS", "11");
        MedicalSpeciality[12] = new ListItem("OTORHINOLARYNGOLOGY", "12");
        MedicalSpeciality[13] = new ListItem("PATHOLOGY", "13");
        MedicalSpeciality[14] = new ListItem("PLASTIC SURGERY", "14");
        MedicalSpeciality[15] = new ListItem("PSYCHIATRY", "15");
        MedicalSpeciality[16] = new ListItem("PEDIATRICS", "16");
        MedicalSpeciality[17] = new ListItem("PHYSICAL MEDICINE & REHABILITATION", "17");
        MedicalSpeciality[18] = new ListItem("RADIOLOGY", "18");
        MedicalSpeciality[19] = new ListItem("UROLOGY", "19");
        MedicalSpeciality[20] = new ListItem("INTERNAL MEDICINE", "20");
        MedicalSpeciality[21] = new ListItem("NUTRITION AND DIETICS", "24");

        MedicalSpeciality[22] = new ListItem("DIRECT", "25");
        MedicalSpeciality[23] = new ListItem("CARDIO THORACIC", "26");
        MedicalSpeciality[24] = new ListItem("ENT", "27");
        MedicalSpeciality[25] = new ListItem("NEPHROLOGY", "28");
        MedicalSpeciality[26] = new ListItem("PULMONOLOGY", "29");
        MedicalSpeciality[27] = new ListItem("PHYSIOTHERAPY", "30");
        MedicalSpeciality[28] = new ListItem("DIABETOLOGY", "31");

        return MedicalSpeciality;
    }

    public static ListItem[] GetDCTestMedicalSpeciality()
    {
        ListItem[] MedicalSpeciality = new ListItem[27];
        MedicalSpeciality[0] = new ListItem("Select Speciality", "0");
        MedicalSpeciality[1] = new ListItem("CARDIOLOGY", "1");
        MedicalSpeciality[2] = new ListItem("DERMATOLOGY", "2");
        MedicalSpeciality[3] = new ListItem("ENDOCRINOLOGY", "3");
        MedicalSpeciality[4] = new ListItem("GASTROENTEROLOGY", "4");
        MedicalSpeciality[5] = new ListItem("GENETICS", "5");
        MedicalSpeciality[6] = new ListItem("GYANECOLOGY", "6");
        MedicalSpeciality[7] = new ListItem("HAMETOLOGY", "7");
        MedicalSpeciality[8] = new ListItem("INFECTIOUS DISEASE", "8");
        MedicalSpeciality[9] = new ListItem("NEPHROLOGY/UROLOGY", "9");
        MedicalSpeciality[10] = new ListItem("NEUROLOGY", "10");
        MedicalSpeciality[11] = new ListItem("ONCOLOGY", "11");
        MedicalSpeciality[12] = new ListItem("RHEUMATOLOGY", "12");
        MedicalSpeciality[13] = new ListItem("PSYCHIATRY", "13");
        MedicalSpeciality[14] = new ListItem("INTERNAL MEDICINE", "14");
        MedicalSpeciality[15] = new ListItem("PEDIATRICS", "15");
        MedicalSpeciality[16] = new ListItem("OPTHALMOLOGY", "16");
        MedicalSpeciality[17] = new ListItem("DIABETOLOGY", "17");
        MedicalSpeciality[18] = new ListItem("PULMONOLOGY", "18");
        MedicalSpeciality[19] = new ListItem("BONE/JOINTS", "19");
        MedicalSpeciality[20] = new ListItem("MRI", "20");
        MedicalSpeciality[21] = new ListItem("CT SCAN", "21");
        MedicalSpeciality[22] = new ListItem("TMT", "22");
        MedicalSpeciality[23] = new ListItem("MAMMOGRAPHY", "23");
        MedicalSpeciality[24] = new ListItem("LAB", "24");
        MedicalSpeciality[25] = new ListItem("ULTRASOUND", "25");
        MedicalSpeciality[26] = new ListItem("OTHERS", "26");
        return MedicalSpeciality;
    }
    public static ListItem[] GetEducation()
    {
        ListItem[] Education = new ListItem[8];
        Education[0] = new ListItem("Select");
        Education[1] = new ListItem("MBBS");
        Education[2] = new ListItem("BDS");
        Education[3] = new ListItem("BAMS");
        Education[4] = new ListItem("BHMS");
        Education[5] = new ListItem("BUMS");
        Education[6] = new ListItem("BNYS");
        Education[7] = new ListItem("BPT");
        return Education;
    }

    public static ListItem[] GetHigherEducation()
    {
        ListItem[] HigherEducation = new ListItem[12];
        HigherEducation[0] = new ListItem("Select");
        HigherEducation[1] = new ListItem("MD");
        HigherEducation[2] = new ListItem("MS");
        HigherEducation[3] = new ListItem("M.Ch");
        HigherEducation[4] = new ListItem("DNB");
        HigherEducation[5] = new ListItem("Dip");
        HigherEducation[6] = new ListItem("DM");
        HigherEducation[7] = new ListItem("FCPS");
        HigherEducation[8] = new ListItem("MCPS");
        HigherEducation[9] = new ListItem("PhD");
        HigherEducation[10] = new ListItem("MPT");
        HigherEducation[11] = new ListItem("MDS");
        return HigherEducation;
    }

    public static ListItem[] GetCity()
    {
        ListItem[] City = new ListItem[630];
        City[0] = new ListItem("Select Your City ");
        City[1] = new ListItem("Abohar");
        City[2] = new ListItem("Abu Road");
        City[3] = new ListItem("Adilabad");
        City[4] = new ListItem("Ariyalur");
        City[5] = new ListItem("Agartala");
        City[6] = new ListItem("Ahmedabad");
        City[7] = new ListItem("Ahmedabad");
        City[8] = new ListItem("Ahmednagar");
        City[9] = new ListItem("Aizwal");
        City[10] = new ListItem("Ajmer");
        City[11] = new ListItem("Ajjampura");
        City[12] = new ListItem("Akola");
        City[13] = new ListItem("Aligarh");
        City[14] = new ListItem("Allahabad");
        City[15] = new ListItem("Alala");
        City[16] = new ListItem("Alwar");
        City[17] = new ListItem("Ambala");
        City[18] = new ListItem("Amber");
        City[19] = new ListItem("Amravati");
        City[20] = new ListItem("Amreli");
        City[21] = new ListItem("Amritsar");
        City[22] = new ListItem("Anakapalle");
        City[23] = new ListItem("Anand");
        City[24] = new ListItem("Anantapur");
        City[25] = new ListItem("Anklesvar");
        City[26] = new ListItem("Anuppur");
        City[27] = new ListItem("Araria");
        City[28] = new ListItem("Arcot");
        City[29] = new ListItem("Arrah");
        City[30] = new ListItem("Aruppukkottai");
        City[31] = new ListItem("Asansol");
        City[32] = new ListItem("Ashok Nagar");
        City[33] = new ListItem("Aurangabad");
        City[34] = new ListItem("Auroville");
        City[35] = new ListItem("Ayodhya");
        City[36] = new ListItem("Azamgarh");
        City[37] = new ListItem("Baharampur");
        City[38] = new ListItem("Bahraich");
        City[39] = new ListItem("Balaghat");
        City[40] = new ListItem("Balasore");
        City[41] = new ListItem("Ballia");
        City[42] = new ListItem("Balrampur");
        City[43] = new ListItem("Banda");
        City[44] = new ListItem("Banga");
        City[45] = new ListItem("Bangalore");
        City[46] = new ListItem("Banganapalle");
        City[47] = new ListItem("Banswara");
        City[48] = new ListItem("Banur");
        City[49] = new ListItem("Bardhaman");
        City[50] = new ListItem("Bareilly");
        City[51] = new ListItem("Baripada");
        City[52] = new ListItem("Barmer");
        City[53] = new ListItem("Barrackpur");
        City[54] = new ListItem("Barwani");
        City[55] = new ListItem("Banswara");
        City[56] = new ListItem("Beawar");
        City[57] = new ListItem("Belgaum");
        City[58] = new ListItem("Bellary");
        City[59] = new ListItem("Betul");
        City[60] = new ListItem("Bhagalpur");
        City[61] = new ListItem("Bhandara");
        City[62] = new ListItem("Bharatpur");
        City[63] = new ListItem("Bharuch");
        City[64] = new ListItem("Bhavnagar");
        City[65] = new ListItem("Bhilai Nagar");
        City[66] = new ListItem("Bhind");
        City[67] = new ListItem("Bhiwandi");
        City[68] = new ListItem("Bhopal");
        City[69] = new ListItem("Bhubaneshwar");
        City[70] = new ListItem("Bhuj");
        City[71] = new ListItem("Bidar");
        City[72] = new ListItem("Bihar Sharif");
        City[73] = new ListItem("Bijapur");
        City[74] = new ListItem("Bijnaur");
        City[75] = new ListItem("Bikaner");
        City[76] = new ListItem("Bilaspur");
        City[77] = new ListItem("Bilaspur");
        City[78] = new ListItem("Bilgha");
        City[79] = new ListItem("Bodh Gaya");
        City[80] = new ListItem("Bokaro Steel City");
        City[81] = new ListItem("Buldana");
        City[82] = new ListItem("Burhanpur");
        City[83] = new ListItem("Buxar");
        City[84] = new ListItem("Bulandshahr ");
        City[85] = new ListItem("Barh");
        City[86] = new ListItem("Calicut");
        City[87] = new ListItem("Cambay");
        City[88] = new ListItem("Chamoli Gopeshwar");
        City[89] = new ListItem("Champawat");
        City[90] = new ListItem("Chamrajnagar");
        City[91] = new ListItem("Chandannagar");
        City[92] = new ListItem("Chandigarh");
        City[93] = new ListItem("Chapra");
        City[94] = new ListItem("Charkhari");
        City[95] = new ListItem("Chandrapur");
        City[96] = new ListItem("Chengalpattu");
        City[97] = new ListItem("Chennai");
        City[98] = new ListItem("Chhatarpur");
        City[99] = new ListItem("Chhindwara");
        City[100] = new ListItem("Chikmagalur");
        City[101] = new ListItem("Chiplun");
        City[102] = new ListItem("Chitradurga");
        City[103] = new ListItem("Chitrakoot Dham Karwi");
        City[104] = new ListItem("Chittoor");
        City[105] = new ListItem("Coimbatore");
        City[106] = new ListItem("Contai");
        City[107] = new ListItem("Coonoor");
        City[108] = new ListItem("Cuddalore");
        City[109] = new ListItem("Cuddapah");
        City[110] = new ListItem("Cuttack");
        City[111] = new ListItem("Dabra");
        City[112] = new ListItem("Dadra");
        City[113] = new ListItem("Dahod");
        City[114] = new ListItem("Dakshineswar");
        City[115] = new ListItem("Daltonganj");
        City[116] = new ListItem("Daman");
        City[117] = new ListItem("Damoh");
        City[118] = new ListItem("Darbhanga");
        City[119] = new ListItem("Darjeeling");
        City[120] = new ListItem("Datia");
        City[121] = new ListItem("Davanagere");
        City[122] = new ListItem("Dehgam");
        City[123] = new ListItem("Dehradun");
        City[124] = new ListItem("Deoghar");
        City[125] = new ListItem("Dewas");
        City[126] = new ListItem("Delhi");
        City[127] = new ListItem("Dhar");
        City[128] = new ListItem("Dharampur");
        City[129] = new ListItem("Dharamsala");
        City[130] = new ListItem("Dharwad");
        City[131] = new ListItem("Dholka");
        City[132] = new ListItem("Dhule");
        City[133] = new ListItem("Dhulian");
        City[134] = new ListItem("Dispur");
        City[135] = new ListItem("Dindigul");
        City[136] = new ListItem("Diu");
        City[137] = new ListItem("Dombivli");
        City[138] = new ListItem("Dumdum");
        City[139] = new ListItem("Durg");
        City[140] = new ListItem("Durgapur");
        City[141] = new ListItem("Dwarka");
        City[142] = new ListItem("Ernakulam");
        City[143] = new ListItem("Erode");
        City[144] = new ListItem("Etah");
        City[145] = new ListItem("Etawah");
        City[146] = new ListItem("Faizabad");
        City[147] = new ListItem("Faridabad");
        City[148] = new ListItem("Faridkot");
        City[149] = new ListItem("Farrukhabad");
        City[150] = new ListItem("Fatehgarh");
        City[151] = new ListItem("Fatehpur Sikri");
        City[152] = new ListItem("Ferozepur");
        City[153] = new ListItem("Firozabad  ");
        City[154] = new ListItem("Greater Noida");
        City[155] = new ListItem("Gwalior");
        City[156] = new ListItem("Gadchiroli");
        City[157] = new ListItem("Gandhinagar");
        City[158] = new ListItem("Gangtok");
        City[159] = new ListItem("Ganjam");
        City[160] = new ListItem("Garcha");
        City[161] = new ListItem("Gaya");
        City[162] = new ListItem("Ghaziabad");
        City[163] = new ListItem("Ghazipur");
        City[164] = new ListItem("Goa Velha");
        City[165] = new ListItem("Godhra");
        City[166] = new ListItem("Gondiya");
        City[167] = new ListItem("Gorakhpur");
        City[168] = new ListItem("Gulbarga");
        City[169] = new ListItem("Gumla");
        City[170] = new ListItem("Guna");
        City[171] = new ListItem("Gundlupet");
        City[172] = new ListItem("Guntur");
        City[173] = new ListItem("Gurgaon");
        City[174] = new ListItem("Guwahati");
        City[175] = new ListItem("Gudarlur");
        City[176] = new ListItem("Hoshiarpur");
        City[177] = new ListItem("Haldia");
        City[178] = new ListItem("Haldwani");
        City[179] = new ListItem("Hamirpur");
        City[180] = new ListItem("Hamirpur");
        City[181] = new ListItem("Hanumangarh");
        City[182] = new ListItem("Howrah");
        City[183] = new ListItem("Harda");
        City[184] = new ListItem("Harsawa");
        City[185] = new ListItem("Haridwar");
        City[186] = new ListItem("Hubli");
        City[187] = new ListItem("Hassan");
        City[188] = new ListItem("Hastinapur");
        City[189] = new ListItem("Hathras");
        City[190] = new ListItem("Himatnagar");
        City[191] = new ListItem("Hisar");
        City[192] = new ListItem("Hansi");
        City[193] = new ListItem("Hyderabad");
        City[194] = new ListItem("Indore");
        City[195] = new ListItem("Irinjalakuda");
        City[196] = new ListItem("Jabalpur");
        City[197] = new ListItem("Jaipur");
        City[198] = new ListItem("Jais");
        City[199] = new ListItem("Jaisalmer");
        City[200] = new ListItem("Jalandhar");
        City[201] = new ListItem("Jalgaon");
        City[202] = new ListItem("Jagraon");
        City[203] = new ListItem("Jammu");
        City[204] = new ListItem("Jamnagar");
        City[205] = new ListItem("Jamshedpur");
        City[206] = new ListItem("Jaunpur");
        City[207] = new ListItem("Jhabua");
        City[208] = new ListItem("Jhalawar");
        City[209] = new ListItem("Jhansi");
        City[210] = new ListItem("Jhunjhunu");
        City[211] = new ListItem("Jodhpur");
        City[212] = new ListItem("Jorhat");
        City[213] = new ListItem("Junagadh");
        City[214] = new ListItem("Kakinada");
        City[215] = new ListItem("Kalimpong");
        City[216] = new ListItem("Kalwa");
        City[217] = new ListItem("Kalyan-Dombivali");
        City[218] = new ListItem("Kalyani");
        City[219] = new ListItem("Kanauj");
        City[220] = new ListItem("Kancheepuram");
        City[221] = new ListItem("Kandla");
        City[222] = new ListItem("Kangazha");
        City[223] = new ListItem("Kannur");
        City[224] = new ListItem("Kanpur");
        City[225] = new ListItem("Kanyakumari");
        City[226] = new ListItem("Karaikal");
        City[227] = new ListItem("Karaikudi");
        City[228] = new ListItem("Karimnagar");
        City[229] = new ListItem("Karjat");
        City[230] = new ListItem("Karnal");
        City[231] = new ListItem("Karur");
        City[232] = new ListItem("Karwar");
        City[233] = new ListItem("Kavaratti");
        City[234] = new ListItem("Khammam");
        City[235] = new ListItem("Khandwa");
        City[236] = new ListItem("Kharagpur");
        City[237] = new ListItem("Khargone");
        City[238] = new ListItem("Kheda");
        City[239] = new ListItem("Khilchipur");
        City[240] = new ListItem("Khuldabad");
        City[241] = new ListItem("Kirandul");
        City[242] = new ListItem("Kochi");
        City[243] = new ListItem("Kohima");
        City[244] = new ListItem("Kolhapur");
        City[245] = new ListItem("Kolar");
        City[246] = new ListItem("Kolhapur");
        City[247] = new ListItem("Kolkata");
        City[248] = new ListItem("Kollam");
        City[249] = new ListItem("Konark");
        City[250] = new ListItem("Korba");
        City[251] = new ListItem("Kota");
        City[252] = new ListItem("Kotdwara");
        City[253] = new ListItem("Kothagudem");
        City[254] = new ListItem("Kottarakara");
        City[255] = new ListItem("Kottayam");
        City[256] = new ListItem("Kovilpatti");
        City[257] = new ListItem("Koyampattur");
        City[258] = new ListItem("Kozhencherry");
        City[259] = new ListItem("Kozhikode");
        City[260] = new ListItem("Kulpahar");
        City[261] = new ListItem("Kumbakonam");
        City[262] = new ListItem("Kumbhraj");
        City[263] = new ListItem("Kurnool");
        City[264] = new ListItem("Kushinagar");
        City[265] = new ListItem("Karamsad");
        City[266] = new ListItem("Lalitpur");
        City[267] = new ListItem("Leh");
        City[268] = new ListItem("Lucknow");
        City[269] = new ListItem("Ludhiana");
        City[270] = new ListItem("Madanapalle");
        City[271] = new ListItem("Madgaon");
        City[272] = new ListItem("Madikeri");
        City[273] = new ListItem("Madurai");
        City[274] = new ListItem("Mahabaleswar");
        City[275] = new ListItem("Mahe");
        City[276] = new ListItem("Mahoba");
        City[277] = new ListItem("Mahwa");
        City[278] = new ListItem("Majri");
        City[279] = new ListItem("Mandla");
        City[280] = new ListItem("Mandsaur");
        City[281] = new ListItem("Mangalagiri");
        City[282] = new ListItem("Mangalore");
        City[283] = new ListItem("Mapusa");
        City[284] = new ListItem("Marmagao");
        City[285] = new ListItem("Mathura");
        City[286] = new ListItem("Machilipatnam");
        City[287] = new ListItem("Meerut");
        City[288] = new ListItem("Mirzapur");
        City[289] = new ListItem("Mohali");
        City[290] = new ListItem("Moradabad");
        City[291] = new ListItem("Motihari");
        City[292] = new ListItem("Mount Abu");
        City[293] = new ListItem("Mullanpur");
        City[294] = new ListItem("Mumbai");
        City[295] = new ListItem("Mussoorie ");
        City[296] = new ListItem("Murwara");
        City[297] = new ListItem("Murshidabad");
        City[298] = new ListItem("Muzaffarnagar");
        City[299] = new ListItem("Muzaffarpur");
        City[300] = new ListItem("Mysore");
        City[301] = new ListItem("Mokama");
        City[302] = new ListItem("Nadiad");
        City[303] = new ListItem("Nagapattinam");
        City[304] = new ListItem("Nagarkurnool");
        City[305] = new ListItem("Nagercoil");
        City[306] = new ListItem("Nagina");
        City[307] = new ListItem("Nagpur");
        City[308] = new ListItem("Nainital");
        City[309] = new ListItem("Nalgonda");
        City[310] = new ListItem("Nanded");
        City[311] = new ListItem("Nandyal");
        City[312] = new ListItem("Nandurbar");
        City[313] = new ListItem("Narasaraopet");
        City[314] = new ListItem("Narsimhapur");
        City[315] = new ListItem("Narsinghgarh");
        City[316] = new ListItem("Nashik");
        City[317] = new ListItem("Navi Mumbai");
        City[318] = new ListItem("Navsari");
        City[319] = new ListItem("Nawalgarh");
        City[320] = new ListItem("Neemuch");
        City[321] = new ListItem("Nellore");
        City[322] = new ListItem("New Guntur");
        City[323] = new ListItem("Nizamabad");
        City[324] = new ListItem("NOIDA");
        City[325] = new ListItem("Nanital");
        City[326] = new ListItem("Nurmaha");
        City[327] = new ListItem("Ootacamund");
        City[328] = new ListItem("Ongole");
        City[329] = new ListItem("Orai");
        City[330] = new ListItem("Osmanabad");
        City[331] = new ListItem("Palanpur");
        City[332] = new ListItem("Panaji");
        City[333] = new ListItem("Panchkula");
        City[334] = new ListItem("Pandharpur");
        City[335] = new ListItem("Panipat");
        City[336] = new ListItem("Panna");
        City[337] = new ListItem("Pasla");
        City[338] = new ListItem("Patan");
        City[339] = new ListItem("Pathankot");
        City[340] = new ListItem("Patiala");
        City[341] = new ListItem("Patna");
        City[342] = new ListItem("Pimpri");
        City[343] = new ListItem("Ponda");
        City[344] = new ListItem("Pondicherry");
        City[345] = new ListItem("Porbandar");
        City[346] = new ListItem("Port Blair");
        City[347] = new ListItem("Pune");
        City[348] = new ListItem("Puri");
        City[349] = new ListItem("Pushkar");
        City[350] = new ListItem("Palgha");
        City[351] = new ListItem("Punalur");
        City[352] = new ListItem("Quilon");
        City[353] = new ListItem("Raichur");
        City[354] = new ListItem("Raigarh");
        City[355] = new ListItem("Raisen");
        City[356] = new ListItem("Raipur");
        City[357] = new ListItem("Rajgarh");
        City[358] = new ListItem("Rajnandgaon");
        City[359] = new ListItem("Ramanathapuram");
        City[360] = new ListItem("Rameshwaram");
        City[361] = new ListItem("Rampur");
        City[362] = new ListItem("Ratangarh");
        City[363] = new ListItem("Ratlam");
        City[364] = new ListItem("Ratnagiri");
        City[365] = new ListItem("Raurkela");
        City[366] = new ListItem("Rae Bareli");
        City[367] = new ListItem("Sagars");
        City[368] = new ListItem("Salem");
        City[369] = new ListItem("Samastipur");
        City[370] = new ListItem("Sanawad");
        City[371] = new ListItem("Sangli");
        City[372] = new ListItem("Sathyamangalam");
        City[373] = new ListItem("Satara");
        City[374] = new ListItem("Satna");
        City[375] = new ListItem("Saharanpur");
        City[376] = new ListItem("Sehore");
        City[377] = new ListItem("Seoni");
        City[378] = new ListItem("Shajapur");
        City[379] = new ListItem("Shegaon");
        City[380] = new ListItem("Sheopur");
        City[381] = new ListItem("Shillong");
        City[382] = new ListItem("Shivpuri");
        City[383] = new ListItem("Shivani");
        City[384] = new ListItem("Sholapur");
        City[385] = new ListItem("Siddipet");
        City[386] = new ListItem("Sikar");
        City[387] = new ListItem("Silchar");
        City[388] = new ListItem("Silvassa");
        City[389] = new ListItem("Sindhanur");
        City[390] = new ListItem("Shimla");
        City[391] = new ListItem("Shimoga");
        City[392] = new ListItem("Shirala");
        City[393] = new ListItem("Siliguri");
        City[394] = new ListItem("Singrauli");
        City[395] = new ListItem("Sirohi");
        City[396] = new ListItem("Sironj");
        City[397] = new ListItem("Sitamarhi");
        City[398] = new ListItem("Sitapur");
        City[399] = new ListItem("Siwan");
        City[400] = new ListItem("Sonipat");
        City[401] = new ListItem("Sriganganagar");
        City[402] = new ListItem("Srikakulam");
        City[403] = new ListItem("Srinagar");
        City[404] = new ListItem("Surat");
        City[405] = new ListItem("Surendranagar");
        City[406] = new ListItem("Tamluk");
        City[407] = new ListItem("Tenali");
        City[408] = new ListItem("Thane");
        City[409] = new ListItem("Thanjavur");
        City[410] = new ListItem("Thathawata");
        City[411] = new ListItem("Thiruvallur");
        City[412] = new ListItem("Thrikkannamangal");
        City[413] = new ListItem("Thrissur");
        City[414] = new ListItem("Thoothukudi");
        City[415] = new ListItem("Tirupattur");
        City[416] = new ListItem("Tiruchirappalli");
        City[417] = new ListItem("Tirunelveli");
        City[418] = new ListItem("Tirupathi");
        City[419] = new ListItem("Tirupur");
        City[420] = new ListItem("Tikamgarh");
        City[421] = new ListItem("Thiruvananthapuram");
        City[422] = new ListItem("Udaipur Rajasthan");
        City[423] = new ListItem("Udaipur in Tripura");
        City[424] = new ListItem("Udhampur");
        City[425] = new ListItem("Udupi");
        City[426] = new ListItem("Udhagamandalam");
        City[427] = new ListItem("Ujjain");
        City[428] = new ListItem("Ulhasnagar");
        City[429] = new ListItem("Unnao");
        City[430] = new ListItem("Vadodara");
        City[431] = new ListItem("Vallabh Vidhyanagar");
        City[432] = new ListItem("Valsad");
        City[433] = new ListItem("Vandavasi");
        City[434] = new ListItem("Vapi");
        City[435] = new ListItem("Varanasi");
        City[436] = new ListItem("Vasai");
        City[437] = new ListItem("Vasco da Gama");
        City[438] = new ListItem("Vellore");
        City[439] = new ListItem("Vidisha");
        City[440] = new ListItem("Vijayawada");
        City[441] = new ListItem("Viluppuram");
        City[442] = new ListItem("Virar");
        City[443] = new ListItem("Visakhapatnam");
        City[444] = new ListItem("Vizianagaram");
        City[445] = new ListItem("Virudhachalam");
        City[446] = new ListItem("Vyara");
        City[447] = new ListItem("Warangal");
        City[448] = new ListItem("Wardha");
        City[449] = new ListItem("Wani");
        City[450] = new ListItem("Yavatmal");
        City[451] = new ListItem("Yanam");
        City[452] = new ListItem("Yamuna Nagar");
		City[453] = new ListItem("Hosur");

        City[454] = new ListItem("Afzalpur");
        City[455] = new ListItem("Aland");
        City[456] = new ListItem("Alur");
        City[457] = new ListItem("Anekal");
        City[458] = new ListItem("Ankola");
        City[459] = new ListItem("Arkalgud");
        City[460] = new ListItem("Arsikere");
        City[461] = new ListItem("Athni");
        City[462] = new ListItem("Aurad");
        City[463] = new ListItem("Badami");
        City[464] = new ListItem("Bagalkot");
        City[465] = new ListItem("Bagepalli");
        City[466] = new ListItem("Bailahongal");
        City[467] = new ListItem("Bangarapet");
        City[468] = new ListItem("Bantwal");
        City[469] = new ListItem("Basavakalyan");
        City[470] = new ListItem("Basavana Bagevadi");
        City[471] = new ListItem("Beltangadi");
        City[472] = new ListItem("Belur");
        City[473] = new ListItem("Bhadravati");
        City[474] = new ListItem("Bhalki");
        City[475] = new ListItem("Bhatkal");
        City[476] = new ListItem("Bidadi");
        City[477] = new ListItem("Brahmavar");
        City[478] = new ListItem("Bilgi");
        City[479] = new ListItem("Byadgi");
        City[480] = new ListItem("Challakere");
        City[481] = new ListItem("Chamrajnagar");
        City[482] = new ListItem("Channagiri");
        City[483] = new ListItem("Channapatna");
        City[484] = new ListItem("Channarayapattana");
        City[485] = new ListItem("Chik Ballapur");
        City[486] = new ListItem("Chiknayakanhalli");
        City[487] = new ListItem("Chikodi");
        City[488] = new ListItem("Chincholi");
        City[489] = new ListItem("Chintamani");
        City[490] = new ListItem("Chitapur");
        City[491] = new ListItem("Dandeli");
        City[492] = new ListItem("Deralakatte");
        City[493] = new ListItem("Devadurga");
        City[494] = new ListItem("Devanhalli");
        City[495] = new ListItem("Dod Ballapur");
        City[496] = new ListItem("Gangawati");
        City[497] = new ListItem("Gadag");
        City[498] = new ListItem("Gunlupet");
        City[499] = new ListItem("Ghataprabha");
        City[500] = new ListItem("Gauribidanur");
        City[501] = new ListItem("Gokak");
        City[502] = new ListItem("Gubbi");
        City[503] = new ListItem("Gudibanda");
        City[504] = new ListItem("Gundlupet");
        City[505] = new ListItem("H.D Kote");
        City[506] = new ListItem("Haliyal");
        City[507] = new ListItem("Hangal");
        City[508] = new ListItem("Harihar");
        City[509] = new ListItem("Harpanahalli");
        City[510] = new ListItem("Haveri");
        City[511] = new ListItem("Heggadadevanakote");
        City[512] = new ListItem("Hirekerur");
        City[513] = new ListItem("Hiriyur");
        City[514] = new ListItem("Holalkere");
        City[515] = new ListItem("Holenarsipur");
        City[516] = new ListItem("Homnabad");
        City[517] = new ListItem("Honavar");
        City[518] = new ListItem("Honnali");
        City[519] = new ListItem("Hoovina Hadagalli");
        City[520] = new ListItem("Hosanagara");
        City[521] = new ListItem("Hosdurga");
        City[522] = new ListItem("Hoskote");
        City[523] = new ListItem("Hospet");
        City[524] = new ListItem("Hukkeri");
        City[525] = new ListItem("Hungund");
        City[526] = new ListItem("Hunsur");
        City[527] = new ListItem("Harogere");
        City[528] = new ListItem("Hinkal");
        City[529] = new ListItem("Honnavar");
        City[530] = new ListItem("Hulkoti");
        City[531] = new ListItem("Indi");
        City[532] = new ListItem("Jagalur");
        City[533] = new ListItem("Jamkhandi");
        City[534] = new ListItem("Jevargi");
        City[535] = new ListItem("Joida");
        City[536] = new ListItem("Kadur");
        City[537] = new ListItem("Kalghatgi");
        City[538] = new ListItem("Kampli");
        City[539] = new ListItem("Kanakapura");
        City[540] = new ListItem("Karkal");
        City[541] = new ListItem("Karki");
        City[542] = new ListItem("Kodagu");
        City[543] = new ListItem("Khanapur");
        City[544] = new ListItem("Kollegal");
        City[545] = new ListItem("Koppa");
        City[546] = new ListItem("Koppal");
        City[547] = new ListItem("Koratagere");
        City[548] = new ListItem("Krishnarajanagar");
        City[549] = new ListItem("Krishnarajpet");
        City[550] = new ListItem("Kudligi");
        City[551] = new ListItem("Kumta");
        City[552] = new ListItem("Kundapura");
        City[553] = new ListItem("Kundgol");
        City[554] = new ListItem("Kunigal");
        City[555] = new ListItem("Kushtagi");
        City[556] = new ListItem("Lingsugur");
        City[557] = new ListItem("Munolli");
        City[558] = new ListItem("Moodbidri");
        City[559] = new ListItem("Mahalingapur");
        City[560] = new ListItem("Maddur");
        City[561] = new ListItem("Madhugiri");
        City[562] = new ListItem("Madikeri");
        City[563] = new ListItem("Magadi");
        City[564] = new ListItem("Malavalli");
        City[565] = new ListItem("Malur");
        City[566] = new ListItem("Mandya");
        City[567] = new ListItem("Manvi");
        City[568] = new ListItem("Molakalmuru");
        City[569] = new ListItem("Muddebihal");
        City[570] = new ListItem("Mudhol");
        City[571] = new ListItem("Mudigere");
        City[572] = new ListItem("Mulbagal");
        City[573] = new ListItem("Mundargi");
        City[574] = new ListItem("Mundgod");
        City[575] = new ListItem("Navanagar");
        City[576] = new ListItem("Nipani");
        City[577] = new ListItem("Nagamangala");
        City[578] = new ListItem("Nanjangud");
        City[579] = new ListItem("Narasimharajapura");
        City[580] = new ListItem("Nargund");
        City[581] = new ListItem("Navalgund");
        City[582] = new ListItem("Nelmangala");
        City[583] = new ListItem("Pandavapura");
        City[584] = new ListItem("Pavagada");
        City[585] = new ListItem("Piriyapatna");
        City[586] = new ListItem("Puttur");
        City[587] = new ListItem("Ramanagaram");
        City[588] = new ListItem("Ramdurg");
        City[589] = new ListItem("Ranibennur");
        City[590] = new ListItem("Raibag");
        City[591] = new ListItem("Ron");
        City[592] = new ListItem("Sidlingapura");
        City[593] = new ListItem("Sagar");
        City[594] = new ListItem("Sakleshpur");
        City[595] = new ListItem("Sanduru");
        City[596] = new ListItem("Saundatti");
        City[597] = new ListItem("Savanur");
        City[598] = new ListItem("Sedam");
        City[599] = new ListItem("Shahpur");
        City[600] = new ListItem("Shiggaon");
        City[601] = new ListItem("Shikaripura");
        City[602] = new ListItem("Shirhatti");
        City[603] = new ListItem("Shorapur");
        City[604] = new ListItem("Shrirangapattana");
        City[605] = new ListItem("Siddapur");
        City[606] = new ListItem("Sidlaghatta");
        City[607] = new ListItem("Sindgi");
        City[608] = new ListItem("Sindhnur");
        City[609] = new ListItem("Sira");
        City[610] = new ListItem("Sirsi");
        City[611] = new ListItem("Siruguppa");
        City[612] = new ListItem("Somvarpet");
        City[613] = new ListItem("Sorab");
        City[614] = new ListItem("Sringeri");
        City[615] = new ListItem("Srinivaspur");
        City[616] = new ListItem("Sulya");
        City[617] = new ListItem("Tarikere");
        City[618] = new ListItem("Tiptur");
        City[619] = new ListItem("Tirthahalli");
        City[620] = new ListItem("Tirumakudal-Narsipur");
        City[621] = new ListItem("Tumkur");
        City[622] = new ListItem("Turuvekere");
        City[623] = new ListItem("Ujire");
        City[624] = new ListItem("Uttarhalli");
        City[625] = new ListItem("Virajpet");
        City[626] = new ListItem("Yadgir");
        City[627] = new ListItem("Yelandur");
        City[628] = new ListItem("Yelbarga");
        City[629] = new ListItem("Yellapur");

        return City;
    }

    public static ListItem[] GetBloodGroup()
    {
        ListItem[] Bgroup = new ListItem[9];

        Bgroup[0] = new ListItem("Select");
        Bgroup[1] = new ListItem("A+");
        Bgroup[2] = new ListItem("A-");
        Bgroup[3] = new ListItem("B+");
        Bgroup[4] = new ListItem("B-");
        Bgroup[5] = new ListItem("O+");
        Bgroup[6] = new ListItem("O-");
        Bgroup[7] = new ListItem("AB+");
        Bgroup[8] = new ListItem("AB-");
        return Bgroup;

    }

    public static ListItem[] GetIndustry()
    {

        ListItem[] Industry = new ListItem[45];
        Industry[0] = new ListItem("Select Industry");
        Industry[1] = new ListItem("Accounting-Tax/Consulting");
        Industry[2] = new ListItem("Advertising/PR/Event Management");
        Industry[3] = new ListItem("Agriculture/Forestry/Fishing");
        Industry[4] = new ListItem("Apparel/Garments");
        Industry[5] = new ListItem("Architecture/Interior Design");
        Industry[6] = new ListItem("Automobiles/Auto Component/Auto Ancillary");
        Industry[7] = new ListItem("Banking/Biotechnology/Pharmaceutical/Medicine");
        Industry[8] = new ListItem("CRM/CallCentres/BPO/ITES/Med.Trans");
        Industry[9] = new ListItem("Catering/Food Services/Restaurant");
        Industry[10] = new ListItem("Construction/Cement/Metal/Steel/Iron");
        Industry[11] = new ListItem("Consulting Services");
        Industry[12] = new ListItem("Consumer Durables/FMCG");
        Industry[13] = new ListItem("Defence");
        Industry[14] = new ListItem("Educational/Training");
        Industry[15] = new ListItem("Engineering/Projects");
        Industry[16] = new ListItem("Export/Import/Merchandising");
        Industry[17] = new ListItem("Fashion/Modelling");
        Industry[18] = new ListItem("Financial Services/Stockbroking");
        Industry[19] = new ListItem("Gems & Jewellery");
        Industry[20] = new ListItem("Government Sector");
        Industry[21] = new ListItem("Healthcare");
        Industry[22] = new ListItem("Hotel/Travel/Tourism/Airlines/Hospitality");
        Industry[23] = new ListItem("IT-Hardware/Networking");
        Industry[24] = new ListItem("IT-Software");
        Industry[25] = new ListItem("Internet/Dot com/ISP");
        Industry[26] = new ListItem("Law/Legal Firms");
        Industry[27] = new ListItem("Logistics/Freight Forward/Distribution/Courier");
        Industry[28] = new ListItem("Manufacturing/Industrial");
        Industry[29] = new ListItem("Marine/Aviation/Military/Mining/Shipping");
        Industry[30] = new ListItem("NGO/Social Services");
        Industry[31] = new ListItem("Petrochemicals");
        Industry[32] = new ListItem("Petroleum/Oil and Gas/Power");
        Industry[33] = new ListItem("Printing/Packaging");
        Industry[34] = new ListItem("Projects/Infrastructure/Power/Energy");
        Industry[35] = new ListItem("Real Estate");
        Industry[36] = new ListItem("Recruitment/Placement Agencies");
        Industry[37] = new ListItem("Research/Surveyor/MR");
        Industry[38] = new ListItem("Retailing");
        Industry[39] = new ListItem("Security/Law Enforcement");
        Industry[40] = new ListItem("Software Services");
        Industry[41] = new ListItem("Sports/Recreation");
        Industry[42] = new ListItem("Telecom");
        Industry[43] = new ListItem("Warehousing");
        Industry[44] = new ListItem("Others");

        return Industry;
    }

    public static ListItem[] GetHigherEducationGeneral()
    {
        ListItem[] PgCourse = new ListItem[20];

        PgCourse[0] = new ListItem("Select");
        PgCourse[1] = new ListItem("CA");
        PgCourse[2] = new ListItem("CS");
        PgCourse[3] = new ListItem("Doctorate (PhD)");
        PgCourse[4] = new ListItem("ICWA");
        PgCourse[5] = new ListItem("Integrated PG");
        PgCourse[6] = new ListItem("LLM/ML");
        PgCourse[7] = new ListItem("M.A");
        PgCourse[8] = new ListItem("M.Arch");
        PgCourse[9] = new ListItem("M.Com");
        PgCourse[10] = new ListItem("M.Ed");
        PgCourse[11] = new ListItem("M.Pharma");
        PgCourse[12] = new ListItem("M.Sc");
        PgCourse[13] = new ListItem("M.E/M.Tech");
        PgCourse[14] = new ListItem("MBA/PGDM");
        PgCourse[15] = new ListItem("MCA");
        PgCourse[16] = new ListItem("MD/MS");
        PgCourse[17] = new ListItem("MDS");
        PgCourse[18] = new ListItem("PGDCA");
        PgCourse[19] = new ListItem("Others");
        return PgCourse;

    }

    public static ListItem[] GetEducationGeneral()
    {
        ListItem[] Education = new ListItem[22];

        Education[0] = new ListItem("Select");
        Education[1] = new ListItem("X /Secondary School");
        Education[2] = new ListItem("XII Standard(Higher Secondary)");
        Education[3] = new ListItem("B.A");
        Education[4] = new ListItem("B.Arch");
        Education[5] = new ListItem("B.Com");
        Education[6] = new ListItem("B.Ed");
        Education[7] = new ListItem("B.Pharm");
        Education[8] = new ListItem("B.Plan");
        Education[9] = new ListItem("B.Sc");
        Education[10] = new ListItem("BBA");
        Education[11] = new ListItem("BCA");
        Education[12] = new ListItem("BDS");
        Education[13] = new ListItem("B.E/B.Tech");
        Education[14] = new ListItem("BGL");
        Education[15] = new ListItem("BHM");
        Education[16] = new ListItem("BL/LLB");
        Education[17] = new ListItem("BVSC");
        Education[18] = new ListItem("Diploma");
        Education[19] = new ListItem("ITI");
        Education[20] = new ListItem("MBBS");
        Education[21] = new ListItem("Others");
        return Education;
    }

    public static ListItem[] GetProfession()
    {
        ListItem[] Profession = new ListItem[19];

        Profession[0] = new ListItem("Select");
        Profession[1] = new ListItem("Agriculture");
        Profession[2] = new ListItem("Arts");
        Profession[3] = new ListItem("Constrution");
        Profession[4] = new ListItem("Consumer Goods");
        Profession[5] = new ListItem("Corporate Services");
        Profession[6] = new ListItem("Education");
        Profession[7] = new ListItem("Finance");
        Profession[8] = new ListItem("Government");
        Profession[9] = new ListItem("High Tech");
        Profession[10] = new ListItem("Legal");
        Profession[11] = new ListItem("Manufacturing");
        Profession[12] = new ListItem("Media");
        Profession[13] = new ListItem("Medical and Health Care");
        Profession[14] = new ListItem("Non-Profit");
        Profession[15] = new ListItem("Recreation,travel and Entertainment");
        Profession[16] = new ListItem("Scientific");
        Profession[17] = new ListItem("Service Industry");
        Profession[18] = new ListItem("Transportation");

        return Profession;

    }
    public static string GetMedicalTestGridForm(string entityCode)
    {

        switch (entityCode)
        {

            case "HDFCST":
                //  return "INS_MedicalTestGrid_HDFC.aspx";
                return "INS_MedicalTestGrid_HDFC.htm";
            case "MAXNYL":
                //  return "INS_MedicalTestGrid_MAX.aspx";
                return "INS_MedicalTestGrid_MAX.htm";
            default:
                //  return "INS_MedicalTestGrid.aspx";
                return "INS_MedicalTestGrid.htm";

        }

    }

    //public static DataTable GetAllHospGroups()
    //{
    //    DataTable dt = new DataTable();
    //    string connString = ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString;
    //    OracleConnection conn = new OracleConnection(connString);
    //    string selectQuery = "Select distinct GROUPNAME from GROUP_AFFILIATION";
    //    OracleDataAdapter oAdpt = new OracleDataAdapter(selectQuery, conn);
    //    oAdpt.Fill(dt);
    //    return dt;
    //}

    public static DataTable GetGroupNames()
    {
        DataTable groupDT = null;
        OleDbDataAdapter EntityAdpt = null;
        try
        {
            groupDT = new DataTable();
            string selectQuery = "select groupname,ENTITYTYPE from MASTERGROUP";
            EntityAdpt = new OleDbDataAdapter(selectQuery, conn);
            EntityAdpt.Fill(groupDT);
        }
        catch(Exception ex)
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
        return groupDT;
    }
    public static ListItem[] GetMetroCity()
    {
        ListItem[] City = new ListItem[9];
        City[0] = new ListItem("HYDERABAD");
        City[1] = new ListItem("COIMBATORE");
        City[2] = new ListItem("BANGALORE");
        City[3] = new ListItem("CHENNAI");
        City[4] = new ListItem("DELHI");
        City[5] = new ListItem("PUNE");
        City[6] = new ListItem("KOLKATA");
        City[7] = new ListItem("MUMBAI");
        City[8] = new ListItem("MANGALORE");

        return City;
    }

    public static ListItem[] GetAppointmentType()
    {
        ListItem[] AppType = new ListItem[4];
        AppType[0] = new ListItem("Select Appointment Type", "0");
        AppType[1] = new ListItem("Consultation", "1");
        AppType[2] = new ListItem("Health Check-Up", "2");
        AppType[3] = new ListItem("Diagnostic", "3");

        return AppType;
    }

    public static ListItem[] GetAppointmentStatus()
    {
        ListItem[] AppStatus = new ListItem[9];
        AppStatus[0] = new ListItem("Select Appointment Status", "0");
        AppStatus[1] = new ListItem("Schedule", "1");
        AppStatus[2] = new ListItem("Re-Schedule", "2");
        AppStatus[3] = new ListItem("Cancel", "3");
        AppStatus[4] = new ListItem("No Show", "4");
        AppStatus[5] = new ListItem("Reported", "5");
        AppStatus[6] = new ListItem("Reports Uploaded", "6");
        AppStatus[7] = new ListItem("Re-Visit", "7");
        AppStatus[8] = new ListItem("Re-Visit-ReSchedule", "8");
        return AppStatus;
    }

    public static ListItem[] GetLabTestStatus()
    {
        ListItem[] AppStatus = new ListItem[6];
        AppStatus[0] = new ListItem("Select Lab Test Type", "0");
        AppStatus[1] = new ListItem("Unprocessed", "1");
        AppStatus[2] = new ListItem("Reported", "2");
        AppStatus[3] = new ListItem("Processed", "3");
        AppStatus[4] = new ListItem("No Show", "4");
        AppStatus[5] = new ListItem("Cancel", "5");
        return AppStatus;
    }

    public static ListItem[] GetCustomerIdcard()
    {
        ListItem[] IDCard = new ListItem[6];
        IDCard[0] = new ListItem("PAN CARD", "0");
        IDCard[1] = new ListItem("PASSPORT", "1");
        IDCard[2] = new ListItem("DRIVING LICENCE", "2");
        IDCard[3] = new ListItem("VOTER ID", "3");
        IDCard[4] = new ListItem("STUDENT ID", "4");
        IDCard[5] = new ListItem("EMPLOYEE ID", "5");
        return IDCard;
    }

    public static DataTable GetHospAssoc_MedSpeciality(string entitycode)
    {
        DataTable dt = null;
        OleDbDataAdapter oAdpt = null;
        try
        {
            dt = new DataTable();
            string selectQuery = "SELECT DISTINCT a.specialityname,a.specialityid FROM MEDICALSPECIALITY a ,AFF_HOSP_SPECIALITY b WHERE b.hospcode='" + entitycode + "' AND a.specialityid=b.specialityid order by specialityname asc";
            oAdpt = new OleDbDataAdapter(selectQuery, conn);
            oAdpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (oAdpt != null) oAdpt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public static DataTable GetMedicalSubSpeciality()
    {
        DataTable subSpDT = null;
        OleDbDataAdapter EntityAdpt = null;
        try
        {
            subSpDT = new DataTable();
            string selectQuery = "select specialityid, sub_specialityid,sub_specialityname from MEDICAL_SUB_SPECIALITY";// where specialityid=" + id + "";//"SELECT DISTINCT a.specialityname,a.specialityid FROM MEDICALSPECIALITY a ,AFF_HOSP_SPECIALITY b WHERE b.hospcode='" + hospCode + "' AND a.specialityid=b.specialityid";
            EntityAdpt = new OleDbDataAdapter(selectQuery, conn);
            EntityAdpt.Fill(subSpDT);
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
        return subSpDT;

    }

    public static string ScheduleAppointment(string userid, string sessionid)
    {
        string cachekey = sessionid + "_APPDATA";
        DataTable AppDataTable = (DataTable)HttpRuntime.Cache[cachekey];
        string msg = "";
        if (AppDataTable.Rows.Count > 0)
        {
            OleDbCommand appCmd = null;
            bool emailSend = false;
            DataRow AppDR = AppDataTable.Rows[0];
            string chekquery = "SELECT APPID FROM APPOINTMENT_DETAILS WHERE appdate=TO_DATE('" + AppDR["APPOINTMENTDATE"].ToString() + "','dd/MM/yyyy') AND providercode='" + AppDR["PROVIDERCODE"].ToString() + "' AND consultantid='" + AppDR["CONSULTANTID"].ToString() + "' AND LOWER(APP_TYPE)='" + AppDR["APP_TYPE"].ToString().ToLower() + "' AND SLOT='" + AppDR["SLOT"].ToString() + "' AND status<>'Cancel'";
            OleDbDataAdapter oadpt = new OleDbDataAdapter(chekquery, conn);
            DataTable chkDt = new DataTable();
            oadpt.Fill(chkDt);
            if (chkDt.Rows.Count > 0)
            {
                msg = "Your Appt. Could not be Booked as the Choosen Appt. Slot is already Booked...Please Re-try !!";
            }
            else
            {
                string App_time = "";
                string apptid = "";
                try
                {
                    appCmd = conn.CreateCommand();
                    appCmd.CommandType = CommandType.StoredProcedure;
                    appCmd.CommandText = "Hconnect_Appointmnet_Schedule.SCHEDULE_APPOINTMENT";
                    OleDbParameter APPID = null;
                    string customername = "";
          
                    appCmd.Parameters.AddWithValue("@TIME_VAR", AppDR["TIME"].ToString());
                    appCmd.Parameters.AddWithValue("@SLOT_VAR", AppDR["SLOT"].ToString());
                    appCmd.Parameters.AddWithValue("@APPDATE_VAR", AppDR["APPOINTMENTDATE"].ToString());
                    appCmd.Parameters.AddWithValue("@CUSTOMERNAME_VAR", AppDR["CUSTOMERNAME"].ToString());
                    appCmd.Parameters.AddWithValue("@PROVIDERCODE_VAR", AppDR["PROVIDERCODE"].ToString());
                    appCmd.Parameters.AddWithValue("@APPTYPE_VAR", AppDR["APP_TYPE"].ToString());
                    appCmd.Parameters.AddWithValue("@CONSULTANTID_VAR", AppDR["CONSULTANTID"].ToString());
                    appCmd.Parameters.AddWithValue("@SCHEDULEDBY_VAR", userid);
                    appCmd.Parameters.AddWithValue("@STATUS_VAR", AppDR["STATUS"].ToString());
                    appCmd.Parameters.AddWithValue("@CUSEMAIL_VAR", AppDR["CUSTOMER_EMAIL"].ToString());
                    appCmd.Parameters.AddWithValue("@CUSMOBILE", AppDR["CUST_MOBILE"].ToString());
                    appCmd.Parameters.AddWithValue("@CUSPHONE_VAR", AppDR["CUST_PHONE"].ToString());
                    appCmd.Parameters.AddWithValue("@CUSDOB_VAR", AppDR["CUST_DOB"].ToString());

                    appCmd.Parameters.AddWithValue("@RELATIVE_VAR", AppDR["NOMINEE"].ToString());
                    appCmd.Parameters.AddWithValue("@GENDER_VAR", AppDR["GENDER"].ToString());
                    appCmd.Parameters.AddWithValue("@IDCARD_VAR", AppDR["CUST_IDCARD"].ToString());
                    appCmd.Parameters.AddWithValue("@IDCARDNO_VAR", AppDR["CUST_IDCARDNO"].ToString());
                    appCmd.Parameters.AddWithValue("@ADDRESS_VAR", AppDR["CUST_ADD"].ToString());
                    appCmd.Parameters.AddWithValue("@CITY_VAR", AppDR["CUST_CITY"].ToString());
                    appCmd.Parameters.AddWithValue("@PINCODE_VAR", AppDR["PINCODE"].ToString());
                    appCmd.Parameters.AddWithValue("@ISFOREIGN_VAR", AppDR["FOREIGN_NATIONAL"].ToString());
                    appCmd.Parameters.AddWithValue("@COUNTRY_VAR", AppDR["COUNTRY"].ToString());
                    appCmd.Parameters.AddWithValue("@PASSPORT_VAR", AppDR["PASSPORTNO"].ToString());
                    appCmd.Parameters.AddWithValue("@VISAEXP_VAR", AppDR["VISA_EXP_DATE"].ToString());
                    appCmd.Parameters.AddWithValue("@HASINSURENCE_VAR", AppDR["HAS_HEALTH_INS"].ToString());
                    appCmd.Parameters.AddWithValue("@INSCOMP_VAR", AppDR["INSCOMPCODE"].ToString());
                    appCmd.Parameters.AddWithValue("@TPA_VAR", AppDR["TPACODE"].ToString());
                    appCmd.Parameters.AddWithValue("@TPAID_VAR", AppDR["INSCOMP"].ToString());
                    appCmd.Parameters.AddWithValue("@CONTACTPERSON_VAR", AppDR["CT_PERSON"].ToString());
                    appCmd.Parameters.AddWithValue("@CONTACTMOB_VAR", AppDR["CT_MOBILE"].ToString());
                    appCmd.Parameters.AddWithValue("@CONTACTPHONE_VAR", AppDR["CT_PHONE"].ToString());
                    appCmd.Parameters.AddWithValue("@CONTACTADDRESS_VAR", AppDR["CT_ADD"].ToString());
                    appCmd.Parameters.AddWithValue("@PATIENTREGID_VAR", AppDR["PATIENT_HOSP_REGID"].ToString());
                    appCmd.Parameters.AddWithValue("@HEALTH_CHKUP_VAR", AppDR["HEALTHCHK_PKGNAME"].ToString());
                    appCmd.Parameters.AddWithValue("@DCTEST_VAR", AppDR["DIAGNOSTICTEST"].ToString());

                    appCmd.Parameters.AddWithValue("@HOSPGROUP_VAR", AppDR["HOSPGROUP"].ToString());
                    appCmd.Parameters.AddWithValue("@LOCATION_VAR", AppDR["LOCATION"].ToString());
                    appCmd.Parameters.AddWithValue("@SPECIALITY_VAR", AppDR["SPECIALITY"].ToString());
                    appCmd.Parameters.AddWithValue("@SUBSPECIALITY_VAR", AppDR["SUB_SPECIALITY"].ToString());

                    appCmd.Parameters.AddWithValue("@EMPLOYER_VAR", AppDR["EMPLOYER"].ToString());
                    appCmd.Parameters.AddWithValue("@REASON_VAR", AppDR["REASON"].ToString());
                    appCmd.Parameters.AddWithValue("@REFDOC_VAR", AppDR["REF_DOCTOR"].ToString());

                    APPID = new OleDbParameter("@APPTID_VAR",OleDbType.VarChar);
                    APPID.Direction = ParameterDirection.Output;
                    APPID.Size = 30;
                    appCmd.Parameters.Add(APPID);

                    customername = AppDR["CUSTOMERNAME"].ToString();

                    CultureInfo culture = new CultureInfo("ru-RU");
                    string appdate = AppDR["APPOINTMENTDATE"].ToString();
                    DateTime dt = Convert.ToDateTime(appdate, culture);
                    App_time = dt.ToString("dd-MMM-yyyy") + " " + GetAppointmentTime(AppDR["SLOT"].ToString());

                    msg = "Appointment for " + customername + " Scheduled on " + App_time;

                    conn.Open();
                    appCmd.ExecuteNonQuery();
                    apptid = APPID.Value.ToString();
                    conn.Close();
                    HttpRuntime.Cache.Remove(cachekey);

                    emailSend = true;

                }
                finally
                {
                    if (conn != null)
                        conn.Close();

                    if (emailSend)
                    {
                        //DataRow AppDR = AppDataTable.Rows[0];
                        string tomobile = AppDR["CUST_MOBILE"].ToString();
                        string customername = AppDR["CUSTOMERNAME"].ToString();
                        string hospname = AppDR["HOSPNAME"].ToString();
                        string consultant = AppDR["CONSULTANTNAME"].ToString();
                        string emailto = AppDR["CUSTOMER_EMAIL"].ToString();
                        string apptype = AppDR["APP_TYPE"].ToString();
                        string healthchkup = AppDR["HEALTHCHK_PKGNAME"].ToString();
                        string dctest = AppDR["DIAGNOSTICTEST"].ToString();
                        string status = AppDR["STATUS"].ToString();

                        if (tomobile.Length > 9)
                        {
                            string smsmessage = "";
                            switch (apptype.ToLower())
                            {
                                case "consultation":
                                    smsmessage = "CUSTOMER: " + customername +
                                        "\nAPPT.ID: " + apptid +

                                "\nCONSULTANT: " + consultant +
                                "\nAPPT. TIME: " + App_time +
                                 "\nHOSPITAL: " + hospname +
                                "\nPOWERED BY www.remedinet.com";
                                    break;
                                case "health check-up":
                                    smsmessage = "CUSTOMER: " + customername +
                                        "\nAPPT.ID: " + apptid +

                                "\nHealth Check-Up: " + healthchkup +
                                "\nAPPT. TIME: " + App_time +
                                 "\nHOSPITAL: " + hospname +
                                "\nPOWERED BY www.remedinet.com";
                                    break;
                                case "diagnostic":
                                    smsmessage = "CUSTOMER: " + customername +
                                        "\nAPPT.ID: " + apptid +

                                "\nDIAGNOSTIC TEST: " + dctest +
                                "\nAPPT. TIME: " + App_time +
                                 "\nHOSPITAL: " + hospname +
                                "\nPOWERED BY www.remedinet.com";
                                    break;

                            }

                            // Helper.SMSGenerator(tomobile, smsmessage);
                            string sender = "eAppointmnt";
                            Helper.SMSGen(tomobile, smsmessage, sender);
                        }

                        if (emailto.Length > 3)
                        {
                            string cc = "";
                            string subject = "Appointment Schedule Status";
                            string message = "";
                            switch (apptype.ToLower())
                            {
                                case "consultation":

                                    message = "\n\t\tCUSTOMER NAME: " + customername +
                                         "\n\t\tAPPT.ID: " + apptid +
                                     "\n\t\tHOSPITAL: " + hospname +
                                     "\n\t\tCONSULTANT: " + consultant +
                                    "\n\t\tAPPOINTMENT TIME: " + App_time;
                                    break;

                                case "health check-up":
                                    message = "\n\t\tCUSTOMER NAME: " + customername +
                                         "\n\t\tAPPT.ID: " + apptid +
                                     "\n\t\tHOSPITAL: " + hospname +
                                     "\n\t\tHealth Check-Up: " + healthchkup +
                                    "\n\t\tAPPOINTMENT TIME: " + App_time;
                                    break;

                                case "diagnostic":
                                    message = "\n\t\tCUSTOMER NAME: " + customername +
                                         "\n\t\tAPPT.ID: " + apptid +
                                      "\n\t\tHOSPITAL: " + hospname +
                                      "\n\t\tDIAGNOSTIC TEST: " + dctest +
                                     "\n\t\tAPPOINTMENT TIME: " + App_time;
                                    break;
                            }

                            string disclaimer = "\n\n\n-------------------------------------------------------------------------------------------------------------------------------------------------------------------\n" +
                                      "POWERED BY REMEDINET TECHNOLOGIES PRIVATE LIMITED (www.remedinet.com).\n\n\n" +
                                      "DISCLAIMER: Appointments are Cancellable in case of unforeseen circumstances. However, Provider will take proper steps to Inform you a-priori. The information in this message is confidential and may be legally privileged. It is intended solely for the addressee. Access to this message by anyone else is unauthorized. If you are not the intended recipient, any disclosure, copying, or distribution of the message, or any action or omission taken by you in reliance on it, is prohibited and may be unlawful. Please immediately contact the sender if you have received this message in error. The organization is not responsible for any damage caused by a virus or alteration of the e-mail by a third  party or otherwise .The contents of this message may not necessarily represent the views or policies of Remedinet Technologies Private Limited. Thank you: Remedinet Technologies Private Limited.";
                            message = message + disclaimer;
                            Helper.EmailGenerator(emailto, cc, subject, message);
                        }

                    }
                    else
                    {
                        msg = "Request Cannot be Submitted...";
                    }
                }
            }

        }
        return msg;
    }
    public static ListItem[] GetMedCategory()
    {
        ListItem[] MedCategory = new ListItem[9];
        MedCategory[0] = new ListItem("Select Category");
        MedCategory[1] = new ListItem("CAT1");
        MedCategory[2] = new ListItem("CAT2");
        MedCategory[3] = new ListItem("CAT3");
        MedCategory[4] = new ListItem("CAT4");
        MedCategory[5] = new ListItem("CAT5");
        MedCategory[6] = new ListItem("CAT6");
        MedCategory[7] = new ListItem("CAT7");
        MedCategory[8] = new ListItem("CAT8");
        return MedCategory;
    }
    public static ListItem[] GetPrepolicyTest()
    {
        ListItem[] PrepolicyTest = new ListItem[28];

        PrepolicyTest[0] = new ListItem("Blood Sugar Tolerance (BST)");
        PrepolicyTest[1] = new ListItem("Blood Urea Nitrogen (BUN)");
        PrepolicyTest[2] = new ListItem("Calcium");
        PrepolicyTest[3] = new ListItem("Chlorides");
        PrepolicyTest[4] = new ListItem("Clotting Time");
        PrepolicyTest[5] = new ListItem("Complete Blood Count");
        PrepolicyTest[6] = new ListItem("Bio-Chemistry");
        PrepolicyTest[7] = new ListItem("DLC (Differential Leucocyte Count)");
        PrepolicyTest[8] = new ListItem("ESR (Erythrocyte Sedimentation Rate)");
        PrepolicyTest[9] = new ListItem("FBS (Fasting Blood Sugar)");
        PrepolicyTest[10] = new ListItem("GTT (Glucose Tolerance Test)");
        PrepolicyTest[11] = new ListItem("HbSAg (Australia Antegen)");
        PrepolicyTest[12] = new ListItem("HCV (Hepatitis C Virus)");
        PrepolicyTest[13] = new ListItem("HbA1c");
        PrepolicyTest[14] = new ListItem("HIV Test");
        PrepolicyTest[15] = new ListItem("MSU");
        PrepolicyTest[16] = new ListItem("MER: Medical Exam Report");
        PrepolicyTest[17] = new ListItem("Sputum Routine");
        PrepolicyTest[18] = new ListItem("TMT (Tread Mill Test)");
        PrepolicyTest[19] = new ListItem("Lipid Profile");
        PrepolicyTest[20] = new ListItem("Chest X-Ray");
        PrepolicyTest[21] = new ListItem("Thorax radiography");
        PrepolicyTest[22] = new ListItem("Full abdomen ultrasound");
        PrepolicyTest[23] = new ListItem("Mammography");
        PrepolicyTest[24] = new ListItem("Bone densitometry");
        PrepolicyTest[25] = new ListItem("Gastroscopy");
        PrepolicyTest[26] = new ListItem("Full conoloscopy");
        PrepolicyTest[27] = new ListItem("ECG");
        return PrepolicyTest;

    }

    private static string GetAppointmentTime(string slot)
    {
        string[] slotarr = slot.Split('-');
        string app_time = slotarr[0].Trim();
        return app_time;
    }

    public static DataSet hcomm_patinfo()
    {      
        //OleDbCommand Icmd = new OleDbCommand();
        //Icmd = conn.CreateCommand();
        //Icmd.CommandType = CommandType.StoredProcedure;
        //Icmd.CommandText = "sp_applicationsession";
        //Icmd.Parameters.AddWithValue("@v_hospcode", "");
        //Icmd.Parameters.AddWithValue("@cv_1", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
        //Icmd.Parameters.AddWithValue("@cv_2", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
        //Icmd.Parameters.AddWithValue("@cv_3", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
        //Icmd.Parameters.AddWithValue("@cv_4", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
        //Icmd.Parameters.AddWithValue("@cv_5", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
        //Icmd.Parameters.AddWithValue("@cv_6", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
        //Icmd.Parameters.AddWithValue("@cv_7", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

        //OleDbDataAdapter oAdpt1 = new OleDbDataAdapter(Icmd);
        System.Data.DataSet ds = new System.Data.DataSet();
        //oAdpt1.Fill(ds);
        return ds;
    }

    public static void GetEmployee(string EntityCode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter oda = null;
        DataTable dt = null;
        try
        {
            string sql = "SELECT ms.consultantid AS staffid, (ms.firstname || ' ' || ms.secondname) AS staffname,speciality AS mdname,'Consultant' AS ROLE FROM MASTERCONSULTANT ms,AFF_CONSULTANT_HOSP ah WHERE ms.consultantid=ah.CONSULTANTID and (con_status is null or con_status='Y') AND ah.hospcode=? UNION SELECT m.SID AS staffid, m.sname AS staffname,s.SPECIALITYNAME as mdname,m.role FROM MSTAFF m,MEDICALSPECIALITY s WHERE ROLE='Nurse' and status='Enabled' and m.mdid=s.specialityid AND hospcode=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("vhospcode", EntityCode);
            cmd.Parameters.AddWithValue("vhospcode", EntityCode);
            oda = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            oda.Fill(dt);

            string cachkey = "hCommEmployee_" + EntityCode;
            HttpRuntime.Cache.Insert(cachkey, dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (oda != null) oda.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
    }

    public static void GetWard(string EntityCode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter oda = null;
        try
        {
            string sql = "SELECT WID,WNAME,MDID FROM WARDINFO WHERE HOSPCODE=? AND WSTATUS=? ORDER BY LOWER(WNAME)";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vHOSPCODE", EntityCode);
            cmd.Parameters.AddWithValue("@vWSTATUS", "Active");
            oda = new OleDbDataAdapter(cmd);
            DataTable dt = new DataTable();
            oda.Fill(dt);

            string cacheKey = "hCommWard_" + EntityCode;
            HttpRuntime.Cache.Insert(cacheKey, dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));

        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (oda != null) oda.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
    }

    
    public static ListItem[] GetMicroBiologyMaterial()
    {
        ListItem[] Test = new ListItem[36];
        Test[0] = new ListItem("Select Material", "0");
        Test[1] = new ListItem("ABCESS", "1");
        Test[2] = new ListItem("BLOOD", "2");
        Test[3] = new ListItem("BIOPSY", "3");
        Test[4] = new ListItem("BONE", "4");
        Test[5] = new ListItem("BONE MARROW", "5");
        Test[6] = new ListItem("BRON LAVAGE", "6");
        Test[7] = new ListItem("BURN SWAB", "7");
        Test[8] = new ListItem("CATHETER TIP", "8");
        Test[9] = new ListItem("CSF", "9");

        Test[10] = new ListItem("CSF SHUNT", "10");
        Test[11] = new ListItem("CORNEAL SCRAP", "11");
        Test[12] = new ListItem("CERVICAL SMR", "12");
        Test[13] = new ListItem("EAR", "13");
        Test[14] = new ListItem("EYE", "14");
        Test[15] = new ListItem("ENDOTRACHEAL", "15");
        Test[16] = new ListItem("GASTRIC FLUID", "16");
        Test[17] = new ListItem("NASAL SMEAR", "17");
        Test[18] = new ListItem("LUMBAR PUNCTURE", "18");
        Test[19] = new ListItem("PHARMA MATER", "19");
        Test[20] = new ListItem("PLEURAL FLUID", "20");

        Test[21] = new ListItem("SEMEN", "21");
        Test[22] = new ListItem("SPUTUM", "22");
        Test[23] = new ListItem("STOOL", "23");
        Test[24] = new ListItem("SYNOVIAL FLUID", "24");
        Test[25] = new ListItem("THROAT", "25");
        Test[26] = new ListItem("TISSUE ", "26");
        Test[27] = new ListItem("TUBE TIP", "27");
        Test[28] = new ListItem("URINE ROUTINE", "28");
        Test[29] = new ListItem("URINE NON ROUTINE", "29");
        Test[30] = new ListItem("VAGINAL SMEAR", "30");
        Test[31] = new ListItem("WOUND SAMPLE", "31");
        Test[32] = new ListItem("DONOR SPECIMEN", "32");
        Test[33] = new ListItem("GENITAL SPECIMEN", "33");
        Test[34] = new ListItem("OTHER BODY FLUIDS", "34");
        Test[35] = new ListItem("WATER", "35");

        return Test;
    }

    public static ListItem[] GetMicroBiologyTest()
    {
        ListItem[] Test = new ListItem[21];
        Test[0] = new ListItem("Select Test", "0");
        Test[1] = new ListItem("AFB Stain", "1");
        Test[2] = new ListItem("AFB Culture", "2");
        Test[3] = new ListItem("Aerobic Culture", "3");
        Test[4] = new ListItem("Anaerobic Test", "4");
        Test[5] = new ListItem("Direct Fluro-Ab Test", "5");
        Test[6] = new ListItem("Fungal Culture", "6");
        Test[7] = new ListItem("Gram Stain", "7");
        Test[8] = new ListItem("Gram Stain + India Ink", "8");
        Test[9] = new ListItem("Giemsa Stain", "9");
        Test[10] = new ListItem("KOH", "10");
        Test[11] = new ListItem("Hanging Drop", "11");
        Test[12] = new ListItem("Liquid Antigen", "12");
        Test[13] = new ListItem("Stain for Protozoa", "13");
        Test[14] = new ListItem("Stain for Parasites", "14");
        Test[15] = new ListItem("Stain for PCP", "15");
        Test[16] = new ListItem("Stain for EHEC", "16");
        Test[17] = new ListItem("Stain for Yersinia", "17");
        Test[18] = new ListItem("Stain for DiphtheriaeE", "18");
        Test[19] = new ListItem("Wet Mount", "19");
        Test[20] = new ListItem("Water Analysis", "20");

        return Test;
    }

    public static void GetICDcode()
    {
        OleDbDataAdapter oda = null;
        try
        {
            //OleDbDataAdapter oda = new OleDbDataAdapter("SELECT w.wid as wardid,w.wname as wardname,m.specialityname as mdname FROM WARDINFO w,MEDICALSPECIALITY m WHERE w.hospcode='WOC002' AND m.SPECIALITYID=w.MDID;", conn);
            oda = new OleDbDataAdapter("SELECT DIAGNOSIS_CODE,DESCRIPTION from micd order by DIAGNOSIS_CODE", conn);
            DataTable dt = new DataTable();
            oda.Fill(dt);

            string cachkey = "ICDCODE";

            HttpRuntime.Cache.Insert(cachkey, dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (oda != null) oda.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }

    }

    //public static void GetCPTcode()
    //{

    //    string connString = ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString;
    //    OracleConnection conn = new OracleConnection(connString);

    //    //OleDbDataAdapter oda = new OleDbDataAdapter("SELECT w.wid as wardid,w.wname as wardname,m.specialityname as mdname FROM WARDINFO w,MEDICALSPECIALITY m WHERE w.hospcode='WOC002' AND m.SPECIALITYID=w.MDID;", conn);
    //    OleDbDataAdapter oda = new OleDbDataAdapter("SELECT cptcodes,groups from mcpt order by cptcodes", conn);
    //    DataTable dt = new DataTable();
    //    oda.Fill(dt);

    //    string cachkey = "CPTCODE";

    //    HttpRuntime.Cache.Insert(cachkey, dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));


    //}

    public static void GetCPTcode()
    {
        DataTable dt = null;
        OleDbDataAdapter oda = null;
        try
        {
            oda = new OleDbDataAdapter("SELECT ICDCODE cptcodes, DESCRIPTION GROUPS FROM ICD10PCS order by DESCRIPTION", conn);
            dt = new DataTable();
            oda.Fill(dt);
            string cachkey = "CPTCODE";
            HttpRuntime.Cache.Insert(cachkey, dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (oda != null) oda.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
    }


    public static ListItem[] GetBloodComponents()
    {
        ListItem[] Test = new ListItem[13];

        Test[0] = new ListItem("Whole Blood", "WHOLEBLOOD");
        Test[1] = new ListItem("Packed Red Blood Cells", "PRBC");
        Test[2] = new ListItem("Leukocyte Depleted RBC", "LDRBC");
        Test[3] = new ListItem("RBC Irradiated", "IRBC");
        Test[4] = new ListItem("RBC Frozen/ Rejenuvated", "FRBC");
        Test[5] = new ListItem("Washed Red Blood Cells", "WRBC");
        Test[6] = new ListItem("Platelet Rich Plasma", "PRPLASMA");
        Test[7] = new ListItem("Platelet Concentrate", "PLATELATECONC");
        Test[8] = new ListItem("Leukocyte Depleted Platelet", "PLATELETLD");
        Test[9] = new ListItem("Fresh Frozen Plasma", "FFPLASMA");
        Test[10] = new ListItem("Plasma Frozen Within 24 hrs", "PLASMAF24HR");
        Test[11] = new ListItem("Cryoprecipitate", "CRYOPRECIPITATE");
        Test[12] = new ListItem("Leukapheresis (Granulocytes Apheresis)", "LEUKAPHERESIS");
        return Test;
    }

    public static ListItem[] GetBiolabCategory()
    {
        ListItem[] BioLabCategory = new ListItem[17];

        BioLabCategory[0] = new ListItem("Select");
        BioLabCategory[1] = new ListItem("Blood Sugar");
        BioLabCategory[2] = new ListItem("CSF");
        BioLabCategory[3] = new ListItem("Clinical Chemistry");
        BioLabCategory[4] = new ListItem("Coagulation");
        BioLabCategory[5] = new ListItem("Drug Assays Urine/Serum");
        BioLabCategory[6] = new ListItem("Hormones");
        BioLabCategory[7] = new ListItem("Hematology");
        BioLabCategory[8] = new ListItem("Immunology/Serology");
        BioLabCategory[9] = new ListItem("Neonatal");
        BioLabCategory[10] = new ListItem("Neonatal amino acid disorders");
        BioLabCategory[11] = new ListItem("Neonatal fatty acid oxidation Disorders");
        BioLabCategory[12] = new ListItem("Neonatal organic acid disorders");
        BioLabCategory[13] = new ListItem("Special");
        BioLabCategory[14] = new ListItem("Stool");
        BioLabCategory[15] = new ListItem("Tumor marker");
        BioLabCategory[16] = new ListItem("Urine Analysis");
        return BioLabCategory;

    }

    //public static ListItem[] GetBiolabCategory()
    //{
    //    ListItem[] BioLabCategory = new ListItem[22];

    //    BioLabCategory[0] = new ListItem("Select");
    //    BioLabCategory[1] = new ListItem("Blood Sugar");
    //    BioLabCategory[2] = new ListItem("CSF");
    //    BioLabCategory[3] = new ListItem("Clinical Chemistry");
    //    BioLabCategory[4] = new ListItem("Coagulation");
    //    BioLabCategory[5] = new ListItem("Hematology");
    //    BioLabCategory[6] = new ListItem("Hepatitis");
    //    BioLabCategory[7] = new ListItem("Hormones");
    //    BioLabCategory[8] = new ListItem("Infection Serology");
    //    BioLabCategory[9] = new ListItem("Medicines");
    //    BioLabCategory[10] = new ListItem("Neonate");
    //    BioLabCategory[11] = new ListItem("Prenatal");
    //    BioLabCategory[12] = new ListItem("Proteins");
    //    BioLabCategory[13] = new ListItem("Rare");
    //    BioLabCategory[14] = new ListItem("Rheuma Factor");
    //    BioLabCategory[15] = new ListItem("Special");
    //    BioLabCategory[16] = new ListItem("Stool");
    //    BioLabCategory[17] = new ListItem("Thyroid");
    //    BioLabCategory[18] = new ListItem("Tissue Antibody");
    //    BioLabCategory[19] = new ListItem("Total Urine");
    //    BioLabCategory[20] = new ListItem("Tumor Marker");
    //    BioLabCategory[21] = new ListItem("Urine");

    //    return BioLabCategory;

    //}

    public static ListItem[] GetHcommPatientStatus()
    {
        ListItem[] status = new ListItem[5];

        status[0] = new ListItem("Select Status", "0");
        status[1] = new ListItem("Admitted", "1");
        status[2] = new ListItem("Discharged", "2");
        status[3] = new ListItem("Emergency", "3");
        status[4] = new ListItem("ICU", "4");
        return status;
    }
    public static ListItem[] GetHcommLabType()
    {
        ListItem[] lab = new ListItem[5];

        lab[0] = new ListItem("Select Lab", "0");
        lab[1] = new ListItem("Bio-Chemistry", "1");
        lab[2] = new ListItem("Pathology", "2");
        lab[3] = new ListItem("Micro-Biology", "3");
        lab[4] = new ListItem("Blood Test", "4");
        return lab;
    }

    public static ListItem[] GetOtherMedicalDepartment()
    {
        ListItem[] department = new ListItem[13];
        department[0] = new ListItem("EMERGENCY SURGERY", "30");
        department[1] = new ListItem("INTERMEDIATE CARE UNIT", "31");
        department[2] = new ListItem("EAR-NOSE-THROAT", "32");
        department[3] = new ListItem("INTENSIVE CARE UNIT", "33");
        department[4] = new ListItem("SONOGRAPHY", "34");
        department[5] = new ListItem("NUCLEAR DIAGNOSTICS", "35");
        department[6] = new ListItem("NEONATAL", "36");
        department[7] = new ListItem("CENTRAL LABORATORY", "37");
        department[8] = new ListItem("SEROLOGICAL LABORATORY", "38");
        department[9] = new ListItem("CHEMICAL LABORATORY", "39");
        department[10] = new ListItem("BACTERIOLOGICAL LABORATORY", "40");
        department[11] = new ListItem("GENERAL OUTPATIENT CLINIC", "41");
        department[12] = new ListItem("BLOOD BANK", "42");

        return department;
    }

    public static ListItem[] GetOtherDepartment()
    {
        ListItem[] department = new ListItem[7];
        department[0] = new ListItem("PRESS RELATIONS", "50");
        department[1] = new ListItem("CAFETERIA", "51");
        department[2] = new ListItem("TECHNICAL SUPPORT", "52");
        department[3] = new ListItem("IT DEPARTMENT", "53");
        department[4] = new ListItem("MANAGEMENT", "54");
        department[5] = new ListItem("ADMISSION", "55");
        department[6] = new ListItem("PHARMACY", "56");

        return department;
    }

    public static ListItem[] GetBillMethod()
    {
        ListItem[] bi = new ListItem[6];
        bi[0] = new ListItem("Cash");
        bi[1] = new ListItem("Cashless Insurance");
        bi[2] = new ListItem("Credit Card");
        bi[3] = new ListItem("CGHS");
        bi[4] = new ListItem("Corporate Credit");
        bi[5] = new ListItem("Hospital Credit");
        return bi;
    }

    public static ListItem[] GetMaritalStatus()
    {
        ListItem[] ms = new ListItem[5];
        ms[0] = new ListItem("Single");
        ms[1] = new ListItem("Married");
        ms[2] = new ListItem("Divorced");
        ms[3] = new ListItem("Widowed");
        ms[4] = new ListItem("Separated");

        return ms;
    }

    public static ListItem[] GetAssoStatus()
    {
        ListItem[] Assoc = new ListItem[10];
        Assoc[0] = new ListItem("PEOP01", "true");
        return Assoc;
    }

    public static void CreateTaxRate()
    {
        string sql = "select * from MASTERTAXRATE";
        DataTable taxDt = Helper.GetDataTableGiveSql(sql);
        string cachekey = "TaxRate";
        HttpRuntime.Cache.Insert(cachekey, taxDt, null, DateTime.MaxValue, TimeSpan.FromMinutes(30));        
    }
    public static void GetAllZone()
    {
        string sql = "SELECT DISTINCT ZONE,PAYERCODE FROM  CGHS_ADDRESS";
        DataTable taxDt = Helper.GetDataTableGiveSql(sql);
        string cachekey = "AllZone";
        HttpRuntime.Cache.Insert(cachekey, taxDt, null, DateTime.MaxValue, TimeSpan.FromMinutes(30));
    }

    public static void GetAffZone()
    {
        string sql = "SELECT ZONENAME,PAYERCODE FROM AFF_ZONE";
        DataTable taxDt = Helper.GetDataTableGiveSql(sql);
        string cachekey = "AffZone";
        HttpRuntime.Cache.Insert(cachekey, taxDt, null, DateTime.MaxValue, TimeSpan.FromMinutes(30));
    }

    public static void GetCGHSECHSData()
    {
        string sql = "SELECT CGHSCODE,ADDRESS,ZONE FROM  CGHS_ADDRESS";
        DataTable taxDt = Helper.GetDataTableGiveSql(sql);
        string cachekey = "AllCGHSData";
        HttpRuntime.Cache.Insert(cachekey, taxDt, null, DateTime.MaxValue, TimeSpan.FromMinutes(30));
    }

    public static void GetGroupAffData()
    {
        string sql = "SELECT a.GROUPNAME,a.ENTITYTYPE,b.HOSPCODE FROM MASTERGROUP a,GROUP_AFFILIATION b WHERE a.GROUPNAME=b.GROUPNAME";
        DataTable AffDt = Helper.GetDataTableGiveSql(sql);
        string cachekey = "AllGroupAff";
        HttpRuntime.Cache.Insert(cachekey, AffDt, null, DateTime.MaxValue, TimeSpan.FromMinutes(30));

    }
    public static void GetAssocSpeciality(string entitycode, string Spec)
    {
        string cachekey = entitycode + "_AffDept";
        string assocSpec = Spec.Replace("|", "','");
        string query = "SELECT * FROM MEDICALSPECIALITY WHERE TRIM(specialityname) IN('" + assocSpec.Trim() + "') order by specialityname";
        DataTable spDt = Helper.GetDataTableGiveSql(query);
        if (spDt.Rows.Count > 0)
        {
            HttpRuntime.Cache.Insert(cachekey, spDt, null, DateTime.MaxValue, TimeSpan.FromMinutes(30));
        }
    }

    public static void GetAllAffSpeciality()
    {
        string cachekey = "AllAffSpeciality";
        string query = "SELECT * FROM AFF_PROV_SPECIALITY";
        DataTable spDt = Helper.GetDataTableGiveSql(query);
        if (spDt.Rows.Count > 0)
        {
            HttpRuntime.Cache.Insert(cachekey, spDt, null, DateTime.MaxValue, TimeSpan.FromMinutes(30));
        }
    }

    public static void GetHCOMMPatientData(string pid)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        try
        {
            string cachekey = "PDATA_" + pid;
            string query = "SELECT a.PNAME,a.PR_SEX SEX,TO_CHAR(a.PR_DOB,'dd/MM/yyyy') DOB,a.PR_CORP,a.PR_CORPID,a.PR_INSURANCE INSURANCE,a.PR_TPA TPA,a.PR_TPAID,a.PR_MOBILE MOBILE,a.PR_PHONE PHONE,a.PR_PATIENTTYPE PTYPE,a.PR_BLOODGROUP BG,a.PR_POLTYPE,a.PR_POLNO,a.PR_ADD ADDRESS,a.PR_MAILID EMAIL,a.EMPLOYEEID,a.EMPLOYEENAME,a.RELATION,a.TPACODE,a.PR_AGE AGE,a.CITY,a.COUNTRY,a.POSTCODE,a.MARITALSTATUS,a.TPAZONE,a.REGFEE,a.PHOTOIDCARD,a.PAYMENTMETHOD,PR_AGE_IN,a.IMDATE,b.HISTORYID,b.MDID,b.SID,b.WID,f.WNAME,b.STATUS,TO_CHAR(b.PADMITDATE,'dd/MM/yyyy') ADATE,TO_CHAR(b.EXPDISCHARGEDATE,'dd/MM/yyyy') DDATE,b.ADVPAYED,c.BILLID,d.SPECIALITYNAME MDNAME,(e.FIRSTNAME || ' ' || e.SECONDNAME) SNAME,c.STATUS BILLSTATUS,f.wtype wtype,a.PHOTO FROM HCOMMPATIENTINFODETAILS a,PATIENTBILLINFO c,MEDICALSPECIALITY d,MASTERCONSULTANT e,PATIENTADMISSION b LEFT OUTER JOIN WARDINFO f ON (b.WID=f.WID AND b.HOSPCODE=f.HOSPCODE) WHERE a.PID=? AND a.PID=b.PID AND a.PID=c.PID AND b.MDID=d.SPECIALITYID AND b.SID=e.CONSULTANTID UNION " +
                           "SELECT PNAME,PR_SEX SEX,TO_CHAR(PR_DOB,'dd/MM/yyyy') DOB,PR_CORP,PR_CORPID,PR_INSURANCE INSURANCE,PR_TPA TPA,PR_TPAID,PR_MOBILE MOBILE,PR_PHONE PHONE,PR_PATIENTTYPE PTYPE,PR_BLOODGROUP BG,PR_POLTYPE,PR_POLNO,PR_ADD ADDRESS,PR_MAILID EMAIL,EMPLOYEEID,EMPLOYEENAME,RELATION,TPACODE,PR_AGE AGE,CITY,COUNTRY,POSTCODE,MARITALSTATUS,TPAZONE,REGFEE,PHOTOIDCARD,PAYMENTMETHOD,PR_AGE_IN,IMDATE,NULL HISTORYID,NULL MDID,NULL SID,NULL WID,NULL WNAME,NULL STATUS,NULL ADATE,NULL DDATE,NULL ADVPAYED,NULL BILLID,NULL MDNAME,NULL SNAME,NULL BILLSTATUS, NULL wtype,PHOTO FROM HCOMMPATIENTINFODETAILS WHERE PID=? AND PR_PATIENTTYPE IS NULL ";

            cmd = new OleDbCommand(query, conn);
            cmd.Parameters.AddWithValue("@vPID", pid);
            cmd.Parameters.AddWithValue("@vPID2", pid);
            da = new OleDbDataAdapter(cmd);
            DataTable spDt = new DataTable();
            da.Fill(spDt);

            if (spDt.Rows.Count > 0)
            {
                HttpRuntime.Cache.Remove(cachekey);
                HttpRuntime.Cache.Insert(cachekey, spDt, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
            }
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
    }
      

    public static void GetHCOMMPatientInfo(string entitycode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        try
        {
            string cachekey = "HISPDATA_" + entitycode;

            string query = "SELECT a.PR_MOBILE,a.PID,a.PNAME,a.HOSPCODE,b.WID,b.WNAME,b.PTYPE,b.SNAME,b.SID,b.MDNAME,b.MDID,b.STATUS FROM HCOMMPATIENTINFODETAILS a LEFT OUTER JOIN (SELECT p.PID,p.PNAME,p.WID,w.WNAME,p.PTYPE,(m.FIRSTNAME||' '||m.SECONDNAME) SNAME,p.SID,s.SPECIALITYNAME MDNAME,p.MDID,p.STATUS,p.HOSPCODE FROM MASTERCONSULTANT m,MEDICALSPECIALITY s,PATIENTADMISSION p LEFT OUTER JOIN WARDINFO w ON (p.WID=w.WID AND w.HOSPCODE=?) WHERE p.SID=m.CONSULTANTID AND p.MDID=s.SPECIALITYID AND p.HOSPCODE=?) b ON (a.PID=b.PID) WHERE a.HOSPCODE=?";
            cmd = new OleDbCommand(query, conn);
            cmd.Parameters.AddWithValue("@vENTITYCODE1", entitycode);
            cmd.Parameters.AddWithValue("@vENTITYCODE2", entitycode);
            cmd.Parameters.AddWithValue("@vENTITYCODE3", entitycode);
            adpt = new OleDbDataAdapter(cmd);
            DataTable spDt = new DataTable();
            adpt.Fill(spDt);

            HttpRuntime.Cache.Insert(cachekey, spDt, null, DateTime.Now.AddMinutes(30), TimeSpan.Zero);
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
    }

    public static ListItem[] GetPharmaStatus()
    {
        ListItem[] pharma = new ListItem[6];
        pharma[0] = new ListItem("Select Status");
        pharma[1] = new ListItem("Requested");
        pharma[2] = new ListItem("Accepted");
        pharma[3] = new ListItem("No Delivery");
        pharma[4] = new ListItem("Delivered");
        pharma[5] = new ListItem("Cancel");

        return pharma;
    }

    public static string OrderPharmacy()
    {
        string userid = HttpContext.Current.Session["userid"].ToString();
        string sessionid = HttpContext.Current.Session.SessionID.ToString();
        string cachekey = sessionid + "_phOrderData";
        DataTable AppDataTable = (DataTable)HttpRuntime.Cache[cachekey];   
        OleDbCommand OrdCmd = null;
        bool emailSend = false;
        string App_time = "";
        string apptid = "";
        string msg = "";

        conn.Open();
        OrdCmd = conn.CreateCommand();
        OrdCmd.CommandType = CommandType.StoredProcedure;
        OrdCmd.CommandText = "HCON_PHARMAORDER.ORDERPHARMACY";

        DataRow AppDR = AppDataTable.Rows[0];

        string cusname = AppDR["CUS_NAME"].ToString().Trim();
        string tomobile = AppDR["MOBILE"].ToString().Trim();
        string email = AppDR["EMAIL"].ToString().Trim();
        string orderid = AppDR["ORDERID"].ToString().Trim();
        string entiyname = AppDR["ENTITYNAME"].ToString().Trim();
        string reqitems = AppDR["REQ_ITEM"].ToString().Trim();
        string qty = AppDR["REQ_QUANTITY"].ToString().Trim();

        OrdCmd.Parameters.AddWithValue("@ORDERID_VAR", AppDR["ORDERID"].ToString());
        OrdCmd.Parameters.AddWithValue("@CUS_NAME_VAR", AppDR["CUS_NAME"].ToString());
        OrdCmd.Parameters.AddWithValue("@CUS_PHARMAID_VAR", AppDR["CUS_PHARMAID"].ToString());
        OrdCmd.Parameters.AddWithValue("@ADDRESS_VAR", AppDR["ADDRESS"].ToString());

        OrdCmd.Parameters.AddWithValue("@CITY_VAR", AppDR["CITY"].ToString());
        OrdCmd.Parameters.AddWithValue("@PINCODE_VAR", AppDR["PINCODE"].ToString());
        OrdCmd.Parameters.AddWithValue("@LANDMARK1_VAR", AppDR["LANDMARK1"].ToString());
        OrdCmd.Parameters.AddWithValue("@MOBILE_VAR", AppDR["MOBILE"].ToString());
        OrdCmd.Parameters.AddWithValue("@PHONE_VAR", AppDR["PHONE"].ToString());
        OrdCmd.Parameters.AddWithValue("@EMAIL_VAR", AppDR["EMAIL"].ToString());
        OrdCmd.Parameters.AddWithValue("@REQ_ITEM_VAR", AppDR["REQ_ITEM"].ToString());
        OrdCmd.Parameters.AddWithValue("@REQ_QUANTITY_VAR", AppDR["REQ_QUANTITY"].ToString());
        OrdCmd.Parameters.AddWithValue("@STRENGTH_VAR", AppDR["STRENGTH"].ToString());

        OrdCmd.Parameters.AddWithValue("@PRE_DOCTOR_VAR", AppDR["PRE_DOCTOR"].ToString());
        OrdCmd.Parameters.AddWithValue("@PRE_FILE_VAR", AppDR["PRE_FILE"].ToString());
        OrdCmd.Parameters.AddWithValue("@FILE_REMARKS_VAR", AppDR["FILE_REMARKS"].ToString());

        OrdCmd.Parameters.AddWithValue("@STATUS_VAR", AppDR["STATUS"].ToString());
        OrdCmd.Parameters.AddWithValue("@SCHED_BY_VAR", userid);
        OrdCmd.Parameters.AddWithValue("@ENTITYCODE_VAR", AppDR["ENTITYCODE"].ToString());
        OrdCmd.Parameters.AddWithValue("@LOCATION_VAR", AppDR["LOCATION"].ToString());
        OrdCmd.Parameters.AddWithValue("@GROUPCOE_VAR", AppDR["GROUPCOE"].ToString());
        OrdCmd.ExecuteNonQuery();
        conn.Close();

        HttpRuntime.Cache.Remove(cachekey);
        msg = "Pharmacy Order for " + cusname + " is Submitted !!";
        emailSend = true;

        if (emailSend)
        {
            try
            {
                String[] items = reqitems.Split('|');
                String[] quantity = qty.Split('|');
                string req_item = "";
                for (int i = 0; i < items.Length; i++)
                {
                    req_item = req_item + "," + items[i] + " - " + quantity[i];
                }

                if (tomobile.Length > 9)
                {
                    string smsmessage = "CUSTOMER: " + cusname +
                                       "\nORDER ID: " + orderid +
                                          "\nPHARMACY: " + entiyname +
                   "\nITEMS: " + req_item.Trim(',') +
                   "\nPOWERED BY www.remedinet.com";
                    string sender = "ePharmacy";
                    Helper.SMSGen(tomobile, smsmessage, sender);
                }
                if (email.Length > 3)
                {
                    string cc = "";
                    string subject = "Pharmacy Order Status";
                    string message = "CUSTOMER: " + cusname +
                                       "\nORDER ID: " + orderid +
                                          "\nPHARMACY: " + entiyname +
                   "\nITEMS: " + req_item.Trim(',') +
                   "\nPOWERED BY www.remedinet.com";

                    string disclaimer = "\n\n\n-------------------------------------------------------------------------------------------------------------------------------------------------------------------\n" +
                              "POWERED BY REMEDINET TECHNOLOGIES PRIVATE LIMITED (www.remedinet.com).\n\n\n" +
                              "DISCLAIMER: The information in this message is confidential and may be legally privileged. It is intended solely for the addressee. Access to this message by anyone else is unauthorized. If you are not the intended recipient, any disclosure, copying, or distribution of the message, or any action or omission taken by you in reliance on it, is prohibited and may be unlawful. Please immediately contact the sender if you have received this message in error. The organization is not responsible for any damage caused by a virus or alteration of the e-mail by a third  party or otherwise .The contents of this message may not necessarily represent the views or policies of Remedinet Technologies Private Limited. Thank you: Remedinet Technologies Private Limited.";

                    message = message + disclaimer;
                    Helper.EmailGenerator(email, cc, subject, message);
                }
            }
            catch
            {

            }
            finally
            {
                if (conn.State != ConnectionState.Closed)
                {
                    conn.Close();
                }
                // return msg;
            }
        }
        else
        {
            msg = "Request Cannot be Submitted";
        }

        return msg;
    }

    public static string GetApprovalForm(string TPACode,string status)
    {
        switch (TPACode)
        {
            case "TTKBNG":
            case "TTKCHE":
            case "TTK001":
                return "AuthorizationLetter_ttk.aspx";

            case "RAKSHA":
                return "AuthorizationLetter_Raksha.aspx";

            case "MEDSAVE":
                return "AuthorizationLetter_Medsave.aspx";

            case "GENINS":
                return "AuthorizationLetter_genins.aspx";

            case "BAJAJALLIANZ":
                return "AuthorizationLetter_BajajAllianj.aspx";

            case "MEDIBNG":
                return "AuthorizationLetter_Mediassist.aspx";
            case "UHCTPA":
                if (status.Equals("DENIED"))
                {
                    return "Denied_UHCTPA.aspx";
                }
                else if (status.Equals("NEED MORE INFO"))
                {
                    return "NEEDINFO_UHCTPA.aspx";
                }
                else
                {
                    return "AuthorizationLetter_UHC.aspx";
                }                 
                break;
            case "DHS":
                return "AuthorizationLetter_DHS.aspx";
                break;
            case "FHP001":
                return "AuthorizationLetter_FHPL.aspx";
            case "CGHS01":
                return "AuthLetter_CGHS.aspx";
                break;
            case "EMTS01":
                return "AuthLetter_emsl.aspx";
                break;
            case "VIPL01":
                return "AuthLetter_vipul.aspx";
                break;
            case "ECHS01":
                return "AuthLetter_ECHS.aspx";
                break;
            case "ICILOM":
                if (status.Equals("DENIED"))
                {
                    return "Denied_ICILOM.aspx";
                }
                else if (status.Equals("NEED MORE INFO"))
                {
                    return "NEEDINFO_ICILOM.aspx";
                }
                else
                {
                    return "AuthLetter_ICI_Lom.aspx";
                }                
                break;
			case "T_12860":
                return "AuthLetter_T_12860.aspx";
                break;
            case "T_15020":
                return "AuthLetter_T_15020.aspx";
                break;
            default:
                return "AuthorizationLetter.aspx";

        }
    }

    public static void CreatePackageRateCache(string payercode, string providercode)
    {
        string cachekey = payercode + providercode + "_PR";        
        OleDbCommand TemplateCmd = conn.CreateCommand();
        TemplateCmd.CommandType = CommandType.StoredProcedure;
        TemplateCmd.CommandText = "GetPackgeTemplate";
        TemplateCmd.Parameters.AddWithValue("@PayerCode_var", payercode);

        // TemplateCmd.Parameters.AddWithValue("@package_cursor");
        OleDbDataAdapter oAdpt = new OleDbDataAdapter(TemplateCmd);
        DataTable oDt = new DataTable();
        oAdpt.Fill(oDt);

        OleDbCommand Rate1Cmd = conn.CreateCommand();
        Rate1Cmd.CommandType = CommandType.StoredProcedure;
        Rate1Cmd.CommandText = "GetPackgeRate1";
        Rate1Cmd.Parameters.AddWithValue("@PayerCode", payercode);
        Rate1Cmd.Parameters.AddWithValue("@ProviderCode", providercode);
        // Rate1Cmd.Parameters.AddWithValue("@package_cursor",OleDbType.);
        OleDbDataAdapter oAdpt1 = new OleDbDataAdapter(Rate1Cmd);
        DataTable oDt1 = new DataTable();
        oAdpt1.Fill(oDt1);

        OleDbCommand Rate2Cmd = conn.CreateCommand();
        Rate2Cmd.CommandType = CommandType.StoredProcedure;
        Rate2Cmd.CommandText = "GetPackgeRate2";
        Rate2Cmd.Parameters.AddWithValue("@PayerCode", payercode);
        Rate2Cmd.Parameters.AddWithValue("@ProviderCode", providercode);
        // Rate2Cmd.Parameters.AddWithValue("@package_cursor");
        OleDbDataAdapter data2 = new OleDbDataAdapter(Rate2Cmd);
        DataTable oDt2 = new DataTable();
        data2.Fill(oDt2);

        DataTable oracleDT = new DataTable();

        oracleDT.Columns.Add("procedure_description");
        oracleDT.Columns.Add("Rate_GeneralWard");
        oracleDT.Columns.Add("Rate_SemiPvt");
        oracleDT.Columns.Add("Rate_Pvt");
        oracleDT.Columns.Add("procedurecode");
        int count = 1000;
        DataRow oracleDR;
        foreach (DataRow dr in oDt.Rows)
        {
            oracleDR = oracleDT.NewRow();
            oracleDR[0] = dr[dr.Table.Columns[1]].ToString();
            oracleDR[4] = dr[dr.Table.Columns[0]].ToString();

            if (count <= 1700)
            {
                int j = 0;
                foreach (DataRow row in oDt1.Rows)
                {
                    j++;
                    for (int i = 0; i < oDt1.Columns.Count; i++)
                    {
                        if (dr[dr.Table.Columns[0]].ToString() == row.Table.Columns[i].ColumnName.ToString())
                        {
                            oracleDR[j] = row[row.Table.Columns[i].ColumnName].ToString();
                        }
                    }

                }
            }
            else
            {
                int k = 0;
                foreach (DataRow row1 in oDt2.Rows)
                {
                    k++;
                    for (int i = 0; i < oDt2.Columns.Count; i++)
                    {
                        if (dr[dr.Table.Columns[0]].ToString() == row1.Table.Columns[i].ColumnName.ToString())
                        {
                            oracleDR[k] = row1[row1.Table.Columns[i].ColumnName].ToString();
                        }
                    }

                }
            }
            oracleDT.Rows.Add(oracleDR);
            count++;
        }
        HttpRuntime.Cache.Insert(cachekey, oracleDT, null, DateTime.MaxValue, TimeSpan.FromMinutes(30));

        TemplateCmd.Dispose();
        oAdpt.Dispose();
        oAdpt1.Dispose();
        data2.Dispose();
        if (conn.State != ConnectionState.Closed)
        {
            conn.Close();
        }
    }


    public static string[,] SearchEnginRule()
    {
        string[,] SearchRule = new string[,] {
        {"HYDERABAD, COIMBATORE, BANGALORE, CHENNAI, DELHI, PUNE, KOLKATA, MUMBAI, MANGALORE, COCHIN","","LOC"},       
        { "Doctor, Consultant,Physician,Hospital,Lab,Today,Tomorrow, Specialist,speciality, Demo,Not,is,was,were,how,when,where,to,in,for,of,this,that,those,the,an,and", "",""},
        { "ENT,Ear, Nose, Throat", "OTORHINOLARYNGOLOGY","SPECIALITY"},
        { "Children, Baby", "PEDIATRICS","SPECIALITY"},
        { "Heart,cholesterol", "CARDIOLOGY","SPECIALITY"},
        { "Teeth Problem, Teeth Decay", "DENTISTRY","SPECIALITY"},
        { "Eye", "OPTHALMOLOGY","SPECIALITY"},
        { "Skin,Sun Burn", "DERMATOLOGY, PLASTIC SURGERY","SPECIALITY"},
        { "Chest", "INTERNAL MEDICINE","SPECIALITY"},
        { "Fracture,Bone,joints", "ORTHOPEDICS","SPECIALITY"},
        { "Head, Brain,Headache", "NEUROLOGY","SPECIALITY"},        
        { "Muscleache", "ORTHOPEDICS,PSYCHOTHERAPY","SPECIALITY"},
        { "Cancer", "ONCOLOGY","SPECIALITY"},
        { "Chicken pox", "PEDIATRICS,DERMATOLOGY","SPECIALITY"},   
        { "rash,allergy", "DERMATOLOGY,ALLERGY/IMMUNOLOGY","SPECIALITY"}, 
        { "Breast", "ONCOLOGY,GYANECOLOGY & OBSTETRICS","SPECIALITY"},
        { "insomnia,sleeplessness", "SLEEP MEDICINE","SPECIALITY"},
        { "snoring,sleep walking", "SLEEP MEDICINE","SPECIALITY"},
        { "sleeping problem", "SLEEP MEDICINE","SPECIALITY"},
        { "asthma", "PULMONOLOGY","SPECIALITY"},
        { "breathing difficulty", "PULMONOLOGY","SPECIALITY"},
        { "wheezing", "PULMONOLOGY","SPECIALITY"},
        { "poison,poisoning", "TOXICOLOGY","SPECIALITY"},
        { "blood, RBC, WBC, Platelet, clot", "HAEMATOLOGY","SPECIALITY"},
        { "woman,women,lady,girl,obg", "GYANECOLOGY & OBSTETRICS","SPECIALITY"},            
        { "mind,mood,depression,mental", "PSYCHIATRY","SPECIALITY"},
        { "fever,cough,cold,common cold", "INTERNAL MEDICINE","SPECIALITY"},
        { "plastic surgeon", "PLASTIC SURGERY","SPECIALITY"}
        };
        return SearchRule;
    }

    public static ListItem[] GetCGHSCardType()
    {
        ListItem[] card = new ListItem[9];
        card[0] = new ListItem("Select Card Type");
        card[1] = new ListItem("Pensioners");
        card[2] = new ListItem("Serving");
        card[3] = new ListItem("Lok Sabha MP");
        card[4] = new ListItem("Rajya Sabha MP");
        card[5] = new ListItem("Ex-MP");
        card[6] = new ListItem("Freedom Fighter");
        card[7] = new ListItem("Journalist");
        card[8] = new ListItem("Others");

        return card;
    }



    public static ListItem[] GetTpastatus()
    {
        ListItem[] status = new ListItem[13];
        status[0] = new ListItem("NEED MORE INFO", "1");
        status[1] = new ListItem("APPROVED", "2");
        status[2] = new ListItem("DENIED", "3");
        status[3] = new ListItem("ENHANCED", "4");
        status[4] = new ListItem("RECOMMENDED", "5");
        status[5] = new ListItem("NOT ENTITLED", "6");
        status[6] = new ListItem("ACKNOWLEDGED", "7");
        status[7] = new ListItem("NO COMMENT", "8");

        status[8] = new ListItem("CASHLESS REQUEST", "9");
        status[9] = new ListItem("INFO SUBMITTED", "10");
        status[10] = new ListItem("CANCELLED", "11");

        status[11] = new ListItem("WAIT FOR PAYER APPROVAL", "12");
        status[12] = new ListItem("VALIDATED", "13");
        return status;
    }
    public static ListItem[] GetHospitalStatus()
    {
        ListItem[] status = new ListItem[10];
        status[0] = new ListItem("SUBMITTED", "1");
        status[1] = new ListItem("EMERGENCY", "2");
        status[2] = new ListItem("INFO SUBMITTED", "3");
        status[3] = new ListItem("ENHANCE", "4");
        status[4] = new ListItem("RECONSIDER", "5");
        status[5] = new ListItem("REFERRAL", "6");

        status[6] = new ListItem("ACCEPTED", "7");
        status[7] = new ListItem("NEED MORE INFO", "8");
        status[8] = new ListItem("DENIED", "9");
        status[9] = new ListItem("CANCEL", "10");
        return status;
    }

    public static string[] GethConInt()
    {
        string[] hConInt = new string[] { "DEMOH01" };
        return hConInt;
    }
    public static string[] GetPPNInt()
    {
        string[] tpacode = { "UHCTPA","DEMOTPA","MEDIBNG" };
        return tpacode;
    }

    public static string[] GetAffClaimReImburser0()
    {
        string[] ClaimReImb = new string[] { "DEMOTPA" };
        return ClaimReImb;
    }
    public static ListItem[] GetAffClaimReImburser()
    {
        ListItem[] ClaimReImb = new ListItem[2];

        ClaimReImb[0] = new ListItem("Select Payer", "0");
        ClaimReImb[1] = new ListItem("DEMO TPA", "DEMOTPA");
        return ClaimReImb;
    }

    public static ListItem[] GetReImbursementStatus()
    {
        ListItem[] ReImbursement = new ListItem[8];
        ReImbursement[0] = new ListItem("Select Status");
        ReImbursement[1] = new ListItem("SUBMITTED");
        ReImbursement[2] = new ListItem("APPROVED");
        ReImbursement[3] = new ListItem("DENIED");
        ReImbursement[4] = new ListItem("RECONSIDER");
        ReImbursement[5] = new ListItem("NEED MORE INFO");
        ReImbursement[6] = new ListItem("INFO SUBMITTED");
        ReImbursement[7] = new ListItem("CANCELLED");

        return ReImbursement;
    }

    public static ListItem[] GetRelation()
    {
        ListItem[] relation = new ListItem[25];
        relation[0] = new ListItem("Select Relation", "0");
        relation[1] = new ListItem("Aunt", "E");
        relation[2] = new ListItem("Brother", "Y");
        relation[3] = new ListItem("Brother-In-Law", "R");
        relation[4] = new ListItem("Daughter", "D");
        relation[5] = new ListItem("Daughter-In-Law", "J");
        relation[6] = new ListItem("Father", "F");
        relation[7] = new ListItem("Father-In-Law", "Q");
        relation[8] = new ListItem("Grand Daughter", "V");
        relation[9] = new ListItem("Grand Father", "L");
        relation[10] = new ListItem("Grand Mother", "G");
        relation[11] = new ListItem("Grand Son", "T");
        relation[12] = new ListItem("Husband", "H");
        relation[13] = new ListItem("Mother", "O");
        relation[14] = new ListItem("Mother-In-Law", "P");
        relation[15] = new ListItem("Neice", "A");
        relation[16] = new ListItem("Nephew", "B");
        relation[17] = new ListItem("Self/Employee", "M");
        relation[18] = new ListItem("Sister", "Z");
        relation[19] = new ListItem("Sister-In-Law", "U");
        relation[20] = new ListItem("Son", "S");
        relation[21] = new ListItem("Son-In-Law", "K");
        relation[22] = new ListItem("Uncle", "C");
        relation[23] = new ListItem("Wife", "W");
        relation[24] = new ListItem("Others", "X");

        return relation;
    }


    public static bool CheckBlackList(string inputstr)
    {
        string[] blacklist = new string[] { "'", "--", ";", "<", "/>" ,"/*","*/"};
        bool retval = false;
        for (int i = 0; i < blacklist.Length; i++)
        {
            if (inputstr.Contains(blacklist[i].ToString()))
            {
                retval = true;
                break;
            }
        }
        return retval;

    }

    //public static void GetAllAdvertizers()
    //{
    //    string cachekey = "AllAdvertizers";
    //    string query = "select ENTITYCODE,ENTITYNAME from masteradvertizer order by ENTITYNAME asc";
    //    DataTable spDt = Helper.GetDataTableGiveSql(query);
    //    if (spDt.Rows.Count > 0)
    //    {
    //        HttpRuntime.Cache.Insert(cachekey, spDt, null, DateTime.Now.AddMinutes(30), TimeSpan.Zero);
    //    }
    //}

    //public static void GetAllAdkeywords()
    //{
    //    string cachekey = "AllAdkeywords";
    //    string query = "select  KEYWORDID,KEYWORD from MASTERADKEY order by KEYWORD asc";
    //    DataTable spDt = Helper.GetDataTableGiveSql(query);
    //    if (spDt.Rows.Count > 0)
    //    {
    //        HttpRuntime.Cache.Insert(cachekey, spDt, null, DateTime.Now.AddMinutes(30), TimeSpan.Zero);
    //    }
    //}

    public static void GetServiceModelData()
    {
        try
        {
            string selectQuery = "SELECT ENTITYCODE,PLATFORM,PLAN,STATUS,CASE WHEN (REMTIMEPRD<30 AND REMTIMEPRD>=0 AND CASEVOLUME-USEDVOL>=1) OR ((CASEVOLUME-USEDVOL)<(CASEVOLUME/TIMEPERIOD) AND CASEVOLUME-USEDVOL>=1 AND REMTIMEPRD>=0) THEN 'Y' ELSE 'N' END RENEWAL,CASE WHEN (REMTIMEPRD<0 AND REMGRACEPRD>=0) OR (CASEVOLUME-USEDVOL<1 AND REMGRACEPRD>=0) THEN 'Y' ELSE 'N' END EXPIRED,CASE WHEN REMGRACEPRD<0 THEN 'Y' ELSE 'N' END GRACEPRDEXPIRED,REMTIMEPRD FROM (SELECT ENTITYCODE,PLATFORM,TO_DATE(SUBSTR(ENDDATE,1,INSTR(ENDDATE,'|',1,1)-1),'dd/MM/yyyy')-TO_DATE(TO_CHAR(SYSDATE,'dd/MM/yyyy'),'dd/MM/yyyy') REMTIMEPRD,TO_DATE(SUBSTR(GRACEPRDDATE,1,INSTR(GRACEPRDDATE,'|',1,1)-1),'dd/MM/yyyy')-TO_DATE(TO_CHAR(SYSDATE,'dd/MM/yyyy'),'dd/MM/yyyy') REMGRACEPRD,SUBSTR(CASEVOLUME,1,INSTR(CASEVOLUME,'|',1,1)-1) CASEVOLUME,SUBSTR(TIMEPERIOD,1,INSTR(TIMEPERIOD,'|',1,1)-1) TIMEPERIOD,STATUS,PLAN," +
                                 "CASE WHEN PLATFORM='PPN' THEN (SELECT COUNT(REFNO) FROM PATIENTINFODETAILS p WHERE p.TPACODE=ENTITYCODE AND ENTITYTYPE='T' AND TO_DATE(TO_CHAR(TO_DATE(p.DATETIME,'MM/dd/yyyy HH:MI:SS AM'),'dd/MM/yyyy'),'dd/MM/yyyy') BETWEEN TO_DATE(SUBSTR(STARTDATE,1,INSTR(STARTDATE,'|',1,1)-1),'dd/MM/yyyy') AND TO_DATE(SUBSTR(ENDDATE,1,INSTR(ENDDATE,'|',1,1)-1),'dd/MM/yyyy')+1) + (SELECT COUNT(p.REFNO) FROM PATIENTINFODETAILS p,TPADETAILS t WHERE p.REFNO=t.REFNO AND ENTITYTYPE='H' AND t.HOSPCODE=ENTITYCODE AND TO_DATE(TO_CHAR(TO_DATE(p.datetime,'MM/dd/yyyy HH:MI:SS AM'),'dd/MM/yyyy'),'dd/MM/yyyy') BETWEEN TO_DATE(SUBSTR(STARTDATE,1,INSTR(STARTDATE,'|',1,1)-1),'dd/MM/yyyy') AND TO_DATE(SUBSTR(ENDDATE,1,INSTR(ENDDATE,'|',1,1)-1),'dd/MM/yyyy')+1) WHEN PLATFORM='hConnect' THEN (SELECT COUNT(APPID) FROM APPOINTMENT_DETAILS WHERE PROVIDERCODE=ENTITYCODE AND TO_DATE(TO_CHAR(SUBMISSIONDATE,'dd/MM/yyyy'),'dd/MM/yyyy') BETWEEN TO_DATE(SUBSTR(STARTDATE,1,INSTR(STARTDATE,'|',1,1)-1),'dd/MM/yyyy') AND TO_DATE(SUBSTR(ENDDATE,1,INSTR(ENDDATE,'|',1,1)-1),'dd/MM/yyyy')+1) " +
                                 "WHEN PLATFORM='Pharmacy' THEN (SELECT COUNT(p.ORDERID) FROM PHARMA_ORDERDETAILS p WHERE p.ENTITYCODE=ENTITYCODE AND TO_DATE(TO_CHAR(p.REQ_TIME,'dd/MM/yyyy'),'dd/MM/yyyy') BETWEEN TO_DATE(SUBSTR(STARTDATE,1,INSTR(STARTDATE,'|',1,1)-1),'dd/MM/yyyy') AND TO_DATE(SUBSTR(ENDDATE,1,INSTR(ENDDATE,'|',1,1)-1),'dd/MM/yyyy')+1) WHEN PLATFORM='PrePolicy' THEN (SELECT COUNT(REFID) FROM CUSTOMERINFODETAILS WHERE DCCODE=ENTITYCODE AND TO_DATE(TO_CHAR(SUBTIME,'dd/MM/yyyy'),'dd/MM/yyyy') BETWEEN TO_DATE(SUBSTR(STARTDATE,1,INSTR(STARTDATE,'|',1,1)-1),'dd/MM/yyyy') AND TO_DATE(SUBSTR(ENDDATE,1,INSTR(ENDDATE,'|',1,1)-1),'dd/MM/yyyy')+1) + (SELECT COUNT(c.REFID) FROM CUSTOMERINFODETAILS c,DCRESPONSE d WHERE c.REFID=d.REFID AND d.INSCOMPCODE=ENTITYCODE AND TO_DATE(TO_CHAR(c.SUBTIME,'dd/MM/yyyy'),'dd/MM/yyyy') BETWEEN TO_DATE(SUBSTR(STARTDATE,1,INSTR(STARTDATE,'|',1,1)-1),'dd/MM/yyyy') AND TO_DATE(SUBSTR(ENDDATE,1,INSTR(ENDDATE,'|',1,1)-1),'dd/MM/yyyy')+1) WHEN PLATFORM='hComm' THEN 0 END USEDVOL FROM SERVICEMODEL WHERE PLAN='PRE')";

            OleDbDataAdapter oda = new OleDbDataAdapter(selectQuery, conn);
            DataTable dt = new DataTable();
            oda.Fill(dt);

            string cachekey = "HS_PREPAID";
            HttpRuntime.Cache.Insert(cachekey, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
        }
        catch
        {
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
    }

    public static ListItem[] GetPaymentMethod()
    {
        ListItem[] Payment = new ListItem[4];        
        Payment[0] = new ListItem("Cash");
        Payment[1] = new ListItem("Cheque");
        Payment[2] = new ListItem("Direct Debit");
        Payment[3] = new ListItem("EFT/RTGS");
  
        return Payment;
    }

    public static void CreatePayermemberCache()
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        try
        {
            string entitycode = Convert.ToString(HttpContext.Current.Session["entitycode"]);
            //        string sql = "SELECT a.MEMBERNAME,b.CORPORATE,a.AGE,a.GENDER,a.BRANCHZONE,a.MEMBERID,a.MEMB_MOB,b.POLICYTYPE,b.POLICYNO,a.ADDRESS,a.EMAIL,a.CITY,a.COUNTRY,a.PINCODE,c.HT,c.DIABETIC,c.HEART,c.COPD,c.STD,c.ASTHMA,c.OTHERDIS,c.ALCOHOLDRUG FROM PAYER_MEMBDEMOGRAPHIC a,PAYER_MEMBPOLICY b,PAYER_MEMBMEDICAL c WHERE a.MEMBERID= b.MEMBERID AND a.MEMBERID=c.MEMBERID AND a.ENTITYCODE=:vENTITYCODE";

            // string sql = " SELECT a.*,b.INSCOMPNAME CORPORATENAME FROM (SELECT a.MEMBERNAME,b.CORPORATE,a.AGE,a.GENDER,a.BRANCHZONE,a.MEMBERID,a.MEMB_MOB,b.POLICYTYPE,b.POLICYNO,a.ADDRESS,a.EMAIL,a.CITY,a.COUNTRY,a.PINCODE,c.HT,c.DIABETIC,c.HEART,c.COPD,c.STD,c.ASTHMA,c.OTHERDIS,c.ALCOHOLDRUG FROM PAYER_MEMBDEMOGRAPHIC a,PAYER_MEMBPOLICY b,PAYER_MEMBMEDICAL c WHERE a.MEMBERID= b.MEMBERID AND a.MEMBERID=c.MEMBERID AND a.ENTITYCODE=:vENTITYCODE) a LEFT OUTER JOIN MASTERINSURANCECOMPANY b ON a.CORPORATE=b.INSCOMPCODE ";

            string sql = "SELECT a.*,b.INSCOMPNAME CORPORATENAME FROM (SELECT a.MEMBERNAME,b.CORPORATE,a.AGE,a.GENDER,a.BRANCHZONE,a.MEMBERID,a.MEMB_MOB,e.POLICYNAME POLICYTYPE,b.POLICYNO,a.ADDRESS,a.EMAIL,a.CITY,a.COUNTRY,a.PINCODE,c.HT,c.DIABETIC,c.HEART,c.COPD,c.STD,c.ASTHMA,c.OTHERDIS,c.ALCOHOLDRUG,MEMB_VILLAGE,TO_CHAR(b.POLICY_CLOSEDATE,'dd/MM/yyyy') POLICY_CLOSEDATE,EMP_NO,FAMILYTYPE,CARDTYPE,INSURANCE FROM PAYER_MEMBDEMOGRAPHIC a,PAYER_MEMBMEDICAL c,PAYER_POLICY e, PAYER_MEMBPOLICY b LEFT OUTER JOIN PAYER_MEMEBRPOLICY_INFO d ON(b.POLICYNO=d.POLICYNO AND d.ENTITYCODE=? ) WHERE a.MEMBERID=b.MEMBERID AND a.MEMBERID=c.MEMBERID AND e.POLICYID=b.POLICYTYPE AND a.ENTITYCODE=?) a LEFT OUTER JOIN MASTERINSURANCECOMPANY b ON a.CORPORATE=b.INSCOMPCODE";

            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vENTITYCODE1", entitycode);
            cmd.Parameters.AddWithValue("@vENTITYCODE2", entitycode);
            adpt = new OleDbDataAdapter(cmd);
            DataTable MembDt = new DataTable();
            adpt.Fill(MembDt);
            string cachkey = entitycode + "_PayerAllMember";
            HttpRuntime.Cache.Insert(cachkey, MembDt, null, DateTime.MaxValue, TimeSpan.FromMinutes(30));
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
    }

    public static void CreateEntitySMSMessageCache(string entityCode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        try
        {
            string sql = "SELECT SMSFOOTER,EMAILFOOTER FROM ENTITYMSG_SMSEMAIL WHERE ENTITYCODE=?";

            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vENTITYCODE", entityCode);
            adpt = new OleDbDataAdapter(cmd);
            DataTable dt = new DataTable();
            adpt.Fill(dt);

            if (dt.Rows.Count < 1)
            {
                DataRow dr = dt.NewRow();
                dr["SMSFOOTER"] = "NA";
                dr["EMAILFOOTER"] = "NA";
                dt.Rows.Add(dr);
            }
            string cacheKey = "EntitySMSMsg_" + entityCode;
            HttpRuntime.Cache.Insert(cacheKey, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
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
    }
}
