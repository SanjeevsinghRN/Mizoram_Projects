using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.IO;

using System.Text;
using ICSharpCode.SharpZipLib.Zip;
using System.Threading;
using System.Net.Mail;
using System.Net.Mime;
using System.Net;
using System.Drawing;

public partial class LabSync_AutoSendPmjayMisMail : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    AutoEmailMisAffBAL objAutoEmailMisAffBAL = null;
    HelperBAL ObjHelperBAL = null;
    Service ObjConsolidateMIS = new Service();
    MisEmailAuditTrailBO objMisEmailAuditTrailBO = null;
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        string GovEmails = "";
        String SchemeAdminEmails = "";
        string EntityCode = "";
        DataTable dt = new DataTable();
        string tomail = "";
         string frommail = "";
        string Bcc = "";
        objMisEmailAuditTrailBO = new MisEmailAuditTrailBO();
        objAutoEmailMisAffBAL = new AutoEmailMisAffBAL();
        ObjHelperBAL = new HelperBAL();
        string Servername = "";
        string SchemeCode = "";
        string reportType = "";
        try
        {
            //Call the web service

            if (!IsPostBack)
            {
                string StrNewFolder = ConfigurationManager.AppSettings["MisUploadFiles"] + "\\";
                string StrZipFiles = ConfigurationManager.AppSettings["MisZipFiles"] + "\\";

                dt = GetAffEntityEmail();
                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        GovEmails = dr["GOVEMAILS"].ToString();
                        SchemeAdminEmails = dr["UIICEMAILS"].ToString();
                        EntityCode = dr["payercode"].ToString();
                        SchemeCode = dr["SHEMECODE"].ToString();
                        tomail = dr["ToEmail"].ToString();
                        frommail = dr["FromEmail"].ToString();
                        Bcc = GovEmails + "," + SchemeAdminEmails;
                        reportType = dr["REPORTTYPE"].ToString();
                        string XlsFilename = "PmjayMIS_" + EntityCode + "_" + DateTime.Now.ToString("dd-MMM-yyyy") + ".xls";//chnage 
                        StrZipFiles += XlsFilename;
                        string[] filePaths = Directory.GetFiles(StrNewFolder);
                        if (filePaths.Length > 0)
                        {
                            foreach (string filePath in filePaths)
                            {
                                string filedel =  Path.GetFileName(filePath);
                                if (filedel.Substring(0, 8).Equals("PmjayMIS"))
                                {
                                    File.Delete(filePath);
                                }
                               
                            }
                        }
                        objMisEmailAuditTrailBO.PayerCode = EntityCode.Trim();
                        objAutoEmailMisAffBAL = new AutoEmailMisAffBAL();
                        objMisEmailAuditTrailBO.ShemeCode = dr["SHEMECODE"].ToString();
                        objMisEmailAuditTrailBO.StartTime = Convert.ToString(DateTime.Now);
                        objMisEmailAuditTrailBO.GovEmail = GovEmails.Trim();
                        objMisEmailAuditTrailBO.UiicEmail = SchemeAdminEmails.Trim();
                        objMisEmailAuditTrailBO.AttachFineName = XlsFilename.Trim();

                        Servername = HttpContext.Current.Request.ServerVariables["SERVER_NAME"].ToString();
                        if (reportType.ToLower().Equals("pmjay"))
                        {
                            DataSet ds=ObjConsolidateMIS.GetPmjayReponseMIS(EntityCode, SchemeCode, StrNewFolder + XlsFilename);

                            DataView dv = new DataView(ds.Tables[0]);
                            dv.RowFilter = " RESPONSE IS NULL";
                            StringBuilder sb = new StringBuilder();
                            if (dv.Count > 0)
                            {
                                DataTable dtResp = dv.ToTable();

                                sb.Append("<b>NULL Response count details:</b>");
                                sb.AppendFormat("<br/>PREAUTH : {0}", dtResp.Rows[0]["PREAUTH"].ToString());
                                sb.AppendFormat("<br/>CLAIMS : {0}", dtResp.Rows[0]["CLAIMS"].ToString());
                                sb.AppendFormat("<br/>EPAYMENT : {0}", dtResp.Rows[0]["EPAYMENT"].ToString());

                                SendAutoMisEmail(tomail, frommail, StrNewFolder + XlsFilename, Bcc, EntityCode, sb.ToString());
                                objMisEmailAuditTrailBO.AuditMessage = "Auto PMJAY MIS Mails sent successfully...";
                                objMisEmailAuditTrailBO.EndTime = Convert.ToString(DateTime.Now);
                                objAutoEmailMisAffBAL = new AutoEmailMisAffBAL();
                                objAutoEmailMisAffBAL.InsertAuditTrailInfo(objMisEmailAuditTrailBO);
                            }
                        }
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be network problem !!" + ex.ToString();
            objMisEmailAuditTrailBO.AuditMessage = "There seems to be network problem !!";
            if (ex.ToString().Length > 5)
            {
                objMisEmailAuditTrailBO.EndTime = Convert.ToString(DateTime.Now);
                objAutoEmailMisAffBAL = new AutoEmailMisAffBAL();
                objAutoEmailMisAffBAL.InsertAuditTrailInfo(objMisEmailAuditTrailBO);
            	//ObjHelperBAL.EmailGenerator("nithya.k@remedinet.com", "", "Error In Auto Mis Email Sending In Server: " + Servername, ex.ToString());//need to change id
	    }
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
            if (ex.ToString().Length > 1000)
            {
                objMisEmailAuditTrailBO.AuditMessage = Lblmsg.Text.Remove(1000);
            }
            else
            {
                objMisEmailAuditTrailBO.AuditMessage = Lblmsg.Text.Trim();
            }
            if (ex.ToString().Length > 5)
            {
                //ObjHelperBAL.EmailGenerator("nithya.k@remedinet.com", "", "Error In PMJAY Auto Mis Email Sending In Server: " + Servername, ex.ToString());//need to change id
                objMisEmailAuditTrailBO.EndTime = Convert.ToString(DateTime.Now);
                objAutoEmailMisAffBAL = new AutoEmailMisAffBAL();
                objAutoEmailMisAffBAL.InsertAuditTrailInfo(objMisEmailAuditTrailBO);
            }
        }
        finally
        {
            Response.Write("<script>window.open('','_self');window.close()</script>");
        }
    }
    #endregion

    #region PRIVATE METHODS

    private DataTable GetAffEntityEmail()
    {
        objAutoEmailMisAffBAL = new AutoEmailMisAffBAL();
        DataTable dt = new DataTable();
        try
        {
            dt = objAutoEmailMisAffBAL.GetAffEntityEmail();
        }
        finally
        {
            objAutoEmailMisAffBAL = null;
        }
        return dt;
    }

    private void SendAutoMisEmail(string Tomail, string FromMail, string StrZipFiles, string Bcc, string entitycode, string mailContent)
    {
        // ObjHelperBAL = new HelperBAL();
        objAutoEmailMisAffBAL = new AutoEmailMisAffBAL();
        string entityname = Convert.ToString(objAutoEmailMisAffBAL.GetEntityName(entitycode));
        // string entityname = Convert.ToString(Session["entityname"]);//need to discus 
        string cc = "";
        string sub = "";
        string msg = "";
        string lblemailmsg = "";
        try
        {
            sub = entityname + " PMJAY REPONSE AS ON " + DateTime.Now.ToString("dd-MMM-yyyy");
            msg = "<br/>Dear Sir/ Madam,<br/><br/> ";
            if (mailContent.Length > 0)
            {
                msg += mailContent;
            }
            msg+= "<br/><br/> Please find attached MIS for your reference and perusal...<br/><br/><br/><b>Please note: This is a system-generated e-mail please do not reply.</b><br/><br/><br/>Sincerely,<br/>MIS Team<br/>" + entityname;
            lblemailmsg = "Auto Generated Mis Email sent to " + entityname;
            EmailAttachGenerator(Tomail, cc, Bcc, FromMail, sub, msg, StrZipFiles);
            Lblmsg.Text = lblemailmsg;
        }
        finally
        {

        }
    }



    public void EmailAttachGenerator(string to, string cc, string BCC, string frm, string subject, string message, string attachfile)
    {
        string SMTPAdd = ConfigurationManager.AppSettings["mis_SMTP"];
        int SMTPPort = Convert.ToInt16(ConfigurationManager.AppSettings["mis_SMTPPort"]);
        string fromID = ConfigurationManager.AppSettings["mis_fromMailID"];
        string CredentialReq = ConfigurationManager.AppSettings["mis_Credential-req"];
        string loginID = ConfigurationManager.AppSettings["mis_Credential-ID"];
        string loginPwd = ConfigurationManager.AppSettings["mis_Credential-PWD"];
        string enableSSL = ConfigurationManager.AppSettings["mis_SSL"]; 

        MailMessage mail = new MailMessage();
        mail.From = new MailAddress(fromID);
        mail.To.Add(to);
        if (cc.Length > 3)
        {
            mail.CC.Add(cc);

        }
        if (BCC.Length > 3)
        {
            mail.Bcc.Add(BCC);
        }
        mail.IsBodyHtml = true;
        mail.Subject = subject;
        mail.Body = message;

        Attachment data = null;
        ContentDisposition disposition = null;

        data = new Attachment(attachfile, MediaTypeNames.Application.Octet);
        disposition = data.ContentDisposition;
        disposition.CreationDate = System.IO.File.GetCreationTime(attachfile);
        disposition.ModificationDate = System.IO.File.GetLastWriteTime(attachfile);
        disposition.ReadDate = System.IO.File.GetLastAccessTime(attachfile);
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
            throw ex;
        }
    }
    #endregion
}
