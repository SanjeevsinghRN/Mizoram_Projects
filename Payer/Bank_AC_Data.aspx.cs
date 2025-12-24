using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Threading;
using System.Net.Mail;
using System.Net;

public partial class Payer_Bank_AC_Data : System.Web.UI.Page
{
    #region PRIVATE FIELD
    BanksBAL ObjBankBAL = new BanksBAL();
    HelperBAL ObjHealperBAL = new HelperBAL();
    ProviderBankBO ObjProBankBO = new ProviderBankBO();
    PayerBankAccountEPaymentBAL ObjBankACBAL = new PayerBankAccountEPaymentBAL();
    //Added by Karthick Hiding error log from user on 16/03/2016
    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    MasterTypeBAL objMasterTypeBAL = null;
    SMSEmailFooterMsgBAL objSMSEmailFooterMsgBAL = null;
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
                Lblmsg.Text = "";
                if (!IsPostBack)
                {
                    string userrole = Convert.ToString(Session["userrole"]);
                    if (userrole.Contains("Claims"))
                    {
                        GridProviderAcc.Columns[8].Visible = false;
                    }
                   // TxtAccNo.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    //TxtIFSC1.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    //TxtIFSC1.Attributes.Add("onpaste", "JavaScript:return false;");
                   // TxtAccNo.Attributes.Add("onpaste", "JavaScript:return false;");
                    Getbankname();
                    DdlAccType1.Items.AddRange(ObjHealperBAL.GetAccType());
                    FillProviderBankAcc();
                    if (userrole.Equals("Viewer"))
                    {
                        GridProviderAcc.Columns[6].Visible = false;
                        GridProviderAcc.Columns[7].Visible = false;
                        GridProviderAcc.Columns[8].Visible = false;
                    }

                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void Btnsearch_Click(object sender, EventArgs e)    {

        string specialCharError = ObjHealperBAL.SpecialCharacterErrorMsg();
        Lblmsg.Text = "";
        try
        {
            TabProviderAcc.Visible = false;
            ClearFields();
            if (txtSearch.Text.Length < 3)
            {
                Lblmsg.Text = "Please enter search input with minimum 3 characters .";
            }
            else if (txtSearch.Text.Trim().Length > 0 && !ObjHealperBAL.checkSpecialChar(txtSearch.Text.Trim()))
            {
                Lblmsg.Text = specialCharError + " in Search Text.";
            }
            else
            {
                FillProviderBankAcc();
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("Btnsearch_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("Btnsearch_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void GridProviderAcc_SelectedIndexChanged(object sender, EventArgs e)
    {
        string[] StrArray = new string[6];
        string entitycode = Session["entitycode"].ToString();
        try
        {
            ClearFields();
            TabProviderAcc.Visible = true;
            string Cachekey = "ProviderBanAccIbx_" + Session.SessionID;
            if (Cache[Cachekey] == null)
            {
                FillProviderBankAcc();
            }
            LblHospital.Text = GridProviderAcc.SelectedRow.Cells[0].Text;

            ViewState["providerid"] = GridProviderAcc.SelectedDataKey.Values[0].ToString().Trim();
            ViewState["bankid"] = GridProviderAcc.SelectedRow.Cells[1].Text.Replace("&nbsp", "");
            if (ViewState["bankid"].ToString().Length > 3)
            {
                ViewState["insert_update"] = "update";
            }
            else
            {
                ViewState["insert_update"] = "insert";
            }
            string provider = ViewState["providerid"].ToString();
            StrArray = ObjBankACBAL.FillBankDetail(entitycode, provider);
            if (StrArray[0].Equals("Exist"))
            {

                string bankcode = StrArray[1].ToString();
               // Getbankname();
                if (DdlBank1.Items.FindByValue(bankcode) != null)
                {
                    DdlBank1.ClearSelection();
                    DdlBank1.Items.FindByValue(bankcode).Selected = true;
                }
                TxtAccNo.Text = StrArray[2].ToString();
                TxtBeneHospital.Text = StrArray[3].ToString();
                TxtIFSC1.Text = StrArray[4].ToString();

                hidAccNo.Value = StrArray[2].ToString();
                hidBeneficiary.Value = StrArray[3].ToString();
                hidIfscCode.Value = StrArray[4].ToString();

                string acctype = StrArray[5].ToString();
                if (DdlAccType1.Items.FindByValue(acctype) != null)
                {
                    DdlAccType1.ClearSelection();
                    DdlAccType1.Items.FindByValue(acctype).Selected = true;
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("GridProviderAcc_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("GridProviderAcc_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void GridPageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        DataTable dt = null;
        try
        {
            string Cachekey = "ProviderBanAccIbx_" + Session.SessionID;
            if (Cache[Cachekey] == null)
            {
                FillProviderBankAcc();
            }
            dt = (DataTable)Cache[Cachekey];
            GridProviderAcc.PageIndex = e.NewPageIndex;
            GridProviderAcc.DataSource = dt;
            GridProviderAcc.DataBind();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("GridPageIndexChanging ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("GridPageIndexChanging ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
        }
    }

    protected void BtnUpdate_Click(object sender, EventArgs e)
    {
        string entitycode = Session["entitycode"].ToString();
		string userid = Convert.ToString(Session["userid"]);
        string provider = ViewState["providerid"].ToString();
        string newAccNo = TxtAccNo.Text.Trim();
        string newIfscCode = TxtIFSC1.Text.Trim();
        string newBeneficiary = TxtBeneHospital.Text.Trim();

        string hospname = LblHospital.Text.Trim();
        string updatedOn = DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss");
        string oldAccNo = hidAccNo.Value.Trim();
        string oldIfscCode = hidIfscCode.Value.Trim();
        string oldBeneficiary = hidBeneficiary.Value.Trim();

        try
        {
            if (FinalValidation())
            {
                string insert_update = Convert.ToString(ViewState["insert_update"]);                

                ObjProBankBO.BankCode = DdlBank1.SelectedValue.Trim();
                ObjProBankBO.AccoNo = newAccNo;
                ObjProBankBO.IfscCode = newIfscCode;
                ObjProBankBO.Beneficiary = newBeneficiary;
                ObjProBankBO.AccType = DdlAccType1.SelectedItem.Text.Trim();
                ObjProBankBO.AccTypeId = DdlAccType1.SelectedValue.Trim();
                ObjProBankBO.PayerCode = entitycode;
                ObjProBankBO.ProviderCode = provider;
                ObjProBankBO.PrimaryBank = "";
                ObjProBankBO.PlatForm = "";
                ObjProBankBO.UpdatedBy = userid;

                ObjBankACBAL.SaveUpdateBankDetail(ObjProBankBO, insert_update);

                //Added by Nithya on 23/09/2019
                try
                {

                    
                    SendMail(entitycode, userid, hospname, provider, updatedOn, oldAccNo, oldIfscCode, oldBeneficiary, newAccNo, newIfscCode, newBeneficiary);
                }
                catch (ThreadAbortException ex)
                {
                }
                catch (HttpException ex)
                {
                    Lblmsg.Text = Err_Text;
                    appErr.Err_Log_Write("BtnUpdate_Click - MAIL ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
                }
                catch (Exception ex)
                {
                    Lblmsg.Text = Err_Text;
                    appErr.Err_Log_Write("BtnUpdate_Click - MAIL ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
                }

                Lblmsg.Text = "Provider Bank Account Details has been " + ViewState["insert_update"] + "d.";
                ViewState["insert_update"] = "update";
                ClearFields();
                FillProviderBankAcc();
                TabProviderAcc.Visible = false;
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnUpdate_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnUpdate_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    private void SendMail(string entitycode, string userid, string hospname, string hospcode, string updatedOn, string oldAccNo, string oldIfscCode, string oldBeneficiary, string newAccNo, string newIfscCode, string newBeneficiary)
    {
        try
        {
            objMasterTypeBAL = new MasterTypeBAL();
            string tpacode = objMasterTypeBAL.GetMasterTypeDataSet("MAILE", "HSPRINT");
            string enableStatus = Convert.ToString(tpacode).Equals(entitycode) ? "Y" : "N";
            if (enableStatus.Equals("Y"))
            {
                string mailContent = "Dear Sir/Madam,\n\n";
                mailContent += "Account details has been updated for the <HOSPNAME> - <HOSPCODE> on <UPDATEDDATE> \n\n";
                mailContent += "Old Account No: <OLD_ACCNO>, Old IFSC Code: <OLD_IFSCCODE> , Old Beneficiary Name: <OLD_BENEFICIARY> \n\n";
                mailContent += "New Account No : <NEW_ACCNO>, New IFSC Code: <NEW_IFSCCODE> , New Beneficiary Name: <NEW_BENEFICIARY>";

                System.Text.StringBuilder sb = new System.Text.StringBuilder(mailContent);
                sb.Replace("<HOSPNAME>", hospname);
                sb.Replace("<HOSPCODE>", hospcode);
                sb.Replace("<UPDATEDDATE>", updatedOn);
                sb.Replace("<OLD_ACCNO>", oldAccNo);
                sb.Replace("<OLD_IFSCCODE>", oldIfscCode);
                sb.Replace("<OLD_BENEFICIARY>", oldBeneficiary);
                sb.Replace("<NEW_ACCNO>", newAccNo);
                sb.Replace("<NEW_IFSCCODE>", newIfscCode);
                sb.Replace("<NEW_BENEFICIARY>", newBeneficiary);

                string to = "dinesh.c@medibuddy.in,ajitha@vidalhealthtpa.com,siyer@mdindia.com,Premamukilan@uiic.co.in,leelamk@uiic.co.in,fouziyah@mdindia.com,kalpanas@mediassist.in,nagaraj.r@vidalhealthtpa.com,cmchs_foss4@mdindia.com,rdevaraj1@uiic.co.in,praveenkumary@uiic.co.in,raghu.raman@remedinet.com,cmchs_pm1@mdindia.com,empanellement@mediassist.in,cmchisempanelment@vidalhealth.com";
                string cc = "arun@remedinet.com";
                if (to.Length > 3)
                {
                    string subject = "Account Updation";
                    EmailGenerator(to, cc, subject, sb.ToString());
                }
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }

    }
    public void EmailGenerator(string to, string cc, string subject, string message)
    {
        string SMTPAdd = ConfigurationManager.AppSettings["mis_SMTP"];
        int SMTPPort = Convert.ToInt16(ConfigurationManager.AppSettings["mis_SMTPPort"]);
        string CredentialReq = ConfigurationManager.AppSettings["mis_Credential-req"];
        string fromID = ConfigurationManager.AppSettings["mis_fromMailID"];
        string loginID = ConfigurationManager.AppSettings["mis_Credential-ID"];
        string loginPwd = ConfigurationManager.AppSettings["mis_Credential-PWD"];
        string enableSSL = ConfigurationManager.AppSettings["mis_SSL"];

        string entitycode = Convert.ToString(HttpContext.Current.Session["entitycode"]);
        string cacheKey = "EntitySMSMsg_" + entitycode;
        if (HttpRuntime.Cache[cacheKey] == null)
        {
            SMSEmailFooterMsgBAL ObjSmsEmailBAl = new SMSEmailFooterMsgBAL();
            ObjSmsEmailBAl.CreateEntitySMSMessageCache(entitycode);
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
            throw ex;
        }
    }
    #endregion

    #region PRIVATE METHODS
    private void ClearFields()
    {
        ViewState["providerid"] = "";
        DdlAccType1.ClearSelection();
        DdlBank1.ClearSelection();
        TxtAccNo.Text = "";
        TxtBeneHospital.Text = "";
        TxtIFSC1.Text = "";

        hidAccNo.Value = "";
        hidIfscCode.Value = "";
        hidBeneficiary.Value = "";
    }

    private bool FinalValidation()
    {
        string specialCharError = ObjHealperBAL.SpecialCharacterErrorMsg();
        double num;
        if (DdlBank1.SelectedIndex < 1)
        {
            Lblmsg.Text = "Please Select Bank.";
            return false;
        }
        if (TxtIFSC1.Text.Trim().Length < 3)
        {
            Lblmsg.Text = "Please Enter IFSC Code.";
            return false;
        }
        if (TxtIFSC1.Text.Trim().Length > 0)
        {
            if (!ObjHealperBAL.checkSpecialChar(TxtIFSC1.Text.Trim()))
            {
                Lblmsg.Text = specialCharError + " in IFSC Code.";
                return false;
            }
        }
        //else if (!double.TryParse(TxtIFSC1.Text.Trim(), out num))
        //{
        //    Lblmsg.Text = "Please Enter IFSC No. In Numbers";
        //    return false;
        //}
        if (DdlAccType1.SelectedIndex < 1)
        {
            Lblmsg.Text = "Please Select Account Type.";
            return false;
        }
        /*if (TxtAccNo.Text.Trim().Length < 3)
        {
            Lblmsg.Text = "Please Enter Account No.";
            return false;
        }*/
        if (TxtAccNo.Text.Trim().Length > 0)
        {
            if (!ObjHealperBAL.checkSpecialChar(TxtAccNo.Text.Trim()))
            {
                Lblmsg.Text = specialCharError + " in Validation Remarks.";
                return false;
            }
        }
        //else if (!double.TryParse(TxtAccNo.Text.Trim(), out num))
        //{
        //    Lblmsg.Text = "Please Enter Account No. In Numbers";
        //    return false;
        //}
        if (TxtBeneHospital.Text.Trim().Length < 3)
        {
            Lblmsg.Text = "Please Enter Beneficiary Name.";
            return false;
        }
        if (TxtBeneHospital.Text.Trim().Length > 0)
        {
            if (!ObjHealperBAL.checkSpecialChar(TxtBeneHospital.Text.Trim()))
            {
                Lblmsg.Text = specialCharError + " in Beneficiary Name.";
                return false;
            }
        }
        return true;
    }

    private void FillProviderBankAcc()
    {
        DataTable Gdt = null;
        try
        {
            Gdt = new DataTable();
            string entitycode = Session["entitycode"].ToString();
            Gdt = ObjBankACBAL.FillProviderBankAcc(entitycode, txtSearch.Text);

            string Cachekey = "ProviderBanAccIbx_" + Session.SessionID;
            HttpRuntime.Cache.Insert(Cachekey, Gdt, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
            GridProviderAcc.DataSource = Gdt;
            GridProviderAcc.DataBind();
            if (Gdt.Rows.Count < 1)
            {
                Lblmsg.Text = "There is no Item to Show.";
            }
        }
        finally
        {
            if (Gdt != null)
            {
                Gdt.Dispose();
            }
        }
    }

    private void Getbankname()
    {
        DataTable hospDT = null;
        try
        {
            if (Application["AllBank"] == null)
            {
                Application["AllBank"] = ObjBankBAL.GetALLBank();
            }
            hospDT = (DataTable)Application["AllBank"];
            DdlBank1.DataSource = hospDT;
            DdlBank1.DataTextField = Convert.ToString(hospDT.Columns["ENTITYNAME"]);
            DdlBank1.DataValueField = Convert.ToString(hospDT.Columns["ENTITYCODE"]);
            DdlBank1.DataBind();
            DdlBank1.Items.Insert(0, "Select Bank");
            DdlBank1.Items[0].Value = "0";
        }
        finally
        {
            if (hospDT != null)
            { hospDT.Dispose(); }
        }
    }

    protected void ExcelImageBtn_Click(object sender, EventArgs e)
    {
        DataTable oDt = null;
        DataTable soDt = null;
        string entitytype = "";
        string Cachekey = "";
        string strBody = "";
        try
        {
            Cachekey = "ProviderBanAccIbx_" + Session.SessionID;
            entitytype = Session["entitytype"].ToString();

            if (Cache[Cachekey] == null)
            {
                FillProviderBankAcc();
            }
            soDt = (DataTable)Cache[Cachekey];
            oDt = soDt.Copy();

            if (oDt.Columns.Contains("HOSPCODE"))
                oDt.Columns.Remove("HOSPCODE");
            if (oDt.Columns.Contains("PROVIDERCODE"))
                oDt.Columns.Remove("PROVIDERCODE");
            if (oDt.Columns.Contains("PAYERCODE"))
                oDt.Columns.Remove("PAYERCODE");
            if (oDt.Columns.Contains("BANKCODE"))
                oDt.Columns.Remove("BANKCODE");
            if (oDt.Columns.Contains("ACCTYPEID"))
                oDt.Columns.Remove("ACCTYPEID");
            if (oDt.Columns.Contains("ACCTYPEID"))
                oDt.Columns.Remove("ACCTYPEID");
            if (oDt.Columns.Contains("PRIMARYBANK"))
                oDt.Columns.Remove("PRIMARYBANK");
            if (oDt.Columns.Contains("PLATFORM"))
                oDt.Columns.Remove("PLATFORM");
            if (oDt.Columns.Contains("updatedtime"))
                oDt.Columns.Remove("updatedtime");

            if (oDt.Columns.Contains("HOSPNAME"))
                oDt.Columns["HOSPNAME"].ColumnName = "Provider";
            if (oDt.Columns.Contains("IFSCCODE"))
                oDt.Columns["IFSCCODE"].ColumnName = "IFSC Code";
            if (oDt.Columns.Contains("ACCTYPE"))
                oDt.Columns["ACCTYPE"].ColumnName = "Account Type";
            if (oDt.Columns.Contains("ACCNO"))
                oDt.Columns["ACCNO"].ColumnName = "Account Number";
            if (oDt.Columns.Contains("BENEFICIARY"))
                oDt.Columns["BENEFICIARY"].ColumnName = "Beneficiary Name";
            if (oDt.Columns.Contains("Updatedby"))
                oDt.Columns["Updatedby"].ColumnName = "Updated By";
            if (oDt.Columns.Contains("updatedtime1"))
                oDt.Columns["updatedtime1"].ColumnName = "Updated Time";
            if (oDt.Columns.Contains("BANKNAME"))
                oDt.Columns["BANKNAME"].ColumnName = "Bank";

            strBody = ObjHealperBAL.DataTable2ExcelString(oDt);
            Response.AppendHeader("Content-Type", "application/vnd.ms-excel");
            Response.AppendHeader("Content-disposition", "attachment; filename=ProviderBankAccount.xls");
            Response.Write(strBody);
            Response.End();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("ExcelImageBtn_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("ExcelImageBtn_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
        finally
        {
            if (oDt != null) oDt.Dispose();
            if (soDt != null) soDt.Dispose();
        }
    }
    #endregion
}
