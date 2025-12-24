using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.IO;

public partial class LabSync_AutoSentMisMail : System.Web.UI.Page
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
        try
        {
            //Call the web service

            if (!IsPostBack)
            {
                string StrNewFolder = ConfigurationManager.AppSettings["MisUploadFiles"] + "\\";
                string StrZipFiles = ConfigurationManager.AppSettings["MisZipFiles"] + "\\";

                string[] filePaths = Directory.GetFiles(StrNewFolder);
                if (filePaths.Length > 0)
                {
                    foreach (string filePath in filePaths)
                    {
                        File.Delete(filePath);

                    }
                }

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
                        string XlsFilename = EntityCode + "_" + DateTime.Now.AddDays(-1).ToString("dd-MMM-yyyy") + ".xls";//chnage 
                        string reportType = dr["REPORTTYPE"].ToString();
                        if (reportType.ToLower().Equals("notifiable disease"))
                        {
                            XlsFilename = reportType + "_" + XlsFilename;
                        }
                        StrZipFiles += XlsFilename;
                       
                        objMisEmailAuditTrailBO.PayerCode = EntityCode.Trim();
                        objAutoEmailMisAffBAL = new AutoEmailMisAffBAL();
                        objMisEmailAuditTrailBO.ShemeCode = dr["SHEMECODE"].ToString();
                        //objMisEmailAuditTrailBO.PayerName = Convert.ToString(objAutoEmailMisAffBAL.GetEntityName(EntityCode));
                        objMisEmailAuditTrailBO.StartTime = Convert.ToString(DateTime.Now);
                        objMisEmailAuditTrailBO.GovEmail = GovEmails.Trim();
                        objMisEmailAuditTrailBO.UiicEmail = SchemeAdminEmails.Trim();
                        objMisEmailAuditTrailBO.AttachFineName = XlsFilename.Trim();

                        Servername = HttpContext.Current.Request.ServerVariables["SERVER_NAME"].ToString();
                        if (reportType.ToLower().Equals("daily"))
                        {
                            ObjConsolidateMIS.GetNeedMoreInfo_Denided_cases(EntityCode, SchemeCode, StrNewFolder + XlsFilename, "");
                            ObjConsolidateMIS.GetMappedPackageMIS(EntityCode, SchemeCode, StrNewFolder + XlsFilename, "");
                            ObjConsolidateMIS.GetHospStatisticDetailsFillMIS(EntityCode, SchemeCode, StrNewFolder + XlsFilename, "");
                            ObjConsolidateMIS.GetZoneMIS(EntityCode, SchemeCode, StrNewFolder + XlsFilename, "");
                            ObjConsolidateMIS.GetPackageMIS(EntityCode, SchemeCode, StrNewFolder + XlsFilename, "");
                            ObjConsolidateMIS.GetConsolidatedMIS(EntityCode, SchemeCode, StrNewFolder + XlsFilename, "", "");
                            // ObjConsolidateMIS.StartZip(StrNewFolder, StrZipFiles);//zipping Files ...
                        }
                        else if (reportType.ToLower().Equals("notifiable disease"))
                        {
                            ObjConsolidateMIS.GetNotifiableDiseaseMIS(EntityCode, SchemeCode, StrNewFolder + XlsFilename, "Patient");
                            ObjConsolidateMIS.GetNotifiableDiseaseMIS(EntityCode, SchemeCode, StrNewFolder + XlsFilename, "Hospital");
                            ObjConsolidateMIS.GetNotifiableDiseaseMIS(EntityCode, SchemeCode, StrNewFolder + XlsFilename, "Disease");
                        }
                        
                       //commented by karthick on 15/10/2015
                        //SendAutoMisEmail(tomail, frommail, StrNewFolder + XlsFilename, Bcc, EntityCode);
                        //objMisEmailAuditTrailBO.AuditMessage = "Auto MIS Mails sent successfully...";
                        //objMisEmailAuditTrailBO.EndTime = Convert.ToString(DateTime.Now);
                        //objAutoEmailMisAffBAL = new AutoEmailMisAffBAL();
                        //objAutoEmailMisAffBAL.InsertAuditTrailInfo(objMisEmailAuditTrailBO);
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
                ObjHelperBAL.EmailGenerator("umakant.sahoo@remedinet.com", "", "Error In Auto Mis Email Sending In Server: " + Servername, ex.ToString());//need to change id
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

    //private void SendAutoMisEmail(string Tomail, string FromMail, string StrZipFiles, string Bcc, string entitycode)
    //{
    //    // ObjHelperBAL = new HelperBAL();
    //    objAutoEmailMisAffBAL = new AutoEmailMisAffBAL();
    //    string entityname = Convert.ToString(objAutoEmailMisAffBAL.GetEntityName(entitycode));
    //    // string entityname = Convert.ToString(Session["entityname"]);//need to discus 
    //    string cc = "";
    //    string sub = "";
    //    string msg = "";
    //    string lblemailmsg = "";
    //    try
    //    {
    //        sub = entityname + " MIS For " + DateTime.Now.AddDays(-1).ToString("dd-MMM-yyyy");
    //        msg = "<br/>Dear Sir/ Madam,<br/><br/> Please find attached MIS for your reference and perusal...<br/><br/><br/><b>Please note: This is a system-generated e-mail please do not reply.</b><br/><br/><br/>Sincerely,<br/>MIS Team<br/>" + entityname;
    //        lblemailmsg = "Auto Generated Mis Email sent to " + entityname;
    //        ObjConsolidateMIS.EmailAttachGenerator(Tomail, cc, Bcc, FromMail, sub, msg, StrZipFiles);
    //        Lblmsg.Text = lblemailmsg;
    //    }
    //    finally
    //    {

    //    }
    //}
    #endregion
}
