using System;
using System.Data;
using System.Web;
using System.Collections;
using Encrypt;
using System.Net.Mime;
using System.Net;
using System.Net.Mail;
using System.Web.Services;
using System.Web.UI.WebControls;
using System.Configuration;
/// <summary>
/// Summary description for PowerUserBAL
/// </summary>
public class PowerUserBAL
{
    #region PRIVATE FIELDS
    PowerUserDAL objPowerUserDAL = null;
    #endregion

    #region CONSTRUCTORS
    public PowerUserBAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS
    public void GetALLLabsyncLabs()
    {
        DataTable dt = null;
        string entitycode = Convert.ToString(HttpContext.Current.Session["entitycode"]);
        try
        {
            objPowerUserDAL = new PowerUserDAL();
            dt = new DataTable();
            dt = objPowerUserDAL.GetALLLabsyncLabs(entitycode);
            string cachekey = "LabsyncAllLabs" + entitycode;
            if (dt.Rows.Count > 0)
            {
                HttpRuntime.Cache.Insert(cachekey, dt, null, DateTime.Now.AddMinutes(30), TimeSpan.Zero);
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (dt != null) { dt.Dispose(); }
            if (objPowerUserDAL != null) { objPowerUserDAL = null; }
        }        
    }

    public void GetALLLabsyncVendor()
    {
        DataTable dt = null;
        string entitycode = Convert.ToString(HttpContext.Current.Session["entitycode"]);
        try
        {
            objPowerUserDAL = new PowerUserDAL();
            dt = new DataTable();
            dt = objPowerUserDAL.GetALLLabsyncVendor(entitycode);
            string cachekey = "LabsyncAllVendor" + entitycode;
            if (dt.Rows.Count > 0)
            {
                HttpRuntime.Cache.Insert(cachekey, dt, null, DateTime.Now.AddMinutes(30), TimeSpan.Zero);
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (dt != null) { dt.Dispose(); }
            if (objPowerUserDAL != null) { objPowerUserDAL = null; }
        }        
    }

    public void isvroleEnable_Entity(string entitycode)
    {
        try
        {
            objPowerUserDAL = new PowerUserDAL();
            objPowerUserDAL.isvroleEnable_Entity(entitycode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objPowerUserDAL != null) { objPowerUserDAL = null; }
        }  
    }

    public void isPayerPlatformEnable(string entitycode)
    {
        try
        {
            objPowerUserDAL = new PowerUserDAL();
            objPowerUserDAL.isPayerPlatformEnable(entitycode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objPowerUserDAL != null) { objPowerUserDAL = null; }
        }  
    }

    public void ishCommPlatformEnable(string entitycode)
    {
        try
        {
            objPowerUserDAL = new PowerUserDAL();
            objPowerUserDAL.ishCommPlatformEnable(entitycode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objPowerUserDAL != null) { objPowerUserDAL = null; }
        }  
    }

    public void GetHealthschemeSumAssured(string entitycode)
    {
        try
        {
            objPowerUserDAL = new PowerUserDAL();
            objPowerUserDAL.GetHealthschemeSumAssured(entitycode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objPowerUserDAL != null) { objPowerUserDAL = null; }
        }  
    }

    public void GetEntityDistrict(string entitycode)
    {
        try
        {
            objPowerUserDAL = new PowerUserDAL();
            objPowerUserDAL.GetEntityDistrict(entitycode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objPowerUserDAL != null) { objPowerUserDAL = null; }
        }  
    }

    public void GetPayerWelfareBoard(string entitycode)
    {
        try
        {
            objPowerUserDAL = new PowerUserDAL();
            objPowerUserDAL.GetPayerWelfareBoard(entitycode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objPowerUserDAL != null) { objPowerUserDAL = null; }
        }  
    }

    public void ClaimsValidationEngineEnable_Entity(string entitycode)
    {
        try
        {
            objPowerUserDAL = new PowerUserDAL();
            objPowerUserDAL.ClaimsValidationEngineEnable_Entity(entitycode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objPowerUserDAL != null) { objPowerUserDAL = null; }
        }  
    }

    public void GetCPTorPackagecode(string payercode)
    {
        try
        {
            objPowerUserDAL = new PowerUserDAL();
            objPowerUserDAL.GetCPTorPackagecode(payercode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objPowerUserDAL != null) { objPowerUserDAL = null; }
        }  
    }

    public void GetPayerPolicySection(string payercode)
    {
        try
        {
            objPowerUserDAL = new PowerUserDAL();
            objPowerUserDAL.GetPayerPolicySection(payercode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objPowerUserDAL != null) { objPowerUserDAL = null; }
        }  
    }

    public void GetPayerValidationRules()
    {
        try
        {
            objPowerUserDAL = new PowerUserDAL();
            objPowerUserDAL.GetPayerValidationRules();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objPowerUserDAL != null) { objPowerUserDAL = null; }
        }  
    }

    public void GetPayerAffRuleSection(string payercode)
    {
        try
        {
            objPowerUserDAL = new PowerUserDAL();
            objPowerUserDAL.GetPayerAffRuleSection(payercode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objPowerUserDAL != null) { objPowerUserDAL = null; }
        }  
    }

    public void ClaimsheadroleEnable_Entity(string entitycode)
    {
        try
        {
            objPowerUserDAL = new PowerUserDAL();
            objPowerUserDAL.ClaimsheadroleEnable_Entity(entitycode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objPowerUserDAL != null) { objPowerUserDAL = null; }
        }  
    }

    public void GetPayerSpecialClaimType(string entitycode)
    {
        try
        {
            objPowerUserDAL = new PowerUserDAL();
            objPowerUserDAL.GetPayerSpecialClaimType(entitycode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objPowerUserDAL != null) { objPowerUserDAL = null; }
        }  
    }

    public void GetPEDMASTER()
    {
        try
        {
            objPowerUserDAL = new PowerUserDAL();
            objPowerUserDAL.GetPEDMASTER();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objPowerUserDAL != null) { objPowerUserDAL = null; }
        }  
    }

    public void GetTaxRates(string entitycode)
    {
        try
        {
            objPowerUserDAL = new PowerUserDAL();
            objPowerUserDAL.GetTaxRates(entitycode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objPowerUserDAL != null) { objPowerUserDAL = null; }
        }  
    }

    public  ListItem[] LabEntitySubType()
    {
        ListItem[] Type = new ListItem[3];
        Type[0] = new ListItem("Select Type", "0");
        Type[1] = new ListItem("Lab", "L");
        Type[2] = new ListItem("Vendor", "V");
        return Type;
    }

    public  string EncryptPassword(string password)
    {
        FE_Symmetric encryptedPasswordObject = new FE_Symmetric();
        string key = password;
        string inputPassword = password;
        string encryptedPassword = encryptedPasswordObject.EncryptData(key, inputPassword);
        return encryptedPassword;
    }

    public  ListItem[] PlatformPayer()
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

    public  ListItem[] PlatformLabSync()
    {
        ListItem[] Type = new ListItem[2];
        Type[0] = new ListItem("Select Platform", "0");
        Type[1] = new ListItem("MainSync", "8");
        return Type;
    }

    public  ListItem[] GetBusinessModel()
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

    public  void EmailAttachGenerator(string to, string cc, string subject, string message, string file)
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

    public  void EmailAttachFilesGenerator(string to, string cc, string subject, string message, string file)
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

    public  ListItem[] GetTaxType()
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

    public  ListItem[] GetTDSType()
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

    public  ListItem[] GetTypeofAnesthesia()
    {
        ListItem[] Anesthesia = new ListItem[4];
        Anesthesia[0] = new ListItem("GA", "0");
        Anesthesia[1] = new ListItem("LA", "1");
        Anesthesia[2] = new ListItem("SA", "2");
        Anesthesia[3] = new ListItem("EA", "3");
        return Anesthesia;
    }

    public  ListItem[] GetPresentIllnessCause()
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

    public  ListItem[] GetCategory()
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
    #endregion
}
