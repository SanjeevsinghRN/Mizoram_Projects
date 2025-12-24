using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Data.OleDb;
using System.Net;
using System.Net.Mail;
using System.Net.Mime;

public partial class hr_EmailConfig : System.Web.UI.Page
{
    #region EVENT FILEDS
    int CacheExp = 10;
    EmailSMSConfigBAL eBAL = new EmailSMSConfigBAL();
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["userid"] == null || Session["AuthToken"] == null || Request.Cookies["AuthToken"] == null)
            {
                Response.Redirect(logoutUrlSession);
            }
            else if (Session["AuthToken"] != null && Request.Cookies["AuthToken"] != null && !Session["AuthToken"].ToString().Equals(Request.Cookies["AuthToken"].Value))
            {
                Response.Redirect(logoutUrlSession);
            }
            else if (!objUserBAL.isPageExits(Session["entitytype"].ToString(), Session["userrole"].ToString(), System.IO.Path.GetFileName(Request.Path)))
            {
                Response.Redirect(logoutUrl);
            }
            else
            {
                ObjectDataSource1.TypeName = "EmailSMSConfig";
                ObjectDataSource1.SelectMethod = "Select";
                GVHealthScheme.DataSourceID = "ObjectDataSource1";
                TxtPort.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                Txtsmsport.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                txtsmstestmobile.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                TxtMailAs.Attributes.Add("OnChange", "javascript:return ValidateEmail(TxtMailAs);");
                TxtSMTPUser.Attributes.Add("OnChange", "javascript:return ValidateEmail(TxtSMTPUser);");
                TxtTestmail.Attributes.Add("OnChange", "javascript:return ValidateEmail(TxtTestmail);");

                if (!IsPostBack)
                {
                    DdlDocCat.Items.AddRange(OfflinePreAuth.PlatformCode());
                    string entitycode = Convert.ToString(Session["entitycode"]);
                    FillGrid();
                }

            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be network problem.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be exception.";
        }
    }

    protected void BtnSave_Click(object sender, EventArgs e)
    {
        bool emailsend = false;
        string sentas = TxtMailAs.Text.Trim();
        string smtphost = TxtSMTPhost.Text.Trim();
        int smtpport = Convert.ToInt32(TxtPort.Text.Trim());
        string smtpuser = TxtSMTPUser.Text.Trim();
        string smtppass = TxtPasswd.Text.Trim();
        string testmail = TxtTestmail.Text.Trim();
        string itemail = TxtIT.Text.Trim();
        string smsid = TxtSMSId.Text.Trim();
        string smshost = Txtsmshost.Text.Trim();
        int smsport = Convert.ToInt32(Txtsmsport.Text.Trim());
        string smsademail = Txtsmsademail.Text.Trim();
        string smsuserid = txtsmsuserid.Text.Trim();
        string smspass = txtsmspassword.Text.Trim();
        long smsmobile = Convert.ToInt64(txtsmstestmobile.Text.Trim());
        string entitycode = Convert.ToString(Session["entitycode"]);
        string platform = DdlDocCat.SelectedValue.Trim();
        string smsmobile1 = smsmobile.ToString();
        

        if (Finalvalidation())
        {
            ENTITY_EMAILSMSCONFIG entity = new ENTITY_EMAILSMSCONFIG();
            entity.Sentas = sentas;
            entity.SMTPHost = smtphost;
            entity.SMTPPort = smtpport;
            entity.SMTPUser = smtpuser;
            entity.SMTPPass = smtppass;
            entity.TestMail = testmail;
            entity.ITEmail = itemail;
            entity.SMSID = smsid;
            entity.SMSHost = smshost;
            entity.SMSPort = smsport;
            entity.SMSAdEmail = smsademail;
            entity.SMSUserid = smsuserid;
            entity.SMSPass = smspass;
            entity.SMSMobile = smsmobile;
            entity.UpdatedBy = Session["USERID"].ToString();
            entity.EntityCode = entitycode;
            entity.Platform = platform;
            entity.BtnType = BtnSave.Text;

            try
            {
                if (BtnSave.Text == "Save")
                {
                    if (PlatformValid())
                    {
                        eBAL.Save(entity);
                    }
                }
                else
                {
                    eBAL.Save(entity);
                }
                emailsend = true;
                Lblmsg.Text = "Email and SMS Configuration is done.";
                ResetFields();
                FillGrid();
            }
            catch (HttpException ex)
            {
                Lblmsg.Text = "There seems to be network problem.";
            }
            catch (Exception ex)
            {
                Lblmsg.Text = ex.ToString() + "There seems to be exception.";
            }
            finally
            {
                if (emailsend)
                {
                    try
                    {
                        string subj = "Email Configuration";
                        string msg = "Your Email Configuration is Completed successfully...";
                        string subj1 = "Your SMS Configuration is Completed Successfully...";
                        string cc_email = "";
                        OfflinePreAuth.EmailGenerator1(sentas, smtphost, smtpport, smtpuser, smtppass, testmail, cc_email, subj, msg);
                        OfflinePreAuth.SMSGenerator(smsid, smshost, smsport, smsuserid, smspass, smsmobile1, subj1);
                    }
                    catch (System.Net.Mail.SmtpException ex)
                    {
                        if (ex.Message.Contains("Failure sending mail"))
                        {
                            Lblmsg.Text = "Invalid SMTP Host or Port No.";
                        }
                        else
                        {
                            Lblmsg.Text = "Invalid SMTP User or Password.";
                        }
                    }
                }
            }
        }
    }

    protected void BtnSaveEmail_Click(object sender, EventArgs e)
    {
        bool emailsend = false;
        string platform = DdlDocCat.SelectedValue.Trim();
        string entitycode = Convert.ToString(Session["entitycode"]);
        string sentas = TxtMailAs.Text.Trim();
        string smtphost = TxtSMTPhost.Text.Trim();
        int smtpport = Convert.ToInt32(TxtPort.Text.Trim());
        string smtpuser = TxtSMTPUser.Text.Trim();
        string smtppass = TxtPasswd.Text.Trim();
        string testmail = TxtTestmail.Text.Trim();
        string itemail = TxtIT.Text.Trim();

        if (Finalvalidation())
        {
            ENTITY_EMAILSMSCONFIG entity = new ENTITY_EMAILSMSCONFIG();
            entity.Sentas = sentas;
            entity.SMTPHost = smtphost;
            entity.SMTPPort = smtpport;
            entity.SMTPUser = smtpuser;
            entity.SMTPPass = smtppass;
            entity.TestMail = testmail;
            entity.ITEmail = itemail;
            entity.UpdatedBy = Session["USERID"].ToString();
            entity.EntityCode = entitycode;
            entity.Platform = platform;
            entity.BtnType = BtnSaveEmail.Text;
            try
            {
                eBAL.SaveEmail(entity);
                emailsend = true;
                FillGrid();
                ResetFields();
            }
            catch (HttpException ex)
            {
                Lblmsg.Text = "There seems to be network problem.";
            }
            catch (Exception ex)
            {
                Lblmsg.Text = ex.ToString() + "There seems to be exception.";
            }
            finally
            {
                if (emailsend)
                {
                    try
                    {
                        string subj = "Email Configuration";
                        string msg = "Your Email Configuration is Completed successfully...";
                        string cc_email = "";
                        OfflinePreAuth.EmailGenerator1(sentas, smtphost, smtpport, smtpuser, smtppass, testmail, cc_email, subj, msg);
                        Lblmsg.Text = "Email Configuration is Updated.";
                    }
                    catch (System.Net.Mail.SmtpException ex)
                    {
                        if (ex.Message.Contains("Failure sending mail"))
                        {
                            Lblmsg.Text = "Invalid SMTP Host or Port No.";
                        }
                        else
                        {
                            Lblmsg.Text = "Invalid SMTP User or Password.";
                        }
                    }
                }
            }
        }
    }

    protected void BtnSaveSMS_Click(object sender, EventArgs e)
    {
        bool emailsend = false;
        string platform = DdlDocCat.SelectedValue.Trim();
        string smsid = TxtSMSId.Text.Trim();
        string smshost = Txtsmshost.Text.Trim();
        int smsport = Convert.ToInt32(Txtsmsport.Text.Trim());
        string smsademail = Txtsmsademail.Text.Trim();
        string smsuserid = txtsmsuserid.Text.Trim();
        string smspass = txtsmspassword.Text.Trim();
        long smsmobile = Convert.ToInt64(txtsmstestmobile.Text.Trim());
        string entitycode = Convert.ToString(Session["entitycode"]);

        if (Finalvalidation())
        {
            ENTITY_EMAILSMSCONFIG entity = new ENTITY_EMAILSMSCONFIG();
            entity.SMSID = smsid;
            entity.SMSHost = smshost;
            entity.SMSPort = smsport;
            entity.SMSAdEmail = smsademail;
            entity.SMSUserid = smsuserid;
            entity.SMSPass = smspass;
            entity.SMSMobile = smsmobile;
            entity.UpdatedBy = Session["USERID"].ToString();
            entity.EntityCode = entitycode;
            entity.Platform = platform;
            entity.BtnType = BtnSaveSMS.Text;
            try
            {
                
                eBAL.SaveSMS(entity);
                emailsend = true;
                FillGrid();
                ResetFields();
            }
            catch (HttpException ex)
            {
                Lblmsg.Text = "There seems to be network problem.";
            }
            catch (Exception ex)
            {
                Lblmsg.Text = ex.ToString() + "There seems to be exception.";
            }
            finally
            {
                if (emailsend == true)
                {
                    string smsmobile1 = smsmobile.ToString();
                    string subj1 = "Your SMS Configuration is Completed Successfully...";
                    OfflinePreAuth.SMSGenerator(smsid, smshost, smsport, smsuserid, smspass, smsmobile1, subj1);
                    Lblmsg.Text = "SMS Configuration is Updated.";
                }
            }
        }
    }

    protected void GVHealthScheme_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            BtnSave.Text = "Update";
            BtnSaveEmail.Visible = true;
            BtnSaveSMS.Visible = true;
            
            if (DdlDocCat.Items.FindByValue(GVHealthScheme.SelectedRow.Cells[1].Text.Trim()) != null)
            {
                DdlDocCat.SelectedValue = GVHealthScheme.SelectedRow.Cells[1].Text.Trim();
            }
            DdlDocCat.Enabled = false;
            TxtMailAs.Text = GVHealthScheme.SelectedRow.Cells[2].Text.Trim();
            TxtSMTPhost.Text = GVHealthScheme.SelectedRow.Cells[3].Text.Trim();
            TxtPort.Text = GVHealthScheme.SelectedRow.Cells[4].Text.Trim();
            TxtSMTPUser.Text = GVHealthScheme.SelectedRow.Cells[5].Text.Trim();
            TxtPasswd.Attributes.Add("value", GVHealthScheme.SelectedDataKey["SMTPPASS"].ToString());
            TxtTestmail.Text = GVHealthScheme.SelectedDataKey["TESTMAIL"].ToString(); ;
            TxtIT.Text = GVHealthScheme.SelectedDataKey["ITEMAIL"].ToString();
            TxtSMSId.Text = GVHealthScheme.SelectedRow.Cells[6].Text.Trim();
            Txtsmshost.Text = GVHealthScheme.SelectedRow.Cells[7].Text.Trim();
            Txtsmsport.Text = GVHealthScheme.SelectedRow.Cells[8].Text.Trim();
            Txtsmsademail.Text = GVHealthScheme.SelectedDataKey["SMSADMINEMAIL"].ToString();
            txtsmsuserid.Text = GVHealthScheme.SelectedRow.Cells[9].Text.Trim();
            txtsmspassword.Attributes.Add("value", GVHealthScheme.SelectedDataKey["SMSPASS"].ToString());
            txtsmstestmobile.Text = GVHealthScheme.SelectedDataKey["TESTMOBILE"].ToString();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be network problem.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be exception.";
        }
    }
    #endregion

    #region PRIVATE METHODS
    private bool Finalvalidation()
    {
        string specialCharError = "";
        HelperBAL objHelperBAL = new HelperBAL();
        specialCharError = objHelperBAL.SpecialCharacterErrorMsg();
        
        double result = 0;
        if (TxtMailAs.Text.Trim().Length < 3)
        {
            Lblmsg.Text = "Please Enter Mail Sent As";
            return false;
        }
        else if (TxtMailAs.Text.Trim().Length > 0 && !objHelperBAL.IsEmail(TxtMailAs.Text.Trim()))
        {
            Lblmsg.Text = "Please Enter Valid Email id.";
            return false;
        }
        else if (TxtSMTPhost.Text.Trim().Length < 3)
        {
            Lblmsg.Text = "Please Enter SMTP Host";
            return false;
        }
        else if (TxtSMTPhost.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TxtSMTPhost.Text.Trim()))
        {
            Lblmsg.Text = specialCharError + " in SMTP Host.";
            return false;
        }
        else if (TxtPort.Text.Trim().Length < 1)
        {
            Lblmsg.Text = "Please Enter SMTP Port.";
            return false;
        }
        else if (TxtPort.Text.Trim().Length > 0 && (!Double.TryParse(TxtPort.Text.Trim(), out result)))
        {
            Lblmsg.Text = "Enter SMTP Port In Numbers.";
            return false;
        }
        else if (TxtSMTPUser.Text.Trim().Length < 3)
        {
            Lblmsg.Text = "Please Enter SMTP User.";
            return false;
        }
        else if (TxtSMTPUser.Text.Trim().Length > 0 && !objHelperBAL.IsEmail(TxtSMTPUser.Text.Trim()))
        {
            Lblmsg.Text = "Please Enter Valid SMTP User Email id.";
            return false;
        }
        else if (TxtPasswd.Text.Trim().Length < 3)
        {
            Lblmsg.Text = "Please Enter SMTP Password.";
            return false;
        }
        else if (TxtTestmail.Text.Trim().Length < 3)
        {
            Lblmsg.Text = "Please Enter Test Email Address.";
            return false;
        }
        else if (TxtTestmail.Text.Trim().Length > 0 && !objHelperBAL.IsEmail(TxtTestmail.Text.Trim()))
        {
            Lblmsg.Text = "Please Enter Valid Test Email Address.";
            return false;
        }
        else if (TxtIT.Text.Trim().Length < 3)
        {
            Lblmsg.Text = "Please Enter IT Admin Email.";
            return false;
        }
        else if (TxtIT.Text.Trim().Length > 0 && !objHelperBAL.IsEmail(TxtIT.Text.Trim()))
        {
            Lblmsg.Text = "Please Enter Valid IT Admin Email.";
            return false;
        }
        else if (TxtSMSId.Text.Trim().Length < 3)
        {
            Lblmsg.Text = "Please Enter SMS Sender Id.";
            return false;
        }
        else if (TxtSMSId.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TxtSMSId.Text.Trim()))
        {
            Lblmsg.Text = specialCharError + " in SMS Sender Id.";
            return false;
        } 
        else if (Txtsmshost.Text.Trim().Length < 3)
        {
            Lblmsg.Text = "Please Enter SMS Host.";
            return false;
        }
        else if (Txtsmshost.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(Txtsmshost.Text.Trim()))
        {
            Lblmsg.Text = specialCharError + " in SMS Host.";
            return false;
        }
        else if (Txtsmsport.Text.Trim().Length < 1)
        {
            Lblmsg.Text = "Please Enter SMS Port";
            return false;
        }
        else if (Txtsmsport.Text.Trim().Length > 0 && (!Double.TryParse(Txtsmsport.Text.Trim(), out result)))
        {
            Lblmsg.Text = "Enter SMS Port In Numbers.";
            return false;
        }
        else if (Txtsmsademail.Text.Trim().Length < 3)
        {
            Lblmsg.Text = "Please Enter SMS Admin Email Id.";
            return false;
        }
        else if (Txtsmsademail.Text.Trim().Length > 0 && !objHelperBAL.IsEmail(Txtsmsademail.Text.Trim()))
        {
            Lblmsg.Text = "Please Enter Valid SMS Admin Email Id.";
            return false;
        }
        else if (txtsmsuserid.Text.Trim().Length < 3)
        {
            Lblmsg.Text = "Please Enter SMS User";
            return false;
        }
        else if (txtsmsuserid.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtsmsuserid.Text.Trim()))
        {
            Lblmsg.Text = specialCharError + " in SMS User.";
            return false;
        }
        else if (txtsmspassword.Text.Trim().Length < 3)
        {
            Lblmsg.Text = "Please Enter SMS Password";
            return false;
        }
        else if (txtsmstestmobile.Text.Trim().Length != 10)
        {
            Lblmsg.Text = "Please Enter Valid Mobile No.";
            return false;
        }
        else if (txtsmstestmobile.Text.Trim().Length > 0 && (!Double.TryParse(txtsmstestmobile.Text.Trim(), out result)))
        {
            Lblmsg.Text = "Enter SMS mobile In Numbers.";
            return false;
        }
        if (txtsmstestmobile.Text.Trim().Length == 10 && !objHelperBAL.checkNumeric(txtsmstestmobile.Text.Trim()))
        {
            Lblmsg.Text = "Please Enter Valid Member Mobile No [ in Numbers ].";
            return false;
        }
        //else if (PlatformValid())
        //{
        //    return false;
        //}
        else
        {
            return true;
        }
    }

    private void FillGrid()
    {
        DataTable dt = new DataTable();
        try
        {
            eBAL.FillGrid();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be network problem.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be exception.";
        }
    }

    private void ResetFields()
    {
        TxtMailAs.Text = "";
        TxtSMTPhost.Text = "";
        TxtPort.Text = "";
        TxtSMTPUser.Text = "";
        TxtPasswd.Attributes.Add("value", "");
        TxtTestmail.Text = "";
        TxtIT.Text = "";
        TxtSMSId.Text = "";
        Txtsmshost.Text = "";
        Txtsmsport.Text = "";
        Txtsmsademail.Text = "";
        txtsmsuserid.Text = "";
        txtsmspassword.Attributes.Add("value", "");
        txtsmstestmobile.Text = "";
        DdlDocCat.SelectedIndex = 0;
        DdlDocCat.Enabled = true;
        BtnSave.Text = "Save";
        BtnSaveEmail.Visible = false;
        BtnSaveSMS.Visible = false;
    }

    private bool PlatformValid()
    {
        bool valid = true;
        string platform = DdlDocCat.SelectedItem.Text.ToString();
        for (int i = 0; i < GVHealthScheme.Rows.Count; i++)
        {
            if ((platform == GVHealthScheme.Rows[i].Cells[1].Text) )
            {
                Lblmsg.Text = "Platform Already Exists.";
                valid = false;
                break;
            }

        }
        return valid;
    }
    #endregion
}
