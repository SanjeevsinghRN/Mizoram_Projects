
using System;
using System.Configuration;
using System.Data;
using System.Globalization;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.IO;
using System.Text;

public partial class OP_CGHS_OP_PreAuthRequest : System.Web.UI.Page
{
    #region PRIVATE FIELDS

    HelperBAL objHelperBAL = null;
    NewEntityBAL objNewEntityBAL = null;
    ZoneBAL objZoneBAL = null;
    MasterCardBAL objMasterCardBAL = null;
    FamilyMasterBAL objFamilyMasterBAL = null;
    OPPreauthDraftBO objOPPreauthDraftBO = null;
    HelperDateUI objHelperDateUI = null;
    OPPreAuthBAL objOPPreAuthBAL = null;
    MasterVillageBAL objMasterVillageBAL = null;
    ReferralTypeMasterBAL objReferralTypeMasterBAL = null;
    WebFormMasterBAL objWebFormMasterBAL = null;
    LabelTextMasterBAL objLabelTextMasterBAL = null;
    OPPatientInfoDetailsBO objOPPatientInfoDetailsBO = null;
    OPPPNPatientAdditionalInfoBO objOPPPNPatientAdditionalInfoBO = null;
    OPHospitalDetailsBO objOPHospitalDetailsBO = null;
    OPTPADetailsBO objOPTPADetailsBO = null;
    OPPatientMedicalDetailBO objOPPatientMedicalDetailBO = null;
    OPBrowserBO objOPBrowserBO = null;
    SMSEmailFooterMsgBAL objSMSEmailFooter = null;
    ManageAffBAL objManageAffBAL = null;
    MasterTypeBAL objMasterTypeBAL = null;
    UnZipFile objUnZipFile = new UnZipFile();
    DownloadBAL fBAL = new DownloadBAL(); //added by Karthick on 15-12-2014 - file upload download
    private string userID;
    int UploadFileMaxSize = Convert.ToInt32(ConfigurationManager.AppSettings["UploadFile_MaxSize"]);
    // Added by karthi 28/04/2014
    int VideoUploadFileMaxSize = Convert.ToInt32(ConfigurationManager.AppSettings["VideoUploadFile_MaxSize"]);
    int Uploadinmb = 0;
    int VidUploadinmb = 0;
    //Added by Karthick Hiding error log from user on 16/03/2016
    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();
    int upload_filelength = Convert.ToInt32(ConfigurationManager.AppSettings["upload_filelength"]); // Added by karthi 04/05/2016
    string specialCharError = "";
    string decrefno = null;
    string decreqtype = null;
    string decDraftStatus = null;
    string decCancelledDraftStatus = null;
    string decTPACodeY = null;
    #endregion

    #region EVENT METHODS

    protected void Page_Load(object sender, EventArgs e)
    {
        string status = "";
        try
        {
            // Added by karthi 28/04/2014
            ViewState["upload_size"] = UploadFileMaxSize.ToString();
            ViewState["vid_upload_size"] = VideoUploadFileMaxSize.ToString();
			ViewState["upload_filelength"] = upload_filelength.ToString();
            // Added by Karthi  on  28-04-2014
            Uploadinmb = ((UploadFileMaxSize / 1024) / 1024);
            VidUploadinmb = ((VideoUploadFileMaxSize / 1024) / 1024);
            lblupl_1.Text = "only in pdf, jpeg and jpg files, Size < " + Uploadinmb + " MB";
            lblupl_2.Text = "only in pdf, jpeg and jpg files, Size < " + Uploadinmb + " MB";            
            objHelperBAL = new HelperBAL();
            specialCharError = objHelperBAL.SpecialCharacterErrorMsg();
            objOPPreAuthBAL = new OPPreAuthBAL();
            DataTable gdt = new DataTable();
            string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
            string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
            UserBAL objUserBAL = new UserBAL();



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
                if (Request.QueryString["refno"] != null)
                {
                    decrefno = QueryStringModule.DecryptParam("refno", Request.QueryString["refno"]);
                }
                if (Request.QueryString["reqtype"] != null)
                {
                    decreqtype = QueryStringModule.DecryptParam("reqtype", Request.QueryString["reqtype"]);
                }
                if (Request.QueryString["DraftStatus"] != null)
                {
                    decDraftStatus = QueryStringModule.DecryptParam("DraftStatus", Request.QueryString["DraftStatus"]);
                }

                if (Request.QueryString["CancelledDraftStatus"] != null)
                {
                    decCancelledDraftStatus = QueryStringModule.DecryptParam("CancelledDraftStatus", Request.QueryString["CancelledDraftStatus"]);
                }
                if (Request.QueryString["TPACodeY"] != null)
                {
                    decTPACodeY = QueryStringModule.DecryptParam("TPACodeY", Request.QueryString["TPACodeY"]);
                }
                

                string userrole = Convert.ToString(Session["userRole"]);
                string refno = "";
                if (IsPostBack)
                {
                    if (!String.IsNullOrEmpty(Request.Form["txtAadharCardNo"]))
                    {
                        txtAadharCardNo.Attributes.Add("value", Request.Form["txtAadharCardNo"].ToString());
                    }
                }
                if (!IsPostBack)
                {
                    txtage.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    txttcost.Attributes.Add("OnPaste", "javascript:return false;");
                    txttcost.Attributes.Add("autocomplete", "off");
                    TextBox[] txtPackage = new TextBox[] { TxtPackage, TxtPackage1, TxtPackage2, TxtPackage3, TxtPackage4, TxtPackage5, TxtPackage6, TxtPackage7, TxtPackage8, TxtPackage9 };
                    DropDownList[] ddlpackgeRate = new DropDownList[] { DdlPackageRate, DdlPackageRat1, DdlPackageRat2, DdlPackageRat3, DdlPackageRat4, DdlPackageRat5, DdlPackageRat6, DdlPackageRat7, DdlPackageRat8, DdlPackageRat9 };
                    HtmlInputHidden[] txtHidRate = new HtmlInputHidden[] { TxtSelrate, TxtSelrate1, TxtSelrate2, TxtSelrate3, TxtSelrate4, TxtSelrate5, TxtSelrate6, TxtSelrate7, TxtSelrate8, TxtSelrate9 };
                    HtmlInputHidden[] txtHidPackage = new HtmlInputHidden[] { TxtHidRebind, TxtHidRebind1, TxtHidRebind2, TxtHidRebind3, TxtHidRebind4, TxtHidRebind5, TxtHidRebind6, TxtHidRebind7, TxtHidRebind8, TxtHidRebind9 };
                    for (int i = 0; i < txtPackage.Length; i++)
                    {
                        txtPackage[i].Attributes.Add("onfocus", "javascript:SetContextKey('onload');");
                        txtPackage[i].Attributes.Add("onkeyup", "javascript:ValidatePackageAval(" + txtPackage[i].ClientID + "," + txtHidPackage[i].ClientID + ",event);");
                        txtPackage[i].Attributes.Add("onBlur", "javascript:ValidatePackagename(" + txtPackage[i].ClientID + "," + ddlpackgeRate[i].ClientID + ");");
                        ddlpackgeRate[i].Attributes.Add("onchange", "javascript:GetSelRate(" + ddlpackgeRate[i].ClientID + "," + txtHidRate[i].ClientID + ");");
                        txtPackage[i].Attributes.Add("onpaste", "JavaScript:return false;");
                    }
                    //Karthick Aadhar Card No on 09/04/2015
                    txtAadharCardNo.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                    TxtTPAID.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                    TxtVillage.Attributes.Add("onfocus", "javascript:SetMasterContextKey();");
                    TxtDistrict.Attributes.Add("onfocus", "javascript:SetMasterContextKey();");
                    TxtCityTB.Attributes.Add("onfocus", "javascript:SetMasterContextKey();");
                    txtempdiagnocenter.Attributes.Add("onfocus", "javascript:SetMasterContextKey();");
                    txtDateOfBirth.Attributes.Add("onchange", "javascript:Getdateofbirth();");
                    txttcost.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                    ddlReferrer.Items.Insert(0, "Select Referrer Type");
                    txtMobileNo.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    txtage.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    TxtPostalCodeTB.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");

                    string entitytype = Convert.ToString(Session["entitytype"]);
                    //GetAffiliatedProvider();
                    //ddlRelationWithHead.Items.AddRange(objHelperBAL.GetRelation());
                    //ddlmastercast.Items.AddRange(objHelperBAL.GetCaste());
                    //ddlMaritalStatus.Items.AddRange(objHelperBAL.GetMaritalStatus());
                    
                    objMasterTypeBAL = new MasterTypeBAL();
                    string mastertypecode = "DCPRE";
                    string mastertypeentitycode = "HSPRINT";
                    string IsDcPreauthEnable = objMasterTypeBAL.GetMasterTypeDataSet(mastertypecode, mastertypeentitycode);
                    // Check for Entity Type=Diagnostics
                    if (entitytype.Equals("D") || entitytype.Equals("H"))
                    {
                        if (userrole.ToLower().Contains("preauth") || userrole.ToLower().Contains("finance"))
                        {
                            tbl_preauth.Visible = true;
                            btnpreauthsubmit.Visible = true;
                        }
                        else if (userrole.ToLower().Contains("coordinator"))
                        {
                            a_membsearch.Visible = true;                //added on 29/04/2013
                            BtnPrev.Visible = true;                     //added on 29/04/2013
                            //a_SmartCard.Visible = true;                 //added on 29/04/2013
                            btnSubmit.Visible = true;
                            if (decrefno != null)
                            {
                                refno = Convert.ToString(decrefno);
                                FillDraftDetails(refno);
                            }
                        }
                    }

                    if (decrefno != null)
                    {
                        refno = decrefno.ToString();
                        if ((refno.Length > 3) && (refno.Length < 31))
                        {
                            if (!objHelperBAL.CheckBlackList(refno))
                            {
                                LBLRefId.Text = refno;
                                TR_RefNo.Visible = true;
                                if ((decrefno != null) && (decreqtype != null))
                                {
                                    refno = Convert.ToString(decrefno);
                                    FillReRequestDetails(refno);
                                    ImageButton1.Visible = false;
                                    btnSrchCardNo.Visible = false;
                                    TR_PayercordFileHd.Visible = false;
                                    TR_PayercordFile1.Visible = false;
                                    TR_PayercordFile2.Visible = false;
                                    Tr_File5.Visible = true;
                                    Tr_File6.Visible = true;
                                    Tr_File7.Visible = true;
                                    Tr_File8.Visible = true;
                                }
                                else if ((decrefno != null) && (decDraftStatus != null))
                                {
                                    //Draft
                                    string decIsEmergency = string.Empty;
                                    if (Request.QueryString["IsEmergency"] != null)
                                    {
                                        decIsEmergency = QueryStringModule.DecryptParam("IsEmergency", Request.QueryString["IsEmergency"]);
                                    }
                                    if(decIsEmergency.ToLower().Equals("true"))
                                    {
                                        RadioButtonList1.Items.Add("EMERGENCY");
                                    }
                                    else
                                    {
                                        RadioButtonList1.Items.Add("SUBMITTED");
                                    }

                                    string strDratStatus = Convert.ToString(decDraftStatus);
                                    LBLRefId.Text = refno;
                                    TR_RefNo.Visible = true;
                                    if (strDratStatus.Equals("SENT") || strDratStatus.Equals("CANCELLED"))
                                    {
                                        btnSubmit.Visible = false;
                                        FillReRequestDetails(refno);
                                        btnpreauthsubmit.Visible = false;
                                        if (strDratStatus.Equals("CANCELLED"))
                                        {
                                            FillDraftDetails(refno);
                                            btnpreauthsubmit.Visible = false;
                                            Reset1.Visible = false;
                                        }
                                    }
                                    else
                                    {
                                        btnSubmit.Visible = false;
                                        FillDraftDetails(refno);
                                    }
                                    
                                    if (strDratStatus.Equals("EMERGENCY"))
                                    {
                                        btnSubmit.Visible = true;
                                        tbl_preauth.Visible = false;
                                    }
                                    else
                                    {
                                        tbl_preauth.Visible = true;
                                        DisableControls();
                                    }
                                }
                                else if ((decrefno != null) && (decCancelledDraftStatus != null))
                                {
                                    btnSubmit.Visible = false;
                                    FillDraftDetails(refno);
                                    tbl_preauth.Visible = false;
                                }
                            }
                            else
                            {
                                lblMessage.Text = "Invalid Refno.";
                            }
                        }
                        else
                        {
                            lblMessage.Text = "Invalid Refno.";
                        }

                        if (decTPACodeY != null)
                        {
                            string TPACodeY = Convert.ToString(decTPACodeY);
                            CustomizeLabelText(TPACodeY);
                        }
                    }
                    else
                    {
                        GetAffiliatedProvider();
                        ddlRelationWithHead.Items.AddRange(objHelperBAL.GetRelation());
                        ddlmastercast.Items.AddRange(objHelperBAL.GetCaste());
                        ddlMaritalStatus.Items.AddRange(objHelperBAL.GetMaritalStatus());

                        //New Preauth
                        TR_Requesttype.Visible = true;
                        RadioButtonList1.Items.Add("SUBMITTED");

                        if (userrole.ToLower().Contains("preauth"))
                        {                            
                            DdlProvider.Attributes.Add("onchange", "javascript:SetContextKey('onchange');");
                            //FillReRequestDetails();                                 // used for checking rerequest    
                            TR_PayercordFileHd.Visible = false;
                            TR_PayercordFile1.Visible = false;
                            TR_PayercordFile2.Visible = false;

                        }
                        else if (userrole.ToLower().Contains("coordinator"))
                        {

                        }
                        TR_Requesttype.Visible = false;

                    }
                }


                //Added by Nithya on 15/5/2015 - Freeze Buttons
                if (decrefno != null)
                {
                    freezeButtons(decrefno.ToString());
                }

                //Added by Nithya on 30/04/2020 - covid cases by backend
                if (TxtTPAID.Text.ToLower().Contains("covid"))
                {
                    btnpreauthsubmit.Visible = false;
                }

            }
        }
		catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    private void freezeButtons(string freeze_refno)
    {
        if (freeze_refno.Length > 0)
        {
            string freeze_setting = string.Empty;
            string mastertypeEntitycode = "HSPRINT";
            string mastertypecode = "FZREF";
            objMasterTypeBAL = new MasterTypeBAL();
            DataTable dt = objMasterTypeBAL.GetMasterTypeData(mastertypecode, mastertypeEntitycode);
            if (dt.Rows.Count > 0)
            {
                freeze_setting = dt.Rows[0]["MASTER_DATA"].ToString(); //"h,eh,dh,3";

                string[] freeze = freeze_setting.Split(',');
                foreach (string s in freeze)
                {
                    if (freeze_refno.StartsWith(s))
                    {
                        btnSubmit.Visible = false;
                        btnpreauthsubmit.Visible = false;
                        return;
                    }
                }
            }
        }
    }

    protected void DdlProvider_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            TBEVillage.Enabled = true;
            TBWETaluk.Enabled = true;
            TxtDistrict.Enabled = true;
            fillZone();
            string entitycode = DdlProvider.SelectedItem.Value;
            FillRereralDetails(entitycode);           
        }
		catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("DdlProvider_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("DdlProvider_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }
    protected void TxtTPAID_TextChanged(object sender, EventArgs e)
    {
        try
        {
            //btnSrchCardNo_Click(sender, e);
            if (TxtTPAID.Text.Trim().Length != 22)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please enter URN No. in 22 digit.');", true);
            }
            if (TxtTPAID.Text.Trim().Length > 0 && !objHelperBAL.checkNumeric(TxtTPAID.Text.Trim()))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please enter URN No. in numeric.');", true);
            }
            else
            {
                btnSrchCardNo_Click(sender, e);
            }
        }
		catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("TxtTPAID_TextChanged ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("TxtTPAID_TextChanged ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void txtFamilyCardNo_TextChanged(object sender, EventArgs e)
    {
        try
        {
            //btnSrchCardNo_Click1(sender, e);
            if (txtFamilyCardNo.Text.Trim().Length < 3)
            {
                //lblMessage.Text = "Please Enter Family Card No.";
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter Family Card No.');", true);
            }
            if (txtFamilyCardNo.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtFamilyCardNo.Text.Trim()))
            {
                //lblMessage.Text = "Please Remove Special characters in Ration Card No./Family Card No.";
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + specialCharError + " in Ration Card No./Family Card No.');", true);
            }
            else
            {
                btnSrchCardNo_Click1(sender, e);
            }
        }
		catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("txtFamilyCardNo_TextChanged ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("txtFamilyCardNo_TextChanged ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }


    protected void BtnEnrolmentYes_Click(object sender, EventArgs e)
    {
        try
        {

        }
		catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("BtnEnrolmentYes_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("BtnEnrolmentYes_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void BtnEnrolmentNo_Click(object sender, EventArgs e)
    {
        try
        {
            string userrole = Convert.ToString(Session["userRole"]);
            if (userrole.ToLower().Contains("coordinator"))
            {
                Response.Redirect("~/OP_PPN/OP_PreAuthInbox.aspx");
            }
            else if (userrole.ToLower().Contains("preauth"))
            {
                Response.Redirect("~/OP_CGHS/OP_DraftInbox.aspx");
            }
        }
		catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("BtnEnrolmentNo_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("BtnEnrolmentNo_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void BtnSaveYes_Click(object sender, EventArgs e)
    {
        try
        {
            string userrole = Convert.ToString(Session["userRole"]);
            if (userrole.ToLower().Contains("coordinator"))
            {
                saveData();
            }
            else if (userrole.ToLower().Contains("preauth"))
            {
                saveDataByDMO();
            }
        }
		catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("BtnSaveYes_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("BtnSaveYes_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void BtnSaveNo_Click(object sender, EventArgs e)
    {
        try
        {
            string userrole = Convert.ToString(Session["userRole"]);
            if (userrole.ToLower().Contains("coordinator"))
            {
                Response.Redirect("~/OP_PPN/OP_PreAuthInbox.aspx");
            }
            else if (userrole.ToLower().Contains("preauth"))
            {
                Response.Redirect("~/OP_CGHS/OP_DraftInbox.aspx");
            }
        }
		catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("BtnSaveNo_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("BtnSaveNo_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        try
        {
            bool isEnrolment = false;
            if (hidEnrolmentType.Value.ToString() == "0" || hidEnrolmentType.Value.ToString() == "6")
            {
                isEnrolment = true;
                ModalPopupSave.Show();
            }

            if (isEnrolment == false)
                saveData();
        }
		catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("btnSubmit_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("btnSubmit_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void btnpreauthsubmit_Click(object sender, EventArgs e)
    {
        try
        {
            bool isEnrolment = false;
            if (hidEnrolmentType.Value.ToString() == "0" || hidEnrolmentType.Value.ToString() == "6")
            {
                isEnrolment = true;
                ModalPopupSave.Show();
            }

            if (isEnrolment == false)
                saveDataByDMO();
        }
		catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("btnpreauthsubmit_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("btnpreauthsubmit_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }


    protected void saveData()
    {
        objOPPreauthDraftBO = new OPPreauthDraftBO();
        objOPPreAuthBAL = new OPPreAuthBAL();
        objHelperDateUI = new HelperDateUI();
        objMasterTypeBAL = new MasterTypeBAL();
        objHelperBAL = new HelperBAL();
        string Uplaodfile1 = "";
        string Uploadfile2 = "";
        string subaddress = "";
        string RefRemark = "";
        string Remark1 = "";
        string Remark2 = "";
        string refid = "";
        string inscode = "";
        string[] ArrFileNames = new string[2];
        string refnoprefix = "";
        string mastertypedata = "POLYN";
        string mastertypecode = "DCPRE";
        string mastertypeentitycode = "HSPRINT";

        string refno = Convert.ToString(decrefno);
        try
        {
            
            string IsDcPreauthEnable = objMasterTypeBAL.GetMasterTypeDataSet(mastertypecode, mastertypeentitycode);
            if (FinalValidation())
            {
                refnoprefix = objMasterTypeBAL.GetMasterTypeDataSet(mastertypedata, DdlProvider.SelectedValue.Trim());
                if (refnoprefix.Length <= 10)
                {
                    if (!objHelperBAL.CheckBlackList(refnoprefix))
                    {
                        if (decrefno != null)
                        {
                            objOPPreauthDraftBO.REFNO = refno;
                        }
                        else
                        {
                            objOPPreauthDraftBO.REFNO = "";
                        }
                        objOPPreauthDraftBO.PATIENTNAME = txtPatientName.Value.ToString().Trim();
                        if (txtDateOfBirth.Value != "")
                        {
                            objOPPreauthDraftBO.DOB = Convert.ToString(txtDateOfBirth.Value.Trim());
                        }
                        else
                        {
                            objOPPreauthDraftBO.DOB = "";
                        }
                        objOPPreauthDraftBO.FAMILYHEADNAME = txtFamilyHeadName.Value.ToString().Trim();
                        objOPPreauthDraftBO.GENDER = ddlGender.SelectedValue.Trim();
                        objOPPreauthDraftBO.DCCODE = Convert.ToString(Session["entitycode"]);
                        objOPPreauthDraftBO.TPACODE = DdlProvider.SelectedItem.Value.Trim();
                        objOPPreauthDraftBO.PAYERZONE = DDLtpaZone.SelectedItem.Text.Trim();
                        objOPPreauthDraftBO.FAMILYCARDNO = txtFamilyCardNo.Text.ToString().Trim();
                        objOPPreauthDraftBO.PRTPAID = TxtTPAID.Text.ToString().Trim();
                        if (ddlIsChild.SelectedValue.Trim().Equals("1"))
                        {
                            objOPPreauthDraftBO.ISCHILD = true;
                        }
                        else
                        {
                            objOPPreauthDraftBO.ISCHILD = false;
                        }
                        if (ddlRelationWithHead.SelectedIndex > 0)
                        {
                            objOPPreauthDraftBO.RELATIONWITHHEAD = ddlRelationWithHead.SelectedItem.Text.Trim();
                        }
                        else
                        {
                            objOPPreauthDraftBO.RELATIONWITHHEAD = "";
                        }

                        if (txtCardIssueDate.Value != "")
                        {
                            objOPPreauthDraftBO.CARDISSUEDATE = Convert.ToString(txtCardIssueDate.Value.Trim());
                        }
                        else
                        {
                            objOPPreauthDraftBO.CARDISSUEDATE = "";
                        }

                        if (txtDateReportingNWH.Value != "")
                        {
                            objOPPreauthDraftBO.DATEREPORTINGNWH = Convert.ToString(txtDateReportingNWH.Value.Trim());
                        }
                        else
                        {
                            objOPPreauthDraftBO.DATEREPORTINGNWH = "";
                        }

                        if (txtage.Value.ToString().Trim().Length > 0)
                        {
                            objOPPreauthDraftBO.AGE = Convert.ToInt64(txtage.Value.ToString().Trim());
                        }
                        else
                        {
                            objOPPreauthDraftBO.AGE = 0;
                        }

                        objOPPreauthDraftBO.AGETIME = DDlage.SelectedValue.Trim();
                        objOPPreauthDraftBO.MOBILE = txtMobileNo.Value.ToString().Trim();
                        objOPPreauthDraftBO.PATIENTIPNO = txtPatientIPNo.Value.ToString().Trim();
                        objOPPreauthDraftBO.CASTE = ddlmastercast.SelectedItem.Text.Trim();
                        objOPPreauthDraftBO.MARITALSTATUS = ddlMaritalStatus.SelectedItem.Text;
                        subaddress = txtAddress.Value.ToString().Trim();
                        if (subaddress.Length > 100)
                        {
                            subaddress = subaddress.Substring(0, 100);
                        }
                        objOPPreauthDraftBO.ADDRESS = subaddress;
                        if (ddlFamilyType.SelectedIndex > 0)
                        {
                            objOPPreauthDraftBO.FAMILYTYPE = ddlFamilyType.SelectedItem.Text.Trim();
                        }
                        else
                        {
                            objOPPreauthDraftBO.FAMILYTYPE = "";
                        }
                        if (ddlFamilyCardType.SelectedIndex > 0)
                        {
                            objOPPreauthDraftBO.FAMILYCARDTYPE = ddlFamilyCardType.SelectedItem.Text.Trim();
                        }
                        else
                        {
                            objOPPreauthDraftBO.FAMILYCARDTYPE = "";
                        }
                        objOPPreauthDraftBO.EMAIL = txtMail.Value.Trim();
                        objOPPreauthDraftBO.PATIENTVILLAGE = TxtVillage.Text.Trim();
                        objOPPreauthDraftBO.PATIENTSTATE = TxtState.Text.Trim();
                        objOPPreauthDraftBO.PATIENTTALUK = TxtCityTB.Text.Trim();
                        objOPPreauthDraftBO.PATIENTCOUNTRY = TxtCountryTB.Text.Trim();
                        objOPPreauthDraftBO.PINCODE = TxtPostalCodeTB.Text.Trim();
                        //inscode = getinscode(txtInsurComp.Text.Trim());
                        inscode = FillInsuranceCompanyCode(txtInsurComp.Text.Trim());
                        if (inscode.Trim().Length > 3)
                        {
                            objOPPreauthDraftBO.INSURANCECOMPCODE = HidInsCode.Value.Trim();
                        }
                        else
                        {
                            objOPPreauthDraftBO.INSURANCECOMPCODE = "";
                        }
                        objOPPreauthDraftBO.CREATEDBY = Convert.ToString(Session["userid"]);
                        if (ddlReferrer.SelectedItem.Value != "Select Referrer Type")
                        {
                            objOPPreauthDraftBO.REFERALTYPE = ddlReferrer.SelectedItem.Text.ToString();
                        }
                        else
                        {
                            objOPPreauthDraftBO.REFERALTYPE = "";
                        }
                        RefRemark = txtReferrerRemarks.Text.Trim();
                        if (RefRemark.Length > 500)
                        {
                            RefRemark = RefRemark.Substring(0, 500);
                        }

                        objOPPreauthDraftBO.REFERRERREMARKS = RefRemark;
                        if (txtreferaldate.Value != "")
                        {
                            objOPPreauthDraftBO.DATEOFREFERAL = Convert.ToString(txtreferaldate.Value.Trim());
                        }
                        else
                        {
                            objOPPreauthDraftBO.DATEOFREFERAL = "";
                        }

                        objOPPreauthDraftBO.REFERALID = TxtReferalId.Text.Trim();
                        objOPPreauthDraftBO.PATIENTDISTRICT = TxtDistrict.Text.Trim();
                        if (txtempdiagnocenter.Text != "")
                        {
                            objOPPreauthDraftBO.ReferredHospital = TxtHospCode1.Value.Trim();
                        }
                        else
                        {
                            objOPPreauthDraftBO.ReferredHospital = "";
                        }
                        objOPPreauthDraftBO.ReferredHospitalName = txtempdiagnocenter.Text.Trim();
                        if (txtlocation.Value != "")
                        {
                            objOPPreauthDraftBO.Ref_HospitalLocation = txtlocation.Value.Trim();
                        }
                        else
                        {
                            objOPPreauthDraftBO.Ref_HospitalLocation = "";
                        }

                        if (txtdoagnocenteradd.Value != "")
                        {
                            objOPPreauthDraftBO.Ref_HospitalAddress = txtdoagnocenteradd.Value.Trim();
                        }
                        else
                        {
                            objOPPreauthDraftBO.Ref_HospitalAddress = "";
                        }

                        if (txtcontactno.Value != "")
                        {
                            objOPPreauthDraftBO.Ref_HospitalContactNo = txtcontactno.Value.Trim();
                        }
                        else
                        {
                            objOPPreauthDraftBO.Ref_HospitalContactNo = "";
                        }

                        if (txtrefdoctor.Value != "")
                        {
                            objOPPreauthDraftBO.Ref_Doctor = txtrefdoctor.Value.Trim();
                        }
                        else
                        {
                            objOPPreauthDraftBO.Ref_Doctor = "";
                        }

                        if (txtrefdoctorname.Value != "")
                        {
                            objOPPreauthDraftBO.Ref_DoctorRegistrationNumber = txtrefdoctorname.Value.Trim();
                        }
                        else
                        {
                            objOPPreauthDraftBO.Ref_DoctorRegistrationNumber = "";
                        }

                        //Added by Nithya on 11/12/2014 - enrolment type
                        objOPPreauthDraftBO.ENROLMENTTYPE = hidEnrolmentType.Value.ToString() == "0" ? 0 : Convert.ToInt32(hidEnrolmentType.Value.Trim());
                        objOPPreauthDraftBO.PMJAYFLAG = hidPmjayFlag.Value.ToString() == "0" ? 0 : Convert.ToInt32(hidPmjayFlag.Value.Trim());
                        //Added by Karthick Aadhar Card No on 19/01/2015
                        //objOPPreauthDraftBO.AADHARCARDNO = txtAadharCardNo.Text.Trim();
                        if (!String.IsNullOrEmpty(Request.Form["txtAadharCardNo"]) && Request.Form["txtAadharCardNo"].ToString().Length == 12)
                        {
                            objOPPreauthDraftBO.AADHARCARDNO = Request.Form["txtAadharCardNo"].ToString();
                        }
                        else
                        {
                            objOPPreauthDraftBO.AADHARCARDNO = ViewState["AADHAR_CARD_NO"] != null ? ViewState["AADHAR_CARD_NO"].ToString() : string.Empty;
                        }
                        objOPPreauthDraftBO.AADHAARSEEDING = String.IsNullOrEmpty(hidAadhaarSeeding.Value.ToString().Trim()) ? "N" : hidAadhaarSeeding.Value.ToString().Trim();
                        objOPPreauthDraftBO.CMCHIS_TYPE = ddlCmchisType.SelectedIndex > 0 ? ddlCmchisType.SelectedItem.Value : string.Empty;
                        refid = objOPPreAuthBAL.SaveUpdatePreAuthDraft(objOPPreauthDraftBO, refnoprefix);
                        if (!String.IsNullOrEmpty(refid)) //Condition added by Nithya on 17/9/2014 - incomplete REFNO
                        {
                            hidRefno.Value = refid;
                            FileUpload[] FileUploadDoc = new FileUpload[2] { fupUploadFiles1, fupUploadFiles2 };
                            ArrFileNames = UploadDocuement(FileUploadDoc, refid);
                            if (Convert.ToString(ArrFileNames[0]) != null)
                            {
                                objOPPreauthDraftBO.UPLOADFILE1 = Convert.ToString(ArrFileNames[0]);
                            }
                            else if (LBFile1.Text.Length > 0)
                            {
                                objOPPreauthDraftBO.UPLOADFILE1 = LBFile1.Text.Trim();
                            }
                            else
                            {
                                objOPPreauthDraftBO.UPLOADFILE1 = "";
                            }
                            if (Convert.ToString(ArrFileNames[1]) != null)
                            {
                                objOPPreauthDraftBO.UPLOADFILE2 = Convert.ToString(ArrFileNames[1]);
                            }
                            else if (LBFile2.Text.Length > 0)
                            {
                                objOPPreauthDraftBO.UPLOADFILE2 = LBFile2.Text.Trim();
                            }
                            else
                            {
                                objOPPreauthDraftBO.UPLOADFILE2 = "";
                            }
                            Remark1 = txtUploadFilesRemarks1.Text.Trim();
                            if (Remark1.Length > 500)
                            {
                                Remark1 = Remark1.Substring(0, 500);
                            }
                            Remark2 = txtUploadFilesRemarks2.Text.Trim();
                            if (Remark2.Length > 500)
                            {
                                Remark2 = Remark2.Substring(0, 500);
                            }
                            objOPPreauthDraftBO.UPLOADFILE1REMARKS = Remark1;
                            objOPPreauthDraftBO.UPLOADFILE2REMARKS = Remark2;
                            objOPPreAuthBAL.SavePreAuthDraftFiles(objOPPreauthDraftBO, refid);
                            if (btnSubmit.Text.Equals("Submit"))
                            {
                                if (IsDcPreauthEnable.Equals("NO"))
                                {
                                    Session["msg"] = "OP Draft basic Info. Has Been Submitted For RefNo: " + refid + ".";
                                }
                                else
                                {
                                    Session["msg"] = "Preauth basic Info. Has Been Submitted For RefNo: " + refid + ".";
                                }

                            }
                            else
                            {
                                if (IsDcPreauthEnable.Equals("NO"))
                                {
                                    Session["msg"] = "OP Draft basic Info. Has Been Updated For RefNo: " + refid + ".";
                                }
                                else
                                {
                                    Session["msg"] = "Preauth basic Info. Has Been Updated For RefNo: " + refid + ".";
                                }
                            }
                        }
                        else
                        {
                            Session["msg"] = "Draft cannot be saved now, please try after some time";
                        }
                        Response.Redirect("OP_DraftInbox.aspx");
                    }
                    lblMessage.Text = "Please Enter POLICY YEAR NUMBER PREFIX Master Without Special Characters.";
                    return;
                }
                lblMessage.Text = "POLICY YEAR NUMBER Should Be Less Than or 10.";
            }
        }
		catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("saveData ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("saveData ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }

    }

    protected void LBFile1_Click(object sender, EventArgs e)
    {
        try
        {
            string filename = LBFile1.Text.Trim();
            Download_Click(filename);
        }
		catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("LBFile1_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("LBFile1_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void LnkBtn1_Click(object sender, EventArgs e)
    {
        try
        {
            string filename = LnkBtn1.Text.Trim();
            Download_Click(filename);
        }
		catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("LnkBtn1_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("LnkBtn1_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void LnkBtn2_Click(object sender, EventArgs e)
    {
        try
        {
            string filename = LnkBtn2.Text.Trim();
            Download_Click(filename);
        }
		catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("LnkBtn2_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("LnkBtn2_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void LBFile2_Click(object sender, EventArgs e)
    {
        try
        {
            string filename = LBFile2.Text.Trim();
            Download_Click(filename);
        }
		catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("LBFile2_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("LBFile2_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void BtnUnlock_Click(object sender, EventArgs e)
    {
        string refno = "";
        try
        {
            string userrole = Convert.ToString(Session["userRole"]);
            refno = LBLRefId.Text.Trim();
            string cachkey = "PREAUTHDRAFT" + refno + userrole;
            Cache.Remove(cachkey);
            Session["msg"] = "Preauth Draft for Ref No: " + refno + " has been Unlocked. \n ";
            Server.Transfer("OP_PreauthDraftInbox.aspx");
        }
		catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("BtnUnlock_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("BtnUnlock_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void btnSrchCardNo_Click(object sender, EventArgs e)
    {
        try
        {
            ClearFields();
            string cardno = TxtTPAID.Text.Trim();
            string card = cardno.Substring(4, 2).Trim();
            HidTpaid.Value = cardno;
            ViewState["SearchKey"] = "URN";

            if (cardno.Length != 22)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter 22 digits URN Number.');", true);
            }

            if (cardno.Length == 22)
            {
                if (cardno.Substring(0, 4) == "0133" && Convert.ToInt32(card) <= 38)
                {
                    //LoadMembInfo(cardno);
                    FillMemberInformation(cardno);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Invalid URN Number.');", true);
                }
            }
            else
            {
                txtPatientName.Visible = true;
                ddlDependents.Visible = false;
            }
            ddlGender.Enabled = true;
            ddlRelationWithHead.Enabled = true;
        }
		catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("btnSrchCardNo_Click ->  " + Convert.ToString(Session["userid"])  + " " + TxtTPAID.Text.Trim() + "  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("btnSrchCardNo_Click ->  " + Convert.ToString(Session["userid"]) + " " + TxtTPAID.Text.Trim() + "  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void btnSrchCardNo_Click1(object sender, EventArgs e)
    {
        ClearFields();
        string cardno = txtFamilyCardNo.Text.Trim();
        if (cardno.Contains("\\"))
        {
            cardno = cardno.Replace("\\", "");
        }
        if (cardno.Contains("/"))
        {
            cardno = cardno.Replace("/", "");
        }
        if (cardno.Contains(" "))
        {
            cardno = cardno.Replace(" ", "");
        }
        if (cardno.Contains("-"))
        {
            cardno = cardno.Replace(" ", "");
        }
        ViewState["SearchKey"] = "CARDNO";
        if (cardno.Length > 3)
        {
            //LoadFamilyCardMembInfo(cardno);
            FillFamilyCardMemberInformation(cardno);
        }
        else
        {
            txtPatientName.Visible = true;
            ddlDependents.Visible = false;
        }
    }

    protected void ddlDependents_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            LoadDetails();
        }
		catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("ddlDependents_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("ddlDependents_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void txtempdiagnocenter_TextChanged(object sender, EventArgs e)
    {
        objOPPreAuthBAL = new OPPreAuthBAL();

        DataTable dt = null;
        string hospcode = "";
        try
        {
            if (txtempdiagnocenter.Text.Trim().Length < 3)
            {
                TxtHospCode1.Value = "";
            }
            dt = new DataTable();
            objManageAffBAL = new ManageAffBAL();
            hospcode = TxtHospCode1.Value.Trim();
            dt = objManageAffBAL.GetAffiliatedHospDetails(hospcode);             //using manage affiliation class
            if (dt.Rows.Count > 0)
            {
                txtlocation.Value = dt.Rows[0]["LOC"].ToString(); ;
                txtdoagnocenteradd.Value = dt.Rows[0]["HNO"].ToString();
                txtcontactno.Value = dt.Rows[0]["PHONE1"].ToString();
                txtlocation.Disabled = false;
                txtdoagnocenteradd.Disabled = false;
                txtcontactno.Disabled = false;
            }
            else
            {
                txtlocation.Value = "";
                txtdoagnocenteradd.Value = "";
                txtcontactno.Value = "";
                txtlocation.Disabled = false;
                txtdoagnocenteradd.Disabled = false;
                txtcontactno.Disabled = false;
                TxtHospCode1.Value = "";
            }
        }
		catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("txtempdiagnocenter_TextChanged ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("txtempdiagnocenter_TextChanged ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }

    }

    protected void GV_RelRefNo_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {

    }

    protected void GV_RelRefNo_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            DataTable dtRelRfno = new DataTable();
            string command = e.CommandName.ToString();
            int index = Convert.ToInt32(e.CommandArgument);
            if (command.Equals("Delete"))
            {
                dtRelRfno = (DataTable)ViewState["TBL_REL_REFNO"];
                if (dtRelRfno != null)
                {
                    if (dtRelRfno.Rows.Count > 0)
                    {
                        dtRelRfno.Rows.RemoveAt(index);
                    }
                    ViewState["TBL_REL_REFNO"] = dtRelRfno;

                    GV_RelRefNo.DataSource = dtRelRfno;
                    GV_RelRefNo.DataBind();
                    txtRelatedRefNo.Text = "";
                }
            }
        }
		catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("GV_RelRefNo_RowCommand ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("GV_RelRefNo_RowCommand ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void GV_RelRefNo_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (!IsCallback)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                LinkButton lnkBtn = (LinkButton)e.Row.Cells[2].Controls[0];
                lnkBtn.Attributes.Add("onclick", "javascript:return ConfirmSave();");
            }
        }
    }

    protected void btnRelRefAdd_Click(object sender, EventArgs e)
    {
        if (validateRelatedPreauthRenNo())
        {
            DataTable dtRelRfno = new DataTable();

            dtRelRfno = (DataTable)ViewState["TBL_REL_REFNO"];
            if (dtRelRfno == null)
            {
                dtRelRfno = new DataTable();
                dtRelRfno.Columns.Add("REFNO");
                dtRelRfno.Columns.Add("REL_REFNO");
            }

            string strValue = txtRelatedRefNo.Text.Trim();
            string expression = "REL_REFNO='" + strValue + "'";
            DataRow[] drAvail = dtRelRfno.Select(expression);
            if (drAvail.Length == 0)
            {
                DataRow dRow = dtRelRfno.NewRow();
                dRow["REFNO"] = LBLRefId.Text;
                dRow["REL_REFNO"] = txtRelatedRefNo.Text;

                dtRelRfno.Rows.Add(dRow);
                ViewState["TBL_REL_REFNO"] = dtRelRfno;

                GV_RelRefNo.DataSource = dtRelRfno;
                GV_RelRefNo.DataBind();
                GV_RelRefNo.Visible = true;

            }
            else
            {
                txtRelatedRefNo.Text = "";
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Related Preauth Ref. No: " + txtRelatedRefNo.Text + " is Existed.');", true);
                txtRelatedRefNo.Focus();
            }
        }
        txtRelatedRefNo.Text = "";
    }

    protected void saveDataByDMO()
    {
        try
        {
            objHelperDateUI = new HelperDateUI();

            TextBox[] txtPackage = new TextBox[] { TxtPackage, TxtPackage1, TxtPackage2, TxtPackage3, TxtPackage4, TxtPackage5, TxtPackage6, TxtPackage7, TxtPackage8, TxtPackage9 };
            DropDownList[] ddlpackgeRate = new DropDownList[] { DdlPackageRate, DdlPackageRat1, DdlPackageRat2, DdlPackageRat3, DdlPackageRat4, DdlPackageRat5, DdlPackageRat6, DdlPackageRat7, DdlPackageRat8, DdlPackageRat9 };
            HtmlInputHidden[] txtHidRate = new HtmlInputHidden[] { TxtSelrate, TxtSelrate1, TxtSelrate2, TxtSelrate3, TxtSelrate4, TxtSelrate5, TxtSelrate6, TxtSelrate7, TxtSelrate8, TxtSelrate9 };
            HtmlInputHidden[] txtHidAllRate = new HtmlInputHidden[] { TxtHidRebind, TxtHidRebind1, TxtHidRebind2, TxtHidRebind3, TxtHidRebind4, TxtHidRebind5, TxtHidRebind6, TxtHidRebind7, TxtHidRebind8, TxtHidRebind9 };

            //TR_Requesttype.Visible = true;
            string selrate = "";
            string avalrates = "";
            char[] ch = new char[] { '|' };
            string[] Allrates = new string[] { };
            for (int pcont = 0; pcont < txtPackage.Length; pcont++)
            {
                ddlpackgeRate[pcont].Items.Clear();
                selrate = txtHidRate[pcont].Value.Trim();
                avalrates = txtHidAllRate[pcont].Value.Trim();

                Allrates = avalrates.Split(ch);
                ddlpackgeRate[pcont].Items.Insert(0, "Select");
                ddlpackgeRate[pcont].Items[0].Value = "Select";
                for (int i = 0; i < Allrates.Length; i++)
                {
                    ddlpackgeRate[pcont].Items.Insert(i + 1, Allrates[i].Trim());
                    ddlpackgeRate[pcont].Items[i + 1].Value = Allrates[i].Trim();
                }
                if (ddlpackgeRate[pcont].Items.FindByText(selrate) != null)
                {
                    ddlpackgeRate[pcont].Items.FindByText(selrate).Selected = true;
                }
            }

            if (PreauthFinalValidation())
            {
                if ((decrefno != null) && (decreqtype != null))
                {
                    //UpdateReRequest();
                    objOPPreAuthBAL = new OPPreAuthBAL();
                    string tparesponse = "";
                    string claimstatus = "";
                    DataTable dt = objOPPreAuthBAL.GetPreAuthResponseAmount(decrefno.ToString());
                    if (dt.Rows.Count > 0)
                    {
                        DataRow row = dt.Rows[0];
                        tparesponse = row["tparesponse"].ToString();
                        claimstatus = row["CLAIMSTATUS"].ToString();
                    }
                    if (tparesponse.Length == 0 || claimstatus != "UNSUBMITTED")
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Request has already been processed.');", true);
                    }
                    else
                    {
                        UpdateReRequest();
                    }
                }
                else
                {
                    UpdateToDataBase();
                }
            }
        }
		catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("saveDataByDMO ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("saveDataByDMO ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void Reset1_Click(object sender, EventArgs e)
    {
        string userrole = Convert.ToString(Session["userRole"]);
        if (userrole.ToLower().Contains("coordinator"))
        {

        }
        else if (userrole.ToLower().Contains("preauth"))
        {
            //TxtPackage.Text = "";
            //TxtSelrate.Value = "";
            //TxtHidRebind.Value = "";
            //TxtHisMandatory.Value = "";
        }
    }

    protected void BtnPrev_Click(object sender, EventArgs e)
    {

        string cardno = txtFamilyCardNo.Text.Trim();
        string tpaid = TxtTPAID.Text.Trim();
        string tpacode = DdlProvider.SelectedItem.Value;
        if (PreviousClaimsValidation())
        {
            //a_ViewClaims.HRef = "~/Payer/PayerMemberPreauthClaimData.aspx?cardno=" + cardno + "&membid=" + tpaid;
            Response.Redirect(QueryStringModule.Encrypt("~/Payer/PayerMemberPreauthClaimData.aspx?cardno=" + cardno + "&membid=" + tpaid + "&tpacode=" + tpacode));
        }
    }

    #endregion

    #region PRIVATE METHODS

    private void GetAffiliatedProvider()
    {
        DataTable AffInsDT = null;
        DataTable getAffTPAdT = null;
        objNewEntityBAL = new NewEntityBAL();
        string TPACodeY = "";
        try
        {
            string entitycode = Convert.ToString(Session["entitycode"]);
            string keyEntityCodeCahe = entitycode + "_DC_AFF";
            if (Cache[keyEntityCodeCahe] == null)
            {
                getAffTPAdT = objNewEntityBAL.getaffTPA(entitycode);
                Cache.Insert(keyEntityCodeCahe, getAffTPAdT, null, DateTime.MaxValue, TimeSpan.FromMinutes(30));
            }
            getAffTPAdT = new DataTable();
            getAffTPAdT = (DataTable)Cache[keyEntityCodeCahe];
            DdlProvider.DataSource = getAffTPAdT;
            DdlProvider.DataTextField = Convert.ToString(getAffTPAdT.Columns[1]);
            DdlProvider.DataValueField = Convert.ToString(getAffTPAdT.Columns[0]);
            DdlProvider.DataBind();
            DdlProvider.Items.Insert(0, "Select TPA");
            DdlProvider.Items[0].Value = "0";

            if (DdlProvider.Items.Count < 3)
            {
                DdlProvider.ClearSelection();
                DdlProvider.Enabled = false;
                DdlProvider.SelectedIndex = 1;
                FillRereralDetails(DdlProvider.SelectedItem.Value);
            }            

            fillZone();

            if (decTPACodeY != null)
            {
                TPACodeY = Convert.ToString(decTPACodeY);

                if (DdlProvider.Items.FindByValue(TPACodeY) != null)
                {
                    DdlProvider.ClearSelection();
                    DdlProvider.Items.FindByValue(TPACodeY).Selected = true;
                    DdlProvider.Enabled = false;
                    fillZone();
                }
            }
            else
            {
                TPACodeY = DdlProvider.SelectedItem.Value.ToString();
            }

            AffInsDT = new DataTable();
            if (TPACodeY.Length > 2)
            {
                string cachekey = TPACodeY + "EnablePayerInsuranceAff";

                if (Cache[cachekey] == null)
                {
                    objNewEntityBAL.GetPayerInsuranceAff(TPACodeY);
                }
                string cardtypeenable = Convert.ToString(Cache[cachekey]);
                if (cardtypeenable == "Y")
                {
                    cachekey = TPACodeY + "_PayerInsuranceAff";
                    if (Cache[cachekey] == null)
                    {
                        objNewEntityBAL.GetPayerInsuranceAff(TPACodeY);
                    }

                    AffInsDT = (DataTable)Cache[cachekey];
                }
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("GetAffiliatedProvider ->  " + Convert.ToString(Session["userid"]) + " " + Convert.ToString(Session["entitycode"]) + " " + TxtTPAID.Text.Trim() + "  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("GetAffiliatedProvider ->  " + Convert.ToString(Session["userid"]) + " " + Convert.ToString(Session["entitycode"]) + " " + TxtTPAID.Text.Trim() + "  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
        finally
        {
            if (getAffTPAdT != null) getAffTPAdT.Dispose();
            if (AffInsDT != null) AffInsDT.Dispose();
            objNewEntityBAL = null;
        }
    }

    private void fillZone()
    {
        ZoneBAL objZoneBAL = new ZoneBAL();
        DataTable zonedt = null;
        objMasterVillageBAL = new MasterVillageBAL();
        objMasterCardBAL = new MasterCardBAL();
        objFamilyMasterBAL = new FamilyMasterBAL();
        try
        {
            DDLtpaZone.Items.Clear();
            //Session["providercode"] = DdlProvider.SelectedValue;
            string payercode = DdlProvider.SelectedValue;
            //string payercode = "DEMOTPA";       //remove
            //FillRereralDetails(payercode);        //remove
            if (Cache["AffZone"] == null)
            {
                objZoneBAL.GetAffZone();
            }
            zonedt = new DataTable();
            zonedt = (DataTable)Cache["AffZone"];
            bool zoneflag = false;
            int i = 0;
            DDLtpaZone.Items.Insert(i, "Select Payer Zone");
            DDLtpaZone.Items[i].Value = "0";

            foreach (DataRow row in zonedt.Rows)
            {
                if (row["PAYERCODE"].ToString().Equals(payercode))
                {
                    zoneflag = true;
                    string[] Zonename = row["ZONENAME"].ToString().Split('|');
                    for (i = 0; i < Zonename.Length; i++)
                    {
                        DDLtpaZone.Items.Insert(i + 1, Zonename[i]);
                        DDLtpaZone.Items[i + 1].Value = Zonename[i];
                    }
                    break;
                }
            }
            if (!zoneflag)
            {
                if (Application["TPAZONE"] == null)
                {
                    Application["TPAZONE"] = objZoneBAL.GetTPAZone();
                }
                zonedt = (DataTable)Application["TPAZONE"];
                DDLtpaZone.DataSource = zonedt;
                DDLtpaZone.DataTextField = Convert.ToString(zonedt.Columns[0]);
                DDLtpaZone.DataValueField = Convert.ToString(zonedt.Columns[0]);
                DDLtpaZone.DataBind();
                DDLtpaZone.Items.Insert(0, "Select Payer Zone");
                DDLtpaZone.Items[0].Value = "0";
            }

            string entitycode = payercode;
            string cachekey = entitycode + "EnablePayerVillage";
            DataTable dt = new DataTable();
            if (Cache[cachekey] == null)
            {
                objMasterVillageBAL.GetPayerVillage(entitycode);
            }
            string villageenable = Convert.ToString(Cache[cachekey]);
            if (villageenable == "Y")
            {
                TR_Village_lable.Visible = true;
            }
            else
            {
                // TxtVillage.Visible = false;
                // TR_Village.Visible = false;
                //TR_Village_lable.Visible = false;
                //TdCity.Visible = false;
                //TdVillage.Visible = false;
            }

            bool flag = false;

            cachekey = entitycode + "EnablePayerCardType";
            if (Cache[cachekey] == null)
            {
                objMasterCardBAL.GetCardType(entitycode);
            }
            string cardtypeenable = Convert.ToString(Cache[cachekey]);
            if (cardtypeenable == "Y")
            {

                lblcarctype.Visible = true;
                ddlFamilyCardType.Items.Clear();
                ddlFamilyCardType.Visible = true;
                //trFamilyCardVillageTalukLabels.Visible = true;
                //trFamilyCardVillageTalukValues.Visible = true;
                flag = true;
                cachekey = entitycode + "_PayerCardType";
                if (Cache[cachekey] == null)
                {
                    objMasterCardBAL.GetCardType(entitycode);
                }
                dt = (DataTable)Cache[cachekey];
                ddlFamilyCardType.DataSource = dt;
                ddlFamilyCardType.DataTextField = Convert.ToString(dt.Columns[1]);
                ddlFamilyCardType.DataValueField = Convert.ToString(dt.Columns[0]);
                ddlFamilyCardType.DataBind();
                ddlFamilyCardType.Items.Insert(0, "Select CardType");
                ddlFamilyCardType.Items[0].Value = "0";
            }
            else
            {
                lblcarctype.Visible = false;
                ddlFamilyCardType.Visible = false;
            }

            cachekey = entitycode + "EnablePayerFamilyType";
            if (Cache[cachekey] == null)
            {
                objFamilyMasterBAL.GetFamilyType(entitycode);
            }
            cardtypeenable = Convert.ToString(Cache[cachekey]);
            if (cardtypeenable == "Y")
            {

                TR_family.Visible = true;
                ddlFamilyType.Items.Clear();
                ddlFamilyType.Visible = true;
                //trFamilyCardVillageTalukLabels.Visible = true;
                //trFamilyCardVillageTalukValues.Visible = true;
                flag = true;
                cachekey = entitycode + "_PayerFamilyType";
                if (Cache[cachekey] == null)
                {
                    objFamilyMasterBAL.GetFamilyType(entitycode);
                }
                dt = (DataTable)Cache[cachekey];
                ddlFamilyType.DataSource = dt;
                ddlFamilyType.DataTextField = Convert.ToString(dt.Columns[1]);
                ddlFamilyType.DataValueField = Convert.ToString(dt.Columns[0]);
                ddlFamilyType.DataBind();

                ddlFamilyType.Items.Insert(0, "Select Family Type");
                ddlFamilyType.Items[0].Value = "0";
            }
            else
            {
                TR_family.Visible = false;
                ddlFamilyType.Visible = false;
            }

            if (flag == false)
            {
                //trFamilyCardVillageTalukLabels.Visible = false;
                //trFamilyCardVillageTalukValues.Visible = false;
            }

        }
        finally
        {
            objFamilyMasterBAL = null;
            objMasterCardBAL = null;
            objMasterVillageBAL = null;
            if (zonedt != null)
            {
                zonedt.Dispose();
            }
            objZoneBAL = null;
        }
    }

    private string FillInsuranceCompanyCode(string instext)
    {
        objOPPreAuthBAL = new OPPreAuthBAL();
        string inscode = "";
        try
        {
            //inscode = objOPPreAuthBAL.getinscode(instext);
            inscode = objOPPreAuthBAL.FillInsuranceCompanyCode(instext);
        }
        finally
        {

        }
        return inscode;
    }

    private void FillDraftDetails(string refno)
    {
        OPEmergencyPreauthDraftBAL objEmergencyPreauthDraftBAL = new OPEmergencyPreauthDraftBAL();
        objOPPreAuthBAL = new OPPreAuthBAL();
        objMasterCardBAL = new MasterCardBAL();
        DataTable dt = new DataTable();
        ImageButton1.Visible = false;
        btnSrchCardNo.Visible = false;
        try
        {
            string entitytype = Convert.ToString(Session["entitytype"]);
            string providercode = Convert.ToString(Session["entitycode"]);
            string userrole = Convert.ToString(Session["userRole"]);
            string draftstatus = string.Empty;
            if (Request.QueryString["DraftStatus"] != null)
            {
                draftstatus = QueryStringModule.DecryptParam("DraftStatus", Request.QueryString["DraftStatus"]);
            }
            if (draftstatus.Equals("EMERGENCY"))
            {
                dt = objEmergencyPreauthDraftBAL.FillPayerCoordDraftDetails(refno, providercode);
            }
            else
            {
                dt = objOPPreAuthBAL.FillDraftDetails(refno, providercode, entitytype);
            }
            
            if (dt.Rows.Count > 0)
            {
                DataRow drow = dt.Rows[0];
                if (userrole.Contains("PayerCoordinator"))
                {
                    btnSubmit.Text = "Update";
                    btnpreauthsubmit.Visible = false;
                    Reset1.Visible = false;
                }
                else if (userrole.Contains("PreAuthorizer"))
                {
                    btnSubmit.Visible = false;
                    btnpreauthsubmit.Visible = true;
                    Reset1.Visible = true;
                }

                if (!draftstatus.Equals("EMERGENCY"))
                {
                    if (ddlCmchisType.Items.FindByValue(drow["CMCHIS_TYPE"].ToString().Trim()) != null)
                    {
                        ddlCmchisType.ClearSelection();
                        ddlCmchisType.Items.FindByValue(drow["CMCHIS_TYPE"].ToString().Trim()).Selected = true;
                    }
                }

                string TPACodeY = drow["TPA_CODE"].ToString();
                CustomizeLabelText(TPACodeY);
                txtPatientName.Value = drow["PATIENT_NAME"].ToString();
                txtDateOfBirth.Value = drow["DATE_OF_BIRTH1"].ToString();
                txtFamilyHeadName.Value = drow["FAMILY_HEAD_NAME"].ToString();

                //Added by Nithya on 19/11/2014 - enrolmentType
                if (!String.IsNullOrEmpty(drow["enrolmentTypeID"].ToString()))
                {
                    hidEnrolmentType.Value = drow["enrolmentTypeID"].ToString();
                    txtEnrolmentTypeDesc.Value = drow["EnrolementTypeDescDisp"].ToString();
                }
                else
                {
                    hidEnrolmentType.Value = "0";
                    txtEnrolmentTypeDesc.Value = "None";
                }
                //Added by Nithya on 27/12/2018 - pmjay flag
                if (!String.IsNullOrEmpty(drow["PmjayFlagID"].ToString()))
                {
                    hidPmjayFlag.Value = drow["PmjayFlagID"].ToString();
                    lblPmjayFlag.Text = drow["PmjayFlagDescDisp"].ToString();
                }
                else
                {
                    hidPmjayFlag.Value = "0";
                    lblPmjayFlag.Text = "NOT MAPPED";
                }
                //Added by Nithya on 10/01/2018 - Aadhaar Seeding
                lblAadhaarSeeding.Text = drow["AADHAARSEEDING"].ToString() == "Y" ? "Yes" : "No";
                hidAadhaarSeeding.Value = Convert.ToString(drow["AADHAARSEEDING"]).Trim();
                //Added by Karthick Aadhar Card No on 19/01/2015
                //txtAadharCardNo.Text = drow["AADHAR_CARD_NO"].ToString();
                //txtAadharCardNo.Enabled = false;
                ViewState["AADHAR_CARD_NO"] = drow["AADHAR_CARD_NO"].ToString();

                if (ddlGender.Items.FindByValue(drow["GENDER"].ToString().Trim()) != null)
                {
                    ddlGender.ClearSelection();
                    ddlGender.Items.FindByValue(drow["GENDER"].ToString().Trim()).Selected = true;
                }
                GetAffiliatedProvider();
                if (DdlProvider.Items.FindByValue(drow["TPA_CODE"].ToString()) != null)
                {
                    DdlProvider.ClearSelection();
                    DdlProvider.Items.FindByValue(drow["TPA_CODE"].ToString()).Selected = true;
                    fillZone();
                    TxtVillage.Visible = true;
                }
                if (DDLtpaZone.Items.FindByText(drow["PAYER_ZONE"].ToString()) != null)
                {
                    DDLtpaZone.ClearSelection();
                    DDLtpaZone.Items.FindByText(drow["PAYER_ZONE"].ToString()).Selected = true;
                }
                txtFamilyCardNo.Text = drow["FAMILY_CARD_NO"].ToString();
                txtage.Value = drow["AGE"].ToString();
                if (DDlage.Items.FindByValue(drow["AGE_Time"].ToString()) != null)
                {
                    DDlage.ClearSelection();
                    DDlage.Items.FindByValue(drow["AGE_Time"].ToString()).Selected = true;
                }
                ddlRelationWithHead.Items.AddRange(objHelperBAL.GetRelation());
                if (ddlRelationWithHead.Items.FindByText(drow["RELATION_WITH_HEAD"].ToString()) != null)
                {
                    ddlRelationWithHead.ClearSelection();
                    ddlRelationWithHead.Items.FindByText(drow["RELATION_WITH_HEAD"].ToString()).Selected = true;
                }
                txtCardIssueDate.Value = drow["CARD_ISSUE_DATE1"].ToString();
                if (Convert.ToBoolean(drow["IS_CHILD"].ToString()))
                {
                    string ischild = "1";
                    ddlIsChild.ClearSelection();
                    ddlIsChild.Items.FindByValue(ischild).Selected = true;
                }
                else
                {
                    string ischild = "0";
                    ddlIsChild.ClearSelection();
                    ddlIsChild.Items.FindByValue(ischild).Selected = true;
                }
                txtDateReportingNWH.Value = drow["DATE_REPORTING_NWH1"].ToString();
                txtMobileNo.Value = drow["MOBILE"].ToString();
                TxtCityTB.Text = drow["PATIENT_TALUK"].ToString();
                txtAddress.Value = drow["ADDRESS"].ToString();
                TxtState.Text = drow["PATIENT_STATE"].ToString();
                if (ddlFamilyType.Items.FindByText(drow["FAMILY_TYPE"].ToString()) != null)
                {
                    ddlFamilyType.ClearSelection();
                    ddlFamilyType.Items.FindByText(drow["FAMILY_TYPE"].ToString()).Selected = true;
                }
                if (ddlFamilyCardType.Items.FindByText(drow["FAMILY_CARD_TYPE"].ToString()) != null)
                {
                    ddlFamilyCardType.ClearSelection();
                    ddlFamilyCardType.Items.FindByText(drow["FAMILY_CARD_TYPE"].ToString()).Selected = true;
                }
                txtPatientIPNo.Value = drow["PATIENT_IP_NO"].ToString();
                ddlMaritalStatus.Items.AddRange(objHelperBAL.GetMaritalStatus());
                if (ddlMaritalStatus.Items.FindByText(drow["MARITAL_STATUS"].ToString()) != null)
                {
                    ddlMaritalStatus.ClearSelection();
                    ddlMaritalStatus.Items.FindByText(drow["MARITAL_STATUS"].ToString()).Selected = true;
                }
                ddlmastercast.Items.AddRange(objHelperBAL.GetCaste());
                if (ddlmastercast.Items.FindByText(drow["CASTE"].ToString()) != null)
                {
                    ddlmastercast.ClearSelection();
                    ddlmastercast.Items.FindByText(drow["CASTE"].ToString()).Selected = true;
                }
                txtMail.Value = drow["EMAIL"].ToString();
                TxtVillage.Text = drow["PATIENT_VILLAGE"].ToString();
                TxtDistrict.Text = drow["PATIENT_DISTRICT"].ToString();
                TxtCountryTB.Text = drow["PATIENT_COUNTRY"].ToString();
                TxtPostalCodeTB.Text = drow["PINCODE"].ToString();
                txtInsurComp.Text = drow["ENTITYNAME"].ToString();
                HidInsCode.Value = drow["INSURANCE_COMP_CODE"].ToString();
                FillRereralDetails(DdlProvider.SelectedItem.Value);
                try
                {
                    if (ddlReferrer.Items.FindByText(drow["REFERAL_TYPE"].ToString()) != null)
                    {
                        ddlReferrer.ClearSelection();
                        ddlReferrer.Items.FindByText(drow["REFERAL_TYPE"].ToString()).Selected = true;
                    }
                }
                catch (Exception)
                {
                    if (ddlReferrer.Items.FindByValue(drow["REFERAL_TYPE"].ToString()) != null)
                    {
                        ddlReferrer.ClearSelection();
                        ddlReferrer.Items.FindByValue(drow["REFERAL_TYPE"].ToString()).Selected = true;
                    }
                }

                TxtHospCode1.Value = drow["REF_HOSPCODE"].ToString();
                txtempdiagnocenter.Text = drow["REF_HOSPNAME"].ToString(); //objOPPreAuthBAL.GetHospitalName(TxtHospCode1.Value.Trim());
                txtlocation.Value = drow["REF_HOSPCODE_LOC"].ToString();
                txtdoagnocenteradd.Value = drow["REF_HOSPCODE_ADD"].ToString();
                txtcontactno.Value = drow["REF_HOSPCODE_PHNO"].ToString();
                txtrefdoctor.Value = drow["REF_DOCTOR"].ToString();
                txtrefdoctorname.Value = drow["DOCTORREGNO"].ToString();

                txtreferaldate.Value = drow["DATE_OF_REFERAL1"].ToString();
                TxtReferalId.Text = drow["REFERAL_ID"].ToString();
                txtReferrerRemarks.Text = drow["REFERRER_REMARKS"].ToString();
                TxtTPAID.Text = drow["PR_TPAID"].ToString();
                if (drow["UPLOAD_FILE1"].ToString().Length > 3)
                {
                    LBFile1.Text = drow["UPLOAD_FILE1"].ToString();
                    LBFile1.Visible = true;
                    txtUploadFilesRemarks1.Text = drow["UPLOAD_FILE1_REMARKS"].ToString();
                }
                if (drow["UPLOAD_FILE2"].ToString().Length > 3)
                {
                    LBFile2.Text = drow["UPLOAD_FILE2"].ToString();
                    LBFile2.Visible = true;
                    txtUploadFilesRemarks2.Text = drow["UPLOAD_FILE2_REMARKS"].ToString();
                }
            }
        }
        finally
        {
            if (dt != null)
                dt.Dispose();
        }
    }

    private void CustomizeLabelText(string TPACodeY)
    {
        try
        {
            objWebFormMasterBAL = new WebFormMasterBAL();
            objLabelTextMasterBAL = new LabelTextMasterBAL();
            string formid = objWebFormMasterBAL.GetFormID("OP_PreAuthRequest.aspx", "OP_CGHS/");
            if (formid.Length > 3)
            {
                string cachkey = "LabelText_" + formid + "_" + TPACodeY;
                if (HttpRuntime.Cache[cachkey] == null)
                {
                    objLabelTextMasterBAL.GetLabelTextCache(formid, TPACodeY);
                }
                DataTable dt = (DataTable)HttpRuntime.Cache[cachkey];
                if (dt.Rows.Count > 0)
                {

                    foreach (Control ctrl in this.Page.Controls)
                    {
                        if (ctrl is HtmlForm)
                        {
                            foreach (Control ctrl1 in ctrl.Controls)
                            {
                                if (ctrl1 is Label)
                                {
                                    DataRow[] dr = dt.Select(" WEBCONTROLID = '" + ctrl1.ID + "'");
                                    if (dr.Length > 0)
                                    {
                                        DataRow row = dr[0];
                                        ((Label)(ctrl1)).Text = Convert.ToString(row["CONTROLIDTEXT"]);
                                    }
                                }
                                else if (ctrl1 is HtmlTableRow)
                                {
                                    foreach (Control ctrl2 in ctrl1.Controls)
                                    {
                                        if (ctrl2 is HtmlTableCell)
                                        {
                                            foreach (Control ctrl3 in ctrl2.Controls)
                                            {
                                                if (ctrl3 is Label)
                                                {
                                                    DataRow[] dr = dt.Select(" WEBCONTROLID = '" + ctrl3.ID + "'");
                                                    if (dr.Length > 0)
                                                    {
                                                        DataRow row = dr[0];
                                                        ((Label)(ctrl3)).Text = Convert.ToString(row["CONTROLIDTEXT"]);
                                                    }
                                                }
                                            }
                                        }
                                    }

                                }
                                else if (ctrl1 is UpdatePanel)
                                {
                                    foreach (Control ctrl2 in ctrl1.Controls)
                                    {
                                        if (ctrl2 is Control)
                                        {
                                            foreach (Control ctrl3 in ctrl2.Controls)
                                            {
                                                if (ctrl3 is HtmlTableRow)
                                                {
                                                    foreach (Control ctrl4 in ctrl3.Controls)
                                                    {
                                                        if (ctrl4 is HtmlTableCell)
                                                        {
                                                            foreach (Control ctrl5 in ctrl4.Controls)
                                                            {
                                                                if (ctrl5 is Label)
                                                                {
                                                                    DataRow[] dr = dt.Select(" WEBCONTROLID = '" + ctrl5.ID + "'");
                                                                    if (dr.Length > 0)
                                                                    {
                                                                        DataRow row = dr[0];
                                                                        ((Label)(ctrl5)).Text = Convert.ToString(row["CONTROLIDTEXT"]);
                                                                    }
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }

                                }
                            }

                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("CustomizeLabelText ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }

    }

    private void FillRereralDetails(string entitycode)
    {
        DataTable dt = null;

        try
        {
            objReferralTypeMasterBAL = new ReferralTypeMasterBAL();
            dt = new DataTable();
            //entitycode = DdlProvider.SelectedItem.Value.ToString();
            dt = objReferralTypeMasterBAL.FillReferralTypeDetails(entitycode);
            ddlReferrer.DataSource = dt;

            ddlReferrer.DataValueField = dt.Columns[0].ToString();
            ddlReferrer.DataTextField = dt.Columns[1].ToString();
            ddlReferrer.DataBind();

            ddlReferrer.Items.Insert(0, "Select Referrer Type");

            ddlReferrer.Items[0].Value = "Select Referrer Type";

        }
        finally
        {
            if (dt != null) dt.Dispose();
            objReferralTypeMasterBAL = null;
        }
    }

    private void ClearFields()
    {
        //TxtTPAID.Text = "";
        //txtFamilyCardNo.Text = "";
        DdlProvider.SelectedIndex = 0;
        DDLtpaZone.SelectedIndex = 0;
        //ddlFamilyCardType.SelectedIndex = 0;
        //ddlFamilyType.SelectedIndex = 0;
        txtFamilyHeadName.Value = "";
        ddlRelationWithHead.SelectedIndex = 0;
        txtPatientName.Value = "";
        lblTamilName.Text = "";
        ddlmastercast.SelectedIndex = 0;
        txtDateOfBirth.Value = "";
        txtage.Value = "";
        DDlage.SelectedIndex = 0;
        ddlGender.SelectedIndex = 0;
        ddlMaritalStatus.SelectedIndex = 0;
        ddlIsChild.SelectedIndex = 0;
        TxtVillage.Text = "";
        TxtCityTB.Text = "";
        TxtDistrict.Text = "";
        TxtPostalCodeTB.Text = "";
        TxtState.Text = "";
        TxtCountryTB.Text = "";
        txtAddress.Value = "";
        txtMobileNo.Value = "";
        txtMail.Value = "";
        txtCardIssueDate.Value = "";
        txtInsurComp.Text = "";
        txtDateReportingNWH.Value = "";
        txtPatientIPNo.Value = "";
        ddlReferrer.SelectedIndex = 0;
        txtreferaldate.Value = "";
        TxtReferalId.Text = "";
        txtReferrerRemarks.Text = "";

    }

    private bool FinalValidation()
    {
        if (ddlCmchisType.SelectedIndex == 0)
        {
            lblMessage.Text = "Please Select CMCHIS/NON CMCHIS";
            return false;
        }
        if (ddlCmchisType.SelectedItem.Value == "CMCHIS")
        {
            if (TxtTPAID.Text.Trim().Length > 3 && !(TxtTPAID.Text.Trim().StartsWith("01")))
            {
                lblMessage.Text = "URN No should starts with 01 for CMCHIS Beneficiaries.";
                return false;
            }
        }
        if (ddlCmchisType.SelectedItem.Value == "NON CMCHIS")
        {
            if (TxtTPAID.Text.Trim().Length > 3 && !(TxtTPAID.Text.Trim().StartsWith("04") || TxtTPAID.Text.Trim().StartsWith("05") || TxtTPAID.Text.Trim().StartsWith("06")))
            {
                lblMessage.Text = "URN No should starts with 04 (or) 05 (or) 06 for NON CMCHIS Beneficiaries.";
                return false;
            }
        }

        long num;
        if (TxtTPAID.Text.Trim().Length < 3)
        {
            lblMessage.Text = "Please Enter URN No.";
            return false;
        }
        if (TxtTPAID.Text.Trim().Length != 22 && TxtTPAID.Text.Trim().Length > 0)
        {
            lblMessage.Text = "Please Enter URN No (22 chr.).";
            return false;
        }
        if (!objHelperBAL.checkNumeric(TxtTPAID.Text.Trim()))
        {
            lblMessage.Text = "Please Enter the URN No in Numbers.";
            return false;
        }
        if (txtFamilyCardNo.Text.Trim().Length < 3)
        {
            lblMessage.Text = "Please Enter Family Card No.";
            return false;
        }
        if (txtFamilyCardNo.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtFamilyCardNo.Text.Trim()))
        {
            lblMessage.Text = specialCharError + " in Ration Card No./Family Card No.";
            return false;
        }
        if (DdlProvider.SelectedIndex == 0)
        {
            lblMessage.Text = "Please Select Tpa/Payer.";
            return false;
        }
        if (!String.IsNullOrEmpty(Request.Form["txtAadharCardNo"]) && IsNumeric(Request.Form["txtAadharCardNo"].ToString()) == false)
        {
            lblMessage.Text = "Please Enter Aadhar CardNo in Numbers.";
            return false;
        }
        if (!String.IsNullOrEmpty(Request.Form["txtAadharCardNo"]) && Request.Form["txtAadharCardNo"].ToString().Length != 12 && Request.Form["txtAadharCardNo"].ToString().Length > 0)
        {
            lblMessage.Text = "Please Enter 12 digit Aadhar CardNo.";
            return false;
        }
        if (ddlFamilyCardType.SelectedIndex == 0)
        {
            lblMessage.Text = "Please Select Card Type.";
            return false;
        }
        if (txtEnrolmentTypeDesc.Value.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtEnrolmentTypeDesc.Value))
        {
            lblMessage.Text = specialCharError + " in Enrolled Type .";
            return false;
        }
        if (DDLtpaZone.SelectedIndex == 0)
        {
            lblMessage.Text = "Please Select Payer Zone.";
            return false;
        }
        if (txtFamilyHeadName.Value.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtFamilyHeadName.Value))
        {
            lblMessage.Text = specialCharError + " in Family Head Name.";
	    txtFamilyHeadName.Disabled = false;
            return false;
        }
        if (txtPatientName.Value.Trim().Length < 3)
        {
            lblMessage.Text = "Please Enter the Patient Name.";
            return false;
        }
        if (!objHelperBAL.checkSpecialChar(txtPatientName.Value))
        {
            lblMessage.Text = specialCharError + " in Patient Name.";
            return false;
        }
        if (ddlmastercast.SelectedIndex == 0)
        {
            lblMessage.Text = "Please Select Member Caste/Category.";
            return false;
        }

        if (txtDateOfBirth.Value.Trim().Length != 10 && txtage.Value.Trim().Length < 1)
        {
            lblMessage.Text = "Please Enter Date Of Birth(DD/MM/YYYY) or Age(in num).";
            return false;
        }
        if (txtDateOfBirth.Value.Length == 10 && !objHelperBAL.checkDate(txtDateOfBirth.Value.Trim()))
        {
            lblMessage.Text = "DOB format is wrong.";
            return false;
        }
        num = 0;
        if (txtage.Value.Trim().Length > 0 && !Int64.TryParse(txtage.Value.Trim(), out num))
        {
            lblMessage.Text = "Please Enter Age In Number.";
            return false;
        }
        if (txtage.Value.Length > 0 && DDlage.SelectedIndex == 0)
        {
            lblMessage.Text = "Please Select Age (years/months/days).";
            return false;
        }
        if (txtage.Value.Length == 0 && DDlage.SelectedIndex > 0 || num == 0 && DDlage.SelectedIndex > 0)
        {
            lblMessage.Text = "Please Enter the Age.";
            return false;
        }
        if (ddlGender.SelectedIndex == 0)
        {
            lblMessage.Text = "Please Select Gender.";
            return false;
        }
        if (TxtVillage.Text.Trim().Length > 0)
        {
            string[] blacklist = new string[] { "'", "--", ";", "<", "/>", "/*", "*/" };
            for (int i = 0; i < blacklist.Length; i++)
            {
                if (TxtVillage.Text.Trim().Contains(blacklist[i].ToString()))
                {
                    lblMessage.Text = "Please Enter characters only in Village.";
                    return false;
                }
            }
        }
        if (TxtCityTB.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TxtCityTB.Text))
        {
            lblMessage.Text = "Please Enter characters only in City.";
            return false;
        }
        if (TxtDistrict.Text.Trim().Length > 0 && !objHelperBAL.checkCharWithSpace(TxtDistrict.Text))
        {
            lblMessage.Text = "Please Enter characters only in District.";
            return false;
        }
        if (TxtPostalCodeTB.Text.Trim().Length < 6)
        {
            lblMessage.Text = "Please Enter 6 Digit Postal Code.";
            return false;
        }
        if (TxtPostalCodeTB.Text.Trim().Length > 0 && TxtPostalCodeTB.Text.Trim().Length < 6)
        {
            lblMessage.Text = "Please Enter 6 Digit Postal Code in Numbers.";
            return false;
        }
        if (TxtPostalCodeTB.Text.Trim().Length == 6 && !objHelperBAL.checkNumeric(TxtPostalCodeTB.Text.Trim()))
        {
            lblMessage.Text = "Please Enter Valid Postal Code [ in Numbers ].";
            return false;
        }
        if (TxtState.Text.Trim().Length > 0 && !objHelperBAL.checkCharWithSpace(TxtState.Text))
        {
            lblMessage.Text = "Please Enter characters only in State.";
            return false;
        }
        if (TxtCountryTB.Text.Trim().Length > 0 && !objHelperBAL.checkCharWithSpace(TxtCountryTB.Text))
        {
            lblMessage.Text = "Please Enter characters only in Country.";
            return false;
        }
        if (txtAddress.Value.Trim().Length < 3)
        {
            lblMessage.Text = "Please Enter the Address.";
            return false;
        }
        if (txtAddress.Value.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtAddress.Value))
        {
            lblMessage.Text = specialCharError + " in Address.";
            return false;
        }
        if (txtMobileNo.Value.Trim().Length < 10)
        {
            lblMessage.Text = "Please Enter 10 Digit Mobile Number.";
            return false;
        }
        if (txtMobileNo.Value.Trim().Length > 0 && txtMobileNo.Value.Trim().Length < 10)
        {
            lblMessage.Text = "Please Enter Valid 10 Digit Mobile Number.";
            return false;
        }
        if (txtMobileNo.Value.Trim().Length == 10 && !objHelperBAL.checkNumeric(txtMobileNo.Value.Trim()))
        {
            lblMessage.Text = "Please Enter Valid Member Mobile No [ in Numbers ].";
            return false;
        }        
        if (txtMail.Value.Trim().Length > 0 && !objHelperBAL.IsEmail(txtMail.Value.Trim()))
        {
            lblMessage.Text = "Please Enter Valid Email id.";
            return false;
        }
        if (txtMail.Value.Trim().Length > 0 && objHelperBAL.CheckBlackList(txtMail.Value.Trim()))
        {
            lblMessage.Text = specialCharError + " in Email id.";
            return false;
        }
        if (txtCardIssueDate.Value.Length > 0 && !objHelperBAL.checkDate(txtCardIssueDate.Value.Trim()))
        {
            lblMessage.Text = "Card Issue Date format is wrong.";
            return false;
        }
        if (txtInsurComp.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtInsurComp.Text.Trim()))
        {
            lblMessage.Text = specialCharError + " in Insurance Company.";
            return false;
        }
        if (txtDateReportingNWH.Value.Length > 0 && !objHelperBAL.checkDate(txtDateReportingNWH.Value.Trim()))
        {
            lblMessage.Text = "Reporting Date format is wrong.";
            return false;
        }
        if (txtPatientIPNo.Value.Trim().Length < 3)
        {
            lblMessage.Text = "Please Enter the Patient DC No.";
            return false;
        }
        if (txtPatientIPNo.Value.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtPatientIPNo.Value.Trim()))
        {
            lblMessage.Text = specialCharError + " in Patient DC No.";
            return false;
        }
        else if (ddlReferrer.SelectedIndex < 1)
        {
            lblMessage.Text = "Please Select Referrer Type.";
            return false;
        }
        //else if (txtempdiagnocenter.Text == "Enter Referred Hospital" || TxtHospCode1.Value.Length < 3)
        //{
        //    lblMessage.Text = "Please Enter Referred Hospital !!";
        //    return false;
        //}
        if (txtreferaldate.Value.Length > 0 && !objHelperBAL.checkDate(txtreferaldate.Value.Trim()))
        {
            lblMessage.Text = "Date of Referal Date format is wrong.";
            return false;
        }
        if (txtempdiagnocenter.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtempdiagnocenter.Text.Trim()))
        {
            lblMessage.Text = specialCharError + " in Referred Hospital.";
            return false;
        }
        if (txtlocation.Value.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtlocation.Value.Trim()))
        {
            lblMessage.Text = specialCharError + " in Location.";
            return false;
        }
        if (txtdoagnocenteradd.Value.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtdoagnocenteradd.Value.Trim()))
        {
            lblMessage.Text = specialCharError + " in Hospital Address.";
            return false;
        }
        if (txtcontactno.Value.Trim().Length < 3)
        {
            lblMessage.Text = "Please Enter the Referr Contact / Mobile No.";
            return false;
        }
        if (txtcontactno.Value.Trim().Length > 0 && txtcontactno.Value.Trim().Length < 10)
        {
            lblMessage.Text = "Please Enter Valid 10 Digit Referr Contact / Mobile No.";
            return false;
        }
        if (txtcontactno.Value.Trim().Length == 10 && !objHelperBAL.checkNumeric(txtcontactno.Value.Trim()))
        {
            lblMessage.Text = "Please Enter Valid Member Referr Contact / Mobile No [ in Numbers ].";
            return false;
        }
        //if (txtcontactno.Value.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtcontactno.Value.Trim()))
        //{
        //    lblMessage.Text = specialCharError + " in Contact No.";
        //    return false;
        //}
        if (txtrefdoctor.Value.Length<3)
        {
            lblMessage.Text = "Please Enter Referred Doctor.";
            return false;
        }
        if (txtrefdoctor.Value.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtrefdoctor.Value.Trim()))
        {
            lblMessage.Text = specialCharError + " in Referred Doctor.";
            return false;
        }
        if (txtrefdoctorname.Value.Length < 3)
        {
            lblMessage.Text = "Please Enter Referred Doctor's Registration Number";
            return false;
        }
        if (txtrefdoctorname.Value.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtrefdoctorname.Value.Trim()))
        {
            lblMessage.Text = specialCharError + " in Referred Doctor's Registration Number.";
            return false;
        }
        if (TxtReferalId.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TxtReferalId.Text.Trim()))
        {
            lblMessage.Text = specialCharError + " in Referal ID.";
            return false;
        }
        if (txtReferrerRemarks.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtReferrerRemarks.Text.Trim()))
        {
            lblMessage.Text = specialCharError + " in Referal Remarks.";
            return false;
        }
        if (txtUploadFilesRemarks1.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtUploadFilesRemarks1.Text.Trim()))
        {
            lblMessage.Text = specialCharError + " in Upload Remarks 1.";
            return false;
        }
        if (txtUploadFilesRemarks2.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtUploadFilesRemarks2.Text.Trim()))
        {
            lblMessage.Text = specialCharError + " in Upload Remarks 2.";
            return false;
        }
        //Added by karthi on 28/04/2014 - upload  files
        FileUpload[] uploadfileControls = { fupUploadFiles1, fupUploadFiles2, File1, File2, File3, File4, File5, File6, File7, File8 };
        string chkname = "";
        string refno = string.Empty;
        if (decrefno != null)
        {
            refno = decrefno.ToString().Trim();
        }
        // added by karthi 25/06/2015
        if (fupUploadFiles1.PostedFile.FileName == "" && fupUploadFiles2.PostedFile.FileName == "" && LBFile1.Text.ToString() == "" && LBFile2.Text.ToString() == "")
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Upload File(s).');", true);
            return false;
        }
        for (int i = 0; i < 10; i++)
        {
            if (uploadfileControls[i].PostedFile != null)
            {
                chkname = System.IO.Path.GetFileName(uploadfileControls[i].PostedFile.FileName);
                if (chkname != "")
                {
                    for (int k = 0; k < 10; k++)
                    {
                        if (i != k && uploadfileControls[k].PostedFile != null)
                        {
                            if (uploadfileControls[i].PostedFile.FileName.ToLower().Equals(uploadfileControls[k].PostedFile.FileName.ToLower()))
                            {
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The fileName " + uploadfileControls[k].PostedFile.FileName + " contains dupliacte....');", true);
                                return false;
                            }
                        }
                    }
                    if (uploadfileControls[i].PostedFile.FileName.Length > upload_filelength)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The fileName " + uploadfileControls[i].PostedFile.FileName + " length should be less than or equal to " + upload_filelength + ". Please rename and upload....');", true);
                        return false;
                    }
                    // preauth draft
                    if (decreqtype == null && (LBFile1.Text.ToLower().Equals(refno.ToLower() + "_1_" + uploadfileControls[i].PostedFile.FileName.ToLower()) || LBFile2.Text.ToLower().Equals(refno.ToLower() + "_1_" + uploadfileControls[i].PostedFile.FileName.ToLower())))
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The fileName already uploaded....');", true);
                        return false;
                    }
                    if ((uploadfileControls[i].PostedFile.ContentLength > 0) && (uploadfileControls[i].PostedFile.ContentLength < UploadFileMaxSize))
                    {
                        //string fileExt = System.IO.Path.GetExtension(uploadfileControls[i].PostedFile.FileName);
                        if (objUnZipFile.CheckFileExtension(uploadfileControls[i]) == false)
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Only pdf, jpg and jpeg File Format is Allowed.. Please check file " + uploadfileControls[i].PostedFile.FileName + ".');", true);
                            return false;
                        }
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('File cannot be uploaded...Size should be less than " + Uploadinmb + " MB.');", true);
                        return false;
                    }
                }
            }

        }
        //END

        return true;
        
    }
    public static bool IsNumeric(string checkvalue)
    {

        //foreach (char c in checkvalue)
        //{
        //    if (!char.IsDigit(c) && c != '.')
        //    {
        //        return false;
        //    }
        //}

        //return true;

        return System.Text.RegularExpressions.Regex.IsMatch(checkvalue, @"^[0-9]+$");
    }
    private string[] UploadDocuement(FileUpload[] FileUploadDoc, string reffno)
    {
        objMasterTypeBAL = new MasterTypeBAL();
        string mastertypecode = "DCPRE";
        string mastertypeentitycode = "HSPRINT";
        string IsDcPreauthEnable = objMasterTypeBAL.GetMasterTypeDataSet(mastertypecode, mastertypeentitycode);
        string ext = string.Empty;
        string[] ArrFileNames = new string[2];
        string strFilename = string.Empty;
        //int UploadFileMaxSize = Convert.ToInt32(ConfigurationManager.AppSettings["UploadFile_MaxSize"]);
        string SaveLocation ="";
        for (int i = 0; i < FileUploadDoc.Length; i++)
        {
            if (FileUploadDoc[i].HasFile)
            {
                if (IsDcPreauthEnable.Equals("NO"))
                {
                    SaveLocation = fBAL.getUploadPath("OPCLAIMS"); //added by Karthick on 15-12-2014 - file upload download
                }
                else
                {
                    SaveLocation = fBAL.getUploadPath("OPPREAUTH"); //added by Karthick on 15-12-2014 - file upload download
                }
                strFilename = "";
                ext = System.IO.Path.GetExtension(FileUploadDoc[i].PostedFile.FileName);
                strFilename = System.IO.Path.GetFileName(FileUploadDoc[i].PostedFile.FileName);
                strFilename = objUnZipFile.ReplaceSpecialCharacters(strFilename);
                //////if (strFilename.Contains("&"))
                //////{
                //////    strFilename = strFilename.Replace("&", "");
                //////}
                //////if (strFilename.Contains(" "))
                //////{
                //////    strFilename = strFilename.Replace(" ", "");
                //////}
                //////if (strFilename.Contains("'"))
                //////{
                //////    strFilename = strFilename.Replace("'", "");
                //////}
                //////if (strFilename.Contains(";"))
                //////{
                //////    strFilename = strFilename.Replace(";", "");
                //////}
                if (reffno.Length < 3)
                {
                    reffno = hidRefno.Value;
                }

                //hidRefno.Value
                strFilename = reffno + "_1_" + strFilename;
                if (strFilename.Length > 200)
                {
                    strFilename = strFilename.Substring(0, 196);
                    strFilename = strFilename + "...";
                }
                if ((FileUploadDoc[i].PostedFile.ContentLength > 0) && (FileUploadDoc[i].PostedFile.ContentLength < UploadFileMaxSize))
                {
                    SaveLocation = SaveLocation + strFilename;
                    FileUploadDoc[i].PostedFile.SaveAs(SaveLocation);
                    ArrFileNames[i] = strFilename;
                    strFilename = "";
                }
                else
                {
                    ArrFileNames[i] = "";
                }
            }
        }
        return ArrFileNames;
    }

    protected void Download_Click(string filename)
    {
        //objMasterTypeBAL = new MasterTypeBAL();
        //string mastertypecode = "DCPRE";
        //string mastertypeentitycode = "HSPRINT";
        //string IsDcPreauthEnable = objMasterTypeBAL.GetMasterTypeDataSet(mastertypecode, mastertypeentitycode);

        //string fixedpath = "";
        //string fname = "";
        //if (IsDcPreauthEnable.Equals("NO"))
        //{
        //    fname = "OPCLAIMS";
        //}
        //else
        //{
        //    fname = "OPPREAUTH";
        //}

        byte[] returnFile = fBAL.downloadFiles("OPPREAUTH", filename);   //added by Karthick on 15-12-2014 - file upload download
        if (returnFile != null)
        {
            string result = System.Text.Encoding.ASCII.GetString(returnFile);
            if (result.Equals("FileServerDown"))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The server is busy. Please download the file after sometime.');", true);
            }
            else
            {
                Response.Clear();
                Response.AddHeader("Content-Disposition", "attachment; filename=" + filename);
                Response.AddHeader("Content-Length", returnFile.Length.ToString());
                Response.ContentType = "application/octet-stream";
                Response.BinaryWrite(returnFile);
                Response.End();
            }
        }
        else
        {
            //ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('This file does not exist in the Server!!');", true);
            byte[] returnFileC = fBAL.downloadFiles("OPCLAIMS", filename);
            if (returnFileC != null)
            {
                string result = System.Text.Encoding.ASCII.GetString(returnFileC);
                if (result.Equals("FileServerDown"))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The server is busy. Please download the file after sometime.');", true);
                }
                else
                {
                    Response.Clear();
                    Response.AddHeader("Content-Disposition", "attachment; filename=" + filename);
                    Response.AddHeader("Content-Length", returnFileC.Length.ToString());
                    Response.ContentType = "application/octet-stream";
                    Response.BinaryWrite(returnFileC);
                    Response.End();
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.alert('This file does not exist.');", true);
            }
        }
    }

    //public void LoadMembInfo(string policyno)
    public void FillMemberInformation(string policyno)
    {
        objOPPreAuthBAL = new OPPreAuthBAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            //dt = objOPPreAuthBAL.LoadMembInfo(policyno);
            dt = objOPPreAuthBAL.FillMemberInformation(policyno);
            ddlDependents.Visible = true;
            ddlDependents.DataSource = dt;
            ddlDependents.DataTextField = Convert.ToString(dt.Columns["APPLICANTNAME_V"]);
            ddlDependents.DataValueField = Convert.ToString(dt.Columns["MEMBERID"]);
            ddlDependents.DataBind();

            ddlDependents.Items.Insert(0, "Select Patient");
            ddlDependents.Items[0].Value = "0";

            hidEnrolmentType.Value = "0";
            txtEnrolmentTypeDesc.Value = "None";
            hidPmjayFlag.Value = "0";
            lblPmjayFlag.Text = "NOT MAPPED";
            lblAadhaarSeeding.Text = "No";
            hidAadhaarSeeding.Value = "N";
            bool isEnrolmentType = false;

            if (dt.Rows.Count == 0) //not in member portal
            {
                GetAffiliatedProvider();
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('URN No is not Available.');", true);
                isEnrolmentType = true;
                //ModalPopupEnrolmentType.Show();  
                ModalPopupAadhaarSeeding.Show();
            }

            if (dt.Rows.Count > 0)
            {
                LoadMemberPolicyInfo(dt);
                //Added by Nithya on 27/11/2014 - Enrolment Type
                //if (String.IsNullOrEmpty(dt.Rows[0]["enrolmentType"].ToString()) || dt.Rows[0]["enrolmentType"].ToString()=="6")
                //{
                //    isEnrolmentType = true;
                //    ModalPopupEnrolmentType.Show();
                //}
                //Added by Nithya on 10/01/2018 - Aadhaar Seeding
                if (String.IsNullOrEmpty(dt.Rows[0]["AadhaarSeeding"].ToString()) || dt.Rows[0]["AadhaarSeeding"].ToString() == "N")
                {
                    isEnrolmentType = true;
                    ModalPopupAadhaarSeeding.Show();
                }
                else
                {
                    if (String.IsNullOrEmpty(dt.Rows[0]["enrolmentType"].ToString()) || dt.Rows[0]["enrolmentType"].ToString() == "6")
                    {
                        isEnrolmentType = true;
                        ModalPopupEnrolmentType.Show();
                    }
                }
            }            
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("FillMemberInformation ->  " + Convert.ToString(Session["userid"]) + " " + policyno + "  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("FillMemberInformation ->  " + Convert.ToString(Session["userid"]) + " " + policyno + "  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }

    private void LoadMemberPolicyInfo(DataTable dt)
    {
        try
        {
             GetAffiliatedProvider();
            if (DdlProvider.Items.FindByValue(dt.Rows[0]["ENTITYCODE"].ToString().ToUpper()) != null)
            {
                DdlProvider.ClearSelection();
                DdlProvider.Items.FindByValue(dt.Rows[0]["ENTITYCODE"].ToString().ToUpper()).Selected = true;
                DdlProvider.Enabled = false;
            }
            string entitycode = DdlProvider.SelectedItem.Value.ToString();

            FillRereralDetails(entitycode);
            fillZone();
            if (DDLtpaZone.Items.FindByText(dt.Rows[0]["BRANCHZONE"].ToString()) != null)
            {
                DDLtpaZone.ClearSelection();
                DDLtpaZone.Items.FindByText(dt.Rows[0]["BRANCHZONE"].ToString()).Selected = true;
                DDLtpaZone.Enabled = false;
            }
            txtFamilyCardNo.Text = dt.Rows[0]["IDCARD_NO"].ToString();
            TxtTPAID.Text = dt.Rows[0]["POLICYNO"].ToString();

            //Added by Nithya on 19/11/2014 - enrolmentType
            if (!String.IsNullOrEmpty(dt.Rows[0]["enrolmentType"].ToString()))
            {
                hidEnrolmentType.Value = dt.Rows[0]["enrolmentType"].ToString();
                txtEnrolmentTypeDesc.Value = dt.Rows[0]["EnrolementTypeDescDisp"].ToString();
            }
            else
            {
                hidEnrolmentType.Value = "0";
                txtEnrolmentTypeDesc.Value = "None";
            }
            //Added by Nithya on 27/12/2018 - pmjay flag
            if (!String.IsNullOrEmpty(dt.Rows[0]["PmjayFlagID"].ToString()))
            {
                hidPmjayFlag.Value = dt.Rows[0]["PmjayFlagID"].ToString();
                lblPmjayFlag.Text = dt.Rows[0]["PmjayFlagDescDisp"].ToString();
            }
            else
            {
                hidPmjayFlag.Value = "2";
                lblPmjayFlag.Text = "NOT MAPPED";
            }
            //Added by Nithya on 10/01/2018 - Aadhaar Seeding
            lblAadhaarSeeding.Text = dt.Rows[0]["AADHAARSEEDING"].ToString() == "Y" ? "Yes" : "No";
            hidAadhaarSeeding.Value = Convert.ToString(dt.Rows[0]["AADHAARSEEDING"]).Trim();

            txtAddress.Value = dt.Rows[0]["ADDRESS"].ToString();
            if (dt.Rows[0]["ADDRESS1_V"].ToString().Length > 3)
            {
                lblAddressLocal.Visible = true;
                txtAddressLocal.Visible = true;
                txtAddressLocal.Value = dt.Rows[0]["ADDRESS1_V"].ToString();
            }
            TxtState.Text = dt.Rows[0]["STATE"].ToString();
            txtCardIssueDate.Value = dt.Rows[0]["STATE"].ToString();
            TxtCityTB.Text = dt.Rows[0]["CITY"].ToString();
            TxtVillage.Text = dt.Rows[0]["MEMB_VILLAGE"].ToString();
            TxtDistrict.Text = dt.Rows[0]["MEMB_DISTRICT"].ToString();
            TxtCountryTB.Text = dt.Rows[0]["COUNTRY"].ToString();
            TxtPostalCodeTB.Text = dt.Rows[0]["PINCODE"].ToString();
            txtInsurComp.Text = dt.Rows[0]["INSCOMPNAME"].ToString();
            HidInsCode.Value = dt.Rows[0]["INSCOMPCODE"].ToString();
            lblDistrictLocal.Text = dt.Rows[0]["DISTRICT_V"].ToString();
            lblTalukLocal.Text = dt.Rows[0]["TALUK_V"].ToString();
            lblVillageLocal.Text = dt.Rows[0]["VILLAGE_V"].ToString();
            foreach (DataRow dr in dt.Rows)
            {
                //if (dr["RELATION_EMP"].ToString().Equals("Self/Employee"))            
                if (dr["ISPRIMARY"].ToString().Equals("Y"))
                {
                    txtFamilyHeadName.Value = dr["MEMBERNAME"].ToString();
                    break;
                }
            }
            ddlReferrer.ClearSelection();
            ddlReferrer.Items.FindByText("Select Referrer Type").Selected = true;

            lblTamilName.Enabled = false;
            lblDistrictLocal.Enabled = false;
            lblTalukLocal.Enabled = false;
            lblVillageLocal.Enabled = false;
            TxtState.Enabled = false;

            TxtDistrict.Enabled = false;
            ddlGender.Enabled = true;
            TxtTPAID.Enabled = false;
            ddlRelationWithHead.Enabled = true;
            txtFamilyHeadName.Disabled = true;
            int isexist = 0;
            if (!string.IsNullOrEmpty(dt.Rows[0]["isexist"].ToString()))
            {
                isexist = Convert.ToInt32(dt.Rows[0]["isexist"].ToString());
            }
            if (isexist != 1)
            {
                btnSubmit.Visible = false;
            }
            else
            {
                btnSubmit.Visible = true;
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("LoadMemberPolicyInfo ->  " + Convert.ToString(Session["userid"]) + " " + dt.Rows[0]["ENTITYCODE"].ToString() + "  " + TxtTPAID.Text.Trim() + "  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("LoadMemberPolicyInfo ->  " + Convert.ToString(Session["userid"]) + " " + dt.Rows[0]["ENTITYCODE"].ToString() + "  " + TxtTPAID.Text.Trim() + "  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    //private void LoadFamilyCardMembInfo(string familycardno)
    private void FillFamilyCardMemberInformation(string familycardno)
    {
        objOPPreAuthBAL = new OPPreAuthBAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            //dt = objOPPreAuthBAL.LoadFamilyCardMembInfo(familycardno);
            dt = objOPPreAuthBAL.FillFamilyCardMemberInformation(familycardno);
            ddlDependents.Visible = true;
            ddlDependents.DataSource = dt;
            ddlDependents.DataTextField = Convert.ToString(dt.Columns["APPLICANTNAME_V"]);
            ddlDependents.DataValueField = Convert.ToString(dt.Columns["MEMBERID"]);
            ddlDependents.DataBind();

            ddlDependents.Items.Insert(0, "Select Patient");
            ddlDependents.Items[0].Value = "0";

            hidEnrolmentType.Value = "0";
            txtEnrolmentTypeDesc.Value = "None";
            hidPmjayFlag.Value = "0";
            lblPmjayFlag.Text = "NOT MAPPED";
            lblAadhaarSeeding.Text = "No";
            hidAadhaarSeeding.Value = "N";
            bool isEnrolmentType = false;

            if (dt.Rows.Count == 0) //not in member portal
            {
                GetAffiliatedProvider();
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Card No is not Available.');", true);
                isEnrolmentType = true;
                //ModalPopupEnrolmentType.Show();
                ModalPopupAadhaarSeeding.Show();
            }

            if (dt.Rows.Count > 0)
            {
                 int isexist = 0;
                if (!string.IsNullOrEmpty(dt.Rows[0]["isexist"].ToString()))
                {
                    isexist = Convert.ToInt32(dt.Rows[0]["isexist"].ToString());
                }

                //if (isexist == 1)
                //{
                    LoadMemberPolicyInfo(dt);
               // }

                //if (String.IsNullOrEmpty(dt.Rows[0]["enrolmentType"].ToString()) || dt.Rows[0]["enrolmentType"].ToString() == "6")
                //{
                //    isEnrolmentType = true;
                //    ModalPopupEnrolmentType.Show();
                //}
                //Added by Nithya on 10/01/2018 - Aadhaar Seeding
                if (String.IsNullOrEmpty(dt.Rows[0]["AadhaarSeeding"].ToString()) || dt.Rows[0]["AadhaarSeeding"].ToString() == "N")
                {
                    isEnrolmentType = true;
                    ModalPopupAadhaarSeeding.Show();
                }
                else
                {
                    if (String.IsNullOrEmpty(dt.Rows[0]["enrolmentType"].ToString()) || dt.Rows[0]["enrolmentType"].ToString() == "6")
                    {
                        isEnrolmentType = true;
                        ModalPopupEnrolmentType.Show();
                    }
                }
            }            
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }

    private void LoadDetails()
    {
        objHelperBAL = new HelperBAL();
        objOPPreAuthBAL = new OPPreAuthBAL();
        string Memberid = "";
        string PolicyNo = "";
        DataTable dt = new DataTable();
        if (ddlDependents.SelectedIndex > 0)
        {
            Memberid = ddlDependents.SelectedItem.Value.ToString().Trim();
            PolicyNo = hdnCardNo.Value.ToString().Trim();
            dt = objOPPreAuthBAL.FillMemDetails(PolicyNo, Memberid);

            if (dt.Rows.Count > 0)
            {
                txtDateOfBirth.Value = dt.Rows[0]["DATE_OF_BIRTH1"].ToString();
                if (txtDateOfBirth.Value.Length > 8)
                {
                    DateTime dt1 = Convert.ToDateTime(txtDateOfBirth.Value);
                    DateTime dt2 = Convert.ToDateTime(DateTime.Now.ToString());
                    TimeSpan diff = dt2 - dt1;
                    int Years = diff.Days / 366;
                    txtage.Value = Convert.ToString(Years);
                }
                if (dt.Rows[0]["AGE"].ToString().Length > 0)
                {
                    txtage.Value = dt.Rows[0]["AGE"].ToString();
                }

                if (ddlGender.Items.FindByText(dt.Rows[0]["GENDER"].ToString().Trim()) != null)
                {
                    ddlGender.ClearSelection();
                    ddlGender.Items.FindByText(dt.Rows[0]["GENDER"].ToString().Trim()).Selected = true;
                }
                else
                {
                    ddlGender.ClearSelection();
                    ddlGender.SelectedIndex = 0;
                }
                txtPatientName.Value = dt.Rows[0]["MEMBERNAME"].ToString().Trim();

                ddlRelationWithHead.Items.AddRange(objHelperBAL.GetRelation());
                if (ddlRelationWithHead.Items.FindByText(dt.Rows[0]["RELATION_EMP"].ToString()) != null)
                {
                    ddlRelationWithHead.ClearSelection();
                    ddlRelationWithHead.Items.FindByText(dt.Rows[0]["RELATION_EMP"].ToString()).Selected = true;

                }
                txtMobileNo.Value = dt.Rows[0]["MEMB_MOB"].ToString();

                ddlMaritalStatus.Items.AddRange(objHelperBAL.GetMaritalStatus());
                if (ddlMaritalStatus.Items.FindByText(dt.Rows[0]["MARITALSTATAUS"].ToString()) != null)
                {
                    ddlMaritalStatus.ClearSelection();
                    ddlMaritalStatus.Items.FindByText(dt.Rows[0]["MARITALSTATAUS"].ToString()).Selected = true;
                    ddlMaritalStatus.Enabled = false;
                }

                txtMail.Value = dt.Rows[0]["EMAIL"].ToString();
                lblTamilName.Text = dt.Rows[0]["APPLICANTNAME_V"].ToString();

                ddlGender.Enabled = true;
                TxtTPAID.Enabled = false;
                ddlRelationWithHead.Enabled = false;
                txtFamilyHeadName.Disabled = true;
            }
        }
        else
        {
            txtDateOfBirth.Disabled = false;
            //txtTamilName.Enabled = true;
            //txtTamilDistrict.Enabled = true;
            //txtTamilTaluk.Enabled = true;
            //txtTamilVillage.Enabled = true;
            TxtState.Enabled = true;
            ddlRelationWithHead.Enabled = true;
            TxtCityTB.Enabled = true;
            TxtVillage.Enabled = true;
            TxtDistrict.Enabled = true;
            TxtCountryTB.Enabled = true;
            txtInsurComp.Enabled = true;
            //txtFamilyCardNo.Enabled = true;
            txtFamilyHeadName.Disabled = false;
            
            txtage.Value = "";
            DDlage.ClearSelection();
            ddlGender.ClearSelection();            
            ddlRelationWithHead.ClearSelection();
            txtMobileNo.Value = "";
            ddlMaritalStatus.ClearSelection();
            txtMail.Value = "";
            txtFamilyHeadName.Value = "";
        }
    }

    private void DisableControls()
    {
        ddlCmchisType.Enabled = false;
        TxtTPAID.Enabled = false;
        txtFamilyCardNo.Enabled = false;
        DdlProvider.Enabled = false;
        DDLtpaZone.Enabled = false;
        ddlFamilyCardType.Enabled = false;
        ddlFamilyType.Enabled = false;
        txtFamilyHeadName.Disabled = true;
        ddlRelationWithHead.Enabled = false;
        txtPatientName.Disabled = true;
        ddlmastercast.Enabled = false;
        txtDateOfBirth.Disabled = true;
        txtage.Disabled = true;
        DDlage.Enabled = false;
        ddlGender.Enabled = false;
        ddlMaritalStatus.Enabled = false;
        ddlIsChild.Enabled = false;
        TxtVillage.Enabled = false;
        TxtCityTB.Enabled = false;
        TxtDistrict.Enabled = false;
        TxtPostalCodeTB.Enabled = false;
        TxtState.Enabled = false;
        TxtCountryTB.Enabled = false;
        txtAddress.Disabled = true;
        txtMobileNo.Disabled = true;
        txtMail.Disabled = true;
        txtCardIssueDate.Disabled = true;
        txtInsurComp.Enabled = false;
        txtDateReportingNWH.Disabled = true;
        txtPatientIPNo.Disabled = true;
        ddlReferrer.Enabled = false;
        txtreferaldate.Disabled = true;
        TxtReferalId.Enabled = false;
        txtReferrerRemarks.Enabled = false;
        fupUploadFiles1.Enabled = false;
        txtUploadFilesRemarks1.Enabled = false;
        fupUploadFiles2.Enabled = false;
        txtUploadFilesRemarks2.Enabled = false;
        txtempdiagnocenter.Enabled = false;
        txtlocation.Disabled = true;
        txtdoagnocenteradd.Disabled = true;
        txtcontactno.Disabled = true;
        txtrefdoctor.Disabled = true;
        txtrefdoctorname.Disabled = true;
        txtAadharCardNo.Enabled = false;
    }

    private bool validateRelatedPreauthRenNo()
    {
        bool isValid = true;
        objHelperBAL = new HelperBAL();
        if (txtRelatedRefNo.Text.Trim().Length == 0)
        {
            lblMessage.Text = "Please Enter Earlier Related Preauth Ref. No. !!";
            txtRelatedRefNo.Focus();
            isValid = false;
        }
        else if (txtRelatedRefNo.Text.Trim().Length < 5 || txtRelatedRefNo.Text.Trim().Length > 30)
        {
            lblMessage.Text = "Please Enter Valid Earlier Related Preauth Ref. No. !!";
            txtRelatedRefNo.Focus();
            isValid = false;
        }
        else if (objHelperBAL.CheckBlackList(txtRelatedRefNo.Text))
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Invalid Earlier Related Preauth Ref. No. ');", true);
            txtRelatedRefNo.Focus();
            isValid = false;
        }
        return isValid;
    }

    private void FillPreauthEarlierRefno(string refno)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            objOPPreAuthBAL = new OPPreAuthBAL();
            dt = objOPPreAuthBAL.FillPreauthEarlierRefno(refno);
            ViewState["TBL_REL_REFNO"] = dt;
            if (dt.Rows.Count > 0)
            {
                GV_RelRefNo.Visible = true;
                GV_RelRefNo.DataSource = dt;
                GV_RelRefNo.DataBind();
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }

    private void UpdateToDataBase()
    {
        string pmjayDateFormat = "yyyy-MM-dd HH:mm:ss";
        string trnDate = DateTime.Now.ToString(pmjayDateFormat);

        objOPPatientInfoDetailsBO = new OPPatientInfoDetailsBO();
        objOPPatientMedicalDetailBO = new OPPatientMedicalDetailBO();
        objOPHospitalDetailsBO = new OPHospitalDetailsBO();
        objOPTPADetailsBO = new OPTPADetailsBO();
        objOPPPNPatientAdditionalInfoBO = new OPPPNPatientAdditionalInfoBO();
        objOPBrowserBO = new OPBrowserBO();
        objOPPreAuthBAL = new OPPreAuthBAL();
        objHelperDateUI = new HelperDateUI();
        objHelperBAL = new HelperBAL();
        BrowserBO objBrowserBO = null;
        bool isRedirect = false;
        string message = "";
        string reff_no = "";
        try
        {
            string timediff = "";
            String refno = Convert.ToString(decrefno);
            string dccode = Convert.ToString(Session["entitycode"]);
            string requestDT = DateTime.Now.ToString();
            bool emailSend = false;
            string tpaname = DdlProvider.SelectedItem.Text;
            string TPACode = DdlProvider.SelectedItem.Value;
            string dcname = Convert.ToString(Session["entityName"]);
            string Userid = Convert.ToString(Session["userid"]);
            string pname = txtPatientName.Value.Trim();
            string packagename = "";
            string packagerate = "";
            string tpazone = DDLtpaZone.SelectedItem.Text.Trim();
            string dispensary = "";
            TxtHisMandatory.Value = "Y";

            if (Cache["AllCGHSData"] == null)
            {
                objHelperBAL.GetCGHSECHSData();
            }
            DataTable CghsDT = (DataTable)Cache["AllCGHSData"];
            foreach (DataRow row in CghsDT.Rows)
            {
                if ((row["CGHSCODE"].ToString().Contains(TPACode)) && (row["ZONE"].ToString().Equals(tpazone)))
                {
                    dispensary = row["CGHSCODE"].ToString();
                    break;
                }
            }

            string to = txtMail.Value.Trim();
            string tomobile = txtMobileNo.Value.Trim();

            # region infoInsert Parameters

            string appamnt = "";
            string address = txtAddress.Value.Trim();
            if (address.Length > 75)
            {
                address = address.Substring(0, 75);
            }
            objOPPatientInfoDetailsBO.PR_NAME = pname;
            objOPPatientInfoDetailsBO.PR_SEX = ddlGender.SelectedItem.Text;
            objOPPatientInfoDetailsBO.PR_TPA = tpaname;
            objOPPatientInfoDetailsBO.PR_TPAID = TxtTPAID.Text;
            objOPPatientInfoDetailsBO.PR_MOBILE = txtMobileNo.Value.Trim();
            objOPPatientInfoDetailsBO.PATIENT_IP_NO = txtPatientIPNo.Value.Trim(); //new field to be added in infodetails
            //objPatientInfoDetailsBO.PR_POLNO = txtpolno.Value.Trim();        clarification required
            objOPPatientInfoDetailsBO.PR_POLTYPE = "";
            objOPPatientInfoDetailsBO.PR_POLNO = txtFamilyCardNo.Text;                           //clarification required
            objOPPatientInfoDetailsBO.USERID = Userid;
            objOPPatientInfoDetailsBO.DATETIME1 = requestDT;
            objOPPatientInfoDetailsBO.PR_ADD = address;
            objOPPatientInfoDetailsBO.PR_MAILID = txtMail.Value.Trim();
            //objOPPatientInfoDetailsBO.EMPLOYEENAME = txtEmpName.Value.Trim();

            //Added by Nithya on 19/11/2014 - entrolmentType 
            objOPPatientInfoDetailsBO.ENROLMENTTYPE = hidEnrolmentType.Value.ToString() == "0" ? 0 : Convert.ToInt32(hidEnrolmentType.Value.Trim());
            objOPPatientInfoDetailsBO.PMJAYFLAG = hidPmjayFlag.Value.ToString() == "0" ? 0 : Convert.ToInt32(hidPmjayFlag.Value.Trim());

            //Added by Karthick Aadhar Card No on 19/01/2015
            //objOPPatientInfoDetailsBO.AADHARCARDNO = txtAadharCardNo.Text.Trim();
            if (!String.IsNullOrEmpty(txtAadharCardNo.Text.Trim()) && txtAadharCardNo.Text.Trim().Length == 12)
            {
                objOPPatientInfoDetailsBO.AADHARCARDNO = txtAadharCardNo.Text.ToString().Trim();
            }
            else
            {
                objOPPatientInfoDetailsBO.AADHARCARDNO = ViewState["AADHAR_CARD_NO"] != null ? ViewState["AADHAR_CARD_NO"].ToString() : string.Empty;
            }
            objOPPatientInfoDetailsBO.AADHAARSEEDING = String.IsNullOrEmpty(hidAadhaarSeeding.Value.ToString().Trim()) ? "N" : hidAadhaarSeeding.Value.ToString().Trim();

            string relation = "";
            if (ddlRelationWithHead.SelectedIndex > 0)
            {
                relation = ddlRelationWithHead.SelectedItem.Value + "|" + ddlRelationWithHead.SelectedItem.Text;
            }
            objOPPatientInfoDetailsBO.RELATION = relation;
            objOPPatientInfoDetailsBO.TPACODE = TPACode;
            objOPPatientInfoDetailsBO.PR_AGE = txtage.Value.Trim() + " " + DDlage.SelectedItem.Text;
            objOPPatientInfoDetailsBO.CITY = TxtCityTB.Text.Trim();
            objOPPatientInfoDetailsBO.COUNTRY = TxtCountryTB.Text.Trim();
            objOPPatientInfoDetailsBO.POSTCODE = TxtPostalCodeTB.Text.Trim();
            objOPPatientInfoDetailsBO.TPAZONE = DDLtpaZone.SelectedItem.Text;

            objOPPatientInfoDetailsBO.PR_INSCOMP = txtInsurComp.Text.Trim();
            if (txtDateReportingNWH.Value.Trim().Length > 5)
            {
                objOPPatientInfoDetailsBO.DATE_REPORTING_NWH = objHelperDateUI.IndiaToUS(txtDateReportingNWH.Value).ToString();
            }
            else
            {
                objOPPatientInfoDetailsBO.DATE_REPORTING_NWH = "";
            }
            objOPPatientInfoDetailsBO.MARITAL_STATUS = ddlMaritalStatus.SelectedItem.Text;
            if (ddlIsChild.SelectedItem.Value.Equals("1"))
            {
                objOPPatientInfoDetailsBO.IS_CHILD = "1";
            }
            else
            {
                objOPPatientInfoDetailsBO.IS_CHILD = "0";
            }
            if (txtDateOfBirth.Value.Trim().Length > 5)
            {
                objOPPatientInfoDetailsBO.DATE_OF_BIRTH = objHelperDateUI.IndiaToUS(txtDateOfBirth.Value).ToString();
            }
            else
            {
                objOPPatientInfoDetailsBO.DATE_OF_BIRTH = "";
            }
            if (ddlReferrer.SelectedItem.Text != "Select Referrer Type")
            {
                objOPPatientInfoDetailsBO.REFERAL_TYPE = ddlReferrer.SelectedItem.Text;
            }
            if (txtreferaldate.Value.Trim().Length > 5)
            {
                objOPPatientInfoDetailsBO.DATE_OF_REFERAL = objHelperDateUI.IndiaToUS(txtreferaldate.Value).ToString();
            }
            else
            {
                objOPPatientInfoDetailsBO.DATE_OF_REFERAL = "";
            }
            objOPPatientInfoDetailsBO.REFERRER_REMARKS = txtReferrerRemarks.Text.Trim();
            objOPPatientInfoDetailsBO.REFERRER_ID = TxtReferalId.Text.Trim();
            objOPPatientInfoDetailsBO.REF_DOCTOR = txtrefdoctor.Value.Trim();
            objOPPatientInfoDetailsBO.DOCTORREGNO = txtrefdoctorname.Value.Trim();
            objOPPatientInfoDetailsBO.REF_HOSPCODE = TxtHospCode1.Value.Trim();
            objOPPatientInfoDetailsBO.REF_HOSPCODE_LOC = txtlocation.Value.Trim();
            objOPPatientInfoDetailsBO.REF_HOSPCODE_ADD = txtdoagnocenteradd.Value.Trim();
            objOPPatientInfoDetailsBO.REF_HOSPCODE_PHNO = txtcontactno.Value.Trim();
            if (txtCardIssueDate.Value.Length > 5)
            {
                objOPPatientInfoDetailsBO.CARD_ISSUDEDATE = objHelperDateUI.IndiaToUS(txtCardIssueDate.Value).ToString();
            }
            else
            {
                objOPPatientInfoDetailsBO.CARD_ISSUDEDATE = "";
            }
            objOPPatientInfoDetailsBO.FAMILY_HEADNAME = txtFamilyHeadName.Value.Trim();

            # endregion

            # region mediInsert Parameters
            objOPPatientMedicalDetailBO.REFNO = Convert.ToString(refno);
            objOPPatientMedicalDetailBO.ADAILMENT = txtCCWD.Value.Trim();
            objOPPatientMedicalDetailBO.DURADALIMENT = txtPHOPA.Value.Trim();
            objOPPatientMedicalDetailBO.EARHISOFAILMENT = txtdiagnosis.Text.Trim();
            objOPPatientMedicalDetailBO.RELAVENTCLINFIND = txtRevFiendings.Value.Trim();
            //objOPPatientMedicalDetailBO.ICD1 = TxtICD1.Text.Trim();
            //objOPPatientMedicalDetailBO.ICD2 = TxtICD2.Text.Trim();
            //objOPPatientMedicalDetailBO.ICD3 = TxtICD3.Text.Trim();
            objOPPatientMedicalDetailBO.ICD4 = TxtICD4.Text.Trim();


            # endregion

            #region HospDetails Parameters
            int hist = 1;
            packagename = "";
            packagerate = "";
            if (TxtPackage.Text.Trim().Length > 3)
            {
                if (TxtSelrate.Value.Trim().Length > 0)
                {
                    packagename = TxtPackage.Text.Trim();
                    packagerate = TxtSelrate.Value.Trim();
                }
            }
            objOPHospitalDetailsBO.PATIENTID = Userid;   //clarification required
            objOPHospitalDetailsBO.TREATDOCTOR = TxtDocName.Text.Trim();
            objOPHospitalDetailsBO.TREATDOCTORREGNO = txtregno.Value.Trim();
            objOPHospitalDetailsBO.ADATE = objHelperDateUI.IndiaToUS(txtFromDate.Value).ToString(); //txtFromDate.Value.Trim();
            objOPHospitalDetailsBO.PACKAGE_PRO = packagename;
            objOPHospitalDetailsBO.PACKAGE_RATE = packagerate;
            packagename = "";
            packagerate = "";
            objOPHospitalDetailsBO.TREATMENTCOST = txttcost.Value.Trim();
            objOPHospitalDetailsBO.TCINWORDS = HidCostWords.Value.Trim();
            objOPHospitalDetailsBO.REF_HOSPNAME = txtempdiagnocenter.Text.Trim();
            objOPHospitalDetailsBO.DCNAME = dcname;
            objOPHospitalDetailsBO.HOSPCLAIMREQ = "UNSUBMITTED";
            objOPHospitalDetailsBO.HIST_TABLE_SIZE = hist.ToString();
            objOPHospitalDetailsBO.PROVIDER_REMARKS = txtProviderRemarks.Value.Trim();
            objOPHospitalDetailsBO.HOSPREQUEST = RadioButtonList1.SelectedItem.Text;
            #endregion

            # region tpaInsert Parameters

            string ap = "0";

            //objOPTPADetailsBO.PREAUTHSTATUS = "SUBMITTED";  //clarification required
            objOPTPADetailsBO.PREAUTHSTATUS = RadioButtonList1.SelectedItem.Text;
            objOPTPADetailsBO.DCCODE = dccode;
            objOPTPADetailsBO.CLAIMSTATUS = "UNSUBMITTED";
            objOPTPADetailsBO.APPAMOUNT = ap;
            objOPTPADetailsBO.TOTALAPPAMOUNT = ap;
            objOPPPNPatientAdditionalInfoBO.DISTRICT = TxtDistrict.Text.Trim();
            objOPPPNPatientAdditionalInfoBO.STATE = TxtState.Text.Trim();
            if (TxtPackage1.Text.Trim().Length > 3)
            {
                if (TxtSelrate1.Value.Trim().Length > 0)
                {
                    packagename = TxtPackage1.Text.Trim();
                    packagerate = TxtSelrate1.Value.Trim();
                }
            }
            objOPPPNPatientAdditionalInfoBO.PACKAGE_PROC2 = packagename;
            objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE2 = packagerate;
            packagename = "";
            packagerate = "";
            if (TxtPackage2.Text.Trim().Length > 3)
            {
                if (TxtSelrate2.Value.Trim().Length > 0)
                {
                    packagename = TxtPackage2.Text.Trim();
                    packagerate = TxtSelrate2.Value.Trim();
                }
            }
            objOPPPNPatientAdditionalInfoBO.PACKAGE_PROC3 = packagename;
            objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE3 = packagerate;
            packagename = "";
            packagerate = "";
            if (TxtPackage3.Text.Trim().Length > 3)
            {
                if (TxtSelrate3.Value.Trim().Length > 0)
                {
                    packagename = TxtPackage3.Text.Trim();
                    packagerate = TxtSelrate3.Value.Trim();
                }
            }
            objOPPPNPatientAdditionalInfoBO.PACKAGE_PROC4 = packagename;
            objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE4 = packagerate;
            packagename = "";
            packagerate = "";
            if (TxtPackage4.Text.Trim().Length > 3)
            {
                if (TxtSelrate4.Value.Trim().Length > 0)
                {
                    packagename = TxtPackage4.Text.Trim();
                    packagerate = TxtSelrate4.Value.Trim();
                }
            }
            objOPPPNPatientAdditionalInfoBO.PACKAGE_PROC5 = packagename;
            objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE5 = packagerate;
            packagename = "";
            packagerate = "";
            if (TxtPackage5.Text.Trim().Length > 3)
            {
                if (TxtSelrate5.Value.Trim().Length > 0)
                {
                    packagename = TxtPackage5.Text.Trim();
                    packagerate = TxtSelrate5.Value.Trim();
                }
            }
            objOPPPNPatientAdditionalInfoBO.PACKAGE_PROC6 = packagename;
            objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE6 = packagerate;
            packagename = "";
            packagerate = "";
            if (TxtPackage6.Text.Trim().Length > 3)
            {
                if (TxtSelrate6.Value.Trim().Length > 0)
                {
                    packagename = TxtPackage6.Text.Trim();
                    packagerate = TxtSelrate6.Value.Trim();
                }
            }
            objOPPPNPatientAdditionalInfoBO.PACKAGE_PROC7 = packagename;
            objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE7 = packagerate;
            packagename = "";
            packagerate = "";
            if (TxtPackage7.Text.Trim().Length > 3)
            {
                if (TxtSelrate7.Value.Trim().Length > 0)
                {
                    packagename = TxtPackage7.Text.Trim();
                    packagerate = TxtSelrate7.Value.Trim();
                }
            }
            objOPPPNPatientAdditionalInfoBO.PACKAGE_PROC8 = packagename;
            objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE8 = packagerate;
            packagename = "";
            packagerate = "";
            if (TxtPackage8.Text.Trim().Length > 3)
            {
                if (TxtSelrate8.Value.Trim().Length > 0)
                {
                    packagename = TxtPackage8.Text.Trim();
                    packagerate = TxtSelrate8.Value.Trim();
                }
            }
            objOPPPNPatientAdditionalInfoBO.PACKAGE_PROC9 = packagename;
            objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE9 = packagerate;
            packagename = "";
            packagerate = "";
            if (TxtPackage9.Text.Trim().Length > 3)
            {
                if (TxtSelrate9.Value.Trim().Length > 0)
                {
                    packagename = TxtPackage9.Text.Trim();
                    packagerate = TxtSelrate9.Value.Trim();
                }
            }
            objOPPPNPatientAdditionalInfoBO.PACKAGE_PROC10 = packagename;
            objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE10 = packagerate;


            objOPPPNPatientAdditionalInfoBO.REFERRER_TYPE = ddlReferrer.SelectedItem.Text;
            objOPPPNPatientAdditionalInfoBO.REFERRER_REM = txtReferrerRemarks.Text.Trim();
            objOPPPNPatientAdditionalInfoBO.CASTE = ddlmastercast.SelectedItem.Text.Trim();
            string familytype = "";
            string familycardtype = "";
            if (ddlFamilyType.SelectedIndex > 0)
            {
                familytype = ddlFamilyType.SelectedItem.Text;
            }
            if (ddlFamilyCardType.SelectedIndex > 0)
            {
                familycardtype = ddlFamilyCardType.SelectedItem.Text;
            }

            objOPPPNPatientAdditionalInfoBO.FAMILYTYPE = familytype;
            objOPPPNPatientAdditionalInfoBO.FAMILYCARDTYPE = familycardtype;
            string village = TxtVillage.Text.Trim();
            objOPPPNPatientAdditionalInfoBO.VILLAGE = village;
            #endregion

            FileUpload[] FileCtrl = new FileUpload[4] { File1, File2, File3, File4 };
            string SaveLocationDir = fBAL.getUploadPath("OPPREAUTH"); //added by Karthick on 15-12-2014 - file upload download
            string[] filename = new string[4];
            string SaveLocation = "";

            try
            {
                //string reff_no = "";
                string EarlierRefno = txtRelatedRefNo.Text;


                DataTable dtRelRefNo = (DataTable)ViewState["TBL_REL_REFNO"];

                #region PmJay Transaction                
                PmJayBAL ObjPmJayBAL = new PmJayBAL();
                PmJayTransactionBO PmJayTranBO = new PmJayTransactionBO();
                PmJayTranBO.stateLgdCode = PmJayBAL.stateLgdCode;
                PmJayTranBO.stateTrnId = objOPPatientMedicalDetailBO.REFNO;
                PmJayTranBO.hospitalId = objOPTPADetailsBO.DCCODE;
                PmJayTranBO.nhpmBeneficiaryId = objOPPatientInfoDetailsBO.PR_TPAID;
                PmJayTranBO.nhpmBeneficiarySrcId = objOPPatientInfoDetailsBO.PR_POLNO;
                PmJayTranBO.nhpmSchemeRenewalId = objOPPatientInfoDetailsBO.PR_TPAID;
                PmJayTranBO.nhpmBeneficiaryFamilyId = objOPPatientInfoDetailsBO.PR_TPAID;
                PmJayTranBO.nhpmPatientName = objOPPatientInfoDetailsBO.PR_NAME;
                PmJayTranBO.nhpmPatientAge = objOPPatientInfoDetailsBO.PR_AGE;
                PmJayTranBO.nhpmPatientGender = objOPPatientInfoDetailsBO.PR_SEX;
                PmJayTranBO.nhpmDiagnosisCode = string.Empty;
                PmJayTranBO.nhpmDiagnosisName = string.Empty;

                string format = "dd/MM/yyyy";
                DateTime aDate;
                string admdate = txtFromDate.Value;
                if (DateTime.TryParseExact(admdate, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out aDate))
                {
                }
                PmJayTranBO.admissionDate = aDate.ToString(pmjayDateFormat);
                PmJayTranBO.treatmentDate = aDate.ToString(pmjayDateFormat);
                PmJayTranBO.dischargeDate = aDate.ToString(pmjayDateFormat);

                PmJayTranBO.treatingDoctorRegNo = objOPHospitalDetailsBO.PATIENTID;
                PmJayTranBO.treatingDoctorName = objOPHospitalDetailsBO.TREATDOCTOR;
                PmJayTranBO.treatingDoctorQualification = string.Empty;
                PmJayTranBO.trnAmount = objOPHospitalDetailsBO.TREATMENTCOST;
                PmJayTranBO.trnStatus = ObjPmJayBAL.getPmJayTransactionStatus("PREAUTH", "SUBMITTED");
                PmJayTranBO.trnEventDate = trnDate;
                PmJayTranBO.trnDetails = "no";
                PmJayTranBO.aadharVerifiedYN = objOPPatientInfoDetailsBO.AADHAARSEEDING;
                PmJayTranBO.enhancementFlag = "N";
                PmJayTranBO.PACKAGE_PRO = objOPHospitalDetailsBO.PACKAGE_PRO;
                PmJayTranBO.PACKAGE_RATE = objOPHospitalDetailsBO.PACKAGE_RATE;
                PmJayTranBO.PACKAGE_PROC2 = objOPPPNPatientAdditionalInfoBO.PACKAGE_PROC2;
                PmJayTranBO.PACKAGE_RATE2 = objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE2;
                PmJayTranBO.PACKAGE_PROC3 = objOPPPNPatientAdditionalInfoBO.PACKAGE_PROC3;
                PmJayTranBO.PACKAGE_RATE3 = objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE3;
                PmJayTranBO.PACKAGE_PROC4 = objOPPPNPatientAdditionalInfoBO.PACKAGE_PROC4;
                PmJayTranBO.PACKAGE_RATE4 = objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE4;
                PmJayTranBO.PACKAGE_PROC5 = objOPPPNPatientAdditionalInfoBO.PACKAGE_PROC5;
                PmJayTranBO.PACKAGE_RATE5 = objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE5;

                PmJayTranBO.PACKAGE_PROC6 = objOPPPNPatientAdditionalInfoBO.PACKAGE_PROC6;
                PmJayTranBO.PACKAGE_RATE6 = objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE6;
                PmJayTranBO.PACKAGE_PROC7 = objOPPPNPatientAdditionalInfoBO.PACKAGE_PROC7;
                PmJayTranBO.PACKAGE_RATE7 = objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE7;
                PmJayTranBO.PACKAGE_PROC8 = objOPPPNPatientAdditionalInfoBO.PACKAGE_PROC8;
                PmJayTranBO.PACKAGE_RATE8 = objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE8;
                PmJayTranBO.PACKAGE_PROC9 = objOPPPNPatientAdditionalInfoBO.PACKAGE_PROC9;
                PmJayTranBO.PACKAGE_RATE9 = objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE9;
                PmJayTranBO.PACKAGE_PROC10 = objOPPPNPatientAdditionalInfoBO.PACKAGE_PROC10;
                PmJayTranBO.PACKAGE_RATE10 = objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE10;
                PmJayTranBO.tpaCode = objOPPatientInfoDetailsBO.TPACODE;
                PmJayTranBO.userId = objOPPatientInfoDetailsBO.USERID;
                PmJayTranBO.cmchistnStatus = objOPHospitalDetailsBO.HOSPREQUEST;

                string jsonPmjay = ObjPmJayBAL.getTransactionJson(PmJayTranBO);
                #endregion
                objOPPatientInfoDetailsBO.trnEventDate = trnDate;
                objOPPatientInfoDetailsBO.CMCHIS_TYPE = ddlCmchisType.SelectedIndex > 0 ? ddlCmchisType.SelectedItem.Value : string.Empty;
                DataTable dtRefNos = new DataTable();
                dtRefNos = objOPPreAuthBAL.UpdatePreAuthdetails(objOPPatientInfoDetailsBO, objOPPatientMedicalDetailBO, objOPHospitalDetailsBO, objOPTPADetailsBO, objOPPPNPatientAdditionalInfoBO, dtRelRefNo, PmJayTranBO, jsonPmjay);
                string packageall = string.Empty;
                if (!string.IsNullOrEmpty(TxtPackage.Text))
                {
                    packageall = "'" + TxtPackage.Text + "'";
                }
                if (!string.IsNullOrEmpty(TxtPackage1.Text))
                {
                    packageall += ",'" + TxtPackage1.Text + "'";
                }
                if (!string.IsNullOrEmpty(TxtPackage2.Text))
                {
                    packageall += ",'" + TxtPackage2.Text + "'";
                }
                if (!string.IsNullOrEmpty(TxtPackage3.Text))
                {
                    packageall += ",'" + TxtPackage3.Text + "'";
                }
                if (!string.IsNullOrEmpty(TxtPackage4.Text))
                {
                    packageall += ",'" + TxtPackage4.Text + "'";
                }
                if (!string.IsNullOrEmpty(TxtPackage5.Text))
                {
                    packageall += ",'" + TxtPackage5.Text + "'";
                }
                if (!string.IsNullOrEmpty(TxtPackage6.Text))
                {
                    packageall += ",'" + TxtPackage6.Text + "'";
                }
                if (!string.IsNullOrEmpty(TxtPackage7.Text))
                {
                    packageall += ",'" + TxtPackage7.Text + "'";
                }
                if (!string.IsNullOrEmpty(TxtPackage8.Text))
                {
                    packageall += ",'" + TxtPackage8.Text + "'";
                }
                if (!string.IsNullOrEmpty(TxtPackage9.Text))
                {
                    packageall += ",'" + TxtPackage9.Text + "'";
                }
                //packageall = "'" + TxtPackage.Text + "','" + TxtPackage1.Text + "','" + TxtPackage2.Text + "','" + TxtPackage3.Text + "','" + TxtPackage4.Text + "'";
                int flag = objOPPreAuthBAL.GetPackageForAutoApproval(packageall);                
                if (flag > 0 )
                {
                    string entitycode = Convert.ToString(Session["entitycode"]);
                    string preauth_status = "";
                    if ((entitycode.Contains("CGHS")) || (entitycode.Contains("ECHS")))
                    {
                        preauth_status = "ACKNOWLEDGED";
                    }
                    else
                    {
                        preauth_status = "VALIDATED";
                    }

                    string isexist = "No";
                    objOPPreAuthBAL.Preauth_SaveBy_Validator(refno, "1", "system", "validated", preauth_status, "", isexist);
                }
                //message = "Request For  " + txtpname.Value + " Is Submitted To " + DdlProvider.SelectedItem.Text + " ... ";
                //if (dtRefNos.Rows.Count > 0)
                //{
                //    reff_no = dtRefNos.Rows[0][0].ToString();
                //    pmjay_reff_no = dtRefNos.Rows[1][0].ToString();
                //    if (pmjay_reff_no.Length > 0)
                //    {
                //        try
                //        {   ObjPmJayBAL.testTransactionService("PREAUTH_DC", PmJayTranBO, pmjay_reff_no); }
                //        catch { }                       
                //    }
                //}

                if (reff_no.Length > 3)
                {
                    LBLRefId.Text = reff_no;
                }
                //else
                //{
                //    message = "Your Request could not be submitted. Please check the data and Re-Submit.";
                //    return;
                //}
                if (dtRefNos.Rows.Count > 0)
                {
                    // draft files

                    if (LBFile1.Text.Length > 3)
                    {
                        objOPBrowserBO.FILE1 = LBFile1.Text.Trim();
                        objOPBrowserBO.REMARKS1 = txtUploadFilesRemarks1.Text.Trim();
                    }
                    if (LBFile2.Text.Length > 3)
                    {
                        objOPBrowserBO.FILE2 = LBFile2.Text.Trim();
                        objOPBrowserBO.REMARKS2 = txtUploadFilesRemarks2.Text.Trim();
                    }
                    string report1 = txtremark1.Text.Trim();
                    string report2 = txtremark2.Text.Trim();
                    string report3 = txtremark3.Text.Trim();
                    string report4 = txtremark4.Text.Trim();
                    try
                    {
                        for (int i = 0; i < 4; i++)
                        {
                            if (FileCtrl[i].HasFile)
                            {
                                filename[i] = System.IO.Path.GetFileName(FileCtrl[i].PostedFile.FileName);
                                filename[i] = objUnZipFile.ReplaceSpecialCharacters(filename[i]);
                                ////if (filename[i].Contains("&"))
                                ////{
                                ////    filename[i] = filename[i].Replace("&", "_");
                                ////}
                                ////if (filename[i].Contains("'"))
                                ////{
                                ////    filename[i] = filename[i].Replace("'", "_");
                                ////}
                                // filename[i] = lbFile1.Text + filename[i];
                                filename[i] = LBLRefId.Text + "_1_" + filename[i];
                                if ((FileCtrl[i].PostedFile.ContentLength > 0) && (FileCtrl[i].PostedFile.ContentLength < UploadFileMaxSize))
                                {
                                    SaveLocation = SaveLocationDir + filename[i];
                                    FileCtrl[i].PostedFile.SaveAs(SaveLocation);
                                }
                                else
                                {
                                    filename[i] = "";
                                    message = message + " File " + FileCtrl[i].FileName + " At S.No. " + (i + 1) + " Cannot be Uploaded...Size Should be Less Than " + Uploadinmb + " MB.";
                                }
                            }
                            else
                            {
                                filename[i] = "";
                            }
                        }

                        //if (LnkBtn1.Text.Length > 4)
                        //{
                        //    objOPBrowserBO.FILE1 = LBFile1.Text;
                        //}
                        //else
                        //{
                        //    objOPBrowserBO.FILE1 = filename[0];
                        //}
                        //if (LnkBtn2.Text.Length > 4)
                        //{
                        //    objOPBrowserBO.FILE2 = LBFile2.Text;
                        //}
                        //else
                        //{
                        //    objOPBrowserBO.FILE2 = filename[1];
                        //}

                        objOPBrowserBO.FILE3 = filename[0];
                        objOPBrowserBO.FILE4 = filename[1];
                        objOPBrowserBO.FILE5 = filename[2];
                        objOPBrowserBO.FILE6 = filename[3];
                        objOPBrowserBO.REMARKS3 = report1;
                        objOPBrowserBO.REMARKS4 = report2;
                        objOPBrowserBO.REMARKS5 = report3;
                        objOPBrowserBO.REMARKS6 = report4;
                        objOPBrowserBO.REFNO = LBLRefId.Text;

                        objOPPreAuthBAL.UpdateBrowseDetails(objOPBrowserBO);
                        emailSend = true;
                        ViewState["Files"] = filename;
                        bool IntTPA = false;
                        string[] tpaArray = (string[])objOPPreAuthBAL.GetPPNInt();
                        for (int i = 0; i < tpaArray.Length; i++)
                        {
                            if (TPACode == tpaArray[i])
                            {
                                IntTPA = true;
                                break;
                            }
                        }
                        decimal At = Convert.ToDecimal(ap);
                        //if (IntTPA)
                        //{
                        //    postPreAuth(LBLRefId.Text, TPACode, hospName, Userid, requestDT, hospCode, At, timediff);
                        //}

                    }
                    finally
                    {
                        if (!emailSend)
                        {
                            message = message + " But File Upload transaction is failed Please check uploaded file data in Re-Request webform.";
                        }

                    }
                    isRedirect = true;
                    SendEmailSmsAlert();
                    //ResetFields();
                }
            }
            catch (System.Exception ex)
            {
                message = "Your Request could not be submitted. Please check the data and Re-Submit.";
            }
            finally
            {
                lblMessage.Text = message;
            }
        }
        finally
        {
            objOPPatientInfoDetailsBO = null;
            objOPPatientMedicalDetailBO = null;
            objOPHospitalDetailsBO = null;
            objOPTPADetailsBO = null;
            objOPPPNPatientAdditionalInfoBO = null;
            objOPPreAuthBAL = null;
            objHelperBAL = null;
            objOPBrowserBO = null;


        }
        if (isRedirect)
        {
            Session["msg"] = "Preauth basic Info. Has Been Submitted For RefNo: " + reff_no + ".";
            Response.Redirect("~/OP_PPN/OP_PreAuthInbox_RTPCR.aspx");
        }
    }

    private void SendEmailSmsAlert()
    {
        try
        {
            objOPPreAuthBAL = new OPPreAuthBAL();
            objSMSEmailFooter = new SMSEmailFooterMsgBAL();
            objNewEntityBAL = new NewEntityBAL();
            string subject = "";
            string issms = "N";
            string to = txtMail.Value.Trim();
            string tomobile = txtMobileNo.Value.Trim();
            string patient_name = txtPatientName.Value.Trim();
            string patient_TPA = DdlProvider.SelectedItem.Text;
            string tpacode = DdlProvider.SelectedItem.Value.Trim();
            string appAmt = txttcost.Value.ToString();
            string ddl = "";
            string refno = LBLRefId.Text;
            // string hosp_name =  ObjPreAuthBAL.getHospitalName( refno);
            string message = "";
            subject = "Preauthorization Request Status";

            if (tomobile.Length > 9)
            {
                //DataTable IsSMSGdt = (DataTable)Application["AllHospitals"];
                DataTable IsSMSGdt = objNewEntityBAL.GetAllDiagnosticCenter();
                string hospcode = Convert.ToString(Session["entitycode"]);
                foreach (DataRow dr in IsSMSGdt.Rows)
                {
                    if (dr["ENTITYCODE"].ToString().Equals(hospcode))
                    {
                        issms = dr["ISSMS"].ToString().ToUpper();
                        break;
                    }
                }
                if (issms.Equals("Y"))
                {
                    string smsmessage = "PATIENT NAME: " + patient_name +
                        // "\nHOSPITAL: " + hosp_name +
                    "\nPAYER: " + patient_TPA +
                    "\nPAYER RESPONSE: " + ddl +
                    "\nPREAUTH AMT: " + appAmt.ToString() +
                    "\nPOWERED BY www.remedinet.com";
                    // Helper.SMSGenerator(tomobile, smsmessage);
                    string smssender = " ePreAuth";
                    objSMSEmailFooter.SMSGen(tomobile, smsmessage, smssender);
                }
            }

            if (to.Length > 3)
            {
                string cc = "";

                message = "\n\t\tPATIENT NAME: " + patient_name +
                    //"\n\t\tHOSPITAL: " + hosp_name +
                "\n\t\tPAYER: " + patient_TPA +
                "\n\t\tPAYER RESPONSE: " + ddl +
               "\n\t\tPREAUTH AMOUNT: " + appAmt.ToString() +
                    //"\n\t\tPAYER REMARKS: " + txtaremarks.Value +
                "\n\t\tSUBMIT TIME DATE TIME: " + DateTime.Now.ToString() +
                "\n\n\n-------------------------------------------------------------------------------------------------------------------------------------------------------------------\n" +
                "POWERED BY  www.remedinet.com .\n\n\n" +
                "DISCLAIMER: The information in this message is confidential and may be legally privileged. It is intended solely for the addressee. Access to this message by anyone else is unauthorized. If you are not the intended recipient, any disclosure, copying, or distribution of the message, or any action or omission taken by you in reliance on it, is prohibited and may be unlawful. Please immediately contact the sender if you have received this message in error. The organization is not responsible for any damage caused by a virus or alteration of the e-mail by a third  party or otherwise .The contents of this message may not necessarily represent the views or policies of Remedinet Technologies Private Limited. Thank you: Remedinet Technologies Private Limited.";

                //EmailGenerator(to, subject, message);
                objHelperBAL.EmailGenerator(to, cc, subject, message);
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }

    }

    private void ResetFields()
    {
        TxtTPAID.Text = "";
        txtFamilyCardNo.Text = "";
        DdlProvider.SelectedIndex = 0;
        DDLtpaZone.SelectedIndex = 0;
        ddlFamilyCardType.SelectedIndex = 0;
        ddlFamilyType.SelectedIndex = 0;
        txtFamilyHeadName.Value = "";
        ddlRelationWithHead.SelectedIndex = 0;
        txtPatientName.Value = "";
        ddlDependents.SelectedIndex = 0;
        lblTamilName.Text = "";
        ddlmastercast.SelectedIndex = 0;
        txtDateOfBirth.Value = "";
        txtage.Value = "";
        DDlage.SelectedIndex = 0;
        ddlGender.SelectedIndex = 0;
        ddlMaritalStatus.SelectedIndex = 0;
        ddlIsChild.SelectedIndex = 0;
        TxtVillage.Text = "";
        TxtCityTB.Text = "";
        TxtDistrict.Text = "";
        TxtPostalCodeTB.Text = "";
        TxtState.Text = "";
        TxtCountryTB.Text = "";
        txtAddress.Value = "";
        txtAddressLocal.Value = "";
        txtMobileNo.Value = "";
        txtMail.Value = "";
        txtCardIssueDate.Value = "";
        txtInsurComp.Text = "";
        HidInsCode.Value = "";
        txtDateReportingNWH.Value = "";
        txtPatientIPNo.Value = "";
        ddlReferrer.SelectedIndex = 0;
        txtreferaldate.Value = "";
        txtempdiagnocenter.Text = "";
        TxtHospCode1.Value = "";
        txtlocation.Value = "";
        txtdoagnocenteradd.Value = "";
        txtcontactno.Value = "";
        txtrefdoctor.Value = "";
        txtrefdoctorname.Value = "";
        TxtReferalId.Text = "";
        txtReferrerRemarks.Text = "";
        txtCCWD.Value = "";
        txtPHOPA.Value = "";
        txtRevFiendings.Value = "";
        txtdiagnosis.Text = "";
        TxtPackage.Text = "";
        DdlPackageRate.ClearSelection();
        TxtSelrate.Value = "";
        TxtHidRebind.Value = "";
        TxtHisMandatory.Value = "";
        TxtPackage1.Text = "";
        DdlPackageRat1.ClearSelection();
        TxtSelrate1.Value = "";
        TxtHidRebind1.Value = "";
        TxtPackage2.Text = "";
        DdlPackageRat2.ClearSelection();
        TxtSelrate2.Value = "";
        TxtHidRebind2.Value = "";
        TxtPackage3.Text = "";
        DdlPackageRat3.ClearSelection();
        TxtSelrate3.Value = "";
        TxtHidRebind3.Value = "";
        TxtPackage4.Text = "";
        DdlPackageRat4.ClearSelection();
        TxtSelrate4.Value = "";
        TxtHidRebind4.Value = "";
        TxtPackage5.Text = "";
        DdlPackageRat5.ClearSelection();
        TxtSelrate5.Value = "";
        TxtHidRebind5.Value = "";
        TxtPackage6.Text = "";
        DdlPackageRat6.ClearSelection();
        TxtSelrate6.Value = "";
        TxtHidRebind6.Value = "";
        TxtPackage7.Text = "";
        DdlPackageRat7.ClearSelection();
        TxtSelrate7.Value = "";
        TxtHidRebind7.Value = "";
        TxtPackage8.Text = "";
        DdlPackageRat8.ClearSelection();
        TxtSelrate8.Value = "";
        TxtHidRebind8.Value = "";
        TxtPackage9.Text = "";
        DdlPackageRat9.ClearSelection();
        TxtSelrate9.Value = "";
        TxtHidRebind9.Value = "";
        txtProviderRemarks.Value = "";
        txttcost.Value = "";
        Txttcostwords.Text = "";
        txtRelatedRefNo.Text = "";
        GV_RelRefNo.DataSource = "";
        GV_RelRefNo.DataBind();
        txtremark8.Text = "";
        hdnCardNo.Value = "";
        HidTpaid.Value = "";


    }

    private bool PreauthFinalValidation()
    {
        //long num;
        //bool isempid = false;

        
        //END
        //if (txtFamilyCardNo.Text.Trim().Length < 1)
        //{
        //    lblMessage.Text = "Please Enter Family Card No !!";
        //    return false;
        //}
        //else if (DdlProvider.SelectedIndex < 1)
        //{
        //    lblMessage.Text = "Please Select Tpa/Payer !!";
        //    return false;
        //}
        //else if (DDLtpaZone.SelectedIndex < 1)
        //{
        //    lblMessage.Text = "Please Select Payer Zone !!";
        //    return false;
        //}
        //else if (txtPatientName.Value.Trim().Length < 3)
        //{
        //    lblMessage.Text = "Please Enter Patient Name !!";
        //    return false;
        //}
        //else if (txtDateOfBirth.Value.Trim().Length < 10 && txtage.Value.Trim().Length < 1)
        //{
        //    lblMessage.Text = "Please Enter Date Of Birth(DD/MM/YYYY) or Age(in num)!!";
        //    return false;
        //}
        //else if (txtage.Value.Trim().Length > 0 && !Int64.TryParse(txtage.Value.Trim(), out num))
        //{
        //    lblMessage.Text = "Please Enter Age In Number !!";
        //    return false;
        //}
        //else if (TxtPostalCodeTB.Text.Trim().Length < 6)
        //{
        //    lblMessage.Text = "Please Enter Postal Code(6 digit)!!";
        //    return false;
        //}
        //else if (!Int64.TryParse(TxtPostalCodeTB.Text.Trim(), out num))
        //{
        //    lblMessage.Text = "Please Enter Postal Code in Numbers !!";
        //    return false;
        //}
        //else if (txtAddress.Value.Trim().Length < 3)
        //{
        //    lblMessage.Text = "Please Enter Address !!";
        //    return false;
        //}
        //else if (txtMobileNo.Value.Trim().Length < 10)
        //{
        //    lblMessage.Text = "Please Enter moblie No(10 digit)!!";
        //    return false;
        //}
        //else if (!Int64.TryParse(txtMobileNo.Value.Trim(), out num))
        //{
        //    lblMessage.Text = "Please Enter Mobile No. in Numbers !!";
        //    return false;
        //}
        //else if (txtPatientIPNo.Value.Trim().Length < 3)
        //{
        //    lblMessage.Text = "Please Enter Patient IP No !!";
        //    return false;
        //}
        //else if (ddlReferrer.SelectedIndex < 1)
        //{
        //    lblMessage.Text = "Please Select Referrer Type !!";
        //    return false;
        //}
        //else if (txtempdiagnocenter.Text == "Enter Referred Hospital" || TxtHospCode1.Value.Length < 3)
        //{
        //    lblMessage.Text = "Please Enter Referred Hospital !!";
        //    return false;
        //}

        if (TxtTPAID.Text.ToLower().Contains("covid"))
        {
            lblMessage.Text = "Pending from LO.";
            return false;
        }

        if (decrefno != null && (decrefno.Length > 31))
        {
            lblMessage.Text = "Invalid RefNo.";
            return false;
        }
        if (decrefno.ToLower().Contains("error"))
        {
            lblMessage.Text = "Invalid RefNo.";
            return false;
        }

        if (txtCCWD.Value.Trim().Length < 3)
        {
            lblMessage.Text = "Please Enter Chief Complaints with Duration.";
            return false;
        }
        else if (txtCCWD.Value.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtCCWD.Value))
        {
            lblMessage.Text = specialCharError + " in Chief Complaints with Duration.";
            return false;
        }
        else if (txtPHOPA.Value.Trim().Length < 3)
        {
            lblMessage.Text = "Please Enter Past History of Present Ailment.";
            return false;
        }
        else if (txtPHOPA.Value.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtPHOPA.Value))
        {
            lblMessage.Text = specialCharError + " in Past History of Present Ailment.";
            return false;
        }
        else if (txtRevFiendings.Value.Trim().Length < 3)
        {
            lblMessage.Text = "Please Enter Relevant Findings.";
            return false;
        }
        else if (txtRevFiendings.Value.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtRevFiendings.Value))
        {
            lblMessage.Text = specialCharError + " in Relevant Findings.";
            return false;
        }
        else if (txtdiagnosis.Text.Trim().Length < 3)
        {
            lblMessage.Text = "Please Enter Diagnosis.";
            return false;
        }
        else if (txtdiagnosis.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtdiagnosis.Text))
        {
            lblMessage.Text = specialCharError + " in Diagnosis.";
            return false;
        }
        else if((TxtPackage.Text.Trim().Length < 3) || (TxtPackage.Text.Trim() == "Enter at least 3 Character of Package Name"))
        {
            lblMessage.Text = "Please Enter the Treatment/Procedure Package1.";
            return false;
        }        
        else if (txttcost.Value.Trim().Length < 2)
        {
            lblMessage.Text = "Please Enter Treatment Cost.";
            return false;
        }
        else if (txttcost.Value.Trim().Length > 0 && !objHelperBAL.checkNumeric(txttcost.Value.Trim()))
        {
            lblMessage.Text = "Please Enter Treatment Cost in Numbers.";
            return false;
        }
        else if (Txttcostwords.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(Txttcostwords.Text.Trim()))
        {
            lblMessage.Text = specialCharError + " in Cost (In Words).";
            return false;
        }
        else if (txtProviderRemarks.Value.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtProviderRemarks.Value))
        {
            lblMessage.Text = specialCharError + " in Provider Remarks.";
            return false;
        }
        else if (txtRelatedRefNo.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtRelatedRefNo.Text))
        {
            lblMessage.Text = specialCharError + " in Earlier Related Preauth Ref. No.";
            return false;
        }
	else if (txtregno.Value.Trim().Length < 3)
        {
            lblMessage.Text = "Please Enter Doctor Registration No.";
            txtregno.Focus();
            return false;
        }
        else if (txtregno.Value.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtregno.Value.Trim()))
        {
            lblMessage.Text = specialCharError + " in Doctor Registration No.";
            return false;
        }


        //Added by karthi on 28/04/2014 - upload  files
        FileUpload[] uploadfileControls = { fupUploadFiles1, fupUploadFiles2, File1, File2, File3, File4, File5, File6, File7, File8 };
        string chkname = "";
        string refno = string.Empty;
        if (decrefno != null)
        {
            refno = decrefno.ToString().Trim();
        }
        Int32 filechk = 0;
        if (decrefno != null && decreqtype == null)
        {
            for (int i = 2; i < 6; i++)
            {
                if (uploadfileControls[i].HasFile)
                {
                    filechk = 1;
                    break;
                }
            }
            if (filechk == 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Upload File(s).');", true);
                return false;
            }
        }

        for (int i = 0; i < 10; i++)
        {
            if (uploadfileControls[i].PostedFile != null)
            {
                chkname = System.IO.Path.GetFileName(uploadfileControls[i].PostedFile.FileName);
                if (chkname != "")
                {
                    for (int k = 0; k < 10; k++)
                    {
                        if (i != k && uploadfileControls[k].PostedFile != null)
                        {
                            if (uploadfileControls[i].PostedFile.FileName.ToLower().Equals(uploadfileControls[k].PostedFile.FileName.ToLower()))
                            {
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The fileName " + uploadfileControls[k].PostedFile.FileName + " contains dupliacte....');", true);
                                return false;
                            }
                        }
                    }
                    if (uploadfileControls[i].PostedFile.FileName.Length > upload_filelength)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The fileName " + uploadfileControls[i].PostedFile.FileName + " length should be less than or equal to " + upload_filelength + ". Please rename and upload... !!!');", true);
                        return false;
                    }
                    // preauth draft
                    if (decreqtype == null && (LBFile1.Text.ToLower().Equals(refno.ToLower() + "_1_" + uploadfileControls[i].PostedFile.FileName.ToLower()) || LBFile2.Text.ToLower().Equals(refno.ToLower() + "_1_" + uploadfileControls[i].PostedFile.FileName.ToLower())))
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The fileName already uploaded....');", true);
                        return false;
                    }
                    if ((uploadfileControls[i].PostedFile.ContentLength > 0) && (uploadfileControls[i].PostedFile.ContentLength < UploadFileMaxSize))
                    {
                        //string fileExt = System.IO.Path.GetExtension(uploadfileControls[i].PostedFile.FileName);
                        if (objUnZipFile.CheckFileExtension(uploadfileControls[i]) == false)
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Only pdf, jpg and jpeg File Format is Allowed. Please check file " + uploadfileControls[i].PostedFile.FileName + ".');", true);
                            return false;
                        }
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('File cannot be uploaded...Size should be less than " + Uploadinmb + " MB.');", true);
                        return false;
                    }
                }
            }

        }

        //TextBox[] FileRemarksArr = { txtremark1, txtremark2, txtremark3, txtremark4, txtremark5, txtremark6, txtremark7, txtremark8 };
        //for (int i = 0; i < 5; i++)
        //{
        //    if (FileRemarksArr[i].Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(FileRemarksArr[i].Text.Trim()))
        //    {
        //        lblMessage.Text = specialCharError + " in File Remarks " + (i + 1) + ".";
        //        return false;
        //    }
        //}

        TextBox[] spRemarks = { txtremark1, txtremark2, txtremark3, txtremark4, txtremark5, txtremark6, txtremark7, txtremark8 };
        for (int i = 0; i < 8; i++)
        {
            if (spRemarks[i].Text.Trim().Length > 0 && spRemarks[i].Enabled == true)
            {
                if (!objHelperBAL.checkSpecialChar(spRemarks[i].Text.Trim()))
                {
                    lblMessage.Text = specialCharError + " in File Remarks" + (i +1) + ".";
                    return false;
                }
            }
        }

        return true;
        

    }

    private void FillReRequestDetails(string vrefno)
    {
        objOPPreAuthBAL = new OPPreAuthBAL();
        DataTable MembDt = null;
        DataTable Dtpackage1 = null;
        DataTable Dtpackage2 = null;
        DataTable Dtpackage3 = null;
        DataTable Dtpackage4 = null;
        DataTable Dtpackage5 = null;
        objHelperBAL = new HelperBAL();
        string entitycode = Convert.ToString(Session["entitycode"]);
        string entitytype = Convert.ToString(Session["entitytype"]);
        string Histid = "";
        string preauthstatus = "";
        string tparesponse = "";
        ImageButton1.Visible = false;
        btnSrchCardNo.Visible = false;
        string mastertypecode = "DCPRE";
        string mastertypeentitycode = "HSPRINT";
        objMasterTypeBAL = new MasterTypeBAL();
        try
        {
            string IsDcPreauthEnable = objMasterTypeBAL.GetMasterTypeDataSet(mastertypecode, mastertypeentitycode);
            MembDt = new DataTable();
            MembDt = objOPPreAuthBAL.FillReRequestDetails(entitycode, vrefno, IsDcPreauthEnable,entitytype);
            if (MembDt.Rows.Count > 0)
            {
                DataRow odr = MembDt.Rows[0];
                LBLRefId.Text = vrefno;
                txtPatientName.Value = Convert.ToString(odr["PR_NAME"]);
                txtPatientName.Disabled = true;

                if (ddlCmchisType.Items.FindByValue(odr["CMCHIS_TYPE"].ToString().Trim()) != null)
                {
                    ddlCmchisType.ClearSelection();
                    ddlCmchisType.Items.FindByValue(odr["CMCHIS_TYPE"].ToString().Trim()).Selected = true;
                }

                string[] age = Convert.ToString(odr["PR_AGE"]).Split(' ');
                if (age.Length == 2)
                {
                    txtage.Value = age[0].Trim();
                    if (DDlage.Items.FindByText(age[1].Trim()) != null)
                    {
                        DDlage.ClearSelection();
                        DDlage.Items.FindByText(age[1].Trim()).Selected = true;
                    }
                }
                string gender = Convert.ToString(odr["PR_SEX"]);
                if (ddlGender.Items.FindByText(gender) != null)
                {
                    ddlGender.Items.FindByText(gender).Selected = true;
                }
                ddlmastercast.Items.AddRange(objHelperBAL.GetCaste());
                string caste = Convert.ToString(odr["MEMBCATEGORY"]);
                if (ddlmastercast.Items.FindByText(caste) != null)
                {
                    ddlmastercast.Items.FindByText(caste).Selected = true;
                }
                ddlMaritalStatus.Items.AddRange(objHelperBAL.GetMaritalStatus());
                string martialstatus = Convert.ToString(odr["MARITAL_STATUS"]);
                if (ddlMaritalStatus.Items.FindByText(martialstatus) != null)
                {
                    ddlMaritalStatus.Items.FindByText(martialstatus).Selected = true;
                }
                string IsChild = Convert.ToString(odr["IS_CHILD"]);
                if (IsChild.Equals("True"))
                {
                    ddlIsChild.SelectedItem.Value = "1";
                }
                else if (IsChild.Equals("False"))
                {
                    ddlIsChild.SelectedItem.Value = "0";
                }
                // Lblpayerzone.Text = Convert.ToString(odr["TPAZONE"]);
                string tpacode = Convert.ToString(odr["TPACODE"]);
                TxtTPAID.Text = odr["PR_TPAID"].ToString();
                txtFamilyCardNo.Text = odr["PR_POLNO"].ToString();

                //Added by Nithya on 19/11/2014 - enrolmentType
                if (!String.IsNullOrEmpty(odr["enrolmentTypeID"].ToString()))
                {
                    hidEnrolmentType.Value = odr["enrolmentTypeID"].ToString();
                    txtEnrolmentTypeDesc.Value = odr["EnrolementTypeDescDisp"].ToString();
                }
                else
                {
                    hidEnrolmentType.Value = "0";
                    txtEnrolmentTypeDesc.Value = "None";
                }
                //Added by Nithya on 27/12/2018 - pmjay flag
                if (!String.IsNullOrEmpty(odr["PmjayFlagID"].ToString()))
                {
                    hidPmjayFlag.Value = odr["PmjayFlagID"].ToString();
                    lblPmjayFlag.Text = odr["PmjayFlagDescDisp"].ToString();
                }
                else
                {
                    hidPmjayFlag.Value = "0";
                    lblPmjayFlag.Text = "NOT MAPPED";
                }
                //Added by Nithya on 10/01/2018 - Aadhaar Seeding
                lblAadhaarSeeding.Text = odr["AADHAARSEEDING"].ToString() == "Y" ? "Yes" : "No";
                hidAadhaarSeeding.Value = Convert.ToString(odr["AADHAARSEEDING"]).Trim();

                if (odr["FirstPreAuthSubmit1"] != DBNull.Value)
                {
                    lblFirstSubmitTime.Text = odr["FirstPreAuthSubmit1"].ToString();
                }

                //Added by Karthick Aadhar Card No on 19/01/2015
                //txtAadharCardNo.Text = odr["AADHAR_CARD_NO"].ToString();
                ViewState["AADHAR_CARD_NO"] = odr["AADHAR_CARD_NO"].ToString();
                //txtAadharCardNo.Enabled = false;
                //ddlRelationWithHead.Items.FindByValue("M").Selected = true;
                txtMobileNo.Value = Convert.ToString(odr["PR_MOBILE"]);
                //txtcardtype.Text = Convert.ToString(odr["PR_POLTYPE"]);
                //txtpolno.Value = Convert.ToString(odr["PR_POLNO"]);
                txtAddress.Value = Convert.ToString(odr["PR_ADD"]);
                txtMail.Value = Convert.ToString(odr["PR_MAILID"]);
                txtPatientIPNo.Value = Convert.ToString(odr["PATIENT_IP_NO"]);
                txtInsurComp.Text = odr["PR_INSCOMP"].ToString();
                string TPACodeY = odr["PR_TPA"].ToString();
                GetAffiliatedProvider();
                if (DdlProvider.Items.FindByValue(tpacode) != null)
                {
                    DdlProvider.Enabled = false;
                    DdlProvider.ClearSelection();
                    DdlProvider.Items.FindByValue(tpacode).Selected = true;
                }
                fillZone();

                if (DDLtpaZone.Items.FindByValue(odr["TPAZONE"].ToString()) != null)
                {
                    DDLtpaZone.ClearSelection();
                    DDLtpaZone.Items.FindByValue(odr["TPAZONE"].ToString()).Selected = true;
                }
                ViewState["historyid"] = odr["HIST_TABLE_SIZE"].ToString().Trim();

                //    txtCardIssueDate.Value = Convert.ToString(odr["TOKEN_VAL1"]);                             req
                //    txtEmpID.Value = Convert.ToString(odr["PR_CORPID"]);

                txtAddress.Value = odr["PR_ADD"].ToString();
                string relation = Convert.ToString(odr["RELATION"]);
                ddlRelationWithHead.Items.AddRange(objHelperBAL.GetRelation());
                if (relation.Trim().Length > 2 & relation.Contains("|"))
                {
                    string r_code = Convert.ToString(relation.Split('|').GetValue(0));
                    if (ddlRelationWithHead.Items.FindByValue(r_code) != null)
                    {
                        ddlRelationWithHead.ClearSelection();
                        ddlRelationWithHead.Items.FindByValue(r_code).Selected = true;
                    }
                }
                txtFamilyHeadName.Value = odr["FAMILY_HEAD_NAME"].ToString();
                txtCardIssueDate.Value = odr["CARD_ISSUE_DATE1"].ToString();

                TxtVillage.Text = Convert.ToString(odr["VILLAGE"]);

                TxtDistrict.Text = Convert.ToString(odr["DISTRICT"]);
                TxtState.Text = Convert.ToString(odr["state"]);
                TxtCityTB.Text = odr["CITY"].ToString();
                TxtCountryTB.Text = odr["COUNTRY"].ToString();
                TxtPostalCodeTB.Text = odr["POSTCODE"].ToString();
                if (ddlFamilyCardType.Items.FindByText(Convert.ToString(odr["FAMILYCARDTYPE"])) != null)
                {
                    ddlFamilyCardType.Items.FindByText(Convert.ToString(odr["FAMILYCARDTYPE"])).Selected = true;
                }
                if (ddlFamilyType.Items.FindByText(Convert.ToString(odr["FAMILYTYPE"])) != null)
                {
                    ddlFamilyType.Items.FindByText(Convert.ToString(odr["FAMILYTYPE"])).Selected = true;
                }

                txtDateOfBirth.Value = odr["DATE_OF_BIRTH1"].ToString();
                txtDateReportingNWH.Value = odr["DATE_REPORTING_NWH1"].ToString();
                txtCardIssueDate.Value = odr["CARD_ISSUE_DATE1"].ToString();
                txtFamilyHeadName.Value = odr["FAMILY_HEAD_NAME"].ToString();
                //    //Referrer Details
                FillRereralDetails(DdlProvider.SelectedItem.Value);
                ddlReferrer.ClearSelection();
                try
                {
                    if (odr["REFERAL_TYPE"].ToString().Trim().Length > 0)
                        ddlReferrer.Items.FindByText(odr["REFERAL_TYPE"].ToString()).Selected = true;
                }
                catch (Exception Ex)
                {
                    if (odr["REFERAL_TYPE"].ToString().Trim().Length > 0)
                        ddlReferrer.Items.FindByValue(odr["REFERAL_TYPE"].ToString()).Selected = true;
                }
                txtreferaldate.Value = odr["DATE_OF_REFERAL1"].ToString();
                TxtReferalId.Text = odr["REFERRER_ID"].ToString();

                txtReferrerRemarks.Text = odr["REFERRER_REMARKS"].ToString();
                TxtHospCode1.Value = odr["REF_HOSPCODE"].ToString();
                //string hospname = objOPPreAuthBAL.GetHospitalName(TxtHospCode1.Value);
                txtempdiagnocenter.Text = odr["REF_HOSPNAME"].ToString(); 
                txtlocation.Value = odr["REF_HOSPCODE_LOC"].ToString();
                txtdoagnocenteradd.Value = odr["REF_HOSPCODE_ADD"].ToString();
                txtcontactno.Value = odr["REF_HOSPCODE_PHNO"].ToString();
                txtrefdoctor.Value = odr["REF_DOCTOR"].ToString();
                txtrefdoctorname.Value = odr["DOCTORREGNO"].ToString();

                // Patient medical Information

                txtCCWD.Value = odr["ADAILMENT"].ToString();
                txtPHOPA.Value = odr["DURADALIMENT"].ToString();
                txtRevFiendings.Value = odr["RELAVENTCLINFIND"].ToString();
                txtdiagnosis.Text = odr["EARHISOFAILMENT"].ToString();
                //if (odr["ICD1"] != "")
                //{
                //    TxtICD1.Text = odr["ICD1"].ToString();
                //}
                //if (odr["ICD2"] != "")
                //{
                //    TxtICD2.Text = odr["ICD2"].ToString();
                //}
                //if (odr["ICD3"] != "")
                //{
                //    TxtICD3.Text = odr["ICD3"].ToString();
                //}
                if (odr["ICD4"].ToString() != "")
                {
                    TxtICD4.Text = odr["ICD4"].ToString();
                }


                //    txtregno.Value = odr["PATIENTID"].ToString();
                txtFromDate.Value = odr["ADATE1"].ToString();
                TxtDocName.Text = odr["TREATDOCTOR"].ToString();
                txtregno.Value = odr["DOCTORREGNO1"].ToString();
                Histid = Convert.ToString(ViewState["historyid"]);

                if ((odr["PACKAGE_PRO"].ToString().Length > 3) && (odr["PACKAGE_RATE"].ToString().Length > 1))
                {
                    TxtPackage.Text = odr["PACKAGE_PRO"].ToString();

                    DdlPackageRate.Items.Insert(0, "Select");
                    DdlPackageRate.Items[0].Value = "Select";

                    DdlPackageRate.Items.Insert(1, odr["PACKAGE_RATE"].ToString());
                    DdlPackageRate.Items[1].Value = odr["PACKAGE_RATE"].ToString();
                    DdlPackageRate.Items[1].Selected = true;

                    TxtHidRebind.Value = odr["PACKAGE_RATE"].ToString();
                    TxtSelrate.Value = odr["PACKAGE_RATE"].ToString();
                }

                if ((odr["PACKAGE_PROC2"].ToString().Length > 3) && (odr["PACKAGE_PROC2"].ToString().Length > 1))
                {
                    TxtPackage1.Text = odr["PACKAGE_PROC2"].ToString();
                    DdlPackageRat1.Items.Insert(0, "Select");
                    DdlPackageRat1.Items[0].Value = "Select";
                    DdlPackageRat1.Items.Insert(1, odr["PACKAGE_RATE2"].ToString());
                    DdlPackageRat1.Items[1].Value = odr["PACKAGE_RATE2"].ToString();
                    DdlPackageRat1.Items[1].Selected = true;
                    TxtHidRebind1.Value = odr["PACKAGE_RATE2"].ToString();
                    TxtSelrate1.Value = odr["PACKAGE_RATE2"].ToString();
                }
                if ((odr["PACKAGE_PROC3"].ToString().Length > 3) && (odr["PACKAGE_RATE3"].ToString().Length > 1))
                {
                    TxtPackage2.Text = odr["PACKAGE_PROC3"].ToString();
                    DdlPackageRat2.Items.Insert(0, "Select");
                    DdlPackageRat2.Items[0].Value = "Select";
                    DdlPackageRat2.Items.Insert(1, odr["PACKAGE_RATE3"].ToString());
                    DdlPackageRat2.Items[1].Value = odr["PACKAGE_RATE3"].ToString();
                    DdlPackageRat2.Items[1].Selected = true;
                    TxtHidRebind2.Value = odr["PACKAGE_RATE3"].ToString();
                    TxtSelrate2.Value = odr["PACKAGE_RATE3"].ToString();
                }
                if ((odr["PACKAGE_PROC4"].ToString().Length > 3) && (odr["PACKAGE_RATE4"].ToString().Length > 1))
                {
                    TxtPackage3.Text = odr["PACKAGE_PROC4"].ToString();
                    DdlPackageRat3.Items.Insert(0, "Select");
                    DdlPackageRat3.Items[0].Value = "Select";
                    DdlPackageRat3.Items.Insert(1, odr["PACKAGE_RATE4"].ToString());
                    DdlPackageRat3.Items[1].Value = odr["PACKAGE_RATE4"].ToString();
                    DdlPackageRat3.Items[1].Selected = true;
                    TxtHidRebind3.Value = odr["PACKAGE_RATE4"].ToString();
                    TxtSelrate3.Value = odr["PACKAGE_RATE4"].ToString();
                }
                if ((odr["PACKAGE_PROC5"].ToString().Length > 3) && (odr["PACKAGE_RATE5"].ToString().Length > 1))
                {
                    TxtPackage4.Text = odr["PACKAGE_PROC5"].ToString();
                    DdlPackageRat4.Items.Insert(0, "Select");
                    DdlPackageRat4.Items[0].Value = "Select";
                    DdlPackageRat4.Items.Insert(1, odr["PACKAGE_RATE5"].ToString());
                    DdlPackageRat4.Items[1].Value = odr["PACKAGE_RATE5"].ToString();
                    DdlPackageRat4.Items[1].Selected = true;

                    TxtHidRebind4.Value = odr["PACKAGE_RATE5"].ToString();
                    TxtSelrate4.Value = odr["PACKAGE_RATE5"].ToString();
                }
                if ((odr["PACKAGE_PROC6"].ToString().Length > 3) && (odr["PACKAGE_RATE6"].ToString().Length > 1))
                {
                    TxtPackage5.Text = odr["PACKAGE_PROC6"].ToString();
                    DdlPackageRat5.Items.Insert(0, "Select");
                    DdlPackageRat5.Items[0].Value = "Select";
                    DdlPackageRat5.Items.Insert(1, odr["PACKAGE_RATE6"].ToString());
                    DdlPackageRat5.Items[1].Value = odr["PACKAGE_RATE6"].ToString();
                    DdlPackageRat5.Items[1].Selected = true;

                    TxtHidRebind5.Value = odr["PACKAGE_RATE6"].ToString();
                    TxtSelrate5.Value = odr["PACKAGE_RATE6"].ToString();
                }
                if ((odr["PACKAGE_PROC7"].ToString().Length > 3) && (odr["PACKAGE_RATE7"].ToString().Length > 1))
                {
                    TxtPackage6.Text = odr["PACKAGE_PROC7"].ToString();
                    DdlPackageRat6.Items.Insert(0, "Select");
                    DdlPackageRat6.Items[0].Value = "Select";
                    DdlPackageRat6.Items.Insert(1, odr["PACKAGE_RATE7"].ToString());
                    DdlPackageRat6.Items[1].Value = odr["PACKAGE_RATE7"].ToString();
                    DdlPackageRat6.Items[1].Selected = true;

                    TxtHidRebind6.Value = odr["PACKAGE_RATE7"].ToString();
                    TxtSelrate6.Value = odr["PACKAGE_RATE7"].ToString();
                }
                if ((odr["PACKAGE_PROC8"].ToString().Length > 3) && (odr["PACKAGE_RATE8"].ToString().Length > 1))
                {
                    TxtPackage7.Text = odr["PACKAGE_PROC8"].ToString();
                    DdlPackageRat7.Items.Insert(0, "Select");
                    DdlPackageRat7.Items[0].Value = "Select";
                    DdlPackageRat7.Items.Insert(1, odr["PACKAGE_RATE8"].ToString());
                    DdlPackageRat7.Items[1].Value = odr["PACKAGE_RATE8"].ToString();
                    DdlPackageRat7.Items[1].Selected = true;

                    TxtHidRebind7.Value = odr["PACKAGE_RATE8"].ToString();
                    TxtSelrate7.Value = odr["PACKAGE_RATE8"].ToString();
                }
                if ((odr["PACKAGE_PROC9"].ToString().Length > 3) && (odr["PACKAGE_RATE9"].ToString().Length > 1))
                {
                    TxtPackage8.Text = odr["PACKAGE_PROC9"].ToString();
                    DdlPackageRat8.Items.Insert(0, "Select");
                    DdlPackageRat8.Items[0].Value = "Select";
                    DdlPackageRat8.Items.Insert(1, odr["PACKAGE_RATE9"].ToString());
                    DdlPackageRat8.Items[1].Value = odr["PACKAGE_RATE9"].ToString();
                    DdlPackageRat8.Items[1].Selected = true;
                    TxtHidRebind8.Value = odr["PACKAGE_RATE9"].ToString();
                    TxtSelrate8.Value = odr["PACKAGE_RATE9"].ToString();
                }
                if ((odr["PACKAGE_PROC10"].ToString().Length > 3) && (odr["PACKAGE_RATE10"].ToString().Length > 1))
                {
                    TxtPackage9.Text = odr["PACKAGE_PROC10"].ToString();
                    DdlPackageRat9.Items.Insert(0, "Select");
                    DdlPackageRat9.Items[0].Value = "Select";
                    DdlPackageRat9.Items.Insert(1, odr["PACKAGE_RATE10"].ToString());
                    DdlPackageRat9.Items[1].Value = odr["PACKAGE_RATE10"].ToString();
                    DdlPackageRat9.Items[1].Selected = true;

                    TxtHidRebind9.Value = odr["PACKAGE_RATE10"].ToString();
                    TxtSelrate9.Value = odr["PACKAGE_RATE10"].ToString();
                }

                hidHospRequest.Value = odr["HOSPREQUEST"].ToString(); //Added by Nithya on 5/11/2015 - canel with need more info
                preauthstatus = odr["preauthstatus"].ToString();
                tparesponse = odr["tparesponse"].ToString();
                //Commented by Nithya on 29-9-2015 - procedure capping
                //txttcost.Value = odr["TREATMENTCOST"].ToString();
                //Txttcostwords.Text = odr["TCINWORDS"].ToString();
                //HidCostWords.Value = odr["TCINWORDS"].ToString();
                txtProviderRemarks.Value = odr["PROVIDER_REMARKS"].ToString();
               
				//Added by Nithya on 29-9-2015 - procedure capping
                txtTotalAppAmt.Value = odr["TOTALAPPAMOUNT"].ToString(); //Added by Nithya on 27/10/2014 - Procedure Capping
                double totalPackageRate = 0;
                
                DropDownList[] ddlpackgeRate = new DropDownList[] { DdlPackageRate, DdlPackageRat1, DdlPackageRat2, DdlPackageRat3, DdlPackageRat4, DdlPackageRat5, DdlPackageRat6, DdlPackageRat7, DdlPackageRat8, DdlPackageRat9 };
                for (int i = 0; i < ddlpackgeRate.Length; i++)
                {
                    totalPackageRate += ddlpackgeRate[i].SelectedValue != "" ? Convert.ToDouble(ddlpackgeRate[i].SelectedValue) : 0;
                }
                txttcost.Value = Convert.ToString(totalPackageRate - Convert.ToDouble(txtTotalAppAmt.Value));
                Page.ClientScript.RegisterStartupScript(this.GetType(), "calScript", "CalculateTrCost();", true);
                

                FileUpload[] FileControlsArr = { File1, File2, File3, File4, File5, File6, File7, File8 };
                TextBox[] FileRemarksArr ={ txtremark1, txtremark2, txtremark3, txtremark4, txtremark5, txtremark6, txtremark7, txtremark8 };

                //for (int i = 0; i < 8; i++)
                //{
                //    if (odr[FileControlsArr[i].ID].ToString().Length > 3)
                //    {
                //        //FileControlsArr[i].Enabled = false;
                //        //FileRemarksArr[i].Enabled = false;
                //    }
                //}

                if (odr["FILE3"].ToString().Length > 3)
                {
                    txtremark1.Text = odr["REMARKS3"].ToString();
                    File1.Enabled = false;
                    txtremark1.Enabled = false;
                }
                if (odr["FILE4"].ToString().Length > 3)
                {
                    txtremark2.Text = odr["REMARKS4"].ToString();
                    File2.Enabled = false;
                    txtremark2.Enabled = false;
                }
                if (odr["FILE5"].ToString().Length > 3)
                {
                    txtremark3.Text = odr["REMARKS5"].ToString();
                    File3.Enabled = false;
                    txtremark3.Enabled = false;
                }
                if (odr["FILE6"].ToString().Length > 3)
                {
                    txtremark4.Text = odr["REMARKS6"].ToString();
                    File4.Enabled = false;
                    txtremark4.Enabled = false;
                }
                if (odr["FILE7"].ToString().Length > 3)
                {
                    File5.Enabled = false;
                    txtremark5.Text = odr["REMARKS7"].ToString();
                    txtremark5.Enabled = false;
                }
                if (odr["FILE8"].ToString().Length > 3)
                {
                    File6.Enabled = false;
                    txtremark6.Text = odr["REMARKS8"].ToString();
                    txtremark6.Enabled = false;
                }
                if (odr["FILE9"].ToString().Length > 3)
                {
                    File7.Enabled = false;
                    txtremark7.Text = odr["REMARKS9"].ToString();
                    txtremark7.Enabled = false;
                }
                if (odr["FILE10"].ToString().Length > 3)
                {
                    File8.Enabled = false;
                    txtremark8.Text = odr["REMARKS10"].ToString();
                    txtremark8.Enabled = false;
                }

            }
            DisableControls();
            FillPreauthEarlierRefno(vrefno);
            //TR_Requesttype.Visible = true;
            objHelperBAL = new HelperBAL();
            ListItem[] hospstatus = objHelperBAL.GetHospitalStatus();
            if ((preauthstatus == "APPROVED") || (preauthstatus == "ENHANCED") || (preauthstatus == "ENHANCE") || (preauthstatus == "RECOMMENDED") || (preauthstatus == "ACKNOWLEDGED") || (preauthstatus == "NO COMMENT"))
            {
                foreach (ListItem item in hospstatus)
                {
                    if (item.Value.Equals("4"))
                    {
                        //  LblReqType.Text = item.Text;
                        RadioButtonList1.Items.Add(item.Text);
                        break;
                    }
                }
            }
            else if (((preauthstatus == "DENIED") && (tparesponse.Length > 3)) || (preauthstatus == "RECONSIDER") || (preauthstatus == "NOT ENTITLED") || (preauthstatus == "ENHANCE-DENIED"))
            {
                foreach (ListItem item in hospstatus)
                {
                    if (item.Value.Equals("5"))
                    {
                        RadioButtonList1.Items.Add(item.Text);
                        break;
                    }
                }
            }
            else if (((preauthstatus == "NEED MORE INFO") && (tparesponse.Length > 3)) || ((preauthstatus == "INFO SUBMITTED") && (tparesponse.Length < 3)))
            {
                //foreach (ListItem item in hospstatus)
                //{
                //    if (item.Value.Equals("3"))
                //    {
                //        RadioButtonList1.Items.Add(item.Text);
                //        break;
                //    }
                //}
                //Added by Nithya on 21/4/2015 - cancel with need more info 
                if (hidHospRequest.Value == "CANCEL")
                {
                    foreach (ListItem item in hospstatus)
                    {
                        if (item.Value.Equals("10"))
                        {
                            RadioButtonList1.Items.Add(item.Text);
                            break;
                        }
                    }
                }
                else
                {
                    foreach (ListItem item in hospstatus)
                    {
                        if (item.Value.Equals("3"))
                        {
                            RadioButtonList1.Items.Add(item.Text);
                            break;
                        }
                    }
                }
            }
            else if (preauthstatus == "SUBMITTED")
            {
                btnpreauthsubmit.Visible = false;
                foreach (ListItem item in hospstatus)
                {
                    if ((item.Value.Equals("1")) || (item.Value.Equals("2")))
                    {
                        RadioButtonList1.Items.Add(item.Text);
                        RadioButtonList1.Visible = true;
                        break;
                    }
                }

            }
            else if (preauthstatus == "EMERGENCY")
            {
                foreach (ListItem item in hospstatus)
                {
                    if (item.Value.Equals("2"))
                    {
                        RadioButtonList1.Items.Add(item.Text);
                        break;
                    }
                }
            }
            else if (preauthstatus == "REFERRAL")
            {
                foreach (ListItem item in hospstatus)
                {
                    if ((item.Value.Equals("2")) || (item.Value.Equals("6")))
                    {
                        RadioButtonList1.Items.Add(item.Text);
                        break;
                    }
                }
            }
            else if ((preauthstatus == "CASHLESS REQUEST") || (preauthstatus == "ACCEPTED") || ((preauthstatus == "NEED MORE INFO") && (tparesponse.Length < 3)) || ((preauthstatus == "INFO SUBMITTED") && (tparesponse.Length > 3)))
            {
                foreach (ListItem item in hospstatus)
                {
                    if ((item.Value.Equals("7")) || (item.Value.Equals("8")) || (item.Value.Equals("9")))
                    {
                        RadioButtonList1.Items.Add(item.Text);
                        break;
                    }
                }
            }
            else if ((preauthstatus == "CANCELLED") || (preauthstatus == "DENIED"))
            {
                // BtnSubmit.Visible = false;
            }
            else if (preauthstatus == "EMERGENCY APPROVED")
            {
                foreach (ListItem item in hospstatus)
                {
                    if ((item.Value.Equals("1")))
                    {
                        RadioButtonList1.Items.Add(item.Text);
                        RadioButtonList1.Visible = true;
                        //break;
                    }
                    if (item.Value.Equals("2"))
                    {
                        RadioButtonList1.Items.Add(item.Text);
                        RadioButtonList1.Visible = true;
                        break;
                    }
                }
            }
            //TR_Requesttype.Visible = false;
        }
		catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("FillReRequestDetails ->  " + vrefno + "-" + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("FillReRequestDetails ->  " + vrefno + "-" + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
        finally
        {
            if (MembDt != null)
            {
                MembDt.Dispose();
            }
            objOPPreAuthBAL = null;
        }
    }

    private void UpdateReRequest()
    {
        string pmjayDateFormat = "yyyy-MM-dd HH:mm:ss";
        string trnDate = DateTime.Now.ToString(pmjayDateFormat);

        objOPPatientInfoDetailsBO = new OPPatientInfoDetailsBO();
        objOPPatientMedicalDetailBO = new OPPatientMedicalDetailBO();
        objOPHospitalDetailsBO = new OPHospitalDetailsBO();
        objOPTPADetailsBO = new OPTPADetailsBO();
        objOPPPNPatientAdditionalInfoBO = new OPPPNPatientAdditionalInfoBO();
        objOPBrowserBO = new OPBrowserBO();
        objOPPreAuthBAL = new OPPreAuthBAL();
        objHelperDateUI = new HelperDateUI();
        objHelperBAL = new HelperBAL();
        BrowserBO objBrowserBO = null;
        //bool isRedirect = false;
        bool emailsend = false;
        string message = "";
        string reff_no = "";
        try
        {
            string timediff = "";
            String refno = Convert.ToString(decrefno);
            string dccode = Convert.ToString(Session["entitycode"]);
            string requestDT = DateTime.Now.ToString();
            bool emailSend = false;
            string tpaname = DdlProvider.SelectedItem.Text;
            string TPACode = DdlProvider.SelectedItem.Value;
            string dcname = Convert.ToString(Session["entityName"]);
            string Userid = Convert.ToString(Session["userid"]);
            string pname = txtPatientName.Value.Trim();
            string packagename = "";
            string packagerate = "";
            string tpazone = DDLtpaZone.SelectedItem.Text.Trim();
            string dispensary = "";
            TxtHisMandatory.Value = "Y";
            ImageButton1.Visible = false;
            btnSrchCardNo.Visible = false;
            //refno = "D_18703655290";
            if (Cache["AllCGHSData"] == null)
            {
                objHelperBAL.GetCGHSECHSData();
            }
            DataTable CghsDT = (DataTable)Cache["AllCGHSData"];
            foreach (DataRow row in CghsDT.Rows)
            {
                if ((row["CGHSCODE"].ToString().Contains(TPACode)) && (row["ZONE"].ToString().Equals(tpazone)))
                {
                    dispensary = row["CGHSCODE"].ToString();
                    break;
                }
            }

            string to = txtMail.Value.Trim();
            string tomobile = txtMobileNo.Value.Trim();

            # region infoInsert Parameters

            string appamnt = "";
            string address = txtAddress.Value.Trim();
            if (address.Length > 75)
            {
                address = address.Substring(0, 75);
            }
            objOPPatientInfoDetailsBO.REFNO = refno;
            objOPPatientInfoDetailsBO.PR_NAME = pname;
            objOPPatientInfoDetailsBO.PR_SEX = ddlGender.SelectedItem.Text;
            objOPPatientInfoDetailsBO.PR_TPA = tpaname;
            objOPPatientInfoDetailsBO.PR_TPAID = TxtTPAID.Text.Trim();
            objOPPatientInfoDetailsBO.PR_MOBILE = txtMobileNo.Value.Trim();
            objOPPatientInfoDetailsBO.PATIENT_IP_NO = txtPatientIPNo.Value.Trim();                //new field to be added in infodetails
            objOPPatientInfoDetailsBO.PR_POLTYPE = "";
            objOPPatientInfoDetailsBO.PR_POLNO = txtFamilyCardNo.Text;                           //clarification required
            objOPPatientInfoDetailsBO.USERID = Userid;
            objOPPatientInfoDetailsBO.DATETIME1 = requestDT;
            objOPPatientInfoDetailsBO.PR_ADD = address;
            objOPPatientInfoDetailsBO.PR_MAILID = txtMail.Value.Trim();

            //Added by Nithya on 19/11/2014 - entrolmentType 
            objOPPatientInfoDetailsBO.ENROLMENTTYPE = hidEnrolmentType.Value.ToString() == "0" ? 0 : Convert.ToInt32(hidEnrolmentType.Value.Trim());
            //Added by Karthick Aadhar Card No on 19/01/2015
            //objOPPatientInfoDetailsBO.AADHARCARDNO = txtAadharCardNo.Text.Trim();
            if (!String.IsNullOrEmpty(txtAadharCardNo.Text.Trim()) && txtAadharCardNo.Text.Trim().Length == 12)
            {
                objOPPatientInfoDetailsBO.AADHARCARDNO = txtAadharCardNo.Text.ToString().Trim();
            }
            else
            {
                objOPPatientInfoDetailsBO.AADHARCARDNO = ViewState["AADHAR_CARD_NO"] != null ? ViewState["AADHAR_CARD_NO"].ToString() : string.Empty;
            }
            objOPPatientInfoDetailsBO.AADHAARSEEDING = String.IsNullOrEmpty(hidAadhaarSeeding.Value.ToString().Trim()) ? "N" : hidAadhaarSeeding.Value.ToString().Trim(); 

            //Changed TextBox Input to DropDwon Driven : 'Relation'
            string relation = "";
            if (ddlRelationWithHead.SelectedIndex > 0)
            {
                relation = ddlRelationWithHead.SelectedItem.Value + "|" + ddlRelationWithHead.SelectedItem.Text;
            }
            objOPPatientInfoDetailsBO.RELATION = relation;
            objOPPatientInfoDetailsBO.TPACODE = TPACode;
            objOPPatientInfoDetailsBO.PR_AGE = txtage.Value.Trim() + " " + DDlage.SelectedItem.Text;
            objOPPatientInfoDetailsBO.CITY = TxtCityTB.Text.Trim();
            objOPPatientInfoDetailsBO.COUNTRY = TxtCountryTB.Text.Trim();
            objOPPatientInfoDetailsBO.POSTCODE = TxtPostalCodeTB.Text.Trim();
            objOPPatientInfoDetailsBO.TPAZONE = DDLtpaZone.SelectedItem.Text;

            objOPPatientInfoDetailsBO.PR_INSCOMP = txtInsurComp.Text.Trim();
            if (txtDateReportingNWH.Value.Trim().Length > 5)
            {
                objOPPatientInfoDetailsBO.DATE_REPORTING_NWH = objHelperDateUI.IndiaToUS(txtDateReportingNWH.Value).ToString();
            }
            else
            {
                objOPPatientInfoDetailsBO.DATE_REPORTING_NWH = "";
            }
            objOPPatientInfoDetailsBO.MARITAL_STATUS = ddlMaritalStatus.SelectedItem.Text;
            string ischild = ddlIsChild.SelectedItem.Value;
            if (ddlIsChild.SelectedItem.Value.Equals("1"))
            {
                objOPPatientInfoDetailsBO.IS_CHILD = "1";
            }
            else
            {
                objOPPatientInfoDetailsBO.IS_CHILD = "0";
            }
            if (txtDateOfBirth.Value.Trim().Length > 5)
            {
                objOPPatientInfoDetailsBO.DATE_OF_BIRTH = objHelperDateUI.IndiaToUS(txtDateOfBirth.Value).ToString();
            }
            else
            {
                objOPPatientInfoDetailsBO.DATE_OF_BIRTH = "";
            }
            if (ddlReferrer.SelectedItem.Text != "Select Referrer Type")
            {
                objOPPatientInfoDetailsBO.REFERAL_TYPE = ddlReferrer.SelectedItem.Text;
            }
            if (txtreferaldate.Value.Trim().Length > 5)
            {
                objOPPatientInfoDetailsBO.DATE_OF_REFERAL = objHelperDateUI.IndiaToUS(txtreferaldate.Value).ToString();
            }
            else
            {
                objOPPatientInfoDetailsBO.DATE_OF_REFERAL = "";
            }
            objOPPatientInfoDetailsBO.REFERRER_REMARKS = txtReferrerRemarks.Text.Trim();
            objOPPatientInfoDetailsBO.REFERRER_ID = TxtReferalId.Text.Trim();
            objOPPatientInfoDetailsBO.REF_DOCTOR = txtrefdoctor.Value.Trim();
            objOPPatientInfoDetailsBO.DOCTORREGNO = txtrefdoctorname.Value.Trim();
            objOPPatientInfoDetailsBO.REF_HOSPCODE = TxtHospCode1.Value.Trim();
            objOPPatientInfoDetailsBO.REF_HOSPCODE_LOC = txtlocation.Value.Trim();
            objOPPatientInfoDetailsBO.REF_HOSPCODE_ADD = txtdoagnocenteradd.Value.Trim();
            objOPPatientInfoDetailsBO.REF_HOSPCODE_PHNO = txtcontactno.Value.Trim();
            //objOPPatientInfoDetailsBO.CARD_ISSUDEDATE = objHelperDateUI.IndiaToUS(txtCardIssueDate.Value).ToString();

            if (txtCardIssueDate.Value.Trim().Length > 5)
            {
                objOPPatientInfoDetailsBO.CARD_ISSUDEDATE = objHelperDateUI.IndiaToUS(txtCardIssueDate.Value).ToString();
            }
            else
            {
                objOPPatientInfoDetailsBO.CARD_ISSUDEDATE = "";
            }

            objOPPatientInfoDetailsBO.FAMILY_HEADNAME = txtFamilyHeadName.Value.Trim();
            objOPPatientInfoDetailsBO.ENROLMENTTYPE = Convert.ToInt32(hidEnrolmentType.Value); //Added by Nithya on 28/11/2014 - entrolmentType 
            objOPPatientInfoDetailsBO.PMJAYFLAG = Convert.ToInt32(hidPmjayFlag.Value); //Added by Nithya on 27/12/2018

            objOPPatientInfoDetailsBO.AADHAARSEEDING = String.IsNullOrEmpty(hidAadhaarSeeding.Value.ToString().Trim()) ? "N" : hidAadhaarSeeding.Value.ToString().Trim(); 

            # endregion

            # region mediInsert Parameters
            objOPPatientMedicalDetailBO.REFNO = Convert.ToString(refno);
            objOPPatientMedicalDetailBO.ADAILMENT = txtCCWD.Value.Trim();
            objOPPatientMedicalDetailBO.DURADALIMENT = txtPHOPA.Value.Trim();
            objOPPatientMedicalDetailBO.EARHISOFAILMENT = txtdiagnosis.Text.Trim();
            objOPPatientMedicalDetailBO.RELAVENTCLINFIND = txtRevFiendings.Value.Trim();

            //objOPPatientMedicalDetailBO.ICD1 = TxtICD1.Text.Trim();
            //objOPPatientMedicalDetailBO.ICD2 = TxtICD2.Text.Trim();
            //objOPPatientMedicalDetailBO.ICD3 = TxtICD3.Text.Trim();
            objOPPatientMedicalDetailBO.ICD4 = TxtICD4.Text.Trim();

            # endregion

            #region HospDetails Parameters
            int HID = Convert.ToInt32(ViewState["historyid"]);
            string hist = Convert.ToString(HID);
            string reqtype = "";
            if (RadioButtonList1.SelectedItem.Text.Length > 3)
            {
                reqtype = RadioButtonList1.SelectedItem.Text;
            }
            else
            {
                reqtype = RadioButtonList1.SelectedItem.Text;
            }
            packagename = "";
            packagerate = "";
            if (TxtPackage.Text.Trim().Length > 3)
            {
                if (TxtSelrate.Value.Trim().Length > 0)
                {
                    packagename = TxtPackage.Text.Trim();
                    packagerate = TxtSelrate.Value.Trim();
                }
            }
            objOPHospitalDetailsBO.PATIENTID = Userid;   //clarification required
            objOPHospitalDetailsBO.TREATDOCTOR = TxtDocName.Text.Trim();
            objOPHospitalDetailsBO.TREATDOCTORREGNO = txtregno.Value.Trim();
            objOPHospitalDetailsBO.ADATE = objHelperDateUI.IndiaToUS(txtFromDate.Value).ToString();   //txtFromDate.Value.Trim();
            objOPHospitalDetailsBO.PACKAGE_PRO = packagename;
            objOPHospitalDetailsBO.PACKAGE_RATE = packagerate;
            packagename = "";
            packagerate = "";
            objOPHospitalDetailsBO.TREATMENTCOST = txttcost.Value.Trim();
            //objOPHospitalDetailsBO.TCINWORDS = Txttcostwords.Text.Trim();
            objOPHospitalDetailsBO.TCINWORDS = HidCostWords.Value.Trim();
            objOPHospitalDetailsBO.REF_HOSPNAME = txtempdiagnocenter.Text.Trim();
            objOPHospitalDetailsBO.DCNAME = dcname;
            objOPHospitalDetailsBO.HOSPCLAIMREQ = "UNSUBMITTED";
            objOPHospitalDetailsBO.HIST_TABLE_SIZE = hist.ToString();
            objOPHospitalDetailsBO.PROVIDER_REMARKS = txtProviderRemarks.Value.Trim();
            objOPHospitalDetailsBO.HOSPREQUEST = reqtype;
            #endregion

            # region tpaInsert Parameters

            string ap = "0";
            string tparesponse = "";
            //objOPTPADetailsBO.PREAUTHSTATUS = "SUBMITTED";  //clarification required
            objOPTPADetailsBO.PREAUTHSTATUS = reqtype;
            objOPTPADetailsBO.DCCODE = dccode;
            objOPTPADetailsBO.CLAIMSTATUS = "UNSUBMITTED";
            objOPTPADetailsBO.TPARESPONSE = tparesponse;
            objOPTPADetailsBO.APPAMOUNT = ap;
            //objOPTPADetailsBO.TOTALAPPAMOUNT = ap;
            objOPPPNPatientAdditionalInfoBO.DISTRICT = TxtDistrict.Text.Trim();
            objOPPPNPatientAdditionalInfoBO.STATE = TxtState.Text.Trim();
            if (TxtPackage1.Text.Trim().Length > 3)
            {
                if (TxtSelrate1.Value.Trim().Length > 0)
                {
                    packagename = TxtPackage1.Text.Trim();
                    packagerate = TxtSelrate1.Value.Trim();
                }
            }
            objOPPPNPatientAdditionalInfoBO.PACKAGE_PROC2 = packagename;
            objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE2 = packagerate;
            packagename = "";
            packagerate = "";
            if (TxtPackage2.Text.Trim().Length > 3)
            {
                if (TxtSelrate2.Value.Trim().Length > 0)
                {
                    packagename = TxtPackage2.Text.Trim();
                    packagerate = TxtSelrate2.Value.Trim();
                }
            }
            objOPPPNPatientAdditionalInfoBO.PACKAGE_PROC3 = packagename;
            objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE3 = packagerate;
            packagename = "";
            packagerate = "";
            if (TxtPackage3.Text.Trim().Length > 3)
            {
                if (TxtSelrate3.Value.Trim().Length > 0)
                {
                    packagename = TxtPackage3.Text.Trim();
                    packagerate = TxtSelrate3.Value.Trim();
                }
            }
            objOPPPNPatientAdditionalInfoBO.PACKAGE_PROC4 = packagename;
            objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE4 = packagerate;
            packagename = "";
            packagerate = "";
            if (TxtPackage4.Text.Trim().Length > 3)
            {
                if (TxtSelrate4.Value.Trim().Length > 0)
                {
                    packagename = TxtPackage4.Text.Trim();
                    packagerate = TxtSelrate4.Value.Trim();
                }
            }
            objOPPPNPatientAdditionalInfoBO.PACKAGE_PROC5 = packagename;
            objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE5 = packagerate;
            packagename = "";
            packagerate = "";
            if (TxtPackage5.Text.Trim().Length > 3)
            {
                if (TxtSelrate5.Value.Trim().Length > 0)
                {
                    packagename = TxtPackage5.Text.Trim();
                    packagerate = TxtSelrate5.Value.Trim();
                }
            }
            objOPPPNPatientAdditionalInfoBO.PACKAGE_PROC6 = packagename;
            objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE6 = packagerate;
            packagename = "";
            packagerate = "";
            if (TxtPackage6.Text.Trim().Length > 3)
            {
                if (TxtSelrate6.Value.Trim().Length > 0)
                {
                    packagename = TxtPackage6.Text.Trim();
                    packagerate = TxtSelrate6.Value.Trim();
                }
            }
            objOPPPNPatientAdditionalInfoBO.PACKAGE_PROC7 = packagename;
            objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE7 = packagerate;
            packagename = "";
            packagerate = "";
            if (TxtPackage7.Text.Trim().Length > 3)
            {
                if (TxtSelrate7.Value.Trim().Length > 0)
                {
                    packagename = TxtPackage7.Text.Trim();
                    packagerate = TxtSelrate7.Value.Trim();
                }
            }
            objOPPPNPatientAdditionalInfoBO.PACKAGE_PROC8 = packagename;
            objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE8 = packagerate;
            packagename = "";
            packagerate = "";
            if (TxtPackage8.Text.Trim().Length > 3)
            {
                if (TxtSelrate8.Value.Trim().Length > 0)
                {
                    packagename = TxtPackage8.Text.Trim();
                    packagerate = TxtSelrate8.Value.Trim();
                }
            }
            objOPPPNPatientAdditionalInfoBO.PACKAGE_PROC9 = packagename;
            objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE9 = packagerate;
            packagename = "";
            packagerate = "";
            if (TxtPackage9.Text.Trim().Length > 3)
            {
                if (TxtSelrate9.Value.Trim().Length > 0)
                {
                    packagename = TxtPackage9.Text.Trim();
                    packagerate = TxtSelrate9.Value.Trim();
                }
            }
            objOPPPNPatientAdditionalInfoBO.PACKAGE_PROC10 = packagename;
            objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE10 = packagerate;

            objOPPPNPatientAdditionalInfoBO.REFERRER_TYPE = ddlReferrer.SelectedItem.Text;
            objOPPPNPatientAdditionalInfoBO.REFERRER_REM = txtReferrerRemarks.Text.Trim();
            objOPPPNPatientAdditionalInfoBO.CASTE = ddlmastercast.SelectedItem.Text.Trim();
            string familytype = "";
            string familycardtype = "";
            if (ddlFamilyType.SelectedIndex > 0)
            {
                familytype = ddlFamilyType.SelectedItem.Text;
            }
            if (ddlFamilyCardType.SelectedIndex > 0)
            {
                familycardtype = ddlFamilyCardType.SelectedItem.Text;
            }

            objOPPPNPatientAdditionalInfoBO.FAMILYTYPE = familytype;
            objOPPPNPatientAdditionalInfoBO.FAMILYCARDTYPE = familycardtype;
            string village = TxtVillage.Text.Trim();
            objOPPPNPatientAdditionalInfoBO.VILLAGE = village;
            #endregion

            DataTable dtRelRefNo = (DataTable)ViewState["TBL_REL_REFNO"];

            #region PmJay Transaction            
            string jsonPmjay = string.Empty;
            PmJayBAL ObjPmJayBAL = new PmJayBAL();
            PmJayTransactionBO PmJayTranBO = new PmJayTransactionBO();
            string[] strFirstSubmitDate = lblFirstSubmitTime.Text.Split(' ');
            DateTime fDate;
            string fPreauthDate = strFirstSubmitDate[0];
            if (DateTime.TryParseExact(fPreauthDate, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out fDate))
            {
            }
            if (PmJayBAL.PREAUTH_FIRSTSUBMIT_DATE_ENABLE.Equals("Y") && fDate >= PmJayBAL.PREAUTH_FIRSTSUBMIT_DATE)
            {
                PmJayTranBO.stateLgdCode = PmJayBAL.stateLgdCode;
                PmJayTranBO.stateTrnId = objOPPatientInfoDetailsBO.REFNO;
                PmJayTranBO.hospitalId = Convert.ToString(Session["entitycode"]);
                PmJayTranBO.nhpmBeneficiaryId = objOPPatientInfoDetailsBO.PR_TPAID;
                PmJayTranBO.nhpmBeneficiarySrcId = objOPPatientInfoDetailsBO.PR_POLNO;
                PmJayTranBO.nhpmSchemeRenewalId = objOPPatientInfoDetailsBO.PR_TPAID;
                PmJayTranBO.nhpmBeneficiaryFamilyId = objOPPatientInfoDetailsBO.PR_TPAID;
                PmJayTranBO.nhpmPatientName = objOPPatientInfoDetailsBO.PR_NAME;
                PmJayTranBO.nhpmPatientAge = objOPPatientInfoDetailsBO.PR_AGE;
                PmJayTranBO.nhpmPatientGender = objOPPatientInfoDetailsBO.PR_SEX;
                PmJayTranBO.nhpmDiagnosisCode = string.Empty;
                PmJayTranBO.nhpmDiagnosisName = string.Empty;

                string format = "dd/MM/yyyy";
                DateTime aDate;
                string admdate = txtFromDate.Value;
                if (DateTime.TryParseExact(admdate, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out aDate))
                {
                }
                PmJayTranBO.admissionDate = aDate.ToString(pmjayDateFormat);
                PmJayTranBO.treatmentDate = aDate.ToString(pmjayDateFormat);
                PmJayTranBO.dischargeDate = aDate.ToString(pmjayDateFormat);

                PmJayTranBO.treatingDoctorRegNo = objOPHospitalDetailsBO.PATIENTID;
                PmJayTranBO.treatingDoctorName = objOPHospitalDetailsBO.TREATDOCTOR;
                PmJayTranBO.treatingDoctorQualification = string.Empty;
                PmJayTranBO.trnAmount = objOPHospitalDetailsBO.TREATMENTCOST;
                PmJayTranBO.trnStatus = ObjPmJayBAL.getPmJayTransactionStatus("PREAUTH", objOPHospitalDetailsBO.HOSPREQUEST);
                PmJayTranBO.trnEventDate = trnDate;
                PmJayTranBO.trnDetails = "no";
                PmJayTranBO.aadharVerifiedYN = objOPPatientInfoDetailsBO.AADHAARSEEDING;

                double TotalAppAmount = 0;
                Double.TryParse(txtTotalAppAmt.Value, out TotalAppAmount);
                PmJayTranBO.enhancementFlag = TotalAppAmount > 0 ? "Y" : "N";

                PmJayTranBO.PACKAGE_PRO = objOPHospitalDetailsBO.PACKAGE_PRO;
                PmJayTranBO.PACKAGE_RATE = objOPHospitalDetailsBO.PACKAGE_RATE;
                PmJayTranBO.PACKAGE_PROC2 = objOPPPNPatientAdditionalInfoBO.PACKAGE_PROC2;
                PmJayTranBO.PACKAGE_RATE2 = objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE2;
                PmJayTranBO.PACKAGE_PROC3 = objOPPPNPatientAdditionalInfoBO.PACKAGE_PROC3;
                PmJayTranBO.PACKAGE_RATE3 = objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE3;
                PmJayTranBO.PACKAGE_PROC4 = objOPPPNPatientAdditionalInfoBO.PACKAGE_PROC4;
                PmJayTranBO.PACKAGE_RATE4 = objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE4;
                PmJayTranBO.PACKAGE_PROC5 = objOPPPNPatientAdditionalInfoBO.PACKAGE_PROC5;
                PmJayTranBO.PACKAGE_RATE5 = objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE5;

                PmJayTranBO.PACKAGE_PROC6 = objOPPPNPatientAdditionalInfoBO.PACKAGE_PROC6;
                PmJayTranBO.PACKAGE_RATE6 = objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE6;
                PmJayTranBO.PACKAGE_PROC7 = objOPPPNPatientAdditionalInfoBO.PACKAGE_PROC7;
                PmJayTranBO.PACKAGE_RATE7 = objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE7;
                PmJayTranBO.PACKAGE_PROC8 = objOPPPNPatientAdditionalInfoBO.PACKAGE_PROC8;
                PmJayTranBO.PACKAGE_RATE8 = objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE8;
                PmJayTranBO.PACKAGE_PROC9 = objOPPPNPatientAdditionalInfoBO.PACKAGE_PROC9;
                PmJayTranBO.PACKAGE_RATE9 = objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE9;
                PmJayTranBO.PACKAGE_PROC10 = objOPPPNPatientAdditionalInfoBO.PACKAGE_PROC10;
                PmJayTranBO.PACKAGE_RATE10 = objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE10;
                PmJayTranBO.tpaCode = DdlProvider.SelectedValue;
                PmJayTranBO.userId = Session["userid"].ToString();
                PmJayTranBO.cmchistnStatus = objOPHospitalDetailsBO.HOSPREQUEST;

                jsonPmjay = ObjPmJayBAL.getTransactionJson(PmJayTranBO);
            }
            #endregion
            objOPPatientInfoDetailsBO.trnEventDate = trnDate;
            objOPPatientInfoDetailsBO.CMCHIS_TYPE = ddlCmchisType.SelectedIndex > 0 ? ddlCmchisType.SelectedItem.Value : string.Empty;
            string pmjay_reff_no = objOPPreAuthBAL.InsertReRequestPreAuthdetails(objOPPatientInfoDetailsBO, objOPPatientMedicalDetailBO, objOPHospitalDetailsBO, objOPTPADetailsBO, objOPPPNPatientAdditionalInfoBO, dtRelRefNo, PmJayTranBO, jsonPmjay);
            string packageall = string.Empty;
            if (!string.IsNullOrEmpty(TxtPackage.Text))
            {
                packageall = "'" + TxtPackage.Text + "'";
            }
            if (!string.IsNullOrEmpty(TxtPackage1.Text))
            {
                packageall += ",'" + TxtPackage1.Text + "'";
            }
            if (!string.IsNullOrEmpty(TxtPackage2.Text))
            {
                packageall += ",'" + TxtPackage2.Text + "'";
            }
            if (!string.IsNullOrEmpty(TxtPackage3.Text))
            {
                packageall += ",'" + TxtPackage3.Text + "'";
            }
            if (!string.IsNullOrEmpty(TxtPackage4.Text))
            {
                packageall += ",'" + TxtPackage4.Text + "'";
            }
            if (!string.IsNullOrEmpty(TxtPackage5.Text))
            {
                packageall += ",'" + TxtPackage5.Text + "'";
            }
            if (!string.IsNullOrEmpty(TxtPackage6.Text))
            {
                packageall += ",'" + TxtPackage6.Text + "'";
            }
            if (!string.IsNullOrEmpty(TxtPackage7.Text))
            {
                packageall += ",'" + TxtPackage7.Text + "'";
            }
            if (!string.IsNullOrEmpty(TxtPackage8.Text))
            {
                packageall += ",'" + TxtPackage8.Text + "'";
            }
            if (!string.IsNullOrEmpty(TxtPackage9.Text))
            {
                packageall += ",'" + TxtPackage9.Text + "'";
            }
            //packageall = "'" + TxtPackage.Text + "','" + TxtPackage1.Text + "','" + TxtPackage2.Text + "','" + TxtPackage3.Text + "','" + TxtPackage4.Text + "'";
            int flag = objOPPreAuthBAL.GetPackageForAutoApproval(packageall);
            DateTime fDate1;
            string fPreauthDate1 = ConfigurationManager.AppSettings["DCAUTOAPPROVEDDATE"].ToString();// "26/07/2021";
            if (DateTime.TryParseExact(fPreauthDate1, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out fDate1))
            {
            }
            if (flag > 0 && fDate >= fDate1)
            {
                string entitycode = Convert.ToString(Session["entitycode"]);
                string preauth_status = "";
                if ((entitycode.Contains("CGHS")) || (entitycode.Contains("ECHS")))
                {
                    preauth_status = "ACKNOWLEDGED";
                }
                else
                {
                    preauth_status = "VALIDATED";
                }

                string isexist = "NO";
                int hsid=Convert.ToInt32(ViewState["historyid"]);
                string hsid1 =Convert.ToString(hsid + 1);
                objOPPreAuthBAL.Preauth_SaveBy_Validator(refno, hsid1, "system", "validated", "VALIDATED", "", isexist);
            }
            if (pmjay_reff_no.Length > 0)
            {
                try
                { ObjPmJayBAL.testTransactionService("PREAUTH_DC", PmJayTranBO, pmjay_reff_no); }
                catch { }
            }

            HID = Convert.ToInt32(ViewState["historyid"]) + 1;
            string histid = Convert.ToString(HID);

            emailsend = true;
            message = "Preauth Re-Request/Enhance For  " + txtPatientName.Value + " Is Submitted. ";

            string SaveLocationDir = fBAL.getUploadPath("OPPREAUTH"); //added by Karthick on 15-12-2014 - file upload download
            int count = 0;
            FileUpload[] FileControlsArr = { File1, File2, File3, File4, File5, File6, File7, File8 };
            TextBox[] fileremarks ={ txtremark1, txtremark2, txtremark3, txtremark4, txtremark5, txtremark6, txtremark7, txtremark8 };

            string[] fnArr = new string[8];
            string[] strfileremarks = new string[8];
            try
            {
                int hid = Convert.ToInt32(ViewState["historyid"]) + 1;
                //            //ViewState["historyid"]
                for (int i = 0; i < 8; i++)
                {
                    fnArr[i] = "";
                }
                string filename = "";

                for (int i = 0; i < 8; i++)
                {
                    filename = "";
                    if ((FileControlsArr[i].Enabled) && (FileControlsArr[i].HasFile))
                    {
                        if ((FileControlsArr[i].PostedFile.ContentLength > 0) && (FileControlsArr[i].PostedFile.ContentLength < UploadFileMaxSize))
                        {
                            filename = System.IO.Path.GetFileName(FileControlsArr[i].PostedFile.FileName);
                            filename = objUnZipFile.ReplaceSpecialCharacters(filename);
                            ////if (filename.Contains("&"))
                            ////{
                            ////    filename = filename.Replace("&", "_");
                            ////}
                            ////if (filename.Contains("'"))
                            ////{
                            ////    filename = filename.Replace("'", "_");
                            ////}

                            FileControlsArr[i].PostedFile.SaveAs(SaveLocationDir + refno + "_" + hid + "_" + filename);
                            count++;
                            fnArr[i] = refno + "_" + hid + "_" + filename;
                            strfileremarks[i] = fileremarks[i].Text;
                        }
                        else
                        {
                            message += "File " + FileControlsArr[i].FileName + " At S.No. " + (i + 1) + " Cannot be Uploaded...Size Should be Less Than " + Uploadinmb + "MB.";
                        }
                    }
                    else
                    {
                        fnArr[i] = "";
                    }
                }
                string fileQuery = "";
                if (count > 0)
                {
                    int historyid = Convert.ToInt32(ViewState["historyid"]);
                    int Hid = historyid + 1;
                    objOPPreAuthBAL = new OPPreAuthBAL();
                    DataTable dtFile = objOPPreAuthBAL.GetBrowserDataByRefNo(refno);
                    if (dtFile.Rows.Count > 0)
                    {
                        DataRow filerow = dtFile.Rows[0];
                        string updateQuery = "Update OP_BROWSER set ";
                        string updateHistQuery = "Update OP_HISTORYTABLE set ";
                        for (int i = 0; i < 8; i++)
                        {
                            if ((filerow[i + 3].ToString().Length < 3) && (fnArr[i].ToString().Length > 3))
                            {
                                fileQuery += dtFile.Columns[i + 3].ColumnName + "='" + fnArr[i].ToString() + "'," + dtFile.Columns[i + 13].ColumnName + "='" + fileremarks[i].Text.Replace("'", "").Trim() + "',";
                                updateQuery += dtFile.Columns[i + 3].ColumnName + "=@vfiles" + (i + 3).ToString() + "," + dtFile.Columns[i + 13].ColumnName + "=@vremarks" + (i + 3).ToString() + ",";
                                updateHistQuery += dtFile.Columns[i + 3].ColumnName + "=@vfiles" + (i + 3).ToString() + "," + dtFile.Columns[i + 13].ColumnName + "=@vremarks" + (i + 3).ToString() + ",";
                            }
                        }
                        updateQuery = updateQuery.TrimEnd(',');
                        updateQuery += " where refNo =@refno ";

                        updateHistQuery = updateHistQuery.TrimEnd(',');
                        updateHistQuery += " where refNo =@refno and HISTORYID=@vHid";

                        fileQuery = fileQuery.TrimEnd(',');
                        string strhid = Convert.ToString(ViewState["historyid"]);
                        objOPPreAuthBAL.UpdatePreauthBrowserHistoryFiles(updateQuery, updateHistQuery, refno, filerow, fnArr, strfileremarks, strhid);

                        ViewState["fileQuery"] = fileQuery;
                        ViewState["fileArray"] = fnArr;
                    }
                }
            }
            catch (Exception ex)
            {
                message += " Files Cannot be Uploaded...";
            }
            if (emailsend)
            {
                Session["msg"] = message;
                Response.Redirect("~/OP_PPN/OP_PreAuthInbox_RTPCR.aspx");
            }
        }
        catch (System.Exception ex)
        {
            //if (txn != null)
            //{
            //    txn.Rollback();
            //}
            lblMessage.Text = "Request could not be submitted. Please check the Information Data.";
        }
        finally
        {
            objOPPreAuthBAL = null;
            objOPPatientInfoDetailsBO = null;
            objOPPatientMedicalDetailBO = null;
            objOPHospitalDetailsBO = null;
            objOPTPADetailsBO = null;
            objOPPPNPatientAdditionalInfoBO = null;
        }
    }

    private void GetPayerDetails()
    {
        TBEVillage.Enabled = true;
        TBWETaluk.Enabled = true;
        TxtDistrict.Enabled = true;
        string entitycode = DdlProvider.SelectedItem.Value;
        FillRereralDetails(entitycode);
        fillZone();
    }

    private bool PreviousClaimsValidation()
    {
        string cardno = txtFamilyCardNo.Text.Trim();
        string tpaid = TxtTPAID.Text.Trim();
        if (txtFamilyCardNo.Text.Length < 3 || TxtTPAID.Text.Length < 3)
        {
            lblMessage.Text = "Please Enter URN(min 3 chr.) or Family Card No.";
            return false;
        }
        else if (DdlProvider.SelectedIndex < 1)
        {
            lblMessage.Text = "Please Select Tpa/Payer.";
            return false;
        }
        else
        {
            return true;
        }
    }
    protected void btnAadhaarSeedingYes_Click(object sender, EventArgs e)
    {
        try
        {
            if (String.IsNullOrEmpty(hidEnrolmentType.Value) || hidEnrolmentType.Value == "0" || hidEnrolmentType.Value == "6")
            {
                ModalPopupEnrolmentType.Show();
            }            
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("btnAadhaarSeedingYes_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("btnAadhaarSeedingYes_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void btnAadhaarSeedingNo_Click(object sender, EventArgs e)
    {
        try
        {
            string userrole = Convert.ToString(Session["userRole"]);
            if (userrole.ToLower().Contains("coordinator"))
            {
                Response.Redirect("~/OP_PPN/OP_PreAuthInbox.aspx");
            }
            else if (userrole.ToLower().Contains("preauth"))
            {
                Response.Redirect("~/OP_CGHS/OP_DraftInbox.aspx");
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("btnAadhaarSeedingNo_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("btnAadhaarSeedingNo_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void btnSaveYes_AadhaarSeeding_Click(object sender, EventArgs e)
    {
        try
        {
            string userrole = Convert.ToString(Session["userRole"]);
            if (userrole.ToLower().Contains("coordinator"))
            {
                saveData();
            }
            else if (userrole.ToLower().Contains("preauth"))
            {
                saveDataByDMO();
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("btnSaveYes_AadhaarSeeding_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("BtnSaveYes_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void btnSaveNo_AadhaarSeeding_Click(object sender, EventArgs e)
    {
        try
        {
            string userrole = Convert.ToString(Session["userRole"]);
            if (userrole.ToLower().Contains("coordinator"))
            {
                Response.Redirect("~/OP_PPN/OP_PreAuthInbox.aspx");
            }
            else if (userrole.ToLower().Contains("preauth"))
            {
                Response.Redirect("~/OP_CGHS/OP_DraftInbox.aspx");
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("btnSaveNo_AadhaarSeeding_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("BtnSaveNo_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }
    #endregion
}
